# U-KIT-LAYERS W4c, slice «ink» (button ink on its face, error, downloading, Premium chosen, EN/PT)
Code only (no Unity, no compile, no commit). kit_lint: no new problem (its 2 open lines are V8SweepPrintsTests, not this slice); token_lint 0.
Paths are under `TileStories/Assets/Framework/Services/Runtime/Ui/`.

## Changes (file:line, before → after, finding)
| # | File:line | Before → after | Finding |
|---|---|---|---|
| 1 | `Components/Messages/Messages.uss:22-24` | The system notice's two acts (glass/tonal) kept the look's own `--ts-ink`, but inside the inverse plate they paint their effect only (TsVolume.OnGlass), so the face you see is the plate → the acts take the plate's ink `--ts-system-ink` (words + icon); Playful hand line `--ts-system-ink-2` (same pattern as the tone-system outline). | walk-demo1 #2, walk-demo2 #2 (demomessages / demov12alerts PD, YD, PL/YL «Not now») |
| 2 | `Components/Surfaces/TsSurface.cs:50-54` | New hue `PositiveHue = "positive"` → face `--ts-positive` (was: the positive act used `OkHue` = `--ts-system-ok`, the notice palette, which is light in the light looks and dark in the dark ones) | walk-app #14, walk-demo1 «Yes, I agree», walk-demo2 guardian |
| 3 | `Components/Surfaces/Surfaces.uss:50-51, 65` | `.ts-surf--chosen.ts-surf--hue-positive` face `--ts-positive`, words and icon `--ts-on-positive` (the Lab's decided pair, 4.5:1 in every look, ServicesConsentTests.PositiveRole) | same |
| 4 | `Components/Buttons/TsButton.cs:139` | `kind == "positive" ? TsSurface.OkHue` → `TsSurface.PositiveHue` | same |
| 5 | `Components/Fields/TsField.cs:74` | error line icon `TsIcons.Info` (Nav family → Playful olive fill) → `TsIcons.Error` (by function; its mood mark in the error colour) | walk-demo2 demo_fields YL/YD |
| 6 | `Components/Fields/Fields.uss:77` | Playful error: `--hand-ink: danger` only (not drawn, so no ring) → also `--hand-ring: var(--ts-danger)` (the same channel the focus ring uses, which shows) | same |
| 7 | `Packs/DownloadsView.cs:21-22, 41-42, 65-67` + `Packs/Packs.uss:18-20` | «Downloading… 40 %» was words only → the kit's `TsProgress("bar")` as it is, under the row, shown while Loading or Paused, value = `pack.Got`; gap `--ts-space-2` | walk-demo2 demo_downloads «no progress bar» |
| 8 | `Components/Controls/TsSegmented.cs:137, 154-166` | Fit «free» only when the parent is a row → `Hugged()`: also when its parent is a content-sized slot inside a row (top bar trail). The entry EN/PT seg sat in such a slot, measured ~0 wide and fell into the list mode (one letter per line, «EP/NT») → it now keeps its words (KeepWords: min width per code + ✓) | walk-app #3c/#9, walk-demo1 assent/consent, walk-demo2 #3 |
| 9 | `Components/Surfaces/TsSurface.cs:89-101` (`Solid`, `SolidClass`; `Bare` clears it), `Components/Surfaces/TsVolume.cs:32, 91-98, 119, 226` (`Solid`: face = `--ts-surf-glass-solid`, never OnGlass/PaintsGlass), `Components/Controls/TsSegmented.cs:99` | Premium chosen key (pick `raised n2`, a glass face) inside the sunk well was drawn as the effect only since W3's nested-glass rule → no face, «black on black / cream on cream». It is now the decided opaque glass key (`_app-tab.md:124` «Vidro opaco», 21 Dec «escolhido = cor cheia»). Playful's chosen key (accent tone) is unchanged. | walk-demo1 controls PD/PL, walk-demo2 #24, walk-demo3 tplar/tplform/taplooks, walk-app #15 |

## Not fixed here (owner / why), screens
- **PD pale gear disc** (`app_world_home/ontap/arstatus_premium_dark`): not ink. The demo's identical home row (`demo_demov12homebar_premium_dark`) is right; only the app gear, the disc the walk tapped to open Settings, is pale with a pale icon, in PD only. That fits a press look left on (Premium press = `--ts-press-opacity` on the disc over a bright wall; Playful press = translate, so YD is fine). Owner: press effect (`UiEffects.Press` / effect driver, or the capture's tap). Check `main-top-settings` for `ts--pressed` / leftover opacity in PD, then re-shoot. The chosen Media disc in the PD nav bar reads right (cream accent + dark on-accent icon).
- **PD/PL switch off track barely seen** (`demo_tplform` PD): same W3 cause as #9 (track and knob paint their effect only inside a panel), but the opaque glass is decided only for the media stage and the segmented key → needs his decision, or the «chrome over content» sheet.
- **YD «Yes» on the light-blue CTA** (walk-demo2 line 36): already dark on light blue in `demo_demosurface_playful_dark`. No defect.
- **Downloads «Remove» PD reads white**: it is the text act in PD's cream accent (decided accent). No change. Download/Try again use the tonal act, offer Download the main act: that is the Lab's pack row (`packs.js:64`), not a defect.
- **Offline banner on demolevel3**: layout slice (its status line, 22:51).

## For W4 (shared files / tests / prints, not edited by this slice)
- GlassSeenSceneTests / OneSurfaceSweep: the Premium segmented chosen key is now opaque (`--ts-surf-glass-solid`), the decided exception. Allow it there (class `ts-surf--solid`).
- kit.md regen (`kit_catalog.py`): new public `TsSurface.Solid`, `TsSurface.PositiveHue`, `TsVolume.Solid`, `DownloadsView.Progress`.
- Tests to run: ServicesConsentTests, ConsentViewTests, PageFrameTests (positive), TsNoticeTests, PackPanelSceneTests, segmented/entry tests (ChooseView, EntryPage), the field demo.
- Prints, 4 looks: demomessages + demov12alerts (act ink), consent + guardian + demosub1 «positive», demo_fields error, demo_downloads «Downloading 40 %» and «Paused», entry hello/choose/consent EN/PT, controls + v12controls + tplar/tplform/taplooks (Premium chosen key, PD and PL).
