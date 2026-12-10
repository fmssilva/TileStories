# U-DC20 · Azu on the card · L · engine now · skin after LY2
Shared rules + names: `_README.md`. Needs U-DC15 (the frame and the detail's rect), U-DC18 (`MascotPresence`, Out slots, the jump + trail), U-DC19 (poses `sit_on`, `point`, `look`, `hop`). Uses U-DC17's `TsDemoHand` once («Drag me home»).

## Goal
Playful: when the guide shows a picture's detail, Azu leaves his button, sits on the picture's top edge nearest the detail (legs hanging) or, without `sit_on` or room, stands at the screen edge on the thing's side pointing; a long press picks him up, a drop ≤ 2 cm from his button sends him home, elsewhere he stays until the place ends. Premium: Azu stays in the Mini, looks toward the thing, the Mini's comet stops on that side. Never over the detail, the corners or words.
**Done =** prints: sitting / standing / Premium looking × light/dark (+ the 4 formats for sitting) and the drag strip match the look source; `AzuPlacementTests`, `DropHomeRuleTests`, `AzuOnCardSceneTests` green in the copied XML.

## Decisions (verbatim)
- [x] DC-157 · O Azu não sai a andar por cima do cartão (tapava ~90×120 pt); no Mini olha para a coisa e o cometa para desse lado; a figura a apontar fica para a parede RA e a visita com figura · rec. · DC4 · aceite 10 dez
- [x] DC-172 · Andar no cartão = aspeto → célula por Estilo: Playful anda, Premium o Mini olha + cometa parado desse lado (DC-157); Vivo/Calmo fica por Público (7.1.4); parede RA e 3D: anda nos dois; Reduzir movimento: não anda · rec. · DC5 · OK dele 10 dez (Premium vs Playful vs parede)
- [x] DC-193 · Toques: o Azu fora = o seu botão (mesmos toques DC-65); lugar vazio toque = ❚❚ e a pausa trá-lo de volta; toque longo 0,35 s pega nele; largado ≤ 2 cm (0,79 in × dpi) do botão salta para dentro; noutro sítio fica até ao fim do lugar; arrastar sem toque longo rola; Premium não arrasta no cartão; a mão ensina uma vez «Drag me home» · rec. · DC6 · aceite 10 dez
- [x] DC-194 · Sentado na imagem, pernas penduradas (~440 pt², 0 linhas), na borda mais perto do pormenor, nunca sobre ele nem sobre os cantos; pose nova opcional `sit_on`; substitui DC-171 (a) · rec. · DC6 · aceite 10 dez
- [x] DC-195 · Sem `sit_on`: de pé ao lado da imagem, encostado à borda do ecrã do lado da coisa, a olhar e a apontar (idle + point) · rec. · DC6 · aceite 10 dez
- [x] DC-181 · Editor: zero cliques novos; 7.2 Focus › Into pictures = «Corners, zoom when small» (omissão) · Corners · Ring; 7.1.4 «On the card» célula por Estilo (Walks out · Looks from the Mini); regiões = as do 3.3.7 Guide script › Spots it names (o `show_media` escolhe pelo nome); Unity precisa do desenhador de região no POI Editor · rec. · DC5 · aceite 10 dez
- [x] DC-199 · Conflitos: ordem única visitante › painel aberto › guia a falar › guia a mostrar › oferta › resto; movimento: Reduzir movimento › Calmo/poupança › Estilo; regras novas: pinch do visitante acaba o zoom do guia; a leitura acende o texto à vista (bloco, senão legendas; bolha só no chat); o contorno para enquanto o Azu voa; os cantos ganham ao lugar do Azu; o gravador traz o Azu à cabeça do painel; só o toque longo pega no Azu · rec. · DC6 · aceite 10 dez
- [x] DC-219 · Gestos do Azu (toque longo 0,35 s, zona 2 cm) entram na lista «Gestures» da tab App (MD-100 `GestureMap`) · rec. · DC7 · aceite 10 dez
- Depends on: 
- [x] DC-190 · Lugar vazio = o ✦ da app em tinta 45 % com o aro (estado «Out» do Botão avatar, tab App); substitui o aro tracejado (DC-170) · rec. · DC6 · aceite 10 dez
- [x] DC-192 · Um só Azu na app: `MascotPresence` (Guia) sabe onde está; os outros sítios mostram ✦; prioridade painel › mostrar › Mini › flutuar › casa; ✦ da barra principal: o painel cresce dele, o Azu salta de casa para a cabeça, o ✦ fica Selecionado e fecha (em vez do botão inerte cinzento) · rec. · DC6 · aceite 10 dez
- [x] DC-198 · Contrato da mascote: lista fixa de poses com nome (7.1.1 › Poses, zero cliques quando os nomes batem) + Humanoid opcional enche as que faltam + a interface é da app; só `idle` obrigatória; falta = recurso + aviso (linha + 9.7), nunca bloqueia; ▶ por linha; o mesmo para 2D; Unity: controlador base + `AnimatorOverrideController`; dados `app/guide.json › mascot.catalog[].poses` · rec. · DC6 · aceite 10 dez
- [x] DC-173 · Parte de uma imagem = cantos de câmara ajustados ao pormenor (3 pt dourado CTA + linha escura, 28 % do lado menor, 12-26 pt); substitui o anel (DC-130, parte de DC-156) · rec. · DC5 · OK dele 10 dez (b cantos)
- [x] DC-196 · Zoom: os cantos mantêm a forma do pormenor; um só fator = mín(0,8·L/l, 0,8·A/a, 4); «pequeno» = < 1/3 nos dois lados ou lado menor < 60 pt; os cantos seguem o pormenor (muda DC-174) · rec. · DC6 · aceite 10 dez
- Not here (3D point → Media): 
- [x] DC-177 · Ponto no 3D: o modelo vira até o ponto ficar de frente + farol; Playful: o Azu também ao lado do ponto, nunca à frente; constrói-se com o domínio Média · rec. · DC5 · aceite 10 dez

## See first
- Look source: LY2 validated prints when they exist; until then:
- `dc3/g6_sit.jpg` (measured: a = sitting on the picture's edge, legs only over it ~440 pt², 0 lines — chosen; b = standing at the screen edge pointing, the fallback ~2 060 pt²; c = behind the block edge, rejected), `dc3/g6_drag_strip.jpg` (long press: 1.08× + shadow → drag: the 2 cm zone around the button appears → inside, the button's ring lights → drop: arc into the button), `dc3/g5_styles.jpg` (Premium: the Mini looks + comet stops that side; Playful: Azu out and sitting; both with corners), `dc3/g6_final.jpg` (Playful sitting, ✦ in Mini and bar, corners), `dc3/g5_walk_strip.jpg` (the way out: jump, climb the screen edge — superseded only in the dashed slot/trail → DC-190/191).
- DC3 doc › DC6 §4 taps table, §5 «Sentado nas imagens», «Matriz de conflitos» rows «Arrastar o Azu × rolar», «Azu sentado × cantos», «Azu fora × Mini ⌃ × painel aberto».

## Lab source to port
- `mascot/peek.js` `AZ_SIT = {w:70, h:44, inX:3, inY:4, fig:64}` (:9): a 70×44 clip box, 64 px figure, the edge crossing it at ~62 % of its height; valid edge: top ≥ scrollTop + 44 − 6 and ≤ min(scroller bottom, free bottom) (:21); pictures ≥ 16 px count as obstacles (:27).
- `mascot/placement.js` `azSitSpot` (:58-63): scan x from min(edge.r − w − 22, W − 12 − w) leftward in 4 px steps to max(edge.l + 4, 12) until no part hits words (grown 6 px); `AZ_EDGE_REACH` 110 px, `AZ_SIT_GAP` 6, `AZ_SIT_TOUCH` 1; hop `HOP_ARC` [0.18, 0.82], 700 ms, min height 24 px; under 8 px from the top → fade.
- `guide/dock.js` `besideWords` (:443-445: candidates at word top − h − 3 and word bottom + 3 within [70, lo]), `wordBoxes` (:406-412: text Range rects, cached ≤ 300 ms; over a line within 1 px), `azuEdgeTry` (:425-429: right side first).
- `world/guide-button.js` drag (:209-273): carried scale 1.08; release snap over 0.36 s; **Unity differs by decision**: pick up only after a 0.35 s long press (the Lab: 8 px slop, no timer), drop zone = 2 cm (0.79 in × `Screen.dpi`) around the button's centre (the Lab: rect + 12 px).
- `mascot/director.js` (:82-84): any pointer down cancels the gesture in play; one moving thing at a time.

## Unity today
- Exists, change: `Guide/Runtime/Mascot/Screen/MascotFigureView.cs` (poses from U-DC19; position absolute over the card's scroller; picking only on the figure's opaque box), `Guide/Runtime/Mascot/MascotPresence.cs` (U-DC18: `Out` = on the card), `Services/Runtime/Ui/Shared/ScreenUIHit.cs` (`Claim` the figure's box while carried, so the card does not scroll), `Card/Runtime/Show/CardShowTargets.cs` (the shown detail's live rect + the words' boxes in view: `ShowNode.Rect`, a new `Func<IReadOnlyList<Rect>> Words` on the block node), `Guide/Runtime/Data/GuideDocument.cs` (`mascot.on_card`, `mascot.pick_up`), `Guide/Runtime/Words/` (word `drag_me_home` EN/PT).
- New: `Guide/Runtime/Mascot/AzuPlacement.cs` (pure): input = the picture rect, the detail rect, the corners' rects, the word boxes, the screen band, the figure size, `HasSitOn`; output = `Sit {x, y}` on the top edge nearest the detail (never over the detail, the corners or words; turns inward near the picture's corner) → else `Stand {side, y}` at the screen edge on the thing's side (`point` + `look`) → else `Stay` (in the button, the Mini looks).
- New: `Guide/Runtime/Mascot/DropHomeRule.cs` (pure): `Home(Vector2 drop, Vector2 buttonCentre, float dpi)` = distance ≤ 0.79 × dpi (fallback dpi 160 when `Screen.dpi` is 0); `LongPress(heldS)` ≥ 0.35; `Premium → no drag on the card`.
- New: `Guide/Runtime/Mascot/Screen/AzuOnCardView.cs` (the Playful behaviour: out (U-DC18 jump), sit/stand, pick up (scale 1.08 + shadow, the 2 cm zone drawn round the button, its ring lit inside), carry (follows the finger, voice continues), drop (arc home or stay; over words slides to the nearest free spot), the one-time «Drag me home» hand (`TsDemoHand` drag, first time Azu goes out per install: `DeviceStateStore` flag).
- Premium: `Guide/Runtime/Tour/Screen/GuideMiniFace.cs` — the face turns toward the thing (mirror/`look` pose) and the Live comet's `StopAngle` = the thing's side (U-DC13).
- Gestures (DC-219): the App tab's «Gestures» list (MD-100 `GestureMap`) does not exist yet: the two gestures are named constants in `DropHomeRule` (`LongPressS = 0.35f`, `HomeZoneIn = 0.79f`) with a comment pointing to MD-100; Media moves them into the list when it builds it (question in the report).

## Data
- A: `guide.json › mascot.on_card` — cells by Style (`[Scoped(ScopeDimension.Theme)] List<ScopeCell>`): `[{"key":"premium","value":"look"},{"key":"playful","value":"walk"}]`; `mascot.pick_up` (bool, true). Example: `"mascot": {"on_card": [{"key":"premium","value":"look"},{"key":"playful","value":"walk"}], "pick_up": true, "catalog": [...]}`. Readers: `AzuOnCardView`, `GuideMiniFace`.
- F: 0.35 s, 0.79 in, 440 pt² budget, the Lab's sit box. V: where Azu was dropped (session, until the place ends); «Drag me home» shown once (device state).

## Editor
- 7.1.4 Manner and moments: new row `guide.the-mascot.manner-and-moments.on-the-card` «On the card» (`field: guide:mascot.on_card`, `cell: theme`, options walk «Walks out» · look «Looks from the Mini»; defaults Playful walk, Premium look; help: "When the guide shows a detail on the card: the mascot walks out and sits by it, or stays in the Mini and looks. Reduce Motion: it stays and looks.").
- 7.1.4 › `guide.the-mascot.manner-and-moments.tap-on-the-mascot-try`: + row `...long-press` «Long press: pick up» (`field: guide:mascot.pick_up`, On default · Off: "Off: the mascot cannot be dragged.").
- 7.5 Ask the mascot › words: `drag_me_home` «Drag me home» / «Arrasta-me para casa» on its element (the hand's label), never in a broad list.
- Index change: the 2 ids + the word; EDITOR_INDEX.md regenerated.

## Steps
1. Engine: `AzuPlacement` + `DropHomeRule` + tests; data + rows + the word.
2. `CardShowTargets` gives the word boxes and the detail rect live.
3. Skin: `AzuOnCardView` out/sit/stand on a Playful show; Premium Mini look.
4. Drag: long press, claim, zone, drop home/stay; the one-time hand.
5. Visual walk → tests.

## Visual walk (phone portrait + the 4 formats for sitting)
1. Playful light, a picture with a small detail: Azu sits on the top edge nearest it, legs only over the picture (measure pt² ≤ ~440), 0 lines covered, never over the corners? [yes/no + pt²]
2. Detail near the picture's corner: he turns inward? No room / no `sit_on`: stands at the screen edge on the thing's side, pointing? [yes/no ×2]
3. Premium: Azu stays; the Mini's face looks toward the thing; its comet stopped on that side? [yes/no]
4. Long press 0.35 s: lifts 1.08× + shadow; a drag without it scrolls the card? [yes/no ×2]
5. Carry: the 2 cm zone drawn round the button; inside, the ring lights; drop inside → arc home; drop outside → stays; drop over words → slides to the nearest free spot? [yes/no ×3]
6. First time out: the hand shows «Drag me home» once, never again? [yes/no]
7. Panel opened or ⌃ on the Mini: Azu returns to the panel's head (U-DC18 priority)? [yes/no]
8. Reduce Motion: no walk; the Mini looks (as Premium)? [yes/no]
9. Light/dark × Premium/Playful for 1 and 3; figure contrast against the picture (an edge/shadow keeps it readable)? [yes/no]

## Tests (feature tier)
- EditMode (new): `AzuPlacementTests` (sits nearest the detail; never over detail/corners/words; turns inward at a corner; no `sit_on` → stand; no room → stay; Premium → stay), `DropHomeRuleTests` (2 cm at 160/326/440 dpi; dpi 0 fallback; 0.34 s ≠ long press, 0.35 s = long press; Premium no drag).
- PlayMode (new): `AzuOnCardSceneTests` (Playful: a show → Azu out and sitting; real long press + drag (the shared finger helper) → carried, the card not scrolling; drop near → home; drop far → stays; Premium: no out, Mini looks).
- Guards: `UiKitGuardTests`, `NoMascotLiteralsTests`, `ScopedCellsGuardTests`, `WordCellsGuardTests`, `EditorRowBindingTests`, `DomainCategoryGuardTests`, `VisitorStateIsolationTests` (the once-flag through `DeviceStateStore` only).
- Filters: EditMode `test_names: ["TileStories.Editor.Tests.AzuPlacementTests","TileStories.Editor.Tests.DropHomeRuleTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.NoMascotLiteralsTests","TileStories.Editor.Tests.ScopedCellsGuardTests","TileStories.Editor.Tests.WordCellsGuardTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.DomainCategoryGuardTests","TileStories.Editor.Tests.VisitorStateIsolationTests"]`; PlayMode `test_names: ["TileStories.Tests.AzuOnCardSceneTests","TileStories.Tests.OneAzuSceneTests"]`.

## Risks / traps
- 3D by RenderTexture (U-DC12 row f): the card uses the 2D stills (DC5 «Unity 6.3» row «O Azu no cartão»); 3D only if U-DC12 says it is cheap and a model exists.
- Long press vs scroll: the card's scroller must not start a drag inside the 0.35 s; claim only after the long press (`ScreenUIHit.Claim`), release on drop.
- `Screen.dpi` is 0 on some devices/the Editor: the fallback.
- Word boxes: from the card's real text (the same source U-DC14 uses), never estimated.

## Out of scope
- The 3D point's Azu (Media, DC-177/197 3D); the wall walk (U-DC21); gestures list (MD-100).

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-DC20/` + XML + the gestures-list question.

## LY2 notes (validated 10 dez, `decisions/layouts.md`; look source = LY2 prints + LY2b section once published)
- LY2-06 AzuPlacement: header and nav bar are obstacles; no free place → standing beside the picture (DC-195).
- Figure lights (Architect, 10 dez): the glb looks blue-grey because of the scene light (from behind, cold ambient), not the material → the 3D figure gets its own warm key + fill lights, only for it.
- The point pose barely differs from idle: flag it in the report (ask for a clip at the next model revision), do not fake it.
