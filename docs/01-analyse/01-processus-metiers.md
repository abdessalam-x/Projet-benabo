# 1. Étude des processus métiers

> Projet : **Gestion d'un centre de formations** — Master 1 ISI, module Génie Logiciel (Pr. A. Benabbou).
> Source : cahier des charges fourni (TP1).

## 1.1 Contexte et acteurs

Un centre de formation spécialisé en informatique souhaite informatiser la gestion de ses **formations**, des **inscriptions** et des **sessions**. L'analyse du cahier des charges fait apparaître trois acteurs humains et un acteur système :

| Acteur | Rôle dans les processus |
|---|---|
| **Candidat** | Consulte le catalogue, soumet une demande d'inscription, consulte l'état de sa demande. |
| **Responsable du centre** | Gère le catalogue, crée et modifie les sessions, affecte les formateurs, examine et décide des demandes d'inscription. |
| **Formateur** | Consulte les sessions qui lui sont affectées et la liste des participants inscrits. |
| **Application Web** (à construire) | Exécute les activités automatisables : contrôles, enregistrements, calcul des places, notifications. |

## 1.2 Cartographie des processus

Trois processus métiers principaux ont été identifiés. Ils s'enchaînent : le catalogue alimente la planification des sessions, et les sessions conditionnent l'acceptation des inscriptions.

```mermaid
flowchart LR
    P1["P1 — Gestion du catalogue<br/>des formations"] --> P3["P3 — Planification des sessions<br/>et suivi des participants"]
    P1 --> P2["P2 — Inscription d'un candidat<br/>à une formation"]
    P3 -- "places disponibles" --> P2
    P2 -- "inscriptions validées" --> P3
```

| Processus | Déclencheur | Résultat attendu | Acteurs |
|---|---|---|---|
| **P1 — Gestion du catalogue** | Besoin d'ajouter ou de modifier une formation | Catalogue à jour et consultable | Responsable, Application |
| **P2 — Inscription d'un candidat** | Un candidat souhaite suivre une formation | Inscription validée dans une session, ou demande refusée avec motif ; candidat informé | Candidat, Responsable, Application |
| **P3 — Planification des sessions** | Une formation doit être programmée (ou une session modifiée) | Session planifiée avec formateur, capacité contrôlée, participants consultables | Responsable, Formateur, Application |

Les modèles sont fournis au format **BPMN 2.0** (fichiers `.bpmn` ouvrables dans [bpmn.io](https://demo.bpmn.io) ou Camunda Modeler) avec un rendu image pour le rapport. Ils sont générés par [`tools/bpmn_gen.py`](../../tools/bpmn_gen.py).

**Conventions** : tâche utilisateur (icône personnage) = activité réalisée par un humain via l'application ; tâche de service (engrenage) = activité **entièrement automatisée** ; tâche d'envoi (enveloppe) = notification automatique ; document = *data object* avec son état entre crochets.

---

## 1.3 P1 — Gestion du catalogue des formations

Fichier : [`bpmn/P1_gestion_catalogue.bpmn`](bpmn/P1_gestion_catalogue.bpmn)

![P1 — Gestion du catalogue](bpmn/P1_gestion_catalogue.png)

**Description.** Le responsable choisit d'ajouter une formation (saisie du code, de l'intitulé, de la description, de la durée et du tarif) ou d'en modifier une existante (recherche puis modification). L'application contrôle les données (unicité du code, champs obligatoires, durée et tarif positifs). En cas d'erreur, le responsable corrige les données signalées ; sinon la formation est enregistrée et le catalogue consultable par les candidats est mis à jour.

| Activité | Acteur | Type | Automatisable ? |
|---|---|---|---|
| Saisir la nouvelle formation | Responsable | Utilisateur | Assistée (formulaire) |
| Rechercher / sélectionner une formation | Responsable | Utilisateur | Assistée (recherche, filtre) |
| Modifier les informations de la formation | Responsable | Utilisateur | Assistée (formulaire pré-rempli) |
| Contrôler les données | Application | Service | **Oui, entièrement** |
| Corriger les données signalées | Responsable | Utilisateur | Assistée (messages d'erreur) |
| Enregistrer la formation | Application | Service | **Oui, entièrement** |
| Mettre à jour le catalogue | Application | Service | **Oui, entièrement** |

---

## 1.4 P2 — Inscription d'un candidat à une formation

Fichier : [`bpmn/P2_inscription_candidat.bpmn`](bpmn/P2_inscription_candidat.bpmn)

![P2 — Inscription d'un candidat](bpmn/P2_inscription_candidat.png)

**Description.** Le candidat consulte le catalogue, puis remplit et soumet une demande d'inscription (nom, prénom, adresse électronique, formation choisie). Côté centre, l'application enregistre la demande à l'état *En attente*. Le responsable l'examine et vérifie les conditions d'inscription :

- si les conditions ne sont pas satisfaites, il refuse la demande et saisit le motif ;
- sinon, l'application recherche une session de la formation demandée et calcule les places disponibles (capacité maximale − inscriptions validées) ;
  - s'il reste une place, l'inscription est validée, rattachée à la session, et le nombre de places est mis à jour ;
  - sinon, la demande est refusée (motif : session complète).

Dans tous les cas, l'application notifie le candidat de la décision ; le candidat peut consulter l'état de sa demande et le motif éventuel.

| Activité | Acteur | Type | Automatisable ? |
|---|---|---|---|
| Consulter le catalogue et le détail des formations | Candidat | Utilisateur | Assistée |
| Remplir et soumettre la demande d'inscription | Candidat | Utilisateur | Assistée (formulaire, validation de l'e-mail) |
| Enregistrer la demande (état *En attente*) | Application | Service | **Oui, entièrement** |
| Examiner la demande | Responsable | Utilisateur | Assistée (liste filtrée par état) |
| Vérifier les conditions d'inscription | Responsable | Utilisateur | Partiellement (décision humaine, contrôles de complétude automatiques) |
| Rechercher une session et calculer les places | Application | Service | **Oui, entièrement** |
| Valider l'inscription et mettre à jour les places | Application | Service | **Oui, entièrement** (déclenchée par le responsable) |
| Refuser la demande et saisir le motif | Responsable | Utilisateur | Assistée |
| Enregistrer le refus | Application | Service | **Oui, entièrement** |
| Notifier le candidat de la décision | Application | Envoi | **Oui, entièrement** (message dans l'espace candidat, e-mail) |
| Consulter l'état de sa demande | Candidat | Utilisateur | Assistée |

---

## 1.5 P3 — Planification des sessions et suivi des participants

Fichier : [`bpmn/P3_planification_sessions.bpmn`](bpmn/P3_planification_sessions.bpmn)

![P3 — Planification des sessions](bpmn/P3_planification_sessions.png)

**Description.** Le responsable crée (ou modifie) une session d'une formation : date de début, date de fin, nombre maximal de participants, puis affecte un formateur. L'application contrôle la cohérence (date de fin postérieure ou égale à la date de début, capacité strictement positive, formateur non déjà affecté sur la même période). Si la session est incohérente, le responsable corrige ; sinon elle est enregistrée à l'état *Planifiée* et le formateur est notifié. Ensuite, en parallèle :

- le responsable consulte les sessions planifiées et la liste des candidats inscrits à chacune ;
- l'application contrôle la capacité à chaque nouvelle inscription (une session complète n'accepte plus d'inscription) ;
- le formateur consulte les sessions qui lui sont affectées et la liste des participants.

| Activité | Acteur | Type | Automatisable ? |
|---|---|---|---|
| Créer / modifier la session | Responsable | Utilisateur | Assistée (formulaire, calendrier) |
| Affecter un formateur | Responsable | Utilisateur | Assistée (liste des formateurs disponibles) |
| Contrôler la cohérence de la session | Application | Service | **Oui, entièrement** |
| Corriger les informations de la session | Responsable | Utilisateur | Assistée |
| Enregistrer la session (*Planifiée*) | Application | Service | **Oui, entièrement** |
| Notifier le formateur de son affectation | Application | Envoi | **Oui, entièrement** |
| Consulter les sessions et la liste des inscrits | Responsable | Utilisateur | Assistée |
| Contrôler la capacité à chaque inscription | Application | Service | **Oui, entièrement** |
| Consulter ses sessions affectées | Formateur | Utilisateur | Assistée |
| Consulter la liste des participants | Formateur | Utilisateur | Assistée |

---

## 1.6 Synthèse des activités automatisables

Les activités **entièrement automatisées** par l'application (tâches de service et d'envoi) :

| # | Activité automatisée | Processus | Règle de gestion associée |
|---|---|---|---|
| A1 | Contrôler les données d'une formation | P1 | RG1 : code unique ; intitulé, durée, tarif obligatoires ; durée > 0 ; tarif ≥ 0 |
| A2 | Enregistrer une formation / mettre à jour le catalogue | P1 | — |
| A3 | Enregistrer une demande d'inscription (*En attente*) | P2 | RG2 : un candidat ne peut pas avoir deux demandes actives pour la même formation |
| A4 | Rechercher une session et calculer les places disponibles | P2 | RG3 : places disponibles = capacité max − inscriptions validées |
| A5 | Valider l'inscription et mettre à jour les places | P2 | RG4 : jamais plus d'inscriptions validées que la capacité (contrôle transactionnel) |
| A6 | Enregistrer le refus avec motif | P2 | RG5 : tout refus porte un motif |
| A7 | Notifier le candidat de la décision | P2 | — |
| A8 | Contrôler la cohérence d'une session | P3 | RG6 : date fin ≥ date début ; capacité > 0 ; formateur sans chevauchement |
| A9 | Enregistrer la session / notifier le formateur | P3 | — |
| A10 | Contrôler la capacité à chaque inscription | P3 | RG4 |
| A11 | Restreindre les fonctionnalités selon le rôle | Transverse | RG7 : candidat, responsable, formateur |

Les autres activités restent **humaines mais assistées** par l'application (formulaires, listes, filtres) ; la décision sur les conditions d'inscription reste au responsable.

## 1.7 Informations manipulées (data objects)

| Data object | Attributs principaux (issus du cahier des charges) | États | Produit / utilisé par |
|---|---|---|---|
| **Formation** | code, intitulé, description, durée, tarif | saisie → enregistrée | P1 (produit), P2 et P3 (utilisé) |
| **Catalogue des formations** | liste des formations publiées | à jour | P1 (produit), P2 (consulté) |
| **Candidat** | nom, prénom, adresse électronique | — | P2 |
| **Demande d'inscription** | candidat, formation choisie, date de dépôt, état, motif de refus | En attente → Validée / Refusée | P2 |
| **Inscription** | candidat, session, date de validation | Validée | P2 (produit), P3 (consulté) |
| **Session** | formation, date de début, date de fin, nombre max de participants, formateur, places disponibles | brouillon → Planifiée → Complète / Terminée | P3 (produit), P2 (utilisé) |
| **Formateur** | nom, prénom, e-mail, spécialité | — | P3 |
| **Liste des participants** | inscriptions validées d'une session | — | P3 |
| **Notification** | destinataire, objet, message, date | envoyée | P2, P3 |
| **Rapport d'erreurs de saisie** | champ, message | — | P1, P3 (transitoire) |

Ces data objects préfigurent le modèle de données de l'application :

```mermaid
classDiagram
    direction LR
    class Formation {
        code
        intitule
        description
        duree
        tarif
    }
    class Session {
        dateDebut
        dateFin
        capaciteMax
        etat
    }
    class Utilisateur {
        nom
        prenom
        email
        motDePasseHache
        role
    }
    class Candidat
    class Formateur {
        specialite
    }
    class Responsable
    class DemandeInscription {
        dateDepot
        etat
        motifRefus
    }
    class Notification {
        objet
        message
        dateEnvoi
    }
    Utilisateur <|-- Candidat
    Utilisateur <|-- Formateur
    Utilisateur <|-- Responsable
    Formation "1" -- "0..*" Session : est programmée en
    Formateur "1" -- "0..*" Session : anime
    Candidat "1" -- "0..*" DemandeInscription : dépose
    DemandeInscription "0..*" -- "1" Formation : porte sur
    DemandeInscription "0..*" -- "0..1" Session : affectée à (si validée)
    Utilisateur "1" -- "0..*" Notification : reçoit
```

> L'**inscription** est modélisée comme une demande à l'état *Validée* rattachée à une session : cela garde l'historique complet de la demande dans une seule entité.
