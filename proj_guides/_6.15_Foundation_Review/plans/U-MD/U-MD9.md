# U-MD9 · Animate: the section and its page by group, Over the wall, the wall playing in the dock head · M · engine now · skin after LY-MD
Shared rules + names: `_README.md` §1-§5. Gate: engine open; skin = LY-MD validated; the card section «Animate» is a new DC section (MD-199 ⚠ «precisa do OK dele»: accepted with MD-228 on 11 Dec; its place in the bar of 6 is U-MD15). Depends on U-MD4 (`MediaGalleryPage`, the filter row), U-MD7 (`AnimationViewRule`, the animation player, `TsListRow` rows), U-MD3 (`DockHeadRule` PageControls, progress edge, `TsOrnament` anchors).

## Goal
- **Animate = the Media page with the Animate set** (`AnimatePage` = `MediaGalleryPage` in List view, MD-255): the same head; the row = a segmented **by where it plays** «Wall 3 · Pictures 4 · 3D 1» (only groups present; < 2 groups = none; opens in Wall) + the Field-button «Any time» (only with > 6 animations); the list in rows (`TsListRow`, Animate icon, duration, ▶).
- **Over the wall** lives inside Wall: chips at the list's end «Real map · 1755 · Rebuilding · Today»; Real map on = the 1650 plan over the wall + pill «The real map · 1650».
- **No Compose and no Styles in the list** (MD-263); they sit in the commands of an animation playing.
- **Playing:**
  - a wall animation = the wall plays (cracks, dust, the hour pill) and the **dock head row** becomes the page's controls ❚❚ · ■ · Style · 0:14 / 0:40 · Compose · Full with progress on the dock's top edge (MD-267, `DockHeadRule` PageControls);
  - an item's animation = the piece flies to its place (U-MD10) and the same buttons sit in the tab under the piece; the dock keeps the list with the row playing;
  - on the screen a row opens that animation's item page playing (U-MD7).
- **Data merge (MD-328):** presets = Wall Life looks; the wall's own animations = Wall Life uses; no new `animate[]` arrays.

**Done =**
- **Prints:** Animate on screen (Wall, Pictures, 3D), in the dock (Wall + Over the wall chips; Real map on), the wall playing (head row + top-edge progress), an item animation playing in the world (tab under the piece) and on screen (item page). Premium light phone portrait first.
- **Fixtures** green in the copied XML.

## Decisions (verbatim, ticked)
- [x] MD-68 · Animações = página própria com a estrutura comum ([média + comandos] + painel); várias portas: (a) sozinha na parede, com botão no painel RA principal ou no Explorar (com percursos, jogos, histórias); (b) no On tap de cada POI; (c) no cartão / Sub-row; (d) botão «Animate» numa média ou jogo que as tenha; (e) página com todas as animações do POI (com ou sem média dona); (f) ⤢ e «lay it on the wall» como as outras; (g) filtros pela base: parede, imagens, 3D · estudo fundo + onde ficam código, Editor e dados (POI como região com animações; animação de imagem, vídeo, 3D) · pedido dele · MD2 r2 · → em parte substituída por MD-79, MD-199, MD-255, MD-265
- [x] MD-79 · Animação = registo de média `kind:"animation"` com base (região da parede · média · modelo 3D) e média dona opcional; substitui «Effect» (MD-55); abre na página comum; página de animações com filtros pela base; as 7 portas (a)-(g) ficam · rec. · MD6
- [x] MD-80 · «Versions» do 3D funde-se nas Animações (chip «Animations» = a página filtrada ao modelo); «afastar para a cidade» vira ligação no painel; o jogo fica em Jogos; sai `model_3d.versions[]` · rec. · MD6
- [x] MD-199 · Aba «Animate» (todas as animações do lugar, sobre a parede): primeiro as da parede (o terramoto, a parede inteira), depois da zona e do lugar; «Over the wall» (mapa real; a hora: 1755, reconstrução, hoje); Estilos; Compose (CTA) no topo; a tocar, a parede muda (rachas, poeira, a hora numa pílula no topo); recomendado = aba normal com o Guia em 1.º; o Guia a flutuar com Animate em 1.º = opção · Editor 4.2 Sections › Animate (secção nova do cartão) · código `AnimateSectionView` + `AnimationViewRule` (MD-153) · dados `places/<id>.json › animate[]`, `zones/<id>.json › animate[]`, `world.json › wall_layer.animate[]` · rec. · MD12 (comentário 13) · ⚠ DC (secção nova): precisa do OK dele · → em parte substituída por MD-255, MD-263, MD-265 (lista por grupo, sem Compose nem Styles)
- [x] MD-236 · Par Animate: a página Animate no ecrã é a MESMA lista (On the wall · This place · Over the wall · Styles, Compose CTA); tocar numa linha no ecrã = a página do item dessa animação a tocar na moldura; no mundo = a parede toca e a folha vira leitor (MD-217 fica) · rec. · MD14 · → em parte substituída por MD-255, MD-256, MD-263, MD-265
- [x] MD-255 · Página Animate = página Media (comentário 9): recomendado A «Lista»: a mesma cabeça; a mesma linha de filtros (List ‖ Timeline + Field-botão «All · 5 · the wall and its items»; ecrã pequeno/doca baixa = um botão de filtro, MD-248); a lista agrupada «The wall around it» · «Its items»; no fim Over the wall e Styles (chips); Compose CTA na cabeça; tudo igual no ecrã e na doca; B Grelha (o mosaico da Media com miniaturas animadas: bonito, mas sem «onde» nem duração) e C as secções da R11 sem filtro = analisadas · Editor 4.3 Blocks › Animate › View (List (default) · Grid) + filtros do Media kit (onde · quando · tipo) · código `AnimatePage` = `MediaGalleryPage` com o conjunto Animate · rec. · MD15 (comentário 9; muda MD-236) · → em parte substituída por MD-263, MD-265
- [x] MD-256 · A tocar no Animate (comentário 9): animação da parede = a barra de comandos fica EM CIMA da doca (a mesma aba invertida: cantos de cima redondos, linha do tempo na borda de cima; ❚❚ · ■ · Style | Compose · Full); animação de um item = a peça voa para o sítio e os MESMOS botões sobem da doca para a aba debaixo da peça (linha do tempo na borda da peça); a doca mantém a lista com a linha a tocar; no ecrã uma linha abre a página do item a tocar (MD-236 fica) = Animate ≈ página Media + página do item · código `TsOrnament` com âncora `DockTop` ou `PieceBottom` (`OrnamentAnchorRule`) · rec. · MD15 (comentário 9; muda MD-217 leitor na folha) · → em parte substituída por MD-267 (a parede a tocar = linha da cabeça)
- [x] MD-263 · Compose sai da página Animate (comentário 1): a lista não tem linha nem botão Compose; Compose só existe numa animação aberta, nos comandos dela (parede a tocar = linha da cabeça da doca; item = aba debaixo da peça, MD-256) · Editor nada novo · código a lista do `AnimatePage` sem CTA · rec. · MD16 (comentário 1; muda MD-255 «Compose CTA na cabeça»)
- [x] MD-265 · Filtros do Animate por grupo (comentário 3): recomendado A: na linha, um segmentado por ONDE toca «Wall 3 · Pictures 4 · 3D 1» (só grupos com animações; < 2 grupos = sem segmentado) + Field-botão «Any time» (quando; só com > 6 animações); abre em Wall; o mapa real vive DENTRO de Wall: chips «Over the wall» (Real map · 1755 · Rebuilding · Today) no fim da lista; tocar Real map = a planta de 1650 por cima da parede + pílula «The real map · 1650»; Styles saem da lista (o Style está nos comandos a tocar); List ‖ Timeline sai do Animate; B uma fila de chips (All · Wall · Pictures · 3D · Map: rola e esconde os últimos) e C List ‖ Map com os grupos dentro do Field-botão (os grupos ficam a um toque; o Map repete a lista) = analisadas · Editor 4.3 Blocks › Animate › Filter (By group (default) · Chips · List ‖ Map) · código `AnimateGroupRule` (puro: o alvo de cada animação → Wall · Picture · Model) · dados nada novo (o grupo vem do alvo da animação: parede, registo de imagem ou 3D) · rec. · MD16 (comentário 3; muda MD-255 List ‖ Timeline, grupos «The wall around it · Its items» e Styles na lista)
- [x] MD-328 · Animações e Wall Life: a predefinição de efeito de uma animação (`animation.preset`, 5.2 Effect presets) = um look do Wall Life (`wall-life.json › looks`, `EffectDefinition`); as animações da própria parede = os usos do Wall Life (3.1.5) lidos pelo Animate › Wall; sem `world.json › wall_layer.animate[]` nem `places/<id>.json › animate[]` novos; o orçamento = `EffectBudgetRule` · rec. · U-MD packets (auditoria; afina MD-79, 113, 199) · U-MD9

### ID checklist
- **Applied here:**
  - MD-79 live parts (an animation = a record `kind:"animation"` with a base (wall region · media · 3D) and an optional owner; opens in the common page; the page filters by base; the doors (a)-(g) stay: (a) alone on the wall, (b) On tap, (c) card, (d) Animate on a media, (e) the place's page, (f) ⤢ and on the wall, (g) filters by base).
  - MD-80 (the 3D's Versions = the Animate page filtered to the model; «zoom out to the city» = a panel link; games stay Games; no `versions[]`).
  - MD-199 live parts (a section «Animate», the wall's first, then zone and place; Over the wall: real map + the hour; the wall changes while playing) + MD-265 (segmented by group, Any time, Over the wall inside Wall, Styles out of the list, List ‖ Timeline out).
  - MD-255 live parts (Animate = the Media page; same head and tools; on screen and in the dock the same) + MD-263 (no Compose in the list).
  - MD-256 live parts + MD-267 rule (a wall animation's controls in the dock head row; an item's in the tab under the piece; screen row → item page playing).
  - MD-236 live part (a screen row opens the item page of that animation playing).
  - MD-68 live parts (a page of its own built on the common structure; the doors as MD-79).
  - MD-328 (presets = Wall Life looks; wall animations = Wall Life uses; budget = `EffectBudgetRule`).
- **N/A: superseded parts:** MD-199 «Compose (CTA) no topo» and «Estilos» (→ MD-263/265); MD-255 List ‖ Timeline, groups «The wall around it · Its items», Compose in the head (→ MD-263/265); MD-256 «barra em cima da doca» (→ MD-267: the head row); MD-236 «a folha vira leitor» (→ MD-256/267).
- **Needs the developer's OK (cross-domain, MD-328 rec.):** reading the Wall Life document for the Animate list and presets.

## Depends on (built)
- Wall Life (Wall, built): `Wall/Runtime/Data/WallLifeDocument.cs` (`looks` = `EffectDefinition` {id, name, kind, knobs, calm, reduced, still, cost}; `uses` = `EffectUse` {id, name, look, …}; `budget`), `Wall/Runtime/Rules/WallLife/WallLifeDirector.cs` (pure: which uses play, envelope, slots), `WallLifeLookRule`, `WallLifeTriggerRule`, `WallLifeFlashRule`, `EffectGuardRule`; Services `EffectKinds` (kinds incl. `MapLayer` «map layer»), `EffectLookFacts`, `EffectBudgetRule`; Editor 5.2 `library.media-looks`, 3.1.5 / 3.3.5 On the wall.
- WallTime: `TimeStop.scene`, `TimeHighlight.scene` (a stop/highlight that opens a wall-life scene), `TimeState` (the hour pill reads it).
- U-MD1: `MediaRecord.animation {base, owner, preset, styles[], calm, loops, about}`, `MediaKindsRule`. U-MD4: `MediaGalleryPage`, `GalleryFilterRule`, `DockHeadRule` states. U-MD7: `AnimationViewRule`, `AnimationOverlay`. U-MD3: `TsOrnament` anchors `PieceBottom` / `DockHead`.
- Card: `Card/Runtime/Navigation/BuiltInFamilies.cs` (families: about 10, stories 20, media 30, ar 35, …; the bar reads them; no `animate` family yet), `CardNavModel`.

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named».
- **Doc final:** a steps 10 `m15_ani_item`, 11 `m16_wall_w`; b rows «Página Animate (por grupo)» (`m16_ani_s`, `m16_ani_w`, `m16_ani_map`), «Parede a tocar (linha da cabeça)» (`m16_wall_w`); c «Vista da animação · grupos» (`AnimationViewRule`, `AnimateGroupRule`).
- **R13** («R13 · 1 · Animate · Versão recomendada A «por onde toca»», «Filtros do Animate · opções», «A mesma regra nas outras barras»): `m16_ani_w`, `m16_ani_map`, `m16_ani_pics`, `m16_ani_s`, `m16_wall_w`, options `m16_ani_b`, `m16_ani_c`.
- **R12** («R12 · 4 · Animate = página Media + página do item»): `m15_ani_s`, `m15_ani_w`, `m15_ani_wall`, `m15_ani_item`, `m15_ani_grid_s` (B), `m14_ani_s` (C).
- **R11** («3 · Animate ↔ a aba Animate»): `m14_ani_s`, `m14_ani_w`, `m14_ani_wp`.
- **R10** («Animate · Versão recomendada A «Lista + leitor»»): `m13_a_rest`, `m13_a_play`, `m13_a_v2` (time keys → Over the wall), `m13_a_v3`.
- **R9** («Media na parede · comandos no canto da peça»: `m12_d_animate`; «Cada bloco decide»: Animate 5.5 cm).
- **R3** («R3 · 5 · Animações, o estudo fundo»): `m6_a_door`, `m6_a_page`, `m6_a_photo`, `m6_a_3d`, `m6_a_stack`.
- **R2** (record): `m5_fx_alive`, `m5_fx_quake`, `m5_fx_comic`, `m5_fx_on_wall`.

## Lab source to port
- None saved for the Animate page (mockups). Wall Life is ported (`src/world/wall-life.js` → `WallLifeDirector`).

## Unity today
- **Exists, reuse:** Wall Life (looks, uses, director, budget) plays the wall's own animations; `EffectKinds.MapLayer` is the real-map look; `TimeStop.scene` / `TimeHighlight.scene` open the hour scenes (1755, Rebuilding, Today).
- **Exists, change:** `BuiltInFamilies` gains `Animate = "animate"` (its order and the bar of 6 = U-MD15, MD-228; until then order 32 after Media); its section is the Animate page (a section host like Media's).
- **New** (nada encontrado: `class AnimatePage|AnimateGroupRule|AnimateSetSource|OverTheWallRule` under `Framework/**`):
  - `Media/Runtime/Sets/AnimateSetSource.cs`: the place's Animate set = animation records whose base is the place's (`m:`/`p:`/`w:` inside the place) + the wall's Wall Life uses as items (read, never copied) + the zone's (planned); wall first, then zone, then place (MD-199).
  - `Media/Runtime/Rules/AnimateGroupRule.cs` (pure, MD-265): `(animation base) → Wall | Picture | Model`; `Groups(set) → present groups with counts`; `< 2 → none`; default Wall.
  - `Media/Runtime/Rules/OverTheWallRule.cs` (pure): `(map looks, time stops with scenes, now) → chips [Real map · 1755 · Rebuilding · Today], selected`; Real map = a Wall Life `map layer` use toggled; an hour chip = `TimeState` sweep to the stop.
  - `Media/Runtime/Page/AnimatePage.cs`: `MediaGalleryPage` in List view with `AnimateSetSource`; row = `TsSegmented` Compact (groups) + `TsField` button «Any time» (> 6); no Compose/Styles; a row tap: wall → play (Wall Life use on) + `DockHeadRule` PageControls; item → screen: open the item page playing; world: fly + tab (U-MD10).
  - Wall playing controls: ❚❚ · ■ · Style · time · Compose · Full in the `TsSheet` head row (U-MD3), progress edge 3 pt accent.

## Data
- **F:** opens in Wall; Any time only > 6; dock 5.5 cm (MD-194, card data U-MD3).
- **A:** `app/media.json › animate {filter: "by_group", view: "list"}` (U-MD1 document).
- **P:** records `kind:"animation"` (U-MD1); `wall-life.json › looks/uses` (exists); `time.json` stops with `scene` (exists). Nothing new (MD-328).
- **V (session):** the chosen group, the playing animation, Real map on.

## Editor
- **4.3 Blocks › Animate:** Filter (By group (default) · Chips · List ‖ Map) · View (List (default) · Grid) (`card:blocks[animate].filter`, `.view`; MD-255/265) — the card's Animate section rows (DC node; the rows are the Media kit's options mirrored by inherit, never duplicated: empty = 1.2.12 › Animate).
- **1.2.12 › Animate** (new foldout): Filter · View defaults (`app.media:animate.filter`, `.view`).
- **5.1 an animation:** Base · Owner · Effect preset (a Wall Life look picker) · Styles · Calm · Loops · About (U-MD1/U-MD7 fields; the preset picker lists `wall-life.json › looks`).
- **5.2 Media looks › Effect presets:** = the Wall Life looks (exists); Loops knob (MD-140).
- **Index change:** `app.design-system.media-kit.animate-filter`, `.animate-view`; `card.blocks.animate-filter`, `.animate-view` (unity column: inherits 1.2.12); `library.all-media.record-animation-preset` (source = wall-life looks); counts + EDITOR_INDEX.md.

## Steps
1. **Engine:** `AnimateGroupRule`, `OverTheWallRule` + tests; `AnimateSetSource` (+ test with a LivingRoom fixture); the `animate` family; Editor rows.
2. **Skin A:** `AnimatePage` on screen (groups, Any time, Over the wall chips).
3. **Skin B:** in the dock; the wall playing → head row + progress; Real map on.
4. **Wiring:** a screen row → the item page playing (U-MD7); a world item → U-MD10's flight (stub until U-MD10: the piece stays, the tab shows the buttons).
5. Visual walk, then tests.

## Visual walk
1. Wall · Pictures · 3D with counts; only present groups; one group = no segmented; opens in Wall. [prints ×3]
2. Any time only with > 6 animations. [yes/no]
3. Over the wall chips at the end of Wall; Real map on = the plan over the wall + pill «The real map · 1650»; an hour chip sweeps the wall's time. [prints + log]
4. No Compose and no Styles rows in the list. [yes/no]
5. Wall playing: the head row swaps (200 ms cross-fade) to ❚❚ · ■ · Style · 0:14 / 0:40 · Compose · Full; 3 pt progress on the dock's top edge; ■ returns the filters. [frames]
6. Screen: a row opens the item page playing that animation. [print]
7. Reduce Motion: the calm version of the look; Calm on. [print]

## Tests (feature tier)
- **EditMode, new:** `AnimateGroupRuleTests`, `OverTheWallRuleTests`, `AnimateSetSourceTests`.
- **EditMode, kept green:** `WallLifeDirectorTests`, `WallLifeLookRuleTests`, `ServicesEffectBudgetTests`, `WallEffectGuardTests`, `CardNavModelTests`, `RulePurityTests`, `AssemblyLevelTests`, `EditorRowBindingTests`.
- **PlayMode, new:** `AnimatePageSceneTests` (real taps: group, chip Real map, a wall row → head row controls + ■; a screen row → item page playing).
- **PlayMode, kept green:** `WallLifePlayerTests`, `EffectDirectorSceneTests`, `PoiCardNavBarSceneTests`.
- **Planted break, seen red once:** `AnimateGroupRule` maps a `p:` base to Picture → `AnimateGroupRuleTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.AnimateGroupRuleTests","TileStories.Editor.Tests.OverTheWallRuleTests","TileStories.Editor.Tests.AnimateSetSourceTests","TileStories.Editor.Tests.WallLifeDirectorTests","TileStories.Editor.Tests.WallLifeLookRuleTests","TileStories.Editor.Tests.ServicesEffectBudgetTests","TileStories.Editor.Tests.WallEffectGuardTests","TileStories.Editor.Tests.CardNavModelTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.AnimatePageSceneTests","TileStories.Tests.WallLifePlayerTests","TileStories.Tests.EffectDirectorSceneTests","TileStories.Tests.PoiCardNavBarSceneTests"]`

## Risks / traps
- One player of the wall's life: the Animate page asks Wall Life to play a use; it never drives the wall itself (one owner, `WallLifeDirector`). The budget (`EffectBudgetRule`) may refuse: say why in a notice, never stack.
- The hour chips move the wall's time through `TimeState` / `TimeSweepRunner` only.
- The card section's position in the bar is U-MD15 (DC-16 ↔ MD-228); don't reorder families here beyond adding `animate`.

## Out of scope
- The world flight of an item animation and the tab under the world piece (U-MD10). Compose (Album). The zone's animations (planned subject, MD-29/38). Effect looks' authoring (Wall Life / 5.2, exists).

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-MD9/` + XML + the MD-328 mapping as built (Animate item → record or Wall Life use).

## LY-MD notes
- `m16_ani_s` lacks the Guide in the bar (doc final j): the LY-MD print restores it.

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- **Dev 12 Dec, binding:** (1) Animate = a card block family placed after Media (MD-358; `BuiltInFamilies.Animate` after `media`; the bar position stays U-MD15). (2) MD-328 accepted (b): presets/styles = Wall Life looks; the wall's own animations = Wall Life uses. (3) A new item animation may create new looks, elements or tokens when that makes a better animation: always in the central Wall Life library, never inside the item; at once reusable by the wall and other media (MD-357).
- **Editor:** 5.1 an animation › Effect preset (Wall Life look picker) + «New look…» (adds an `EffectDefinition` to the library, `wall-life.json › looks`; one Undo); Styles = more look ids; no Calm field (the look's `calm`/`reduced`). 5.2 Media looks lists the new look with «Used by N» (wall uses + animation records).
- **Out of scope correction:** «Effect looks' authoring (Wall Life / 5.2, exists)» stays Wall Life's; this block only adds the «New look…» entry point that calls it.
- **Open (to the Architect):** the developer said «App tab / Wall Life»; Unity keeps looks per wall (`wall-life.json`, WallDocumentScope.Wall) over a framework seed. Rec.: write to the wall's library now; an app-level look library is a Wall Life domain decision.
- MD-346/352 previews of the Animate list rows (the look playing its preview range; Reduce Motion = still).

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-14, md-29. Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).

## Update 13 Dec · MD-L2 (binding over this packet)
- Split (MD-575): **U-MD9a engine** now (`U-MD9a_go.md`: steps 1 without the 4.3 rows: `AnimateSetSource`, `AnimateGroupRule`, `OverTheWallRule`, `animate` family order 32, 1.2.12 Filter · View rows); **U-MD9b skin** = steps 2-5 + the `animate` block kind, 4.3 rows and «New look…», after U-MD4b, U-MD7b and U-MD3b. Engines order: U-MD9a, then U-MD5a (MD-576).

## Update 14 Dec · MD-L4 (binding over this packet)
- U-MD9a built (af3b988). **U-MD9b** = `U-MD9b_go.md`, two rounds (MD-632): part 1 (family `animate` + colour md-14 rgb(147,50,34), block kind + 4.3 rows, the Checked form + stand-ins, «New look…») before U-MD4b; part 2 (draft data MD-633, `AnimatePage`, Over the wall, the wall playing in the dock head) after U-MD4b.
