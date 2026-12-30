# U-KIT-GLASS-SEEN · plan sheet (M) · waiting for the go

Nodes read: context.md (L0, the rules, L1 TestKit, kit card, app-tab rules, L2 Ui code, ed:1.2.2 rows, kit L1); kit:TsVolume, kit:TsSurface; `VolumeRule.cs`, `TsVolume.cs`, `TsGlassSource.cs`, `GlassBlur.shader` pass 3, `GlassRows.cs`, `Surfaces.uss`, `PanelSettings.asset`, valores.md glass rows; audit §1 + audit-01.jpg; _detail-card.md R8/R8b lines 327-333; mockups dc-02, dc-13, dc-15, card_wash_paper_1to1.jpg.
Owners missing from the pack: none. One owner the pack does not name: `Services/Runtime/Ui/Shared/PanelSettings.asset` (how the whole UI panel blends). It is inside Paths.

## What I found (beyond the audit)
1. **Glass face over the picture, blur 0** (`TsVolume.cs:332-336`): `PaintsGlass` needs a blurred copy. At blur 0 `TsGlassSource.Render` keeps no copy (l.150-151), so the face draws `_face` raw. Unity then blends it in linear light. The glass shader's face pass (`GlassBlur.shader` pass 3) already blends in gamma, the browser's way, per pixel. It is never used at blur 0.
2. **Glass face with no picture behind:** it also draws `_face` raw, with no `Seen`.
3. **A second road the audit did not name:** glass and paper painted as a plain USS `background-color` never pass through `TsVolume`. That is about 40 sites:
   - in the kit (Paths): 19 in `Surfaces.uss`, 4 in `Page.uss`, 2 in `Buttons.uss`, 2 in `Messages.uss`, plus `Media.uss`, `Materials.uss`, `Type.uss`, `Path.uss`;
   - in domains (outside Paths): Onboarding ×3, `WallPanel.uss`, `TimeControl.uss`.
   
   The paper (`.ts-sheet__paper`, `.ts-surface--sheet`) is on this road. That is why R8 had to go opaque: no fix inside `TsVolume` reaches it.
4. **Three places each work out the colour space on their own:** `TsVolume`, `TsGlint`, `TsGlassSource` (plus `TsMaskedImage` and `Card/PictureLuminance`). All read `QualitySettings.activeColorSpace`.
5. **Two capture paths:** 82 test files call `ScreenCapture` directly, and 13 sites use supersize `(2)` (St1, CardFlow, OnTap ×2, AzuWorld ×2, MediaGallery, MediaTimeline, MediaBestOf, ArScreen, ChosenPlaceGuide, CardTimelinePrints, SkinPrintWalk). TestKit has no print helper.

## Options for the fix (WHERE x HOW)
| | A. Fix it in TsVolume (the audit's fix) | B. The panel blends like the browser (recommended, after a spike) | C. A first, B later |
|---|---|---|---|
| What changes | blur 0 → the face pass over the sharp copy; no picture → `Seen(_face, Under())`; the paper and every translucent USS glass background move onto a `TsVolume` sheet face (about 30 kit sites, 5 domain sites outside Paths) | `PanelSettings.asset forceGammaRendering = 1` (the field exists in 6.3; I checked it with reflect); one predicate `UiBlend.Linear(panel)` replaces the 5 colour-space reads, so `Seen`, `OverGround`, the Gaussian ground and `_Face2` turn into no-ops; the code that only served linear blending is deleted | A now; B as a spike row |
| Reaches | `TsVolume` faces, plus whatever is moved over | every pixel of the panel: glass, paper, USS backgrounds, text edges, pictures | as A |
| Risk | many files, domains outside Paths, and a guard needed against new USS glass | Unity docs do not say what this costs on Android (maybe an extra full-screen buffer, which hurts fill rate), whether it covers `WorldPanelSettings` (wall panel), or whether the sharp-copy and blur RTs (ARGB32 linear) come out too dark | two passes over the same code |
| Code | +~150 lines, +~35 USS edits | −~60 lines, 1 asset field | most |

**Recommendation: B, gated by a 30-minute spike in step 1.**
- Turn the field on, then take a 1x print plus a 2x print of home rest and of card About, in 4 looks.
- Read the measured glass alpha, the frame time and the RT count.
- Check that photos are not darker or lighter than before. Card media and the wall picture must stay the same within ±3.
- If any of these fail, fall back to A without asking. I report that in the progress line.
- The device cost is the one thing this round cannot prove, because there is no device build in it. It goes in the report as "not verified on device", with a row on the next device session.

## Steps (owner per step)
1. **Spike B, then build B (or A).**
   - Design and code owners: `PanelSettings.asset` and a new `Ui/Shared/UiBlend.cs`; `exists:` the colour-space reads in `TsVolume`, `TsGlint`, `TsGlassSource` and `TsMaskedImage` move to it.
   - `Card/PictureLuminance.cs` is outside Paths. It gets a question or one report line.
   - Under A: blur 0 in `TsGlassSource` keeps the sharp copy as the "faced" ground.
   - Clean whole: `TsVolume.cs`, `VolumeRule.cs`, `TsGlassSource.cs`.
2. **One 1x print path.**
   - New `TestKit/PlayMode/ScreenPrint.cs`, with `ScreenPrint.Take()` at 1x (none found: "screen print", "capture helper", and a grep for `CaptureScreenshot` in TestKit).
   - New guard `kit_lint` §23: `ScreenCapture.` outside `ScreenPrint` is red. The baseline holds the existing files and only shrinks. Test in `tools/tests/test_kit_lint.py`.
   - I move the 13 supersize sites and V8Sweep. The other ~68 files stay in the baseline, with this round named as the one that adds them.
   - Each moved file is cleaned whole: header comment, no comments in the code, out of the baselines.
3. **Seen = token, measured on the real app.**
   - EditMode, `VolumeRuleTests`: the blend math. Under B, `Seen` is the identity when the panel blends in gamma. Under A, gamma vs linear gives seen within 0.05.
   - PlayMode, new `AppShell/Tests/PlayMode/GlassSeenSceneTests.cs` on the LivingRoom scene, in 4 looks, at 1x:
     - targets: search bar, nav bar, card paper (About), dock;
     - each face is printed, then printed again with the face hidden, on the same wall pixels;
     - seen α = (shown − wall)/(face − wall) per channel, read on 3 patches away from icons and text; it must be within 0.05 of the token;
     - one 2x print of the same state must match the 1x print within ±3.
   - It writes `glass_seen.json`, which the Editor row reads.
4. **Editor 1.2.2 glass rows** (`GlassRows.cs` plus the row for `--ts-surf-glass-a`). They show "seen 0.87 · 29 Dec" from the last `glass_seen.json`, in red when it is off by more than 0.05. Proved by `EditorIndexTests` and the editor-rows skill (a read-only text, no popup).
5. **Paper option sheet** (no token change).
   - A demo row on the App tab `Pages` demo, plus the real card About, for Premium light and dark.
   - Paper and bar shown opaque (today) | 0.97 | the dc-13 look.
   - The dc-13 alpha is measured from the mockup over its picture, about 0.85 by eye. The sheet prints its measured value.
   - The value is set through the theme's runtime override in the print fixture, never written to the asset.
   - Output: `TestEvidence/rounds/U-KIT-GLASS-SEEN/paper_options.jpg`.
6. **Prints.** `glass_seen.jpg`: before/after at 1x, 4 looks.
   - States: home with markers, home rest, On tap, card Full and Half (About, Stories), dock open.
   - Each shown beside its demo row.
   - Before = Base 3bc8340b3 prints taken now, before the change.
7. **Closing checks.** Run `kit_catalog.py` (the TsVolume/TsGlassSource rows), compile, the lints, and `round_check`. Tests: `VolumeRuleTests`, `GlassSeenSceneTests`, `EditorIndexTests`, the fixtures of the moved print files, and `OneGlassCensus` / `GlassRoleGuard` because glass code changed.

## Acceptance (proposed additions)
| # | Dimension | Acceptance | Proof |
|---|---|---|---|
| 1 | design | as the round file; + paper option sheet | img: glass_seen.jpg; img: paper_options.jpg |
| 2a | code | blend rule: the seen value equals the token, by math | test: VolumeRuleTests |
| 2b | code | real-app seen α within 0.05 of the token, 4 looks, 1x = 2x ±3 | test: GlassSeenSceneTests |
| 2c | code | one print path: no `ScreenCapture.` outside `ScreenPrint`, apart from the baseline | script: kit_lint §23 |
| 3/5/6 | nav/data/settings | n/a, as written | |
| 4 | editor | as written | test: EditorIndexTests |

## Questions (taking the recommendation unless told otherwise)
1. B over A, with the spike as the judge? Recommendation: yes.
2. Should the ~68 print files that do not supersize move to `ScreenPrint` in this round, or stay in the baseline? Recommendation: baseline; they already print at 1x.
3. Under A, the 5 domain USS sites outside Paths: is a follow-up round enough? Recommendation: yes. Under B they need nothing.
4. `Card/PictureLuminance.cs` reads the colour space and is outside Paths. Recommendation: under B, one line to the Card lead.
