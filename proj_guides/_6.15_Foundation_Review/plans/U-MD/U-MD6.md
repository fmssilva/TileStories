# U-MD6 · Item page · the frame: MediaItemPage + its panel, photo, then & now, Full, See through, gestures; the frame and the pinch merged · L · engine now · skin after LY-MD
Shared rules + names: `_README.md` §1-§5. Gate: engine open; skin = LY-MD validated (MD-33 tablet 60 % panel and the Full viewer have no current print: looks round). Depends on U-MD3 (`PageView` Item page, `TsItemBar`, `TsOrnament`, `CommandRowsRule`, head «type · date»), U-MD4 (the list the item opens with).

## Goal
- **One item page for the 7 kinds** (`MediaItemPage` on U-MD3's Item page): head (‹ · «Photo · 1662» · Screen ‖ Wall · ✕) · the piece in its frame on Media glass · the commands (kind row | common row: info · Animate · Compose · On the wall (CTA) · Full; one row when they fit) · the description panel · the item bar (Guide · thumbs · «3 of 12»).
- **This block builds the frame kinds:** photo (wide and tall), then & now (Slide ‖ Fade + the handle), Full (⤢), See through (the tab becomes a ruler), gestures (Photos-like).
- **One panel** (`MediaItemPanel`) for both places (MD-249): the card's blocks in the author's order (Lede · Text · Points · Quote · Try it · Places · Credit) + automatic invitations; numbered points on the picture tied to the text.
- **Merge (MD-311, DC-224):** the card's `MediaFrame` becomes a client of `TsMediaFrame`; `ZoomPanRule` moves to Media and the pinch of `ZoomPanSurface` reads `PinchRule` (W8); `CardShowMark` keeps marking what the guide shows. The before/after block becomes a reader of the record's `then_now`: `MediaRecordsMove` runs here for before_after (MD-303).

**Done =**
- **Prints:** item photo wide + tall (blurred own background), then & now (Slide, Fade, handle), panel up/split/down, Full (commands 2 s then ⌃), See through ruler (50 % → 60 % ✓), points ① ② on the picture tied to the text; the card's before/after and gallery blocks before/after the merge (identical). Premium light phone portrait first; × 4 looks + tablet 60 % after LY-MD.
- **Editor:** 1.2.12 › Item page rows; 5.1 › Now; dark skin.
- **Fixtures** green in the copied XML; `MediaRecordsMove` run on LivingRoom with its diff in the report.

## Decisions (verbatim, ticked)
- [x] MD-03 · Nenhum visualizador com fundo preto: sai «always dark» (`media.css`, `Media.uss`, model/pano ecrã inteiro); 3D e mapa sobre a câmara; 360 em janela · Dev 09 dez
- [x] MD-22 · Palcos sobre a câmara (3D, janela 360, zona, áudio, Lay it on the wall) sem Media glass; o vidro é dos visualizadores (foto, vídeo, antes e agora) e da Timeline · rec. · MD2 · → em parte substituída por MD-252 (o 3D no ecrã sobre vidro de palco 30 %)
- [x] MD-33 · Tablet: o visualizador abre num painel central a 60 % de largura com Media glass à volta (ponto de quebra geral, sem esperar sessão) · rec. · MD3
- [x] MD-41 · Um só modelo de página para todos os visualizadores (foto, vídeo, áudio, antes e agora, 3D, 360): cabeça = a do cartão (✕ fecha tudo e volta à parede sem lugar escolhido · título · «ver na parede» · ‹ recuar em vez de ⌄ nas páginas internas); Botão Guia CTA a flutuar em baixo à esquerda em todas; cada tipo só junta o seu (vídeo: tempo e capítulos) · Dev 09 dez · MD2 · → em parte substituída por MD-95, MD-229, MD-247 (cabeça sem ícone da parede; Guia na barra de itens)
- [x] MD-42 · Foto: a moldura segue a forma da imagem (larga = largura toda, ao alto = mais alta); zoom cresce a ecrã inteiro com a faixa de miniaturas sempre por cima · Dev 09 dez · MD2 · → em parte substituída por MD-247 (a faixa = a barra de itens)
- [x] MD-43 · Painel de descrição = «artigo de revista»: pega em cima para mudar a altura, ⌄ para colapsar, rolagem; pontos numerados na imagem ligados ao texto ((1) torre da igreja em estilo X, (2) torre destruída; edifícios identificados) · Dev 09 dez · MD2
- [x] MD-44 · Saem os 4 botões do visualizador (On the wall, in time, Where it was, Ask Azu): «ver na parede» vai para a cabeça e fica mais CTA (chama à parede); Ask = Botão Guia flutuante · Dev 09 dez · MD2 (muda MD-08) · → em parte substituída por MD-229 (o «ver na parede» passa à linha comum)
- [x] MD-60 · Visualizador como um bom programa de imagens: arrastar passa, pinça faz zoom, duplo toque · pedido dele · MD2 r2
- [x] MD-62 · Componente [média + comandos]: os comandos sempre logo abaixo da média, colados (miniaturas, tempo/play, Slide‖Fade, Parts/Versions, «Turn with the phone» do 360, expandir ⤢), um só componente em todos os tipos · pedido dele · MD2 r2 · → em parte substituída por MD-247, MD-253 (miniaturas na barra de itens; uma linha quando cabe)
- [x] MD-66 · Ecrã inteiro (⤢) e «na parede»: os comandos aparecem 1-3 s, desvanecem e fica um ⌃ para os reabrir · pedido dele · MD2 r2 · → em parte substituída por MD-72, MD-251 (no mundo a aba fica sempre)
- [x] MD-71 · Painel da página de média: 1 toque por mudança (repartido · em cima · em baixo); deslizar para cima também abre; ⤢ baixa o painel sozinho · rec. · MD6
- [x] MD-72 · Ecrã inteiro: comandos à vista 2 s (1-3 s em 1.2.12), depois só ⌃; o Botão avatar desvanece com eles; Reduzir movimento = corte · rec. · MD6
- [x] MD-84 · O CTA sai do botão da cabeça (cartão no tablet no mundo) e passa para «Lay it on the wall»; este é opcional em QUALQUER média (imagem, vídeo, 3D, animação) · pedido dele · MD2 r3 · → em parte substituída por MD-229, MD-230 (On the wall na linha comum de todos)
- [x] MD-96 · Chevron S (36) do painel no canto de cima à direita; pega ao centro; título com a largura toda · rec. · MD7
- [x] MD-98 · Comandos em duas linhas: a do tipo em cima; a comum em baixo (info à esquerda; Animate · Compose · On the wall (CTA) · Full à direita, com palavras); o que falta esconde-se (sem cinzento, sem ⋯) · rec. · MD7 · → em parte substituída por MD-253, MD-254 (uma linha quando cabe; Compose em todos)
- [x] MD-101 · Painel de descrição = blocos do cartão ordenados pelo autor (Lede · Texto · Pontos · Citação · Experimenta · Lugares · Crédito); ligação a página já aberta volta a ela; ligação a lugar fecha a pilha; migalha com no máximo 4 níveis · rec. · MD7 · → em parte substituída por MD-136 (sem migalha)
- [x] MD-110 · Antes e agora = uma foto com «agora» (outra foto ou a parede), uma vez na grelha (mosaico partido) e no carrossel normal; linha do tipo Slide ‖ Fade; filtro/Sub-row = fotos com «agora» · Editor 5.1 registo › Now (another picture · the wall) · código `MediaKindsRule` · dados registo `then_now {now: m_… | "wall"}`; o bloco Antes/depois passa a lê-lo (migração num passo) · rec. · MD8
- [x] MD-118 · Blocos de convite no painel About, automáticos (o autor reordena ou esconde): «This picture comes alive · N» (lista aberta com ▶), «On its tiles» (Lay it on the wall, CTA), «Make it yours» (Compose); um só template Try it (MD-101) com 3 fontes · Editor 1.2.12 › Item page › Invitations (cada On) · código `InviteBlocksRule` (puro) · dados `about[] {kind:"invite", of}` · rec. · MD8
- [x] MD-136 · Sem botão Filters nem barra de migalhas na página do item: o subtítulo da cabeça diz a lista (ex.: «All · 1700 · 3 of 12»); ‹ volta à galeria com a barra aberta · rec. · MD9 (comentário 6) · → em parte substituída por MD-247, MD-272 («n of 12» na barra de itens) · [!] com MD-247: ganha MD-247 → MD-272
- [x] MD-151 · Página do item C2 = UM painel: a faixa do carrossel com os cantos de baixo retos, colada ao item; carrossel + média + comandos numa só placa; a placa e a cabeça no mesmo z (nenhuma sombra cai sobre a faixa) · Editor nada novo · código `MediaPage` C2: um `TsPanel` com 3 filhos; cabeça e painel na mesma camada · rec. · MD10 (comentário 4; muda o print do MD-135) · → em parte substituída por MD-247 (sai a faixa do carrossel em cima)
- [x] MD-230 · Comandos por tipo no mundo (a linha do ecrã copiada): foto [See through] | [Animate · N · Compose · On the wall ✓ · Full]; vídeo [−10 · ❚❚ · +10 · CC] | [On the wall ✓ · Full] + linha do tempo; áudio = vídeo com Words; então e agora [Slide‖Fade · See through] | [Compose · On the wall ✓ · Full] + a pega na peça; 3D [Parts · Tour] | [Animate · On the wall ✓ · Full] + arrastar/pinçar; 360 [Turn with the phone] | [On the wall ✓ · Step in] + pontos; animação [❚❚ · Style] | [Animate ✓ · Compose · On the wall ✓ · Full] + linha do tempo; fica de fora só o 1× do vídeo e do áudio (raro; está no Full) · código `WorldCommandsRule` (MD-209) passa a ler as duas linhas do `MediaPage` (uma só lista por tipo) · rec. · MD14 (comentário c) · → em parte substituída por MD-254 (Compose em todos; 360 sem)
- [x] MD-233 · See through: A «a linha vira régua»: tocar = a cápsula vira [◐ ——●—— 60 % ✓] no mesmo sítio, começa a 50 %; ✓, tocar na peça ou 4 s parado = a cápsula volta com See through Selecionado; tocar outra vez = 100 %; sem painel novo; também na página no ecrã (a imagem sobre a câmara); B popover vertical e C interruptor 50/100 = analisadas · Editor 1.2.4 › Ornament › Slider state (ro) · código `TsOrnament` estado «slider» + `SeeThroughRule` (puro: toque, tempo → valor, estado) · dados visitante (sessão) `see_through[item]` · rec. · MD14 (comentário c)
- [x] MD-254 · Compose em todos (comentário 8): a linha comum de cada item normal tem Compose (foto, vídeo, áudio, então e agora, 3D, animação), não só o Animate; 360 fica sem (é uma sala, não uma imagem plana) · código a lista comum do `MediaPage` (MD-230) · rec. · MD15 (comentário 8; muda MD-230)
- [x] MD-272 · Página do item: a cabeça diz tipo · data («Photo · 1662»); a barra de itens conta a lista aberta («3 of 12», com filtro «2 of 5»); o nome do filtro só no Field-botão da galeria (sai o subtítulo «All · 1700 · 3 of 12» do MD-136) · rec. · MD-FINAL (conflito MD-136 ↔ MD-247)
- [x] MD-320 · Crédito do item: a linha curta «© …» fica no painel, por baixo do título; o texto longo é o bloco Crédito do painel (MD-101); a faixa «ao lado do Botão avatar» da R3 sai com a barra de itens (MD-247) · rec. · U-MD packets (colheita R3·1, m6_t_photo) · U-MD6
- [x] MD-321 · Foto ao alto ou estreita: a moldura cresce até à altura do palco e o resto da largura enche-se com a própria imagem desfocada (nunca barras nem preto, MD-03) · rec. · U-MD packets (colheita R6·2, m9_k_tall) · U-MD6

### ID checklist
- **Applied here:**
  - MD-03/22 (no black viewer; Media glass `--ts-glass-media` for the frame kinds; stages without it are U-MD8/U-MD10).
  - MD-41 live parts (one page model; each kind adds only its own) and MD-272 (head «type · date»; the bar counts the open list).
  - MD-42 + MD-321 (the frame follows the picture; tall = grows to the stage height, own blurred background).
  - MD-43 + MD-96 (the magazine panel: handle, ⌄ S 36 top right, scroll; numbered points on the picture tied to the text).
  - MD-60 (drag passes, pinch zooms, double tap) via `GestureMap` (U-MD2) and the merged pinch.
  - MD-62/98 live parts + MD-230/254 (kind row | common row; common = info · Animate · Compose · On the wall (CTA) · Full; Compose on all but 360; missing = hidden, no grey) through `CommandRowsRule` (U-MD3).
  - MD-66/72 (Full: commands 2 s, then only ⌃; the Avatar fades with them; Reduce Motion = cut).
  - MD-71 (panel: one tap per change; swipe up opens; ⤢ lowers it).
  - MD-84 live part (On the wall is a common-row button on every item; its flight is U-MD10).
  - MD-101 + MD-118 + MD-320 (panel = card blocks in author order; invitations «This picture comes alive · N» · «On its tiles» · «Make it yours», each On; a link to an open page returns to it; a place link closes the stack; credit under the title).
  - MD-110 (then & now = a picture with `then_now`; Slide ‖ Fade; once in the grid as a split tile) + MD-303 (the move for before_after runs here).
  - MD-233 (See through: the tab becomes [◐ ——●—— 60 % ✓], starts 50 %; ✓, a tap on the piece or 4 s still = back with See through Selected; again = 100 %).
  - MD-33 (tablet: the page in a 60 % central panel with Media glass around; skin after LY-MD).
- **N/A: superseded parts:** MD-41 «ver na parede na cabeça» and «Guia a flutuar» (→ MD-229/247: the switch + On the wall in the common row; the Guide is the item bar's first); MD-42 «faixa de miniaturas» (→ MD-247); MD-44 (→ MD-229); MD-62 «miniaturas» (→ MD-247); MD-66 «na parede» (→ MD-251: the world tab stays); MD-136 subtitle (→ MD-272); MD-151 carousel strip (→ MD-247).
- **[!] Head:** MD-229 «o item sem o ícone da parede» ↔ MD-278: the switch is in every head (U-MD3 resolved; this page inherits the head).

## Depends on (built)
- U-MD1: `MediaRecord` (caption, credit, depicts, regions, then_now, about[], world), `MediaService` (Open/Go/Back/Close, origin), `CarouselRule`, `MediaDepthRule`, `MediaRecordsMove` (written + dry-run test), `RegionLookupRule` (regions by `d:`).
- U-MD2: `--ts-glass-media`, `GestureMap`, `FadeEdgeRule`, `TsIconButton` states, Compose + Screen ‖ Wall icons.
- U-MD3: `PageView` Item page, `TsItemBar` + `ItemBarRule`, `TsOrnament` (+ slider state hook), `CommandRowsRule`, `TsSheet` (the panel's handle), `UiEffects.OpenFromOrigin` (FX), Back slide (MD-310).
- Card (as built): `Card/Runtime/Elements/MediaFrame.cs` (101 lines), `PictureElement`, `PicturePairElement`, `CarouselElement`, `VideoElement` (its clients), `PictureViewer` (51 lines, the lightbox: one page per picture, `ZoomPanSurface`), `BlockFullView` (takeover), `Card/Runtime/Sheet/Screen/ZoomPanSurface.cs` (192 lines, pinch 1-4×, Ctrl+wheel, one-finger move), `Card/Runtime/Rules/Blocks/ZoomPanRule.cs` (65 lines, contain + offset), `Card/Runtime/Blocks/Media/BeforeAfterBlockView.cs` (127 lines, slider), `Card/Runtime/Sheet/Screen/CardShowMark.cs` (415 lines), `PictureLuminance` (MD-04 ≥ 5:1 under words).
- Services.Ui: `Components/Media/TsMediaFrame.cs` (96 lines: frame · tag · one control · caption; used only by the component gallery today), `Shared/PinchRule.cs` (+ `PinchRuleTests`).
- DC as built (MD-275): `TsAvatarButton` (slot `bar`), `TsShowFrame` + `ShowTargetRegistry` (for `d:`), `TsReadAlong`.

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named».
- **Doc final:** a step 5 `m15_it_wide_s`; b rows «Item · foto» (`m15_it_wide_s` / `m15_it_wide_w`), «Item · então e agora» (`mf_it_then_s` / `mf_it_then_w`), «Aba de botões … régua See through» (`m14_see_board`, `m15_cap_photo`); c rows «Página do item + painel», «Moldura e zoom da média»; g «Arrastar na média vs passar», «Lacunas» (Full + tablet 60 % without print).
- **R12** («R12 · 1 · A página do item»): `m15_it_wide_s`, `m15_it_wide_w`, `m15_it_video_s` (two rows), item bar options `m15_ibar_c_s`, `m15_ibar_d_s`.
- **R11** («2 · A página do item ↔ o item no mundo · 7 tipos», «R11 · 4 · Todos os botões»): `m14_it_wide_s`, `m14_it_then_s` / `_w`, `m14_see_board` (See through A/B/C), the buttons → results table.
- **R7** («R7 · 2 · A página do item C2 num só painel»): `m10_i_c2`, `m10_i_band` (the white band = mockup fade, MD-152), `m10_i_laid` (back from the wall: On the wall CTA + Selected).
- **R6** («R6 · 2 · A página do item · 5 configurações», «C2 com os 8 tipos»): `m9_i_c1..c5`, `m9_k_wide`, `m9_k_tall` (MD-321), `m9_k_then`, `m9_matrix`.
- **R4** («R4 · 1 · Cabeça e botões», «R4 · 2 · Os comandos comuns», «R4 · 3 · Gestos», «R4 · 4 · O painel de descrição = um bloco About composto»): `m7_h_photo`, `m7_c_rows`, `m7_c_hide`, `m7_g_edge`, `m7_ab_up`, `m7_ab_stack`.
- **R3** («Um print por tipo», «Duas camadas», «Ecrã inteiro, gestos, miniaturas»): `m6_t_photo` (credit beside the Avatar, MD-320), `m6_t_then`, `m6_l_up`, `m6_l_down`, `m6_f_on`, `m6_f_off`, `m6_gest`, `m6_thumbs_zoom`, `m6_w_transp` (see through).
- **R2/R1** (record): `m5_v_photo`, `m5_v_photo_tall`, `m5_v_article`, `m5_v_zoom`, `04_photo`, `09_then_now`, `v_glass_82`.

## Lab source to port
- None saved (mockups). `GestureMap` rows (MD-307) and `CommandRowsRule` come from U-MD2/U-MD3.

## Unity today
- **Exists, change (merge, MD-311):**
  - `MediaFrame` (Card) → client of `TsMediaFrame` (DC-224): `TsMediaFrame` gains what `MediaFrame` has and it lacks (aspect from the picture via `ElementMediaRule.FrameAspect`, arch radius kept on resize, the moving picture `Picture` for row motion, the unavailable words); `MediaFrame` keeps only the card-element glue and delegates; its clients (`PictureElement`, `PicturePairElement`, `CarouselElement`, `VideoElement`) unchanged. Card element prints before/after identical.
  - `ZoomPanRule` (`Card/Runtime/Rules/Blocks/`) → `Media/Runtime/Rules/ZoomPanRule.cs` (same API; namespace `TileStories.Media`). Card's `ZoomPanSurface` references it through Media (Card → Media allowed, MD-314).
  - `ZoomPanSurface`'s own pinch maths → `PinchRule` (Services.Ui/Shared): spread → scale and the double tap; `ZoomPanRule` keeps contain + offset. `ARZoomMath`'s pinch is the camera's (WC W8, not here).
  - `PictureViewer` (the lightbox) becomes the item page's Full view (MD-243: Full = the full-screen viewer; ✕ returns where it came from). Its gallery-block entry stays (the card's gallery still opens it) until U-MD12 points the block's taps at the item page.
  - `BeforeAfterBlockView` reads the picture record's `then_now {now}` when present (the block stays as a card block; its own fields remain the fallback until the move ran).
  - `MediaRecordsMove` (written in U-MD1) runs for **before_after only** on LivingRoom: each before_after block → a picture record with `then_now`, `media.items` filled; diff in the report (MD-303).
- **Exists, reuse:** `CardShowMark` (guide marks on a block/part), `RegionLookupRule` + `RegionRectRule` (points ① ② = the record's regions), `PictureLuminance` (≥ 5:1 under words, MD-04/20), `BlockFullView` (takeover, for a block's own full view).
- **New** (nada encontrado: `class MediaItemPage|MediaItemPanel|SeeThroughRule|InviteBlocksRule|ItemFrameRule` under `Framework/**`):
  - `Media/Runtime/Page/MediaItemPage.cs`: the Item page client; kind → piece builder (photo · then&now here; video/audio/animation U-MD7; 3D/360 U-MD8); its two command lists per kind (one list per kind, read by `CommandRowsRule` and in U-MD10 by the world tab); hosts `MediaItemPanel`; listens to `MediaService.Changed` to swap the piece; `place` from `PageView`.
  - `Media/Runtime/Page/MediaItemPanel.cs`: one panel for Screen and World (MD-249): overline «Photo · 1662», title, credit (MD-320), the `about[]` blocks drawn by the card's block views (reuse, never copy: `IBlockHost` slots), invitations from `InviteBlocksRule`; numbered points tied to regions (tap a number = `TsShowFrame` on `d:`).
  - `Media/Runtime/Rules/InviteBlocksRule.cs` (pure, MD-118): `(record, animations, hasW, composeOn) → invitations[]` in author order unless reordered; each hideable.
  - `Media/Runtime/Rules/ItemFrameRule.cs` (pure, MD-42/321): `(pictureAspect, stageW, stageH) → frame rect, blur fill: none | sides | top-bottom`.
  - `Media/Runtime/Rules/SeeThroughRule.cs` (pure, MD-233): `(state, tap, ✓, idleS, value) → state Button | Slider, value` (start 0.5; 4 s still → Button with Selected; tap again → 1.0).
  - `Media/Runtime/Rules/FullViewRule.cs` (pure, MD-72): `(sinceShown, touched, reduceMotion) → commands Shown | Hidden(⌃)` (2 s default; 1-3 s from 1.2.12).

## Data
- **F:** Full commands 2 s; See through start 50 %; panel peek 210 pt (MD-229); tablet panel 60 % (MD-33).
- **A:** `app/media.json › item {full_controls_s (1-3, default 2), invitations {comes_alive, on_its_tiles, make_it_yours} (On)}`; `item.leaving` exists (U-MD1). The item bar's placement stays in `design.json › templates` (MD-304).
- **P:** records gain nothing new (U-MD1 has `then_now`, `about[]`, `regions`, `credit`). `about[]` entries `{kind:"invite", of}` only when the author reorders or hides one (implicit otherwise).
- **V (session):** `see_through[item]`, panel height state, `MediaState.Item`.

## Editor
- **1.2.12 Media kit › Item page:** Full: commands shown (s) (`app.media:item.full_controls_s`, 1-3, default 2) · Invitations (three toggles, On) · Gestures (read only, U-MD2) · demo = the item page with a LivingRoom photo.
- **1.2.4 Components › Ornament › Slider state** (read only, the See through ruler; U-MD3 made the Ornament node).
- **5.1 a record:** Now (another picture · the wall) becomes live (U-MD1 drew it); About (the block editor reused); Credit.
- **Moved here (U-MD1 `moved` entries return):** 4.6 «Picture viewer · Video player» photo part and 5.2 «Picture viewer» → 1.2.12 › Item page (the video part in U-MD7).
- **Index change:** `app.design-system.media-kit.item-page-full-controls`, `.item-page-invitations`, `app.design-system.ui-components.ornament-slider-state`; the 4.6/5.2 picture-viewer rows' `moved` targets; counts + EDITOR_INDEX.md.

## Steps
1. **Engine A, the merges (behind green guards):** `ZoomPanRule` to Media; `ZoomPanSurface` pinch via `PinchRule`; `MediaFrame` → `TsMediaFrame` client. Card EditMode + the card's media PlayMode fixtures green before anything else.
2. **Engine B:** `InviteBlocksRule`, `ItemFrameRule`, `SeeThroughRule`, `FullViewRule` + tests; Editor rows.
3. **Engine C:** `MediaRecordsMove` for before_after on LivingRoom (dry run, then run; diff).
4. **Skin A:** `MediaItemPage` photo + `MediaItemPanel` on screen (wide, tall), commands one row.
5. **Skin B:** then & now; Full; See through ruler; points ↔ text.
6. Visual walk, then tests.

## Visual walk
1. Head «Photo · 1662» · ‹ · Screen ‖ Wall · ✕; item bar «3 of 12» (filter «2 of 5»). [yes/no]
2. Photo wide fills the width; tall grows to the stage height with its own blurred picture at the sides; never black bars. [prints ×2]
3. Commands: photo in one row (kind | common), video-width test in two rows; missing buttons hidden, the rest don't move. [measured]
4. Panel: one tap per change (split · up · down), swipe up opens, ⤢ lowers it; ⌄ S 36 top right; handle centred. [strip]
5. Points ① ② on the picture match the text's numbers; a tap on ① frames the detail (`TsShowFrame`). [yes/no]
6. Invitations: «This picture comes alive · N» only with animations, «On its tiles» only with `w:`, «Make it yours» with Compose on. [yes/no ×3]
7. Full: commands 2 s then ⌃; Avatar fades with them; Reduce Motion cuts. [frames]
8. See through: tab → ruler at 50 %, drag to 60 %, ✓ → button Selected; 4 s still also returns; again = 100 %. [frames]
9. Then & now: Slide handle drag; Fade; the split tile in the grid (U-MD4 grid). [prints]
10. Gestures: drag passes to next (except at zoom: resists at the edge, then passes); pinch zoom 1-4×; double tap 1× ↔ 2×. [real gestures]
11. Merge guard: card picture elements, the gallery block's lightbox and before/after block prints identical before/after. [diff]

## Tests (feature tier)
- **EditMode, new:** `InviteBlocksRuleTests`, `ItemFrameRuleTests` (wide, tall, square; blur sides), `SeeThroughRuleTests` (start 50, ✓, 4 s, again 100), `FullViewRuleTests` (2 s, touch shows, RM), `MediaRecordsMoveBeforeAfterTests` (the run on a test wall: block → record with `then_now`, `media.items`, idempotent).
- **EditMode, changed (moved namespace only):** `MediaRulesTests` (ZoomPanRule cases), `PinchRuleTests` (+ the zoom-about-a-point case now read by `ZoomPanSurface`).
- **EditMode, kept green:** `ElementRulesTests`, `BlockMediaRuleTests`, `BlockFullViewTests`, `ExpandableBlocksTests`, `RegionLookupRuleTests`, `MediaRegionsDataTests`, `RulePurityTests`, `UiKitGuardTests`, `LiteralGuardSpecTests`, `AssemblyLevelTests`, `EditorRowBindingTests`, `GlassRoleGuardTests`.
- **PlayMode, new:** `MediaItemPhotoSceneTests` (real taps: open from a tile, commands, panel states, Full 2 s, See through ruler drag, points tap; real two-finger pinch and swipe).
- **PlayMode, kept green (the merge's guard):** `PoiCardTapZoomTests`, `CardStoryMediaGalleryTests`, `CardGalleryTests`, `PoiCardPagesSceneTests`, `PoiCardSceneTests`, `ShowFrameSceneTests`.
- **Planted break, seen red once:** `MediaFrame` stops delegating its aspect → `ElementRulesTests` or the picture element gallery diff red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.InviteBlocksRuleTests","TileStories.Editor.Tests.ItemFrameRuleTests","TileStories.Editor.Tests.SeeThroughRuleTests","TileStories.Editor.Tests.FullViewRuleTests","TileStories.Editor.Tests.MediaRecordsMoveBeforeAfterTests","TileStories.Editor.Tests.MediaRulesTests","TileStories.Editor.Tests.PinchRuleTests","TileStories.Editor.Tests.ElementRulesTests","TileStories.Editor.Tests.BlockMediaRuleTests","TileStories.Editor.Tests.BlockFullViewTests","TileStories.Editor.Tests.ExpandableBlocksTests","TileStories.Editor.Tests.RegionLookupRuleTests","TileStories.Editor.Tests.MediaRegionsDataTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.LiteralGuardSpecTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.GlassRoleGuardTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.MediaItemPhotoSceneTests","TileStories.Tests.PoiCardTapZoomTests","TileStories.Tests.CardStoryMediaGalleryTests","TileStories.Tests.CardGalleryTests","TileStories.Tests.PoiCardPagesSceneTests","TileStories.Tests.PoiCardSceneTests","TileStories.Tests.ShowFrameSceneTests"]`

## Risks / traps
- Merges first, behind before/after prints; no behaviour change hidden in a move (as U-MD3 step 1).
- The panel draws the card's own block views; never a second «About» renderer (MD-101, MD-275).
- `MediaRecordsMove` is one-way and one-time: dry run first, Undo-able in the Editor, never on a wall the developer has not named.
- The Media glass alpha is a Unity-ahead token (doc final g: measured in the looks); words sit on Panel glass 82 % plates (MD-20) with the ≥ 5:1 rule (`PictureLuminance`).

## Out of scope
- Video, audio, animation pieces (U-MD7); 3D/360 (U-MD8); the world piece, its tab and flight (U-MD10); Compose itself (Album domain, MD-78); the Best of block's taps (U-MD12).

## Report
round-close + ID checklist + visual-walk table + merge before/after prints + `MediaRecordsMove` diff + prints `TestEvidence/U-MD6/` + XML.

## LY-MD notes
- Full viewer and tablet 60 % panel have no doc-final print: their skins follow LY-MD prints only.
- Tall photo blur and Media glass alpha are judged on the LY-MD sunlit/shaded wall prints (contrast memory).

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- New lines here: MD-353 `focus` (every crop of the frame and the tiles keeps it), `alt` (screen-reader words of the frame); the head's «type · date» (MD-281) from `MediaWhenRule` (MD-348).
- MD-343 (section names on the video/audio time line optional) is U-MD7's (MD-359).

## Update 12 Dec (5) · Média lead (MD18/MD19 approved; the split; MD-520..530; binding over this packet where they differ)
- **U-MD6a engine (`U-MD6a_go.md`, Opus, after U-MD8a):** `MediaItemState` per level, `KindCommandsRule` + `CommonSlotsRule` (ids only; MD-475/476 replace the one-line `CommandRowsRule` idea of MD-253), single_opens, `MediaService.Follow` + `MediaTrailRule` (MD-514 D, 516, 517), `MediaMissing` (MD-488), `PointTapRule` (MD-484/485, `point_label` = entry), voice in `PlaybackRule` (MD-506), `SeeThroughRule`, `FullViewRule` (+ `item.full_controls_s`), `ItemFrameRule`, `InviteBlocksRule`, `ZoomPanRule` → Media.
- **U-MD6b skin (after LY-MD + MD20):** this packet's Skin A/B steps and walk, MD18 looks (two floors, Panel bar, chevrons, labels, entry card), Coming soon, crumb + path list looks, the before/after move run (MD-303), the `MediaFrame`/`TsMediaFrame` and `ZoomPanSurface`/`PinchRule` merges, tablet 60 %.
- Superseded here: «one row when they fit» (MD-253 → MD-475); the info button (not in MD-476's base); the head's wall switch stays per U-MD3.

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-03..09, md-12, md-16, md-17, md-19, md-23 (item page head: path from level 3, NB-95; type · date in the panel, MD-554). Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).

## Update 13 Dec · MD-L2 (binding over this packet)
- Go-plan: `U-MD6b_go.md` (two rounds: part 1 App tab page parts, part 2 the item page; MD-570..572). Look reference: md-09, 12, 07, 16, 17, 19, 23 (old heads read as md-09, MD-572). The Guide's Mini: MD-569 (U-MD15); the page exposes one bottom inset only.
