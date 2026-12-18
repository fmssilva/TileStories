# U-CL GUIDE · plan sheet · the V11 Guide AI panel + CTA in Unity, 4 looks (AT-247)
Worker, 17 Dec. Plan gate: nothing is built before the go. Order (AT-247): (1) theme tokens + kit owners → (2) App-tab demo page = V11, mockup | Unity sheets ×4 + diff list → (3) only then the clients ×4.
`V` = `../../../_4.2_TileStories_Lab/design_review/at1/v11/` (the only look reference) · `U` = `../../../_4.2_TileStories_Lab/design_review/at1/u_cl/` (today's Unity prints, for contrast only).

## 1. Base (what exists, read on disk)
| piece | owner today (path under `TileStories/Assets/Framework/`) | state |
|---|---|---|
| theme tokens | `Services/Runtime/Resources/TileStories/Themes/Theme.default.asset` → generated `Services/Runtime/Ui/Theme/Generated/Theme.default.uss`; Unity-ahead rows in `design_review/unity_ahead_tokens.md` | V8 faces (AT-240), C5 p2 Live colours (AT-228/231) |
| Live light (lights + comet + Playful ✦ at the head) | `Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs` (`Live()`, `Step`, `PlaceStar`), `LiveStateRule.cs` (moods, 9 s / 2.4 s / 24 s tokens), `SectionGlass.shadergraph` (3 round lights, 13/17 s prototype paths, **shared with the card's section sheets** `Card/Runtime/Sheet/Screen/SectionSheets.cs:132`), `RimSweep.shadergraph` | exists; **no frost layer, no cloud, lights ≠ V9 A paths** |
| comet + ✦ | `Services/Runtime/Ui/Effects/Comet/CometRule.cs` (`StarAtHead` = Playful && !Reduce), `TsComet.cs`; hand-line comet `TsRoughFrame.CometAt` (U-AT5 f16 option, set only by DemoGuide study) | ✦ exists (DC-152 already built) |
| panel faces, V8 rim/drop/glints | `TsSurface`/`TsPanel`/`TsVolume`/`TsGlint`, `VolumeRule`, `GlintRule` | V8 (U-CL VOL) |
| CTA light | `Services/Runtime/Ui/Components/Surfaces/TsHalo.cs` (Premium: flat gold `Band` ring + halo; Playful: rim + glows + sparks), `GlowRule`, `ButtonStateRule`, `TsPanel.Cta`, `TsIconButton.Cta`, `TsAvatarButton` | flat ring (V11 = graded gold) |
| nav bar ✦ (card bar Guide disc, world bar centre CTA + Selected) | `Ui/Components/Nav/TsNavBar.cs`, `NavBarLookRule.cs` | exists |
| chat bubbles | `Ui/Components/Talk/TsBubble.cs` + `Talk.uss`; **flat Mine/Azu paint lives in the client** `Guide/Runtime/Ask/Screen/GuidePanel.uss:40-48` (rule 8 breach) | move to kit |
| read-along | `Ui/Components/Type/TsReadAlong.cs`, `--ts-read-head/-tail` | = V11 values already |
| Guide panel composition | `Guide/Runtime/Ask/Screen/GuidePanelView.cs` (TsPanel solid + Live + Cta = Lit; head, context, try, chips, thread, ask bar) | one composition, 3 places |
| clients | `AppShell/Runtime/Main/GuidePanelHost.cs` (Card, Floating), `MainScreenHost.cs:436` (Mini), `CardAskOfferView.cs:81` (Live bubble), `Guide/Runtime/Tour/Screen/GuideMiniFace.cs`, `GuideCardStrip.cs`; gallery DemoGuide `Services/Dev/ComponentGallery/ComponentGalleryDemoPages.cs:150`, Talk page `ComponentGalleryPages.cs:886` | |
| demo-page precedent | `ComponentGalleryV8Page.cs` + `ComponentGalleryHarness.Page.DemoV8` + `DemoPagesGalleryTests.Prints_V8Demo` + `plans/U-CL-VOL/v8_sheets.py`, `seen_alpha.py` | |
| Editor | 1.2.7 Live, 1.2.10 «Aurora», «Live light» (`TsLight.Aurora`, `TsLight.LiveLight`) in `PoiEditor/EditorIndex.json` | values only |

Today in Unity (contrast): ![DemoGuide today](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg)
![Guide over the wall today](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/sweep_guide_after.jpg)

## 2. Feature search (§2)
**Queries:** `decisions/*.md` for AT-21[7-9]|AT-22[0-9]|AT-23[0-9]|AT-24[0-7]|DC-15[0-5]|DC-161|DC-288|DC-290|DC-313|DC-342|DC-348|DC-36[2-5]|ST-07|ST-30|LY2-34|NB-99|Live|Aurora|nuvem|cloud|comet|cometa|CTA|frost|fosco|gold ink; `git log --all -i -E --grep "V11|V10|V9|Guide panel|cloud|nuvem|comet|CTA"`; `grep` (code) TsLight|CometRule|TsHalo|TsBubble|GuidePanelView|CometAt|--ts-live-|--ts-gold-ink|--ts-guide-label|--ts-cta-|SectionGlass|.Glass(; `___todo.md`, `__mixed_TODOs.md`, `domains/*/_todo.md` for V11|U-CL GUIDE|cloud (no hits); `plans/V11/plan.md` + its checklist; `v11_mock.html` CSS read line by line. **Prints opened:** all of `V` (card, chat, cta, motion, chat_motion, contrast), `U/kit/DemoGuide.jpg`, `U/sweep_guide_after.jpg`, `U/v8_unity_premium_light.jpg`.

**Timeline (newest wins):**
| date | ID / commit | kept detail |
|---|---|---|
| 05 Dec | ST-07, ST-30 | cloud/drift stops with Reduce motion; Aurora on the Guide panels |
| 10 Dec | DC-150..155, DC-152, DC-161 | Live states; 3 shapes 24 s; **Playful ✦ at the comet head**; Live light Comet · Still · Off |
| 11-14 Dec | DC-288, DC-290, DC-313, DC-342, DC-348, DC-356, DC-362..365, LY2-34 | flat messages; gold underline; head words; 40 % ceiling; pill; fade; grab; gu1b = reference |
| 17 Dec | AT-217 / 221 / 227 / 228 / 229 / 231 | gold = CTA + Guide; dark accents ivory/sky; Live colours per look; CTA hand line 2.6/2.4; **no grain, gradient cloud in motion** |
| 17 Dec | AT-233..241 (VOL, 4ca7187 → V8 in Unity) | flat faces, V8 rim/drop/glints, sizes stay |
| 17 Dec | AT-242 → 244 → **245** | V9 A = Guide + CTA; V10 A 3 colours + gold ink #7A5A1E + flat chat; Playful dark deeper navy + soft irregular cloud, **no ribbon/lines/flare** |
| 17 Dec | V11 4aeaec4, **AT-247** | V11 = final reference; tokens → demo = mockup → clients |

**Found (brief missed):**
- **F1** `v11_mock.html` Playful dark frost: the note says «.64» but the drawn CSS (`.lyd.navy .lclip .frost`) is **rgba(10,18,60,.42)** — the print shows .42 (q2).
- **F2** the Playful ✦ at the comet head (DC-152) is already built (`CometRule.StarAtHead`, `TsLight.PlaceStar`); V11 puts it on the **hand line** (`TsRoughFrame.CometAt` exists only as the U-AT5 f16 study option) (q4).
- **F3** `SectionGlass` is shared with the card's section sheets; changing its lights would move the card (q5).
- **F4** chat flat-message paint sits in the client `GuidePanel.uss` (rule 8) → kit.
- **F5** V11 contrast sheet: Guide bar label in the light looks 4.1-4.6:1 (< 7, NB-99) → V12 bar face (out; 4aeaec4 says so).
- **F6** the Guide panel in Unity wears `Cta = Lit` (a TsHalo ring round the panel); V11 draws a gold graded rim + a soft 24 px gold glow, no second ring (q3).

## 3. Components: the decided V11 image + 4 dimensions
![V11 card](../../../_4.2_TileStories_Lab/design_review/at1/v11/v11_card.jpg)
![V11 chat](../../../_4.2_TileStories_Lab/design_review/at1/v11/v11_chat.jpg)
![V11 CTA](../../../_4.2_TileStories_Lab/design_review/at1/v11/v11_cta.jpg)
![V11 motion](../../../_4.2_TileStories_Lab/design_review/at1/v11/v11_motion.jpg)
![V11 chat motion](../../../_4.2_TileStories_Lab/design_review/at1/v11/v11_chat_motion.jpg)

| # | component | V11 image (where) | design | code (owner) | Editor | data |
|---|---|---|---|---|---|---|
| C1 | **3-colour faces** (every panel, nested, bar, disc) | v11_card plate + chips + bar; v11_chat bars | V10 A: near-solid faces, V8 rim/drop/glints unchanged; Playful dark deeper navy | theme values only (TsSurface reads them) | 1.2.10 Materials › Glass (existing alpha rows) | `--ts-glass-panel/-nested/-bar`, disc face, Playful dark navy faces; Unity alpha = the mock's seen alpha (VOL `seen_alpha.py`, VOL row 26) |
| C2 | **Guide Live ground** (lights, Pl/Pd/Yl) | v11_card panel, v11_motion rows 1-3 | V9 A: 3 soft round lights drifting on 24 s paths, under a frost (.58 light / .66 Pd) | `TsLight.Live` ground: a Live form of the light graph with the V9 A paths (24 s from `--ts-duration-live-lights`); card section glass untouched (F3, q5) | 1.2.10 Aurora (on/off) unchanged | `--ts-live-light-1..3` per look (values §4), new `--ts-live-frost` |
| C3 | **Guide cloud ground** (Playful dark) | v11_card col 4, v11_motion row 4, v11_chat_motion | 5 irregular soft lobes navy → warm gold, slow turn/stretch, 24 s; no ribbon/lines/flare; frost rgba(10,18,60,.42) | same Live ground, form «cloud» (5 lobes) chosen per look by a theme number | none new (Aurora off = comet only, still holds) | `--ts-live-ground` (lights 0 / cloud 1), `--ts-live-cloud-1..5` |
| C4 | **Guide panel rim + glow** | panel edge in all 4 card/chat columns | Pl: V8 rim graded in gold (#FFF4D2 → gold .95 → bronze .70, 2.5 px) + glow 0 0 24 -2 gold .40; Pd: black thread + inset gold top line .85 + inset gold rim .30 + glow .30; Yl/Yd: the hand line (AT-210) + glow, Yd lit top pale | TsVolume kind `live` (graded colours = VolumeRule mid stop, VOL) + TsHalo «glow only» on the Live box (ring 0; LiveStateRule keeps its speak glow) (q3) | none | `--ts-live-volume/-drop`, glow alpha/blur per look |
| C5 | **Comet** | v11_motion 0-18 s, «a pensar» | gold conic comet 1 turn / 9 s, think = 2 comets / 2.4 s, blurred glow copy; Playful: runs ON the hand line with ✦ at the head; Reduce = no comet, lights still | `TsLight` RimSweep (Premium); Playful → `TsRoughFrame.CometAt` path fed by the Live head (q4); `CometRule.StarAtHead` kept | 1.2.10 Live light unchanged | `--ts-live-comet-width` (print = 3 px in all looks, q6) |
| C6 | **Closed Guide panel content** | v11_card | head (Azu disc CTA + ▶ badge, underlined lead, «3 min · Azu, your guide»), TRY ASKING in gold ink caps, raised chips, raised ask bar + mic disc | `GuidePanelView` (Card) unchanged structure; gold ink token | none | `--ts-gold-ink` light #7A5A1E; DC-290 underline .6 |
| C7 | **Open chat** | v11_chat, v11_chat_motion | grabber; head «Answering you…» + ❚❚, gear + ⌄ discs; YOU'RE LOOKING AT once; flat messages (visitor = accent face, Azu one tone off the panel, ✦ Azu in gold); read-along; pill «Show me on the wall» + fading suggestion; ask bar; top 338 pt | `GuidePanelView` (Floating) + **TsBubble flat chat form in `Talk.uss`** (moved from `GuidePanel.uss`, F4); TsReadAlong; TsChipRow fade; TsGrabber | 1.2.4 bubble (read) | new `--ts-talk-guide` (Azu face) per look; visitor = `--ts-accent` |
| C8 | **Over-the-wall chrome** | v11_chat top | search bar with mic + ⇆, gear, AR disc with green dot, place tag «The Domed church» | existing kit: SearchOverlayView row (as DemoWorld), TsIconButton, TsStatusDot, TsBadge tag | none | none |
| C9 | **CTA** (Azu disc, lit text button, card bar Guide ✦, world bar centre ✦ = CTA + Selected) | v11_cta, both bars | Premium: V8 rim in graded gold (#FFF1C8 → #F2B544 45 % → #B8802C; 2 px light, 1.5 dark) + short warm glow 0 0 14 1 (.42 light, .30 Pd); Playful: bold hand line (2.6 / 2.4) + gold glow (.42 / .32) + the 3 gold spark strokes, no rim; CTA + Selected = accent face + the CTA light | `TsHalo` ring graded (3 gold stops), GlowRule values; TsButton cta, TsIconButton, TsAvatarButton, TsNavBar lit item | none | `--ts-cta-rim-1..3`, `--ts-glow-*` per look |
| C10 | **Motion + Reduce motion** | v11_motion, v11_chat_motion | cloud/lights 24 s, comet 9 s, think 2×2.4 s, answer «Rise», read-along glide; Reduce: still ground, no comet, CTA stays lit, answer in place | LiveStateRule (exists), Effects «Rise» (exists), TsReadAlong (exists) | 1.2.10 Live light | durations exist (9 s, 2.4 s, 24 s) |
| C11 | **Demo page** (App tab) | the 3 frames | card frame 390×720 (wall 36 % 40 %, 1180), chat frame 390×844 (30 % 22 %), CTA crop 390×270 (36 % 86 %), wall = `design_examples/glass_panels/v8_mock/wall.jpg` | new `Services/Dev/ComponentGallery/ComponentGalleryV11Page.cs`, `ComponentGalleryHarness.Page.DemoV11` (enum + dispatch, 2 lines as DemoV8); the Guide parts = the real `GuidePanelView` (q1) | none | none |

## 4. Token list per look (mock value → today in Unity)
Faces are the mock's alphas; Unity stores the seen-equivalent alpha (VOL method), measured on the sheet (face mean ≤ 6/255).
| token | Premium light | Premium dark | Playful light | Playful dark |
|---|---|---|---|---|
| panel `--ts-glass-panel` | .92 (today .645 = V8 .72) | .94 (.92) | .92 (.645) | rgb(17,26,72) .94 (rgb(38,46,107) .915) |
| nested / bar / disc | .96 / .88 / .92 | .94 / .90 / .92 | .96 / .88 / .92 | rgb(10,16,50) .94 / rgb(17,26,72) .90 / .92 |
| `--ts-live-frost` (new) | rgba(253,250,243,.58) | rgba(12,11,10,.66) | rgba(253,250,243,.58) | rgba(10,18,60,.42) (F1) |
| `--ts-live-light-1/2/3` | (242,181,68,.95) / (125,160,220,.70) / (236,160,60,.80) (today .8 / (233,138,90,.12) / (255,231,184,.6)) | (242,181,68,1) / (214,150,60,1) / (140,90,30,.9) (today dark+gold .7/.42/.22) | = Premium light | ground = cloud |
| `--ts-live-ground` (new) | 0 lights | 0 | 0 | 1 cloud |
| `--ts-live-cloud-1..5` (new) | — | — | — | (250,196,96) core / (232,164,70,.95) / (6,12,46,.95) / (28,56,160,.85) / (255,214,140,.8) + lobe sizes 320×210, 260×160, 340×210, 260×170, 170×130 |
| live rim (`--ts-live-volume`) | gold graded 2.5 px: #FFF4D2 · (233,178,74,.95) · (150,100,24,.70) | thread black .5, inset top (255,231,174,.85) 2 px, inset rim (242,181,68,.30) 1.5 px | hand line #1B1446 | hand line cream .88, lit top (214,226,255,.85) |
| live glow | 0 0 24 -2 (242,181,68,.40) | .30 | .40 | (240,178,72,.30) |
| comet width | 3 px (today 2) | 3 (2) | 3 | 3 |
| `--ts-gold-ink` | #7A5A1E (today rgb(158,119,47)) | #F2B544 (= wall-mark) | #7A5A1E (rgb(160,120,69)) | #F2B544 |
| `--ts-guide-label` | #735101 (=) | #F2B544 (=) | #724C16 (=) | #F6C766 (today wall-mark) |
| `--ts-talk-guide` (new, Azu message) | rgba(238,231,218,.94) | rgba(46,44,41,.92) | rgba(238,231,218,.94) | rgba(34,46,104,.96) |
| visitor message | accent #1E3A8A | ivory #E2D8C6 | navy #1E3A8A | sky #93B5EE |
| read-along head/tail | .58 / .44 (=) | .24 / .18 (=) | .58 / .44 (=) | .24 / .18 (=) |
| CTA rim `--ts-cta-rim-1..3` (new) | #FFF1C8 · #F2B544 · #B8802C, 2 px | same, 1.5 px | none (hand line 2.6) | none (hand line 2.4) |
| CTA glow | 0 0 14 1 (242,181,68,.42) (today halo .42 blur 12) | .30 (today .22 blur 10) | .42 | (240,178,72,.32) |
New tokens go to `unity_ahead_tokens.md` with AT-247.

## 5. Steps (on the go)
1. **Tokens** (C1, §4) in the Theme asset by the documented path; USS regenerated; ThemeUssStale green.
2. **Kit owners:** Live ground (lights V9 A paths + cloud form + frost, one layer, ≤ 4 layers ST-56) in TsLight; `live` volume kind; TsHalo graded gold ring + «glow only» on a Live box; Playful Live comet on the hand line (q4); TsBubble flat chat form in `Talk.uss`, `GuidePanel.uss` bubble paint deleted.
3. **Demo page** `DemoV11` (C11) + print fixture in a **new file** `Services/Tests/PlayMode/GuideV11GalleryTests.cs` (paused `DemoPagesGalleryTests` untouched): card / chat / CTA ×4 looks at 2×, motion strip 0/6/12/18 s + think + Reduce (clock pinned).
4. **Sheets** (`visual-check` §1): mockup rendered 2× from `v11_mock.html` (Playwright, 1 browser) | Unity | |diff| ×3, per frame × look → `at1/u_cl/v11_unity_{card,chat,cta,motion}_{pl,pd,yl,yd}.jpg`; numbered diff list: boxes, face means, frost/ground means, contrast on the worst pixel (V11 table numbers), layer count.
5. **Fix to empty diff** (or each line says why); then **clients ×4** (card Guide panel, chat over the wall, Mini, card bar + world bar ✦, ask-offer bubble): before | after sheets; a defect → its kit owner (rule 8).
6. Tests (below); report.

**Tests (TEST PLAN):** Feature tier (EditMode half) + PlayMode by name: LivePanelViewTests, TsLightOwnerTests, CardLightSceneTests, ButtonStatesSceneTests, TsAvatarButtonViewTests, ComponentKitViewTests, PoiCardNavBarSceneTests, GuideV11GalleryTests (new). In the half: GlobalSkinGuardTests, ThemeTokenGuardTests, ThemeUssStaleTests, VolumeRuleTests, GlintRuleTests, CometRuleTests, LiveStateRuleTests, ThemeContrastTests, ButtonStateRuleTests, PanelGuardTests, GlassRoleGuardTests, ControlGuardTests, UiKitGuardTests, GuidePanelOwnerTests, GuidePanelPlacesTests. Planted red once: GlobalSkinGuard on a bubble colour put back in `GuidePanel.uss`. Runs per `40` §4 (Unity behind, watcher, nudge 0).

## 6. ID checklist
| ID | what it says | where in the plan · image |
|---|---|---|
| AT-247 | V11 final; tokens → demo = mockup → clients | §5 order · all V images |
| AT-245 | V10 A 3 colours + gold ink + flat chat; Yd deeper navy + soft irregular cloud, no ribbon | C1, C3, C7, §4 · v11_card col 4, v11_motion row 4 |
| AT-244 | V10 A values (faces, frost, #7A5A1E; ribbon/B/C dropped by 245) | §4 · v11_card notes |
| AT-242 | V9 A = Guide + CTA style | C2, C9 · v11_card, v11_cta |
| AT-241 | sizes stay | out (no size change) |
| AT-240, AT-238/239, AT-233..237 | V8 glass, flat faces, rims | C1, C4 (rim kept, faces only) |
| AT-231 | no grain; cloud in motion every look | C2, C3, C10 · v11_motion |
| AT-228, AT-221 | Live colours per look | §4 light/cloud rows (migrated to V11 values) |
| AT-229, AT-96 | CTA hand line 2.6 / 2.4, CTA + Selected the bold line | C9 · v11_cta |
| AT-227 | dark accents ivory / sky | C7 visitor row · v11_chat |
| AT-222, AT-213 | plate = panel; firm face over content | C1 (plate follows panel) · v11_card plate |
| AT-223, AT-230 | control relief | [x] kept (V8 discs) |
| AT-217 | gold only CTA + Guide | C4, C9; nothing else changes ink |
| AT-218 | Playful dark never navy + gold elsewhere | [x] kept: gold only on Guide/CTA |
| AT-243 | sweep kit gaps | [x] kept |
| AT-246 | other components | [x] N/A: V12 |
| AT-43, AT-25 | CTA glow values / hierarchy | C9 (V11 values supersede the glow numbers) |
| AT-67, AT-210 | no hand line on bubbles; Playful hand line | C4, C7 · v11_chat |
| DC-150..155, DC-161 | Live states, Live light Comet/Still/Off | C5, C10 · v11_motion |
| DC-152 | Playful ✦ at the comet head | C5 (q4) · v11_motion rows 3-4 |
| DC-41/58/68/90/93/100/102/163/286 | ask bar, mic, raised | C6, C7 |
| DC-132/135, DC-288 | 6 lines, flat Mine/Azu | C7 |
| DC-236/264 | read-along on the Azu message | C7 · v11_chat |
| DC-290 | gold underline | C6 |
| DC-291/313 | head words, caps | C6, C7 |
| DC-337/342/348 | AR first, 40 % ceiling, pill | C7 (top 338) |
| DC-356/362/363/365 | fade, grab, ⌄ → Mini, gu1b reference | C7, C8 |
| LY2-18/23/25/28/29/33/34/36 | Playful chat, raised actions | C7 |
| ST-07, ST-30 | cloud stops with Reduce motion; Aurora | C3, C10 |
| ST-32 | dark opaque, no Aurora | [x] superseded by AT-231 |
| ST-56 | ≤ 4 layers | step 2, sheet layer count |
| NB-13/18/55/58 | lit ✦ in the bar | C9 |
| NB-99 | label ≥ 7:1 | [!] light-look Guide label 4.1-4.6 in V11 itself → V12 (F5) |

## 7. Five answers
1. **Replaces / beside:** Live colours per look (migrated); V8 face alphas of every panel/nested/bar/disc (migrated to V10 A — **every page changes**, step 5 proves it); Playful dark navy faces (migrated); TsHalo flat Premium ring (→ graded); `GuidePanel.uss` message paint (deleted → `Talk.uss`); Guide panel's TsHalo ring (→ glow only). Kept: comet, ✦, LiveStateRule, read-along, card section glass.
2. **Ambiguous:** q1-q7.
3. **First seen:** the App tab's DemoV11 page in 4 looks + the sheets mockup | Unity.
4. **Not testable:** «same look» beyond pixels (sheet + diff list); motion feel (strips at fixed clocks only).
5. **Missing:** no Unity Live frost, no cloud form, no graded gold ring, no kit flat chat form — all added at their owners first (rule 8).

## 8. Questions (recommendation taken)
- **q1** The demo page's Guide panel: DevTools can reference Guide, and DemoGuide already uses the real `GuidePanelView`. A kit-only copy would be a second version of the composition (AT-136). **Rec:** the demo page uses `GuidePanelView` (Card + Floating) + kit parts; all look lives in tokens/kit; `GuidePanelView` keeps no paint.
- **q2** Playful dark frost .64 (note) vs .42 (drawn). **Rec:** .42, the print.
- **q3** Guide panel today = `Cta = Lit` (TsHalo ring + halo); V11 = gold graded rim + soft 24 px gold glow, no extra ring. **Rec:** keep TsHalo on the Live box in a «glow only» look (ring 0, V11 glow) so LiveStateRule's speaking glow still works; the rim = `live` volume kind.
- **q4** Playful comet: V11 runs it on the hand line with ✦. **Rec:** make the hand-line path (`TsRoughFrame.CometAt`, fed by the Live head) the Playful default; drop the f16 study switch.
- **q5** `SectionGlass` is the card's section glass too. **Rec:** the Live ground is its own form (V9 A paths / cloud + frost) in the same owner (TsLight), the card's section glass stays byte-equal (before = after print of a card section).
- **q6** comet width: print 3 px + blurred glow in every look; Unity Premium 2. **Rec:** 3 px (the print).
- **q7** mascot picture: mock uses the Lab thumb, Unity `MascotProfile` face. **Rec:** keep Unity's (content, not look); one explained diff line.
- **q8** formats: the mock is phone portrait only; sizes out (AT-241). **Rec:** phone portrait ×4 looks; tablet/landscape not printed (named in the report).
- **q9** `ComponentGalleryHarness.cs` gets the `DemoV11` enum + dispatch (as DemoV8); it is not on the paused list. **Rec:** 2 lines there, everything else in the new page file.

## 9. Gate state
ctx.py Guide ran (CTX ALERT: over its 70000-char cap, 18 compressions). Unity MCP / compile / capture gates: not touched before the go (brief).
