# U-KIT-HELPERS-3 · app-tab · celebrations (snap in place · game goal) + the Azu trail through the one helper owner
Size: M
Stage: plan
Base: c47f0da7a
Paths: TileStories/Assets/Framework/AppShell/Runtime/AppDesignHost.cs; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/app-tab/*; proj_guides/domains/world-container/_world-container.md; tools/kit_lint.py; tools/kit_lint.baseline; tools/token_lint.baseline; TestEvidence/rounds/U-KIT-HELPERS-3/*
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

## Plan (worker, 25 Dez)
Read: this file, `__AI_worker.md`, `context.md` (fresh, `ctx.py --verify` green), study2 §5/§8/§9/§10, `captures2/cele_light.png`, `cele_light_t600.png`, `cele_dark.png`, `_app-tab.md` l.39 + l.84, `_world-container.md` §19 SnapAidRule (l.281-283, 415, 501, 523), kit.md (TsComet, TsNotice, Labels by opt-in). Tree compiles (`compile.py`: 0 errors, 25 projects); Unity MCP answers. Owners missing from the pack: `AppShell/Runtime/AppDesignHost.cs` (applies app/helpers.json, outside Paths) → Q1.

### Today (file:line)
- One owner exists for screen/world helpers: `Services/Runtime/Ui/Components/Helpers/Helpers.cs:159-191` (`Show`; `Trail` → `new TsComet()` l.178). No `Celebrate` door.
- Snap party: `WorldPiece.cs:712` (`SnapAidRule.Party`, l.118-119 of `SnapAidRule.cs`: Full first / Soft later and on Back / None on Found and Reset) → `WorldPiece.cs:724-729` → `PlacingAidsView.cs:126-143`: Full = `UiEffects.Play(_party, EffectRoles.Celebrate)` on a screen rect; Soft = `UiEffects.Attention(Frame)` + `UiCueService.Haptic`. The client picks the effect itself.
- `UiEffects.cs:40` routes the Celebrate family to `CelebrateEffect.Play` (`Ui/Effects/Celebrate/CelebrateEffect.cs:17-29`): forms gold_seal (stroke + TsHalo + sheen + 10 sparks + «In place» chip, l.65-83, 140-158) and confetti_pop (34 confetti + «Yes!» stamp). Pick per style in the theme (`EffectLibraryDefaults.cs:97-98, 136, 145`; `Theme.default.asset:16538, 22304`). Maths: `Rules/Effects/ConfettiRule.cs` (pure, seeded).
- Azu trail: `Wall/Runtime/Panel/World/AzuWorldView.cs:20, 214` builds its own `TsComet`; exempt in `HelpersOwnerTests.cs:146-151` (NotClients) and `tools/kit_lint.baseline:603`.
- Editor: `EditorIndex.json:7952-7960` `app.design-system.motion.celebration`, passive (read only). Data: `AppHelpersSettings.cs:9-18` (run_length, edge_light, figure_size), no `celebrate`. Demo: Celebrations sit on the MediaControls gallery page (`ComponentGalleryMediaControls.cs:29, 121-151`). No `TsStars`; no goal celebration anywhere (Games has no code).

### Target
- `Helpers.Celebrate(CelebrateKind kind, HelperTarget target, object owner)` → `HelperHandle` (census `Live`, `Hide`, `Dispose`). Kinds: `Snap`, `Resnap` (soft), `Goal` (target carries `Stars` 0-3 from the game), `Route` (no score). Form from `Helpers.Celebration` (snap ∈ rim · seal · burst · off; goal ∈ stars · medal · confetti), set by `Helpers.Use(...)` from app/helpers.json. Look from the style: Premium = gold + slow sparks, Playful = jelly + stars + bounce (same shape).
- `CelebrateEffect` (kit, Services) gets the forms: **Rim** (settle 1.03→1 on the piece, pre-blurred gold glow behind (TsHalo), one light run round the projected spot quad 0.6 s, a wave ring growing on the wall plane through `target.ToPt` so it is in true perspective, then 10 sparks / 8 stars + small ✓ disc in the top-right corner, 1.2 s); **Seal** = today's gold_seal, **Burst** = today's confetti_pop (kept as options); **Resnap** = the rim run + ✓ only (no wave, no sparks, no sound, light haptic), whatever the snap form (off → nothing); **Stars** (goal) = kit glass panel (`TsSurface` glass) + title + `TsStars` popping 1-2-3 with sparks + one slow ray sprite (α .16, gold) + gold CTA (`TsButton` cta); **Medal** = painted gold disc with the star, spins in (scaleX), short shower, «Route complete!» line; **Confetti** = today's confetti_pop over the target host. Reduced (`UiMotion.Of(el, MotionRule.Cue)` → Reduced/Still): Rim = still glow + ✓; Stars = still panel + stars; Medal = still disc. Particles from `ConfettiRule` (new: `Stars(8)`, `Sparks(10)` already, goal 18).
- New kit part **`TsStars`** (`Ui/Components/Helpers/TsStars.cs`, L3, block `.ts-stars`): `Count` 0-3, `Size`, `Pop(i)` through `UiMotion.Of`; empty star = ghost. Demo + options sheet on the Helpers gallery page.
- Clients: `PlacingAidsView.Celebrate` → `Helpers.Celebrate(kind, target)` only (keeps the counters the tests read); the SnapParty → kind map stays in `SnapAidRule` (Full → Snap, Soft → Resnap, None → no call). `AzuWorldView` → `Helpers.Show(HelperKind.Trail, HelperTarget.On(_host, "azu-world-comet"), this)`; its NotClients exemption and baseline line 603 go.
- `EffectRoles.Celebrate` / `UiEffects.Play(.., Celebrate)` stays a door (AppShell's MediaItemPageSceneTests calls it) but forwards to the snap form of 1.2.7 Celebration; the theme's per-style celebrate cell becomes read only in Effect defaults («→ 1.2.7 Celebration»). See Q3.

### Dimensions (one line each, owner)
| Part | design | code | Editor | data | settings |
|---|---|---|---|---|---|
| Snap Rim / Resnap | kit `CelebrateEffect` Rim + TsHalo + `--ts-cmp-celebrate-*` tokens (run s, wave scale, ✓ size = `--ts-disc-s`); gold = written exception (l.84) | `Services/Runtime/Ui/Effects/Celebrate`, `Rules/Effects/ConfettiRule` | 1.2.7 › Celebration › Snap (pick) + ▶ | `app/helpers.json › celebrate.snap` (default `rim`) | `motion.reduce`, `sound.cues`, `sound.vibration` via `UiEffects.Feedback`/`UiCueService` |
| Goal Stars / Medal / Confetti | `TsSurface` glass, `TsText`, new `TsStars`, `TsButton` cta, one ray sprite; gold extended to the goal panel (Q12) | same + `Ui/Components/Helpers/TsStars.cs` | 1.2.7 › Celebration › Goal (pick) + ▶ Stars 0-3 · Medal | `celebrate.goal` (default `stars`); stars from the game (`target.Stars`) | same |
| Azu trail | `TsComet` (unchanged) | `Helpers.Show(Trail)` in `AzuWorldView` | n/a (no author choice) | n/a | `motion.reduce` (already clears) |
| Guard | — | `HelpersOwnerTests`: no client builds `CelebrateEffect`/`TsComet`/`TsStars` or calls `UiEffects.Play(.., Celebrate)` / `CelebrateEffect.Play`; scans `Wall/Runtime/Panel/World` incl. AzuWorldView + a planted-text case red | — | — | — |
Navigation: n/a (an effect; the goal panel's CTA is the game's action, given as `target` callback; no path entry). World layer: Rim draws on the placing aids host (World's screen layer, `WorldLayers.Root`); Goal on the host the client gives (Screen UI / pages), never in the notice dock.

### Steps (each: exists / none found)
1. `TsStars` kit part + kit.md regen + Helpers gallery section (exists: `ComponentGalleryHelpers.cs`; none found: «star», «rating», «score» in kit.md/ctx --find).
2. `CelebrateEffect` forms Rim/Resnap/Stars/Medal + ConfettiRule stars/goal pieces (extend: `CelebrateEffect.cs`, `ConfettiRule.cs`); header comment fixed (today it sits inside the namespace).
3. `Helpers.Celebrate` + `CelebrateKind` + `Helpers.Use(.. celebrate)` + `AppHelpersSettings.celebrate{snap, goal}` (extend: `Helpers.cs`, `AppHelpersSettings.cs`).
4. Clients: `PlacingAidsView`, `AzuWorldView` (cleaned whole: `Baseline: kept AzuWorldView.cs — WorldShowFrameRule.Project x3 waits on U-WC2 group.Lay (finding 25)`, G-C allowance (1) kept with the same reason unless it is the host's absolute position, which I move to `StretchToParentSize`).
5. Editor 1.2.7 › Celebration: passive → two pick rows + ▶ per form + a cost line per form (draw calls · particles · s, from the probe); new `Services/Editor/Design/CelebrationRows.cs` beside `HelperRows.cs`; EditorIndex.json + `EDITOR_INDEX.md`; Effect defaults' Celebrate cell read only.
6. Demo: `CelebrateDemo` steps on the running wall (Wall/Dev, uses `WorldStatesDemo.Lay` + snap) and the gallery page frames (Helpers page: Snap Rim at 0 / 0.3 / 0.6 / 1.0 s, Resnap, Goal Stars 0-3, Medal, Reduced).
7. Cost probe (`Services/Dev/CelebrateCostProbe.cs`): per form, frame-by-frame in Play on the gallery stage: draw-call delta (`UnityEditor.UnityStats.batches`/`setPassCalls` with − without), max particles (`Layer.PiecesShown`), drawn area / screen (no full-screen flash: ≤ 50 %), duration → `TestEvidence/rounds/U-KIT-HELPERS-3/cost.txt`.
8. Docs: `_app-tab.md` row + gold line (goal panel), `kit.md` (TsStars, Labels by opt-in «Next» · «Route complete!» if Q4 = yes), `_world-container.md` §19 one line (Celebrate through Helpers).

### Prints (visual-check, 4 looks, both test walls)
`celebrate.jpg` sheet: row 1 mockup (`cele_light`, `cele_light_t600`, `cele_dark`) | row 2 Unity Snap Rim t = 0.3 / 0.6 / 1.0 s on the running wall (flat wall too, 1 print) | row 3 Resnap + Reduced | row 4 Goal Stars 3 and 1-of-3, Medal; × Premium/Playful × light/dark; one Azu trail frame. Checklist: ✓ small, never over the piece's middle; wave in perspective on the wall; ≤ 10/8 pieces; panel text ≥ 5:1 on glass over the dark interior wall; gold only rim/glow/sparks/stars/rays/CTA.

### Tests
- New PlayMode `Services/Tests/PlayMode/CelebrateSceneTests.cs`: Celebrate is the one door (census lists it while it plays, gone at the end); Snap full vs Resnap soft vs no call on Found (through a laid piece on `WorldSceneStage.Flat`, so it goes in `Wall/Tests/PlayMode/` if it needs the wall: I place the snap path there, the forms in Services); goal stars = target.Stars (0, 1, 3); Reduced = still forms, 0 particles; sounds/vibration off → `UiCueService.Last` silent; helpers.json read with defaults rim / stars, bad value → default.
- `HelpersOwnerTests` + planted case; `ComponentsEditorNodeTests` (picks write `celebrate.snap/goal`, one Undo each; ▶ greys out of Play); keep green: `CelebrateEffectTests`, `CelebrateRoleTests`, `ConfettiRuleTests`, `UiEffectsGalleryTests`, `WorldPlacingSceneTests`, `PlacingHoldSceneTests`, `MotionGateGuardTests`. Run only these.

### Cost measure
As step 7: per form one line «form · look · draw calls Δ · peak particles · drawn area % · s», target ≤ 4 · ≤ 40 · no full-screen flash. Editor number only (desktop GPU); phone numbers left to the next device session (listed as not verified).

### Risks
- `UnityStats` counts the whole Game view; UI Toolkit may batch the layer with the panel (Δ 0-1), so the probe also counts the layer's mesh chunks (`generateVisualContent` calls × painter paths) as a second number.
- Rim on a tilted piece: the Rect from `WorldPiece.Bounds` loses perspective; I pass the spot quad (`ToPt`, `At/Right/Up/Half`) so rim and wave follow the wall. If a piece has no spot (Float) → no celebration (unchanged).
- Moving Celebrations off MediaControls changes that gallery page (its prints in other rounds' tests: `UiEffectsGalleryTests:216-220` reads it) → I keep a forwarding section there or update that test (Services/Tests, in Paths).
- Two owners for one choice (theme celebrate role vs helpers.json) until Q3 is answered.

### Questions (each with my recommendation; I go on with it)
1. `AppDesignHost.cs` (AppShell, not in Paths) must pass the new `celebrate` fields to `Helpers.Use` → **Rec.:** add that one file to Paths; change it to `Helpers.Use(helpers)` (the record), one line.
2. study2 §8 also lists H13 (frame run + wall line mesh) for HELPERS-3; this round file does not → **Rec.:** out of this round (its own S round).
3. The theme's per-style `celebrate` effect role (gold_seal / confetti_pop) vs the new `celebrate.snap` → **Rec.:** the role stays only as a door that plays the 1.2.7 snap form; its Effect defaults cell turns read only; the theme cells removed in a later theme round (no theme_values churn now).
4. Words on the goal panel: «Well done!», «Next», «Route complete!» → **Rec.:** add the goal panel to kit.md «Labels by opt-in» (a score panel whose one action must be read); words from `AppWords` (`celebrate_goal`, `celebrate_next`, `celebrate_route`); «Next» comes from the game when it gives one.
5. Medal: study says HelperMatcap 3D → **Rec.:** a painted gold disc on screen that spins in by scaleX (1 batch, same screen layer as Stars); a true 3D medal only if he asks after the prints.
6. Resnap meaning of «soft» → **Rec.:** rim run + ✓, no wave, no sparks, no sound, light haptic (today: corners flash + light haptic).
7. Where the goal panel sits while the system notices get one stacking owner (developer's note today) → **Rec.:** not a notice: drawn on the client's host on the Screen UI row, centred; the notices owner keeps stacking only notices.

## Go (Architect, 25 Dez)
Accepted all 7: (1) AppDesignHost.cs added to Paths. (2) H13 (frame run + wall line mesh) leaves this round → its own S round U-KIT-HELPERS-4 (I put it on the BOARD). (3) EffectRoles.Celebrate stays only as a door that plays the 1.2.7 snap form; its theme Effect cell becomes read-only (cells removed in a later theme round). (4) goal panel words from AppWords, listed in kit.md «Labels by opt-in». (5) Medal = a gold disc painted on screen that spins in; a 3D medal only if he asks after the prints. (6) soft re-snap = rim run + small ✓, no wave/sparks/sound, light haptic. (7) the goal panel is not a notice; it sits on the client's host Screen UI row. Reviewer before the final selection run. Build.
