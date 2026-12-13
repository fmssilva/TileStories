"""Selected POIs on the three printed dev-wall faces (v1-C, v2-A, v2-B): positions, categories, levels, 1755 badge."""
import json, csv
from PIL import Image, ImageDraw, ImageFont

Image.MAX_IMAGE_PIXELS = None
P = "/home/claude/print/"
OUT = "/home/claude/print/printed_set/"
mon = {(o["face"], o["site_id"]): o for o in json.load(open(P + "printed_faces_monuments.json"))}
pz = json.load(open(P + "printed_zones_panel.json"))

FACES = {
    "A": dict(id="print_v2_a", name_en="Belém", name_pt="Belém", print_pdf="TileStories_v2_ZonaA_A3_24folhas.pdf",
              w_cm=240.0, x0=pz["A"]["panel_x0_cm"], scale=1.0),
    "B": dict(id="print_v2_b", name_en="Santos, Madragoa and Cotovia", name_pt="Santos, Madragoa e Cotovia",
              print_pdf="TileStories_v2_ZonaB_A3_24folhas.pdf", w_cm=240.0, x0=pz["B"]["panel_x0_cm"], scale=1.0),
    "v1C": dict(id="print_v1_c", name_en="The Castle and the Cathedral", name_pt="Castelo e Sé",
                print_pdf="TileStories_ZonaC_A3_12folhas.pdf", w_cm=120.0, x0=pz["v1C"]["panel_x0_cm"],
                scale=pz["v1C"]["panel_w_cm"] / 120.0),
}
CAT = {"royal_government": (255, 199, 134), "religious": (203, 128, 255), "military": (180, 72, 72),
       "residential": (255, 159, 252), "economic": (143, 94, 72), "infrastructure": (157, 222, 255),
       "squares_landscape": (120, 200, 120)}

# face, site id, id, EN name, category, level, badge, evidence, today / note, why
SEL = [
 ("v1C", 104, "castelo_de_sao_jorge", "St George's Castle and the Alcáçova Palace", "military", 1, "partial_damage", "S",
  "Walls gravely damaged in 1755, rebuilt in the 1940s; the Alcáçova royal palace severely damaged.", "Hero; top of the print, small box (12 cm tall)"),
 ("v1C", 102, "se_de_lisboa", "Lisbon Cathedral (Sé)", "religious", 1, "partial_damage", "S",
  "Damaged in 1755 and rebuilt.", "Hero; box tightened to the two towers (see note)"),
 ("v1C", 80, "sao_vicente_de_fora", "Monastery of São Vicente de Fora", "religious", 2, "partial_damage", "S",
  "Damaged in 1755.", "Hero in the plan; PARTIAL on this print (cut at the right edge)"),
 ("v1C", 88, "conceicao_velha", "Church of Conceição Velha", "religious", 2, "destroyed", "S",
  "Almost completely destroyed in 1755; only the Manueline portal survived, reused in the rebuilt church.", "The 'destroyed' badge case"),
 ("v1C", 151, "limoeiro", "The Limoeiro (royal prison)", "royal_government", 3, "unknown_damage", "R", "", "Small, clear tower"),
 ("v1C", 127, "terreiro_do_trigo", "Terreiro do Trigo (grain market square)", "squares_landscape", 3, "unknown_damage", "R", "", "An open space, not a building"),
 ("v1C", 175, "casa_das_carnes", "Casa das Carnes and Royal Butchery", "economic", 4, "unknown_damage", "R", "", "Economic category on this print"),
 ("v1C", 53, "convento_de_santa_monica", "Convent of Santa Mónica", "religious", 4, "unknown_damage", "R", "", "Neighbour of the Limoeiro: a near pair"),
 ("A", 112, "torre_de_belem", "Belém Tower", "military", 1, "partial_damage", "S",
  "Survived 1755; the barracks over its inner cloister were destroyed. Used by Pombal to control ships after the quake.", "Hero"),
 ("A", 62, "mosteiro_dos_jeronimos", "Jerónimos Monastery", "religious", 1, "partial_damage", "S",
  "Withstood 1755 without much damage (balustrade and part of the high choir ruined, soon repaired).", "Hero; wide box (47 cm)"),
 ("A", 42, "quinta_do_duque_de_cadaval", "Quinta of the Duke of Cadaval (Pedrouços)", "residential", 2, "unknown_damage", "R", "", "Large, clear estate"),
 ("A", 63, "convento_do_bom_sucesso", "Convent of N. Sra. do Bom Sucesso", "religious", 3, "unknown_damage", "R", "", "Domed church, easy to see"),
 ("A", 119, "casa_do_governador_da_torre", "House of the Governor of the Tower", "royal_government", 3, "unknown_damage", "R", "", "Right beside the Tower: a near pair"),
 ("A", 45, "quinta_condes_de_santa_cruz", "Quinta of the Counts of Santa Cruz (Dukes of Aveiro)", "residential", 3, "unknown_damage", "R", "", "Upper right, away from the river"),
 ("A", 21, "quinta_da_praia", "Quinta da Praia (Counts of São Lourenço)", "residential", 4, "unknown_damage", "R", "", "Just below the Jerónimos: cluster test"),
 ("A", 134, "ponte_do_ribeiro_de_alges", "Bridge over the Algés stream", "infrastructure", 4, "unknown_damage", "R", "", "Thin, low (3 cm tall)"),
 ("A", 86, "ermida_de_santo_cristo", "Chapel of Santo Cristo", "religious", 5, "unknown_damage", "R", "", "Tiny (3 x 4 cm): smallest-target test"),
 ("B", 66, "mosteiro_de_sao_bento_da_saude", "Monastery of São Bento da Saúde", "religious", 1, "partial_damage", "S",
  "Extensive damage in 1755; the seat of Portugal's parliament since 1834 (today the Assembleia da República).", "Hub of this print; then-and-now story"),
 ("B", 79, "noviciado_da_cotovia", "Jesuit Novitiate of Cotovia", "religious", 2, "unknown_damage", "R",
  "After the Jesuits' expulsion (1759): the Royal College of Nobles (1761), then the Escola Politécnica (1838).", "Then-and-now story"),
 ("B", 35, "palacio_de_santos", "Palace of the Marquises of Abrantes (Palácio de Santos)", "residential", 2, "unknown_damage", "R",
  "French Embassy: property of the French government since 1909.", "Then-and-now story"),
 ("B", 98, "igreja_de_santos_o_velho", "Church of Santos-o-Velho", "religious", 2, "unknown_damage", "R", "", "Clear church on the slope"),
 ("B", 50, "convento_das_bernardas", "Convent of the Bernardas (N. Sra. da Nazaré)", "religious", 3, "unknown_damage", "R", "", "Mid-print"),
 ("B", 47, "convento_da_esperanca", "Convent of N. Sra. da Piedade da Esperança", "religious", 3, "unknown_damage", "R", "", "Dense cluster with 4 neighbours: displacement test"),
 ("B", 180, "tercenas_de_santos", "Tercenas de Santos (riverside stores)", "economic", 3, "unknown_damage", "R", "", "Long and thin (55 x 4 cm)"),
 ("B", 23, "palacio_almada_carvalhais", "Almada Carvalhais Palace", "residential", 4, "unknown_damage", "R", "", "Clear portal, right side"),
 ("B", 137, "cruz_de_buenos_aires", "Cross of Buenos Aires", "squares_landscape", 5, "unknown_damage", "R", "", "Tiny landmark on the skyline"),
]
SE_TIGHT_X = (13.6, 35.5)          # INTERPOLADO: the Sé's two towers only (the site's box runs to 60.7 and takes the houses to the right)


def rows():
    out = []
    for face, sid, pid, en, cat, lvl, badge, ev, today, why in SEL:
        m = mon[(face, sid)]; F = FACES[face]
        x0, x1, y0, y1 = m["x0"], m["x1"], m["y0"], m["y1"]
        note = ""
        if pid == "se_de_lisboa":
            x0, x1 = SE_TIGHT_X; note = "box x tightened to the towers (INTERPOLADO); site box x 13.6-60.7"
        cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
        px = lambda x: F["x0"] + x * F["scale"]
        out.append(dict(face=F["id"], id=pid, site_id=sid, name_pt=m["name"].strip(), name_en=en, category=cat,
                        level=f"level_{lvl}", badge_1755=badge, badge_evidence="sourced" if ev == "S" else "TO RESEARCH",
                        partial=m["inside"] == "partial",
                        face_cm=dict(x0=round(x0, 1), x1=round(x1, 1), y0=round(y0, 1), y1=round(y1, 1), cx=round(cx, 1), cy=round(cy, 1)),
                        panel_cm=dict(x0=round(px(x0), 1), x1=round(px(x1), 1), y0=round(y0, 1), y1=round(y1, 1), cx=round(px(cx), 1), cy=round(cy, 1)),
                        sheet=f"L{min(4, int(cy // 28.5) + 1)}-C{int(cx // 40) + 1}", history=today, why=why, note=note))
    return out


def face_image(face):
    if face == "A": return Image.open(P + "rect_A.png").convert("RGB").crop((44 * 22, 0, (44 + 240) * 22, 2508))
    if face == "B": return Image.open(P + "rect_B.png").convert("RGB").crop((11 * 22, 0, (11 + 240) * 22, 2508))
    m = json.load(open(P + "meta.json"))["C"]; s = m["px_per_cm"]
    o = Image.open("/mnt/user-data/uploads/Downloads/tilestories_zonaC_x1795-1915cm_px41140-43891.png").convert("RGB")
    t = o.crop((int(m["off_cm"] * s), m["top"], int((m["off_cm"] + 120) * s), m["top"] + int(round(114 * s))))
    return t.resize((120 * 22, 2508), Image.LANCZOS)


def previews(rs):
    F = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 34)
    Fs = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 26)
    for face, fid in (("v1C", "print_v1_c"), ("A", "print_v2_a"), ("B", "print_v2_b")):
        im = face_image(face); d = ImageDraw.Draw(im); S = 22
        for c in range(0, int(FACES[face]["w_cm"]) + 1, 40): d.line([(c * S, 0), (c * S, im.height)], fill=(90, 90, 90), width=2)
        for r in range(0, 115, 28): d.line([(0, r * S), (im.width, r * S)], fill=(90, 90, 90), width=2)
        for n, r in enumerate([r for r in rs if r["face"] == fid], 1):
            b = r["face_cm"]; col = CAT[r["category"]]
            d.rectangle([b["x0"] * S, b["y0"] * S, b["x1"] * S, b["y1"] * S], outline=col, width=7)
            rad = {1: 34, 2: 28, 3: 23, 4: 19, 5: 15}[int(r["level"][-1])]
            cx, cy = b["cx"] * S, b["cy"] * S
            d.ellipse([cx - rad, cy - rad, cx + rad, cy + rad], fill=col, outline=(0, 0, 0), width=3)
            d.text((cx, cy), str(n), font=Fs, fill=(0, 0, 0), anchor="mm")
            lab = f"{n} {r['id']} · L{r['level'][-1]}"
            tx, ty = b["x0"] * S, max(0, b["y0"] * S - 42)
            w = d.textlength(lab, font=F); d.rectangle([tx, ty, tx + w + 10, ty + 40], fill=(255, 255, 255))
            d.text((tx + 5, ty + 2), lab, font=F, fill=(0, 0, 0))
        im.resize((im.width // 2, im.height // 2), Image.LANCZOS).save(OUT + f"{fid}_pois.jpg", quality=88)


if __name__ == "__main__":
    import os; os.makedirs(OUT, exist_ok=True)
    rs = rows()
    faces = [dict(id=F["id"], name=[{"key": "en", "value": F["name_en"]}, {"key": "pt", "value": F["name_pt"]}],
                  x0_cm=round(F["x0"], 1), w_cm=F["w_cm"], h_cm=114.0, print_pdf=F["print_pdf"],
                  panel_w_cm=round(F["w_cm"] * F["scale"], 1), rectified=k != "v1C",
                  match_score=pz[k]["score"]) for k, F in FACES.items()]
    json.dump(dict(faces=faces, places=rs), open(OUT + "printed_dev_wall_pois.json", "w"), indent=1, ensure_ascii=False)
    with open(OUT + "printed_dev_wall_pois.csv", "w", newline="", encoding="utf-8-sig") as f:
        w = csv.writer(f, delimiter=";")
        w.writerow(["face", "id", "site_id", "name_pt", "name_en", "category", "level", "badge_1755", "badge_evidence", "partial",
                    "face_x0", "face_x1", "face_y0", "face_y1", "face_cx", "face_cy", "panel_cx", "panel_cy", "sheet", "history", "why", "note"])
        for r in rs:
            fc, pc = r["face_cm"], r["panel_cm"]
            w.writerow([r["face"], r["id"], r["site_id"], r["name_pt"], r["name_en"], r["category"], r["level"], r["badge_1755"],
                        r["badge_evidence"], "yes" if r["partial"] else "no"] +
                       [str(v).replace(".", ",") for v in (fc["x0"], fc["x1"], fc["y0"], fc["y1"], fc["cx"], fc["cy"], pc["cx"], pc["cy"])] +
                       [r["sheet"], r["history"], r["why"], r["note"]])
    previews(rs)
    import collections
    for fid in ("print_v1_c", "print_v2_a", "print_v2_b"):
        L = [r for r in rs if r["face"] == fid]
        print(fid, len(L), dict(collections.Counter(r["category"] for r in L)), dict(collections.Counter(r["level"] for r in L)))
