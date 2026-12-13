# U-MD11 · Off the wall: the view rule and the question, relocalising (Fit → Float), the printer, picture links · M · engine now (after U-MD10) · skin after LY-MD
Shared rules + names: `_README.md` §1-§5. Gate: U-MD10 done (World page) and the WC review's `WallViewRule` + `WorldFlyRule` (U-MD10 gate items 6, 8). Reads U-MD0's numbers if a session ran (PoseSmoother, relocalising).

## Goal
- **Where the camera points** (`WallViewRule`, WC): On the wall · Aside (the spot leaves the band = the WC's edge guide) · Off ≥ 1 s (no wall face in view, tracking good: pieces fade 300 ms and stay anchored; the dock stays) · Off ≥ 4 s = **the question**: «You're not pointing at the wall.» · «Turn back to the wall and don't miss a thing. Or do you want to see it all on screen?» · [See it on screen] (tonal) · [Continue on the wall] (primary). Back on the wall = pieces back in 300 ms + light haptic. Never switches by itself; Continue = not again for this place this visit; the question waits for the end of the Azu's sentence; tracking lost follows the same path with «Point at the wall to find it again».
- **Relocalising** (MD-210): while Immersal relocalises, fitted pieces show as Float until the next success, then fit in 300 ms; the PoseSmoother on the XRSpace if U-MD0 recommends it.
- **The printer** (MD-195 + MD-325): on the About page in the world, when the text reaches a block's picture it leaves the dock's top edge, tilted, in 450 ms, flies with a trail and lands (Fit with `w:`, else Float); scrolling back returns it; ≤ 3 alive; the text keeps a **picture link** «↑ on the wall».
- **Picture links** (MD-205/206): the `TsPictureLink` (U-MD2) behaviour: a tap brings the piece forward with the gold frame (`TsShowFrame`, 1.2 s, light haptic); again returns it; off screen = the edge guide.
- **Entries into the mode** (MD-176 live part): the card head's switch, the item's On the wall, On tap «On the wall», a tour step with `wall`, chat «show me on the wall»: all call `PageView.SetPlace(World)` with origin `on_wall`.

**Done =**
- **Prints/strips:** aside (edge guide), off 1 s (faded), off 4 s (the question), back; lost tracking variant; relocalising (Float then Fit); the printer (3 frames) + the link tapped. Editor simulated wall + tablet if a session exists.
- **Fixtures** green in the copied XML.

## Decisions (verbatim, ticked)
- [x] MD-176 · Entradas do modo: cabeçalho do cartão (o botão), item da Média (On the wall), On tap «On the wall», passo do tour com `wall`, chat «show me on the wall»; entre blocos = tocar a secção na doca (a peça anterior levanta-se, a seguinte pousa, cruzado 300 ms); dentro do bloco = ‹ › (voo 400 ms, guia de borda se fora); voltar = caminho inverso até ao cartão (300 ms); Reduzir movimento = cortes · código `MediaService.Open`/`CardFlowRule` recebem a origem `on_wall` · rec. · MD11 · → em parte substituída por MD-228 (entre blocos = a barra)
- [x] MD-195 · A doca como impressora: ao rolar, quando o texto chega a uma imagem do bloco, ela sai pela borda de cima da doca (inclinada), voa e pousa: encaixada no seu sítio se tem `w:` (alinhada aos azulejos) ou a flutuar perto do lugar com profundidade (paralaxe com o telemóvel, sombra, 1-3 camadas); no texto fica a marca «↑ on the wall» (tocar traz a imagem à frente); rolar para trás devolve-a à doca; Reduzir movimento = aparece no sítio · Editor 4.3 › cada tipo › Images on scroll (Fly to the wall (default) · Stay in the dock) · código `ScrollFlyRule` (puro: posição do texto → imagem a voar/pousada) + FX `FlyToWorld` (E5) + `WallPanelView` por imagem (≤ 3 vivas) · rec. · MD12 (comentários 9, 10)
- [x] MD-206 · Tocar no link: a peça vem à frente com a moldura dourada (`TsShowFrame`, 1,2 s, toque leve); tocar outra vez devolve-a; fora do ecrã = guia de borda · código `WallShowTargets` (existe) · rec. · MD13 (comentário 1)
- [x] MD-207 · Vista da parede (`WallViewRule`, puro): Na parede · Ao lado (o sítio sai da banda = guia de borda do WC, brilho + seta) · Fora ≥ 1 s (nenhuma face na vista, rastreio bom: as peças esvaem-se 300 ms e ficam ancoradas; a doca fica) · Fora ≥ 4 s = nota suave «You’re not pointing at the wall» / «See it all on the screen, or turn back to the wall.» + [See it on screen] + ✕ (Rise 250 ms); voltar = peças em 300 ms + toque leve; nunca muda sozinho; ✕ = não volta neste lugar na visita; espera o fim da frase do Azu; rastreio perdido segue o mesmo caminho com «Point at the wall to find it again» · Editor 1.2.11 In the world › Off the wall (Fade after 1 s · Note after 4 s · Once per place On) · dados `app/world.json › off_wall {fade_s, note_s, once_per_place}`, visitante `off_wall.note_dismissed[lugar]` · rec. · MD13 (comentário 2; muda MD-175: a doca já não sobe a Half) · → em parte substituída por MD-234 (a pergunta)
- [x] MD-234 · Fora da parede = uma pergunta (palavras dele): «You’re not pointing at the wall.» · «Turn back to the wall and don’t miss a thing. Or do you want to see it all on screen?» · [See it on screen] (tonal) · [Continue on the wall] (principal); Continue = fecha e não volta neste lugar na visita; sai o ✕; o resto do MD-207 fica (1 s esvai, 4 s pergunta, nunca muda sozinho) · Editor 8.2 Terms (PT/EN) · rec. · MD14 (comentário a; muda MD-207)
- [x] MD-325 · Impressora: a imagem sai pela borda de cima da doca, inclinada, em 450 ms, voa com rasto e pousa (encaixa com `w:`, senão flutua); rolar para trás devolve-a; no máx. 3 vivas · rec. · U-MD packets (colheita R9·2) · U-MD11
Cited (home U-MD0 / U-MD2):
- [x] MD-210 · Immersal: a âncora do world container = o `XRSpace` do mapa (cena: XRSpaceRoot → XR Map + PlacementCorrectionAnchor = `MarkerSpawnRoot` → POIAnchor → Lugar no mundo → peças); árvore, Fit/Float/Pass/Over, voo e encaixe a 10 % funcionam (posições em unidades da parede; uma correção move tudo junto); o Immersal relocaliza de 2 em 2 s (rajada 10 sucessos / 15 s): pôr o `PoseSmoother` do SDK no XRSpace (Linear 0,5 s, salto > 5 m / 20°); em Relocalising as peças encaixadas mostram-se como Flutuar até ao próximo sucesso (depois encaixam em 300 ms); falhas do Immersal nunca perdem a parede (`ArSessionRule`) · por provar no tablet: erro em cm, tremor, correções, azulejos repetidos, sol, 1.ª localização, mapas por face, 60 fps · rec. · MD13 (comentário 4) · → spike de rastreio
- [x] MD-205 · Link «↑ on the wall» = pílula no texto (30 pt, 44 ao toque): miniatura 38 × 26 pt da própria imagem + ↑ + «on the wall»; só miniatura com ↑ e miniatura na margem = opções · Editor 1.2.4 Components › Text link › Picture link (Thumbnail + words (default) · Thumbnail only · Margin) · código `TsPictureLink` (Services/Runtime/Ui/Components/Text, novo elemento da tab App) · dados `design.json › theme.cells[picture_link.look]` · rec. · MD13 (comentário 1; afina MD-195)

### ID checklist
- **Applied here:** MD-207 live parts (states and times; waits for the Azu's sentence; tracking lost path) + MD-234 (the question, its words, two buttons; Continue = once per place; no ✕); MD-195 (the printer: Images on scroll Fly to the wall (default) · Stay in the dock) + MD-325 (450 ms, trail, ≤ 3); MD-206 (link tap = piece forward with the gold frame); MD-176 live parts (the entries; cross-fades 300 ms; Reduce Motion = cuts).
- **Cited:** MD-210 relocalising Fit → Float (the spike's numbers, U-MD0); MD-205 the link element (U-MD2).
- **N/A: superseded parts:** MD-207 note + ✕ (→ MD-234); MD-176 «entre blocos = tocar a secção na doca» (→ MD-228: the card bar).

## Depends on (built)
- WC: `ArSessionRule` (Lost = the phone loses tracking; Immersal failures alone never lose the wall), `ImmersalWallTracker`, `WallPlaneData` (faces, maps), `EdgeGuideRule`, `ChosenPlaceGuide`, `WorldLayer`; from the U-MD10 gate: `WallViewRule`, `WorldFlyRule`, `PlaceGroupRule` (lost state).
- AppShell: `AppShell/Runtime/Main/ArPopHost.cs` (the AR screen's pop host: the question's host), `AppUnprompted.Host.May` (one at a time; never over a sentence).
- Guide: `GuideVoiceService` (Notice; «speaking now» for the wait).
- U-MD2 `TsPictureLink` (element + `Tapped`); DC `TsShowFrame`, `WallShowTargets`.
- DC About in the dock (the printer's text) = DC's page on U-MD3's Sheet page.

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named».
- **Doc final:** a step 12 `m14_off_q`; g «Ajuda da 1.ª vez vs frase do Azu vs pergunta fora da parede» (one at a time).
- **R11** («R11 · 5 · A pergunta fora da parede»): `m14_off_q`.
- **R10** («R10 · 1 · O link com miniatura», «R10 · 2 · Ao lado e fora da parede», «R10 · 4 · Com o Immersal»): `m13_lk_rec`, `m13_lk_tap`, `m13_lk_board`, `m13_off_aside`, `m13_off_gone`, `m13_off_note`; the states table; the Immersal limits table.
- **R9** («As imagens saem da doca para o mundo (a doca como impressora)», «R9 · 5 · Fluxo desde a parede»): `m12_d_fly1`, `m12_d_fly2`, `m12_d_fly3`, `m12_d_multi`, `m12_flow`, `m12_fl_direct`.
- **R8** («Fluxos»): `m11_w_enter`, `m11_w_lost`.

## Lab source to port
- None saved (the Lab's `world/wall-view.js` was proposed in R10, not built: mockups).

## Unity today
- **Exists, reuse:** `ArSessionRule`, `EdgeGuideRule`, `ArPopHost`, `AppUnprompted`, `TsShowFrame`, `WallShowTargets`, `UiEffects` (Rise 250 ms for the question).
- **New** (nada encontrado: `class OffWallQuestion|PrinterRule|ScrollFlyRule|PictureLinkHost|OffWallRule` under `Framework/**`):
  - `Media/Runtime/Rules/ScrollFlyRule.cs` (pure, MD-195): `(text scroll position, picture anchors, alive) → leave | flying | landed | back`, ≤ 3 alive (the oldest returns).
  - `Wall/Runtime/World/OffWallFlow.cs` (WC side, uses `WallViewRule`): fades pieces (`PlaceWorldGroup`), asks `ArPopHost` for the question after 4 s when `AppUnprompted.Host.May` and the guide is not speaking; stores `off_wall.note_dismissed[place]`.
  - `AppShell/Runtime/Main/OffWallQuestionView.cs`: the question as an App tab Message (two buttons, tonal + primary); words from 8.2 Terms.
  - `Media/Runtime/Page/World/PictureLinkHost.cs`: `TsPictureLink.Tapped` → `ShowTargetRegistry` (`m:`/`w:`) → `TsShowFrame` 1.2 s + light haptic; off screen → edge guide.

## Data
- **F:** fade 1 s, question 4 s, once per place; printer 450 ms, ≤ 3; frame 1.2 s.
- **A:** `app/world.json › off_wall {fade_s, note_s, once_per_place}` (WC's file, 1.2.11); `card.json › blocks[i].images_on_scroll` ("fly" · "stay", 4.3 › each type › Images on scroll, MD-195).
- **V (session):** `off_wall.note_dismissed[place]`.

## Editor
- **1.2.11 In the world › Off the wall:** Fade after (1 s) · Question after (4 s) · Once per place (On) (WC's rows).
- **4.3 Blocks › each type › Images on scroll:** Fly to the wall (default) · Stay in the dock (`card:blocks[i].images_on_scroll`).
- **8.2 Terms:** the question's two lines and buttons, «Point at the wall to find it again», «on the wall» (PT/EN).
- **Index change:** `app.design-system.in-the-world.off-the-wall-*` (WC), `card.blocks.images-on-scroll`; Terms entries; counts + EDITOR_INDEX.md.

## Steps
1. **Engine:** `ScrollFlyRule` + tests; `OffWallFlow` on `WallViewRule` + tests (times, once per place, waits for speech); Editor rows; Terms.
2. **Skin A:** the question view (Rise 250 ms); fades; back.
3. **Skin B:** the printer on a test About page in the dock; picture links.
4. Visual walk, then tests.

## Visual walk
1. Aside: pieces cut at the edge, gold edge guide with the place's name. [print]
2. Off 1 s: pieces fade 300 ms (anchored); the dock unchanged. Off 4 s: the question rises; the Azu speaking → it waits for the end. [strip + log]
3. See it on screen → the same page in the Screen place, same reading point; Continue → not again here this visit. [yes/no ×2]
4. Tracking lost → same path, «Point at the wall to find it again». [print]
5. Relocalising: fitted pieces Float, then Fit in 300 ms on success. [strip]
6. Printer: leaves the dock edge tilted 450 ms, trail, lands Fit / Float; scroll back returns; a 4th sends the oldest back. [strip]
7. Link tap: the piece forward with the gold frame 1.2 s + haptic; again returns; off screen → edge guide. [frames]

## Tests (feature tier)
- **EditMode, new:** `ScrollFlyRuleTests`, `OffWallFlowTests` (+ the WC's `WallViewRuleTests` from the review).
- **EditMode, kept green:** `WallArSessionTests`, `WallEdgeGuideRuleTests`, `AppUnpromptedTests`, `ServicesUnpromptedTests`, `RulePurityTests`, `AssemblyLevelTests`, `EditorRowBindingTests`, `LiteralGuardSpecTests`.
- **PlayMode, new:** `OffWallSceneTests` (simulated view off → fade → question → real taps on both buttons; speech wait), `PrinterSceneTests` (real scroll of the About page; link tap).
- **PlayMode, kept green:** `WallArSessionSceneTests`, `ChosenPlaceGuideSceneTests`, `ShowFrameSceneTests`, `WorldPageSceneTests` (U-MD10).
- **Planted break, seen red once:** the question switches to the screen by itself → `OffWallSceneTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.ScrollFlyRuleTests","TileStories.Editor.Tests.OffWallFlowTests","TileStories.Editor.Tests.WallViewRuleTests","TileStories.Editor.Tests.WallArSessionTests","TileStories.Editor.Tests.WallEdgeGuideRuleTests","TileStories.Editor.Tests.AppUnpromptedTests","TileStories.Editor.Tests.ServicesUnpromptedTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.LiteralGuardSpecTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.OffWallSceneTests","TileStories.Tests.PrinterSceneTests","TileStories.Tests.WallArSessionSceneTests","TileStories.Tests.ChosenPlaceGuideSceneTests","TileStories.Tests.ShowFrameSceneTests","TileStories.Tests.WorldPageSceneTests"]`

## Risks / traps
- The question is unprompted: it goes through `AppUnprompted` (one at a time, never over a sentence, MD-240/207).
- Off/lost/relocalising are the WC's states (one owner); Media only reacts.
- The printer's About text is DC's page: this block gives the rule and the flight; DC wires its blocks (MD-213/237 are DC's).

## Out of scope
- About's content and Read along (DC). Help the first time (U-MD14). The tablet measurements (U-MD0).

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-MD11/` + XML.

## LY-MD notes
- The question on sunlit/shaded camera; the link pill 30 pt with its 38 × 26 thumb on light and dark docks.

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- No new line here (MD-337..347 checked: none is off-wall).

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-31. Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).
