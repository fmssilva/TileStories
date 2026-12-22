# U-KIT-MOTION-1 · app-tab · one motion gate, Calm keeps transitions, scroll-to, tap base, selection tick
Size: M
Stage: build (go from the developer, 22 Dec)
Base: cc267b9
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Runtime/Rules/Motion/MotionRule.cs; TileStories/Assets/Framework/Services/Runtime/Rules/Cues/UiCueRule.cs; TileStories/Assets/Framework/Services/Runtime/Records/UiCueRecords.cs; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/AppShell/Runtime/Router/AppScreensHost.cs; TileStories/Assets/Framework/Card/Runtime/*; TileStories/Assets/Framework/Media/Runtime/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Resources/TileStories/*; proj_guides/domains/app-tab/kit.md; TestEvidence/rounds/U-KIT-MOTION-1/*
Model: Opus, medium

Goal: every kit part asks one place how to move (Reduce Motion / Calm), Calm keeps screen transitions, the app's own scrolls use one kit scroll-to, every tappable kit part answers the tap (press + sound + haptic), and pickers give a selection tick.
Replaces: caller-set ReduceMotion flags (TsNavBar, TsOpenRow.Show, TsTimeline, TsVoiceWave, TsLight, TsAvatarButton…), Media's ungated `RevealAnimations(300)` glide
Out: the 14 domain files that read `ThemeController.Motion` directly (one S round per domain later); F12 (card switch → wall motion level) is U-SETTINGS; visitor volume channels are U-SETTINGS.
Look: `domains/app-tab/_app-tab.md` «Plano por rondas» row U-KIT-MOTION-1

## Pack
- The plan is the order: `TestEvidence/rounds/U-KIT-MOTION-1/plan.md` §1–§8 (your own plan, read whole).
- Developer's go (22 Dec): plan accepted with its recommendations: Q1 one-line card bridge (`.ts-motion-reduced` on the card root while `container.reduce_motion` is on; U-SETTINGS F12 deletes it), Q2 Calm stops TsOpenRow's nudge and TsLight's sweep, Q3 the 14 domain files later. Option sheet: build it with the recommended picks applied (§5); the developer looks at it on the review page afterwards.
- Decision in force (22 Dec, settings): the visitor will get separate volumes (effects/cues, voice, ambient music) and a haptic switch in U-SETTINGS. In this round the cue volume stays the author's value and is read only inside `UiCueService.Play` (plan §6), so U-SETTINGS adds the visitor's effects volume in that one place.
- Restrictions: header line 1 ≤ 12 words, comments only in the header; one Unity refresh per batch; no focus calls; guarded lock release.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | no kit part reads a motion flag of its own; every silent tap goes through TsTap | test: MotionGateGuardTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-MOTION-1 |
| 2 | code | Calm keeps screen transitions; Reduce gates a marked sub-tree; one scroll-to (TsTimeline and Media's reveal through `TsScroll.GlideTo`, Reduced = cut) | test: AppScreensSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-MOTION-1 |
| 3 | design | option sheet F7 + F11, 4 looks, recommended picks applied | img: TestEvidence/rounds/U-KIT-MOTION-1/sheet.jpg | plan §5 rows | open: missing TestEvidence/rounds/U-KIT-MOTION-1/sheet.jpg |
| 4 | settings | `select` cue in `UiCueRule.Ids` + default, played by switch/segmented/choice/slider | test: UiCueTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-MOTION-1 |
| 5 | editor | Editor 1.4 shows the Selection tick row | img: TestEvidence/rounds/U-KIT-MOTION-1/editor-1-4.jpg | one new row | open: missing TestEvidence/rounds/U-KIT-MOTION-1/editor-1-4.jpg |
| 6 | data | kit.md regenerated | file: proj_guides/domains/app-tab/kit.md | parts list the gate | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
