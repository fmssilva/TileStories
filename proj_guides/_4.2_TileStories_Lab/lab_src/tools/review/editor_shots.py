"""The Editor's nodes as prints, and a row's change on the phone (round L2f; with labpage.py).
usage: python tools/review/editor_shots.py <outdir>
- <outdir>/ed_<name>.png: the Editor panel with a node open (edGoNode, as a click on its outline line opens it) and the phone beside it.
- <outdir>/row_<name>.png: one row changed through the state's one write point (setPath + configChanged), its demo run (showRowDemo, what
  the row's label press runs): the phone before and after, side by side.
The lists below are the round's nodes and rows; add a line for another."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from labpage import open_page, run, base, main
from PIL import Image

NODES = [('1_3_2_start', '1.3.2|ap:start'), ('1_3_2_choose', '1.3.2|ap:onb'), ('1_7_feedback', '1.7|ap:feedback'), ('1_2_1_looks', '1.2.1|ap:look'), ('1_5_policy', '1.5'), ('9_publish', '9.1')]
# name, the row's key, the value before, the value after
ROWS = [('start_lines', 'D.app.start.lines', True, False), ('start_on', 'D.app.start.on', True, False), ('start_hold', 'D.app.start.hold', 2, 4),
        ('choose_layout', 'D.app.onboarding.layout', 'one', 'each'), ('ask_length', 'D.app.onboarding.askLength', 'tour', 'start'),
        ('consent_age', 'D.app.feedback.ages.metrics', 13, 16), ('consent_study', 'D.app.feedback.study', False, True), ('consent_metrics', 'D.app.feedback.metrics', True, False)]
PROF = ('expert', 'premium', 'light', 'm')


def js(v):
    return 'true' if v is True else 'false' if v is False else repr(v).replace("'", '"')


async def clip(pg, sel, path):
    r = await pg.evaluate('s => { const r = document.querySelector(s).getBoundingClientRect(); return {x: Math.max(0, r.x), y: Math.max(0, r.y), width: r.width, height: Math.min(r.height, innerHeight - Math.max(0, r.y))} }', sel)
    await pg.screenshot(path=path, clip=r)
    return path


async def shots(p):
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    b, pg, errs = await open_page(p, 1700, 1100)
    for name, spec in NODES:
        await run(pg, base('phone_p', PROF) + 'ui.level=1;edGoNode(%s);""' % js(spec))
        await pg.wait_for_timeout(600)
        print(await clip(pg, 'body', '%s/ed_%s.png' % (out, name)))
    await run(pg, base('phone_p', PROF) + 'newWallOpen();""')
    await pg.wait_for_timeout(500)
    print(await clip(pg, 'body', '%s/ed_new_wall.png' % out))
    await run(pg, 'var c=document.querySelector("[data-nwact=cancel],[data-nw=cancel]");if(c)c.click();ui.nw=null;renderEditor();""')
    for name, key, v0, v1 in ROWS:
        ims = []
        for v in (v0, v1):
            ran = await run(pg, base('phone_p', PROF) + 'P.fb.consent=null;setPath(%s,%s);emit("configChanged");renderAll(false);showRowDemo(%s)' % (js(key), js(v), js(key)))
            await pg.wait_for_timeout(1400)
            ims.append(Image.open(await clip(pg, '#ph', '%s/_row.png' % out)).copy())
        await run(pg, 'setPath(%s,%s);emit("configChanged");ui.fbx.consent=false;fbConsentDraw();if(G.gd.pages)gdPagesEnd("review",false);renderAll(false);""' % (js(key), js(v0)))
        S = Image.new('RGB', (ims[0].size[0] + ims[1].size[0] + 12, max(i.size[1] for i in ims)), 'white')
        S.paste(ims[0], (0, 0)); S.paste(ims[1], (ims[0].size[0] + 12, 0))
        S.save('%s/row_%s.png' % (out, name))
        print('row', name, key, v0, '->', v1, 'demo ran' if ran else 'NO DEMO')
    if os.path.exists(out + '/_row.png'):
        os.remove(out + '/_row.png')
    print('page errors:', errs[:5])
    await b.close()

if __name__ == '__main__':
    main(shots)
