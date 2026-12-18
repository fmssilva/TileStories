# U-MD4c · The gallery, fixes from the developer's p1b review: kinds order, the whole Best of opens the gallery, quieter demo rings, one filter panel · S · fix (one round)
Brief for one worker round (**Opus**). Written 14 Dec (Média lead, MD-L7) from the developer's review of the U-MD4b p1b sheets: MD-683..686 (`proj_guides/domains/media/arquivo/decisions.md`, 6b30519). All four are screen fixes to what part 1 built in the card. None touches the dock, so this is its own short block and stays out of U-MD4b part 2.

Read it whole first. Then read:
- `U-MD4b_go.md`, part 1 as built (8833ed2 + p1b) and «Part 2 after 8833ed2»;
- `proj_guides/domains/media/arquivo/decisions.md` MD-676..687 and `app-tab.md` AT-61/62;
- the p1b sheets and diff list (`scratchpad/u_md4b/sheets/diff_list_gallery.md`; ask the Architect for the path if it has moved).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: sheet + diff list), `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py Media --focus Runtime/Page Runtime/Rules Runtime/Data` · `python tools/ctx.py Card --focus Runtime/Blocks/Media` · `python tools/ctx.py Services --focus Runtime/Ui/Components/Show` (the ring only).

**Order and gates:**
- **After U-AT3** (App tab: AT-61/62, the global elements at their final default; it runs before any other look block). MD-686 reads U-AT3's panel tokens, and the Sub-row, the labels and the chosen contour are U-AT3's.
- One Unity owner. Never in the same round as U-MD4b part 2, U-MD9b, U-MD5b or U-MD6c.
- Recommended: run it right before U-MD4b part 2, so the dock inherits the fixed panel and order.

## Global elements: App-tab default (U-AT3), never a local style
- The Sub-row in the panel (the kinds rail, the When block, a moment's second line) = DC-82 (MD-649, AT-61): **use the App-tab default (U-AT3)**.
- Card bar and main-bar labels in their button's colour: **use the App-tab default (U-AT3)** (AT-62, MD-687).
- The contour of a chosen point disc = a soft blur, not two lines: **use the App-tab default (U-AT3)** (AT-62).
- The panel's face, volume and shadow: **App-tab panel tokens (U-AT3)** (MD-686).
- In this round's diff list, each of these four elements reads «App-tab default (U-AT3)». If U-AT3 has not delivered one of them, stop and report it. Never style it in Media.

## Look reference (`tools/sheet.py --only <id>`; ×2; the mockup is the skin, never the Lab)
- **md-22** (`proj_guides/domains/media/screens/md-22-filters-open.jpg`):
  - the kinds rail in the print's order: All · 3D · 360° · Animations · Then & Now · Photos…;
  - one panel that includes the top line, with volume and a soft shadow;
  - the When block raised inside it (MD-166, MD-686).
- **md-25** (`…/md-25-entries.jpg`) + `ly_best_pl`: the Best of block, which is now one tap target (MD-684).
- **m10_b_motion** + `ly_best_c2_pl`: the demo ring over the 3D/360 tiles, lighter than today (MD-685). Compare with the p1b print of the same moment.

## Goal
1. **MD-683 · the kinds order.**
   - Found: `MediaKitDefaults.KindsOrder` already lists the md-22 order (model · panorama · animation · then_now · picture · video · audio). `MediaGalleryPage` (line ~296) passes `kit.kinds_order` as it is. An empty kit list means «no order», so the rail falls back to set order (`MediaKindsRule.Counts`).
   - Fix: when the kit's list is empty, the page passes `MediaKitDefaults.KindsOrder`. Use the same fallback as the other kit fields (for example `periods.inner_open`). Do it in one place: a kit reader if one exists, otherwise the page's call.
   - Check `KindsOrder` against MD-683 word for word (Photos before Videos before Audio) and change the default only if it differs.
   - Test: `GalleryFilterRuleTests` (or `MediaKindsRuleTests`): an empty kit order gives the md-22 order.
2. **MD-684 · the whole Best of opens the gallery.**
   - In `Card/Runtime/Blocks/Media/GalleryMediaLook.cs` (the Best of look), a tap anywhere on the block that is not a tile = `OpenMedia("", <block root>)`, the same call as «Explore all N ›» (line ~67: the SeeAll way, MD-597). There is one handler for both.
   - A tile tap keeps opening its item (line ~207). The tile stops the event, so the block handler never also fires.
   - The «Explore all» row stays as the visible cue.
   - A pressed state on the block (U-AT3's pressed default) is fine. No hover look of its own.
   - Test: `MediaEntriesSceneTests`, with real taps:
     - a tap on the block's title or empty space → the gallery level;
     - a tap on a tile → that item, not the gallery.
3. **MD-685 · quieter demo rings.**
   - The ring's opacity is set by `DemoHandRule.RingOpacity = 0.9f` (Services/Runtime/Ui/Components/Show/DemoHandRule.cs) and its glass by `Show.uss` (`--ts-chrome-glass-hero` rim, `--ts-on-scrim` face).
   - Set the opacity from the mockup's pixels (measure `m10_b_motion` at the ring: face and rim alpha). Write it as one value and name the measure.
   - Rings are among AT-61's global elements. If U-AT3 has already set the ring from its sheet, this item only checks the Best of print and reports «U-AT3's value».
   - Test: `DemoHandRuleTests` follows (quote MD-685).
4. **MD-686 · one filter panel.**
   - The panel (`GalleryFilterBar` root + `MediaGallery.uss` `md-filters`) draws as one surface: U-AT3's panel face, radius, volume and shadow tokens.
   - The kinds rail and the foot sit on that surface, with no loose button plates of their own.
   - The When block is raised inside it (MD-166: `--ts-shadow-raised` or U-AT3's raised token).
   - No literal values (`UiKitGuardTests`).

## What exists
| Piece | State |
|---|---|
| `MediaKitDefaults.KindsOrder`, `MediaGallerySettings.kinds_order` | existe: Media/Runtime/Data/MediaKitData.cs:114, :30 |
| `GalleryFilterRule.Kinds` → `MediaKindsRule.Counts(set, order)` | existe: Media/Runtime/Rules |
| `MediaGalleryPage` → `Filters.Show(…, kit.kinds_order, …)` | existe: Media/Runtime/Page/MediaGalleryPage.cs:296 |
| Best of: `Explore.Tapped → OpenMedia("")`, `tile.Tapped → OpenMedia(key)` | existe: Card/Runtime/Blocks/Media/GalleryMediaLook.cs:67, :207 |
| `TsDemoRing`, `DemoHandRule.RingOpacity` | existe: Services/Runtime/Ui/Components/Show (U-MD12c) |
| `GalleryFilterBar` (`md-filters`), `MediaGallery.uss` | existe: Media/Runtime/Page (8833ed2, p1b) |
| App-tab panel tokens, Sub-row DC-82 default, label colour, soft-blur contour | U-AT3 (gate) |

## Steps
1. Kinds order: fallback, test, then the md-22 sheet (rail).
2. Best of as one target: real-tap test, then a print.
3. The ring: measure, set the value, then the m10_b_motion sheet.
4. One panel: the md-22 sheet, four looks (no look prints for md-22: build from the lines, MD-336/392).
5. Walk; tests.

## Tests
- EditMode: `GalleryFilterRuleTests` / `MediaKindsRuleTests` (empty order → md-22 order), `DemoHandRuleTests` (MD-685); kept: `UiKitGuardTests`, `LiteralGuardSpecTests`, `RulePurityTests`.
- PlayMode: `MediaEntriesSceneTests` (block tap → gallery; tile tap → item), `MediaGallerySceneTests` (kept; rail order), `MediaBestOfPrintsTests` (prints).
- **Planted break, seen red once:** the block handler also fires on a tile tap → `MediaEntriesSceneTests` red.

## Out of scope
The dock (U-MD4b part 2); the global elements (U-AT3); the Checked form (U-MD9b part 1).

## Stop condition
Stop and report when the md-22 and Best of sheets have filled diff lists, the four App-tab elements read «App-tab default (U-AT3)», and the filters are green. A U-AT3 element that is missing: stop and report, never a local style.

## Report
`round-close` + sheets + diff lists + the ring measure.

## Open questions (recommendation taken; go on)
1. The ring's opacity belongs to an App-tab piece (rings are in AT-61). Rec.: U-AT3 owns the value if its sheet covers the ring; otherwise this round sets it from the mockup and tells the App-tab lead.
2. The Best of tap target: the whole block (rec., MD-684) vs the block minus its title row. Rec.: the whole block; tiles excepted.
