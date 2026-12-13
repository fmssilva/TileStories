# U-MD8 · Item page · 3D and 360: the 30 % stage, Parts, Tour, gyro, Step in · M · engine now · skin after LY-MD
Shared rules + names: `_README.md` §1-§5. Gate: engine open; skin = LY-MD validated. Depends on U-MD6 (`MediaItemPage`, `MediaItemPanel`, command lists) and U-MD2 (`--ts-glass-stage`).

## Goal
- **3D on the screen page:** the model over a see-through stage at 30 % (`--ts-glass-stage`; the camera shows), commands on an 82 % plate; drag turns, pinch zooms, double tap = the entry view; kind row **Parts · Tour** | common Animate · Compose · On the wall · Full.
  - **Parts** (MD-48/56): an overlay paints each part in its colour; a tap = its text in the panel; a part may open as its own model (≤ 1).
  - **Tour:** the Azu goes through the model's points (DC's show pieces: the model turns + beacon, DC-156).
  - «Animations» of the model = the Animate filter of the model (MD-80; the page is U-MD9); «zoom out to the city» = a link in the panel (MD-53/80).
- **360 on the screen page:** a window (never full black), gyro «Turn with the phone», hotspots/points, a mini-plan with the view cone, Step in = full screen; little planet Off; several 360s link by `links[]`.
- 3D and 360 are «almost always one»: same structure; the only difference: dragging on the media turns/looks, so the next item is changed by the item bar (MD-132).

**Done =**
- **Prints:** 3D item (stage 30 %, Parts on, a part tapped, Tour step), 360 item (window, gyro on, a hotspot, mini-plan, Step in); the card's 3D/360 blocks before/after (identical). Premium light phone portrait first; × 4 looks after LY-MD.
- **Fixtures** green in the copied XML.

## Decisions (verbatim, ticked)
- [x] MD-12 · 3D sobre a câmara; Rooms (dollhouse, pisos) → 360 da divisão com voo + fade · rec. · Dev 09 dez · → em parte substituída por MD-48, MD-56 (Partes em vez de divisões)
- [x] MD-14 · 360 em janela + giroscópio + mini-planta com cone + hotspots; Step in; planeta pequeno Off · rec.
- [x] MD-48 · 3D «Partes» flexíveis (torres, entrada, claustro, telhado; numa praça = edifícios), nunca «quartos» fixos: sobreposição/filtro dentro da página do 3D que pinta cada parte de uma cor; tocar = descrição; uma parte pode abrir como modelo próprio · Dev 09 dez · MD2 (muda MD-12)
- [x] MD-56 · 3D `parts[] {nodes, color, text, opens}` e `versions[] {kind, ref}` substituem `rooms[]` e Through time; o 360 de uma divisão passa a ponto ou parte · rec. · MD5 · → em parte substituída por MD-80 (sai versions[])
- [x] MD-132 · 3D e 360 «quase sempre um só»: não muda a estrutura; abrem como os outros, na vista de entrada do autor; a única diferença: arrastar na média roda/olha (não passa ao seguinte), por isso muda-se de item pelo carrossel · nada novo no Editor/dados (vista de entrada já no registo) · rec. · MD9 (comentário 7; esclarece MD-109)
- [x] MD-252 · 3D na página do ecrã (comentário 6): o modelo sobre um palco transparente a 30 % (papel 30 %, a câmara vê-se), não uma caixa sólida; a placa dos comandos fica a 82 % · Editor 1.2.1 Tokens › Glass › Stage glass (30 %, novo token `--ts-glass-stage`) · 1.2.12 Media kit › Item page › 3D stage (See-through (default) · Solid) · rec. · MD15 (comentário 6)

### ID checklist
- **Applied here:** MD-12 live part (3D over the camera on the stage; parts not rooms), MD-14 (360 window + gyro + mini-plan with cone + hotspots; Step in; little planet Off), MD-48 (Parts overlay; tap = text; a part opens its model), MD-56 live part (`parts[] {nodes, color, text, opens}`; a room's 360 = a point or a part), MD-132 (same structure; drag turns/looks; change item by the bar), MD-252 (stage 30 %, `--ts-glass-stage`; Item page › 3D stage See-through · Solid).
- **N/A: superseded parts:** MD-12 «Rooms → 360 da divisão» (→ MD-48/56); MD-56 `versions[]` (→ MD-80: versions are animations, U-MD9).
- **[!] U-MD1 gap:** U-MD1's `MediaPart {id; name; opens}` lacks MD-56's `nodes` and `color` (and `text`). This block adds them (additive, no step): `MediaPart {id, name, nodes[] (model node names), color (role or token key, never a literal), text (Words cells), opens}`.

## Depends on (built)
- Card (preview owners, as built): `Card/Runtime/Blocks/Media/PreviewBlockView.cs` (415 lines: the stage, teaser, takeover; RenderTexture; one preview owner `BlockBindContext.Preview`), `ModelTurntableBlockView.cs` (61), `PanoramaBlockView.cs` (107), rules `Card/Runtime/Rules/Preview/` (`TurntableRule`, `ModelFitRule`, `PanoramaViewRule`, `PanoramaGyroRule`, `PanoramaSphereRule`, `EquirectRule`), `Card/Runtime/Rules/ArPlacement/ArPlacementRule.cs` (place_in_ar, the WALL's frame).
- U-MD1 record: `parts`, `panorama {room, north, links[]}`, `world`; U-MD6 item page and panel; U-MD2 `--ts-glass-stage`, `GestureMap` (double tap = entry view, MD-307).
- DC show pieces (MD-275): `GuideShowDirector` (hand + steps), `TsShowFrame`, `ShowTargetRegistry` (`p:` resolver is U-MD12).

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named».
- **Doc final:** b rows «Item · 3D» (`m15_it_m3d_s` / `mf_it_m3d_w`), «Item · 360°» (`mf_it_pano_s` / `mf_it_pano_w`); c «360 · 3D · então e agora» (extend `PanoramaViewRule`, `PanoramaGyroRule`, `ModelTurntableBlockView`); j «No 3D no mundo escondi a etiqueta Drag to turn» (help U-MD14 covers it).
- **R12** («R12 · 1»): `m15_it_m3d_s` (the model over 30 % glass).
- **R11** («2 · … 7 tipos»; «R11 · 4»: 3D Parts · Tour, 360 Turn with the phone · Step in · points): `m14_it_m3d_s` / `_w`, `m14_it_pano_s` / `_w`.
- **R10** («R10 · 6 · Media»): `m13_m_3d`, `m13_m_360` (world forms; U-MD10).
- **R6** («C2 com os 8 tipos»): `m9_k_m3d`, `m9_k_pano`, `m9_g_3d` (3D as one big tile).
- **R5** («R5 · 1»): `m8_a_3d`.
- **R3** («Um print por tipo»; «R3 · 5 · Animações»: «o 3D»): `m6_t_3d`, `m6_t_360`, `m6_a_3d`.
- **R2** («R2 · 5 · 3D: Partes e Versões»): `m5_3d_parts`, `m5_3d_part_tapped`, `m5_3d_versions` (versions → animations); `m5_v_3d`, `m5_v_360`.
- **R1** (record): `10_3d`, `11_rooms`, `12_360`, `15_three_lives`.

## Lab source to port
- None saved (mockups).

## Unity today
- **Exists, reuse:** the preview owners and rules above. The item page hosts a `PreviewBlockView`-like stage through the **same owner** (`BlockBindContext.Preview`), never a second renderer: the stage moves into the item page as a client.
- **Exists, extend:**
  - `TurntableRule` + `ModelFitRule`: the entry view = the record's or block's authored framing; double tap returns to it.
  - `PanoramaViewRule` + `PanoramaGyroRule`: the gyro toggle «Turn with the phone»; `north` aligns yaw 0; links jump (`yaw`, `pitch`) to another 360 record.
- **New** (nada encontrado: `class PartsOverlayRule|ModelTourRule|PanoramaPlanRule|StepInRule|PartsOverlay` under `Framework/**`):
  - `Media/Runtime/Rules/PartsOverlayRule.cs` (pure): `(parts, tappedNode) → part id, colour key, panel text, opens?`; with Parts on, every part painted; off = none.
  - `Media/Runtime/Rules/ModelTourRule.cs` (pure): `(points, step) → view (yaw, pitch, zoom), panel text, next`; the Azu's beat comes from DC's show path (`GuideShowDirector`), not new.
  - `Media/Runtime/Rules/PanoramaPlanRule.cs` (pure): `(room plan box, north, yaw, fov) → cone polygon` for the mini-plan.
  - `Media/Runtime/Page/Pieces/ModelPiece.cs`, `PanoramaPiece.cs` (the item page's stage on `--ts-glass-stage`; Step in = `PageView` Full of the same owner).
  - Data: `MediaPart` gains `nodes`, `color`, `text` (U-MD1 file, additive); `MediaPanorama` gains `points[] {yaw, pitch, text | opens}` (hotspots) and `plan {file, box}` (mini-plan) if not in U-MD1 (U-MD1 has `room, north, links[]`).

## Data
- **F:** stage 30 %; little planet Off; gyro off until the visitor turns it on.
- **A:** `app/media.json › item.stage_3d` ("see_through" · "solid") (MD-252).
- **P (record):** `parts[] {id, name, nodes[], color, text, opens}`, `panorama {room, north, links[], points[], plan}`; the 3D's points for the Tour = the record's `parts[]` + DC-34's `points[] {part|at, media}` (read, not copied).
- **V (session):** the view (yaw, pitch, zoom) per item while the page lives.

## Editor
- **1.2.12 › Item page › 3D stage** (`app.media:item.stage_3d`, See-through (default) · Solid).
- **5.1 a record (3D):** Parts (list: name · nodes (a picker of the model's node names) · colour (role list) · text · opens (a record)); **(360):** room · north · links · points · plan.
- **Index change:** `app.design-system.media-kit.item-page-3d-stage`; `library.all-media.record-parts`, `.record-panorama`; counts + EDITOR_INDEX.md.

## Steps
1. **Engine:** `PartsOverlayRule`, `ModelTourRule`, `PanoramaPlanRule` + tests; record fields; Editor rows.
2. **Skin A:** 3D piece on the stage (30 %), Parts, a tapped part → panel text, Tour.
3. **Skin B:** 360 piece: window, gyro, points, mini-plan cone, Step in, links.
4. Visual walk, then tests.

## Visual walk
1. 3D: the camera visible through the 30 % stage; commands on the 82 % plate; drag turns; pinch zooms; double tap = entry view. [prints + real gestures]
2. Parts on: every part in its colour; tap the tower = its text in the panel; a part with `opens` offers its model. [prints ×2]
3. Tour: the view steps through the points with the panel text; the Azu beat by DC. [strip]
4. 360: window (no black), gyro toggle turns the view with the phone (editor: simulated attitude), a point opens its text; mini-plan cone follows yaw; Step in = full screen; ✕ back. [prints ×4]
5. Drag on 3D/360 never passes to the next item; the item bar does. [real drag]
6. Card 3D/360 blocks before/after: identical. [diff]

## Tests (feature tier)
- **EditMode, new:** `PartsOverlayRuleTests`, `ModelTourRuleTests`, `PanoramaPlanRuleTests`.
- **EditMode, kept green:** `PanoramaBlockViewTests`, `GeneratedModelAndPanoramaTests`, `ArPlacementTests`, `RulePurityTests`, `AssemblyLevelTests`, `EditorRowBindingTests`, `GlassRoleGuardTests`.
- **PlayMode, new:** `MediaItemModelPanoramaSceneTests` (real drag/pinch/double tap on the 3D stage; Parts tap; 360 drag, a point tap, Step in).
- **PlayMode, kept green:** `PoiCardPanoramaSceneTests`, `PanoramaGalleryTests`, `ModelTurntableGalleryTests`.
- **Planted break, seen red once:** a drag on the 3D passes to the next item → `MediaItemModelPanoramaSceneTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.PartsOverlayRuleTests","TileStories.Editor.Tests.ModelTourRuleTests","TileStories.Editor.Tests.PanoramaPlanRuleTests","TileStories.Editor.Tests.PanoramaBlockViewTests","TileStories.Editor.Tests.GeneratedModelAndPanoramaTests","TileStories.Editor.Tests.ArPlacementTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.GlassRoleGuardTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.MediaItemModelPanoramaSceneTests","TileStories.Tests.PoiCardPanoramaSceneTests","TileStories.Tests.PanoramaGalleryTests","TileStories.Tests.ModelTurntableGalleryTests"]`

## Risks / traps
- One preview owner: the item page must not create a second RenderTexture owner (`BlockBindContext.Preview` hands slots, `BlockFullView`'s pattern).
- Part colours from roles/tokens, never literals (`LiteralGuardSpecTests`).
- Gyro in the Editor: tests feed the attitude (as `PanoramaGyroRule` tests do); no device in tests.

## Out of scope
- 3D floating in the world on its shadow ring, pinch = size (U-MD10). The model's animations (U-MD9). «Zoom out to the city» target (U-MD13 zone). The Tour's voice (Guide).

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-MD8/` + XML.

## LY-MD notes
- The 30 % stage is judged on sunlit and shaded walls in the LY-MD prints (contrast of the commands' plate, not of the stage).

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- **Data replaced (MD-331, 332, 350, 351, 356):** this packet's `panorama {room, north, links[], points[], plan}` and record-level `parts[]` read now as the U-MD1a record: `model {entry_view, size_m, stands, parts[] {id, name, nodes, color, text, opens, when}, points[] (MediaPoint), tour {stops[] {part, point, view}}}` and `panorama {name, group, order, entry_view, north, links, points}`; a 360's spot and date = the record's `spot` / `when`. No room, no floor; the visitor's label «{group} · {n} of {count}» with the app word «views» (8.2), never «rooms».
- The «[!] U-MD1 gap» above is closed by U-MD1a (nodes, color, text are in the record).
- The mini-plan (`PanoramaPlanRule`) reads the group's views by `order` and `spot`; `plan {file, box}` is not in U-MD1a: add it here only if the R1 `12_360` mini-plan needs a drawn plan (a new MD line then).
- `start_heading` of the panorama_360 block moves to `panorama.entry_view` (one home, MD-350) in this block's move step; the 3D's «Media inside» points + Tour (DC-30/34) = `model.points` + `model.tour` (MD-351).
- `size_m` + `stands` feed U-MD10's 3D in the world (real scale; ground · wall · float). MD-345 icon from U-MD2.

## Update 12 Dec (4) · Média lead (the split; MD-466..474; binding over this packet where they differ)
- **U-MD8a engine (now, `U-MD8a_go.md`, Sonnet):** `MediaViewRule`, `PartsOverlayRule`, `ModelTourRule` (no stops = the model's points), `PanoramaGroupRule` (views by group/order, label data, `IsPath`), `PanoramaPlanRule.Cone`; Card `TurntableRule.From` / `PanoramaViewRule.From`; `EquirectRule` delegates to `MediaPointRule.Angles` (MD-473); the panorama block reads the record's entry view, `start_heading` move as dry run (MD-468); 5.1 rows for 3D and 360 (MD-474). 3D/360 points are already in «Points & links» (U-MD16b).
- **U-MD8b skin (after LY-MD / MD18):** everything in this packet's Steps 2-3 and walk, the parts palette, the move's Apply, the 1.2.12 «3D stage» row.
- Superseded here: `MediaPart` gap (closed in U-MD1a); `p:` resolver (built in U-MD16a, not U-MD12); `PanoramaPlanRule` input = (north, yaw, fov), no plan box.

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-05, md-06, md-27. Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).

## Update 13 Dec · MD-L2 (binding over this packet)
- Go-plan: `U-MD8b_go.md`. Step 1 moves the preview owner and its rules from Card to Media (names + GUIDs kept, MD-574), replacing «the stage moves into the item page as a client» above. Look reference: md-05, 06, 16, 23; no print for Parts open, Tour, the mini-plan cone, Full/Step in.
