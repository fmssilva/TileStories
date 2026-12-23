# U-KIT-HAPTIC · app-tab kit · vibration without sound
Size: S
Stage: build
Base: HEAD after U-WC2-8b closes
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Cues/*; TileStories/Assets/Framework/Services/Tests/EditMode/*Cue*; TileStories/Assets/Framework/Wall/Runtime/Panel/World/PlacingAidsView.cs; tools/kit_lint.baseline; proj_guides/domains/app-tab/kit.md
Model: Sonnet + medium

Goal: any kit part or skeleton can ask for a vibration alone (no sound) through the one cue door, with the same switches, strength and de-duplication as `Play(id)`; the soft party of the world container uses it instead of its hand-made bridge.
Replaces: the bridge in `PlacingAidsView` (calls `UiCueRule.Decide` + `UiCueService.Haptics.Play` by hand): deleted
Out: sounds, cue rows in the Editor (1.4 already lists Haptic per cue), any look
Look: `domains/app-tab/_app-tab.md` row U-KIT-HAPTIC; plan `TestEvidence/rounds/U-ICONS-PLAN/plan.md` round 1; state: pronto

## Pack
- Decisions in force: U-ICONS-PLAN round 1 (accepted a8f8002); the global owners: touch/sound/vibration only through the kit cue door (`__AI_worker.md` owners list).
- Mockups: n/a (no look).
- Owners: code `UiCueService` (new `Haptic(cue, kind)`), `UiCueRule.Decide` · settings `sound.vibration`, haptic strength (`ServicesSettings`), none new.
- Restrictions: one door; no new setting key; Unity behind; no MCP screenshots.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | n/a: no look | n/a: no look | — | open |
| 2 | code | `Haptic(cue, kind)` vibrates with the same switches, strength and de-dup as `Play`; vibration off → nothing; sound never plays | test: UiCueTests | green | open |
| 3 | code | the soft party vibrates through `UiCueService.Haptic`; no hand call to `UiCueRule.Decide`/`Haptics.Play` left outside the cue service | run: python tools/kit_lint.py | ok | open |
| 4 | editor | n/a: cue rows exist (1.4) | n/a: cue rows exist | — | open |
| 5 | data | n/a: no data | n/a: no data | — | open |
| 6 | settings | existing `sound.vibration` gates it | test: UiCueTests | green | open |
