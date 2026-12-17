# 3. Conception

Le modèle UML de conception est dans le projet Enterprise Architect [`ea/Benabo.eapx`](ea/Benabo.eapx). Il est produit par le script [`ea/generer-modele-ea.ps1`](ea/generer-modele-ea.ps1) via l'API d'automatisation d'EA, ce qui permet de le régénérer à l'identique.

| Paquetage EA | Diagramme |
|---|---|
| Conception - Modèle du domaine | Diagramme de classes - Domaine |
| Conception - Interactions | SD1 - S'authentifier (UC01) |
| | SD2 - Ajouter une formation (UC07) |
| | SD3 - Valider une demande d'inscription (UC10) |

Les mêmes diagrammes sont repris ci-dessous en Mermaid (rendus directement par GitHub).

```powershell
# Régénérer le modèle EA (EA est une application 32 bits)
C:\Windows\SysWOW64\WindowsPowerShell\v1.0\powershell.exe -ExecutionPolicy Bypass -File docs\03-conception\ea\generer-modele-ea.ps1
# Avec une licence EA active, ajouter -ExporterImages pour exporter les PNG dans ea\images
```

## 3.1 Diagramme de classes — modèle du domaine

Le modèle découle des *data objects* de l'analyse (§1.7). Choix de conception :

- un seul type `Utilisateur` porte un `Role` (candidat, responsable, formateur) : les trois rôles partagent les mêmes données et ne diffèrent que par leurs droits (RG7) ;
- l'**inscription** est une `DemandeInscription` à l'état `Validee` rattachée à une `Session` : l'historique complet reste dans une seule entité ;
- les places disponibles sont **calculées** (RG3), jamais stockées, pour qu'elles ne puissent pas devenir incohérentes.

```mermaid
classDiagram
    direction LR
    class Utilisateur {
        -int id
        -string nom
        -string prenom
        -string email
        -string motDePasseHache
        -Role role
        -string specialite
        -bool actif
        -DateTime dateConsentement
        +nomComplet() string
    }
    class Formation {
        -int id
        -string code
        -string intitule
        -string description
        -int dureeHeures
        -decimal tarif
    }
    class Session {
        -int id
        -DateTime dateDebut
        -DateTime dateFin
        -int capaciteMax
        -EtatSession etat
        +placesDisponibles() int
    }
    class DemandeInscription {
        -int id
        -DateTime dateDepot
        -EtatDemande etat
        -string motifRefus
        -DateTime dateDecision
        +valider(session: Session) void
        +refuser(motif: string) void
    }
    class Notification {
        -int id
        -string objet
        -string message
        -DateTime dateEnvoi
        -bool lue
    }
    class Role {
        <<enumeration>>
        Candidat
        Responsable
        Formateur
    }
    class EtatSession {
        <<enumeration>>
        Planifiee
        Complete
        Terminee
    }
    class EtatDemande {
        <<enumeration>>
        EnAttente
        Validee
        Refusee
    }
    Formation "1" -- "0..*" Session : est programmée en
    Utilisateur "0..1" -- "0..*" Session : anime
    Utilisateur "1" -- "0..*" DemandeInscription : dépose
    DemandeInscription "0..*" --> "1" Formation : porte sur
    DemandeInscription "0..*" --> "0..1" Session : affectée à
    Utilisateur "1" -- "0..*" Notification : reçoit
    Utilisateur ..> Role
    Session ..> EtatSession
    DemandeInscription ..> EtatDemande
```

## 3.2 Diagrammes de séquence

Les lignes de vie correspondent aux couches de l'application : contrôleur (présentation), service (règles de gestion), `BenaboDbContext` (données).

### SD1 — S'authentifier (UC01, US01)

```mermaid
sequenceDiagram
    actor U as Utilisateur
    participant C as :CompteController
    participant S as :CompteService
    participant B as :BenaboDbContext
    U->>C: Connexion(email, motDePasse)
    C->>S: AuthentifierAsync(email, motDePasse)
    S->>B: rechercher utilisateur par e-mail
    B-->>S: utilisateur
    S->>S: BCrypt.Verify(motDePasse, motDePasseHache)
    S-->>C: utilisateur | null
    alt identifiants valides
        C->>C: SignInAsync(claims : id, nom, rôle)
        C-->>U: redirection vers l'accueil du rôle
    else identifiants incorrects
        C-->>U: « E-mail ou mot de passe incorrect »
    end
```

### SD2 — Ajouter une formation (UC07, US04)

```mermaid
sequenceDiagram
    actor R as Responsable
    participant C as :FormationsController
    participant S as :FormationService
    participant B as :BenaboDbContext
    R->>C: Creer(formation)
    C->>C: [Authorize(Roles = Responsable)] vérifier le rôle
    C->>S: AjouterAsync(formation)
    S->>S: Controler(formation) : RG1
    S->>B: existe(code) ?
    B-->>S: vrai | faux
    alt code libre
        S->>B: ajouter(formation) ; SaveChanges()
        S-->>C: Resultat (succès)
        C-->>R: détail de la formation
    else code déjà utilisé
        S-->>C: Resultat (erreur Code)
        C-->>R: « Ce code existe déjà »
    end
```

### SD3 — Valider une demande d'inscription (UC10, US13)

```mermaid
sequenceDiagram
    actor R as Responsable
    participant C as :InscriptionsController
    participant S as :InscriptionService
    participant B as :BenaboDbContext
    participant N as :NotificationService
    R->>C: Valider(idDemande, idSession)
    C->>S: ValiderAsync(idDemande, idSession)
    S->>B: BeginTransaction()
    S->>B: charger demande (EnAttente) et session
    B-->>S: demande, session
    S->>S: placesDisponibles() : RG3
    alt place disponible
        S->>B: demande.etat = Validee ; demande.session = session ; Commit()
        S->>N: Notifier(candidat, « inscription validée »)
        S-->>C: Resultat (succès)
        C-->>R: confirmation
    else session complète
        S->>B: Rollback()
        S-->>C: Resultat (session complète)
        C-->>R: proposer le refus « session complète »
    end
```

> SD3 décrit la conception du sprint 3 (US13) : `InscriptionsController`, `InscriptionService` et `NotificationService` ne sont pas encore codés.
