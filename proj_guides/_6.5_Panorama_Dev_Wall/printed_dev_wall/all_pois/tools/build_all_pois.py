"""ALL the Panorama's POIs (the source site's 150 monuments) for framework tests: categories, a 3-level hierarchy, 1755 badge,
panel cm, face cm and face-local metres on the three prints, test tags (size, clusters, overlaps, edges), anchor candidates."""
import json, re, math, unicodedata, collections, csv, os
import xml.etree.ElementTree as ET
import numpy as np

OUT = "/home/claude/allpois/"
H = json.load(open("/home/claude/full/out/panorama_site_hotspots_panelframe.json"))["hotspots"]
ROOT = ET.fromstring(open("/home/claude/hs/hotspots.xml", encoding="utf-8").read().lstrip("﻿"))
COLOR = {h.get("ID"): h.get("FILLCOLOR") for h in ROOT.iter("HOTSPOT")}
DRAFT = json.load(open("/home/claude/print/printed_set/printed_dev_wall_pois.json"))
FACES = [dict(id=f["id"], x0=f["x0_cm"], w=f["panel_w_cm"], printed_w=f["w_cm"], scale=f["panel_w_cm"] / f["w_cm"],
              pdf=f["print_pdf"], rectified=f["rectified"]) for f in DRAFT["faces"]]
FACE_ORDER = {"print_v2_a": 0, "print_v2_b": 1, "print_v1_c": 2}
FACES.sort(key=lambda f: FACE_ORDER[f["id"]])
# v1-C face cm are exact from the print's own transform (draft set); for the others face cm = panel - x0
DRAFT_FACE = {p["site_id"]: p for p in DRAFT["places"]}
MON = {(o["face"], o["site_id"]): o for o in json.load(open("/home/claude/print/printed_faces_monuments.json"))}
FKEY = {"print_v2_a": "A", "print_v2_b": "B", "print_v1_c": "v1C"}

# kit ids (proj_guides/_6.5 places.csv csv_id -> id) and the 26 drafts: ids are stable, never renamed
KIT = {18: "paco_da_ribeira", 109: "forte_de_sao_joao", 130: "chafariz_de_apolo", 197: "tribunal_da_vedoria", 104: "castelo_de_sao_jorge",
       102: "se_de_lisboa", 127: "terreiro_do_trigo", 114: "alfandega_das_sete_casas", 69: "convento_de_sao_jose_de_ribamar",
       134: "ponte_do_ribeiro_de_alges", 112: "torre_de_belem", 42: "quinta_do_duque_de_cadaval", 63: "convento_do_bom_sucesso",
       62: "mosteiro_dos_jeronimos", 33: "palacio_dos_duques_de_aveiro", 66: "mosteiro_de_sao_bento_da_saude", 79: "noviciado_da_cotovia",
       169: "baluarte_da_porta_do_po", 159: "casas_de_salvador_correia_de_sa", 115: "armazens_da_companhia_geral_do_comercio",
       141: "palacio_dos_sousa_calhariz"}
DRAFT_IDS = {p["site_id"]: p["id"] for p in DRAFT["places"]}

ROYAL = {18, 44, 120, 197, 151, 119}
CIVIL_ECON = {115, 175}
EQUIP_ECON = {114, 122, 195, 180, 123}
OTHER_MIL = {124}
HUBS = {104, 102, 18, 112, 62, 80, 100, 46, 109, 66}   # _0_work_plan's ten heroes present on the panel (+ São Bento, the hub of print v2-B)
BADGE = {  # sourced 2026-12-12 (printed_dev_wall/README.md §4); Paço from the kit
    18: ("destroyed", "kit (_6.5 paco_da_ribeira.json)"), 88: ("destroyed", "VisitPortugal"), 112: ("partial_damage", "Google Arts & Culture"),
    62: ("partial_damage", "Wikipedia"), 104: ("partial_damage", "Infopédia; castelodesaojorge.pt"), 102: ("partial_damage", "Wikipedia 1755"),
    80: ("partial_damage", "Wikipedia 1755"), 66: ("partial_damage", "Wikipedia; ancient-history-sites")}
CAT_SITE = {"orange": "Civil", "purple": "Religiosa", "green": "Militar", "brown": "Equipamentos", "black": "Outros"}


def category(sid, color, name):
    if color == "purple": return "religious"
    if color == "green": return "military"
    if color == "orange": return "royal_government" if sid in ROYAL else "economic" if sid in CIVIL_ECON else "residential"
    if color == "brown": return "economic" if sid in EQUIP_ECON else "infrastructure"
    return "military" if sid in OTHER_MIL else "squares_landscape"


def slug(s):
    s = unicodedata.normalize("NFKD", s).encode("ascii", "ignore").decode().lower()
    s = re.sub(r"\(.*?\)|\[.*?\]", " ", s)
    s = s.replace("n. sra.", "nossa senhora").replace("sra.", "senhora").replace("s. ", "sao ").replace("sta.", "santa").replace("qta.", "quinta")
    return re.sub(r"[^a-z0-9]+", "_", s).strip("_")[:60]


EN = [(r"^Mosteiro de ", "Monastery of "), (r"^Mosteiro ", "Monastery "), (r"^Convento de ", "Convent of "), (r"^Convento do ", "Convent of the "),
      (r"^Convento da ", "Convent of the "), (r"^Convento das ", "Convent of the "), (r"^Igreja de ", "Church of "), (r"^Igreja da ", "Church of the "),
      (r"^Igreja das ", "Church of the "), (r"^Ermida de ", "Chapel of "), (r"^Ermida do ", "Chapel of the "), (r"^Ermida ", "Chapel "),
      (r"^Palácio dos ", "Palace of the "), (r"^Palácio do ", "Palace of the "), (r"^Palácio de ", "Palace of "), (r"^Palácio e ", "Palace and "),
      (r"^Palácio ", "Palace "), (r"^Quinta dos ", "Estate of the "), (r"^Quinta do ", "Estate of the "), (r"^Quinta da ", "Estate of the "),
      (r"^Quinta de ", "Estate of "), (r"^Qta\. dos ", "Estate of the "), (r"^Casas de ", "Houses of "), (r"^Casas do ", "Houses of the "),
      (r"^Casas ", "Houses "), (r"^Casa d[oa]s? ", "House of the "), (r"^Forte d[aeo]s? ", "Fort of "), (r"^Baluarte d[aeo]s? ", "Bastion of "),
      (r"^Ponte d[aeo]s? ", "Bridge of "), (r"^Chafariz d[aeo]s? ", "Fountain of "), (r"^Cruz d[aeo]s? ", "Cross of "), (r"^Arco d[aeo]s? ", "Arch of "),
      (r"^Torre de ", "Tower of "), (r"^Capela ", "Chapel "), (r"^Colégio ", "College "), (r"^Paço ", "Palace "), (r"N\. Sra\.", "Our Lady"),
      (r" S\. ", " São "), (r"^Tercenas d[aeo]s? ", "Stores of "), (r"^Armazéns d[aeo]s? ", "Warehouses of the ")]
EN_FIXED = {112: "Belém Tower", 62: "Jerónimos Monastery", 104: "St George's Castle and the Alcáçova Palace", 102: "Lisbon Cathedral (Sé)",
            18: "The Ribeira Palace", 124: "Ribeira das Naus (royal shipyard)", 127: "Terreiro do Trigo (grain market square)",
            122: "Ribeira Market", 114: "Customs House (Alfândega das Sete Casas)", 151: "The Limoeiro (prison)", 17: "Casa dos Bicos",
            111: "The Fernandine Wall", 66: "Monastery of São Bento da Saúde", 100: "Church of São Roque and the Jesuit house",
            80: "Monastery of São Vicente de Fora", 46: "Convent of Madre de Deus", 109: "São João Fort (Terreiro do Paço)"}


def en_name(sid, pt):
    if sid in EN_FIXED: return EN_FIXED[sid]
    s = pt
    for a, b in EN: s = re.sub(a, b, s)
    return s


def size_class(w, h):
    a = w * h
    if a < 30 or min(w, h) < 4: return "tiny"
    if a < 150: return "small"
    if a < 1000: return "medium"
    return "large"


def main():
    os.makedirs(OUT, exist_ok=True)
    pois = []
    used = set(KIT.values()) | set(DRAFT_IDS.values())    # stable ids first: a new slug never takes a kit or draft id
    for h in H:
        sid = h["site_id"]; name = h["name"].strip(); color = COLOR[str(sid)]
        pid = KIT.get(sid) or DRAFT_IDS.get(sid)
        if not pid:
            pid = slug(name)
            if pid in used:   # a namesake: keep the bracketed place in the id (Forte de S. João (Junqueira))
                pid = re.sub(r"[^a-z0-9]+", "_", slug(name.replace("(", " ").replace(")", " ").replace("[", " ").replace("]", " "))).strip("_")[:60]
            while pid in used: pid += "_2"
            used.add(pid)
        b = h["bbox_cm"]; w, hh = b[2] - b[0], b[3] - b[1]
        cat = category(sid, color, name)
        sz = size_class(w, hh)
        if sid in HUBS: lvl, why = 1, "hub: one of the plan's hero buildings"
        elif cat == "religious" and re.match(r"(Mosteiro|Convento|Igreja|Sé|Colégio|Noviciado)", name) and w * hh >= 150: lvl, why = 2, "a major church or convent"
        elif cat in ("royal_government", "military") and w * hh >= 150: lvl, why = 2, "a royal or military landmark"
        elif w * hh >= 500: lvl, why = 2, "a large building or complex"
        else: lvl, why = 3, "a small or minor place"
        badge, ev = BADGE.get(sid, ("unknown_damage", "TO RESEARCH"))
        p = dict(id=pid, site_id=sid, name_pt=name, name_en=en_name(sid, name), name_en_status="checked" if sid in EN_FIXED else "mechanical draft",
                 category=cat, site_category=CAT_SITE[color], level=lvl, level_key=f"level_{lvl}", level_why=why,
                 badge_1755=badge, badge_evidence=ev,
                 panel_cm=dict(cx=h["center_cm"][0], cy=h["center_cm"][1], x0=b[0], y0=b[1], x1=b[2], y1=b[3], w=round(w, 1), h=round(hh, 1)),
                 polygon_panel_cm=h["polygon_cm"], size_class=sz, label_chars=len(name),
                 face=None, face_cm=None, face_local_m=None, sheet=None, on_print="no", in_kit=sid in KIT, in_drafts=sid in DRAFT_IDS)
        for f in FACES:
            key = (FKEY[f["id"]], sid)
            if key in MON:
                m = MON[key]
                if sid in DRAFT_FACE and DRAFT_FACE[sid]["face"] == f["id"]:
                    fc = DRAFT_FACE[sid]["face_cm"]   # the Sé's tightened box lives here
                    x0, x1, y0, y1 = fc["x0"], fc["x1"], fc["y0"], fc["y1"]
                else:
                    x0, x1, y0, y1 = m["x0"], m["x1"], m["y0"], m["y1"]
                cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
                if not (0 <= cx <= f["printed_w"]): continue
                p.update(face=f["id"], on_print="full" if m["inside"] == "full" else "partial",
                         face_cm=dict(cx=round(cx, 1), cy=round(cy, 1), x0=x0, y0=y0, x1=x1, y1=y1),
                         face_local_m=dict(x=round(cx / 100, 4), y=round(-cy / 100, 4), z=0.0),
                         sheet=f"L{min(4, int(cy // 28.5) + 1)}-C{int(cx // 40) + 1}")
                if sid in DRAFT_FACE:   # keep the panel centre consistent with the draft (Sé)
                    pc = DRAFT_FACE[sid]["panel_cm"]; p["panel_cm"].update(cx=pc["cx"], cy=pc["cy"])
        pois.append(p)
    # test tags: neighbours, clusters (centres < 12 cm), box overlaps
    C = np.array([[p["panel_cm"]["cx"], p["panel_cm"]["cy"]] for p in pois])
    D = np.hypot(C[:, None, 0] - C[None, :, 0], C[:, None, 1] - C[None, :, 1]); np.fill_diagonal(D, 1e9)
    parent = list(range(len(pois)))
    def find(i):
        while parent[i] != i: parent[i] = parent[parent[i]]; i = parent[i]
        return i
    for i, j in zip(*np.where(D < 12)):
        parent[find(i)] = find(j)
    groups = collections.defaultdict(list)
    for i in range(len(pois)): groups[find(i)].append(i)
    cl_id = {}; n = 0
    for g in sorted(groups.values(), key=lambda g: C[g, 0].min()):
        if len(g) > 1:
            n += 1
            for i in g: cl_id[i] = f"cluster_{n:02d}"
    for i, p in enumerate(pois):
        b = p["panel_cm"]; ov = []
        for j, q in enumerate(pois):
            if i == j: continue
            c = q["panel_cm"]
            if b["x0"] < c["x1"] and c["x0"] < b["x1"] and b["y0"] < c["y1"] and c["y0"] < b["y1"]: ov.append(q["id"])
        tags = [p["size_class"]]
        if p["level"] == 1: tags.append("hub")
        if max(b["w"], b["h"]) / max(0.1, min(b["w"], b["h"])) >= 5: tags.append("long_thin")
        if i in cl_id: tags.append("cluster")
        if ov: tags.append("overlap")
        if p["on_print"] == "partial": tags.append("edge_cut")
        if p["label_chars"] > 40: tags.append("long_label")
        if p["badge_1755"] != "unknown_damage": tags.append("badge_sourced")
        p.update(nearest_cm=round(float(D[i].min()), 1), neighbours_20cm=int((D[i] < 20).sum()), cluster=cl_id.get(i), overlaps=ov, test_tags=tags)
    # anchors: per face, 4 compact, fully printed POIs nearest the face's four corners (inset 12 cm)
    anchors = {}
    for f in FACES:
        on = [p for p in pois if p["face"] == f["id"] and p["on_print"] == "full"]
        for rule in (lambda p: p["panel_cm"]["w"] <= 25 and p["panel_cm"]["h"] <= 25 and not p["overlaps"],
                     lambda p: p["panel_cm"]["w"] <= 25 and p["panel_cm"]["h"] <= 25,
                     lambda p: p["panel_cm"]["w"] <= 50 and p["panel_cm"]["h"] <= 40):
            cand = [p for p in on if rule(p)]
            if len(cand) >= 4: break
        W = f["printed_w"]; chosen = []
        for (tx, ty) in ((12, 12), (W - 12, 12), (12, 102), (W - 12, 102)):
            best = min((p for p in cand if p["id"] not in chosen), key=lambda p: math.hypot(p["face_cm"]["cx"] - tx, p["face_cm"]["cy"] - ty))
            chosen.append(best["id"])
        anchors[f["id"]] = chosen
        for p in pois:
            if p["id"] in chosen: p["anchor_for"] = f["id"]; p["test_tags"].append("anchor")
    pois.sort(key=lambda p: p["panel_cm"]["cx"])
    meta = dict(
        what="All the Grande Panorama's POIs (the source site's 150 monuments) for framework tests. DRAFT 2026-12-14, not content.",
        frames=dict(panel_cm="x right along the whole panel from its west end, y down from its top (0-114); the _6.5 panel frame",
                    face_cm="the same from a print's top-left corner; panel_x = face.x0_cm + face_x x face.scale",
                    face_local_m="metres from the print's top-left corner: x = face_cx/100, y = -face_cy/100, z = 0 (WallFaceRule.Position for a free-standing face)"),
        faces=[dict(id=f["id"], x0_cm=f["x0"], panel_w_cm=f["w"], printed_w_cm=f["printed_w"], h_cm=114.0, scale=round(f["scale"], 4),
                    pdf=f["pdf"], rectified=f["rectified"], face_image=f"Content/PanoramaWall/Faces/face_{f['id']}.png", anchors=anchors[f["id"]]) for f in FACES],
        levels={"level_1": "hub (10, the plan's heroes)", "level_2": "major church/convent, royal or military landmark, large building",
                "level_3": "small or minor place"},
        categories={"royal_government": "Civil: royal palaces, the court, the prison, the Tower's governor",
                    "residential": "Civil: noble palaces, quintas, houses", "economic": "trade and harbour: customs, market, stores, warehouses, tide mill",
                    "infrastructure": "fountains, bridges, baths", "religious": "churches, convents, monasteries, chapels",
                    "military": "castle, forts, bastions, towers, walls, the royal shipyard", "squares_landscape": "squares, crosses, arches"},
        sources="positions: lisboaemazulejo.fcsh.unl.pt hotspots, mapped to the panel frame (rectify_full.py); 1755 badges: printed_dev_wall/README.md §4",
        counts=dict(total=len(pois), on_a_print=sum(p["face"] is not None for p in pois)))
    json.dump(dict(meta=meta, pois=pois), open(OUT + "panorama_all_pois.json", "w"), indent=1, ensure_ascii=False)
    cols = ["id", "site_id", "name_pt", "name_en", "category", "site_category", "level_key", "badge_1755", "badge_evidence", "panel_cx", "panel_cy",
            "w_cm", "h_cm", "size_class", "face", "on_print", "face_cx", "face_cy", "local_x_m", "local_y_m", "sheet", "cluster", "nearest_cm",
            "neighbours_20cm", "overlaps", "test_tags", "anchor_for", "in_kit", "in_drafts"]
    with open(OUT + "panorama_all_pois.csv", "w", newline="", encoding="utf-8-sig") as fh:
        w = csv.writer(fh, delimiter=";"); w.writerow(cols)
        for p in pois:
            fc, lm = p["face_cm"] or {}, p["face_local_m"] or {}
            row = [p["id"], p["site_id"], p["name_pt"], p["name_en"], p["category"], p["site_category"], p["level_key"], p["badge_1755"], p["badge_evidence"],
                   p["panel_cm"]["cx"], p["panel_cm"]["cy"], p["panel_cm"]["w"], p["panel_cm"]["h"], p["size_class"], p["face"] or "", p["on_print"],
                   fc.get("cx", ""), fc.get("cy", ""), lm.get("x", ""), lm.get("y", ""), p["sheet"] or "", p["cluster"] or "", p["nearest_cm"],
                   p["neighbours_20cm"], ",".join(p["overlaps"]), ",".join(p["test_tags"]), p.get("anchor_for", ""), p["in_kit"], p["in_drafts"]]
            w.writerow([str(v).replace(".", ",") if isinstance(v, float) else v for v in row])
    c = collections.Counter
    print("total", len(pois), "| on a print", meta["counts"]["on_a_print"])
    print("categories", dict(c(p["category"] for p in pois)))
    print("levels", dict(c(p["level_key"] for p in pois)))
    for f in FACES:
        L = [p for p in pois if p["face"] == f["id"]]
        print(f["id"], len(L), dict(c(p["category"] for p in L)), dict(c(p["level_key"] for p in L)), "anchors", anchors[f["id"]])
    print("tags", dict(c(t for p in pois for t in p["test_tags"])))
    print("clusters", len({p["cluster"] for p in pois if p["cluster"]}))


if __name__ == "__main__":
    main()
