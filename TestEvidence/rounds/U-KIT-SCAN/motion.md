# U-KIT-SCAN · motion, sound and haptic per kit part (acceptance 1) + the visitor's choices (acceptance 6)

Base c01026e, read only. Every row was read from the code; how it was scanned: a script over the 91 parts `kit_catalog.parts()` lists
(file, base class, its USS block), grepping each for the engine calls (`UiEffects.*`, `UiMotion.*`), the motion gates (`MotionRule.Of`,
`TsParts.MotionOf/LoopsStill`, `ThemeController.Motion`, a `ReduceMotion` property), the cues (`UiEffects.Feedback`, `UiCueRule.*`),
its own clock (`schedule…Every`) and the USS `transition-*` rules on its block. Paths are under `TileStories/Assets/Framework/Services/Runtime/`.

## 0. The engine today (what a part can call)

| owner | file | what it gives | used at runtime by |
|---|---|---|---|
| Motion levels | `Rules/Motion/MotionRule.cs` | 16 kinds (entrance, transition, travel, scroll to, scroll effect, ambient loop, video, 3D auto-spin, follow the voice, follow the finger, hand, cue, feedback, progress, mascot, idle) × Follow / Calm / Reduced → Play, Fade, Cut, Still, Hold, Off | the engine (UiEffects, UiMotion, EffectGateRule, EffectRoleRule), TsLight, TsVoiceRecorder, TsParts; outside the kit: Guide `GuideTourHost`, Media `MediaTileMotion`, WallTime `WallTimeHost` |
| Effect roles | `Rules/Effects/EffectRoles.cs` | 15 roles per style (App > 1.2.7): 10 motion (enter_content, enter_panel, enter_list, exit, press, attention, page, carousel_turn, parallax, celebrate), 3 sound (tap, open, success), 2 haptic (press, success) | see below |
| Effects player | `Ui/Effects/UiEffects.cs` | `Play/Enter/Leave/Exit`, `Press`, `Attention`, `OpenFromOrigin` + `OpenFromOriginWhenLaidOut` + `CloseToOrigin` (OriginZoomRule: the page grows out of the button and shrinks back into it; Reduce = fade or cut), `Turn` (carousel), `Parallax`, `Feedback(cue)` | Enter/Leave(enter_panel): AppShell `ArPopHost`, `GuidePanelHost`, `MainScreenHost`, kit `MiniDriver`, `PathListView`, Wall `OnTapHost/OnTapView`; enter_list: Wall `OnTapHost` (balloon buttons); Press: `TsPressable`, `TsAvatarButton`, Card `GalleryMediaLook`; `OpenFromOriginWhenLaidOut`: Card `CardFullViewOpener` only. **`CloseToOrigin`, `Turn`, `Parallax`, `Attention`, `OpenFromOrigin`: no runtime caller** (only the demo page `Services/Dev/ComponentGallery/ComponentGalleryEffects.cs`) |
| Presets by key | `Ui/Motion/UiMotion.cs` | `Enter(el, key)`, `Exit(el, key)`: the shared Rise, Pop, Fade, Grow, Reveal, Drop, Slide, Side + exit_fade | AppShell `AppScreensHost` (screen change: fade / exit_fade), `EntryPageView`, `StartView`, `HelloView` |
| Cues | `Ui/Cues/UiCueService.cs` + `Rules/Cues/UiCueRule.cs` | 8 cues (tap, open, found, collect, wrong, page, snapped, snap_hint) → a clip (`Resources/TileStories/Cues/*.wav`, 6 files) + a haptic through `IHaptics` (device: AppShell `Haptics/NiceVibrationsHaptics.cs`; Editor: `NullHaptics`) | **only Tap is played by a kit part** (`TsPressable`, `TsAvatarButton`); `TsVoiceRecorder` plays its rule's cues (open, wrong, page); `CelebrateEffect` plays snapped. **open, found, collect, snap_hint: no runtime caller.** The style roles tap_sound/open_sound/success_sound/press_haptic/success_haptic are only read inside `UiEffects.Feedback` (`EffectRoles.CueRoles`) |
| Gate helpers | `Ui/Components/TsParts.cs` | `MotionOf(el)` (root class `.ts-motion-reduced` / `.ts-motion-calm`, else ThemeController), `LoopsStill(el)` | `MotionOf`: TsTimeline, TsReadAlong, TsVoiceWave; `LoopsStill`: TsAvatarButton, TsStatusDot, TsAnimatedIcon, TsLoader |

Four different Reduce Motion sources are read today (fact, the cause of fix F3 in fixes.md):
1. `MotionRule.Of(kind)` / `TsParts.MotionOf` / `LoopsStill` (the decided one);
2. `ThemeController.Motion == …` read directly: 18 runtime files (AppShell 5, Card `PoiCardHost`, Guide 2, Media 3, Wall 4, kit `TsIllustration`, `TsBackdrop`);
3. a `ReduceMotion` property the caller sets: kit `TsNavBar`, `TsTimeline`, `TsVoiceWave`, `TsLight`, `TsAvatarButton`, `TsOpenRow.Show(…, reduceMotion)`;
4. the card's own wall switch `card_settings.container.reduce_motion` (`Card/Runtime/Blocks/CardContextBuilder.cs:38`, OR-ed with the profile in `PoiCardHost.cs:382`), which `MotionRule.cs:81-82` says it replaces; Media's gallery takes it through `PoiCardHost.ReduceMotionShown` (`AppShell/Runtime/AppMediaHost.cs:391`) while Media's item page reads `ThemeController.Motion` (`Media/Runtime/Page/MediaItemPage.cs:333, 676`).

Calm read as «reduced»: `AppShell/Runtime/Router/AppScreensHost.cs:248, 288` give the screen exit the floor `Still` whenever the level is not Follow, so under Calm the old screen leaves at once while the new one fades in; MotionRule says Calm keeps transitions («transition: play» at Calm).

## 1. Per part

Legend. Motion: **E** = engine role/preset · **U** = USS transition on a state class (`.ts-motion-reduced` rule noted as «red 0s/fade») · **C** = its own clock (`schedule…Every`) · — none. Sound/haptic: **Tap** = `UiEffects.Feedback(Tap)` = the style's tap_sound + press_haptic, under the visitor's `visitor.sounds` / `visitor.vibration` · «via X» = only through an inner kit part · — none. Config = what a page sets.

### L5 skeletons
| part | motion | sound / haptic | config | gap |
|---|---|---|---|---|
| PageView | — (Open/Shut flip `display`) | via TsTopBar discs: Tap | none | **no open-from-button and back**: no origin argument, no enter/exit; the engine's `OpenFromOrigin/CloseToOrigin` would do it in one call each. No open/page cue. No path state (state.md) |
| TsScreen | — | — | ScreenForm | screen changes are animated outside it by `AppScreensHost` (UiMotion fade / exit_fade) |

### L4 components
| part | motion | sound / haptic | config | gap |
|---|---|---|---|---|
| DownloadsView | — | via TsButton: Tap | — | — |
| EdgeIndicatorView | — (placed by Wall's EdgeGuideRule) | — (own tap handler, no cue) | — | tap without cue |
| FullBalloonView | — | — | — | balloon pop (WP «rebentar», AT-34) not in the part |
| PathLineView | — | — (own tap opens the list, no cue) | — | tap without cue |
| PathListView | E enter_panel on open; C follow (Every 16) | close button TsButton: Tap; veil Clickable: — | — | close has no exit (Hide, no `Leave`) |
| ScrollPaper | — | — | — | — |
| SubRowArc | — | — | — | — |
| SubRowView | U `.ts-subrow__mist` opacity | keys TsPressable/TsIconButton: Tap | Layout, Head, looks | no enter when the row opens (OT-44) |
| TsAnimatedIcon | C frames once on show (AnimatedIconRule); still under `LoopsStill` | — | Glyph | — |
| TsBubble | — | — | Words, Tail… | no enter: the guide's tip pops in at once (the Grow preset has `AtAnchor` = «a bubble's tail», unused) |
| TsChoice | U option bg/border/translate (no reduced rule) | options TsPressable: Tap | Layout | pick has no selection haptic distinct from Tap |
| TsComet | trail drawn from the caller's points | — | — | its clock is the caller's |
| TsCommandRows | — | via buttons: Tap | Form, Fill | — |
| TsCompare | — (drag by hand) | toggle TsIconButton: Tap; drag: — | Framed | no haptic at the ends of the split |
| TsDemoArc | — (drawn) | — | — | — |
| TsDemoHand | kind «hand» (off under Reduced); driven by Guide's show | — | — | — |
| TsDemoRing | DemoHandRule.Drag path; clock = host (Media `MediaTileMotion`) | — | — | — |
| TsDots | kind «progress» | — | Count, At… | — |
| TsEmptyState | via TsIllustration | — | — | — |
| TsFilterPanel | — | via chips/buttons: Tap | — | no open/close motion (MD filters panel drops in at once) |
| TsIllustration | U `.ts-illustration__flying` translate/rotate; gate `ThemeController.Motion` | — | Kinds | gate source 2 |
| TsItemBar | — | thumbs TsPressable + guide TsAvatarButton: Tap; swipe own handlers | — | **swipe to the next item has no carousel turn** (`UiEffects.Turn` unused) |
| TsList | — | — | — | — |
| TsListRow | — | **—** (`Clickable`, no press, no cue; `ShowPressed` is a demo class) | many | a row tap is silent and does not press |
| TsMaskedImage | reveal target (`_Reveal` 0→1 of the Reveal preset) | — | Reveal | — |
| TsMediaFrame | — | — | — | — |
| TsMediaGrid | — | — | Dense, BigSpan | **no grid enter** (enter_list stagger): Media fades its own `.md-gallery__grid` (`Media/Runtime/Page/MediaGallery.uss`); Card's `ElementMotion` enters rows itself |
| TsMediaTile | — | inner 3 TsIconButton: Tap; **the tile's own tap: —** (`Clickable`) | Shape, Size, Stage, Mark | tile tap silent, no press; play-in-view lives in Media `MediaTileMotion.cs` (254 lines) |
| TsMini | E enter_panel on appear (`MiniDriver`) | — | — | no exit |
| TsMiniPlan | — (follows the 360) | — | — | — |
| TsNavBar | C slide of the chosen mark (NavBarShapeRule, Every 16) | items TsPressable/TsIconButton: Tap | `ReduceMotion` set by caller | gate source 3: Card sets it from its own switch (`Card/Runtime/Navigation/Screen/NavBarView.cs:43`) |
| TsNotice | — | actions TsButton/TsIconButton: Tap; dismiss tap: — | Kind, Status… | **toast/notice appears and leaves at once** (no enter/exit, no attention) |
| TsOpenRow | C nudge/shine loop (OpenRowMotionRule, Every 33) | — (the host owns the tap) | `Show(words, emphasis, reduceMotion)` | gate passed by caller (source 3), not «ambient loop» of MotionRule |
| TsPeriodHead | press (TsPressable) | Tap | Words | — |
| TsPictureLink | — | **—** (base `Button`, not TsPressable) | — | silent tap, no press |
| TsPointMarker | — | **—** (base `Button`; inner TsButton has picking Ignore) | Number, Chosen, Glow | silent tap, no press (the B1 points) |
| TsScroll | edge fades only | — | FillPage, Centre | **no scroll-to**: TsTimeline has its own glide; Media `MediaItemPanel.RevealAnimations(300)` (`Media/Runtime/Page/MediaItemPanel.cs:419-435`) has a 300 ms out-cubic glide with **no Reduce gate** |
| TsShowFrame | — (ShowFrameRule sizes; host moves) | — | Look | — |
| TsStatusRow | — | buttons: Tap | — | — |
| TsTimeline | scroll-to glide on `UiEffects.Driver` (skipped under `ReduceMotion` prop or `MotionOf(this).Reduce`) | lane click: — | Look, Direction | glide not named «scroll to» (Reduced = cut either way: same result); lane pick silent |
| TsTopBar | U title opacity; `--pinned` translate | discs TsIconButton: Tap | — | — |
| TsTransfer | — | — | — | — |
| TsTransport | — | keys TsIconButton: Tap | Keys, Sizes | — |
| TsVoiceRecorder | C; gate `MotionNow` | its rule's cues: open, wrong, page (VoiceRecorderRule) | — | — (the only part with its own cue script) |
| TsVoiceWave | C bars; gate `MotionOf` + `ReduceMotion` prop | — | — | two gates |

### L3 elements
| part | motion | sound / haptic | config | gap |
|---|---|---|---|---|
| TsAvatarButton | E press on its disc; C ring (LoopsStill) | Tap | Size | — |
| TsBadge | — | — | — | — |
| TsButton | E press (TsPressable) + U scale/translate/colours (red: colours only) | Tap | Kind, Size | — |
| TsButtonStack | — | via TsButton | — | — |
| TsChevron | — | via TsIconButton | Form | — |
| TsChip | E press + U bg/translate/scale (no reduced rule) | Tap | Kind, On | — |
| TsChipRow | U fade edge opacity | — | Wrap | — |
| TsField | U border (red 0s); field button U scale | tools TsIconButton: Tap; focus: — | many | — |
| TsIcon | — | — | — | — |
| TsIconButton | E press + U disc scale/translate/bg | Tap | Kind, Size | — |
| TsPeriodKey | — | — | — | — |
| TsPressable | **E press** (`UiEffects.Play(face, Press)` on PointerDown, the style's press preset, MotionRule-gated) | **Tap** on click (`Buttons/TsPressable.cs`) | Tones | the one tap base; parts not on it are listed in the gaps |
| TsProgress | U fill width (red 0s) | — (scrub: own handlers) | Shapes | no haptic tick while scrubbing |
| TsSegmented | E press (items TsPressable) + U bg (red fade) | Tap | Selected, Size | — |
| TsSlider | — | **—** | Words, Value | no step tick / haptic |
| TsStatusDot | C beat (Every, `--…beat` token), stopped by LoopsStill | — | many | — |
| TsSwitch | U track bg + knob translate (red 0s) | **—** | — | toggle silent (Toggle, not TsPressable) |

### L2 lines and type
| part | motion | sound / haptic | gap |
|---|---|---|---|
| TsDivider, TsGlint, TsHalo (sparks static), TsMark, TsRoughFrame, TsText | — | — | — |
| TsLoader | beat clock shared by spinner/tiles; LoopsStill | — | — |
| TsReadAlong | C «follow the voice» (MotionOf: steps under Reduced) | — | — |
| TsSpinner | U rotate + clock | — | — |
| TsTiles | U tile opacity/translate | — | — |

### L1 surfaces
| part | motion | sound / haptic | config | gap |
|---|---|---|---|---|
| TsBackdrop | U picture drift (`--ts-duration-drift`), only at Follow | — | — | gate source 2 (right result: ambient loop) |
| TsFade, TsGlassSource, TsHills, TsLiveGround, TsMaterial, TsPanel, TsPanelBar, TsSurface, TsTextPanel, TsVeil, TsVolume | — | — | — | TsVeil has no fade-in of its own |
| TsGrabber | — (drag/tap handlers, 4) | — | — | grab/tap silent |
| TsLight | C moving light (ambient loop; MotionNow + ReduceMotion prop) | — | — | two gates |
| TsSheet | U `height, top` on a stop change (`--ts-duration-slow`, red 0s); dock height (dragging 0s); row-layer opacity | — | Stops, Fit… | **no cue or haptic at a stop** (the «open» cue — «a sheet, the card» — has no caller); stop travel is USS, not the «travel» kind |

### Helpers
| part | motion | gap |
|---|---|---|
| TsParts | `MotionOf`, `LoopsStill` | used by 7 parts only (§0) |
| TsRing | — | — |

## 2. The developer's question, answered part by part

| motion asked | today | owner of the fix |
|---|---|---|
| select (press) | every TsPressable child presses and plays Tap; **silent and still**: TsListRow, TsMediaTile (tile), TsPointMarker, TsPictureLink, TsSwitch, TsSlider, TsGrabber, PathLineView, EdgeIndicatorView, TsTimeline lane | kit: put them on TsPressable or call `UiEffects.Press` |
| open a panel | engine enter_panel used by hosts (AppShell 3, Wall OnTap, MiniDriver, PathListView); kit panels themselves (TsFilterPanel, TsNotice, TsBubble, TsSheet open) bring none | kit part (enter/leave inside the part) |
| scroll | TsScroll: edge fades; parallax role exists, no runtime caller | kit TsScroll |
| scroll to | TsTimeline glide (kit) + Media `MediaItemPanel.RevealAnimations` (domain copy, ungated) | kit TsScroll.ScrollTo («scroll to» kind) |
| grid / carousel appears | no kit part: Media's sheet fade, Card's `ElementMotion` (rows on scroll, `Card/Runtime/Elements/ElementMotion.cs`), Card's `CarouselElement` (`.ts-el-carousel__row--glides`) | kit TsMediaGrid / TsScroll (enter_list) |
| carousel turn | engine `UiEffects.Turn` (CarouselTurnRule) unused; TsItemBar swipe, Media item next/prev, Card pager (`CardPagerView` own translate) turn with no shared motion | kit TsItemBar / a carousel part |
| zoom from the button and back | engine has it (`OpenFromOrigin`/`CloseToOrigin`, OriginZoomRule, Reduce → fade/cut, «page» role per style); **not in the skeleton**: only Card's takeover opens from the block (`Card/Runtime/Sheet/Screen/CardFullViewOpener.cs`), none closes back; Media item page from a tile: none | skeleton PageView: `Open(…, origin)` + Close back to it (one line per owner after) |

Answer to «já é inerente ao esqueleto ou fácil de configurar?»: not inherent; easy — the engine call exists and is gated; PageView needs an
origin argument and two calls (fixes F1).

## 3. Visitor choices that touch motion, sound, haptic (acceptance 6)

| choice | who sees it | stored where today | owner today | read by | gap |
|---|---|---|---|---|---|
| Reduce motion (Phone · Reduced) | visitor, Settings > Sound and motion (settings_ontology §4) | `VisitorProfile.motion` (`Records/VisitorProfile.cs:29`, «phone» \| «reduced») | Services (profile) → `AppProfileHost` resolves `MotionRule.For(pick, level, phoneReduce)` into `ThemeController.Motion` + root class | sources 1-3 of §0 | 4 read paths; no settings registry yet (U-SETTINGS) |
| the phone's Reduce Motion | phone | `IDeviceAppearance.ReduceMotion` (`Profile/IDeviceAppearance.cs`) | Services | `AppProfileHost.cs:134` (PhoneReduce) | — |
| Sounds | visitor | `DeviceStateStore` key `visitor.sounds` (`Saves/ServicesSaveKeys.cs:8`) | Services `UiCueService.SoundsOn` | `UiCueService.Play` | a second store beside the profile; «Sound of the place» has no Unity key (ontology §4: `falta`) |
| Vibration | visitor | `DeviceStateStore` key `visitor.vibration` (`ServicesSaveKeys.cs:9`) | Services `UiCueService.VibrationOn` | `UiCueService.Play` | same store split |
| Calm / Follow / Reduced (author's motion knob) | author, App > 1.2 Depth and motion (theme cell Style × Mode; a wall may override) | the theme's knobs (`app/design.json`, `ThemeCellRule.KnobsAt`) | Services (theme) via `AppProfileHost` | `ThemeController.Motion` | Calm treated as Reduced in `AppScreensHost` (§0) |
| Under Reduce Motion: fade or cut | author | theme (`ThemeController.ReduceCut`, `ThemeAsset.cs:248`) | Services | UiMotion, UiEffects | — |
| Cue table (haptics on/strength, sound on, volume, per cue) | author, App > 1.4 Cues | `app/design.json` `cues` → `UiCueSettings` (`Records/UiCueRecords.cs`), applied by `AppShell/Runtime/AppDesignHost.cs:57` | Services | `UiCueRule.Decide` | — |
| Effects per style (15 roles) | author, App > 1.2.7 | theme's effects library (`UiEffects.Library`, `EffectLibraryDefaults`) | Services | `EffectRoleRule.Resolve` | sound/haptic roles only reached through Feedback(Tap) today |
| Card «Reduce Motion» | author, Detail Card 4.x (`PoiEditor/Editor/DetailCard/POIEditorToolWindow.DetailCard.cs:155`) | `card.json` `container.reduce_motion` (`Card/Runtime/Data/CardConfigData.cs:354`) | Card | Card context → NavBar, ElementMotion, Media gallery | a second author switch for one wall; MotionRule says it is replaced (the wall's motion level covers it) |
| Captions, guide voice/speed/music | visitor | no Unity key (ontology «Faltas») | — | — | out of motion scope; listed for U-SETTINGS |
