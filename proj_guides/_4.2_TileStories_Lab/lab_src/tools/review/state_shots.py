"""The profile matrix of the app's states (ported from the World Lab's tools/review/state_shots.py).
usage: python tools/review/state_shots.py <outdir> [states,comma|all] [devices,comma|all] [profiles: all|explorer:premium:light:m,family:playful:dark:xl...]
       profiles 'looks' = the four looks of a walk (each style in each mode); a fifth argument 'frames' = FRAMES' motion as frames, one device.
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
    # round L2f: the entry flow as a new visitor meets it, each option pressed (the same calls the taps make)
    'start_later': 'startShow(null,false);clearTimeout(startTimer);',
    'hello': 'gdPagesPreview("pg_hello");',
    'consent_hello': 'gdPagesPreview("pg_hello");P.fb.consent=null;fbConsentShow();',
    'consent_more': 'gdPagesPreview("pg_hello");P.fb.consent=null;fbConsentShow();fbPrivacyOpen(true);',
    'consent_guardian': 'gdPagesPreview("pg_hello");P.fb.consent=null;fbConsentShow();fbConsent("child");',
    'consent_assent': 'gdPagesPreview("pg_hello");P.fb.consent=null;fbConsentShow();fbConsent("child");fbConsent("guardian");',
    'consent_study': 'D.app.feedback.study=true;gdPagesPreview("pg_hello");P.fb.consent=null;fbConsentShow();',
    'who_start': 'D.app.onboarding.askAudience="start";D.app.onboarding.layout="each";P.profile.asked=false;gdPagesPreview("pg_choose:aud");',
    'who_card': 'goScreen("main",{stop:"half"});D.app.onboarding.askAudience="card";P.profile.asked=false;',
    'choose': 'gdPagesPreview("pg_choose");',
    'choose_all': 'D.app.onboarding.askAudience="start";D.app.onboarding.askLength="start";D.app.onboarding.askInterests="start";P.profile.asked=false;gdPagesPreview("pg_choose");',
    'choose_all_end': 'D.app.onboarding.askAudience="start";D.app.onboarding.askLength="start";D.app.onboarding.askInterests="start";P.profile.asked=false;gdPagesPreview("pg_choose");var cb=ph.querySelector(".chs");if(cb)cb.scrollTop=cb.scrollHeight;',
    'choose_length': 'D.app.onboarding.askLength="start";D.app.onboarding.layout="each";gdPagesPreview("pg_choose:length");',
    'camera': 'gdPagesPreview("pg_camera");',
    'camera_ask': 'gdPagesPreview("pg_camera");gdCamAsk();',
    'camera_refused': 'gdPagesPreview("pg_camera");gdCamAsk();gdCamAnswer(false);',
    'camera_settings': 'gdPagesPreview("pg_camera");gdCamAsk();gdCamAnswer(false);gdCamSettings();',
    'camera_explore': 'gdPagesPreview("pg_camera");gdCamAsk();gdCamAnswer(false);gdCamOffGo();',
    'first_wall': 'D.guidance.on=true;gdPagesPreview("pg_camera");G.gd.pages.preview=false;gdCamAsk();gdCamAnswer(true);',
    # the shell
    # the search open with "pa" typed, through the field as the console's scenes type (world/find-scenes.js fsType)
    'search': 'goScreen("main",{stop:"closed"});renderPhone(false);fsType("pa");',
    'settings_end': 'goScreen("main",{stop:"closed"});openOverlay("settings");renderPhone(true);var v=ph.querySelector(".vset");if(v)v.scrollTop=v.scrollHeight;',
    'settings_mid': 'goScreen("main",{stop:"closed"});openOverlay("settings");renderPhone(true);var v=ph.querySelector(".vset");if(v)v.scrollTop=(v.scrollHeight-v.clientHeight)/2;',
    'offer': 'P.packs={full:"none",offered:false};ui.fbx.consent=false;LAB.phone.net=null;goScreen("main",{stop:"closed"});renderPhone(false);packOfferShow();',
}
# round L2f: the loaders side by side (the three looks, both tiles, the card's skeleton), as the kit draws them
STATES['loading'] = ('goScreen("main",{stop:"closed"});renderPhone(false);var lg=document.createElement("div");lg.className="rv-load";lg.style.cssText="position:absolute;inset:0;z-index:99;overflow:hidden;display:flex;flex-direction:column;justify-content:center;gap:28px;padding:56px 24px 24px;background:var(--ts-sheet-open)";'
    'lg.innerHTML=[["Tiles (Start)",compHtml("states",{look:"tiles"})],["Tiles, with words",compHtml("states",{look:"tiles",label:TXT("start_loading")})],["Spinner (a 3D model, a panorama)",compHtml("states",{look:"spinner"})],["Skeleton (a list)",compHtml("states",{look:"skeleton"})]]'
    '.map(function(x){return"<div><small class=\\"ts-type ts-type--eyebrow\\" style=\\"display:block;margin-bottom:10px;color:var(--ts-ink-2)\\">"+x[0]+"</small>"+x[1]+"</div>"}).join("");ph.appendChild(lg);')
# motion as frames: [setup, ms to settle, the action (a tap's own call), the frames' ms after it]. Motion follows the phone (not Reduced)
FRAMES = {
    'start_in': ['', 300, 'startShow(null,true);', [0, 120, 300, 700]],
    'start_to_consent': ['P.fb.consent=null;', 300, 'startShow(null,true);', [600, 1200, 1500, 1900]],
    'consent_yes': ['gdPagesPreview("pg_hello");P.fb.consent=null;fbConsentShow();', 900, 'ph.querySelector("[data-fbconsent=yes]").click();', [40, 120, 240, 600]],
    'hello_in': ['', 300, 'gdPagesPreview("pg_hello");', [60, 400, 800, 1300, 2200]],
    'hello_to_choose': ['gdPagesPreview("pg_hello");', 2400, 'ph.querySelector("[data-gdpg=guided]").click();', [40, 160, 320, 700]],
    'pages_out': ['gdPagesPreview("pg_camera");', 900, 'gdPagesEnd("review",false);', [40, 120, 240, 500]],
    'loading': [STATES['loading'], 200, '', [0, 200, 400, 600, 800]],
}
# what a state may have changed in the author's data, put back before every cell (the base resets the visitor's side)
RESET = ('D.app.onboarding.askAudience="card";D.app.onboarding.askLength="tour";D.app.onboarding.askInterests="tour";D.app.onboarding.layout="one";D.app.feedback.study=false;'
         'ui.fbx.privacy=false;fbPrivacyDraw();ui.fbx.consent=false;fbConsentDraw();G.gd.camPerm="allowed";')
WAIT = {'dock_tour': 2500, 'pages': 1500, 'pages_camera': 1500, 'start': 1500, 'mini': 1500, 'first_wall': 2500}
# the four looks of a walk (the likely finals: each style in each mode), the argument 'looks'
LOOKS = 'expert:premium:light:m,expert:premium:dark:m,expert:playful:light:m,expert:playful:dark:m'

async def shots(p):
    a = sys.argv
    outdir = a[1]
    states = list(STATES) if len(a) < 3 or a[2] == 'all' else a[2].split(',')
    devs = DEVICES if len(a) < 4 or a[3] == 'all' else a[3].split(',')
    profs = parse_profiles(LOOKS if len(a) > 4 and a[4] == 'looks' else a[4] if len(a) > 4 else 'all')
    os.makedirs(outdir + '/raw', exist_ok=True); os.makedirs(outdir + '/sheets', exist_ok=True)
    b, pg, errs = await open_page(p)
    if len(a) > 5 and a[5] == 'frames':
        # usage: state_shots.py <outdir> <frames,comma> <one device> <profiles> frames: a row per profile, a column per frame
        for st in states:
            setup, settle, act, at = FRAMES[st]; rows = []
            for prof in profs:
                await run(pg, 'var rl=ph.querySelector(".rv-load");if(rl)rl.remove();' + RESET + base(devs[0], prof) + 'P.profile.motion="phone";emit("profileChanged","review");' + setup + 'renderPhone(false);""')
                await pg.wait_for_timeout(settle)
                await run(pg, act + '""'); row = []; t = 0
                for ms in at:
                    await pg.wait_for_timeout(max(0, ms - t)); t = ms
                    row.append(await shot(pg, '%s/raw/f_%s__%s__%s_%d.png' % (outdir, st, '_'.join(prof), devs[0], ms)))
                rows.append((' '.join(prof), row))
            print(st, sheet(st + '  frames at ' + ', '.join(str(x) for x in at) + ' ms after the action (' + devs[0] + ')', rows, '%s/sheets/f_%s_%s.png' % (outdir, st, devs[0])))
        print('page errors:', errs[:5]); await b.close(); return
    for st in states:
        rows = []
        for prof in profs:
            row = []
            for dv in devs:
                # the device first, settled (the Lab fits the frame to the page after a device change), then the state
                await run(pg, 'var rl=ph.querySelector(".rv-load");if(rl)rl.remove();' + RESET + base(dv, prof) + 'renderPhone(false);""')
                await pg.wait_for_timeout(350)
                await run(pg, STATES[st] + 'renderPhone(false);""')
                await pg.wait_for_timeout(WAIT.get(st, 900))
                row.append(await shot(pg, '%s/raw/%s__%s__%s.png' % (outdir, st, '_'.join(prof), dv)))
            rows.append((' '.join(prof), row))
        print(st, sheet(st + '  (rows: audience / look / mode / text; columns: ' + ', '.join(devs) + ')', rows, '%s/sheets/%s.png' % (outdir, st)))
    print('page errors:', errs[:5])
    await b.close()

if __name__ == '__main__':
    main(shots)
