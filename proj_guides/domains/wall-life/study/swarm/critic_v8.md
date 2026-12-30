# Wall life v8 · second architect's critique (30 Dec, 12:30)

Independent, read-only. I read his own words first (`dev_inputs_30dez.md`, especially «30 Dez, 12:00» and «Chat 11:40/12:00»), then v8 (`_wall-life.md` @ 955a083, line numbers below), the v6 `critic.md` + `audit.md`, `eras_data.md` + its audit, `sources.md` + its audit, the U-LIFE-KIT-1 close (d5761c4: `recipes_sheet.jpg`, `options_sheet.jpg`, `four_looks.jpg`, the round file, progress).

**Verdict in one line.** v8 hears him correctly: the 1755 day, the 4 levels and the 2 tiers are all there, and time is now a real dimension. But the order still builds 7 rounds blind and shows the day in Unity for the first time on 20 Jan. Nothing is planned beyond 12 cm off the wall. Two pieces of the day (R8, the converter) have no builder. So as written it would ship the kit prints with better art pasted in, not the «Avatar/Pixar» day he asked for. Fix the order first (§1-§2), then the gaps (§3-§6). The rest is wording.

---

## 1 · Critical: the day is first seen in Unity on 20 Jan (the v6 critic's §2, still open)
- **Where.** Order table L126-145: rounds 7, 8, 9, 11, 12, 13, 14, 16, 17 are «sem Unity». Unity looks only at L137 (round 10, close A) and L145 (round 18, close B). Round 18 is «the whole day on the tablet on 20 Jan» (L502).
- **Why it matters.** He said animations are the highest risk and must start now (D10, L12). Under this order, the quake/wave/fire beats are never seen moving in Unity until the test session. A bad smoke or wave look on 20 Jan has no days left for a fix. Round 10 also tunes ~25 components × 2 forms (L346) against BFs in one L close. That is the same «one close after blind rounds» the v6 critic flagged (critic.md §2). The «Rasto» (L639) says §2 was carried, but only the round number changed.
- **Fix.** Insert a **vertical slice** right after U-AR-PKG: «U-WL-SLICE-QUAKE · M · Unity». It takes the 16 s quake beat (L433) end to end, with one BF (BF-2), the twin cracks, one fire/smoke flipbook at 2 depths, one haptic pattern and the rumble, on the Panorama and once on the tablet before 5 Jan (L69 already allows short tests). Generalise into readers and components (rounds 7-8) only after he has seen that beat. Split close B: **B1 after round 12** (quake + 1700, ~12 Jan) and **B2** at the end. Round 10 tunes only what the slice did not.

## 2 · Critical: the beauty frames are «passo 0» in words, row 5 in the order
- **Where.** L16 «O passo 0 são os BF» vs order row 5 (L132), which depends on «3 (registos)». L263 says the round writes only `SourceMedia/` + `READY.json` until the contract exists. `study/img/bf/` does not exist on disk yet.
- **Why.** The BF are the only target at the refs' level. The kit prints (`recipes_sheet.jpg`) show tints, a pasted photo in a gold frame, green ellipse «leaves», soft halos over a dark band. The v4 floor (rule 7) is below the bar (critic.md §1). Every component built before the BF are chosen is built to the v4 floor.
- **Fix.** BF-1..5 = **round 0, today**, beside U-AR-PKG. It costs ≈ $1, needs no contract and no Unity (a still has no record). Round 8 (components) and the slice depend on «BF escolhidos», not only round 10.

## 3 · High: the depth he asked for stays timid
- **Where.** L329 smoke at «2 / 6 / 12 cm (token, limited by the max elevation)». L404 «À frente … dentro do token de elevação». `options_sheet.jpg` lift = 0.3-1.2 cm.
- **Why.** He said «não ter medo de mexer na parede», «coisas a sair da parede», «fumo a várias distâncias da parede, não tudo colado». In AR at 1.5-3 m, 12 cm reads as flat. None of the 5 seats (L403-408) lets anything rise above the wall's top edge into the room's air. That is the cheapest big wow: a smoke column climbing 0.5-1 m above the panel, embers drifting toward the viewer, the wave spray crossing the frame line.
- **Fix.** Make the elevation token two numbers: `on-wall` ≤ 12 cm and `breakout` (e.g. 80 cm up, 30 cm out), the second allowed only in the `cinema` form and only for smoke/embers/spray. Add a 6th seat, **«acima»** (above the top edge, Floating), to «Profundidade no dia» before 20 Jan. Prove it in the slice (§1).

## 4 · High: three pieces of the day have no builder
- **R8 «Construção»** is out of the kit (`U-LIFE-KIT-1.md` l.11 and l.13: «R8 → U-WL-MORE», after 20 Jan). Round 13 (L443-451) uses R8 for the grid and the rising arcades and writes «Código —». Either R8 joins round 8 (components: «arcada a subir», «andaime» are already listed at L353) and its code row says so, or the rebuild act is a twin until February.
- **The converter** `tools/wall_content_build.py` does not exist («Em falta» 5, L625). It is a Time round (`_time.md` l.122, U-TL-CONVERT) outside this order. Round 7 (every reader of outside art) depends on it, and so does the ≈ 45 MB budget (L71). Add it to the order with its owner and date, or let round 7 read raw files until it lands.
- **«Em baixo» (under the river, fish)** is ER4 «before 20 Jan» (L409), and the Lab port `under-river.js` now belongs to this domain (L405). Yet no round 1-18 lists it in `Paths`/7-dim; it appears only as words in the quake table (L434) and as «peixe (Fun)» (L349). Give it a row in round 9 (stage seat) or 12.

## 5 · High: haptics are promised but not built at any level
- **Where.** Haptics appear only at L54, L346, L429. Level 2 (L43) lists «som» but no haptic element. There is no haptic token (pattern, strength cap), the quake row (L433) says «+ háptico», and no round's Código/Definições names it.
- **Fix.** Add a haptic element on level 2 (patterns as tokens: `quake-rumble`, `aftershock`, `wave-hit`, a 1-pulse Reduced form) using the kit's existing haptic path (page-build: «motion/sound/haptic from the kit»). Round 7 builds it; the Definições row names the existing haptics key, or states that there is none.

## 6 · High: the 4 levels are real for the code, not yet for him or the visitor
- **Where.** L39-48 plus round 16 (L478-485).
- **Editor.** Before 20 Jan he can only ▶ levels 1-4 in 1.2.7 (L47) and pick a recipe in 3.3.5 «+ Add life» (L481). Components are JSON files in `Kit/Components/` (L354), and moments are hand-written («3.1.5 à mão até depois», L421). He asked «ir compondo animações realmente wow». He cannot compose a component or a moment in the Editor until U-WL-EDITOR after 20 Jan.
  - **Fix.** Round 16 gains one row: «Moment» = an ordered list of `{show, at_s, for_s}` (the C6 shape, L400) with ▶ from any line. It is the cheapest composer and serves levels 3-4.
- **Visitor.** Compose is parked (L509), fine by D3. But its future data `album.compositions[] {base, crop, looks, stickers…}` (L522) is a second shape.
  - **Fix.** State now that a visitor composition = a moment (`{show, at_s, for_s}[]`) + Compose extras. Then «give him practically the whole set» (C10) is free later, and nothing in rounds 8-14 has to change.
- **Level ambiguity.** «Animações» (level 4) are the recipes R1-R14, and moments sit above them, yet the catalog (L177) has a «Componentes» column per recipe while L44 lists different components. Say explicitly: **recipe = level 4 template, use = recipe placed, moment = ordered uses**. Align the catalog's component names with the list at L349-353.

## 7 · Medium: the two tiers hold in the table but not at the edges
- **Where.** L50-55, L346.
- **Authoring cost.** Two hand-tuned forms per component (≈ 25 × 2) plus calm/reduced/still is the biggest tuning load in the plan.
  - **Fix.** `preview` = `cinema` reduced by a rule (first layer only, no breakout, no sound or only the bed, 1 loop), tuned once per element. Only the 1700 ambient components get a hand-tuned preview.
- **Cue gaps.** L55 maps only ambient → preview and `moment` → cinema. It does not say which form these get: the Guide `step` cue (L489), the Editor ▶ in 1.2.7 (needs a preview/cinema switch beside Full/Calm/Reduced), Compose (L54 «melhor fotograma»).
- **Tragedy in preview.** Does a preview of cracks or fire ever run ambiently? L420 implies ambient only between 1700 and 1755. Write the rule: tragic components (R9, R13, R14) have **no ambient preview**; their preview exists only as Compose stills and 1.2.7 thumbnails.

## 8 · Medium: the 7 dimensions are mostly honest, with these exceptions
- Round 11 Código (L421) cites round 3's work, but moments need `MomentRule`, which round 12 builds (L428). That inverts the dependency: 11 should depend on 12, or `MomentRule` moves to round 9.
- Round 13 Código «—» (L451) is false: R8 (§4) and the `light-today` token reader are new.
- Round 1 (L153, L128) is stale. It closed at 12:08 (d5761c4, «finish carried to U-WL-LOOK»), one minute before v8. The correction table (L164-173) is now round 10's acceptance and should move there. The 4-level tree in 1.2.7 (L47) is not in the closed kit, so name its round (10).
- Round 2 says «6.5.x» (L196) while the decision line (L19), the round title and `rounds/U-AR-PKG.md` say 6.4.x. Use 6.4.x.
- The Definições rows «—» across the board ignore haptics (§5) and the 1.2.7 form switch (§7).
- Tempo is honest per round. One gap: the day's sound bed and light are «chama» until 20 Jan, and only the last act has `light-today` (L450). Good. The ambient 1700 preview also needs the clock rule «never after 1 Nov 1755» written at round 9 (L363), not only in round 11.

## 9 · Medium: asks him what the lead should decide; marks the lead's additions blue
- **Questions to take back as 🟢.**
  - Q-DH19 and Q-DH22 (L258-259) are about after the PUB; nothing before 20 Jan depends on them. Make them 🟢, his to veto.
  - Q-DH16 (L257): he asked the lead to «confirm the best way» to organise media (Chat 11:40). Take it as 🟢 with the cross-domain note.
  - ER5 (L453): he already asked for the bridge «if the year is today» (Chat 11:40), so the only open part is the BF-5 look, and that is a BF choice.
  - ER1 (L536): era light is history plus technique, the lead's call.
  - **Left for him:** P6 (where his cloud drive is), ER2, ER3, D12, the BF and the D10 sheet.
- **Lead additions shown as his.** L292 «o Meshy nunca serve para edifícios, árvores, água…» sits under 🔵 P2, but those are not his words: make it 🟢. L515 C10 «sem autocolantes» on a tragedy frame is the lead's, against his D3 «stickers e música»: keep it 🟢 and say it applies only to 1755 frames.
- **Two to scope instead of asking.** Round 4 «depende P6, Q-DH16» (L131) blocks on him. Run the decided half now (LFS rules, one root, DH-16 move); only the backup waits for P6.

## 10 · Low: readability and repetition
- **«Rasto»** (L628-662, 35 lines of A12/B5/C4 ids) is for the auditors, not him. Move it to `study/swarm/rasto_v8.md` and keep one line pointing there.
- **The licence rule** is written 4 times (L57-65, L104 step 4, L561 S5, L554 Torre). The Cristo Rei appears 5 times (L408, L453, L551, L555, L626). Keep one home for each and link to it.
- **Too many id families** for one reader (R, E, ER, BF, C, D, P, S, Q-DH, DH, MD, G, A/B). In the doc he reads, drop ids that he never answers (C1-C14, S1-S5, A/B) and keep words.
- **L2 is stale:** the decision page is `wl7/index.html`, a «rascunho local».
- **No calendar.** 18 rounds in 21 days with no dates. One line per round with a target day (and the 5 Jan / 12 Jan / 20 Jan gates) would show him whether the day fits.

## What is right (keep)
The day as the spine (L11, L391-455) with the real science (L299, L438). Time as `when` on every use and record, with eras as clock stops, never a 3rd list (L207-213, L528). The one-owner `Kit/` (L377). The 4-way media table (L82-88). The data homes table with the three trees and «época is never a folder» (L235-242). Street View/3D Tiles as a rule, not a question (L560). The «what he does outside» list (L602-618).

### Notas
