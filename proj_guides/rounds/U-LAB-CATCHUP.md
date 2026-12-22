# U-LAB-CATCHUP · lab · bring the Lab half-way to today's Unity (mockup use only)
Size: M
Stage: build (the developer's go, 22 Dec: «basta 50%, não tem de ficar bem feito, é só para servir de maquetes»)
Base: df4f3dc
Paths: proj_guides/_4.2_TileStories_Lab/lab_src/src/**; proj_guides/_4.2_TileStories_Lab/lab_src/build.py; proj_guides/_4.2_TileStories_Lab/lab_src/EditorIndex.json; TestEvidence/rounds/U-LAB-CATCHUP/*
Model: Sonnet, medium

Goal: the Lab builds with HEAD's `EditorIndex.json` again and looks close enough to today's Unity kit that design studies (next: U-WC2-STUDY2) can mock up on it without wrong colours or missing nodes. Rough is fine: about half of the gap, the biggest visible differences first.
Replaces: the pin to the f0acd2a `EditorIndex.json` that U-WC2-STUDY needed.
Out: no Unity; no new Lab features; no Lab tests beyond the build; no pixel match. Never invent a look: values come from the Unity theme (`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/`, `app-tab/kit.md`, `app-tab/_app-tab.md`).
Look: `domains/app-tab/_app-tab.md` (tokens, one glass per look, buttons without labels)

## Pack
- Known gaps (from U-WC2-STUDY report): (1) HEAD's `EditorIndex.json` names nodes 1.2.2+ the Lab does not have → the Lab build fails; (2) the Playful accent is still marigold, against AT-253 (decided blue, #93B5EE in dark); (3) glass and Top bar are the 08 Dec kit look.
- Order: (1) build green with HEAD's index (stub the missing nodes as empty pages is fine); (2) Playful accent; (3) glass alpha/blur and Top bar from the Unity tokens; (4) anything else big and cheap you see beside the Unity prints in `domains/media/unity/` and `domains/app-tab/screens/`. Stop at about half; list the rest.
- Skill: `lab-round` (build cycle only, short).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | the Lab builds with HEAD's EditorIndex.json | run: python proj_guides/_4.2_TileStories_Lab/lab_src/build.py | exit 0 | open |
| 2 | design | Lab vs Unity side by side, 4 looks, one page (item page) after the catch-up | img: TestEvidence/rounds/U-LAB-CATCHUP/sheet.jpg | 1 sheet | open |
| 3 | design | the list of what is still different (the other half) | file: TestEvidence/rounds/U-LAB-CATCHUP/left.md | ≤ 15 lines | open |
| 4 | editor | n/a: the Lab mirrors the index, no new rows | n/a: no new Editor rows here | — | done |
| 5 | data | n/a: no data shape change | n/a: no data shape change | — | done |
| 6 | settings | n/a: no settings keys | n/a: no settings keys here | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
