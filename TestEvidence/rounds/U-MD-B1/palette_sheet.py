"""U-MD-B1 stop 2: the 8 category colours sheet. Top: a swatch table (white text contrast, contrast against each look's glass,
nearest neighbour CIEDE2000, also under deuteranopia); bottom: the 4 Unity prints (Prints_B1Palette). Out: palette.jpg."""
import itertools
import math
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(r"C:/Users/franc/Desktop/TileStories")
RAW = ROOT / "TileStories/TestEvidence/U-MD-B1/options"
OUT = ROOT / "TestEvidence/rounds/U-MD-B1"
PAIRS = ["premium_light", "premium_dark", "playful_light", "playful_dark"]
LOOKS = ["Premium claro", "Premium escuro", "Playful claro", "Playful escuro"]
GLASS = [(244, 240, 232), (0, 0, 0), (244, 240, 232), (2, 4, 20)]  # --ts-surf-glass-tint per look (valores.md)
NAMES = ["vermelho tijolo", "verde", "azul", "magenta", "ocre", "oliva", "violeta", "azul-petroleo"]
PALETTES = {
    "B PROPOSTA (no tema)": ["#B25143", "#2F7B5D", "#3071B5", "#A85084", "#8F672E", "#6A742D", "#7760B6", "#347783"],
    "A mais suave": ["#A45955", "#357C51", "#3074A3", "#9A5983", "#936531", "#71722F", "#6E66A8", "#32797B"],
    "C mais viva": ["#BE4827", "#307B62", "#336CCC", "#B7447F", "#90662E", "#68742F", "#8657C0", "#307788"],
}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))
def lin(c): c /= 255; return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4
def lum(c): r, g, b = map(lin, c); return 0.2126 * r + 0.7152 * g + 0.0722 * b
def contrast(a, b): la, lb = lum(a), lum(b); return (max(la, lb) + 0.05) / (min(la, lb) + 0.05)


def lab_lin(r, g, b):
    x = (0.4124 * r + 0.3576 * g + 0.1805 * b) / 0.95047
    y = 0.2126 * r + 0.7152 * g + 0.0722 * b
    z = (0.0193 * r + 0.1192 * g + 0.9505 * b) / 1.08883
    f = lambda t: t ** (1 / 3) if t > 216 / 24389 else (24389 / 27 * t + 16) / 116
    return 116 * f(y) - 16, 500 * (f(x) - f(y)), 200 * (f(y) - f(z))


def lab(c, deutan=False):
    r, g, b = map(lin, c)
    if deutan:  # Machado 2009, severity 1
        r, g, b = (0.367322 * r + 0.860646 * g - 0.227968 * b, 0.280085 * r + 0.672501 * g + 0.047413 * b,
                   -0.011820 * r + 0.042940 * g + 0.968881 * b)
        r, g, b = (min(1, max(0, v)) for v in (r, g, b))
    return lab_lin(r, g, b)


def de(c1, c2):
    L1, a1, b1 = c1; L2, a2, b2 = c2
    C1, C2 = math.hypot(a1, b1), math.hypot(a2, b2); Cb = (C1 + C2) / 2
    G = 0.5 * (1 - math.sqrt(Cb ** 7 / (Cb ** 7 + 25 ** 7)))
    a1p, a2p = (1 + G) * a1, (1 + G) * a2
    C1p, C2p = math.hypot(a1p, b1), math.hypot(a2p, b2)
    h1 = math.degrees(math.atan2(b1, a1p)) % 360; h2 = math.degrees(math.atan2(b2, a2p)) % 360
    dh = h2 - h1
    dh = 0 if C1p * C2p == 0 else dh - 360 if dh > 180 else dh + 360 if dh < -180 else dh
    dH = 2 * math.sqrt(C1p * C2p) * math.sin(math.radians(dh / 2))
    Lb, Cbp = (L1 + L2) / 2, (C1p + C2p) / 2
    hb = h1 + h2 if C1p * C2p == 0 else (h1 + h2) / 2 if abs(h1 - h2) <= 180 else (h1 + h2 + 360) / 2 if h1 + h2 < 360 else (h1 + h2 - 360) / 2
    T = 1 - .17 * math.cos(math.radians(hb - 30)) + .24 * math.cos(math.radians(2 * hb)) + .32 * math.cos(math.radians(3 * hb + 6)) - .2 * math.cos(math.radians(4 * hb - 63))
    Rc = 2 * math.sqrt(Cbp ** 7 / (Cbp ** 7 + 25 ** 7)); dth = 30 * math.exp(-((hb - 275) / 25) ** 2)
    Sl = 1 + .015 * (Lb - 50) ** 2 / math.sqrt(20 + (Lb - 50) ** 2); Sc = 1 + .045 * Cbp; Sh = 1 + .015 * Cbp * T
    Rt = -math.sin(math.radians(2 * dth)) * Rc
    return math.sqrt(((L2 - L1) / Sl) ** 2 + ((C2p - C1p) / Sc) ** 2 + (dH / Sh) ** 2 + Rt * ((C2p - C1p) / Sc) * (dH / Sh))


def font(n, bold=False):
    for f in (("arialbd.ttf" if bold else "arial.ttf"), "DejaVuSans.ttf"):
        try: return ImageFont.truetype(f, n)
        except OSError: pass
    return ImageFont.load_default()


def nearest(cols, deutan=False):
    labs = [lab(c, deutan) for c in cols]
    return [min(de(labs[i], labs[j]) for j in range(len(cols)) if j != i) for i in range(len(cols))]


W, PAD = 2000, 24
H_PRINT = 900
prints = [Image.open(RAW / f"c_palette_{p}.png").convert("RGB") for p in PAIRS]
prints = [im.resize((round(im.width * H_PRINT / im.height), H_PRINT), Image.LANCZOS) for im in prints]
TABLE_H = 150 + 3 * 330
out = Image.new("RGB", (W, TABLE_H + 60 + H_PRINT + 70), "white")
d = ImageDraw.Draw(out)
d.text((PAD, 14), "Paragem 2 · Cores de categoria (--ts-surf-category-1..8): 8 cores, iguais nos 4 looks, numero branco", fill="black", font=font(34, True))
d.text((PAD, 60), "Regra: cada cor e a mais clara em que o branco le a 5:1; as 8 matizes o mais afastadas possivel; ordem = cada numero o mais longe dos anteriores (1, 2, 3 distinguem-se primeiro).", fill=(60, 60, 60), font=font(20))
d.text((PAD, 88), "A, B, C: o mesmo calculo com croma OKLCH .10 / .13 / .16 (mais suave <-> mais viva). B esta no tema. Distancia = CIEDE2000 ao vizinho mais proximo (>= 10 distingue-se bem; daltonismo deuteranopia ao lado).", fill=(60, 60, 60), font=font(20))
y = 150
SW = 220
for name, hexes in PALETTES.items():
    cols = [rgb(h) for h in hexes]
    nd, ndd = nearest(cols), nearest(cols, True)
    d.text((PAD, y), f"{name}   ·   distancia minima {min(nd):.1f}   ·   em deuteranopia {min(ndd):.1f}", fill=(150, 30, 30) if name.startswith("B") else (20, 60, 140), font=font(24, True))
    for i, (h, c) in enumerate(zip(hexes, cols)):
        x = PAD + i * (SW + 8)
        d.rounded_rectangle((x, y + 36, x + SW, y + 146), 14, fill=c)
        d.ellipse((x + 12, y + 56, x + 82, y + 126), fill=c, outline="white", width=4)
        d.text((x + 47, y + 91), str(i + 1), fill="white", font=font(36, True), anchor="mm")
        d.text((x + 96, y + 60), h, fill="white", font=font(22, True))
        d.text((x + 96, y + 92), f"{contrast(c, (255, 255, 255)):.2f}:1", fill="white", font=font(22, True))
        t = d.text
        t((x, y + 152), f"{i + 1} {NAMES[i]}", fill="black", font=font(17, True))
        t((x, y + 176), f"branco {contrast(c, (255, 255, 255)):.2f}:1 (>= 5)", fill="black", font=font(17))
        t((x, y + 198), f"vs vidro claro {contrast(c, GLASS[0]):.1f}:1", fill="black", font=font(17))
        t((x, y + 220), f"vs vidro escuro {min(contrast(c, GLASS[1]), contrast(c, GLASS[3])):.1f}:1 (>= 3)", fill="black", font=font(17))
        t((x, y + 242), f"vizinho {nd[i]:.1f} · deut. {ndd[i]:.1f}", fill="black", font=font(17))
    y += 330
d.text((PAD, y), "UNITY, 4 looks (pagina do item, ponto 2 escolhido): na foto os pontos da pagina + linha B; no vidro, de cima para baixo: A suave, B proposta, C viva.", fill=(20, 60, 140), font=font(22, True))
d.text((PAD, y + 30), "Ainda NAO construido (passo 3): anel azul do escolhido, moldura dourada sem cor do ponto, cor na lista. Aqui so as cores.", fill=(90, 90, 90), font=font(19))
x = PAD
for im, lab_ in zip(prints, LOOKS):
    d.text((x, y + 60), "UNITY " + lab_, fill=(20, 60, 140), font=font(20, True))
    out.paste(im, (x, y + 88))
    x += im.width + 70
out = out.crop((0, 0, max(W, x), y + 88 + H_PRINT + 10))
out.save(OUT / "palette.jpg", quality=90)
print("palette.jpg", out.size)
