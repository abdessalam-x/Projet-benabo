# 4. Migration vers Scrum — équipe et organisation

## 4.1 Équipe Scrum

> Les noms sont à compléter. L'équipe compte 5 membres (le sujet autorise 4 à 6).

| Membre | Rôle Scrum | Responsabilités | Vote au Planning Poker |
|---|---|---|---|
| Membre 1 — *[Nom Prénom]* | **Product Owner** | Porte la vision produit, rédige et priorise le Product Backlog, accepte ou refuse les User Stories en Sprint Review. Joue le « client » (responsable du centre). | Non (clarifie les besoins) |
| Membre 2 — *[Nom Prénom]* | **Scrum Master** + Développeur | Anime les événements Scrum, protège l'équipe, lève les obstacles, tient le burndown. | Oui |
| Membre 3 — *[Nom Prénom]* | Développeur (back-end) | API, règles de gestion, base de données. | Oui |
| Membre 4 — *[Nom Prénom]* | Développeur (front-end) | Écrans, ergonomie, intégration. | Oui |
| Membre 5 — *[Nom Prénom]* | Développeur (full-stack / tests) | Tests, intégration continue, sécurité. | Oui |

## 4.2 Cadre de travail

| Élément | Choix |
|---|---|
| Durée d'un sprint | 2 semaines |
| Nombre de sprints | 3 (voir [03-sprints.md](03-sprints.md)) |
| Daily Scrum | Chaque séance de TP (15 min en début de séance) — journal dans [04-daily-scrum.md](04-daily-scrum.md) |
| Capacité de l'équipe | 4 développeurs × ~10 h/semaine × 2 semaines ≈ 80 h, dont ~20 % de marge → **≈ 64 h de tâches par sprint** |
| Vélocité visée | ≈ 23 points d'histoire par sprint |
| Unité d'estimation | Points d'histoire (suite de Fibonacci modifiée : 1, 2, 3, 5, 8, 13, 20) ; tâches en heures |
| Outil de suivi | GitHub Projects (tableau *À faire / En cours / En revue / Terminé*) + issues liées aux User Stories |

**Pile technique proposée** (aucune technologie n'est imposée par le cahier des charges — à confirmer par l'équipe) : API REST **Spring Boot** (Java), interface **React**, base **MySQL**, authentification JWT, e-mails via SMTP de test (Mailtrap). Les tâches techniques du découpage des sprints sont formulées par couche (base de données, API, interface, tests) et restent valables avec une autre pile.

## 4.3 Definition of Ready (DoR)

Une User Story peut entrer dans un sprint si :

- elle respecte le format *En tant que … je veux … afin de …* ;
- ses critères d'acceptation Given/When/Then sont rédigés et validés par le PO ;
- elle est estimée en Planning Poker et ne dépasse pas 8 points ;
- ses dépendances sont terminées ou planifiées dans le même sprint.

## 4.4 Definition of Done (DoD)

Une User Story est terminée si :

- le code est sur la branche principale via une pull request relue par un autre membre ;
- tous ses critères d'acceptation passent (test automatisé ou démonstration) ;
- les règles de gestion concernées ont des tests unitaires ;
- le contrôle d'accès par rôle est vérifié côté serveur (ENF-03) ;
- aucune donnée personnelle n'est exposée à un rôle non autorisé (ENF-04) ;
- la documentation (README, API) est à jour.

## 4.5 Des besoins au Product Backlog

| Analyse (étape 1) | Scrum (étape 2) |
|---|---|
| Processus BPMN P1, P2, P3 | Épopées (*epics*) E1 à E5 |
| Exigences fonctionnelles EF-xx | User Stories US01 à US21 |
| Règles de gestion RG1 à RG7 et ENF | Critères d'acceptation et Definition of Done |
| Cas d'utilisation UC01 à UC19 | Découpage fin des User Stories et scénarios de démonstration |

| Épopée | Contenu | Processus |
|---|---|---|
| E1 — Comptes et sécurité | Authentification, comptes, protection des données | Transverse |
| E2 — Catalogue | Ajout, modification, consultation des formations | P1 |
| E3 — Sessions | Création, affectation, consultation des sessions | P3 |
| E4 — Inscriptions | Dépôt, traitement et suivi des demandes | P2 |
| E5 — Pilotage | Tableau de bord du responsable | — |
