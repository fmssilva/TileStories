# TileStories Lab: sources

The Lab is one HTML page joined from its modules. Where each feature lives, the rules that keep it that way and the order of
the modules: `PROTOTYPE_STRUCTURE.md`. Below: the words, the build, the tests and the keys.

- **The code:** `src/<area>/<module>.js` with its `.css`, in the order of `build.py`'s `MODULES` and `STYLES`; the page in `src/page/`,
  the pictures in `assets/`. Each module is described in `PROTOTYPE_STRUCTURE.md`; where each piece of state lives (`D` the author's,
  `P` the visitor's, `ui` what is happening, `LAB` the Lab's) and its Unity home, in `STATE_MAP.md`.
- **The themes:** `src/core/theme.js` holds Unity's theme as data (`D.theme`: `Theme.default.asset`'s shape and its 167 `--ts-*`
  tokens, Unity's values; `THEME_MAP.md` maps every Lab colour to them). Two looks, Premium (the theme as Unity has it) and Playful
  (W's: Fredoka titles, text one step larger, an outline, hard shadows, its own colours; it picks the Cobalt accent, Round corners and
  Solid glass), and the other knobs (accent: heritage, azulejo, terracotta, garden + cobalt; roundness, density, glass, motion level) are
  ThemeKnobOptions; the wall picks one of each and its Default Mode in the Editor's **App** tab (`D.wall.theme`). New tokens, knobs and
  options are flagged PROPOSED (the additions for the ThemeAsset); a deviation the developer approved keeps Unity's name and is flagged
  with its call (merge plan §5 call 10: the dark mode is W's App dark, Premium's warm layered near-black, Playful's azulejo navy). One mode
  for the whole app: the visitor's pick (Settings, the scope bar; Phone = the phone's own) › the wall's Default Mode › the theme's.
- **The components** (`src/components/`, `COMPONENT_MAP.md`; Unity: `Runtime/UI/Components/`): the UI parts every screen, the card and
  the guide share, W's App design on the tokens: button, icon button, chip and chip row, segmented, switch, slider, list and row, tile,
  panel, sheet and grabber, top bar, dialog, toast and banner, badge and tag, progress, bubble and chat message, choice, type roles,
  loading and empty. Each one's options are rows of App › Design system › Components (one Undo step; an option that varies by theme
  takes the look's pick: Playful's Fill chips, segments and answers, Solid icon buttons, sentence-case eyebrows); a row's ▸ opens the kit
  page (Lab only), every component in its states. Playful draws them on W's 9-slice frames (`assets/playful/`). The sizes the gates
  approved (call 15 D2-D9) and four still to approve: `design_review/p32_approvals.html`.
- **The language** (`src/services/language.js`, `LANG_MOTION_MAP.md` §3.1): the visitor's pick is `P.profile.lang` (Settings ›
  Language, the scope bar's Language, Hello's chip; Forget clears it); `langNow()` resolves it: the pick the wall offers, else
  (Languages & Terms › Opens in = The phone's language) the phone's language by its locale or code, then the same language in another
  region (Same language, another region = Use it), else the fallback. The preview bar's Phone button stands in for the phone (This
  computer's, en-GB, pt-PT, pt-BR, fr-FR). Each wall language has its locale (the voices, speech recognition, the AI, numbers: 1,5× in
  Portuguese) and a Ready for visitors line (words, voice sets, grammar pack). A language with no grammar pack (French added) speaks the
  plain form, never English's rules; right-to-left languages are not in the Add list. No module compares a language to a literal: the
  structure check counts it.
- **Voice and guide, App › Settings** (`src/editor/guide-voice.js`, `src/editor/app-tab.js`, `VOICE_MAP.md` §5.3): the author's voice rows in
  Guide › 1 · The mascot › Voice and guide (the voice and the sets offered to visitors, Coverage, Speaking now, the speeds, a line with no
  recording, the answers, the music); what the visitor may change in App › Settings (the language, the guide's voice, speed, captions,
  music, the mascot); the visitor's Settings › The guide shows exactly those.
- **Profiles** (`src/core/profile.js`, `THEME_MAP.md` §3): one model for who is visiting, `P.profile` = the audience (Family 7-11,
  Explorer 12+, Expert 12+), the visit length (Quick, Classic, Deep), the style (Premium, Playful), the mode, each on its own: **the
  dimensions are independent** (call 36 c), each the visitor's pick, else its visitor default (App › 1.1: Premium, Phone, Classic); an
  audience never sets the style nor the visit length, and nothing is locked. The text size (Phone,
  S 0.9, M 1, L 1.2, XL 1.36, on **every** text: sizes on a token precomputed per step, the others `calc(Npx*var(--ts-text-step,1))`
  until P3 puts them on a token) and Reduce Motion. The author defines each audience (the named options it picks) and each time once,
  in **App › Profiles**, with Who's exploring (where it is asked). `profileResolve` resolves base -> look -> mode -> knobs -> text step,
  applied once per `profileChanged`. **Forget** (Detail Card › Saved answers) clears every `P.profile` field and nothing in `D`.
- **The motion** (`src/services/motion.js`, `LANG_MOTION_MAP.md` §3.2): the visitor's Reduce Motion (The phone's / Reduced), the phone's
  own setting and the wall's **Motion level** (App › Depth and motion: Follow the phone, **Calm**: no loop the visitor did not start,
  the transitions stay, Reduced: nothing travels) resolve once into `{reduce, calm, why}` and one class on every app root,
  `ts-motion-follow` / `-calm` / `-reduced`. Every module names its motion kind and asks `motionOf(kind)` (play, fade, cut, still, off).
  Under Reduced a transition **fades** 0.2 s by default; **Under Reduce Motion: Cuts** makes it instant, and the theme's duration tokens
  follow. The preview bar's **Phone motion** (This computer's / moving / Reduce Motion) stands in for the phone's setting.
- **The scope bar** (above the Editor's tabs; `editor/kit.js`'s `scopeBar`, merge P3.5b2a): five tabs, Style · Mode · Language ·
  Audience · Visit length, each listing only its options with the visitor's default marked (a dot; App › 1.1 › The visitor's
  defaults); apart, preview only, Text size and Reduce motion; the row "A pick in the phone's Settings" (Moves the bar / Only previews).
  It is the one profile with the phone's Settings (`P.profile`): each pick previews on the phone at once and takes no Undo step; a
  follow pick shows the option it resolves to ("Light · Phone"). **The Editor edits on any option** (merge P3.5b2b, calls 35-36): every
  edit lands in the cell of the bar's options; "Filling an empty field" (For everyone, the default / Only this option) says whether it
  also fills the other options' empty cells; a cleared field (Delete on its control) empties its own cell only. An empty cell shows
  nothing to the visitor: its row carries a passive ⚠ and the bar's "⚠ n empty" lists every one, each a link to its row on its options.
  Undo names its step ("Undo: Accent → Garden (Premium · Dark)"). The device, camera, wall and focus switches stay on the preview bar.
- **The Editor kit** (`src/editor/kit.js`, `THEME_MAP.md` §4): every Editor widget is built there (rows, segments, On / Off, selects,
  swatch rows, sliders with their number, fields, foldouts with a lazy body, badges, notes, the look-over-Premium mark: bold, a blue
  bar, ↺); no checkbox; `check_structure.js` counts a widget built anywhere else (0). **Colour is blended in sRGB by the Lab (CSS cannot do otherwise) and in linear light
  by Unity**: a see-through colour (glass, a scrim) looks lighter here than on the phone, so the contrast is measured in linear light
  (`themeContrast`, the token test), never read off a Lab capture. **The token test** `tests/test10g.js` (Node, no browser) reads the Unity
  project's `Theme.default.uss` and the asset's knobs: every non-proposed token equal to Unity's in light and dark, the four accents,
  every proposed token absent from Unity (it says when Unity adds one), the card-level metrics equal to `CardTokens.uss`, the theme gate's
  approved values (merge plan calls 15 and 17), and every text pair of both looks, both modes and every accent 7:1 (body) or 4.5:1 (other
  text) in linear light. **App › Design system › Additions for the ThemeAsset** lists every value Unity does not hold yet, with its
  state (approved, an approved value over Unity's, or awaiting the developer).
- **Words:** `src/core/realstrings.json` (the framework's real words, with their owner part; `python strings.py` re-imports them
  from Unity's `CardStrings.asset`); the Lab's own words are in `src/core/words.js`'s `LABSTR`.
- **Build:** `npm install` once here (acorn, for `check_structure.js`; playwright-core, for the tests: `tests/pw.js`, `PW=<path>` names another copy). `python build.py` writes `tilestories-lab.html` here
  (about 2.7 MB, its words and faces embedded) and copies the 3D mascot's models and thumbnails from `proj_guides/mascote/3d` to
  `assets/mascot/`, each model also as `<id>.glb.js` (a script registering its bytes: the one way the page loads a model; neither is committed; the pictures are in `assets/`), then runs the structure check (wrappers, re-assignments,
  second declarations, defaults set twice, references to the old root `S`: all 0), the effects check, the media check
  (`tools/media_check.js`: a record in a pack not approved, or a moving record without a still, warns here; `python build.py --published`,
  the app's build, fails on it), the blocks' check (`tools/block_check.js`: a block kind with no parts for the reach test in
  the block registry `src/blocks/registry.js`, or a kind whose parts are incomplete (a css pattern styling no rule, a drawing helper of
  `card/` or `media/` missing from its js, a class it draws styled there missing from its css; `incomplete` at 0), a layout nesting blocks past `BLOCK_NEST_MAX` ([nest]), a literal in a kind's own CSS rules or drawing functions, or a part App › 1.2 › Components already has drawn by hand there (its own
  button, input, icon drawing, progress; call 65 a), fails the build; `tools/block_ratchet.json` holds the
  kinds not rebuilt yet, a count that only goes down: `--lower`, `--list`), the lists' check (`tools/vocab_check.js`, call 72: a block,
  card, media, screen or world module keeping a copy of a wall list (a category's, a level's or a condition step's key, words or colour)
  fails the build, named by file and line; the lists' one home is `src/world/places.js`), the Editor's in-place check
  (`tools/inplace_check.js`, call 75 d: an Editor drawing that draws a list twice, a table's rows and its foldouts, fails, named; 0
  allowed) and the Unity lint (`tools/unity_lint.py`, a
  ratchet per CSS file in `tools/unity_lint_ratchet.json`; it skips `LAB ONLY` regions, the Lab's chrome never goes to Unity, and reads
  `DATA`; a rule that names its Unity path in a tag is not an item: `unity: sprite` on a blurred shadow, a drop-shadow filter, a dashed
  border or an outline, `unity: ramp` on a gradient, `tween:` on a `@keyframes`, `unity: inherits` on `inherit`, and `outline:none` draws
  nothing; `--write-ratchet` lowers it after a cleanup) and the theme's ratchet (`tools/theme_ratchet.py`: **a literal anywhere outside a
  region fails the build**: a colour outside the theme, a phone size under 13 px, a duration or a curve, each 0 in every file; its json
  `tools/theme_ratchet.json` holds only the marked regions per file, a new region an increase; comments and zero durations are not
  counted; a marker left open fails); any one failing fails the build (`build.py`'s `CHECKS`, `PROTOTYPE_STRUCTURE.md`, "Rules").
  **Lowering the regions:** `python tools/theme_ratchet.py --lower` (per file the smaller of now and the json; a file at 0 leaves; it never
  adds a file nor raises a count). The json is written from today's regions only when its file is missing; at `{}` every region fails
  (THEME_MAP §1.2, "The regions" and "The ratchet").
- **Serve:** `python tools/serve.py` serves the Lab's folder on this computer: open http://localhost:8642/lab_src/tilestories-lab.html
  (`LAB_PORT=8643` picks another port: one per copy of the Lab, e.g. a `git worktree` running the full tier beside the next round; the tests,
  `run_tests.js` and the .ps1 scripts read the same variable. `--ensure` accepts a server only if it serves this folder, else it says which and exits 1.)
  (Ctrl+C stops it). Over http the page loads its `assets/` (the 3D mascot) and reads a picture back from a canvas (Photo of the view, the
  mascot's measured figure); the voice sets and the music (`../voicebench/`, `../music/`) and `keys.local.js` load as from disk. Opened
  by a double-click (`file://`) the page still runs, without the 3D mascot or photos, and the Editor says so on one line. The tests,
  `run_tests.js`, `tests/runtest8.ps1` and `tests/shots8b.ps1` open the page over the server and start it themselves
  (`python tools/serve.py --ensure`) when it is not running.
- **Undo / Redo:** every Editor change is one step (the top bar's Undo / Redo, Ctrl+Z / Ctrl+Y outside a text field; at most 300);
  what the visitor does on the phone never enters the history (`PROTOTYPE_STRUCTURE.md`, "Rules").
- **The phone, its devices and its screens:** W's four devices on the preview bar (a click picks the phone or the tablet, a
  second click turns it: 390 x 844, 844 x 390, 820 x 1180, 1180 x 820; the frame is scaled to the window, never resized). Landscape
  shows the card as a full-height side sheet; the tablet's portrait is the phone's layout, wider (neither is designed yet: P3 / P4).
  Listed for that design (seen in `tools/review/state_shots.py`'s sheets, not fixed now): in landscape the peek's top band and the
  guide's dock span the whole width over the camera, Settings spans it over the side sheet, the side sheet has one stop, the wall's
  framing is the portrait one, and the green Locate pin sits over the "See it as" chips and over the "1 November 1755" fact (phone
  landscape at Half, tablet landscape); the tablet's portrait stretches the phone's card; Explore's own look and its words at the larger
  text sizes.
  Every screen change goes through the router (`PROTOTYPE_STRUCTURE.md`, "The screen router"). **Explore** (the non-AR path): the
  wall's Explore button, or the preview bar's **No camera** (a phone without the camera: Explore is home), lists the points with a
  card; a tap opens the card at Full, and its tour plays there.
- **Look** (the profile matrix, `tools/review/`, Python Playwright with the installed Edge, over the local server): rows the audience
  (Family / Explorer / Expert) x the look (Premium / Playful) x light / dark x text M / XL (the visitor's `P.profile`), columns the four
  devices.
  - `python tools/review/state_shots.py <outdir> [states|all] [devices|all] [profiles]`: the wall, Explore, the card at Peek / Half /
    Full, Settings, the dock in a tour and Who's exploring; one sheet per state (`<outdir>/sheets/<state>.png`), each cell in `<outdir>/raw/`.
  - `python tools/review/inventory.py` lists every Editor fold of every tab into `tools/review/inventory.json` (its rows, whether one has
    a demo); then `python tools/review/section_shots.py <outdir> [tab] [ids|all] [devices|all]`: one sheet per fold with a demo, its
    first demo row's demo (`showRowDemo`) in every cell.
- **Publish** (a page plus its files, to the Lab's one artifact; the Architect publishes):
  1. `python build.py`, green (the structure check 0, the lint holding); `python ../voicebench/pack.py azure-ryan-duarte` when its
     lines changed (`../voicebench/README.md`, "Publishing").
  2. `python tools/publish.py --json <file>`: first the build's four checks (`build.py`'s `CHECKS`: the JavaScript syntax (`node --check` on every file of src/ and tests/), the structure check, the Unity lint,
     the theme's ratchet); when one fails it refuses and writes nothing (the same for `--stage`). Then the publish list, at the paths the
     page asks for: `tilestories-lab.html`, `assets/...`
     (the pictures, the mascot's thumbnails and its models as `<id>.glb.js`: the host serves no `.glb`), `voicebench/out/voicesets.js`, `packs.js`, a packed set's `pack-N.js` (its
     MP3s never), a set not packed one file each, `music/tracks.js` and its tracks; never `out-private`. A file whose extension the host
     does not serve (`SERVED`: no `.glb`) fails the list. It prints each publish's files
     and size: the Artifact tool takes 16 MB a file and 64 MB / 255 files a publish, so the list comes in batches (about 155 files,
     71 MB: two publishes to the same `url`). The json holds each publish's `files` map (`{"assets/paco_hero.jpg": "<absolute path>"}`).
  3. The Artifact tool: the first publish `file_path` the page and `files` the first map, then each further map to the same `url`.
  4. Open the published link: the 3D mascot shows, a recorded line plays, the music plays, Ask about the view sends its photo, and no
     "Open with tools/serve.py" line shows. `python tools/publish.py --stage <dir>` builds the layout in a folder; `tests/test10f.js`
     opens it as the published page.
  The old record copy (`../Block Components Lab.html`) stays as it is, a frozen reference.
- **Prove it:** (`LAB_PORT` as under Serve: a second copy uses its own port.) `powershell -ExecutionPolicy Bypass -File tests/runtest8.ps1` opens the page headless over the local server with `#selftest`: every option,
  text and demo field must change the phone or be classed behaviour, and every row of every tab has its demo but the named
  exemptions (`ROW_DEMO_EXEMPT`, each with its reason; guidance round 10) (it prints `bad=0` when all is well). It walks the eight tabs of the Editor's tree (`ED_TABS`, `editor/tree.js`) as four walks one after another (card / guide / places, global, app, library, exp / words, whose walk also works every tab's texts) and sums them; each walk prints a TAB line per tab (its controls, the Editor's elements, seconds, heap) and the words walk a TEXTS line per tab and language; the texts' walk goes in slices of 20 fields, each its own task, and draws the signature before a field once per tab and language (round 21: it had passed 40 min; `-tabs words` now about 4 min), its JSON pending (INCOMPLETE) until done;
  `-tabs guide` walks one tab (`#selftest=guide`; add `words` for the texts); `-single` is the old one walk, many times slower.
  `tests/shots8b.ps1` captures the demo card at each kind (`#dcshot=<kind>`); `#pshot=<stop>|<scroll>` opens the card at a
  stop and a scroll. `node run_tests.js` runs every test in `tests/` (not the `*_live` ones) and lists the failed checks:
  `--only=test8i,test9b` runs some, `--core` the core set and `--changed` lists a round's files (below, "Levels"); one file at a time (two at once slow each other past
  their timings), and a file that crashed at its start runs once more. Each test drives the page over the local server (`tests/pw.js`'s
  `labUrl`; its `chromium` gives every page and context one navigation limit, `NAV_TIMEOUT_MS` 120 s, set there only: the page
  reaches "load" in about 5 s: its late arrivals, the voice sets' and music's scripts among them, fold into one Editor redraw after it, `editor/shell.js`'s renderEditorLater) with real taps, drags and keys (Playwright with the installed Edge; a check that measures a place waits for its owner's landing, polled every frame, never for things to look still between two time samples: `tests/pw.js`'s `tourLanded` (the tour's `tourScroll.landed`) and `tipPlaced` (a tip's `gdTip.placed`); `#probe` opens a handle on the page's state:
  `window.LAB`, the Lab's root, whose `run` runs code in the page's scope, where `D`, `P`, `ui` and `LAB` are) and prints PASS / FAIL per check. Never run the self-test and `run_tests.js`
  together: each slows the other past its limits.
- **The self-test's runner is memory-safe** (`tests/runtest8.ps1`, its header): one walk at a time; the walk runs in slices
  (`editor/selftest.js`, ten controls a task; a full collection between slices, the runner exposing gc()) and a control that throws is
  one ERROR result (the walk goes on, never left pending until its TIMEOUT); `tests/selftest_walk.js` drives the page until its JSON is
  written; Edge's JavaScript heap is capped (2 GB); every 10 s the runner samples the walk's own Edge processes and the PC's free memory and stops the
  walk at 3 GB in one process or under 2 GB free ("MEMORY: <tabs> stopped at N MB after M min", exit 1); `-minutes` (20 by default)
  stops a longer walk ("TIMEOUT"); each walk prints "PEAK: <tabs> N MB" and fails over its 1.5 GB budget ("OVER BUDGET", exit 2).
- **Levels: what a round runs** (the developer, 2026-11-12: "Feature tests per round, each 4 rounds core tests, each 12 rounds full
  tests", widened on 2026-11-16 to core every 4-5 rounds and full every 12-15; it replaces the levels 1 to 3 of 2026-11-06 to 11-09).
  The rule's home is `../../skills/Feature_Prototyping.md` step 3, items 5-6 (each feature's checks in two tiers, "all" and a tagged "core" subset
  the prototype's core run collects: P1a's job here; until then the core set is the list of files below). A prototype's tests never cost more than building it. A round is one
  change the developer can look at (a feature, a fix, a family of rows).
  - **While building, look first** (`../../skills/Feature_Prototyping.md` step 3.3): after each change only `python build.py`
    (the check 0/0/0/0), then run it and capture the phone at 390 px, light and dark, and the Editor tab, open each capture
    and fix until the app and the Editor look premium and clean. No test file runs in this loop.
  - **Feature tests, every round (about 5-15 min):** the round's own test file(s) and their mutation (`MUTATE=1`), the self-test
    of the tab it touched (`tests/runtest8.ps1 -tabs <tab>`, from PowerShell), and at most 1-2 more files the brief names:
    `node run_tests.js --only=<the round's files>,<the named ones>`. Never "the files of every module you change", never
    `--changed`'s pull (`--changed` only lists the files a round touches; they wait for the core tests).
    - A walk holds one big tab alone: a walk's cost grows faster than its controls (the Guide tab alone is about 1300
      controls, 61 s, but `-tabs guide,words` took 65 min). Run `-tabs guide`, `-tabs words` and `-tabs card` as separate calls.
    - The pure logic checks run in Node, with no browser, where that is simple.
  - **Core tests, every 4-5 rounds (about 30 min):** `tests/runtest8.ps1` with no `-tabs` (its four walks one after another, never
    side by side: three headless Edges at once swapped a 16 GB laptop until it froze; bad=0), then `node run_tests.js --core`: the core set, the files that test the shared modules (`core/`, the phone and
    the card's chrome, the Editor's shell, the guide's engine: the tour, the dock, the person, the tour from the card, the saved
    place), about 18 min at round 17b's timings (25 min at the baseline's). `run_tests.js --core` reads this list (one list, in one place):
    <!-- core set -->
    - `test8f` (81 s): the phone's sheet, the grabber and the card's chrome (`phone/sheet`, `phone/grabber`, `card/chrome`):
      every screen sits in them; a change must move no frame.
    - `test8i` (36 s): the tour's read-along (`guide/tour`, `guide/readalong`, `guide/voice`): every step's words lit as said.
    - `test8n` (55 s): the guide as a person (`guide/person`): the introduction, pause and resume, the step placed above the panel.
    - `test8o` (37 s): the Guide Dock (`guide/dock`): its heights, the bubble, the talk button, the words' contrast.
    - `test9da` (194 s): the tour's controls (`guide/controls`, `world/guide-button`): Stop, its toast and the one offer back into
      a stopped tour, Previous, the ✦ and its menu on the card and the wall.
    - `test9n` (87 s): the Editor's shell (`editor/shell`, `editor/demo`, `editor/card-tab`): every row of every tab has its demo
      (NO DEMO), a sample of each kind of row by real clicks.
    - `test9r` (71 s): the Guide tab (`editor/guide-tab`): its six sections (an accordion since round 20), every row key and foldout kept (but the ones a later round took out, each named with its round: Water break after, the audiences' columns P3.5b7 made tags and words, the presets and old limits P3.5b7c made Talkativeness), the levels, the draw time.
    - `test9se` (201 s): the shared words (`core/words`' `nameIn`: a name's article mid-sentence) and Mascot Off's ✦ alone.
    - `test9t` (271 s): the tour from each card (`guide/autotour`, `core/content`'s `KWORDS` and `POINTS`, `card/blocks`'
      `blockSays`): the four points' tours, EN and PT, no fact twice, the links, the intro lines, the teaser, the play by real taps.
    - `test9u` (229 s) and `test9ub` (240 s): the saved place and Tell me more (`guide/saved-place`, `guide/tell-more`): the one
      offer in each place, Continue within a visit and on the next, the deep parts, the pace, expiry, a changed tour, blocked storage.
    - `test10b` (20 s) and `test10c` (14 s): the state's roots and Undo / Redo (`core/state`, `core/undo`, `editor/shell`'s one write
      point), the local server and the assets beside the page (`tools/serve.py`, `build.py`): every module reads the roots and loads its files.
    - `test10d`, `test10e` and `test10f`: the screen router and the non-AR path (`screen/router`, `screen/explore`), the four devices
      with the card's stops and the guide (`screen/device`), the publish layout (`tools/publish.py`): every screen and frame sits in them.
    - `test10g` (1 s, Node) and `test10h`: the theme (`core/theme`, `editor/app-tab`): every token Unity's (or an approved value, calls 10
      and 15), the card-level metrics CardTokens.uss's, the theme gate's items, the contrast in linear light, the one mode and the wall's
      picks by real clicks, with Undo: every screen draws with them.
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
  - **Full tests, every 12-15 rounds and before a hand-off to Unity:** `tests/runtest8.ps1`, then `node run_tests.js` (every file,
    about 2 h at round 17's timings), then every mutation the tests name (`MUTATE=1`); the results replace `tests_baseline.json`
    (a new baseline).
  - **Every file stays under 300 s**, so a full run stays bounded: a file over it is split by its own sections, the same checks and
    mutations moved, never dropped (round 10: test9d into test9da and test9db; round 16: test9se's [azu] into test9sf; round 17b:
    test9db into test9db and test9dc, test9e into test9e and test9ea, test9sf into test9sf and test9sg).
  - A wider tier confirms, never discovers: green on the feature tests before the core tests, on the core before the full. A
    round's report names the tier it closed on and the rounds since the last core and full tests.
  - **Counted by rounds, never by date** (the developer, 2026-11-13): every brief is one round (17b and 17c count). The full
    tests, tracked once by their date, were missed for 14 rounds (11 to 20).
  - **Core and full run alongside the next round** (the developer, 2026-11-13): a round green on its feature tests is merged;
    the core or full run starts on a `git worktree` of `master` outside this folder, while the next round is built here. A red
    it finds becomes an item of the round then running, never a reason to hold it. Both check the CPU before each file.
    **The copy's local files:** a worktree holds only what git tracks, so before its build the copy takes each path of
    `tests/local_paths.txt` (the keys, the private voice sets, the packed sets; one path a line from the repository's root, a folder
    ending in `/`, `*` a glob) from this tree to the same place in the copy, copied, never committed, never printed. From the
    repository's root, with `WT` the copy: `grep -v '^#' proj_guides/_4.2_TileStories_Lab/lab_src/tests/local_paths.txt | while read -r l; do for f in $l; do [ -e "$f" ] && mkdir -p "$WT/$(dirname "$f")" && cp -r "$f" "$WT/$(dirname "$f")/"; done; done`.
    The rest it needs its own `python build.py` makes (the page, `assets/mascot/`, `assets/media/`).
  - **A round that changes shared code still closes on its feature tests** (the developer, 2026-11-20, after P3.4b3, P3.5b1 and
    P3.5b2a closed on CORE and ran about 3-4 h each): its own files and their mutation, plus at most 1-2 named files that test
    the shared function it changed. "It touches `core/`, so it closes on CORE" is not a rule. The core run is pulled forward
    instead, on the worktree alongside the next round. Test files a rename breaks wait for that run, never "every edited test
    file rerun alone". The Architect reruns the round's own file once and does not repeat the builder's runs.
- **The tests, by feature:**
  - *The sheet and the card's chrome* (`phone/sheet`, `phone/grabber`, `phone/redraw`, `card/chrome-pinned`, `card/locate`):
    `tests/test8f.js` checks the sheet's gestures, the pinned close and settings, the demo card's X, and that a change moves no
    frame.
  - *The demo card and the hints* (`card/demo-card`, `card/hints`): `tests/test8g.js` checks the demo's flow, each hint (its
    moment, Off, Reduce Motion, one at a time: through Guidance's scheduler since round 4), Card Controls > Hints as a view, and How to use the card.
  - *Loading & states* (`card/states`): `tests/test8h.js` shows every state in every look, light and dark, and measures its
    words' contrast.
  - *Audiences* (`audiences/audiences`): `tests/test8l.js` checks the overrides and their fallback, the review rule, the looks,
    the guide's length, Settings, the first card and the coverage. *Lenses* (`audiences/lenses`): `tests/test8m.js` checks the
    chips, what steps aside, the heading rule, the scroll that stays, the guide by lens and 3.3.10's links to each tagged thing's Topics row (a real click on the quiz's).
  - *The guide:* the read-along (`guide/readalong`, `guide/voice`): `tests/test8i.js` checks the voice that loads late, each
    light style, the glide, Reduce Motion and the words' contrast. Focus (`guide/focus`): `tests/test8j.js` checks the
    spotlight, the zoom to each spot, Azu's arm, a scroll, Reduce Motion and drawing a spot. The guide as a person
    (`guide/person`): `tests/test8n.js` checks the page, the introduction, pause and resume of the voice, a failing voice, the
    gesture mid-sentence, the asks, a scroll and the placing. The Guide Dock (`guide/dock`): `tests/test8o.js` checks the
    dock's heights, the bubble and the block's words, the talk button (a stand-in recogniser), the conversation, Classic and
    the words' contrast. The recorded voices and the Voice test (`guide/voice`, `guide/voice-test`): `tests/test8r.js` (needs
    two voice sets rendered by voicebench) checks the recorded playback, its word times, pause, mute, an unrendered line and
    the Voice test.
  - *The mascot:* Azu in 2D (`mascot/azu2d`): `tests/test8k.js` checks each gesture on Azu, the moods, the mouth, the moments
    and their limits, Calm and Solemn. The tile of light (`mascot/azu-gl`): `tests/test8q.js` (WebGL by SwiftShader) checks
    the shader drawing, its forms by state, the mouth, the peek, the walk and its arrival, Tile, Reduce Motion. Its styles
    (`mascot/tile-styles`): `tests/test8y.js` (the same) presses each style of the tile of light and counts the colours in the
    preview and in the guide's own Azu: each glaze's ink, the four patterns, the lights' warmth, the corners, Reduce Motion
    (with a mutation: a renderer that ignores the style turns seven checks red). The 3D Azu (`mascot/azu3d`):
    `tests/test8w.js` (WebGL by SwiftShader, needs the network for three.js) checks the source, the model's clips and morphs,
    its frame, each state's clip, the mouth, the blink, the peek, Reduce Motion, Import (the real GLB and a bare one) and the
    fallback with no network. The models (`mascot/models`): `tests/test8x.js` (the same) presses each card of Model: the model
    swaps in with its seven clips, four morphs and front arm, is drawn and fits its frame, waves on Play a clip, opens its
    mouth on A; a model seen before comes from the cache; Import still replaces the chosen one (with a mutation: a swap that
    does nothing turns eight checks red; `CAP=<dir>` keeps a capture of each model in the guide). Size and character
    (`mascot/size`): `tests/test8z.js` presses Size and a Character per audience (a mutation: a character never applied). The
    real mouth (`mascot/mouth`): `tests/test9b.js` checks that a recorded Azure line follows its curves on the audio's clock
    (tile of light and 2D tile), a live ElevenLabs answer opens by its loudness, a recorded set without curves from a file
    falls back to the letters (a mutation: a player that ignores the curves turns three checks red).
  - *The world:* Ask about the view (`world/camera-ask`): `tests/test8p.js` checks the pill, the pins, the context, each
    suggestion, the hunt, moving the phone, the model's tools and a card opened from a pin. The test wall and the guide's
    button (`world/wall`, `world/guide-button`): `tests/test8s.js` checks the test wall, the pan and zoom, Azu's remarks and
    their taps, the button's rules and the rise to Full. The markers on the picture (`world/markers`): `tests/test8v.js`
    checks the markers at rest, after a real drag and a zoom, the Ribeira wall's points, the Wall button and the markers'
    scene in the console (with a mutation: markers left where they were turn it red).
  - *Ask Azu, the live agent* (`agent/agent`, `agent/tools`, `agent/console`): `tests/test8t.js` checks the agent with a test
    double and with fetch faked for Gemini and the Claude API (no network): each policy, wrong ids, citations, the fallbacks,
    the wall, the Editor and the console; `tests/test8t_live.js [dir]` asks the real model with this computer's key (by hand
    only: it spends the quota). Its test scenes (`agent/scenes`): `tests/test8u.js` checks the trace, the names on the points,
    the remark that follows the camera and the test scenes with their checks; `tests/test8u_live.js [dir]` presses Run all
    scenes with the real model, then drags the wall and types a question, as the developer does by hand. The live answers'
    voice (`services/voice-live`): `tests/test9a.js` checks it with ElevenLabs faked (a real MP3, even letter times) and the Azure
    Speech SDK faked: the request, the audio as a live line, the words, the mouth on the voice's shapes, the tour's lines
    untouched, a refused key handing the answer on (a mutation: a mouth that ignores the voice turns two checks
    red). The order of sources (`services/voice`, `services/voice-live`): `tests/test9c.js` (ElevenLabs and Azure
    faked, no network) checks the default (recorded, then live, then the phone's voice), a recorded line from its file, a line the set
    lacks by the live voice with a key and by the phone's voice without, a refused key, the phone's voice chosen, Speaking now's words
    for each, pause / resume / mute / stop on a recorded, a live (also while it is being made) and a device line, the
    scroll-follow pause, and each answer once in the conversation (`MUTATE=1 node tests/test9c.js` breaks the order: 17 checks
    turn red). The guide's controls (`guide/dock`, `guide/controls`, `world/guide-button`, `editor/demo`, `guide/guide-scenes`):
    round 9's test9d, split in guidance round 10 by its own sections (it took 570 s of its 600 s), every check kept; test9db split again in
    round 17b (530 s): `tests/test9dc.js` presses the second half of the rows' labels (the same code, `HALF=2`).
    `tests/test9da.js` presses the controls as a finger does: Pause and Stop at Mini, Compact by a swipe and back by the ✦, the hide
    chevron, Stop's toast and its Continue the tour (step N of M) (round 17b: the one offer; the step and the sentence), Ask first, Previous replaying the sentence; the ✦ and every item of
    its menu (on the card and on the wall), a tap on Azu (it plays; the menu or the hint only when asked), the hint at most once a visit,
    the label folding after 4 s; the contrast, light and dark; the seven scenes in Ask Azu's console; and the fixes (Azu 0 px over words,
    the mouth of a paused recorded line, the wall's answers in the one order). `MUTATE=1 node tests/test9da.js` makes the toast's Resume
    start the tour again from the start: the named checks turn red. `tests/test9db.js`: each new Editor row's values on the phone; every
    row of the Guide tab and 6 · Audiences showing its demo (a press on each label, a change), and the self-test failing a row without one.
  - *The Guide tab and the guidance, round 1* (`editor/guide-tab`, `guidance/catalog`, `guidance/scheduler`, `guidance/service`,
    `guidance/present`, `guidance/editor`, `guidance/scenes`): `tests/test9e.js` checks the scheduler's `gdPick` alone on a fake clock (each
    gate and rule by itself, deterministic), then on the page with the visit's clock moved by hand: the opening once a visit (its look: 2
    lines, 7:1, 0 px over words, not under the ✦, light, dark and in Portuguese); Tap a marker 20 s after the opening and only once the
    phone has been still 1.2 s, never during a real drag on the wall, beside the nearest marker (Azu pointing, the ring 3:1 on the wall's
    picture), again after 25 s, at most 3 a visit, never after a card opens (this visit and the next, until Reset the visitor), never at
    the same time as Azu's remark; Mascot Off's plain bubble; Reduce Motion; the wall's pill gone and Marker Config's link; the Guide tab's
    sections and every former 6 · Guide row (the same 90 rows and 15 foldouts); each Guidance row's demo (the ×10 chip); Show next now and
    the visitor; the five scenes in Ask Azu's console. `MUTATE=1 node tests/test9e.js` makes the scheduler ignore Done when: the checks
    named [Done when] turn red. Split in round 17b (415 s): `tests/test9ea.js` runs its sections 10 and 11 (the Guide tab, 4 · Guidance's rows,
    defaults and demos; the same code, `PART=2`).
  - *Guidance, round 2* (the same modules, `guide/tour`'s `tourStep.ended`, the `view.opened` of `world/guide-button` and `world/camera-ask`): `tests/test9f.js` checks each new gate, limit and learning rule alone on `gdPick` with a fake clock (a touch in the last 0.8 s, the card's first 1.5 s, the dock at Full, a system state, quiet in a tour but Between steps, never over its own target; the pace, a tip at most every N s from the last one's start; no cap or gap of a kind; three ignored ×2, a dismissed App tip ×3, a dismissed Content item's group resting, Fewer like this); the stage and the score (the kinds' weights: the ratio of Expert · Classic, a straight line from the start to the end; Along the visit, freshness, fit, ties, deterministic); the learning and the memory on the page (Remember across visits Off, Leave for 31 min, Reset the visitor, each item's memory, the features used); the two new items (Ask about the view beside the ✦ and A tour of {point}: 2 lines, 7:1, 0 px over words, light, dark, Portuguese; spoken once the guide has been heard, its word lit; their taps); the bubble's tap, swipe and long press by the mouse; the 15-minute script (App first, then Content; at most 2 a minute at a pace of 30 s; none over a sentence); Why not now? word for word the scheduler's; every new Editor row's demo with its ×10 chip, the read-backs and the Log; the five new scenes in Ask Azu's console. `MUTATE=1 node tests/test9f.js` makes the score ignore the stage of the visit (the kinds' weights and Along the visit at ×1): the checks named [the stage] turn red.
  - *Guidance, round 3* (the same modules, `world/guide-button`'s `menu.opened`, `mascot/azu2d`'s `mascot.poked`, `world/wall`'s link row): Azu's remarks and the ✦ hint become items, their timers gone. `tests/test9g.js` checks each rule of the two items alone on `gdPick` with a fake clock (Content › What's in view, one item a point of the wall: settled in the middle 1.2 s, never while panning, once a visit for each point, only its own point and only in the middle, the group's gap 7 s standing in for Content's, at most 12 a visit, the group's On, the 3 lines in turn and a point with a card's own, spoken as the kind; App › The wall › The ✦: after 4 pokes or 25 s idle, Lively only, never Solemn, once a visit, done when the ✦ menu opens, wherever the ✦ is, never both it and Ask about the view in the visit's first minute, the Editor's order); a remark keeps the pace after a tip, either way (from one start to the next), and the yield (pure and on the page); the remark's look (2 lines, 7:1, 0 px over words, light, dark, Portuguese), spoken with its word lit, its taps (a point with a card: its tour; any other: Ask about the view about it); The ✦ after 4 real clicks on Azu (not after 3, once a visit), after 25 s idle (a touch or the phone moving starts it again); Tap on Azu = Points to the ✦ at once (a pull, the tip showing gives way); the ✦ menu ending it for good, and a tap on its bubble opening the menu; the old timers gone; Ask › Ask about the view › Azu comments as a link row (its On / Off the group's, its button to What's in view); every new row's demo with its ×10 chip, the read-backs; Why not now? and the Log naming each point's remark; the words and their owners; the two new scenes in Ask Azu's console. `MUTATE=1 node tests/test9g.js` makes the scheduler ignore the pace for the remarks: the checks named [pace] turn red.
  - *Guidance, round 4* (the same modules, `card/hints`, `card/locate`, `phone/grabber`, `world/guide-button`'s How does this work?): the card's Hints become App › The card (cues) and How to use the card becomes App › How to use the card (a walkthrough, pulled only). `tests/test9h.js` checks each cue's rules alone on `gdPick` with a fake clock (the Grabber nudge at the card's opening at Half, past the touch and the card's first 1.5 s, and only then; the Locate label once a visit or every card; the Navigation Bar, Before / After, Swipe strips and Underlined words at a pause with their element in view; a touch, a scroll, the card's first 1.5 s, a panel, a tour; Reduce Motion skipping the moving ones; never on the wall; the group's On; Done when a step of How to use the card is seen; a cue is not a tip for the tips' limits; the walkthrough's steps never the scheduler's); a cue and a tip never at once and the cue room (5 s) between them, either way, none between two cues (pure, and on the page: The ✦ on the card while a Before / After comes into view); How to use the card from Settings and from the ✦ (real clicks, Guidance Off: no gate stops a pull), a step seen retiring its cue; How does this work? on the card (the walkthrough) and on the wall (one bubble beside the nearest marker, 2 lines, 7:1, 0 px over words or the ✦, its chip Open a card 44 px, light, dark, Portuguese; the chip opens the card); its entries following the group; Card Controls > Hints as a view (Edited in Guidance, its links opening the group and a cue, no control of its own, reading Guidance's values) and the old names (`D.card.hints.on`, `D.card.ctl.locate.label`) as Guidance's values; every new row's demo (the cue on the card, the walkthrough from a step, the Cue room's ×10 chip), the read-backs, the words and their owners, the old Hints code gone; the two new scenes in Ask Azu's console. `MUTATE=1 node tests/test9h.js` lets the cues past the one-at-a-time gate: the scheduler's [at once] check turns red (the page's stay green: the service never asks the scheduler while a tip or a cue shows, a second lock).
  - *Guidance, round 5, on merge P3.5b7c's model* (the same modules, `audiences/audiences`'s `audience.set`): the simulator, Talkativeness (the pace and the ratio, cells by Audience × Visit length) and the ×10 demos. `tests/test9i.js` checks [ratio] the ratio as data (Expert · Classic App 55 → 10, Content 40 → 80, Fun 5 → 10; a change moves `gdScore`, pure; no Mix left), its 3 × 2 table typed by real keys writes the bar's cell only, the kind's read-back and its line follow; [pace] the pace on `gdPick` (from one tip's start; ×2 after three ignored), the context reads the visitor's cell, a real key on its slider writes the bar's cell only, the group and its "varies" marks, Overall's order; App › Profiles with no Guidance level; [aud] Fun tapped in Who's exploring and Expert in Settings put their own cells in force; each scripted visitor's timeline on Expert · Classic against its expected counts and order (Instant, in the page: First visit 14 tips in 15 min, App 5, Content 6, Fun 3, no two tips closer than 50 s; Fast learner 11; Idle 9 with the pace ×2 and ×4; Tour lover 9 and four tours; Expert 8, Content after Welcome back), deterministic, through the real `gdPick`; a slower pace (90 s) quieter, a faster one (20 s) 3 a minute; the timeline (lanes, dots apart or merged, it fits); a dot tapped by the mouse showing its item on the phone, a merged count's list, a drag scrubbing to the scheduler's own words, Play ×30; a change to the pace re-running the simulator and naming what moved, the pace's countdown demo, every Talkativeness row's demo, a ratio cell's demo playing what moved; the three scenes in Ask Azu's console. `MUTATE=1 node tests/test9i.js` ignores the ratio and the pace (every weight 100, no pace): the checks named [ratio] and [pace] turn red.
  - *Guidance, round 6* (the same modules, `guide/focus`'s shared cut-out, `guide/dock`'s `dockThread.html`): the look and the full item form. `tests/test9ja.js` and `tests/test9jb.js` (the item form's buttons; split on 2026-11-09) check the scheduler's new rules alone on `gdPick` (the visitor's Tips: All / Essentials only / Off; Only if: the audience, a returning visit, has / has not used, the latest second; When on an event; After a dismissal; Must be on screen No); Says (variants in turn, never the same twice in a row; an audience's line; the returning visitor's; `{point}` `{year}`); each Focus (None, Glint, Ring, Spotlight at the item's Dim, the marker and its name in the cut-out) and the Spotlight offered only for Essentials and walkthrough steps (disabled with its reason, a Ring when not allowed, said in the read-back); the hop (a 0.45 s arc) and Walks to it (their end beside the marker, 0 px over it or its words); the ghost finger (a tap, 0 px over words, the marker or the bubble; Off; a drag across a Before / After; a swipe on a strip); each Button chip's action by a real click (Show me, Start the tour, Open the card, Ask about the view; 44 px); Reduce Motion's still versions; Tips stay until tapped (30 s later still there, its 44 px close button); the screen-reader stand-in (announced, never spoken); the dock's Tips (✦ › Ask, real clicks); Settings › The guide › Tips and Show the tips again with its Undo toast (no popup); every button, select and number of the item form pressed once by a real click, and its own buttons (a variant, an audience's line, a returning line, a chip's ×, ▸); each named warning made to appear, then fixed (kind Off, Only if contradicting itself, Done when already true, a line too long in Portuguese, a line said twice, no words), with its badge; each template; Duplicate, Delete and Undo; the drag reorder (a real drag) changing the tie-break and an In order group's sequence; every new row's demo; the four scenes in Ask Azu's console. `MUTATE=1 node tests/test9j.js` offers the Spotlight on any item and makes Delete's Undo do nothing: the checks named [spot] and [undo] turn red.
  - *Guidance, round 7* (the same modules, `mascot/azu2d`'s Moments and jokes, `world/camera-ask`'s hunt, `world/guide-button`'s band, Specific Marker › Guide script › Jokes): Fun. `tests/test9k.js` checks the Moments through the scheduler (between steps only, Lively only, never on a Solemn point, once a card, 5 min apart; the old timers gone: no Moment without the scheduler); a joke after pokes (real clicks on Azu), its variants rotating (the least seen); a point's joke when it settles, none for a point without one; the treasure hunt invitation (Family only, after a card, once a visit; its chip starts the real hunt; done when found); each seasonal window with Today is, and the 1st of November never a joke; the Solemn gate for every Fun item with Why not now?'s words; Calm and Lively only; the Fun lane and the sixth visitor's timeline (Instant, in the page); Guide › Mascot's link rows; the ✦ fix (0 px over words on the card past the hero); every new row's demo; the five scenes in Ask Azu's console. `MUTATE=1 node tests/test9k.js` removes the Fun kind's Solemn gate: the checks named [solemn] turn red. `test8k` follows the Moments and the joke into the guidance (its timers became items).
  - *Guidance, round 8* (the same modules, `audiences/audiences`'s Where to ask and `audience.asked`): the first pages (the Page form), Start the app, Who's exploring's Where to ask. `tests/test9l.js` checks the scheduler's gate and the pages' data alone (the order's ends, a first run's pages for each Where to ask and the camera's permission, the Opening message's short line, the run under 30 s); the run in order by real taps (Start the app on the preview bar, Hello, the language chip switching the app's language, Let's go, Who's exploring with Family setting the Family preset, the camera and the phone's request, the wall with the short line, then Tap a marker as round 1; the scheduler quiet meanwhile); each Skip and skipping all; Show me how it works (How to use the card's bubble says the visit's first words); the camera allowed, refused (never the wall, 30 s later), Try again, Open Settings; 44 px, 4.5:1 and 0 px over the words, light and dark; Where to ask's three values by real clicks (the first card asking or not); a later launch (no pages, Welcome back) and Remember across visits Off (the pages again); Reduce Motion and Mascot Off; Preview & Test's Start the app and the visitor's line; + Add guidance's Page template and the drag within the rules (real drags); every new row's demo; the four scenes in Ask Azu's console. `MUTATE=1 node tests/test9l.js` lets a refused camera go on to the wall: the checks named [camera] turn red.
  - *Guidance, round 9* (the same modules, `world/guide-button.js`'s Things to try, `agent/agent.js` and `agent/tools.js`'s show_how, `guide/guide-scenes.js`'s menu scene): the visitor's pull. `tests/test9m.js` checks Things to try's rows from the App items that teach (one a feature, in the Editor's order, In Things to try Yes where an item Teaches), the count and the ticks from the same memory as Done when or the feature used ([Done when]), the "how do I…" match in English and Portuguese (a history question matches none); the ✦ menu's Things to try by real clicks on the card and on the wall (44 px), Hidden (Settings › The guide's link still opens it); the sheet (the count, the rows and their words, a panel; Show me and ✕ 44 px, 4.5:1, nothing over its words, light, dark, Portuguese; the ticks following the memory; the all-done line, the rows staying ticked, the menu still opening it); each Show me from the sheet (Before / After by a real click: the card at it, a drag; strips: a swipe; the Navigation Bar and the Locate Button: a tap; Open a card from the card: the wall's marker; Ask about the view and the ✦ menu: the ✦; Pause the guide: a tour at Mini and ⏸), the scheduler quiet while it plays, no memory written, 0 px over the wall's words; Tips Off and Essentials only ([tips off]: no pushed tip, Things to try still there, its Show me playing); In Things to try per item (the Editor's button) and one row a feature; Ask Azu's "how do I…" offline (typed in the dock by real keys: the feature's words, a Show me card 44 px that plays, the item seen and not done; Portuguese; a history question with no card; on the wall); show_how in the page with no network (its schema, result, the card, the item seen, a wrong feature refused; a test double as the live agent calling it; policy Off: no tool, no rule); Settings › The guide's link; Fewer like this's toast line on an App group and not on a Content group, the rest as before; the visitor's line and Overall's row; every new row's demo (and by real clicks); the words and their owners; the four scenes in Ask Azu's console. `MUTATE=1 node tests/test9m.js` makes Tips Off hide Things to try too: the checks named [tips off] turn red.
  - *The guide panel's Looks, guidance round 11* (`guide/dock`, `guide/controls`, `guide/voice`, `guide/tour`'s music, `world/guide-button`,
    `mascot/azu2d`'s prop, `guidance/scheduler`'s Fun hold, `editor/demo.css`'s ▸): `tests/test9o.js` checks each Look (Paper glass, Ink
    glass, Player sheet, Teleprompter) at Mini and Open, light and dark (its parts, inside the phone, 0 px over the words told and over
    its own words, 44 px, 4.5:1); the speed chip's seven steps by real taps (the voice's rate follows); Previous / Next part, Pause /
    Play, Stop and its Undo; a real drag on the progress bar (the knob and the time follow the finger; the stop and the sentence on
    release); the bars moving while the voice speaks and still when paused; the teleprompter's lines moving up, Aa, Read all, Words Off;
    a typed question (real keys), a suggestion, the keyboard; the ✦ growing into the panel and back by real taps (hidden while it shows),
    Reduce Motion's crossfade; Fun held during a tour (pure and on the page) and a Moment's prop beside Azu, 0 px over any words, waiting
    with no room; the music (the volume and the ducking from the gain, the manifest's tracks looping, the visitor's choice, the credit for
    a credited track only, Music credits); the green ▸ (22 px, 3:1) and every new row's demo by a real click on it. `MUTATE=1 node
    tests/test9o.js` lets Fun through during a tour: the checks named [fun hold] turn red. The tracks: `../music/tracks.js` (the
    Architect's approved ones, with their licences; a credited one carries its credit line).
  - *Fun › On the tour, guidance round 12* (`guidance/catalog`, `guidance/scheduler`, `guidance/service`, `guidance/present`, `guidance/editor`,
    `guidance/scenes`, `mascot/azu2d`'s props, `guide/dock`'s star, `world/guide-button`'s Your N questions): `tests/test9p.js` checks the tour's
    plan alone on `gdTourPlan` (deterministic; its rhythm and caps by length; never two seams in a row nor in the first 20 s; pairs whole; its
    words) and its gates (Solemn, Calm, a screen reader, Games on the tour, two Not nows, never over a sentence, Fun's hold never holding a
    beat); the quiz's question picking (steps heard, one a third), the speech match, the guess's bands, the prop by date; on the page the
    promise and its star in every Look at Mini and Open, Deal / waiting / No quiz by real taps, the quiz (a right and a wrong answer by tap, one
    by the recogniser's text, Not sure, Show me, the score lines, the best kept, Skip, too few saved), a skipped step dropping its beat, the
    breather (the glass beside Azu 0 px over words, 8 s Go on, A question first and Back to our story), Guess the year (a real drag, Tell me,
    the two pins), the two-Not-now rule, Settings' Games on the tour, the Editor's rows and the plan line, every new row's demo (a real click on
    a sample), Draft with AI with `sampleFn` stubbed and Reviewed, and the eight scenes. `MUTATE=1 node tests/test9p.js` lets the plan ignore
    the tour's cap and rhythm: the checks named [cap] turn red.
  - *Fun › On the tour's second half, guidance round 13* (the same modules, `mascot/azu2d`'s `azu.tap` / `azu.tickled`, `world/wall`'s drag): `tests/test9q.js` checks the plan alone on `gdTourPlan` (the card's own quiz step skipped while the quiz is promised and kept when it is not, the pair as one beat, Don't say it! In a step with its two seams and nothing inside them, Find it on the wall at the seam after its step and on the wall only; the gates: a screen reader, Calm, Expert, a word said once, not reviewed, no word, a span not in the tour, a language without its word), the word suggestions with their counts and spans in EN and PT and the rules they bend, the slips' matcher, the Editor's warnings; on the page 13.0 (the step skipped, the promise's chips up while step 1 is told at Mini, Compact and Open, 0 px over its words, No quiz bringing the step back), Don't say it! by real clicks on Azu (the announce, the word card and its chips, a false alarm with no poke, the window from the word time, a catch and its pip, a second tap ignored, Previous never counting twice, a tap after the window's end, the result and the slip played back, the result lines, the quiz's callback), Pause freezing a window, Heard it! at Compact and with Mascot Off, the screen reader, a language change, Portuguese with its own word; Find it on the wall (a real drag to the point and the 1.2 s settle, the hint's direction, I give up at 20 s with Azu at the edge, the wall lost, the wall only); every new row's demo by a real click on a sample, the Guide script's word with its suggestions and Reviewed, the words and their owners. `tests/test9qs.js` (split off to keep each file under 300 s) presses the thirteen scenes in Ask Azu's console (the voice at 1.5 once each tour's plan is made). `MUTATE=1 node tests/test9q.js` makes the tap window ignore its end: the checks named [window] turn red.
  - *The Guide tab's organization, guidance round 14* (`editor/guide-tab`, `editor/card-tab`'s `edCardDoc("guide")`, `editor/texts`, `guidance/editor`,
    `mascot/azu2d`, `agent/agent`, `card/hints`): `tests/test9r.js` checks the six sections in order with their names (1 · Azu, 2 · The tour,
    3 · Games on the tour, 4 · Azu speaks up, 5 · Ask Azu, 6 · Preview & Test: last since round 14b; the Cookie inside the breather, `gd:var:water`); each moved foldout under its new parent, by id; no foldout without a row
    or a word to edit, no section with a single row, NO DEMO for none; every row key and foldout id of round 13's tab still there
    (`tests/guide_rows_r13.json`, taken from master's build before the change), but the ones the developer took out (Water break after; the old
    Mascot section gt2 and Tour controls s7tour, taken apart); the levels (1 the sections, 2 their foldouts, an item's groups never by level); an
    item opened by a real click shows its group headers only, each with its changed count (Essential clicked: 1; Reset: 0; the default
    clicked: 0); Says as one list (a real PT edit is Languages & Terms' word and its Go to opens the item's Says; + Add a variant; Remove and its
    Undo); a point's own field's link (a real click) opening Specific Marker › Guide script at the word and at a step's quiz question; an old
    open state (gd:fun > gd:g:ontour; gt2) opening the new place; the tab's names at its top; a foldout added later landing at the end of 2 · The
    tour with a console warning; no guide foldout in Detail Card; the Guide tab's draw time, faster than the whole Detail Card document
    round 13 built for every draw, measured in the same page (round 13's own draw on master's build is in `guide_rows_r13.json`, printed beside). `MUTATE=1 node tests/test9r.js` leaves Ask about the view out of its new place: the checks
    named [moved] turn red.
  - *The design pass of the AI guide, guidance round 15* (no feature, no behaviour: the look of every guide surface measured; the fixes in
    `guide/dock.css`, `guide/person.js` and `guide/dock.js`, `agent/agent.css`, `agent/scenes.css`, `guidance/present.css`, `audiences/audiences.css`):
    `tests/g15lib.js` holds the rules as arithmetic, measured on what the app really drew (installed in the page as `G15`): every guide
    target's hit area 44 × 44 (probed with `elementFromPoint` 20 px each side of its centre and its box at least 43.5 px, so a hit area
    larger than its drawing counts and a layer over it does not; a target wholly under another layer is listed, not judged; Show less by
    its own tap area, grown right, up and down, and a tip's words by their own text: each word's middle reaches the words, never the
    control, call 51 b); every guide
    text 4.5:1 against the fills really behind it (a gradient: each stop; a word painted by its background, the read-along: its stops; a
    glass panel with no opaque fill: over the card's paper, white and black); 0 px between each bubble, beat card, strip, Azu, the ✦ row,
    the panel (not at Full: it is the whole text) or a focus ring's stroke and the words being told (the told block's word boxes in view,
    the captions' current line; a word the panel already hides is not judged); inside the phone at 390 × 844 and 390 × 712 (its edges, the
    notch's 47 px, never partly under the panel); one focal point (a bubble, Azu's bubble, the panel's bubble, a beat card, the ✦ menu, a
    first page or Things to try: at most one); the phone at rest: an audit that saw the words' roll (the teleprompter's line change, `.gd-tp.tp-up`, 24 px up from .35 opacity) is taken again once it has landed (`G15.rolling`, merge P3.4a2: a line mid-roll measured 1.8-2.5:1, the same line at rest 8.5:1). `tests/test9s.js` opens each surface by the app's own functions or real taps (the ✦ and its
    menu on the card and the wall, Azu beside a marker and on the card, the panel's four Looks at Mini, Compact and Open, the focus on a
    block; light for every Look, dark for Ink glass, 712 for Ink and Paper glass) and Reduce Motion; `tests/test9sc.js` the focus on a
    spot in a picture, the guidance's Glint, Ring and Spotlight on a marker, the bubbles (Tip, Invitation, Remark, Moment, Mascot Off's plain bubble) and the
    first pages with Welcome back; `tests/test9sd.js` Ask Azu (typed, the talk button's states, an answer with its link cards and trace,
    Show me) (one table in test9s.js, split to keep each file under 300 s); `tests/test9sb.js` every beat card played by the tour itself (the
    promise and its strip, the quiz and its verdict, Guess the year's slider and pins, Don't say it!'s announce, word card and result,
    Find it on the wall's seek ring, hint and Azu at the edge, the breather, the cookie) in Ink and Paper glass at Mini and Compact. Each
    check is named `[rule] <nn> <surface>` so a red one says which. `CAP=<dir>` saves every state (`<nn>_<surface>_<look>_<height>_<theme>.png`;
    with CAP every Look and theme). `MUTATE=1 node tests/test9s.js` makes the panel's question chips 36 px tall and draws Azu 170 px to the left over the
    told words, `MUTATE=1 node tests/test9sb.js` makes a beat card's chips 36 px: the checks named [44 px] (and [0 px]) turn red.
  - *The developer's answers on the design pass, guidance round 15b* (`world/guide-button`, `guidance/present`, `core/words`' `nameIn`,
    `guidance/catalog`, `world/camera-ask`, `guide/person`, `guide/dock`'s `azuPlace`): `tests/test9se.js` checks Mascot Off (no Azu picture
    beside the ✦ on the card past the hero and on the wall, light and dark, Guide button = Azu only showing the ✦; the plain bubble of a tip
    and a remark signed by a small ✦: present, inside the bubble, 0 px over its words, not a tap target, aria-hidden, and round 15's rules
    on it; Guide button = ✦ only with the mascot on signed too; Azu beside the ✦: unchanged); a point's name mid-sentence with a lower-case article (EN and PT, a slot mid-sentence, after a colon, at
    the start kept, a name with no article; on the page a remark about the Torreão on the wall with the point's label still "The Torreão";
    Azu's introduction, What am I looking at? and the hunt); Azu 0 px over the words after a quick step jump (`stopSpeech();G.i=j;runStep()`),
    6 repeats at g1, g5, g7, light and dark, once Azu stands still and 1.5 s later (`G15.azuInk`: the card's words under Azu's whole box).
    `MUTATE=1 node tests/test9se.js` puts Azu back beside the ✦ and unsigns the bubble, writes every name as written, and never places Azu
    again after its step's start: the checks named [mascot off], [article] and [azu] turn red. `CAP=<dir>` saves the changes at 390 px. Since guidance round 16 its [azu] check is `tests/test9sf.js` (test9se ran 324-340 s; each
    file now stays under 300 s), with the same check and mutation; since round 17b (370 s) `tests/test9sf.js` runs the repeats 1-3 and
    `tests/test9sg.js` the repeats 4-6 (`REP0=3`).
  - *The automatic tour, guidance round 16* (`guide/autotour.js`, `core/content.js`'s `KWORDS` and `POINTS`, `card/blocks.js`'s `blockSays`,
    `guide/tour.js`'s `tourMinutes` and the Guide script's Does / Keep / Order, `world/camera-ask.js`'s points with a card, `card/pages.js`'s
    quiz tap): `tests/test9t.js` switches the Ribeira card to From the card by the Guide tab's own row and checks its tour in EN and PT
    against the test's own arithmetic ([teaser] step 0 at the hero, two sentences at most, the name and the minutes; [blocks] every block with
    something to tell in the card's order; [skip] Audio Guide and Practical Info none; [cap]; [twice]; [links]; [minutes] 170 words a
    minute and 0.7 s a line, on the hero's button too; [card words] the page's own atCheck); [follows] the Gallery's 🗑 and + Timeline in
    Specific Marker: the tour follows; [play] the tour through the hero's Guide button and the panel's Next, every step's words in the
    captions and the focus on its block, the flip card, the before and afters and the quiz answered by real taps and drags, the games on
    the tour planned on its steps; [mine] Make it mine (a real click), an edit typed in a step's box kept through Regenerate of another, the
    changed-blocks notice and Add them in the card's order, Dismiss, and Ribeira asking first; [ai] the model stubbed (never the live one):
    nothing asked until the box is ticked, the stored lines with their template lines, a new number kept as the template, Use the template
    line, no model said in the row; [point] the Torreão's pin opening its card, A tour of {point} with its minutes and its tap starting
    that tour, the city on the hill still "has no tour". `MUTATE=1 node tests/test9t.js` drops the teaser, leaves the Gallery out and says
    a link twice in a row: the checks named [teaser], [blocks] and [links] turn red.
  - *The developer's answers on the automatic tour, guidance round 16b* (`guide/autotour.js`'s fact keys and links, `guide/tour.js`'s
    `tourLength` and the teaser's pictures, `guidance/catalog.js`'s short line, `core/words.js`'s `nameJoin`, `guide/person.js`'s hero placing,
    `card/hero.js`'s crop): `tests/test9t.js` also checks [facts] no fact twice in the four points' tours, EN and PT, by the test's own fact keys
    (numbers, dates, decades, numbers in words, proper names; a reference year; a bare year repeating a date; the point's name), the page's
    atCheck agreeing and the named cases (Ribeira's story on its link alone, the Torreão's facts and timeline, the Tagus's River); [links]
    every link from its block's own words or the neutral one, at most 6 words, none of round 16's generic links, never twice in a row, and the
    Editor's step list showing each link with its source; [short] under 2 minutes "a short tour" in the teaser, the hero's button, the
    invitation and the Editor, from 2 up the minutes; [hero words] the hero's eyebrow, title and line clear of the panel, the bubble and Azu
    at the teaser at Mini (`G15.hero`, `tests/g15lib.js`), the four tours and the written g0, the Start button hidden while the tour plays;
    [crop] each new point's hero a crop of the wall around its point (the wall's file, its size and offset by the test's own arithmetic, at
    Full and Half, three different, kept during the teaser); [follows] now adds a Timeline (its dates all told by the story: no step) and a
    Dialogue (its step with the neutral link). `MUTATE=1` also turns the fact rule off, puts "Look at this." back as the neutral link, takes the short-tour words away, leaves
    the hero at the top with its Start button and draws no crop: the checks named [facts], [links], [short], [hero words] and [crop] turn red.
  - *The developer's answers on the guide's words, guidance round 16c* (`guide/autotour.js`'s intro sets and skipped blocks, `core/words.js`'s
    `at_in_*` words, `guide/tour.js`'s Guide block, `world/guide-button.js`'s ✦ menu, the PT names in `card/hero.js`, `core/content.js`,
    `world/markers.js`, `world/camera-ask.js`, `agent/tools.js`'s start_tour): `tests/test9t.js` also checks [intro] every step's intro line
    from its kind's set (the words the Editor edits), at its step's start, never twice in a tour, the point's name in at most two (every line
    made a {point} line: the third says "this place" / "este lugar"), under 20 words, a leading line going on into the block's own words with
    its content kept, none of round 16b's links, no line repeated across the four tours, EN and PT, and the Editor's step list showing each
    line and its set; [nothing new] Ribeira's Quick Facts with no step, shown skipped with why; [article] "O Terreiro do Paço", "O Paço da
    Ribeira" (the hero, the marker, the teaser) and the real invitation "Uma visita curta ao Terreiro do Paço?"; [length] the ✦ menu's Start
    the tour and the Guide block's line saying the same length as the hero's button and the invitation; [edit] a line typed in its EN box
    said by the next tour, + Add a line, Remove, Back to the defaults and the row's ▸ by real clicks. `MUTATE=1` also says an intro twice,
    puts a lone Quick Facts step back with no row saying why, takes the article away, writes the Guide block's 3 min and reads the lines
    from their defaults: the checks named [intro], [nothing new], [article], [length] and [edit] turn red too.
  - *The developer's answers on round 16c and the plan's two features, guidance round 17* (Part A: `core/words.js`'s "The Ribeira Palace" and the
    Guide block's title, `guide/autotour.js`'s teaser openings and one fact; Part B: `guide/saved-place.js`, `guide/tell-more.js`, the deep parts in
    `guide/autotour.js`, the ways in of `card/hero.js`, `world/guide-button.js` and `guidance/`): `tests/test9t.js` also checks [name] "The Ribeira
    Palace" as written on the hero, the marker, the wall's point and the teaser's start, "the Ribeira Palace" mid-sentence (the story's intro line, the
    ✦ menu's and the pill's Ask about, Ask Azu's context to the model, stubbed); [one fact] the One fact set and the fact as a sentence ("Keep this one
    in mind: it was lost on 1 November 1755.", PT "…: foi perdido a 1 de novembro de 1755."), two facts keeping the facts set; [teaser] the four tours
    opening differently, EN and PT, each a line of the set, the length still said; [block] the Guide block's title naming the point on every card
    (its base turns the saved place Off: its offer would change the hero's Start). `tests/test9u.js` and `tests/test9ub.js` (split to keep each file under 300 s: [expiry], [changed], [rows], [blocked]) check Part B through the app's own controls:
    [deep] each step's deep part, the words its rule left out, only the card's words, none where there is nothing deeper; [facts] no fact twice with
    every deep part heard (the test's own fact keys, the four points, EN and PT) and a card made for the deep pass; [minutes] the short version's
    length, both in the Editor's list; [more] the chip only where there is more (44 px, inside the phone, above the panel), Next as Skip ahead, a
    real tap: More coming, the deep part after the line, then on; [pace] three Tell me more in a row: deep first; three Skip ahead: lighter; Start
    deep for: Everyone; [edit] a written step's Tell me more typed in Specific Marker said; [ask] "tell me more" typed (real keys) and spoken (the
    recogniser stand-in), the model stubbed and never asked for it; [offer] a tour stopped at step 5, the page reloaded (a place is offered on the next visit only): the hero, the ✦ menu and A
    tour of {point}? offering "Continue the tour (step 5 of 7)" and "Start again", PT too; [continue] each way in: "Where we were: …" (the step
    before's words, no new fact), then that step; [again]; [finished]; [expiry] by Preview & Test › Today is (7, 30, 1 days, Never); [changed] the
    step gone (the Gallery's 🗑) and another source (the Ribeira's Written), the notice once; [rows] Remember Off, Tell me more Off, each row's ▸;
    [blocked] storage blocked: no error, nothing kept for the next visit, the Editor saying so; within a visit nothing is offered (round 11's Resume carries on). `MUTATE=1 node tests/test9t.js` also writes the name
    without its article, says one fact with no line of its own, gives the teaser one opening and the Guide block its old title: [name], [one fact],
    [teaser], [block] turn red; `MUTATE=1 node tests/test9u.js` takes the recap away (Continue from the start), never forgets a place, never goes
    deep and turns the fact rule off: [continue], [pace] and [facts] turn red, and in test9ub [expiry].
  - *The developer's answers on round 17, guidance round 17b* (`guide/saved-place.js`'s one offer, `guide/controls.js`'s toast, `world/guide-button.js`'s
    menu, `guide/autotour.js`'s gallery deep part, `card/blocks.js`'s `kindWords`): `tests/test9u.js` [offer] and [continue] check the one way back into
    a stopped tour: a Stop within the visit (the panel's Stop, real taps): the Stop toast, the ✦ menu, the hero and A tour of {point}? all offer
    "Continue the tour (step N of M)" and "Start again", and Continue (a real tap in each) goes back to the step and the sentence with no recap; on a
    later visit (a reload) the same words, and Continue says "Where we were: …" first; Start again from the toast clears both places.
    `tests/test9t.js` [gallery more] checks a gallery's deep part: its lead from its set (Azu's intro lines › A gallery's Tell me more, EN and PT), the
    pictures' own captions said one after another without their medium (no "a painting of", no list's colon), only the card's words and the lead, under
    its cap, no fact twice; [block words] (the crash the core test found: a Dialogue's page drew its kind with no block) every block kind's
    preview and full page drawn with words of its own that lack a field fall back field by field to the kind's (a Dialogue with no lines says the
    kind's lines), no error; `MUTATE=1` puts the list back ("In its pictures: a painting of …") and the words object by object: [gallery more] and
    [block words] turn red.
  - *The tour's end, guidance round 17c* (`guide/tour-end.js`, `guide/tour.js`'s `tourEnd.answer`, `guide/controls.js`'s Stop bar, `world/guide-button.js`'s
    What next?, `guide/autotour.js`'s After the tour set, `world/camera-ask.js`'s categories): `tests/test9v.js` checks [showcase] the showcase whole
    between the card's top (47 px) and the panel by the test's own arithmetic: the quiz not played, the quiz played (a real tap) and so the gallery,
    a block picked, the hero; [asks] Azu's bubble a line of After the tour (EN and PT), warm, spoken, never twice in a row, faded; [panel] at most
    34 % of 844 px, above the bottom bar, inside the phone, no sideways scroll, every target 44 px, its words 4.5:1, light and dark; [header] the
    length the hero's button says, the quiz's star; [questions] 2-3 chips from the point's own or the templates, none a sentence the tour said, a
    heading the tour told word for word gives none, a real tap asks (stubbed); [ask] the field and the microphone, and (the Architect) Ask from the panel keeps the card's scroll and runs no step,
    the panel back when it closes; [nearby] the points with a card first, then the places without, each picks -> category -> distance (the test's own), a tap flies to the point and opens its card with its invitation, whose tap starts its tour; [minimal] the chevron, the
    swipe, the pill, Done, the ✦ menu's What next?; [written] the written tour and a tour from the card end the same way; [stop bar] the Stop bar's
    three choices (44 px, light and dark), each by a real tap, the paused panel and its Continue; [editor] each new row by a real click and its ▸;
    [reduced motion]. `MUTATE=1 node tests/test9v.js` asks through the ✦ menu's path (the tour restarted), forgets the quiz was played, turns the answered rule off, ignores the distances and makes the
    Stop bar's What next? do nothing: the checks named [ask], [showcase], [header], [questions], [nearby] and [stop bar] turn red.
  - *Asking during a game, guidance round 18* (`guide/game-ask.js`, `guidance/present.js`'s game clock, `guide/ask.js`'s `goTo.answer` and `askPrompt.text`,
    `world/guide-button.js`'s `gbAsk.answer`, `guide/autotour.js`'s Back to the game set): `tests/test9w.js` checks [today] every case of the round's table now pausing: the
    tour's quiz (the panel raised; its own microphone, a question heard with no choice matched going to Ask), Guess the year (the keyboard), the breather (its 8 s), Don't
    say it! (its clock), the card's own quiz outside a tour (the ✦ menu's Ask keeping its place, Tap on Azu's menu, What next?'s field) and a Poll; [pause] Guess the year's
    clock and 8 s still by the test's own readings, the slider unmoved by a real drag, the chip 44 px, no scroll, no restart; [back] Back to the game by a real tap and Back by
    itself (a bar), the clock on within 100 ms of where it stopped, a line of the set never twice in a row, a tap cancelling Back by itself; [about] the detection at Loose,
    Normal and Strict, EN and PT (about the question, a short one, a near miss, something else, a choice named, a hint asked) and the model's context with the game, its
    question, the rule and the hint (stubbed); [ladder] hint 1 from the card's words with Show me, a written hint, hint 2's faded choice and Guess the year's band, step 3's
    Tell me (told, no star: the quiz's score 2 of 3) and I'll try, the words in Portuguese, the card's quiz's hint in the story with Show me there and back; [off]; [stop]
    (the Stop bar's Continue back to the step); [no spoiler] (the Architect) the paused quiz's answer never in an answer, EN and PT, in figures and words, offline and from the model (stubbed), the model told the answer it must never say; the card's own quiz pausing only once started (Play the quiz), before that its hint with nothing paused; [editor] the foldout's rows, each changed by a real click changing the signature and playing its demo, the Back lines' ▸, a
    question's own hint typed in Specific Marker and said; [reduced motion]. `MUTATE=1 node tests/test9w.js` freezes no clock, knows no question about the question and checks no
    answer for the right one: the checks named [today], [pause], [back], [about], [no spoiler] and [ladder] turn red.
  - *One mascot, one voice, guidance round 19* (`guide/mascot-profile.js`, `services/voice-coverage.js`, `guide/hero-start.js`, `services/voice.js`'s default set and
    `noRec`, `editor/guide-tab.js`'s 1 · The mascot, `core/words.js`'s `{name}`, `guidance/present.js`'s beat card at the hero, the tail on the head and Guess the
    year's time, `card/locate.js`'s room for its label): `tests/test9x.js` checks [settings] 1 · The mascot's foldouts in order (Who, Look, Voice, Speech on
    screen, Manner, Moments) with their rows, the link rows where the moved rows were, every row's ▸ pressed by a real click; [name] a new name typed (real keys)
    shows on the panel, its ask field, the player's eyebrow, a game's card, the ✦'s name, the pill, the first introduction and What next?, EN and PT, and no "Azu"
    left in the Guide tab's text and help; [voice] the default set Ryan · Duarte by its id (a set with more lines does not take its place), every line of the
    Ribeira Palace's script recorded and Coverage empty but for the live lines, the first introduction and the quiz promise said by the recorded source (the audio
    stubbed); [audit] no module but the voice service (`services/voice.js`, its Editor rows listing the device's voices) touches the device voice or picks a voice, the live Azure voice is the set's Ryan / Duarte; [intro] the new words (warm,
    no "Now", no "tap Ask", about 8 s by its recording) naming the control on the screen (the arrow at Mini, the face in Player sheet, the ✦ at Compact); [promise]
    the quiz promise's card under the hero's line, EN and PT; [tap here] the tail's tip on the mascot's head within 4 px (the test's own figure from the picture's
    opaque pixels), the mascot leaning and pointing at the marker; [card] the Ribeira Palace opened by a real tap: the mascot left of Start, nothing over anything
    (the hero's words, the mascot, Start, Find it on the wall, the pin), each text whole, 44 px, the glow and its pulse, gone after a real tap, PT; [guess] 14 s,
    18 s the first time, the two Editor rows; [reduced motion] the glow alone, no hop. `MUTATE=1 node tests/test9x.js` picks the set by its count, puts the old
    introduction back, leaves the hero's words under a beat card, takes the hero's mascot away, moves the tail off the head and waits 8 s: the checks named
    [voice], [intro], [promise], [card], [tap here] and [guess] turn red.
  - *The Editor as an accordion, guidance round 20* (`editor/accordion.js`, `editor/guide-tab.js`, `guide/hero-start.js`'s glow option, the review's moved
    rows in `guide/person.js`, `world/wall.js`'s row placed by `GUIDE_PLAN`, `agent/agent.js`): `tests/test9y.js` checks [collapsed] a fresh page, the Guide tab opened by a
    real click: the six sections collapsed, one line each (34 px: number and name, a sub-line on one line, a quiet count), all six in the first screen, no foldout
    open, no chip row, Collapse all and One section open at a time; [open] a real click opens one, the others as they were, its foldouts collapsed, remembered
    after a re-render and a trip to another tab, One section open at a time On closing the others, Collapse all; [links] Ask about the view's link to What's in
    view and Captions' Highlight link (real clicks) opening their path and landing under the pinned headers; [sticky] by the test's own arithmetic at 5 wheel
    steps: the section's header at 0 px, the foldout's at its bottom, no overlap, one line each on opaque colours, a row scrolled to under them, a third level not
    pinned, a real tap on each pinned header back to its start, still open; [review] the moved and renamed rows where the report says, each with its ? and its
    ▸ (pressed: the demo on the phone); [glow] Once per visit, On every new card and Off by real clicks, each by real taps on the Ribeira Palace's marker, its
    Start and the Torreão's pin, and the row's ▸ playing its demo. `MUTATE=1 node tests/test9y.js` opens the sections by level, unpins the headers, leaves the
    Lab's wall row in Ask about the view and ignores the glow option: the checks named [collapsed], [sticky], [review] and [glow] turn red. Round 21 (21.9): [card & global], the Detail Card and Global tabs
    as accordions too (collapsed by real clicks, a section alone, two headers pinned by the wheel's arithmetic, Languages & Terms' Go to into each).
  - *Speech on screen and the panels, guidance round 21* (`guide/highlight`, `guide/teleprompter`, `guide/panel-look`, `guide/dock`'s Open and ±10 s,
    `guide/controls`' `seekBy`, `guidance/present`'s bubble that follows, `guide/tour-end`'s mascot, `guide/game-ask`'s after-the-quiz line and chip):
    `tests/test9z.js` checks [highlighter] one painter for the bubble, the teleprompter, the panel and the block (a hook count), the glide eased (sampled
    mid-way, between the words, on the in-out curve), the tail's fade, reduced motion; [panel] Open at most half of 844, its words at most 20 px, every
    target 44 px, nothing cut; [seek] ±10 s by real taps across a step, the time shown, the Mini's back 10 s; [bubble] the tail on the walking mascot's
    head within 4 px, a tip's bubble with the hop; [teleprompter] the words there and in no bubble, the told block above it, the line before fading,
    Full script; [looks] every word 4.5:1 on each look, light and dark, Follows the theme; [what next] the mascot covers nothing; [quiz ask] the
    off-topic answer and the warm after-the-quiz line, EN and PT; [chip] 8 px from its eyebrow; [editor] each new row and its ▸. `MUTATE=1` turns
    them red (the glide instant, ±10 s dead, nothing follows, no teleprompter, the theme always Dark, the words 30 px, the mascot on the panel's edge,
    every question about the quiz, the chip never moved).
  - *The tour as a demo of the app, guidance round 22* (`guide/demo-hand`, `guide/tour-scroll`, `card/page-open`, `guide/focus`'s left bar,
    `editor/card-tab`'s switches): `tests/test10a.js` checks [hand] during a tour (the flip card to the story, the tour going on) the hand
    starting about 2 cm away (60-130 px; the module says 88), its tip ending within 6 px of the ripple and the ripple on the preview's centre,
    then one click on the preview as a visitor's tap fires it and the same opening, never over the words told on any frame; a visitor's real
    touch on the card removing it and pausing, Resume going on; [scroll] every frame monotonic, eased (the first 15 % of its time under 12 %
    of the way), no frame over 12 %, 0.42-1.3 s, the pill near the bottom going down and near the top going up, gone after; [opening] the
    page's rectangle starting at the preview's and growing, the same for a visitor's real tap, back closing into the preview with the card
    where it was; [blocks] the before and after, the 3D model, the flip card and the gallery's strip changed and back, once per block per
    tour, never under a held finger, the hand's flips not the visitor's try; [focus] the bar in the margin (6 px from the block, its drawn
    height), 3:1 at its faintest light and dark, nothing outside the block darker (the test's own luma, before and during), Dim the rest
    still dimming; [reduced motion]; [editor] each new row by real clicks and its ▸; [switches] no Foldouts row on the Detail Card tab, One
    section open at a time closing the open section. `MUTATE=1 node tests/test10a.js` starts the hand on its target, makes the scroll a
    jump, drops the opening zoom, the blocks in use and the bar and dims the rest: the checks named [hand], [opening], [scroll], [blocks],
    [focus] and [reduced motion] turn red.
  - *The state's roots and Undo / Redo, merge round P1a.1* (`core/state`, `core/undo`, `core/util`'s paths, `editor/shell`'s one write
    point, `world/guide-button`'s Settings › The guide, `phone/settings`' Forget): `tests/test10b.js` checks [roots] no `S`, `D`'s parts
    named after their Unity homes, `P`, `ui`, `LAB`, a path naming its root; [undo] an Editor change by a real click is one step, the
    top bar's Undo showing the card as it was and Redo as changed, typing a field (real keys) one step for the whole edit, Ctrl+Z / Ctrl+Y
    outside the field showing the old and the new title on the phone, Ctrl+Z inside a field the field's own, the open point's tour still
    its written tour after an undo, at most 300 steps; [never] the visitor's choices on the phone (Settings › The guide, Dark: real taps),
    a tap on the grabber and the self-test's walk take no step; [visitor] Settings writes `P.guide`, never `D.guide`, the guide speaking
    at the visitor's speed and voice, Forget back to the author's. `MUTATE=1 node tests/test10b.js` makes the Editor's changes take no
    step: the [undo] checks turn red.
  - *The local server and the assets out of the page, merge round P1a.1* (`tools/serve.py`, `build.py`, `core/assets`, `mascot/azu3d`,
    `mascot/models`, `agent/agent`'s photo, `guidance/present`'s figure, `editor/shell`'s line): `tests/test10c.js` checks [http] the page
    from http://localhost:8642/lab_src/ under 5 MB, every `assets/` file it names answering; [glb] the 3D mascot's model loaded from its script (`.glb.js`), parsed
    and drawn; [photo] Photo of the view reading its canvas back (a JPEG); [figure] the mascot's picture measured from its pixels;
    [local] this computer (labLocal); [file] opened from disk the page running with its 3D mascot (from its script) and no line, then a photo
    asked for not sent and the Editor's one line "Open with tools/serve.py for Photo of the view and the measured mascot". `MUTATE=1 node tests/test10c.js`
    makes the line never show: the last [file] check turns red.
  - *The screen router, the devices and the first publish, merge round P1a.2* (`screen/router`, `screen/device`, `screen/explore`,
    `tools/publish.py`): `tests/test10d.js` checks [order] a marker opening the card (the sheet, no screen change), a page and its back
    arrow (a screen returned to leaves the history), Explore from the wall's button and back; [back] the top overlay first, then the
    sheet, then the screen before, then nothing; [overlays] Settings by the card's chrome, the ✦ menu and its Ask about the view by real
    taps, in `ui.overlays` in order, their old flags gone; [event] one `screenChanged` per change, none for the same state; [routed] the
    check's count 0; [explore] the non-AR path by real taps: No camera, Explore (no wall, every point with a card in the wall's order), the
    Torreão's card at Full, its tour from the hero's Start until the guide speaks a line, back and the card's close to Explore, Camera
    back to the wall. `MUTATE=1` makes back ignore the overlays, tells every change twice and never turns the camera off: [back], [event]
    and [explore] turn red. `tests/test10e.js` checks [buttons] W's device buttons by real clicks (a click picks, a second turns), [size]
    each device's size and its frame scaled to fit, [stops] the card's stops in portrait by the test's own arithmetic (Peek H - 64, Half
    H x (1 - Half max), Full 0, closed below), [land] landscape's full-height side sheet at the right, hidden when closed, [guide] the tour
    from the hero's Start with its dock and the card inside the phone, in every device; `MUTATE=1` never recognises landscape: [land] turns
    red. `tests/test10f.js` stages the publish list in a temp folder and opens it at a host that is not this computer: [list] its files,
    never out-private, a packed set by its packs, within the limits; [page], [voice] a recorded line from its pack plays, [music];
    [served] every file an extension the host serves (the models as `.glb.js`), [glb] the chosen model from its `.glb.js` with no `.glb` in the layout and
    no other model asked for; `MUTATE=1` leaves the packs and the models' scripts out: [voice] and [glb] turn red.
  - *The one voice service and its coverage, merge P2.1 + P2.2* (`services/voice`, `services/voice-live`, `services/voice-coverage`,
    `editor/guide-voice`, `world/guide-button`'s Settings › The guide, `guide/controls`, `guide/game-ask`, `guidance/catalog`'s `gdPace` and `gdRatio`,
    `guidance/present`'s split lines, every module that says a line): `tests/test10l.js` (Node, no browser) runs the resolver
    `guideVoiceFor` on every rule: [order] a line recorded, live, then the phone's voice or Silent; an answer live first, never Silent; [live]
    the live voice from the set (Azure, ElevenLabs, Edge as Azure, Gemini as Ryan / Duarte) or the provider the author names; [keys] no key,
    the published Lab; [device] the author's device voice or the best; [visitor] an offered set replaces the author's, the phone's voice
    speaks the answers too, a set not offered or a voice not offered is ignored; [speed] the visitor's, Off, the AudioSpeedRule lists, the
    chip's Next; [label] the set's name, a stand-in said. `MUTATE=1`: [order], [live], [visitor] and [speed] turn red. `tests/test10m.js`
    by real taps: [every] Settings › The guide › Sonia · Raquel changes every speaker (a step, a tip, a beat, an answer, the tour's end,
    Back to the game; `voiceNow()`), D untouched, and the phone's voice moves them all to the device, the answer included; [forget] Forget
    clears `P.guide` and Ryan · Duarte speaks again; [keep] Pause / Play, 10 s back, the speed chip and Back to the game keep the recorded
    source, the clip at its word; [published] no live voice in the published Lab, labelled; [audience] the scope bar's and Settings'
    Fun leave D unchanged, D.guidance included (Fun's Talkativeness cells read with `pv`). `MUTATE=1`: every group turns red. `tests/test10n.js`:
    [offer] every voice offered covers 100 %, one line short leaves the offer and Settings, ElevenLabs and Edge developer-only; [edit] a step's
    After the gesture typed (real keys) shows in Coverage with its owner; [composed] the live lines with how and owner, the bounded counts
    recorded, the quiz's score and Don't say it!'s callback and false taps said as their own lines; [owners]; [script] `voicebench/script.json`
    is the registry. `MUTATE=1`: [offer], [edit], [composed] and [owners] turn red.
  - *The language service and the voice's Editor and Settings, merge P2.3a* (`services/language`, `phone/settings`, `phone/preview-bar`,
    `editor/words-tab`, `editor/guide-voice`, `editor/app-tab`, `world/guide-button`): `tests/test10o.js` (Node, no browser): [resolve]
    `langResolve` over every rule (the pick offered or not, the phone's exact locale, its code, another region with Use it / The fallback,
    Opens in = The fallback, a fallback the wall lacks, pt-BR as a wall language, an empty list); [word] `wordFor`: the language's text or nothing
    (an empty word shows nothing, no other language stands in; blank is empty; a list per language, an empty one []; no entry: the key); [format] `fmtNum` 1,5 / 1.5, `fmtList` with the tour's "and", the serial comma only in English,
    French's own "et"; [packs] the plain form for a language with no pack, the missing parts, `withLang` put back even on an error, nothing
    emitted. `MUTATE=1`: [resolve], [word], [packs] turn red. `tests/test10p.js`: [click] Settings › Português by a real tap: the panel,
    the hero, a tour step's caption and the speed chip 1,5×, a tip, the tour's end, the phone's lang pt-PT, the recognition's and the AI's
    locale; [forget] Forget brings the opening language back; [phone] the preview bar's phone at pt-BR opens in Portuguese, Same language
    another region = The fallback English, Opens in = The fallback English, each with Undo; [locale] a locale picked reaches the phone, the
    AI and the recognition, Undo; Ready for visitors; [nopack] French added by real clicks: Not ready, no grammar pack, a name as written,
    "et", 1,5, the automatic tour's facts read plainly; no right-to-left language to add; [sweep] the Portuguese sweep over the card's stops,
    the story page, Contents, Settings, Explore, a tour step, a tip and the tour's end: no text all in English. `MUTATE=1`: [click], [phone],
    [nopack], [sweep] turn red. `tests/test10q.js`: [editor] Voice and guide's rows in order, every label whole, every keyed row with its
    ▸, Coverage's ▸ on its line, Offered to visitors; [set] the voice set picked reaches the phone and Undo returns it; [offer] App ›
    Settings › The voice Off: no voices in Settings and the visitor's voice gives way, the language Off, each with Undo; [mascot] offered,
    turned Off by the visitor (a real tap), Forget, not offered; [carry] Don't say it! said once reads "once" / "uma vez", recorded in
    both sets, and `inventory.json` lists no `D.guide.voiceSet`. `MUTATE=1`: [set], [offer], [mascot], [carry] turn red.
  - *The card's chrome, merge P3.3a* (`components/card`, `components/surfaces`, `card/chrome`, `card/chrome-pinned`, `card/peek`,
    `card/sections`, `card/controls`, `card/contents`, `card/locate`, `card/pages`, `phone/sheet`, `editor/texts`, `editor/focus`):
    `tests/test10z.js` (about 95 s): [chrome] the 17 chrome parts each drawn by its registry component in Premium and Playful x light and
    dark (real clicks on the scope bar), every colour, font size, corner and padding they paint a resolved token, the bar with no inline
    style and no old class left; [rows] each part's foldout on its index node (4.1, 4.2, 4.6), opened by a real click, rings its part on
    the phone, 1.2's reference rows, the built TODO lines gone; [targets] the back button, the page chips, close and settings 48 pt each (a
    real click near the back's edge goes back); [clear] at Half and Full, 7 scrolls each, nothing floating over the words above the bar
    (I6); [dev-only] the demo tile absent in the visitor's view, present in the Editor's (I7). `MUTATE=1` turns every check red.
  - *The global styles and the blocks, merge P3.3b1* (`core/theme`, `components/media`, `components/surfaces`, `components/type`,
    `card/blocks`, `card/elements`, `card/card-base`, `card/hero`, `card/pages`, `core/base`, `editor/app-tab`, `editor/shell`):
    `tests/test11a.js` (about 55 s): [tokens] each G1-G12 token and role (merge plan call 24) with its approved value in Premium and Playful
    x light and dark, read on the phone, and each role through its Editor row (Control edges, Block cards, Shadows, Density) by real clicks;
    [media] every block picture of the demo card drawn by the Media frame, no radius of its own, the dim clear in light and 8 % in dark, the
    app's Arch and Bleed reaching the Story's picture; [edge] the answers, options, choices, segmented and chips on --ts-control-edge, 3:1 or
    more on the rendered pixel in the four looks, Quiet the hairline again; [floor] nothing under 13 px at Text S and no px font size in this
    round's style files; [knobs] Compact reaching the block padding and the gutter, Roundness and Block cards every block radius, Shadows
    Off every block shadow; [status] Verified and Draft badges, the quiz's ✓ and ✗; [dense] the Status scale, the viewer's counter, the
    Hold ring's word and the picture tags at Text L in the four looks; [rows] the new rows on 1.2 and their click counts. `MUTATE=1`:
    [tokens], [media], [edge], [floor], [knobs], [status], [dense] turn red.
  - *The card's states, cues and panels, merge P3.3b2* (`card/states`, `card/hints`, `card/terms`, `phone/settings`, `audiences/*`,
    `screen/explore`, `components/type`, `components/talk`, `components/lists`, `components/registry`'s icons, `editor/app-tab`'s Fonts and UI
    icons): `tests/test11b.js` (about 4 min): [states] each loading look, the banner, the toast, the done button, the bubble, the empty
    and lost states drawn by their registry parts in the four looks (real clicks on the Editor's looks and Try), on their tokens, and no
    literal in `card/states.*`; [cues] the tip the message, the ring the halo ring, the glow the ring tint, the sweep and the slide one pulse
    on the swing curve, Reduce Motion (a real click) turning the ring and the glow still, the tip a fade, the sweep and the slide skipped,
    the AR scan's loops stopped under Reduced and Calm; [terms] the popup's CSS out of `editor/` and read by the ratchet, a real tap on a
    word opening the anchored Panel on its tokens in the four looks; [panels] Settings, See it as at Text S (13 or more), Who's exploring
    with the Family ornament, Explore, each by real taps on their tokens; [assets] 1.2's Fonts and UI icons reached by real clicks
    (counted), each Aa in its look's font token, every icon uiIcon()'s, no inline <svg> icon in the round's files, the TODO line gone.
    `MUTATE=1`: [states], [cues], [terms], [panels], [assets] turn red.
    `tests/test11c.js` (about 2.5 min, in the core set) and `tests/test11d.js` (about 3 min): [reach-card] the reach test's card half
    (COMPONENT_MAP §4; one module, `tests/reachcard.js`, in two files to stay near 3 min each): every card part of §4's table read with the
    scope bar's real clicks, each value equal to its resolved token: 11c in Premium and Playful x light and dark, with the fixed values
    the same in light and dark, a static scan of the listed parts' rules for literals, and §4's table and the parts one list; 11d at Text S
    and L, as Family and Expert and under Reduced (a part §4 marks "--" for an option skipped there), the loops still under Reduced, each
    value following its token when the token changes. [reach-blocks] (merge P6.0): every block kind's values (its parts in the block registry, one entry
    per kind of the block library; the build fails a kind missing there) read on the demo card in the same profiles, each equal to its token.
    `MUTATE=1` (the Settings sheet's ground and the quiz's question written as literals) turns [reach-card] and [reach-blocks] red.
    `tests/test11e.js` (about 1.5 min): merge P3.4a, call 25's global styles, the guide's Settings groups, the guide's panels: [chips] G13 the
    page chips' ✓ without a dot (the Section dot row's real clicks), the kit's filter chips with theirs; G14 an overflowing row's edge fade and
    end padding, gone at its end, none on a row that fits; [fade] G15 the top band on --ts-fade-card in light and dark; [cues] G16 the cue tint
    60 on the bar's ring, G17 Reduced holding the ring still then fading it, G18 the tip on Ink and a toast on glass; [loaders] G19 the hairline
    skeleton, G20 the Tiles option by real clicks, G21 the tonal done; [segmented] G22 no word broken at Text XL and a list of rows with a ✓
    when a word does not fit, G24 the thumb's control edge at 3:1 on the rendered pixel; [labels] G23 Settings' labels capitals in Premium,
    sentence case in Playful; [settings-guide] the guide's groups in the named slots on the segmented and the switch, each changed by a real
    tap; [dock] no literal in the guide's panels' CSS and the dock's parts on their tokens in the four looks; [floor] the hero's Start and the
    Guide block 13 at Text S; [icons] no inline <svg> icon in the guide's files. `MUTATE=1` turns every group red.
    `tests/test11f.js` (about 1.5 min): merge P3.4a2, the guide's parts on the registry: [guide-parts] each part of the dock, the beat card, the toasts, the tour end, the game row, the ✦ menu and Ask about the view carries its component's class, and one option of its component (a real click on its row in App › 1.2) changes it on the phone; [reach-guide] those parts read their tokens in Premium and Playful x light and dark; [cchips] Ask about the view's suggestions are chips (44 px hit areas, the chip's ground and words, a real tap asks); [dock-xl] at Text XL the open dock's eyebrow overlaps no control and is whole, in the four Looks; [sicon] the section icons are uiIcon()'s; the finish adds [cchips]' chips whole and side by side, [ask-words] the Ask button's words whole (a full-width Button wraps them) and [beat-card] the beat card's floating padding, gap and overlay elevation. MUTATE=1 turns each red.
    `tests/test11h.js` (about 50 s; Node, Python and one browser walk): merge P3.4b1, the regions and the ratchet: [ratchet] the theme's
    ratchet on a fixture in a temp copy (one literal of each kind fails, named; a literal in a comment, a zero duration not counted;
    `easing:"cubic-bezier(` once; the json the regions alone, written only when missing; `{}` strict; a json naming literal counts re-allows
    none; `--lower` never raises; a new region an increase; an open marker fails);
    [regions] every region pair closed, and in ten phone states (the wall, the card, Settings, the tour and its dock, the tour's end, a
    beat with the Editor's chip, the OS alert and Settings stand-ins, Who's exploring, the Demo screen) no element inside the phone takes a
    style from a `LAB ONLY` rule but inside a Lab mark (a class or id only `LAB ONLY` rules name); [art] `mascot/azu2d.js`'s `DATA` region
    builds `MASCOT` and `AZPROPS` from the palette `AZ_ART`, the page uses them, and every mouth shape and prop rasterised is 0 px from the
    round's start (f4aae3c, read from git); [dead] `.vseg`, `.gdmove`, the first `MASCOT` and `.bt-bar`'s `4s` gone, referenced nowhere;
    [lint] the Unity lint skips `LAB ONLY` and reads `DATA` (a fixture), and every rule it skips styles no phone element. `MUTATE=1` turns
    every check red (the old ratchet and lint from git, a phone rule wrapped in a region, a palette colour changed, the dead code back).
    `tests/test11i.js` (about 1 min; Node and one browser walk): merge P3.4b2, the phone's literals on the tokens, G31 and G36, the focus
    ring: [long] `--ts-duration-long` 1.1 s (0.2 s Reduced, 0 Cuts) and the glint, the mascot's walk and the demo finger reading it;
    [motion] no duration, curve, colour or small-size literal in the round's files (the ratchet's patterns), the ratchet below the round's
    start, and the changed values on the phone equal to their tokens (the page's opening 500 / closing 360 by a real tap); [focus] a real Tab
    onto a phone button rings it in the accent, Halo (a real click on App › 1.2) the same full accent with the cue's tint as the halo's, the accent 3:1 on every
    ground in the four looks; [floating] the beat card the Bubble's Floating form, no guide rule on its room or depth, 1.2's Form row moving
    the other bubbles only; [darkpanels] `D.guide.darkPanels` gone, the guide's panel and teleprompter Aurora and the tour end None in dark,
    1.2's row changing the guide's only, the Guide tab's reference row going to 1.2; [shadows] present.css's depth shadows on the tokens and
    tagged, every `@keyframes` tagged, no shadow on the strip in dark; [clicks] the clicks to the two rows from a fresh tab (2 and 3).
    `MUTATE=1` turns each group red.
    `tests/test11j.js` (about 40 s; Node, Python and one browser walk): merge P3.4b3, the Halo ring, the reactions' home, the ratchet at
    zero, publish running the checks: [halo] a real click on App › 1.2 › Focus ring = Halo and a real Tab onto a phone chip, in Premium and
    Playful, light and dark: the ring the full accent (2 px, alpha 1), 3:1 and more as seen and on every ground; the halo one element on
    the ring's outer edge, the render outside the ring tinted and the gap inside it untouched; Accent the default, no halo; [reactions]
    every reaction rule and keyframe in `mascot/reactions.css`'s DATA region, once, none elsewhere; the 2D, the tile of light and the 3D
    Azu on the same name, length, curve and count for each, the round's start's (git); [zero] the four literal kinds 0 in every file, the
    json the regions alone, a literal added outside a region (a temp copy) failing even when a json names an allowance; [publish] on a temp
    copy of the Lab (its layout: `lab_src/`, `voicebench/` with `pack.py`, `music/`), `publish.py --stage` stages when the checks pass and refuses (nothing staged, the check named) when the ratchet fails.
    `MUTATE=1` turns each group red.
    `tests/test11k.js` (1 s, Node): merge P3.5b1, the scope core (`core/scope.js`, call 33), about 40 rows: [declare] by kind (design =
    Style · Mode, words = Language · Audience) or the row's own dimensions, "*" one key or index, the shipped declarations; [key] only
    the field's dimensions, in the fixed order; [read] the Fun cell for Fun, an empty cell empty (never another option's), a dimension a
    field does not vary by ignored, a plain value in a declared field an error; [write] For everyone (the default fill, "Filling an empty
    field") fills the EMPTY cells only, Only this option one cell, a clear its own cell only (never copied), later
    edits reach only the cell edited, Only this option one cell, "at" another option's cell; [cells] one per combination, the options
    data (an audience added gives an empty cell), scopeEmptyAll every empty cell of the fields set; [expand] plain values into every cell, "*" over a list, a wall field not set left
    absent. `MUTATE=1` (an empty cell falling back to another option's value, the fill copying over values) turns [read] and [write] red.
    `tests/test11l.js` (about 45 s): merge P3.5b1, expand-all: [same] for all 48 combinations of today's options (style x mode x
    audience Expert · Fun x visit length x language) the phone's signature (the self-test's `modelSig`: card, demo, story, gallery; the
    root's theme classes; the mascot) equals the one recorded on P3.5b3b's base commit with its three audiences turned into Expert · Fun
    through its own data (Expert as its Explorer with Expert's words, Fun as its Family; `tests/test11l_base.json`; `RECORD=1` with
    `LAB_PORT` on a copy of that commit writes it), so the migration changed nothing else; [one] one cell written with Only this option
    (the divider for Playful · Dark, the accent for Premium · Dark, the mascot for Expert) changes exactly its own combinations, and put
    back all 48 match again. `MUTATE=1` (a section's start
    read as the raw field, its move to `pv` skipped) turns [same] red.
    `tests/test11m.js` (about 25 s): merge P3.5b2a-b2b, the scope bar and the one profile, hand test 9 and call 21 by real clicks and
    taps: [bar] the five tabs list only their options, one default each, no All, Text size and Reduce motion apart with the rows "A pick
    in the phone's Settings" and "Filling an empty field", no view-only mark; [follow] the phone follows each tab, Expert not locked;
    [settings] a Settings pick moves the bar, and on Only previews it holds, its edits landing in the bar's cell (Back to the bar);
    [phone] a follow pick shows as followed ("· Phone"), Fun leaves the style and the visit length; [edit] off a default a click on
    a row lands in that option's cell, one Undo step, Undo puts it back, a 1.1 default moves the bar; [words] Settings' groups in W's order in EN and PT, the bar's option words from the word table, no Appearance / Time /
    System / Follow the phone, the guide's Captions bar; [names] no `"look|`, `"Appearance"`, `appearance_`, `time_` or `profileBar`
    in src/, the knob `style`, the framework's two renamed keys retired. `MUTATE=1` (a Settings pick always held; an edit landing in
    the phone's cell, not the bar's) turns [settings] red.
    `tests/test11n.js` (about 65 s): merge P3.5b2b, editing on any option and the dimensions independent (calls 33, 35, 36), by real
    clicks, keys and taps: [edit] on Playful · Dark, Shadows › Strong lands in that cell only and the phone shows it at once; [undo] the
    Undo button reads "Undo: Shadows → Strong (Playful · Dark)", Undo puts the cell back, Redo names it, an undeclared change reads
    "Undo"; [fill] For everyone fills only empty cells, Only this option writes one, a clear (Delete) is never copied; [warn] an
    emptied cell (Top band, Premium · Light) shows the ⚠ (passive, its tooltip the options and the style's value) and "⚠ 1 empty", the
    list names it and opens its row on those options, the phone shows the style's own Fade there, filling it (Glass) clears both; the Guide tab's draw within 10 % of the draw
    without the ⚠ check; [indep] a new visitor and Fun on Premium · Classic, Mode's default Phone, Expert not locked, the audience
    changing neither the style nor the visit length, Settings' Style Premium · Playful, 1.1 without the audiences' Style and Visit
    length; [names] no `lengthLocked`, `length_locked`, `style_auto`, Style "auto", length follow pick or view-only line in src/.
    `MUTATE=1` (the fill overwriting, Fun setting the style, the Undo label without its options) turns [fill], [indep] and [undo] red.
    `tests/test11o.js` (about 25 s): merge P3.5b3a, design only by Style and Mode (calls 33 h and 37), by real clicks and a real key:
    [playful] on Playful · Light, App › 1.2's Accent Garden, Roundness Sharp and Glass Blurred camera each reach the phone at once (its
    class and token), in that cell alone, no style pick over a cell; [design] Expert and Fun (the bar) change no class,
    token or ornament of the phone in Premium and Playful, Light and Dark, and 1.1's audience foldouts have no Roundness, Density nor
    Ornaments; [migrate] every moved field (the card's named looks, each section's start) declares Style · Mode with its four cells,
    each the shipped value, and a table still keyed by the three old audiences is re-keyed on load to Explorer's of its style; [empty] Delete on
    Accent (Playful · Dark) leaves the cell empty and the phone on Playful's own Cobalt, the ⚠ reading "Empty for Playful · Dark: uses
    the Playful style's value.", an empty component option shows its style's default, an empty word is "" with the "sees nothing" ⚠;
    [names] no audience roundness, density or ornaments, no style option's picks or reader of one over a cell, no `aud-` class in src/.
    `MUTATE=1` (a style's own option over the cell, Expert's Sharp, an empty design cell showing nothing) turns [playful], [design] and
    [empty] red.
    `tests/test11p.js` (about 25 s): merge P3.5b3b, the audiences Expert · Fun and one Editor redraw on load (calls 33 d-e, 38, 39 a),
    by real clicks and taps: [load] from navigation to the load event the Editor is drawn at most twice (counted on `#ed`), the late
    arrivals fold into one draw after it, and every tab draws (a click on each); [names] the bar's Audience tab, 1.1's audience foldouts
    and visitor's defaults, Settings' Who's exploring? and onboarding show Expert · Fun / Especialista · Diversão with their lines,
    Expert the default, Skip on it; [words] every field's words (the story, the guide's steps, the guidance lines) for Fun equal
    Family's at HEAD and for Expert Expert's, EN and PT, against `tests/test11p_base.json` (recorded on the base commit's copy: Fun's
    raw text exactly, Expert's as read, the glossary's mark on "corner tower" its one raw difference); [values] Fun = Family's values
    at the base (Lively, the Family preset, every guidance item), Expert = Explorer's (the quiz shown), the quiz block shown for both on
    the phone, the simulator's "Fun on a Solemn wall"; [rekey] an older config's explorer / family / expert cells re-key on load
    (Expert takes Explorer's, Fun Family's, the old Expert's dropped), a table on Expert · Fun left as it is; [none] no family or
    explorer audience in src/ but the one migration rule, nor in the page's lists. `MUTATE=1` (Fun falling back to Expert's words,
    Expert's hidden quiz kept, each late arrival redrawing on its own) turns [words], [values] and [load] red.
    `tests/test11q.js` (about 75 s): merge P3.5b4, the word boxes (calls 33, 35, 37 b), by real clicks and keys: [box] on EN the Story
    paragraph (the Ribeira Palace's r2) is one box with the EN text, labelled "Text", the PT text under it read only, on PT the reverse;
    typing on PT (real keys) changes only `.pt` and the phone on PT shows it at once, one Undo step; [pairs] across every tab (every
    foldout and every part's words open, a written step, a term, the Header page) no row labelled "· EN" / "· PT" and no EN / PT column
    but the Texts check's; [other] the bar's "The other language under a word" on Hidden (a real click) takes the line from under every
    box (Places, the Guide tab), Shown brings it back; [empty] the PT word emptied (Ctrl+A, Delete) shows nothing on the phone on PT, a ⚠
    on its row, +1 on the bar's "⚠ n empty", whose list names it and opens its row; EN untouched; no "missing" mark on a part's words;
    [widget] every input, text area and select bound to one language carries `data-kw` (the two tables that compare the languages on
    purpose and the Lab's browser voice per language apart), and only `editor/kit.js` writes it. `MUTATE=1` (a box writing both
    languages, a "Name · PT" row kept, the line ignoring Hidden) turns [box], [pairs], [widget] and [other] red. (Read on Expert, the
    default audience: since P3.5b5 the paragraph's cells are `en|expert`, `pt|expert`, …)
    `tests/test11r.js` (about 30 s): merge P3.5b5, words by audience (calls 33-35, 37 b, 41), by real clicks and keys: [cells] every
    declared content word a four-cell table (en|expert, en|fun, pt|expert, pt|fun), each cell through `pv` the same as the phone's
    reader (`wordFor`), every family declared once by its kind, the interface words two cells; [edit] the bar on Fun · PT, real keys in
    the Story paragraph's box change only `pt|fun`, the phone on Fun · PT shows it at once, Expert · PT keeps its text, one Undo step;
    [fill] For everyone fills the other audience's empty cell of the same language only, never a cell with words, Only this option
    keeps it in its cell, a clear never copied; [same] every word `test11p_base.json` pins, Expert and Fun, EN and PT, as at HEAD;
    [draft] the AI draft's mark on its cell's box only, Still right (a real click) clears it; [list] one word of each newly listed
    family emptied for Fun · EN: the bar's count +8 and its list, the Texts check's Empty and each row's ⚠ agree, the phone on Fun shows
    no hero title; [none] no `D.words.ov`, `setOv`, `ovMap`, `ovState`, `hashOf`, `OV_BASE` or `|| x.en` in src/, no reader iterating a
    word's keys, 3.3.9 gone from the tree and the index. `MUTATE=1` (an edit writing both audiences), `2` (Fun falling back to Expert's
    cell) and `3` (the topic names left out of the count), one a run, turn [edit] / [fill], [list] and [list] red.
    `tests/test11s.js` (about 2 min): merge P3.5b6, what shows as tags (call 34; calls 21, 42 b): [same] for each of the 6 combinations
    (Expert / Fun x Quick / Classic / Deep) the phone shows what it showed at the round's HEAD (`tests/test11s_base.json`, `RECORD=1`):
    the card's blocks and story rows, the tour's steps in order, Tell me more's pace for a tour lover, the places (pins, Near); an older
    config (a block and a row hidden for Fun, a skipped step) migrates on load and shows the same; [tags] one tag shape on blocks, rows,
    steps and places, a new block (a real click) for everyone, the one reader alike for every kind and the phone following it for each;
    [edit] real clicks on the quiz block's Fun and a step's Deep only hide them on the Fun phone and Classic's tour at once, one Undo
    each; [signals] the chip on restricted items only, the rows the bar on Fun · Quick leaves out dimmed with their reason; [long] A
    first sentence over the limit: Kept whole says Expert's r2 in full with its "runs long" mark, Cut with "…" cuts it; [none] no
    hidden[, step len, shortTour, deepDive or Keep / Skip store in src/. `MUTATE=1` (the reader ignoring the audiences, Deep-only shown on
    Classic, Kept whole cutting) turns [same], [tags], [edit] and [long] red.
    `tests/test11t.js` (about 7 min): merge P3.5b7, the guidance's own columns into the framework (D3 A, call 33 f; calls 42 c, 43),
    and merge P3.5b7c, Talkativeness (call 45): [same] for each of the 6 combinations Simulate a visit gives every scripted visitor the
    base's timeline and a tour's plan is the same, and every guidance word Expert and Fun hear in EN and PT is the base's
    (`tests/test11t_base.json`, `RECORD=1` from the shipped defaults: the developer approves the timelines); an older config (Per audience
    lines, an item's audience, a beat's audiences and tour length, the three caps, a section's shown) migrates on load and gives the same;
    an older config's Guidance level, Talkativeness, breathing room, limits, kinds' caps and gaps, Mix and audiences' levels migrate into
    the pace's and the ratio's cells (each audience the set it had in force), the old keys gone; [pace] the pace typed with the bar on
    Fun · Quick (real keys) writes that cell only, Fun · Quick's simulated visits keep every two tips that far apart, every other
    combination the base's, one Undo; [ratio] Content's weight at the start typed with the bar on Expert · Classic brings Content's first
    tip earlier there, every other combination the base's; [words] a tip's Says typed on Fun · PT by real keys writes its pt|fun
    cell only, no Per audience line or "+ Expert / + Fun" button left; [tags] a real click tags Tap a marker Expert only: it never plays
    on Fun (the simulator, the scheduler's reason), its chip and its dimmed row; At most a tour edited on Quick (a real key) changes
    Quick's cell only; the group's Shown gates the tour's plan; [less] Show less on an App tip (real taps) opens the Tips levels, the
    level picked is the one Settings › Tips shows and the scheduler reads, never on a Content or Fun tip; the link ends the words' row (merge
    P3.5b7b, call 44 a): Ask about the view's bubble keeps its place, tail and height as without the link (one row, and two rows with
    room), the link wraps to a row of its own at the words' left edge only when the last row is full (one row taller by its own line),
    its tap area its own (grown right, up and down by --less-r, -u, -d, never left over the words; call 51 b), the touch target each way,
    hit inside its four edges and by a real tap above the link; [section] Stories tagged Deep
    only leaves the card and the bar on Quick, its chip and dimmed row, back on Deep; [azu] the mascot 0 px over the words at Expert's
    r2 step (light, dark); [none] no `auds`, `saysAud`, `tourLen`, `perQuick`, `perDeep`, "+ Expert / + Fun" button, the introduction's
    review flag or a section's `shown` in src/; no preset, Talkativeness multiplier, audience's Guidance level or kind's cap and gap in
    src/ or in the page, App › 1.1 with no Guidance level row. `MUTATE=1` (a guidance item that ignores its tags, a pace number written to
    every visit length, Show less writing a value Settings does not read, Show less on a row of its own, the pace read from Expert's cell
    for everyone, the ratio ignored) turns [same], [tags], [less], [pace] and [ratio] red.
    `tests/test11u.js` (about 1 min): merge P3.5b8, "varies" on every declared row (call 46 c; `editor/kit.js` rowVaries, kVaries,
    kWordVariesCells): [varies] App › 1.2 › Chip › Selected with every cell Tint has no mark; Fill clicked with the bar on Playful marks
    the row on Premium too, passive (a span, `.rvaries`), its tooltip naming the options and both values in the row's words; 7.4 › The
    quiz promise's Says, the same for Expert and Fun and differing only between EN and PT, is marked on neither language; its Fun line
    typed differently (real keys, the bar on Fun) marks it on Expert too, the tooltip naming both audiences' words; 7.3 › At most a tour
    with every visit length 3 has no mark, → on Quick (a real key) marks it, ← back clears it; The pace marks itself from its path, The
    ratio passes its 6 paths (one mark each); merge P3.5b8b, the mark never makes a row taller (call 47; `editor/kit.js` kVariesPlace,
    kWordMarks, rowWarn): [height] after a real key marks 7.3 › At most a tour on Quick, on every tab at level 9 every row and table row
    that shows the mark is as tall as with every mark hidden and no row moves; no mark covers its label's words or chips, its ▶ or the
    control; Accent's mark sits after its words, At most a tour's at the edge before its slider, Roundness's after its words (its P hidden); the quiz promise's
    Says has its mark in the row's label cell, on the line of "Says", the box's top unchanged; [warn] the ratio's App · At the start
    emptied on the bar's options gives the ratio's row one ⚠, the cell's; [cost] on every tab (level 9) the mark's own time inside the draw is
    at most 10 % of it (or 2 ms) and its placing pass at most 10 % (or 5 ms), each tab's draw printed. `MUTATE=1` (the mark ignoring the
    cells and a word counting its languages; no placing pass; the row-level ⚠ from a table's first path; or one of them,
    `MUTATE=varies|height|warn`) turns [varies], [height] and [warn] red.
    `tests/test11v.js` (about 1.5 min): merge P4.0, the effects foundation (`core/effects.js`, `editor/looks.js`, `tools/effects_check.js`)
    and call 49's ride-alongs: [resolve] a use's values from its look and the intensity (Strong scales a wall use's strength knob, never a
    card use's); over every look x level x Fades / Cuts x floor (2400 cases) the gate is never louder than its floor nor than the level
    before; Reduced gives Rise no travel and the fade's duration (Cuts: 0); a real click on the preview bar's Phone motion puts every
    entrance on the card in its Reduced form and stills the wall's pin, and back; [library] Library › 5.2 › Looks by kind by real clicks:
    15 kinds counted, Birds over the roofs used by 1, its How many typed (a real key) reaches the look and the wall's use, one Undo puts
    both back, a kind homed elsewhere links to 4.4, a use's Go to opens Places › The wall; [build] the effects check passes on the tree,
    fails a copy where Rise lacks Calm (named) and a wall over its budget; [less] "Tap here." in each Show less look and a long tip: the
    control at the end of the last line, smaller than the words, 4.5:1 or more, a real tap on each word's middle never opens the Tips
    levels, a real tap on the control does; a tip the visitor asked for shows none (On help the visitor asked for: Off), and does when On;
    [p] the tag is P with its tooltip; Roundness hides its P, "varies" after its words; Glass keeps both; no row needs the dot. `MUTATE=1`
    (the gate ignoring the level and the floor; the resolver reading copies taken at load; the check not asking for Calm; Show less's
    old 44 x 44 tap area; P never hiding; or one of them, `MUTATE=resolve|library|build|less|p`) turns every section red.
    `tests/test11w.js` (about 30 s): merge P4.1, W's world on the effects foundation (`world/geometry.js`, `world/places.js`,
    `world/world.js`, `world/wall-life.js`, `world/on-tap.js`, `editor/world-rows.js`), on the Lisbon 1755 wall: [draw] every shown
    place's point and region looks come through `effectResolve` in one frame; the wall ink on the Twin-tower church's outline and its
    point drawn; the outline's own pick of the quiet look takes the ink off, its pick back puts it back; the ink the same in light and
    dark, the label chip following the theme; under Reduced every point and region look in its quieter form; [life] the uses play
    (birds, guest, curtain, the night facade); never more loops at once than the policy (3, then 1 with a use waiting); Reduced and Calm
    still every loop, Reduced shows the night facade at once, Calm keeps it; [tap] a real click on the Twin-tower church opens On tap in
    its look (Immersive: the picture, Story, Tour, Ask); a real click on Story opens the card at its opening stop; a drag opens nothing;
    a click on the empty wall closes it; the Arched gate shows a chip and a capsule; a pulse becomes its ring under Reduced; [labels]
    every row of the world's parts (2.4, 2.2, 3.1, 3.3.3, 3.3.5, 1.3) and of Library 5.2's Wall Life looks has a word label, and the
    forms read in words; [regress] the World Lab's regress checks for these parts, ported (the wall to the phone and back, corner
    smoothing, the wall ink in both modes, brackets and spotlight looks, five point looks and the Glass chip default, every level's point
    pick, the badge marks per condition, the fallback to the wall's default region look, the six Wall Life templates, the shutters on
    focus). `MUTATE=1` (a place's look read straight; the director ignoring the policy; Story opening nothing; a knob's label its code
    name; no corner smoothing and the inverse projection off; or one of them, `MUTATE=draw|life|tap|labels|regress`) turns every section red.
    `tests/test11x.js` (about 55 s): merge P4.2, the panorama the Lab opens on, Main AR, the camera, B's markers, Explore and Coming soon
    (`screen/main.js`, `world/pointing.js`, `world/camera.js`, `world/markers.js`, `screen/explore.js`, `card/states.js`): [open] the Lab
    opens on the Lisbon 1755 panorama, screen `main` (no `card`); the Ribeira Palace is the point with B's card on it; a real click on its
    point opens On tap and on Story the card at Half; the Wall switch goes panorama › Ribeira › Belém › panorama; [chrome] the search, the
    bar (Explore, the ✦ in its middle slot, Settings) and the pointers in Premium and Playful, light and dark; by real clicks the search
    finds a place (camera turned, On tap open) and hands a question to Ask about the view; the filter's chips dim the others and the
    pointers follow; the bar's Explore and Settings; the zoom buttons; turned away, the hint and the mini-map, a tap on the map turns back;
    a pointer turns the camera to its place; [camera] a side view turns the picture and moves the points; a lifted On-tap part (Floating
    panels) moves apart from its place with the needle between, a flat one does not; a real click from the side hits its place; [markers]
    B's two markers drawn by the point looks through the resolver, a level's pick changes the drawing, Locate's found ring plays (blinks
    under Reduced); [explore] without the camera Explore is home (Places, Tours, no Games or Moments, no Ask row), its search filters, a
    Places row opens the card at Full, a Tours row with the tour playing, closing goes back to Explore; [soon] a place not ready shows its
    badge, a real click opens its card's Coming soon state, Back to the wall closes it; [regress] W's checks for the screens and the camera
    (unproject inverts the projection from the side, the needle on its marker, pointing off / best / all, a bar of one button hidden, the
    hint only when away). `MUTATE=1` (Story at Peek; no bar buttons; the camera ignoring its pose; a marker's look read straight; the camera
    always on; Coming soon opening nothing; the inverse projection off; or one of them, `MUTATE=open|chrome|camera|markers|explore|soon|regress`)
    turns every section red. The bar's You opens You (call 55 a); the preview bar is docked above the phone (call 55 d).
    `tests/test11y.js` (about 100 s): merge P4.3, Start, Onboarding's Choose merged with the first pages, Settings and You, the album, the
    wall's labels, Explore (`screen/start.js`, `screen/choose.js`, `phone/settings.js`, `screen/you.js`, `screen/album.js`,
    `world/labels.js`, `screen/explore.js`): [start] "Start the app" shows Start, a real click on Start hands over to Hello; [onboard] the
    first pages are one set (Hello, Choose, the camera, the wall), real clicks on Choose set the style, the audience, the visit length and
    an interest, the scope bar shows them, Let's go answers Who's exploring; One question per page splits Choose and Who's exploring alone is
    the first card's own screen; [you] the bar is Explore · ✦ · You, You opens, its Settings row opens W's areas with The guide among them,
    On tap's Save lands in Saved and its row turns the phone to the place with its tap; [album] in Playful a real click on Story counts the
    place found and shows the sticker, the album and the card's Collect show the same count, Collect opens the album, in Premium no album;
    [labels] across the panorama (phone upright and turned, the four looks) no two labels overlap and none is cut at the screen's edge, with
    Displacement Off some overlap, labelsPlace separates two labels on one spot; [explore] Explore lists every place with Coming soon on the
    not-ready ones, a real click opens a soon state or a card; [regress] W's checks (Skip on Choose keeps the defaults and the camera's
    request still comes, On the wall Off hides its area, the visitor's mini-map Off / Always, Names on the wall Off, Forget clears Saved and
    the finds). `MUTATE=1` or one of `start|onboard|you|album|labels|explore|regress` (Start keeping the visitor; Choose out of the run; the
    bar's You going nowhere; a card's opening finding nothing; the labels where their looks put them; Explore with only the places with a
    card; the visitor's preferences ignored) turns its section red; run them one at a time (together, the first stops the run).
    `tests/test11z.js` (about 65 s): merge P5.0, Compare and the gallery, On tap's media buttons, call 57's ride-alongs (`media/compare.js`,
    `media/gallery.js`, `world/on-tap.js`, `screen/start.js`, `phone/settings.js`, `phone/feedback.js`, `editor/tree.js`): [compare] the wipe's
    rule holds 0.02-0.98, a real drag moves the wipe inline (the card's Before and After block) and full screen (its ⤢) with both sources (Two
    pictures, The tiles on the wall), stopping at 0.02 and 0.98, Then's box as wide as the wipe, no clip-path, B's .ba gone; [gallery] the card's
    Gallery opens as a Peek strip, One at a time pages by a real swipe and a tap opens the viewer there, the viewer pages by a swipe; [ontap] On
    tap shows Then & now and Gallery as round buttons in the look's one row with Story, Tour, Ask and Save (call 60 a), a real click on each
    opens its full-screen host and its close goes back to the wall, a place without the block shows no button, Off hides one; [start] a first run shows Start's button, a later launch a loading screen that hands
    over by itself; [sound] Settings › Sound and motion's Sounds and Vibration each silence only their channel of feedback(), each shown while
    App › 1.4 uses it; [onb] the first pages' foldout on App › 1.3 › Onboarding, 7.4 only its link. `MUTATE=1` or one of
    `compare|gallery|ontap|start|sound|onb` (the wipe unclamped; a swipe never turning; no media row; Start always with its button; the switches
    ignored; the first pages back on 7.4) turns its section red.
    `tests/test12a.js` (about 3 min; WebGL by SwiftShader, three.js 0.160.0 from jsdelivr): merge P5.1, 3D and 360, On tap's one row, the Locate
    pin under a full-screen medium (`media/stage.js`, `media/model.js`, `media/panorama.js`, `world/on-tap.js`, `card/peek.js`): [3d] the card's
    3D Model block, its full screen and the model on the wall at the Ribeira Palace each draw the one model, parsed once; an edit of Start
    yaw by its own field on Places › 3.3.4 reaches all three; a real drag on the wall's model turns it yaw only (the wall does not pan) and the
    card shows the same yaw; [rise] the showcase's The lost building rises grows its drawn pixels over the clip, Stands shows at once, Calm
    fades and Reduce Motion shows it at once (the gate); [360] a real drag turns the panorama, inline across and full screen both ways;
    [ontap] 3D and 360 are round buttons in the one row, a real click on each opens its full-screen host, the close goes back to the wall,
    3D Off hides it; [locate] the Locate pin shows at Half and hides under Compare, the viewer, 3D and 360 full screen, back on their close.
    `MUTATE=1` or one of `3d|rise|360|ontap|locate` (the wall's own copy of the configuration; the gate ignored; a drag that never turns the
    panorama; no 3D and 360 buttons; the pin over the full screen) turns its section red.
    `tests/test12b.js` (about 2.5 min; WebGL by SwiftShader): merge P5.3, the Media Library v0, On tap's second row, the gallery's focus
    point (`core/media.js`, `media/library.js`, `tools/media_check.js`, `world/on-tap.js`, `world/labels.js`, `world/pointing.js`,
    `media/gallery.js`): [records] every use names a record by `media:<id>` and it resolves, no module reads a file name (no `IMG` / `ASSETS`,
    no `assets/` path outside the records and the look assets), every picture the card draws is a record's file; [label] every
    reconstruction on the card shows its Reconstruction label in Premium and Playful, light and dark, on top and 44 px to tap, none on a
    record that is no reconstruction; a real tap opens How we know (How sure on demand, Close); the wall's model shows its own and the
    labels and edge pointers keep clear of it; [ready] the media check warns in the Lab and fails a published build, naming the record;
    every record approved, it passes; Library › 5.1's Ready for visitors line, a real click on Review › Approved and its Undo; 5.5's pack
    meter; [still] a moving record without a still fails the published build and shows on the line; [ontap] 8 buttons wrap, Story, Tour,
    Ask and Save on top, the media below, each inside the phone and 44 px, no sideways scroll; 5 keep one row; [focus] a real click on
    the picture on 3.3.4 sets its focus point, One at a time crops the portrait print with that point in view. `MUTATE=1` or one of
    `records|label|ready|still|ontap|focus` (a block names a file; the label pass never runs; the check ignores the review; the check
    ignores the still; the rows never wrap; the crop ignores the focus) turns its section red.
    `tests/test12j.js` (about 6 min): merge P6.6, closing P6: every kind's parts in the reach table and the whole demo card in the
    matrix, with call 81's small fixes, by real input on the demo card, the Ribeira's card and the Editor's own controls
    (`tools/block_check.js`, `src/blocks/registry.js`, `core/media.js`, `media/library.js`, `card/blocks.js`, `editor/marker-tab.js`):
    [reach] the build's [reach] on the tree (27 kinds complete) and on copies of the table with one part missing (each fails, named);
    each kind's 4.3 foldout opened by a real click draws its options' rows and its Label; [matrix] the demo card in the four looks at
    text M and L, PT and EN, re-themed in one page: every block drawn, no two blocks overlapping, nothing past the card's edges but a
    bleed, no text clipped by its own box, none under 13 px; each ▶ of each kind's 4.3 rows (a real click) rings its part in view;
    [ar] Place In AR's frame and the 3D frame show the model's still (its record's), a real pick of another Still on 5.1 reaches Place
    In AR; [credit] the record's credit in PT and EN under the gallery and Before and After, in How we know (a real tap), 5.1's
    Credit typed reaches the phone; [compares] a Compare Points block added by a real click, its Compares row on 3.3.7 (a real pick)
    changes the place the phone compares. `MUTATE=1` or one of `reach|matrix|ar|credit|compares` turns its section red.
    `tests/test12i.js` (about 2 min): merge P6.5, the Media, Guides and AR blocks designed anew on one media frame and the old core
    reds' real bugs, by real input on the demo card, the Ribeira's card and the Editor's own controls (`components/media.js`,
    `media/gallery.js`, `media/compare.js`, `media/model.js`, `media/panorama.js`, `card/elements.js`, `card/blocks.js`,
    `editor/marker-tab.js`, `media/library.js`, `components/talk.css`, `guide/tour.js`): [gallery] the shared Full screen on each frame,
    the picture in view's caption and credit (its record's) following a real scroll, the viewer saying them; [ba] the shared control and
    its Then picture's caption; [video] its tag, the main Play at its middle, its caption, the drift at rest (none under Reduce Motion,
    none with At rest Still by a real click); [model] its tag, the shared control, the label clear of the tag; [pano] its tag, no Play,
    the card's width, its sweep at rest (Still holds it); [rest] Video and 360 differ at rest, measured; [audio] the cover with the same
    Play, a real tap plays, Cover None; [main] Place In AR's main Button equal to Actions' in the four looks, no `.arfocal`, the reuse
    ratchet at 0; [wrap] "Pouco útil" and the pill's minutes on one line (PT, text L); [compare] the names are places.js's, a rename
    reaches the block; [story] Continue reading only after a real half read; [editor] each media block's media in its 3.3.7 foldout,
    3.3.4's links, a real cover click, 5.1's Caption typed reaches the phone. `MUTATE=1` or one of
    `gallery|ba|video|model|pano|rest|audio|main|wrap|compare|story|editor` turns its section red.
    `tests/test12h.js` (about 1 min): merge P6.4, the Play and Community blocks designed anew, the Editor's in-place leftovers and the
    wall's 3D under the card, by real input on the demo card, the card on the wall and the Editor's own controls (`card/blocks.js`,
    `components/lists.js` Stamp, `components/type.js` Question, `components/registry.js` thumb icons, `screen/album.js`,
    `audiences/lenses.js`, `editor/app-tab.js`, `guide/tour.js`, `media/model.js`, `tools/inplace_check.js`): [kc] one Progress segment
    per question, a real answer's ✓ / ✗ and its line, Next lights the next; [poll] a real vote turns the answers into bars as wide as
    their percents, the vote chosen with its ✓, the votes line; [collect] no own picture (the Stamp), a real Add turns the stamp and the
    button, Open the album opens it; [feedback] the set's thumb icons, no emoji, a real tap and its thank-you line; [question] one
    Question role and one chosen ring across the four; [inplace] a block's Topics row (a real click) reaches the phone's See it as, 3.3.10
    links it, the check fails a slot table on a copy; [settings] 7.1's Visitor may change it (real clicks) takes the voice off the phone's
    Settings and back, 1.3 Settings shows it read only; [stage] the card at Half covers the wall's 3D at every point of the hero's top
    band. `MUTATE=1` or one of `kc|poll|collect|feedback|question|inplace|settings|stage` turns its section red.
    `tests/test12g.js` (about 4 min): merge P6.3, the Stories, Visit and Navigation blocks designed anew, the vocabularies' loose ends
    (call 75 a, b) and the Editor edited in place (call 75 d), by real input on the demo card and the Editor's own controls (`card/blocks.js`,
    `card/hero.js`, `card/contents.js`, `components/lists.js`, `components/talk.js`, `world/places.js`, `world/world.js`, `editor/*`,
    `tools/inplace_check.js`): [timeline] Rail of pictures, the dates' numerals, the snap, a real swipe moves the lit dot; [dialogue] Bubble
    and Chip components, the visitor's bubble hugging its words in the accent; [map] the place in words, never coordinates; [related] PT
    names, each place's 2.1 symbol and category word, the snap; [info] one column of values, See more / See less by a real tap, the trace
    after a redraw; [sources] a real tap marks a footnote chosen and says what it gave; [contents] List rows that jump by a real tap; [badge]
    a step's Colour (a real pick) reaches the marker's disc and Status's badge, every symbol 4.5:1 on its disc in the four looks; [status]
    the place's own condition; [header] the 2.1 symbol and words, a real edit of 2.1 reaches it; [lost] Lost's own faint, broken ring;
    [inplace] the check on the tree and on a copy, no tables on 2.1 / 2.4 / 3.3.7 / 8.1, 4.3's Section row moves a block and 4.2 links it;
    [embed] Ends with and the embedded quiz's words typed in 3.3.7 reach the phone. `MUTATE=1` or one of `timeline|dialogue|map|related|
    info|sources|contents|badge|status|header|lost|inplace|embed` turns its section red.
    `tests/test12f.js` (about 2.5 min): merge P6.2v (call 72), the wall's vocabularies, by real input on the Editor's own controls
    (`world/places.js`, `world/world.js`, `card/blocks.js`, `editor/world-rows.js`, `world/on-tap.js`, `screen/explore.js`, `screen/main.js`,
    `tools/vocab_check.js`): [one] a category's symbol (its select) and words (typed) on 2.1 reach the wall's marker, On tap, the filter
    chip, Explore and Quick Facts; Lost's outline, badge and words on 2.4 reach the marker's ring and badge, Status, Compare and the guide's
    words; Used by links to each user and each links back (real clicks); [badge] five steps, five symbols, one disc colour, + Add a step
    read by the badge, the Scale and the Ring, one Undo; [card] As on the markers by default (badge, dotted or full line, word, year;
    Compare a row per place), PT at text L in the four looks (inside, unclipped, the badge 4.5:1), Scale and Ring by their controls; [copy]
    the lists' check on the tree and on copies (own words, a colour, a key mapping fail, named; a pick passes); [facts] Category and level
    (EN, PT, its symbol), Related's three sources from the wall's places. `MUTATE=1` or one of `one|badge|card|copy|facts` turns its
    section red.
    `tests/test12e.js` (about 3 min): merge P6.2, the About blocks designed anew, on the real card and the demo card by real input
    (`card/blocks.js`, `card/hero.js`, `card/elements.js`, `card/demo-card.js`, `phone/shell.js`, `components/type.js`,
    `tools/block_check.js`): [ratchet] Actions, Inline and Story at 0 literals and 0 re-implemented parts; [header] the title on the hero
    size (Large) and the display size (Regular, its control), the eyebrow's digits on the numerals face, the drift playing with motion on
    and still under Calm and Reduce Motion, a real wheel lifting the words away (never under Reduce Motion nor with Scroll depth Off, its
    control), no empty item under the demo card's Header; [inline] the Fun Fact's cue (icon and hint, 4.5:1 on its plate), the back on its
    own plate, a real click turning it by scale X (no 3D, the faces swapped at the middle, aria-pressed) and back, Cross-fade (its control
    on the Flip Card style) and Reduce Motion fading it; [story] one row, the Button "Continue reading · N min left" (EN, PT) with no Open
    Row, a real click opening the story, "beira-rio" on one line in the four looks, Continue reading Off bringing the Open Row back;
    [facts] Rows in PT at text L in the four looks, every value on one line, the values' ends and the labels' starts lined up, Grid by its
    control; [actions] one main button across the block, the quiet ones side by side and each on one line, EN and PT at text L in the four
    looks, Circles on the Icon button; [names] no English place name on PT (Compare's two looks, Related's two looks, Neighbours, the
    Compare page), Compare in Playful dark at full strength once its entrance has played. `MUTATE=1` or one of
    `header|inline|story|facts|actions|names` (the drift ignores its look's form; the turn never scales; the Story keeps its Open Row;
    Rows drawn as the old grid; the actions stacked; the places' PT names in English) turns each section red.
    `tests/test12d.js` (about 2 min): merge P6.1, the blocks' shared rules on the demo card by real input (`blocks/registry.js`,
    `card/blocks.js`, `card/controls.js`, `card/pages.js`, `media/gallery.js`, `phone/shell.js`, `world/world.js`, `tools/block_check.js`):
    [names] no key and no Editor name on the phone, EN and PT (Up next, a page's top bar after a real click, its chips, Contents' rows);
    [label] the label row's Auto / None / Own words by their controls; [openrow] each kind's Open Row words (the Story's read with Continue
    reading Off: with it On the Story shows its Continue reading Button instead, test12e), 44 pt, the arrow its own element still under
    Reduce Motion, the Gallery's opens it; [strip] a real wheel snaps the Timeline's strip to the inset, the Gallery's
    dots follow; [chosen] Poll, Feedback (thumbs and stars), See more / See less, Collect leave their state, one question role; [scale]
    the step bar (Lost 5, Damaged 3) and the marker's outline from the same steps; [audio] the empty bar's own track, 3:1 against the fill
    in the four looks, Play grows it; [nest] (call 68) a tap in the Story's embedded quiz never opens the Story, its Open Row does (Continue reading Off); the
    build's [nest] on copies. `MUTATE=1` or one of `names|label|openrow|strip|chosen|scale|audio|nest` turns each section red.
    `tests/test12c.js` (about 3 min; WebGL by SwiftShader): merge P6.0, round 23's High items on the demo card, by real input, and the P6
    row's build checks (`card/blocks.js`, `card/elements.js`, `world/wall.js`, `core/theme.js`'s `tapMoved`, `tools/block_check.js`,
    `src/blocks/registry.js`): [tap] the gesture kinds open from their Open Row only, a press under the tap slop turns nothing, a real drag
    turns the 3D preview and opens nothing; [hotspot] a pin's tap shows its note and marks it chosen, the card stays (with Tap = Open its
    page too, by its control), a second tap closes it; every pin 48 pt and 4.5:1 in light and dark, Plate and Section colour; [audio] the
    bar and the captions span the player, the speed is a chip, the chapters 48 pt rows that do not touch, Play plays and the speed steps,
    nothing overflows at PT and text L; [quiz] a wrong answer's ✗ and the right one's ✓, the line "Actually… why", Next question to 2 of 3,
    "Correct!"; [locator] each mark at its place on the wall (1 px), This place on the lit mark, You are here at the camera's place and
    following it, gone without the camera; [status] the scale by default (Lost marked, no percentage), the Ring (by its control) empty for
    Lost and full for Intact, Compare's caption per point in both looks; [literal] the tree passes, a written position in the Wall Locator
    and a px in Status's CSS fail, named; [reach] a kind missing from the table and an entry with no value fail, named; [reuse] (call 65) the
    tree passes, Status drawing its own button fails (allowed 0), Actions one past its ratchet fails; App › 1.2 › Components › Choice's
    Used by N blocks equals the blocks drawing it on the card, a real click on a link opens its foldout on 4.3. `MUTATE=1` or one of
    `tap|hotspot|audio|quiz|locator|status|literal|reach|reuse` (the gesture kinds open from the whole preview; a pin's tap shows nothing; the
    player in one row; the quiz with no line and one question; the marks at written places; the ring counts the damage; the literal
    patterns ignored; the reach check ignored; the reuse patterns ignored and no block counted as a user) turns its section red.
    `tests/bar.js` (a helper, no checks): the one place the tests drive the Editor's scope bar (`#pbar`) by real clicks: `bar(p, k, v)`
    (`k` a dimension, or `settings`, `fill`, `other` for the bar's three rows),
    `barSel`, `barGroup` (a tab's options, pressed, disabled, its default, its follow tag), `barPressed`, `barDefaults`,
    `barLine` (the hold's line), `barBack` (every dimension back on its default, real clicks on the marked options). The 19 files that click the bar
    (reachcard, test8f, 8l, 8z, 10h, 10j, 10k, 10m, 10s, 10u, 10v, 10w, 10z, 11a, 11b, 11e, 11f, 11i, 11j) go through it, so a change of
    the bar changes this file.
    `tests/test11g.js` (about 20 s): call 27, where the mascot waits while the words scroll, on a 390 x 712 phone: [azu-place] A, a real tap on Next: while the card scrolls the mascot's place and laid-out box hold, it moves at most once after landing and rests over no told word; the row's default and a real click on it; B, with no free room beside the told words, it parks in the foot band standing behind the ✦ (its column over the ✦'s), no layer drawn over it, over no word seen. MUTATE=1 (the per-frame placement back) turns A red.
  - *The component registry, merge P3.2* (`components/registry`, `buttons`, `chips`, `controls`, `lists`, `surfaces`, `messages`, `talk`,
    `type`, `card`, `editor/app-tab`'s Components, `core/theme`'s D2-D9 and card metrics): `tests/test10v.js` [registry] the 27 components
    (P3.2's 20 and P3.3a's card parts, which have no app option: their home is the Detail Card) with their Unity homes, defaults and kit
    sections; [editor] every value of every option clicked in App › Design system › Components (path, one Undo
    step, the kit page at the part, the class, a different drawing, a ▸ demo) and Undo; [kit] the parts by real clicks and drags; [sizes]
    the buttons 40 / 48 / 56, icon buttons 36 / 44 / 52 in 48, the switch 52 x 32 / 24, the slider's knob 28, the chip 32 in 48, the tail
    12, rows 56 / 72, the grabber 36 x 5, the dot 8, the bar 6, the dialog over the sheet; [theme] the look's picks and Playful's frames
    served. `MUTATE=1` drops the option classes, widens the switch to 51 px and unlays Playful's frames: [editor], [sizes] and [theme] turn
    red. `tests/test10w.js`, the reach test's first half: [list] every component in the test and every component class registered;
    [reach] every colour, font size, corner and padding a resolved token in the four profiles (real clicks on the scope bar); [follows]
    each component changes with the mode and the look; [text] Text L x 1.2 on every text; [static] no literal in `components/*.css`.
    `MUTATE=1` (a literal chip ground and button radius, the tile off the kit page) turns [list], [reach], [follows] and [static] red.
    `tests/test10g.js` [D2-D9] and [card] pin call 15's sizes, the Lab-only layers, the four awaiting sizes and decision 1's winners.
  - *The motion service, merge P2.3b* (`services/motion`, `core/theme`, `core/profile`, `phone/preview-bar`, `editor/app-tab`,
    `editor/kit`, every module that moves): `tests/test10r.js` (Node, no browser): [rule] `reduceMotionFor` over the level (follow, calm,
    reduced) x the visitor (phone, reduced) x the phone (on, off), its why; [kinds] every kind at Follow, Calm, Reduced (Fades and Cuts):
    Calm stops only the ambient loops, a video and a 3D spin, Reduced fades or cuts a transition, an entrance, a travel and a flash, the
    gate only ever quieter, the six kinds P4.0 reads, an unknown kind an error; [asked] every `motionOf("<kind>")` in `src/` in the table,
    no `reduceMotion()` call outside the service; [tokens] the Reduced option's 0.2 s fade and its cut set at 0 s, the fade token, Calm,
    `profileResolve`'s `{reduce, calm, why}`, `motionEase`. `MUTATE=1`: [rule], [kinds] turn red. `tests/test10s.js` (the motion's reach
    test, by real clicks): [levels] Motion level › Calm (no infinite animation on the phone, the page opening still zooms), › Reduced (the
    tokens at 0.2 s; the page opening, a tour step with the dock and the mascot hold only finite opacity animations of at most 0.2 s; the
    sheet's stop jumps), each one Undo step and Undo back; [cuts] Under Reduce Motion › Cuts: its ▸ opens the Story's page under Reduced
    with no animation, the tokens at 0 s, Undo; [phone] the preview bar's Phone motion with the visitor's pick The phone's ("the phone",
    the scope bar says it, no Undo step); [bar] the scope bar's Motion › Reduced ("the visitor"), › Phone: moving again.
    `MUTATE=1`: [levels], [phone], [cuts] turn red.
  - *The guide's palettes onto the theme, merge P3.1* (`guide/*.css`, `guidance/present.css`, `world/camera-ask.css`, `world/guide-button.css`,
    `agent/agent.css`, `guide/dock.js`, `guide/panel-look.js`): `tests/test10t.js` (Node, no browser) scans the guide's 27 files: [palettes]
    no palette of its own declared or read (the dock's `--ink`…, `--bt-*`, `--tl*`, `--sk*`, `--hl*`); [literals] no colour literal outside
    their `LAB ONLY` regions (read from the region-stripped text: the regions are the one list) and the guide's share of the ratchet 0; [roles] every `--ts-*` read exists in the table, every other `var()` a named non-colour slot;
    [darks] no visitor file keeps B's old dark grounds (I12); [glass] every blur the app glass's, tagged for Unity's camera-blur shader.
    `MUTATE=1` turns each red. `tests/test10u.js` (the guide's reach, real clicks on the scope bar): [reach] every colour the dock (four
    Looks, Mini and Open), the teleprompter, the ✦'s menu and the tour's end paint, in Premium and Playful x light and dark, is a resolved
    theme value; [follows] each part changes with the mode and with the look; [glass] call 15 C10: Playful's own glass shows under Glass
    Solid (cream / navy, no blur), and Premium's Glass › Solid (a real click, one Undo step) keeps Premium's colour with the blur at 0.
    `MUTATE=1` (a literal on Ink glass, Solid's old tint) turns [reach] and [glass] red.
  - *The theme on Unity's tokens, merge P1b.1* (`core/theme`, `editor/app-tab`, `phone/redraw`, `phone/settings`, `guide/panel-look`):
    `tests/test10g.js` (Node, no browser) checks [unity] every token of `D.theme` not flagged proposed equal to `Theme.default.uss` in light
    and dark, the four font tokens and the Default Mode; [count] none missing, none extra without the flag; [accents] the four accent
    options equal the asset's knobs; [proposed] every proposed token absent from the `.uss` and every proposed option from the asset;
    [contrast] Premium and Playful x light and dark x five accents, 1,160 pairs composed in linear light (body 7:1, other text 4.5:1, the
    hero's words over its scrim over white 7:1, the app glass's words over white and black 4.5:1); [resolve] the look's picks over the
    wall's. `MUTATE=1` puts heritage's dark accent back to the old blue, greys ink-2, flags a Unity token proposed and drops one: [unity],
    [count], [accents], [proposed] and [contrast] turn red. `tests/test10h.js` checks by real clicks [mode] Settings › Dark and the preview
    bar's ☾ swap the phone's one mode class (Unity's dark ground and ink, no Undo step), the App tab's Default mode = Dark darkens a visitor
    on Follow the phone (one step, undone); [one] no `dark` class or `.dark` rule left, no `P.dark`, no card mode, accent or roundness, no
    style but the theme's setting a token, every Editor preview marked in the phone's mode; [look] App › Look = Playful: its class, its
    picks, Fredoka titles and the cobalt accent on the phone, Undo and Redo; [accent] App › Accent = Garden on the Story block's Open Row,
    undone; [knobs] Roundness, Density and Glass on the card's pictures, Explore's gaps and the wall's Explore button. `MUTATE=1` keeps the
    mode light, ignores the wall's picks and adds a module's own `.dark` rule: every check group turns red.
  - *Every Editor row's demo, guidance round 10* (`editor/demo`, the rows' modules: `editor/card-tab`, `card/controls`, `card/blocks`,
    `card/pages`, `card/states`, `card/hints`, `editor/texts`, `editor/components`, `editor/marker-tab`, `mascot/azu2d`, `guidance/editor`):
    `tests/test9n.js` checks that the self-test's NO DEMO check walks every tab and finds no row without a demo but its named exemptions
    (each with its reason); a row's demo taken away in the page (Card Controls, a block's option, Guide › Preview & Test, a marker's
    block) or a row added with none (Detail Card, Specific Marker) is reported NO DEMO with its tab; a sample of each kind of row, two or
    more a section, by real clicks (a change and a press on the label ▸): the phone in that row's view and state, the part ringed (a
    type row, a colour row and its Open Row in view, a motion played once, a block's option with the block in view, a page option, a
    section, Card Controls, the loader after its wait, the Guide's simulator rows, a marker's block, Solemn point, Page of); the demo
    starting within one frame of the change and ringing 60 ms later, or right after the browser paints the change when that takes
    longer (the redrawn Editor's frame); Show each row's demo = Off. `MUTATE=1 node tests/test9n.js` drops
    the Specific Marker tab from the NO DEMO check: the checks named [every tab] turn red.
- **The live voice by hand:** with the keys on this computer, open the page over `python tools/serve.py` or from its file (not `#probe`), and ask
  (Ask the mascot › Voice of the answers: the voice's own by default, the set's provider and voices); it spends a few hundred characters an
  answer. A line the set lacks takes it too (A line with no recording = The voice). The published Lab holds no key: there the phone's voice
  speaks, and Speaking now says "no live voice in the published Lab".
- **The voice** (`services/voice.js`, `VOICE_MAP.md`): one service for every speaker. The author's choice is Guide › 1 · The mascot › Voice
  (`D.guide.voice`: the set, or the phone's voice; Speeds and Speed; A line with no recording; Voice of the answers); the visitor's is
  Settings › The guide (`P.guide`: only the sets covering every line, and the phone's voice). Coverage lists every line the guide can say,
  its owner, and what a set lacks; render it with `../voicebench` (`node export_script.js`, then `render.py` for each Azure set, then one
  `pack.py azure-ryan-duarte azure-sonia-raquel`). `tools/serve.py` answers Range requests, so a recorded line seeks its clip over the
  local server as on the published host.
- **Keys:** the local Lab's live agent and live voice read `keys.local.js`, which `python keys_local.py` writes from the workspace's
  `.secrets/keys.env` (git ignores both; the keys only, never a voice id: the voices come from the set or Voice of the answers); `python keys_local.py --check` asks each service whether its key works. The headless
  checks (`#probe`) never load it; `#probe-live` does. See `../../__Services_And_Keys.md`.
- **The audit** that shaped the card's merged options: `AUDIT_DECISIONS.md` and `audit/` (one report per area).
- A change: make it in the feature's own place (`PROTOTYPE_STRUCTURE.md`, "Where a change goes"), rebuild, run the self-test
  and `node run_tests.js`, look at a capture, then fold the decision into `_3.3`.
