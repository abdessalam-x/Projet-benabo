# 5. Product Backlog

## 5.1 Vue d'ensemble priorisée

Classement par **valeur métier** (note 1–100 attribuée par le Product Owner) et catégorie **MoSCoW** (*Must / Should / Could / Won't*), ajusté selon les dépendances techniques (on ne peut pas valider une inscription avant de pouvoir créer une session). Estimation en points d'histoire par Planning Poker (§5.3).

| Rang | ID | User Story | Épopée | Exigences | MoSCoW | Valeur | Points | Sprint |
|---|---|---|---|---|---|---|---|---|
| 1 | US01 | S'authentifier | E1 | EF-04.1, ENF-03 | Must | 90 | 5 | 1 |
| 2 | US06 | Consulter le catalogue des formations | E2 | EF-01.3 | Must | 90 | 3 | 1 |
| 3 | US04 | Ajouter une formation | E2 | EF-01.1 | Must | 85 | 3 | 1 |
| 4 | US02 | Créer un compte candidat | E1 | EF-04.2 | Must | 70 | 3 | 1 |
| 5 | US05 | Modifier une formation | E2 | EF-01.2 | Must | 70 | 2 | 1 |
| 6 | US20 | Protéger les données personnelles | E1 | ENF-04, ENF-03 | Must | 70 | 5 | 1 |
| 7 | US07 | Consulter le détail d'une formation | E2 | EF-01.3 | Should | 60 | 2 | 1 |
| 8 | US11 | Soumettre une demande d'inscription | E4 | EF-02.1 | Must | 100 | 5 | 2 |
| 9 | US08 | Créer une session | E3 | EF-03.1 | Must | 85 | 5 | 2 |
| 10 | US12 | Consulter et filtrer les demandes | E4 | EF-02.2 | Must | 80 | 3 | 2 |
| 11 | US09 | Affecter un formateur à une session | E3 | EF-03.2 | Must | 75 | 2 | 2 |
| 12 | US15 | Consulter l'état de sa demande | E4 | EF-02.7 | Must | 75 | 2 | 2 |
| 13 | US10 | Consulter et modifier les sessions | E3 | EF-03.3 | Should | 55 | 3 | 2 |
| 14 | US03 | Gérer les comptes formateurs | E1 | EF-04.3 | Should | 50 | 3 | 2 |
| 15 | US13 | Valider une demande (contrôle de capacité) | E4 | EF-02.3, EF-02.4, EF-03.5 | Must | 95 | 8 | 3 |
| 16 | US14 | Refuser une demande avec motif | E4 | EF-02.5 | Must | 80 | 3 | 3 |
| 17 | US17 | Consulter les inscrits d'une session | E3 | EF-03.4 | Should | 60 | 2 | 3 |
| 18 | US18 | Formateur : consulter ses sessions | E3 | EF-03.6 | Should | 55 | 2 | 3 |
| 19 | US19 | Formateur : consulter les participants | E3 | EF-03.6 | Should | 50 | 2 | 3 |
| 20 | US16 | Être notifié de la décision par e-mail | E4 | EF-02.6 | Could | 40 | 5 | 3 |
| 21 | US21 | Tableau de bord du responsable | E5 | — | Could | 30 | 5 | Non planifiée |

**Total** : 73 points, dont 68 planifiés sur 3 sprints. US21 reste dans le backlog : elle ne répond à aucune exigence du cahier des charges et sera réalisée seulement s'il reste de la capacité.

> US11 (valeur 100) et US13 (valeur 95) sont les plus importantes pour le métier, mais elles dépendent du catalogue, des comptes et des sessions : elles arrivent donc aux sprints 2 et 3.

## 5.2 User Stories et critères d'acceptation

### E1 — Comptes et sécurité

#### US01 — S'authentifier (5 pts, Must)
**En tant qu'**utilisateur (candidat, responsable ou formateur), **je veux** me connecter avec mon e-mail et mon mot de passe **afin d'**accéder aux fonctionnalités de mon rôle.

```gherkin
Scenario: Connexion réussie
  Given un compte "responsable" existe avec l'e-mail "resp@centre.ma"
  When je saisis cet e-mail et le bon mot de passe puis je valide
  Then je suis redirigé vers l'accueil du responsable avec le menu de mon rôle

Scenario: Identifiants incorrects
  Given un compte existe avec l'e-mail "cand@mail.com"
  When je saisis un mot de passe erroné
  Then le message "E-mail ou mot de passe incorrect" s'affiche et je reste sur la page de connexion

Scenario: Accès refusé à une fonctionnalité d'un autre rôle
  Given je suis connecté en tant que candidat
  When j'appelle l'URL de création d'une formation
  Then le serveur répond "accès refusé" (403) et aucune donnée n'est modifiée
```

#### US02 — Créer un compte candidat (3 pts, Must)
**En tant que** visiteur, **je veux** créer un compte candidat **afin de** pouvoir déposer et suivre mes demandes d'inscription.

```gherkin
Scenario: Création de compte
  Given je suis sur la page "Créer un compte"
  When je saisis nom, prénom, un e-mail valide non utilisé et un mot de passe d'au moins 8 caractères
  Then mon compte candidat est créé et je suis connecté

Scenario: E-mail déjà utilisé
  Given un compte existe avec l'e-mail "cand@mail.com"
  When je crée un compte avec ce même e-mail
  Then le message "Cet e-mail est déjà utilisé" s'affiche et aucun compte n'est créé
```

#### US03 — Gérer les comptes formateurs (3 pts, Should)
**En tant que** responsable du centre, **je veux** créer, modifier et désactiver les comptes des formateurs **afin de** pouvoir leur affecter des sessions.

```gherkin
Scenario: Création d'un formateur
  Given je suis connecté en tant que responsable
  When je crée un formateur avec nom, prénom, e-mail et spécialité
  Then le formateur apparaît dans la liste et peut se connecter avec le rôle "formateur"

Scenario: Désactivation
  Given un formateur sans session à venir
  When je le désactive
  Then il ne peut plus se connecter et n'est plus proposé à l'affectation
```

#### US20 — Protéger les données personnelles (5 pts, Must)
**En tant que** candidat, **je veux** que mes données personnelles soient protégées **afin que** seules les personnes autorisées puissent les consulter.

```gherkin
Scenario: Mot de passe jamais stocké en clair
  Given un candidat vient de créer son compte
  When on consulte la table des utilisateurs
  Then le mot de passe est stocké sous forme de hachage (bcrypt) et non en clair

Scenario: Un candidat ne voit que ses propres demandes
  Given deux candidats A et B ont chacun une demande
  When A demande le détail de la demande de B
  Then le serveur répond "accès refusé" (403)

Scenario: Le formateur ne voit que les participants de ses sessions
  Given un formateur F n'est pas affecté à la session S
  When F demande la liste des participants de S
  Then le serveur répond "accès refusé" (403)
```

### E2 — Catalogue

#### US04 — Ajouter une formation (3 pts, Must)
**En tant que** responsable du centre, **je veux** ajouter une formation avec son code, son intitulé, sa description, sa durée et son tarif **afin de** l'offrir aux candidats.

```gherkin
Scenario: Ajout valide
  Given je suis connecté en tant que responsable
  When j'ajoute la formation "JAVA01", "Java avancé", une description, 40 heures et 3000 DH
  Then la formation est enregistrée et apparaît dans le catalogue

Scenario: Code déjà existant
  Given la formation "JAVA01" existe
  When j'ajoute une formation avec le code "JAVA01"
  Then le message "Ce code existe déjà" s'affiche et rien n'est enregistré

Scenario: Données invalides
  Given je suis sur le formulaire d'ajout
  When je saisis une durée de 0 ou un tarif négatif
  Then le champ en erreur est signalé et l'enregistrement est bloqué
```

#### US05 — Modifier une formation (2 pts, Must) — *story de référence du Planning Poker*
**En tant que** responsable du centre, **je veux** modifier les informations d'une formation **afin de** garder le catalogue exact.

```gherkin
Scenario: Modification du tarif
  Given la formation "JAVA01" a un tarif de 3000 DH
  When je modifie son tarif à 3500 DH et j'enregistre
  Then le catalogue affiche 3500 DH pour "JAVA01"

Scenario: Les règles de saisie restent appliquées
  Given je modifie la formation "JAVA01"
  When je vide son intitulé
  Then l'enregistrement est refusé avec le message "Intitulé obligatoire"
```

#### US06 — Consulter le catalogue (3 pts, Must)
**En tant que** candidat ou visiteur, **je veux** consulter la liste des formations proposées **afin de** choisir celle qui correspond à mes besoins.

```gherkin
Scenario: Affichage du catalogue
  Given 5 formations sont enregistrées
  When j'ouvre la page "Formations"
  Then je vois les 5 formations avec intitulé, durée et tarif, sans être connecté

Scenario: Recherche
  Given les formations "Java avancé" et "Python data"
  When je recherche "java"
  Then seule "Java avancé" est affichée
```

#### US07 — Consulter le détail d'une formation (2 pts, Should)
**En tant que** candidat, **je veux** voir le détail d'une formation et ses prochaines sessions **afin de** décider de m'inscrire.

```gherkin
Scenario: Détail avec sessions
  Given la formation "JAVA01" a une session planifiée avec 3 places restantes
  When j'ouvre le détail de "JAVA01"
  Then je vois code, intitulé, description, durée, tarif et la session avec ses dates et "3 places restantes"
```

### E3 — Sessions

#### US08 — Créer une session (5 pts, Must)
**En tant que** responsable du centre, **je veux** créer une session pour une formation avec ses dates et sa capacité maximale **afin d'**organiser la formation.

```gherkin
Scenario: Création valide
  Given la formation "JAVA01" existe
  When je crée une session du 01/03 au 15/03 avec 20 places
  Then la session est enregistrée à l'état "Planifiée" avec 20 places disponibles

Scenario: Dates incohérentes
  Given je crée une session
  When la date de fin est antérieure à la date de début
  Then le message "La date de fin doit être postérieure à la date de début" s'affiche et rien n'est enregistré

Scenario: Capacité invalide
  Given je crée une session
  When je saisis une capacité de 0
  Then l'enregistrement est refusé
```

#### US09 — Affecter un formateur (2 pts, Must)
**En tant que** responsable du centre, **je veux** affecter un formateur à une session **afin qu'**elle soit animée.

```gherkin
Scenario: Affectation
  Given la session S et le formateur F disponible sur ces dates
  When j'affecte F à S
  Then S affiche F comme formateur et S apparaît dans "Mes sessions" de F

Scenario: Chevauchement
  Given F anime déjà une session du 01/03 au 15/03
  When je l'affecte à une session du 10/03 au 20/03
  Then le message "Formateur déjà affecté sur cette période" s'affiche
```

#### US10 — Consulter et modifier les sessions (3 pts, Should)
**En tant que** responsable du centre, **je veux** consulter les sessions planifiées et modifier leurs informations **afin d'**ajuster la planification.

```gherkin
Scenario: Liste des sessions
  Given 3 sessions planifiées
  When j'ouvre la page "Sessions"
  Then je vois pour chacune la formation, les dates, le formateur et "inscrits / capacité"

Scenario: Réduire la capacité sous le nombre d'inscrits
  Given une session a 12 inscrits validés
  When je fixe sa capacité à 10
  Then la modification est refusée avec le message "Capacité inférieure au nombre d'inscrits"
```

#### US17 — Consulter les inscrits d'une session (2 pts, Should)
**En tant que** responsable du centre, **je veux** voir la liste des candidats inscrits à une session **afin de** vérifier son remplissage.

```gherkin
Scenario: Liste des inscrits
  Given la session S a 4 inscriptions validées et 2 demandes refusées
  When j'ouvre la liste des inscrits de S
  Then je vois les 4 candidats validés (nom, prénom, e-mail) et pas les refusés
```

#### US18 — Formateur : consulter ses sessions (2 pts, Should)
**En tant que** formateur, **je veux** consulter les sessions qui me sont affectées **afin de** préparer mes interventions.

```gherkin
Scenario: Mes sessions
  Given je suis affecté aux sessions S1 et S2, et S3 est affectée à un autre formateur
  When j'ouvre "Mes sessions"
  Then je vois S1 et S2 avec formation et dates, et pas S3
```

#### US19 — Formateur : consulter les participants (2 pts, Should)
**En tant que** formateur, **je veux** consulter la liste des participants inscrits à mes sessions **afin de** connaître mon public.

```gherkin
Scenario: Participants de ma session
  Given je suis affecté à la session S qui a 4 inscrits validés
  When j'ouvre les participants de S
  Then je vois les 4 participants (nom, prénom, e-mail)
```

### E4 — Inscriptions

#### US11 — Soumettre une demande d'inscription (5 pts, Must)
**En tant que** candidat, **je veux** soumettre une demande d'inscription à une formation **afin d'**y participer.

```gherkin
Scenario: Dépôt d'une demande
  Given je suis connecté en tant que candidat et la formation "JAVA01" existe
  When je clique sur "S'inscrire" sur "JAVA01" et je confirme mes nom, prénom et e-mail
  Then une demande "En attente" est enregistrée et un message de confirmation s'affiche

Scenario: Demande en double
  Given j'ai déjà une demande "En attente" pour "JAVA01"
  When je soumets une nouvelle demande pour "JAVA01"
  Then le message "Vous avez déjà une demande en cours pour cette formation" s'affiche

Scenario: Visiteur non connecté
  Given je ne suis pas connecté
  When je clique sur "S'inscrire"
  Then je suis redirigé vers la page de connexion
```

#### US12 — Consulter et filtrer les demandes (3 pts, Must)
**En tant que** responsable du centre, **je veux** consulter les demandes d'inscription et les filtrer par état et par formation **afin de** suivre leur traitement.

```gherkin
Scenario: Filtre par état
  Given 3 demandes "En attente" et 2 "Validée"
  When je filtre sur "En attente"
  Then seules les 3 demandes en attente sont affichées, de la plus ancienne à la plus récente
```

#### US13 — Valider une demande avec contrôle de capacité (8 pts, Must)
**En tant que** responsable du centre, **je veux** valider une demande en l'affectant à une session qui a des places **afin d'**inscrire le candidat sans dépasser la capacité.

```gherkin
Scenario: Validation avec place disponible
  Given une demande "En attente" pour "JAVA01" et une session S de "JAVA01" avec 2 places restantes
  When je valide la demande sur S
  Then la demande passe à "Validée", elle est rattachée à S et S affiche 1 place restante

Scenario: Session complète
  Given la session S a 0 place restante
  When je tente de valider une demande sur S
  Then la validation est refusée avec le message "Session complète" et la demande reste "En attente"

Scenario: Validations simultanées sur la dernière place
  Given la session S a 1 place restante et deux demandes en attente
  When deux validations sur S sont envoyées en même temps
  Then une seule réussit, l'autre reçoit "Session complète", et S n'a jamais plus d'inscrits que sa capacité
```

#### US14 — Refuser une demande avec motif (3 pts, Must)
**En tant que** responsable du centre, **je veux** refuser une demande en indiquant le motif **afin que** le candidat comprenne la décision.

```gherkin
Scenario: Refus motivé
  Given une demande "En attente"
  When je la refuse avec le motif "Prérequis non satisfaits"
  Then la demande passe à "Refusée" avec ce motif

Scenario: Motif obligatoire
  Given une demande "En attente"
  When je la refuse sans saisir de motif
  Then le refus est bloqué avec le message "Le motif est obligatoire"
```

#### US15 — Consulter l'état de sa demande (2 pts, Must)
**En tant que** candidat, **je veux** consulter l'état de mes demandes **afin de** savoir si je suis inscrit.

```gherkin
Scenario: Suivi des demandes
  Given j'ai une demande "En attente" pour "JAVA01" et une demande "Refusée" pour "PY01" avec le motif "Session complète"
  When j'ouvre "Mes demandes"
  Then je vois les deux demandes avec leur état, et le motif pour la demande refusée
```

#### US16 — Être notifié de la décision par e-mail (5 pts, Could)
**En tant que** candidat, **je veux** recevoir un e-mail lorsque ma demande est validée ou refusée **afin d'**être informé sans me connecter.

```gherkin
Scenario: E-mail de validation
  Given ma demande pour "JAVA01" est en attente
  When le responsable la valide sur la session S
  Then je reçois un e-mail indiquant la formation et les dates de S

Scenario: E-mail de refus
  Given ma demande est en attente
  When le responsable la refuse avec un motif
  Then je reçois un e-mail contenant ce motif

Scenario: Panne du serveur de messagerie
  Given le serveur SMTP est indisponible
  When une décision est enregistrée
  Then la décision reste enregistrée et l'échec d'envoi est journalisé
```

### E5 — Pilotage

#### US21 — Tableau de bord du responsable (5 pts, Could)
**En tant que** responsable du centre, **je veux** un tableau de bord (demandes en attente, taux de remplissage des sessions) **afin de** piloter l'activité d'un coup d'œil.

```gherkin
Scenario: Indicateurs
  Given 4 demandes en attente et une session remplie à 75 %
  When j'ouvre le tableau de bord
  Then je vois "4 demandes en attente" et le taux de remplissage 75 % de la session
```

## 5.3 Estimation par Planning Poker

**Déroulement.** Le PO lit la User Story et ses critères ; chaque développeur choisit une carte en secret (1, 2, 3, 5, 8, 13, 20, ?, ☕) ; les cartes sont retournées en même temps. Si les votes divergent, les auteurs du vote le plus bas et du plus haut expliquent leur raisonnement, puis on revote. On s'arrête au consensus ou, après 3 tours, sur la valeur majoritaire. **Référence** : US05 *Modifier une formation* = 2 points (un formulaire, une règle de validation, un test).

Votants : M2 (Scrum Master), M3, M4, M5. Le PO (M1) répond aux questions mais ne vote pas.

| US | Tour 1 (M2 / M3 / M4 / M5) | Discussion | Tour 2 | Estimation |
|---|---|---|---|---|
| US01 | 3 / 5 / 5 / 8 | Contrôle d'accès par rôle à faire côté serveur (M5) vs simple formulaire (M2) | 5 / 5 / 5 / 5 | **5** |
| US02 | 3 / 3 / 2 / 3 | — | — | **3** |
| US03 | 3 / 2 / 3 / 3 | — | — | **3** |
| US04 | 2 / 3 / 3 / 5 | Unicité du code + validations des champs | 3 / 3 / 3 / 3 | **3** |
| US05 | 2 / 2 / 2 / 2 | Story de référence | — | **2** |
| US06 | 2 / 3 / 3 / 3 | Recherche par mot-clé ajoutée | — | **3** |
| US07 | 2 / 2 / 1 / 2 | — | — | **2** |
| US08 | 5 / 3 / 5 / 8 | Règles de dates et de capacité, calendrier | 5 / 5 / 5 / 5 | **5** |
| US09 | 2 / 3 / 2 / 2 | — | — | **2** |
| US10 | 3 / 3 / 5 / 3 | — | 3 / 3 / 3 / 3 | **3** |
| US11 | 3 / 5 / 5 / 5 | Règle « une demande active par formation » | — | **5** |
| US12 | 3 / 2 / 3 / 3 | — | — | **3** |
| US13 | 5 / 8 / 13 / 8 | M4 : concurrence sur la dernière place ; M2 : simple changement d'état. Accord : verrou transactionnel + test de concurrence | 8 / 8 / 8 / 13 → 8 / 8 / 8 / 8 (tour 3) | **8** |
| US14 | 2 / 3 / 3 / 3 | — | — | **3** |
| US15 | 2 / 2 / 2 / 3 | — | — | **2** |
| US16 | 3 / 5 / 8 / 5 | Configuration SMTP inconnue de l'équipe | 5 / 5 / 5 / 5 | **5** |
| US17 | 2 / 2 / 2 / 1 | — | — | **2** |
| US18 | 2 / 1 / 2 / 2 | — | — | **2** |
| US19 | 2 / 2 / 2 / 2 | — | — | **2** |
| US20 | 5 / 3 / 8 / 5 | Hachage + HTTPS + règles d'appartenance sur toutes les routes | 5 / 5 / 5 / 5 | **5** |
| US21 | 5 / 5 / 3 / 5 | — | — | **5** |

> Les votes ci-dessus constituent l'estimation initiale proposée ; l'équipe les remplace par ses votes réels lors de la séance de Planning Poker.
