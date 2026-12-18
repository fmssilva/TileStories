# U-MD8b · 3D and 360, the skin: the preview owner into Media, the 3D stage, Parts, Tour, the 360 window · L · skin
Brief for one worker round (**Opus**: step 1 moves ~1 000 lines of the card's preview owner and rules into Media under every card 3D/360 fixture; then two pieces on the item page).

Read it whole first. Then read:
- `U-MD8.md` (the packet, with its 12 Dec updates: binding where they differ; this brief is binding over both);
- `U-MD8a_go.md` (built e0f3bf9: `MediaViewRule`, `PartsOverlayRule`, `ModelTourRule`, `PanoramaGroupRule`, `PanoramaPlanRule.Cone`, the converters);
- `U-MD6b_go.md` (the item page you build on);
- `_ledger.md`; `proj_guides/domains/media/arquivo/decisions.md`: the lines below and MD-569..576.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1), `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Card --focus Runtime/Preview Runtime/Rules/Preview Runtime/Blocks/Media`
- `python tools/ctx.py Media --focus Runtime/Rules Runtime/Page Editor`

Never a bare `ctx.py Media`; never raise a cap.

**Runs after** U-MD6b part 2 (the item page). Order with U-MD7b: either first, never together (one Unity owner).

## Look reference (`tools/sheet.py`; the mockup is the skin, never the Lab)
- Canonical prints: **md-05** (3D: model on the 30 % stage, «Drag to turn» with the glyph, Parts · 4 and Tour · 4 chips, base bar Animate · 2 / Compose / On the wall / Full), **md-06** (360: point ①, path point «Chapel ›», «Turn with the phone» selected, On the wall + Step in, panel «360° · c. 1700», «UPPER FLOOR · 1 OF 5»), **md-16** (the points list and entry card, also on 3D/360), **md-23** (Full).
- Sheet: `python tools/sheet.py proj_guides/domains/media/screens/screens.json --unity-dir <your prints> --out <scratch> --only md-05,md-06,md-16,md-23`.
- Heads: md-05/06 carry md-09's head; md-16 and md-23 read as md-09's (MD-572).
- Looks + formats: `_media.md` §1 (`ly_is_m3d_*`, `ly_is_pano_*`).
- **No current print:** Parts open (the model painted, a part tapped); Tour running; the 360 **mini-plan cone** (md-06's caption names it, the print has none); 3D/360 Full and **Step in**. Build from the lines (the cone from `PanoramaPlanRule.Cone`, MD-472); each is «no print: lines X» in the report. The parts' palette is decided here (MD-469): pick App tab tokens, show the print, mark it [!] for the Architect.

## Goal
- **Step 1, the move (MD-574):** `Card/Runtime/Preview/*` (`CardPreviewService`, `CardPreviewStage` + `.Handles`, `DeviceAttitude`, `ICardPreview`, `IPreviewStage`) → `Media/Runtime/Preview/`; `Card/Runtime/Rules/Preview/*` (`EquirectRule`, `ModelFitRule`, `PanoramaGyroRule`, `PanoramaSphereRule`, `PanoramaViewRule`, `TurntableRule`) → `Media/Runtime/Rules/Preview/`. Names and GUIDs kept; namespace `TileStories.Media`; Card's `BlockBindContext.Preview`, `PreviewBlockView`, `PoiCardHost`, `CardOwners`, harnesses and tests change `using` only. Card 3D/360 fixtures identical.
- **3D piece** (`ModelPiece`): the model over the 30 % stage glass (`--ts-glass-stage`, MD-252), commands on the 82 % plate; drag turns, pinch zooms, double tap = the entry view (`MediaViewRule`); «Drag to turn» with the `turn3d` glyph (MD-479); kind row Parts · Tour.
  - **Parts:** paint each part (`PartsOverlayRule.Painted`; the palette decided here, MD-469); a tap = the part's text in the panel (`Tap`), list «On the model» = `TsListRow` with number + lupe (MD-485); a part with `opens` offers its model.
  - **Tour:** steps through `ModelTourRule`; the Guide's beat from DC's show pieces (`GuideShowDirector`), not new.
- **360 piece** (`PanoramaPiece`): a window, never full black; gyro «Turn with the phone» (MD-345; `PanoramaGyroRule`); points as `TsPointMarker` (U-MD6b), the path point shape (MD-405 «Chapel ›»); the mini-plan with the cone (MD-472); Step in = `PageView` Full of the same owner; the label «{group} · n of N» (`PanoramaGroupRule`).
- **Tap thresholds** on 3D/360 (MD-415): a tap = little movement and short; measure and write the two numbers as a new MD line.
- **1.2.12 › Item page › 3D stage** row live (See-through (default) · …, MD-252); the `start_heading` move's **Apply** + the block field's exit (MD-468/494/497) on LivingRoom: dry run, run, diff.

**Not here:** 3D in the world (U-MD10, `size_m`, `stands`), the model's animations (U-MD9b), «zoom out to the city» (U-MD13), new link kinds (`panorama.links` read only, MD-424).

**Done =** card 3D/360 prints and fixtures identical after step 1; the four sheets with diff lists; the no-print states printed and listed; the walk all yes; the `start_heading` diff; fixtures green in the copied XML.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- [ ] MD-574 · U-MD8b passo 1: o dono das pré-visualizações (`Card/Runtime/Preview/*`, `Card/Runtime/Rules/Preview/*`) passa para `Media/Runtime/Preview` e `Media/Runtime/Rules/Preview` (nomes e GUIDs mantidos, como MD-556; só dependem do Services), porque a Média não referencia o Cartão e a página do item usa o mesmo dono (nunca um segundo renderizador, U-MD8); o `BlockBindContext.Preview` do cartão passa a ler o tipo da Média; os casos do cartão não mudam · líder Média (MD-L2) · U-MD8b
- [ ] MD-572 · Prints de referência com a cabeça antiga (md-12, md-16, md-17, md-23: «Photo · 1662» na cabeça, caminho D no md-17) leem-se com a cabeça do md-09 (caminho «Home › lugar › Media» a partir do 3.º nível, tipo · data na 1.ª linha do painel; MD-554, MD-567, que ganham ao MD-486); o resto de cada print vale tal como está · líder Média (MD-L2) · U-MD6b/7b/8b
- [ ] MD-252 · 3D na página do ecrã (comentário 6): o modelo sobre um palco transparente a 30 % (papel 30 %, a câmara vê-se), não uma caixa sólida; a placa dos comandos fica a 82 % · Editor 1.2.1 Tokens › Glass › Stage glass (30 %, novo token `--ts-glass-stage`) · 1.2.12 Media kit › Item page › 3D stage (See-through (default) · Solid) · rec. · MD15 (comentário 6)
- [ ] MD-479 · Glifo do 3D = B «cubo dentro de duas setas a rodar» (UiIcons `turn3d`): no «Drag to turn» (palavra ao lado quando há espaço; só ícone no mundo e em Full), no distintivo 3D das miniaturas e dos filtros; substitui o eixo com anel · rec. · MD18
- [ ] MD-469 · Partes: `PartsOverlayRule.PartOf` = a primeira parte cujos `nodes` têm o nó ou um antepassado; `Painted` = a cor da parte quando dita, senão um lugar automático pela ordem; a paleta desses lugares (tokens da tab App) decide-se na pele U-MD8b; no Editor a cor mostra «Automatic» até lá; `Tap` = texto + `opens` (vazio = só texto) · líder Média (MD-48/332) · U-MD8a
- [ ] MD-485 · As listas «In this picture» / «On the model» = List row da tab App com número + lupa; `item.point_label` (MD-433) ganha o valor «entry» (default); controls · point · panel ficam opções do 1.2.12 Media kit · rec. · MD18
- [ ] MD-345 · 360° «Turn with the phone»: ícone com setas de rotação do telemóvel; com rótulo ao lado quando há espaço, só ícone quando não · dev 12 dez · LY-MD 2b + U-MD6
- [ ] MD-472 · Mini-planta: `PanoramaPlanRule.Cone(north, yaw, fov)` = (de, até) em graus a partir do norte da parede; o desenho e um eventual `plan {file, box}` ficam para o U-MD8b (nova linha se o R1 `12_360` o pedir) · líder Média (MD-14) · U-MD8a
- [ ] MD-405 · Marcador = novo elemento da tab App «Point marker» (1.2.4) = o pino do bloco hotspot promovido: disco numerado na cor da Secção, anel branco, alvo 44 pt; com link = o distintivo (seta do `HotspotPinRule`); escolhido = anel accent; igual na foto, vídeo (no seu momento), 360, 3D e parede; 360 → 360 do mesmo grupo = forma caminho (seta + nome) automática · rec. · MD17
- [ ] MD-415 · GestureMap (MD-383): uma linha «tocar num ponto» por superfície + vídeo (pausa + rótulo), áudio (marca na barra), peça na parede; no 3D/360 um toque = pouco movimento e curto (o resto é arrastar; limiares a medir no U-MD8) · rec. · MD17
- [ ] MD-494 · O `start_heading` do bloco panorama_360 só vale quando o registo do ficheiro não tem vista de entrada: o bloco lê `panorama.entry_view` (por `MediaViewRule.EntryOf`, yaw 0 incluído) e só então o campo; o âncora do giroscópio segue a vista de entrada; o campo do bloco fica (a saída = U-MD8b) · líder Média (MD-350, 468) · U-MD8a
- [ ] MD-497 · Plano do movimento (a seco): `MediaRecordsMove.Plan` ganha `PlacePlan.Lines` com palavras («<nome do lugar> · 360 view: entry view yaw N (new record | its record)»); conta um bloco cujo campo `start_heading` existe na instância (0 incluído) e cujo registo não tem vista de entrada dita; o `Apply` não muda e não é chamado · líder Média (MD-468) · U-MD8a
- [ ] MD-311 · Regra «reutilizar e fundir» (Dev 12 dez) aplicada aos duplicados do código: moldura = `TsMediaFrame` (o `MediaFrame` do cartão passa a cliente, DC-224, U-MD6); pinça = `PinchRule` (o `ZoomPanSurface`/`ZoomPanRule` leem-no, U-MD6); reprodução = `MediaService` (o `CardSoundRule` passa a `PlaybackRule` no U-MD1, os coordenadores entram no U-MD7); cartão na parede = o `CardOnWallView` cresce para anfitrião da World page (U-MD3); folha = `TsSheet` (U-MD3) · rec. · U-MD packets (Dev 12 dez) · U-MD1/U-MD3/U-MD6/U-MD7

### How the lines land here
- **Applied:** MD-574 (move), MD-252, MD-479, MD-469 (palette), MD-485, MD-345, MD-472 (drawing), MD-405 (360 path point), MD-415 (thresholds → new MD line), MD-494/497 (Apply + field exit), MD-311 (one owner).
- **Later / elsewhere:** MD-80 (model animations, U-MD9b; «zoom out», U-MD13), MD-356 (U-MD10).
- **[!]** the parts palette (no print): a print in the report for the Architect.

## What exists
| Piece | State |
|---|---|
| `CardPreviewService` (95), `CardPreviewStage` (251) + `.Handles` (205), `DeviceAttitude` (62), `ICardPreview` (48), `IPreviewStage` (38) | existe: Card/Runtime/Preview; deps Services only (`IMediaSource`, `MediaKind`) → moves clean |
| `EquirectRule` (38), `ModelFitRule` (167), `PanoramaGyroRule` (52), `PanoramaSphereRule` (68), `PanoramaViewRule` (68), `TurntableRule` (67) | existe: Card/Runtime/Rules/Preview |
| clients: `CardOwners`, `PoiCardHost`, `IBlockView` (`BlockBindContext.Preview`), `PreviewBlockView` (415), `ModelTurntableBlockView` (61), `PanoramaBlockView` (119), `HotspotImageBlockView` (283), Card/Dev harnesses | existe: Card |
| `MediaViewRule`, `PartsOverlayRule`, `ModelTourRule`, `PanoramaGroupRule`, `PanoramaPlanRule`, `MediaPointRule.Angles` | existe: Media/Runtime/Rules (U-MD8a) |
| `GuideShowDirector` | existe: Guide (DC's show path) |
| `UiIcons.turn3d` | check: `grep -rn "turn3d" Framework/Services` (MD-479; U-MD2a) |
| `ModelPiece`, `PanoramaPiece`, `MiniPlanView`, `--ts-glass-stage` | nada encontrado: `class ModelPiece\|PanoramaPiece\|MiniPlan` under `Framework/**`; token: grep the token files |

## Files
- move (step 1): the 11 files above with their .meta (GUID kept) into `Media/Runtime/Preview/` and `Media/Runtime/Rules/Preview/`. A file that needs a Card type stays in Card (note it).
- create: `Media/Runtime/Page/Pieces/ModelPiece.cs`, `PanoramaPiece.cs`, `MiniPlanView.cs`; the token `--ts-glass-stage` (1.2.1 Tokens › Glass › Stage glass 30 %).
- change: `MediaItemPage` (stage floors for 3D/360; drag never passes to the next item, MD-132); `MediaItemPanel` (part text, «On the model», tour step text, «{group} · n of N»).
- Editor: 1.2.12 › Item page › 3D stage row; 1.2.1 Stage glass token row (`editor-rows`); `MediaRecordsMove` Apply for `start_heading`; the block field's exit from the panorama_360 block rows.

## Steps
1. Card 3D/360 prints before (`ModelTurntableGalleryTests`, `PanoramaGalleryTests`, `PoiCardPanoramaSceneTests`).
2. The move; Card EditMode + PlayMode green and prints identical **before** any new piece.
3. 3D piece → sheet md-05; Parts (palette) and Tour (prints, no reference).
4. 360 piece → sheet md-06; gyro, points, path point, mini-plan cone, Step in (prints).
5. md-16 and md-23 on 3D/360 → sheets.
6. Tap thresholds measured (real gestures) → new MD line.
7. `start_heading` Apply (dry run, run, diff) and the field's exit.
8. Visual walk, then tests.

## Visual walk
1. 3D: the camera visible through the 30 % stage; plate 82 %; drag turns; pinch zooms; double tap = entry view. [sheet md-05 + real gestures]
2. Parts on: every part painted; tap the tower = its text; `opens` offers its model; «On the model» list. [prints ×2, no print to match]
3. Tour: steps with the panel text; the Guide's beat. [strip]
4. 360: window (no black); gyro toggle turns with the phone (Editor: simulated attitude); a point opens its text; the path point jumps; cone follows yaw; Step in = full; ✕ back. [sheet md-06 + prints ×4]
5. A drag on 3D/360 never moves to the next item; the item bar does. [real drag]
6. Card 3D/360 blocks before/after the move: identical. [diff]
7. Four looks. [prints]

## Tests (feature tier)
- **EditMode, new:** `MediaPreviewMoveTests` (types now in `TileStories.Media`, GUIDs unchanged), `TapThresholdTests` (the measured numbers), `MiniPlanViewTests` (cone polygon from `Cone`).
- **EditMode, kept (move unchanged):** `CardPreviewServiceTests`, `PanoramaBlockViewTests`, `PanoramaEntryViewTests`, `PreviewRulesTests`, `PreviewFitRuleTests`, `PreviewViewConvertersTests`, `ElementPreviewRuleTests`, `GeneratedModelAndPanoramaTests`, `MediaViewRuleTests`, `PartsOverlayRuleTests`, `ModelTourRuleTests`, `PanoramaGroupRuleTests`, `PanoramaPlanRuleTests`, `MediaRecordsMovePanoramaTests`, `MediaModelPanoramaRowsTests`, `RulePurityTests`, `AssemblyLevelTests`, `EditorRowBindingTests`.
- **PlayMode, new:** `MediaItemPreviewSceneTests` (real drag, pinch, double tap, Parts tap, gyro toggle, Step in).
- **PlayMode, kept:** `CardPreviewStageTests`, `ModelTurntableGalleryTests`, `PanoramaGalleryTests`, `PoiCardPanoramaSceneTests`, `PoiCardPreviewWiringTests`, `MediaItemPageSceneTests`.
- **Planted break, seen red once:** a drag on the 3D stage advances the item → `MediaItemPreviewSceneTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.MediaPreviewMoveTests","TileStories.Editor.Tests.TapThresholdTests","TileStories.Editor.Tests.MiniPlanViewTests","TileStories.Editor.Tests.CardPreviewServiceTests","TileStories.Editor.Tests.PanoramaBlockViewTests","TileStories.Editor.Tests.PanoramaEntryViewTests","TileStories.Editor.Tests.PreviewRulesTests","TileStories.Editor.Tests.PreviewFitRuleTests","TileStories.Editor.Tests.PreviewViewConvertersTests","TileStories.Editor.Tests.ElementPreviewRuleTests","TileStories.Editor.Tests.GeneratedModelAndPanoramaTests","TileStories.Editor.Tests.MediaViewRuleTests","TileStories.Editor.Tests.PartsOverlayRuleTests","TileStories.Editor.Tests.ModelTourRuleTests","TileStories.Editor.Tests.PanoramaGroupRuleTests","TileStories.Editor.Tests.PanoramaPlanRuleTests","TileStories.Editor.Tests.MediaRecordsMovePanoramaTests","TileStories.Editor.Tests.MediaModelPanoramaRowsTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.MediaItemPreviewSceneTests","TileStories.Tests.CardPreviewStageTests","TileStories.Tests.ModelTurntableGalleryTests","TileStories.Tests.PanoramaGalleryTests","TileStories.Tests.PoiCardPanoramaSceneTests","TileStories.Tests.PoiCardPreviewWiringTests","TileStories.Tests.MediaItemPageSceneTests"]`
  - Check each name's namespace in its file before the run.

## Out of scope
U-MD10 (3D in the world), U-MD9b (model animations), U-MD13 («zoom out to the city»), U-MD7b (time kinds), a `plan {file, box}` field (only if a print asks; a new MD line then, MD-472).

## Stop condition
- Stop and report when the move is identical, the four sheets and the no-print prints are done, the walk is yes, the `start_heading` diff and XML are in.
- A card 3D/360 case changes result after the move = revert the move, report (never edit a case to pass).
- A print cannot be matched = stop that screen, ask (`visual-check` §1), go on.
- The `CardPreview` layer or render target guard needs a project-settings change = report; do not change it.

## Report
`round-close`, plus: the ID checklist; the move table (from → to, GUID kept); card prints before/after; per screen the sheet and diff list; the no-print states with their prints; the palette chosen; the tap thresholds measured; the `start_heading` diff; planted-break evidence; XML paths; learning notes.

## Open questions (recommendation taken; go on)
1. Move the preview owner to Media (rec., MD-574) vs keep it in Card with an interface in Services and AppShell injecting it. Rec. move: one owner in the domain that owns 3D/360 records; the card stays a client, as playback (MD-556).
2. The parts palette: App tab tokens from the section colours (rec.) vs a new 6-colour set. Rec. section colours; print for the Architect.
