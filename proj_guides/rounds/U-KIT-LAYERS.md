# U-KIT-LAYERS (L, code-only waves + 1 Unity close) — 29 Dec, developer order
Rule: `__AI_worker.md` §3 THE look rule. Kit map: `proj_guides/domains/app-tab/kit.md` (levels L1 surfaces · L2 lines/type · L3 elements · L4 components · L5 skeletons; file per part). Surface plan: `rounds/U-ONE-SURFACE.plan.md` (its kit rows belong to K1).

## What must be true in every file of your slice (acceptance)
1. Each part is built from the **biggest existing kit part** that does the job (a level uses the levels below it; a page uses L5 + the biggest L4/L3), never re-built from smaller parts or raw tokens.
2. **No look argument and no local look**: no colour/opacity/size/radius/border/shadow/font set in C# or USS outside the kit's own owner of that look; no look string key or look enum passed; option sheets only choose a default.
3. **Each look value exists once**, in its token. Faces = the one glass (+ one raised / one sunk effect by role), CTA accent fill, veil, or media (`U-ONE-SURFACE.plan.md`).
4. **Nothing breaks**: replace, never delete a name, class, API or token that other code or tests use; list now-redundant names instead.
5. **Findings file** `rounds/U-KIT-LAYERS.<slice>.md`: one line per change (file:line, before → kit part used) and one line per item you could not fix (needs a missing kit part / a developer decision), with the screens it touches.

## Ownership (touch only your files; shared guard/baseline/test files, `kit.md` and the generated theme are NOT edited by fixers — list needed changes in your findings)
- **K1** theme tokens (`valores.md`) + L1 surfaces + L2 lines/type + kit utilities + `U-ONE-SURFACE.plan.md` kit rows
- **K2** L3 elements
- **K3** L4 components, first half of the L4 table in kit.md
- **K4** L4 components, second half + Icons, Gestures, World container rows
- **K5** L5 skeletons + `Ui/Screens`, `Ui/Path` + App tab demo pages (`Services/Dev/ComponentGallery`)
- **C1** clients `Framework/Card`, `Stories`, `Album` (Runtime only)
- **C2** `AppShell`, `Find`, `Feedback`, `Routes` (Runtime)
- **C3** `Media`, `Wall`, `WallTime`, `Geo` (Runtime)
- **C4** `Guide`, `Games`, `SharedPlay`, `Apps/*` (Runtime/Scripts)

## Waves
- **W1 fix** (all 9 in parallel, code only, no Unity, no compile, no commit).
- **W2 audit** (fresh read-only auditors: kit L1-L3 · kit L4-L5 + demo · clients): re-check acceptance 1-3 on every file, list misses file:line.
- **W3 fix** the audit lists (same fixers).
- **W4 close (Unity owner, one job):** shared files (guards, allowances, baseline), `python tools/kit_catalog.py`, ONE compile, fix errors, the touched test selection + the U-KIT-ONE-LOOK reds, prints of the real app beside the demo in 4 looks, round_check.

## Checklist of design breaks you can see in code (acceptance 6-20; every fixer and auditor checks every file against all of them)
6. **Extra layer:** a wrapper, panel, background or shadow added around a kit part (panel in panel, double glass, own card behind a kit card).
7. **Demo ≠ app:** a demo page creates a part differently from the app screen that uses it (other constructor, extra wrapper, other host, missing glass source/ground). The demo must build it exactly as the app does.
8. **Missing host:** a part whose look needs its context (glass source, screen skeleton, safe area) placed where that context is absent.
9. **Skin override:** domain USS that targets kit classes (`.ts-…`) or any USS look rule outside the kit.
10. **Inline look:** `element.style.<look> =` in C# (colour, opacity, size, radius, border, font, shadow, transform for looks).
11. **Raw control:** `Button`, `Label`, `Toggle`, `ScrollView`, `ListView`, `Image`… where a kit part exists.
12. **Second version:** a local class re-making a kit part (own chip, bar, sheet, header, button row), or an old view still built beside the new one.
13. **Look by code branch:** `if (dark)` / per-look colours or sizes in code instead of tokens; colours cached and not updated on a look change.
14. **Fixed numbers for layout** that fight the kit: px sizes/heights/margins replacing kit spacing/size tokens, fixed heights that clip content.
15. **Local motion/sound/haptic:** own animations, timings or curves instead of kit motion; Reduce Motion / Calm ignored.
16. **Local type:** font, size, weight, letter spacing outside the kit type roles.
17. **Local icon:** PNG/sprite or hand-drawn icon instead of `TsIcons`.
18. **Layer hacks:** absolute positions, z/sort order or picking set by hand that put a part over another kit part.
19. **Local states:** chosen/pressed/disabled/focus looks styled by the page instead of the kit part's state.
20. **Look rows outside the App tab:** per-page, per-domain or per-wall look settings or option values applied at runtime.

## Carried into this round from U-KIT-ONE-LOOK (builder report 20:30)
- **C1:** card hero words unreadable in light looks (white on light fade). S1 left dangling selectors in `Card/Runtime/Blocks/Media/Media.uss` ~90-96 that now merge into `.card-hero__text`; hero words lost their on-picture ink and size. Acceptance: hero title/subtitle read on the picture in 4 looks through kit type roles, no local look. Also S1 losses: lede, drop cap, pull-quote sizes, spotlight ring, story chip, fade → kit roles.
- **W4:** 26 touched-test reds (`TestEvidence/rounds/U-KIT-ONE-LOOK/playmode_8.xml`); GlassSeen 29 parts off the glass (transfer plate pick, demo hand, celebration chip/Next, sheet-page head band, TplAr, v12 map); ThemePipeline scrim; search view-mode button 38 px < 44; top band .165 > .16; PageChrome scroll 8 px; DcScreens print precondition «the section Media»; round_check rows of U-KIT-ONE-LOOK (baseline lines, comments, headers, Paths: Panorama card.json); CLIENTS round needs a `Base:` line.
- Note for W4: `tools/compile.py` does not build LivingRoom (asmdef fix needed once already).
21. **Seen-alpha bypass:** a face's alpha painted raw (own blend, `style.opacity`, a face drawn without `VolumeRule.Seen`), so in Linear it shows at about half its token. Ex.: `TsVolume.cs:332-336` (audit_real_vs_kit §1, U-KIT-GLASS-SEEN). kit_lint: no (GlassSeenSceneTests).
22. **Token pointer turns opaque:** a colour token `role:`-pointed at the glass tint (a pointer is opaque), or a face token reused as an ink/line so changing it breaks text. Ex.: `--ts-surface` as `TsTones.Ink` inverse, `U-ONE-SURFACE.plan.md` §0. kit_lint: no.
23. **Look-blind token value:** a token with one value in all 4 looks where it must follow the mode (a dark value in a light look), or an effect token at 0 in every look. Ex.: `--ts-topbar-over-media` dark in 4 looks since 29d7474; `--ts-surf-glass-blur` 0 px. kit_lint: no (token_lint rule planned, U-TOOLS-REALPRINT).
24. **Partial owner:** the kit owner gives the one glass/effect only to some kinds or branches, so other kinds keep an old face. Ex.: `TsMaterial.Wear` → `TsSurface.Glass(el, kind == "frame")` (`U-ONE-SURFACE.plan.md` row 1). kit_lint: no.
25. **Style twin:** a Playful hand frame (`--hand-face`, `--hand-face-alpha`) writing the face apart from the TsVolume face, so one style keeps an old face when the glass changes. Ex.: `--hand-face-alpha` repeated in Buttons.uss/Lists.uss; `--hand-face: var(--ts-surface-2)` Lists.uss:62. kit_lint: no.
26. **Opaque ground:** a page, screen, letterbox, loading or picture ground (or a kit part's inner box) painted with a solid token where the wall should show. Ex.: `.ts-media-letterbox--soft`, `.ts-itembar__thumb--current` (plan row 12); white mini-plan box under the dock buttons (validation TB7). kit_lint: clients only (§8); the kit's own grounds no (NoDomainSheet_PaintsAPageGround is Unity).
27. **Wrong glass level / patch on the paper:** the Sheet glass read outside its paper owners, or the paper made opaque to hide another fault. Ex.: R8 «Premium paper opaque» (`_detail-card.md:331`, validation S4). kit_lint: §7 (SHEET_GLASS_OWNERS) for the reader; the patched value no.
28. **Content under chrome:** content placed in the scroll so it passes under a see-through head without the skeleton's Head/Pin or edge fade. Ex.: `guide-panel-card` under the card TsTopBar in About (audit §3b); TsItemPanel row cut under ⌄ (BOARD §5). kit_lint: no.
29. **Decided element dropped:** a decided button/row/section missing because its offer reads data never filled at runtime or a refactor dropped it. Ex.: On tap Media gone, `CardActions.cs:35,58-63` + `OnTapPlace.Facts` empty (6456dba, OT-11). kit_lint: no.
30. **Part outside its decided place:** a kit part used (or a demo situation shown) where the decision says it never appears. Ex.: search bar with a top bar in a place page (U-KIT-ONE-LOOK defaults: search only on home). kit_lint: no.
31. **Empty shell:** a kit part built with no content (empty opener, empty glass panel, label with no words) because the build is unconditional. Ex.: near-empty card fix «no empty opener» (1fcac25d5). kit_lint: no.
32. **Wrong role:** a kit part given the wrong role (type role, kind, tone) for its job, so it looks off though no look arg is passed. Ex.: Quick facts on the `heading` role, always bold (U-KIT-TYPE-WEIGHT). kit_lint: no (§27 treats roles as green).
33. **Ink not paired with its face:** a text/icon ink chosen apart from the face under it (light on light, dark on dark in one look). Ex.: search results Playful dark (validation C5); goal panel title Playful light (H2). kit_lint: no (surface_contrast --ink on prints only).
34. **Hand overflow:** text cut, ellipsis, faded or hidden by the page instead of the kit's drop-whole rule. Ex.: TsField fading → drops whole parts (f3c432d50); icon labels drop whole (ceb9e45b0). kit_lint: no.
35. **Literal visitor words:** visitor text as a C# string instead of word cells (breaks other languages and sizes). Ex.: WordCellsGuardTests `EveryVisitorText_IsWordCells_ButTodaysListedShapes`. kit_lint: no (Unity guard).
36. **Local token:** a `--ts-*` defined in a domain or second sheet, or an old pre-level name still read. Ex.: `CardTokens.uss` (gone in 1fcac25d5); `--ts-hand-ink`, `--ts-ontap-halo` in OnTapSceneTests. kit_lint: no (token_lint yes; NoSheet_DefinesAMarkToken_OutsideTheTheme).
37. **Local light/sheen:** a light, glint, shadow material or gradient named outside TsLight. Ex.: `CardLight` (TsLightOwnerTests `OnlyTsLight_AndTheComet_NameTheLightMaterials_AndCardLightIsGone`). kit_lint: no (Unity guard).
38. **Local mascot:** an Azu picture/model named outside its reader, or a kit face with its own picture (one Azu face DC-192/353). Ex.: NoMascotLiteralsTests, AzuFaceGuardTests. kit_lint: no (Unity guards).
39. **Hand Playful outline:** a rough outline/stroke drawn outside the hand painter. Ex.: PlayfulOutlineGuardTests; «Playful scroll without outline» (cce139954). kit_lint: no (Unity guard).
40. **Kit part past its door:** a helper, item divider/full view, dock head or card head built directly instead of through its owner's door (`Helpers.Show`, `TsItemPage`, `TsSheet.Seat/SetLine`, `TsTopBar`). Ex.: own ✕/band/NavMenuHeader in the card (2008d0513). kit_lint: yes (§21-24).
41. **Hand path, scroll or gesture:** router Visit/Back key read by hand, `.ScrollTo(`/`scrollOffset =`, own drag/swipe tracking. Ex.: SwipeGrab moved into kit Gestures (U-CL-CARD-SHEET). kit_lint: yes (§10, §13, §25).
42. **Hand compensation:** an inset/margin computed to dodge another part's assumed size instead of the live kit measure. Ex.: card FootInset compensation removed (U-CL-CARD-SHEET); dock room = live nav bar top (62263afb0). kit_lint: no.
43. **World depth by hand:** an offset along the wall's normal outside WorldDepth. Ex.: WorldDepthGuardTests allowed files. kit_lint: yes (§19).
44. **Look saved in assets:** a prefab/scene saving a sorting order, sorting layer or LineRenderer (or a look value) the code should own. Ex.: §20 baseline. kit_lint: yes (§20, order only).
45. **Look in data:** a content record, JSON or data field carrying a look value for a kit part. Ex.: card `top_band` field (removed in 2008d0513); `CardNavBarSettings.indicator` default `pill` (`NavBarRule.cs:176`). kit_lint: §27 settings fields only; records no.
46. **Second print path:** a print taken outside `ScreenPrint` or at supersize, so prints disagree with the phone. Ex.: `St1PrintsSceneTests.cs:81` `CaptureScreenshotAsTexture(2)` hid the glass fault (audit §1). kit_lint: yes (§26).
47. **Stale generated theme:** `Theme.default.uss` not regenerated after a theme-asset change, or hand-edited. Ex.: ThemeUssStaleTests (U-ONE-SURFACE.plan §0). kit_lint: no (Unity test).

## W3 (after W2 audit) — what «done» means for the open items
- **A look argument or option with no developer decision on record** (decision ID in `valores.md`, `kit.md` or a domain doc) is removed; the kit default wins (THE look rule 3). «Needs a decision» is only for a look the developer decided per place.
- **A look number in code** (alpha, size, timing, ratio, contrast floor) moves to one token: K1 adds the token, the owner part reads it; the number then exists once.
- **A missing kit part** is added to the kit by the kit slice that owns its level (K2 L3, K3/K4 L4, K5 L5), with a demo row; the client slice then uses it with no arguments. Kit first, client second, both in W3.
- **Duplicated tokens with the same value** (e.g. `--ts-demo-ring` / `--ts-demo-hand-ring-opacity`): K1 keeps one, the other points at it.
- **Weight/size by argument** → type roles own them (K1).
- **For the developer, with prints, only:** a solid face drawn on the one glass where a decision once asked for it (surface plan row 11), and per-look exceptions (Playful notice system button face). Everything else is fixed in W3.
- **W4 (from K1):** take `ts-veil` and `ts-illustration` off the exempt list in `GlassSeenSceneTests.cs:288`; `python tools/token_lint.py --baseline` for the removed `--ts-chiprow-fade`; Playful bubble tail face (TsVolume hand-frame tail); TsHalo `if (Dark)` rim → per-look token; GlassGround / `--hand-face-alpha` Linear correction (item 21).
- **W3 (from C2/C3/K3):** button kinds passed by clients («outline», «glass», «text», «main») → the kit button takes a **role** (main / secondary / quiet) and the kit default maps each role to its look; clients pass only the role. K3/K4 add it, C1-C4 switch.
- **W4 (from C3/C4):** MediaGallerySceneTests 330-338 assert the default now; TimeControl tests + print (equal-width buttons); GuidePanelPlacesTests:99 and TsAvatarButtonViewTests:27 (avatar default M); guard tests counting GuidePanel.uss / GuideStrip.uss lines.
- **W3 (from C1/K1/K3):** a panel inside a glass surface (`TsPanel("nested")` in the card block frame, item panel cards …) must not draw a second glass: inside a glass, a part is the raised or sunk **effect only** over the parent's glass (one glass seen, ±0.02). The kit owner (K1/K3) makes `nested` do that; callers stay as they are. Card block frame: `TsVeil` → the kit panel that owns a block frame.
- **Role ≠ look (from W2-clients):** a kit **role** the part documents and a decision names (e.g. `Minor`, avatar size per place DC-357, decided effects DC-285/288) is content, not a look: keep it / put it back. Only look values and look picks with no decision go. Removing a decided look is a defect (e.g. ask-offer look DC-48/DC-72, MD-134/150/614 App-tab rows: drop only the per-wall level).
- **K3:** a list inside a panel drops its own frame/glass (Playful `Lists.uss:42-51`), same as nested-in-glass.
- **W4 checks (from C2/C3/K2):** one button-role API only — C3 uses the kit `Act` (Main/Secondary/Quiet); C2 must use the same, and its local `DecidedButton` helper is a second version unless it only names EN-22/AT-109 roles; kit_lint §27 stops on missing `TsField.Materials` (K2 removed the option) → update LOOK_KEYS; dead Editor rows «This wall changes» for six media look fields; prints: stop ask, Privacy close, minimap press, entry pages, time control (As painted secondary), four former «outline» buttons now glass secondary.
- **W3b (after K1-K4 W3):** clients wire the kit parts/roles/tokens K1-K4 added (C2 suggestions list-in-panel, numbers → tokens), one short pass.

## W4 additions from W3 reports (K4, C4)
- Shared files: re-add to `kit_lint.baseline` `Mascot.uss: .mascot-figure (domain USS block)` (C4); kit_lint §27 LOOK_KEYS: drop `TsField.Materials` (gone, K2) so the lint runs past §27.
- Tests to update: `LivingRoomBlocksTests.cs:344` (SizeComparison.uss now 4 tokens); guard tests counting lines in `GuidePanel.uss` / `GuideStrip.uss`; `PoiCardNavBarSceneTests:162`; tests reading TsTimeline's track (now `TsScroll`); `TsNoticeTests:60` stays (AT-268).
- Callers to drop: `TsTopBar.SetDiscs` size change (demo pages K5, TsItemPage K3) — disc size m→s is a developer decision (pending, print it), not changed silently.
- Prints to check: row play key at Lead size; TsPlaceFloat glass plate in glass looks; TsPointMarker path button tonal; timeline lane corners (one radius, K1/K2); Guide options-sheet ask field, strip caption, carried Azu without its shadow.
- Open to U-KIT-SKELETONS (no kit part yet): point-entry form for TsListRow; TsMediaTile corner disc; TsPlaceFloat raw Image/unroll; Guide panel head / grab edge / thread; sheet head close; round shape part (size-comparison coin); Guide look numbers needing K1 tokens.
- From K1 W3: regen the theme USS for the 9 new tokens (`ThemeUssStaleTests` red until then); `CardStoryGalleryTests.cs:176` expects `--ts-ink-inverse`; token_lint baseline drop `--ts-chiprow-fade`, `--ts-masked-*`; theme cells per mode/style: Playful `--ts-surf-panel` override (`Surfaces.uss:294`), balloon name ink mode branch, TsHalo rim; `--ts-topbar-over-media` waits for his decision. First print check: a flat glass part inside a glass (default `TsPanel()` in a panel) now shows no face — confirm the card and Playful lists read right.
- From W3b (C2-C4): prints of search suggestions, Explore camera row and guide rows now in `TsList`; video caption (Align dropped), audio wave (accent class dropped), transcript (`Looks.None` dropped); `DecidedButton` faces rest on AT-109 (provisional).
- From C1 W3: tests `SectionSheetSceneTests:184` (no family glass behind sections now), `PoiCardHeroSceneTests:124,457,492`, `PoiCardBrightPageSceneTests:238` (mirrored halo gone); `CompactRowView` → `TsListRow` swap with its `Toggle`/`FullView` names kept; prints: former tonal buttons now the secondary glass act, card sections with no face, hero title + preview fade after K1's follow-up; developer decision with prints: menu popover scrim (decided clear, now default veil).
- From K1 W3b: print the default fade ramp `--ts-surf-fade-cut` (straight 0→1 stand-in for the old 48 px ramp; developer confirms with prints); hero title on `display-xl-label`.
- From K5 W3: shrink the GlobalSkin and DemoPageStyle guard lists; run AppPath, ItemSkeleton, CardMarks, TimelineGallery, GestureForms, GuideV11, DemoEqualsApp, OneSurfaceSweep; print Playful capsule-off (hand outline may stay); `HeroWordsRule` header comment quotes old gradient numbers (drop if a guard counts them).

## W4b — print walk before any test selection (developer order 29 Dec 21:40)
- Unity owner (the W4 builder) shoots, in ONE batch, no tests: every real-app screen of the V8 sweep + every App tab demo page, 4 looks, phone; same stand-in data on demo and app. Folder `TestEvidence/rounds/U-KIT-LAYERS/walk/<screen>_<look>.jpg` + `walk/index.json` (screen, look, demo|app, parts on it).
- Then read-only critics (no Unity), in parallel, one per slice, judge every print against the criteria below and write `U-KIT-LAYERS.walk-<slice>.md` (print, criterion, what is wrong, owner: token / kit part / page, recommendation). Design changes are never made by them: each goes to the developer as a decision with the print.
- Criteria:
  1. Demo = app: same part, same look, same seen glass in every look.
  2. One glass: every face reads the same glass; nothing opaque; no glass on glass; a bar or panel over busy content still reads (if not: propose, don't invent an exception).
  3. Text reads: contrast on glass over the wall photo, camera and pictures, in all 4 looks; no text under other text.
  4. Effects by role: raised / sunk present where the role says; glint follows the curve; no doubled shadows or halos.
  5. Layout: nothing cut, clipped, overlapping or off-screen; safe areas; buttons ≥ 44 pt; even gaps; alignment.
  6. States: chosen, pressed, off, CTA, CTA chosen read apart in every look.
  7. Type and icons: kit type roles only, kit icons only (Premium 1.5 stroke, Playful mood), no missing or wrong icon.
  8. Look language: matches the decided mockup prints (material, hierarchy, colour, light); Playful hand line on every element; Premium calm.
  9. Wow: where a part is correct but flat or dated, one concrete improvement (glow, light edge, depth, motion) as a proposal with a mockup.

## W4c — fix the walk findings (after the 4 critics, 29 Dec 23:00)
Inputs: `U-KIT-LAYERS.walk-app.md`, `walk-demo1.md`, `walk-demo2.md`, `walk-demo3.md`. Every finding is fixed at its owner (token, kit part, skeleton), never on the page that showed it.
- **Fix now (defects; the decided look already says how it must read):** button ink that does not follow its face (inverted alerts/toasts, green CTA, Premium dark pale disc + icon); EN/PT segmented switch squeezed; text with no width (cardmarks talk parts, recorder ask bar); clipping and safe areas (home search top, AR disc, Premium AR status off-screen, topbarspage row inset, 7-item card bar «Visit», helpers search); the risen chosen disc covering its own label; panels sitting on the bottom bar (celebrations, recorder states); media tile empty corner-disc blob and the dark ellipse behind the picture link; offline banner on demolevel3; error state colour; downloading progress; chosen vs off readable in Premium dark; text straight on the wall photo with no face → the skeleton gives its page the one glass ground (entry pages, tplfull About, pagebars L5, helpersdark, timeline, sheet heads, overlays, Guide card/chat body); demo ≠ app (choose page version, dock-head parts, card paper picture, On tap / bars built the same way); prints: tplsheet after motion settles, long pages split under 16384 px, `index.json` parts filled for demo prints.
- **Decision sheet for the developer (prints, no build):** «chrome over content» — bars and panels over other content (Guide panel over hero title, top bar over guide row, card bar over Quick facts, camera card over the world label): (a) the one glass as today, (b) one kit step for chrome over content (more blur + alpha), (c) (b) + a fade at the head edge. Same 4 cases × 4 looks, side by side. `walk/chrome_over_content.jpg`.
- Then re-shoot only the screens touched, re-run the critics' worst items, then the final test selection.
- From W4c ink: `TsSurface.Solid` (face `--ts-surf-glass-solid`) for the Premium chosen segment key is NOT accepted as decided — the glass-solid face is one of his open decisions. Keep the code, but the chrome sheet adds a second small sheet `walk/chosen_in_well.jpg`: Premium chosen segment key and the off switch track/knob inside a sunk well, 4 looks, (1) effect only (W3 rule), (2) solid face (W4c ink), (3) the CTA accent fill. GlassSeen/OneSurfaceSweep allowance for `ts-surf--solid` only after his pick. Pale gear in Premium dark: re-shoot with no press state left on before calling it fixed.
- **His decisions 29 Dec 23h:** full page over the card = **A** (card hidden under an open full page; the page already enters the path/breadcrumb through its address). **No blur** on the glass (cost on the phone); where chrome needs more separation use smooth or irregular gradients (the top-bar way). The chrome sheet options are now a/b/c/d without blur (see message log); he picks the default glass value and a possible chrome-over-content step from it.
