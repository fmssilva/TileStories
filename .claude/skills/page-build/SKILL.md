---
name: page-build
description: TileStories new page, new page skeleton or new mockup - the checklist so nothing is built from zero or forgotten: kit skeleton first, largest kit parts, motion/sound/haptic from the kit, path and page state through the router, settings keys, Editor rows, data, prints in 4 looks. Must-read for any round or design study that adds or rebuilds a page.
---

# Page build (worker; Architect when planning a page)

## 1. Before drawing or coding
1. Read `proj_guides/domains/app-tab/kit.md` (L5 skeletons, L4 parts) and `_app-tab.md` «Regras de todos os ecrãs».
2. A kit skeleton fits → use it. None fits → compose a new one from the LARGEST kit parts, add it to the kit (L5) first, then use it. Never a page-local copy of a kit part (kit_lint §9 fails it).
3. A missing part → added to the kit first (CLAUDE.md rule 8), with its option sheet.
4. Kit parts combined the same way in 2+ places (pages, pieces, item kinds) → that combination is a kit part (L4) with its placement rule in the kit; the domain only calls it.

## 2. Checklist (the plan lists each line: done by the skeleton / done here / n/a + why)
| # | Dimension | Check |
|---|---|---|
| 1 | design | only kit parts and tokens; no colour, alpha or size of its own; a grouping container paints nothing; buttons without labels |
| 2 | design | motion, sound, haptic come from the kit part (`UiMotion` roles, `UiCueService`, `TsPressable`); none hand-made; Reduce Motion / Calm respected (`MotionRule`) |
| 3 | code | the page is a line of the app path: it calls `ScreenRouter.Current.Visit(address, kind, state)` and restores on `PageReturned(address, state)` (NB-60..84, `RouterRule`); its state object lists every variable to give back (scroll, open sections, chosen point, time, 3D orbit, 360 heading…) |
| 4 | code | rules in pure classes (`*Rule`), the view only draws |
| 5 | editor | every author choice has a row (skill `editor-rows`); nothing new to edit = written n/a |
| 6 | data | author data in `places/<id>.json` schema; visitor memory only through the settings owner (one key registry) |
| 7 | settings | visitor choices = keys of the global settings owner; the page only reads/writes keys |
| 8 | proof | prints in the 4 looks + the 2 test walls (skill `visual-check`); `OneGlassCensusTests`, `CompositionTests`, `LayoutFit` green |

## 3. Mockup or design study
Same checklist: the mockup is drawn with kit parts by name; a new part is marked «kit novo» on the sheet.
