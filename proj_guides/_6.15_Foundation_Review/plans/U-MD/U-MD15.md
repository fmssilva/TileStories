# U-MD15 · DC round: the 6 adaptations, the bar of 6 and Sub-row Off, every DC piece touched · M · skin (+ small engine) · after U-MD10
Shared rules + names: `_README.md` §1-§5. Gate: U-MD10 done (World page, pieces in the world); look source = LY-MD prints when validated + the DC prints as built (MD-275). Owner of the work: the DC domain's pieces, adjusted, never duplicated (MD-279).

## Goal
- **The 6 DC adaptations** (MD-260):
  1. Max height of the floating guide panel on a world page (wall ≥ 40 % in view).
  2. The guide's Mini sits on the dock's top edge.
  3. `MascotPresence` gets a world place beside the piece (U-DC21).
  4. The Guide button inside the item bar (size DC-57).
  5. «Show» a piece in the world (DC-156: gold corners on the piece; the Azu beside it).
  6. Media stops in the tour (MD-259, Guide's: here only the DC side, the card bar's step to Media).
- **Guide panel on world pages** (MD-258 A): the Guide button opens the DC guide panel (Panel › CTA/Live, DC-41/43) **over the dock** (the dock stays under at the same height; ⌄ returns it to the button); the wall stays in view above; explaining in the world = DC-85: the panel folds into the guide's Mini on the dock's top edge and the Azu goes to the wall beside the thing with the gold corners.
- **The bar of 6 and Sub-row Off** (DC-16 / DC-25 refined by MD-129/228): the card bar = Guide · About · Stories · Media · Games · Visit; the Media Sub-row leaves the bar (Off by default; the Media page's filter replaces it).
- **DC pieces as built** (MD-275): every Media page uses the DC's guide panel, Avatar button, Mini, show, hand, lit line; Media mockups' guide drawings are sketches only.

**Done =**
- **Prints:** world page with the guide panel over the dock (wall ≥ 40 %), folded Mini on the dock edge + the Azu beside a piece with gold corners, Guide button in the item bar, the card bar of 6 without Sub-row; DC's own scenes before/after (no regression).
- **The list of DC pieces touched** (below) ticked one by one with its block and test.
- **Fixtures** green in the copied XML.

## Decisions (verbatim, ticked)
- [x] MD-258 · Painel do Guia nas páginas no mundo (comentário 11): recomendado A: o Botão Guia abre o painel do guia do DC (Panel › CTA/Live, DC-41/43) POR CIMA da doca, a tapá-la (a doca fica por baixo à mesma altura; ⌄ devolve-o ao botão), a parede continua à vista por cima; conversa = o painel; explicar no mundo = DC-85: o painel dobra no Mini do guia, pousado na borda de cima da doca, e o Azu vai para a parede ao lado da coisa com os cantos dourados (DC-156); B a doca vira o chat (duas funções na mesma folha) e C painel no topo sobre a parede (tapa a parede, longe do polegar) = analisadas · Editor nada novo (4.3 › The guide on a card fica) · rec. · MD15 (comentário 11)
- [x] MD-260 · Ronda de adaptação do DC (lista, não feita aqui): 1 altura máx. do painel flutuante numa página no mundo (parede ≥ 40 % à vista) · 2 sítio do Mini do guia na borda de cima da doca · 3 `MascotPresence` com lugar no mundo ao lado da peça (U-DC21) · 4 o Botão Guia dentro da barra de itens (tamanho DC-57) · 5 «mostrar» uma peça no mundo (DC-156) · 6 paragens de média no tour (MD-259) · recomendado: sim, uma ronda curta do DC depois do doc final da Média · rec. · MD15
- [x] MD-275 · Guia IA nas páginas da Média = as peças já feitas no DC (painel do guia, botão Avatar, Mini, mostrar, mão, frase acesa); os desenhos do Guia nas maquetas da Média são só esboço; nunca uma segunda versão · Dev 12 dez «usar o que já está feito do domínio DC» · dono DC
- [x] MD-279 · Merge com o DC: cada bloco U-MD confirma o que o DC já construiu (U-DC4..22) e ajusta em vez de duplicar; a ronda de adaptação (MD-260, U-MD15) lista cada peça DC tocada · Dev 12 dez

### ID checklist
- **Applied here:** MD-258 A; MD-260 1-5 (6 = Guide's tour stops, MD-259, out: only the card bar step here); MD-275 (rule of every block, closed here by the list); MD-279 (the list below, built from every U-MD packet).
- **N/A:** MD-258 B/C (options not taken).

## DC pieces touched across U-MD (MD-279: one line each, the block that adjusts it)
| DC piece (path) | Touched in | How |
|---|---|---|
| `Guide/Runtime/Ask/Screen/GuidePanelView.cs` | U-MD15 | max height on world pages; over the dock; fold to Mini |
| `Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs`, `AvatarSlots.cs` | U-MD3, U-MD15 | the Avatar in the dock head / item bar (DC-57 size); credit beside it (U-MD6, MD-320) |
| `Services/Runtime/Ui/Components/Mini/TsMini.cs`, `Card/Runtime/Audio/Screen/CardMiniFace.cs` | U-MD7, U-MD15 | the Media face (U-MD7); the guide's Mini on the dock edge (U-MD15) |
| `Services/Runtime/Ui/Components/Show/TsShowFrame.cs`, `Services/Runtime/Ui/Show/ShowTargetRegistry.cs` | U-MD11, U-MD12, U-MD15 | picture links; `m:`/`p:` resolver; show in the world |
| `Services/Runtime/Ui/Components/Show/TsDemoHand.cs` | U-MD12, U-MD14 | Best of hand demo; Page help |
| `Services/Runtime/Ui/Components/Type/TsReadAlong.cs` | U-MD11 (DC wires) | printer on About; Read along above the dock |
| `Guide/Runtime/Mascot/MascotPresence.cs` | U-MD15 | world place beside the piece (U-DC21) |
| `Card/Runtime/Sheet/Screen/CardShowMark.cs` | U-MD12 | gold corners on `m:` targets |
| `Card/Runtime/Sheet/Screen/PoiCardSheetView.cs` | U-MD3 | client of `TsSheet` (one sheet) |
| `Card/Runtime/OnWall/World/CardOnWallView.cs` | U-MD10 | grows into the World page host |
| `Card/Runtime/Blocks/Media/GalleryBlockView.cs` | U-MD12 | Best of look; taps open the item page |
| `BeforeAfterBlockView`, `AudioGuideBlockView` (Card blocks) | U-MD6, U-MD7 | records move (MD-303); views open Media |
| `MediaFrame` / `ZoomPanSurface` / `PictureViewer` | U-MD6 | → `TsMediaFrame` client; pinch → `PinchRule`; viewer = Full |
| `TimelineBlockView` | U-MD5 | client of `TsTimeline` |
| card players (`CardVideoService`, `CardAudioService`, `CardAudioPlayer`, coordinators) | U-MD7 | move to Media Playback |
| `Card/Runtime/Navigation/BuiltInFamilies.cs`, `CardNavModel.cs`, `Services/Runtime/Ui/Components/Nav/SubRowView.cs` | U-MD9, U-MD15 | `animate` family (U-MD9); bar of 6, Sub-row Off (U-MD15) |

## Depends on (built)
- DC (U-DC4..22): the pieces above; `GuideShowDirector`, `GuideVoiceService`.
- U-MD3 dock (`TsSheet`, `TsItemBar`), U-MD10 World page + `WorldPieceHost`.

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named».
- **Doc final:** the Guide rows; the DC adaptation list.
- **R12** («R12 · 6 · Onde vai o painel do Guia · Versão recomendada A «por cima da doca»»): `m15_gui_a` (recommended: the DC panel over the dock), `m15_gui_show` (Mini on the dock, the Azu on the wall), `m15_gui_b`, `m15_gui_c` (options).
- **DC prints as built** (U-DC4..22 TestEvidence): the guide panel, Avatar, Mini, show frame, hand.
- **Doc final step 3** (`m14_gal_s`): the bar of 6.

## Lab source to port
- None new: the DC pieces are already in Unity (MD-275).

## Unity today
- **Exists, change:** every piece in the table (U-MD15 rows): `GuidePanelView` (max height rule, `PagePlace.World` aware), `MascotPresence` (world place: a `w:`/`m:` anchor + side), `AvatarSlots` (item bar slot), `BuiltInFamilies`/`CardNavModel` (bar of 6: Guide · About · Stories · Media · Games · Visit), `SubRowView` (Media Sub-row default Off; the row stays for other users, MD-129).
- **New (small):** `Guide/Runtime/Rules/GuidePanelHeightRule.cs` (pure: `(screen h, dock h, place) → panel max h` so the wall keeps ≥ 40 %).

## Data
- **F:** wall ≥ 40 % in view; Sub-row Off.
- **A:** `card.json › nav.sub_row` (Off default, DC-25 refined); `guide.json › panel.world_max` (40 %).
- **V:** none.

## Editor
- **4.x Card › Navigation bar:** the 6 items; Sub-row (Off default) row note «the Media page's filter replaces it».
- **7.x Guide › Panel › On world pages:** Max height (wall ≥ 40 %).
- **Index change:** `guide.panel.on-world-pages`; counts + EDITOR_INDEX.md.

## Steps
1. `GuidePanelHeightRule` + tests; bar of 6 + Sub-row Off (Card data + Editor).
2. Panel over the dock; fold to Mini on the dock edge; `MascotPresence` world place; Guide button in the item bar.
3. Show a piece in the world (gold corners + the Azu beside).
4. Walk the table: each piece's own DC tests green.
5. Visual walk, then tests.

## Visual walk
1. World page + Guide button: the panel over the dock, the wall ≥ 40 % above; ⌄ returns. [print + measure]
2. «Explain this»: the panel folds to the Mini on the dock edge; the Azu beside the piece; gold corners. [strip]
3. Item bar with the Guide button at DC-57 size. [print]
4. The card bar of 6; Media without Sub-row; DC scenes unchanged. [prints before/after]

## Tests (feature tier)
- **EditMode, new:** `GuidePanelHeightRuleTests`.
- **EditMode, kept green:** `BuiltInFamiliesTests`, `CardNavModelTests`, `MascotPresenceTests`, `ShowTargetRegistryTests`, `GuideShowRuleTests`, `TsReadAlongApiTests`, `EditorRowBindingTests`.
- **PlayMode, new:** `GuideOnWorldPageSceneTests` (real taps: Guide button, ⌄, explain → fold).
- **PlayMode, kept green:** `GuideShowSceneTests`, `GuideVoiceServiceTests`, `TsAvatarButtonViewTests`, `TsReadAlongViewTests`, `MiniSceneTests`, `ShowFrameSceneTests`, `PoiCardSceneTests`.
- **Planted break, seen red once:** the panel covers > 60 % on a world page → `GuidePanelHeightRuleTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.GuidePanelHeightRuleTests","TileStories.Editor.Tests.BuiltInFamiliesTests","TileStories.Editor.Tests.CardNavModelTests","TileStories.Editor.Tests.MascotPresenceTests","TileStories.Editor.Tests.ShowTargetRegistryTests","TileStories.Editor.Tests.GuideShowRuleTests","TileStories.Editor.Tests.TsReadAlongApiTests","TileStories.Editor.Tests.EditorRowBindingTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.GuideOnWorldPageSceneTests","TileStories.Tests.GuideShowSceneTests","TileStories.Tests.GuideVoiceServiceTests","TileStories.Tests.TsAvatarButtonViewTests","TileStories.Tests.TsReadAlongViewTests","TileStories.Tests.MiniSceneTests","TileStories.Tests.ShowFrameSceneTests","TileStories.Tests.PoiCardSceneTests"]`

## Risks / traps
- Never a second guide panel, Mini or hand (MD-275): adjust the DC piece; its DC tests stay green.
- Bar of 6 changes every card: DC's card scenes re-printed before/after.
- `CardMiniFace.cs` is being edited in the working tree by the current Unity owner (12 Dec): rebase on it.

## Out of scope
- Tour media stops (Guide, MD-259). Guide conversation content.

## Report
round-close + ID checklist + the DC pieces table ticked + visual-walk table + prints `TestEvidence/U-MD15/` + XML.

## LY-MD notes
- The panel over the dock in light and dark; the Mini on the dock edge against light tiles.

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- New lines here: MD-347 (the Guide button always present and the DC Mini, checked before the skin), MD-358 (Animate family after Media; its place in the bar of 6 here, with DC-16 ↔ MD-228).

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-20, md-25 (+ the card screens in `proj_guides/domains/detail-card/`). Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).
