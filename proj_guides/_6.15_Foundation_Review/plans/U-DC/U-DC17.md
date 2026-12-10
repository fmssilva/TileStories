# U-DC17 · The hand shows the way · M · engine now · skin after LY2
Shared rules + names + the traced example: `_README.md`. Needs U-DC15 (`ShowNode.Reach`, the `show` action). U-DC16 optional (paths ending in `d:` simply frame nothing until regions exist).

## Goal
A path becomes the ordered list of visible steps the hand takes, the visitor's own way (tap the bar item, scroll, tap the preview, the page opens, the frame): the same for Editor tours, the live guide's answers and (later) the wall. At most 3 steps are shown; longer paths show the first and the last and fade the middle with the path's label. The visitor always wins: one tap jumps to the end.
**Done =** a 4-frame print strip of a path + the fade-with-label print match the look source; `ShowPathRuleTests`, `DemoHandRuleTests`, `ShowPathSceneTests`, `NavigationBarEditorTabTests` green in the copied XML; the «Bar Actions» real-window test present and green (DC-123).

## Decisions (verbatim)
- [x] DC-164 · A mão (demo-hand) fica: o Azu navega até ao que quer mostrar como o visitante faria (rola, toca no botão, abre a página), nunca salta de repente; mantém a orientação e ensina a app · pedido dele 10 dez · DC5 · aceite 10 dez
- [x] DC-179 · A mão navega (DC-164): cada mostrar (visita e conversa) chega pelos passos do visitante (barra → rolar → tocar → página abre → barra dourada); ≤ 3 passos, mais = 1.º e último + esmaecer com etiqueta do caminho (~3 s); um toque salta para o fim; substitui DC-159 «mão só para gestos» · rec. · DC5 · OK dele 10 dez
- [x] DC-216 · Cada nó do caminho diz como o visitante lá chega (Reach: bar_item · sub_row · scroll · link · tab · sheet_stop · marker · world_move); um caminho = os passos visíveis que a mão faz, para visitas, guia ao vivo e parede · pedido dele 10 dez · rec. · DC7 · aceite 10 dez
- [x] DC-218 · A mão = componente da tab App (1.2.4 «Demo hand», `TsDemoHand`); clientes: visitas, guia ao vivo, «Show me», dicas do jogo Lay it on the wall · rec. · DC7 · aceite 10 dez
- [x] DC-199 · Conflitos: ordem única visitante › painel aberto › guia a falar › guia a mostrar › oferta › resto; movimento: Reduzir movimento › Calmo/poupança › Estilo; regras novas: pinch do visitante acaba o zoom do guia; a leitura acende o texto à vista (bloco, senão legendas; bolha só no chat); o contorno para enquanto o Azu voa; os cantos ganham ao lugar do Azu; o gravador traz o Azu à cabeça do painel; só o toque longo pega no Azu · rec. · DC6 · aceite 10 dez
- [x] DC-123 · Teste de janela real da linha «Bar Actions» no U-DC8 · rec. · aceite 10 dez
- Depends on (U-DC15): 
- [x] DC-211 · Alvos endereçáveis: caminho `poi:<id>/s:<família>/b:<bloco>/m:<item>/d:<pormenor>` (+ `r:` `p:` `w:` `@x,y,w,h`); `ShowTargetRegistry` em Services, cada domínio regista o resolvedor do seu prefixo; o nó dá nome, retângulo/quadrilátero ao vivo, pormenores e Reach; ids são chaves · rec. · ⚠ entre domínios, OK dele · DC7 · aceite 10 dez

## See first
- Look source: LY2 validated prints when they exist; until then:
- `dc3/g5_nav_strip.jpg` (the hand taps Stories on the bar → the card glides (pill ↓) → taps «Read the story» → the page opens from the preview → the gold bar lights the block), `dc3/g5_final.jpg` (the page opened by the hand, the bar on the block).
- DC3 doc › DC5 §7 «A mão navega» (timing table), DC7 §2 diagram «O endereço → cada nó diz como se chega → a mão faz esses passos → a moldura», DC6 «Matriz de conflitos» row «Mão a navegar × visitante a rolar/tocar».

## Lab source to port
- `guide/demo-hand.js` (exists, port the numbers): `DH_FROM` 88 px start distance (2 cm ≈ 128 pt was too long, :11-13), `DH_GLIDE` 620 ms, sprite 30×39, tip (10.5, 3) (:31); `dhGlide` (:71-74) quadratic Bézier, control = midpoint pushed 14 px perpendicular, OutCubic, opacity min(.72, u·3.6), trail last 90 ms; `dhPress` (:75) 120 ms, scale 1 → .86; `dhRipple` (:58) ring 44 px, .35 → 1 and fade over 0.36 s, grey see-through; `dhTapIn` (:81-85) click fired 140 ms after the press (`DH_UP`), 60 ms wait, `dhLift` 260 ms, 12 px back, fade; `dhApproach` (:45-49) start angles [55,125,25,155,90,−35,−145,0,180,−90], least overlap with word boxes, edge overrun 40 per px past 4 px, + 0.5 per list index; rotation clamp(raw·0.6, ±45°); the action is the real event on the same element (`dhFire` :68) and never counts as the visitor's.
- `guide/tour-scroll.js` `tsMs` (:20) = clamp(450 + 0.75·|distance px|, 500, 1200) ms, InOutCubic (:21); the pill 46×26, 4 px bob over 0.5 s, never a target; Reduced: card fades out 140 ms, jumps, fades back (300 ms in all).
- `card/page-open.js`: open 0.42 s / close 0.30 s (`poMs`, token values; the header's 0.5/0.36 are stale), out-cubic; Reduced: 0.2 s crossfade.
- Between steps 0.25 s (DC5 table). Visitor wins (`demo-hand.js` :95-99): a real pointer down on the card kills the job; DC-179: and jumps to the end.
- Reduce Motion: hand kind "hand" = [play, play, off] (`services/motion.js:32`): Reduced = no glide, no trail, the ripple + the action; Hand setting Off: 200 ms, then the action alone.

## Unity today
- Exists, reuse (never a second mechanism): `Card/Runtime/Navigation/Screen/CardChromeView.cs` (the reading-jump `Glide`, 16 ms, DC-137), `Card/Runtime/Navigation/Screen/NavController.cs` (`JumpTo(section)`, `JumpToBlock(block)`), `Card/Runtime/Sheet/Screen/CardFullViewOpener.cs` (the page opening from its preview), `Services/Runtime/Ui/Effects/UiEffects.cs` (press effect), `Guide/Runtime/Rules/Ask/GuideShowRule.cs` (the Mini fold).
- Change: `Card/Runtime/Show/CardShowTargets.cs` (U-DC15): each `Reach.Control` returns the real element the visitor would tap (the bar item, the preview) and `Reach.Go` does the same as the visitor's tap (`ClickEvent` sent to that element, or `NavController.JumpToBlock` for `Scroll`); the action `show` (U-DC15) hands its nodes to `GuideShowDirector` instead of running the steps at once.
- New: `Guide/Runtime/Rules/Show/ShowPathRule.cs` (pure): `Steps(IReadOnlyList<ShowNode> here, IReadOnlyList<ShowNode> target)` → the common ancestor, then the target branch's `Reach` below it (skipping `None`); `Visible(steps)` → ≤ 3 shown, else first + last + `Fade {label = "Stories › The Ribeira Palace"}` (≤ ~3 s in all); wall nodes give `Marker`/`WorldMove`.
- New: `Guide/Runtime/Show/GuideShowDirector.cs` (plain C#, owned by the guide's host): plays the visible steps — the hand glides to `Reach.Control()`, presses, `Reach.Go()`, waits for the landing (scroll landed / page open), 0.25 s, next — then the leaf's `Show()`; `SkipToEnd()` on a visitor's real pointer down (a `TrickleDown` `PointerDownEvent` on the card root, ignoring the hand's own events) and on ⌃ of the Mini (stops, back to the chat).
- New: `Services/Runtime/Ui/Components/Show/TsDemoHand.cs` (the App tab «Demo hand»: the hand sprite (one picture, `Import`), translate along the Bézier, press scale, ripple ring, a short trail; `pickingMode Ignore`) + `DemoHandRule.cs` (pure: approach angle, Bézier points, timings, rotation clamp).
- The tour: `Guide/Runtime/Tour/TourRunner.cs` uses the same director between consecutive steps (`GuideStep.ref` → path via `ShowTarget.Relative`, U-DC15).
- DC-123: `PoiEditor/Tests/EditMode/NavigationBarEditorTabTests.cs` — check for a real-window test of 4.6 «Navigation bar · Bar Actions» (`card.card-controls.navigation-bar-actions`); if missing, add one (`PoiEditorWindowHost`, a pick sent by `ExecuteCommand`, the bar's actions changed in `Temp/` data).

## Data
- F: the timings above (`DemoHandRule`, `ShowPathRule.MaxVisible = 3`, fade ≤ 3 s).
- A: `guide.json › focus.hand` (bool, default true) in `FocusSettings` (U-DC15 group). Example: `"focus": {"on_block": "bar", "into_pictures": "corners_zoom", "hand": true}`. Reader: `GuideShowDirector`. V: none (the visitor's Reduce Motion exists).

## Editor
- 7.2 The tour › `guide.the-tour.the-tour-s-movement` «The tour's movement»: new bound row `guide.the-tour.the-hand-shows-the-way` «The hand shows the way» (`field: guide:focus.hand`, On (default) · Off; help: "The guide reaches what it shows the way a visitor would: a hand taps the bar, scrolls, opens the page. Off: the same steps, no hand. Long paths show the first and the last step. A tap by the visitor jumps to the end."). ▶ on the 7.2 foldout plays a 3-step path on the Game view.
- 1.2.4 Components: new passive foldout «Demo hand» (id `app.design-system.ui-components.demo-hand`, read only: the look; who uses it: tours, the live guide, «Show me», the «Lay it on the wall» game's hints).
- Index change: the 2 ids; EDITOR_INDEX.md regenerated.

## Steps
1. Engine: `ShowPathRule` + `DemoHandRule` + tests; `FocusSettings.hand` + the 7.2 row.
2. `TsDemoHand` in the component gallery (Phase A: one tap, one drag, the ripple).
3. `GuideShowDirector` + `CardShowTargets` real `Control`/`Go`; the `show` action and `TourRunner` through it; `SkipToEnd`.
4. DC-123 test.
5. Visual walk → tests.

## Visual walk
1. A 3-step path (About in view → Stories section → «Read the story» page → gold bar), Premium light, 4-frame strip: the hand arrives from below right (55°), never over the words being read, presses, the real control reacts, the page opens from its preview? [yes/no per frame]
2. Scroll step: time ≈ clamp(450 + .75·d, 500, 1200) ms (measure d and t), pill shown, not tappable? [measured]
3. A 5-step path: first step, a fade with «Media › Gallery», last step; ≤ ~3 s in all? [yes/no + measured]
4. Visitor taps mid-path: jumps to the end (frame on the target), the hand gone? ⌃ on the Mini: stops, back to the chat? [yes/no ×2]
5. Reduce Motion: no glide/trail, ripple + action per step; Hand Off: the steps alone? [yes/no ×2]
6. 4 looks for frame 1 (the hand readable on light and dark, ≤ 72 % white)? [yes/no]
7. Editor (dark): 7.2 «The hand shows the way» On/Off changes the Game view's ▶ run; 1.2.4 Demo hand line? [yes/no]

## Tests (feature tier)
- EditMode (new): `ShowPathRuleTests` (same block = 0 steps; another section = bar → scroll; a page = bar → scroll → link; > 3 = first + last + fade with the label; card closed = sheet stop first; wall = marker / world move), `DemoHandRuleTests` (approach picks the least-covered angle; Bézier ends on the target; timings; rotation clamp). DC-123: the Bar Actions real-window test in `NavigationBarEditorTabTests`.
- PlayMode (new): `ShowPathSceneTests` (real: the bar changes section, the stack scrolls, the page opens, the frame/bar shows; a visitor's real tap (the shared finger helper) jumps to the end; assert outcomes, never pixels).
- Guards: `UiKitGuardTests`, `LiteralGuardSpecTests`, `DomainCategoryGuardTests`, `AssemblyLevelTests`, `EditorRowBindingTests`.
- Filters: EditMode `test_names: ["TileStories.Editor.Tests.ShowPathRuleTests","TileStories.Editor.Tests.DemoHandRuleTests","TileStories.Editor.Tests.NavigationBarEditorTabTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.LiteralGuardSpecTests","TileStories.Editor.Tests.DomainCategoryGuardTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests"]`; PlayMode `test_names: ["TileStories.Tests.ShowPathSceneTests","TileStories.Tests.GuideShowSceneTests"]`.

## Risks / traps
- The hand's events must not count as the visitor's (they would trigger `SkipToEnd`): mark them (a flag on the director while it sends) — the Lab's `G.handAct`.
- Drag ≠ stack distance (~1.7×): assert the section reached and the block in view, never pixels (skill `unity-playmode-fixture`).
- Never a second scroller: `Scroll` steps go through `NavController.JumpToBlock` (the reading jump's glide).
- The input settings copy (`AllDeviceInputAlwaysGoesToGameView`, `IgnoreFocus`) for the PlayMode fixture.

## Out of scope
- The wall's steps (U-DC11 gives `w:` reach; U-DC21 walks Azu). «Drag me home» teaching (U-DC20 uses `TsDemoHand`). Search results using the path (Search domain). The Lab.

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-DC17/` + XML.
