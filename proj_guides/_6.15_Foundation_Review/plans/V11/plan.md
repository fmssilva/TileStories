# V11 · the final Guide AI panel + CTA, 4 looks · plan sheet
Worker, 17 Dec · round §9 «V11» (987b2b9) · study only (no Unity, no Lab src, nothing committed) · plan gate: waits for the go.

## 1. Base (what exists)
- **Page base:** `design_review/at1/v10/v10_mock.html` (V8 CSS ×4 looks, `c3` = the decided 3-colour faces, `navy` = the deeper Playful-dark navy, Live panel + comet + hand painter, chat frame, `notext` contrast capture, `v10_contrast.js`). On the go it is copied to `at1/v11/v11_mock.html`; V10 stays untouched. The Lab is not the base (rule 7).
- **Feature search of V10** (`plans/V10/plan.md` §2: chat/bubble/ask bar/Live/glass timeline 05-17 Dec) is reused; V11 adds only the lines after it (below). Unity owners unchanged (V10 plan §3: Theme `--ts-glass-*`, `TsLight`, `CometRule`, `TsBubble`/`Talk.uss`, `GuideThread`, `GuidePanelView`, TsChip/TsField raised): one home each, the mockup copies none into a page.

**Delta search (queries):** `decisions/*.md` for nuvem|cloud|deriva|aurora|AT-24[3-6]|DC-152|DC-161|DC-313|DC-342|DC-348|DC-356|DC-362|DC-363|DC-365; `git log --all -i --grep "V11|Guide panel|cloud"` (987b2b9, f21ff3e cloud in Unity, 411f3df AT-231); `ls at1/ | grep v11` (none). Prints opened: `v10_3c_light`, `v10_3c_dark`, `v10_chat_rec`, `v10_chat_motion`, `v10_yd`, `v9_rec`, `v9_motion_yd`, `gu1b_10_chat`.

**Timeline delta (newest wins):**
| Date | ID | Kept detail |
|---|---|---|
| 05 Dec | ST-07, ST-30 | Nuvem/Deriva stop with Reduce motion; Aurora on the Guide panels in every style |
| 10 Dec | DC-152, DC-161 | 3 breathing shapes, 24 s; **Playful: paper shapes + ✦ at the comet's head**; Live light Comet · Still · Off |
| 11-14 Dec | DC-313, DC-362, DC-365 | head «Answering you…» + ❚❚; context once; reference = gu1b prints |
| 17 Dec | AT-231 | the ground = the gradient cloud in motion, every look, no grain |
| 17 Dec | AT-244 → **AT-245** | V10 A decided (3 colours, gold ink `#7A5A1E` light, flat messages); Playful dark = deeper navy + soft irregular moving cloud, **no ribbon, lines or travelling flare** |

**Found, brief missed:** DC-152 «✦ at the comet's head» in Playful (not drawn in V9/V10); `gu1b_10_chat` has the search bar's filter button (⇆) and the AR disc's green status dot (V10 dropped both); DC-313 says «You're reading» in the chat while gu1b/V10 say «You're looking at» (q2).

## 2. Components: decided image + 4 dimensions
| Component | Decided print(s) | design | code (Unity path) | Editor | data |
|---|---|---|---|---|---|
| Panels, 3 colours (frame around the Guide) | `v10_3c_light`, `v10_3c_dark` (V10 A cols) | V10 A as is: faces .92/.96/.88/.92 light, .94/.94/.90/.92 dark; V8 rim/drop/glints | Theme `--ts-glass-*` values | 1.2.10 Materials › Glass (existing alpha rows) | token values per Theme × Mode |
| Guide panel, closed (card, «Try asking» + ask bar) | `v9_rec` + `v10_3c_*` V10 A | V9 A Live panel in V10 A faces, frost .58 / .66 / .58 / .64, gold text ink `#7A5A1E` light; DC-290 gold underline; TRY ASKING caps | TsLight, CometRule, GuidePanelView | 1.2.7 Live, 1.2.10 Aurora / Live light | `--ts-live-*` |
| Guide ground, Playful dark | `v10_yd` (navy depth only), `v9_motion_yd` (cloud motion) | deeper navy faces `rgb(17,26,72)` .94; ground = soft irregular cloud: 4-5 blurred, irregular lobes navy → warm gold drifting slowly (24 s), no lines/ribbon/flare | TsLight per-look colours/lobes (same mechanism, no new shape option) | none new | Playful dark `--ts-live-*` |
| Guide panel, open chat | `v10_chat_rec`, `gu1b_10_chat` | V10 chat A as is (DC-288 flat messages, raised actions, head, fade, pill, ask bar), + gu1b's ⇆ and AR dot | GuideThread, GuidePanelView, TsBubble | 1.2.4 bubble (read) | none |
| CTA | `v9_rec` (Azu disc, bar ✦) | V9 A: Premium gold rim + short warm glow; Playful bold hand line + gold glow (AT-96/229) | ButtonStateRule, TsHalo | none | none |
| Motion + Reduce motion | `v9_motion_yd`, `v10_chat_motion` | cloud drift 24 s, comet 9 s, think = 2 comets 2.4 s, answer «Rise», read-along glide; Reduce = still lights, no comet | TsLight, CometRule, Effects «Rise» | 1.2.10 Live light | none |

![V10 A light](img/v10_3c_light.jpg)
![V10 A dark](img/v10_3c_dark.jpg)
![chat A](img/v10_chat_rec.jpg)
![navy depth (A col only; ribbon dropped)](img/v10_yd.jpg)
![V9 A](img/v9_rec.jpg)
![cloud motion](img/v9_motion_yd.jpg)
![chat motion](img/v10_chat_motion.jpg)
![chat reference gu1b](img/gu1b_10_chat.jpg)

## 3. What the page shows (`design_review/at1/v11/v11_mock.html`, PT-PT, only the decided version)
1. `v11_card.jpg` — the closed Guide panel on the card frame, 4 looks side by side (390 × 720).
2. `v11_chat.jpg` — the open chat over the wall, 4 looks (390 × 844, ceiling DC-342 measured).
3. `v11_cta.jpg` — the CTA crops ×4 looks: Azu disc + bar ✦ (+ a lit text button, q3).
4. `v11_motion.jpg` — panel strip per look (0 / 6 / 12 / 18 s, think, Reduce motion) + the chat strip (sent → think → rise → read) in Playful dark.
5. `v11_contrast.jpg` — worst pixel under each text (2nd percentile, 4 light-cycle frames, `notext` method): Guide panel main text ≥ 7:1, the rest ≥ 4.5:1, per look.
6. Short Editor / code / data lines (§2); Unity path = token values + TsLight colours per look.
Capture: Playwright, 1 browser, 2×, from the copied page (no Lab build needed: the page is self-contained like V10).

## 4. ID checklist (the report repeats it with the print)
| ID | What it says | Where · image |
|---|---|---|
| AT-245 | V10 A decided; Playful dark deeper navy + soft irregular cloud, no ribbon/lines/flare | §3.1-3.4 · `v10_3c_*`, `v10_chat_rec`, `v10_yd` |
| AT-244 | V10 A values (faces, frost, gold ink `#7A5A1E`) | §3.1-3.2 (ribbon/B/C parts dropped by AT-245) |
| AT-242 | V9 A = Guide + CTA style | §3.1, §3.3 · `v9_rec` |
| AT-240/241, AT-233..239 | V8 glass, flat faces, sizes stay | every sheet |
| AT-231 | cloud in motion every look, no grain | §3.4 |
| AT-217 | gold = CTA + Guide only | every sheet |
| AT-221, AT-228 | Guide colours per look | §3.1 |
| AT-227 | dark accents ivory / sky (visitor bubble) | §3.2 |
| AT-213, AT-222 | firm face over content; plate = panel | §3.1 |
| AT-229, AT-96, AT-43, AT-25 | CTA line, glow, hierarchy | §3.3 |
| AT-223, AT-230 | control relief | kept (V8 discs) |
| AT-67 | no hand line on bubbles | §3.2 |
| AT-243, AT-246 | sweep / other components | [x] N/A: V12 |
| DC-41/58/68/90/93/100/102/163/286 | ask bar text, mic, raised | §3.1-3.2 |
| DC-132/135, DC-288 | 6 lines, flat Mine/Azu | §3.2 |
| DC-150..155, DC-161 | Live states, veil, Reduce motion | §3.4 (veil N/A: listening not shown) |
| DC-152 | Playful ✦ at the comet head | §3.4 Playful (found) |
| DC-236/264 | read-along on the Azu bubble | §3.2 |
| DC-290 | gold underline 45 % | §3.1 |
| DC-291/313 | head words, caps | §3.1-3.2 (q2) |
| DC-337/342/348 | AR first, 40 % ceiling, pill | §3.2 |
| DC-356/362/363/365 | fade, grab, ⌄ → Mini, gu1b reference | §3.2 |
| LY2-18/23/25/28/29/33/34/36 | Playful chat «Leve», raised actions | §3.2 |
| ST-07, ST-30 | cloud stops with Reduce motion | §3.4 |
| ST-32 | dark opaque, no Aurora | [x] lost to AT-231 |
| NB-13/18/55/58, NB-99 | lit ✦ in the bar, label ≥ 7:1 | §3.1, §3.5 |

## 5. Five answers
1. **Replaces:** V9/V10 option sheets as the reference (they stay as history); no token or code change.
2. **Ambiguous:** whether the «irregular cloud» is Playful dark only (q1); chat context words (q2); CTA hosts (q3).
3. **First seen:** `v11_card.jpg` ×4 looks.
4. **Not testable:** sun-wall legibility (contrast measured instead).
5. **Missing:** no Unity print of the chat after V8 (the mockup is the reference).

## 6. Questions (recommendation taken)
- **q1** The cloud: AT-245 changes only Playful dark («the deeper blue looks good»); the other looks keep the decided V9 A lights → **rec: Playful dark = the same TsLight mechanism with 4-5 irregular soft lobes; Premium light/dark + Playful light = V9 A lights unchanged** (one owner, per-look values).
- **q2** Chat context line: DC-313 «You're reading» vs gu1b/V10 «You're looking at · The wall · 3 places in view» → **rec: «You're looking at» over the wall** (AR first, DC-365 reference = gu1b); «You're reading» stays for the card chat.
- **q3** CTA hosts: V9 drew it on the Azu disc + bar ✦ only → **rec: add one lit text button (e.g. «Start the tour») in the CTA crops**, same V9 A recipe, so the Unity round has every CTA form; no new look.
- **q4** gu1b details V10 dropped (search ⇆ filter, AR green dot) → **rec: put them back** (decided reference).
- **q5** Playful comet head ✦ (DC-152) → **rec: draw it** on the Playful comet (light + dark).
</content>
</invoke>
