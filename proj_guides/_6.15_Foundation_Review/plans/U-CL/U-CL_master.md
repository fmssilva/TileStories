# U-CL · master plan (phase B part 1: merge + plan)
Read-only merge of the 8 area audits, the 2 kit coverage passes, `upg_findings_15dez.md`, `../U-CH/U-CH_audit_15dez.md` and `decisions/app-tab.md` (AT-01..141). No code, no Unity. Paths are under `TileStories/Assets/Framework/` unless they start otherwise; `Ui/` = `Services/Runtime/Ui/`, `Kit/` = `Services/Runtime/Ui/Components/`.

The developer's demand (brief, 15 Dec 21:40): every page has a good structure and component hierarchy; **every component comes straight from the App tab and the global tokens**; no second version of anything. This plan names the one part per concept, the page trees built only from those parts, the duplicates, the private tokens, and the rounds that get there, kit first.

Verification status of the inputs is in **§0** (every L/M finding and every «missing in kit» claim checked at its path:line). Where a finding was wrong, the plan below uses the corrected fact.

---
## 0. Verification of the audits (spot-check, 15 Dec)
Method: five read-only Sonnet checkers (one per area group) opened every cited path:line of the L/M findings and returned confirmed / wrong / unsure with a quoted fragment; I re-checked every «missing in kit» claim myself by grep over `Kit/` (results in §0.3). S-size findings were **not** checked: they stay «unverified» and each area round re-derives them at its step 1 before fixing.

### 0.1 Results per audit
| audit | L/M checked | confirmed | wrong | unsure | corrections that change the plan |
|---|---|---|---|---|---|
| kit + cov1 + cov2 | 40 | 39 | 1 (half of KIT-1) | 0 | **KIT-1:** the TsPanelBar Top form *has* a runtime caller: `Ui/Screens/PageView.cs:72` `new TsPanelBar(Bar, TsPanelBar.Opaque, TsPanelBar.Top)` (the sheet page; Top is also the default side, `TsPanelBar.cs:34`). The upg note «only ComponentGallery uses it» is wrong in the same way. KIT-9 real counts: ~66 `Label` creations in 35 kit files (23 `new Label` + 43 `Label x = new()`), exactly 10 `new TsText`; 104 font-size/weight lines in 17 sheets outside Type.uss. KIT-10: 69 `--ts-*` defined in the 5 kit token sheets, 65 of them raw px/numbers. C1-19: Role setter is in 2 components (TsChip has none). C2-1 lives at `Ui/Theme/Rules/GlowRule.cs`, C2-15 at `Ui/Effects/Celebrate/CelebrateEffect.cs`. C2-23: `Ui/` holds 147 `.cs` files. |
| cardshell | 33 | 29 (+3 with count fixes) | 1 (CARDSHELL-32 counts) | 1 (CARDSHELL-15) | **CARDSHELL-32:** `CardTokens.uss` holds 107 `--ts-*` definitions (not ≈70), `ElementTokens.uss` 44; 147 of 149 unique names are not in the theme; 131 are used by card sheets (not 80). **CARDSHELL-11:** `UiIcons.All` = 100 keys (+18 animation frame keys), not 113; CardIcons keys with no UiIcons twin = sources, panorama, video, timeline, chart (+ split → `compare` and zoom → `search` are near twins). **CARDSHELL-15 (tab bar «missing»):** the closest kit part is `TsNavBar` with the `Underline`/`Pill` indicator (`Kit/Nav/TsNavBar.cs:21`); what is missing is only the *scrolling strip* form (many items, words or icon-over-words). CARDSHELL-26: 9 C# users of `.card-pill`, not «a dozen». CARDSHELL-35: 12 `.ts-style-balloons` selector lines, not 8. |
| cardblocks | 36 | 33 (+3 with count fixes) | 0 | 0 | CB-10: 88 `new Label`, 5 `new TsText`, 100 font-size lines. CB-15: `CardIcons.Create()` at 5 sites (not 18); 104 `card-icon--` lines. CB-36: 15 `new CardImage` in Blocks (ZoomImage is `Sheet/ZoomPanSurface.cs`). CB-52: 29 caption rules (not ~20). CB-20: the three prev/next rule sets are identical line for line. CB-47 / CB-32: no compare handle and no answer state in the kit (grep). |
| media | 18 | 18 | 0 | 0 | MEDIA-1: 41 numeric `--md-*` file-wide, 34 on `.ts-app`. **C# line numbers in MEDIA-9/14/16/30 are wrong** (e.g. `VideoPiece.cs:39` not :711; `AudioPiece.cs` has 153 lines; `MediaTileView.cs` 188): the round must re-find them by name. MEDIA-28: 16 kit-class selectors confirmed (MP 11, MG 3, MT 2). |
| guide | 12 | 12 | 0 | 0 | **GUIDE-2:** `TsSheet.HeadOff` already exists (`Kit/Surfaces/TsSheet.cs:155`, `Surfaces.uss:90`); the defect is the guide's own corner ⌄, and the kit lacks a «head with minimise» form. So **U-CH G5 («add a head-off option») is obsolete**. **GUIDE-14:** the kit builds no transport row; `TsMini.Controls` is an empty container (`Kit/Mini/TsMini.cs:21,82`); AT-47 is decided but unbuilt. |
| appshell | 17 | 17 | 0 | 0 | APPSHELL-9: `--ts-entry-*` is ~64 per-format blocks, 640 declarations in `Theme.default.uss` (2380…3208), used 22×. APPSHELL-30: ~32 `.ts-style-*` and 6 `.ts-mode-*` rule lines (comments excluded); Camera/Choose/Explore hold 3 more `.ts-mode-*`. APPSHELL-34 confirmed: You and Settings have no view (`AppLaunchHost.cs:91-92`, `AppScreensHost.cs:277`). |
| wall | 16 | 16 | 0 | 0 | **WALL-12 caveat:** the marker gold `#F2CA71` (6 copies) is **not** `--ts-wall-mark` (= `--ts-pal-glass-orange-400` rgb 242,181,68): reading the token would change the world markers' colour → developer decision D-9. WALL-29: `TsSlider` has one pin with words + two end words, no multi-stop ruler. |
| find (+DevTools) | 11 | 10 | 1 (half of FIND-11) | 0 | **FIND-11:** `TsPanelBar(VisualElement row, surface, side)` already takes any row (MediaItemPage.cs:830 uses it), so the search head can be a TsPanelBar Top holding a TsField row today; no new kit head is needed for Find. DevTools asmdef constraint `UNITY_EDITOR || DEVELOPMENT_BUILD` confirmed (`DevTools/TileStories.DevTools.asmdef:34`). |
| upg_findings_15dez | 4 notes | 3 | 1 | 0 | Note 1 «only ComponentGallery uses the Top form»: wrong (PageView sheet page). Notes 2-4 confirmed by MEDIA-11, GUIDE-1/2, APPSHELL-1/17/34. |
| U-CH 15 Dec | used as hint | — | G5 obsolete | — | G5 superseded (HeadOff exists). M1 (strip count) and G1 (TogglePause) are behaviour, kept in the Media / Guide rounds. |

### 0.2 Line-number trust
Kit, Guide, AppShell, Wall, Find, Card blocks: cited lines hold within ±5. **Media pieces and card shell partial reads:** re-find by symbol name. Every round's step 1 re-derives its rows on disk (worker §3.1).

### 0.3 «Missing in kit» claims, checked by grep over `Kit/` (15 Dec)
| claim | verdict | evidence |
|---|---|---|
| TsTopBar | missing (confirmed) | no `TsTopBar` anywhere; heads = PageTopBar, TsPanelBar Top, TsSheet head, TsPanel.TopRow (`TsPanel.cs:87`), TsMini row |
| PageTopBar subtitle / free slot | missing | `PageTopBar.cs:25-33` fixed parts (Close, Where, Back, Down, Head, Title Label, Path) |
| TsText weight / ellipsis / link / over-picture | missing | `TsText.cs:18` roles only; `Weight` exists only in PageTopBar/TsNavBar |
| caption plate over media | missing | no caption part; TsBadge forms `accent, soft, correct, dot, tag, soon` (`TsBadge.cs:16`) + glass option |
| TsStatusDot kinds wall / family / count | missing | `TsStatusDot.cs:15` statuses `ok, look, limited, gone, error, off, chosen` |
| TsProgress clocks / indeterminate / dots form | missing | `TsProgress.cs:16` shapes `bar, segments, ring`; Thin; count words |
| TsDots pill | missing | `TsDots.cs` count, at, count words only |
| standalone grabber | missing | `grabber` only in `TsSheet.cs` / `Surfaces.uss:92` |
| sheet head with minimise | missing | TsSheet head = title, line, ✕ (`TsSheet.cs:112-123`) |
| TsSheet head-off | **exists** | `TsSheet.cs:155` (U-CH G5 obsolete) |
| TsPanel card kind / open-top / size option | missing | `TsPanel.cs:16` kinds `glass, solid, ink, raised, stage` |
| TsEmptyState illustration slot | **exists** | `TsEmptyState.cs:36` (the *drawings* are missing, not the slot) |
| TsListRow flush / leading disc / marked line / info line | missing | `TsListRow.cs` words, line, icon, picture, trailing, Chosen, Expanded, progress |
| TsOpenRow (AT-48, ticked [x]) | **missing** (the decision is ticked but nothing is built; `Card/Runtime/Elements/OpenRowView` still owns it) | no `TsOpenRow` |
| divider / ornament | missing | none |
| stepper (‹ eyebrow ›) | missing | none |
| tab strip (scrolling) | partly: TsNavBar Underline/Pill exists; scrolling strip form missing | `TsNavBar.cs:21` |
| TsNavBar rail | missing | no rail/orientation |
| SetWords on TsSegmented / TsChoice | missing | none |
| TsChoice answer state | missing | `TsChoice.cs:61` only `__opt--on` |
| button pair that stacks | missing | none |
| compare handle (AT-56) | missing in kit | lives in `Media/Runtime/Page/Pieces/ThenNowPiece.cs` (Media) and `Card/Runtime/Blocks/Media/BeforeAfterBlockView.cs` |
| media tile | missing | `TsTile` = thumb + name + line; picture tile is `Media/Runtime/Page/MediaTileView.cs` |
| disc motif (round picture) | missing | `TsMaskedImage.cs:18` motifs `soft, arch, scallop, cartouche` |
| blurred fill on TsMediaFrame | missing | `TsMediaFrame.cs:16-17` shapes, controls |
| transport row (AT-47) | missing | `TsMini.Controls` empty container |
| stepped time ruler | missing | `TsSlider.cs:63` one pin |
| screen / page frame, page scroller, picture backdrop veil | missing | no screen part; `SafeAreaHelper` exists (`Ui/Shared/SafeAreaHelper.cs:74`) |
| icons: video, panorama, timeline, chart, sources, die, azulejo, quote | missing | `UiIcons.cs` key list (100); `compare`, `search`, `turn3d`, `turnPhone`, `animate` exist |
| hand / finger glyph | missing | none in UiIcons (TsDemoHand paints its own) |
| locator strip, loupe, status scale, monogram, swatch, size stage, string knot, drop zone, motion marks | missing | domain-only today (verified by the checkers' greps) |

---
## 1. Target kit — one App-tab part per concept
Rules for every row: the part lives in `Kit/`; its look comes only from theme tokens (`--ts-*` in the Theme asset); options are named kit options (root class modifiers), never domain selectors; **look values are not set here** (U-AT5 p1c picks them; a new part starts on today's token values). Specs of missing parts come from the cited mockup prints and decision IDs; where a mockup and the Lab differ, the mockup wins.

Print folders: `D/` = `proj_guides/_4.2_TileStories_Lab/design_review/` (e.g. `D/at1/u_atf/p-topbar.jpg`, `D/at2/at2_topbar_phones.jpg`, `D/md2_media/`, `D/st1/`, `D/conf_ab/`).

### 1.1 Page level
| concept | target part | grows from (existing) | absorbs (every version) | options and tokens it needs |
|---|---|---|---|---|
| **Page frame / screen** | `TsScreen` (new, `Kit/Page/`) | `Ui/Screens/PageView.cs` (two code paths, KIT-40) + `Ui/Shared/SafeAreaHelper.cs` | `.entry-page`, `.st` (Entry.uss:17,115), `.xp` (Explore.uss:4), `.app-screens__ground` (AppScreens.uss:71), `.scan-frame` ground (Camera.uss:129), 3× `PadSafe` (EntryPageView.cs:207, ExploreView.cs:86, StartView.cs:99), 3× `El()` helper; `search-ui` + `search-top/bottom` placement (SearchUIHost.cs:151-176); `.ts-pageview__row`/`__page` (Page.uss:178-180); 3 safe-area structs (KIT-C2-26) | forms: `page` (top bar + scroll body + foot), `sheet` (head in sheet + dock), `over-camera` (no ground); ground token **one**: `--ts-page-ground` (today `--ts-bg` vs `--ts-sheet-open`, D-6); slots: Head (TsTopBar), Body (TsScroll), Foot (TsButtonStack / TsNavBar), Dock (TsSheet); safe area inside. Spec: AT-13 templates (Sheet page, Full page with hero, List page, Form page, AR screen), AT-14; prints `D/at1/u_atf/p-sheetpage.jpg`, `pg-full.jpg`, `pg-form.jpg`. |
| **Page scroller** | `TsScroll` (new) | none (raw `ScrollView`s) | EntryPageView.cs:57-62 (+ minHeight in C#), card `Stack.Scroll` (PoiCardSheetView), GuideOptionsSheet questions ScrollView, FilterTrayView ScrollView, BlockFullView (`card-full-view`) | hidden scrollers, edge fade (the shared fade part, §1.9), min-height = page. |
| **Picture backdrop** | `TsBackdrop` (new) | `AppShell/Runtime/Onboarding/Screen/EntryBackdrop.cs` (picture + TsHills + veil) | 12 PNG ramps/veils (`EntryRamp*`, `EntryVeil*`; Entry.uss:22-39, 90-97), `.ts-composed__fade` PNG (`hero_scrim.png`), card hero `TonePainter` scrim (HeroWordsOnPicture.cs:70) | picture, drift motion role, veil gradient drawn by the shared fade part, hills on/off; tokens `--ts-backdrop-veil-*` from today's PNG stops (values unchanged, sampled). Spec: conf_ab prints `D/conf_ab/` (start/hello), AT-13 «Full page with hero». |

### 1.2 Bars
| concept | target part | grows from | absorbs | options / tokens |
|---|---|---|---|---|
| **Top bar (page head)** | `TsTopBar` (new name; one class) | `Kit/Page/PageTopBar.cs` (row, slots, path, capsule, over-media, title weight) + `Kit/Surfaces/TsPanelBar.cs` (surfaces gradient/opaque/glass/over-media/page/auto, Top form lead/trail/large title) + `TopBarRule` | PageTopBar; TsPanelBar Top form; TsSheet classic head (TsSheet.cs:112-123, Surfaces.uss:78-96); TsPanel.TopRow (TsPanel.cs:87, Surfaces.uss:27-33); `.ts-pageview__row`; TsMini row 1 (Mini.uss:19-39) → in-panel form; card TopShade/ChromeBand/TopFade + `.poi-card__header` + own ✕ + menu Button (PoiCardSheetView.cs:24-35,316-332; CardFlowHeader.cs:41-46,95-107; PoiCard.uss:80-200); card `.card-header__title` + hero plate (HeaderBlockView.cs:105-109, About.uss:10-42, Media.uss:274-330); Media `md-page__line` (MediaItemPage.cs:836-842); gallery overline (MediaGalleryPage.cs:112-121, MT.uss:5-25; GalleryMediaLook overline); Media pinned bar (MG.uss:188-198); Guide panel head (GuidePanelView.cs:98-124) + options-sheet corner ⌄ (GuideOptionsSheet.cs:43-47); entry top strip (EntryPageView.cs:52-55); Explore title (ExploreView.cs:30-35); Find `search-top` (SearchUI.uss:24-54); AR panel head (ArStatus.uss:15-29); card menu head (NavItems.cs:111-137); gallery `cg-md-head` (cg.uss:102); 3× round glass-s button (KIT-2) | **one row**: lead slot (1 button: ✕ / ‹ / ⌄ / avatar / dots pill) · title (TsText heading, bold|medium AT-129) + optional second line (path **or** subtitle, MEDIA-11, NB-81) · trail 0–3 buttons (AT-65/68, AT-140 «1 left, 0–3 right»). Forms: `page` (48 pt row, AT-68/74), `capsule` (over picture/wall, AT-111), `in-panel` (sheet/panel head; minimise ⌄ end action, GUIDE-1/2), `large` (title large under the row, Explore/You, from TsPanelBar Top), `pinned` (sticky over a scroll, MEDIA-34/41), `row` (hands any row, e.g. a search TsField row, FIND-11). Surfaces from TsPanelBar unchanged (gradient 0→90 %, AT-140; glass; over-media; page). Tokens: `--ts-topbar-*` (exist), `--ts-touch-target`; head margin DC-69 lives here (AT-52). Prints: `D/at2/at2_topbar_phones.jpg`, `at2_topbar_looks.jpg`, `at2_topbar_variants.jpg`, `D/at1/u_atf/p-topbar.jpg`, `p-panelbar.jpg`, md-22 / md-01 (`D/md2_media/`). |
| **Panel head** | `TsTopBar` form `in-panel` | TsPanel.TopRow | GuidePanelView head; TsSheet head; AR panel head; TsMini row 1; Media raised-card head (MediaItemPanel.cs:511-521) | lead = avatar or icon disc (TsIconButton with `Status`, WALL-25), title + caption line, end = ⌄ / ✕; the low-screen re-parenting (GuidePanelView `FitLow`) becomes an option `low` (GUIDE-1). |
| **Sheet head** | `TsTopBar` form `in-panel` inside `TsSheet` | TsSheet head | TsSheet own Labels (KIT-6); GuideOptionsSheet HeadOff + own ⌄ | `HeadOff` stays; head end action = close ✕ or minimise ⌄. |
| **Foot / command bar** | `TsPanelBar` side `bottom` + `TsButtonStack` | TsPanelBar bottom side | Media `md-page__commands/__kinds/__base` + Full glass row (MediaItemPage.cs:112-115, MP.uss:15-17,45,59,119; MEDIA-33); card sticky CTA strip (About.uss:592-629); card footer (PoiCard.uss:601-620); card Next-up row (NextUpNavView.cs:44-62) | rows of TsIconButton (label, cta) or TsButton; surface kinds of TsPanelBar; height token `--ts-commandbar-row` (= today `--md-row` 64). Prints: md-12 item page (`D/md2_media/`), `D/at1/u_atf/c-item.jpg`. |
| **Nav bar** | `TsNavBar` | `Kit/Nav/TsNavBar.cs` | card `nav-bar__items` bottom bar + `bar_sheet` list (BottomBarNavView.cs, BarSheetNavView.cs; Navigation.uss:298-370); card icon set injected (`CardBarIcons`, NavBarView.cs:17-31); rail made from outside (MainScreenHost.cs:249-256,537-538) | option `rail` (vertical, APPSHELL-24); icons only from UiIcons; nav look in USS not C# (KIT-C1-2/3); prints `D/at1/u_atf/c-navbar-main.jpg`, `c-navbar-card.jpg`, `D/nb2/`. |
| **Tab bar** | `TsNavBar` form `strip` (new form, not a new class) | TsNavBar Underline/Pill indicators | card `NavTab` text/icon tabs (NavItems.cs:29-61, Navigation.uss:5-112) | scrolling, words or icon-over-words, count; indicator underline|pill (exists). D-11 asks whether the card keeps tabs at all (DC decision). |
| **Sub-row** | `SubRowView` | itself | period keys = local tab control (SubRowView.cs:167-180) → TsSegmented; Nav.uss re-skin of TsIconButton (KIT-12) → TsIconButton forms | kinds per AT-126; close = TsChevron Secondary (AT-75/79). Print `D/dc3/d06_sub.jpg`, `D/at1/u_atf/c-subrow.jpg`. |
| **Transport row** | `TsTransport` (new, in `Kit/Mini/`, AT-47) | `TsMini.Controls` + `MiniRule` modes | GuideMiniFace.cs:125-135, GuideCardStrip.cs:105-123, GuideOptionsSheet.cs:66-72 (+3 `TogglePause` → `TourRunner.TogglePause`, U-CH G1); Media TimeRows keys (TimeRows.cs:637-643) where the same ↺10 · ▶/❚❚ · ⟲ sit; audio guide block play disc + scrubber (CB-22/23) | parts: back10, play/pause (or capsule), stop, fwd10, speed chip, up; modes from MiniRule. Print `D/at1/u_atf/c-mini.jpg`. |
| **Time ruler** | `TsSlider` form `stops` (new form) | `Kit/Controls/TsSlider.cs` (marks + pin) | WallTime ruler (TimeControlView.cs:179-229, TimeControl.uss:54-133) | n labelled stops, now tick, tap-to-sweep, knob = slider thumb; the eras/data stay WallTime's (TsSlider.cs:9). Spec: `decisions/time.md` + `D/` time prints (named at the WallTime round). |
| **Time bar (media)** | `TsSegmentBar` (as a `TsProgress` form, §1.5) | `Kit/Media/TsSegmentBar.cs` | card `AudioScrubber` (Guides.uss:80-99); Media floating video progress (FloatingVideo.cs:435-440); Find `listen-bar` (SearchUI.uss:212-217) | names, knob, clocks (start/end, GUIDE-10). |
| **Stepper** | `TsStepper` (new, small) | none | Media tour stop head (MediaItemPanel.cs:255-262), card family pager words (Navigation.uss:674-718) | ‹ TsChevron Secondary · eyebrow · TsChevron Secondary ›. Print `D/at1/u_atf/c-points.jpg`. |

### 1.3 Buttons and roles
| concept | target part | grows from | absorbs | options / tokens |
|---|---|---|---|---|
| **Button** | `TsButton` | `Kit/Buttons/TsButton.cs` | `.card-pill` (CardParts.uss:651-662, 9 users), 3 identical prev/next sets (Stories.uss:143-163, Play.uss:242-262, Stories.uss:278-298), card actions (About.uss:533-629), ShowOnWall / PlaceInAr / Collect / TodayMap pills (CB-18/19/21), card page-foot cards (PageFootView.cs:29-31), NextUp button, Find `search-button` (no rule at all, FIND-7), Time chips (TimeControlView.cs:278-283), dev `Action()` ×3 (if D-1 says no exemption) | kinds as today (AT-105/109/110 outline/outline-bold); roles (AT-32); press = effect role (AT-44); one press-scale token (KIT-15). |
| **Button pair / stack** | `TsButtonStack` (new) | ConsentView `FitActs`/`Wider` (ConsentView.cs:180-197) | entry foot stacks (Entry.uss:140,173,176,211; Camera.uss:101,124-125; Choose.uss:41; Main.uss:35) | same width, stacks when words do not fit; gap token. Print `D/conf_ab/` a2_consent. |
| **Icon button** | `TsIconButton` | `Kit/Buttons/TsIconButton.cs` | 6 card media round buttons (CB-22), card menu Button (CARDSHELL-3), card crossed-bar ✕ (CARDSHELL-19), TsShowFrame soft ✕ disc (KIT-35), TsNavBar Disc/Hi (KIT-C1-3), AR head badge (WALL-25), Explore/Consent icon discs (§1.4 marked line), Wall wow disc (CB-45) | forms `sub-row`, `close`, `scroll`, `chevron-disc` (KIT-12 rules move in); **one** over-media fill token (KIT-12: today `--ts-chrome-glass-hero` vs `--ts-topbar-over-media`, D-7); `Status` dot (exists, TsIconButton.cs:106); state base shared with TsButton/TsChip (KIT-C1-19). |
| **Avatar** | `TsAvatarButton` | itself | ring painter copy (KIT-C1-7 → TsProgress ring) | sizes as tokens (KIT-C1-6). |
| **Chevron** | `TsChevron` | `Kit/Page/TsChevron.cs` | `TsIcon("chev"/"up"/"next"/"back")` used as controls: PathListView.cs:192, TsPointMarker.cs:38, SubRowView.cs:238, TsPointer.cs:23, TsPictureLink.cs:19, TsVoiceRecorder.cs:80, ArStatusPanelView.cs:90, Explore.uss chev, gallery Settings demo; Painter2D chevrons EdgeIndicatorView.cs:268; path `›` text step (PathLineView.cs:220) | forms primary/secondary/alert, looks (AT-128); AT-45/86. |
| **Role tint** | one role custom-property set | `ButtonStateRule.RoleHue` | 5 copies (KIT-C1-1: Buttons.uss ×4 selectors, Nav.uss pointer kinds, C# hue, ActionRoles, CelebrateEffect.Roles) | `--ts-role-*` read by every consumer. |

### 1.4 Rows, lists, chips
| concept | target part | grows from | absorbs | options / tokens |
|---|---|---|---|---|
| **List row** | `TsListRow` (+ `TsList`) | `Kit/Lists/TsListRow.cs` | card rows ×6 (CB-30: facts, practical, sources, nav-contents, locator neighbours, related), card compact row (CompactRowView.cs), drawer / more / contents rows (CARDSHELL-20/21/22), Media point row + raised card + invite card + info row (MEDIA-17/18/27), Explore camera row (ExploreView.cs:36-51), Privacy count row (PrivacyView.cs:45-48), TsChoice option (KIT-C2-21a), `.ts-seg--list` (KIT-C1-13), path-list Here/rows (KIT-22), dev rows | options: `lead` = icon \| disc-icon \| marker \| picture \| dot \| check/cross; `flush` (WALL-24); `chosen`; `expanded`; `info` form (ⓘ + words, MEDIA-27). Print `D/at1/u_atf/c-listrow.jpg`, `c-kitlists.jpg`. |
| **Marked line** | `TsListRow` lead `dot`/`check`/`disc-icon`, form `line` (no row chrome) | TsListRow | Consent icon-disc lines (ConsentView.cs:165-176), Privacy dot lines (PrivacyView.cs:91-93), card list element bullets (ListElement.cs:99-101) | conf_ab a2_consent print. |
| **Open row** | `TsOpenRow` (AT-48, decided, not built) | `Card/Runtime/Elements/OpenRowView.cs` | the card's per-glyph shine (OpenRowView.cs:254-324), card page-foot «next» | kinds Page · Expand; looks plain · nudge · shine; chevron AT-45. Print `D/at1/u_atf/c-openrow.jpg`. |
| **Chip / chip row** | `TsChip` / `TsChipRow` | `Kit/Chips/*` | card `NavChip` + facet bar (NavItems.cs:78-97, NavChipRow, NavFacetBar), card time chip (CardTimeChip.cs, literal 36px), placed-model chip (PlacedModelChipView.cs: no rule anywhere), quick-facts cells, video chapters (CB-28), Find facet `Toggle` + `.suggestion` Button + `.facet-chips` row (FIND-4/5), Guide questions ScrollView + own chip row fit (GUIDE-12), Time entry chip (WALL-27), Camera name tag (APPSHELL-22), Choose quick row | options `shrinkable` first chip (GUIDE-6), `icon` form (CARDSHELL-39), over-media (exists). Print `D/at1/u_atf/c-chips.jpg`, `c-filters.jpg`. |
| **Choice** | `TsChoice` | `Kit/Talk/TsChoice.cs` | quiz answers, dialogue replies (CB-32), Choose grid overrides (Choose.uss:16-29,91-92) | `answer` state right/wrong (new), `SetWords(i)` (new, APPSHELL-29), columns, tilt option reading `--ts-tilt` (APPSHELL-27, AT-116). |
| **Segmented** | `TsSegmented` | itself | old Settings demo chip rows (KIT-33), entry language restyle (Entry.uss:131), Find `.view-modes` overrides (SearchUI.uss:84-91), sub-row period keys | `SetWords`, `compact` (exists `Size`), surface option (FIND-6). |
| **Tile** | `TsTile` | `Kit/Lists/TsTile.cs` | card related cards (CB-31) | as is. |
| **Media tile** | `TsMediaTile` (new) | `Media/Runtime/Page/MediaTileView.cs` + `MediaTile.uss` | card Best of patch (`Card/Runtime/Blocks/Media/Media.uss:15`) | picture, focus crop, kind tag (TsBadge), play disc (TsIconButton), wall mark (TsStatusDot `wall`), stage tint; motion (MediaTileMotion) as an Effects preset. Print md-02/md-28 (`D/md2_media/ly_gal_open_s_*.jpg`), `D/at1/u_atf/c-gallery.jpg`. |
| **Stamp** | `TsStamp` | itself | card collect stamp (CB-34) | — |

### 1.5 Progress, dots, pills
| concept | target part | grows from | absorbs | options / tokens |
|---|---|---|---|---|
| **Progress** | `TsProgress` | `Kit/Messages/TsProgress.cs` | `ts-row__progress` / segment line (Lists.uss:36), TsSegmentBar track (Media.uss:78-81, mixes 2 heights), sub-row `track-line` (Nav.uss:296-297), sheet `edge` (Surfaces.uss:213), Timeline rails (Timeline.uss:13-20,168-174), card progress map (ProgressMapNavView.cs), collect track, story segments, poll fill (CB-24/25), Media float progress, Find listen bar, Guide clocks (GUIDE-10), TsAvatarButton ring painter | shapes bar · thin · segments · ring · `time` (= TsSegmentBar: names, knob, start/end clocks) · `listening` (indeterminate, FIND-8); **one** height token per shape (`--ts-progress-height`, `--ts-segment-height` today, KIT-26) and one track colour. |
| **Dots (pager)** | `TsDots` | `Kit/Messages/TsDots.cs` | entry dots pill (Entry.uss:123-128), Media density pill + dots (MG.uss:207-222), audio carousel dots (MP.uss:157-159), card gallery / life-line / locator dots (CB-26), sub-row stop dots (KIT-C1-14), Time ticks (TimeControl.uss:79-92) | option `pill` (glass pill around); count words (exists). |
| **Status dot / mark** | `TsStatusDot` | `Kit/Buttons/TsStatusDot.cs` | chip dot (Chips.uss:27-41), message status (Messages.uss:22), badge dot, timeline dot/ring (Timeline.uss:48-58,160-166), wall-mark dot (Buttons.uss:322), Media tile wall dot + strip dot (MT.uss:102-112, MG.uss:110-116), recorder dots (KIT-C2-21c), Privacy dots, card status ring PNG (CB-16, About.uss:459) | kinds `wall`, `family`, `count`, `status` (+ today's statuses); one size token family (today `--ts-dot-size`, `--ts-status-dot`, `--ts-timeline-dot`, `--ts-point-marker-badge`, `--md-wall-dot*`). Print `D/at1/u_atf/c-states.jpg`. |
| **Pill / tag / badge** | `TsBadge` | `Kit/Messages/TsBadge.cs` | glass tag, TsRecon pill, celebrate chip, demo-hand label, path pill, countdown (KIT-27), timeline now tag (KIT-C2-8), TsPointer pill, TsPictureLink tag, segbar touched (KIT-C1-15), card picture tags ×5 (CB-29), card sources chip (CB-27), card video badge, Media «Drag to turn» fake button (MEDIA-25), opener pill (CARDSHELL-8) | forms as today + `caption` (§1.8); **one pill geometry** (padding, radius = `--ts-pill-radius`). |
| **Point marker** | `TsPointMarker` | `Kit/Page/TsPointMarker.cs` | Camera markers `cam-view__mk` = Choose `chs-pv__mk` (identical, U-CH O2), card hotspot pin + detail number + process step number (CB-35), minimap dot (FIND-12: data colour stays) | numbered, link badge, chosen blur (AT-84). |

### 1.6 Surfaces
| concept | target part | grows from | absorbs | options / tokens |
|---|---|---|---|---|
| **Panel** (one kind set) | `TsPanel` kinds `glass · solid · ink · raised · stage · card` | `Kit/Surfaces/TsPanel.cs` | TsMaterial kinds (glass, balloon, solid-lip, solid-lip-s, frame) + asset Materials list (KIT-25, KIT-C2-25) → TsMaterial becomes «wear» for non-panels only; TsBubble surfaces; tile glass; 5 «card on a surface» looks (choice option, tile, mini pop, dialog, itembar thumb, KIT-24) + timeline card (KIT-C2-10) → kind `card`; path-list panel/rows (KIT-21/22) → `solid` + option `open-top`; downloads plate (KIT-23); card block frame (BlockFrame.cs, 9-slice PNG), section sheet (PoiCard.uss:419-518), drawer, pager cues, nav-top pill, footer (CARDSHELL-6/7/20/24/41); card element callout/definition/pull-quote panels (CARDSHELL-9/30), 7 block panels (CB-43); Media `.md-soon`, `.md-model--solid`, commands glass (MEDIA-36/37), Guide caption plate (= ink, GUIDE-15), Guide/strip radius overrides (GUIDE-4); Camera panel (Camera.uss:85-93), Choose preview band/card (APPSHELL-26); Find `.search-panel` ×4 (FIND-10); WallTime `.ts-time` panel (WALL-33); `.ts-wall-panel__page` (WALL-32); dev panel box (if no exemption); gallery `cg-*` stages (KIT-30) | options: `nested`, `cta`, `live` (exist), `open-top`, `size` = s|m|l (padding + radius; GUIDE-4 asks radius-xl), `tint` = family (card section sheets). Volume per kind (TsVolume). Prints `D/at1/u_atf/el-surfaces.jpg`, `D/at1/u_atf/p-card.jpg`, `paineis_*` prints (AT-77/108/123). |
| **Sheet** | `TsSheet` | `Kit/Surfaces/TsSheet.cs` | card sheet root (PoiCard.uss:17-32, own element on SheetMotion), card side form (PoiCard.uss:884-890), card full view (BlockFullView), GuideOptionsSheet height override (GuideStrip.uss:27), Camera bottom panel, card menu panel, dev panel | options `fit` (content height, GUIDE-3), `side` (landscape, CARDSHELL-4), stops peek/half/full (exist), dock (exists). Print `D/at1/u_atf/p-dock.jpg`, `p-sheetpage.jpg`. |
| **Grabber** | `TsGrabber` (part, exposed by TsSheet) | `.ts-sheet__grab-bar` (Surfaces.uss:92) | Media panel grabber (MediaItemPanel.cs:76-79, `--md-grabber-*`, other colour) | one colour token (D-8: `--ts-line` vs `--ts-ink-3`). |
| **Veil / scrim** | `TsVeil` forms `glass` · `scrim` | `Kit/Surfaces/TsVeil.cs` | sheet dim, dialog scrim (Surfaces.uss:65,150), path veil, demo-hand veil (KIT-37), card menu scrim (Navigation.uss:451-474), scan-frame dim (Camera.uss:131-133) | AT-103. |
| **Dialog** | `TsDialog` | itself | own Labels → TsText (KIT-7) | — |
| **Stage (over the wall/camera)** | `TsPanel` kind `stage` | exists (AT-123) | Media soon plate, model/360 plates | — |
| **Light / glow / halo** | `TsLight` (one owner per root), `TsHalo` | `Kit/Surfaces/Light/TsLight.cs`, `TsHalo.cs` | TsLight per-instance copies in TsPanel/TsBubble/BlockStackView (KIT-C2-20), card RimLightView (CARDSHELL-51), CelebrateEffect band, TsVoiceRecorder glow, TsHalo 7-band vs recorder 10-band (KIT-C2-11); Azu drop-zone ring (GUIDE-18) → TsHalo `ring` | glow table as tokens per style × mode (AT-43, KIT-C2-1). |
| **Show frame** | `TsShowFrame` | itself | Camera viewfinder corners (Camera.uss:44-48, AT-50/102), card show bar (CardShowMark.cs, CARDSHELL-38/48) → option `bar` | — |
| **Hand line** | `HandShapeRule` + `TsRoughFrame` (one painter, AT-01/72/137) | itself | Playful outline + lip re-written in domains (Explore.uss:19-22, Camera.uss:57,93, Choose.uss:80-81, PoiCard.uss:843-848, Components.uss:650-652; 32+12 `.ts-style-*` lines) | none new; domains lose every `.ts-style-*` rule. |

### 1.7 Elements
| concept | target part | grows from | absorbs | options / tokens |
|---|---|---|---|---|
| **Text** | `TsText` roles only | `Kit/Type/TsText.cs` (11 roles) | **kit:** ~66 Label parts in 35 kit files (KIT-9, list in audit_kit §C.2) · **card:** 88 block `new Label` + ~40 shell rules + CardTextView paragraph/lede/drop cap/definition + ElementStyle class families + `ToUpper` caps (CB-10/11/52, CARDSHELL-9/10/47) · **Media:** `md-page__line`, `md-panel__first`, time labels, video caption (MEDIA-11..15) · **Guide:** strip caption, clocks, link rich text (GUIDE-9/10/17) · **AppShell:** 29 override lines + `--ts-entry-*` second scale (APPSHELL-8/9) · **Wall:** time labels, OnTap type overrides + `ToUpperInvariant` (WALL-14/17) · **Find:** 4 local text styles (FIND-3) · rich-text look markup in C# (KIT-C1-11) | new options: `weight` bold|medium (AT-129/122), `ellipsis`, `align`, `on` = picture|scrim (ink + halo, CB-13), `tilt` (AT-116); new roles: `lede`, `link` (GUIDE-17), `dropcap` (form of lede), `count` (bold caption); entry sizes become a **step on the display roles** (`display-xl` per format), so `--ts-entry-*` goes (D-5). Prints `D/at1/u_atf/el-type.jpg`, `tokens_type.jpg`. |
| **Icon** | `TsIcon` + `UiIcons` **only** | `Kit/Icons/*` | CardIcons USS-part icons (27 keys, 104 `card-icon--` lines in CardParts.uss) and `CardIcons.VectorGlyph` (14 Painter2D shapes, CardIcons.cs:133) (CARDSHELL-11/12, CB-14/15, AT-97); `CardBarIcons` injection; marker sprites as icons (WALL-13); Painter2D chevron and finger (KIT-C1-8); TsHalo gold ticks; ✦ two keys `spark`/`sparkles` (KIT-C2-11) → one | add keys: `video`, `panorama`, `timeline`, `chart`, `sources`, `die`, `azulejo`, `quote`, `hand` (verify `split`→`compare`, `zoom`→`search` with the card owner); icon stroke via `--icon-stroke` (AT-98); TsIcon may take a sprite only for wall-category content icons (D-10). Print `D/at1/u_atf/el-icons.jpg`, `icons_ref/`. |
| **Caption over media** | `TsBadge` form `caption` (the one plate) | TsBadge tag/glass | Media video caption (MP.uss:145, `--ts-scrim-hero`), Guide tour caption (`TourCaption.uss`, `.ts-guide-cap`, `--ts-chrome-glass-hero`, `bottom: 180px`), Mini caption row (Mini.uss:49-55), card video panel caption | U-CH M11 open: which of the two looks wins is **D-4**; recommendation: the ink panel look (AT-123 grammar, `--ts-chrome-glass-hero`, on-scrim ink). |
| **Divider** | `TsDivider` (new) | none | `md-page__rule`, card `.card-open-section__divider-*` (PoiCard.uss:707-734), `.ts-el-divider` + azulejo glyph (Components.uss:298-319), dev section line | forms `hair`, `ornament` (azulejo icon). |
| **Empty state** | `TsEmptyState` | `Kit/Page/TsEmptyState.cs` (clean, KIT-34) | Media gallery soon (MediaGalleryPage.cs:152-160) + item stage `ComingSoonPiece` (ItemPage.cs:475), Camera refused disc (APPSHELL-23), Find `.results-empty` (FIND-9) | kit illustrations for the slot: `azulejo` (from ComingSoonPiece Painter2D), `effect` (audio rings), `camera-off`. Print `D/at1/u_atf/c-empty.jpg`. |
| **Media frame / picture** | `TsMediaFrame` + `TsMaskedImage` | `Kit/Media/*` | card `CardImage` ×15 (CB-36), card `MediaFrame` element (CARDSHELL-31, AT-56), card ZoomPanSurface/PictureViewer captions (CARDSHELL-49), Media blur fill (PicturePiece), thumbs ×7 (KIT-29: row pic, tile pic, stamp, itembar thumb, mini pic, plink, bubble picture) + Media panel thumbs (MEDIA-19) + Media tile picture, OnTap CPU-cut portrait (WALL-31) | motif `disc` (new), option `fill` = blurred, one `thumb` form for all thumbs (sizes s/m/l tokens), `unavailable` words. |
| **Compare handle** | `TsCompare` (new, AT-56) | `Media/Runtime/Page/Pieces/ThenNowPiece.cs` (handle line + `TsIconButton("compare")` + TsBadge year tags) | card `BeforeAfterBlockView` clip + handle (CB-47) | one pega for card and Media page. |
| **Read-along** | `TsReadAlong` | itself | Media lit line `.md-panel__line--lit` (MP.uss:176-177) | lit state as a kit state. |
| **Bubble** | `TsBubble` | itself | Guide `.ts-style-*` bubble faces (GUIDE-7), ask-offer rules in Guide sheet (GUIDE-8), dialogue bubbles (CB-33), Premium tail Painter2D vs Playful tail (KIT-C2-21b) | kinds `flat`, `offer` (signed). |

### 1.8 Fields and controls
`TsField` (ask form = `AddAskTools`; absorbs GuideOptionsSheet's text field + loose mic, GUIDE-13; Find facet nothing; dev masked TextField if no exemption) · `TsSwitch` · `TsSlider` (+ `stops` form §1.2) · `TsSegmented` (§1.4). No new parts; domain overrides of `.ts-field__input` font (GUIDE-5) move to a field size option.

### 1.9 Effects, painters, motion
| concept | target part | absorbs |
|---|---|---|
| **Fade / gradient** | one fade part (LookKit `FadePainter` behind a kit `TsFade`) | TsPanelBar gradient painter, ScrollPaper, TsChipRow mist, SubRowView mist (KIT-38, C1-21), PathLineView per-glyph alpha (C2-17), Entry PNG ramps, `.ts-composed__fade` PNG, Media gallery `style.opacity` fades (MEDIA-42). |
| **Painter primitives** | `PaintKit` (round rect, dash, soft glow) inside `Kit/` | 3 round-rect copies (TsRing, TsReadAlong, TsHalo), 2 dashed lines (TsTimeline, TsRoughFrame), 2 glow band painters (KIT-C2-11). |
| **Effects library** | `UiEffects` roles (AT-06/07/15/44) | TsTimeline own tween (C2-12), OnTap hand transition + delayed enter (WALL-35/36), Media `RevealAnimations` 300 ms (MEDIA-10), Azu carry/jump constants (GUIDE-20), 3 loader beat copies → `TsLoader` base (C2-7); 4 Reduce-Motion readers → `UiMotion.MotionNow()` inside the part (C2-13). |
| **Domain illustrations** (stay domain content, drawn with PaintKit + tokens) | — | MiniPlanView cone, MediaTileMotion arc (→ Effects preset), Azu drop-zone and jump marks (→ TsHalo + Effects preset `motion-marks`), OnTap string knot (→ FullBalloonView part, AT-23/33), WallLocator strip, card loupe, status scale, monogram, swatch, size-comparison stage. Recommendation D-12: keep these 7 as **domain parts built only from kit primitives** (not kit parts), because each has one client. |

### 1.10 Kit structure (non-visual, KIT-C2-23)
Move out of `Ui/` the 19 non-kit files (router/registries → `Services/Runtime/Navigation`, show targets → `Services/Runtime/Show`, gestures → `Services/Runtime/Gestures`, font/sprite libraries → `Services/Runtime/Libraries`) so the kit assembly names no domain. One `ThemeMode.IsDark` + one luminance (C2-5), one `ThemeController.StyleOf(element)` (C2-6, also G9 `IsPlayful`), one resolver per element (C2-14), static look options → theme options (KIT-32, C1-10).

---
## 2. Target page skeletons (built only from §1 parts)
Notation: `Part[form/option]`. Domain content (words, pictures, data) is not listed. Every tree sits in `TsScreen`.

### 2.1 AppShell
**Start** — `TsScreen[over-backdrop]` › `TsBackdrop[hills]` › Body: `TsText eyebrow` · `TsText display-xl` · `TsText body` › Foot: `TsTiles` (loader) + `TsText caption`.
**Hello / Consent / Privacy / Choose (first pages)** — `TsScreen[page]` › `TsBackdrop` (Hello, Choose) › `TsTopBar[page, lead = TsDots[pill], trail = TsSegmented(language)]` (APPSHELL-1; form recommendation D-13) › `TsScroll` › 
- Hello: Guide `MascotFigureView` · `TsText display` · `TsText body` › Foot: `TsText label` + `TsChoice[list]`.
- Consent: `TsText eyebrow/display/caption` · `TsList` of `TsListRow[line, lead=disc-icon]` ×n · two `TsText eyebrow` + `TsList[line, lead=check|cross]` · `TsText caption` ×2 › Foot: `TsButtonStack(TsButton outline-bold, TsButton positive)` + `TsButton text` ×2.
- Privacy: `TsText display` · groups: `TsText eyebrow` + `TsList[line, lead=dot]` › Foot: `TsListRow(trailing TsSwitch)` + `TsButton tonal`.
- Choose: `TsChipRow(TsChip suggestion)` · per question `TsText heading` + `TsChoice[grid|list, tilt]` or `TsSegmented` + `TsText caption` · preview: `TsPanel[card]` › `TsMediaFrame` + `TsPointMarker` + `TsText` › Foot: `TsButton main` + `TsButton text`.
**Camera page** — `TsScreen[over-camera]` › `TsSheet[fit]` › `TsMediaFrame` (viewfinder) + `TsPointMarker`×3 + `TsBadge[tag]` + `TsShowFrame[scan]` | refused: `TsEmptyState(illustration camera-off)` › `TsText display/body` › `TsButtonStack`. **Scan frame** — `TsVeil[scrim]` + `TsShowFrame[scan]`.
**Explore** — `TsScreen[page]` › `TsTopBar[large]` (title + caption line) › `TsScroll` › `TsListRow(lead disc-icon camera, words, line, trailing TsChevron)` › (list M2b6: `TsList` of `TsListRow`, `TsEmptyState`).
**You** (not built) — `TsScreen[page]` › `TsTopBar[large]` › `TsScroll` › `TsPanel[glass]` sections: `TsText eyebrow` + `TsList` of `TsListRow` (stamps `TsStamp`, collections `TsTile`) › `TsEmptyState`. Spec: `decisions/settings-explore-you.md`, prints `D/st1/`.
**Settings** (not built) — `TsScreen[sheet]` › `TsTopBar[in-panel, ✕]` › `TsScroll` › areas: `TsOpenRow[page]` → sub-page `TsTopBar[page, ‹]` › `TsPanel[glass]` › `TsText eyebrow` + `TsListRow(trailing TsSwitch | TsSegmented | TsChevron)` + `TsSlider` + Downloads (`DownloadsView` on `TsPanel[solid]`). Spec: `D/st1/`, `st1s/`, `st1_resumo_final.html`, AT-14 (Form page), AT-48.
**Main screen chrome** — `TsNavBar[floating|rail]` · top `TsIconButton[glass m]` · `GuidePanelView` · Mini (`TsMini` + `TsTransport`) · «Stop the visit?» `TsSheet[half]` + `TsButtonStack` · ask offer `TsBubble[offer]` + `TsChip suggestion` + `TsButton soft`.
**Notices / AR status** — `TsNotice` (system/toast; options close-corner, wrapped actions, WALL-23) · AR panel `TsPanel[glass]` › `TsTopBar[in-panel, lead = TsIconButton(ar, Status)]` + `TsText eyebrow/heading/caption` › `TsList` of `TsListRow[flush](trailing TsButton text s | TsChevron)`.

### 2.2 Card
**Card sheet (POI)** — `TsScreen[sheet]` › `TsSheet[dock stops; side form landscape]` › `TsTopBar[page | over-media (hero under it, AT-104) | in Half: path only (AT-73)]` (lead ✕, title + path, trail Where + menu `TsIconButton(lines)` + ⌄/‹ `TsChevron Primary`) › `TsNavBar` (top slot, group colours, UiIcons only) › `TsScroll` (`TsLight` one per root) › sections: `TsPanel[glass, tint=family]` › opener `TsBadge[soft] + TsText` · section title `TsText eyebrow` · blocks (§2.2b) inside `TsPanel[raised|solid]` · `TsOpenRow` › foot `TsPanelBar[bottom]` (sticky CTA `TsButton cta`) · page foot `TsOpenRow[page]` ×2 · floating: `TsChip` (placed model, with ✕) · `TsAvatarButton` (guide) · `TsMini` · menu: `TsVeil[scrim]` + `TsSheet` › `TsTopBar[in-panel ✕]` + `TsList` · pager peeks `TsPanel[card]` · takeover `TsScreen[page]` › `TsTopBar` + `TsChipRow(TsChip icon form)`.
**Card navigation slots** — tabs `TsNavBar[strip]` (or removed, D-11) · chips `TsChipRow(TsChip filter, dot)` · facets `TsChipRow` ×2 · progress map `TsProgress[segments with names]` · next up `TsPanelBar[bottom]` + `TsText caption` + `TsButton outline` · drawer `TsSheet` + `TsList` · contents `TsList` of `TsListRow(lead marker, trailing TsBadge)` · family pager `TsStepper`.
**2.2b Blocks (each a section body; one tree per family)**
- header: `TsTopBar` title (fade on scroll) · hero = `TsMediaFrame[full] + TsBackdrop veil + TsText display[on=picture] + TsText eyebrow + TsButtonStack`.
- about family (facts, fun fact, quick facts, process steps, swatches, status, actions): `TsList` of `TsListRow` · `TsPanel[solid]` + `TsText` · `TsChipRow` · `TsPointMarker` numbers · swatch/monogram (domain parts on kit primitives) · status scale = `TsProgress[segments]` + `TsStatusDot` (D-12) · actions `TsButton` / `TsIconButton[label]` / `TsPanelBar[bottom]`.
- media family (picture, gallery, hotspot, before/after, video, preview, best of): `TsMediaFrame` · `TsDots` · `TsPointMarker` · loupe (domain part) · `TsCompare` · `TsIconButton[play]` + `TsBadge[tag]` + `TsSegmentBar` + `TsChip` chapters · `TsMediaTile`.
- guides (audio guide): `TsTransport` + `TsSegmentBar` + `TsChip`.
- visit (practical info, wall locator, related, today map): `TsListRow` · locator strip (domain part on kit primitives + `TsStatusDot`) · `TsTile` · `TsButton cta`.
- stories (chapters, person, dialogue, compare points): `TsProgress[segments]` + `TsText` · `TsPanel[card]` · `TsBubble` + `TsChoice` · `TsButton tonal/main`.
- play (quiz, poll, collect): `TsPanel[stage]` + `TsChoice[answer]` + `TsBadge correct` · `TsListRow[chosen]` · `TsStamp` + `TsProgress` + `TsButton positive`.
- community (feedback): `TsButton tonal` thumbs (AT-85) · stars.
- meta (sources): `TsListRow` + `TsBadge`.
- ar (show on wall, place in AR): `TsButton cta` + `TsIcon onWall` + `TsChip suggestion`.
- elements (title, eyebrow, lede, paragraph, drop cap, callout, pull quote, list, divider, picture/pair/carousel/video teaser): `TsText` roles · `TsNotice`/`TsPanel[solid]` · `TsText[lede]` + `TsIcon quote` · `TsListRow[line]` · `TsDivider` · `TsMediaFrame` + `TsIconButton play` + `TsBadge`.
- Apps/LivingRoom size comparison: stage = domain part on `TsPanel[nested]` + `TsText caption`.

### 2.3 Media
**Item page** — `TsScreen[page]` › `TsTopBar[page]` (✕ · title + subtitle «Photo · 1662» or path · Where, MD-577 M 44) › column › plate `TsPanel[glass|stage]` › stage (piece) › commands `TsPanelBar[bottom]` (kind row `TsSegmented`/`TsIconButton`s · `TsDivider` · base `TsIconButton[label, cta]`, time `TsSegmentBar`, keys `TsTransport`) › panel `TsPanel[glass]` + `TsGrabber` + `TsChevron` › `TsText` roles · `TsList` of `TsListRow` (parts, animations, points `lead marker + picture`, raised `chosen`, invitations `picture + trailing`) · `TsListRow[info]` · `TsStepper` (tour) · `TsReadAlong` · `TsEmptyState(azulejo)` › `TsItemBar` › ⌃ `TsChevron Primary`.
Pieces: picture `TsMediaFrame[fill blurred]` + `TsPointMarker` + `TsShowFrame` · then-now `TsCompare` · video frame + `TsBadge[caption]` · audio: illustration `effect` + `TsVoiceWave` + `TsDots` · 3D `TsChip filter` + `TsPointMarker` + hint `TsBadge[tag]` · 360 `TsPanel[glass]` + MiniPlan (domain illustration) · animation overlay `TsIconButton`, `TsSlider`, `TsButton`, `TsText caption` time · floating video `TsPanel[glass]` + `TsIconButton` + `TsProgress[thin]` + `TsText caption`.
**Gallery** — in the card page slot or `TsSheet[dock]` › `TsTopBar[pinned]` (top line: `TsSegmented compact` + `TsField button`) replaces overline + pinned bar + `Seat()` re-parenting (MEDIA-41; the section heading = TsTopBar title or `TsText eyebrow` + `TsDivider` per D-14) › open filter `TsPanel[solid]` › `SubRowView` rows + foot (`TsButton outline s` · `TsText caption` · `TsChevron Up`) › `TsVeil` › grid of `TsMediaTile` | `TsTimeline` (same bar instance, M16 one home kept) › pinch `TsDots[pill]` › dock strip head `TsText label` ×2 + `TsStatusDot[wall]` + `TsIconButton sliders` › `TsEmptyState(azulejo)`.

### 2.4 Guide
**Guide panel** (card / floating / mini) — `TsPanel[solid, size l]` (lit/ink via kind) › `TsTopBar[in-panel, lead = TsAvatarButton, title = TsText label + caption, end = ⌄ TsIconButton; option low]` › context line `TsText eyebrow + label` (D-15: a TsListRow `line` form) › thread `TsBubble[flat]` › `TsText eyebrow` + `TsChipRow(TsChip suggestion, shrinkable)` › `TsList` of `TsListRow` › ask `TsField[ask]` (AddAskTools) + `TsVoiceRecorder`.
**Card strip** (→ face of the Mini, AT-47/DC-349) — `TsPanel[glass]` › `TsText caption` › `TsTransport` (back10 · capsule · wave · pause · stop · up).
**Options sheet** — `TsSheet[stacked, fit]` › `TsTopBar[in-panel, end ⌄]` › `TsText heading` › `TsSegmentBar` with clocks › `TsTransport` (+ speed `TsChip`) › `TsChipRow` questions › `TsField[ask]`.
**Mini face** — `TsMini` slots + `TsTransport`.
**Tour caption** — `TsBadge[caption]` placed by the host (no px).
**Mascot views** — figure (asset picture, layout) · Azu on card: `TsHalo[ring]` drop zone + Effects `motion-marks` · jump: Effects preset.

### 2.5 Wall / WallTime
**On tap Premium** — world `UiDocumentContent` › `TsPanel[card, picture face with ramp]` (D-16: a kit «picture card» kind, baked for World Space) + `TsVolume` › `TsIcon` (category) + `TsText eyebrow` · `TsMark display` · `TsText body` › `TsIconButton[glass m]` row › `SubRowView`.
**On tap Playful** — `FullBalloonView` (body, buttons, tapes, knot part) · `TsMaskedImage[disc]` portrait + ring token · `TsHalo`.
**Wall panel chrome** — `TsHalo` · `TsIconButton[glass s]` · line · page `TsPanel[glass]`.
**Zoom controls** — `TsIconButton[glass, over-media]` ×3 · `TsChip[suggestion, over-media]` (no opacity override).
**AR status** — §2.1.
**Time control** — `TsChip[suggestion, over-media]` entry › `TsPanel[glass]` › `TsText display` value › `TsSlider[stops]` › `TsButtonStack(TsChip|TsButton ×2)`; placed by `WorldLayer` rows (no px).

### 2.6 Find
**Search** — `TsScreen[over-camera]` › `TsTopBar[row]` holding `TsField[search, chrome glass]` (+ mic, sliders tools) and the host's trail buttons › `TsProgress[thin, listening]` › `TsPanel[glass]` suggestions `TsChipRow(TsChip suggestion)` › `TsSegmented` (List/Map/Highlight) › filter `TsPanel[glass]` › `TsText eyebrow` + `TsChipRow[wrap](TsChip filter)` per facet › `TsButton text s` (Clear) › results `TsPanel[glass]` › `ListView` of `TsListRow` | `TsEmptyState` + `TsButton` › minimap `TsPanel[glass]` + `TsPanel[nested]` map + data dots (POI colour stays data).

### 2.7 App-tab demo pages (`Services/Dev/ComponentGallery`)
DemoGallery, DemoItem, DemoGuide, DemoSettings become the real §2.3 / §2.4 / §2.1 Settings trees (U-PG «the 4 demo pages become these real pages»); the older Settings demo (KIT-33) is deleted; every `cg-*` surface becomes a kit part or a `TsScreen` demo stage (KIT-30). DevTools: §6 D-1.

---
## 3. Cross-area duplicate matrix
Columns: K kit · CS card shell · CB card blocks · M media · G guide · A appshell · W wall/walltime · F find (· D devtools). Cell = number of local versions found (0 = uses the kit part, – = not present). Source ids in the last column.

| concept | target | K | CS | CB | M | G | A | W | F | D | ids |
|---|---|---|---|---|---|---|---|---|---|---|---|
| top/page head | TsTopBar | 5 | 3 | 2 | 3 | 2 | 2 | 1 | 1 | 1 | KIT-1/2/5, CARDSHELL-1/2/5, CB-40, MEDIA-11/34/35, GUIDE-1/2, APPSHELL-1/17, WALL-25, FIND-11, FIND-23 |
| page frame / ground / safe area | TsScreen | 2 | – | – | – | – | 7 | – | 1 | – | KIT-40, APPSHELL-3/4/18, FIND-14 |
| foot / command bar | TsPanelBar bottom | 0 | 2 | 2 | 1 | – | – | – | – | – | CARDSHELL-41, CB-41, MEDIA-33 |
| nav / tab bar | TsNavBar | 0 | 3 | – | – | – | 1 (rail) | – | – | – | CARDSHELL-14/15/21, APPSHELL-24 |
| transport row | TsTransport | 0 | – | 1 | 1 | 3 | – | – | – | – | GUIDE-14, CB-22, AT-47 |
| button | TsButton | 0 | 3 | 6 | 1 | – | 1 | 1 | 1 | 3 | CARDSHELL-18/26/29, CB-17..21, MEDIA-25, APPSHELL-12, WALL-28, FIND-7, FIND-19 |
| icon button / round disc | TsIconButton | 3 | 3 | 6 | – | 1 | 2 | 1 | – | – | KIT-2/35, C1-3, CARDSHELL-3/19, CB-22/45, GUIDE-23, APPSHELL-14/23, WALL-25 |
| chevron | TsChevron | 8 | 0 | 0 | 0 | – | 1 | 1 | – | – | KIT-36, C1-8, APPSHELL-16, WALL-26 |
| list row | TsListRow | 3 | 5 | 6 | 3 | – | 3 | – | – | 1 | KIT-22, C1-13, C2-21, CARDSHELL-20/21/22/25, CB-30, MEDIA-17/18/27, APPSHELL-14/15/16 |
| chip / chip row | TsChip(Row) | 0 | 4 | 2 | – | 2 | 1 | 2 | 3 | – | CARDSHELL-16/27/28, CB-28, GUIDE-12, APPSHELL-22, WALL-27/28, FIND-4/5 |
| segmented / tabs | TsSegmented | 2 | 1 | – | – | – | – | – | – | 1 | KIT-33, C1-14, CARDSHELL-15, FIND-21 |
| progress / track | TsProgress | 6 | 1 | 4 | 1 | 1 | – | 1 | 1 | – | KIT-26, C2-10, CARDSHELL-17, CB-23/24/25, MEDIA-21, GUIDE-10, WALL-29, FIND-8 |
| dots | TsDots | 1 | – | 3 | 2 | – | 1 | 1 | – | – | C1-14, CB-26, MEDIA-22/23, APPSHELL-2, WALL-29 |
| status / wall dot | TsStatusDot | 8 | – | 1 | 2 | – | 1 | 1 | – | – | KIT-28, C2-10/21, CB-16, MEDIA-24, APPSHELL-21, WALL-25 |
| pill / tag / badge | TsBadge | 7 | 1 | 6 | 1 | – | 2 | – | – | – | KIT-27, C1-15, C2-8, CARDSHELL-8, CB-27/29, MEDIA-25, APPSHELL-2/22 |
| caption over media | TsBadge caption | – | – | 1 | 1 | 2 | – | – | – | – | MEDIA-14, GUIDE-9/15, U-CH M11 |
| point marker / numbered disc | TsPointMarker | 0 | – | 3 | 0 | – | 2 | – | 1 (data) | – | CB-35, APPSHELL-21, FIND-12 |
| panel / plate | TsPanel | 6 | 7 | 7 | 4 | 2 | 3 | 3 | 4 | 3 | KIT-21..25/30, C2-10, CARDSHELL-6/7/20/24/41, CB-43, MEDIA-36/37/39, GUIDE-4/15, APPSHELL-19/26, WALL-30/32/33, FIND-10, FIND-22 |
| sheet | TsSheet | 0 | 3 | – | – | 1 | 1 | – | – | 1 | CARDSHELL-4/20/50, GUIDE-3, APPSHELL-19 |
| grabber | TsGrabber | 1 | – | – | 1 | – | – | – | – | – | MEDIA-20 |
| veil / scrim | TsVeil | 4 | 1 | – | – | – | 1 | – | – | – | KIT-37, CARDSHELL-41, APPSHELL-25 |
| gradient / fade | one fade part | 4 | 2 | 1 | 1 | – | 1 (12 PNG) | – | – | – | KIT-38, C1-21, C2-17, CARDSHELL-2/44, CB-44, MEDIA-42, APPSHELL-6 |
| text roles | TsText | ~66 Labels | ~40 rules | 88 Labels | 6 | 3 | 29 rules | 4 | 4 | 3 | KIT-9, CARDSHELL-9/10/47, CB-10/52, MEDIA-11..15, GUIDE-9/10/17, APPSHELL-8, WALL-14/17, FIND-3, FIND-18 |
| icon system | TsIcon/UiIcons | 3 painters | 2 sets | 2 sets | – | – | – | 1 (sprite) | – | – | C1-8, C2-11, CARDSHELL-11/12/14, CB-14/15, WALL-13 |
| picture / thumb | TsMediaFrame/TsMaskedImage | 7 | 3 | 1 (15 sites) | 3 | – | 1 | 2 | – | – | KIT-29, CARDSHELL-31/49, CB-36, MEDIA-19/30, APPSHELL-26, WALL-30/31 |
| media tile | TsMediaTile | – | – | 1 | 1 | – | – | – | – | – | MEDIA-30 |
| compare handle | TsCompare | – | – | 1 | 1 | – | – | – | – | – | CB-47, MEDIA-31, AT-56 |
| empty / soon | TsEmptyState | 0 | – | – | 2 | – | 1 | – | 1 | – | MEDIA-26, APPSHELL-23, FIND-9 |
| divider | TsDivider | – | 2 | – | 1 | – | – | – | – | 1 | CARDSHELL-30, MEDIA-32, FIND-31 |
| show frame / corners | TsShowFrame | 0 | 1 (bar) | – | – | – | 1 | – | – | – | CARDSHELL-38, APPSHELL-20 |
| light / glow | TsLight/TsHalo | 3 owners | 1 | – | – | 1 | – | – | – | – | C2-11/20, CARDSHELL-51, GUIDE-18 |
| ask bar | TsField ask | 0 | – | – | – | 2 | – | – | – | – | GUIDE-13 |
| bubble | TsBubble | 2 tails | – | 1 | – | 1 | – | – | – | – | C2-21, CB-33, GUIDE-7/8 |
| choice | TsChoice | 1 (vs row) | – | 2 | – | – | 1 | – | – | – | C2-21, CB-32, APPSHELL-28 |
| Playful look rules in domain (`.ts-style-*`/`.ts-mode-*`) | kit kinds | – | 12 | 1 | – | 6 | 38 | 1 | – | – | CARDSHELL-35, CB-38, GUIDE-7, APPSHELL-30, WALL-25 |
| domain selector on a kit class | kit options | 20+ (KIT-12, C1-4) | 4 | 8 | 16 | 6 | ~15 | 9 | 2 | – | CARDSHELL-40, CB-37, MEDIA-28, GUIDE-3..8/11, APPSHELL-10/11/13/28/36, WALL-18..24, FIND-6 |
| press / tilt / role tables | tokens | 7 scales, 5 role tables | – | – | – | – | tilts | – | – | – | KIT-15/16, C1-1, APPSHELL-27 |
| luminance / style detection / reduce motion | one helper each | 6 / 3 / 4 | – | – | – | 1 (G9) | – | – | – | – | C2-5/6/13 |

---
## 4. Token clean-up (every private token set)
Rule: a value that is a **look** goes into the Theme asset (generated `Theme.default.uss`, «Unity-ahead» rows with the round's ID, values unchanged); a value that equals an existing token is **re-pointed**; a dead value is **deleted**. Layout numbers computed at runtime stay in C#.

| set | where | size | decision |
|---|---|---|---|
| Media `--md-*` | `Media/Runtime/Page/MediaPageTokens.uss` | 41 numeric (34 on `.ts-app`) | **re-point** side/row/thumb/grabber/handle/wall-dot to `--ts-space-*`, `--ts-touch-target`, `--ts-thumb-size`, the grabber and status-dot tokens; **delete** the position magic numbers (MEDIA-2: soon tile/grid/hole, Full commands at, bar lift, Full bar/caption at) once the item page sits in TsScreen/TsPanelBar (they follow the bar); **theme** the illustration sizes (disc, rings, wave) as `--ts-illus-*`, float panel as `--ts-float-*`, blur/translate/rotate as motion tokens; `--md-stage-tallest`, pano/model aspects → theme numbers read through one helper (MEDIA-4). |
| `--ts-entry-*` | generated into `Theme.default.uss` by `GeneratedSheetSpec.cs:162-170` (640 declarations, ~64 format blocks) | 10 names × formats | **delete** after TsText display roles carry the entry steps per format (D-5); the C# constants in GeneratedSheetSpec go with it (KIT-C2-24). |
| Card `CardTokens.uss` | `Card/Runtime/Sheet/Screen/` | 107 definitions | **theme** the shared ones (gutter, bleed, section gap, header ends, chrome disc radius) as `--ts-page-*`/`--ts-section-*`; **re-point** hotspot/loupe/spotlight/audio/video/locator/stamp/step/monogram/swatch sizes to the kit part that absorbs them (TsPointMarker, TsSegmentBar, TsIconButton, TsStamp, TsStatusDot); **delete** the head-band heights (`--ts-top-shade-height`, `--ts-chrome-band-height`, `--ts-top-fade-height`) with CARDSHELL-2. Note: they use the kit prefix `--ts-` but are card-private: after U-CL no `--ts-*` is defined outside the theme and the kit (guard G-T). |
| Card `ElementTokens.uss` (AT-49) | `Card/Runtime/Elements/` | 44 | **re-point** `--ts-el-title/body/space-*` to TsText roles and `--ts-space-*`; keep only element layout sizes the kit has no word for, moved to the theme as `--ts-el-*` (AT-49 kept the file for sizes: D-17 confirms). |
| Find aliases | `Find/Runtime/Screen/Search/SearchUI.uss:7-13` | 7 (+1 dead) | **delete**; read `--ts-glass-sheet`, `--ts-ink`, `--ts-ink-2`, `--ts-accent`, `--ts-line` directly; `--accent-soft` dead. |
| Kit token sheets | `Kit/Nav/NavTokens.uss`, `Kit/Page/PageTokens.uss`, `Kit/Surfaces/SheetTokens.uss`, `Kit/Timeline/TimelineTokens.uss`, `Kit/Media/MediaTokens.uss` | 69 (65 raw) | **theme** all 65 (they follow density, roundness and text step only from the asset); the 4 off-scale text sizes (itembar mark 11, path 13 AT-81, nav label 14, timeline tag 11; KIT-11) → a type-scale step or a role (D-18). |
| Kit literals in sheets | press scales ×7, tilts, tape geometry (KIT-15/16, C2-9), `Nav.uss:56` 1px | ~40 | **theme**: `--ts-press-scale` (one per gesture, AT-09/C1), `--ts-cta-scale`, `--ts-tilt-*` (exists), `--ts-hairline`. |
| Component-private properties | `--hand-*`, `--vol`, `--wave-rest`, `--ts-loader-beat` (dead), `--icon-stroke` (AT-98, keep) | ~15 | **declare** in the theme as part-contract tokens (KIT-C2-22) so the App tab lists them; **delete** `--ts-loader-beat`. |
| String tokens | `--hand-lip: "--ts-outline-width"`, `--ts-chosen-blur` «0.55 6px 2px», volume recipes as text (C1-12, C2-27) | ~10 | **split** into typed tokens (alpha, blur, offset) — values unchanged. |
| Kit C# look constants | KIT-17 (~70 of 163), KIT-18 durations, KIT-C2-1 glow table (4×14), C2-2 (~60: hand, read-along, top-bar ramp, comet, ring, rough frame, wave, recorder), C2-3 fallbacks | ~200 | **theme** via ThemeResolver (as TsChevron.cs:26-28 does); durations/eases → `--ts-duration-*`/`--ts-ease-*` and effect roles (AT-15); **one fallback** per token (C2-3); touch floor 44/48/22 → `--ts-touch-target` (C1-5, C2-16, WALL-7). |
| Domain C# look constants | OnTapView consts vs `--ts-ontap-*` (WALL-6), WallPanelView (WALL-7), TimeControl slop (WALL-11), Azu/Jump/Presence (GUIDE-20), Media painters (MEDIA-9/10), card OpenSection/HeroWords/PieceBarGap (CARDSHELL-36/43, CB-9), CardAskOffer/ArPop 8f (APPSHELL-33), minimap 1.5/0.35 (FIND-12) | ~60 | **re-point** to the existing token where one exists (the OnTap set already exists with other values: D-19, recommendation: the theme value wins, prints show the diff); else **theme**. |
| Marker colours in C# | WALL-12 (`#F2CA71` ×6, cluster disc, status ramp) | ~12 | **theme** as `--ts-marker-gold` (its own token, value `#F2CA71` unchanged) — not `--ts-wall-mark` (different colour, D-9). |
| Dev colours | DevPanelParts `Dim`/`Good`, panel colours (FIND-18/22) | ~10 | per D-1: exempt (stay literal, header says why) — recommended. |
| Demo/Study literals | `ComponentGalleryStudy.cs` hex option sets | ~120 | **keep** (the option sheet is where look values are picked; KIT-31). Layout tokens misused as stage heights → `--ts-demo-stage-*`. |
| Card hard asset paths | `card_block_shadow.png`, `hero_scrim.png`, `panel-up.png` (CARDSHELL-34) | 3 | **delete** with the TsPanel/TsBackdrop moves (volume = TsVolume). |

---
## 5. Clean-up rounds, in order
Every round: one Unity job (Opus worker, ~3-5 h), alone in Unity; reads this file's rows + the cited prints; **look values out** (today's token values; U-AT5 p1c picks later); prints ×4 looks (Premium/Playful × light/dark) **before and after**, on the touched pages and the App-tab demo page of each touched part, with a diff list where the only expected diffs are those named; guards in **ratchet** mode (an exception list that only shrinks; each line names the round that closes it). Tests = the named fixtures + the guards; no CORE/FULL (the Architect orders those at the K-end and the final).

Guard ids used below (all new checks live in `TestKit/EditMode/Guards`, extending `GlobalSkinGuardTests` / `UiKitGuardTests` / `LiteralGuardSpec` / `ThemeTokenGuardTests` where they fit):
- **G-H** every head is TsTopBar: no domain type builds a row with a title + lead button outside `Kit/` (search: `new Label` / `TsText` with heading/title role + TsIconButton in one parent); `PageTopBar`/`TsPanelBar` Top form unused.
- **G-L** no `new Label` / `new Button` / `new Toggle` / `new TextField` for visible UI in runtime domain code (kit internals allowed only inside the part's own class).
- **G-S** no `.ts-*` kit-class selector in a domain sheet beyond place properties (AT-71), modifiers included (GG2), `.ts-icon` included (GG3); no `.ts-style-*`/`.ts-mode-*`/`.ts-voice-*` in domain sheets (GG1).
- **G-C** no `style.<look> =` in runtime C# outside `Kit/` (look = colour, background, border, radius, font, opacity-as-look, scale-as-look; layout/display/position/size-from-layout allowed); no `<color=`/`<alpha=`/`<b>` rich text built in C#.
- **G-P** no `Painter2D` / `generateVisualContent` outside `Kit/` and the named domain illustrations (allow-list with owner).
- **G-T** no private token set: no `--ts-*` defined outside the Theme asset and `Kit/`; no non-`--ts` custom property in domain sheets except named part-contract tokens; no px/`#hex`/`rgba` literal in any runtime sheet (LiteralGuardSpec roots = all of `Framework/`, GG5); no numeric look constant in kit C# (allow-list shrinking).
- **G-I** no icon outside TsIcon: no `CardIcons`, `VectorGlyph`, sprite-as-icon, `TsIcon("chev"|"up"|"next"|"back")` as a control.
- **G-K** every App-tab part has a demo specimen on the App tab (ComponentKitViewTests lists them).

### Kit rounds (first; each shows its parts on the App-tab demo pages)
| # | round | scope (finding ids) | guard added / tightened | test plan | prints ×4, expected diffs | developer decides (recommendation) |
|---|---|---|---|---|---|---|
| **K1** | Guards in ratchet mode | GG1-GG7 (U-CH), AT-71 gaps; build G-H, G-L, G-S, G-C, G-P, G-T, G-I as ratchets with today's exception lists, each line owned by a round below | all of the above, red on a planted break, green with the list | GlobalSkinGuardTests, UiKitGuardTests, LiteralGuardSpecTests, ThemeTokenGuardTests, StaticStateGuardTests; one planted break per guard red once | none (no look change) | D-1 DevTools exempt (yes); D-2 ratchet vs big-bang (ratchet) |
| **K2a** | TsTopBar: one head (merge) | KIT-1/2/8, upg 1, KIT-40 head half (one Bar build path; the shell forms are K4), MEDIA-11 (kit side: `Subtitle`), APPSHELL-1 (kit side: `Lead` takes any part), FIND-11 (row form = TsPanelBar holding any row, exists), AT-52/65/68/70/73/74/104/111/129/140 form; PageTopBar renamed TsTopBar (`ts-topbar`), forms Row/Compact/Large absorb the TsPanelBar Top form, TsPanelBar = surface + bottom bar | G-H kit side: a kit part with a head/top-row class making its own close/back/down control (TsTopBar owns them; TsSheet allowance → K2b); no PageTopBar type, no TsPanelBar title ctor | TsTopBarTests (new), KitUseGuardTests, TopBarRuleTests, TsSheetDockTests, ComponentKitViewTests, DockSheetSceneTests, MediaItemPageSceneTests, CardFlowSceneTests, CardTopFormatsSceneTests, AppPathSceneTests, DemoPagesGalleryTests | PageBars, Globals, Sheet, Overlays, the 4 demo pages + card/Media heads ×4: none expected (parts merged; named: the Playful capsule's hand-line wobble seed follows the block name) | D-3 (AT-144); D-13 (AT-145) |
| **K2b** | TsTopBar: in-panel and pinned forms | KIT-5/6 (TsSheet classic head, TsPanel.TopRow → `TsPanel.Head`), GUIDE-1/2 kit side (in-panel: lead avatar/icon disc, title + line, end ✕ or ⌄ minimise, option `low`), MEDIA-34/41 kit side (pinned over a TsScroll); KIT-32 stays for K10 (one theme-option mechanism) | G-H TsSheet allowance → 0 | TsSheetDockTests, DockSheetSceneTests, ComponentKitViewTests, TsAvatarButtonViewTests | Sheet, Overlays, DemoGuide ×4: sheet head now TsTopBar in-panel (slight, named) | none |
| **K3a** | TsText options + caption + text-in-kit | KIT-3/4/6/7/8/9 (66 Labels), C1-11/20, C2-8, KIT-11, D-4 caption | G-L for `Kit/` itself (zero) | ThemeTypeTests, ComponentKitViewTests, ThemeContrastTests | every kit demo page: diff expected only where a kit part's local size differed from its role (list them; values unchanged otherwise) | D-4 caption look; D-18 off-scale sizes (13 pt path keeps AT-81 as a role step) |
| **K3b** | Surfaces one kind set | KIT-21..25/37, C2-10/20/25, GUIDE-3/4 kit side, MEDIA-20 grabber, CARDSHELL-4 side form, AT-77/103/108/123 | G-S tightened for `.ts-panel*` | ComponentKitViewTests, DockSheetSceneTests, GlassRoleGuardTests, CardLightSceneTests | Overlays/Sheet/Globals pages: no diff for existing kinds; `card` kind = today's tile/choice look | D-8 grabber colour; D-20 TsMaterial stays as «wear» only |
| **K4** | Page frame | TsScreen, TsScroll, TsBackdrop, TsButtonStack; KIT-40, C2-26, APPSHELL-3/4/5/6/7/12/18/35 kit side; AT-13/14 | G-T for ground tokens | AppScreensSceneTests, FormatsSceneTests, ThemeFrameSceneTests, ComponentKitViewTests | App tab «Pages» templates (Sheet, Full, List, Form, AR) ×4; Start/Hello demo: veil from the fade part vs PNG (diff named: banding only) | D-6 one ground token; D-21 backdrop veil drawn vs PNG (drawn) |
| **K5** | Progress, dots, pills, status | KIT-26/27/28, C1-7/15, C2-8, GUIDE-10 (clocks), FIND-8 (listening), MEDIA-24 kind wall, U-CH M2/M3/M4/M5/K2 | G-S + G-T for dot/pill sizes | ComponentKitViewTests, SubRowLooksTests, MediaControlsGalleryTests | Messages/States/Media controls pages: one pill geometry (diff on recon/countdown/celebrate chip: named), one progress height per shape | D-22 one track height per shape (`--ts-progress-height` for bar, `--ts-segment-height` for thin) |
| **K6** | Rows, chips, choice, segmented, buttons | TsListRow options (flush, lead kinds, info), TsOpenRow (AT-48), TsChoice answer + SetWords + tilt, TsSegmented SetWords + surface, TsChip shrinkable + icon form, TsIconButton forms (KIT-12, C1-4), state base (C1-19), role table (C1-1), TsChevron everywhere (KIT-36, C1-8), TsDivider, TsStepper, KIT-33 | G-S on `.ts-ibtn*`, `.ts-row*`, `.ts-chip*` inside `Kit/` too (no kit sheet re-skins another part) | ButtonStatesSceneTests, ComponentKitViewTests, SubRowFitRuleTests, SubRowLooksTests, TsFieldNavBarTests | Lists/Controls/Nav pages: Sub-row buttons unchanged (rules moved into forms); old Settings demo removed | D-23 TsOpenRow owner = kit (AT-48 already says so) |
| **K7** | Media parts in the kit | TsMediaTile (MEDIA-30), TsCompare (AT-56, CB-47, MEDIA-31), TsMediaFrame `fill` + `disc` motif + one thumb (KIT-29, WALL-31), TsTransport (AT-47, GUIDE-14), TsSlider `stops` (WALL-29), TsProgress `time` = TsSegmentBar, TsEmptyState illustrations (azulejo, effect, camera-off) | G-P allow-list shrinks (ComingSoonPiece, MediaTileMotion arc move) | MediaControlsGalleryTests, ComponentKitViewTests, GuideMiniRuleTests, MediaGallerySceneTests (tile only) | Media/MediaControls/Timeline pages: new specimens = today's domain looks moved, no diff | D-24 TsMediaTile in kit (yes: 2 clients) |
| **K8** | Icons: TsIcon only | CARDSHELL-11/12/13/14, CB-14/15, AT-97/98, C1-8 (hand glyph), C2-11 (one ✦), WALL-13 (sprite option) | G-I on | CardGlyphAndReadingRulesTests, ComponentKitViewTests, MarkerIconLibraryRuntimeTests | Icons page ×4 + card bar/blocks pages: diff = every card glyph now the line icon (expected, AT-97) | D-10 sprite icons for wall categories; D-25 missing keys drawn from which mockup (el-icons print) |
| **K9a** | Kit tokens into the theme | KIT-10/11/13/14/15/16, C1-5/6/12/16/17, C2-9/22, AT-125, `--ts-loader-beat` dead | G-T zero for `Kit/` sheets | ThemeTokenGuardTests, ThemeTableImportTests, ThemeParityTests, ThemePipelineTests, UiKitGuardTests | token boards ×4: byte-equal values; no visual diff | none |
| **K9b** | Kit C# look constants into the theme | KIT-17/18/19/20, C2-1/2/3/4/27, AT-43 | G-T numeric-constant ratchet for `Kit/` C# | ThemeContrastTests, EffectRoleThemeTests, MotionRoleGuardTests, LookKitRulesTests | glow/hand/light demo pages: pixel-equal (values unchanged) | D-26 typed shadow tokens (yes) |
| **K10** | Kit internals and structure | C1-2/10/19/22/23/24, C2-5/6/7/12/13/14/18/19/21/23/26, KIT-30/31, G9 (IsPlayful) | CompositionRootGuardTests (kit names no domain) | StaticStateGuardTests, CompositionRootGuardTests, ComponentKitViewTests, the moved files' own tests | the 4 demo pages = real page trees (§2.7) ×4, camera + plain | D-27 the 4 demo pages become the real pages (yes, AT-131/136) |

### Area rounds (after K10; each closes its guard exceptions)
| # | round | scope | guard closed | test plan | prints ×4, expected diffs | developer decides |
|---|---|---|---|---|---|---|
| **A1** | AppShell first pages | APPSHELL-1..23, 25..33, 35, U-CH O1-O6 | G-H/G-S/G-L/G-T for `AppShell/Runtime/Onboarding` | CameraFlowSceneTests, AppScreensSceneTests, FormatsSceneTests, OnboardingEditorTests, AppPathSceneTests | Start, Hello, Consent, Privacy, Choose, Camera, Scan ×4 × phone/tablet: diffs = head now TsTopBar, entry sizes now role steps (same px if D-5 keeps values), PNG veil → drawn | D-5 entry sizes; D-13 head form |
| **A2** | AppShell Explore, main chrome, notices, AR status | APPSHELL-16/17/24/36/37, WALL-23/24/25/26, H1, CardAskOffer 8f | same for `AppShell/Runtime/{Explore,Main,Notices}` + `Wall/Runtime/Session/Screen` | MainScreenSceneTests, ArScreenSceneTests, CardAskOfferSceneTests, ArStatusRuleTests | Explore, main (floating + rail), notices, AR pop ×4 | none |
| **A3** | Guide | GUIDE-1..23, U-CH G1/G2/G3/G4/G6/G7/G8/G9 | Guide/Runtime zero | GuidePanelPlacesTests, GuidePanelOwnerTests, GuideTourSceneTests, GuideMiniRuleTests, AzuOnCardSceneTests | panel (card/floating/mini), strip→Mini face (DC-349), options sheet, tour caption ×4 | D-4 caption; DC-349 strip as a Mini face (needs his OK per AT-47) |
| **A4** | Media item page | MEDIA-1..16 item parts, 17-29, 31-33, 36-38, 40, 42; U-CH M5..M9, M11..M15 | Media/Runtime/Page item files zero | MediaItemPageSceneTests, MediaItemPanelTests, MediaItemTimeSceneTests, MediaItemPreviewSceneTests | md-12/md-16/md-17 item pages per kind ×4: head subtitle in TsTopBar, commands bar, info rows (slight) | none |
| **A5** | Media gallery | MEDIA-24, 26, 30, 34, 35, 39, 41, U-CH M1 (count rule, new MD ID), M2, M3, M4, M10 | Media/Runtime/Page gallery files zero; `--md-*` deleted | MediaGallerySceneTests (+ strip count), DockSheetSceneTests, MediaBestOfPrintsTests | md-02 / md-22 / md-28 ×4 (`D/md2_media/ly_gal_open_s_*`): pinned bar = TsTopBar, tile = TsMediaTile (no diff), dots pill | D-14 gallery heading (eyebrow + divider vs TsTopBar title) |
| **A6** | Card sheet head, band, sheet | CARDSHELL-1..5, 40, 41, 46; CB-40 head part | G-H for Card | CardFlowSceneTests, CardTopFormatsSceneTests, PoiCardNavBarSceneTests, PoiCardThemeSceneTests, CardLightSceneTests | card Peek/Half/Full × hero/no hero ×4 (`D/at1/u_atf/p-card.jpg`, md-01, md-22): one head, band = TsPanelBar Page surface (AT-73) | none (AT-73/104 decided) |
| **A7** | Card surfaces and navigation | CARDSHELL-6, 7, 14-24, 35, 37, 38, 48, 50, 51; AT-58 | Card/Runtime/{Sheet,Navigation} zero for G-S/G-L | PoiCardNavBarSceneTests, CardNavModelTests, CardBodyPrintsSceneTests, CardShowActionsTests | sections, block frame, drawer, menu, tabs/chips/progress map ×4 | D-11 card tab strip; D-28 metal rim on block frame (drop for TsPanel raised) |
| **A8** | Card text, elements, pictures | CARDSHELL-9, 10, 25, 29, 30, 31, 33, 34, 36, 43-45, 47, 49; CB-11; AT-48/49/53/56 | Card/Runtime/{Elements,Sheet} G-L, G-T (`ElementTokens`, `CardTokens` shared part) | CardGalleryTests (Expandable), CardWordCellsTests, CardBodyPrintsSceneTests, HeroMeasureSceneTests | element gallery + text blocks ×4 | D-17 ElementTokens scope |
| **A9** | Card blocks: About + Visit + Meta + Community | CB-1/3/4/9/16/17/26/27/30/31/43/46/49/50/54/55 (their blocks), CB-10/52 for these files | Blocks/{About,Visit,Meta,Community} zero | CardGalleryTests.About/.Visit/.Meta/.Community, CardStatusRuleTests | those block galleries ×4 (`D/blocks_*`) | D-12 domain illustrations (locator, status scale, monogram, swatch) |
| **A10** | Card blocks: Media + Guides + Ar | CB-1/2/5/6/7/12/13/22/23/28/29/35/36/37/38/39/42/44/45/47/48/53 | Blocks/{Media,Guides,Ar} zero | CardGalleryTests.Media/.Ar, CardVideoGalleryTests, CardAudioGalleryTests, CardTrackGalleryTests | media blocks ×4 | none |
| **A11** | Card blocks: Play + Stories + Apps | CB-20/21/24/25/32/33/34/51/59 | Blocks/{Play,Stories} + `Apps/LivingRoom` zero | CardGalleryTests.Play/.Stories, CardStoryGalleryTests, CardStoryMediaGalleryTests | play/story blocks ×4 | none |
| **A12** | Wall On tap, panel, zoom | WALL-1..9, 12-22, 30-32, 35, 36 | Wall/Runtime/{OnTap,Panel,Zoom} zero | OnTapSceneTests, WallOnTap*Tests, FullBalloonSceneTests, ZoomControlViewEditModeTests, WallEffectGuardTests | On tap Premium/Playful, wall panel, zoom ×4 (`D/ot7/`) | D-9 marker gold; D-16 picture card kind; D-19 OnTap consts vs theme |
| **A13** | WallTime time control | WALL-10/11/17/27/28/29/33/34 | WallTime/Runtime zero | TimeControlSceneTests, TimeControlRuleTests, WallTimeZoomTests | time control closed/open ×4: ruler = TsSlider stops (diff: knob 24→28 pt token, named) | none |
| **A14** | Find | FIND-1..17 | Find/Runtime zero | SearchSceneTests, SearchUiRulesTests, SearchDemoTests | search: head, suggestions, filters, results, empty, minimap ×4 | none |
| **A15** | (only if D-1 = no exemption) DevTools | FIND-18..31 | DevTools zero | DevPanelSectionsSceneTests, DevFeatureBuildGuardTests | dev panel ×1 look | D-1 |
| **Z** | Close-out | guards flip from ratchet to zero lists; U-AT5 p1c can start | all guards zero | the Architect orders CORE (+ FULL if due) | every page in §2 ×4 (the AT1 «Domains on the kit» table refilled) | — |

**Count: 14 kit rounds (K1, K2a, K2b, K3a, K3b, K4-K8, K9a, K9b, K10) + 13 area rounds (A1-A14 without A15) + close-out Z = 28; +1 (A15) if DevTools are not exempt.**

Ordering notes:
- K1 first so every later round lands against a guard; K2 next because the developer's proof case is the head (AT-136).
- A4/A5 depend on K2a/b, K5, K7; A6-A11 on K2a/b, K3a, K3b, K6, K8. A1 on K4.
- **Overlaps with queued rounds** (Architect to re-sequence §9): U-AT4 fix (4) top bar and (2) field rest are kit-look work on the parts K2/K6 restructure → run after K2 or fold in; U-AT2 «ALSO (a)/(b)» = K1 (roots) and K8 (CardIcons); U-CH phase B rows are absorbed (M1 → A5, G1 → A3, O2 → A1, G9 → K10, K1 → K9a, GG7 → K1; G5 obsolete); U-MD4c look parts wait for A5; U-DC23 card diffs sit on A6-A11; U-ST1 (Settings) and «You» build on K2/K4/K6 (D-29).

---
**Carried from K6 (a759dff, Arq 16 dez):** kit options with no client or mockup yet are built with their first domain client in the area round, never as a local copy: TsListRow flush / lead kinds / line / info (A-rounds using them), TsChoice answer + SetWords + tilt (A11 games), TsSegmented SetWords + glass surface (A14 Find), TsChip shrinkable + icon-only (A3 Guide, A7 Card), TsStepper (study first, then A4/A7), nav progress bar family tint (A7). EditorIndex lines for TsPressable / TsDivider / TsOpenRow / control forms / TsParts.Pill: Architect places them at Z.

## A-round method (developer, 16 Dec)
After every K round is done, each A-round runs in 3 parts. Its pages are only shown to the developer once they are good.
- **(a) Hierarchy:** each page's tree is written out and checked against one of the K10 templates. Example: TsScreen > top bar > filter sub-row > content panels > nav bar.
- **(b) Global only:** every element comes from the App tab kit. There is no local look (zero guard exceptions for the area).
- **(c) Design pass:** look at the 4-look prints against the principles:
  - text over a picture always has a contrast layer;
  - hierarchy and grouping;
  - one spacing and radius scale;
  - depth used consistently;
  - touch targets of at least 44 pt.
  Fix each defect in the global token or component, never on the page. A where-used sheet shows every other place that changes.
- **Architect design gate:** the Architect rejects weak options before the developer sees them. A "today" option is never shown as a choice.
- **Shown to the developer:**
  - the finished pages;
  - option mock-ups (at most 3, rendered in Unity on the real page, with a recommendation) only where a real choice exists: depth, glass, shadow, borders vs none, minimal vs immersive.
- **Locking:** once the developer confirms a round, its components are locked. A golden print per component is guarded by a pixel test, so later rounds only validate what is new.
- **Order:** the first A-round is the area that uses the most shared components (top bar, sub-row, panels, nav bar), so the later rounds have the least left to decide.
- **Developer decision, 16 Dec: Media goes first.** A5 (gallery) and A4 (item page) run as the first A-rounds, before A1. The rest of the order is unchanged.

## 6. Developer decisions needed (each with a recommendation)
**Status (Arq 15 dez 23:30, provisional):** D-1..D-29 run on the recommendation until the developer says otherwise. Every look-moving one (D-4, D-8, D-18, D-19, D-21, D-25, D-28) is shown on its round's ×4 sheet for his OK before that round's commit is final.
| id | decision | recommendation |
|---|---|---|
| D-1 | DevTools are exempt from the kit rule (dev-build only, asmdef `UNITY_EDITOR \|\| DEVELOPMENT_BUILD`; measuring overlays need known colours) | **Exempt**, in writing in `30` §3 + guard allow-list by folder; keep only FIND-20 (one helper instead of 3 copies) as a cheap tidy. Saves A15. (Architect's provisional call.) |
| D-2 | Guards as ratchets (exception lists that shrink per round) vs one big switch at the end | Ratchet: each round proves its area is clean and nothing regrows. |
| D-3 | Name of the one head | `TsTopBar` (new name, AT-136/M9); `PageTopBar` is renamed into it; `TsPanelBar` stays the surface (gradient/glass/page/over-media) and the bottom bar. |
| D-4 | Caption over media: two looks today (Media scrim pill `--ts-scrim-hero` vs Guide ink plate `--ts-chrome-glass-hero`) | The ink plate (= `TsPanel ink` grammar, on-scrim ink), as a `TsBadge caption` form; the Media video caption changes. |
| D-5 | The entry's big titles: keep a separate type scale (`--ts-entry-*`, 640 lines) or make them steps of the display roles | Steps of `display-xl`/`display` per format, values unchanged; `--ts-entry-*` deleted. |
| D-6 | One page ground: `--ts-bg` (Start, Explore) vs `--ts-sheet-open` (entry pages) | One token `--ts-page-ground` per page form; first pages keep today's value through the form, no visual change. |
| D-7 | One over-media button fill (`--ts-chrome-glass-hero` vs `--ts-topbar-over-media`) | `--ts-topbar-over-media` for head buttons (AT-74 measured it), the other for loose over-media buttons, both under TsIconButton `over-media` with a `context` option — or one token if U-AT5 p1c says so. |
| D-8 | Grabber colour: kit `--ts-line` vs Media `--ts-ink-3` | Kit `--ts-line` (the kit wins); Media changes. |
| D-9 | World marker gold `#F2CA71` vs `--ts-wall-mark` (rgb 242,181,68): not the same colour | Its own theme token `--ts-marker-gold` = `#F2CA71`, so nothing changes now; whether the two golds should be one is a look question for U-AT5 p1c. |
| D-10 | Wall category icons are sprites (author content) | TsIcon gets a `sprite` source for author-supplied category art only; UI icons stay UiIcons. |
| D-11 | Card text/icon tab strip: keep it (as a TsNavBar `strip` form) or drop it for the nav bar + chips | Keep as the TsNavBar strip form; it is a decided card navigation look (AT-58). |
| D-12 | One-client drawings (locator strip, loupe, status scale, monogram, swatch, size stage, string knot, drop zone, motion marks): kit parts or domain parts | Domain parts built only from kit primitives (PaintKit, TsHalo, TsStatusDot, tokens), listed in G-P's allow-list; promote to the kit when a second client appears. |
| D-13 | First pages' head: TsTopBar with the dots pill as lead + language segmented as trail, or keep the entry strip as a TsTopBar form «steps» | TsTopBar `page` form with those slots (no extra form). |
| D-14 | Gallery heading (today a local overline: rule + accent eyebrow, reused by Best of) | `TsText eyebrow` + `TsDivider[hair]`; the gallery's own head stays the host's TsTopBar (card head or dock). |
| D-15 | Guide «You're reading» context line | A `TsListRow` `line` form (eyebrow + words), no new part. |
| D-16 | On tap Premium face (picture with baked contrast ramp; World Space cannot clip) | A TsPanel kind `picture-card` with a baked variant in the kit. |
| D-17 | `ElementTokens.uss` (AT-49 kept it for element sizes) | Keep only element layout sizes, renamed into the theme as `--ts-el-*`; text sizes go to TsText roles. |
| D-18 | Off-scale text sizes (11, 13, 14 px: item-bar mark, path, nav label, timeline tag) | Path 13 bold stays (AT-81) as a role step `path`; the others map to `chip`/`caption` (prints show the 1 px diffs). |
| D-19 | OnTap C# sizes (PanelW 280…) differ from theme tokens (`--ts-ontap-panel` 290…) | The theme value wins (the theme is the App tab's); the A12 sheet shows the diff for his OK. |
| D-20 | TsMaterial | Stays only as «wear» for non-panel elements (balloon, paper); panels use TsPanel kinds. |
| D-21 | Entry veils: drawn gradient vs 12 PNGs | Drawn (one fade part), sampled to the PNG stops. |
| D-22 | Progress line heights | One height per shape: bar = `--ts-progress-height`, thin/segments = `--ts-segment-height`; TsSegmentBar stops mixing both. |
| D-23 | TsOpenRow (AT-48 ticked but not built) | Build it in K6 from `OpenRowView` (AT-48 as written). |
| D-24 | Media tile in the kit | Yes (two clients: gallery and card Best of). |
| D-25 | Missing icons (video, panorama, timeline, chart, sources, die, azulejo, quote, hand) | Drawn to the AT2 bar print / `D/at1/u_atf/el-icons.jpg` line weight, like AT-97; the developer sees the Icons page once. |
| D-26 | Volume/shadow recipes as text tokens | Typed tokens (offset, blur, spread, colour role), values unchanged. |
| D-27 | The 4 App-tab demo pages | Become the real page trees of §2 (AT-131/136); the older Settings demo is deleted. |
| D-28 | Card block frame «metal rim + groove + 9-slice shadow» | Drop for `TsPanel raised` + TsVolume unless a card decision keeps the rim (the Architect checks `decisions/detail-card.md`). |
| D-29 | You and Settings have no view at all | Not a clean-up: build them in U-ST1 on the §2.1 trees after K2/K4/K6; U-CL only plans their skeleton. |

---
## 7. Coverage statement
What the audits did **not** read in full, and the risk:
| area | not read line by line | risk |
|---|---|---|
| kit | audit_kit read 33 files in full; cov1 + cov2 read the other 146 in full (73 each). `Theme/Generated/Theme.default.uss` (3,235 lines, generated) only mapped. Dev gallery files read in parts (`ComponentGalleryPages.cs`, `Harness`, `Effects`, `MediaControls`). | Low: the kit is now covered file by file. Gallery page builders other than the 4 demo pages + Settings were not tree-mapped; K10 re-derives them. |
| card shell | `PoiCardSheetView.cs` read only 1-520 and 1020-1046; NextUp/ProgressMap/NavChipRow/OpenSection/CompactRow/PageFoot/Video/BlockFrame/CardShowMark in parts; other shell `.cs` by pattern only. | **Medium**: PoiCardSheetView 520-1020 (layer/page room, back logic, foot piece) may hold more head/band code; A6 must read it whole. |
| card blocks | every `.uss` in full; every `.cs` through a line filter (declarations, `new`, `style`, classes); `BuiltInBlocks*` by grep. | Low-medium: filtered reading can miss look done through helpers; A9-A11 read their blocks whole. |
| media | 23 UI files in full; 85 non-UI by grep. Several C# line cites are wrong. | Low for scope, medium for precision: A4/A5 re-find by symbol. |
| guide | 15 UI files in full; 38 non-UI by grep; `GuideTourHost.cs` only 340-406. | Low. |
| appshell | 27 UI files + 2 extras in full; GuidePanelHost, AppLaunchHost, AppMediaHost, AppNoticesHost in part; 50 non-UI by grep. | Low; AppMediaHost places the Media gallery dock (A5 reads it). |
| wall / walltime | 12 UI files in full; OnTapHost, WallPanelView, ChosenPlaceGuide, WorldLayer, MarkerClusterView in parts; ~280 world/data files by grep. | Low for UI Toolkit; world-space marker looks (TMP/SpriteRenderer) are out of the kit by nature (only WALL-12 defaults). |
| find / devtools | Find UI in full; DevSettingsPanel, ContrastCapture, FrameRun, MediaSpike, TrackingSpike, LiveCostSpike in parts. | Low (dev-only; D-1). |
| **not audited at all** | `Framework/{Album, Games, Routes, SharedPlay, Stories, PoiEditor, Geo-UI, TestKit}` runtime folders; `Services/Runtime` outside `Ui/` (said to hold no UI by grep); `LookKit` (FadePainter, TonePainter, TileRowPainter — used by the kit and the card). | **Low (checked 15 Dec):** a grep for `UnityEngine.UIElements|VisualElement|new Label` and `*.uss` over `Album, Games, Routes, SharedPlay, Stories, PoiEditor` (runtime, no Tests/Editor) found **0** files: no runtime UI there today. Remaining gap: `LookKit` (FadePainter, TonePainter, TileRowPainter) is a kit dependency nobody audited; K9b/K10 include it. |
| spot-check limits | S findings not checked; counts in KIT-17 («163 constants»), KIT-18 («78 + 20»), C2-2 («~60») not recounted. | Low: each round re-derives at step 1. |

---
## Appendix · verdict per checked finding (short)
- **Confirmed** (L/M): KIT-2/5/9*/10*/12/17/18/20/24-30/38/40; C1-1/2/3/4/8/13/14/19*; C2-1*/2/8/10/11/12/15*/17/18/20/21/23*/24/27; CARDSHELL-1/2/4-10/11*/12/14/16-18/20-22/25/26*/28-31/33/35*/41/45/47/49/50; CB-1-3/5/10*/11-14/15*/16-18/20/22/23/26/28-30/32/33/35/36*/37/40-44/46/47/49/51/52*/53; MEDIA-1*/2/3/9†/11/14†/15-18/20/26/28/30†/33-35/40/41; GUIDE-1/2‡/7/8/12-15/17-20; APPSHELL-1/3/6-9*/12/14/16/17/19/20/24/26/30*/32†/34; WALL-4/6/10*/12§/13/14/17/23/25/27-31/33/34; FIND-2/3/4/10/14/18/19/21/22/30. (* count corrected, † line numbers wrong, ‡ reframed, § colour caveat.)
- **Wrong:** KIT-1 (half: Top form has a runtime caller), upg note 1 (same), CARDSHELL-32 (counts: 107/147/131), FIND-11 (half: TsPanelBar row form takes a field row), U-CH G5 (HeadOff exists).
- **Unsure:** CARDSHELL-15 (tab strip: partly in TsNavBar).
- **Unverified:** every S finding (re-derived per round).
