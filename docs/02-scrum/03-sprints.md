# 6. Découpage en sprints

Le Product Backlog (68 points planifiés) est découpé en **3 sprints de 2 semaines**, chacun livrant un incrément utilisable qui correspond à un morceau des processus métiers.

| Sprint | Objectif (Sprint Goal) | Processus couvert | User Stories | Points | Effort (h) |
|---|---|---|---|---|---|
| **Sprint 1** | « Un visiteur consulte le catalogue ; le responsable le gère ; chacun se connecte en sécurité. » | P1 + socle sécurité | US01, US02, US04, US05, US06, US07, US20 | 23 | 63 |
| **Sprint 2** | « Le responsable planifie les sessions et un candidat dépose une demande qu'il peut suivre. » | P3 (planification) + début de P2 | US03, US08, US09, US10, US11, US12, US15 | 23 | 56 |
| **Sprint 3** | « Le responsable traite les demandes sans jamais dépasser la capacité ; formateurs et candidats sont informés. » | Fin de P2 + suivi P3 | US13, US14, US16, US17, US18, US19 | 22 | 55 |

```mermaid
gantt
    title Planning prévisionnel (dates à ajuster au calendrier des TP)
    dateFormat  YYYY-MM-DD
    axisFormat  %d/%m
    section Sprint 1
    Socle, sécurité, catalogue          :s1, 2027-01-04, 14d
    section Sprint 2
    Sessions et dépôt des demandes      :s2, after s1, 14d
    section Sprint 3
    Traitement des inscriptions, suivi  :s3, after s2, 14d
    section Livraison
    Rapport technique et soutenance     :milestone, after s3, 0d
```

Légende des tâches : **BD** = base de données, **API** = back-end, **IHM** = interface, **TEST** = tests, **OPS** = intégration / déploiement. Les responsables indiqués (M2 à M5) sont une proposition ; l'équipe s'auto-organise pendant le sprint.

---

## Sprint 1 — Socle, sécurité et catalogue

### Sprint Planning

- **Objectif** : un visiteur consulte le catalogue ; le responsable ajoute et modifie des formations ; chaque utilisateur se connecte et n'accède qu'aux fonctions de son rôle.
- **Capacité** : ≈ 64 h. **Engagement** : 23 points, 63 h.
- **Sélection** : les User Stories les mieux classées sans dépendance (rang 1 à 7) ; US20 est prise dès le sprint 1 car la protection des données doit être intégrée dès le départ.

### Tâches techniques

| US | Tâche | Type | Effort | Resp. |
|---|---|---|---|---|
| — | Initialiser le dépôt, la structure en couches et les conventions (branches, PR) | OPS | 3 h | M2 |
| — | Mettre en place la base de données et le script de données de test | BD | 2 h | M3 |
| — | Configurer l'intégration continue (build + tests sur chaque PR) | OPS | 3 h | M5 |
| US01 | Table `utilisateur` avec rôle (CANDIDAT, RESPONSABLE, FORMATEUR) | BD | 2 h | M3 |
| US01 | API connexion / déconnexion (JWT) | API | 4 h | M3 |
| US01 | Filtre de contrôle d'accès par rôle sur les routes | API | 3 h | M5 |
| US01 | Page de connexion et menu selon le rôle | IHM | 3 h | M4 |
| US01 | Tests : connexion, mauvais mot de passe, accès refusé (403) | TEST | 2 h | M5 |
| US02 | API création de compte candidat (e-mail unique, mot de passe ≥ 8) | API | 3 h | M3 |
| US02 | Formulaire « Créer un compte » | IHM | 2 h | M4 |
| US02 | Tests de création et d'e-mail déjà utilisé | TEST | 1 h | M5 |
| US20 | Hachage bcrypt des mots de passe | API | 1 h | M3 |
| US20 | Règles d'appartenance (candidat → ses demandes, formateur → ses sessions) | API | 3 h | M5 |
| US20 | Configuration HTTPS | OPS | 2 h | M2 |
| US20 | Page « Données personnelles » et consentement lors de la création de compte | IHM | 2 h | M4 |
| US20 | Revue de sécurité (routes, données exposées) | TEST | 2 h | M2 |
| US04 | Table `formation` (code unique, contraintes) | BD | 1 h | M3 |
| US04 | API ajout d'une formation et validations RG1 | API | 3 h | M3 |
| US04 | Formulaire d'ajout avec messages d'erreur | IHM | 3 h | M4 |
| US04 | Tests : ajout valide, code en double, durée ou tarif invalides | TEST | 2 h | M5 |
| US05 | API modification d'une formation | API | 2 h | M3 |
| US05 | Formulaire de modification pré-rempli | IHM | 2 h | M4 |
| US05 | Tests de modification | TEST | 1 h | M5 |
| US06 | API liste des formations avec recherche | API | 2 h | M2 |
| US06 | Page catalogue (cartes, recherche) | IHM | 4 h | M4 |
| US06 | Tests du catalogue | TEST | 1 h | M2 |
| US07 | API détail d'une formation avec ses sessions ouvertes | API | 1 h | M2 |
| US07 | Page détail d'une formation | IHM | 2 h | M4 |
| US07 | Test du détail | TEST | 1 h | M2 |
| | **Total** | | **63 h** | |

### Sprint Review — incrément présenté

**Démonstration prévue au PO :**

1. Un visiteur ouvre le catalogue, recherche « java » et consulte le détail d'une formation (US06, US07).
2. Il crée un compte candidat, puis se connecte (US02, US01).
3. Le responsable se connecte, ajoute la formation « JAVA01 », tente d'ajouter le même code (refus), puis modifie son tarif (US04, US05).
4. Le candidat tente d'ouvrir la page d'ajout de formation : accès refusé (US01, US20).
5. Vérification en base que le mot de passe est haché (US20).

| US | Acceptée par le PO ? | Remarques |
|---|---|---|
| US01 | *à compléter* | |
| US02 | *à compléter* | |
| US04 | *à compléter* | |
| US05 | *à compléter* | |
| US06 | *à compléter* | |
| US07 | *à compléter* | |
| US20 | *à compléter* | |

- **Points réalisés** : *… / 23* — **Vélocité** : *…*
- **Retours du PO / nouvelles entrées dans le backlog** : *…*

---

## Sprint 2 — Sessions et dépôt des demandes

### Sprint Planning

- **Objectif** : le responsable crée des sessions et y affecte des formateurs ; un candidat dépose une demande et suit son état ; le responsable voit les demandes à traiter.
- **Capacité** : ≈ 64 h. **Engagement** : 23 points, 56 h (marge pour les corrections issues de la review du sprint 1).
- **Sélection** : US08 et US09 (indispensables pour US13), US03 (préalable à US09), US11, US12 et US15 (premier morceau du processus d'inscription), US10.

### Tâches techniques

| US | Tâche | Type | Effort | Resp. |
|---|---|---|---|---|
| US03 | API gestion des comptes formateurs (création, modification, désactivation) | API | 3 h | M3 |
| US03 | Écrans liste et formulaire des formateurs | IHM | 3 h | M4 |
| US03 | Tests de création et de désactivation | TEST | 1 h | M5 |
| US08 | Table `session` (formation, dates, capacité, formateur, état) | BD | 1 h | M3 |
| US08 | API création d'une session et contrôles RG6 (dates, capacité) | API | 4 h | M3 |
| US08 | Formulaire de session avec sélecteur de dates | IHM | 4 h | M4 |
| US08 | Tests : dates incohérentes, capacité nulle | TEST | 2 h | M5 |
| US09 | API affectation d'un formateur avec contrôle de chevauchement | API | 2 h | M2 |
| US09 | Sélecteur de formateurs disponibles | IHM | 1 h | M4 |
| US09 | Test de chevauchement | TEST | 1 h | M2 |
| US10 | API liste et modification des sessions (capacité ≥ inscrits) | API | 2 h | M2 |
| US10 | Page des sessions (inscrits / capacité) et édition | IHM | 4 h | M4 |
| US10 | Tests de modification | TEST | 1 h | M2 |
| US11 | Table `demande_inscription` (état, motif, dates) | BD | 1 h | M3 |
| US11 | API dépôt de demande et règle RG2 (pas de doublon actif) | API | 3 h | M3 |
| US11 | Bouton « S'inscrire » et écran de confirmation | IHM | 3 h | M4 |
| US11 | Tests : dépôt, doublon, visiteur non connecté | TEST | 2 h | M5 |
| US12 | API liste des demandes filtrée par état et formation | API | 2 h | M5 |
| US12 | Tableau des demandes avec filtres | IHM | 3 h | M5 |
| US12 | Tests des filtres | TEST | 1 h | M5 |
| US15 | API « Mes demandes » (limitée au candidat connecté) | API | 1 h | M2 |
| US15 | Page « Mes demandes » avec état et motif | IHM | 2 h | M2 |
| US15 | Test d'accès aux seules demandes du candidat | TEST | 1 h | M2 |
| — | Corrections issues de la Sprint Review 1 | — | 4 h | Équipe |
| — | Mise à jour de la documentation API et du README | OPS | 4 h | M2 |
| | **Total** | | **56 h** | |

### Sprint Review — incrément présenté

**Démonstration prévue au PO :**

1. Le responsable crée un formateur, puis une session de « JAVA01 » avec 2 places ; il tente une date de fin antérieure (refus) (US03, US08).
2. Il affecte le formateur ; une seconde affectation qui chevauche est refusée (US09).
3. Il consulte la liste des sessions et tente de réduire la capacité sous le nombre d'inscrits (US10).
4. Un candidat dépose une demande pour « JAVA01 » ; un second dépôt est refusé (US11).
5. Le candidat voit sa demande « En attente » ; le responsable la voit dans le filtre « En attente » (US15, US12).

| US | Acceptée par le PO ? | Remarques |
|---|---|---|
| US03 | *à compléter* | |
| US08 | *à compléter* | |
| US09 | *à compléter* | |
| US10 | *à compléter* | |
| US11 | *à compléter* | |
| US12 | *à compléter* | |
| US15 | *à compléter* | |

- **Points réalisés** : *… / 23* — **Vélocité moyenne** : *…*
- **Retours du PO / nouvelles entrées dans le backlog** : *…*

---

## Sprint 3 — Traitement des inscriptions et suivi

### Sprint Planning

- **Objectif** : le responsable valide ou refuse les demandes sans jamais dépasser la capacité ; le candidat est notifié ; formateurs et responsable consultent les participants.
- **Capacité** : ≈ 64 h. **Engagement** : 22 points, 55 h.
- **Sélection** : US13 et US14 (cœur du processus P2), US17, US18, US19 (suivi P3), US16 (*Could*, réalisée en dernier ; elle sera retirée du sprint si le temps manque). US21 reste dans le backlog.

### Tâches techniques

| US | Tâche | Type | Effort | Resp. |
|---|---|---|---|---|
| US13 | Service de calcul des places disponibles (RG3) | API | 3 h | M3 |
| US13 | API de validation transactionnelle avec verrou sur la session (RG4) | API | 5 h | M3 |
| US13 | Écran de traitement : candidat, sessions ouvertes et places restantes | IHM | 4 h | M4 |
| US13 | Tests unitaires RG3 / RG4 et test de validations simultanées | TEST | 4 h | M5 |
| US14 | API refus avec motif obligatoire (RG5) | API | 2 h | M3 |
| US14 | Fenêtre de saisie du motif | IHM | 2 h | M4 |
| US14 | Tests du refus | TEST | 1 h | M5 |
| US17 | API liste des inscrits validés d'une session | API | 1 h | M2 |
| US17 | Page des inscrits d'une session | IHM | 2 h | M2 |
| US17 | Test de la liste des inscrits | TEST | 1 h | M2 |
| US18 | API « Mes sessions » du formateur connecté | API | 1 h | M5 |
| US18 | Page « Mes sessions » | IHM | 2 h | M4 |
| US18 | Test : le formateur ne voit que ses sessions | TEST | 1 h | M5 |
| US19 | API participants avec contrôle d'appartenance | API | 1 h | M5 |
| US19 | Page des participants | IHM | 2 h | M4 |
| US19 | Test d'accès refusé hors de ses sessions | TEST | 1 h | M5 |
| US16 | Service d'envoi d'e-mails (SMTP de test) | API | 3 h | M2 |
| US16 | Modèles d'e-mails : validation, refus, affectation du formateur | IHM | 2 h | M2 |
| US16 | Déclenchement à la décision et journalisation des échecs | API | 2 h | M3 |
| US16 | Tests d'envoi (serveur SMTP simulé) | TEST | 2 h | M5 |
| — | Test de charge simple (ENF-06 : 50 utilisateurs, < 2 s) | TEST | 3 h | M5 |
| — | Recette complète des processus P1, P2, P3 et corrections | TEST | 6 h | Équipe |
| — | Préparation de la démonstration finale et du rapport | — | 4 h | M1, M2 |
| | **Total** | | **55 h** | |

### Sprint Review — incrément présenté

**Démonstration prévue au PO (processus P2 de bout en bout) :**

1. Deux candidats déposent une demande pour la session à 1 place restante.
2. Le responsable valide la première : la session passe à 0 place ; la validation de la seconde est refusée (« Session complète ») (US13).
3. Il refuse la seconde avec le motif « Session complète » (US14).
4. Les deux candidats reçoivent un e-mail et voient l'état et le motif dans « Mes demandes » (US16, US15).
5. Le responsable consulte les inscrits de la session ; le formateur consulte « Mes sessions » et ses participants, mais pas ceux d'une autre session (US17, US18, US19).

| US | Acceptée par le PO ? | Remarques |
|---|---|---|
| US13 | *à compléter* | |
| US14 | *à compléter* | |
| US16 | *à compléter* | |
| US17 | *à compléter* | |
| US18 | *à compléter* | |
| US19 | *à compléter* | |

- **Points réalisés** : *… / 22* — **Vélocité moyenne sur le projet** : *…*
- **Bilan produit** : toutes les exigences EF-01 à EF-04 sont couvertes si les User Stories planifiées sont acceptées (voir la traçabilité dans [02-product-backlog.md](02-product-backlog.md)).

---

## Suivi de l'avancement (burndown)

À remplir à chaque Daily Scrum (séance de TP) : heures de tâches restantes.

| Séance | Sprint 1 (63 h) | Sprint 2 (56 h) | Sprint 3 (55 h) |
|---|---|---|---|
| Début | 63 | 56 | 55 |
| TP 1 | | | |
| TP 2 | | | |
| TP 3 | | | |
| TP 4 | | | |
| Fin | 0 (idéal) | 0 (idéal) | 0 (idéal) |
