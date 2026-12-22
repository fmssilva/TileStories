"""Builds the TileStories Lab (tilestories-lab.html): joins the modules in MODULES and the styles in STYLES, embeds the words and the faces, and puts the
3D mascot's files in assets/ beside the page. It never rewrites code. python build.py -> tilestories-lab.html (not committed)
and assets/mascot/ (copied, each model also as <id>.glb.js, the script the page loads it by; not committed), then the structure check (check_structure.js), the effects check (tools/effects_check.js: every look's Calm, Reduced, still and cost; the wall's budget), the Unity lint (tools/unity_lint.py) and the theme's ratchet
(tools/theme_ratchet.py), after node --check on every file of src/ and tests/: any one failing fails the build. The page with its assets/ is served by tools/serve.py and published as page + files (README.md).
PROTOTYPE_STRUCTURE.md says what each module owns."""
import base64, io, os, re, shutil, subprocess, sys
D = os.path.dirname(os.path.abspath(__file__))
M3 = os.path.join(D, '..', '..', 'mascote', '3d')

# the order is the load order: a module may use what an earlier one sets up at load, and the points are joined in this order
MODULES = ['src/core/open.js', 'src/core/assets.js', 'src/core/catalogues.js', 'src/blocks/registry.js', 'src/core/state.js', 'src/core/media.js', 'src/core/words.js',
           'src/core/content.js', 'src/core/util.js', 'src/core/ext.js', 'src/core/undo.js', 'src/core/scope.js', 'src/core/theme.js', 'src/core/profile.js', 'src/services/fx-library.js', 'src/services/language.js', 'src/services/motion.js', 'src/core/effects.js', 'src/screen/router.js', 'src/services/offline.js', 'src/services/unprompted-plan.js', 'src/services/study-plan.js', 'src/editor/components.js', 'src/editor/prefs.js', 'src/editor/kit.js', 'src/editor/tree.js', 'src/editor/shell.js', 'src/editor/plan.js', 'src/editor/publish-tab.js', 'src/services/unprompted.js', 'src/editor/plan-tab.js',
           'src/editor/json.js', 'src/editor/card-tab.js', 'src/editor/demo.js', 'src/editor/global-tab.js', 'src/editor/looks.js',
           'src/editor/selftest-texts.js', 'src/phone/shell.js', 'src/screen/device.js', 'src/screen/choose.js',
           'src/components/registry.js', 'src/components/buttons.js', 'src/components/chips.js', 'src/components/controls.js', 'src/components/fields.js', 'src/components/lists.js',
           'src/components/surfaces.js', 'src/components/messages.js', 'src/components/talk.js', 'src/components/type.js', 'src/components/media.js', 'src/components/nav.js', 'src/components/card.js', 'src/components/shapes.js', 'src/components/templates.js', 'src/components/frames.js', 'src/card/motion.js', 'src/card/interactions.js',
           'src/card/sections.js', 'src/phone/sheet.js', 'src/phone/feedback.js', 'src/editor/selftest.js',
           'src/editor/words-tab.js', 'src/editor/focus.js', 'src/editor/accordion.js', 'src/editor/guide-tab.js', 'src/editor/app-tab.js', 'src/editor/app-tokens.js', 'src/editor/app-effects.js',
           'src/card/chrome.js',
           'src/card/contents.js', 'src/card/effects.js', 'src/guide/tour.js', 'src/editor/texts.js',
           'src/phone/preview-bar.js', 'src/phone/lab-column.js', 'src/phone/lab-keyboard.js', 'src/phone/lab-mic.js', 'src/phone/settings.js', 'src/card/terms.js', 'src/card/controls.js',
           'src/phone/grabber.js', 'src/card/blocks.js', 'src/card/demo-card.js',
           'src/card/pages.js', 'src/card/page-open.js', 'src/card/elements.js', 'src/media/compare.js', 'src/media/gallery.js', 'src/media/stage.js', 'src/media/model.js', 'src/media/panorama.js', 'src/media/library.js', 'src/media/make.js', 'src/card/block-looks.js',
           'src/editor/marker-tab.js', 'src/card/hero.js', 'src/card/story.js', 'src/card/peek.js',
           'src/phone/redraw.js', 'src/card/chrome-pinned.js', 'src/card/locate.js', 'src/card/hints.js', 'src/card/states.js',
           'src/guide/ask.js', 'src/guide/readalong.js', 'src/guide/highlight.js', 'src/guide/focus.js', 'src/mascot/face.js', 'src/mascot/play.js',
           'src/audiences/audiences.js', 'src/audiences/lenses.js', 'src/guide/person.js', 'src/guide/dock.js',
           'src/services/voice.js', 'src/guide/controls.js', 'src/guide/capsule.js', 'src/guide/card-strip.js', 'src/guide/voice-test.js', 'src/guide/autotour.js', 'src/world/camera-ask.js', 'src/mascot/peek.js', 'src/mascot/walk.js',
           'src/world/wall.js', 'src/world/camera.js', 'src/world/guide-button.js', 'src/agent/agent.js', 'src/agent/tools.js', 'src/agent/console.js',
           'src/agent/scenes.js', 'src/mascot/azu3d.js', 'src/mascot/models.js', 'src/mascot/props.js', 'src/mascot/gestures.js', 'src/mascot/director.js', 'src/mascot/placement.js',
           'src/mascot/size.js', 'src/world/markers.js', 'src/world/geometry.js', 'src/world/places.js', 'src/world/labels.js', 'src/world/world.js', 'src/world/wall-life.js', 'src/world/wall-hosts.js', 'src/world/on-tap.js', 'src/world/on-tap-compose.js', 'src/world/wall-panel.js', 'src/world/bright-light.js', 'src/editor/world-rows.js', 'src/guide/guide-scenes.js', 'src/services/voice-live.js', 'src/mascot/mouth.js',
           'src/guidance/catalog.js', 'src/guidance/scheduler.js', 'src/guidance/service.js', 'src/guidance/present.js',
           'src/guidance/editor.js', 'src/guidance/scenes.js', 'src/guide/tell-more.js', 'src/guide/saved-place.js', 'src/guide/tour-end.js', 'src/guide/game-ask.js', 'src/services/voice-coverage.js', 'src/editor/guide-voice.js', 'src/editor/guide-gestures.js', 'src/mascot/expression.js', 'src/guide/mascot-profile.js', 'src/guide/hero-start.js', 'src/guide/teleprompter.js', 'src/guide/panel-look.js', 'src/guide/demo-hand.js', 'src/mascot/attention.js', 'src/mascot/idle.js', 'src/editor/guide-ladder.js', 'src/guide/tour-scroll.js', 'src/screen/main.js', 'src/card/mini-player.js', 'src/world/pointing.js', 'src/world/edge-guide.js', 'src/world/tour-stage.js', 'src/world/world-stage.js', 'src/world/world-tour.js', 'src/world/card-wall.js', 'src/world/route-plan.js', 'src/world/wall-route.js', 'src/world/visit-time.js', 'src/world/route-resume.js', 'src/world/route-way.js', 'src/world/route-choices.js', 'src/world/route-crowd.js', 'src/world/route-lead.js', 'src/world/route-stack.js', 'src/world/route-ambient.js', 'src/world/zone-plan.js', 'src/world/game-plan.js', 'src/world/find-plan.js', 'src/world/ask-plan.js', 'src/world/suggest-graph.js', 'src/world/suggest-plan.js', 'src/world/loupe-plan.js', 'src/world/zones.js', 'src/world/long-wall.js', 'src/world/wall-welcome.js', 'src/world/wall-strip.js', 'src/world/wall-moments.js', 'src/world/moment-plan.js', 'src/world/time-plan.js', 'src/world/time-play-plan.js', 'src/phone/session-plan.js', 'src/feedback/feedback-plan.js', 'src/world/geo-osm-lab.js', 'src/world/geo-corners-lab.js', 'src/world/geo-wikidata-lab.js', 'src/world/geo-heights-lab.js', 'src/world/geo-plan.js', 'src/world/geo-way-plan.js', 'src/world/story-plan.js', 'src/world/story-shelf-plan.js', 'src/world/step-onwall.js', 'src/world/wall-scene.js', 'src/world/wall-acts.js', 'src/world/time-control.js', 'src/world/time-wall.js', 'src/world/time-day.js', 'src/world/time-card.js', 'src/world/geo-wall.js', 'src/world/geo-pick.js', 'src/world/map-layers.js', 'src/world/geo-oldmap.js', 'src/world/wall-show.js', 'src/world/show-watch.js', 'src/world/time-journey.js', 'src/world/story-show.js', 'src/world/story-editor.js', 'src/world/story-route.js', 'src/world/sound-walk.js', 'src/world/moment-scenes.js', 'src/world/time-scenes.js', 'src/world/time-day-scenes.js', 'src/world/geo-scenes.js', 'src/world/story-scenes.js', 'src/world/story-route-scenes.js', 'src/world/tour-scenes.js', 'src/world/route-scenes.js', 'src/world/find-scenes.js', 'src/world/suggest-scenes.js', 'src/media/make-scenes.js', 'src/editor/app-main.js', 'src/screen/explore.js', 'src/screen/start.js', 'src/screen/you.js', 'src/world/find.js', 'src/world/suggest.js', 'src/world/wall-loupe.js', 'src/world/route-mine.js', 'src/world/route-themes.js', 'src/world/time-panel.js', 'src/screen/album.js', 'src/world/wall-hunt.js', 'src/world/wall-puzzle.js', 'src/world/wall-quest.js', 'src/world/game-family.js', 'src/world/wall-questions.js', 'src/world/wall-rally.js', 'src/world/wall-sort.js', 'src/world/time-loupe.js', 'src/world/time-games.js', 'src/world/suggest-moments.js', 'src/world/tour-asks.js', 'src/world/story-shelf.js', 'src/world/story-weave.js', 'src/world/story-shelf-scenes.js', 'src/screen/capture-plan.js', 'src/screen/capture.js', 'src/screen/postcard-story.js', 'src/screen/clip.js', 'src/screen/challenge.js', 'src/feedback/feedback.js', 'src/feedback/feedback-content.js', 'src/feedback/feedback-opinion.js', 'src/services/network.js', 'src/services/device-state.js', 'src/services/packs.js', 'src/services/slices.js', 'src/services/study.js', 'src/screen/visit-card.js', 'src/world/geo-way.js', 'src/world/city-screen.js', 'src/world/place-numbers.js', 'src/world/under-river.js', 'src/world/caption-anchors.js', 'src/world/standing-spots.js', 'src/world/ar-states.js', 'src/world/geo-rise.js', 'src/world/geo-way-scenes.js', 'src/world/ontap-scenes.js', 'src/screen/shell-scenes.js', 'src/screen/capture-scenes.js', 'src/feedback/feedback-scenes.js', 'src/phone/shared-play.js', 'src/world/play-scenes.js', 'src/world/matrix-scenes.js', 'src/editor/app-screens.js', 'src/editor/tree-scenes.js', 'src/components/ds-scenes.js', 'src/core/boot.js']
# the cascade depends on this order: a new style goes at the end, or beside the rule it overrides
STYLES = ['src/core/fonts.css', 'src/core/base.css', 'src/services/motion.css', 'src/card/card-base.css', 'src/phone/sheet.css', 'src/guide/tour.css', 'src/editor/texts.css', 'src/editor/accordion.css',
          'src/card/controls.css', 'src/card/blocks.css', 'src/card/elements.css', 'src/editor/marker-tab.css', 'src/editor/geo-pick.css', 'src/card/hero.css',
          'src/phone/grabber.css', 'src/card/hints.css', 'src/card/states.css', 'src/card/terms.css', 'src/guide/readalong.css', 'src/guide/focus.css',
          'src/mascot/play.css', 'src/mascot/reactions.css', 'src/audiences/audiences.css', 'src/audiences/lenses.css', 'src/guide/person.css',
          'src/guide/dock.css', 'src/guide/controls.css', 'src/guide/capsule.css', 'src/guide/card-strip.css', 'src/guide/voice-test.css', 'src/world/camera-ask.css', 'src/mascot/peek.css', 'src/mascot/expression.css', 'src/mascot/attention.css', 'src/mascot/walk.css',
          'src/world/guide-button.css', 'src/agent/agent.css', 'src/agent/scenes.css', 'src/world/markers.css', 'src/world/on-tap.css', 'src/world/on-tap-compose.css', 'src/world/wall-panel.css', 'src/world/world-tour.css', 'src/world/card-wall.css', 'src/world/wall-route.css', 'src/world/route-way.css', 'src/world/wall-strip.css', 'src/world/wall-welcome.css', 'src/world/wall-hunt.css', 'src/world/wall-puzzle.css', 'src/world/wall-quest.css', 'src/world/wall-rally.css', 'src/world/wall-sort.css', 'src/world/wall-scene.css', 'src/world/wall-acts.css', 'src/world/time-control.css', 'src/world/time-day.css', 'src/world/time-card.css', 'src/world/time-loupe.css', 'src/world/time-games.css', 'src/world/map-layers.css', 'src/world/show-watch.css', 'src/world/story-show.css', 'src/world/geo-way.css', 'src/world/city-screen.css', 'src/world/sound-walk.css', 'src/world/wall-hosts.css', 'src/phone/shared-play.css', 'src/feedback/feedback.css', 'src/services/network.css', 'src/services/packs.css', 'src/screen/postcard-story.css', 'src/screen/challenge.css', 'src/editor/feedback-log.css',
          'src/mascot/azu3d.css', 'src/mascot/props.css', 'src/mascot/models.css', 'src/mascot/size.css', 'src/editor/demo.css',
          'src/guidance/present.css', 'src/guidance/editor.css', 'src/guide/autotour.css', 'src/guide/tell-more.css',
          'src/guide/saved-place.css', 'src/guide/tour-end.css', 'src/guide/game-ask.css', 'src/guide/mascot-profile.css', 'src/guide/hero-start.css', 'src/guide/highlight.css', 'src/guide/teleprompter.css', 'src/guide/panel-look.css', 'src/card/page-open.css', 'src/guide/demo-hand.css', 'src/guide/tour-scroll.css', 'src/screen/screen.css', 'src/screen/main.css', 'src/world/ar-states.css', 'src/world/find.css', 'src/world/wall-loupe.css', 'src/world/route-mine.css', 'src/world/time-panel.css', 'src/screen/start.css', 'src/screen/you.css', 'src/components/frames.css', 'src/components/shapes.css', 'src/components/kit.css', 'src/components/buttons.css', 'src/components/chips.css', 'src/components/controls.css', 'src/components/fields.css',
          'src/components/lists.css', 'src/components/surfaces.css', 'src/components/messages.css', 'src/components/talk.css', 'src/components/type.css', 'src/components/media.css', 'src/media/compare.css', 'src/media/gallery.css', 'src/media/media.css', 'src/components/nav.css', 'src/components/card.css', 'src/screen/capture.css', 'src/editor/app-tab.css', 'src/editor/kit.css', 'src/world/standing-spots.css', 'src/card/mini-player.css', 'src/screen/formats.css']


def rd(*p):
    return io.open(os.path.join(D, *p), encoding='utf-8').read()


# embedded: each placeholder becomes its file as it is: the framework's words (realstrings.json) and the faces (src/core/fonts.css:
# media/FONT_*.txt, each a data: URL), so the page has its words and its faces even opened from disk
EMBED = [('__REALSTR__', os.path.join(D, 'src', 'core', 'realstrings.json'))]
EMBED += [('__FONT_' + k + '__', os.path.join(D, 'media', 'FONT_' + k + '.txt')) for k in
          ('FRAUNCES', 'ATK400', 'ATK500', 'ATK600', 'ATK700', 'MONO400', 'MONO500', 'FREDOKA')]
# beside the page, in assets/: the pictures live there (committed); the 3D mascot's models and thumbnails are copied there from
# proj_guides/mascote/3d (assets/mascot/, not committed). The code names each file by its path ("assets/..."); a path it names that
# assets/ lacks fails the build. Over http (tools/serve.py, the published Lab) they load; opened from disk the models cannot be
# fetched nor a picture read back from a canvas, and the Editor says so (editor/shell.js's fileOnlyNotice)
MASCOT_MODELS = ('azu', 'mouse', 'explorer', 'poet', 'soldier')
COPY = [(os.path.join(M3, m + '.glb'), os.path.join('assets', 'mascot', m + '.glb')) for m in MASCOT_MODELS]
COPY += [(os.path.join(M3, 'thumbs', m + '.png'), os.path.join('assets', 'mascot', 'thumbs', m + '.png')) for m in MASCOT_MODELS]
# the media's stand-ins (merge P5.1): Unity's own samples (Services/Runtime/Resources/TileStories/CardMedia, since M0b), copied to assets/media/ (not
# committed), so the Lab and Unity show the same model and panorama; the model also as its .glb.js (media/stage.js loads it as the
# mascot's: the host serves no .glb). A model over 12 MB could not be published (16 MB a file as base64): the build refuses it
CARDMEDIA = os.path.join(D, '..', '..', '..', 'TileStories', 'Assets', 'Framework', 'Services', 'Runtime', 'Resources', 'TileStories', 'CardMedia')
MEDIA_MODELS = ('azulejo_arch',)
COPY += [(os.path.join(CARDMEDIA, 'models', m + '.glb'), os.path.join('assets', 'media', m + '.glb')) for m in MEDIA_MODELS]
COPY += [(os.path.join(CARDMEDIA, 'panoramas', 'tiled_room_360.jpg'), os.path.join('assets', 'media', 'tiled_room_360.jpg'))]
# the hosts' fixtures (round P9.3, tools/fixtures.js, committed in assets/fixtures/): the model with a clip, also as its .glb.js
FIXTURE_MODELS = ('arch_fall',)
GLB_MAX = 12 * 1024 * 1024
# the Editor's index (Unity's PoiEditor/EditorIndex.json, the source of every tab, node and row), embedded for editor/tree.js
# (__EDINDEX__): each tab's name and first line by its Lab id; each node by its Lab node (lab.node): its number, name, sub-line,
# milestone, shown state, whether the Lab draws any of its parts, and its TODO lines (its later rows, but those pending the OK)
EDITOR_INDEX = os.path.join(D, '..', '..', '..', 'TileStories', 'Assets', 'Framework', 'PoiEditor', 'EditorIndex.json')
# the Lab -> Unity plan (__UNITYPLAN__, the Plano tab, editor/plan-tab.js, LAB ONLY): _6.0's §4.2 milestones table and §5's Lab finish
# rounds table, parsed here (one home, never copied); a table that cannot be parsed fails the build
UNITY_PLAN_MD = os.path.join(D, '..', '..', '_6.0_Unity_Implementation_Plan.md')


def unity_plan():
    import json
    s = io.open(UNITY_PLAN_MD, encoding='utf-8').read()

    def table(head, stop, cols):
        a = s.index(head)
        b = s.index(stop, a) if stop else len(s)
        rows = []
        for ln in s[a:b].splitlines():
            if not ln.startswith('| ') or ln.startswith('|---') or ln.startswith('| M |') or ln.startswith('| Round |'):
                continue
            c = [x.strip() for x in ln.strip().strip('|').split(' | ')]
            assert len(c) == cols, '_6.0 %s: a row with %d cells, not %d: %s' % (head, len(c), cols, ln[:80])
            rows.append(c)
        assert rows, '_6.0 %s: no rows parsed' % head
        return rows
    blocks = []
    for c in table('### 4.2 Milestones', '### 4.3', 6):
        m = re.match(r'^\*\*([^*]+)\*\*\s*(.*)$', c[0])
        assert m, '_6.0 §4.2: a block without its bold id: ' + c[0][:60]
        blocks.append({'id': m.group(1).strip(), 'name': m.group(2).strip(), 'what': c[1], 'gate': c[2], 'kit': c[3], 'lab': c[4], 'status': c[5]})
    a = s.index('**Lab finish rounds**')
    rounds = [{'round': c[0], 'before': c[1], 'items': c[2]} for c in table('**Lab finish rounds**', '\n## ', 3)]
    return json.dumps({'blocks': blocks, 'rounds': rounds}, ensure_ascii=False)


def ed_index():
    import json
    j = json.load(io.open(EDITOR_INDEX, encoding='utf-8'))
    tabs, nodes = {}, {}

    def todo(rows, block, out):
        for r in rows:
            if r['status'] == 'later' and not r.get('pending'):
                out.append([r['name'], r.get('block') or block])
            todo(r.get('rows', []), block, out)
        return out

    def walk(ns, tab):
        for n in ns:
            ln = (n.get('lab') or {}).get('node') or 'stub-' + n['number']  # a node the Lab has not drawn yet (U-LAB-CATCHUP): an empty page
            assert ln not in nodes, 'EditorIndex.json: node %s names no Lab node of its own (lab.node)' % n['number']
            nodes[ln] = {'n': n['number'], 'name': n['name'], 'sub': n.get('sub', ''), 'block': n['block'], 'shown': n.get('shown', ''), 'tab': tab, 'scope': n.get('scope', ''),
                         'drawn': any(p.get('lab') for p in n['parts']) or bool(n.get('nodes')), 'todo': todo(n['rows'], n['block'], [])}
            walk(n.get('nodes', []), tab)
    # the rows whose behaviour the Lab never proved (the index's `effect`): the self-test lists a NO EFFECT on their exact key apart
    unproven = []

    def eff(rows):
        for r in rows:
            if r.get('effect') and r.get('data'):
                unproven.extend(k.strip() for k in r['data'].split(',') if k.strip().startswith(('D.', 'P.')))
            eff(r.get('rows', []))

    def effn(ns):
        for n in ns:
            eff(n.get('rows', []))
            effn(n.get('nodes', []))
    for t in j['tabs']:
        effn(t['nodes'])
    for t in j['tabs']:
        if t.get('labTab'):
            tabs[t['labTab']] = {'name': t['name'], 'line': t['line'], 'block': t.get('block', '')}
            walk(t['nodes'], t['labTab'])
    # the rows the Publish tab lists (round L2e, editor/publish-tab.js): each row carrying a check, its group (a 9.x node), its severity, its home node
    checks = []

    def chk(rows, num):
        for r in rows:
            if r.get('check'):
                checks.append({'group': r['check'].get('group'), 'severity': r['check'].get('severity'), 'name': r['name'], 'node': num})
            chk(r.get('rows', []), num)

    def chkn(ns):
        for n in ns:
            chk(n.get('rows', []), n['number'])
            chkn(n.get('nodes', []))
    for t in j['tabs']:
        chkn(t['nodes'])
    return json.dumps({'version': j['indexVersion'], 'tabs': tabs, 'nodes': nodes, 'unproven': unproven, 'checks': checks}, ensure_ascii=False)
ASSET_REF = re.compile(r'assets/[\w./-]+\.(?:jpg|jpeg|png|glb|webp|mp3)')


def copy_assets():
    for src, dst in COPY:
        dst = os.path.join(D, dst)
        if not os.path.exists(dst) or os.path.getmtime(dst) < os.path.getmtime(src) or os.path.getsize(dst) != os.path.getsize(src):
            os.makedirs(os.path.dirname(dst), exist_ok=True)
            shutil.copy2(src, dst)
    glb_scripts()


# each model also as a script, assets/mascot/<id>.glb.js: it registers the model's bytes (base64) in one global registry keyed by the
# model id (window.AZ3D_GLB), nothing else. mascot/azu3d.js loads the chosen model by <script> from it: the published artifact serves
# no .glb, and a script loads from disk (file://) too. The .glb files stay for the local server and for Import.
def glb_scripts():
    for folder, m in [('mascot', m) for m in MASCOT_MODELS] + [('media', m) for m in MEDIA_MODELS] + [('fixtures', m) for m in FIXTURE_MODELS]:
        glb = os.path.join(D, 'assets', folder, m + '.glb')
        assert os.path.getsize(glb) <= GLB_MAX, glb + ': a model over 12 MB cannot be published (its .glb.js passes the host limit of 16 MB a file)'
        js = glb + '.js'
        if os.path.exists(js) and os.path.getmtime(js) >= os.path.getmtime(glb):
            continue
        data = base64.b64encode(open(glb, 'rb').read()).decode('ascii')
        io.open(js, 'w', encoding='ascii', newline='\n').write('(window.AZ3D_GLB=window.AZ3D_GLB||{})["%s"]="%s";\n' % (m, data))


def build():
    copy_assets()
    js = '\n'.join(rd(m) for m in MODULES)
    css = ''.join(rd(s) for s in STYLES)
    assert '__EDINDEX__' in js, '__EDINDEX__'
    js = js.replace('__EDINDEX__', ed_index())
    assert '__UNITYPLAN__' in js, '__UNITYPLAN__'
    js = js.replace('__UNITYPLAN__', unity_plan())
    for key, path in EMBED:
        assert key in js or key in css, key
        data = io.open(path, encoding='utf-8').read()
        js, css = js.replace(key, data), css.replace(key, data)
    named = sorted(set(ASSET_REF.findall(js + css)))
    missing = [a for a in named if not os.path.isfile(os.path.join(D, a))]
    assert not missing, 'the page names files that assets/ lacks: ' + ', '.join(missing)
    # the page carries no full-line comment, indentation or trailing space (tools/trim_page.js proves the tokens are the same): the page's size cap counts them
    r = subprocess.run(['node', os.path.join(D, 'tools', 'trim_page.js')], input=js.encode('utf-8'), capture_output=True)
    assert r.returncode == 0, 'tools/trim_page.js: ' + r.stderr.decode('utf-8', 'replace')
    js = r.stdout.decode('utf-8')
    html = rd('src', 'page', 'head.html') + '<style>' + css + '</style>\n' + rd('src', 'page', 'page.html') + '\n<script>\n' + js + '\n</script>\n'
    io.open(os.path.join(D, 'tilestories-lab.html'), 'w', encoding='utf-8').write(html)
    size = sum(os.path.getsize(os.path.join(D, a)) for a in named)
    print('built', len(html), '+ assets/: %d files, %.1f MB' % (len(named), size / 1e6))


# the JavaScript syntax check: node --check on every file of src/ and tests/ (a syntax error fails the build, never only the page's
# load); prints one line per file that fails and the count, returns 0 when every file parses. The shared scope's two halves
# (src/core/open.js opens it, src/core/boot.js closes it) parse only together: they are checked as one file
SCOPE_HALVES = (os.path.join('src', 'core', 'open.js'), os.path.join('src', 'core', 'boot.js'))


def js_syntax():
    import tempfile
    bad, todo = [], []
    for top in ('src', 'tests'):
        for root, _, files in os.walk(os.path.join(D, top)):
            todo += [os.path.join(root, f) for f in sorted(files) if f.endswith('.js') and os.path.relpath(os.path.join(root, f), D) not in SCOPE_HALVES]
    with tempfile.TemporaryDirectory() as tmp:
        joined = os.path.join(tmp, 'open+boot.js')
        io.open(joined, 'w', encoding='utf-8').write('\n'.join(rd(h) for h in SCOPE_HALVES))
        for q in todo + [joined]:
            r = subprocess.run(['node', '--check', q], capture_output=True, text=True)
            if r.returncode:
                bad.append(q)
                print('FAIL js syntax: ' + (os.path.relpath(q, D) if q != joined else ' + '.join(SCOPE_HALVES)) + '\n' + (r.stderr or '').strip())
    print(('ok  ' if not bad else 'FAIL') + ' js syntax: %d files with a syntax error (allowed 0)' % len(bad))
    return 1 if bad else 0


# the checks, in this order: the JavaScript syntax, the structure check, the effects, media, blocks' and lists' checks, the Editor's in-place check, the Unity lint, the theme's ratchet. The build runs them after it
# writes the page, and tools/publish.py before it stages an upload (it refuses when one fails): one list, both readers; a check is a
# command, or a function of this file
CHECKS = [('the JavaScript syntax check', js_syntax),
          ('the structure check', ['node', os.path.join(D, 'check_structure.js')]),
          ('the effects check', ['node', os.path.join(D, 'tools', 'effects_check.js')]),
          ('the media check', ['node', os.path.join(D, 'tools', 'media_check.js')]),
          ("the blocks' check", ['node', os.path.join(D, 'tools', 'block_check.js')]),
          ("the lists' check", ['node', os.path.join(D, 'tools', 'vocab_check.js')]),
          ("the Editor's in-place check", ['node', os.path.join(D, 'tools', 'inplace_check.js')]),
          ('the Unity lint', [sys.executable, os.path.join(D, 'tools', 'unity_lint.py')]),
          ('the theme ratchet', [sys.executable, os.path.join(D, 'tools', 'theme_ratchet.py')]),
          ("the UI words' string table (ui_words.csv, written)", ['node', os.path.join(D, 'tools', 'words_csv.js')])]


def run_checks():
    """run every check (each prints its own lines); the names of the ones that failed, [] when all passed"""
    return [name for name, cmd in CHECKS if (cmd() if callable(cmd) else subprocess.call(cmd, cwd=D))]


if __name__ == '__main__':
    # --published: the app's build (only approved records with their stills ship: the media check fails on any other); the Lab's warns
    if '--published' in sys.argv:
        os.environ['MEDIA_STAGE'] = 'published'
    build()
    if '--no-check' not in sys.argv:
        sys.exit(1 if run_checks() else 0)
