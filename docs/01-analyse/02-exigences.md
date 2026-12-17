# 2. Identification des exigences

Les exigences sont dérivées des processus métiers (§1) : chaque activité automatisable ou assistée donne au moins une exigence fonctionnelle ; les qualités attendues par le cahier des charges (navigateur Web, simplicité, rôles, cohérence, données personnelles) donnent les exigences non fonctionnelles.

## 2.1 Exigences fonctionnelles

| ID | Exigence | Source (processus / activité) | Priorité |
|---|---|---|---|
| **EF-01** | **Gérer le catalogue des formations** | P1 | |
| EF-01.1 | Le responsable peut ajouter une formation (code, intitulé, description, durée, tarif). | P1 — Saisir la nouvelle formation, A1, A2 | Haute |
| EF-01.2 | Le responsable peut modifier les informations d'une formation existante. | P1 — Modifier la formation | Haute |
| EF-01.3 | Le responsable et les candidats peuvent consulter le catalogue et le détail d'une formation. | P1 — Mettre à jour le catalogue ; P2 — Consulter le catalogue | Haute |
| **EF-02** | **Gérer les demandes d'inscription** | P2 | |
| EF-02.1 | Le candidat peut soumettre une demande d'inscription (nom, prénom, e-mail, formation choisie). | P2 — Remplir et soumettre, A3 | Haute |
| EF-02.2 | Le responsable peut consulter les demandes et suivre leur état (En attente, Validée, Refusée). | P2 — Examiner la demande | Haute |
| EF-02.3 | Le système vérifie la disponibilité des places dans une session de la formation demandée. | P2 — Rechercher une session, A4 | Haute |
| EF-02.4 | Le responsable peut valider une demande : l'inscription est enregistrée et rattachée à une session. | P2 — Valider l'inscription, A5 | Haute |
| EF-02.5 | Le responsable peut refuser une demande en indiquant obligatoirement un motif. | P2 — Refuser la demande, A6 | Haute |
| EF-02.6 | Le système informe le candidat de la décision et du motif de refus. | P2 — Notifier le candidat, A7 | Moyenne |
| EF-02.7 | Le candidat peut consulter l'état de sa propre demande. | P2 — Consulter l'état de sa demande | Haute |
| **EF-03** | **Planifier et suivre les sessions** | P3 | |
| EF-03.1 | Le responsable peut créer une session (formation, date de début, date de fin, capacité maximale). | P3 — Créer la session, A8 | Haute |
| EF-03.2 | Le responsable peut affecter un formateur à une session. | P3 — Affecter un formateur | Haute |
| EF-03.3 | Le responsable peut consulter et modifier les sessions planifiées. | P3 — Consulter / modifier | Moyenne |
| EF-03.4 | Le responsable peut consulter la liste des candidats inscrits à chaque session. | P3 — Consulter la liste des inscrits | Moyenne |
| EF-03.5 | Le système empêche toute inscription au-delà de la capacité maximale d'une session. | P2/P3 — A5, A10 | Haute |
| EF-03.6 | Le formateur peut consulter les sessions qui lui sont affectées et leurs participants. | P3 — couloir Formateur | Moyenne |
| **EF-04** | **Gérer les comptes et l'authentification** | Transverse | |
| EF-04.1 | Tout utilisateur peut s'authentifier et se déconnecter. | A11 | Haute |
| EF-04.2 | Un visiteur peut créer un compte candidat. | P2 (préalable au dépôt) | Haute |
| EF-04.3 | Le responsable peut créer et gérer les comptes des formateurs. | P3 (préalable à l'affectation) | Moyenne |

## 2.2 Exigences non fonctionnelles

| ID | Catégorie | Exigence | Critère de vérification |
|---|---|---|---|
| ENF-01 | Accessibilité | L'application est accessible depuis un navigateur Web récent (Chrome, Firefox, Edge), sur ordinateur et mobile (responsive). | Démonstration sur 2 navigateurs et un écran mobile |
| ENF-02 | Utilisabilité | Interface simple : toute tâche courante (déposer une demande, valider une demande, créer une session) est accessible en 3 clics maximum depuis l'accueil ; messages d'erreur explicites en français. | Inspection / test utilisateur |
| ENF-03 | Sécurité — contrôle d'accès | Les fonctionnalités dépendent du rôle (candidat, responsable, formateur) ; un accès non autorisé est refusé côté serveur, pas seulement masqué dans l'interface. | Tests d'accès par rôle |
| ENF-04 | Confidentialité | Protection des données personnelles des candidats : mots de passe hachés (bcrypt ou équivalent), communications en HTTPS, un candidat ne voit que ses propres données, formateur limité aux participants de ses sessions ; respect de la loi 09-08 (CNDP) sur les données personnelles. | Inspection du code et de la base, tests d'accès |
| ENF-05 | Intégrité / cohérence | Cohérence des données : code de formation unique, date de fin ≥ date de début, capacité jamais dépassée même en cas de validations simultanées (transaction), une seule demande active par candidat et formation. | Tests unitaires et d'intégration |
| ENF-06 | Performance | Temps de réponse inférieur à 2 s pour les pages courantes avec 50 utilisateurs simultanés. | Test de charge simple |
| ENF-07 | Maintenabilité | Architecture en couches (présentation, métier, données), code versionné sur GitHub, tests automatisés sur les règles de gestion. | Inspection du dépôt |

> Le cahier des charges n'impose aucune technologie : c'est une liberté de conception, pas une exigence.

## 2.3 Diagramme d'exigences

Le diagramme est rédigé en Mermaid (`requirementDiagram`, notation inspirée de SysML), rendu directement par GitHub. Les fichiers sources sont dans [`diagrammes/`](diagrammes/).

### Vue d'ensemble

![Diagramme d'exigences — vue d'ensemble](diagrammes/exigences-vue-ensemble.png)

Relations notables :

- `ENF-03` (accès selon le rôle) **dérive** l'exigence fonctionnelle `EF-04` (comptes et authentification) : sans identification, pas de contrôle par rôle.
- `ENF-05` (cohérence des données) **raffine** `EF-03` : le contrôle de capacité (`EF-03.5`) en est la traduction concrète.
- `EF-02.4` (valider une inscription) **dérive** `EF-03.5` (contrôle de capacité) et `EF-02.3` **trace** vers `EF-03.5`.

### Détail par groupe d'exigences fonctionnelles

| EF-01 Catalogue | EF-04 Comptes |
|---|---|
| ![EF-01](diagrammes/exigences-01-catalogue.png) | ![EF-04](diagrammes/exigences-04-comptes.png) |

| EF-02 Inscriptions | EF-03 Sessions |
|---|---|
| ![EF-02](diagrammes/exigences-02-inscriptions.png) | ![EF-03](diagrammes/exigences-03-sessions.png) |

## 2.4 Matrice de traçabilité processus → exigences

| Activité automatisable (§1.6) | Exigences |
|---|---|
| A1, A2 — Contrôler / enregistrer une formation | EF-01.1, EF-01.2, ENF-05 |
| A3 — Enregistrer une demande | EF-02.1, ENF-05 |
| A4 — Calculer les places disponibles | EF-02.3, EF-03.5 |
| A5 — Valider l'inscription | EF-02.4, EF-03.5, ENF-05 |
| A6 — Enregistrer le refus avec motif | EF-02.5 |
| A7 — Notifier le candidat | EF-02.6, EF-02.7 |
| A8, A9 — Contrôler / enregistrer une session | EF-03.1, EF-03.2, EF-03.3, ENF-05 |
| A10 — Contrôler la capacité | EF-03.5 |
| A11 — Restreindre selon le rôle | EF-04.1, ENF-03, ENF-04 |
