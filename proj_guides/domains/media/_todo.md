# Pontas soltas · media
Só o que não é dos §1–13 (esses estão em `_media.md`). Cada uma com dono ou recomendação.
- **Média (12 dez):** PtPerCm×3 limpeza (OK dele) · bloco Feedback SU-06 (registo da visita) · revisão do World container (MD-276) antes do U-MD10 · linhas tap_point (MD-415) com as peles · Editor: «Full screen commands» mostra «2» sem «s» · ctx Media acima do limite (--focus) · teste [Explicit] da caminhada fica para os prints do U-MD6b
- **Média:** MD-C1 (Botão Guia antigo nos prints MD5, corrigido no MD6); contraste do «1580s» na barra do tempo 4,11-4,53 (domínio Tempo).
- **U-MD6b-1 (13 dez):** 🔔 pílula «Coming soon»: o texto na maqueta md-17 é mais escuro (~rgb 88,61,0) que `--ts-gold-ink` (158,119,47); falta token → pergunta ao dev (rec.: token novo `--ts-soon-ink` com o tom da maqueta, por contraste). `RenderTargetGuardTests.EveryViolation_IsAllowListed` vermelho desde U-DC21 (AzuWorldView, ChosenPlaceGuide) → próxima ronda que mexa no Wall.
- **U-MD6b-3 (14 dez):** `CardGalleryTests.ZoomImage_CtrlWheelZoomsAboutThePointer` vermelho (0.6477 vs 0.6818): caminho da roda em ZoomPanSurface sem mudanças nos commits da noite; ZoomPanRule mudou de casa em U-MD6a (de608b7) → investigar numa ronda curta.
- **U-MD7b (14 dez):** fundir a barra do cartão com o `TsSegmentBar` → U-MD12. Mini por cima da barra de navegação vs maqueta que a substitui → MD-569/U-MD15. Páginas da galeria do `TsSegmentBar` e do `TsListRow` por fazer. Data de década: `MediaWhenRule.Span` só repete o texto do `when`; «1580s» é a forma de autor que o Tempo já lê (ParseDate), por isso os dados escrevem «1580s»; mostrar um intervalo 1580-1589 como «1580s» seria regra do domínio Tempo → não mudado.

## Do MD-L3 (14 dez; recomendação tomada)
- Best of: a maqueta md-25 = 1 grande + 2, MD-156 = 1 + 3. Rec MD-602: com um 4.º destaque o 2.º lugar pequeno parte-se em dois (§25).
- «Explore all N» abre a caixa de luz de imagens até o U-MD4b, embora N conte toda a média (MD-597; §25).

## U-MD2b (a6d7ec5), o que não é da galeria
- Os prints da galeria saem a ×1 numa grelha de 780: pequena mudança no arnês para sair a ×2 (390 pt em 780 px), para as folhas serem pt a pt.
- Chip dourado «In place» sobre o selo dourado: contraste por medir (§16).

- **Barra de topo (auditoria 24 Dez):** renomear `md-item-page__head` e `md-panel__stop-head` (entradas G-H A4 só de nome) para a lista G-H descer a 0; a página Animações nasce sobre o esqueleto da galeria (barra de topo e filtros de graça).

## U-CARD-MEDIA-DATA (28 Dez)
- Nome do registo: a ajuda do 5.1 › Name diz «só no Editor», mas o `HeadlineRule` mostra-o ao visitante quando a legenda tem uma só frase. Os títulos dos blocos vídeo e 3D foram para o `name` só em inglês (o registo não tem nome por língua): **rec.** um nome por língua no registo (como `panorama.name`) e a ajuda do 5.1 corrigida, numa ronda da Média.
- Parede Panorama: as palavras do castelo (`castelo_de_sao_jorge.json` e os registos que recebeu) têm células sem língua (`"|expert"`); o movimento copiou-as tal como estão. **Rec.:** corrigir as chaves para `en|…`/`pt|…` na próxima ronda que mexa nos dados da Panorama.
- Castle Keep (`lamp_military`): as legendas e créditos da sua galeria diferiam das do St George's Castle; o registo de cada ficheiro é um só e ficou com as do castelo (o primeiro lugar). **Rec.:** se o autor quiser palavras por lugar, a Média decide uma legenda por conjunto (pergunta para o líder da Média).
- **Da U-CARD-MEDIA-DATA (28 Dez):** a página do item mostra o nome do ficheiro como título quando o registo não tem nome nem legenda de uma frase (`castle_then.jpg`, `paco_before_1755.jpg` na ligação do ponto 2) → regra do título (frase da legenda, senão o tipo), não nos dados · a página do vídeo não tem a fila de capítulos do md-03, embora os dados já tenham 3.

## U-CARD-MEDIA-PREVIEW (28 Dez)
- lamp has no shippable 3D model (room scan is Editor-only, 15 MB) — the Média 3D round needs a light model under the 8 MB budget before m_lamp_11 returns to media.items.
- (29 Dez, R3) `card_settings.container.audio_when_another_starts` (Audio Overlap) e `audio_android_output_poll` ainda vivem no cartão mas são lidos pelo áudio da Média → passam para as definições da Média no fecho das Definições.
- (29 Dez, R3) Chaves do CardStrings sem uso depois do guia áudio (FamilyGuides, KindAudioGuide, AudioSpeed, AudioQueued, AudioUnavailable) ficaram: retirá-las mexe no `CardStringsTests` (contagem 183 e lista Retired), fora dos Paths do R3 → numa ronda do Cartão.
- (29 Dez, R3) Mini do som: capa em branco quando o registo não tem poster → usar a capa do lugar ou o ícone do tipo. `MediaService.Holding` nunca é limpo: em modo fila o Mini pode mostrar o registo anterior. A linha de áudio na pré-visualização/galeria não mostra «3:11 · 3 chapters» do md-01/md-25.

- **30 Dez (Arquiteto, print md03_before_after do U-KIT-LAYERS-2):** a página do item do vídeo na app real não tem a faixa de capítulos (1 The river · 2 The square…), nem as legendas sob os botões (Compose · On the wall · Full), nem o caminho na barra de topo, que a maqueta md-03 tem. Verificar contra o doc da Média na ronda da página do item.
