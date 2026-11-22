# Plan tracker: Lab round P5.3 (the reds left, then the Media Library v0)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P5.3". HEAD cb9502c. Scratch: `...scratchpad\p53\`.

## Step 1 (short)
- **The record** (`D.media[]`, one per file the Lab uses; Unity: `MediaRecord` entries in a per-wall `MediaLibrary` asset):
  `{id, kind (picture / model / panorama / voice set / music / camera stand-in), name, file, size, home, source {by, from, url},
  licence, credit, ai {used, tool, prompt, when}, evidence {kind record | reconstruction, certainty high | medium | low, how (words)},
  lods [{level, size}], moves, still (media:<id>), review (draft / review / approved), tier (essential / full / showcase / none),
  focus [x, y] (pictures)}`. The disclosure label is a fixed rule over evidence and AI (`mediaLabel`), shown on the record.
- **Uses read today** (by key into `IMG`, `MODEL_LIB`, `PANO_LIB`, `WALLS`): the card's blocks (`b_ba` before/after, `b_3d`
  model/fallback, `b_360` pano, Gallery `imgs`, Timeline events' picture), story rows (`img`, `before`, `after`, `imgs`),
  the hero (`pic`, `pic2`), the points' cards (`POINTS.*`), the terms page, the demo samples, the walls' photos, and the code's
  own picks (`IMG.g1` ...). All move onto `media:<id>`, resolved only by `mediaSrc(ref)`; `IMG`, `ASSETS`, `MODEL_LIB`'s file and
  `PANO_LIB` go (no alias).
- **The reds' plan:** test11v (a) the mutation finds the declared budget by pattern and fails when it cannot; (b) rerun alone;
  test9l the 4 scenes (trace) and the owner path; the guide self-test's From the card (trace); reruns alone.

## Steps
- [x] A1. test11v [build]: the mutation lowers the declared budget whatever its number, and fails if it finds none. [library]: green alone (18 pass).
- [x] A2. test9l: the 4 scenes' "no Opening message": the 360 block's `data-start` (its heading) matched Start's `[data-start]`, so the scene's touch opened the 360 block's page; the attribute is `data-heading`, the scene taps `[data-start="go"]`. The owner path brought to App › 1.3 › Onboarding. 48 pass, 0 fail.
- [x] A3. Guide self-test bad=1: `atSrc()` with no point compared `undefined` to the open point, so before the written tour was recorded (the self-test's boot) it read From the card; it now defaults to the open point. bad=0.
- [x] A4. Reruns alone (p53/runB): test9x 26/1 ([voice] green; [tap here] the known solver red), test9da 64/3 (the voice tap green; Azu over words at g5/g1, frame-rate bound), test9h 38/2 ([room] known; How does this work? 2108 px² over words, new, timing), test9f 58/2, test9k 49/2 (known).
- [x] B1. `src/core/media.js` (records, pure rules) + `src/media/library.js` (phone label, How we know, Library rows): `D.media` records, `mediaRec`, `mediaSrc`, `mediaLabel`, `mediaRefs` (every use), `mediaProblems` (unapproved with a pack tier, moving without a still), `MEDIA_FIELDS`.
- [x] B2. Move every use onto `media:<id>` (content, hero, terms, demo, walls, code picks); `IMG` / `ASSETS` gone; pickers list records.
- [x] B3. The build check `tools/media_check.js` (warns in the Lab; `python build.py --published` fails).
- [x] B4. The Reconstruction label component (`components/messages.js`, a badge) + How we know sheet on every reconstruction (the card's 3D block and the Then picture, the model on the wall).
- [x] B5. Library tab: 5.1 All media (every record, its audits, a record open and edited), the Ready for visitors line, 5.5's pack meter; 3.3.4 links.
- [x] B6. Ride-alongs: On tap's second row; labels clear of the wall's model; "Starting angle"; the gallery's focus point (3.3.4 › Gallery); the Map and directions TODO retagged.
- [x] B7. Look: captures (Premium / Playful x light / dark; the Editor dark) in p53\shots.
- [x] B8. Tests: test12b 19/0 ([records] [label] [ready] [still] [ontap] [focus]), each MUTATE red; reruns alone: test12a, test11z, test11y, test11x, test10z, test11v, test9l green, test8j red at HEAD too; self-tests bad=0 on every tab (card, guide, library, places+global+app+exp, words). Reds and their causes: p53/REDS.md.
- [x] B9. Docs: EDITOR_INDEX v2.10.0, PROTOTYPE_STRUCTURE, README, merge plan "P5.3 done", this tracker.
