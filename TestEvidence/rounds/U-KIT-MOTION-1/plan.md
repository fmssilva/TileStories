# U-KIT-MOTION-1 · plan (Size M, waits for the go)

Read: round file, `context.md` (L0, rules, kit card, TsPressable L2), `U-KIT-SCAN/fixes.md` F3 F4 F5 F7 F11 (F12 only to keep it out), `U-KIT-SCAN/motion.md` §0-§3, the engine (`MotionRule.cs`, `UiMotion.cs`, `UiEffects.cs`, `UiCueService.cs`, `UiCueRule.cs`, `UiCueRecords.cs`, `TsParts.cs`, `TsPressable.cs`) and the 20 parts below, with every runtime caller found by grep. Owner missing from the pack: Card's `BlockBindContext.ReduceMotion` (fed by `card.json container.reduce_motion`, F12) — it feeds 4 of the 6 caller-set flags (Q1). Paths below are under `TileStories/Assets/Framework/`; kit = `Services/Runtime/Ui/`.

## 1. The gate: one call a part makes (F3)
Fact: two gates disagree today. `TsParts.MotionOf(el)` walks to the nearest `.ts-motion-reduced` / `.ts-motion-calm` (`TsParts.cs:81`); the engine's `UiEffects.FormOf` and `UiMotion.PlanFor` read the global `UiMotion.MotionNow()` (`UiEffects.cs:191`, `UiMotion.cs:37`), so a demo stage or a sub-tree marked reduced still plays engine effects.

- **API** (engine home `Ui/Motion/UiMotion.cs`, not the kit's TsParts):
  `MotionForm UiMotion.Of(VisualElement el, string kind)` = `MotionRule.Of(kind, UiMotion.LevelAt(el), ReduceCut)`;
  `MotionResolved UiMotion.LevelAt(VisualElement el)` = today's `TsParts.MotionOf` body (moved). `TsParts.MotionOf` / `LoopsStill` go (7 callers renamed).
  Kind names become constants on `MotionRule` (`MotionRule.ScrollTo = "scroll to"`, `AmbientLoop`, `Travel`, `Entrance`, `FollowVoice`, `Mascot`…), so a part never types a kind string.
- **Engine**: `UiEffects.FormOf(el, preset)` and `UiMotion.PlanFor(el, …)` use `LevelAt(el)` instead of `MotionNow()`. `MotionNow()` stays only for element-less callers (TsLight's material clock).
- **Parts changed** (prop/param removed → `UiMotion.Of(this, kind)`):

| part (kit file) | today | kind it asks | caller line deleted |
|---|---|---|---|
| TsNavBar `Nav/TsNavBar.cs:193,379` | `ReduceMotion` prop | travel (Reduced: cut/fade = no slide) | Card `Navigation/Screen/NavBarView.cs:43` |
| TsOpenRow `Lists/TsOpenRow.cs:83` | `Show(…, reduceMotion)` | ambient loop | Card `Elements/ComposedBlockView.cs:233` |
| TsTimeline `Timeline/TsTimeline.cs:126,293` | prop + MotionOf | scroll to (through TsScroll, §3) | Media `Page/MediaTimelineView.cs:62` (+ its `Show` param) |
| TsVoiceWave `Talk/TsVoiceWave.cs:50` | prop + MotionOf | follow the voice | Media `Page/Pieces/AudioPiece.cs:53` |
| TsLight `Surfaces/Light/TsLight.cs:83-88,202` | `SetReduceMotion` + MotionNow | ambient loop | Card `Sheet/Screen/BlockStackView.cs:447` |
| TsAvatarButton `Buttons/TsAvatarButton.cs:99-101` | prop + LoopsStill | ambient loop (ring), mascot (voice) | Card `Sheet/Screen/CardGuideButton.cs:48` (+ `Bind` param) |
| TsIllustration `Page/TsIllustration.cs:86` | `ThemeController.Motion` | entrance | — |
| TsBackdrop `Surfaces/TsBackdrop.cs:51` | `ThemeController.Motion` | ambient loop (same result) | — |
| TsVoiceRecorder `Talk/TsVoiceRecorder.cs:216` | MotionNow | ambient loop (saving) | — |
| TsReadAlong, TsStatusDot, TsAnimatedIcon, TsLoader | MotionOf / LoopsStill | follow the voice / ambient loop ×3 (same result) | — |

  Pure rules that take a bool (`AvatarBadgeRule.Voice`, `LiveStateRule.For`, `CometRule.StarAtHead`, `OpenRowMotionRule.Effective`) keep it: the part passes `Of(...) != Play`.
- **Behaviour changes, named**: under Calm, TsOpenRow's nudge/shine and TsLight's sweep stop (ambient loop = off at Calm, as MotionRule says); today they play. Under the card's own switch (F12) see Q1.
- **F4** `AppShell/Runtime/Router/AppScreensHost.cs:248,288`: the `floor = Still unless Follow` lines go; the exit is gated by the engine (`exit` role, kind transition: Calm plays, Reduced fades/cuts). The staged leave (`IScreenLeave`) runs when `UiMotion.Of(old, Transition) == Play`.

## 2. Tap base (F7)
Fact: TsPressable's press+Tap lives in its `Presses(face)` (`Buttons/TsPressable.cs:20`); 8 parts tap silently.
- **API**: move it to one static home `TsTap.Hook(VisualElement target, VisualElement face, Action tapped, string look = null, string cue = UiCueRule.Tap)` in `Buttons/TsTap.cs`: Clickable + press on PointerDown (enabled only) + `UiEffects.Feedback(target, cue)` on click. TsPressable.Presses calls it. Option A (rebase rows/tiles onto TsPressable = Button) is rejected: it changes their base type, focus and UXML for 8 parts; option C (`UiEffects.Press` in each handler) duplicates. Recommend B (helper).
- **Parts** (each loses its own Clickable/ClickEvent): TsListRow `Lists/TsListRow.cs:28`, TsMediaTile `Media/TsMediaTile.cs:35`, TsPointMarker `Page/TsPointMarker.cs` (Button → its click), TsPictureLink `Media/TsPictureLink.cs`, TsGrabber `Surfaces/TsGrabber.cs:36` (tap only; the drag stays silent), PathLineView `Path/PathLineView.cs:71`, EdgeIndicatorView `Edge/EdgeIndicatorView.cs:77`, TsTimeline lane card `Timeline/TsTimeline.cs:178`.
- **Press look** `look` = the press role's pick, chosen on the option sheet (§5): `null` = the style's press preset (Glass dim_shrink, Premium lip_down, Playful squash: `Rules/Effects/EffectLibraryDefaults.cs:75-79,134,143`), `"shade"` = the USS `:active / .ts--pressed` highlight only (rows have it: `Lists/Lists.uss:28`), `"none"` = cue only.

## 3. Scroll-to (F5)
- **API** (kit `Page/TsScroll.cs`): `static EffectHandle TsScroll.GlideTo(ScrollView scroll, Func<float> targetY, Action done = null)` + instance `GlideTo(VisualElement target)`. Static because TsTimeline drives a ScrollView it is handed (`Use(ScrollView)`, `TsTimeline.cs:241`). Form = `UiMotion.Of(scroll, MotionRule.ScrollTo)`: Play = glide over the token `--ts-duration-scroll-to` (new L1/L2 duration token, value = today's `--timeline-glide-ms`; out-cubic), Cut = jump (Reduced: "scroll to" is `cut`). Runs on `UiEffects.Driver` (cancel on a new glide or a finger drag), target re-read each frame (TsTimeline's `Target(index)` needs it). Not named `ScrollTo`: ScrollView's own instant `ScrollTo` stays for restores.
- **Callers moved**: TsTimeline `Glide` (`TsTimeline.cs:293-301`, keeps its reach/keep logic); Media `MediaItemPanel.RevealAnimations(300)` (`Media/Runtime/Page/MediaItemPanel.cs:419-435`) becomes one `TsScroll.GlideTo(Scroll, () => Animations.layout.y)`; caller `MediaItemPage.cs:410` drops the 300.
- **Not callers** (instant restores/resets, not motion): the other `scrollOffset =` lines in Card, Media, AppShell. Card's `NavController` jump (`NavScrollRule`, own duration, gated by the card switch) is a later caller, with F12.

## 4. Selection tick (F11)
- **New cue id** `select` ("Selection tick", played by "a switch, a segmented control, a choice, a slider step"), in `UiCueRule.Ids` after Tap and `UiCue.Defaults()` (`Records/UiCueRecords.cs:38`): haptic `selection`, sound `tick`, volume 0.3 (both on the sheet). Reuse of Tap is rejected: Tap already is selection+tick at 0.6, so the author could not make picks quieter than buttons. Old `design.json` reads the default (`UiCueRule.Find`, MD-384); Editor 1.4 gets its row from `Ids` (`Services/Editor/Design/POIEditorToolWindow.DesignSystem.cs:104`); no style role (Feedback falls to `UiCueService.Play`).
- **Parts**: TsSegmented items and TsChoice options (TsPressable with `cue: Select` instead of Tap: one sound, never two), TsSwitch on value change (`Controls/TsSwitch.cs:35`), TsSlider on each step crossed while dragging (`Controls/TsSlider.cs:43`; step = 1/10 unless the sheet picks per-%; the 40 ms same-moment guard of `UiCueService.Play` caps a fast drag).

## 5. Option sheet (one demo page, App tab 1.2.7 Effects, ComponentGallery)
Rows × 4 looks (Glass/Premium/Playful light, Premium dark), each cell a still at the press frame (t = 0.3) + its tap repeated in PlayMode for the developer:
- F7 press look per part: TsListRow (shade · style press · none), TsMediaTile (style press · shade · none), TsPointMarker (style press · none), TsPictureLink (style press · shade), EdgeIndicatorView, PathLineView, timeline lane (style press · shade), TsGrabber (none · shade). **Recommended**: rows shade, tiles + markers + picture link + edge style press, path line + lane shade, grabber none.
- F11: the `select` cue's haptic (selection · light), sound (tick · none), volume (0.3 · 0.6); slider step (10 % · on release only). **Recommended**: selection, tick, 0.3, 10 %.

## 6. Settings (until U-SETTINGS)
Parts read no visitor key. Reduce Motion = `VisitorProfile.motion` (phone|reduced, `Records/VisitorProfile.cs:29`) + the phone's `IDeviceAppearance.ReduceMotion` → `AppShell/Runtime/AppProfileHost.cs:134` → `ThemeController.SetMotion` → root class → `UiMotion.LevelAt`. Calm = the author's theme knob (`app/design.json`, not a visitor key). Sounds / Vibration = `DeviceStateStore` `visitor.sounds` / `visitor.vibration` (`Saves/ServicesSaveKeys.cs:8-9`) read only inside `UiCueService.Play`. U-SETTINGS later swaps those two stores behind the same two owners; no part changes.

## 7. Tests
- **Guard** `TestKit/EditMode/Guards/MotionGateGuardTests.cs` over `Services/Runtime/Ui/**/*.cs` (files `*Rule.cs` exempt, pure): red on a `ReduceMotion` property/field, a `bool reduceMotion` parameter, `SetReduceMotion`, `ThemeController.Motion`, `UiMotion.MotionNow()` (outside `Ui/Motion`, `Ui/Effects`, TsLight), `"ts-motion-` (outside `Ui/Motion`). Second test, same file: red on `new Clickable(`, `RegisterCallback<ClickEvent>` or a `: Button` part not on TsPressable, outside `TsTap.cs` (shrink-only allowance with owner, like `ControlGuardTests.Allowed`).
- EditMode: `UiMotion.Of` reads the nearest class (reduced, calm, none → global); `UiEffects.FormOf` follows a reduced sub-tree; `select` in `UiCueRule.Ids` and its default; `UiCueTests.cs:41` updated (9 ids).
- PlayMode: `AppScreensSceneTests` Calm keeps the old screen's exit (Play, not Still); TsScroll.GlideTo Follow glides (offset between at mid-time), Reduced lands at once; TsListRow / TsMediaTile tap → `UiCueService.Last.Cue == "tap"`; TsSwitch toggle → `"select"`.

## 8. Build acceptance (≤ 6)
| # | Dimension | Acceptance | Proof |
|---|---|---|---|
| 1 | code | no kit part reads a motion flag of its own; every silent tap goes through TsTap | test: MotionGateGuardTests |
| 2 | code | Calm keeps screen transitions; Reduce gates a marked sub-tree | test: AppScreensSceneTests (Calm), UiMotionTests (LevelAt) |
| 3 | code | one scroll-to: TsTimeline and Media's reveal glide through `TsScroll.GlideTo`, Reduced = cut | test: TsScroll glide fixture |
| 4 | design | option sheet F7 + F11, 4 looks, developer's picks applied | img: option sheet + after-pick sheet |
| 5 | settings | `select` cue in 1.4 and played by switch/segmented/choice/slider | test: UiCueTests + control tap fixture |
| 6 | editor | Editor 1.4 shows the Selection tick row | img: 1.4 print |

Build Paths: kit `Services/Runtime/Ui/**`, `Services/Runtime/Rules/Motion/MotionRule.cs`, `Services/Runtime/Rules/Cues/UiCueRule.cs`, `Services/Runtime/Records/UiCueRecords.cs`, theme token files, `Services/Dev/ComponentGallery/*`, `AppShell/Runtime/Router/AppScreensHost.cs`, Card (NavBarView, ComposedBlockView, BlockStackView, CardGuideButton: one line each + Q1 bridge), Media (MediaTimelineView, AudioPiece, MediaItemPanel, MediaItemPage), TestKit guard, Services/AppShell tests, `kit.md`.

## Questions (recommendation taken unless the go says otherwise)
- Q1 (F12 waits): 4 removed flags are fed by the card's `container.reduce_motion`. Recommend a one-line bridge in `Card/Runtime/Sheet/Screen/PoiCardHost.cs`: the card root gets `.ts-motion-reduced` when the switch is on, so the parts read it through `LevelAt` with no behaviour loss; F12 later deletes the bridge. Side effect: the card's buttons also take the reduced USS (no press scale) under that switch — consistent with Reduce.
- Q2: Calm stopping TsOpenRow's nudge and TsLight's sweep (MotionRule's table) — recommend accept; else those two ask `idle` (Calm keeps).
- Q3: the 14 other domain files that read `ThemeController.Motion` directly (motion.md §0 source 2: AppShell 4 beside AppScreensHost, Guide 2, Media 3, Wall 4, Card 1) are out of this round; recommend one S round per domain after it, the guard widened to them then.
