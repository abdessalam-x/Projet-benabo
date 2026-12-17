<#
  Génère le modèle Enterprise Architect du projet (diagramme de classes + diagrammes de séquence)
  via l'API d'automatisation d'EA, puis exporte les diagrammes en PNG.

  EA est une application 32 bits : lancer ce script avec PowerShell 32 bits :
    C:\Windows\SysWOW64\WindowsPowerShell\v1.0\powershell.exe -ExecutionPolicy Bypass -File generer-modele-ea.ps1
#>
param(
    [string]$Dossier = $PSScriptRoot,
    # Export PNG des diagrammes : nécessite une licence EA active (bloque avec une version d'évaluation expirée).
    [switch]$ExporterImages
)

$ErrorActionPreference = 'Stop'
$fichier = Join-Path $Dossier 'Benabo.eapx'
$images = Join-Path $Dossier 'images'
if ($ExporterImages) { New-Item -ItemType Directory -Force $images | Out-Null }
if (Test-Path $fichier) { Remove-Item $fichier }

$r = New-Object -ComObject EA.Repository
if (-not $r.CreateModel(0, $fichier, 0)) { throw "Création du modèle impossible : $fichier" }
if (-not $r.OpenFile($fichier)) { throw "Ouverture impossible : $fichier" }
$r.BatchAppend = $true
$r.EnableUIUpdates = $false

# ---------- Utilitaires ----------
function Nouveau-Paquetage($parent, [string]$nom) {
    $p = $parent.Packages.AddNew($nom, 'Package'); $p.Update() | Out-Null
    $parent.Packages.Refresh(); return $p
}
function Nouvel-Element($paquetage, [string]$nom, [string]$type, [string]$stereo = '', [string]$notes = '') {
    $e = $paquetage.Elements.AddNew($nom, $type)
    if ($stereo) { $e.Stereotype = $stereo }
    if ($notes) { $e.Notes = $notes }
    $e.Update() | Out-Null; return $e
}
function Attribut($e, [string]$nom, [string]$type, [string]$visibilite = 'Private', [string]$notes = '') {
    $a = $e.Attributes.AddNew($nom, $type); $a.Visibility = $visibilite
    if ($notes) { $a.Notes = $notes }
    $a.Update() | Out-Null
}
function Litteral($e, [string]$nom) {
    $a = $e.Attributes.AddNew($nom, ''); $a.StereotypeEx = 'enum'; $a.Update() | Out-Null
}
function Operation($e, [string]$nom, [string]$retour, [string]$params = '', [string]$notes = '') {
    $m = $e.Methods.AddNew($nom, $retour); $m.Visibility = 'Public'
    if ($notes) { $m.Notes = $notes }
    $m.Update() | Out-Null
    foreach ($p in ($params -split ',' | Where-Object { $_.Trim() })) {
        $nt = $p.Trim() -split ':'
        $pa = $m.Parameters.AddNew($nt[0].Trim(), $nt[1].Trim()); $pa.Update() | Out-Null
    }
}
function Lien($source, $cible, [string]$type, [string]$nom = '', [string]$cardSource = '', [string]$cardCible = '',
              [string]$roleCible = '', [string]$direction = '') {
    $c = $source.Connectors.AddNew($nom, $type)
    $c.SupplierID = $cible.ElementID
    if ($cardSource) { $c.ClientEnd.Cardinality = $cardSource }
    if ($cardCible) { $c.SupplierEnd.Cardinality = $cardCible }
    if ($roleCible) { $c.SupplierEnd.Role = $roleCible }
    if ($direction) { $c.Direction = $direction }
    $c.Update() | Out-Null; return $c
}
function Placer($diagramme, $e, [int]$x, [int]$y, [int]$l = 0, [int]$h = 0) {
    $pos = if ($l -gt 0) { "l=$x;r=$($x + $l);t=$y;b=$($y + $h);" } else { "l=$x;r=$($x + 1);t=$y;b=$($y + 1);" }
    $o = $diagramme.DiagramObjects.AddNew($pos, ''); $o.ElementID = $e.ElementID; $o.Update() | Out-Null
}

# ---------- Structure ----------
$modele = $r.Models.AddNew('Projet Benabo', ''); $modele.Update() | Out-Null; $r.Models.Refresh()
$pkgDomaine = Nouveau-Paquetage $modele 'Conception - Modèle du domaine'
$pkgDyn = Nouveau-Paquetage $modele 'Conception - Interactions'

# ---------- Diagramme de classes ----------
$enumRole = Nouvel-Element $pkgDomaine 'Role' 'Enumeration' '' 'RG7 : rôles de l''application.'
'Candidat', 'Responsable', 'Formateur' | ForEach-Object { Litteral $enumRole $_ }
$enumEtatSession = Nouvel-Element $pkgDomaine 'EtatSession' 'Enumeration'
'Planifiee', 'Complete', 'Terminee' | ForEach-Object { Litteral $enumEtatSession $_ }
$enumEtatDemande = Nouvel-Element $pkgDomaine 'EtatDemande' 'Enumeration'
'EnAttente', 'Validee', 'Refusee' | ForEach-Object { Litteral $enumEtatDemande $_ }

$utilisateur = Nouvel-Element $pkgDomaine 'Utilisateur' 'Class' '' 'Candidat, responsable ou formateur (selon le rôle).'
Attribut $utilisateur 'id' 'int'
Attribut $utilisateur 'nom' 'string'
Attribut $utilisateur 'prenom' 'string'
Attribut $utilisateur 'email' 'string' 'Private' 'Unique.'
Attribut $utilisateur 'motDePasseHache' 'string' 'Private' 'Hachage bcrypt (US20, ENF-04).'
Attribut $utilisateur 'role' 'Role'
Attribut $utilisateur 'specialite' 'string' 'Private' 'Formateurs uniquement.'
Attribut $utilisateur 'actif' 'bool'
Attribut $utilisateur 'dateConsentement' 'DateTime' 'Private' 'Loi 09-08.'
Operation $utilisateur 'nomComplet' 'string'

$formation = Nouvel-Element $pkgDomaine 'Formation' 'Class' '' 'RG1 : code unique ; intitulé obligatoire ; durée > 0 ; tarif >= 0.'
Attribut $formation 'id' 'int'
Attribut $formation 'code' 'string' 'Private' 'Unique.'
Attribut $formation 'intitule' 'string'
Attribut $formation 'description' 'string'
Attribut $formation 'dureeHeures' 'int'
Attribut $formation 'tarif' 'decimal'

$session = Nouvel-Element $pkgDomaine 'Session' 'Class' '' 'RG6 : dateFin >= dateDebut ; capaciteMax > 0 ; formateur sans chevauchement.'
Attribut $session 'id' 'int'
Attribut $session 'dateDebut' 'DateTime'
Attribut $session 'dateFin' 'DateTime'
Attribut $session 'capaciteMax' 'int'
Attribut $session 'etat' 'EtatSession'
Operation $session 'placesDisponibles' 'int' '' 'RG3 : capaciteMax - nombre d''inscriptions validées.'

$demande = Nouvel-Element $pkgDomaine 'DemandeInscription' 'Class' '' 'Une demande validée est l''inscription rattachée à une session. RG2 : une seule demande active par candidat et formation. RG5 : tout refus porte un motif.'
Attribut $demande 'id' 'int'
Attribut $demande 'dateDepot' 'DateTime'
Attribut $demande 'etat' 'EtatDemande'
Attribut $demande 'motifRefus' 'string'
Attribut $demande 'dateDecision' 'DateTime'
Operation $demande 'valider' 'void' 'session: Session' 'RG4 : contrôle transactionnel de la capacité.'
Operation $demande 'refuser' 'void' 'motif: string'

$notification = Nouvel-Element $pkgDomaine 'Notification' 'Class'
Attribut $notification 'id' 'int'
Attribut $notification 'objet' 'string'
Attribut $notification 'message' 'string'
Attribut $notification 'dateEnvoi' 'DateTime'
Attribut $notification 'lue' 'bool'

# Associations (source = client)
Lien $formation $session 'Association' 'est programmée en' '1' '0..*' 'sessions' | Out-Null
Lien $utilisateur $session 'Association' 'anime' '0..1' '0..*' 'sessionsAnimees' | Out-Null
Lien $utilisateur $demande 'Association' 'dépose' '1' '0..*' 'demandes' | Out-Null
Lien $demande $formation 'Association' 'porte sur' '0..*' '1' 'formation' 'Source -> Destination' | Out-Null
Lien $demande $session 'Association' 'affectée à' '0..*' '0..1' 'session' 'Source -> Destination' | Out-Null
Lien $utilisateur $notification 'Association' 'reçoit' '1' '0..*' 'notifications' | Out-Null
Lien $utilisateur $enumRole 'Dependency' '' | Out-Null
Lien $session $enumEtatSession 'Dependency' '' | Out-Null
Lien $demande $enumEtatDemande 'Dependency' '' | Out-Null

$dClasses = $pkgDomaine.Diagrams.AddNew('Diagramme de classes - Domaine', 'Logical'); $dClasses.Update() | Out-Null
Placer $dClasses $utilisateur 40 40 230 250
Placer $dClasses $notification 40 360 200 140
Placer $dClasses $enumRole 330 40 140 100
Placer $dClasses $demande 330 220 260 180
Placer $dClasses $enumEtatDemande 330 450 140 100
Placer $dClasses $formation 680 40 230 160
Placer $dClasses $session 680 260 260 160
Placer $dClasses $enumEtatSession 680 470 140 100
$dClasses.Update() | Out-Null

# ---------- Diagrammes de séquence ----------
$script:seq = 0
function Nouvelle-Sequence([string]$nom, [string]$notes) {
    $d = $pkgDyn.Diagrams.AddNew($nom, 'Sequence'); $d.Notes = $notes; $d.Update() | Out-Null
    $script:seq = 0; return $d
}
function Ligne-De-Vie($d, [string]$nom, [string]$type, [int]$x) {
    $e = Nouvel-Element $pkgDyn $nom $type
    $o = $d.DiagramObjects.AddNew("l=$x;r=$($x + 120);t=50;b=700;", ''); $o.ElementID = $e.ElementID; $o.Update() | Out-Null
    return $e
}
function Message($d, $de, $vers, [string]$texte, [switch]$Retour) {
    $script:seq++
    $c = $de.Connectors.AddNew($texte, 'Sequence')
    $c.SupplierID = $vers.ElementID
    $c.DiagramID = $d.DiagramID
    $c.SequenceNo = $script:seq
    $c.Update() | Out-Null
    if ($Retour) { $r.Execute("UPDATE t_connector SET PDATA4 = '1' WHERE Connector_ID = $($c.ConnectorID)") }
}

# SD1 — S'authentifier (UC01 / US01)
$d1 = Nouvelle-Sequence 'SD1 - S''authentifier (UC01)' 'US01 : connexion par e-mail et mot de passe ; mot de passe vérifié avec bcrypt.'
$u1 = Ligne-De-Vie $d1 'Utilisateur' 'Actor' 40
$c1 = Ligne-De-Vie $d1 ':CompteController' 'Sequence' 220
$s1 = Ligne-De-Vie $d1 ':CompteService' 'Sequence' 420
$b1 = Ligne-De-Vie $d1 ':BenaboDbContext' 'Sequence' 620
Message $d1 $u1 $c1 'Connexion(email, motDePasse)'
Message $d1 $c1 $s1 'AuthentifierAsync(email, motDePasse)'
Message $d1 $s1 $b1 'rechercher utilisateur par e-mail'
Message $d1 $b1 $s1 'utilisateur' -Retour
Message $d1 $s1 $s1 'BCrypt.Verify(motDePasse, motDePasseHache)'
Message $d1 $s1 $c1 'utilisateur | null' -Retour
Message $d1 $c1 $c1 '[utilisateur valide] SignInAsync(claims : id, nom, rôle)'
Message $d1 $c1 $u1 '[valide] redirection vers l''accueil du rôle / [sinon] « E-mail ou mot de passe incorrect »' -Retour

# SD2 — Ajouter une formation (UC07 / US04)
$d2 = Nouvelle-Sequence 'SD2 - Ajouter une formation (UC07)' 'US04 : contrôle RG1 (code unique, durée > 0, tarif >= 0).'
$u2 = Ligne-De-Vie $d2 'Responsable' 'Actor' 40
$c2 = Ligne-De-Vie $d2 ':FormationsController' 'Sequence' 220
$s2 = Ligne-De-Vie $d2 ':FormationService' 'Sequence' 420
$b2 = Ligne-De-Vie $d2 ':BenaboDbContext' 'Sequence' 620
Message $d2 $u2 $c2 'Creer(formation)'
Message $d2 $c2 $c2 '[Authorize(Roles = Responsable)] vérifier le rôle'
Message $d2 $c2 $s2 'AjouterAsync(formation)'
Message $d2 $s2 $s2 'Controler(formation) : RG1'
Message $d2 $s2 $b2 'existe(code) ?'
Message $d2 $b2 $s2 'vrai | faux' -Retour
Message $d2 $s2 $b2 '[code libre] ajouter(formation) ; SaveChanges()'
Message $d2 $s2 $c2 'Resultat (succès | erreurs)' -Retour
Message $d2 $c2 $u2 '[succès] détail de la formation / [erreur] « Ce code existe déjà »' -Retour

# SD3 — Traiter une demande d'inscription (UC10 / US13)
$d3 = Nouvelle-Sequence 'SD3 - Valider une demande d''inscription (UC10)' 'US13 : la capacité est revérifiée dans une transaction (RG4) ; le candidat est notifié (UC13).'
$u3 = Ligne-De-Vie $d3 'Responsable' 'Actor' 40
$c3 = Ligne-De-Vie $d3 ':InscriptionsController' 'Sequence' 220
$s3 = Ligne-De-Vie $d3 ':InscriptionService' 'Sequence' 420
$b3 = Ligne-De-Vie $d3 ':BenaboDbContext' 'Sequence' 620
$n3 = Ligne-De-Vie $d3 ':NotificationService' 'Sequence' 820
Message $d3 $u3 $c3 'Valider(idDemande, idSession)'
Message $d3 $c3 $s3 'ValiderAsync(idDemande, idSession)'
Message $d3 $s3 $b3 'BeginTransaction()'
Message $d3 $s3 $b3 'charger demande (EnAttente) et session'
Message $d3 $b3 $s3 'demande, session' -Retour
Message $d3 $s3 $s3 'placesDisponibles() : RG3'
Message $d3 $s3 $b3 '[place > 0] demande.etat = Validee ; demande.session = session ; Commit()'
Message $d3 $s3 $n3 'Notifier(candidat, « inscription validée »)'
Message $d3 $s3 $c3 'Resultat' -Retour
Message $d3 $c3 $u3 '[validée] confirmation / [session complète] proposer le refus « session complète »' -Retour

$r.BatchAppend = $false
$r.EnableUIUpdates = $true
$r.RefreshModelView(0)

if ($ExporterImages) {
    $pi = $r.GetProjectInterface()
    foreach ($d in @($dClasses, $d1, $d2, $d3)) {
        $nomFichier = ($d.Name -replace '[^A-Za-z0-9 _-]', '' -replace '\s+', '_') + '.png'
        $pi.PutDiagramImageToFile($d.DiagramGUID, (Join-Path $images $nomFichier), 1) | Out-Null
    }
}

$r.CloseFile()
$r.Exit()
[System.Runtime.InteropServices.Marshal]::ReleaseComObject($r) | Out-Null
Write-Output "Modèle généré : $fichier"
if ($ExporterImages) { Get-ChildItem $images | ForEach-Object { Write-Output " - $($_.Name)" } }
