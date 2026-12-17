# V9 · Guide AI panel + CTA + effects · review and improvement mockup, 4 looks · plan sheet
Worker, 17 Dec · round §9 «V9» (fc5cd20) · study only (no Unity, no Lab src) · plan gate: waits for the go.

## 1. What I start from (base)
- **Decided glass = V8** (AT-240/241): rim, drop, faces, glints per look; Unity has it (b659079).
  ![V8 decided](img/v8_final_DECIDED.jpg)
- **Guide AI panel today (Unity, C5 p2, AT-221/228/231):** the Live panel = the gradient cloud in motion (TsLight › SectionGlass: 3 lights, 24 s), gold comet on the edge (RimSweep + CometRule, 1 turn / 9 s), Premium light cream/gold, Premium dark black + gold, Playful dark navy → warm gold, no grain. Prints `TileStories/TestEvidence/U-CL/c5/p2_after/demoguide_*` (taken **before** V8: the panel still wears the old glass).
  ![today Guide ×4](img/today_demoguide.jpg)
- **Its decided design (DC4, 9-10 Dec):** Live state over CTA, comet + breathing lights + voice glow, states rest/think/speak/show/offer, live veil.
  ![DC4 live panel, comet strip, veil looks](img/dc4.jpg)
- **CTA today (C5 p1/p2, AT-25/43/192/221/229):** gold ring + gold halo (Premium), hand line `cta` + halo + burst strokes (Playful). Sheet a (decided base) of `at1/u_cl/c5_cta_states.jpg`:
  ![CTA states today](img/c5_cta_states_a.jpg)
- **The developer's 4 references** (`design_examples/glass_guide_cta/`) + the AT-221 Playful-dark gradient ref:
  ![refs](img/refs.jpg)
- **Mockup base to reuse:** `proj_guides/design_examples/glass_panels/v8_mock/mock.html` (the V8 page: wall, phone frame, 4 looks, the decided glass in CSS). The Lab is NOT the base (it does not carry V8; rule 7).

## 2. Feature search (queries, timeline, prints opened)
**Queries:** decisions `app-tab.md`, `detail-card.md`, `styles.md`, `navbar.md`, `guide-voice.md` for live|comet|cometa|aurora|nuvem|deriva|luzes|halo|CTA|dourad|gold|veil|véu; `git log --all -i --grep` same words + TsLight|gradient cloud (60 commits read by subject); code `class TsLight|TsHalo|GlowRule|CometRule|ButtonStateRule|LiveStateRule|TsReadAlong|TsShowFrame|TsAvatarButton`, shaders RimSweep/SectionGlass; Lab `lab_src/src` comet|aurora|liveLight|breath (19 files); `EDITOR_INDEX.md` 1.2.5/1.2.7/1.2.10; `___todo.md`, `__mixed_TODOs.md`, `domains/*/_todo.md`; Refresh §10.

**Timeline (oldest → newest; the newest wins, older details kept unless dropped):**
| Date | ID / print | What it says (kept detail) |
|---|---|---|
| early Dec | `___todo.md` l.89 | Dev: Guide panels «black and too flat… more light, smooth, immersive, technological, with some light» → the reason for Live |
| 05 Dec | ST-07, ST-08, ST-30, ST-32 (V7c/V7d3) | Nuvem/Deriva = glass options, off by default, stopped by Reduce motion; Aurora = a Glass-material option, on the guide panels in every style; Balloons dark opaque without Aurora (ST-32, unconfirmed) |
| 07 Dec | AT-25, AT-43 (OT2-OT5) | CTA = normal button lit: gold ring/halo, a bit bigger and lifted; CTA+Selected hierarchy; glow values per style × mode |
| 07 Dec | AT-24, AT-41/42 | direction highlights (edge chevron, edge glow, burst label) gold |
| 08 Dec | ST-83 | «Aurora… do not advance; least work» (Lab) |
| 08 Dec | NB-13/18/55/58 | lit ✦ CTA bigger, lifted 1/3, never deforms the bar; Premium-light ✦ darker gold |
| 09 Dec | DC-55, DC-61, DC-72, DC-75 | Panel › CTA lit = App-tab state; Guide CTA effects always gold; offer signature ✦; avatar keeps CTA glow when Selected/speaking |
| 09 Dec | DC-92/95/101/106/115 | recorder gold; «Gold ink» for thin marks on light panels |
| 09-10 Dec | DC-150..161 (DC4 `dc3/g4_*`) | Live state; comet 1 turn / 9 s, CTA ring thin in Live, Gemini multicolour rejected; 3 breathing lights 24 s, paper shapes + ✦ head in Playful; states rest/listen/think (2 comets 2.4 s)/speak/show/offer; Reduce motion = CTA panel, lights still; live veil; Unity reuses RimSweep/SectionGlass in TsLight; Editor 1.2.7 Normal·CTA·Live, 1.2.10 Aurora + Live light Comet·Still·Off |
| 10 Dec | DC-173/175/191/217/221/264 | camera corners gold; read-along comet tail; Azu trail comet; ONE Comet effect (1.2.5); gold block bar |
| 10 Dec | 0edb178 U-DC13, 92200aa | Unity Live panels (one light both styles, comet with glow); TsLight moved to the App tab |
| 15 Dec | cd90ba3 U-AT5 | kit option «comet on the hand line» (Playful) |
| 16 Dec | AT-192 | glows read from the theme (GlowRule, TsHalo) |
| 17 Dec 00:20 | AT-216 | world bars: no gold aura; glow neutral; gold only as Premium's thin edge |
| 17 Dec 01:00 | AT-217 | gold = CTA + AI Guide only (full list of guide gold pieces); direction highlights stay gold |
| 17 Dec 02:38 | dfda1c4 C5 p1 `c5_cta_*.jpg` | CTA option sheets a/b |
| 17 Dec 08:20 | AT-221 (+ ref `ref_guide_panel_yd_gradient.png`) | Playful dark Guide = deep navy → warm gold soft gradient; Premium Guide = black + gold; CTA = (a) today's ring + halo, outline thinner and less white; Selected less bright in dark |
| 17 Dec | AT-223, AT-227, AT-228, AT-229, AT-230 | control relief; dark accents ivory/sky; Live light colours per look (owner TsLight); CTA hand line weight/ink |
| 17 Dec 09:40 | AT-231 | NO grain; ground = the gradient cloud in motion in every look (DC-152 3 shapes 24 s, DC-161 Comet·Still·Off, ST-30, ST-07; Reduce motion stops) |
| 17 Dec 10:35 | f21ff3e C5 p2 `c5/p2_after`, `p2_drift` | built in Unity |
| 17 Dec | AT-233..240 (V8) | flat faces, volume from the edges; V8 glass decided per look |
| 17 Dec 13:50 | AT-241 | V8 accepted; sizes stay; next = this review with the 4 references |

**Found, brief missed:** DC-150/153/154/155/157/160/161/217 (Live state, states, Reduce motion, veil, Unity owner, Editor rows, the one Comet), AT-24/41 (direction highlights), AT-25/43/192/216/223/229 (CTA look and glows), NB-13/18/55/58 (the bar's lit ✦), ST-08/32/83, `___todo.md` l.89, U-AT5 option «comet on the hand line».

**Prints opened:** `v8_final_DECIDED.jpg`; `c5/p2_after/demoguide_*` ×4; `dc3/g4_live_panel.jpg`, `g4_live_strip.jpg`, `g4_veil_looks.jpg`; `at1/u_cl/c5_cta_states.jpg`; the 4 references + `ref_guide_panel_yd_gradient.png`.

## 3. Duplication audit (one home each)
| Element | One home (Unity · Lab) | Note |
|---|---|---|
| Moving light (cloud) | `Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs` + `SectionGlass.shadergraph` · Lab `components/surfaces.js` | one home confirmed |
| Comet | `Ui/Effects/Comet/CometRule.cs` (+ RimSweep in TsLight) · Lab `core/effects.js` | one home confirmed (DC-217) |
| Live states | `Light/LiveStateRule.cs` | one home confirmed |
| CTA ring/halo | `Surfaces/TsHalo.cs` + `Theme/Rules/GlowRule.cs` + `Buttons/ButtonStateRule.cs` | split by design (shape / values / state); no merge |
| Read-along, show frame, avatar | `TsReadAlong`, `TsShowFrame`, `TsAvatarButton` | out of the mockup's change set, only reviewed |
The mockup copies none of them into a page: it shows the decided look in CSS on the V8 page; the Unity path names these owners.

## 4. Components: decided image + the 4 dimensions
| Component | Newest decided print(s) | design | code (Unity owner) | Editor | data |
|---|---|---|---|---|---|
| **Guide AI panel (Live)** | `today_demoguide.jpg` (AT-231), `dc4.jpg` (DC-150..155), `v8_final_DECIDED.jpg` | V8 panel glass per look + the moving gold cloud behind a frosted face + the comet on the V8 rim | TsLight (SectionGlass, RimSweep), LiveStateRule, CometRule, TsVolume/TsGlint (V8) | 1.2.7 Panel states (Live), 1.2.10 Aurora + Live light | theme tokens `--ts-live-light-1..3`, `--ts-live-comet-width`, `--ts-rim-band`, durations; V8 glass tokens |
| **CTA light** | `c5_cta_states_a.jpg` (AT-221 (a)), V8 lit disc «On the wall» | the V8 control rim turned gold (graded) + a soft warm glow outside, no blob; Playful hand line `cta` + burst | TsHalo, GlowRule, ButtonStateRule, TsRoughFrame (Playful) | 1.2.3 Elements › states (read only) | `--ts-glow-*`, `--ts-cta-halo`, `--ts-cta-line`, `--ts-hand-cta` |
| **Effects (comet, breathing lights, halos, veil, gold rules)** | `dc4.jpg`, AT-217 list | one gold language: neon rim + warm glow; lights behind glass; Reduce motion still | CometRule, TsLight, TsHalo, TsReadAlong, TsShowFrame | 1.2.5 Effects (Comet read only) | same tokens; nothing new unless picked |

## 5. Decisions checklist (planned treatment; the report repeats it with the print that shows each)
| ID | What it says | Where in the plan · which image |
|---|---|---|
| AT-217 | gold = CTA + AI Guide only | every section; check «no gold elsewhere» on each page print |
| AT-221 | Playful dark navy→gold, Premium black+gold Guide; CTA (a) thinner, less white | §6 A1/A2, `refs.jpg` (ref_yd) |
| AT-231 | no grain; moving cloud in every look | §6 A1 + motion strip |
| AT-233..AT-240 | flat faces; V8 glass per look | §6 base frame, `v8_final_DECIDED.jpg` |
| AT-241 | sizes stay; review with the 4 refs | §6 options B-D, `refs.jpg` |
| AT-228 | Live colours per look | §6 A1 |
| AT-229/223/227/230 | CTA hand line, control relief, dark accents, control relief tokens | §6 A2 (kept as is unless improved) |
| AT-25, AT-43, AT-192 | CTA hierarchy + glow values from the theme | §6 A2 states row |
| AT-216 | no gold aura on world bars | kept as is (bars not gold in the frame) |
| AT-24, AT-41/42 | direction highlights stay gold | N/A: wall/world, out of this frame (named in the review list) |
| DC-55, DC-61, DC-72, DC-75 | Panel CTA state; Guide CTA always gold; avatar keeps glow | §6 A2 (avatar CTA + Selected) |
| DC-92/95/101/106/115 | recorder + Gold ink | §6 review table (kept as is; veil frame shows the recorder) |
| DC-150..155 | Live state, comet, lights, states, Reduce motion, veil | §6 A1 + motion strip (rest/think/speak) + Reduce motion frame |
| DC-156, DC-173, DC-221 | show = gold bar / corners | review table, kept as is |
| DC-157 | Azu stays, the comet stops on the side of the thing | review table, kept |
| DC-160, DC-161 | Unity owner TsLight; Editor rows | §4 code/Editor columns |
| DC-175, DC-264 | read-along gold tail | review table, kept |
| DC-191, DC-217 | one Comet effect (trail too) | §6 A1 (the same comet), review table |
| ST-07, ST-30, ST-32, ST-83 | Nuvem/Deriva options; Aurora on guide panels; | §6 A1 = Aurora on (ST-30); [!] ST-32 «Balloons dark opaque, no Aurora» conflicts with AT-231 (newer wins: moves in every look) |
| ST-08 | AI icon ink on light glass, gold on dark | §6 A2 (✦ disc) |
| NB-13/18/55/58 | lit ✦ bigger, lifted, no deform; dark gold in Premium light | §6 A2 bar ✦ |

## 6. The mockup (what the page shows)
Page `design_review/v9_guia_cta.html` (PT-PT, `design-study` §2 shape), built from a copy of the V8 mock (same wall, phone 390 × 844, V8 glass CSS per look); captures by Playwright at 2× (≤ 2 browsers; no Unity, no lock).
1. **Review table (first):** every piece (Live panel, comet, lights, veil, avatar halo, CTA ring/halo, bar ✦, chips, recorder, read-along, show bar/corners, trail) → today | decision | keep / improve, one line each.
2. **A · Recomendado (4 looks, one integrated phone each):** card Guide panel at rest (Azu, «Try asking» chips, ask bar), the lit ✦ in the bar, a CTA button and a CTA disc, beside V8 panels.
   - A1 Guide panel = the V8 panel of its look whose face is **frosted glass over the moving gold lights** (ref «frosted over gold lights»): the lights live behind, the face stays flat and even (AT-233), the words sit on the frost; the comet runs **on the V8 rim** as a gold neon line (ref «gold neon»), warm glow outside only. Colours AT-221/228 (Premium light cream/gold, Premium dark black + gold, Playful dark navy → warm gold; Playful light = Premium light's + the hand line).
   - A2 CTA = the V8 control rim turned **gold neon** (graded: bright at the top, fading at the foot, thin per AT-221), a soft warm glow outside, no blob; Playful keeps the hand line `cta` + burst strokes on the hand line.
   - Motion: a 4-frame strip per look (0 · 6 · 12 · 18 s of the 24 s cycle, comet at 0 · 2.3 · 4.5 · 6.8 s like DC4) + think (2 comets) + Reduce motion still; a short webm clip if Playwright records it.
3. **Options (one change from A each, Premium dark + Playful dark first, light looks after):**
   - B · clear glass over a warm moving gradient (ref 3; colours held to gold/navy per AT-221, never pink/purple in Playful dark).
   - C · fluted («fractal») glass face (ref 4) over the same lights.
   - D · today's comet (thin ring, CTA ring stays) on the V8 panel, as the control.
4. **Final integrated mockup** (A + picks) and the Unity path per piece (owners in §4; new tokens only if picked, e.g. `--ts-live-frost`, `--ts-cta-rim-*`).
5. Four dimensions on the page: design · Editor (1.2.5/1.2.7/1.2.10 rows, names from the current `EDITOR_INDEX.md`) · code (folders from disk) · data (theme tokens only).
Contrast checked on the final pixels (worst light under the text; main ≥ 7:1 on Guide panels per 1.2.10 «capped so the words keep 7:1», secondary ≥ 4.5:1).

## 7. Five answers
1. **Replaces / beside:** nothing until the pick; the Live look in TsLight/CometRule/TsHalo stays; the f-studies are not touched.
2. **Ambiguous in the brief:** «what to improve now that buttons and panels are final» → I read it as: put the Live/CTA effects on the V8 rim and face (not a new panel). Ref 3's pink/purple vs AT-221 → only as option B, held to gold/navy.
3. **First seen (default, fresh):** the card's Guide panel at rest with its comet and lights moving; the lit ✦ in the bar.
4. **Not testable:** «wow»; the cost on the tablet (DC-160 spike) — named as a Unity risk.
5. **Missing:** a Unity print of the Guide panel AFTER V8 (today's prints are before it); the mockup's A frame stands in for it; SWEEP will print the real page.

## 8. Questions (recommendation taken, I keep going after the go)
- q1 ST-32 (Playful dark opaque, no Aurora) vs AT-231 (cloud in every look) → **AT-231 (newer)**.
- q2 Ref 3 colours (orange/pink/purple) → **option only, held to gold/navy** (AT-221 «never plum/purple»).
- q3 Comet in Playful: on the hand line (U-AT5 option) or on the V8 rim inside it → **on the hand line** (AT-238: glints drawn ON the hand line).
