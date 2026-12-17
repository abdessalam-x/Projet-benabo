# Documentation du projet — Gestion d'un centre de formations

Master 1 ISI — Génie Logiciel (Pr. A. Benabbou). Ce dossier contient les livrables d'analyse et d'organisation Scrum, destinés au rapport technique PDF.

## Étape 1 — Analyse

1. [Étude des processus métiers](01-analyse/01-processus-metiers.md) : 3 processus modélisés en BPMN 2.0, activités automatisables, data objects
2. [Identification des exigences](01-analyse/02-exigences.md) : exigences fonctionnelles et non fonctionnelles, diagrammes d'exigences, traçabilité
3. [Cas d'utilisation](01-analyse/03-cas-utilisation.md) : diagramme, liste tracée vers les exigences, descriptions textuelles

## Étape 2 — Migration vers Scrum

4. [Équipe et organisation](02-scrum/01-equipe-et-organisation.md) : rôles, DoR / DoD, passage des besoins au backlog
5. [Product Backlog](02-scrum/02-product-backlog.md) : 21 User Stories, critères Given/When/Then, Planning Poker, priorisation
6. [Sprints](02-scrum/03-sprints.md) : 3 sprints avec Sprint Planning, tâches techniques estimées, Sprint Review, burndown
7. [Daily Scrum](02-scrum/04-daily-scrum.md) : journal des séances de TP

## Étape 3 — Conception

8. [Conception UML](03-conception/README.md) : diagramme de classes et diagrammes de séquence (modèle Enterprise Architect `03-conception/ea/Benabo.eapx`)

## Fichiers sources des diagrammes

| Diagramme | Source | Image |
|---|---|---|
| Processus BPMN | `01-analyse/bpmn/*.bpmn` (ouvrables dans [demo.bpmn.io](https://demo.bpmn.io) ou Camunda Modeler) | `.png` / `.svg` |
| Exigences | `01-analyse/diagrammes/exigences-*.mmd` (Mermaid) | `.png` |
| Cas d'utilisation | `01-analyse/diagrammes/cas-utilisation.puml` (PlantUML) | `.png` / `.svg` |

### Régénérer les diagrammes

```bash
# BPMN : régénère les fichiers .bpmn à partir de la description des processus
python3 tools/bpmn_gen.py docs/01-analyse/bpmn
# puis ouvrir le .bpmn dans bpmn.io / Camunda Modeler et exporter en image

# Exigences (Mermaid CLI)
npx -p @mermaid-js/mermaid-cli mmdc -i docs/01-analyse/diagrammes/exigences-vue-ensemble.mmd -o docs/01-analyse/diagrammes/exigences-vue-ensemble.png -s 2 -b white

# Cas d'utilisation (PlantUML)
java -jar plantuml.jar -tpng docs/01-analyse/diagrammes/cas-utilisation.puml
```
