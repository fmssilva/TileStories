# U-KIT-GUARD2 · app-tab · fast guards for every global owner (no Unity)
Size: M
Stage: build (the developer's ask, 22 Dec: «bons scripts de validação para que seguir as coisas globais não dependa de um agente se lembrar»)
Base: e06b638
Paths: tools/kit_lint.py; tools/kit_lint.baseline; tools/kit_catalog.py; tools/settings_lint.py; tools/round_check.py; tools/tests/*; proj_guides/domains/app-tab/_app-tab.md; proj_guides/__AI_worker.md; .claude/skills/page-build/SKILL.md; TestEvidence/rounds/U-KIT-GUARD2/*
Model: Opus, medium

Goal: every global owner has a fast Python check in round_check (no Unity), so a page or a new part that makes its own copy goes red at once. Today's debt sits in a baseline that can only shrink, and a round that touches a file must clear that file's baseline lines.
Replaces: nothing (adds sections; MotionGateGuardTests and the Unity guards stay).
Out: NO C# or .uss change (Unity is running other rounds; no compile). No baseline growth except the first snapshot of each new section.
Look: `domains/app-tab/_app-tab.md` «Regras de todos os ecrãs» (the recipe) and «Plano por rondas»

## Pack
- Findings with file:line and the guard table: `TestEvidence/rounds/U-KIT-AUDIT2/findings.md` (read all; §«Guards today and gaps» is the spec).
- Owners: motion `UiMotion.Of` (Services/Runtime/Ui/Motion) · taps `TsTap`/`TsPressable` · scroll `TsScroll.GlideTo` · path/back `PathPage` + Router · visitor choices `AppSettings` keys (`settings_lint`) · world placement the world container (`Wall/Runtime/Panel/World`, `WorldLayer`, later `PlaceWorldGroup`).
- Restrictions: regexes over comment-stripped code (`strip_comments` exists); each section has its own baseline block with a reason per line; the kit's own owner files are exempt by path, not by baseline; the check stays fast (< 5 s whole repo).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | kit_lint §11 raw Unity controls in runtime code outside the kit: `new Button(`, `new Toggle(`, `new Slider(`, `new TextField(`, `new ScrollView(`, `new Clickable(`, `RegisterCallback<ClickEvent>`, `RegisterCallback<PointerUpEvent>` used as a tap; baseline = findings 5–7, 10, 13, 17, 20, 24, 26, 28, 29 | run: python tools/kit_lint.py | green; a planted `new Button(` in a domain file goes red (unit test) | open |
| 2 | code | kit_lint §12 motion read outside the gate: `ThemeController.Motion`, `ThemeController.ReduceCut`, `UiMotion.MotionNow(`, `reduce_motion`, `ReduceMotion` fields/props outside Ui/Motion and `*Rule.cs`; baseline = findings 3, 12, 19, 23, 28, 29 | test: tools/tests (kit_lint §12) | red on a planted read; green on baseline | open |
| 3 | code | kit_lint §13 hand scroll: `.ScrollTo(`, `scrollOffset =` outside TsScroll; baseline = findings 4, 5, 14, 30 | test: tools/tests (kit_lint §13) | as above | open |
| 4 | code | kit_lint §10 extended: Escape/Back key read (`KeyCode.Escape`, `escapeKey`, `OwnsBackKey`, `.GoBack(`) outside Router/PathPage owners; baseline = finding 11 | test: tools/tests (kit_lint §10) | as above | open |
| 5 | code | kit_lint §14 world placement by hand: `AddComponent<UIDocument>`, `worldSpaceSizeMode`, `transform.position =`/`localPosition =` in runtime UI/world code outside the container owners; baseline = finding 25 | test: tools/tests (kit_lint §14) | as above | open |
| 6 | settings | settings_lint: `PlayerPrefs\.` outside the settings owner is red; each DeviceStateStore allow-list entry names its owner round (ViewModeControl, MascotProfile → U-SET2) | run: python tools/settings_lint.py | green; planted PlayerPrefs red | open |
| 7 | code | kit_catalog --check: every level-5 skeleton in kit.md composes `PathPage` or is on a named list with an owner round (TsScreen, TsScrollPage → U-KIT-SKEL) | run: python tools/kit_catalog.py --check | green | open |
| 8 | code | round_check: for the round's Paths, any file still in a kit_lint/token_lint baseline is listed; the row is red unless the round file says `Baseline: kept <file> — <reason>` | run: python tools/round_check.py U-KIT-GUARD2 | the rule shown working on a sample (unit test) | open |
| 9 | design | the recipe step 7 in `_app-tab.md` names the new sections; worker §3 owners line and page-build skill point to them (one line each, no duplication) | file: proj_guides/domains/app-tab/_app-tab.md | names §10–§14 + settings_lint | open |
| 10 | editor | — | n/a: no Editor row; guards are tooling | | open |
| 11 | data | — | n/a: no data schema change | | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
