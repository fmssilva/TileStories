# CORE: category `Core`, PlayMode then EditMode (U-HEALTH, 27 Dec)

Run: `run_tests category_names ["Core"]`, PlayMode, then the same in EditMode. It runs alone, in a fresh Editor (restarted at 17:20).

| mode | tests | fixtures | run time | red |
|---|---|---|---|---|
| PlayMode | 85 | 37 | 3.3 min (core_playmode.xml) | 1: PoiCardStory neighbour chip, exceptions.md row 3 |
| EditMode | 162 | 14 | 0.5 min (core_editmode.xml) | 0 |
| total | 247 | 51 | 3.8 min of tests, about 5 min with the Play Mode entry and the reload | cap 15 |

What changed from the old CORE (about 16 min: Core PlayMode plus the whole EditMode, skill §5): the whole EditMode run (now 24.8 min, 5257 tests) has left CORE and runs only in FULL. EditMode CORE is the `Core` category, made of the guards that catch the cross-domain rules fastest. This round added to it:
- FixtureLeakLedgerTests: the leak guard's planted red, and the blame on the fixture's own one-time tear-down.
- LongPressFrameTests: a release in a slow frame stays a tap.
- In PlayMode, FixtureLeakGuardTests.APlantedLeftover_IsNamedAndCleared.

PlayMode: AppScreensSceneTests, CameraFlowSceneTests, DisplacementSettingsRealMarkerTests, FixtureLeakGuardTests, LivingRoomConfigIntegrationTests, LodRealPipelineTests, LodWallSceneTests, MarkerConfigDrivesMarkerTests, MarkerViewRuntimeTests, OrientationWallSessionIntegrationTests, PoiCardAudio/Chrome/Expandable/FullHeight/FullViewSiblings/Hero/Language/LiveUpdate/Model3D/NavBar/Nav/Painting/Panorama/Scene/Sections/SheetDrag/Story/TapZoom/Theme/Video, SearchDemoTests, SearchSceneTests, StudySceneTests, SystemNoticeDockSceneTests, ThemePipelineTests, UnattendedRunTests, WallArSessionSceneTests.

EditMode: AzuFaceGuardTests, CardConfigRoundTripTests, ChooseViewTests, FixtureLeakLedgerTests, GlobalSkinGuardTests, KitUseGuardTests, LiveSyncFieldMatrixTests (124), LongPressFrameTests, PressableTextGuardTests, ThemeParityTests, ThemeReadTests, ThemeTokenGuardTests, UiKitGuardTests, VisitorStateIsolationTests.
