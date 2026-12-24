# U-WORLD-LAYERS-STUDY · As camadas do mundo: um só sistema para tudo o que se desenha na parede (24 Dez)

Só estudo: sem Unity, sem código mudado, nada commitado. Lido: `_world-container.md` §19/§19b/§19c/§20g, `_app-tab.md` regra 4b (tabela «Camadas do mundo»), `BOARD.md`, `WorldStackRule.cs`, `WorldDepth.cs`, `WorldLayer.cs`, as 3 guardas do mundo, `kit_lint.py` §14 + baseline, `U-KIT-HELPERS/study2.md`, `_4.1.4_Wall_Life_Spec.md`, `_4.1.8_Markers_And_Regions_Design.md`, `settings/keys.md`, 1.2.8 no `EDITOR_INDEX.md`, e um grep a toda a `Assets/Framework` (+ cenas e prefabs) por `sortingOrder`, `renderQueue`, `sortingLayer`, `ZTest/ZWrite`, desvios ao longo da normal da parede e «lift».

## Resumo para ti (PT-PT)

**Onde vive hoje.** O «sistema global das camadas» já existe e está no sítio certo: é do **contentor do mundo** (`Wall/Runtime/Rules/World/`). Tem dois donos puros: **`WorldDepth`** (a que distância da parede está cada coisa: marcadores 5 cm, peça encaixada 1 cm que ordena como «pele» a 5,5 cm, peças a flutuar a partir de 10 cm) e **`WorldStackRule`** (transforma essa distância numa ordem de desenho, mais as faixas fixas: foto da parede, linhas, peça segurada, painel, controlos). A tabela de camadas está na tab App (regra 4b) e lê-se na 1.2.8 › World layers (só leitura, com ▶). Não é «uma config do World Container»: é uma **regra de código** com uma tabela de design. Os números que se mudam são só dois, e cada um vive na linha do seu dono: o marcador (*In front of the wall*, 5 cm) e as peças (*At once › In front by*, 10 cm).

**É a casa certa?** Sim, para o mundo: tudo o que se desenha na parede passa pelo contentor (regra 4), por isso a ordem também é dele. Faltam três coisas para ser «o esqueleto de todos»:
1. **Uma porta só.** Hoje cada cliente faz 2 passos à mão (calcula a distância e escreve `sortingOrder`). Proponho **`WorldLayers.Seat(coisa, camada)`**: uma chamada que põe a distância (via `WorldDepth`) e a ordem (via `WorldStackRule`) e marca a coisa com a sua camada. As camadas passam a ser uma lista com tipo (`WorldLayerId`), a mesma que a tabela mostra.
2. **Camadas que ainda não existem e vão chegar:** uma faixa **«Superfície»** para o que fica colado à parede (Wall Life repintar e animação plana, remendos, a moldura de destaque H13, mapa por cima, então e agora, See through) e uma linha **«3D opaco»** (modelos 3D, peças com dobradiça K3, oclusor) que se ordena pelo buffer de profundidade e não por número. Wall Life K4/K5 (agentes, partículas) ordenam pela sua distância real, como as peças.
3. **A UI de ecrã também precisa de um dono.** As ordens dos documentos de ecrã estão espalhadas (cenas com 1 e 2, `AppScreensHost` 10, dev 10000). E há 3 coisas do mundo desenhadas **por cima** da UI de ecrã, contra a regra «o ecrã fica sempre por cima»: a moldura do lugar escolhido (`ChosenPlaceGuide`), o chevron de guia do painel (`WallPanelView`) e o Azu no mundo (`AzuWorldView`).

**Inventário (secção 1):** 31 sítios. 17 já passam pelo dono. Os que não passam: o painel do cartão na parede (`CardOnWallView`, fora do alcance da guarda), a elevação do painel (10 cm escritos em 2 sítios, `WallPanelView` e `OnTapDecl`, fora do `WorldDepth`), a linha do marcador (fica a 0 pelo prefab), o modelo 3D (`ArPlacementService`) e a demo (`WorldStatesDemo`).

**As guardas (secção 4):** as duas guardas (`WorldStackGuardTests`, `WorldDepthGuardTests`) são boas, mas só correm dentro do Unity e só olham para `Wall/Runtime`. Por isso o cartão escapa, `fr.Normal *` escapa, e prefabs e cenas escapam. Proponho 3 guardas baratas: **kit_lint §18/§19** em Python (segundos, sem Unity, toda a Framework, baseline que só encolhe), **um censo PlayMode** (todo o renderer do mundo na demo tem de ter camada e estar dentro da sua faixa: «nenhuma ponta solta») e **a tabela da doc = a tabela do código** (doc_check).

**Configs:**
- **Para ti, no Editor:** nada de novo para mexer na ordem. As faixas são código. Os números que mexes continuam nas linhas de cada coisa (marcador, peças e, novo, a elevação do painel numa célula da classe Painel). A 1.2.8 › World layers fica só de leitura, com mais colunas: o que esconde cada definição, o que acontece com a parede perdida, quem cede o lugar.
- **Para o visitante:** nenhuma chave nova. As que já existem ligam e desligam camadas inteiras: `wall.labels`, `wall.life`, `wall.hints`, `wall.pointers`, `wall.minimap` e `motion.reduce`.

**Rondas (secção 5):** U-WORLD-LAYERS-0 (S, sem Unity: doc + lint) → U-WORLD-LAYERS-1 (M: a porta, as camadas com tipo, a faixa Superfície e a linha 3D opaco reservadas, o censo, o painel a 1 número; recomendo antes da 8f2 e da HELPERS-2) → migrações nas rondas dos próprios clientes, cada uma com a sua lista de exceções a encolher.

**Perguntas (secção 6):** 12, cada uma com recomendação. As mais importantes: o Azu fica por cima da UI de ecrã? (rec.: sim, é UI de ecrã; a moldura e o chevron do painel descem) · faixa Superfície (rec.: sim) · 3D opaco com profundidade real (rec.: sim, quando chegar o 1.º cliente 3D) · a seta 3D (H3) por profundidade ou por faixa (rec.: faixa «Ajudas 3D», sempre legível).

---

## 1. Today: inventory of everything drawn in the world

«Through the owner» = its draw order comes from `WorldStackRule` and its distance from the wall from `WorldDepth` (or a named depth owner: `WorldPiece` seat, `PieceTransformRule`).

### 1a. World drawers (world space)

| # | Thing | Draws with | Order today | Depth today | Through the owner? | file:line |
|---|---|---|---|---|---|---|
| 1 | Flat-wall photo | SpriteRenderer | `WorldStackRule.Wall` (−100) | on the plane | **yes** | `Wall/Runtime/FlatWall/World/FlatWallView.cs:108` |
| 2 | World line (panel → anchor), halo + core | 2 LineRenderers | `HaloOrder/CoreOrder` = `WorldStackRule.LineHalo/LineCore` (−20/−19), passed as `order` (allowed line) | its points | **yes** (allowed: `lr.sortingOrder = order`) | `Wall/Runtime/Lines/World/WorldLineView.cs:12-13, 92` |
| 3 | Marker leader line (marker's own) | LineRenderer in `POI_Marker.prefab` | **prefab 0** (= the marks' base step, never set) | marker's | **no**: neither Lines band nor marker depth | `Wall/Runtime/Markers/World/POI_Marker.prefab:253`, `MarkerLeaderLine.cs:11-31` |
| 4 | Marker (disc, icon, ring, label) | world Canvas | `WorldStackRule.Mark(WorldDepth.Cm(...))`, set once at spawn | `WorldDepth.Lifted` 5 cm (`classes.marker.lift_cm`) on a wall with a plane; data z in a 3D room | **yes** | `Markers/World/MarkerView.cs:485-487`; `Session/WallSession.cs:436, 473, 483` |
| 5 | Marker effects (halo, pulse, ripple, reveal) | child Images of the marker Canvas | the marker canvas's | marker's | **yes** (inherits) | `Markers/World/MarkerHaloEffect.cs:158`, `MarkerRippleEffect.cs:129` |
| 6 | Cluster (LOD aggregate) | world Canvas | `WorldStackRule.Mark(Cm(centroid))` | centroid | **yes** | `Markers/LODController.cs:510` |
| 7 | LOD (which marker/cluster/label shows) | — (visibility, screen-space tests) | n/a: decides *what exists*, not order | — | n/a (correct) | `Markers/LODController.cs:251, 322, 364, 462` |
| 8 | Overlap / displacement (who moves away) | — | `PriorityLadder` (panel > Azu > marker > label) | screen offsets only | n/a: a second ladder, not in the layers table | `Rules/World/PriorityLadder.cs:12-36`, `Rules/MarkerOverlapResolver.cs:708` |
| 9 | Place medallion tucked at a piece's edge | marker | `WorldStackRule.Tuck/Covered` | — | **yes** | `Rules/World/WorldStackRule.cs:98-135`, `Panel/World/WorldLayer.cs:97-100` |
| 10 | Piece body (snapped / floating / held) | MeshRenderer | `WorldLayer` → `WorldStackRule.Piece/Rank` → `PictureQuadContent` (allowed lines) | `WorldPiece.Seat` (`SeatDepth`, `LiftM` = `WorldDepth.LiftCm`), floats `WorldDepth.FloatM` | **yes** | `Panel/World/WorldLayer.cs:72-76`; `PictureQuadContent.cs:78-80`; `WorldPiece.cs:30, 404, 498, 564, 1067-1071` |
| 11 | Piece shadow | MeshRenderer | body − 1 (allowed line) | `WorldDepth.Off(LiftCm/2)` | **yes** | `PictureQuadContent.cs:80, 126` |
| 12 | Ghost (part behind the wall), back face | inside the piece's mesh/shader | the body's | — | **yes** (in the mesh) | `PictureQuadContent.cs` (two faces + clip, R3) |
| 13 | Move arrows (gizmo) | MeshRenderer, `ZTest Always` | `WorldStackRule.Controls` (7200) | at the seat | **yes** | `Panel/World/PieceGizmoView.cs:51, 58` |
| 14 | Wall panel (On tap, the card on the wall) | world-space UIDocument | `WorldStackRule.Panel` (7100) | **`WallPanelView.LiftCm = 10` + `fr.Normal * (Lift/100f)`**; On tap's `OnTapDecl.LiftCm 10 / LiftMaxCm 12` → `panel.Lift` | order **yes**; depth **no** (2 constants of its own, a `Normal *` the depth guard does not see) | `Panel/World/WallPanelView.cs:21, 83, 297, 492`; `OnTap/World/OnTapHost.cs:19, 169-170`; `Rules/OnTap/OnTapComposeRule.cs:340-341`; `Rules/OnTap/OnTapDepthRule.cs:21` |
| 15 | Card on the wall (tablet) | world UIDocument renderers | **`r.sortingOrder = OnTapHost.SortingOrder`** (alias of Panel) | via `WallPanelView` | **no**: written by the client, outside the guard's scope (`Card/`) | `Card/Runtime/OnWall/World/CardOnWallView.cs:64` |
| 16 | 3D model placed (AR) | the model's MeshRenderers (opaque) | none (depth buffer) | `transform.localPosition = pose.LocalPosition` | **no** (kit_lint §14 baseline) | `Card/Runtime/ArPlacement/ArPlacementService.cs:55, 72` |
| 17 | Wall Life (7 kinds) | **no views yet** (`LifeTemplateRegistry` empty; «views come with the Wall Life skin») | — | — | n/a: **the time to fix it is before the skin** | `Wall/Runtime/WallLife/EffectDirector.cs:20-33`; kinds `Data/EffectPolicy.cs:16-24` |
| 18 | Regions / wall highlight (H13 frame on the wall) | not built (Lab only); H13 → one line mesh `WallHighlightView` | — | flush | n/a (to come) | `U-KIT-HELPERS/study2.md` §7 |
| 19 | Demo seat (Layers / Handling demo) | — | — | **`centre - wall.forward * depthM`** (Dev, outside the guard) | **no** | `Wall/Dev/WorldStatesDemo.cs:256` |
| 20 | Card preview stage (offscreen RenderTexture) | own camera | — | own | exempt (not the wall; §19c Q6) | `Media/Runtime/Preview/CardPreviewStage.cs:93-205` |

### 1b. Screen drawers that belong to the world (the «world's screen layer»)

| # | Thing | Document | Rule 4b says | Today | file:line |
|---|---|---|---|---|---|
| 21 | World's screen doc `WorldAidsDocument` | own, `sortingOrder = lowest screen doc − 1` | under all screen UI | **yes** (allowed line) | `Panel/World/WorldLayer.cs:518-545` |
| 22 | Placing aids: target outline, ribbon arrow, flight trail, phone chevron + glow, person chevron, snap corners, snap celebration | WorldRoot | under screen UI | **yes** | `Panel/World/WorldPiece.cs:160, 302`; `PlacingAidsView.cs:1-3` |
| 23 | Piece controls (✕, scale, move, reset) | WorldRoot | table row says «band 7200» | **screen layer, not the band** (only the gizmo mesh is 7200): table row is inexact | `WorldPiece.cs:164, 303`; `PieceControlsView.cs` |
| 24 | Piece gestures' screen hit | WorldRoot | — | yes | `PieceGestures.cs:189-223` |
| 25 | **Chosen-place frame** (`ChosenPlaceGuide`) | **ScreenRoot = the top screen doc** | under screen UI | **no: over the search bar, dock and nav bar** | `Panel/World/ChosenPlaceGuide.cs:118` (+ `Project` ×1, kit_lint §14 baseline) |
| 26 | **Panel's guide chevron** (`EdgeIndicatorView` when the panel's place is off screen) | **ScreenRoot** | under screen UI | **no** | `Panel/World/WallPanelView.cs:575` |
| 27 | **Azu in the world** (comet, mascot on the wall) | **ScreenRoot** | Azu = side row, never covered (§19b) | over everything except notices: **undecided** (Q2) | `Panel/World/AzuWorldView.cs:210` (+ `Project` ×3, baseline) |
| 28 | Visitor figure (8i), minimap (8e), goal celebration (HELPERS-3) | not built | 8i: overlay camera or RenderTexture; 8e: `TsMiniPlan` | n/a (to come) | §19 R6/R8, `study2.md` §5-6 |

### 1c. Screen documents (the screen stack)

| # | Document | Order | Set by | file:line |
|---|---|---|---|---|
| 29 | SearchUI, TourStep, TimeControl | 1 | **the scene** (serialised) | `Apps/LivingRoom/LivingRoomScene.unity:853, 1441, 1512`; `Apps/Panorama/Dev/PanoramaDevScene.unity:725, 1313, 1384` |
| 30 | PoiCard | 2 | **the scene** | `LivingRoomScene.unity:338`, `PanoramaDevScene.unity:264` |
| 31 | AppScreensDocument (takeovers, pages) | 10 | `AppScreensHost.SortingOrder` | `AppShell/Runtime/Router/AppScreensHost.cs:22, 58, 138` |
| — | Dev frame-time readout | 10000 | own const (dev only) | `DevTools/Device/FrameTimeReadout.cs:16, 60` |

No `renderQueue`, no `sortingLayer` and no `SortingGroup` anywhere in the Framework: everything sits in the Default sorting layer, ordered by `sortingOrder`. That is good, and it should stay so (one number line).

**Count:** 31 rows. 17 go through the one owner. 5 are n/a (not built, or not an order), and 1 is exempt (the offscreen preview). The other 8 are off the owner or undecided: #3, 14 (depth), 15, 16, 19, 25, 26, 27. There is also one inexact table row (#23), and the screen stack (#29-31) has no owner.

---

## 2. Proposed home and shape: **World layers** (`WorldLayers`)

### 2a. Home
- **Code:** stays in the world container, `Wall/Runtime/Rules/World/`: `WorldDepth` (distances) + `WorldStackRule` (numbers) + a new thin door `WorldLayers` (the one call). Reason: rule 4 already sends everything drawn in the world through the container, so the order belongs to it too. The kit (`Services`) knows nothing about walls, and putting it there would make the kit depend on the wall.
- **Design table:** the App tab, rule 4b (exists). It gets one row per `WorldLayerId`, plus 3 columns (setting, lost wall, gives way).
- **Screen stack:** a small sibling owner `ScreenStack` (constants: World −1 relative · Screen UI 0-3 · Pages 10 · Notices 20 · Dev 10000) in `Services/Runtime/Ui` (the kit owns screen documents). `AppScreensHost`, the scenes and `WorldLayer.WorldRoot` read it. The 4b table shows both stacks as one list.

### 2b. Shape: one typed list, the table *is* the code
`WorldStackRule.Layers` (12 rows of strings today) becomes `WorldLayerId` (enum) + one `WorldLayerRow` per id, with: `By` (Screen · Band · Depth · Surface · Opaque), band number or depth source, who draws, setting key, lost-wall behaviour, ladder step. The 1.2.8 row, the doc table and the guards all read this list.

### 2c. The full table, front to back (proposed; **new** in bold)

| # | Layer | By | Number / distance | Who draws | Setting that hides it | Lost wall (R7) | Gives way (ladder) |
|---|---|---|---|---|---|---|---|
| S5 | Dev overlays | screen | ScreenStack.Dev 10000 | FrameTimeReadout | — (dev only) | — | — |
| S4 | System notices | screen | ScreenStack.Notices | TsNotice, ArPopHost | — | stay | — |
| S3 | Pages, takeovers, sheets | screen | ScreenStack.Pages (10) | AppScreensHost | — | stay | — |
| S2 | Screen UI: top bar/search, dock/card sheet, nav bar, item bar, time control, tour step, **Azu (screen guest)** | screen | ScreenStack.Ui 0-3 | the pages | — | stay | — |
| S1 | **World's screen layer**: chevrons + glow, placing aids, piece controls, snap celebration, chosen-place frame, panel guide chevron, visitor figure, minimap, pill | screen | lowest screen doc − 1 (`WorldRoot`) | PlacingAidsView, PieceControlsView, EdgeIndicatorView, ChosenPlaceGuide (**moves here**), StandingFigureView, TsMiniPlan | `wall.pointers` (chevrons, glow), `wall.hints` (aids, figure, pill), `wall.minimap` | aids hide; scan corners show | — |
| W9 | Piece controls in the world (gizmo arrows) | band | Controls 7200 | PieceGizmoView | — | hide | — |
| W8 | **3D helpers** (H3 pointer arrow, H4 figure chevrons if in the world) | band | **7150** | HelperArrow3D, HelperMeshes | `wall.hints` | hide | — |
| W7 | Wall panel (On tap, card on wall) | band | Panel 7100; lifted by **WorldDepth.PanelCm** (one number) | WallPanelView | — | freeze on glass | step 0 (the focus) |
| W6 | Held piece | band | Held 7000+ | WorldPiece | — | freeze | — |
| W5 | Floating pieces, **Wall Life agents and particles (K4, K5)**, **a floating 3D object's transparent parts** | depth | 10 cm + arrange step; Wall Life: its own cm | WorldPiece, **WallLifeView** | Wall Life: `wall.life` | others fade, active freezes | — |
| W4 | Snapped piece (skin) | depth* | 1 cm, sorts as 5.5 | WorldPiece | — | fade (not active) | — |
| W3 | Markers, clusters, labels, marker effects, **marker leader line** | depth | 5 cm (`classes.marker.lift_cm`); room: data z | MarkerView, MarkerClusterView, **MarkerLeaderLine** (moves here from prefab 0) | labels: `wall.labels` | fade | steps 2-3 |
| W2 | Lines | band | −20 / −19 | WorldLineView | — | fade | off ladder |
| W1 | **Surface (flush on the wall)**, inside by fixed sub-order: map drape / then-and-now / time of day < repaint (K1) < cover patch < flat animation (K2) < wall highlight frame (H13) < See through | band | **−60…−30** (one step each) | **WallLifeView** K1/K2, WallHighlightView, PictureQuadContent SeeThrough, the later wall layers | `wall.life` (K1/K2) | fade | off ladder |
| W0 | Ghost (behind the wall) | in mesh | body's | PictureQuadContent | — | — | — |
| W−1 | Wall photo (flat wall) | band | Wall −100 | FlatWallView | `wall.photo` | n/a | — |
| O | **Opaque 3D** (models, K3 hinged pieces, interior box, wall occluder = depth only) | depth buffer | Unity's opaque queue, ZWrite on | Object3DContent, **WallLifeView K3** | `wall.life` (K3) | fade | off ladder |

### 2d. Rules (written once)
1. **Depth or band.** A thing that stands at a real distance from the wall and that the visitor can walk around sorts **by depth**: markers, pieces, Wall Life K4/K5. A thing sorts **by a fixed band** only when depth ties or lies:
   - it lies flat on the wall (surface, lines, photo: everything at 0 cm);
   - it is UI that must win (panel, held piece, controls, 3D helpers);
   - it is part of one mesh (ghost).
2. **Screen over world, always.** Every screen document sits over every world renderer. The world's screen layer sits under every screen UI document: nothing that belongs to the world draws in `ScreenRoot`. Azu is the one question (Q2): it is screen UI (a side row), not a world helper.
3. **Opaque 3D** writes depth. Transparent world layers keep their order among themselves (no depth buffer between them, as decided in STUDY5) but **test** against opaque depth, so a real 3D model hides the markers behind it. Bands W6-W9 test **Always** (they must win).
4. **LOD and markers.** LOD decides *which* markers, clusters and labels exist; it never sets an order. A cluster sorts at its centroid's depth; a label and the marker's effects sort with their marker (same canvas). The overlap resolver and `PriorityLadder` decide *who moves away on screen*. That is a different question, shown as the «gives way» column of the same table.
5. **Distance is data, order is code.** A distance can have an Editor cell (marker lift, arrange step, panel lift, a Wall Life use's cm). A band number, the sub-order of the surface, and the order of the rows never can.
6. **Touch follows the table** (§3 of `_world-container.md`): screen UI → world screen layer → held/active piece → panel → pieces → markers. Already true; written next to the layers.
7. **Flat wall:** the same table. The photo is W−1; depth handles (tilt, z) are off (§19c Q5).

---

## 3. The 6 dimensions

| Dimension | What | Status |
|---|---|---|
| **Design / kit** | Table in `_app-tab.md` 4b (rows = `WorldLayerId`); no colour or alpha in it. Looks stay in each part's tokens (`--ts-cmp-gizmo-*`, `--ts-world-arrow-*`, `--ts-show-frame-glow`). One new design rule line: «a new world drawer picks a row; a new row = a kit/App-tab change first». | table exists; extend |
| **Code (the single call)** | `WorldLayers.Seat(Component drawer, WorldLayerId layer, Transform wall, int rank = 0, float? cm = null)`: (a) for Depth rows it reads `cm` (or measures the drawer with `WorldDepth.Cm`) and writes `WorldStackRule.Depth`; for Band rows it writes the band; for Surface rows it writes band + sub-order; for Opaque it sets nothing but tags; (b) it writes `sortingOrder` on the Renderer(s), Canvas or UIDocument it finds; (c) it adds a `WorldLayerTag {layer}` so the census can see it. **Position:** `WorldLayers.Place(Transform t, Vector3 onWall, WorldLayerId layer, float? cm)` = `onWall + WorldDepth.Off(wall.forward, cm ?? row.DefaultCm)`. Screen: `WorldLayer.WorldRoot()` stays the one door for the world's screen layer; `ScreenRoot()` is no longer used by world code. **Clients of the container** (Media page, On tap, card, games, Compose) still never call it: they call `group.Lay/Open`. Only the container's own views, the markers and the Wall Life templates call `Seat`. | new door; `WorldStackRule`/`WorldDepth` unchanged inside |
| **Editor** | **1.2.8 › World layers** (read only, ▶ cycles the demo): + columns Setting · Lost wall · Gives way; the ▶ gets steps for Surface and Opaque when their first client lands. **Editable distances, each on its owner's row** (no new group): Classes › Marker › *In front of the wall* (exists) · At once › *In front by* (exists) · **Classes › Wall panel › *In front of the wall*** (new; replaces `WallPanelView.LiftCm` + `OnTapDecl.LiftCm`) · later, Wall Life › a use › *Distance from the wall* (K4/K5 only). 2.5 mirrors the same cells (empty = the app's). **Not editable:** bands, sub-order, the skin, the first float layer (10 cm). | 1 new cell + read-only columns |
| **Data** | `app/world.json › classes.marker.lift_cm` (exists), `arrange.step_cm` (exists), **`classes.panel.lift_cm`** (new, empty = 10), later `wall-life.json › uses[].cm`; `world.json` same shape. No layer data. | 1 key |
| **Settings (visitor)** | **No new key.** Existing keys hide whole rows: `wall.labels` (W3 labels), `wall.life` (W1 K1/K2, W5 K4/K5, O K3), `wall.hints` (S1 aids/figure/pill, W8), `wall.pointers` (S1 chevrons/glow), `wall.minimap` (S1 minimap), `wall.photo` (W−1), `motion.reduce` (every animated row). A «reduce clutter» or «depth intensity» key: **no**. LOD + `wall.labels` + `wall.life` already cut the clutter, and the depth is the real geometry: a slider would only make the pieces lie about where they are (Q8). | none |
| **Navigation** | n/a: layers are not a page. Only the existing «‹ closes the gizmo first, then the controls». | n/a |

---

## 4. Guards: what exists, gaps, cheapest fix

### 4a. Today
| Guard | Kind | Covers | Runs |
|---|---|---|---|
| `WorldStackGuardTests` | EditMode, text scan | `sortingOrder`/`SortingOrder`/`HaloOrder`/`CoreOrder` writes in **`Wall/Runtime` only**; 3 allowed lines | Unity only |
| `WorldDepthGuardTests` | EditMode, text scan + rule asserts + Editor real clicks | `.forward *` in **`Wall/Runtime` only**; order-by-depth asserts; table has 12 rows; marker cell; 1.2.8 rows | Unity only |
| `WorldStackSceneTests.DrawOrderFollowsDepth` | PlayMode, Panorama demo, front + 45° | every marker/cluster under every float in front, under the skin, over the pushed-back one | Unity only |
| `WorldStackSceneTests.Prints_Layers_*` | Explicit prints, 4 looks + flat wall | `TestEvidence/rounds/U-WC2-DEPTH/depth.jpg` | Unity only |
| `WorldOwnerGuardTests` | EditMode | world panel doors outside the container (allow 2: CardOnWallView, OnTapHost) | Unity only |
| `kit_lint` §14 | **Python, seconds** | `AddComponent<UIDocument>`, positions, `Project(`, `WorldToScreenPoint` outside the container; baseline 5 lines | every `round_check` |

### 4b. Gaps → cheapest guard
| Gap | Seen in | Cheapest guard |
|---|---|---|
| Order/depth guards run only in Unity; an agent can write `sortingOrder = 7` and pass every fast check | all | **kit_lint §18 «world order by hand»** + **§19 «world depth by hand»**: the same two regexes in Python, over **all** `Assets/Framework/**/Runtime` + `Dev`, comments/strings blanked, owners by path, baseline that only shrinks. Mirrored by the EditMode guards (as §15/§17 are). |
| Scope `Wall/Runtime` only | #15 CardOnWallView, future Games/Album | §18/§19 scan everything. The EditMode guards switch to `SourceRoots.Runtime()` (as `WorldOwnerGuardTests` does). |
| Alias constants (`OnTapHost.SortingOrder` → written elsewhere) | #15 | §18: a RHS that is not `WorldStackRule.*` / `WorldLayers.*` is red (aliases too); the alias const itself goes. |
| Depth via other normals (`fr.Normal *`, `Vector3.back *`, `-x.forward`, `localPosition.z =`) | #14 WallPanelView:492 | §19 regex adds `Normal\s*\*`, `\*\s*[\w.]*Normal\b`, `Vector3\.back\s*\*`, `localPosition\.z\s*=`. |
| Serialised orders in prefabs/scenes | #3 leader line 0, #29-30 scene docs | **§20 «order in assets»**: scan `.prefab`/`.unity` under `Framework` + `Apps`: a world prefab's renderer `m_SortingOrder` ≠ 0 is red, a 0 on a LineRenderer/Canvas is fine only when a `Seat` call covers it; a UIDocument `m_SortingOrder` must be in `ScreenStack` (allow-list by object name). Python, seconds. |
| A new drawer that never calls the door (Wall Life templates, helpers, celebrations) | #3, #17, #18, #28 | **`WorldLayerCensusTests` (PlayMode, one test, ~20 s)**: in `WorldStatesDemo.Layers` with every state on (markers + cluster + line + panel + snapped + 3 floats + held + gizmo; flat wall), walk every Renderer/Canvas/UIDocument under the wall root and `WorldLayer`: each has a `WorldLayerTag`, its `sortingOrder` is inside its row's range, and every world-owned UI element is under `WorldRoot`, not `ScreenRoot`. Reuse `TestKit/PlayMode/SurfaceCensus.cs`. This is the «no loose end» guard. |
| Doc table ≠ code table | 4b vs `Layers` | **doc_check**: the row names of `_app-tab.md` 4b = the `WorldLayerId` names parsed from `WorldStackRule.cs` (Python, no Unity). |
| Inexact row (#23 controls) | 4b | fixed by typing the rows (controls = S1, gizmo = W9). |
| World code in `ScreenRoot` | #25-27 | §14 owner rule gains `\.ScreenRoot\s*\(` outside `WorldLayer.cs`, with a baseline of 3 lines (shrink by U-CL-GUIDE-WORLD; Azu per Q2). |

### 4c. Visual proof per round
- Every round that adds or moves a drawer adds **its thing to `WorldStatesDemo.Layers`** and prints the existing ▶ steps: front · 45° · newest pushed back to 3 cm, × 4 looks + flat wall. In one print, its thing must sit visibly between its two neighbours in the table (e.g. a Wall Life agent at 8 cm: over the markers, under a float). Checklist line: «name the row above and below; both are in the print».
- The census + `DrawOrderFollowsDepth` are the automatic proof; the print is the human one. `round_check` green + prints looked at = done (CLAUDE.md rule 3).

---

## 5. Rounds, in order

| Round | Size | Unity | Does | Allow-lists after it |
|---|---|---|---|---|
| **U-WORLD-LAYERS-0** | S | no | Decisions into `_app-tab.md` 4b (full table §2c, 3 new columns, rules §2d), `_world-container.md` §19 + §19b column «layer», `settings/keys.md` readers; **kit_lint §18/§19/§20** + baseline snapshot; doc_check table sync; §14 + `ScreenRoot`. | §18: CardOnWallView:64 · §19: WallPanelView:492, WorldStatesDemo:256, ArPlacementService (already §14) · §20: POI_Marker leader 0, 6 scene docs · §14 ScreenRoot: ChosenPlaceGuide, WallPanelView:575, AzuWorldView |
| **U-WORLD-LAYERS-1** | M | yes | `WorldLayerId` + typed rows; `WorldLayers.Seat/Place` + `WorldLayerTag`; markers, clusters, leader line, lines, pieces, shadow, gizmo, panel, flat wall through `Seat` (the 3 allowed lines of `WorldStackGuardTests` go: `Seat` writes them); **`WorldDepth.PanelCm` + `classes.panel.lift_cm`** (WallPanelView and OnTapDecl read it; 1.2.8/2.5 cell); `ScreenStack` + scene docs read it; EditMode guards widened to all runtime roots; **`WorldLayerCensusTests`**; Surface band and Opaque row reserved (in the table, in the ▶ with a placeholder quad each, no client); 1.2.8 World layers new columns. Prints: Layers ▶ × 4 looks + flat. | `WorldStackGuardTests.Allowed` 3 → 0 · §19 WallPanelView → 0 · §20 leader line → 0, scene docs → 0 · WorldStatesDemo:256 → 0 |
| Where in the queue | — | — | **Rec.: after U-KIT-HELPERS-1, before U-WC2-8f2** (8f2 adds the 10/15/20 cm gallery layers: it should use `Place`), and before HELPERS-2 (3D meshes need W8/W9). | — |

**Client migrations (each in its own round, each shrinks its list; done = its line gone):**

| Client | Round (existing) | Moves to | Line(s) that go |
|---|---|---|---|
| ChosenPlaceGuide frame | U-CL-GUIDE-WORLD | S1 (`WorldRoot`) + `group.Spot` | §14 `Project` ×1, §14 `ScreenRoot` ×1 |
| Panel guide chevron | U-CL-WALL-WORLD | S1 | §14 `ScreenRoot` ×1 |
| Azu in the world | U-CL-GUIDE-WORLD | S2 (per Q2) via the band's side row | §14 `Project` ×3; `ScreenRoot` stays as its declared row if Q2 = yes |
| On tap | U-CL-WALL-WORLD | `group.Open` (W7) | `WorldOwnerGuardTests.Allowed` OnTapHost 1 → 0; `OnTapDecl.LiftCm` → `PanelCm` |
| Card on the wall | U-CL-CARD-WORLD | `group.Open` (W7) | §18 CardOnWallView:64; `WorldOwnerGuardTests.Allowed` 1 → 0 |
| 3D model | U-MD-3D-WORLD | `Object3DContent`, row O | §14 ArPlacementService ×2 |
| Gallery wall layers 10/15/20 cm | U-WC2-8f2 | W5 via `Place` | none (born on the door) |
| H3 arrow, H6 tubes, H4 chevrons | U-KIT-HELPERS-2, 8i | W8 / W9 / S1 | none (born on the door; the census catches a miss) |
| Snap Rim wave, H13 wall frame, goal stars | U-KIT-HELPERS-3 | W1 (wave, frame on the wall) / S1 (screen part) | none |
| Minimap | U-WC2-8e | S1 | none |
| See through | U-WC2-6b | W1 top sub-step | none |
| Wall Life K1-K6 views | Wall Life skin round | `WallLifeView` base reads its row by kind (K1/K2 W1, K3 O, K4/K5 W5, K6 S2) | none (the base class is the door) |
| Map drape / then and now / time of day | later (phase F) | W1 sub-steps | none |

When all have migrated, the lists are: `WorldStackGuardTests.Allowed` = 0, `WorldDepthGuardTests.Allowed` = MockLocalizationProvider only (not world), kit_lint §18/§19/§20 = 0, §14 = CardPreviewStage only (exempt, Q6 of §19c).

---

## 6. Perguntas para ti (cada uma com a minha recomendação)

1. **Casa e nome.** O código fica no contentor (`Wall/Runtime/Rules/World`: `WorldDepth` + `WorldStackRule`, mais a porta nova `WorldLayers`), a tabela fica na tab App (4b) e lê-se na 1.2.8. → **Rec.: sim.** Não passa para o kit, porque o kit não sabe o que é uma parede.
2. **Azu no mundo:** hoje desenha-se por cima de tudo (pesquisa, doca, barra). → **Rec.:** o Azu é UI de ecrã (uma linha lateral que nunca é tapada), por isso **fica por cima do mundo, ao nível da UI de ecrã, debaixo dos avisos**. Já a moldura do lugar escolhido e o chevron de guia do painel **descem** para a camada de ecrã do mundo, por baixo da pesquisa, da doca e da barra.
3. **Faixa «Superfície»** (tudo o que fica colado à parede: Wall Life repintar e animação plana, remendo, moldura H13, mapa por cima, então e agora, See through), entre a foto e as linhas, com uma ordem interna fixa. → **Rec.: sim**, reservada já na LAYERS-1, para nenhum cliente inventar o seu número.
4. **3D opaco** (modelos, portadas K3, oclusor): ordena pela profundidade real (buffer de profundidade), e marcadores e peças ficam escondidos por trás de um modelo à frente. → **Rec.: sim**, mas só se liga com o 1.º cliente 3D (U-MD-3D-WORLD). Entre coisas transparentes continua sem buffer de profundidade (STUDY5).
5. **Wall Life K4/K5** (agentes, partículas à frente da parede) ordenam pela sua distância real, como as peças, com uma célula «Distance from the wall» por uso. → **Rec.: sim.**
6. **Seta 3D (H3) e setas do boneco (H4) no mundo:** pela profundidade (podem ficar atrás de uma peça) ou numa faixa própria «Ajudas 3D», sempre legível, logo abaixo do painel? → **Rec.: a faixa.** Uma ajuda que se esconde atrás de uma peça já não ajuda.
7. **Elevação do painel:** hoje são 10 cm em 2 sítios (`WallPanelView`, `OnTapDecl` com teto de 12 cm). → **Rec.: um só número**, numa célula da classe Painel (*In front of the wall*, vazio = 10 cm), igual à do marcador. O «Layered» do On tap passa a ler esse número.
8. **Definições do visitante:** chave nova («menos coisas na parede», «intensidade da profundidade»)? → **Rec.: não.** `wall.labels`, `wall.life`, `wall.hints`, `wall.pointers` e `wall.minimap` já ligam e desligam camadas inteiras, e a profundidade é a geometria real: um botão para ela só faria as peças mentir sobre onde estão.
9. **Configs do developer:** só distâncias, cada uma na linha da sua coisa (marcador, peças, painel, uso do Wall Life). As faixas, a ordem das linhas e a «pele» ficam no código e aparecem só para ler na 1.2.8. → **Rec.: sim.**
10. **Ordem dos documentos de ecrã:** um dono pequeno, `ScreenStack` (no kit), que as cenas, o `AppScreensHost` e o `WorldRoot` leem, em vez dos 1/2/10 espalhados. → **Rec.: sim**, dentro da LAYERS-1 (pouco código).
11. **Guardas rápidas sem Unity** (kit_lint §18 ordem, §19 profundidade, §20 ordens nos prefabs e cenas) + o censo PlayMode + a doc igual ao código. → **Rec.: sim, todas.** A LAYERS-0 faz as de Python (sem Unity), a LAYERS-1 faz o censo.
12. **Quando:** a LAYERS-0 já (S, sem Unity) e a LAYERS-1 (M) depois da HELPERS-1 e antes da 8f2 e da HELPERS-2. → **Rec.: assim.** Assim a parede de quadros, as ajudas 3D e o Wall Life já nascem pela porta.

## 7. Not verified
- Nothing was run in Unity. The «over the screen UI» of #25-27 comes from the code path (`ScreenRoot` = the highest screen document) and has not been seen in a print.
- Whether a world-space UIDocument (the panel) tests depth against opaque 3D in Unity 6.3 URP: to check with one print in LAYERS-1 (the Opaque placeholder).
- The marker leader line at prefab order 0 may never show today (no print found with it over a float). The census will say.
- The proposed band numbers (7150, −60…−30) are placeholders inside today's free ranges; LAYERS-1 fixes them in `WorldStackRule` with the int16 assert.
