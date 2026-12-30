---
name: page-build
description: TileStories new page, new page skeleton or new mockup - the checklist so nothing is built from zero or forgotten: kit skeleton first, largest kit parts, motion/sound/haptic from the kit, path and page state through the router, settings keys, Editor rows, data, prints in 4 looks. Must-read for any round or design study that adds or rebuilds a page.
---

# Page build (worker; Architect when planning a page)

## 1. Before drawing or coding
0. **Owner of each function on the page first** (`__AI_worker.md` §3 «Owner first, never a port»): a function another domain or skeleton owns is a preview or a call to it, never a copy.
1. Read `proj_guides/domains/app-tab/kit.md` (L5 skeletons, L4 parts) and `_app-tab.md` «Regras de todos os ecrãs».
2. A kit skeleton fits → use it. None fits → compose a new one from the LARGEST kit parts, add it to the kit (L5) first, then use it. Never a page-local copy of a kit part (kit_lint §9 fails it).
3. A missing part → added to the kit first (CLAUDE.md rule 8), with its option sheet (only to choose its default). The page and its demo use it with no look arguments (`__AI_worker.md` §3 «THE look rule»).
4. Kit parts combined the same way in 2+ places (pages, pieces, item kinds) → that combination is a kit part (L4) with its placement rule in the kit; the domain only calls it.

## 2. Checklist (the plan lists each line: done by the skeleton / done here / n/a + why)
| # | Dimension | Check |
|---|---|---|
| 1 | design | only kit parts and tokens; no colour, alpha or size of its own; a grouping container paints nothing; buttons without labels |
| 2 | design | motion, sound, haptic come from the kit parts: a part asks `UiMotion.Of(element, kind)` (the one gate: Reduce Motion / Calm), taps go through `TsPressable` / `TsTap.Hook` (press + cue + haptic), the app's own scrolls through `TsScroll.GlideTo`; no flag, timer or sound of the page's own (`MotionGateGuardTests` is red otherwise) |
| 3 | code | the page is a line of the app path through its skeleton's `PathPage` (U-KIT-PAGE): one `Open(address, kind, origin)` call; it opens from the button and closes back to it; the skeleton keeps and restores scroll and its parts; the page's `Capture`/`Restore` add only its own (open sections, chosen point, time, 3D orbit, 360 heading…). Never `Visit` / `PageReturned` by hand (kit_lint is red) |
| 4 | code | rules in pure classes (`*Rule`), the view only draws |
| 5 | editor | every author choice has a row (skill `editor-rows`); nothing new to edit = written n/a |
| 6 | data | author data in `places/<id>.json` schema; visitor memory only through the settings owner (one key registry) |
| 7 | settings | visitor choices = keys declared in the domain's `<D>Registrations` (U-SET1 registry, `settings/keys.md`), read/written only through `AppSettings`; no `DeviceStateStore` or prefs literal in the page (`settings_lint` is red otherwise) |
| 7b | world | anything on the wall or in the world goes through the world container: `PlaceWorldGroup.Open`, `group.Lay(item, PlacingAids)` or the item skeleton in `PagePlace.World`; never a world-space panel of the page's own (`_world-container.md` §19; guard from U-WC2-1) |
| 7c | time | what the page shows follows the one clock (`TimeRule`, `_time.md`): items, wall and effects carry their years; no date or year filter of the page's own |
| 8 | proof | prints in the 4 looks + the 2 test walls (skill `visual-check`); `OneGlassCensusTests`, `CompositionTests`, `LayoutFit` green |
| 8b | guards | `python tools/round_check.py <id>` runs the fast guards of every row above: kit_lint §10 path/Back, §11 raw controls, §12 motion outside the gate, §13 hand scroll, §14 world by hand; `kit_catalog --check` (skeleton composes `PathPage`); `settings_lint` (keys, `PlayerPrefs`); a file the round touches leaves `kit_lint.baseline` / `token_lint.baseline` |

## 3. Mockup or design study
Same checklist: the mockup is drawn with kit parts by name; a new part is marked «kit novo» on the sheet.
