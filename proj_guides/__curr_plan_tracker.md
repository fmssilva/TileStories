# Plan tracker: Lab round P3.5b6 (what shows, as tags)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P3.5b6". Scratch: `scratchpad/p35b6/`. HEAD copy on 8644.

## The model
- **Tag set** on a block (`D.poi.card[i].tags`), a story row (`D.poi.story[i].tags`), a guide step (`D.tour.guideSteps[i].tags`,
  `D.tour.tours.*.written[i].tags`) and a place (`D.wall.wallPois[i].tags`): `{len, aud}`; no key = everyone.
  - `len`: the visit length it starts from, an option of `D.app.times` (`"classic"` = From Classic, `"deep"` = Deep only; `"quick"` is
    never stored: From Quick = no key), or `"none"` (Never: on no visit; what Skip became).
  - `aud`: the audiences it is for, a list (`["expert"]`); all of them = no key; never empty (the last chip cannot be unpressed).
  - Topics join as `tags.topics` in P4 (today `D.wall.tags[ref]`, 3.3.10): nothing built.
- **One reader** `scopeShown(item, ctx)` in `core/scope.js` (beside `pv`); `scopeShownSome(item)` = shown for some option (through it).
- **One write** `scopeTagSet(item, dim, v)` (normalises: no key for everyone).
- **Migration** `scopeTagsMigrate()` called first in `scopeExpandAll`: `D.app.audiences[a].hidden[ref]` → the block's / row's `aud`
  (every POINT's card and story); a step's `len` notquick → `classic`, deep → `deep`; `skip` → `len:"none"`; `D.app.times[*].shortTour /
  deepDive` deleted.

## Steps
1. [x] Base: `tests/test11s_base.json` at HEAD (6 combinations + an older config), RECORD mode of test11s.
2. [x] Tags: scope.js reader/write/migration; profile.js (hidden, shortTour, deepDive out); audiences.js (stepFits, the card's rows and
   blocks through the reader, seed g5/g8/g7x as tags); tour.js (Keep/Skip out); tell-more.js (tmLover through the reader); saved-place.js,
   tour-end.js (svTour, teEndStep, teNear); camera-ask.js (camView). Phone = base.
3. [x] Editor: `kTags`, `kTagChip`, `kTagWhy` in kit.js; on blocks (3.3.7 › The blocks), story rows (3.3.7 › Pages › Story), steps
   (3.3.8, replaces Visit length and Keep), places (3.3.1, part `tags:place`; chip + dim on the POIs list); 3.3.7's table (m4) and App ›
   times' two rows gone; tree TODOs removed.
4. [x] Call 42 (b): `D.guide.atLong` Kept whole / Cut with "…", the ⚠ "runs long: N words over the limit" in the made tour's list.
5. [x] Stale tests (8r, 9c, 9v, 9w, 9p, 10y, 10o), 9ja (cause measured: D.words.tx a scope field → edUndoLabel's edFindRow redraws
   every tab, the simulator's tourMinutes uncached), the core reds (10g, 10i, 10r FIELDS stub; 10o; 8o; 11l Fun; 9da).
6. [x] test11s whole + MUTATE; reruns (11r, 11p, 11k, 11l, 8l, 8n, 9u); self-tests (app, places, card).
7. [x] Captures before/after, pixel diff; docs (EDITOR_INDEX v2.3.15, STATE_MAP, PROTOTYPE_STRUCTURE, README, merge plan, tracker).
