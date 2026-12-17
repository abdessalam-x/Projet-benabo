# Projet Benabo — Gestion d'un centre de formations

Application Web de gestion des formations, des sessions et des inscriptions d'un centre de formation en informatique (Master 1 ISI, module Génie Logiciel, Pr. A. Benabbou).

Le projet est organisé en deux phases :

1. **Analyse** : processus métiers (BPMN), exigences, cas d'utilisation.
2. **Migration vers Scrum** : Product Backlog, Planning Poker, 3 sprints.

Toute la documentation est dans [`docs/`](docs/README.md).

## Équipe

| Rôle | Membre |
|---|---|
| Product Owner | *[Nom Prénom]* |
| Scrum Master | *[Nom Prénom]* |
| Développeurs | *[Nom Prénom]*, *[Nom Prénom]*, *[Nom Prénom]* |

## Application (Sprint 1)

Solution `Benabo.slnx` : ASP.NET Core MVC (.NET 10), Entity Framework Core, SQLite.

| Dossier | Rôle |
|---|---|
| `src/Benabo.Web/Models` | Modèle du domaine (Formation, Session, Utilisateur, DemandeInscription, Notification) |
| `src/Benabo.Web/Data` | Accès aux données (`BenaboDbContext`) et données de démonstration |
| `src/Benabo.Web/Services` | Règles de gestion (RG1, comptes, bcrypt) |
| `src/Benabo.Web/Controllers`, `Views` | Présentation (MVC) |
| `tests/Benabo.Tests` | Tests unitaires et d'intégration (xUnit) |

### Lancer

Ouvrir `Benabo.slnx` dans Visual Studio puis F5, ou en ligne de commande :

```bash
dotnet run --project src/Benabo.Web      # http://localhost:5102
dotnet test                              # tests automatisés
```

La base SQLite `benabo.db` est créée au premier lancement. En développement, des comptes de démonstration sont créés (mot de passe commun : `Demo2027!`) :

| Rôle | E-mail |
|---|---|
| Responsable | `resp@centre.ma` |
| Formateur | `formateur@centre.ma` |
| Candidat | `cand@mail.com` |
