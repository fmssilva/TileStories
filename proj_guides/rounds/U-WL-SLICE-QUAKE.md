# U-WL-SLICE-QUAKE · M · wall life · the 16 s quake beat end to end, on the tablet by 5 Jan (v8.1 round 5)
Size: M
Stage: plan (M waits for the plan go)
Base: da7c44bb9
Paths: TileStories/Assets/Framework/Wall/Runtime/WallLife/**; TileStories/Assets/Framework/Wall/Runtime/Rules/WallLife/*; TileStories/Assets/Framework/Wall/Runtime/Rules/World/WorldDepth.cs; TileStories/Assets/Framework/Wall/Editor/WallLifeDocumentRules.cs; TileStories/Assets/Framework/Wall/Dev/WallLifeKit/*; TileStories/Assets/Framework/Wall/Tests/**; TileStories/Assets/Framework/Services/Editor/Design/WallLifeKitRows.cs; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss; TileStories/Assets/Framework/PoiEditor/EditorIndex.json (1.2.7 row, 3.1.5 / 6.3 Timeline lines); TileStories/Assets/Apps/Panorama/Content/Media/wall/quake/*; proj_guides/domains/app-tab/valores.md (the new life tokens); proj_guides/rounds/U-WL-SLICE-QUAKE*; TestEvidence/rounds/U-WL-SLICE-QUAKE/*

**Target look: BF-2 c by default** (`proj_guides/domains/wall-life/study/img/bf/bf2_c.jpg`, on the contact sheet `bf/contact.jpg`): cracks running along the joints then through the glaze, two church fires with lit-from-below smoke, a smoke column rising above the frame top, embers, dark shard holes, river and boats untouched. The developer has not picked BF-2 yet: if he picks another take before the build starts, that take replaces c in row 1 and nothing else changes.

What: the quake act of U-WL-QUAKE-1 (0-16 s) on the Panorama wall, then once on the tablet, built only as far as this beat needs. The general players and components (U-WL-ELEMENTS, U-WL-COMPONENTS) are generalised from it afterwards.
- On the wall (one `moments[]` entry «Quake (slice)», `{show, at_s, for_s}` read by the director; no Timeline): twin cracks along the joints (mask H2c), shards from the copy with the dark hole and contact shadow, the Carmo roof falling (clip `hero/H2/roofline_fall.glb`), one fire/smoke flipbook at 2 depths on the wall plus one smoke column in `breakout`, dust in an amber shaft, `quake_rumble` sound, one haptic pattern.
- Players, only these three: flipbook (atlas on cards with `depth_cm[]`), clip (glTF), haptic (pattern from a token through `UiCueService.Haptics`, `HapticKind.Rumble` exists; Reduced = 1 pulse).
- Tokens (only home of each value, `valores.md` + theme asset): elevation `on-wall` (≤ 12 cm) and `breakout` (~80 cm up, ~30 cm out; cinematic only), haptic `quake-rumble`. No look argument on any use.
- From U-WL-DOCS-2: the validator warns on a use with no `when`; the index lines that name Timeline (`WallMoment (Timeline)`, `unityTool: Timeline` on the scene's acts) and «Portal · Before 1755» go.
- Art: the round reads the slice's pieces from U-WL-ART-1755 (it makes them first) placed in `Apps/Panorama/Content/Media/wall/quake/`; if a piece is late, its twin plays (smoke = code spheres) and the row says so.
- If the tablet peak is over budget, smoke drops to 1 layer and the number is written before U-WL-ELEMENTS starts.
Why: `_wall-life.md` v8.1 round 5 (critic_v8 §1: the biggest risk first, seen moving on the tablet before 5 Jan).

| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | the slice's peak frame next to BF-2 c (Unity · BF · v4/e9_sismo_premium), Premium light | img: TestEvidence/rounds/U-WL-SLICE-QUAKE/slice_vs_bf2.jpg | cracks on joints, dark holes, smoke above the frame, no flat paint | |
| 2 | code | the validator warns on a use with no `when`; `always` = empty list passes | test: WallLifeDocumentRulesTests | all pass | |
| 3 | editor | 1.2.7 › Animations › «Quake (slice)» ▶ plays it; no index line names Timeline | img: TestEvidence/rounds/U-WL-SLICE-QUAKE/editor_127_quake.jpg | row + ▶ shown | |
| 4 | code | flipbook, clip and haptic players; the two elevation numbers read from tokens; the moment plays in order | test: WallLifeSliceTests | all pass | |
| 5 | data | the fixture's moment and uses validate with 0 errors; no look field in any use | test: WallLifeKitEntryTests | all pass | |
| 6 | settings | `sound.vibration` off = no haptic; `sound.haptic_strength` scales it; `motion.reduce` = the 3 Calm frames, 1 pulse | test: WallLifeSliceSettingsTests | all pass | |
| 7 | navigation | no change of this kind | n/a: played from 1.2.7 ▶ only; the visitor path is U-WL-PLAY | - | |
| 8 | time | the slice's uses carry `when` 1 Nov 1755 (9h40) and stay silent at other clock years | test: WallLifeSliceTimeTests | all pass | |
| 9 | design | Calm + Reduced prints, and Playful light | img: TestEvidence/rounds/U-WL-SLICE-QUAKE/slice_calm.jpg, TestEvidence/rounds/U-WL-SLICE-QUAKE/slice_playful.jpg | 3 still frames; Playful: clouds and shake marks, no onomatopoeia | |
| 10 | design | the 16 s clip | file: TestEvidence/rounds/U-WL-SLICE-QUAKE/slice.webp | 16 s, loops clean | |
| 11 | code | on the tablet (Stage build, alone): GPU ms at the peak, haptic felt, wall lock kept | file: TestEvidence/rounds/U-WL-SLICE-QUAKE/tablet.txt | ≤ 6 ms GPU for all wall life, or the 1-layer fallback written | |

Needs the developer: the tablet connected for row 11 (≤ 5 Jan); his BF-2 pick if it is not c.
Not in this round: water and fire acts (U-WL-QUAKE-1), the other players (U-WL-ELEMENTS), components (U-WL-COMPONENTS), seats «above»/«under» as general seats (U-WL-STAGE).
