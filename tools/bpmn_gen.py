"""Génère les modèles BPMN 2.0 (sémantique + disposition graphique) du projet.

Chaque processus est décrit de façon compacte (pools, couloirs, éléments placés
sur une grille colonne/couloir, flux) puis converti en fichier .bpmn ouvrable
dans Camunda Modeler, bpmn.io ou tout outil compatible BPMN 2.0.

Usage : python3 tools/bpmn_gen.py docs/01-analyse/bpmn
"""
import sys
from pathlib import Path
from xml.sax.saxutils import escape

LANE_H = 270
LANE_HDR = 30
COL_W = 170
X0 = 60  # marge gauche à l'intérieur du couloir
TASK_W, TASK_H = 130, 90
EVT = 36
GW = 50
DO_W, DO_H = 36, 50

TAGS = {
    "start": "startEvent", "msgstart": "startEvent", "end": "endEvent", "msgend": "endEvent",
    "task": "task", "user": "userTask", "service": "serviceTask", "send": "sendTask",
    "receive": "receiveTask", "xor": "exclusiveGateway", "and": "parallelGateway",
    "msgcatch": "intermediateCatchEvent", "msgthrow": "intermediateThrowEvent",
}


def size(kind):
    if kind in ("start", "msgstart", "end", "msgend", "msgcatch", "msgthrow"):
        return EVT, EVT
    if kind in ("xor", "and"):
        return GW, GW
    return TASK_W, TASK_H


def a(s):
    return escape(s, {'"': "&quot;"})


def build(model):
    pools = model["pools"]
    # --- géométrie des pools / couloirs
    y = 40
    width = model["width"]
    lane_geo, pool_geo = {}, {}
    for p in pools:
        lanes = p.get("lanes") or [p["id"] + "_L"]
        lane_h = p.get("lane_h", LANE_H)
        h = lane_h * len(lanes)
        pool_geo[p["id"]] = (40, y, width, h)
        for i, ln in enumerate(lanes if p.get("lanes") else [None]):
            key = ln[0] if ln else p["id"]
            lane_geo[key] = (40 + LANE_HDR, y + i * lane_h, width - LANE_HDR, lane_h)
        y += h + 60

    # --- position des éléments
    geo, owner = {}, {}
    for p in pools:
        for e in p["elements"]:
            eid, kind, name, lane, col = e[:5]
            dx = e[5] if len(e) > 5 else 0
            dy = e[6] if len(e) > 6 else 0
            lx, ly, lw, lh = lane_geo[lane]
            w, h = size(kind)
            cx = lx + X0 + col * COL_W + TASK_W / 2 + dx
            cy = ly + 85 + dy
            geo[eid] = (cx - w / 2, cy - h / 2, w, h)
            owner[eid] = p["id"]
    for d in model.get("data", []):
        did, name, near, side = d[:4]
        dx = d[4] if len(d) > 4 else 0
        x, yy, w, h = geo[near]
        lane = next(e[3] for p in pools for e in p["elements"] if e[0] == near)
        lx, ly, lw, lh = lane_geo[lane]
        cx = x + w / 2 + dx
        geo[did] = (cx - DO_W / 2, ly + lh - DO_H - 40, DO_W, DO_H)
        owner[did] = owner[near]

    def c(eid):
        x, yy, w, h = geo[eid]
        return x + w / 2, yy + h / 2

    def route(s, t, how=None):
        sx, sy, sw, sh = geo[s]
        tx, ty, tw, th = geo[t]
        scx, scy = c(s)
        tcx, tcy = c(t)
        if how == "over":  # retour arrière en passant au-dessus
            top = min(sy, ty) - 25
            return [(scx, sy), (scx, top), (tcx, top), (tcx, ty)]
        if how == "under":
            bot = max(sy + sh, ty + th) + 18
            return [(scx, sy + sh), (scx, bot), (tcx, bot), (tcx, ty + th)]
        if abs(scy - tcy) < 1:
            if tcx > scx:
                return [(sx + sw, scy), (tx, tcy)]
            return [(sx, scy), (tx + tw, tcy)]
        if abs(scx - tcx) < 1:
            return [(scx, sy + sh if tcy > scy else sy), (tcx, ty if tcy > scy else ty + th)]
        # coude : vertical depuis la source puis horizontal vers la cible
        if how == "hv":  # horizontal puis vertical
            start = sx + sw if tcx > scx else sx
            return [(start, scy), (tcx, scy), (tcx, ty if tcy > scy else ty + th)]
        sy_out = sy + sh if tcy > scy else sy
        if tcx > scx:
            return [(scx, sy_out), (scx, tcy), (tx, tcy)]
        return [(scx, sy_out), (scx, tcy), (tx + tw, tcy)]

    # --- XML sémantique
    out = []
    w = out.append
    w('<?xml version="1.0" encoding="UTF-8"?>')
    w('<bpmn:definitions xmlns:bpmn="http://www.omg.org/spec/BPMN/20100524/MODEL" '
      'xmlns:bpmndi="http://www.omg.org/spec/BPMN/20100524/DI" '
      'xmlns:dc="http://www.omg.org/spec/DD/20100524/DC" '
      'xmlns:di="http://www.omg.org/spec/DD/20100524/DI" '
      f'id="Defs_{model["id"]}" targetNamespace="http://benabo.local/bpmn" '
      'exporter="bpmn_gen.py" exporterVersion="1.0">')
    msgs = model.get("messages", [])
    w(f'  <bpmn:collaboration id="Collab_{model["id"]}">')
    for p in pools:
        w(f'    <bpmn:participant id="{p["id"]}" name="{a(p["name"])}" processRef="Proc_{p["id"]}" />')
    for mid, name, s, t in msgs:
        w(f'    <bpmn:messageFlow id="{mid}" name="{a(name)}" sourceRef="{s}" targetRef="{t}" />')
    w('  </bpmn:collaboration>')

    flows = model["flows"]
    data = model.get("data", [])
    for p in pools:
        ids = {e[0] for e in p["elements"]}
        w(f'  <bpmn:process id="Proc_{p["id"]}" name="{a(p["name"])}" isExecutable="false">')
        if p.get("lanes"):
            w(f'    <bpmn:laneSet id="LS_{p["id"]}">')
            for lid, lname in p["lanes"]:
                w(f'      <bpmn:lane id="{lid}" name="{a(lname)}">')
                for e in p["elements"]:
                    if e[3] == lid:
                        w(f'        <bpmn:flowNodeRef>{e[0]}</bpmn:flowNodeRef>')
                w('      </bpmn:lane>')
            w('    </bpmn:laneSet>')
        for e in p["elements"]:
            eid, kind, name = e[:3]
            tag = TAGS[kind]
            ins = [f["id"] for f in flows if f["t"] == eid]
            outs = [f["id"] for f in flows if f["s"] == eid]
            body = [f'      <bpmn:incoming>{i}</bpmn:incoming>' for i in ins]
            body += [f'      <bpmn:outgoing>{o}</bpmn:outgoing>' for o in outs]
            for d in data:
                if d[2] == eid and d[3] == "out":
                    body.append(f'      <bpmn:dataOutputAssociation id="DA_{eid}_{d[0]}"><bpmn:targetRef>DOR_{d[0]}</bpmn:targetRef></bpmn:dataOutputAssociation>')
                if d[2] == eid and d[3] == "in":
                    body.append(f'      <bpmn:dataInputAssociation id="DA_{eid}_{d[0]}"><bpmn:sourceRef>DOR_{d[0]}</bpmn:sourceRef></bpmn:dataInputAssociation>')
            if kind in ("msgstart", "msgend", "msgcatch", "msgthrow"):
                body.append(f'      <bpmn:messageEventDefinition id="MED_{eid}" />')
            w(f'    <bpmn:{tag} id="{eid}" name="{a(name)}">')
            out.extend(body)
            w(f'    </bpmn:{tag}>')
        for d in data:
            if d[2] in ids:
                w(f'    <bpmn:dataObject id="DO_{d[0]}" />')
                w(f'    <bpmn:dataObjectReference id="DOR_{d[0]}" name="{a(d[1])}" dataObjectRef="DO_{d[0]}" />')
        for f in flows:
            if f["s"] in ids:
                nm = f' name="{a(f["name"])}"' if f.get("name") else ""
                w(f'    <bpmn:sequenceFlow id="{f["id"]}"{nm} sourceRef="{f["s"]}" targetRef="{f["t"]}" />')
        w('  </bpmn:process>')

    # --- DI
    w(f'  <bpmndi:BPMNDiagram id="Diag_{model["id"]}">')
    w(f'    <bpmndi:BPMNPlane id="Plane_{model["id"]}" bpmnElement="Collab_{model["id"]}">')

    def shape(bid, b, extra=""):
        x, yy, ww, hh = b
        w(f'      <bpmndi:BPMNShape id="{bid}_di" bpmnElement="{bid}"{extra}>'
          f'<dc:Bounds x="{x:.0f}" y="{yy:.0f}" width="{ww:.0f}" height="{hh:.0f}" /></bpmndi:BPMNShape>')

    def edge(bid, pts, label=None):
        w(f'      <bpmndi:BPMNEdge id="{bid}_di" bpmnElement="{bid}">')
        for px, py in pts:
            w(f'        <di:waypoint x="{px:.0f}" y="{py:.0f}" />')
        if label:
            lx, ly = label
            w(f'        <bpmndi:BPMNLabel><dc:Bounds x="{lx:.0f}" y="{ly:.0f}" width="40" height="14" /></bpmndi:BPMNLabel>')
        w('      </bpmndi:BPMNEdge>')

    for p in pools:
        shape(p["id"], pool_geo[p["id"]], ' isHorizontal="true"')
        for lid, _ in p.get("lanes", []):
            shape(lid, lane_geo[lid], ' isHorizontal="true"')
        for e in p["elements"]:
            extra = ' isMarkerVisible="true"' if e[1] == "xor" else ""
            shape(e[0], geo[e[0]], extra)
    for d in data:
        shape(f"DOR_{d[0]}", geo[d[0]])
    for f in flows:
        pts = f.get("pts") or route(f["s"], f["t"], f.get("how"))
        label = None
        if f.get("name"):
            (x1, y1), (x2, y2) = pts[0], pts[1]
            label = (x1 + 6, y1 - 18) if abs(y1 - y2) < 1 else (x1 + 8, y1 + 30 if y2 > y1 else y1 - 24)
        edge(f["id"], pts, label)
    for mid, name, s, t in msgs:
        sx, sy, sw, sh = geo[s]
        tx, ty, tw, th = geo[t]
        scx = sx + sw / 2
        tcx = tx + tw / 2
        if sy < ty:
            pts = [(scx, sy + sh), (scx, (sy + sh + ty) / 2), (tcx, (sy + sh + ty) / 2), (tcx, ty)]
        else:
            pts = [(scx, sy), (scx, (sy + ty + th) / 2), (tcx, (sy + ty + th) / 2), (tcx, ty + th)]
        if abs(scx - tcx) < 1:
            pts = [pts[0], pts[-1]]
        edge(mid, pts, (scx + 6, (pts[0][1] + pts[-1][1]) / 2 - 7))
    for d in data:
        x, yy, ww, hh = geo[d[0]]
        ex, ey, ew, eh = geo[d[2]]
        dcx = x + ww / 2
        pts = [(ex + ew / 2, ey + eh), (dcx, yy)] if d[3] == "out" else [(dcx, yy), (ex + ew / 2, ey + eh)]
        edge(f"DA_{d[2]}_{d[0]}", pts)
    w('    </bpmndi:BPMNPlane>')
    w('  </bpmndi:BPMNDiagram>')
    w('</bpmn:definitions>')
    return "\n".join(out) + "\n"


def F(i, s, t, name=None, how=None):
    return {"id": i, "s": s, "t": t, "name": name, "how": how}


# ---------------------------------------------------------------------------
# P1 — Gestion du catalogue des formations
# Éléments : (id, type, libellé, couloir, colonne[, décalage x[, décalage y]])
# Data objects : (id, libellé, élément associé, "in"|"out"[, décalage x])
# ---------------------------------------------------------------------------
P1 = {
    "id": "P1", "width": 1760,
    "pools": [{
        "id": "P1_Centre", "name": "Centre de formation — Gestion du catalogue", "lane_h": 300,
        "lanes": [("P1_Resp", "Responsable du centre"), ("P1_Sys", "Application Web")],
        "elements": [
            ("P1_start", "start", "Besoin d'ajouter ou de modifier une formation", "P1_Resp", 0),
            ("P1_gwType", "xor", "Type d'opération ?", "P1_Resp", 1),
            ("P1_saisir", "user", "Saisir la nouvelle formation (code, intitulé, description, durée, tarif)", "P1_Resp", 2),
            ("P1_rech", "user", "Rechercher et sélectionner la formation existante", "P1_Resp", 2, 0, 100),
            ("P1_modif", "user", "Modifier les informations de la formation", "P1_Resp", 3, 0, 100),
            ("P1_gwMerge", "xor", "", "P1_Resp", 4),
            ("P1_ctrl", "service", "Contrôler les données (code unique, champs obligatoires, durée et tarif > 0)", "P1_Sys", 5),
            ("P1_gwValid", "xor", "Données valides ?", "P1_Sys", 6),
            ("P1_corr", "user", "Corriger les données signalées", "P1_Resp", 6),
            ("P1_save", "service", "Enregistrer la formation", "P1_Sys", 7),
            ("P1_pub", "service", "Mettre à jour le catalogue consultable par les candidats", "P1_Sys", 8),
            ("P1_end", "end", "Catalogue à jour", "P1_Sys", 9),
        ],
    }],
    "data": [
        ("P1_doForm", "Formation [saisie / modifiée]", "P1_modif", "out"),
        ("P1_doErr", "Rapport d'erreurs de saisie", "P1_ctrl", "out", 30),
        ("P1_doFormSave", "Formation [enregistrée]", "P1_save", "out"),
        ("P1_doCat", "Catalogue des formations", "P1_pub", "out"),
    ],
    "flows": [
        F("P1_f1", "P1_start", "P1_gwType"),
        F("P1_f2", "P1_gwType", "P1_saisir", "Ajout"),
        F("P1_f3", "P1_gwType", "P1_rech", "Modification"),
        F("P1_f4", "P1_rech", "P1_modif"),
        F("P1_f5", "P1_saisir", "P1_gwMerge"),
        F("P1_f6", "P1_modif", "P1_gwMerge", how="hv"),
        F("P1_f7", "P1_gwMerge", "P1_ctrl"),
        F("P1_f8", "P1_ctrl", "P1_gwValid"),
        F("P1_f9", "P1_gwValid", "P1_corr", "Non"),
        F("P1_f10", "P1_corr", "P1_ctrl", how="hv"),
        F("P1_f11", "P1_gwValid", "P1_save", "Oui"),
        F("P1_f12", "P1_save", "P1_pub"),
        F("P1_f13", "P1_pub", "P1_end"),
    ],
}

# ---------------------------------------------------------------------------
# P2 — Inscription d'un candidat à une formation
# ---------------------------------------------------------------------------
P2 = {
    "id": "P2", "width": 2380,
    "pools": [
        {
            "id": "P2_Cand", "name": "Candidat", "lane_h": 250,
            "lanes": [("P2_CandL", "Candidat")],
            "elements": [
                ("P2_cStart", "start", "Besoin de formation", "P2_CandL", 0),
                ("P2_cCat", "user", "Consulter le catalogue et le détail des formations", "P2_CandL", 1),
                ("P2_cDem", "user", "Remplir et soumettre la demande d'inscription", "P2_CandL", 2),
                ("P2_cWait", "msgcatch", "Décision reçue", "P2_CandL", 10),
                ("P2_cEtat", "user", "Consulter l'état de sa demande (et le motif éventuel)", "P2_CandL", 11),
                ("P2_cEnd", "end", "Candidat informé", "P2_CandL", 12),
            ],
        },
        {
            "id": "P2_Centre", "name": "Centre de formation — Traitement des inscriptions",
            "lanes": [("P2_Sys", "Application Web"), ("P2_Resp", "Responsable du centre")],
            "elements": [
                ("P2_sStart", "msgstart", "Demande reçue", "P2_Sys", 2),
                ("P2_sReg", "service", "Enregistrer la demande (état : En attente)", "P2_Sys", 3),
                ("P2_rExam", "user", "Examiner la demande", "P2_Resp", 4),
                ("P2_rCond", "user", "Vérifier les conditions d'inscription", "P2_Resp", 5),
                ("P2_gwCond", "xor", "Conditions satisfaites ?", "P2_Resp", 6),
                ("P2_sPlace", "service", "Rechercher une session de la formation et calculer les places disponibles", "P2_Sys", 6),
                ("P2_gwPlace", "xor", "Place disponible ?", "P2_Sys", 7),
                ("P2_rRefus", "user", "Refuser la demande et saisir le motif", "P2_Resp", 7),
                ("P2_sValid", "service", "Valider l'inscription, l'affecter à la session et mettre à jour les places", "P2_Sys", 8),
                ("P2_sRefus", "service", "Enregistrer le refus (état : Refusée + motif)", "P2_Resp", 8),
                ("P2_gwEnd", "xor", "", "P2_Sys", 9),
                ("P2_sNotif", "send", "Notifier le candidat de la décision", "P2_Sys", 10),
                ("P2_sEnd", "end", "Demande traitée", "P2_Sys", 11),
            ],
        },
    ],
    "messages": [
        ("P2_m1", "Demande d'inscription", "P2_cDem", "P2_sStart"),
        ("P2_m2", "Décision (acceptation / refus + motif)", "P2_sNotif", "P2_cWait"),
    ],
    "data": [
        ("P2_doCat", "Catalogue des formations", "P2_cCat", "in"),
        ("P2_doDem", "Demande d'inscription [En attente]", "P2_sReg", "out", -40),
        ("P2_doCand", "Candidat", "P2_rExam", "in"),
        ("P2_doSess", "Session [places disponibles]", "P2_sPlace", "in", -40),
        ("P2_doIns", "Inscription [Validée]", "P2_sValid", "out"),
        ("P2_doRef", "Demande [Refusée + motif]", "P2_sRefus", "out"),
        ("P2_doNotif", "Notification", "P2_sNotif", "out"),
    ],
    "flows": [
        F("P2_f1", "P2_cStart", "P2_cCat"),
        F("P2_f2", "P2_cCat", "P2_cDem"),
        F("P2_f3", "P2_cWait", "P2_cEtat"),
        F("P2_f4", "P2_cEtat", "P2_cEnd"),
        F("P2_f5", "P2_sStart", "P2_sReg"),
        F("P2_f6", "P2_sReg", "P2_rExam"),
        F("P2_f7", "P2_rExam", "P2_rCond"),
        F("P2_f8", "P2_rCond", "P2_gwCond"),
        F("P2_f9", "P2_gwCond", "P2_sPlace", "Oui"),
        F("P2_f10", "P2_gwCond", "P2_rRefus", "Non"),
        F("P2_f11", "P2_sPlace", "P2_gwPlace"),
        F("P2_f12", "P2_gwPlace", "P2_sValid", "Oui"),
        F("P2_f13", "P2_gwPlace", "P2_rRefus", "Non"),
        F("P2_f14", "P2_rRefus", "P2_sRefus"),
        F("P2_f15", "P2_sRefus", "P2_gwEnd", how="hv"),
        F("P2_f16", "P2_sValid", "P2_gwEnd"),
        F("P2_f17", "P2_gwEnd", "P2_sNotif"),
        F("P2_f18", "P2_sNotif", "P2_sEnd"),
    ],
}

# ---------------------------------------------------------------------------
# P3 — Planification des sessions et suivi des participants
# ---------------------------------------------------------------------------
P3 = {
    "id": "P3", "width": 2000,
    "pools": [{
        "id": "P3_Centre", "name": "Centre de formation — Planification des sessions",
        "lanes": [("P3_Resp", "Responsable du centre"), ("P3_Sys", "Application Web"), ("P3_Form", "Formateur")],
        "elements": [
            ("P3_start", "start", "Formation à programmer ou session à modifier", "P3_Resp", 0),
            ("P3_saisir", "user", "Créer / modifier la session (formation, dates, capacité max)", "P3_Resp", 1),
            ("P3_affect", "user", "Affecter un formateur à la session", "P3_Resp", 2),
            ("P3_ctrl", "service", "Contrôler la cohérence (date fin ≥ date début, capacité > 0, formateur disponible)", "P3_Sys", 3),
            ("P3_gwOk", "xor", "Session cohérente ?", "P3_Sys", 4),
            ("P3_corr", "user", "Corriger les informations de la session", "P3_Resp", 4),
            ("P3_save", "service", "Enregistrer la session (état : Planifiée)", "P3_Sys", 5),
            ("P3_notif", "send", "Notifier le formateur de son affectation", "P3_Sys", 6),
            ("P3_split", "and", "", "P3_Sys", 7),
            ("P3_rList", "user", "Consulter les sessions planifiées et la liste des inscrits", "P3_Resp", 8),
            ("P3_sCap", "service", "Contrôler la capacité à chaque inscription (session complète = fermée)", "P3_Sys", 8),
            ("P3_fSess", "user", "Consulter les sessions qui lui sont affectées", "P3_Form", 7),
            ("P3_fPart", "user", "Consulter la liste des participants inscrits", "P3_Form", 8),
            ("P3_join", "and", "", "P3_Sys", 9),
            ("P3_end", "end", "Session prête à démarrer", "P3_Sys", 10),
        ],
    }],
    "data": [
        ("P3_doSess", "Session [brouillon]", "P3_saisir", "out"),
        ("P3_doForm", "Formateur", "P3_affect", "in", -40),
        ("P3_doSessP", "Session [Planifiée]", "P3_save", "out"),
        ("P3_doIns", "Inscriptions de la session", "P3_rList", "in"),
        ("P3_doList", "Liste des participants", "P3_fPart", "in"),
    ],
    "flows": [
        F("P3_f1", "P3_start", "P3_saisir"),
        F("P3_f2", "P3_saisir", "P3_affect"),
        F("P3_f3", "P3_affect", "P3_ctrl"),
        F("P3_f4", "P3_ctrl", "P3_gwOk"),
        F("P3_f5", "P3_gwOk", "P3_corr", "Non"),
        F("P3_f6", "P3_corr", "P3_ctrl", how="over"),
        F("P3_f7", "P3_gwOk", "P3_save", "Oui"),
        F("P3_f8", "P3_save", "P3_notif"),
        F("P3_f9", "P3_notif", "P3_split"),
        F("P3_f10", "P3_split", "P3_rList"),
        F("P3_f11", "P3_split", "P3_sCap"),
        F("P3_f12", "P3_split", "P3_fSess"),
        F("P3_f13", "P3_fSess", "P3_fPart"),
        F("P3_f14", "P3_rList", "P3_join", how="hv"),
        F("P3_f15", "P3_sCap", "P3_join"),
        F("P3_f16", "P3_fPart", "P3_join", how="hv"),
        F("P3_f17", "P3_join", "P3_end"),
    ],
}

MODELS = {
    "P1_gestion_catalogue.bpmn": P1,
    "P2_inscription_candidat.bpmn": P2,
    "P3_planification_sessions.bpmn": P3,
}



if __name__ == "__main__":
    out = Path(sys.argv[1] if len(sys.argv) > 1 else ".")
    out.mkdir(parents=True, exist_ok=True)
    for fname, m in MODELS.items():
        (out / fname).write_text(build(m), encoding="utf-8")
        print("écrit", out / fname)
