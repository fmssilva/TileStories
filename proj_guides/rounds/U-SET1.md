# U-SET1 · settings · the key registry (one owner for every visitor choice)
Size: L
Stage: build (plan accepted 22 Dec: TestEvidence/rounds/U-SETTINGS/plan.md §3–§6, §8 row 1; decisions in `domains/settings/_settings.md` §1, §4)
Base: de78b57
Paths: TileStories/Assets/Framework/Services/Runtime/**; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/AppShell/Runtime/**; TileStories/Assets/Framework/AppShell/Tests/**; TileStories/Assets/Framework/Media/Runtime/**; TileStories/Assets/Framework/Media/Tests/**; TileStories/Assets/Framework/Guide/Runtime/**Registrations*; TileStories/Assets/Framework/Find/Runtime/**Registrations*; TileStories/Assets/Framework/Wall/Runtime/**Registrations*; tools/settings_lint.py; tools/settings_catalog.py; tools/tests/test_settings_lint.py; tools/round_check.py; tools/ctx_levels.py; proj_guides/domains/settings/keys.md; proj_guides/domains/settings/_settings.md; TestEvidence/rounds/U-SET1/*
Model: Opus, medium

Goal: one global owner for the visitor's choices: `SettingKey` + `SettingsRegistry` + `SettingsService` + `AppSettings`; each domain declares its keys; `ProfileService` and `UiCueService` read through it; prefs v2 migrates the old stores; Media's 5 remembered choices become keys; a guard keeps it so; `keys.md` is generated.
Replaces: the scattered stores listed in plan.md §5 (`visitor.sounds`, `visitor.vibration`, Media's session-only choices…).
Out: the Editor home (1.3.3 › Defaults), guide/find moves and the Card «Reduce motion» bridge F12 = U-SET2; the Settings page = U-SET3 (waits for its mockup print). No look change.
Look: n/a (no look change; no prints)

## Pack
- Source: `TestEvidence/rounds/U-SETTINGS/plan.md` (whole), `inventory.md`, `keys.md`; `domains/settings/_settings.md` §1 and the key table §4.
- Decisions in force since the plan (22 Dec): `motion.reduce` is a choice Full · Calm · Reduced and feeds `UiMotion`'s one gate (U-KIT-MOTION-1); when it changes, parts already shown take the new level (leftover from MOTION-1: today they do not re-show). Sound keys per channel: `sound.voice_volume`, `sound.music_volume` (default **0.8**), `sound.effects_volume`, `sound.vibration`, `sound.cues`. `wall.hints` (world container, §18) is declared here with its default. Page memory is not a setting (router page state, PathPage).
- Fix on the way: `tools/ctx_levels.py:34` ONTOLOGY still points to the old `settings_ontology.md` (moved to `settings/arquivo/`): read the registry's `keys.md` instead, so L0/L1 cards show the settings groups again.
- Guard §6 rows 1–2 in `tools/settings_lint.py`, wired into `round_check` (fast check, no Unity).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | registry + service: declare, read, write, default, scope, «New visitor» clears visitor keys | test: SettingsRegistryTests | all green | open |
| 2 | data | prefs v2 migration: old keys read once, renamed, removed | test: SettingsMigrationTests | all green | open |
| 3 | settings | ProfileService, UiCueService (volumes per channel, music 0.8) and UiMotion read through keys; a motion change re-shows live parts | test: SettingsConsumersTests | all green | open |
| 4 | settings | Media's 5 remembered choices are keys and survive a restart | test: MediaSettingsTests | all green | open |
| 5 | code | guard red on a visitor value stored outside the owner; keys.md generated; ctx cards read it | run: python tools/tests/test_settings_lint.py | OK | open |
| 6 | editor | n/a: the Editor home is U-SET2 | n/a: Editor home is the next round U-SET2 | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
