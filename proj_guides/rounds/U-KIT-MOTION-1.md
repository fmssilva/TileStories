# U-KIT-MOTION-1 · app-tab · one motion gate, Calm keeps transitions, scroll-to, tap base, selection tick
Size: M
Stage: plan (the developer gives the go)
Base: 2066fcf
Paths: TestEvidence/rounds/U-KIT-MOTION-1/*
Model: Opus, medium

Goal: every kit part asks one place how to move (Reduce Motion / Calm), Calm keeps screen transitions, the app's own scrolls use one kit scroll-to, every tappable kit part answers the tap (press + sound + haptic), and pickers give a selection tick.
Replaces: caller-set ReduceMotion flags (TsNavBar, TsOpenRow.Show, TsTimeline, TsVoiceWave, TsLight, TsAvatarButton…), Media's ungated `RevealAnimations(300)` glide
Out: plan only until the go: write only in the evidence folder; no Unity.
Look: `domains/app-tab/_app-tab.md` «Plano por rondas» row U-KIT-MOTION-1; state: pronto (F7/F11 need an option sheet in the build)

## Pack
- Source: `TestEvidence/rounds/U-KIT-SCAN/fixes.md` F3, F4, F5, F7, F11 and `motion.md` (read those rows and their evidence lines only).
- Engine: `Services/Runtime/Ui/Motion/UiMotion.cs`, `Services/Runtime/Rules/Motion/MotionRule.cs` (16 kinds), `Services/Runtime/Ui/Cues/UiCueService.cs`, `Rules/Cues/UiCueRule.cs`, `TsPressable`.
- F12 (card's reduce_motion switch) waits for the developer (U-SETTINGS Q1) — out of this round.
- Plan must give: the gate API (one call a part makes), the list of parts changed, the tap-base list, the scroll-to API and its callers, the selection-tick cue (new cue id or reuse), the option sheet for F7/F11 (what is chosen on it), the tests (a guard that a kit part with a motion kind never reads a flag of its own), ≤ 6 acceptance rows for the build.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | build plan with the 5 parts above + guard test design | file: TestEvidence/rounds/U-KIT-MOTION-1/plan.md | ≤ 2 pages | open |
| 2 | design | option sheet content for F7 (press look per part) and F11 (tick) | file: TestEvidence/rounds/U-KIT-MOTION-1/plan.md | 1 section | open |
| 3 | settings | which visitor keys it reads (Reduce Motion, Calm, sounds, vibration) and through what until U-SETTINGS | file: TestEvidence/rounds/U-KIT-MOTION-1/plan.md | 1 section | open |
| 4 | editor | n/a | n/a: plan only | — | open |
| 5 | data | n/a | n/a: plan only | — | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
