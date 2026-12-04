"""The review tools' shared part (ported from the World Lab's tools/review): the page over the Lab's local server, the profile
matrix and the contact sheets. Python Playwright with the installed Edge (as the Node tests: no browser is downloaded).
  PROFILES  rows: the audience (Family / Explorer / Expert) x the Theme (Premium / Playful) x light / dark x text M / XL: the visitor's
            profile (P.profile, core/profile.js: the fields the profile bar and Settings write). A row is audience:look:mode:text.
  DEVICES   columns: screen/device.js's four (phone_p, phone_l, tablet_p, tablet_l).
A cell: the state's code run in the page (#probe: LAB.run, the page's scope), then the phone's frame captured (#ph)."""
import os, subprocess, sys
from playwright.async_api import async_playwright
from PIL import Image, ImageDraw

LAB = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))   # lab_src
EDGE = os.environ.get('EDGE', r'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe')
PORT = int(os.environ.get('LAB_PORT') or 8642)
URL = 'http://localhost:%d/lab_src/tilestories-lab.html#probe' % PORT
PROFILES = [(au, lk, md, tx) for au in ('family', 'explorer', 'expert') for lk in ('premium', 'playful') for tx in ('m', 'xl') for md in ('light', 'dark')]
DEVICES = ['phone_p', 'phone_l', 'tablet_p', 'tablet_l']
# every cell starts here: no tour, no overlay, no tip or hint, the preview bar hidden, the demo wall the tests use (Lisbon), the main screen
# with the card closed (the painting's card loaded), the device and
# the profile set as the visitor's Settings sets them
BASE = ('if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("review",false);gdStop("review");closeOverlays();D.guidance.on=false;D.card.hints.on=false;'
        'LAB.previewBar=false;LAB.noCamera=false;LAB.wall="lisbon";ui.camX=.82;ui.camY=.5;ui.camZoom=1.1;P.guide.mute=true;P.introSeen=true;P.profile.motion="reduced";P.profile.lang="en";pointOpen("painting");'
        'ui.device="{dev}";D.wall.theme={{}};P.profile.audience="{aud}";P.profile.length="";P.profile.theme="{look}";P.profile.mode="{mode}";P.profile.text="{text}";emit("profileChanged","review");goScreen("main",{{stop:"closed",reset:true}});')


def ensure_server():
    r = subprocess.run([sys.executable, os.path.join(LAB, 'tools', 'serve.py'), '--ensure'], capture_output=True, text=True)
    if r.returncode:
        sys.exit('The Lab server did not start: ' + r.stdout.strip())


async def open_page(p, w=2000, h=1400):
    b = await p.chromium.launch(executable_path=EDGE, args=['--no-sandbox'])
    pg = await b.new_page(viewport={'width': w, 'height': h})
    errs = []
    pg.on('pageerror', lambda e: errs.append(str(e)))
    await pg.goto(URL, timeout=120000)
    await pg.wait_for_function('() => window.LAB && window.LAB.run', timeout=30000)
    await pg.wait_for_timeout(800)
    return b, pg, errs


async def run(pg, src):
    return await pg.evaluate('s => LAB.run(s)', src)


def base(dev, prof):
    aud, look, mode, text = prof
    return BASE.format(dev=dev, aud=aud, look=look, mode=mode, text=text)


def parse_profiles(arg):
    """'all' or audience:look:mode:text,... (explorer:premium:light:m,family:playful:dark:xl)"""
    return PROFILES if not arg or arg == 'all' else [tuple(x.split(':')) for x in arg.split(',')]


async def shot(pg, path):
    # the phone's frame by its box (a clip: an element screenshot scrolls the page to it, which once moved the frame under the Editor)
    r = await pg.evaluate('() => { scrollTo(0, 0); const r = document.getElementById("ph").getBoundingClientRect(); return {x: r.x, y: r.y, width: r.width, height: r.height} }')
    await pg.screenshot(path=path, clip=r)
    return path


def sheet(title, rows, path, H=420):
    """rows: [(label, [png...])] -> one contact sheet: a row per profile, a column per device"""
    ims = [[Image.open(p) for p in r] for _, r in rows]
    ims = [[im.resize((max(1, int(im.size[0] * H / im.size[1])), H)) for im in r] for r in ims]
    W = max(sum(im.size[0] + 8 for im in r) for r in ims) + 110
    S = Image.new('RGB', (W, (H + 8) * len(ims) + 30), 'white')
    d = ImageDraw.Draw(S)
    d.text((6, 8), title, fill=(0, 0, 0))
    for ri, (lab, _) in enumerate(rows):
        y = 30 + ri * (H + 8)
        d.text((6, y + H // 2), lab.replace(' ', '\n'), fill=(0, 0, 0))
        x = 110
        for im in ims[ri]:
            S.paste(im, (x, y))
            x += im.size[0] + 8
    S.save(path)
    return path


def main(coro):
    import asyncio
    ensure_server()
    async def run_all():
        async with async_playwright() as p:
            await coro(p)
    asyncio.run(run_all())
