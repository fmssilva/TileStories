# Plan tracker: Lab round P6.5 (the Media, Guides and AR blocks designed anew; the old core reds; the small fixes)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P6.5". HEAD d0d66e6 briefs it. Model: calls 16, 17, 64-79
(`_4.2_Lab_Merge_Plan.md`), `p60\P6_PLAN.md` (M12, Video vs 360), `design_review/blocks_5.html`, EDITOR_INDEX §0.1.
Scratch: `...scratchpad\p65\` (HEAD for 8644: `scratchpad\h5\`; before: `p65\before\`; after: `p65\after\`; runs: `p65\runs_*\`).
Order (brief): B.1, then A, then B.2 and B.3. One Edge at a time (`p65\runs.sh`: CPU < 40 %, > 3 GB free before each run).

## Homes
- B.1 (stale): the tests' selectors (test10k, 10n, 10p, 10q, 10u, 10x, 9t, 9u, 9n). B.1 (real, at their owners): a picture's caption
  on its Media Library record (`core/media.js`, `media/library.js` Caption row; `PIC_CAPS` gone: its keys were the old ids, so no
  gallery had a Tell me more); the Stamp's option (`components/lists.js`); How we know a part of the Reconstruction label
  (`components/messages.js`); the rest after their reruns.
- A: `components/media.js` + `.css` (the one media frame: the caption and credit from the record, the kind's tag, ONE play / expand
  control on the Icon button); `media/gallery.js`, `media/compare.js`, `media/model.js`, `media/panorama.js` (the hosts on it; 360's
  sweep at rest); `card/elements.js` (Video at rest: the poster's drift, its tag and time, the play control; the audio's cover);
  `card/blocks.js` (Place In AR on the Button main; the options on 4.3); `card/blocks.css` (`.arfocal` gone); `blocks/registry.js`;
  `tools/block_ratchet.json` (reuse 0); `editor/marker-tab.js` (3.3.7: each media block's media in its foldout); `editor/tree.js`
  (3.3.4 references them).
- B.2: `core/words.js` fmt (a number and its unit never part), the Choice's label (`components/talk.*`).
- B.3: Compare Points' names from `world/places.js` (`placeById`).
- Tests: `tests/test12i.js` (+ MUTATE); the B.1 files rerun alone; test12h; the full self-test once.

## Steps
- [x] S0 build at 0 at HEAD; HEAD's build in `scratchpad\h5` for 8644.
- [x] S1 B.1: the 19 reds rerun alone (`p65\runs_b1`: all 19 red alone), sorted. Stale (the tests' selectors and counts): 10k, 10n,
      10p, 10q, 10u, 10x, 9t, 9u, 9n, 10v, 10w, 10b, 10c, 10g, 11c's reach entries, 11l's base. Real, fixed at their owners: a picture's
      caption on its record (PIC_CAPS' old keys: no gallery had a Tell me more, 9u); Continue reading only for a story left half read
      (P.storyRead: the accent reached no Open Row, 10h); the Stamp's missing option (10v); How we know a part of the label (10w); Today
      Map's caption size (11c); the card's 360 and 3D swallowing the wheel (8n). Reruns: `runs_b1b`, `runs_b1c`.
- [x] S2 before captures (8644): the seven blocks x 4 looks, PT, L, at rest and after a tap; Actions; the Editor nodes 3.3.4, 3.3.7, 4.3.
- [x] S3 A: the bold version of each block written (3 lines each), then built on the shared parts; options kept with their ▶.
- [x] S4 A: look (`p65\after`, `after2`, mosaics `p65\mos`), fixes (the 360's bleed cut by the entrance's clip, the label clear of the tag).
- [x] S5 B.2 (Choice's two-up layout; the pill's length one piece) and B.3 (Compare reads places.js).
- [x] S6 tests: test12i 13/13, MUTATE=1 12 red (every section); test12h 15/15; the B.1 files rerun alone green but test9t's
      [intro][links] (a pics line said in two tours: hidden at HEAD behind the [mine] crash; open, in the report); the full self-test.
- [x] S7 docs: EDITOR_INDEX v2.17.0, PROTOTYPE_STRUCTURE, README, STATE_MAP (P.storyRead), BLOCKS_MAP (M12), merge plan "P6.5 done",
      this tracker.
