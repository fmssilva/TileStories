# U-ICONS-PRINTS · app-tab · icon prints + a thinner Premium stroke sheet
Size: S
Stage: build
Base: a558c2f
Paths: TileStories/Assets/Framework/Services/Tests/PlayMode/IconsPageSceneTests.cs; TileStories/Assets/Framework/Services/Tests/PlayMode/* (new print-walk fixture only, if needed); TestEvidence/rounds/U-ICONS-PRINTS/*
Model: Sonnet, medium

Goal: the developer sees how the new icons look today (the «Icons» page and real client pages) and picks a thinner base stroke for Premium from a Unity option sheet.
Replaces: nothing
Out: no change to any shipped token value, icon drawing or client page (stroke options are test-only theme styles); Playful bold stays for «chosen».
Look: `app-tab/_app-tab.md` rows U-ICONS-1, U-ICONS-PRINTS (his 23 Dec night comment: «icons too bold, kid style; want minimal premium»)

## Pack
- Decisions in force: `_app-tab.md` U-ICONS-PRINTS row (thinner Premium stroke: 2-3 options; bold only for chosen in Playful; P10 nav bar to the normal stroke is U-ICONS-2, not here); U-ICONS-1 done (95f3a7e): one registry `TsIcons` by function, base `--ts-icon-stroke` 2px, `--ts-icon-stroke-bold` 2.6.
- Owners: `TsIcons` (Services/Runtime/Ui/Components/Icons), Icons demo page (App tab), `IconsPageSceneTests`.
- Restrictions: one print walk `[Explicit("print walk")]`, run by test_names (unity-test-run §2); compile with tools/compile.py first; client pages are captured as they are (U-ICONS-2 swaps their local icons later — note which still show the wrong function).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | «Icons» page in 4 looks, normal + chosen, readable at 1× | img: TestEvidence/rounds/U-ICONS-PRINTS/icons_page.jpg | viewed | open |
| 2 | design | client pages in 4 looks with today's icons: Media item page, card, nav bar, Guide panel; each local/wrong-function icon circled or listed | img: TestEvidence/rounds/U-ICONS-PRINTS/clients.jpg | viewed + list in notes.md | open |
| 3 | design | Premium stroke option sheet: today 2px vs 3 thinner options (e.g. 1.5, 1.25, 1px) on 12 key icons at 24 pt in a 44 pt button, light + dark, plus a 1× crop of the nav bar | img: TestEvidence/rounds/U-ICONS-PRINTS/stroke_options.jpg | viewed; recommendation in notes.md | open |
| 4 | code | print walk is Explicit and green when named | test: IconsPageSceneTests | green | open |
| 5 | editor | n/a | n/a: prints only | | open |
| 6 | data | n/a | n/a: prints only | | open |
| 7 | settings | n/a | n/a: prints only | | open |
| 8 | navigation | n/a | n/a: prints only | | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
