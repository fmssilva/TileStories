# Dev comments 14–15 Dec (AT1 #u-atf + MD2 #rev-unity) → owner → round
Rule (dev, every time): a look defect is fixed at its App-tab owner (token / kit component / kind), never in the domain page that showed it. Missing element → add it to the kit.
Older MD2 threads (9–14 Dec morning) were answered in MD2 sections R4..R11, MD17..MD21, MDQ.

## AT1 (15 Dec, #u-atf)
| # | Sheet | Comment (short) | Owner | Round |
|---|---|---|---|---|
| A1 | tokens_volume | More demo panels to pick transparency values; glass in light: more volume + glow; panels on panels (raised button on glass). Use 4 demo pages from the app. | glass/volume/glow tokens | U-AT5 |
| A2 | tokens_volume | Playful gets transparency too (light + dark): AR feeling, camera behind. | Playful surface tokens | U-AT5 |
| A3 | el-icons | Playful dark icons/buttons too bold, «ink blot»; cleaner, more minimal. | TsIcon stroke per look | U-AT4 (d) |
| A4 | el-anim | Animate icon = the mockup's. | TsIcon | U-AT4 (c) |
| A5 | el-anim | On the wall: arrow moves forward and back; folded-map symbol instead of 4 tiles (ref icons_ref/folded_map_ref.png); arrow at 45°. | TsIcon animated | U-AT4 (b) |
| A6 | el-buttons | Buttons can be glass/transparent in some places; show that variant for P/Pl × L/D. | button kinds | U-AT5 |
| A7 | el-hand | Panel constructions = test on 3–4 demo pages: compositions, transparency, volume, levels of pages/panels/sub-panels, over camera or not. | demo pages | U-AT5 |
| A8 | el-surfaces | Model pages to see components and surfaces in context. | demo pages | U-AT5 |
| A9 | c-states | Nav bar lacks glow, glass, volume, transparency. | nav bar kind | U-AT5 |
| A10 | c-states | Playful dark buttons too bright; softer white base, some transparency (text keeps its contrast). | button face tokens | U-AT5 |
| A11 | c-chips | Guide panel: more relief/shadow/volume so buttons read; no or very soft outlines. Q: implement now or mockup first? | panel + chip kinds | U-AT5 |
| A12 | c-chips | Comet along the hand-drawn line: easy? | HandShapeRule + comet | U-AT5 (answer) |
| A13 | c-controls | Segmented/switch/slider: more relief, volume, glow, not only lines. | controls kinds | U-AT5 |
| A14 | c-listrow | Dark: layers and panel hierarchy must read; today a black page with loose elements. | dark surface tokens | U-AT5 |
| A15 | c-openrow | Playful bolds too heavy, hard to read. | Playful type tokens | U-AT4 (d) |
| A16 | c-subrow | Top line runs to the tips, rounds the corner a little and fades to the end of the arc; chevron stroke bolder on a lighter, glass, transparent disc; relief/shadow/volume tell sub-row from sub-sub-row. | Sub-row kind (DC-94 d06, MD-649) | U-AT5 |
| A17 | c-subrow | Make options for the Media time + filters panel; decide the sub-row design there. | Sub-row kind | U-AT5 |
| A18 | c-pagemarks | Options with bolder chevron and lighter background. | TsChevron | U-AT5 |
| A19 | c-empty | Veil more transparent. | veil token | U-AT4 (e) |
| A20 | c-empty | This panel's transparency differs from the usual: is the App tab hard-coding its own sub-elements? | kit-internal literals | U-AT4 (e) + U-AT2 guard |
| A21 | c-item | Item page (md-12): Unity washed out, no grouping, no transparency/volume/glow, no wow. | demo page 2 | U-AT5 |
| A22 | c-item | Playful: clearer panel/sub-panel division, hierarchy, transparency, AR, wow. | Playful surfaces | U-AT5 |

## MD2 (14 Dec evening + 15 Dec, #rev-unity)
| # | Comment (short) | Owner | Round |
|---|---|---|---|
| M1 | Bar label colours = their button (Guide dark gold, selected Media blue bold); a kit default. | nav bar labels (NB-101) | U-AT5 re-check |
| M2 | Kind order: All, 3D, 360, Animations, Then & Now, Photos, Videos. | Media kinds order (data) | U-MD4c |
| M3/M17 | Sub-row «muito off», «já disse 800 vezes»: the d06 sub-row. | Sub-row kind | U-AT5 → U-MD4c adopts |
| M4 | The whole card Media block is tappable, not only «Explore all». | Card Media block | U-MD4c |
| M5 | Motion-hint circles more transparent. | hint token | U-AT5 |
| M6 | Chosen contour: soft blur, not two lines. | chosen-contour kind | U-AT5 |
| M7 | The filter panel must read as one panel (volume, shadow, grouped sub-panels). | panel + well kinds | U-AT5 → U-MD4c |
| M8 | Review buttons at the origin: App tab, prints of all components in all looks. | kit | U-AT5 |
| M9 | Global top bar element: gradient 0→90 %, thin (about 2 mm above and below the buttons), 1 left button, title + optional breadcrumb under it, 0–3 right buttons. | new kit element TsTopBar | U-AT5 (options) |
| M10 | Gallery previews of video, animation, 3D, 360 move (gif / mini video). | MediaTile preview | U-MD4c |
| M11 | Filter button shows too much: «All items (13)» only. What is the orange ball with 6? | TsField rest words | U-MD4c |
| M12 | «On the wall» = CTA. | button kind default | U-AT4 (f) |
| M13 | App tab: more glow, glass, transparency, volume, shadow on buttons, bars and panels (nav bar too). | surface tokens | U-AT5 |
| M14 | Playful title too bold. | Playful type tokens | U-AT4 (d) |
| M15 | Playful dark X has a gold outline: CTA? Should not be. | button state per look | U-AT4 (check) |
| M16 | md-28 strip: show the normal grid, last row fades (more below); near one-row height snap to that row, items in one line fading right, panel auto-fits that row. | gallery layout rule | U-MD4c |
| M18 | md-11: why is the filter bar wrapped in a panel in the Timeline view? Same minimal bar as the grid. Check for duplicated bars in code; audit component hierarchy in Media, Guide, App tab, Settings, Onboarding, Home. | page composition | U-MD4c fix + U-CH audit |
| M19 | Timeline view → grid of all items grouped by the developer's periods (like phone photos by day/month); a chosen period = auto-scroll + CTA on it. Mockup options first. | Media gallery | U-MD4c (study first) |
| M20 | Playful also gets transparency (light + dark); mockup some pages first, then apply at the App tab. | = A2 | U-AT5 |

## Chat (15 Dec)
- 360 «turn your phone» icon: phone + circular arrow (icons_ref/turn_phone_ref.png) → U-AT4 (a).
- Studies with several options; use Unity as the base for the option sheets; pick, then implement.
