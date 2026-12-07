# TileStories Lab

The one prototype of the TileStories app: one HTML page, built from the modules in `src/`, that shows the app as a visitor meets
it (the wall and the AR view, the App screens, On tap, the Detail Card and its blocks, the AI guide Azu over everything) next to
the POI Editor that configures it. It specifies the Unity app: its tokens, folders and data use Unity's names, and every value in it
is an experiment until it is judged in the real scene. The plan it follows: `../../_4.2_Lab_Merge_Plan.md`; a new chat starts from
`../../_4.2.1_Handoff.md`.

- **The link:** https://claude.ai/artifact/7JRP5QuZwQNg3592A59ATc (the page plus its files; private to the developer; published from a
  clean copy of HEAD, skill `lab-publish`).
- **The one Lab:** this folder, served by `tools/serve.py` (port 8642). Every test, capture and print runs it; a copy is only a fresh
  `git worktree` of HEAD made for a core or full run (below) and removed after it; never an older worktree, a temp stage or a scratch copy.
- **This folder:** `lab_src/` (the code, its build, tests and tools), beside `../voicebench/` (the guide's recorded voices),
  `../music/` (the guide's music), `../sfx/` (the scenes' sound effects, `sfx/sounds.js`), `../design_review/` (the review pages the developer answers), `../research/` and `../briefs/`.

## Where each domain lives

Each module and what it owns, its Editor rows and its tests: `PROTOTYPE_STRUCTURE.md` (the structure guide: the layers, the
domains and their owners, the build's checks, "Where a change goes"). Every Editor row's place: `EDITOR_INDEX.md`.

| Layer / domain | Code (`src/`) | Its map |
|---|---|---|
| Core: the build's scope, hooks and events, the state roots (`D` the author's, `P` the visitor's, `ui` what is happening, `LAB` the Lab's), Undo on `D`, the media records | `core/` | `STATE_MAP.md` |
| Theme: Unity's `--ts-*` tokens per style × mode × knob, written by `applyTokens()`; the profile (audience, visit length, style, mode, text size, Reduce Motion) and the scope | `core/theme.js`, `core/profile.js`, `core/scope.js` | `THEME_MAP.md`, `../../_4.1.7_App_Design_System.md` |
| Services: voice, language, motion | `services/` | `VOICE_MAP.md`, `LANG_MOTION_MAP.md` |
| Components: the one registry of UI parts every screen, the card and the guide draw with | `components/` | `COMPONENT_MAP.md` |
| Screens: the router (`go` / `back`, overlays, action views), the devices, Start, Onboarding, Main AR, Explore (the non-AR path), Settings, You, the album | `screen/`, `phone/` | `SCREENS_MAP.md` |
| World: the wall, the camera, markers, regions, Wall Life, On tap | `world/` | `SCREENS_MAP.md` |
| Media: 3D, 360, Compare, the gallery, the stage | `media/` | `MEDIA_MAP.md` |
| The Detail Card and its blocks | `card/`, `blocks/` (the block registry), `audiences/` | `BLOCKS_MAP.md` |
| The guide (Azu): the tour, the dock, the person, the mascot, the guidance's tips, Ask Azu | `guide/`, `mascot/`, `guidance/`, `agent/` | `VOICE_MAP.md` |
| The Editor: the eight tabs from one tree, the kit, the scope bar, the demos | `editor/` | `EDITOR_INDEX.md` |
| The page | `page/` | -- |

**Words:** `src/core/realstrings.json` (the framework's real words, with their owner part; `python strings.py` re-imports them from
Unity's `CardStrings.asset`); the Lab's own words are `src/core/words.js`'s `LABSTR`. **Lab only:** what exists only to build, show
and test the Lab (the scenes, the self-test, the hash routes, the Preview (the Editor panel's top strip), the local server, the keys) is listed in
`PROTOTYPE_STRUCTURE.md`, "Lab-only", and carries the LAB ONLY badge in the Editor.

## Build

- `npm install` once here (acorn, for `check_structure.js`; playwright-core, for the tests: `tests/pw.js`, `PW=<path>` names another
  copy). Python 3 for the build and the tools.
- `python build.py` writes `tilestories-lab.html` here (about 3.8 MB, its words and faces embedded), copies the 3D mascot's models
  and thumbnails from `proj_guides/mascote/3d` to `assets/mascot/` (each model also as `<id>.glb.js`, the one way the page loads a
  model) and the media records' files to `assets/media/` (none of them committed; the pictures are in `assets/`), then runs
  `build.py`'s `CHECKS`, every one at 0 or it fails: the JavaScript syntax, the structure check, the effects, media, blocks, lists and
  in-place checks, the Unity lint and the theme's ratchet. What each one counts: `PROTOTYPE_STRUCTURE.md`, "Rules" and "The check".
  `python build.py --published` is the app's build (the media check fails on a record not ready for visitors).
- **The ratchets:** `python tools/theme_ratchet.py --lower` and `python tools/unity_lint.py --write-ratchet` lower their json after a
  cleanup (never raise it); `tools/block_ratchet.json`'s counts only go down (`node tools/block_check.js --lower`, `--list`).

## Serve

`python tools/serve.py` serves the Lab's folder on this computer: open http://localhost:8642/lab_src/tilestories-lab.html (Ctrl+C
stops it). `LAB_PORT=8643` picks another port, one per copy of the Lab (a `git worktree` running a tier beside the next round); the
tests, `run_tests.js` and the .ps1 scripts read the same variable. `--ensure` accepts a server only if it serves this folder, else it
says which and exits 1; the tests start it that way when it is not running. Over http the page loads its `assets/`, reads a picture
back from a canvas (Photo of the view, the mascot's figure) and seeks a recorded line (the server answers Range requests); the voice
sets and the music (`../voicebench/`, `../music/`) and `keys.local.js` load as from disk. Opened by a double-click (`file://`) the page
still runs, without the 3D mascot or photos, and the Editor says so on one line.

## Prove it

- **The self-test:** `powershell -ExecutionPolicy Bypass -File tests/runtest8.ps1` opens the page headless with `#selftest`: every
  option, text and demo field must change the phone or be classed behaviour, and every row of every tab has its demo but the named
  exemptions (`ROW_DEMO_EXEMPT`, each with its reason). It prints `bad=0` when all is well. With no `-tabs` it walks the eight tabs
  (`ED_TABS`, `editor/tree.js`) as four walks, one after another (card / guide / places, global, app, library, exp / words, whose walk
  also works every tab's texts in slices of 20 fields), and sums them; each walk prints a TAB line per tab (its controls, the Editor's
  elements, seconds, heap). `-tabs guide` walks one tab (add `words` for the texts); `-single` is one walk of every tab, many times
  slower.
- **The guarded runner** (`tests/runtest8.ps1`, its header): one walk at a time; the walk runs in slices (`editor/selftest.js`, ten
  controls a task, a full collection between slices) and a control that throws is one ERROR result; `tests/selftest_walk.js` drives the
  page until its JSON is written; Edge's JavaScript heap is capped (2 GB); every 10 s the runner samples the walk's own Edge processes
  and the PC's free memory and stops the walk at 3 GB in one process or under 2 GB free ("MEMORY: <tabs> stopped at N MB after M min",
  exit 1); `-minutes` (20 by default) stops a longer walk ("TIMEOUT"); each walk prints "PEAK: <tabs> N MB" and fails over its 1.5 GB
  budget ("OVER BUDGET", exit 2).
- **The test files:** `node run_tests.js` runs every `tests/test*.js` (not the `*_live` ones, which spend a provider's quota) and lists
  the failed checks: `--only=test8i,test9b` runs some, `--core` the core set (below), `--changed` lists a round's files (the test files
  `PROTOTYPE_STRUCTURE.md` names for every module changed). One file at a time (two at once slow each other past their timings); a file
  that crashed at its start runs once more. Each test drives the page over the local server with real taps, drags and keys and prints
  PASS / FAIL per check; `MUTATE=1` turns a file's named checks red to prove they can fail. What each file checks: `tests/README.md`.
- **`tests/pw.js`** is the tests' one launch: the installed Edge (no browser downloaded), `labUrl(hash)` over the local server, one
  navigation limit (`NAV_TIMEOUT_MS` 120 s), the launch args every Edge takes (`LAUNCH_ARGS`: `--disable-accelerated-2d-canvas`, so a
  headless Edge without a GPU never rasterises the wall's per-frame 2D canvas on the software GPU), and the two waits of every
  placement check: `tourLanded` (the tour's `tourScroll.landed`) and `tipPlaced` (a tip's `gdTip.placed`), polled each frame, never
  "unchanged between two time samples". `#probe` opens a handle on the page: `window.LAB.run(code)` runs code in the page's scope,
  where `D`, `P`, `ui` and `LAB` are.
- **Captures:** `tests/shots8b.ps1` captures the demo card at each kind (`#dcshot=<kind>`); `#pshot=<stop>|<scroll>` opens the card at
  a stop and a scroll.
- **Never run the self-test and `run_tests.js` together, and never two Edge runs at once:** this is a 16 GB laptop; before a timed run,
  free memory over about 3 GB and the CPU under about 40 %.

## Levels: what a round runs

The rule's home is skill `lab-round` §3 (`.claude/skills/lab-round/SKILL.md`). A round is one change the developer can look at (a feature, a
fix, a family of rows), counted by rounds, never by date; a prototype's tests never cost more than building it.
- **While building, look first:** after each change only `python build.py` (every check at 0), then capture the phone at 390 px, light
  and dark, and the Editor tab, and fix until the app and the Editor look right. No test file runs in this loop.
- **Feature tests, every round (about 5-15 min):** the round's own test file(s) and their mutation (`MUTATE=1`), the self-test of the
  tab it touched (`tests/runtest8.ps1 -tabs <tab>`), and at most 1-2 more files the brief names: `node run_tests.js --only=<files>`.
  Never "the files of every module you change", never `--changed`'s pull. Run `-tabs guide`, `-tabs words` and `-tabs card` as separate
  calls (a walk's cost grows faster than its controls). The pure logic checks run in Node, with no browser, where that is simple. A
  round that changes shared code still closes on its feature tests; the core run is pulled forward instead.
- **Core tests, every 4-5 rounds (about 35 min):** `tests/runtest8.ps1` with no `-tabs` (bad=0), then `node run_tests.js --core`: the
  core set, the files that test the shared modules. `run_tests.js --core` reads this list (one list, in one place):
    <!-- core set -->
    - `test8f` (81 s): the phone's sheet, the grabber and the card's chrome (`phone/sheet`, `phone/grabber`, `card/chrome`):
      every screen sits in them; a change must move no frame.
    - `test8i` (36 s): the tour's read-along (`guide/tour`, `guide/readalong`, `guide/voice`): every step's words lit as said.
    - `test8n` (55 s): the guide as a person (`guide/person`): the introduction, pause and resume, the step placed above the panel.
    - `test8o` (37 s): the Guide Dock (`guide/dock`): its heights, the bubble, the talk button, the words' contrast.
    - `test9da` (about 250 s): the tour's controls (`guide/controls`, `world/guide-button`): Stop, its toast and the one offer back into
      a stopped tour, Previous, the ✦ and its menu on the card and the wall.
    - `test9dd` (about 140 s): test9da's contrast and the console's guide scenes (`guide/guide-scenes`, `world/guide-button`, `guide/dock`): the
      controls' words 4.5:1 and controls 3:1, light and dark; each scene pressed as the developer does.
    - `test9n` (87 s): the Editor's shell (`editor/shell`, `editor/demo`, `editor/card-tab`): every row of every tab has its demo
      (NO DEMO), a sample of each kind of row by real clicks.
    - `test9r` (71 s): the Guide tab (`editor/guide-tab`): its six sections (an accordion), every row key and foldout kept (but the ones it names as taken out), the levels, the draw time.
    - `test9se` (201 s): the shared words (`core/words`' `nameIn`: a name's article mid-sentence) and Mascot Off's ✦ alone.
    - `test9t` (271 s): the tour from each card (`guide/autotour`, `core/content`'s `KWORDS` and `POINTS`, `card/blocks`'
      `blockSays`): the four points' tours, EN and PT, no fact twice, the links, the intro lines, the teaser, the play by real taps.
    - `test9u` (229 s) and `test9ub` (240 s): the saved place and Tell me more (`guide/saved-place`, `guide/tell-more`): the one
      offer in each place, Continue within a visit and on the next, the deep parts, the pace, expiry, a changed tour, blocked storage.
    - `test10b` (20 s) and `test10c` (14 s): the state's roots and Undo / Redo (`core/state`, `core/undo`, `editor/shell`'s one write
      point), the local server and the assets beside the page (`tools/serve.py`, `build.py`): every module reads the roots and loads its files.
    - `test10d`, `test10e` and `test10f`: the screen router and the non-AR path (`screen/router`, `screen/explore`), the four devices
      with the card's stops and the guide (`screen/device`), the publish layout (`tools/publish.py`): every screen and frame sits in them.
    - `test10g` (1 s, Node) and `test10h`: the theme (`core/theme`, `editor/app-tab`): the contrast in linear light (the Lab -> Unity
      token contract is Unity's ThemeParityTests'), the knobs' cells, the one mode and the wall's picks by real clicks, with Undo: every
      screen draws with them.
    - `test10t` (1 s, Node) and `test10u` (about 60 s): the guide on the theme (`guide/*.css`, `guidance/present.css`, `world/*.css`,
      `agent/agent.css`): no palette of its own, no literal outside its `LAB ONLY` regions, every colour it paints a resolved token in Premium and
      Playful x light and dark (real clicks on the scope bar), Glass Solid leaving the colour to the look: the guide runs over every screen.
    - `test10i` (1 s, Node), `test10j` (about 20 s) and `test10k` (about 30 s): the profile and the kit (`core/profile`, `editor/kit`,
      `phone/settings`): the resolution (Expert forces Deep, auto look, the age band, the order), the scope bar and Settings by real
      clicks on one `P.profile`, Forget, every text at XL measured (nothing clipped or overlapping on the card and the dock), each kit
      widget writing its path with its demo and one Undo step: every screen and every Editor row stands on them.
    - `test10l` (1 s, Node), `test10m` (about 45 s) and `test10n` (about 15 s): the voice service and its coverage (`services/voice`,
      `services/voice-live`, `services/voice-coverage`, every module that says a line): every speaker of the guide goes through them.
    - `test10r` (1 s, Node) and `test10s` (about 20 s): the motion service (`services/motion`, `core/theme`'s resolved class,
      `phone/preview-bar`, `editor/app-tab`'s motion rows): every module that moves asks it, every app root carries its class.
    - `test10v` (about 40 s) and `test10w` (about 15 s): the component registry (`components/*`, `editor/app-tab`'s Components): every
      option of every component by real clicks (its path, one Undo step, its demo, its class, its drawing), the parts by real clicks and
      drags, the sizes measured, the look's picks and Playful's frames; the reach test's first half (every colour, font size, corner and
      padding a resolved token in Premium and Playful x light and dark; Text L reaching every part; no literal in the components' CSS):
      every screen, the card and the guide will stand on them.
    - `test10o` (1 s, Node), `test10p` (about 30 s) and `test10q` (about 15 s): the language service and the voice's Editor and Settings
      (`services/language`, `phone/settings`, `editor/words-tab`, `editor/guide-voice`, `editor/app-tab`): every word, speaker and number reads
      the visitor's language through them.
    - `test10x` (about 45 s): the Editor's tree (`editor/tree`, `editor/plan`, every tab's module, `core/theme`'s `wallTheme`): the eight
      tabs from one registry, every row on a node of its tab, every part the plan places drawn once on its node (a foldout by its id, a part that draws a row by its own mark), the plan's order, the parity with `EDITOR_INDEX.md` §4, no retired word, a
      reference row a link, and the app's default theme with a wall's override slot by slot (D23) by real clicks: every Editor row stands on it.
    - `test10y` (about 75 s): the Editor as an outline (`editor/plan`, `editor/accordion`, `editor/tree`'s TODO lines, `editor/marker-tab`'s
      lists, `core/content`'s `poiList`): each tab's first line (`EDITOR_INDEX.md` §0.2) and opening state by a real click, every node's TODO
      lines with their rounds, Places' three lists, a POI opened, Move later in the list and on the phone, Undo, no "Global Scene": every
      tab opens on it. `MUTATE=1` turns [outline], [todo], [places] and [name] red.
    - `test11c` (about 150 s): the reach test's card half, the looks (`tests/reachcard.js`, COMPONENT_MAP §4): every card part on its
      resolved tokens in Premium and Playful x light and dark, the fixed values fixed, no literal in their rules, §4's table and the test one
      list: every card part stands on the theme through it; [reach-blocks] every block kind's values (its parts in `src/blocks/registry.js`) on the demo card.
    - `test11k` (1 s, Node): the scope core (`core/scope.js`, call 33): an exact cell or empty, never another option's; the fill ("Filling an
      empty field") copies into empty cells only, a clear never; every empty cell listed; the cell key's fixed order: every value that varies by the visitor's options is read and written through it.
    - `test11l` (about 65 s): expand-all (`core/scope.js` with every reader moved): the phone signs the same for all of today's option
      combinations as on P3.5b1's base, and one written cell changes only its combinations: every phone screen reads its cells through it.
    <!-- /core set -->
- **Full tests, every 12-15 rounds and before a hand-off to Unity:** `tests/runtest8.ps1`, then `node run_tests.js` (every file, about
  3.5 h), then every mutation the tests name (`MUTATE=1`); the results replace `tests_baseline.json` (a new baseline).
- **Every file stays under 300 s**, so a full run stays bounded: a file over it is split by its own sections, the same checks and
  mutations moved, never dropped.
- A wider tier confirms, never discovers: green on the feature tests before the core, on the core before the full. A round's report
  names the tier it closed on and the rounds since the last core and full tests.
- **Core and full can run on a copy** (a `git worktree` of `master` outside this folder, `LAB_PORT` its own port) while the next round
  is built here, one heavy run at a time; a red it finds becomes an item of the round then running. **The copy's local files:** a
  worktree holds only what git tracks, so before its build the copy takes each path of `tests/local_paths.txt` (the keys, the private
  voice sets, the packed sets; one path a line from the repository's root, a folder ending in `/`, `*` a glob) from this tree to the
  same place in the copy, copied, never committed, never printed. From the repository's root, with `WT` the copy:
  `grep -v '^#' proj_guides/_4.2_TileStories_Lab/lab_src/tests/local_paths.txt | while read -r l; do for f in $l; do [ -e "$f" ] && mkdir -p "$WT/$(dirname "$f")" && cp -r "$f" "$WT/$(dirname "$f")/"; done; done`.
  The rest its own `python build.py` makes (the page, `assets/mascot/`, `assets/media/`).

## Look

- **A print presses what the developer presses:** a capture puts the phone in its state through the console's scenes (Guide › Ask Azu ›
  console, `AGSCENES`: e.g. `fs_loupe` types "pa" into the search) or the page's own calls (`goScreen`, `openOverlay`), then waits; it
  never redraws the phone (`renderPhone`) after an interaction it printed (a redraw is not what a visitor does), and it types through the
  field (`fsType`), never by setting its value.
The profile matrix (`tools/review/`, Python Playwright with the installed Edge, over the local server): rows the audience x the style
(Premium / Playful) x light / dark x text M / XL (the visitor's `P.profile`), columns the four devices (390 x 844, 844 x 390, 820 x 1180,
1180 x 820).
- `python tools/review/state_shots.py <outdir> [states|all] [devices|all] [profiles]`: the wall, Explore, the card at Peek / Half /
  Full, Settings, the dock in a tour and Who's exploring; one sheet per state (`<outdir>/sheets/<state>.png`), each cell in `<outdir>/raw/`.
- `python tools/review/inventory.py` lists every Editor fold of every tab into `tools/review/inventory.json`; then
  `python tools/review/section_shots.py <outdir> [tab] [ids|all] [devices|all]`: one sheet per fold with a demo, its first demo row's
  demo in every cell.

## Publish

A page plus its files, to the Lab's one artifact (the link above); the Architect publishes.
1. `python build.py`, green; `python ../voicebench/pack.py azure-ryan-duarte azure-sonia-raquel` when their lines changed
   (`../voicebench/README.md`, "Publishing").
2. `python tools/publish.py --json <file>`: first the build's `CHECKS`; when one fails it refuses and writes nothing (the same for
   `--stage`). Then the publish list, at the paths the page asks for: `tilestories-lab.html`, `assets/...` (the pictures, the mascot's
   thumbnails and its models as `<id>.glb.js`: the host serves no `.glb`), `voicebench/out/voicesets.js`, `packs.js`, each packed set's
   `pack-N.js` (its MP3s never), a set not packed one file each, `music/tracks.js` and its tracks, `sfx/sounds.js` and the scenes' sounds (`sfx/<scene>/*.mp3`), the hero files the media records name (`hero/...`, round P9.4: never `hero/source/`; a GLB as its `.glb.js`, made in `stage_hero/`, git-ignored); never `out-private`. A file whose
   extension the host does not serve (`SERVED`) fails the list. It prints each publish's files and size: the Artifact tool takes 16 MB a
   file and 64 MB / 255 files a publish, so the list comes in batches (the json's `files` maps, `{"assets/paco_hero.jpg": "<absolute
   path>"}`), each published to the same `url`.
3. The Artifact tool: `file_path` the page and `files` the first map, then each further map to the same `url`.
4. Open the published link: the 3D mascot shows, a recorded line plays, the music plays, Ask about the view sends its photo, and no
   "Open with tools/serve.py" line shows. `python tools/publish.py --stage <dir>` builds the layout in a folder; `tests/test10f.js`
   opens it as the published page.

## Voice and keys

- **The voice** (`services/voice.js`, `VOICE_MAP.md`): one service for every speaker. The author's choice is Guide › 1 · The mascot ›
  Voice (`D.guide.voice`: the set, or the phone's voice; Speeds and Speed; A line with no recording; Voice of the answers); the visitor's
  is Settings › The guide (`P.guide`: only the sets covering every line, and the phone's voice). Coverage lists every line the guide can
  say, its owner, and what a set lacks; render it with `../voicebench` (`node export_script.js`, then `render.py` for each Azure set,
  then one `pack.py azure-ryan-duarte azure-sonia-raquel`). Rendering spends provider credits: the developer's call.
- **The live voice by hand:** with the keys on this computer, open the page over `python tools/serve.py` or from its file (not
  `#probe`), and ask (Ask the mascot › Voice of the answers); it spends a few hundred characters an answer. The published Lab holds no
  key: there the phone's voice speaks, and Speaking now says "no live voice in the published Lab".
- **Keys:** the local Lab's live agent and live voice read `keys.local.js`, which `python keys_local.py` writes from the workspace's
  `.secrets/keys.env` (git ignores both; the keys only, never a voice id); `python keys_local.py --check` asks each service whether its
  key works. The headless checks (`#probe`) never load it; `#probe-live` does. See `../../__Services_And_Keys.md`.

## A change

Make it in the feature's own place (`PROTOTYPE_STRUCTURE.md`, "Where a change goes"), rebuild, look at a capture, then run the
round's tier (above). The card's merged options came from the Unity audit: `AUDIT_decisions/_index.md` and `audit/`.
