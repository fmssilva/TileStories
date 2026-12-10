# U-DC packets · Visit a place (card + Guide at the place) · shared part
Read this first, then your block's packet, end to end. Master plan (order, gates, trace): `../U-DC_visitar_um_lugar_plano.md`. Law: `proj_guides/_4.2_TileStories_Lab/design_review/decisions/detail-card.md` (the verbatim lines are copied into each packet). Design: `design_review/dc3_visitar_lugar.html` sections DC7 › DC6 › DC5 › DC4 (top of the page) + `design_review/dc3/`.

## 1. Standing rules (every packet)
- Worker packet `proj_guides/__AI_worker.md` §0-§7; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`; + `editor-rows` when the packet has Editor rows. `python tools/ctx.py <Domain> --focus <folder>` at STEP 1.
- Order inside a block: base inventory → IDs ticked → duplication audit → plan gate (back to the Architect) → on the go: engine (data, pure rules + EditMode tests, Editor rows) → skin (views) → visual walk (prints, judged) → the block's tests → report. No test run before the walk is good.
- **Look source** for any skin: the LY2 confirmation prints the developer validated, when they exist (Premium/Playful × light/dark × phone/tablet × portrait/landscape); until then the DC3 images the packet names. Never invent a look.
- **The reference is the approved mockup, never the Lab** (developer, 10 Dec): where the Lab differs from the decided mockup (e.g. the Guide button, the Sub-row), the mockup wins. New tokens are Unity-ahead tokens with their DC ID (`ThemeTableImport.UnityAdds` + `design_review/unity_ahead_tokens.md`); no Lab work to make a parity test pass.
- Tests = exactly the packet's list. CORE/FULL forbidden. EditMode filter: `test_names: ["TileStories.Editor.Tests.<Fixture>", ...]` (EditMode namespace); PlayMode: `test_names: ["TileStories.Tests.<Fixture>", ...]`. JSON arrays. Watcher on the Editor log, never `get_test_job` polling; copy `TestResults.xml` to the scratchpad after each run.
- Unity: one owner, one job; `EditorAutomation.Preflight()` before runs; ≥ 1.5 GB available; heavy lock `%TEMP%/ts_heavy.lock` around runs and captures; never chain TestRunnerApi; Unity open > 12 h → restart first. API you have not used before → `unity_reflect` (search → get_type → get_member) before writing it.
- Git: none (the Architect commits). End: LivingRoom scene open.
- Data layers: F framework (code constants) · A app (`Apps/LivingRoom/Data/app/*.json`, `guide.json`) · P place/media (`places/<id>.json`, `media/<record id>.json`) · V visitor (session, never saved unless said). A registered family whose file is absent on disk (LivingRoom has no `guide.json`, `app/design.json`, `world.json` today) reads as its defaults; the first save writes it.
- A new `guide.json` group (a new top-level field of `GuideDocument`) must also be listed in `Wall/Runtime/WallData/WallDataFileMap.cs` (`new WallDataNodeFile("guide.json", "guide", G("voice"), …)`), or it is never read or saved.
- A new `app/design.json` option goes into `AppComponentPicks` (`Services/Runtime/Data/AppDesignSettings.cs`) unless the packet says another record.
- Editor index: `TileStories/Assets/Framework/PoiEditor/EditorIndex.json` is the Architect's; the packet's "Index change" lines are applied by the Architect at the go (or by you when the go says so), mirrored in `proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md` through `proj_guides/_6.1_Editor_Index/render_index.py`. A row on an index part needs `field` + `cell` + `options|range|source` and no drawer code (`EditorRowBindingTests` stays green).

## 2. Names map (one owner each; every packet uses these names)
| Name | Kind | Path (Framework/…) | Assembly | Block |
|---|---|---|---|---|
| `TsLight` | App tab light: owner of the RimSweep + SectionGlass materials; Live layer | `Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs` | Services.Ui | U-DC13 |
| `LiveStateRule`, `GuideMood`, `LiveLook` | pure: guide mood → comet count, period, stop angle, width, lights | `Services/Runtime/Ui/Components/Surfaces/Light/LiveStateRule.cs` | Services.Ui | U-DC13 |
| `TsComet`, `CometRule` | App tab effect «Comet» (1.2.5): one look (head + fading tail) for rim, trail, read-along tail | `Services/Runtime/Ui/Effects/Comet/` | Services.Ui | U-DC13 |
| `TsReadAlong`, `ReadAlongBandRule` | App tab read-along painter + pure bands | `Services/Runtime/Ui/Components/Type/` | Services.Ui | U-DC14 |
| `ReadAlongPlaceRule` | pure: where the reading lights (block › captions; bubble only in chat) | `Guide/Runtime/Rules/Voice/ReadAlongPlaceRule.cs` | Guide | U-DC14 |
| `ShowTarget`, `ShowNode`, `Reach`, `ReachStep`, `ShowTargetRegistry` | the address of anything showable + the one registry | `Services/Runtime/Ui/Show/` | Services.Ui | U-DC15 |
| `TsShowFrame`, `ShowFrameRule` | App tab «Show frame» (camera corners) + pure shape/zoom | `Services/Runtime/Ui/Components/Show/` | Services.Ui | U-DC15 |
| `CardShowTargets` | Card's resolver (`poi: s: b: m: d:`) | `Card/Runtime/Show/CardShowTargets.cs` | Card | U-DC15 |
| `AppShowTargets` | the app's one registry, built at boot like `AppActions` | `AppShell/Runtime/AppShowTargets.cs` | AppShell | U-DC15 |
| `MediaRegion`, `MediaRecord` | author's named details of a picture (schema owner: Media) | `Media/Runtime/Data/MediaRecords.cs` | TileStories.Data (asmref) | U-DC16 |
| `GuideCue` | `tour.steps[].cues[] {at, target}` | `Guide/Runtime/Data/GuideScript.cs` | TileStories.Data | U-DC16 |
| `ShowPathRule` | pure: path → visible steps | `Guide/Runtime/Rules/Show/ShowPathRule.cs` | Guide | U-DC17 |
| `GuideShowDirector` | plays the steps with the hand, then the frame | `Guide/Runtime/Show/GuideShowDirector.cs` | Guide | U-DC17 |
| `TsDemoHand`, `DemoHandRule` | App tab «Demo hand» | `Services/Runtime/Ui/Components/Show/` | Services.Ui | U-DC17 |
| `MascotPresence` | pure: where the one Azu is | `Guide/Runtime/Mascot/MascotPresence.cs` | Guide | U-DC18 |
| `TsAvatarButton.Out` (flag, DC-250) | Avatar button's empty slot ✦ | `Services/Runtime/Ui/Components/Buttons/` | Services.Ui | U-DC18 |
| `MascotContract`, `MascotPose` | pure: the fixed pose list, fallbacks | `Guide/Runtime/Mascot/MascotContract.cs` | Guide | U-DC19 |
| `AzuPlacement`, `DropHomeRule` | pure: where Azu stops; 2 cm drop | `Guide/Runtime/Mascot/` | Guide | U-DC20 |
| `MascotFigureView` (extended) | poses, drag | `Guide/Runtime/Mascot/Screen/MascotFigureView.cs` | Guide | U-DC19/20 |
| `VoiceLevelRule` | pure: clip RMS → voice level 0..1 (DC-108) | `Services/Runtime/Rules/Voice/VoiceLevelRule.cs` | Services | U-DC13 |
| `RegionDrawer`, `RegionPicker` | POI Editor controls: draw / pick a named region | `PoiEditor/Editor/Places/` | Editor | U-DC16 |
| `AvatarSlots` | the Avatar buttons by slot (panel, float, bar, mini) so the Card's join without the Guide | `Services/Runtime/Ui/Components/Buttons/AvatarSlots.cs` | Services.Ui | U-DC18 |
| `MascotJumpView` | the jump between places + the comet trail | `Guide/Runtime/Mascot/Screen/MascotJumpView.cs` | Guide | U-DC18 |
| `MascotAnimator` | 3D: base controller + `AnimatorOverrideController` per mascot | `Guide/Runtime/Mascot/MascotAnimator.cs` | Guide | U-DC19 |
| `AzuOnCardView` | Playful out/sit/stand/drag on the card | `Guide/Runtime/Mascot/Screen/AzuOnCardView.cs` | Guide | U-DC20 |
| `ChosenPlaceGuide` | the chosen place at Half: corners or the edge guide | `Wall/Runtime/World/ChosenPlaceGuide.cs` | Wall | U-DC11 |
| `AzuWorldView` | Azu's figure on the wall's plane | `Wall/Runtime/World/AzuWorldView.cs` | Wall | U-DC21 |
| `WallShowTargets`, `WorldShowFrameRule` | Wall's resolver (`w:`) + projected corners | `Wall/Runtime/Show/`, `Wall/Runtime/Rules/World/` | Wall | U-DC11 |
| `AzuWorldSpot` | Azu as the world container's client 4 | `Wall/Runtime/Rules/World/AzuWorldSpot.cs` | Wall | U-DC21 |
- Dependency arrows (asmdefs, checked): Services.Ui ← Wall ← Card; Services.Ui ← Wall ← Guide; AppShell sees all. **Guide never references Card** and Card never references Guide: they meet through `ShowTargetRegistry`/`ActionRegistry` (Services.Ui) and the AppShell composition root.

## 3. The address (one example traced through every block)
`poi:paco/s:media/b:b_gal/m:2/d:torreao` = the Ribeira Palace › Media section › the gallery block › its 3rd picture › the named detail «tower».
- U-DC15: `ShowTarget.Parse` → 5 segments; `CardShowTargets` resolves each to a `ShowNode` (name «Tower», live rect, `Reach`: card `sheet_stop` Half · section `bar_item` · block `scroll` · media `link` · detail `none`); `TsShowFrame` puts the corners on the detail (small → zoom by one factor).
- U-DC16: `d:torreao` is the `regions[]` entry `{id:"torreao", name:{en:"the tower", pt:"o torreão"}, rect:[0,.2,.25,.42]}` of the picture's media record; a step cue `{at:"tower", target:"poi:paco/s:media/b:b_gal/m:2/d:torreao"}` fires it.
- U-DC17: from «card at Half, About in view», `ShowPathRule` gives `bar_item(Media) → scroll(b_gal) → link(m:2) → frame` (4 > 3 → first + last + a fade labelled «Media › Gallery»); `GuideShowDirector` plays them with `TsDemoHand`.
- U-DC20: Playful: `AzuPlacement` sits Azu on the picture's top edge nearest the tower, never over the corners. U-DC11: `w:<marker>` resolves on the wall, `reach` `world_move`.

## Nav bar (LY2-15, dev 10 dez)
- The card's nav bar is the one Unity already has (it deforms around the selected item, the item rises). Never restyle it from a mockup; only the AI/Guide item changes (DC-118, DC-192).

## LY2 notes (validated 10 dez, `decisions/layouts.md`; look source = LY2 prints + LY2b section once published)
- Every skin block compares its prints with the LY2 prints, screen by screen and look by look (LY2-09); LY2-15 nav bar note above.
