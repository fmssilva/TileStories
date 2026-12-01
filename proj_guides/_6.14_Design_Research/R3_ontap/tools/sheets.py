# R3 sheets and contrast (run from R3_ontap/).
#   python tools/sheets.py sheet <out.png> <title> <cols: a|b|c> <rows: label=f1,f2,..;label=...> [scale]
#     frames (PNG paths) in a labelled grid, quantised to fit 700 KB (scale steps down until it fits)
#   python tools/sheets.py contrast <dir> <name> [<name> ...]
#     each text box of <name>.boxes.json against its own pixels in <name>.bg.png (the frame with the words hidden): the 10th-
#     percentile contrast (WCAG ratio) per text; the floor 4.5:1 (3:1 for large text: >= 24 px, or >= 18.7 px bold)
import json, os, sys
from PIL import Image, ImageDraw, ImageFont

LIMIT = 700 * 1024


def font(sz):
    for f in ('C:/Windows/Fonts/segoeui.ttf', 'C:/Windows/Fonts/arial.ttf'):
        if os.path.exists(f):
            return ImageFont.truetype(f, sz)
    return ImageFont.load_default()


def sheet(out, title, cols, rows, scale=0.6):
    while True:
        fr = Image.open(rows[0][1][0])
        fw, fh = int(fr.width * scale), int(fr.height * scale)
        lw, gap, top = 64, 10, 64
        W = lw + len(cols) * (fw + gap) + gap
        H = top + len(rows) * (fh + gap) + gap
        im = Image.new('RGB', (W, H), (27, 26, 24))
        d = ImageDraw.Draw(im)
        d.text((12, 10), title, fill=(239, 233, 221), font=font(20))
        for i, c in enumerate(cols):
            d.text((lw + gap + i * (fw + gap), 40), c, fill=(233, 185, 90), font=font(15))
        for r, (lab, files) in enumerate(rows):
            y = top + r * (fh + gap)
            d.text((8, y + fh // 2 - 10), lab, fill=(233, 185, 90), font=font(16))
            for i, f in enumerate(files):
                if f and os.path.exists(f):
                    im.paste(Image.open(f).convert('RGB').resize((fw, fh), Image.LANCZOS), (lw + gap + i * (fw + gap), y))
        q = im.quantize(colors=256, method=Image.MEDIANCUT, dither=Image.FLOYDSTEINBERG)
        q.save(out, optimize=True)
        if os.path.getsize(out) <= LIMIT or scale < 0.3:
            print(out, im.size, os.path.getsize(out) // 1024, 'KB', 'scale', round(scale, 2))
            return
        scale -= 0.05


def lum(c):
    c = [v / 255 for v in c[:3]]
    c = [v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4 for v in c]
    return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]


def ratio(a, b):
    a, b = max(a, b), min(a, b)
    return (a + 0.05) / (b + 0.05)


def contrast(d, names):
    worst = []
    for n in names:
        boxes = json.load(open(os.path.join(d, n + '.boxes.json')))
        bg = Image.open(os.path.join(d, n + '.bg.png')).convert('RGB')
        for b in boxes:
            col = [int(float(v)) for v in b['c'][b['c'].index('(') + 1:-1].split(',')[:3]]
            lt = lum(col)
            x0, y0 = max(0, int(b['x']) + 1), max(0, int(b['y']) + 1)
            x1, y1 = min(bg.width, int(b['x'] + b['w']) - 1), min(bg.height, int(b['y'] + b['h']) - 1)
            if x1 <= x0 or y1 <= y0:
                continue
            c = bg.crop((x0, y0, x1, y1))
            px = [c.getpixel((i, j)) for j in range(c.height) for i in range(0, c.width, 2)]
            rs = sorted(ratio(lt, lum(p)) for p in px)
            p10 = rs[len(rs) // 10]
            fs = float(b['fs'][:-2])
            need = 3.0 if fs >= 24 or (fs >= 18.7) else 4.5
            worst.append((n, b['t'], fs, round(p10, 2), need, 'ok' if p10 >= need else 'LOW'))
    for w in worst:
        print('%-22s %-26s %5.1f px  p10 %5.2f : 1  (needs %.1f)  %s' % w)
    low = [w for w in worst if w[5] == 'LOW']
    print('texts', len(worst), 'low', len(low))


if __name__ == '__main__':
    if sys.argv[1] == 'sheet':
        cols = sys.argv[4].split('|')
        rows = [(r.split('=')[0], r.split('=')[1].split(',')) for r in sys.argv[5].split(';')]
        sheet(sys.argv[2], sys.argv[3], cols, rows, float(sys.argv[6]) if len(sys.argv) > 6 else 0.6)
    else:
        contrast(sys.argv[2], sys.argv[3:])
