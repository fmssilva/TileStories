"""sheets_now/<page>_<HHMM>.png: the decided mockup on top, today's Unity page (unity_after, 4 looks: pl pd yl yd) underneath.
Usage: python sheets_now.py [page ...]  (default: the pages in PAGES)."""
import os, sys, time
from PIL import Image, ImageDraw
OUT = os.path.dirname(os.path.abspath(__file__))
AT1 = os.path.abspath(os.path.join(OUT, "..", "..", "..", "_4.2_TileStories_Lab", "design_review", "at1"))
PAGES = {"DemoV12Item": "v12/v12_final_item.jpg", "DemoV12Cards": "v12/v12_final_cards.jpg", "DemoV12CardBar": "v12/v12_final_bars.jpg",
         "DemoV12HomeBar": "v12/v12_final_bars.jpg", "DemoV12Media2": "v12/v12_final_media.jpg", "DemoV11Cta": "v11/v11_cta.jpg",
         "DemoV12Controls": "v12/v12_final_controls.jpg", "DemoV12Media1": "v12/v12_final_media.jpg", "DemoV12SubRow": "v12/v12_final_bars.jpg",
         "DemoV12Alerts": "v12/v12_final_alerts.jpg", "DemoV12OnTap": "v12/v12_final_ontap.jpg", "DemoV11Card": "v11/v11_card.jpg",
         "DemoV11Chat": "v11/v11_chat.jpg"}
LOOKS = ("pl", "pd", "yl", "yd"); W = 1800
stamp = time.strftime("%H%M")
os.makedirs(os.path.join(OUT, "sheets_now"), exist_ok=True)
for page in sys.argv[1:] or list(PAGES)[:7]:
    mock = Image.open(os.path.join(AT1, PAGES[page])).convert("RGB")
    mock = mock.resize((W, int(mock.height * W / mock.width)))
    shots = [Image.open(os.path.join(OUT, "unity_after", f"{page}_{lk}.png")).convert("RGB") for lk in LOOKS]
    cw = (W - 3 * 12) // 4
    shots = [s.resize((cw, int(s.height * cw / s.width))) for s in shots]
    uh = max(s.height for s in shots)
    sheet = Image.new("RGB", (W, 40 + mock.height + 50 + uh), "white"); d = ImageDraw.Draw(sheet)
    d.text((10, 12), f"MOCKUP (decided): {PAGES[page]}", fill="black")
    sheet.paste(mock, (0, 40))
    y = 40 + mock.height + 10
    when = time.strftime("%H:%M", time.localtime(os.path.getmtime(os.path.join(OUT, "unity_after", f"{page}_pl.png"))))
    d.text((10, y + 10), f"UNITY {page} (printed {when}): Premium light | Premium dark | Playful light | Playful dark", fill="black")
    for i, s in enumerate(shots): sheet.paste(s, (i * (cw + 12), y + 40))
    p = os.path.join(OUT, "sheets_now", f"{page}_{stamp}.png"); sheet.save(p); print(os.path.relpath(p, OUT))
