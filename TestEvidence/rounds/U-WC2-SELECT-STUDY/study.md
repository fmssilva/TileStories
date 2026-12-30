# U-WC2-SELECT-STUDY · which pieces stay in the world when room runs out (24 Dec)
Study only: no Unity, no code edits, nothing committed. Read: `_world-container.md` §19 (8f, 8c, budget), §19b, §20c-§20i; `rounds/U-WC2-8f2.md` (plan + go); `_media.md` §4, §14, §16, §20, §21; code (read only) `WorldArrangeRule.cs`, `WorldBudgetRule.cs`, `WorldPrintRule.cs`, `WorldLayer.cs` (Admit, Arrange), `PlaceWorldGroup.cs` (Print, Lay, ReturnAll), `WorldPiece.cs` (`WorldItem`, Role, Handled), `ShownTags.cs`, `ShownRule.cs`, `CardConfigData.cs` (`BlockInstanceData`), `MediaRecords.cs`, `MediaKinds.cs`; `EditorIndex.json` (block importance, Depth Tells, Lab's «Show blocks up to»).
No mockup: the question is an order, not a look; the step tables in §3 say it more exactly than a picture. Line numbers in `WorldArrangeRule.cs` / `WorldLayer.cs` are the 8f2 working tree (being built now) and may shift.

## 1. What exists today
| What | Owner (file:line) | Data key | Today's behaviour |
|---|---|---|---|
| **Block importance** | `Services/Runtime/Records/ShownTags.cs:14` `imp` (1-10, 1 = matters most; 0 = none); one reader/writer `Services/Runtime/Rules/Profile/ShownRule.cs:42` `Importance()` (none → 1) | `places/<id>.json › card.blocks[].tags.imp` (`Card/Runtime/Data/CardConfigData.cs:228`); also on guide steps (`Guide/Runtime/Data/GuideScript.cs:82`), story rows, places | The visitor's **Depth** (Quick 1-3, Normal 1-6, Deep 1-10, `ShownRule.cs:34-39`) decides which blocks the page shows and which steps the Guide tells (`StepShown`, `ShownRule.cs:88`). Editor row `places.a-poi.card.a-block-s-importance` (1-10 in the 3 groups' colours). |
| Lab precedent | `lab_src/src/world/card-wall.js`, EditorIndex `card.on-the-wall.show-blocks-up-to` (`D.card.onWall.imp`) | Lab only | Importance already chooses what the *card on the wall* shows. Not in Unity. |
| Other «weight» fields (not importance) | `BlockInstanceData.emphasis` normal/featured/quiet (`CardConfigData.cs:226`, look only); `MediaRecord.highlight` (`MediaRecords.cs:36`, the gallery's highlights row, `MediaHighlightsRule.cs:49`) | — | Not used for the world. |
| Pieces at once, by verb | `WorldBudgetRule.cs:13-21` (`Cap`: Snap 1, Overlay 1, Pass 1, Float = `AtMostCap` 10 in 8f2); called by `WorldLayer.Admit` (`WorldLayer.cs:254-272`) | `app/world.json › arrange.at_most` (8f2) | Over a verb's cap **the oldest of that verb** goes back (index order = admit order). A 2nd snapped piece sends the 1st back. |
| Gallery wall (several floating) | `WorldArrangeRule.Of` (`WorldArrangeRule.cs:96`), `Kept()` (`:175`: hero = index 0 + the newest others), `Oldest()` (`:389`: the lowest index that is not the hero) | `app/world.json › arrange {overlap, overlap_max, step_cm, min_cm, at_most}` | Hero = the first piece laid; no room → the **oldest non-hero** goes back, the newcomer takes its slot (§20g B). |
| Who is a member | `WorldLayer.Arrange` (`WorldLayer.cs:348-420`): members sorted by `Order` (`:364`, `WorldPiece.Order` = laid order, `WorldLayer.NextOrder`); `WorldArrangeRule.RoleOf` (Member / Anchor / Obstacle); hand-moved = `Handled` (`WorldPiece.cs:126`) → `Fixed` (`ArrangeInput.Fixed`, `WorldLayer.cs:396`) | — | Snapped = the anchor (newest snapped only); hand-moved = Fixed: stays where put, may be covered by later ones (8f2 working tree already follows the 24 Dec chat), **never sent back**. |
| Printer (dock scroll) | `WorldPrintRule.Act` (`WorldPrintRule.cs:12`), `PlaceWorldGroup.Print/PrintTick` (`PlaceWorldGroup.cs:129-185`) | — | A block's picture crossing the dock top flies out; scrolled back ¼ below it returns; a piece the budget sent back is not printed again until its slot crosses again. Only `WorldStatesDemo` calls it (no client yet). |
| Item page in the world | `PlaceWorldGroup.Lay` (`PlaceWorldGroup.cs:190`); client = U-KIT-ITEM in `PagePlace.World` (§19b) | — | Not yet a client; nothing says «the page's own item stays». |
| What a piece knows | `WorldItem` (`WorldPiece.cs:14-30`): Id, Owner, Entry, Picture, World, Kind | — | **No importance, no «pinned» flag.** Active = last laid or touched (`WorldLayer.cs:50-56`). |

So: the importance field exists, is authored per block, is already the one signal for «what matters» (Depth, Guide), and is ready to read through `ShownRule.Importance`. The world ignores it: today the only order is «oldest goes».

## 2. Proposed rule: `WorldKeepRule` (one pure rule, container skeleton)
**Inputs per piece** (facts only; clients never pass an order): `Pinned` (the open page's own item, or the piece the Guide is showing now) · `Snapped` · `Moved` (hand-moved: `Handled`) · `Importance` (1-10 via `ShownRule.Importance(block.tags)`; none = 1) · `Order` (laid, renewed by a touch: = recency = scroll order on a forward read) · `Active` (the newcomer / last touched). **Plus:** the page kind only matters through `Pinned` (item page, Guide) — About/any block page has no pinned piece; space is the arrangement's (`WorldArrangeRule` asks the ladder «who goes next» each time it needs a slot).

**Output:** one order, «who goes back first», used by the arrangement (`Kept`, `Oldest`, hero) and by the verb caps (`WorldBudgetRule.Over`).

**Priority ladder** (top = kept longest):
1. **Pinned** — never sent back while its page is open (or the Guide keeps showing it). If floating, it is the hero; if snapped, it is the gallery's anchor.
2. **Active** — the piece the visitor just brought or touched always gets in (last action wins).
3. **The hero** — stays (§20g B): the pinned one, else the first piece laid. Importance never demotes the hero (stability).
4. **Hand-moved** — stay where the visitor put them, may be covered ~10 % up to the max; sent back only when nothing below them is left, oldest moved first.
5. **Everything else, by importance group** — the Depth groups **1-3 › 4-6 › 7-10**; the lower group goes first.
6. **Tie-break inside a group: the oldest goes first** (= the one the reader left furthest behind). A touch renews a piece's age.
7. Last tie: lower `Order` (deterministic).

**Snapped pieces:** they sit at their real place, not in a gallery slot, so room never sends them back; only the Snap cap does. Cap = **1 snapped besides the pinned one** (keeps MD-196's «1 Snap»; the page's own item does not count). A 2nd unpinned snapped piece replaces the 1st (by the ladder: the 1st is older). Snapped pieces are coverable like the others (§20i).

**Zero config = today:** with no tags every piece is importance 1 → the ladder is «pinned › active › hero › moved › oldest goes» — exactly the current rule plus the pinned item. A developer who never tags gets today's behaviour; one who tags gets the important pictures kept.

Why groups, not 1-10: authors already think in the 3 groups (the Editor's colours, the Depth levels); a 2-vs-3 difference reshuffling the wall while reading would feel random. Why age inside a group: on a forward read, age = distance from what the visitor reads now; scrolling back, the printer already returns the pieces below the dock.

## 3. The flows, step by step (phone portrait: room for ~3 floating)
Page blocks (About): B1 photo imp 1 · B2 photo imp 2 · B3 photo imp 5 · B4 photo imp 6 · B5 3D model imp 3 · B6 photo (no tag = 1) · B7 photo with its own place on the wall (Snap), imp 2.

**F1 · About, floating only, the visitor scrolls the dock**
| Step | Event | Goes back | Visible after (hero first) | Today (oldest goes) |
|---|---|---|---|---|
| 1 | B1 crosses the dock top | — | B1 | same |
| 2 | B2 | — | B1, B2 | same |
| 3 | B3 | — | B1, B2, B3 (overlap 10 %) | same |
| 4 | B4 (imp 6) — no room | B3 (group 4-6, older than B4; B4 is active) | B1, B2, B4 | B2 goes → B1, B3, B4 |
| 5 | B5 3D (imp 3) | B4 (group 4-6) | B1, B2, B5 | B3 goes → B1, B4, B5 |
| 6 | B6 (no tag = 1) | B2 (group 1-3, oldest) | B1, B5, B6 | B4 goes → B1, B5, B6 |
| 7 | scroll back over B5's slot | B5 (printer) | B1, B6; B3/B4 do not come back on their own | same |
| 8 | scroll back over B4's slot (it crosses again) | — | B1, B6, B4 | same |
The 3D model (B5) is one piece like the others: its real-size box, no frame (§20i), same overlap; nothing special about it in the ladder.

**F2 · Item page in the world (the item always stays)**
| Step | Event | Visible after |
|---|---|---|
| 1 | Open the item page of photo P in the world | P (pinned, hero) |
| 2 | Tap two picture pills in its text (L1, L2; the item text has no block tags → 1) | P, L1, L2 |
| 3 | Tap L3 | P, L2, L3 (L1 goes: oldest; P pinned) |
| 4 | The Guide shows L1 | P, L3, L1 (L1 pinned by the Guide while it talks; L2 goes) |
| 5 | ‹ back | the page's pieces return to the dock (as today) |

**F3 · Item seen in the world, then the visitor scrolls and more pieces jump out, then a snapped one** (P = the item, snapped at its place)
| Step | Event | Visible after |
|---|---|---|
| 1 | P lays at its place | P (pinned, snapped = the gallery's anchor) |
| 2 | Scroll: B1, B2, B3 print | P + B1 (hero), B2, B3 around it; P may be covered ~10 % |
| 3 | B7 (has its own place) prints | P (pinned, not counted) + B7 at its place; floats re-arranged only if B7's place is in the free area (a relief step) |
| 4 | Another snapped block B8 prints | B7 goes back (1 snapped besides the pinned one); P and B8 at their places |
| 5 | B4 (imp 6) prints — no room | B3 (imp 5) goes; P, B8, B1, B2, B4 |

**F4 · The visitor moves a piece by hand** (continue F1 after step 3: B1, B2, B3)
| Step | Event | Visible after |
|---|---|---|
| 1 | Drags B2 to the right corner | B1, B3 laid; B2 Fixed where put |
| 2 | B4 prints | B4 laid, may cover B2 ≤ ~10 % (up to the max when tight); nobody goes |
| 3 | B5, B6 print — no room | B3 (group 4-6) then B4 go; **B2 stays** (moved) |
| 4 | B7 (floating) arrives — no room | B5 goes (oldest of group 1-3); B1, B2 (moved), B6, B7. Only if B1 + the newcomer still had no slot would B2 go (last resort); never the newcomer |
| 5 | ✕ on any piece | that one returns to its dock thumb; nothing re-enters on its own |

**F5 · Depth (visitor setting) Quick** — blocks with importance 4-10 are not on the page, so B3/B4 never print: the world holds only 1-3. No extra code: the printer only sees shown blocks.

## 4. The 6 dimensions
- **Design:** no new look. The hero keeps its size; a piece going back flies to its dock thumb as today. One rule to read on the demo: «the page's own item stays; important pictures stay longer; the oldest of the same importance goes first».
- **Code:** `Wall/Runtime/Rules/World/WorldKeepRule.cs` (pure, EditMode table) = the ladder above → `Rank(pieces)`. Used by `WorldArrangeRule` (`Kept`, `Oldest`, hero choice: an input `Rank` per piece, default = by age) and `WorldBudgetRule.Over` (lowest rank of the verb, pinned not counted for Snap). `WorldItem` gains `Pinned` and `Importance` (runtime only); `WorldLayer.Arrange` hands them in. Clients only pass facts: the Card/About printer sets `Importance = ShownRule.Importance(block.tags)`, the item page sets `Pinned` on its item, the Guide pins what it shows. No client sorts or sends back (`WorldOwnerGuardTests` + one guard line: no client calls `Return` for room).
- **Editor:** reuse the existing block row `places.a-poi.card.a-block-s-importance` — no new field; its help gains «… and which pictures stay in the world when there is no room». 1.2.8 › At once: one passive row «Which stay» (the ladder in one line) + ▶ demo «Who stays» (F1/F3/F4). 2.5: nothing.
- **Data:** no new key. Reads `card.blocks[].tags.imp` (exists).
- **Settings:** no new visitor key. The visitor's Depth already narrows what can print (F5); Reduce motion as today. A «keep my pieces» toggle is not needed: moved pieces already stay.
- **Navigation:** pinned lasts while its page is open; leaving the page returns its pieces (`ReturnAll(owner)`, as today); a piece that is already in the world when its item page opens is pinned in place (no re-fly). ‹ order unchanged.

## 5. Fit with 8f2
8f2 is mid-build (working tree: hero = index 0, `Oldest` by index, moved = `Fixed`). Adding pinned/importance/snap cap now would grow an M round already past its go.
- **Fold in now (near zero cost):** one seam only — `ArrangeInput` takes an optional rank per piece (default = laid order), and `Kept` / `Oldest` / the hero read it instead of the index. Tests unchanged (default = today).
- **Follow-up `U-WC2-SELECT-1` (S, after 8f2):** `WorldKeepRule` + table tests (F1-F5 as EditMode cases, a planted case per ladder step), `WorldItem.Pinned/Importance`, `WorldBudgetRule` through it (Snap: pinned not counted), demo «Who stays», the passive row + help text. The clients (About printer, item page, Guide) pass the facts in their own rounds (§19b).

## 6. Questions for the developer (recommendation followed until answered)
1. **Importance or order on the About?** Rec: **importance first, by its 3 groups (1-3 › 4-6 › 7-10), then order (the oldest of a group goes first)**. Untagged pages behave as today.
2. **On the item page the item always stays?** Rec: **yes** (pinned, hero or anchor); the same for the piece the Guide is showing.
3. **The hero (main piece) when a more important one arrives later?** Rec: **the hero stays** (§20g B, stability); importance ranks only the others. The developer controls it by block order.
4. **A second snapped piece?** Rec: **1 snapped besides the pinned one** (keeps MD-196); alternative: one per place, all coexist (more on the wall, more clutter).
5. **Hand-moved pieces?** Rec: **stay, can be covered ~10 %, go back only as the last resort (oldest moved first)**; the newcomer always gets in.
6. **A piece sent back: come back by itself when room frees?** Rec: **no**; it re-prints when its block crosses the dock again, or a tap on its thumb.
7. **Does a touch renew a piece's age?** Rec: **yes** (it is what the visitor is looking at).
8. **A developer switch per page («by order» / «by importance»)?** Rec: **no switch in v1**; leaving the importance empty already gives «by order».
9. **Other signals (block emphasis «featured», media «highlight», 3D bonus)?** Rec: **no**, one signal (importance) only; 3D is a piece like any other.
10. **When?** Rec: **seam in 8f2 now, the rule in `U-WC2-SELECT-1` (S) right after 8f2.**
