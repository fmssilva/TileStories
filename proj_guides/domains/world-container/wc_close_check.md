# World container · close check (U-WC4, 08 dez)
✅ built + tested · ❌ gap. Paths from `TileStories/Assets/Framework/`; WPV = `Wall/Runtime/Panel/World/WallPanelView.cs`; tests: WPS = `Wall/Tests/PlayMode/WallPanelSceneTests.cs`, OTS = `Wall/Tests/PlayMode/OnTapSceneTests.cs`, CFS = `AppShell/Tests/PlayMode/CardFlowSceneTests.cs`.

## Container, spot, size
- ✅ WP-98 one box for one component (On tap, tablet) · WPV:139 `Make`, adapter `IWallPanelContent` · WPS:460 AnyContent, WPS:628 TheContentAdapter
- ✅ WP-69 content adapter · `Wall/Runtime/Panel/World/UiDocumentContent.cs` · `Wall/Tests/EditMode/WallPanelContentTests.cs`
- ✅ D8 one panel per place (same place swaps, other place closes) · WPV:149 · WPS:659 OnePanelPerPlace
- ✅ WP-48 ladder: other markers give way under the open panel (WP-137, new) · WPV:615 `GiveWay`, `MarkerView.SetGivenWay` · OTS:298 UnderThePinchedPanel, CFS OnTapGuide (real tap at 6×)
- ✅ WP-49 band (top, bar, controls) · `Wall/Runtime/Panel/World/WorldLayer.cs` Band · WPS:306 TheBand_HoldsThePanel
- ✅ WP-64 side pieces as obstacles (zoom column) · WPV:468, WPV:517 · WPS:306
- ✅ WP-54 hide under an open control, anchor stays · WPV:557 · WPS:432
- ✅ WP-63 never taller than the band · WPV:460 · WPS:349
- ✅ WP-68 fit ladder (all → hard → shrink to floor) · `Wall/Runtime/Rules/World/WorldSpotRule.cs:122` Fit, WPV:477 · `Wall/Tests/EditMode/WallWorldSpotRuleTests.cs:212`
- ✅ WP-67 App tab defines, wall overrides, client cell wins · `Wall/Runtime/Rules/World/WorldClassResolver.cs:17` · `Wall/Tests/EditMode/WallWorldOpenSizeTests.cs:58`, WPS:216
- ✅ WP-117/118 opens at 6 cm on the screen, 20-60 % of the short side · WPV:447 `Opened` · OTS:237 TheSize (3 formats)
- ✅ WP-119 follows walking at half, calm ±10 % / 0.3 s · `Wall/Runtime/Rules/World/WorldSizeRule.cs:54,69` · WallWorldOpenSizeTests:49,92, OTS:237
- ✅ WP-120 pinch 0.6-3× up to 90 % of the short side · WPV:538 · OTS:237 (pinched), WPS:367
- ✅ WP-121 limits on the short side, ⤢ = open again at 6 cm here · `Wall/Runtime/Records/WorldRecords.cs:20,132` · OTS:237 (reset, turned tablet)
- ❌ WP-122 6 cm ruler measured on the real tablet · ruler built `DevTools/Device/DevSettingsPanel.cs:269` · measurement waits for the tablet session
- ✅ WP-127 automatic most caps the whole box; Playful bunch at 0.78, Media never shrinks it (OT-118) · WPV:455, `Wall/Runtime/OnTap/World/OnTapView.cs:33` · OTS:96 (dev wall), OTS:361 visitor wall (new)
- ✅ WP-128 pinched bigger stays inside the band · WPV:545 · OTS:237 pinched prints, WPS:367
- ✅ WP-129 «Opens at» 0 = keeps its cm on the wall · `Wall/Runtime/Rules/World/WorldClassResolver.cs:46` · WallWorldOpenSizeTests:58
- ✅ WP-43 turn up to the class cap · WPV:556 `WallPanelTurnRule` · WPS:189, WPS:259

## Line
- ✅ WP-59 centre → centre, behind, cut at the body · WPV:593 `WorldLineRule.SeenPoints` · `Wall/Tests/EditMode/WallWorldLineRuleTests.cs`, WPS:123
- ✅ WP-106 tablet line = the container's soft S · `Card/Runtime/OnWall/World/CardOnWallView.cs:13` · CFS:175

## Gestures, reset, glow
- ✅ WP-99/102 gestures for every client; touch belongs to the first finger's owner (ScreenUIHit.Claim) · WPV:337, WPV:400 · WPS:367
- ✅ WP-100 ⤢ reset after moving, top right · WPV:254 `ShowChrome`, WPV:319 Home · OTS:96 (moved → reset by a real finger)
- ✅ WP-102/104 held = CTA gold glow, box vs balloon shape; reset spot per body · WPV:262, `Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:34` · OTS:121-131
- ✅ WP-107 Mini without «Back to its place» · no `MovedChanged` subscriber outside the panel's tests

## Edge guide
- ✅ WP-105 guiding 2 m / 4 m for every client, App › wall › client cell · WPV:502 `EdgeGuideRule.Of`, `WorldClassResolver.cs:70` GuideOf · WPS:507 OffTheScreen
- ❌ D5 edge guide on the tablet seen in a real flow · same container code, but CFS only asserts InView; no off-screen tablet print/test

## Zoom options
- ✅ WP-101 None + pill (default) · Corner · Column; column only obstacle · `Wall/Runtime/Data/WallRuntimeSettings.cs:199-201`, `Wall/Runtime/Zoom/Screen/ZoomControlView.cs` · `Wall/Tests/EditMode/ZoomControlViewEditModeTests.cs:36-48`, OTS:96 (pill bottom right)
- ✅ WP-103 corner button = one ⤢ · `WallRuntimeSettings.cs:199` · ZoomControlViewEditModeTests:48
- ✅ WP-138 pill/corner/column and «Through time» hide under an open control (Full card), the chip also under a shown panel (new) · `ZoomControlView.HideUnder`, `WallTime/Runtime/Control/Screen/TimeControlView.cs` HideWhenCovered, `Services/Runtime/Ui/Shared/ScreenBandRule.cs` Covered · CFS TheFiveStates (Full), OTS:298 (tablet landscape)

## Open, outside this round
- ❌ Labels of markers beside the panel are not moved off it (Lab `world.labelChrome`): only markers under it hide · Unity `MarkerOverlapResolver` (W5)
- ❌ «St George's Castle» (place `lamp`) seen from behind: its data turns it away (`Apps/LivingRoom/Data/places/lamp.json` `editor_rotation_deg` 152°) → wall-markers data, note only
