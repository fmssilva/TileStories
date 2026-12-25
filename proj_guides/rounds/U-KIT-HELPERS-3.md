# U-KIT-HELPERS-3 · app-tab · celebrations (snap in place · game goal) + the Azu trail through the one helper owner
Size: M
Stage: plan
Base: c47f0da7a
Paths: TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/app-tab/*; proj_guides/domains/world-container/_world-container.md; tools/kit_lint.py; tools/kit_lint.baseline; tools/token_lint.baseline; TestEvidence/rounds/U-KIT-HELPERS-3/*
Model: Opus, medium

Goal: a piece snapping into its place gets the decided «wow but cheap» celebration (rim of light + wave + sparks/stars + small ✓; soft on re-snaps, none on Found), and a game goal gets the glass panel + 3 stars popping 1-2-3 + slow rays + gold CTA (Medal form for «route complete»); the developer picks the forms in 1.2.7 Celebration. The Azu trail is drawn by the one helper owner.
Replaces: today's snap party (seal + sparks / H10B confetti) and any own celebration drawing in clients: migrated to the owner; `AzuWorldView`'s own TsComet: through `Helpers.Show(Trail)`.
Out: helper looks closed in HELPERS-1/2 (arrows, figure, edge run); the snap rules (when a party plays: 8a — full first snap, soft re-snap, none on Found); games logic (stars come from the game).
Look: `TestEvidence/rounds/U-KIT-HELPERS/study2.md` §5 (rec. A for Snap and Goal, cost table) + `helpers2.html` / `captures2/` celebration panels; `_app-tab.md` line «U-KIT-HELPERS ✓ estudo» (his 24 Dez choices: 18 rec. accepted); gold exception: `_app-tab.md` «Dourado só em três sítios» (snap celebration in Premium, extended to the goal panel, study2 Q12).

## Pack
- Decisions in force: study2 Q10 Snap = A (settle 1.03→1, gold glow behind, a light runs once round the edge 0.6 s, a wave on the wall, then 10 sparks Premium / 8 stars Playful + small ✓ in the corner, 1.2 s, light haptic); Q11 Goal = A (kit glass panel + 3 stars 1-2-3 with sparks + slow rays + gold CTA), Medal (B) = «route complete»; Q12 gold on the goal panel = yes; Q13 1.2.7 Celebration editable: Snap (Rim · Seal · Burst · Off), Goal (Stars · Medal · Confetti); Q18 budget ≤ 4 draw calls, ≤ 40 particles, no full-screen flash, no post-processing (Helpers family rule); same shape in both looks, Premium gold + slow sparks, Playful jelly + stars + bounce; 8a: soft celebration on re-snaps, none when pieces come back after Found.
- Owners: `Helpers.Celebrate(kind, target)` → kit `CelebrateEffect` (forms Rim, Stars, Medal; Seal/Burst/Confetti kept as options) · `ConfettiRule` · new kit part `TsStars` (0-3) — the only new part, decided · `Helpers.Show(Trail)` for the Azu trail · Editor 1.2.7 › Celebration · data `app/helpers.json › celebrate{snap, goal}`; games give `stars` · settings `motion.reduce` (Reduced = still glow + ✓ / still stars) and the sound/haptic cue keys through `UiCueService`.
- Restrictions: tokens only; motion through the motion door; sound/haptic through the kit cue; a guard: no client draws its own celebration or trail (planted case); measure cost (draw calls, particles) per form in the Editor.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Snap Rim (first + soft re-snap) and Goal Stars 0-3 + Medal in 4 looks, frames at key moments; Azu trail via the owner | img: TestEvidence/rounds/U-KIT-HELPERS-3/celebrate.jpg | looked at, matches captures2 | open |
| 2 | code | Helpers.Celebrate is the one owner; snap: full first, soft re-snap, none on Found; goal stars from the game; Reduced = still forms | test: CelebrateSceneTests | green | open |
| 3 | code | guard: no client draws a celebration or trail by itself (planted case red) | test: HelpersOwnerTests | green | open |
| 4 | design | budget per form ≤ 4 draw calls, ≤ 40 particles, no full-screen flash | file: TestEvidence/rounds/U-KIT-HELPERS-3/cost.txt | within budget | open |
| 5 | editor | 1.2.7 Celebration editable: Snap (Rim · Seal · Burst · Off), Goal (Stars · Medal · Confetti), ▶ per form | test: ComponentsEditorNodeTests | green | open |
| 6 | data | `app/helpers.json › celebrate{snap, goal}` read with defaults Rim / Stars | test: CelebrateSceneTests | green | open |
| 7 | settings | motion.reduce → still forms; sound/haptic off → silent | test: CelebrateSceneTests | green | open |
| 8 | navigation | n/a: an effect, no page | n/a: no path entry | — | open |
