# U-MD3b · One sheet, the skin: the card on `TsSheet`, the dock's thin head and free height, the Sheet page · L · skin
Brief for one worker round (**Opus**). The card's sheet (`PoiCardSheetView`, 948 lines, about 60 fixtures) becomes a client of the App tab's `TsSheet` behind before/after prints. `TsSheet` gains:
- the dock's parts (free height, Peek 3 cm, the thin head with its states, the progress edge, the handle toggle);
- the Sheet page template;
- the per-block dock rows.

Read it whole first. Then read:
- `U-MD3.md` (the packet, with its updates of 12 and 13 Dec: binding where they differ; this brief is binding over all, and MD-599 takes three of its parts to U-MD10);
- `U-MD3a_go.md` (built f775e94: `SheetStopRule` in Services + `SnapFree`, `DockHeightRule`, `DockHeadRule`, `PagePlaceRule`, `CardDockRule`, dock data, 4.3 row);
- `U-MD6b_go.md` (`PageView`, `TsPanelBar`, `TsItemBar`, as built);
- `_ledger.md`; `proj_guides/domains/media/arquivo/decisions.md`: the lines below and MD-597..606 (MD-L3); `detail-card.md` DC-300..327 (the card as it is today: hero follows the stop DC-324/325, DC-326, DC-327).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: sheet + diff list), `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Card --focus Runtime/Sheet Runtime/Rules/Sheet Editor`
- `python tools/ctx.py Services --focus Runtime/Ui/Components/Surfaces Runtime/Ui/Screens Runtime/Data`

Never raise a cap.

**Runs after** U-MD2b (MD-606). md-10's head row is U-MD2b's Segmented Compact + Field button, so the head sheet compares like with like. Never together with U-MD12, U-MD5a or U-MD8b (one Unity owner).

## Look reference (`tools/sheet.py`; the mockup is the skin, never the Lab)
- Canonical print **md-10** (`proj_guides/domains/media/screens/md-10-dock-head.jpg`), the R13 halves (right). It shows:
  - grab zone 12 pt (handle 36 × 4 pt, 4 pt from the top) + one row 40 pt (44 hit) + 8 pt = content at 60 pt;
  - no plate round the row; sides 16 pt;
  - no «Media · 12» label; no Compose in the head.
  - The R12 halves (left) are the superseded look: never build them.
  - Looks: `ly_dock_300_pd`, `ly_dock_300_yl`, `ly_dock_300_yd`.
- **The card:** no new look. Its prints at Peek / Half / Full, landscape side sheet and tablet are **identical before and after** the merge. The reference is the card as committed (0051cf4), read with the DC canonical screens (`proj_guides/domains/detail-card/screens/`). Any difference → stop, report both prints.
- Sheet: `python tools/sheet.py proj_guides/domains/media/screens/screens.json --unity-dir <your prints> --out <scratch> --only md-10`, with a diff list (same / not yet → block / wrong → fixed).
- **md-15** (About in the dock) and **md-28** (the dock grid that shrinks) are **not** this round: About adopting the Sheet page is DC/U-MD10, and the grid is U-MD4b. Read them only to check that the head and the height events serve them.
- **No current print:**
  - the head's PageControls state with the 3 pt progress edge (MD-266/267; read `m16_abt_w`, `m16_wall_w` in `md2_media.html` R13);
  - the 200 ms cross-fade (MD-309);
  - free height resting between 3 cm and half.
  Mark each «no print: lines X» in the report.

## Goal
1. **The card on `TsSheet`** (Dev 12 Dec «uma só folha», MD-311):
   - `TsSheet` owns the surface, the drag, the stops (`SheetStopRule`) and the head chrome.
   - The card keeps what is the card's: hero, foot, takeover, full view, nav, show-on-wall, the peek header, the page chrome of DC-312/320/324/325/326.
   - The card keeps its stops (Peek · Half · Full), so free height stays off for it on screen.
   - Today's numbers stay; no behaviour change hides in the move (packet «Risks»).
2. **`TsSheet` as the dock**, with each part also on the Component Gallery «Sheet» page:
   - **free height** (`FreeHeight` on, MD-191/400): a slow release rests anywhere between 3 cm and half through `SheetStopRule.SnapFree`; a flick snaps;
   - **Peek 3 cm** stop (MD-164);
   - **handle tap** = `DockHeightRule.Toggle` (block height ↔ half);
   - **`HeightCm(block)`** remembered for the visit (V `dock.height[block]`); events `StopChanged`, `HeightChanged` (the grid listens in U-MD4b);
   - **thin head** (MD-264): `Head` Thin (default) · Roomy (`design.json › templates.sheet_page.head`);
   - **head states** from `DockHeadRule.Of` (FilterRow · PageControls · None), cross-fade 200 ms (MD-309), the 3 pt accent progress edge on the top edge while the page plays (MD-266/267);
   - **the row sticks flush** to the main bar, with no gap (MD-337).
3. **Sheet page template** (1.2.8, MD-226/257/264): `PageView` gains the `SheetPage` form on `TsSheet` (head row + content). It has the same head parts as the item page (`TsPanelBar`, U-MD6b). The Screen ‖ Wall disc is always in its head (MD-278), drawn by `PagePlaceRule` (built). With no World host yet, `worldAvailable` = false and the disc does today's card «show on wall» (MD-599).
4. **List-row end buttons** (MD-342/393): the disc at the row's end sits 8 pt inside the row content's edge, in one column across rows and the dock head (a `TsListRow` trailing rule, App tab).
5. **Per-block rows 3.3.6** (MD-399/419 left them here): a block's «Dock height (cm)» (`blocks[i].dock_cm`, -1 = its family's) and «On the wall» (`blocks[i].on_wall`, "" · on · off; Visit read only «Screen only»).
   - Each has its live reader through `CardDockRule`.
   - The three `LiveSyncFieldMatrixTests` exclusions for dock data (MD-418) go; the `pois[].media` exclusions stay (MD-422; their reader is Media's).

**Moved out (MD-599):** `TsOrnament`, `OrnamentAnchorRule`, `CommandRowsRule` and the World place host (`CardOnWallView` → `PageView` World) go to **U-MD10**.
- On screen the item page's commands are MD-475's two floors with the base bar (built in U-MD6b), so the button tab has no screen client and `CommandRowsRule`'s screen job is superseded (MD-475 replaces MD-253/254).
- The tab, its anchor and the world host only have a client in the World page.

**Not here:** the gallery grid in the dock (U-MD4b); About/Stories/Games on the Sheet page (DC and their domains); the Guide panel's world ceiling and the Mini's seat (U-MD15, MD-569); the tablet 60 % panel (MD-33).

**Done =**
- card prints identical before/after (diff per print);
- the md-10 sheet judged;
- the no-print states printed and listed;
- Editor rows in dark-skin prints;
- the filters green in the copied XML.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- [ ] Dev 12 dez «uma só folha» and MD-59, 65, 82, 95, 125, 145, 164, 174, 182, 191, 194, 198, 203, 223, 226, 227, 229, 247, 251, 253, 256, 257, 264, 266, 267, 272, 278, 301, 304, 309, 310, 311: verbatim in `U-MD3.md` «Decisions»; tick each there.
- [ ] MD-335 · Botões e estados (…) = só os tokens e elementos da tab App; nenhum estilo local · dev 12 dez · todos os blocos
- [ ] MD-337 · Linha de filtros fixa ao rolar para encostada à barra principal, sem espaço entre elas · dev 12 dez · LY-MD 2b + U-MD5
- [ ] MD-342 · Botões das listas e secções da doca alinhados à direita · dev 12 dez · LY-MD 2b + U-MD3
- [ ] MD-387 · Página do item, duas linhas de botões (estudo MD-344, versão B) (…) → afinada por MD-475 (built U-MD6b).
- [ ] MD-393 · Botão no fim de uma linha de lista (MD-342): o disco encosta à borda do conteúdo da linha (8 pt), na mesma coluna em todas as linhas e na cabeça da doca · rec. · LY-MD (12 dez)
- [ ] MD-398..402 (U-MD3a split, dock data, free height, head state, page place): built engine; this round is their skin.
- [ ] MD-418 · Dados da doca (…) sem leitor em curso até ao U-MD3b → `LiveSyncFieldMatrixTests` ganha 3 exclusões com razão (…) · U-MD3a
- [ ] MD-419 · Editor 4.3 › «Dock Height By Family (cm)» (…) ver 3.3.6 (por bloco) fica para o U-MD3b · U-MD3a
- [ ] MD-420 · (…) `DockHeightRule.PtPerCm` = `WorldSizeRule.DpPerCm`, fixada por um teste de igualdade — fundir as duas = lista de limpezas do coordenador · U-MD3a → kept (cleanup list; never here).
- [ ] MD-475 · Página do item, dois andares (…) substitui MD-253/254 «uma linha quando cabe» · MD18 → the reason for MD-599.
- [ ] MD-482 · Novo elemento da tab App «Panel bar» (…) cabeça do dock e das páginas cheias (Opaque) (…) · MD18 → the Sheet page head uses `TsPanelBar` Opaque.
- [ ] MD-569 · O Mini do Guia nas páginas da Média (…) página no mundo / doca com pouco espaço → por cima da barra principal (…) dono `GuidePanelHost`, U-MD15 → later (U-MD15).
- [ ] MD-570 · O U-MD6b leva a parte «página do item» do U-MD3b (…) → done in U-MD6b.
- [ ] MD-598, MD-599, MD-606 (MD-L3; media.md).
- [ ] DC-324, DC-325, DC-326, DC-327 (the card's hero, start rows and media column as built): kept identical.

### How the lines land here
- **Applied:** Dev 12 Dec one sheet; MD-191/400, 164 (Peek 3 cm), 264, 266/267 (head row + progress edge), 309, 337, 342/393, 226/257 (Sheet page only), 278 (the disc on the Sheet page head), 301 (`place.last` read by the disc), 304 (`templates.sheet_page.head`), 311 (sheet), 399/419 (3.3.6 rows), 418 (exclusions out), 482 (head = Panel bar Opaque), 598, 606.
- **Moved to U-MD10 (MD-599):** MD-229, 251, 253 (world tab), 256/267 anchor part, 311 «cartão na parede = anfitrião da World page», 164/203/223 Ornament parts.
- **Done elsewhere:** MD-247/272 (U-MD6b item bar), MD-310 (U-MD6b page back), MD-59/198 (Guide button first in the bar).
- **Later:** MD-569 (U-MD15), MD-257 clients (DC, Stories, Games), md-15 and md-28 (U-MD10, U-MD4b).
- **N/A, superseded:** MD-95, MD-174, MD-253/254 on screen (→ MD-475).

## What exists
| Piece | State |
|---|---|
| `TsSheet` (91 lines: stops peek/half/full, grabber 36 × 5 in 48, title, line, body, `StopChanged`) | existe: Services/Runtime/Ui/Components/Surfaces/TsSheet.cs; used by `MainScreenHost`, `GuideOptionsSheet`, Component Gallery |
| `SheetStopRule` + `SnapFree` | existe: Services/…/Surfaces/SheetStopRule.cs (U-MD3a) |
| `DockHeightRule` (Clamp, Toggle, DefaultCm, PtPerCm), `DockHeadRule.Of` | existe: Services/…/Surfaces (U-MD3a); no runtime caller yet |
| `PagePlace`, `PagePlaceRule.Open/Toggle` | existe: Services/Runtime/Ui/Screens (U-MD3a) |
| `CardDockRule` (FrameworkCm, CmOf, OnWall) + `CardDockRows` (4.3 by family) | existe: Card/Runtime/Rules/Sheet, Card/Editor (U-MD3a) |
| `PoiCardSheetView` (own surface, drag, stops via `SheetStopRule`) | existe: Card/Runtime/Sheet/Screen/PoiCardSheetView.cs (948 lines) |
| `PageView` (page shell: `PageTopBar`, page area, path list, media scope) | existe: Services/Runtime/Ui/Screens/PageView.cs (U-MD6b-1) |
| `TsPanelBar` (Gradient · Opaque · Glass), `TsChevron`, `TsListRow` (Expanded, About, Progress) | existe: Services/Runtime/Ui/Components (U-MD6b, U-MD7b) |
| `CardOnWallView` | existe: Card/Runtime/OnWall/World (not touched: U-MD10) |
| Sheet page template, thin head, free height in a view, 3.3.6 block rows | nada encontrado: `SheetPage\|ThinHead\|FreeHeight\|HeightChanged\|dock_cm` outside data/rules under `Framework/**` |

## Files
- change:
  - `Services/Runtime/Ui/Components/Surfaces/TsSheet.cs` (+ its USS);
  - `Card/Runtime/Sheet/Screen/PoiCardSheetView.cs` (client);
  - `Services/Runtime/Ui/Screens/PageView.cs` (SheetPage form);
  - `Services/Runtime/Ui/Components/Lists/TsListRow.cs` (end column, MD-393);
  - `Services/Runtime/Data/AppDesignSettings.cs` (`AppTemplatePicks templates.sheet_page.head` if absent; check first);
  - `Card/Editor/CardDockRows.cs` (3.3.6 rows);
  - `PoiEditor/Tests/EditMode/LiveSyncFieldMatrixTests.cs` (dock exclusions out);
  - Component Gallery «Sheet» page.
- create: tests below.
- Never: `Card/Runtime/OnWall/*`, `Media/Runtime/Preview*`, `Media/Runtime/Page/Pieces/*`.

## Index change (applied by the Architect at the go)
- `app.design-system.templates.sheet-page`, `.sheet-page-head` (Thin default · Roomy).
- `app.design-system.ui-components.sheet-free-height` (read only: 3 cm to half; Peek 3 cm).
- 3.3.6 «Card» (`places.a-poi.card`): rows `places.a-poi.card.block-dock-height` and `.block-on-the-wall` (per block; ids proposed, the Architect confirms).
- The 1.2.8 unity column = «`PageView` Sheet page + Item page (Services/Runtime/Ui/Screens), `TsSheet`».
- The ornament rows (`ui-components.ornament`, `.ornament-placement`) stay unproposed until U-MD10 (MD-599).
- Counts + `EDITOR_INDEX.md`.

## Steps
1. **Before prints** of the card at Peek / Half / Full / landscape side / tablet (Premium light, then the four looks at Half). Keep them in scratch.
2. **`TsSheet` dock parts** with the Component Gallery page (free height, Peek 3 cm, thin head, head states, progress edge, toggle, events).
3. **The card on `TsSheet`**, free height off. After prints, a diff per print, then the sheet fixtures. Not identical → stop.
4. **Sheet page** form on `PageView`; the disc; the sticky flush row; MD-393 end column.
5. **3.3.6 rows** + live readers; exclusions out.
6. md-10 sheet + diff list; walk; tests.

## Visual walk (phone portrait, Premium light first, then the four looks; **dark skin** for Editor rows, default + 620 pt)
1. Card before/after at Peek, Half, Full, landscape side sheet, tablet: identical. [diff per print]
2. Free height on the gallery sheet: rests anywhere between 3 cm and half (measured in cm via `PtPerCm`); a flick snaps; below 0.6 × 3 cm it closes; handle tap toggles. [measured]
3. Thin head: handle 36 × 4 at 4 pt, row 40 pt, content at 60 pt, no plate, sides 16; no row = content at 16 pt. [measured; md-10 sheet]
4. Head states: FilterRow ↔ PageControls cross-fade 200 ms; progress edge 3 pt accent while playing; Reduce Motion = cut. [frames]
5. The row sticks flush under the main bar while scrolling (no gap). [print]
6. List-row end discs in one column at 8 pt from the content edge, the head's disc in the same column. [measured]
7. 3.3.6 rows: a block's Dock height / On the wall change the dock at once; Visit reads «Screen only». [yes/no per row]

## Tests (feature tier)
- **EditMode, new:** `TsSheetDockTests` (free height wiring, toggle, head state classes, progress edge class).
- **EditMode, kept:** `SheetStopRuleTests`, `DockHeadRuleTests`, `DockHeightRuleTests`, `PagePlaceRuleTests`, `CardDockRuleTests`, `CardBoxRuleTests`, `CardChromeRuleTests`, `NavBackRuleTests`, `PageChromeSheetTests`, `LiveSyncFieldMatrixTests`, `EditorRowBindingTests`, `UiKitGuardTests`, `LiteralGuardSpecTests`, `RulePurityTests`, `AssemblyLevelTests`; `SectionSheetRuleTests` (namespace `TileStories.Tests`).
- **PlayMode, new:** `DockSheetSceneTests` (real drags: free height, flick, handle tap, Peek 3 cm; head states).
- **PlayMode, kept** (the merge's guard; run in parts ≤ 15 min, alone, under the heavy lock): `PoiCardSheetDragSceneTests`, `SectionSheetSceneTests`, `PoiCardFullHeightSceneTests`, `CardTopFormatsSceneTests`, `FormatsSceneTests`, `PoiCardLayoutSceneTests`, `PoiCardSceneTests`, `PoiCardNavBarSceneTests`, `GuidePanelPlacesTests`, `MiniSceneTests`, `ComponentKitViewTests`, `MediaItemPageSceneTests`.
- **Planted break, seen red once:** `TsSheet` snaps a slow release with free height on → `DockSheetSceneTests` red.
- **Filters:**
  - EditMode `TileStories.Editor.Tests`: `["TileStories.Editor.Tests.TsSheetDockTests","TileStories.Editor.Tests.SheetStopRuleTests","TileStories.Editor.Tests.DockHeadRuleTests","TileStories.Editor.Tests.DockHeightRuleTests","TileStories.Editor.Tests.PagePlaceRuleTests","TileStories.Editor.Tests.CardDockRuleTests","TileStories.Editor.Tests.CardBoxRuleTests","TileStories.Editor.Tests.CardChromeRuleTests","TileStories.Editor.Tests.NavBackRuleTests","TileStories.Editor.Tests.PageChromeSheetTests","TileStories.Editor.Tests.LiveSyncFieldMatrixTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.LiteralGuardSpecTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Tests.SectionSheetRuleTests"]`
  - PlayMode: `["TileStories.Tests.DockSheetSceneTests","TileStories.Tests.PoiCardSheetDragSceneTests","TileStories.Tests.SectionSheetSceneTests","TileStories.Tests.PoiCardFullHeightSceneTests","TileStories.Tests.CardTopFormatsSceneTests","TileStories.Tests.FormatsSceneTests","TileStories.Tests.PoiCardLayoutSceneTests","TileStories.Tests.PoiCardSceneTests","TileStories.Tests.PoiCardNavBarSceneTests","TileStories.Tests.GuidePanelPlacesTests","TileStories.Tests.MiniSceneTests","TileStories.Tests.ComponentKitViewTests","TileStories.Tests.MediaItemPageSceneTests"]`
  - Check each name's namespace in its file before a run.

## Out of scope
- U-MD10: ornament, anchor, command rows, the World host, the world piece.
- U-MD4b: the grid in the dock, md-28.
- DC/Stories/Games on the Sheet page; md-15 adoption.
- U-MD15: the Mini's seat, the guide ceiling.
- The `PtPerCm`/`DpPerCm` merge (coordinator cleanup list, MD-420).

## Stop condition
- Stop and report when the card prints are identical, the md-10 sheet is judged, the walk is yes and the filters are green.
- A card print changes without a decision → stop, report both prints (never adapt the look).
- A card fixture goes red after the merge and the fix would change card behaviour → stop, report.

## Report
`round-close`, plus:
- the ID checklist;
- before/after card prints + diff per print;
- the md-10 sheet path + diff list;
- the no-print states;
- the `TsSheet` API as built;
- planted-break evidence; XML paths; learning notes.

## Open questions (recommendation taken; go on)
1. The card on screen keeps its stops (free height off) (rec.: the dock is the world's; the developer never asked the screen card to rest freely) vs free height everywhere.
2. With no World host, the Sheet page's disc does the card's «show on wall» of today (rec.) vs a disabled disc until U-MD10.
