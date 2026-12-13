# Writes the printed dev wall's data (wall, 3 printed sections, places, the Castelo's draft card and media) in kit format.
# Usage: python import_printed_wall.py <out Data folder> <LivingRoom Data folder>
# Then load + Save the folder once through the POI Editor (WallDataStore): the migrator lifts every file to its current version.
#   - places: the 26 printed drafts + the kit places they do not share (Paco da Ribeira excluded: on no print, its card needs media,
#     terms and a tour not imported); a shared id is merged: the draft is the base, kit-only keys stay, search_keywords unioned.
#   - position: panel cm -> the plane wall's metres (x / 100, -y / 100, 0; ZonePlaces' convention); region knots stay in cm.
#   - zones: the printed sections replace the kit's v3 ones (draft [x, y] knots -> {x, y}); faces go into wall.json > plane.faces.
import json
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
KIT = os.path.dirname(HERE)
DRAFTS = os.path.join(KIT, "printed_dev_wall", "drafts")
CASTELO = "castelo_de_sao_jorge"
EXCLUDED = {"paco_da_ribeira"}
LAMP_BLOCKS = ["block_1", "block_29", "block_33", "block_56", "block_55", "block_58", "block_60"]


def load(path):
    with open(path, encoding="utf-8") as f:
        return json.load(f)


def save(path, doc):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        json.dump(doc, f, ensure_ascii=False, indent=2)
        f.write("\n")


def words(en, pt):
    return [{"key": "en|expert", "value": en}, {"key": "en|fun", "value": en},
            {"key": "pt|expert", "value": pt}, {"key": "pt|fun", "value": pt}]


def place_from(doc):
    doc = dict(doc)
    p = doc.get("position")
    if p is not None:
        doc["position"] = {"x": round(p["x"] / 100.0, 5), "y": round(-p["y"] / 100.0, 5), "z": 0.0}
    for r in doc.get("regions", []):
        r.pop("name", None)
    return doc


def merged_places():
    kit = {f[:-5]: load(os.path.join(KIT, "places", f)) for f in os.listdir(os.path.join(KIT, "places")) if f.endswith(".json")}
    drafts = {f[:-5]: load(os.path.join(DRAFTS, "places", f)) for f in os.listdir(os.path.join(DRAFTS, "places")) if f.endswith(".json")}
    merged, shared = {}, []
    for pid, k in kit.items():
        if pid in EXCLUDED:
            continue
        if pid in drafts:
            d = dict(drafts[pid])
            for key, value in k.items():
                if key not in d:
                    d[key] = value
            d["search_keywords"] = sorted(set(k.get("search_keywords", [])) | set(drafts[pid].get("search_keywords", [])))
            merged[pid] = d
            shared.append(pid)
        else:
            merged[pid] = k
    for pid, d in drafts.items():
        merged.setdefault(pid, d)
    return {pid: place_from(d) for pid, d in merged.items()}, sorted(shared)


def castelo_card(lamp_data):
    lamp = load(os.path.join(lamp_data, "places", "lamp.json"))
    by_key = {b["key"]: b for b in lamp["card"]["blocks"]}
    blocks = []
    for n, key in enumerate(LAMP_BLOCKS, 1):
        b = json.loads(json.dumps(by_key[key]))
        b["key"] = "block_" + str(n)
        if b["kind"] == "before_after":
            for f in b["fields"]:
                if f["key"] == "heading":
                    f["text"] = words("The castle, then and now", "O castelo, antes e agora")
                if f["key"] == "before":
                    f["asset"] = "images/castle_then.jpg"
                if f["key"] == "after":
                    f["asset"] = "images/castle_now.jpg"
        blocks.append(b)
    return {"blocks": blocks, "last_block_number": len(blocks)}


def castelo_media():
    rid = lambda n: "m_" + CASTELO + "_" + str(n)
    home = "poi:" + CASTELO
    recs = [
        {"id": rid(1), "kind": "picture", "file": "images/castle_hero.jpg", "name": "Wide photo: towers and walls",
         "caption": words("The castle's towers and walls on the hill.", "As torres e as muralhas do castelo na colina."),
         "regions": [
             {"id": "d1a0001", "name": words("The Cathedral below", "A Sé, lá em baixo"), "rect": [0.62, 0.55, 0.2, 0.3],
              "opens": "poi:se_de_lisboa"},
             {"id": "d1a0002", "name": words("See it on film", "Ver em vídeo"), "rect": [0.2, 0.2, 0.25, 0.3],
              "opens": home + "/m:" + rid(5)}]},
        {"id": rid(2), "kind": "picture", "file": "images/castle_gallery_3.jpg", "name": "Tall photo: Dom Fradique Gate"},
        {"id": rid(3), "kind": "picture", "file": "images/castle_then.jpg", "name": "Then: the castle on the Panorama",
         "then_now": {"now": rid(4)}, "when": [{"axis": "", "from": "1700", "to": "1755"}]},
        {"id": rid(4), "kind": "picture", "file": "images/castle_now.jpg", "name": "Now: the castle hill from the river"},
        {"id": rid(5), "kind": "video", "file": "video/lisbon_square_castle_55s.mp4", "name": "Short video", "length": 55},
        {"id": rid(6), "kind": "audio", "file": "audio/guide_castle_en.mp3", "name": "Audio guide with chapters",
         "chapters": [{"at": 0.0, "name": words("The hill", "A colina")},
                      {"at": 14.6, "name": words("Before Portugal", "Antes de Portugal")},
                      {"at": 29.9, "name": words("The first king", "O primeiro rei")}]},
        {"id": rid(7), "kind": "model", "file": "default:azulejo_arch", "name": "3D stand-in: the stone arch"},
        {"id": rid(8), "kind": "panorama", "file": "default:tiled_room_360", "name": "360 stand-in: a tiled room",
         "panorama": {"name": words("The tiled room", "A sala de azulejos")}},
        {"id": rid(9), "kind": "animation", "name": "Animation: the sky breathes",
         "animation": {"base": {"p": CASTELO}, "preset": "wl_flow_sky"}},
    ]
    for r in recs:
        r["format"] = "media"
        r["version"] = 1
    return recs


PT_LABELS = {"religious": "Religioso", "military": "Militar", "residential": "Residencial", "economic": "Económico",
             "infrastructure": "Infraestrutura", "intact": "Intacto", "partial_damage": "Danos parciais", "destroyed": "Destruído",
             "unknown_damage": "Danos por saber", "lost": "Perdido", "unknown": "Por saber"}


def markers_from(lamp_data):
    # The LivingRoom's marker look with the Panorama's own sizes (HANDOFF section 5.4), the seventh category, PT labels in PT
    m = load(os.path.join(lamp_data, "markers.json"))
    for level, cm in zip(m["hierarchy_levels"], [9.0, 7.0, 6.0, 5.0, 4.0]):
        level["size_cm"] = cm
    m["category_styles"].append({"color_hex": "#78C878", "details": "Squares, quays, crosses and arches: open spaces and landmarks",
                                 "icon_key": "IconAnchor", "key": "squares_landscape", "symbol": "anchor",
                                 "label": [{"key": "en", "value": "Squares & landmarks"}, {"key": "pt", "value": "Praças e marcos"}]})
    for row in m["category_styles"] + m["badge_categories"] + m["outline_levels"]:
        for cell in row["label"]:
            if cell["key"] == "pt" and row["key"] in PT_LABELS:
                cell["value"] = PT_LABELS[row["key"]]
    return m


def main(out, lamp_data):
    save(os.path.join(out, "markers.json"), markers_from(lamp_data))
    for f in ("card.json", os.path.join("words", "card.json")):
        save(os.path.join(out, f), load(os.path.join(lamp_data, f)))
    places, shared = merged_places()
    c = places[CASTELO]
    c["soon"] = False
    c["card"] = castelo_card(lamp_data)
    recs = castelo_media()
    c["media"] = {"items": [r["id"] for r in recs]}
    for pid, doc in places.items():
        save(os.path.join(out, "places", pid + ".json"), doc)
    for r in recs:
        save(os.path.join(out, "media", r["id"] + ".json"), r)
    for f in os.listdir(os.path.join(DRAFTS, "zones")):
        zone = load(os.path.join(DRAFTS, "zones", f))
        zone["shape"]["knots"] = [{"x": k[0], "y": k[1]} for k in zone["shape"]["knots"]]
        save(os.path.join(out, "zones", f), zone)
    faces = []
    for f in load(os.path.join(DRAFTS, "faces_draft.json"))["faces"]:
        faces.append({k: f[k] for k in ("id", "name", "x0_cm", "w_cm", "h_cm", "section", "joins", "turn_deg", "map")})
    order = sorted(places, key=lambda pid: places[pid]["position"]["x"])
    wall = {"format": "wall", "version": 1, "wall_id": "panorama", "wall_name": "Grande Panorama de Lisboa (printed dev wall)",
            "media_resources_path": "Panorama/CardMedia",
            "plane": {"w": 2393.4, "h": 114.0, "cm_per_unit": 1.0, "faces": faces}, "place_order": order}
    save(os.path.join(out, "wall.json"), wall)
    print("places", len(places), "merged", len(shared), ":", ", ".join(shared))
    print("media records", len(recs), "zones", len(os.listdir(os.path.join(DRAFTS, "zones"))), "faces", len(faces))


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
