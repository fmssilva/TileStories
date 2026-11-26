# Plan tracker: Lab round P9.4 (the cracks as an asset, the heroes published, the small fixes; calls 116, 117)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P9.4". HEAD 1b961be briefs it. Study `_4.4` §4, §9.
Scratch: `...scratchpad\p94\`. One heavy run at a time ACROSS the agents (the `HEAVY_RUNNING` lock file, free memory > 3 GB, CPU
< 40 %, no stray test process). No git writes. 8642 stays up; 8644 stopped by its port's pid if started. Never write in `hero/`
(the asset maker's: read it, wire H2c when its `READY.json` exists). No paid generation, voice or sound. Order: A, C, D, then B.

## Where it lives
- `core/media.js`: the heroes approved (H2's GLB, its still, H3's layers, the carriage and its still; H2's video stays a Draft
  choice); a new input right "prototype" (an open licence, the prototype only: call 117 b) on every record made from the CC BY-SA
  photos; `mediaProtoOnly`; `mediaProblems(recs, plane, stage)`: stage "shipped" adds "prototype"; `mediaCredits` (the credits page's
  lines: each approved record's credit, once). Unity: `MediaRecord.inputRights` + `MediaReadyRule` (shipped stage).
- `tools/media_check.js`: the shipped stage under `--published`; `--files`: the files the records name (publish.py reads it).
- `tools/publish.py`: `hero/` files the records name (never `hero/source/`), each GLB as `<name>.glb.js` made in `stage_hero/`
  (git-ignored), never in `hero/`.
- `world/wall-moments.js`: the fall's default `media:h2_fall_glb`. `core/effects.js`: the budget 25 approved (call 117 c).
- `media/library.js`: How we know lists the files a scene plays with their credits (`howknow.with`); the credits page (overlay
  `credits`, from Settings › Help and about › About; 1.3's screen, 5.6's contents). `phone/settings.js`: About opens it.
- `world/wall-hosts.js`: the label's place clear of the names and markers (`worldPlacesUnder`, shared with `gbAvoid`); the sprite
  cover drawn state. `world/labels.js` (or markers): `worldPlacesUnder(rect)`.
- `tools/fixtures.js` + `assets/fixtures/carriage_cover.png`: the carriage fixture's cover patch.
- `world/wall-scene.js`: the thin code cracks (1-2 px at phone size, a light edge); the asset cracks from `hero/H2c/` (B).
- Tests: test12s [heroes] [proto] [credits]; test12t [flow60] deterministic (the look drawn at a set time, never a wait), mm_sprite;
  `mm_glb` (the GLB as the fall's default), `mm_review` (the label clear), `tw_quake` (the asset cracks / the thin twin).

## Steps
- [x] A  heroes approved (records, fall default, budget), "prototype" rights, the published check, credits (How we know, credits page)
- [x] C  publish.py stages the hero files (GLB as .glb.js in stage_hero/); size and count
- [x] D1 test12t [flow60] deterministic
- [x] D2 the label clear of the name and the marker
- [x] D3 the carriage fixture's cover patch (+ mm_sprite)
- [x] D4 test12r's ✦ case with the heroes on
- [x] B  thin code cracks; the H2c asset (READY arrived: mask + reveal map, a WebGL host, max-tap hairlines); H2 re-export wired (3.27 s, its RGBA cover patch)
- [x] E  console scenes (mm_glb, tw_quake), tests alone (test12t x3, 12s, 12q, 12r, 12p, 12o, 11l), prints cracks.png, heroes2.png
- [x] maps, merge plan "P9.4 done", this tracker

## Results
- test12s all pass (MUTATE 6 checks red); test12t 20/0 x3 (runs 3-5; runs 1-2 red on the takes' rights, expected value now `prototype`); test12q 26/0; test12r 12/0; test12p 25/0; test12o 9/0; test11l 7/0 after a re-record (#faces, #media only).
- Console: mm_glb, mm_review, mm_sprite, tw_quake (asset cracks), tw_quake_calm pass. Stage: hero 14 files 6.63 MB, total 161 files 117.6 MB, 2 publishes; the staged copy loads the GLB script and every hero picture.
- Prints: p94/cap/cracks.png, p94/cap/heroes2.png.
