# U-DC11 · The chosen place always guided + the frame on the wall · M · owner: the world container (Wall) · engine now · skin after LY2
Shared rules + names: `_README.md`. OK given: DC-88. Runs after U-DC20 (order DC-228). Needs U-DC15 (`ShowTargetRegistry`, `TsShowFrame.SetQuad`, `ShowFrameRule`).

## Goal
With the card at Half, the chosen place's marker is an implicit client of the world container: on screen it gets the camera corners; off screen (or hidden under the card: «screen» = the camera area above the card) the edge glow + blinking chevron of `EdgeGuideRule`, always. The Locate pin and everything of it leave. The wall gets its resolver (`w:`) so a path can end on a marker or a region of the wall photo, with the frame as 4 projected corners per frame.
**Done =** prints: marker in view with corners, off screen (edge + chevron), hidden by the Half card (counts as off: chevron down) × 4 looks; Locate gone from code, Editor, data and tests; `EdgeGuideRuleTests` (extended `WallEdgeGuideRuleTests`), `WorldShowFrameRuleTests`, `ChosenPlaceGuideSceneTests` green in the copied XML.

## Decisions (verbatim)
- [x] DC-80 · Sai o pino GPS verde do cartão: com o cartão a meio, o marcador do lugar escolhido fica sempre num «world container» implícito; com câmara à vista avalia-se o marcador; fora do ecrã = brilho na borda + seta a piscar na direção (AT-24), sempre, não só quando o On tap ou o tablet rebentam · Dev 09 dez · DC2-R · world container (confirmar o que existe)
- [x] DC-87 · «Ecrã» para guiar = a zona da câmara por cima do cartão; marcador escondido pelo cartão a meio conta como fora (seta para baixo) · rec. · DC2-S
- [x] DC-88 · Sai o pino Locate; o lugar escolhido a meio ecrã é cliente implícito do world container (`EdgeGuideRule`); dono = world container · por confirmar (entre domínios) · DC2-S
- [x] DC-122 · 3 testes da etiqueta do Locate ficam ignorados (Locate desligado por omissão); saem com o Locate no U-DC11 · rec. · aceite 10 dez
- [x] DC-197 · 3D e parede: Premium o Azu fica em casa no canto e olha; Playful o lugar livre mais perto do ponto (fora do modelo, regiões, etiquetas, On tap, painel), a olhar; o farol sai em todo o lado → cantos (44 pt num ponto); substitui o farol DC-177/178 · rec. · DC6 · aceite 10 dez
- [x] DC-214 · Parede: a moldura = 4 cantos projetados por frame via `WorldLayer`, ≥ 44 pt, presos à faixa do ecrã; fora do ecrã primeiro o Guiar na borda; o mesmo componente é o alvo de encaixe do Lay it on the wall (MD-85/104) · rec. · DC7 · aceite 10 dez
- [x] DC-156 · Um só modo de mostrar (visita e chat): bloco = barra dourada à esquerda (a da visita) · frase = leitura acesa no texto · parte de imagem = anel (DC-130) · item de galeria = rolar + aro CTA · ponto 3D = o modelo vira + farol (→ Média) · ponto na parede = farol + borda e seta (AT-24) · rec. · DC4 · aceite 10 dez
- Closes: 
- [x] DC-C3 · A faixa do pé do cartão sobe até ao pino Locate e deixa ~80 px vazios por cima da barra (I6 / WP) · rec.: pino ao lado da barra ou faixa só atrás da barra · DC2 · fecha: o pino Locate sai (DC-88) · 10 dez
- Depends on (U-DC15): 
- [x] DC-210 · Moldura de câmara = tab App 1.2.4 «Show frame» (`TsShowFrame` + `ShowFrameRule`, Services): um look, uma regra de forma/zoom; os clientes dão um alvo; substitui o anel do `CardShowMark` · rec. · DC7 · aceite 10 dez
- [x] DC-211 · Alvos endereçáveis: caminho `poi:<id>/s:<família>/b:<bloco>/m:<item>/d:<pormenor>` (+ `r:` `p:` `w:` `@x,y,w,h`); `ShowTargetRegistry` em Services, cada domínio regista o resolvedor do seu prefixo; o nó dá nome, retângulo/quadrilátero ao vivo, pormenores e Reach; ids são chaves · rec. · ⚠ entre domínios, OK dele · DC7 · aceite 10 dez
- [x] DC-216 · Cada nó do caminho diz como o visitante lá chega (Reach: bar_item · sub_row · scroll · link · tab · sheet_stop · marker · world_move); um caminho = os passos visíveis que a mão faz, para visitas, guia ao vivo e parede · pedido dele 10 dez · rec. · DC7 · aceite 10 dez

## See first
- Look source: LY2 validated prints when they exist; until then:
- DC3 doc final › §15 «Marcador sempre guiado» and the looks grid «Marcador guiado (fora do ecrã)» (`#looks`); `dc3/g5_wall_strip.jpg` (a wall detail = the same corners; off screen = the edge's chevron and glow — the beacon in it is superseded by DC-197), `dc3/g6_3d.jpg` (the beacon replaced by corners, 44 pt on a point).
- DC3 doc › DC7 §2 diagram c «Um alvo na parede (RA)» (4 projected corners, ≥ 44 pt, inside the band; off screen: the edge guide first), DC7 §4 row «Marcador guiado · moldura na parede».
- `proj_guides/_6.15_Foundation_Review/plans/WC_world_container_plano.md` (the band, the ladder, `WorldLayer`).

## Lab source to port
- The Lab has the edge guide only in the OT5 injects (WC-L2); Unity's `EdgeGuideRule` + `EdgeIndicatorView` are ahead: reuse, nothing to port. Corners numbers from U-DC15 (`ShowFrameRule`): 44 pt minimum, corner length 28 % of the shorter side (12-26 pt).

## Unity today
- Exists, change:
  - `Wall/Runtime/Rules/World/EdgeGuideRule.cs`: `Of(...)` already takes the screen's `w, h`; add `ScreenAboveCard(double screenH, double cardTop)` → the guiding rectangle's height (the camera area above a Half card, DC-87); a marker under the card counts as off with the bottom edge.
  - `Services/Runtime/Ui/Components/Edge/EdgeIndicatorView.cs` (the edge glow + chevron; reused as is; its consts not reading `--ts-edge-*` is a known loose end, not this block's).
  - `Wall/Runtime/Panel/World/WorldLayer.cs` (the one pass per frame in ladder order): projects a target's corners each frame for the frame client.
- New:
  - `Wall/Runtime/World/ChosenPlaceGuide.cs` (MonoBehaviour or plain C# owned by the world container's host): every frame, for the selected place (`SelectionEventBus.CurrentPoiId`) while the card is at Half: marker screen point → `EdgeGuideRule.Of(point, w, ScreenAboveCard(h, CameraBottom), …)` → in view: `TsShowFrame` corners on the marker (44 pt min); off: `EdgeIndicatorView`. `CameraBottom` (float) is set by the AppShell root from the card sheet's top (the Wall never reads the Card).
  - `Wall/Runtime/Rules/World/WorldShowFrameRule.cs` (pure): 4 world corners → 4 screen points (perspective quad); grows to ≥ 44 pt about its centre; clamped inside the screen band (`ScreenBandRule`/`SpotBand`); off the band → «use the edge guide».
  - `Wall/Runtime/Show/WallShowTargets.cs`: resolver for `w:` — `w:<marker id>` (the marker), `w:<marker id>/d:<region id>` (a named region of the wall photo, same `MediaRegion` shape as U-DC16 on the wall photo's record), `@x,y,w,h` of the marker's box; `Reach`: `Marker` (select it) and `WorldMove` (turn/walk: the edge guide until in view); `Quad` live from `WorldLayer`. Registered in `AppShell/Runtime/AppShowTargets.cs`.
- Delete (DC-88, DC-122): `Card/Runtime/Navigation/Screen/LocatePin.cs`, `LocateFabView.cs`, `Card/Runtime/Rules/Navigation/LocateFabRule.cs` (+ .meta), the Locate part of `Card/Runtime/Data/CardConfigData.cs` and `Card/Runtime/Rules/Navigation/NavBarRule.cs`, its uses in `CardChromeView.cs`, `BlockStackView.cs`, `CardGuideButton.cs`, `PoiCardSheetView.cs`; Editor `PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardLocate.cs`, `POIEditorToolWindow.CardLocateHelp.cs` and their entries in `POIEditorToolWindow.DetailCard.cs`, `POIEditorToolWindow.Constants.cs`, `POIEditorToolWindow.cs`; tests `Card/Tests/EditMode/LocateFabRuleTests.cs`, `Card/Tests/PlayMode/PoiCardLocateFabSceneTests.cs` (the 3 ignored tests go with it), `Card/Tests/Live/LivePlayModeCardLocateTests.cs`, `PoiEditor/Tests/EditMode/CardLocateEditorTabTests.cs`; the Locate cases inside `NavBarRuleTests`, `BuiltInFamiliesTests`, `CardFlowSceneTests`, `CardGalleryTests`, `CardVideoGalleryTests`, `PoiCardExpandableSceneTests`, `PoiCardGuideButtonSceneTests`, `PoiCardHeroSceneTests`, `LivePlayModeCardSectionsTests`, `DetailCardEditorTabTests`; the `LocateFabView.cs` = 3 line of `TestKit/EditMode/Guards/UiKitGuardTests.cs` (a stale line fails the guard).
- Data migration: `card.json`'s Locate fields (read `CardConfigData` for their names) are dropped on load (a `JsonUtility` unknown field is ignored) and on the next save; check `DataInertTests`/the baker for a strict schema.

## Data
- F: 44 pt, the band. A: `world` (exists, 2.5/1.2.11): nothing new (the frame's look is 1.2.4's). P: the wall photo's regions = a `media/<id>.json` record of the wall photo (U-DC16 shape) — only if a target needs it; none required to close this block. V: none.
- Removed: the Locate fields of `card.json` (migration above).

## Editor
- No new row. Remove the 4.6 node row `card.card-controls.locate-button-sticky-action` «Locate button · the foot's action» → keep only «the foot's action» if it still has rows (rename to `card.card-controls.sticky-action` exists: merge into it); the CardLocate tab code goes.
- 2.5 / 1.2.11 In the world: the read-only «who uses it» table gains the client «The chosen place (Half card)» (passive line).
- Index change: the 4.6 row removal/merge + the 2.5 client line; EDITOR_INDEX.md regenerated.

## Steps
1. Inventory every Locate reference (`grep -rn "Locate" Framework/`), list them in the plan; agree the deletion list with the Architect at the plan gate (cross-domain cleanup approved by DC-88).
2. Engine: `EdgeGuideRule.ScreenAboveCard` + tests; `WorldShowFrameRule` + tests; `WallShowTargets` + registration.
3. `ChosenPlaceGuide` + the AppShell's `CameraBottom` wiring.
4. Delete Locate (code, Editor, tests, data fields, guard line); compile clean.
5. Visual walk → tests.

## Visual walk
1. Card at Half, the chosen marker in the camera area: corners on it, ≥ 44 pt, inside the band? [yes/no + measured size]
2. Marker off screen right: edge glow + blinking chevron on the right edge, always (not only when On tap or the tablet burst)? [yes/no]
3. Marker hidden under the Half card: counts as off, chevron at the bottom edge pointing down? [yes/no]
4. Full card or card closed: no chosen-place guide? [yes/no]
5. A path to `w:<marker>` from the card (U-DC17 hand): marker step then the frame? [yes/no]
6. No Locate pin anywhere (Half, Full, Mini, 4 looks); the foot's band no longer leaves ~80 px over the bar (C3)? [yes/no ×2]
7. 4 looks for 1-3: corners and chevron readable over a sunny and a shaded wall photo (≥ 3:1)? [ratio]
8. Editor (dark): 4.6 without Locate; 2.5 lists the new client? [yes/no]

## Tests (feature tier)
- EditMode (new/changed): `WallEdgeGuideRuleTests` (+ the screen above the card; under the card = off, bottom edge), `WorldShowFrameRuleTests` (4 projected corners; ≥ 44 pt growth about the centre; clamped to the band; off band → edge), `ShowTargetRegistryTests` (+ `w:` with `Reach` Marker/WorldMove). Removed: `LocateFabRuleTests`, `CardLocateEditorTabTests`. Changed: `NavBarRuleTests`, `BuiltInFamiliesTests`, `DetailCardEditorTabTests`, `UiKitGuardTests`.
- PlayMode (new): `ChosenPlaceGuideSceneTests` (select a place, card at Half: in view → corners; camera turned → edge indicator on the right side; marker under the card → bottom). Changed (Locate cases removed): `CardFlowSceneTests`, `PoiCardGuideButtonSceneTests`, `PoiCardHeroSceneTests`, `PoiCardExpandableSceneTests`. `CardGalleryTests`/`CardVideoGalleryTests`: only compile-checked here (CardGalleryTests ~27 min, DC-124: not run in this block; the Architect's next review).
- Guards: `UiKitGuardTests`, `DomainCategoryGuardTests`, `AssemblyLevelTests`, `EditorRowBindingTests`, `DataInertTests`, `PoiEditorPartialRatchetTests` (2 partial files leave).
- Filters: EditMode `test_names: ["TileStories.Editor.Tests.WallEdgeGuideRuleTests","TileStories.Editor.Tests.WorldShowFrameRuleTests","TileStories.Editor.Tests.ShowTargetRegistryTests","TileStories.Editor.Tests.NavBarRuleTests","TileStories.Editor.Tests.BuiltInFamiliesTests","TileStories.Editor.Tests.DetailCardEditorTabTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.DomainCategoryGuardTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.DataInertTests","TileStories.Editor.Tests.PoiEditorPartialRatchetTests"]`; PlayMode `test_names: ["TileStories.Tests.ChosenPlaceGuideSceneTests","TileStories.Tests.CardFlowSceneTests","TileStories.Tests.PoiCardGuideButtonSceneTests","TileStories.Tests.PoiCardHeroSceneTests","TileStories.Tests.PoiCardExpandableSceneTests"]`.

## Risks / traps
- The deletion touches many fixtures: compile-check everything (`read_console` zero `error CS`) before any run; a stale guard line fails (`UiKitGuardTests`, `PoiEditorPartialRatchetTests`).
- The Wall never reads the Card: `CameraBottom` set by the root.
- Projection per frame: through `WorldLayer`'s one pass, never a second per-frame loop.
- Markers seen through the sheet at Full (DC-C1) are the world container's (WP-138): not here.

## Out of scope
- Azu walking on the wall (U-DC21). «Lay it on the wall» snapping to the frame (WC + MD, DC-214's second half). DC-C1.

## Report
round-close + ID checklist + the Locate deletion list (paths) + visual-walk table + prints `TestEvidence/U-DC11/` + XML.
