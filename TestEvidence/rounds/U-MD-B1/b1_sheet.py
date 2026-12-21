"""U-MD-B1 option sheets: per option one row = mockup | 4 looks, a title band saying what to look at. Out: options_a.jpg, options_b.jpg, options.jpg."""
import sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(r"C:/Users/franc/Desktop/TileStories")
RAW = ROOT / "TileStories/TestEvidence/U-MD-B1/options"
OUT = ROOT / "TestEvidence/rounds/U-MD-B1"
SCR = ROOT / "proj_guides/domains/media/screens"
PAIRS = ["premium_light", "premium_dark", "playful_light", "playful_dark"]
LOOKS = ["Premium claro", "Premium escuro", "Playful claro", "Playful escuro"]
H, BAND, GAP = 700, 64, 14


def font(n, bold=False):
    for f in (("arialbd.ttf" if bold else "arial.ttf"), "DejaVuSans.ttf"):
        try:
            return ImageFont.truetype(f, n)
        except OSError:
            pass
    return ImageFont.load_default()


def fit(path):
    im = Image.open(path).convert("RGB")
    return im.resize((round(im.width * H / im.height), H), Image.LANCZOS)


def row(title, sub, mock, name):
    ims = [fit(SCR / mock)] + [fit(RAW / f"{name}_{p}.png") for p in PAIRS]
    labels = ["MAQUETA (decidida)"] + ["UNITY " + l for l in LOOKS]
    w = sum(i.width for i in ims) + GAP * (len(ims) + 1)
    out = Image.new("RGB", (w, BAND + 30 + H + GAP), "white")
    d = ImageDraw.Draw(out)
    d.text((GAP, 8), title, fill="black", font=font(28, True))
    d.text((GAP, 40), sub, fill=(70, 70, 70), font=font(18))
    x = GAP
    for im, lab in zip(ims, labels):
        d.text((x, BAND + 4), lab, fill=(150, 30, 30) if lab.startswith("MAQ") else (20, 60, 140), font=font(18, True))
        out.paste(im, (x, BAND + 30))
        x += im.width + GAP
    return out


def sheet(head, rows, file):
    w = max(r.width for r in rows)
    hh = 90
    out = Image.new("RGB", (w, hh + sum(r.height for r in rows) + 6 * len(rows)), (230, 230, 230))
    d = ImageDraw.Draw(out)
    d.text((GAP, 10), head[0], fill="black", font=font(34, True))
    d.text((GAP, 52), head[1], fill=(60, 60, 60), font=font(20))
    y = hh
    for r in rows:
        out.paste(r, (0, y))
        y += r.height + 6
    out.save(OUT / file, quality=86)
    return out


OUT.mkdir(parents=True, exist_ok=True)
A = [
    ("a1 PROPOSTA · foto", "Um so painel de vidro: palco + comandos; sem face entre eles; barra do item afundada; botoes base direto no vidro", "item-aspeto.jpg", "a_photo_a1_proposal"),
    ("a2 · foto", "Como a1 + linha fina (divisoria do kit) entre os dois andares, como a maqueta", "item-aspeto.jpg", "a_photo_a2_divider"),
    ("a3 · foto", "Os dois andares direto no vidro: sem barra afundada, sem linha", "item-aspeto.jpg", "a_photo_a3_flat"),
    ("a1 PROPOSTA · video", "Igual a a1, com o transporte do video na barra afundada (palco preto: o video de teste nao tem imagem; nao e o que se avalia)", "item-aspeto.jpg", "a_video_a1_proposal"),
    ("a2 · video", "a1 + linha entre os andares", "item-aspeto.jpg", "a_video_a2_divider"),
    ("a3 · video", "Sem barra afundada, sem linha", "item-aspeto.jpg", "a_video_a3_flat"),
]
B = [
    ("b1 PROPOSTA · foto · moldura", "Cada numero a sua cor (o matiz de cada grupo no tom forte do kit: 1 laranja, 2 azul...); o ponto 2 escolhido: cantos de camara na cor do ponto", "md-16-points-links.jpg", "b_photo_frame"),
    ("b2 · foto · contorno", "Cada numero a sua cor; o ponto 2 escolhido: contorno da caixa na cor do ponto, com halo claro", "md-16-points-links.jpg", "b_photo_outline"),
    ("b1 PROPOSTA · 3D · parte pintada", "Ponto 2 (o arco): a parte pintada na cor do ponto, o resto esbatido", "md-05-item-3d.jpg", "b_3d_tint"),
    ("b2 · 3D · moldura", "Ponto 2 (o arco): cantos de camara na cor do ponto a volta da parte; o modelo fica com as suas cores", "md-05-item-3d.jpg", "b_3d_frame"),
    ("PARA COMPARAR · foto · a paleta de hoje", "As cores de hoje (--ts-media-part-N = cores dos grupos, quase pretas nos claros, palidas nos escuros): os numeros nao se distinguem", "md-16-points-links.jpg", "b_photo_frame_family"),
]
which = sys.argv[1:] or ["a", "b"]
if "a" in which:
    sheet(("(a) Bloco do item: escolhe a1, a2 ou a3", "Prints Unity reais (opcoes montadas so no teste, nada entregue). Ver: a zona entre a imagem e a barra de itens."),
          [row(*r) for r in A], "options_a.jpg")
if "b" in which:
    sheet(("(b) Pontos: cor por numero + efeito do escolhido", "Prints Unity reais (opcoes so no teste). Ver: discos numerados e a marca do ponto 2."),
          [row(*r) for r in B], "options_b.jpg")
