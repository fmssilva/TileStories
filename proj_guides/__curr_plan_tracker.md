# Plan tracker: Lab round P9.2 (the earthquake v1 with sounds, a word per version, the tour's last fixes; call 113)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P9.2". HEAD 3e4abc4 briefs it. Study `_4.3` §4 (d) D0-D3.
Scratch: `...scratchpad\p92\`. Runs one at a time (free memory > 3 GB, CPU < 40 %, no stray node / Edge / bash test process). No git writes.
Server 8642 stays up; "before" captures from a `git archive` of HEAD on 8644 (stopped by its port's pid). No self-test. No renders.
Out: the gaiola's model, the portal / 360, D4, other scenes, new sound or voice generation, Unity, the FULL tier.

## Where it lives (world/ owns the wall; one home per feature)
- `world/wall-moments.js` (pure, Node-tested; Unity `WallSceneDefinition`, `WallSceneRule`): the scene's six parts (rumble, cracks,
  fall, river, fire, quiet) each timed per visit length in seconds (`at.{quick,classic,deep}`, `min_s`): a part that does not fit a
  length is dropped, never sped up; versions (Expert: dust, fall, river, fire; Fun: 2 mm, tiles like cards, no river, no fire);
  Quick and tier 0-1: the region, no water or fire; Calm / RM stills (before, cracks+fall, river, ash, rebuilt: 4 or 5); the sounds'
  cues (`sc.sounds`: clip, part, at start / end, from where, volume); `sceneProblems` checks spans >= min_s, sounds' parts, 4-5 stills,
  fire under 3 flashes a second. The one rule of a step's tapped word per version (`stepMomentOf`, `stepMomentMigrate`).
- `world/wall-scene.js` (Unity `WallScene` Timeline + `WallSceneRunner`; sounds: Timeline Audio tracks of 3D `AudioSource`s at the
  parts' world positions on the wall's mixer group): the drawing (cracks dark with a light edge spreading from the palace along the
  grid; the roofline dropping behind its cover patch with dust; the river drawing back then rising over the quay with a scrolling
  stripe "normal map"; the fire glow at 1.5 Hz, Expert); the sounds (Web Audio, a StereoPanner from the part's screen x; the guide's
  mix: ducked under Azu's words as the music, the music ducked under the scene; Calm low; RM kept; mute / Settings' Sounds silence).
- `world/places.js`: the palace's Roofline and the wall's River parts (roles `roofline`, `river`, boxes on the wall).
- `../sfx/sounds.js` (new manifest, like `../music/tracks.js`), `core/media.js` (five `sound` records), `tools/publish.py`, `tools/serve.py` doc.
- B: `mascot/expression.js` (Gesture row) + `world/step-onwall.js` (On the wall row): `gestureAt` / `onWallAt` = start | end | word,
  the word per version `gestureWord` / `onWallWord` = {"<lang>|<audience>": N} (the line's own cell key: grows with its versions);
  `core/scope.js` runs the migration on load; `guide/tour.js` g4's "river" in every version.
- C: `world/pointing.js` + `world/world-tour.css` (pointers dimmed, under the balloon, never stepped off it), `core/effects.js` +
  `tools/effects_check.js` (budget 15 approved; a scene's cost alone, said), `world/world-tour.js` (the Bead shows the step's icon
  while Azu stands), `guide/tell-more.js` (the chip keeps off the told place's name: `tmChip.avoid` answered by world-tour).
- Tests: test12q split (D): test12q keeps [rules] [onwall]+[word] [quake]+parts/sounds [lines] [editor]; test12r (new) takes [spot]
  [life] [dock] [flip] + C's fixes. Console: tw_quake, tw_quake_calm extended; tw_word new.

## Steps
- [x] A1 data: parts timed per length, versions, stills, sounds, River / Roofline parts; rules + sceneProblems
- [x] A2 drawing: cracks, fall + dust, river, fire; stills
- [x] A3 sounds: manifest, records, playback (pan, duck, calm, mute), publish
- [x] A4 Editor rows (scene foldout: parts per length, sounds) + look (quake_sheet2)
- [x] B word per version + migration + g4
- [x] C1-C4 fixes + tour_fixes print
- [x] E console scenes; test12q split/extend + MUTATE; test12r
- [x] runs: test12q x2, test12p x2, test12r, test12o, test11l (re-recorded: two named changes), test12m; mutations
- [x] maps, merge plan "P9.2 done", report
