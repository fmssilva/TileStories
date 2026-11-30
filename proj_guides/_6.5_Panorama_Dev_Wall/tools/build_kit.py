"""Build the Panorama dev wall kit: places.csv, places/<id>.json, zones/<section>.json, wall.json, media/pois/paco_da_ribeira.json,
fallback_v1/places/paco_da_ribeira.json, media_needed.csv and the previews (zones/zone_<n>_places.jpg, wall_preview.jpg).

Usage: python build_kit.py <dir with zone_1.png, zone_2.png, zone_3.png from make_zone_images.py>
Reads (read only): the v3 CSV, the overview strip, the Lab's voice set index. Writes only inside this kit.
Canonical JSON as the M1 kit (livingroom_split.py): header first, then keys sorted, 2-space indent, LF, UTF-8 without BOM, defaults dropped.
Ids are stable: never change them (an id is set at creation, never renamed, never reused).
"""
import csv, io, json, os, sys
from PIL import Image, ImageDraw, ImageFont
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import paco_content as P

Image.MAX_IMAGE_PIXELS = None
KIT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
WP = "C:/Users/franc/Desktop/TileStories/TileStories/SourceMedia/Panorama/wall_photos/"
CSV_SRC = WP + "TileStories_impressao/v3/TileStories_v3_monumentos_por_zona.csv"
VOICE_SET = "C:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/voicebench/out/azure-ryan-duarte/set.json"
FR = json.load(open(os.path.join(KIT, "tools", "section_frames.json"), encoding="utf-8"))

# the three printed zones = the wall's first three sections (framework 3.2 Zones, kind section)
SECTIONS = {
    "1": {"id": "comercio_castelo_alfama", "name": P.T("Praça do Comércio, the Castle and Alfama", "Praça do Comércio, Castelo e Alfama")},
    "2": {"id": "belem", "name": P.T("Belém", "Belém")},
    "3": {"id": "santos_madragoa_cotovia", "name": P.T("Santos, Madragoa and Cotovia", "Santos, Madragoa e Cotovia")},
}
CATS = ["royal_government", "religious", "military", "residential", "economic", "infrastructure", "squares_landscape"]
# the 20 empty places (+ the Paço): CSV id -> (stable id, EN name, category, level). Levels are suggestions for the LOD tests.
CHOSEN = {
    "1": [(18, "paco_da_ribeira", "The Ribeira Palace", "royal_government", "level_1"),
          (109, "forte_de_sao_joao", "São João Fort (Terreiro do Paço)", "military", "level_2"),
          (130, "chafariz_de_apolo", "Apollo Fountain", "infrastructure", "level_3"),
          (197, "tribunal_da_vedoria", "The Vedoria Court", "royal_government", "level_3"),
          (104, "castelo_de_sao_jorge", "São Jorge Castle and the Alcáçova Palace", "military", "level_1"),
          (102, "se_de_lisboa", "Lisbon Cathedral (the Sé)", "religious", "level_1"),
          (127, "terreiro_do_trigo", "Wheat Yard (Terreiro do Trigo)", "squares_landscape", "level_2"),
          (114, "alfandega_das_sete_casas", "The Seven Houses Customs House", "economic", "level_2")],
    "2": [(69, "convento_de_sao_jose_de_ribamar", "Convent of São José de Ribamar", "religious", "level_2"),
          (134, "ponte_do_ribeiro_de_alges", "Bridge over the Algés Stream", "infrastructure", "level_3"),
          (112, "torre_de_belem", "Belém Tower (St Vincent's Tower)", "military", "level_1"),
          (42, "quinta_do_duque_de_cadaval", "The Duke of Cadaval's Estate (Pedrouços)", "residential", "level_2"),
          (63, "convento_do_bom_sucesso", "Convent of Our Lady of Bom Sucesso", "religious", "level_2"),
          (62, "mosteiro_dos_jeronimos", "Jerónimos Monastery (St Mary of Belém)", "religious", "level_1")],
    "3": [(33, "palacio_dos_duques_de_aveiro", "Palace of the Dukes of Aveiro", "residential", "level_2"),
          (66, "mosteiro_de_sao_bento_da_saude", "São Bento da Saúde Monastery", "religious", "level_1"),
          (79, "noviciado_da_cotovia", "The Cotovia Jesuit Novitiate", "religious", "level_2"),
          (169, "baluarte_da_porta_do_po", "Porta do Pó Bastion", "military", "level_2"),
          (159, "casas_de_salvador_correia_de_sa", "Houses of Salvador Correia de Sá e Benevides", "residential", "level_3"),
          (115, "armazens_da_companhia_geral_do_comercio", "Warehouses of the General Trade Company", "economic", "level_2"),
          (141, "palacio_dos_sousa_calhariz", "Sousa Palace (Calhariz)", "residential", "level_3")],
}
CAT_COL = {"royal_government": (255, 199, 134), "religious": (203, 128, 255), "military": (180, 72, 72), "residential": (255, 159, 252),
           "economic": (143, 94, 72), "infrastructure": (157, 222, 255), "squares_landscape": (120, 200, 120)}
LANGS, AUDS = ["en", "pt"], ["expert", "fun"]


# ---------------------------------------------------------------- helpers
def num(s):
    return float(s.replace(",", "."))


def r1(x):
    return round(float(x) + 0.0, 1)


def strip_x(z, lx):
    t = FR["sections"][z]["strip_x_cm_at_local_cm"]
    i = min(int(lx), len(t) - 2)
    return t[i] + (t[i + 1] - t[i]) * (lx - i)


def panel_x(z, lx):
    return FR["sections"][z]["panel_x0_cm"] + lx


def canon(obj, header=("format", "version", "id", "home")):
    def srt(o):
        if isinstance(o, dict):
            return {k: srt(o[k]) for k in sorted(o)}
        if isinstance(o, list):
            return [srt(v) for v in o]
        return o
    o = srt(obj)
    if isinstance(o, dict):
        o = {**{k: o[k] for k in header if k in o}, **{k: v for k, v in o.items() if k not in header}}
    return json.dumps(o, ensure_ascii=False, indent=2) + "\n"


def write(rel, text, binary=False):
    p = os.path.join(KIT, rel)
    os.makedirs(os.path.dirname(p), exist_ok=True)
    with open(p, "w", encoding="utf-8", newline="\n") as f:
        f.write(text)
    return p


# words: v2 cells (Language x Audience) / v1 per-language lists (the expert cell)
def is_aud(w):
    return isinstance(w, dict) and "expert" in w


def cells(w, v=2):
    if v == 2:
        out = []
        for l in LANGS:
            for a in AUDS:
                t = (w[a] if is_aud(w) else w)[l]
                if t:
                    out.append({"key": f"{l}|{a}", "value": t})
        return out
    src = w["expert"] if is_aud(w) else w
    return [{"lang": l, "value": src[l]} for l in LANGS if src[l]]


def lcells(w, v=2):  # a Language-only word (T)
    return [{"key": l, "value": w[l]} for l in LANGS if w[l]] if v == 2 else [{"lang": l, "value": w[l]} for l in LANGS if w[l]]


def F(key, text=None, value=None, asset=None, number=None, flag=None, items=None, v=2):
    f = {"key": key}
    if text is not None:
        f["text"] = cells(text, v)
    if value not in (None, ""):
        f["value"] = value
    if asset:
        f["asset"] = "media:" + asset
    if number not in (None, 0):
        f["number"] = float(number)
    if flag:
        f["flag"] = True
    if items is not None:
        f["items"] = [{"fields": it} for it in items]
    return f


def rect(x0, y0, x1, y1):
    return [{"x": r1(x0), "y": r1(y0)}, {"x": r1(x1), "y": r1(y0)}, {"x": r1(x1), "y": r1(y1)}, {"x": r1(x0), "y": r1(y1)}]


# ---------------------------------------------------------------- the CSV
def read_csv():
    raw = open(CSV_SRC, encoding="utf-8-sig").read()
    rows = list(csv.DictReader(io.StringIO(raw), delimiter=";"))
    return {(r["zona"], int(r["id"])): r for r in rows}, len(rows)


# ---------------------------------------------------------------- the Paço's card (v2 or v1)
def paco_card(v):
    f = lambda *a, **k: F(*a, v=v, **k)
    H = P.HERO
    blocks = [
        {"key": "block_1", "kind": "header", "variant": "image_parallax", "fields": [
            f("eyebrow", H["eyebrow"]), f("title", H["title"]), f("image", asset=H["pic"]), f("image_2", asset=H["pic2"]),
            f("image_then", asset=H["then"]), f("focus_x", number=H["fx"]), f("focus_y", number=H["fy"])]},
        {"key": "block_2", "kind": "quick_facts", "variant": "grid_hairline", "fields": [
            f("show_category", value="category"),
            f("facts", items=[[f("label", lab), f("value", val)] for lab, val in P.QUICK_FACTS])]},
        {"key": "block_3", "kind": "audio_guide", "variant": "player", "fields": [
            f("chapters", items=[[f("time", value=t), f("title", ti)] for t, ti in P.AUDIO_CHAPTERS])]},
        {"key": "block_4", "kind": "inline", "variant": "pt6", "fields": [f("text", P.INLINE["text"]), f("back", P.INLINE["back"])]},
        {"key": "block_5", "kind": "story", "fields": story_fields(v)},
        {"key": "block_6", "kind": "before_after", "variant": "slider", "fields": [
            f("source", value="pictures"), f("before", asset=P.BEFORE_AFTER["before"]), f("after", asset=P.BEFORE_AFTER["after"]),
            f("before_label", P.BEFORE_AFTER["blabel"]), f("after_label", P.BEFORE_AFTER["alabel"])]},
        {"key": "block_7", "kind": "gallery", "variant": "carousel", "fields": [
            f("caption", P.GALLERY["cap"]), f("pictures", items=[[f("image", asset=m)] for m in P.GALLERY["imgs"]])]},
        {"key": "block_8", "kind": "model_3d", "variant": "turntable", "fields": [
            f("model", asset=P.MODEL_3D["model"]), f("start_yaw", number=P.MODEL_3D["start_yaw"]), f("on_wall", value=P.MODEL_3D["on_wall"])]},
        {"key": "block_9", "kind": "panorama_360", "variant": "drag", "fields": [f("panorama", asset=P.PANO_360["pano"])]},
        {"key": "block_10", "kind": "knowledge_check", "variant": "multiple_choice", "fields": [
            f("questions", items=[[f("question", q["q"])] + [f(f"choice_{i + 1}", c) for i, c in enumerate(q["choices"])]
                                  + [f("answer", number=q["ok"] + 1), f("why", q["why"])] for q in P.QUIZ])]},
        {"key": "block_11", "kind": "practical_info", "variant": "rows", "fields": [
            f("open_row", number=P.PRACTICAL["open_row"] + 1),
            f("rows", items=[[f("label", lab), f("value", val), f("icon", value=ic)] for lab, val, ic in P.PRACTICAL["rows"]])]},
    ]
    return {"blocks": blocks, "last_block_number": 11}


def story_fields(v):
    f = lambda *a, **k: F(*a, v=v, **k)
    m = P.STORY_META
    out = [f("picture", asset=m["pic"]), f("story_kind", value=m["kind"]), f("sure", value=m["sure"]), f("teller", value=m["teller"]),
           f("hook", m["hook"]), f("end_kind", value=m["end_kind"]), f("end_look", m["end_look"]),
           f("sources", items=[[f("by", value=s["by"]), f("title", s["title"]), f("url", value=s["url"])] for s in m["sources"]])]
    items, n = [], 0
    for row in P.STORY_ROWS:
        for el in row["els"]:
            n += 1
            it = [f("id", value=f"el_{n}"), f("row", value=row["id"]), f("element", value=el["element"])]
            if row.get("pattern"):
                it.append(f("pattern", value=row["pattern"]))
            if row.get("kind"):
                it.append(f("row_kind", value=row["kind"]))
            if row.get("style"):
                it.append(f("style", value=row["style"]))
            b = row.get("beat", {})
            if b.get("part"):
                it.append(f("beat_part", value=b["part"]))
            if b.get("len"):
                it.append(f("beat_len", value=b["len"]))
            if b.get("when"):
                it.append(f("beat_when", value=b["when"]))
            if el.get("title"):
                it.append(f("title", el["title"]))
            if el.get("text"):
                it.append(f("text", el["text"]))
            if el.get("media"):
                it.append(f("media", asset=el["media"]))
            for i, mm in enumerate(el.get("medias", [])):
                it.append(f(f"media_{i + 1}", asset=mm))
            if el.get("before"):
                it.append(f("before", asset=el["before"]))
                it.append(f("after", asset=el["after"]))
            if el.get("credit"):
                it.append(f("credit", value=el["credit"]))
            if el.get("cite"):
                it.append(f("cite", value=el["cite"]))
            items.append(it)
    out.append(f("page", items=items))
    out.append(f("element_last_id", number=n))
    return out


def paco_tour(v):
    W = lambda w: cells(w, v)
    ref = lambda r: ("block:" + P.BLOCK_KEYS[r]) if r in P.BLOCK_KEYS else ("row:" + r)
    steps = []
    for s in P.TOUR_STEPS:
        st = {"id": s["id"], "view": s["view"], "ref": ref(s["ref"]), "act": s["act"]}
        if s.get("text"):
            st["text"] = W(s["text"])
        for k in ("kind", "request", "tags", "on_wall", "on_wall_at", "ans"):
            if k in s:
                st[k] = s[k]
        if "on_wall_word" in s:
            st["on_wall_word"] = [{"key": k, "value": n} for k, n in s["on_wall_word"].items()]
        if "asks" in s:
            st["asks"] = {k: W(w) for k, w in s["asks"].items()}
        if "more" in s:
            st["more"] = W(s["more"])
        steps.append(st)
    quiz = []
    for step, q in P.TOUR_QUIZ.items():
        e = {"step": step, "q": W(q["q"]), "a": [W(a) for a in q["a"]], "ok": q["ok"], "why": W(q["why"]), "src": q["src"], "reviewed": q["reviewed"]}
        if "hint" in q:
            e["hint"] = W(q["hint"])
            e["hint_reviewed"] = q["hint_reviewed"]
        quiz.append(e)
    guess = [{"step": k, "q": W(g["q"]), "n": g["n"], "from": g["from"], "to": g["to"], "unit": g["unit"], "src": g["src"], "reviewed": g["reviewed"]}
             for k, g in P.TOUR_GUESS.items()]
    find = [{"after": x["after"], "part": x["part"], "thing": W(x["thing"])} for x in P.TOUR_FIND]
    return {"source": "written", "steps": steps, "quiz": quiz, "guess": guess, "word": P.TOUR_WORD, "find": find,
            "jokes": [{"text": W(j)} for j in P.TOUR_JOKES], "asks": [{"text": W(a)} for a in P.TOUR_ASKS]}


# ---------------------------------------------------------------- places
def place_json(z, csv_row, pid, name_en, cat, level, v=1):
    lx0, lx1, ly0, ly1 = (num(csv_row[k]) for k in ("x_ini_cm", "x_fim_cm", "y_ini_cm", "y_fim_cm"))
    cx, cy = num(csv_row["centro_x_cm"]), num(csv_row["centro_y_cm"])
    sec = SECTIONS[z]["id"]
    partial = csv_row["completo_na_zona"].strip() != "sim"
    d = {"format": "place", "version": v, "id": pid, "name": csv_row["nome"], "category": cat, "hierarchy_level_key": level,
         "position": {"x": r1(panel_x(z, cx)), "y": r1(cy)},
         "regions": [{"key": "shape_1", "name": "Outline", "type": "polygon", "default_corner": "sharp", "role": "outline",
                      "knots": rect(panel_x(z, lx0), ly0, panel_x(z, lx1), ly1)}],
         "search_keywords": [name_en],
         "note": (f"Dev wall · section {sec} (print zone {z}) · source CSV id {csv_row['id']} · section-local cm: centre "
                  f"{cx:g}, {cy:g}; box x {lx0:g}-{lx1:g}, y {ly0:g}-{ly1:g}" + (" · cut by the print's edge (partial)" if partial else ""))}
    return d


def paco_json(z, csv_row, v):
    d = place_json(z, csv_row, "paco_da_ribeira", "The Ribeira Palace", "royal_government", "level_1", v=v)
    d["summary"] = P.SUMMARY_EN
    d["also"] = ["economic"]
    d["has_status"] = True
    d["status_level_key"] = "destroyed"
    d["badge_category"] = "destroyed"
    kw = [k.strip() for l in LANGS for k in P.KEYWORDS[l].split(",")]
    d["search_keywords"] = ["The Ribeira Palace", "Ribeira Palace"] + [k for i, k in enumerate(kw) if k not in kw[:i]]
    for p in P.PARTS:
        r = {"key": p["key"], "name": lcells(p["name"], v), "type": "point" if "box" not in p else "polygon",
             "at": {"x": r1(panel_x(z, p["at"][0])), "y": r1(p["at"][1])}, "verified": False}
        if "box" in p:
            x0, y0, x1, y1 = p["box"]
            r["knots"] = rect(panel_x(z, x0), y0, panel_x(z, x1), y1)
        if "role" in p:
            r["role"] = p["role"]
        if "fact" in p:
            r["fact"] = p["fact"]
        d["regions"].append(r)
    t = P.TODAY
    d["today"] = {"state": t["state"], "at": t["at"], "from": t["from"], "wikidata": t["wikidata"], "name": lcells(t["name"], v)}
    d["built"] = P.BUILT
    d["lost_in"] = P.LOST_IN
    d["facts"] = P.FACTS
    d["interests"] = P.INTERESTS
    d["learn_more"] = [{"kind": x["kind"], "title": lcells(x["title"], v), "url": x["url"]} for x in P.LEARN_MORE]
    d["on_wall"] = [{k: val for k, val in u.items() if k != "remake"} for u in P.ON_WALL]
    d["card"] = paco_card(v)
    d["tour"] = paco_tour(v)
    d["note"] += (" · the one complete place (the Lab's reference card, ported 2026-11-30). Parts re-placed by eye on zone 1 (verified: false). "
                  "On the wall rp3, rp4, rp6 use Lab media fitted to another stretch of the panel: remake before they play.")
    return d


def media_home(v=1):
    keep = ("id", "kind", "name", "size", "role", "focus", "source", "licence", "input_rights", "review", "tier", "moves", "still", "lods", "fallback")
    recs = []
    for m in P.MEDIA:
        r = {k: m[k] for k in keep if k in m}
        r["file"] = os.path.basename(m["lab"]) if "(" not in m["lab"] else "layer_0_sky.png"
        if "still" in r:
            r["still"] = r["still"]
        for k in ("caption", "credit"):
            if k in m:
                r[k] = lcells(m[k], 2)
        if "evidence" in m:
            e = dict(m["evidence"])
            if "how" in e:
                e["how"] = lcells(e["how"], 2)
            r["evidence"] = e
        if m.get("wall_bound"):
            r["review"] = "draft"
        recs.append(r)
    return {"format": "media", "version": 1, "home": "pois/paco_da_ribeira", "records": recs}


# ---------------------------------------------------------------- voice lines (the Lab's rendered Ryan / Duarte set)
def voice_rows():
    try:
        files = json.load(open(VOICE_SET, encoding="utf-8"))["files"]
    except OSError:
        return []
    by_text = {}
    for h, f in files.items():
        by_text.setdefault((f.get("lang"), f.get("text")), f["src"])
    rows = []
    rowtext = {r["id"]: r["els"][0]["text"] for r in P.STORY_ROWS}
    for s in P.TOUR_STEPS:
        w = s["text"] if s.get("text") else rowtext.get(s["ref"])
        for l in LANGS:
            for a in AUDS:
                t = (w[a] if is_aud(w) else w)[l].replace("{name}", "Azu")
                rows.append((s["id"], l, a, by_text.get((l, t), "")))
    return rows


# ---------------------------------------------------------------- previews
def font(sz, bold=False):
    try:
        return ImageFont.truetype("C:/Windows/Fonts/" + ("arialbd.ttf" if bold else "arial.ttf"), sz)
    except OSError:
        return ImageFont.load_default()


def zone_preview(z, zone_png, places):
    im = Image.open(zone_png).convert("RGB")
    s = 0.25
    im = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
    k = 22 * s  # px per cm
    ov = Image.new("RGBA", im.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(ov)
    W = FR["sections"][z]["width_cm"]
    for c in range(0, int(W) + 1, 40):
        d.line([(c * k, 0), (c * k, im.height)], fill=(255, 255, 255, 70), width=1)
        d.text((c * k + 3, im.height - 14), f"{c} cm", font=font(11), fill=(255, 255, 255, 200))
    for p in places:
        x0, x1, y0, y1, pid, cat, big = p
        col = CAT_COL[cat]
        d.rectangle([x0 * k - 1, y0 * k - 1, x1 * k + 1, y1 * k + 1], outline=(10, 12, 24, 255), width=(6 if big else 4))
        d.rectangle([x0 * k, y0 * k, x1 * k, y1 * k], outline=col + (255,), width=4 if big else 2)
    im = Image.alpha_composite(im.convert("RGBA"), ov)
    d = ImageDraw.Draw(im)
    if z == "1":  # the Paço's parts (re-placed by eye, to verify)
        for part in P.PARTS:
            if "box" in part:
                bx0, by0, bx1, by1 = part["box"]
                d.rectangle([bx0 * k, by0 * k, bx1 * k, by1 * k], outline=(255, 199, 134, 255), width=1)
            ax, ay = part["at"][0] * k, part["at"][1] * k
            d.ellipse([ax - 5, ay - 5, ax + 5, ay + 5], fill=(255, 199, 134, 255), outline=(10, 12, 24, 255), width=2)
            d.rectangle([ax + 7, ay - 8, ax + 9 + d.textlength(part["key"], font=font(12)), ay + 7], fill=(20, 24, 40, 200))
            d.text((ax + 8, ay - 7), part["key"], font=font(12), fill=(255, 199, 134, 255))
    for p in places:
        x0, x1, y0, y1, pid, cat, big = p
        col = CAT_COL[cat]
        f = font(14, True)
        tw = d.textlength(pid, font=f)
        tx = min(max(2, x0 * k + 2), im.width - tw - 6)
        ty = max(2, y0 * k - 19) if y0 * k > 22 else y1 * k + 3
        d.rectangle([tx - 2, ty - 1, tx + tw + 3, ty + 17], fill=(20, 24, 40, 215))
        d.text((tx, ty), pid, font=f, fill=col + (255,))
    title = f"Print zone {z} · section {SECTIONS[z]['id']} · {W:g} x 114 cm · 1/4 scale (5.5 px/cm) · boxes = the chosen places"
    d.rectangle([0, 0, d.textlength(title, font=font(13, True)) + 10, 19], fill=(20, 24, 40, 230))
    d.text((5, 2), title, font=font(13, True), fill=(255, 255, 255, 255))
    out = os.path.join(KIT, "zones", f"zone_{z}_places.jpg")
    im.convert("RGB").save(out, quality=88, optimize=True)
    return out, im.size


def wall_preview(all_places):
    ovp = WP + FR["panel"]["source"]
    ov = Image.open(ovp).convert("RGB")
    s = 0.5
    ov = ov.resize((round(ov.width * s), round(ov.height * s)), Image.LANCZOS)
    tab = FR["panel"]["panel_x_cm_at_strip_px"]
    step = FR["panel"]["strip_px_step"]

    def px_of_panel(cm):  # panel cm -> preview px (invert the monotone table)
        lo, hi = 0, len(tab) - 1
        while hi - lo > 1:
            mid = (lo + hi) // 2
            if tab[mid] <= cm:
                lo = mid
            else:
                hi = mid
        t = (cm - tab[lo]) / max(1e-9, tab[hi] - tab[lo])
        strip_px = (lo + t) * step
        return strip_px / FR["panel"]["overview_to_strip"] * s

    H = ov.height
    canvas = Image.new("RGB", (ov.width, H + 70), (24, 28, 44))
    canvas.paste(ov, (0, 22))
    d = ImageDraw.Draw(canvas)
    for z, sec in SECTIONS.items():
        x0 = FR["sections"][z]["panel_x0_cm"]
        x1 = x0 + FR["sections"][z]["width_cm"]
        a, b = px_of_panel(x0), px_of_panel(x1)
        d.rectangle([a, 22, b, 22 + H], outline=(255, 210, 90), width=4)
        d.text((a + 4, 22 + H + 6), f"zone {z} · {sec['id']} · panel x {x0:g}-{x1:g} cm", font=font(18, True), fill=(255, 210, 90))
    for (z, cx, cy, cat) in all_places:
        x = px_of_panel(panel_x(z, cx))
        y = 22 + cy / 114 * H
        d.ellipse([x - 5, y - 5, x + 5, y + 5], fill=CAT_COL[cat], outline=(0, 0, 0))
    L = FR["panel"]["panel_real_length_cm"]
    d.text((6, 2), f"The whole panel (overview strip, 1/8 of full resolution) · panel frame 0-{L:g} cm (estimate) · the three printed sections and the 21 places",
           font=font(16, True), fill=(255, 255, 255))
    for c in range(0, int(L) + 1, 100):
        x = px_of_panel(c)
        d.line([(x, 22 + H), (x, 22 + H + (14 if c % 500 == 0 else 6))], fill=(200, 200, 200), width=1)
        if c % 500 == 0:
            d.text((x + 2, 22 + H + 34), f"{c} cm", font=font(14), fill=(200, 200, 200))
    out = os.path.join(KIT, "wall_preview.jpg")
    canvas.save(out, quality=86, optimize=True)
    return out, canvas.size


# ---------------------------------------------------------------- main
def main(zone_dir):
    rows, n_csv = read_csv()
    csv_out = io.StringIO()
    w = csv.writer(csv_out, delimiter=";", lineterminator="\n")
    w.writerow(["id", "csv_id", "name_pt", "name_en", "zone", "section", "category", "level", "content",
                "x0_cm", "x1_cm", "y0_cm", "y1_cm", "cx_cm", "cy_cm", "partial",
                "panel_cx_cm", "panel_x0_cm", "panel_x1_cm", "strip_cx_cm", "strip_x0_cm", "strip_x1_cm"])
    order, previews, allp = [], {}, []
    dec = lambda x: f"{x:.1f}".replace(".", ",")
    for z, lst in CHOSEN.items():
        previews[z] = []
        for cid, pid, en, cat, lvl in lst:
            r = rows[(z, cid)]
            lx0, lx1, ly0, ly1 = (num(r[k]) for k in ("x_ini_cm", "x_fim_cm", "y_ini_cm", "y_fim_cm"))
            cx, cy = num(r["centro_x_cm"]), num(r["centro_y_cm"])
            if pid == "paco_da_ribeira":
                write(f"places/{pid}.json", canon(paco_json(z, r, 2)))
                write(f"fallback_v1/places/{pid}.json", canon(paco_json(z, r, 1)))
            else:
                d = place_json(z, r, pid, en, cat, lvl)
                d["soon"] = True
                write(f"places/{pid}.json", canon(d))
            w.writerow([pid, cid, r["nome"], en, z, SECTIONS[z]["id"], cat, lvl, "complete" if pid == "paco_da_ribeira" else "empty",
                        dec(lx0), dec(lx1), dec(ly0), dec(ly1), dec(cx), dec(cy), "yes" if r["completo_na_zona"].strip() != "sim" else "no",
                        dec(panel_x(z, cx)), dec(panel_x(z, lx0)), dec(panel_x(z, lx1)), dec(strip_x(z, cx)), dec(strip_x(z, lx0)), dec(strip_x(z, lx1))])
            order.append((panel_x(z, cx), pid))
            previews[z].append((lx0, lx1, ly0, ly1, pid, cat, pid == "paco_da_ribeira"))
            allp.append((z, cx, cy, cat))
    write("places.csv", "\ufeff" + csv_out.getvalue())

    # sections as zones (framework 3.2, kind section), in the panel frame
    for z, sec in SECTIONS.items():
        x0 = FR["sections"][z]["panel_x0_cm"]
        x1 = x0 + FR["sections"][z]["width_cm"]
        write(f"zones/{sec['id']}.json", canon({"format": "zone", "version": 1, "id": sec["id"], "kind": "section", "name": lcells(sec["name"]),
                                                "shape": {"type": "rect", "knots": [[r1(x0), 0.0], [r1(x1), 114.0]]}}))

    # wall.json
    faces = []
    for z, sec in SECTIONS.items():
        S = FR["sections"][z]
        faces.append({
            "id": f"print_zone_{z}", "section": sec["id"], "name": lcells(sec["name"]),
            "w_cm": S["width_cm"], "h_cm": S["height_cm"],
            "frame": {"origin": "the print's top-left corner (the panel's top edge)", "x": "right, cm", "y": "down, cm",
                      "panel_x0_cm": S["panel_x0_cm"], "local_to_panel": "panel_x = panel_x0_cm + x; panel_y = y"},
            "print": {"pdf": f"TileStories_v3_Zona{z}_A3_{S['cols'] * 4}folhas.pdf", "sheets": f"4 rows x {S['cols']} columns of 40 x 28.5 cm",
                      "offset_in_crop_cm": S["print_offset_cm"], "ruler_row": 3},
            "source": {"crop": S["source"], "crop_strip_px0": S["crop_px0"],
                       "strip_x_cm": [round(S["strip_x_cm_at_local_cm"][0], 2), round(S["strip_x_cm_at_local_cm"][-1], 2)]},
            "on_the_u": {"status": "unknown", "face_of_u": None, "note": "Where this stretch sits on the museum's 22 m U (which face, its corner "
                         "distances) is not known yet: measured at the museum (M3's 22 m fixture). On the dev wall it is a flat print."},
        })
    wall = {"format": "wall", "version": 1, "wall_id": "panorama", "wall_name": "Grande Panorama de Lisboa",
            "name": lcells(P.T("The Great Panorama of Lisbon", "Grande Panorama de Lisboa")), "languages": LANGS,
            "plane": {"w": FR["panel"]["panel_real_length_cm"], "h": 114.0, "cm_per_unit": 1.0},
            "sections_count": 3, "zone_order": [SECTIONS[z]["id"] for z in ("2", "3", "1")],
            "place_order": [pid for _, pid in sorted(order)], "faces": faces,
            "tracking": {"immersal_map_ids": [], "status": "no maps yet: one map per printed zone recommended (README)",
                         "reference_photos": [f"zones/zone_{z}_places.jpg (preview); full size: tools/make_zone_images.py -> zone_{z}.png" for z in "123"]}}
    write("wall.json", canon(wall, header=("format", "version")))
    write("media/pois/paco_da_ribeira.json", canon(media_home()))

    # media_needed.csv
    mo = io.StringIO()
    mw = csv.writer(mo, delimiter=";", lineterminator="\n")
    mw.writerow(["media_id", "kind", "used_by", "lab_path (under proj_guides/_4.2_TileStories_Lab/)", "bytes", "status"])
    use = {"paco_hero": "Header (hero) · story r11 (video poster)", "paco_gallery_1": "Gallery · story r10", "paco_gallery_2": "Header image_2 · Gallery · story r10",
           "paco_gallery_3": "Story block picture · story r1, r10 · Gallery", "paco_before_1755": "Header then · Before/After · story r6 · Gallery",
           "h7_act4_today": "Before/After · story r6", "azulejo_arch": "3D Model block · On the wall rp1", "azulejo_arch_still": "the 3D model's still",
           "tiled_room_360": "360 Panorama block", "h3_palace_layers": "On the wall rp4", "h4_quay_living": "On the wall rp3", "h4_quay_still": "rp3's still",
           "h6_palace_colour": "On the wall rp6"}
    for m in P.MEDIA:
        mw.writerow([m["id"], m["kind"], use.get(m["id"], ""), m["lab"], m.get("size", ""),
                     "REMAKE on zone 1 (fitted to another stretch of the panel)" if m.get("wall_bound") else "copy as is (draft until approved)"
                     if m.get("review") == "draft" else "copy as is"])
    vr = voice_rows()
    for sid, l, a, f in vr:
        mw.writerow([f"voice:{sid}:{l}|{a}", "voice", f"tour step {sid}", f"voicebench/out/azure-ryan-duarte/{f}" if f else "NOT RENDERED", "",
                     "rendered (Ryan / Duarte)" if f else "render"])
    write("media_needed.csv", "\ufeff" + mo.getvalue())

    outs = [zone_preview(z, os.path.join(zone_dir, f"zone_{z}.png"), previews[z]) for z in "123"]
    outs.append(wall_preview(allp))
    print("csv rows", n_csv, "| places", len(order), "| voice lines", len(vr), "rendered", sum(1 for r in vr if r[3]))
    for o, sz in outs:
        print(o, sz, os.path.getsize(o))


if __name__ == "__main__":
    main(sys.argv[1])
