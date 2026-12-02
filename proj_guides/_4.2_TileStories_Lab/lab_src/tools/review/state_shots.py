"""The profile matrix of the app's states (ported from the World Lab's tools/review/state_shots.py).
usage: python tools/review/state_shots.py <outdir> [states,comma|all] [devices,comma|all] [profiles: all|explorer:premium:light:m,family:playful:dark:xl...]
One contact sheet per state, <outdir>/sheets/<state>.png: a row per profile (Family / Explorer / Expert x Premium / Playful x light / dark x text M / XL), a column per
device (phone and tablet, portrait and landscape); each cell in <outdir>/raw/<state>__<look>_<mode>_<text>__<device>.png."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from labpage import PROFILES, DEVICES, open_page, run, base, shot, sheet, main, parse_profiles

# each state from the base (labpage.BASE): the router's own calls, as the app makes them
STATES = {
    'wall': '',
    'explore': 'LAB.noCamera=true;goScreen("explore",{stop:"closed",reset:true});',
    'card_peek': 'goScreen("main",{stop:"peek"});',
    'card_half': 'goScreen("main",{stop:"half"});',
    'card_full': 'goScreen("main",{stop:"full"});',
    'settings': 'goScreen("main",{stop:"half"});openOverlay("settings");',
    'dock_tour': 'goScreen("main",{stop:"half"});renderAll(false);startTour();',
    'onboarding': 'goScreen("main",{stop:"half"});D.app.onboarding.askAudience="card";P.profile.asked=false;',
    # round L2e: the shell in the four formats
    'start': 'startShow(null,true);',
    'pages': 'gdPagesPreview("pg_hello");',
    'pages_camera': 'gdPagesPreview("pg_camera");',
    'you': 'goScreen("you",{stop:"closed"});',
    'help': 'goScreen("main",{stop:"closed"});openOverlay("settings");renderPhone(true);var v=ph.querySelector(".vset"),h=v&&v.querySelector("[data-varea=help]");if(v&&h)v.scrollTop=h.offsetTop-12;',
    'consent': 'P.fb.consent=null;fbConsentShow();',
    'notice': 'netDemo();LAB.phone.net="offline";netFollow();netPaint();',
    'mini': 'miniDemo();',
}
WAIT = {'dock_tour': 2500, 'pages': 1500, 'pages_camera': 1500, 'start': 1500, 'mini': 1500}

async def shots(p):
    a = sys.argv
    outdir = a[1]
    states = list(STATES) if len(a) < 3 or a[2] == 'all' else a[2].split(',')
    devs = DEVICES if len(a) < 4 or a[3] == 'all' else a[3].split(',')
    profs = parse_profiles(a[4] if len(a) > 4 else 'all')
    os.makedirs(outdir + '/raw', exist_ok=True); os.makedirs(outdir + '/sheets', exist_ok=True)
    b, pg, errs = await open_page(p)
    for st in states:
        rows = []
        for prof in profs:
            row = []
            for dv in devs:
                await run(pg, base(dv, prof) + 'ui.fbx.consent=false;fbConsentDraw();' + STATES[st] + 'renderAll(false);""')
                await pg.wait_for_timeout(WAIT.get(st, 900))
                row.append(await shot(pg, '%s/raw/%s__%s__%s.png' % (outdir, st, '_'.join(prof), dv)))
            rows.append((' '.join(prof), row))
        print(st, sheet(st + '  (rows: audience / look / mode / text; columns: ' + ', '.join(devs) + ')', rows, '%s/sheets/%s.png' % (outdir, st)))
    print('page errors:', errs[:5])
    await b.close()

if __name__ == '__main__':
    main(shots)
