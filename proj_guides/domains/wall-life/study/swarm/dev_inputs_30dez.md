# Developer inputs, 30 Dec (after the swarm lanes) — the domain lead folds these into v6
- 🔵 Accounts: ElevenLabs, Azure, Gemini, fal.ai, Blender (+ MCPs). Meshy may be used for concrete components (trees, horses, figures…) when it is the best wow way and light enough for the phone; tell him if another account would really help.
- 🔵 Low-cost first: every media kind has a pipeline that tests cheap (low-res frames/stills → low-res video → pick → only then final res/upscale). Write the best pipeline per media kind.
- 🔵 Game/film references (Kingdom Come, Ghost of Tsushima, Arcane, AC Rogue 1755…) may be copied as internal study images so agents can see them — never shipped in the app (folder marked «study only, not for the app»).
- 🔵 Look rule applies to the wall life kit too: biggest kit part, no args, values only in tokens.
- 🔵 rust-blender-mcp: try it on one asset lane.
- 🔵 Device-agnostic: the app runs on any phone/tablet (Android + iOS through Unity AR Foundation), with fallbacks when a feature is missing (e.g. no AR → the wall image with gyroscope «fake AR», like a 360 view of the wall). Separate study (Base AR), its result feeds the hard facts here (GLES3/occlusion must not become a device lock-in).
- 🔵 The plan doc: easy to read, domain-centric, by rounds, each red decision with its prints right next to it.
