# U-GU ledger · Guide lead (live; re-read after a compaction)
Law: `proj_guides/_4.2_TileStories_Lab/design_review/decisions/detail-card.md` (the Guide lines DC-333..367; next free DC-368), with `media.md` (MD-499..545, 566, 569: the Guide on Média pages), `settings-explore-you.md` (SE-14, 16, 17, 22, 27..33, 36, 46: Guide settings), `wall-panel.md` (WP-17, 18, 20, 22, 48, 108, 123, 137: the Mini, give way), `data-homes.md` (DH-01..15). Design: `design_review/dc3_visitar_lugar.html` › `#gu1b` (top) and `#gu1` (below it); prints `design_review/dc3/gu1_*`, `gu1b_*`, `gu1c_*`. Shared rules: `../U-DC/_README.md` §1-§2 (the same standing rules and names map; the Guide is the DC's Guide). Written 14 Dec by the Guide lead. The lead never writes Unity code; the Architect approves, launches, commits.

## The look reference (one table for every block; the sheet tool reads `screens_gu.json` here)
`python tools/sheet.py proj_guides/_6.15_Foundation_Review/plans/U-GU/screens_gu.json --unity-dir <your prints> --out <scratch> --only <id>`. A GU1 print is binding only where GU1b/GU1c did not redraw it (DC-365: «Referência = os prints gu1b, não gu1»). The Minis follow DC-367 **A** (Azu just before the ‹ ⌃ pair): `gu1c_11b_minis_optA.jpg` + `gu1c_10b_mini_show_optA.jpg`. **`gu1b_10b_mini_show.jpg`, `gu1b_11_three_minis.jpg` and frame 4 of `gu1b_10s_chat_snap_strip.jpg` show B (rejected) for the Mini's buttons: read them for everything else, never for the Mini's order.**

| id | Print | Screen | Binding for | Block |
|---|---|---|---|---|
| gu-01 | `dc3/gu1b_01_ra_list.jpg` | AR screen, context panel | the whole panel: head, one list with covers, tags, fade, chips, field, ✦ Selected, Live comet, markers give way | U-GU3 |
| gu-01q | `dc3/gu1_01_ra_rec.jpg` | AR screen (GU1) | only the chips row «What is this wall? · When was it painted?» and the field | U-GU3 |
| gu-02 | `dc3/gu1b_02_card_reading.jpg` | card at Full, panel floating | head «From here» pills, ✦ Out + Selected in the card bar, one Azu, comet | U-GU4 |
| gu-02r | `dc3/gu1_02b_card_rest_gear.jpg` + `domains/detail-card/screens/dc-03-guide-panel-rest.jpg` | card at rest | dc-03 unchanged + ⚙ at the end of the TRY ASKING row | U-GU4 |
| gu-03 | `dc3/gu1_03_gallery.jpg` | Média gallery | pills «Only the Media · From the start»; bar item read through gu-04 (✦ Out) | U-GU4 |
| gu-04 | `dc3/gu1b_04_item.jpg` | Média item page | pills, item bar ✦ Out + Selected, one Azu | U-GU4 |
| gu-05 | `dc3/gu1_05_dock_world.jpg` | dock in the world | the short panel over the main bar (MD-569); bar item read through gu-04 | U-GU4 |
| gu-06 | `dc3/gu1b_06_settings_place.jpg` | ⚙ on the card | the rows and «What I include · what this place has» (the panel's content swapped, DC-343) | U-GU7 |
| st-16 | `design_review/st1s/st1b_08_guide_sheet_link.jpg` + `st1s/st1c_01_all_settings_button.jpg` (the button's form) | ⚙ «Guide settings» in the Guide panel | the title row: «Guide settings» + the «⚙ All settings» button (SE-37) + ⌄; from `plans/U-ST/screens.json` | U-GU7 |
| st-06 | `design_review/st1s/st1c_07_guide_mascot.jpg` | Settings › Guide settings | the mascot cards (U-ST5 draws them; U-GU7 part b gives the stock and the switch) | U-GU7 |
| gu-06b | `dc3/gu1b_06b_settings_inview.jpg` | ⚙ on the AR screen | «what the places in view have» | U-GU7 |
| gu-07 | `dc3/gu1_07_first_step.jpg` | first visit step | one question + [Start · N min] + Skip | U-GU8 |
| gu-08 | `dc3/gu1_08_page_question.jpg` | page question (Média) | «All 12, or just some?» | U-GU8 |
| gu-09 | `dc3/gu1_09_history.jpg` | repeat step | «We saw … earlier» + 4 choices | U-GU8 |
| gu-09b | `dc3/gu1_09b_history_ticks.jpg` | seen ✓ | read with gu-01 (the list is vertical now) | U-GU3 |
| gu-10 | `dc3/gu1b_10_chat.jpg` | chat at full height | head DC-313 + ❚❚, context once, grabber, scroll + top fade, top = 40 % | U-GU5 |
| gu-10s | `dc3/gu1b_10s_chat_snap_strip.jpg` | the grabber in 4 frames | frames 1-3; frame 4 only for «it becomes the Mini» (its buttons: gu-11) | U-GU5 |
| gu-10b | `dc3/gu1c_10b_mini_show_optA.jpg` + `dc3/gu1_10b_shown_on_wall.jpg` (corners) | «Show me on the wall» | Guide Mini A + gold corners | U-GU5, U-GU6 |
| gu-11 | `dc3/gu1c_11b_minis_optA.jpg` | the three Minis + md-24 | the one order (DC-367 A) | U-GU6 |
| md-24 | `domains/media/screens/md-24-media-mini.jpg` | Média Mini | unchanged (check only) | U-GU6 |
| md20-fold | `design_review/md2_media/md20_mini_fold.jpg` | Mini folded into the Guide button (item bar) | ring + ❚❚ badge on the button (MD-531/533) | U-GU6 |

Earlier approved prints each block reads for the parts it keeps (as built in U-DC4..22): `domains/detail-card/screens/dc-03` (card at rest), `dc-04` (chat), `dc-05` (recorder), `dc-06` (Mini), `dc-11` (main panel), `dc-15` (card bar), `dc-16` (offer); `md-20` (Guide on a Média page), `md2_media/md19_mini_a`, `md20_mini_a/b/c`, `md19_show_tile`, `md19_chat_video`.

## Blocks and order (one Unity owner; the Média queue as the Architect wrote it on 14 Dec, Guide blocks in bold)
U-MD4b p1b → U-MD6c → U-MD9b p1 → U-AT2 → **U-ST1 → U-GU1 → U-GU2 → U-GU3** → U-MD5b → U-MD9b p2 → **U-GU6 → U-GU5** → U-DC29 → U-DC27 → **U-GU4** → DA1-1/2 → **U-GU7** (part a after U-ST2 + U-ST4; part b before U-ST5) → **U-GU8**. U-ST1 (the Settings engine, with `VisitorProfile.include`) is the Settings lead's; it sits after U-AT2 in their plan and before U-GU1 here.

| Block | What | Size · kind | Gate (hard / soft) | Model | Status |
|---|---|---|---|---|---|
| U-GU1 | data + pure rules: profile `asked[]` (`include[]` is U-ST1's), guide slice `told[]`, place/zone `cover`, `CoverOf`, `ContextActionsRule`, `VisitListRule`, `IncludeChoicesRule`, `ProfileAskRule`, `ToldRule`, guide.json groups | M · engine | U-AT2 (guards by id), U-ST1 (`include`) | Opus | go-plan ready |
| U-GU2 | Editor rows: 7.5, 7.1.6, 7.4, 3.3.1 Cover, 3.2 Cover | S · Editor | U-GU1, U-AT2 | Sonnet | go-plan ready |
| U-GU3 | the context panel on the AR screen | M · skin | U-GU1 | Opus | go-plan ready |
| U-GU6 | the Minis: one order (DC-367 A), ‹ fold into the button, ↺10 in the card Mini | M · skin + small engine | U-MD9b p2 (item bar free) | Opus | go-plan ready |
| U-GU5 | the chat: scroll, grabber, snap to the Mini, ⌄ → Mini | M · skin | U-GU6 (‹/⌃ on the Mini) | Opus | go-plan ready |
| U-GU4 | part a the card, part b the Média pages: the context panel's page actions; the bar item ✦ Out + Selected | M+M · skin (two rounds) | U-DC29, U-DC27 (card), U-MD4b p2, U-MD9b p2 (pages) | Opus | go-plan ready |
| U-GU7 | part a: the Guide panel's ⚙ = «Guide settings» swapped into the panel (DC-343, st-16) with the rows of `GuideSettingsRows`; part b: the mascot switch («Visitor may choose the guide», default Off) + the extra mascots in the stock | S+S · skin / data | a: U-ST2 (the «⚙ All settings» button), U-ST4 (`GuideSettingsRows`); b: U-GU1, before U-ST5 | Sonnet · Opus | go-plan ready |
| U-GU8 | questions a little at a time, the page question, the repeat step | M · engine + skin | U-GU7 (How deep rows), U-MD4b p2 (gallery filter) | Opus | go-plan ready |
| (U-GU9) | merge `GuideCardStrip` into `GuideMiniFace` (DC-349) | S · cleanup | the developer's OK | — | not planned (named only) |

Why this order: U-GU1 lands its keys after U-AT2 (so the new families and rows are guarded by id once) and after U-ST1 (it reads `include`); U-GU3 touches only the main screen (no Média, no card) so it fits before U-MD5b; U-GU6 needs the item bar after U-MD9b p2 (Animate's bar commands); U-GU4 needs the card's head and rest panel as U-DC29/U-DC27 leave them; U-GU7 needs the Settings piece; U-GU8 last (it needs U-GU7's rows and the gallery filter).

## Names (one owner each; extends the U-DC names map)
| Name | Kind | Path (Framework/…) | Assembly | Block |
|---|---|---|---|---|
| `VisitorProfile.include` | visitor profile field (DC-344/361) | `Services/Runtime/Records/VisitorProfile.cs` | Services | **built by U-ST1** (Settings); the Guide reads it |
| `VisitorProfile.asked` (bool → `List<string>`, migration) | visitor profile field (DC-345) | `Services/Runtime/Records/VisitorProfile.cs` (existe) | Services | U-GU1 |
| `GuideSettingsRows` | the Guide area's rows of the Settings page, one registration file | `Guide/Runtime/Settings/GuideSettingsRows.cs` | Guide | **written by U-ST4, owned by Guide** (approved 14 Dec); U-GU7 reuses the same rows in the panel's ⚙ |
| `MascotProfile.Stock`, `visitor_may_choose` | the mascot catalogue + the wall's switch (SE-43, DC-73, DC-110) | `Guide/Runtime/Mascot/MascotProfile.cs` (existe: Stock = 1 «explorer», `VisitorPickKey` `ts.guide.mascot`, `visitorMayChange` default **true** in code) + `GuideDocument.mascot` | Guide | U-GU7 part b |
| told (DC-347 `told[] {kind, id, depth, interest, at}`) | keys in the visitor slice «guide» (existe: `GuideRegistrations` slice "guide", prefix `ts.guide.`, precedent `ts.guide.tour_place.<id>`); new prefix `ts.guide.told.` + a record `ToldRecord` beside `TourPlace` | `Guide/Runtime/GuideRegistrations.cs`, `Guide/Runtime/Records/TourRecords.cs` (existe) | Guide | U-GU1 |
| `POIData.cover`, `ZoneData.cover` | media id, optional (DC-359) | `Wall/Runtime/Data/PlaceData.cs`, `ZoneData.cs` (existe: the records; the field: nada encontrado) | TileStories.Data | U-GU1 |
| `BlockMediaRule.CoverOf(place)`, `CoverOf(zone, places)` | pure | `Wall/Runtime/Rules/BlockMediaRule.cs` (existe: `PlacePhoto`) | Wall | U-GU1 |
| `ContextActionsRule` | pure: `AskContext.Here` → page actions (DC-341) | `Guide/Runtime/Rules/Ask/` (new) | Guide | U-GU1 |
| `VisitListRule` | pure: places in view + their zone → one ordered list (DC-340/360, seen last, zone «n left») | `Guide/Runtime/Rules/Ask/` (new) | Guide | U-GU1 |
| `IncludeChoicesRule` | pure: section keys (one place, or the union in view) × profile → chips (DC-361) | `Guide/Runtime/Rules/Ask/` (new) | Guide | U-GU1 |
| `ProfileAskRule` | pure: which profile question is next (DC-345) | `Services/Runtime/Rules/Profile/` (new, beside `ProfileRule`) | Services | U-GU1 |
| `ToldRule` | pure: seen? → the 4 choices (DC-347) | `Guide/Runtime/Rules/Tour/` (new) | Guide | U-GU1 |
| `GuideDocument.ladder`, `.guidance`, `ask.context_panel` | guide.json groups (wall file, DH-07) | `Guide/Runtime/Data/GuideDocument.cs` + `Wall/Runtime/WallData/WallDataFileMap.cs` | TileStories.Data | U-GU1 |
| `GuidePanelView` modes context · step · repeat | the one panel (existe: Card · Floating · Mini places, Rows, Chips, Thread, AskBar) | `Guide/Runtime/Ask/Screen/` | Guide | U-GU3/4/5/8 |
| `GuidePanelHost` | the one home of the panel (existe) | `AppShell/Runtime/Main/` | AppShell | U-GU3..8 |
| `GuideShowRule.Fold` | moment Mini → button with the voice on (MD-533) | `Guide/Runtime/Rules/Ask/GuideShowRule.cs` (existe; Fold nada encontrado) | Guide | U-GU6 |

## Cross-domain touches (each block names its own; the owner's lead is told before the go)
- **Média** (lead: Média): the Guide on the gallery, item page and dock (U-GU4 pills, MD-499/500/569); the card Mini face `CardMiniFace` (Card/Audio, drawn on Média pages as md-24) gets ↺10 (U-GU6); the page question filters the gallery (U-GU8, `MediaService.Filter`). U-MD15 (DC round) still owns MD-258/260; U-GU4 takes only the context panel's pills and the bar item's state.
- **Settings** (lead: Settings; their plans `plans/U-ST/`, 46cc7f4): `VisitorProfile.include` is built by U-ST1, the Guide reads it; the Settings page's Guide rows are `Guide/Runtime/Settings/GuideSettingsRows.cs`, written by U-ST4, owned by Guide; the Guide panel's own ⚙ sheet (DC-343, st-16) and the mascot switch + extra mascots are Guide blocks (U-GU7), using U-ST2's «⚙ All settings» button; U-ST5 draws the mascot cards on the Settings page from the stock U-GU7 part b gives (U-ST5 reads the 7.1 switch, never writes a second one). «Show me tips and questions again» (Help and about, SE-17) clears `asked[]` and `told[]` through the Guide's reset (U-GU8).
- **Card** (lead: Guide = DC): the card bar's Guide item (U-GU4), the card at rest ⚙ (U-GU4), `CardNavModel` sections read by AppShell for `IncludeChoicesRule` (U-GU1/U-GU7: read only).
- **Wall** (lead: WC): `WallPanelView.GiveWay` / `MarkerView.SetGivenWay` (WP-137) take the Guide panel's top edge as a box (U-GU3); `ZoneData.cover`, `BlockMediaRule.CoverOf` (U-GU1).
- **App tab** (lead: AT): `TsListRow` gains the cover badge, the type tag and the seen ✓ (U-GU3); the Chevron Primary/Secondary on the Mini (MD-483, U-GU6). Checked against AT1's audit before the go (one owner each).
- **Data homes** (DA1): guide.json is a wall file (DH-07, `Apps/<Wall>/Data/guide.json`); profile and slices are the visitor's (DH-11). Nothing in U-GU moves a file.

## Decisions by block (IDs; each go-plan copies the lines)
- U-GU1: DC-336, 340, 341, 342 (value home, Q1), 344→361, 345 (data + rule), 347 (data + rule), 349 (rule owners), 350 (data), 352→359, 354→361, 355→360, 366; SE-16, SE-33 (cross).
- U-GU2: DC-347 (7.5 ro), 345 (7.1.6), 346 (7.4), 350, 359 (Cover rows), 360/366 (Rows shown, lists).
- U-GU3: DC-192, 313, 333, 337, 339, 340, 342, 347 (✓ in the list), 352, 353, 355, 360, 365, 366; DC-66, 76, 83, 150..154, 289; WP-137.
- U-GU4: DC-190, 192, 339, 341, 342, 343 (⚙ place at rest), 351, 365; MD-499, 500, 512, 569; DC-310.
- U-GU5: DC-85, 197, 291, 313, 342, 348, 356, 362, 363; MD-500, 531.
- U-GU6: DC-76, 83, 310, 357, 364, 367 (A); MD-508, 531, 532, 533, 566→569; WP-17, 18, 20, 22, 108, 123.
- U-GU7: DC-73, 110, 331/332, 343, 344, 354, 361; SE-14, 16, 17, 27, 29, 33, 37, 43, 46 (mascot part, corrected: the pick stays `ts.guide.mascot`).
- U-GU8: DC-199 (order), 335, 336, 345, 346, 347; MD-536; SE-17 (the reset button), SE-22.
- Lines that build nothing: DC-334 (→ 343), 338 (this plan), 358 (the GU1b round), 349's strip merge (U-GU9, needs the developer's OK).

## Open questions (recommendation taken in the go-plans; the Architect may change them)
1. **The 40 % ceiling's one home.** DC-342 names `guide.json › panel.world_max`; the main screen already has `AppShellSettings.main.guidePanel {place, h = 46}` (1.3.4, the panel's height share). Rec.: no new guide.json key; `main.guidePanel` gains `top_min = 40` (% of the screen the panel's top never rises above) read by `GuidePanelView.TopLimit` on every place (main, floating, pages); `h` stays the height cap; DC-342's key name is corrected in a new DC line.
2. **`asked` migration.** bool → list of keys; rec.: read `true` as «all asked» (DC-345), write the list from the first save; the slice keeps its name.
3. **⚙ in the Guide panel: answered** (Settings lead, st-16): the ⚙ swaps the panel's content (DC-343; SE-28's anchored panel is the Home ⚙'s), title «Guide settings» (SE-29) with the «⚙ All settings» button in the title row (SE-37, U-ST2's part).
7. **Extra mascots.** The Lab has five (`lab_src/src/mascot/models.js`: azu, mouse, explorer, poet, soldier, with thumbs and .glb); Unity's stock has the explorer only (stills idle/point/look). Rec.: part b adds the four as stock entries with their face pictures (the thumbs) and the contract's fallbacks for the stills (DC-198), the .glb imported only where the 3D figure needs it (U-DC21 waits the model, 6 Jan); a wall offers them only with «Visitor may choose the guide» On.
4. **Cover default for a zone** (DC-366): the cover of the zone's most important place = the place of the highest `hierarchy_level_key` rank, ties by the zone's own order. Rec. as written.
5. **Visit with me rows shown:** 3 by default (DC-360), 2 by the 7.5 row (DC-366). Rec. as written.
6. **`IncludeChoicesRule` without Card:** Guide never references Card; AppShell hands the rule the section keys from `CardNavModel` (one place) or their union over the places in view. Rec. as written; a place with no card model built yet reads its keys from its card data through the same reader (`CardNavModel.Build` on its blocks, no view).
