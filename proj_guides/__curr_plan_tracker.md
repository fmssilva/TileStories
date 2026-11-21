# Plan tracker: Lab round P3.5b7 (the guidance's own columns into the framework)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P3.5b7". Scratch: `scratchpad/p35b7/`. HEAD copy (git archive
adbf8ad) at `scratchpad/p35b7/head/`, served on 8644 (pid 7568, mine; 8642 pid 15400 is not mine: leave it).

## The model
- **Words:** every word a guidance item owns (`TXOWN` "gd:i:<id>": Says, its variants, a returning visit's line, its chips) is a
  content word (Language · Audience): `guidance/catalog.js` declares each (`scopeDeclare("D.words.tx.<k>","words")`, gdNewWord too);
  `core/scope.js` scopeField: a path named in full wins over a template. The guidance's shared words (gd:overall, gd:g:*) stay `ui`.
  `saysAud` goes: its line's text becomes that audience's cells of each Says key (quizpromise: Expert's cells of tour_promise =
  tour_promise_expert's text; the variant key deleted). "Per audience" row and its "+ Expert / + Fun" buttons (data-gdaudadd) gone.
- **Tags:** an item's `aud` (Only if › Audience), a beat's `auds` and `tourLen`, the On the tour group's `auds` → `tags {len, aud}`,
  read by `scopeShown` (scheduler gdCheck with ctx.len, gdPlanOn's gate with the group's tags), written by kTags (refs `gi:<id>`,
  `gg:<gid>` in audiences.js tagItem).
- **Pace:** `perTour` a declared field by Visit length (`["D.guidance.kinds.*.groups.*.perTour",["length"]]`), cells quick 2,
  classic 3, deep 5; `perQuick` / `perDeep` gone; gdTourIn passes the cell for the tour's length.
- **Migration** (the one rule, core/scope.js beside scopeTagsMigrate, run first by scopeExpandAll): aud/auds/tourLen → tags,
  group auds → tags, perTour/perQuick/perDeep → cells, saysAud → cells.
- **Returning visitor:** stays a variant on the tip (saysBack, Only if › Visit), named the visit's history.
- **Show less:** an App tip's bubble carries a Show less link → a small panel Tips All · Essentials only · Off (current marked),
  writing `P.gdVisitor.prefs.tips` (the same value Settings › Tips writes). Editor: 7 › Overall › The visitor's controls row.
- **Sections:** `D.card.sections.*.shown` → `tags` (Hidden → Never) + `onBar` (On the card only → false); kTags in 4.2's section
  foldout, chip + dim. `D.poi.poiSec` (a point's own hide) stays.

## Steps
1. [x] Base: `tests/test11t.js` RECORD at HEAD (8644) → `tests/test11t_base.json` (6 sims + plans, words EN/PT × Expert/Fun).
2. [x] Words (declare, migrate saysAud, readers), tags (aud/auds/tourLen/group), pace cells; [same] green.
3. [x] Editor: Says without Per audience; Shown (kTags) on tips, beats, group; At most a tour by Visit length; chips + dim.
4. [x] Show less + panel.
5. [x] Section tags + onBar; quiz step label on Fun.
6. [x] Azu over r2 measure (+fix); mascot intro AI mark; build.py node --check.
7. [x] test11t full + MUTATE; reruns (9p 9q 9t 9ja 9jb 9se 9i 9da 11s 11r 11p 11l 8l); self-tests.
8. [x] Captures before/after + pixel diff; docs (EDITOR_INDEX v2.3.16, STATE_MAP, PROTOTYPE_STRUCTURE, LANG_MOTION_MAP, README,
   merge plan "P3.5b7 done", tracker).

## Notes (for a resume)
- Azu over r2: measured 0 px at HEAD and after (light, dark; text default, L, XL; sampled every 250 ms through the step): not
  reproduced, no fix; the check is test11t [azu]. Probe: scratchpad/p35b7/p_azu.js.
- Stale tests rewritten: 9p (caps per length in T, rows), 9q (T, gate message), 9t, 9se (saysAud), 9ja (tags, cells), 9jb (no
  Per audience), 11p (tags answer).
- Results: test11t 29/29 (MUTATE: [same], [tags], [less] red); 9p, 9se, 9t, 9da, 9jb, 11s, 11r, 11p green; 11l, 9q, 8l red at HEAD
  too (same checks); 9i 4 reds ([aud] and its cascades; HEAD's 9i crashes at that step); 9ja 1 red left ("a line said by two items"
  does not clear: to explain). Self-tests: guide bad=0, places..app bad=0, card bad=0 (after the onBar demo). 8644 stopped.
- Open: Show less makes an App tip one row taller and the placement solver moves Ask about the view's bubble up (shots/diff_ph_tip.png).
