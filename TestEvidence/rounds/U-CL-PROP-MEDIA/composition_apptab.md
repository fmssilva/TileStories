# Composition: the App tab's demo pages

Tree per page (premium light): page → its largest kit composites → their kit parts. Rules: (a) every top bar is TsTopBar, (b) every tap lives in a kit control or kit gesture owner, (c) every kit button face is the glass or an approved state solid.

## Findings: 0 new, 16 known (allowance with owner and proposal)

| page | rule | element | looks | known: owner, proposal |
|---|---|---|---|---|
| DemoItem | (b) tap outside a kit control | TsPanel #item-panel .ts-panel .ts-panel--glass .ts-surface in .ts-item-page__column | premium_light premium_dark playful_light playful_dark | Kit: the item panel drags and taps on its whole face (TsItemPanel's SheetMotion, U-KIT-ITEM) |
| DemoItem | (b) tap outside a kit control | VisualElement #stage .ts-item-page__stage in .ts-panel | premium_light premium_dark playful_light playful_dark | Kit: the item skeleton's stage touch shows full view's commands again (TsItemPage, U-KIT-ITEM) |
| DemoV11Card | (b) tap outside a kit control | TsText #guide-panel-line .unity-text-element .unity-label .ts-type in .guide-panel__head-words | premium_light premium_dark playful_light playful_dark | Guide domain: the head words open the panel; its round |
| DemoV11Chat | (b) tap outside a kit control | TsText #guide-panel-line .unity-text-element .unity-label .ts-type in .guide-panel__head-words | premium_light premium_dark playful_light playful_dark | Guide domain: the head words open the panel; its round |

## Trees

| page | top bars | composite → kit parts |
|---|---|---|
| DemoComponents | 0 | TsGlassSource<br>TsNavBar → TsIconButton, TsPressable, TsRing, TsStatusDot<br>TsVolume<br>TsRoughFrame<br>TsGlint<br>TsIconButton → TsRing, TsStatusDot<br>TsDivider<br>TsPressable → TsRing, TsStatusDot<br>TsChevron → TsIconButton, TsRing, TsStatusDot<br>TsCommandRows → TsIconButton, TsProgress, TsRing, TsStatusDot |
| DemoDiscStates | 0 | TsGlassSource<br>TsVolume<br>TsRoughFrame<br>TsGlint<br>TsChevron → TsIconButton, TsRing, TsStatusDot<br>TsIconButton → TsRing, TsStatusDot<br>TsChip → TsRing<br>TsBadge → <br>TsProgress →  |
| DemoItem | 1 | TsScreen → TsAvatarButton, TsBadge, TsChevron, TsCommandRows, TsGrabber, TsIconButton, TsItemBar, TsListRow, TsPanel, TsPanelBar, TsPlayList, TsPointList, TsPointMarker, TsPressable, TsRing, TsScroll, TsStatusDot, TsTopBar |
| DemoLevel1 | 0 | TsGlassSource<br>TsVolume<br>TsGlint<br>TsLiveGround →  |
| DemoLevel1Dark | 0 | TsGlassSource<br>TsVolume<br>TsGlint<br>TsLiveGround →  |
| DemoLevel2 | 0 | TsGlassSource<br>TsVolume<br>TsRoughFrame<br>TsGlint<br>TsDivider<br>TsLiveGround →  |
| DemoLevel2Dark | 0 | TsGlassSource<br>TsVolume<br>TsRoughFrame<br>TsGlint<br>TsDivider<br>TsLiveGround →  |
| DemoLevel3 | 0 | TsGlassSource<br>TsVolume<br>TsIconButton → TsRing, TsStatusDot<br>TsRoughFrame<br>TsGlint<br>TsSegmented → TsPressable, TsRing<br>TsField → TsIconButton, TsRing, TsSpinner, TsStatusDot<br>TsDivider<br>TsStatusDot → <br>TsChevron → TsIconButton, TsRing, TsStatusDot<br>TsButton → TsRing<br>TsLiveGround → <br>TsAvatarButton →  |
| DemoLevel3Dark | 0 | TsGlassSource<br>TsVolume<br>TsIconButton → TsRing, TsStatusDot<br>TsRoughFrame<br>TsGlint<br>TsSegmented → TsPressable, TsRing<br>TsField → TsIconButton, TsRing, TsSpinner, TsStatusDot<br>TsDivider<br>TsStatusDot → <br>TsChevron → TsIconButton, TsRing, TsStatusDot<br>TsButton → TsRing<br>TsLiveGround → <br>TsAvatarButton →  |
| DemoLevel4 | 1 | TsGlassSource<br>TsTopBar → TsChevron, TsIconButton, TsRing, TsStatusDot<br>TsFilterPanel → TsButton, TsChevron, TsDivider, TsField, TsIconButton, TsPressable, TsRing, TsSegmented, TsSpinner, TsStatusDot<br>TsNotice → TsButton, TsIconButton, TsRing, TsStatusDot<br>TsMini → TsAvatarButton, TsChevron, TsIconButton, TsLiveGround, TsPressable, TsRing, TsStatusDot<br>TsNavBar → TsIconButton, TsPressable, TsRing, TsStatusDot |
| DemoLevel4Dark | 1 | TsGlassSource<br>TsTopBar → TsChevron, TsIconButton, TsRing, TsStatusDot<br>TsFilterPanel → TsButton, TsChevron, TsDivider, TsField, TsIconButton, TsPressable, TsRing, TsSegmented, TsSpinner, TsStatusDot<br>TsNotice → TsButton, TsIconButton, TsRing, TsStatusDot<br>TsMini → TsAvatarButton, TsChevron, TsIconButton, TsLiveGround, TsPressable, TsRing, TsStatusDot<br>TsNavBar → TsIconButton, TsPressable, TsRing, TsStatusDot |
| DemoMessages | 0 | TsGlassSource<br>TsNotice → TsButton, TsIconButton, TsRing, TsStatusDot<br>TsScreen<br>TsTransfer → TsButton, TsDivider, TsListRow, TsProgress, TsRing |
| DemoSeparators | 0 | TsGlassSource<br>TsVolume<br>TsRoughFrame<br>TsGlint<br>TsDivider →  |
| DemoSeparatorsDark | 0 | TsGlassSource<br>TsVolume<br>TsRoughFrame<br>TsGlint<br>TsDivider →  |
| DemoSub1 | 0 | TsIconButton → TsRing, TsStatusDot<br>TsButton → TsRing |
| DemoSub1b | 0 | TsPanel → TsDivider, TsRing<br>TsHalo<br>TsAvatarButton → <br>TsStatusDot → TsRing<br>TsButtonStack → TsButton, TsRing |
| DemoSurface | 0 | TsGlassSource<br>TsButtonStack → TsButton, TsRing<br>TsChip → TsRing<br>TsButton → TsRing |
| DemoTopBars | 3 | TsGlassSource<br>TsTopBar → TsChevron, TsIconButton, TsRing, TsStatusDot |
| DemoTopBarsMore | 3 | TsGlassSource<br>TsTopBar → TsChevron, TsChip, TsChipRow, TsDivider, TsIconButton, TsRing, TsStatusDot |
| DemoTopBarsPage | 1 | TsGlassSource<br>TsScreen → TsChevron, TsIconButton, TsListRow, TsPanelBar, TsRing, TsScroll, TsStatusDot, TsTopBar |
| DemoTopBarsShapes | 5 | TsGlassSource<br>TsTopBar → TsChevron, TsIconButton, TsRing, TsStatusDot<br>TsScreen → TsChevron, TsIconButton, TsRing, TsStatusDot, TsTopBar |
| DemoV11Card | 0 | TsGlassSource<br>TsPanel → TsRing<br>TsHalo<br>TsLiveGround → <br>TsVolume<br>TsRoughFrame<br>TsGlint<br>TsAvatarButton → <br>TsChip → TsRing<br>TsField → TsIconButton, TsRing, TsSpinner, TsStatusDot<br>TsChipRow → TsChip, TsRing<br>TsNavBar → TsIconButton, TsPressable, TsRing, TsStatusDot |
| DemoV11Chat | 0 | TsGlassSource<br>TsField → TsIconButton, TsRing, TsSpinner, TsStatusDot<br>TsIconButton → TsRing, TsStatusDot<br>TsHalo<br>TsLiveGround → <br>TsVolume<br>TsRoughFrame<br>TsGlint<br>TsAvatarButton → <br>TsGrabber<br>TsBubble → <br>TsChip → TsRing<br>TsNavBar → TsIconButton, TsPressable, TsRing, TsStatusDot |
| DemoV11Cta | 0 | TsGlassSource<br>TsAvatarButton → <br>TsButton → TsRing<br>TsNavBar → TsIconButton, TsPressable, TsRing, TsStatusDot |
| DemoV12Alerts | 0 | TsGlassSource<br>TsField → TsIconButton, TsRing, TsSpinner, TsStatusDot<br>TsIconButton → TsRing, TsStatusDot<br>TsButton → TsRing<br>TsNavBar → TsIconButton, TsPressable, TsRing, TsStatusDot<br>TsNotice → TsButton, TsIconButton, TsRing, TsStatusDot |
| DemoV12CardBar | 0 | TsGlassSource<br>TsNavBar → TsIconButton, TsPressable, TsRing, TsStatusDot |
| DemoV12Cards | 0 | TsScreen → TsAvatarButton, TsButton, TsChoice, TsDivider, TsDots, TsIconButton, TsListRow, TsPressable, TsProgress, TsRing, TsSegmented, TsStatusDot, TsTransfer |
| DemoV12Controls | 1 | TsGlassSource<br>TsTopBar → TsChevron, TsIconButton, TsRing, TsStatusDot<br>TsPanel → TsButton, TsChevron, TsIconButton, TsListRow, TsPanel, TsPressable, TsRing, TsSegmented, TsSlider, TsStatusDot, TsStatusRow, TsSwitch<br>TsButton → TsRing |
| DemoV12HomeBar | 0 | TsGlassSource<br>TsField → TsIconButton, TsRing, TsSpinner, TsStatusDot<br>TsIconButton → TsRing, TsStatusDot<br>TsButton → TsRing<br>TsNavBar → TsIconButton, TsPressable, TsRing, TsStatusDot |
| DemoV12Item | 1 | TsGlassSource<br>TsTopBar → TsChevron, TsIconButton, TsRing, TsStatusDot<br>TsPanel → TsCommandRows, TsIconButton, TsMaskedImage, TsMediaFrame, TsProgress, TsRing, TsStatusDot<br>TsTextPanel → TsChevron, TsGrabber, TsIconButton, TsRing, TsStatusDot<br>TsItemBar → TsAvatarButton, TsPanel, TsPressable, TsRing |
| DemoV12Media1 | 1 | TsGlassSource<br>TsTopBar → TsChevron, TsIconButton, TsRing, TsStatusDot<br>TsPanel → TsButton, TsChevron, TsDivider, TsField, TsIconButton, TsMaskedImage, TsMediaFrame, TsPanel, TsPressable, TsRing, TsSegmented, TsSpinner, TsStatusDot<br>TsNavBar → TsIconButton, TsPressable, TsRing, TsStatusDot |
| DemoV12Media2 | 1 | TsGlassSource<br>TsTopBar → TsChevron, TsIconButton, TsRing, TsStatusDot<br>TsPanel → TsButton, TsChevron, TsDivider, TsField, TsIconButton, TsMaskedImage, TsMediaFrame, TsPanel, TsPressable, TsRing, TsSegmented, TsSpinner, TsStatusDot<br>TsNavBar → TsIconButton, TsPressable, TsRing, TsStatusDot |
| DemoV12OnTap | 0 | TsGlassSource<br>TsField → TsIconButton, TsRing, TsSpinner, TsStatusDot<br>TsIconButton → TsRing, TsStatusDot<br>TsButton → TsRing<br>TsNavBar → TsIconButton, TsPressable, TsRing, TsStatusDot<br>TsPlaceFloat → TsChevron, TsDivider, TsIconButton, TsMark, TsRing, TsStatusDot |
| DemoV12Parts | 0 | TsGlassSource<br>TsIconButton → TsRing, TsStatusDot<br>TsVolume<br>TsRoughFrame<br>TsGlint<br>TsPanel → TsChevron, TsIconButton, TsOpenRow, TsRing, TsStatusDot<br>TsAnimatedIcon<br>TsDemoArc<br>TsShowFrame → TsIconButton, TsRing, TsStatusDot |
| DemoV12SubRow | 0 | TsGlassSource<br>TsVolume<br>TsRoughFrame<br>TsGlint<br>TsIconButton → TsRing, TsStatusDot<br>TsDivider<br>TsPressable → TsRing, TsStatusDot<br>TsChevron → TsIconButton, TsRing, TsStatusDot |
