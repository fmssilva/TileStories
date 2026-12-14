# Pontas soltas · media
Cada uma com dono ou recomendação; vinda do Refresh §10.9 (13 dez).
- **Média (12 dez):** PtPerCm×3 limpeza (OK dele) · bloco Feedback SU-06 (registo da visita) · port das Eras do Tempo antes do U-MD4b · revisão do World container (MD-276) antes do U-MD10 · linhas tap_point (MD-415) com as peles · aplicar o movimento `start_heading` no U-MD8b · mostrar-lhe MD-459 (linhas empilhadas nos Pontos) · Editor: «Full screen commands» mostra «2» sem «s» · ctx Media acima do limite (--focus) · teste [Explicit] da caminhada fica para os prints do U-MD6b · `ElementMediaRule.FrameAspect` (Card) = mesma regra que `ItemFrameRule` → juntar no U-MD6b
- **Média:** MD-C1 (Botão Guia antigo nos prints MD5, corrigido no MD6); contraste do «1580s» na barra do tempo 4,11-4,53 (domínio Tempo).
- **U-MD6b-1 (13 dez):** 🔔 pílula «Coming soon»: o texto na maqueta md-17 é mais escuro (~rgb 88,61,0) que `--ts-gold-ink` (158,119,47); falta token → pergunta ao dev (rec.: token novo `--ts-soon-ink` com o tom da maqueta, por contraste). Cabeça do item vs md-09 (ícone do outro sítio, discos 36 vs 44 pt) → parte 2. O ícone «antes e agora» na barra de itens sai minúsculo (glifo de dados) → parte 2. `RenderTargetGuardTests.EveryViolation_IsAllowListed` vermelho desde U-DC21 (AzuWorldView, ChosenPlaceGuide) → próxima ronda que mexa no Wall.
- **Perguntas ao dev (14 dez, da noite):** (1) md-23: o botão Full selecionado na maqueta tem contorno + ✓; o kit não tem esse estado (rec.: estado novo no TsIconButton). (2) md-07 vs MD-230: «See through» na linha do antes e agora — a maqueta não o mostra (rec.: seguir a maqueta, tirar). (3) «See the palace's 11» precisa de um nome curto do lugar nos dados (rec.: campo `short_name`, U-MD12). (4) MD-231: tempos «0:21 / 0:55» sempre visíveis vs maquetas md-03/04 sem eles (seguido: a maqueta). (5) Tinta da pílula «Coming soon».
- **U-MD6b-2 deixou:** merge MediaFrame → TsMediaFrame (M2b/U-MD12); painel sem About nem «on the wall» em linha (U-MD12).
- **U-MD6b-3 (14 dez):** `CardGalleryTests.ZoomImage_CtrlWheelZoomsAboutThePointer` vermelho (0.6477 vs 0.6818): caminho da roda em ZoomPanSurface sem mudanças nos commits da noite; ZoomPanRule mudou de casa em U-MD6a (de608b7) → investigar numa ronda curta. md-16: o painel em repouso é mais baixo que na maqueta (o cartão elevado fica cortado) → ver a altura do painel com o líder.
- **U-MD7b (14 dez):** MD-11 evento de parte (o Mini ou a página dizem «parte 2») e MD-415/437 pontos no tempo → ronda própria. Fundir a barra do cartão com o `TsSegmentBar` → U-MD12. Pergunta ao dev: MD-231 (MD-586). Pergunta ao dev: o estado «Selected ✓» (disco claro com ✓, md-08 Animate e md-24 ❚❚) não existe no kit; Unity usa Strong (rec.: estado novo no TsIconButton, junto com o Full da md-23). Mini por cima da barra de navegação vs maqueta que a substitui → MD-569/U-MD15. Linhas 1.2.12 «Captions at start»/«Speeds» ao nível da parede, a linha 1.2 Buttons › Labels, páginas da galeria do `TsSegmentBar` e do `TsListRow` → por fazer. U-MD7c: Full do tempo e transcrição até à acesa feitos (MD-595/596). Data de década: `MediaWhenRule.Span` só repete o texto do `when`; «1580s» é a forma de autor que o Tempo já lê (ParseDate), por isso os dados escrevem «1580s»; mostrar um intervalo 1580-1589 como «1580s» seria regra do domínio Tempo → não mudado.
- **U-MD7c:** md-04: o título do capítulo é maior que na maqueta e o painel rola, cortando «Read by…» no topo → tipo do painel (6b/U-MD12). Borda do «1x» mais escura e grossa que a maqueta.
- **MD-L3 (14 dez):** go-plans U-MD5a, U-MD12 (2 partes), U-MD3b, U-MD2b; MD-597..608. Para ele: MD-602 (Best of 1 + 2 vs 1 + 3), MD-605 (`short_name`, pergunta 3), MD-607 (Selecionado com ✓ = forma Checked; pergunta 1). Porta fechada: porte das eras (MD-349) → U-MD4b → U-MD5b/U-MD9b; proposta do bloco no relatório do MD-L3.

## Questions for the developer from MD-L3 (14 dez; recommendation taken, prints in the morning)
- Best of layout: mockup md-25 = 1 big + 2, MD-156 = 1 + 3. Rec MD-602: a 4th highlight splits the 2nd small slot.
- short_name (per language, optional, never in the path) for «See the palace's 11» (MD-605).
- Selected ✓ = «Checked» form of Selected; default changes only with his OK (MD-607).
- «Explore all N» opens the picture lightbox until U-MD4b although N counts all media (MD-597).
- Eras port block U-TI-ERA (Time domain) proposed to open U-MD4b/5b/9b — queued after U-MD8b.

## U-MD8b (14 dez, a7a4e6c + adad682) — for the developer
- MD-617 [!]: the 360 mini-plan tile (compass + cone) is not in md-06 (drawn only in R1 12_360). Rec: keep it bottom-left in the window, hidden in Full. Print: TestEvidence/U-MD8b/sheets2/md-06.jpg.
- MD-620: the card's inline 360 (block_60) now opens at 90° like its takeover (one record = one entry view). Before|after: TestEvidence/U-MD8b/start_heading_before_after.png.
- MD-612 [!]: parts palette (section colours) — TestEvidence/U-MD8b/prints/3d-parts*.png.
- «Turn with the phone» / Parts / Tour on = Strong stand-in until the Selected ✓ answer.
- 360 item panel shows «In this picture» list at Half (mockup: caption with ① chip) → U-MD12. List thumbnails empty → U-MD4b.
- 8b-1's "card prints pixel-identical" was alpha-only; corrected RGB comparison in 8b-2 (run-noise baseline). Card «fill» light never acted under URP (scene sun only) — card look unchanged.
- Animate family colour (U-MD9a → U-MD9b): a new family needs --ts-family-animate + its 6 variants per mode (theme asset, contrast 3:1). md-14 shows a dark-red Animate bar button; no token values exist. Ask the developer with the print (rec: sample from md-14, check contrast). Family registration deferred to U-MD9b (InNav until then: not registered).

## U-MD2b (a6d7ec5) open md-22 points
- [developer, print] MD-483 says the inner line has an accent top line; md-22 print shows none. Rec: follow the print. Line kept until he decides.
- U-MD4b: chosen dot ~30 pt in the print vs 22 pt (MD-185) → one theme token; the dots' track pale accent grey (print) vs beige `--ts-progress-track`; the inner line's own dots, «1755 ⌃», Story order row.
- 3D kind shows the «spark» stand-in: UiIcons has no cube glyph (add with the icon round).
- Gallery prints come out at ×1 on a 780-wide layout: a small harness change to print at ×2 (390 pt on 780 px), so sheets are pt for pt.
- Gold «In place» chip on the gold seal: contrast not measured.
- [developer, print] Dock head «Roomy» (MD-264 «Thin · Roomy»): no print exists and the R12 halves are «never build». U-MD3b builds Thin only. Rec: drop Roomy, or get a print.
- Test data: the 6 LivingRoom media records have no `when`, so the Timeline (U-MD5a/5b) has no lanes there. Before U-MD5b prints: give a few draft records dates (Castelo test media or LivingRoom drafts), matching md-11 lanes.
- [developer, print] Playful compact Segmented with counts: «Any time» still fades («Any tim»), and the count on the accent fill uses `--ts-on-accent`; no Playful mockup with counts (`scratchpad/ufx5/looks_after.png`). Rec: accept as built or give a Playful print.
- [U-MD12c] One drag sensitivity: `TurntableRule.DegreesPerPoint` (0.3) is public now; point `Card/.../ModelTurntableBlockView.DegreesPerPixel` and `Media/Runtime/Page/Pieces/ModelPiece.DegreesPerUnit` at it in the round that owns those files.
- U-MD5b (from U-MD5a eed7b66): on a visitor drag the view calls `TimeSweepRunner.Stop()` before `TimelineClockRule.OnScroll(..., sweeping:false)`, passes `LaneStopAt(wallV, laneStops)` as `wallIndex`, and sets `wroteIt` around its own `SetTime`.

## MD-L4 (14 dez) — go-plans
- Escritos: `U-MD12_go.md` refrescado (MD-631), `U-MD9b_go.md` (MD-632/633), `U-MD5b_go.md` (MD-634/635), `plans/U-DC/U-DC29_go.md` (DC-328..331; o nome U-DC28 já existia).
- Portas abertas: U-MD4b sem go-plan (a porta das eras já fechou, fea7f31) → trava U-MD5b e a parte 2 do U-MD9b; U-MD12 depois do U-FX6; U-DC29 depois do U-FX6. Para o Arquiteto: casa dos interesses do «See it as» (DC-331, rec. `TermEntry` kind interest).

## MD-L5 (14 dez) — go-plan U-MD4b
- Escrito `U-MD4b_go.md` (duas partes; MD-636..641). Os pontos do U-MD2b para o U-MD4b (disco escolhido ~30 pt vs 22 pt, trilho, 2.ª linha, «1755 ⌃», Story order, prints ×2, miniaturas 360 vazias) estão no plano.
- [Dev, print] Onde fica a galeria no ecrã (MD-638, rec. dentro do cartão como md-01); o ↗ do azulejo grande do md-01 não tem linha (rec. Full do item); Filter bar look só com os 2 looks com print (MD-641).
- Portas abertas: U-MD12 por construir (porta dura do U-MD4b); U-MD9b parte 1 (porta mole: Checked); U-FX6 segura o Unity; revisão das 10:00 (MD-597/483/607, DC-331 (a)).
