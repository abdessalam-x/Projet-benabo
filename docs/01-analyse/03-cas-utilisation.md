# 3. Identification des cas d'utilisation

Les cas d'utilisation sont obtenus à partir des exigences fonctionnelles (§2.1) et de deux exigences non fonctionnelles qui imposent un comportement visible : `ENF-03` (accès selon le rôle → *S'authentifier*) et `ENF-05` (cohérence → *Vérifier les places disponibles*).

## 3.1 Acteurs

| Acteur | Type | Description |
|---|---|---|
| Visiteur | Principal | Personne non connectée : consulte le catalogue, crée un compte. |
| Candidat | Principal (spécialise Visiteur) | Dépose des demandes d'inscription et suit leur état. |
| Responsable du centre | Principal | Gère formations, sessions, formateurs et décide des inscriptions. |
| Formateur | Principal | Consulte ses sessions et leurs participants. |
| Service de messagerie | Secondaire (système) | Achemine les notifications par e-mail. |

## 3.2 Diagramme de cas d'utilisation

Source PlantUML : [`diagrammes/cas-utilisation.puml`](diagrammes/cas-utilisation.puml)

![Diagramme de cas d'utilisation](diagrammes/cas-utilisation.png)

## 3.3 Liste des cas d'utilisation et traçabilité

| UC | Cas d'utilisation | Acteur(s) | Exigences couvertes |
|---|---|---|---|
| UC01 | S'authentifier | Tous les utilisateurs inscrits | EF-04.1, ENF-03 |
| UC02 | Créer un compte candidat | Visiteur | EF-04.2, ENF-04 |
| UC03 | Consulter le catalogue des formations | Visiteur, Candidat | EF-01.3 |
| UC04 | Consulter le détail d'une formation (extend UC03) | Visiteur, Candidat | EF-01.3 |
| UC05 | Soumettre une demande d'inscription (include UC01) | Candidat | EF-02.1 |
| UC06 | Consulter l'état de sa demande (include UC01) | Candidat | EF-02.7, EF-02.6 |
| UC07 | Ajouter une formation | Responsable | EF-01.1 |
| UC08 | Modifier une formation | Responsable | EF-01.2 |
| UC09 | Consulter et suivre les demandes d'inscription | Responsable | EF-02.2 |
| UC10 | Traiter une demande d'inscription (include UC09, UC11, UC13) | Responsable | EF-02.4 |
| UC11 | Vérifier les places disponibles | (inclus) | EF-02.3, EF-03.5, ENF-05 |
| UC12 | Refuser la demande avec motif (extend UC10) | Responsable | EF-02.5 |
| UC13 | Notifier le candidat | Service de messagerie | EF-02.6 |
| UC14 | Créer une session (include UC16) | Responsable | EF-03.1 |
| UC15 | Modifier une session (extend UC16) | Responsable | EF-03.3 |
| UC16 | Affecter un formateur | Responsable | EF-03.2 |
| UC17 | Consulter les sessions | Responsable, Formateur | EF-03.3, EF-03.6 |
| UC18 | Consulter la liste des participants d'une session | Responsable, Formateur | EF-03.4, EF-03.6 |
| UC19 | Gérer les comptes formateurs | Responsable | EF-04.3 |

## 3.4 Descriptions textuelles des cas principaux

### UC05 — Soumettre une demande d'inscription

| Rubrique | Contenu |
|---|---|
| Acteur principal | Candidat |
| Préconditions | Le candidat est authentifié (UC01) ; la formation existe dans le catalogue. |
| Postconditions | Une demande à l'état *En attente* est enregistrée et visible par le responsable. |
| Scénario nominal | 1. Le candidat ouvre le détail d'une formation et clique sur « S'inscrire ». 2. Le système affiche le formulaire pré-rempli (nom, prénom, e-mail) et la formation choisie. 3. Le candidat confirme. 4. Le système vérifie qu'aucune demande active n'existe pour cette formation. 5. Le système enregistre la demande (*En attente*) et affiche une confirmation. |
| Alternatives | 4a. Une demande active existe déjà : le système affiche un message et n'enregistre rien. 2a. Champ manquant ou e-mail invalide : le système signale l'erreur, retour à 2. |

### UC10 — Traiter une demande d'inscription

| Rubrique | Contenu |
|---|---|
| Acteur principal | Responsable du centre |
| Préconditions | Le responsable est authentifié ; la demande est *En attente*. |
| Postconditions | La demande est *Validée* et rattachée à une session, ou *Refusée* avec un motif ; le candidat est notifié. |
| Scénario nominal | 1. Le responsable ouvre la liste des demandes en attente (UC09) et sélectionne une demande. 2. Le système affiche le candidat, la formation et les sessions ouvertes avec leurs places disponibles (UC11). 3. Le responsable vérifie les conditions et choisit une session. 4. Il clique sur « Valider ». 5. Le système revérifie la place dans une transaction, enregistre l'inscription, met à jour les places et notifie le candidat (UC13). |
| Alternatives | 3a. Conditions non remplies → UC12 : le responsable saisit un motif, la demande passe à *Refusée*, le candidat est notifié. 2a/5a. Aucune place disponible (session complète) : la validation est impossible, le système propose le refus avec le motif « session complète ». |

### UC14 — Créer une session

| Rubrique | Contenu |
|---|---|
| Acteur principal | Responsable du centre |
| Préconditions | La formation existe ; au moins un compte formateur existe. |
| Postconditions | Une session *Planifiée* est enregistrée avec un formateur ; le formateur est notifié. |
| Scénario nominal | 1. Le responsable choisit une formation et clique sur « Nouvelle session ». 2. Il saisit les dates de début et de fin et la capacité maximale. 3. Il affecte un formateur (UC16). 4. Le système contrôle la cohérence (date fin ≥ date début, capacité > 0, formateur sans chevauchement). 5. Le système enregistre la session et notifie le formateur. |
| Alternatives | 4a. Données incohérentes : le système indique les champs en erreur, retour à 2. |
