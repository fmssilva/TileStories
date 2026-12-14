# U-MD12 · The card and the entries: the Best of block, «wow» blocks, entries by origin, MediaShowTargets · M · engine now · skin after LY-MD
Shared rules + names: `_README.md` §1-§5. Gate: engine open; skin = LY-MD validated. Depends on U-MD1 (`MediaHighlightsRule`, `MediaService.Open(set, item, origin)`), U-MD6 (item page), U-MD4 (gallery).

## Goal
- **The card's Media block = the Gallery block with a new look «Best of»** (MD-141/156): a sentence «Discover every video, animation, 3D model and more about <place>» · 1 big tile + 3 highlights with the type mark · «Explore all 12 ›» → the Media page. The big tile plays the animation/silent video in a loop; the `TsDemoHand` turns the 3D and pans the 360 (3 s, then rests); Reduce Motion or autoplay off = a still poster; paused off screen. Never filters or a bar.
- **Highlights order** (MD-319): animation · 3D · then & now · 360 · video, then starred photos.
- **At most 1 extra «wow» block** (e.g. «Comes alive · 3» playing) when the place has ≥ 2 of a wow kind and the card has ≤ 6 blocks; a poor place (< 4 media) = a simple strip; 3.3.4 › Media blocks on the card: Auto · Best of only · None.
- **Entries by origin** (MD-326 table): every way in calls `MediaService.Open(set, item, origin)` with a `MediaOrigin.Kind`; ‹ and ✕ follow the table.
- **`MediaShowTargets`** registers `m:` and `p:` (and `d:` under `m:`) in `ShowTargetRegistry` (the empty point U-DC15 left), with Reach steps `bar_item` › `tile` (filtered → All first, MD-112; no Sub-row step, MD-129).

**Done =**
- **Prints:** the Best of block (rest, big tile playing, hand demo on a 3D, RM poster), with a wow block, poor place strip; each entry by a real tap with its ‹/✕ result; a guide `show m:` path with the hand. Card before/after (Gallery block's other looks identical).
- **Fixtures** green in the copied XML.

## Decisions (verbatim, ticked)
- [x] MD-112 · Entradas: botão Média → galeria All; bloco → item (‹ volta ao bloco); guia `show` m:/d:/p: → a mão faz os passos (barra › Sub-row ou mosaico; filtrado → All primeiro) e a TsShowFrame no fim; On tap → item sobre a câmara, ‹ e ✕ voltam ao balão; pino/✦ da parede → item, ✕ volta à parede · código `Media/Runtime/Show/MediaShowTargets` (m: d: p:, passos bar_item · sub_row · tile) no `ShowTargetRegistry` (DC-200) · rec. · MD8 · → em parte substituída por MD-143, MD-211 (On tap = as abas; sem passos da Sub-row)
- [x] MD-141 · Bloco «Media» no cartão = o bloco Gallery que já existe com um look novo «Best of»: 1 grande + 3 destaques com marca do tipo + «See all N» → página da Média; nunca filtros nem barra · Editor 5.2 Media looks › The presentation › Gallery layout (+ Best of) · 5.1 registo › Highlight (☆) · código `Card/Runtime/Blocks/Media/GalleryBlockView` (+ look) + `Media/Runtime/Rules/MediaHighlightsRule` (puro) · dados registo › `highlight` (opcional) · rec. · MD9 (comentário 9) · → em parte substituída por MD-156
- [x] MD-142 · Mais blocos «uau» no cartão: no máximo 1 extra (ex.: «Comes alive · 3» a tocar) e só se o lugar tem ≥ 2 do tipo e o cartão tem ≤ 6 blocos; lugar pobre (< 4 médias) = faixa simples · Editor 3.3.4 › Media blocks on the card: Auto (default) · Best of only · None · código `MediaHighlightsRule.Blocks(set, cardLength)` · rec. · MD9 (comentário 9)
- [x] MD-143 · Entradas (grafo atualizado): On tap «About» → cartão (com o bloco Media); On tap «Media» → a galeria logo, sobre a câmara; botão Média → galeria → item; destaque do bloco → item (‹ volta ao cartão); guia e parede → item · código `MediaService.Open(set, entry, origin)` (MD-27) recebe a origem `card_block` · rec. · MD9 (comentário 10) · → em parte substituída por MD-211 (On tap = as abas do cartão)
- [x] MD-156 · Bloco «Media» Best of que convida (look do bloco Gallery): frase «Discover every video, animation, 3D model and more about <place>» · o mosaico grande toca a animação/vídeo mudo em ciclo · a TsDemoHand roda o 3D e faz pan ao 360 (3 s, depois descansa) · «Explore all 12 ›»; Reduzir movimento ou autoplay off = cartaz parado; pausa fora do ecrã; B «Hero reel» e C «Peek carousel» = opções · Editor 5.2 › Gallery layout › Best of › Autoplay (On) · Hand demo (On); a frase em 8 Languages & Terms · código `GalleryBlockView` best_of + `TsDemoHand` (DemoHandRule) + `MediaHighlightsRule` · rec. · MD10 (comentário 7; muda MD-141)
- [x] MD-319 · Ordem do Best of: destaques automáticos pela ordem animação · 3D · então e agora · 360 · vídeo, depois as fotos com ☆ do autor; no máx. 1 grande + 3 (`MediaHighlightsRule.Pick`, U-MD1) · rec. · U-MD packets (colheita R6·4, m9_b_best) · U-MD12
- [x] MD-326 · Tabela de entradas por origem (`MediaOrigin.Kind`): barra do cartão → galeria All (⌄ do cartão) · bloco Best of → item, lista All (‹ volta ao cartão) · See all → galeria (‹ ao cartão) · On tap Media → galeria sobre a câmara (✕ ao balão) · guia show / link → item + moldura no pormenor (filtrado → All primeiro) · pino ou ponto dourado → item, a média desse sítio (✕ à parede) · paragem da visita → a aba no lugar atual · mosaico → item, a lista filtrada (‹ à galeria com o filtro) · rec. · U-MD packets (colheita R5·1, R6·5; junta MD-112, 143, 211, 221) · U-MD12

### ID checklist
- **Applied here:** MD-141 live part + MD-156 (Best of look of the Gallery block; autoplay; hand demo; poster; «Explore all N ›»; options B Hero reel · C Peek carousel as Editor looks); MD-142 (one wow block max; poor place strip; Auto · Best of only · None); MD-143 live parts + MD-326 (entries; origin `card_block`, `see_all`, `card_bar`, `on_tap`, `guide_show`, `link`, `wall_pin`, `tour_stop`, `gallery_tile`); MD-112 live parts (guide `show` m:/d:/p: = the hand's steps, `TsShowFrame` at the end; wall pin → item, ✕ back to the wall); MD-319 (order).
- **N/A: superseded parts:** MD-112 «passos da Sub-row» (→ MD-129) and On tap «item sobre a câmara» (→ MD-211: On tap = the card's tabs; On tap Media = the gallery); MD-141 «nunca filtros» kept, the block layout refined by MD-156.

## Depends on (built)
- Card: `Card/Runtime/Blocks/Media/GalleryBlockView.cs` (247 lines; looks carousel · grid · …; taps open `PictureViewer`), `Card/Runtime/Show/CardShowTargets.cs` (`b:`/`s:`), `CardShowMark`, `CardNavModel` (the bar's Media item), `PoiCardHost`.
- Services: `Services/Runtime/Ui/Show/ShowTargetRegistry.cs` (one resolver per prefix; Reach), `TsDemoHand` + `DemoHandRule`, `TsShowFrame`.
- Guide: `Guide/Runtime/Show/GuideShowDirector.cs` (plays a show path with the hand: tap 0.62 s glide, 0.12 s press, ring), `GuideShowRows`.
- Wall: `WallShowTargets` (`w:`), On tap (`OnTapComposeRule`; tabs = the card's sections, MD-211 is OT's).
- U-MD1 `MediaHighlightsRule.Pick/Blocks`, `MediaService`, `IMediaPort` (Wall's On tap and the Guide open through it).

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named».
- **Doc final:** a steps 1-2 (`m10_b_rec`, `m13_ot_rec`) and the flow's entries; b row «Bloco Best of (cartão)» `m10_b_rec`; f «Passos da mão até um item: bar_item (Media) › tile; filtrado → All primeiro».
- **R7** («R7 · 5 · O bloco Best of que convida a entrar», «O movimento do A (3 fotogramas)»): `m10_b_rec`, `m10_b_reel`, `m10_b_peek`, `m10_b_motion`.
- **R6** («R6 · 4 · O bloco Media no cartão», «R6 · 5 · Os grafos · dados e todas as entradas»): `m9_b_best`, `m9_b_two`, `m9_b_strip`, `m9_g_data`, `m9_g_flow` (the entries table).
- **R5** («Do botão Média ao mundo · fluxos, voltar e profundidade (C4)»): `m8_g_flow` (origin · lands · carousel · ‹/✕ · address and Reach table).
- **R10** («R10 · 5 · O On tap com as abas da doca»): `m13_ot_rec`, `m13_ot_end`, `m13_ot_press` (On tap Media = enter Media; OT's build).

## Lab source to port
- None saved (mockups); the Lab's show paths (DC7) are ported in `GuideShowDirector`.

## Unity today
- **Exists, change:** `GalleryBlockView` gains the look `best_of` (and `hero_reel`, `peek_carousel` options): reads highlights through `MediaService` / `IMediaPort` (Card → Media allowed, MD-314); its taps call `MediaService.Open(set, item, origin: card_block)` (the item page) instead of `PictureViewer` for Best of; the other looks keep the lightbox until the developer moves them.
- **New** (nada encontrado: `class MediaShowTargets|MediaEntryRule|MediaBlocksRule|BestOfLook` under `Framework/**`):
  - `Media/Runtime/Show/MediaShowTargets.cs`: resolver of `m:` (a record: its tile in the gallery, its piece in the item page, its world piece), `d:` under `m:` (a region via `RegionLookupRule`), `p:` (a 3D point/part); Reach `bar_item` → `tile` (if filtered, the step «All» first); registered at boot in the AppShell root next to `CardShowTargets` and `WallShowTargets`.
  - `Media/Runtime/Rules/MediaEntryRule.cs` (pure, MD-326): `(origin kind, item?) → lands (gallery | item | tab), list (All | filtered | the spot's), back target, close target`.
  - `MediaOrigin.Kind` enum (U-MD1's `MediaOrigin` gains it).

## Data
- **F:** Best of = 1 + 3; autoplay On; hand demo On (3 s then rest); wow block max 1 (≥ 2 of a kind, card ≤ 6 blocks); poor place < 4.
- **A:** `card.json` look options for the Gallery block (`best_of {autoplay, hand_demo}`).
- **P:** `places/<id>.json › media_blocks` ("auto" · "best_of" · "none") (3.3.4); record `highlight` (U-MD1).
- **V:** none.

## Editor
- **5.2 Media looks › Gallery layout** + Best of (Autoplay On · Hand demo On) · Hero reel · Peek carousel (`library.media-looks.gallery-layout`).
- **3.3.4 Media › Media blocks on the card** (Auto (default) · Best of only · None; `place:media_blocks`).
- **1.2.12 › Preview block = Best of** (read only link to 5.2).
- **8.2 Terms:** «Discover every video, animation, 3D model and more about <place>», «Explore all N ›».
- **Index change:** `library.media-looks.gallery-layout-best-of`, `places.a-poi.media.media-blocks-on-the-card`, `app.design-system.media-kit.preview-block`; Terms; counts + EDITOR_INDEX.md.

## Steps
1. **Engine:** `MediaEntryRule` + tests; `MediaShowTargets` + tests; `MediaOrigin.Kind`.
2. **Skin A:** `GalleryBlockView` Best of (autoplay, hand, poster, «Explore all»); wow block; poor strip.
3. **Wiring:** every entry → `MediaService.Open` with its origin; guide `show m:` path.
4. Visual walk, then tests.

## Visual walk
1. Best of: sentence, 1 big + 3 with marks, «Explore all 12 ›»; big tile loops (muted); the hand turns the 3D 3 s then rests; RM = poster; off screen = paused. [prints + strip]
2. Highlights order (animation · 3D · then&now · 360 · video · ☆ photos). [print]
3. Wow block only when the rule says; poor place = strip. [prints ×2]
4. Each origin by a real tap → lands, ‹ and ✕ as the table. [table yes/no per row]
5. Guide `show m:m_paco_2/d:torreao`: the hand taps Media, (All if filtered), the tile; the item opens; the frame on the detail. [strip]

## Tests (feature tier)
- **EditMode, new:** `MediaEntryRuleTests` (every row of MD-326), `MediaShowTargetsTests` (resolve `m:`, `d:`, `p:`; Reach steps; filtered → All).
- **EditMode, kept green:** `ShowTargetRegistryTests`, `ShowTargetTests`, `GuideShowRuleTests`, `DemoHandRuleTests`, `RegionLookupRuleTests`, `CardNavModelTests`, `RulePurityTests`, `AssemblyLevelTests`, `CompositionRootGuardTests`.
- **PlayMode, new:** `MediaEntriesSceneTests` (real taps for each origin; the guide show path).
- **PlayMode, kept green:** `CardGalleryTests`, `GuideShowSceneTests`, `PoiCardSceneTests`, `OnTapSceneTests`.
- **Planted break, seen red once:** `MediaEntryRule` sends ‹ from a card block to the gallery → `MediaEntryRuleTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.MediaEntryRuleTests","TileStories.Editor.Tests.MediaShowTargetsTests","TileStories.Editor.Tests.ShowTargetRegistryTests","TileStories.Editor.Tests.ShowTargetTests","TileStories.Editor.Tests.GuideShowRuleTests","TileStories.Editor.Tests.DemoHandRuleTests","TileStories.Editor.Tests.RegionLookupRuleTests","TileStories.Editor.Tests.CardNavModelTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.CompositionRootGuardTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.MediaEntriesSceneTests","TileStories.Tests.CardGalleryTests","TileStories.Tests.GuideShowSceneTests","TileStories.Tests.PoiCardSceneTests","TileStories.Tests.OnTapSceneTests"]`

## Risks / traps
- The Best of is a look of the existing block (MD-145): no new block kind.
- One resolver per prefix: `m:`/`p:` are Media's; `b:`/`s:` stay Card's; `w:` Wall's.
- Autoplay > 5 s needs pause and stop (WCAG 2.2.2): the loop is muted, pauses off screen and stops with RM / autoplay off.

## Out of scope
- On tap's tabs (OT, MD-211). The tour's media stops (Guide, MD-259). Moving the other gallery looks off the lightbox (developer's call).

## Report
round-close + ID checklist + visual-walk table + the entries table as tested + prints `TestEvidence/U-MD12/` + XML.

## LY-MD notes
- `m10_b_rec` shows the old bar (doc final a): compare with the LY-MD card print with the bar of 6.

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- New lines here: MD-346/352 (Best of tiles and «wow» blocks play the `preview` range; still = `preview.image`; autoplay off or Reduce Motion = still), MD-353 `focus` for the Best of crops.

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-25. Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).

## Update 14 Dec · MD-L3 (binding over this packet)
- Go-plan: `U-MD12_go.md`, two parts (entries; card merges). ‹/✕ belong to the router (MD-601); «Explore all N ›» keeps the lightbox until U-MD4b (MD-597); 1 big + 2 per md-25 (MD-602); after U-MD8b (MD-603); auto Best of first in the Media section (MD-604); `short_name` (MD-605).

## Update 14 Dec · MD-L4
- `U-MD12_go.md` refreshed with the MD-Q answers (MD-631): gate MD-603 open; runs after U-FX6; part 2 adds the md-06 Half caption and the md-04 panel type.
