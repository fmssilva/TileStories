# Night plan 18 Dec · App tab = mockup → every client on the kit → FULL clean (AT-259)

Goal (developer, 18 Dec): by morning every decided component lives in the App tab as global tokens + kit parts, its demo page equals the mockup, every client page uses only the kit and looks right in 4 looks, and FULL is green. A step advances ONLY when its gate passes. No gate is lowered, skipped or «explained away» to keep moving.

## 0. Rules for the night
- One Unity owner at a time (one worker holds Unity; reviewers never touch Unity). FULL runs alone. ≥ 4 GB free.
- Workers: Opus, one per round, brief = the §9 entry; they commit nothing; the Architect commits by explicit paths after each passed gate (`git update-ref` master).
- Reviewers: a FRESH Opus agent per gate (never the builder), read-only, given only: the mockup image, the Unity print, the decision lines, the checklist in §3. They return a numbered defect list; they never see the builder's report (no anchoring).
- The Architect views every sheet himself before a gate is declared passed (rule 3: re-derived proof).
- Fail → the builder fixes at the owner (token / kit part), re-prints, the SAME gate re-runs with a NEW reviewer. Two failed cycles on one item → that item stops, is listed for the morning with its sheet; independent items go on. Never move a look value into a domain page to pass a gate.
- Developer picks still open after the night are listed, never guessed: look values the mockups do not fix are taken from the mockup, not invented.

## 1. The rounds, in order
| # | Round | Unity owner | What | Gate to pass before the next |
|---|---|---|---|---|
| R0 | U-CL GUIDE close (running) | aee2532 | AT-258 picks applied (glints A, Playful chip face, plate) | G-A for the Guide card/chat/CTA + edges ×4 |
| R1 | U-CL V12 (§9) | new Opus | V12d components in tokens + kit + demo pages (= V12d sheets); folds C6/C7/C8 p2; owns the open reds | G-A for every V12d component ×4 |
| R2 | U-CL PROPAGATE (§9) | new Opus | every client page on the kit: local looks found, moved to tokens/kit, pages re-printed | G-B per domain group, in this order: Media (gallery, timeline, filters, item, dock) → world/card/On tap → Guide (card, chat, offer, recorder, Mini) → Settings + You (DemoSettings tree + Downloads) → Onboarding/entry (St1, Formats, Choose) → AR screen, Explore |
| R3 | U-FULL night (§9) | new Opus | FULL EditMode + PlayMode alone, fix reds, code-health AUDIT of the files changed tonight, comments_check, key scan | G-C |

## 2. The gates (all must pass; each item is a measured fact or a viewed print)
### G-A · App-tab demo page = the mockup (per component, ×4 looks)
1. **Side-by-side sheet** per component: mockup | Unity | |diff|×3, same 390×844 frame, same scale (the U-CL GUIDE sheet maker).
2. **Boxes:** every named part ≤ 2 pt from the mockup, except sizes listed in AT-241 (named per line).
3. **Faces:** mean colour on bare-ground probes |d| ≤ 6/255; glass/ground probes on moving grounds sampled at t = 0.
4. **Edges:** every part's edge vs its parent ≥ 3:1 on top, bottom, left AND right (the edge-sheet measure); exceptions only where the decision log accepts mockup parity (AT-258 (3)).
5. **Text:** ≥ 4.5:1; Guide main text and bar labels ≥ 7:1.
6. **No clipping/overflow:** an assertion per frame: every text line inside its box's inset; no element drawn outside its parent unless designed (balloons, discs over the cradle).
7. **Tokens only:** GlobalSkinGuard, KitUse, UiKit, ThemeToken, ThemeUssStale, VolumeRule, GlintRule, PlayfulOutline guards green; one planted red (a literal colour in a kit USS) turns a guard red, then reverted byte-equal.
8. **Diff list:** every line «ok» or a reason from the decision log (ID cited). A line without an ID = fail.
9. **Fresh reviewer** (§3 checklist) returns 0 open defects, or each defect fixed and re-reviewed.
10. **Architect views** every sheet; kit prints refreshed (`at1/u_cl/kit/*.jpg`).

### G-B · Client pages use the kit and look right (per domain group, ×4 looks)
1. **Census:** `SurfaceCensus` on every page: 0 `off` boxes. An off box is moved to the kit owner (token/kind), never allowed silently; the allowance list may only shrink.
2. **Local-look scan:** domain USS/C# carry 0 look properties (colour, shadow, radius, border, opacity, font size) outside the kit: GlobalSkinGuard + a grep table per domain in the report (file:line → moved to → token).
3. **Page sheets:** before | after ×4 per page, beside the App-tab demo crop of each component it uses.
4. **Contrast on the page pixels:** text ≥ 4.5 (7 where G-A says), edges ≥ 3:1 four sides, on the real page over the real picture.
5. **Behaviour unchanged:** the page's existing PlayMode fixtures green (real clicks/drags), no new skips.
6. **Fresh reviewer** per group (§3 checklist + «same as the App-tab demo?») → 0 open defects.
7. **Architect views** every page sheet.

### G-C · FULL clean
1. FULL EditMode + PlayMode, alone: 0 failures; a flake = passes 2/2 alone AND is named with its cause; no new `[Ignore]`/Explicit.
2. CORE within its cap; run times reported.
3. Code-health AUDIT of tonight's changed files (dead code, duplicates, literals, comments) → FIX; comments_check 0 in tonight's files.
4. Key scan 0 on every committed file.
5. A final contact sheet: one page per domain ×4 looks, the morning summary for the developer.

## 3. Reviewer checklist (the «good design» eye, every gate)
Looking at mockup and Unity side by side, per look:
1. Hierarchy: page › panel › nested › well › raised controls reads in the same order and strength as the mockup.
2. Depth: sunk parts read sunk (top inner shadow, lower light lip); raised parts read raised (rim, drop); tops level where decided (AT-249).
3. Definition all round: every element has a visible edge on all four sides (AT-257); nothing melts into its parent.
4. Glass + light: faces as see-through as the mockup, glints soft bands only (AT-254 A), no star points, no stray strokes.
5. Playful: the hand line on every part, closed, nested weight on nested parts (AT-257); Premium: no hand line.
6. Colour: gold only on CTA + Guide; Playful dark choice = sky (AT-253); balloon in its category colour, ribbons by mode.
7. Type: sizes/weights as the mockup, no clipping, no overflow, no orphan word.
8. Alignment/spacing: same gaps as the mockup ±2 pt; the chevron under the chosen key; the cradle round the chosen disc.
9. Anything that looks wrong to a designer even if no rule names it: list it.
Output: numbered defects with crop coordinates; «0 defects» only if every item was checked in every look.

## 4. Morning report (Architect → developer)
Per round: the gate table (item · measured · pass), the sheets, the reviewers' lists and their fixes, anything stopped after 2 cycles, open picks with a recommendation.

## 5. AT-260 re-plan (night, after U-CL V12 review 2): this section replaces §1 R1/R2 and the G-A/G-B pixel items
- Structure and function of every client page stay as they are. Only the look moves to global tokens + kit. No element is added or removed from a client page except kit parts that replace a local look one-for-one.
- The mockups are the design reference, not a pixel target. Sizes and spacing are the agent's call, always through global tokens. Pixel items are dropped: boxes ≤ 2 pt, faces ≤ 6/255, a diff line per mock part.
- The V12 kit as committed (872a8fc) is the base. Do not build world parts that no client page uses (parts 2-7, the big place balloon).
- **Round A · builder (one Opus, Unity owner).** Do all client groups (Media → world/card/On tap → Guide → Settings+You → Onboarding/entry → AR/Explore), and Guide is no longer held. Fix the real look defects in the kit on the way: contrast, clipping/overlap, the review_GA2 regressions, Playful lines and glints all round (AT-257). Return ONLY when every page, in the builder's own judgement, looks good in 4 looks and the floors below are green. A half-done return is not accepted.
- **No per-page tuning** (Dev, same night: «Não pode ser possível estarem a "ajustar pequenos detalhes nas páginas"... isso não foi o que fizemos na app tab global com tokens e componentes?»): propagating = a client page swaps its local looks for the kit parts + global tokens, nothing else. A page that looks wrong is fixed at the token/kit part (every page gains), never in the page.
- **Round B · auditor (a fresh Opus, Unity owner after the builder).** For each page ×4, answer one question: does it look good and agree with the mockup's design? If not, the auditor fixes it at the token/kit owner, re-prints and re-tests. Its report is the morning evidence. There is no round C.
- **Floors (measured, both rounds):**
  - text ≥ 4.5, and 7 for Guide main text and bar labels;
  - edges ≥ 3:1 on 4 sides, or equal to the mock;
  - the strengthened no-clipping/overlap assertion green on the demo pages, plus a print check on each client page;
  - SurfaceCensus 0 off, and no look value in a domain page;
  - guards green, plus a planted red;
  - each page's PlayMode fixtures green;
  - a structure check: the client page's element tree is unchanged except kit swaps.
- **Then G-C:** FULL alone, code-health AUDIT→FIX of tonight's files (including the GlobalSkinGuard sub-row-line heuristic), comments_check 0, key scan 0, and the morning contact sheet.
