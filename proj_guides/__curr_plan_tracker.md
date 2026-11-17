# Plan tracker: Lab round, merge P1b.2 (one profile model, one profile bar, one Editor kit)

Brief: `__AI_worker.md` "And now". Spec: `lab_src/THEME_MAP.md` §3-4. Lab: `proj_guides/_4.2_TileStories_Lab/lab_src`.

1. [x] `core/profile.js`: P.profile {audience, time, look, mode, text, motion, asked}; D.app.audiences / times / onboarding;
       pure `profileResolve()` (base -> look -> mode -> knobs -> text step); audienceNow, timeNow, reduceMotion, setProfile, Forget.
2. [x] Migrate every reader: P.vis.{aud,len,mode,text,motion}, P.reduce, D.wall.aud.*, aud(), lenNow(), D.guide.life's write
       (src + tests + tools/review), time keys short/standard -> quick/classic. No alias left (grep 0).
3. [x] Theme: the visitor's look over the wall's, the audience's picks, the text knob (s/m/l/xl precomputed, --ts-text-step),
       every phone font size scaled; B's tx-large / tx-larger and data-type dropped.
4. [x] One profile bar above the Editor (Look, Mode, Audience, Time, Text, Motion, Language, W's design); the preview bar keeps
       devices, camera, wall, focus; Settings + Who's exploring write P.profile; Expert locks Time to Deep.
5. [x] App tab > Profiles: Audience and Time definitions (rows + demos), Where Who's exploring is asked; Detail Card's
       6 · Audiences moved there; free colours scoped to the bar's look and mode, the look-over-Premium mark (bold, blue bar, ↺).
6. [x] `editor/kit.js`: the widget builders out of shell.js + W's widgets on B's pattern; every Editor widget outside it moved;
       check_structure counts a widget built outside kit.js (0).
7. [x] Build green; captures (matrix, Editor) judged; XL fixes.
8. [x] Tests: test10i (Node, profile model), test10j (bar by real clicks, Settings = bar, Forget, XL measured), test10k (the kit);
       MUTATE=1 each; existing tests updated for the renames.
9. [~] Self-test: card 701/186, guide 103/1382 bad 0; the third walk bad=4 (App › Audience look rows), fixed, App re-walked alone bad 0.
       CORE: 17 of 21 files green; test9da (Azu over words at g1, 131 / 744 / 184 px) and test9n (a demo's ring 214-237 ms, wants 60)
       red alone too, under the Architect's FULL run's load; baseline comparison at 6a62c78 not run (page loads timed out). NEXT: rerun
       both alone on a quiet machine, then at 6a62c78 (git archive to scratch, LAB_PORT=8644) to tell load from regression.
10. [x] Docs: PROTOTYPE_STRUCTURE, README, STATE_MAP, THEME_MAP §3-4 marked done.

11. [x] Architect item: merge plan §5 call 10 (W's App dark: Premium warm near-black, Playful azulejo navy), test10g [call10].
