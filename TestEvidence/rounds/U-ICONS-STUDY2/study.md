# U-ICONS-STUDY2 · icons and buttons: best practice, his references, state pairs, mood, the state matrix (23 Dec)

Read-only study, no Unity. It extends the first study (`TestEvidence/rounds/U-ICONS-STUDY/study.md`) and the existing mockup `proj_guides/_4.2_TileStories_Lab/design_review/icons_pick.html`. The developer's correction of 23 Dec applies: no mockup from zero. Every state starts from today's kit tokens and parts, and only the gaps get a proposal.
Mockup: the same page, extended in place, with prints in `design_review/icons_pick/`: `pick_01..07.jpg` (whole page), `v2_ref_<feature>.jpg` (16 feature rows), `v2_pairs`, `v2_ar`, `v2_mood`, `v2_anim`, `v2_matrix.jpg`, plus `kit_*_today.jpg` (crops of the decided prints used as «today» in the matrix).

## 1. Best practices (sources at the end)

| Topic | What the guidelines say | For us |
|---|---|---|
| Stroke and size | Lucide and Tabler use a 24 grid, a **2 px** uniform stroke, round caps and joins, 1 px safe zone, ≥ 2 px between parts, 2 px corner radius. Phosphor's regular weight is ~1.5 and its bold ~2.25 on the same grid. Apple: every icon in an app has the same size, detail level and **stroke weight**. Hit target ≥ 44 pt (Apple) / 48 dp (Material). | Our kit already draws on 24 (`TsIcon`: `k = size/24`), Premium 2. **Normal = 2 in every look; bold = 2.6.** The disc is 40 px (target 48) and the icon 20 px. |
| One icon per meaning | Apple: «an icon expresses a single concept»; use familiar metaphors; text in an icon only when essential (and localise it). | Done by the registry (study 1). New: «360» digits are OK (they need no translation); the letters «AR» are not used at button size. |
| Selected state | Apple: the fill variant is for selection (tab bars). A selected appearance is only needed where the control does not show selection itself. Material: an icon toggle swaps outlined/filled, or the container fills. | We decided on 23 Dec: **the same drawing, bold**, never a second drawing; the kit's face (`disc-chosen`) shows the selection. |
| Toggle pairs | Material `IconToggleButton(checked)` swaps the painter on state. Apple's **Replace** effect animates between 2 symbols. SF **slash** variant = unavailable/off. | The registry stores `{off, on}` per feature. An action pair shows what a tap does (play/pause). An on/off toggle keeps its drawing and uses the chosen face. The slash variant means «unavailable». |
| Animated icons | Apple: use animations judiciously and with a clear purpose. Pulse/variable colour for ongoing activity; closed-loop designs play «seamless, continuous». | Smooth infinite loops: the last frame joins the first (ping-pong or a cyclic path). The «Reduce motion» setting shows the rest frame. Only ongoing activity loops (scanning); a feature icon loops only while it is offered. |
| AR status | Apple HIG AR: coaching for initialisation and relocalisation; tell people when tracking fails; friendly words, not «tracking»; let people cancel relocalisation; the AR glyph is only for launching AR. | One family: the camera corners (AR-13) + one sign inside per state. «Searching» animates; the others are still. |
| Warning / offline | Apple multicolour: intrinsic colour «to enhance meaning» (e.g. red trash.slash); otherwise system tint. WCAG 1.4.11: state cues ≥ 3:1; disabled controls are exempt. Colour is never the only cue. | Premium: mono icon, state colour in the status disc + halo (AT-268, as today). Playful: the icon itself may carry a **meaning colour** (yellow warning, orange offline slash, red error). |
| Playful vs minimal | Apple: consider your app's tone when animating; palette/multicolour modes exist for expressive apps. Material 3 Expressive: shapes morph on press/select. | Premium = monochrome, hierarchical at most (20 % tint fill, as in before/after). Playful = the hand-drawn **disc** and the gold sparks carry the personality; the **icon keeps the normal weight**; colour only where it means something (states); an optional decorative layer per feature (e.g. Stories' stars) only in Playful. |
| Button states | Material state layers: hover 8 %, focus 10 %, pressed 10 %, dragged 16 %; one state layer at a time; disabled shows no state change. Apple: every custom button has a press state; one or two prominent buttons per view. | The kit already has press (0.95 scale, 92 %), disabled (42 %), focus ring, CTA, chosen and CTA+chosen. The gaps are listed in §3. |

## 2. His references → recommendation (one per feature)

| Feature | His ref (file) | Recommendation |
|---|---|---|
| 360 | «360°» + orbit arrow (ref_76) | **His ref**, digits drawn in stroke (the kit has no text in icons). Dense at 20 px but readable. |
| Before / after | dashed half + solid half + arrows (ref_77) | **His ref**, solid half = 20 % tint |
| Fit (zoom reset) | box + 4 arrows from the centre, dotted shafts (ref_78) | **His ref** |
| Guided tour | person + speech bubble (ref_79) | **His ref with a neutral figure** (the ref shows a woman in a suit; HIG asks for inclusive figures) |
| Turn your phone | phone + orbit arrow (ref_80) | **His ref** (≈ today's `turnPhone`, arrow at the front) |
| CC | «CC» in a rounded rectangle (ref_81) | **His ref** (rounder than today's `cc`) |
| About | «i» in a circle (ref_82) | **His ref = `info`**, no change |
| Stories | open book + sparkles (ref_83) | **His ref; the sparkles only in Playful** (✦ is the Guide's mark; in Premium it reads «AI story»). This is the first «mood» layer. |
| Guide ✦ | filled 4-point star (ref_84) | **His ✦ in stroke**. Chosen = bold (not filled); filled stays the CTA light's spark. |
| Games | chess knight (ref_85) | **Knight, simplified**. To his question «parece bem?»: yes. It is the best-known «thinking game» sign, and it frees the star (which also means vote and collect, R5). |
| Send | paper plane, stroke (ref_86/87) | **His ref** (today's `send` is the kit's only filled icon) |
| Filters | 3 lines, filled knobs (ref_88) | **His ref with open knobs** (filled knobs are ~3× heavier than the other icons) |
| Sort | shorter lines + down arrow (ref_89) | **His ref** |
| Explore | binoculars (ref_90) | **His ref** (frees `list`) |
| AR | cube with «AR» inside camera corners (ref_91) | **His cube in the corners, no letters** at button size. Letters only ≥ 32 px (AR entry screen). |
| Warning | mono (ref_92) + yellow (ref_93) | **Premium mono in the status disc; Playful yellow** |
| Offline | wi-fi struck (ref_94) | **His ref** (replaces the struck cloud; the cloud stays «cloud content»). Playful: orange slash. |

New rows on the page: state pairs (play/pause, light/dark = moon in light mode, screen/wall, full screen, CC on/off, sound), AR status (ready, searching (animated), point at the wall, wall found, limited, relocalising, lost), and error as a third mood icon.

Animated loops: on the wall **4 frames** × 220 ms (the arrow approaches, then restarts far and faint); Compose **6** × 180 ms (2 stars in counter-phase); Animate **8** × 150 ms (the ball goes there and back, 2 bounces, squash); AR searching **8** × 160 ms (the line sweeps with a cosine ease, plus a faint trail). The chosen state is bold in every frame.

## 3. Button state matrix (4 looks), today → proposal

Looks: Premium light / dark, Playful light / dark. «Today» is the kit's token or part; a proposal appears only where something changes.

| State | Today (all 4 looks) | Change | Token / part |
|---|---|---|---|
| Normal | `disc-normal` (raised n2). The icon stroke is 2 in Premium. In Playful the theme stores `--ts-icon-stroke` 3 px × `--ts-icon-stroke-scale` 0.6 = 1.8, but the mockups drew Playful at 3, and the light disc uses `--ts-disc-light-icon-stroke` 2.4 at rest | **Playful normal = 2** in the token itself (drop the 3 × 0.6). The light disc goes back to normal at rest | `--ts-icon-stroke`, `--ts-icon-stroke-scale`, `--ts-disc-light-icon-stroke` |
| Pressed | scale 0.95 + 92 % opacity; the icon does not change | keep. On a chosen button, only the scale changes and the bold stays | `--ts-press-scale`, `--ts-press-opacity` (TsTap) |
| Chosen · ring (sub-row, filters) | accent ring outside + accent icon, normal weight | **+ bold 2.6** | `+chosen`, `--ts-line-outline-chosen-width/-gap`; **gap: `--ts-icon-stroke-bold`** |
| Chosen · strong face (nav bar, discs) | strong face (accent or group hue). Only the nav bar is bold (`--ts-navbar-stroke-bold` 2.6) | **+ bold 2.6 everywhere** | `--ts-el-disc-chosen`, `ButtonStateRule.StrongOf`; **gap: bold outside the nav bar** |
| CTA | Premium: gold outline 2 px + halo. Playful: CTA brush 2.2 + gold sparks. Icon normal | keep | `--ts-el-disc-cta`, `--ts-line-outline-cta`, `--ts-halo-cta`, `--ts-hand-cta` |
| CTA + chosen | strong face + gold + halo (the open Guide ✦) | **+ bold** | `--ts-el-disc-cta-chosen` |
| Disabled | everything at 42 %, no press, no halo | keep | `--ts-surf-disabled-alpha`, `DiscState.Disabled` |
| Disabled + chosen | `DiscOf` returns Disabled before it looks at the state, so the chosen look is lost | **chosen face at 42 %** | **gap: a DisabledChosen case in `ButtonStateRule.DiscOf`** |
| Toggle off / on | `Form = checked` + `TsPressable.Checked`; no drawing pair | on/off: on = chosen + bold; action pair: swap the drawing, face stays normal | **gap: `TsIcons.Pair(off,on)`** |
| Focus | `TsRing` outside, look's gap and width | keep, plain ring in Playful too (reads as focus, not CTA) | `TsRing`, `--ts-focus-gap`, `--ts-focus-width` |
| Text CTA button | `TsButton` kind cta, same gold | keep | `TsButton` |

Gaps, in short:
1. `--ts-icon-stroke-bold` (2.6) and `TsIcon.Bold`, switched on by `ButtonStateRule.Strong(state)` in `TsPressable.ShowState`. The nav bar's own pair 1.8/2.6 folds into it.
2. The Playful normal weight: `--ts-icon-stroke` 3 px × 0.6 → 2 px direct. Also the `TsIcon.cs` header says «Playful dark 0.8» but the theme has 0.6 in both modes: fix that drift. The light disc's 2.4 at rest goes back to normal.
3. `TsAnimatedIcon` passes the bold stroke to every frame.
4. `TsIcons`: `Pair(off,on)`, `Frames` + timing, and `Mood` per look (states only: warning, error, offline, AR limited/lost; plus an optional Playful decorative layer such as the Stories stars).
5. A DisabledChosen case in `ButtonStateRule.DiscOf`.
6. New drawings: the 15 reference redraws above, `moon`, `collapse`, the 6 AR-status signs, `error`, and the 4 loop frame sets.

## 4. Card families that need icons (ontology)

The ontology lives in `proj_guides/_3.2_POI_Card_Navigation.md` §2.1-2.2 (L1 family = the visitor's intent, L2 kind, L3 instance). About / Stories / fun facts / games are already sorted there: fun_fact is a **kind** inside About, not a family.

Families shown in the nav, each with one icon in the registry:
- about = `info`
- media = `image`
- guides «Listen» = `headphones`
- stories = his book
- ar = `onWall`
- play «Games» = knight
- visit = `pin`
- community = `people`
- meta «Sources» = `sources` (at the end, not in the nav)

navigation (`grid`) is internal.

DC-323 (the `story` block moves from About to Stories) was still open in `decisions/detail-card.md:316` and `domains/detail-card/_todo.md:8`; the developer approved it today. It changes no icon: the block simply shows the Stories icon. Nothing else to do on the ontology for icons.

## 5. Risks / not verified
- 360 at 20 px is the densest icon on the page. If it reads poorly on the device, fall back to a 16 px «360» with the orbit only. The same check applies to the knight.
- The mood colours (yellow #F6C945, orange #F0894A, red #E5533D) were not measured for contrast on the real pixels (sun wall); they go through `--ts-halo-state` and need new tokens.
- The page's look swatches are CSS copies of the decided prints, not Unity captures. The matrix shows the real decided prints above the table as the reference.

## Sources
- Lucide icon design guide: https://lucide.dev/guide/design/icon-design-guide
- Tabler icons (24 grid, 2 px): https://tabler.io/icons
- Phosphor icons (weights; stroke values from its published 256-grid assets, not re-fetched): https://phosphoricons.com/
- Apple HIG, Icons: https://developer.apple.com/design/human-interface-guidelines/icons
- Apple HIG, SF Symbols (variants, rendering modes, animations): https://developer.apple.com/design/human-interface-guidelines/sf-symbols
- Apple HIG, Buttons (44 pt, press state, prominence): https://developer.apple.com/design/human-interface-guidelines/buttons
- Apple HIG, Augmented reality (coaching, relocalisation, the AR glyph): https://developer.apple.com/design/human-interface-guidelines/augmented-reality
- Android / Material 3 icon buttons and toggles: https://developer.android.com/develop/ui/compose/components/icon-button
- Material 3 state-layer values (Flutter gen_defaults state.json): https://flutter.googlesource.com/mirrors/flutter/+/e09862d718f1c2b111434c2f8787f8b5e8524bfc/dev/tools/gen_defaults/data/state.json
- Material states (one state layer at a time, disabled shows none): https://m2.material.io/go/design-states
- WCAG 2.2 SC 1.4.11 Non-text Contrast: https://www.w3.org/WAI/WCAG22/Understanding/non-text-contrast.html
