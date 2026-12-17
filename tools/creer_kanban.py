"""Crée les User Stories du Product Backlog en issues GitHub et un tableau Kanban (GitHub Projects).

Usage (GitHub CLI connecté avec le scope "project") :
    python tools/creer_kanban.py [--repo abdessalam-x/Projet-benabo] [--titre "Benabo — Backlog Scrum"]

Le script est rejouable : les étiquettes, issues et champs déjà présents sont réutilisés.
"""
import argparse
import json
import re
import subprocess
import sys
from pathlib import Path

RACINE = Path(__file__).resolve().parent.parent
BACKLOG = RACINE / "docs" / "02-scrum" / "02-product-backlog.md"

EPOPEES = {
    "E1": "Comptes et sécurité",
    "E2": "Catalogue",
    "E3": "Sessions",
    "E4": "Inscriptions",
    "E5": "Pilotage",
}
COULEURS_EPOPEES = {"E1": "b60205", "E2": "0e8a16", "E3": "1d76db", "E4": "5319e7", "E5": "fbca04"}
SPRINTS = ["Sprint 1", "Sprint 2", "Sprint 3", "Non planifiée"]
# Avancement : le sprint 1 est codé sur la branche sprint1/aspnet-mvc (en revue).
STATUT_PAR_SPRINT = {"Sprint 1": "In Progress"}


def gh(*args, json_out=False):
    r = subprocess.run(["gh", *args], capture_output=True, text=True, encoding="utf-8")
    if r.returncode != 0:
        raise RuntimeError(f"gh {' '.join(args)}\n{r.stderr.strip()}")
    return json.loads(r.stdout) if json_out else r.stdout.strip()


def lire_backlog():
    texte = BACKLOG.read_text(encoding="utf-8")
    stories = []
    for ligne in texte.splitlines():
        m = re.match(r"\|\s*(\d+)\s*\|\s*(US\d+)\s*\|\s*([^|]+?)\s*\|\s*(E\d)\s*\|\s*([^|]+?)\s*\|\s*(\w+)\s*\|"
                     r"\s*(\d+)\s*\|\s*(\d+)\s*\|\s*([^|]+?)\s*\|", ligne)
        if m:
            rang, us, titre, epopee, exigences, moscow, valeur, points, sprint = m.groups()
            stories.append(dict(rang=int(rang), id=us, titre=titre, epopee=epopee, exigences=exigences,
                                moscow=moscow, valeur=int(valeur), points=int(points),
                                sprint=f"Sprint {sprint}" if sprint.isdigit() else "Non planifiée"))
    # Description et critères d'acceptation de chaque story (section "#### USxx — ...")
    sections = re.split(r"^#### ", texte, flags=re.M)
    details = {}
    for s in sections[1:]:
        m = re.match(r"(US\d+)", s)
        if m:
            corps = s.split("\n", 1)[1]
            corps = re.split(r"^#{2,3} ", corps, flags=re.M)[0]
            details[m.group(1)] = corps.strip()
    for st in stories:
        st["details"] = details.get(st["id"], "")
    return stories


def corps_issue(st):
    return (
        f"{st['details']}\n\n"
        f"---\n"
        f"| Épopée | Exigences | MoSCoW | Valeur | Points | Sprint |\n|---|---|---|---|---|---|\n"
        f"| {st['epopee']} — {EPOPEES[st['epopee']]} | {st['exigences']} | {st['moscow']} | {st['valeur']} "
        f"| {st['points']} | {st['sprint']} |\n\n"
        f"Source : `docs/02-scrum/02-product-backlog.md`"
    )


def main():
    p = argparse.ArgumentParser()
    p.add_argument("--repo", default="abdessalam-x/Projet-benabo")
    p.add_argument("--titre", default="Benabo — Backlog Scrum")
    a = p.parse_args()
    proprietaire = a.repo.split("/")[0]

    stories = lire_backlog()
    if len(stories) != 21:
        sys.exit(f"21 User Stories attendues, {len(stories)} trouvées dans le backlog")

    # Étiquettes
    etiquettes = {"user-story": "c5def5", **{f"moscow:{m}": "ededed" for m in ("Must", "Should", "Could")}}
    etiquettes.update({f"{e} {n}": COULEURS_EPOPEES[e] for e, n in EPOPEES.items()})
    for nom, couleur in etiquettes.items():
        gh("label", "create", nom, "--repo", a.repo, "--color", couleur, "--force")

    # Issues (une par User Story)
    existantes = {i["title"]: i["url"] for i in
                  gh("issue", "list", "--repo", a.repo, "--state", "all", "--limit", "200",
                     "--json", "title,url", json_out=True)}
    urls = {}
    for st in sorted(stories, key=lambda s: s["rang"]):
        titre = f"{st['id']} — {st['titre']}"
        if titre in existantes:
            urls[st["id"]] = existantes[titre]
            continue
        urls[st["id"]] = gh("issue", "create", "--repo", a.repo, "--title", titre, "--body", corps_issue(st),
                            "--label", "user-story", "--label", f"moscow:{st['moscow']}",
                            "--label", f"{st['epopee']} {EPOPEES[st['epopee']]}")
        print("issue :", titre)

    # Projet (tableau Kanban)
    projets = gh("project", "list", "--owner", proprietaire, "--format", "json", json_out=True)["projects"]
    projet = next((x for x in projets if x["title"] == a.titre), None)
    if projet is None:
        projet = gh("project", "create", "--owner", proprietaire, "--title", a.titre, "--format", "json",
                     json_out=True)
        print("projet créé :", projet["url"])
    numero, projet_id = str(projet["number"]), projet["id"]
    gh("project", "link", numero, "--owner", proprietaire, "--repo", a.repo)

    def champs():
        return {c["name"]: c for c in gh("project", "field-list", numero, "--owner", proprietaire,
                                          "--format", "json", json_out=True)["fields"]}

    c = champs()
    if "Sprint" not in c:
        gh("project", "field-create", numero, "--owner", proprietaire, "--name", "Sprint",
           "--data-type", "SINGLE_SELECT", "--single-select-options", ",".join(SPRINTS))
    if "Points" not in c:
        gh("project", "field-create", numero, "--owner", proprietaire, "--name", "Points", "--data-type", "NUMBER")
    c = champs()
    options_sprint = {o["name"]: o["id"] for o in c["Sprint"]["options"]}
    options_statut = {o["name"]: o["id"] for o in c["Status"]["options"]}

    elements = {i["content"].get("url"): i["id"] for i in
                gh("project", "item-list", numero, "--owner", proprietaire, "--limit", "200",
                   "--format", "json", json_out=True)["items"]}
    for st in sorted(stories, key=lambda s: s["rang"]):
        url = urls[st["id"]]
        item = elements.get(url) or gh("project", "item-add", numero, "--owner", proprietaire, "--url", url,
                                       "--format", "json", json_out=True)["id"]
        base = ["project", "item-edit", "--id", item, "--project-id", projet_id]
        gh(*base, "--field-id", c["Sprint"]["id"], "--single-select-option-id", options_sprint[st["sprint"]])
        gh(*base, "--field-id", c["Points"]["id"], "--number", str(st["points"]))
        statut = STATUT_PAR_SPRINT.get(st["sprint"], "Todo")
        gh(*base, "--field-id", c["Status"]["id"], "--single-select-option-id", options_statut[statut])
        print(f"tableau : {st['id']} → {st['sprint']} / {statut}")

    print("\nTableau :", projet["url"])


if __name__ == "__main__":
    main()
