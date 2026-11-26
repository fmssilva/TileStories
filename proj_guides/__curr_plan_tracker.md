# Plan tracker: Lab round P9.3 (Make media v0 and the hero hosts; calls 114, 115; study `_4.4` §9)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P9.3". HEAD 8ff1453 briefs it. Study `_4.4_Content_Generation_Study.md`.
Scratch: `...scratchpad\p93\`. One heavy run at a time ACROSS TWO AGENTS (the `HEAVY_RUNNING` lock file, free memory > 3 GB,
CPU < 40 %, no stray test process). No git writes. 8642 stays up; 8644 "before" copy stopped by its port's pid. Never write in
`_4.2_TileStories_Lab/hero/` (the asset maker's): read it, wire H2 / H3 only when their `READY.json` exists. No paid generation.

## Where it lives
- `core/media.js` (pure, Node-tested; Unity `MediaRecord`, `MediaReadyRule`, `MediaQuoteRule`, `MediaLadderRule`): kinds video,
  layers, sprite, text; fields role, files, format, fits, make, inputRights, fallback; `mediaAi` derived from `make`;
  `mediaLabel` + "animated-ai"; `mediaProblems` + 4 checks; `MEDIA_PRICES` (dated), `mediaQuote`; `mediaRung` (the ladder);
  `MEDIA_MAKE` (each Make media kind's declarations).
- `media/make.js` + `make.css` (new; Unity `MediaMakeWindow`, `MediaJob`): + Make media (3.3.4) and Make media for this use (3.3.5),
  one foldout of §4.2's steps, the quote line, Generate writes the job card (copy / download), Add the files (Draft takes), Review on
  the wall (takes side by side on the region, the code twin toggle, the QA chips, Approve), 5.1's Review queue and chips, 5.7
  Authoring v0 (providers, defaults, caps and spend, the style guide, prompt templates). `D.authoring` (account-wide, E6).
- `world/wall-hosts.js` (new; each host names its Unity path): Living panel (`part:"video"`, stacked-alpha MP4 through the stage's
  WebGL into the wall canvas: feather, grout re-laid, palette LUT, frame 0 crossfaded; Unity VideoPlayer -> RT -> Shader Graph), Depth
  layers (`part:"layers"`, each layer at its cm through the camera's projection; Unity quads at z), a sound on a region (`part:"sound"`,
  HRTF PannerNode; Unity AudioSource + Steam Audio), the agent's sprite sheet, H1's flow-map look (`part:"flow"`, Unity Shader Graph
  flow map). The ladder file -> code twin -> still, one line saying which rung plays and why.
- `media/model.js`: the wall slot takes a record and a clip (Unity glTFast + Animation). `world/wall-scene.js`: the fall track's choice
  (code / the video / the GLB).
- Fixtures (`assets/fixtures/`, committed, small): a 2 s stacked-alpha MP4, two PNG layers, a 3-frame sprite sheet, the arch with a clip.

## Steps
- [x] A  the record shape and the label rule (core/media.js, library.js readers, STATE_MAP) + Node test (test12s [rules], MUTATE)
- [x] C  the four hosts with fixtures + the ladder; H1 flow look
- [x] B  Make media in place, the job card, Add the files, Review on the wall, the Review queue, Authoring v0
- [x] D  H2 / H3 wired if READY (else Draft with fixtures); each record
- [x] E  the ✦ label over the palace marker after a tour stops
- [x] F  console scenes mm_make, mm_review, mm_video, mm_layers, mm_glb, mm_sound; test12s (feature file, MUTATE); prints
- [x] runs alone twice: test12s, test12q, test12p; once: test12r, test12o, test11l
- [x] maps (PROTOTYPE_STRUCTURE, README, STATE_MAP, MEDIA_MAP, EDITOR_INDEX changes in the report), the merge plan "P9.3 done"
