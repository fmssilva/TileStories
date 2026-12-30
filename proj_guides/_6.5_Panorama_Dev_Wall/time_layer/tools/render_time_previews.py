"""Previews for the time-layer study: the wall at 4 years (markers by state, city POIs in sky/river bands, east-edge pins)
and the count of places by state over time. Palette checked with the dataviz validator (light; contrast WARN -> direct labels + CSV)."""
import json
from PIL import Image, ImageDraw, ImageFont
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt

D = json.load(open("/home/claude/time/out/time_layer.json"))
OUT = "/home/claude/time/out"
BLUE, ORANGE, AQUA, YELLOW, GRAY, INK = "#257de0", "#f47230", "#00b894", "#f2a600", "#9c9c9c", "#222222"
GHOST = "#4a4a4a"   # hollow markers on the blue tiles need a dark ink; the chart keeps GRAY
COL = {"standing": BLUE, "damaged": YELLOW, "under_construction": AQUA, "ruin": ORANGE, "gone": ORANGE, "unknown_before": GRAY, "fate_unknown": GRAY}
W_CM, H_CM = 2393.4, 114.0
font = lambda s: ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", s)


def strip(years=(1300, 1750, 1756, 2026), width=4800):
    pano = Image.open("/home/claude/full/out/panorama_overview_16384.png").convert("RGB")
    ph = round(width * pano.height / pano.width); pano = pano.resize((width, ph), Image.LANCZOS)
    sx = width / W_CM; sy = ph / H_CM
    SKY, RIV, EDGE, TITLE = 230, 140, 260, 60
    rowh = TITLE + SKY + ph + RIV
    img = Image.new("RGB", (width + EDGE, rowh * len(years)), "white"); d = ImageDraw.Draw(img)
    for i, y in enumerate(years):
        top = i * rowh; d.text((10, top + 12), f"{y}", fill=INK, font=font(40))
        oy = top + TITLE + SKY
        d.rectangle([0, top + TITLE, width, oy], fill="#eef3fa"); d.text((width - 640, top + TITLE + 6), "céu: cidade para lá do horizonte do painel", fill="#555", font=font(22))
        d.rectangle([0, oy + ph, width, oy + ph + RIV], fill="#e6f4f1"); d.text((width - 520, oy + ph + RIV - 30), "rio e margem sul", fill="#555", font=font(22))
        d.rectangle([width, top + TITLE, width + EDGE, top + rowh], fill="#f6f6f6"); d.text((width + 10, top + TITLE + 6), "para lá da ponta leste", fill="#555", font=font(20))
        img.paste(pano, (0, oy))
        ey = top + TITLE + 40
        for p in D["places"]:
            st = p["state_at"].get(str(y))
            if st is None or st == "not_yet": continue
            c = COL[st]; pos = p["position"]
            if pos["band"] == "edge_east":
                d.ellipse([width + 14, ey, width + 30, ey + 16], fill=c, outline="white", width=2)
                d.text((width + 38, ey - 2), f'{p["name"][:20]} {pos["km_beyond"]} km', fill=INK, font=font(17)); ey += 26; continue
            x = pos["x_cm"] * sx
            if pos["band"] == "sky": yy = top + TITLE + SKY + pos["y_cm"] * 5.0   # y_cm < 0: stretch the band for legibility
            elif pos["band"] == "river": yy = oy + ph + (pos["y_cm"] - H_CM) * 3.5
            else: yy = oy + pos["y_cm"] * sy
            r = 9 if p["kind"] == "wall" else 12
            if p["kind"] == "city":
                d.polygon([(x, yy - r), (x + r, yy), (x, yy + r), (x - r, yy)], fill=c, outline="white")
                if pos["band"] != "wall": d.text((x + 14, yy - 10), p["name"][:22], fill=INK, font=font(17))
            else:
                if st in ("gone", "fate_unknown", "unknown_before"):
                    d.ellipse([x - r - 2, yy - r - 2, x + r + 2, yy + r + 2], outline="white", width=2); d.ellipse([x - r, yy - r, x + r, yy + r], outline=(GHOST if c == GRAY else c), width=4)
                else: d.ellipse([x - r, yy - r, x + r, yy + r], fill=c, outline="white", width=2)
    # legend row
    leg = Image.new("RGB", (img.width, 70), "white"); g = ImageDraw.Draw(leg); x = 10
    for lab, c, hollow in (("de pé", BLUE, False), ("danificado", YELLOW, False), ("em obra", AQUA, False), ("ruína / perdido (contorno)", ORANGE, True), ("sem data / destino por investigar (contorno)", GHOST, True)):
        if hollow: g.ellipse([x, 22, x + 24, 46], outline=c, width=4)
        else: g.ellipse([x, 22, x + 24, 46], fill=c)
        g.text((x + 32, 20), lab, fill=INK, font=font(24)); x += 60 + int(g.textlength(lab, font=font(24)))
    g.text((x + 20, 20), "círculo = POI do painel · losango = POI da cidade fora do painel", fill=INK, font=font(24))
    full = Image.new("RGB", (img.width, img.height + 70), "white"); full.paste(leg, (0, 0)); full.paste(img, (0, 70))
    full.save(f"{OUT}/preview_wall_by_year.jpg", quality=88)
    return full.size


def chart():
    C = [c for c in D["state_counts"] if c["year"] >= 1100]
    yr = [c["year"] for c in C]
    series = [("de pé", BLUE, [c["standing"] for c in C]), ("ruína ou perdido", ORANGE, [c["ruin"] + c["gone"] for c in C]),
              ("em obra", AQUA, [c["under_construction"] for c in C]), ("danificado", YELLOW, [c["damaged"] for c in C]),
              ("sem data / por investigar", GRAY, [c["unknown_before"] + c["fate_unknown"] for c in C])]
    fig, ax = plt.subplots(figsize=(11, 4.6), dpi=150)
    for name, col, v in series:
        ax.plot(yr, v, color=col, lw=2, ls="--" if col == GRAY else "-")
    for k, (x, lab) in enumerate(((1147, "1147"), (1700, "painel c.1700"), (1755, "1755"), (1834, "1834"), (1910, "1910"), (1974, "1974"), (1998, "Expo 98"))):
        ax.axvline(x, color="#dddddd", lw=1, zorder=0)
        ax.text(x, 1.01 + 0.05 * (k % 2), lab, fontsize=8, color="#666", ha="center", va="bottom", transform=ax.get_xaxis_transform())
    for s in ("top", "right"): ax.spines[s].set_visible(False)
    ax.spines["left"].set_color("#bbbbbb"); ax.spines["bottom"].set_color("#bbbbbb"); ax.grid(axis="y", color="#eeeeee")
    ax.set_xlim(1100, 2080); ax.set_ylabel("lugares (213)"); ax.set_title("Estado dos 213 lugares por ano (rascunho; a linha cinzenta é o que falta investigar)", fontsize=11, loc="left", pad=28)
    ax.legend([plt.Line2D([], [], color=c, lw=2, ls="--" if c == GRAY else "-") for _, c, _ in series], [n for n, _, _ in series], loc="center left", bbox_to_anchor=(0.02, 0.42), frameon=False, fontsize=8)
    fig.tight_layout(); fig.savefig(f"{OUT}/chart_states_over_time.png"); plt.close(fig)


if __name__ == "__main__":
    print(strip()); chart()
