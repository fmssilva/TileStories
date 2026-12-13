"""Draft place / zone / face files for the printed dev wall (v1-C, v2-A, v2-B), in the _6.5 kit's canonical form."""
import json, os
from jsonschema import Draft202012Validator
from referencing import Registry, Resource

SRC = "/home/claude/print/printed_set/printed_dev_wall_pois.json"
OUT = "/home/claude/print/printed_set/drafts/"
SCH = "/mnt/user-data/uploads/TileStories/proj_guides/_6.3_M1_Data_Kit/schemas/"

SUMMARY = {
    "castelo_de_sao_jorge": "Lisbon's castle on its highest hill, with the Alcáçova royal palace inside its walls.",
    "se_de_lisboa": "Lisbon's cathedral, with its two front towers.",
    "sao_vicente_de_fora": "The monastery church of São Vicente de Fora, east of the castle.",
    "conceicao_velha": "A Manueline church by the river; its portal is the part that survived 1755.",
    "limoeiro": "The Limoeiro, the city's prison.",
    "terreiro_do_trigo": "The grain market square by the river.",
    "casa_das_carnes": "The meat market and royal butchery by the river.",
    "convento_de_santa_monica": "The convent of Santa Mónica.",
    "torre_de_belem": "The fortified tower that guarded the entrance to the Tagus.",
    "mosteiro_dos_jeronimos": "The Manueline monastery of Santa Maria de Belém.",
    "quinta_do_duque_de_cadaval": "A country estate of the Dukes of Cadaval, at Pedrouços.",
    "convento_do_bom_sucesso": "The convent of Nossa Senhora do Bom Sucesso, with its domed church.",
    "casa_do_governador_da_torre": "The house of the governor of the Belém Tower, beside it.",
    "quinta_condes_de_santa_cruz": "The estate of the Counts of Santa Cruz, later of the Dukes of Aveiro.",
    "quinta_da_praia": "Quinta da Praia, an estate of the Counts of São Lourenço.",
    "ponte_do_ribeiro_de_alges": "A bridge over the Algés stream.",
    "ermida_de_santo_cristo": "A small hilltop chapel of Santo Cristo.",
    "mosteiro_de_sao_bento_da_saude": "The Benedictine monastery that became Portugal's parliament in 1834.",
    "noviciado_da_cotovia": "The Jesuits' novitiate; after 1759 the Royal College of Nobles, then the Escola Politécnica.",
    "palacio_de_santos": "The palace of the Marquises of Abrantes; the French Embassy today.",
    "igreja_de_santos_o_velho": "The church of Santos-o-Velho.",
    "convento_das_bernardas": "The convent of the Bernardas (Nossa Senhora da Nazaré).",
    "convento_da_esperanca": "The convent of Nossa Senhora da Piedade da Esperança.",
    "tercenas_de_santos": "Riverside stores (tercenas) at Santos.",
    "palacio_almada_carvalhais": "The Almada Carvalhais palace.",
    "cruz_de_buenos_aires": "A cross on the hill of Buenos Aires.",
}
# today: only where a source was read (see the README's §4); state from the place.schema enum
TODAY = {
    "torre_de_belem": ("standing", "Belém Tower", "a Torre de Belém"),
    "mosteiro_dos_jeronimos": ("standing", "the Jerónimos Monastery", "o Mosteiro dos Jerónimos"),
    "castelo_de_sao_jorge": ("altered", "St George's Castle", "o Castelo de São Jorge"),
    "se_de_lisboa": ("altered", "Lisbon Cathedral", "a Sé de Lisboa"),
    "conceicao_velha": ("altered", "the Church of Conceição Velha", "a Igreja da Conceição Velha"),
    "mosteiro_de_sao_bento_da_saude": ("altered", "the Assembleia da República (São Bento Palace)", "a Assembleia da República (Palácio de São Bento)"),
    "palacio_de_santos": ("standing", "the French Embassy (Palácio de Santos)", "a Embaixada de França (Palácio de Santos)"),
}
STATUS = {"partial_damage": "partial_damage", "destroyed": "destroyed", "intact": "intact", "unknown_damage": "unknown"}
SECTION = {"print_v1_c": "castelo_se", "print_v2_a": "belem_torre_jeronimos", "print_v2_b": "santos_sao_bento"}
KIT_IDS = {"torre_de_belem", "mosteiro_dos_jeronimos", "quinta_do_duque_de_cadaval", "convento_do_bom_sucesso",
           "ponte_do_ribeiro_de_alges", "mosteiro_de_sao_bento_da_saude", "noviciado_da_cotovia",
           "castelo_de_sao_jorge", "se_de_lisboa", "terreiro_do_trigo"}


def T(en, pt): return [{"key": "en", "value": en}, {"key": "pt", "value": pt}]


def main():
    d = json.load(open(SRC)); os.makedirs(OUT + "places", exist_ok=True); os.makedirs(OUT + "zones", exist_ok=True)
    reg = Registry().with_resources([(f, Resource.from_contents(json.load(open(SCH + f)))) for f in
                                     ("place.schema.json", "common.schema.json", "zone.schema.json", "wall.schema.json")])
    vp = Draft202012Validator(json.load(open(SCH + "place.schema.json")), registry=reg)
    vz = Draft202012Validator(json.load(open(SCH + "zone.schema.json")), registry=reg)
    errs = 0
    for p in d["places"]:
        b, f = p["panel_cm"], p["face_cm"]
        unknown = p["badge_1755"] == "unknown_damage"
        rec = {
            "format": "place", "version": 1, "id": p["id"], "name": p["name_pt"],
            "summary": SUMMARY[p["id"]],
            "category": p["category"], "hierarchy_level_key": p["level"],
            "position": {"x": b["cx"], "y": b["cy"]},
            "regions": [{"default_corner": "sharp", "key": "shape_1", "name": "Outline", "role": "outline", "type": "polygon",
                         "knots": [{"x": b["x0"], "y": b["y0"]}, {"x": b["x1"], "y": b["y0"]},
                                   {"x": b["x1"], "y": b["y1"]}, {"x": b["x0"], "y": b["y1"]}]}],
            "search_keywords": [p["name_en"]],
            "has_status": True, "badge_category": p["badge_1755"], "status_level_key": STATUS[p["badge_1755"]],
            "soon": True,
            "note": (f"DRAFT 2026-12-13 · printed dev wall · face {p['face']} (section {SECTION[p['face']]}) · site id {p['site_id']} · "
                     f"face-local cm: centre {f['cx']}, {f['cy']}; box x {f['x0']}-{f['x1']}, y {f['y0']}-{f['y1']} · sheet {p['sheet']} · "
                     f"1755 badge: {p['badge_evidence']}" + (f" · {p['note']}" if p["note"] else "") +
                     (" · partial: cut by the print's edge" if p["partial"] else "") +
                     (" · same id as the kit's places/ file: merge, do not duplicate" if p["id"] in KIT_IDS else "") +
                     (f" · history: {p['history']}" if p["history"] else "")),
        }
        if unknown: rec["status_unknown"] = True
        if p["id"] in TODAY:
            st, en, pt = TODAY[p["id"]]; rec["today"] = {"state": st, "name": T(en, pt)}
        for e in vp.iter_errors(rec): errs += 1; print("PLACE", p["id"], e.message)
        json.dump(rec, open(OUT + f"places/{p['id']}.json", "w"), indent=2, ensure_ascii=False, sort_keys=True)
    names = {"castelo_se": ("The Castle and the Cathedral", "Castelo e Sé"),
             "belem_torre_jeronimos": ("Belém: the Tower and the Jerónimos", "Belém: a Torre e os Jerónimos"),
             "santos_sao_bento": ("Santos, Madragoa and São Bento", "Santos, Madragoa e São Bento")}
    faces = []
    for f in d["faces"]:
        sec = SECTION[f["id"]]; x0, w = f["x0_cm"], f["panel_w_cm"]
        z = {"format": "zone", "version": 1, "id": sec, "kind": "section", "name": T(*names[sec]),
             "shape": {"type": "rect", "knots": [[x0, 0.0], [round(x0 + w, 1), 114.0]]}}
        for e in vz.iter_errors(z): errs += 1; print("ZONE", sec, e.message)
        json.dump(z, open(OUT + f"zones/{sec}.json", "w"), indent=2, ensure_ascii=False, sort_keys=True)
        faces.append({"id": f["id"], "name": f["name"], "x0_cm": x0, "w_cm": w, "h_cm": 114.0, "section": sec,
                      "joins": "", "turn_deg": 0.0, "map": "",
                      "print": {"pdf": f["print_pdf"], "printed_w_cm": f["w_cm"], "rectified": f["rectified"],
                                "face_image": f"Content/PanoramaWall/Faces/face_{f['id']}.png"}})
    json.dump({"faces": faces}, open(OUT + "faces_draft.json", "w"), indent=2, ensure_ascii=False)
    print("places", len(d["places"]), "zones", len(faces), "schema errors", errs)


if __name__ == "__main__":
    main()
