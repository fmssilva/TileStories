# U-DC15 · The show frame + addressable targets · L · engine now · skin after LY2
Shared rules + names + the traced example: `_README.md` §2-§3. OK given 10 Dec (DC-211: registry in Services, frame out of the Card). Base of U-DC16, 17, 20, 11, 21 and of M15 (the agent's tools).

## Goal
Everything showable gets one address (a text path), one registry of resolvers (each domain registers its prefix, like actions), and per node the step the visitor takes to reach it (`Reach`). The camera corners become an App tab component (`TsShowFrame` + `ShowFrameRule`), the card's show mark uses them on pictures and a gold left bar on blocks (the ring and the box rim leave), the guide gets one `show {target, says}` action (show_block/show_media become shortcuts that write a path), and the panel's context carries `Here`.
**Done =** prints: corners on a square/vertical/horizontal detail before/after zoom, the gold bar on a block, × 4 looks; Editor 1.2.4 + 7.2 + 7.5 (dark); `ShowTargetTests`, `ShowFrameRuleTests`, `ShowTargetRegistryTests`, `CardShowActionsTests`, `ShowFrameSceneTests`, `GuideShowSceneTests` green in the copied XML.

## Decisions (verbatim)
- [x] DC-210 · Moldura de câmara = tab App 1.2.4 «Show frame» (`TsShowFrame` + `ShowFrameRule`, Services): um look, uma regra de forma/zoom; os clientes dão um alvo; substitui o anel do `CardShowMark` · rec. · DC7 · aceite 10 dez
- [x] DC-211 · Alvos endereçáveis: caminho `poi:<id>/s:<família>/b:<bloco>/m:<item>/d:<pormenor>` (+ `r:` `p:` `w:` `@x,y,w,h`); `ShowTargetRegistry` em Services, cada domínio regista o resolvedor do seu prefixo; o nó dá nome, retângulo/quadrilátero ao vivo, pormenores e Reach; ids são chaves · rec. · ⚠ entre domínios, OK dele · DC7 · aceite 10 dez
- [x] DC-213 · Guia IA: `list_targets` (só leitura; o lugar + o que está à vista; ≤ 60) + ação `show {target, says}`; id errado → responde com os nomes que existem; no M15 · rec. · DC7 · aceite 10 dez
- [x] DC-215 · `AskContext` ganha `Here` = o caminho do que está à vista; painel e agente leem um só endereço · rec. · DC7 · aceite 10 dez
- [x] DC-221 · Mostrar um bloco = barra dourada à esquerda (DC-156) também no Unity; o contorno do U-DC9 muda no U-DC15; a barra do Lab passa de accent a dourado · rec. · DC7 · aceite 10 dez
- [x] DC-173 · Parte de uma imagem = cantos de câmara ajustados ao pormenor (3 pt dourado CTA + linha escura, 28 % do lado menor, 12-26 pt); substitui o anel (DC-130, parte de DC-156) · rec. · DC5 · OK dele 10 dez (b cantos)
- [x] DC-174 · Pormenor pequeno (< 1/3 da imagem ou < 60 pt): os cantos vão à borda e a imagem faz zoom até ~80 % (0,6 s, máx. 4×, `ZoomPanRule`); fica a frase (≥ 3 s); ✕ suave a 1,2 s (32/44 pt); volta em 0,4 s; Reduzir movimento = esmaecer · rec. · DC5 · OK dele 10 dez; a moldura mantém a forma do pormenor (quadrado/vertical/horizontal) e ajusta-se sem deformar → DC6
- [x] DC-196 · Zoom: os cantos mantêm a forma do pormenor; um só fator = mín(0,8·L/l, 0,8·A/a, 4); «pequeno» = < 1/3 nos dois lados ou lado menor < 60 pt; os cantos seguem o pormenor (muda DC-174) · rec. · DC6 · aceite 10 dez
- [x] DC-156 · Um só modo de mostrar (visita e chat): bloco = barra dourada à esquerda (a da visita) · frase = leitura acesa no texto · parte de imagem = anel (DC-130) · item de galeria = rolar + aro CTA · ponto 3D = o modelo vira + farol (→ Média) · ponto na parede = farol + borda e seta (AT-24) · rec. · DC4 · aceite 10 dez
- [x] DC-158 · Escurecer o resto fica fora do mostrar (ele tirou-o na ronda 22); continua opção da visita · rec. · DC4 · aceite 10 dez
- [x] DC-130 · O anel do «mostrar» é sempre dourado CTA, assente no lugar do bloco, sobre qualquer imagem · aplicado U-DC9
- [x] DC-161 · Editor: 1.2.7 Panel estados Normal · CTA · Live; 1.2.10 Aurora nos dois modos + linha «Live light» (Comet · Still · Off); 7.2 Focus também no mostrar do chat, barra dourada; «a mascote aponta» no Mini → «olha» · rec. · DC4 · aceite 10 dez
- [x] DC-181 · Editor: zero cliques novos; 7.2 Focus › Into pictures = «Corners, zoom when small» (omissão) · Corners · Ring; 7.1.4 «On the card» célula por Estilo (Walks out · Looks from the Mini); regiões = as do 3.3.7 Guide script › Spots it names (o `show_media` escolhe pelo nome); Unity precisa do desenhador de região no POI Editor · rec. · DC5 · aceite 10 dez
- [x] DC-182 · Dados: `places/<id>.json › tour.steps[].cues[] {at, region}` novo no Unity; `show_media` passa de ponto a `region` (ponto como recurso); `app/guide.json › focus.into_pictures`, `mascot.on_card{premium, playful}` · rec. · DC5 · aceite 10 dez
- [x] DC-199 · Conflitos: ordem única visitante › painel aberto › guia a falar › guia a mostrar › oferta › resto; movimento: Reduzir movimento › Calmo/poupança › Estilo; regras novas: pinch do visitante acaba o zoom do guia; a leitura acende o texto à vista (bloco, senão legendas; bolha só no chat); o contorno para enquanto o Azu voa; os cantos ganham ao lugar do Azu; o gravador traz o Azu à cabeça do painel; só o toque longo pega no Azu · rec. · DC6 · aceite 10 dez
- [x] DC-229 · O anel `spotlight_crop` do herói fica como look do herói; se passa a look da moldura decide-se na revisão do herói/Média · rec. · DC7 · aceite 10 dez
- Depends on (built): 
- [x] DC-85 · Uma ação «mostrar» colapsa o painel no Mini do guia; o cartão rola até ao bloco e realça o ponto; ⌃ reabre o chat; as linhas «Showed you…» ficam no chat; o Mini fica depois de ele calar · rec. · DC2-S
- [x] DC-86 · Ferramentas do agente = ações do registo; novas `show_block` / `show_media` (Card); `GuideShowRule` + `GuideThread` (Guide) · rec. · DC2-S
- [x] DC-129 · `ActionContext.Args` = mapa de texto (os argumentos das futuras ferramentas do agente) · aplicado U-DC9
- [x] DC-131 · A luz sai com ⌃, com o «mostrar» seguinte ou ao fechar o cartão · aplicado U-DC9
- [x] DC-137 · Um «mostrar» rola como um salto de leitura (sobe a Full quando a barra o pede); em Half no telemóvel o Mini tapava o ponto · aplicado U-DC9

## See first
- Look source: LY2 validated prints when they exist; until then:
- `dc3/g6_zoom_shapes.jpg` (3 small details: square · vertical · horizontal; top = corners on the detail, bottom = after zoom: corners keep the shape, the picture grows evenly), `dc3/g5_img_opts.jpg` (small detail 34×36 pt → corners + zoom; big detail → corners only; the ring rejected), `dc3/g5_zoom_strip.jpg` (zoom motion 0.6 s, ✕ at 1.2 s; SUPERSEDED only in «corners go to the image edge» → DC-196), `dc3/g4_sh_block_bar.jpg` (block = the gold left bar), `dc3/g4_sh_gal.jpg` (gallery item: scroll + CTA ring on the item), `dc3/g5_final.jpg` / `dc3/g6_final.jpg` (integrated: Premium Mini looks + corners).
- DC3 doc › DC7 §2 (the two diagrams: one frame three parents; the path → reach → hand → frame), §4 map rows «Moldura de câmara», «Alvos endereçáveis», «Mostrar um bloco», DC7 «No Editor / No código / Nos dados».

## Lab source to port
- `guide/focus.js`: the left bar `FC_BAR_W=4`, `FC_BAR_GAP=6` (:74); `fcBar` (:81-84): left = block left − 6 − 4 (min 2), top = max(block top, scroller top + 4, card top band bottom), bottom = min(block bottom, scroller bottom − 4), skip if < 8 px; old bar fades and is removed after 340 ms. `focus.css`: fade `--ts-duration-slow` 0.36 s; breath 1 → 0.78 → 1 over `--ts-duration-pulse` 1.8 s after 0.5 s; Reduced/Calm: no breath. **Colour: CTA gold** (the Lab's accent is the old colour, DC-221).
- `guide/focus.js` `viewOf` (:23-26) zoom window = the region grown to the box's aspect, cap 2.6× → **Unity uses DC-196's factor and 4×** (DC-222 updates the Lab later); `zoomImg` (:27-32) reduced path: fade out 0.5 s, switch after 0.22 s, fade in.
- `agent/agent.js` `agTargets` (:79-80) and `guide/ask.js` (:4-11): today's target ids `b:<blockId>`, `r:<rowId>`, `story`, `poi:<id>` — the path keeps them as segments.
- No camera corners in the Lab src (mockup only): numbers from DC-173/174/196.

## Unity today
- Exists, change:
  - `Card/Runtime/Sheet/Screen/CardShowMark.cs`: `Light(slot, item, Vector2? point)` → `Show(ShowNode node)`: a block → the gold bar (new element `card-show__bar`, absolute in the scroller's content, Lab geometry above); a picture detail or `@rect` → `TsShowFrame` on the picture frame (`card-image`), zoom when `ShowFrameRule.Small`; a point (old `show_media` point) → the frame at 44 pt on it; a gallery item (`m:` in a strip) → scroll the strip + `TsHalo` Box on the tile (DC-156). The ring (`card-hero__ring` + `card-show__ring`) and the box rim leave (DC-130 ends; the hero's own `spotlight_crop` ring stays, DC-229).
  - `Card/Runtime/Sheet/CardShowActions.cs`: `show_block` / `show_media` keep their keys and args (`block`, `item`, `point`, `says`) and become shortcuts: they build a path (`poi:<place>/b:<block>[/m:<item>][/@x,y,.06,.06]`) and run `show` through `ActionRegistry` (never a Guide type). `Point(...)` parser stays.
  - `Card/Runtime/Sheet/Screen/PoiCardHost.cs`: `ShowBlock(...)` → `Show(IReadOnlyList<ShowNode> nodes, string says)` (opens/scrolls as today, then `ShowMark.Show(leaf)`); `Showed` event unchanged.
  - `Card/Runtime/Sheet/Screen/ZoomPanSurface.cs` + `Card/Runtime/Rules/Blocks/ZoomPanRule.cs` (exist, 1-4×): the guide's zoom calls `ZoomPanRule.ZoomAbout`; a visitor pinch while the guide zoomed ends the guide's zoom (state handed over, corners stay where the visitor sees them, DC-199).
  - `Guide/Runtime/Rules/Ask/AskContextRule.cs`: `AskContext.Here` (string path). `AppShell/Runtime/Main/GuidePanelHost.cs` (:233) fills it from `CardShowTargets.Here(...)`.
  - `Guide/Runtime/Tour/GuideActions.cs`: registers action `show` (key `show`, args `target`, `says`; scope Guide; offered only with a target): resolve → run each node's `Reach.Go` in order without the hand (the hand comes in U-DC17) → leaf `Show` → the Mini fold (`GuideShowRule`, exists). Wrong id → false + `ShowTargetRegistry.LastError` names what exists (DC-213).
  - `AppShell/Runtime/AppActions.cs`: builds nothing new; `AppShowTargets` beside it.
- New (Services.Ui, namespace `TileStories.Services`):
  - `Services/Runtime/Ui/Show/ShowTarget.cs` (pure): `Parse(string)` → segments `(prefix, id)`; `Format(...)`; `Relative(string legacyRef, string place)` (`hero`, `b:x`, `r:y` of `GuideStep.ref` → `poi:<place>/…`); `@x,y,w,h` (invariant floats 0-1 of the parent node's rect). Ids are keys, never names.
  - `Services/Runtime/Ui/Show/ShowNode.cs`: `ShowNode {string Path, Kind, Id, Name; Reach Reach; Func<Rect?> Rect (live, panel space); Func<Vector2[]> Quad (world, U-DC11); Func<IReadOnlyList<ShowNode>> Details; bool InView; Func<bool> Show; Action Clear}`; `enum ReachKind { BarItem, SubRow, Scroll, Link, Tab, SheetStop, Marker, WorldMove, None }`; `Reach {ReachKind Kind; Func<VisualElement> Control (what a hand taps); Func<bool> Go (do it for real)}`.
  - `Services/Runtime/Ui/Show/ShowTargetRegistry.cs`: `Register(string prefix, IShowResolver r)` (duplicate prefix = boot error, like `ActionRegistry`); `Resolve(string path, string here, out string error)` → nodes root→leaf; unknown prefix → error naming it («no resolver for p: — the Media domain registers it»); unknown id → error listing the names at that level; `List(string place, int max = 60)` → rows `{path, name, kind, inView}` (the `list_targets` contract, read only; M15 wires the tool).
  - `Services/Runtime/Ui/Components/Show/ShowFrameRule.cs` (pure): `CornerLength(w,h) = clamp(0.28·min(w,h), 12, 26)`; point → 44×44; `Small(detail, image) = (dw < W/3 && dh < H/3) || min(dw,dh) < 60`; `Factor = min(0.8·W/dw, 0.8·H/dh, 4)`; `Fit(rect, band)` keeps the frame inside the screen band; timings F: zoom 0.6 s cubic, back 0.4 s, ✕ at 1.2 s, hold ≥ 3 s, Reduce Motion fade 0.2 s.
  - `Services/Runtime/Ui/Components/Show/TsShowFrame.cs` (`[UxmlElement]`): 4 L corners, 3 pt CTA gold (`--ts-wall-mark` family, the CTA token) + a 1 pt dark line under each (reads on light and dark), `Painter2D` (`lineCap Round`); `SetRect(Rect)` or `SetQuad(Vector2[4])` (perspective, U-DC11); the soft ✕ (`TsIconButton` "close" on dark glass 42 %, 32 pt drawn, 44 pt target) after 1.2 s; `Closed` event; never takes a tap but its ✕.
  - `Services/Runtime/Ui/Components/Show/Show.uss`.
- New (Card): `Card/Runtime/Show/CardShowTargets.cs` — resolver for `poi:`; segments `s:<family>` (section) → `b:<block key>` → `m:<item index>` (picture n of the block; Media's record id later) → `d:<region id>` (U-DC16) | `@rect`; `r:<story row>`; `Reach`: place = `SheetStop` (Half), section = `BarItem` (the bar's item; `SubRow` when the family sits in a sub-row), block = `Scroll` (`NavController.JumpToBlock`), media = `Link` (preview → its page; inline picture = `None`), detail = `None`; `Here(PoiCardHost)` → the path of the block/picture in view. Registered by `AppShowTargets`.
- New (AppShell): `AppShell/Runtime/AppShowTargets.cs` (`Current`, `Build()` registers `CardShowTargets`; `WallShowTargets` joins in U-DC11); the Guide gets it through a `Func<ShowTargetRegistry>` set by the root (as `PoiCardHost.Actions`).
- Media's `p:` and `m:<record id>`: an empty, documented extension point — no resolver registered; the error says the Media domain registers it.

## Data
- F: the frame's numbers above; the `ReachKind` list.
- A: `guide.json › focus` new group `FocusSettings` in `GuideDocument` (+ `G("focus")` in `WallDataFileMap`): `{"focus": {"on_block": "bar", "into_pictures": "corners_zoom"}}`; `on_block` = bar (default, gold) | spotlight («Dim the rest», the tour only, DC-158) | ring | none; `into_pictures` = corners_zoom (default) | corners | ring. Readers: `CardShowMark` (through the show action's args), the tour.
- P: ad hoc targets live only in memory (the agent's `@rect`). V: none.
- Look: tokens `--ts-frame-stroke` (3), `--ts-frame-under` (dark line), CTA gold (exists). No `design.json` field (zero clicks).

## Editor
- 1.2.4 Components: new passive foldout «Show frame» (id `app.design-system.ui-components.show-frame`, read only): "The camera corners that show a detail: four gold corners with a dark line, 28 % of the shorter side (12-26 pt), 44 pt on a point; a small detail zooms in by one factor (at most 4×); a soft close after 1.2 s. Used by the card, the 3D model and the wall." ▶ on the foldout (a picture with a detail on the Game view).
- 7.2 The tour › `guide.the-tour.focus-the-spotlight-the-demo-hand-and-the-beat-c` «Focus»: two bound rows `guide.the-tour.focus.on-a-block` «On a block» (`field: guide:focus.on_block`, options bar «The left bar» default · spotlight «Dim the rest» · ring «Soft ring» · none «Off»; help: "How the guide shows a block, on a tour and in a chat: a gold bar at its left by default.") and `guide.the-tour.focus.into-pictures` «Into pictures» (`field: guide:focus.into_pictures`, options corners_zoom «Corners, zoom when small» default · corners «Corners» · ring «Ring»).
- 7.5 Ask the mascot: new read-only table `guide.ask-the-mascot.what-the-guide-can-show` «What the guide can show»: the chosen place's targets (generated by `ShowTargetRegistry.List`), names never ids (`EditorNames`), each row › to its home (3.3.6 block, 5.1 picture, 3.3.7 spot). No edit.
- Index change: the 4 ids; EDITOR_INDEX.md regenerated.

## Steps
1. Engine A: `ShowTarget` (+ legacy refs) and `ShowFrameRule` with their tests.
2. Engine B: `ShowNode`/`Reach`/`ShowTargetRegistry` + tests; `CardShowTargets` (resolver + `Here`) + `AppShowTargets`; `AskContext.Here`.
3. Engine C: action `show`; `show_block`/`show_media` → shortcuts; `CardShowActionsTests` (each shortcut = the expected path).
4. Data + Editor rows (Focus × 2, 1.2.4 Show frame, 7.5 table).
5. Skin A: `TsShowFrame` in the component gallery (Phase A); then `CardShowMark` corners + zoom + ✕ + pinch hand-over.
6. Skin B: the gold bar; gallery item ring; the ring code deleted.
7. Visual walk → tests.

## Visual walk
1. Corners on a big detail (> 1/3): corners only, length 28 % of the shorter side within 12-26 pt, 3 pt gold + dark line, readable on a light and a dark picture? [yes/no + measured length]
2. Small square / vertical / horizontal details: zoom by one factor (measured factor = min(0.8W/w, 0.8H/h, 4)), corners keep the detail's shape after zoom, never at the picture's edge? [factor per print]
3. ✕ appears at ~1.2 s, 44 pt target; tap = back in 0.4 s; the end of the phrase (≥ 3 s) also goes back? [yes/no]
4. Visitor pinch during the guide's zoom: the guide's zoom ends, the corners stay on what the visitor sees? [yes/no]
5. A point (old show_media point): 44 pt frame? [yes/no]
6. Block shown: 4 pt gold bar 6 pt left of the block, clipped under the card's top band, breathing 1 → .78; no ring, no box rim? Reduce Motion/Calm: no breath? [yes/no ×2]
7. Gallery item: the strip scrolls to it, CTA ring on the tile? [yes/no]
8. 4 looks for 1, 2, 6: contrast of the corners on the real pixels (≥ 3:1 for a graphic) [ratio]
9. Editor (dark skin, default + 620 pt): Focus rows change the Game view at once; 1.2.4 Show frame ▶; 7.5 table lists names with › links? [yes/no per row]

## Tests (feature tier)
- EditMode (new): `ShowTargetTests` (parse/format round-trip; `b:`/`r:`/`hero` legacy refs equal their full paths; `@rect` invariant culture; ids never names), `ShowFrameRuleTests` (corner length clamp; 44 pt point; Small both rules; factor with the 4× cap; fit inside the band), `ShowTargetRegistryTests` (unknown prefix = named error; duplicate prefix = error; Card resolver gives `Reach` per node: Half · bar · scroll · link · none; wrong id lists names; `List` ≤ 60), `CardShowActionsTests` (each shortcut = its path). Changed: `GuideShowRuleTests`, `AskContextRuleTests` (`Here` cleared off the card).
- PlayMode (new): `ShowFrameSceneTests` (a picture: corners on a big detail; a small detail: zoom and back; visitor pinch ends the guide's zoom — the shared finger helper `PoiCardTapZoomTests.AddFinger`). Changed: `GuideShowSceneTests` (block = gold bar, no ring), `PoiCardShownSceneTests` if it asserts the ring.
- Guards: `UiKitGuardTests`, `LiteralGuardSpecTests`, `DomainCategoryGuardTests`, `AssemblyLevelTests` (Services.Ui must not reference Card/Guide), `EditorRowBindingTests`, `CompositionRootGuardTests`.
- Filters: EditMode `test_names: ["TileStories.Editor.Tests.ShowTargetTests","TileStories.Editor.Tests.ShowFrameRuleTests","TileStories.Editor.Tests.ShowTargetRegistryTests","TileStories.Editor.Tests.CardShowActionsTests","TileStories.Editor.Tests.GuideShowRuleTests","TileStories.Editor.Tests.AskContextRuleTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.LiteralGuardSpecTests","TileStories.Editor.Tests.DomainCategoryGuardTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.CompositionRootGuardTests"]`; PlayMode `test_names: ["TileStories.Tests.ShowFrameSceneTests","TileStories.Tests.GuideShowSceneTests","TileStories.Tests.PoiCardShownSceneTests"]`.

## Risks / traps
- A renamed block breaks a stored path: ids are keys (`block_N`, never reused), never names; the round-trip test guards it.
- Two owners: the ring must be deleted, not left beside the frame; `CardShowMark` stays the card's one mark.
- Zoom = transform only (`style.scale`/`style.translate` inside an `overflow: hidden` frame), never layout.
- Guide ↔ Card only through the registries and the AppShell root (`AssemblyLevelTests`).
- `@rect` floats with `CultureInfo.InvariantCulture` (a PT device writes commas).
- The 7.5 table is generated: never an editable copy of the targets.

## Out of scope
- The hand and the visible steps (U-DC17: here `Reach.Go` runs at once). Named regions and the region drawer (U-DC16: `d:` resolves to nothing until then; `@rect` works). The wall `w:` (U-DC11). Media's `p:` and media records (MD). The agent tools `list_targets`/`show` wiring (M15: this block gives the contract). Lab zoom 2.6 → 4× (DC-222, Lab lane).

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-DC15/` + XML + the path grammar as built (one line per prefix).

## LY2 notes (validated 10 dez, `decisions/layouts.md`; look source = LY2 prints + LY2b section once published)
- LY2-16 gold bar 8 pt from the content (done in ShowFrameRule.BarGap, da7551e).
- LY2-04 phone landscape: «Showing you» moves to the foot-left (the Mini's place, LY-11); the sheet is all for the picture.
