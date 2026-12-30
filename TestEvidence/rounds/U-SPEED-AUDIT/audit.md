# U-SPEED-AUDIT · is the round system efficient? (24 Dez, read-only)

**Short answer: yes, mostly.** Builders follow the test rule: no CORE, FULL or whole-EditMode run that wasn't asked for, in 15 rounds. Tests take about 10 min of a 1–2.5 h round. Three gains are real and measured, and they cost no quality. Everything else is either already fine or a wording fix.

Evidence: 15 rounds of 23–24 Dez, from WC2-8g to WORLD-LAYERS-1. Sources: the git times of each round's go and close commits, the result XMLs in `TestEvidence/rounds/<id>/`, the live `U-WORLD-LAYERS-1.progress.md`, and one timed `round_check --no-write`.

## 1. Where the time goes
| Round | go → close | Unity test time (all XMLs) | Note |
|---|---|---|---|
| WC2-8g | 1 h 47 | 18.3 min | 2 checkpoints (11 min) + final |
| WC2-8h | 1 h 50 | 9.3 | |
| KIT-SEP-1 | 1 h 22 | 4.1 | |
| WC2-8c | 1 h 09 | 6.8 | |
| WC2-8f | 2 h 14 | 5.6 | |
| WC2-MARK | 1 h 49 | 16.4 | 9 XMLs: red reruns + a review job of 6.7 min + a final of 6.8 min |
| ICONS-PLAYFUL-B | 1 h 07 | 6.8 | review fixes |
| ICONS-2 | 1 h 39 | 24.1 | 737 EditMode tests (grep readers across 32 files), 14+7 reds found on the first run, 5.4 min of review reruns |
| KIT-TOPBAR-C | 2 h 41 | 13.1 | full PlayMode twice (4.6 + 6.0) |
| KIT-HELPERS-1 (L) | 3 h 36 | 10.1 | about 1 h waiting for the Unity lock (TOPBAR-C and UNFOCUS ran first) |
| WORLD-LAYERS-1 (M, live) | 2 h 20+ | 15.6 | first green 20:45 → reviewer, 7 blockers → fixes → full rerun 21:20–21:57 |

- **Tests:** 149 min over 15 rounds, about 10 min per round (10–15 % of a round). Six fixtures take 43 % of it:

  | Fixture | Total over 15 rounds | Typical run |
  |---|---|---|
  | WorldPlacingSceneTests | 19.2 min | 89–163 s |
  | PieceHandlingSceneTests | 12.1 min | 100–181 s |
  | MediaGallerySceneTests | 11.4 min | 150–167 s |
  | ComponentsEditorNodeTests (EditMode) | 9.6 min | 130–159 s, in 4 rounds |
  | WallOnTapComposeRuleTests (EditMode) | 6.1 min | 146–185 s, for a pure rule |
  | PieceHandlingQaTests | 5.4 min | 93–140 s |

- **Planning is not a bottleneck.** The Architect's go comes 6–10 min after the round file.
- **Most of a round is building, print walks and fixing.** I can't split it more finely: `.progress.md` is deleted with the round file and is never in git, so timing per phase is lost at every close.
- **`round_check` takes 137 s** because its checks run one after another: `kit_lint` 34 s, `ctx --verify` 15 s, plus the links/comments/test_lint checks. A builder runs it 3–6 times per round.
- **Unity lock waits** happen when two Unity rounds overlap (HELPERS-1: about 1 h). Pixel-free work filled part of that hour.

## 2. Test policy
- **The rules already say it.** `40` §3: the Feature tier = the named fixtures + their grep readers. CORE, FULL and a whole EditMode run only by name. Refresh §2: «nunca por segurança».
- **Builders follow it.** No unrequested CORE, FULL or EditMode half in any of the 15 rounds. The biggest selection (ICONS-2, 737 EditMode tests) was the grep rule working: it found the 14 tests naming old drawings in the same round.
- **Too narrow over time.** The cadence says CORE every 4–5 rounds, but the last CORE was 08 Dez and the last FULL 09 Dez, about 40 rounds ago. The cost showed up as reds found late:
  - the LiveSync red, there since U-WC2-5, was found by chance in PLAYFUL-B;
  - 13 Wall reds were found by U-TEST-SPEED;
  - all of them now wait in U-HEALTH.

  Deferring is what the developer wants, but the rule text and the practice now disagree.
- **A rule that pushes wider runs.** `round_check` accepts a test or img proof only if it is newer than the newest changed `.cs`. So even a comment fix forces the whole selection and print walk again. This contradicts `unity-test-run` §1 («comment-only edits need compile.py only»).

## 3. Reviewer loop
- The reviewer runs after `round_check` is green, i.e. after the whole selection and the print walk. A blocker therefore costs a second full selection plus a recapture:

  | Round | Cost of the review loop |
  |---|---|
  | WORLD-LAYERS-1 | about 70 min (35 min review + fixes, 37 min reruns) |
  | WC2-MARK | about 10 min |
  | ICONS-2 | about 6 min |
  | PLAYFUL-B | about 2 min |

  HELPERS-1 and 8g also had review fixes.
- **What the blockers were.** Two kinds, and neither needs test results to be seen:
  - **Weak guards and tests:** the census not strict, no planted stray, guard owners too wide, a seat that wasn't real. Rule `40` §2 «each new test seen failing once» exists, but no acceptance row proves it.
  - **Duplicates / owner bypass:** IconColourDefault in two places, TsChip not going through FaceOf.

## 4. Stale or contradictory procedures
1. Worker packet §4.4 says «run the tests the round names, nothing wider». `40` §3 and `unity-test-run` §2 say «+ every fixture a grep finds».
2. Dimensions: 4 in Refresh §0, `00` §55/§59 and `design-study`; 5 in `10` and the template; 6 in the Architect packet and the round files (+ navigation). `round_check` enforces only 4 (`DIMENSIONS`), so a missing settings or navigation row passes.
3. `40` §3 «CORE every 4–5 rounds» and BOARD §10.8 cadences are not followed. Last dates: efficiency 06 Dez, self-review 09 Dez, maintenance 08 Dez, calendar «próxima 16 dez».
4. `unity-test-run` §5 still times the «EditMode half», which its own §2 forbids.
5. `unity-test-run` §4 and `test-suite-review` point to `TestEvidence/Harness/fixture_times.csv`. The file is really in `TileStories/TestEvidence/Harness/` and is overwritten on every run, so it keeps no history.
6. `unity-test-run` §1 (comment-only edits need no Unity rerun) vs `round_check`'s mtime rule (see §2).

## 5. Changes worth making (only where the gain is measured)
1. **Reviewer before the final test run (M/L), not after.** Launch it once the code is complete and the print walk is looked at. It does checks 2–3 (prints vs mockup, duplicates/look values) plus a read of the new guards. The builder fixes, then runs the selection once; `round_check` is still the final proof.
   - Gain: one full rerun saved per reviewed round, 5–37 min of test time measured, plus the Unity lock it holds.
   - Quality: the same reviewer and the same checks.
   - Text: `__AI_Architect.md` §6 «Review (M and L)» and `reviewer.md` intro → «after the code is complete and the print walk is looked at, before the final selection run; `round_check` green stays the close gate».
2. **`round_check` runs its fast and structure checks in parallel** (a thread pool in `fast_checks` / `structure_checks`).
   - Gain: 137 s → about 40 s (bound by `kit_lint` at 34 s), × 3–6 runs = about 5–8 min per round. No change to what it checks.
3. **A guard or census row carries its planted-stray proof.** Template note: «a guard/census row names its planted-violation case in `test:`».
   - Gain: catches the WORLD-LAYERS-1 class of blocker at plan or build time.
   - Cost: one test case per guard.
- **No measured gain, so I'm not proposing a change:**
  - The two slow EditMode fixtures (ComponentsEditorNodeTests, WallOnTapComposeRuleTests, about 2.5 min each when selected) belong to the overdue `test-suite-review`, not a new rule.
  - Making the stale lines in §4 agree is wording only, no time saved. Worth doing at the next `guidelines-review`; its one real effect is that `round_check` would then enforce settings + navigation rows.
  - Keeping the CORE cadence vs a domain suite: the developer's choice. A block-end domain suite by `test_names` (Wall 589 s) would have caught the late reds without CORE.
- **Cheap, for measuring:** copy `.progress.md` into `TestEvidence/rounds/<id>/` at close, so the next efficiency check can time each phase.

Guarantees untouched: kit first, no local copies, 6 dimensions, prints looked at, `round_check` green as Done.
