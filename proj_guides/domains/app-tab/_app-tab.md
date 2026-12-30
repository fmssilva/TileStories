# App tab · plano por rondas (v2, 30 Dez)
Estado: maqueta
A linguagem visual e as peças partilhadas por toda a app. Os outros domínios apontam para aqui e não redesenham nada. Os prints são a referência do aspeto; os números estão em `valores.md`; o mapa das peças é o `kit.md` (gerado). Histórico das rondas e das decisões datadas: `arquivo/decisions.md`, apêndice do fim.

**Cores:** <b style="color:#1d4ed8">Decidido</b> = pelo developer (id ou data) · <b style="color:#b91c1c">Aberto</b> = à espera dele · <b style="color:#15803d">Rec.</b> = a recomendação (num aspeto, fica o default do kit até ele decidir com prints).

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`, e cola o print por baixo. Sem nota = fica como está.

**Dois tipos de print** (§1 a §16, no fim): §1 a §7 e §13 têm o aspeto final; §8 a §12 e §14 a §16 vêm da V11/V12 e valem pela forma e pelo conteúdo (face, contorno e linha à mão são os do §1 e §2).

**O fluxo do developer na tab App:** 1) abre o nível (1.2.2 Superfícies … 1.2.10) › 2) ▶ abre a demo da peça nos 4 looks › 3) a folha de opções escolhe só o default do kit (um token, uma linha) › 4) prints da app real a 1x › 5) todas as páginas clientes herdam, sem argumentos de aspeto.

## Ronda U-KIT-LAYERS-2 · limpeza sem argumentos + as escolhas do vidro (M, aberta)
Base 1f634db (fecha também a U-KIT-LAYERS e o que ficou da U-KIT-ONE-LOOK e da U-KIT-GLASS-SEEN). Fatias só de código em paralelo (K0 guardas, K1 níveis 1-3, K2 níveis 4-5, K3 demos, C1 Cartão, C2 AppShell + Find + Guia, C3 Média + Parede + Tempo + Apps), depois um só fecho no Unity. Ficheiro: `rounds/U-KIT-LAYERS-2.md` (+ `.K0`…`.C3`).

### Barras e painéis sobre conteúdo
O vidro único fica; o que muda é só o cromo que tem conteúdo a rolar por baixo.
![chrome over content](../../../TestEvidence/rounds/U-KIT-LAYERS/walk/chrome_over_content.jpg)
- <b style="color:#1d4ed8">Decidido (30 Dez 01h, opção c):</b> só barras e painéis sobre conteúdo levam +0,25 de opacidade, como um papel do kit (um token do vidro), nunca por página. Prints nos 4 looks, sobre conteúdo e sobre a câmara.

### Escolhido dentro de um poço
![chosen in well](../../../TestEvidence/rounds/U-KIT-LAYERS/walk/chosen_in_well.jpg)
- <b style="color:#1d4ed8">Decidido (30 Dez 00h, opção 3):</b> face cheia do acento com a sua tinta própria, um só default do kit. A face `--ts-surf-glass-solid` da tecla escolhida do Premium deixa de ser exceção aceite.
- <b style="color:#1d4ed8">Decidido (30 Dez 00h):</b> barra afundada com botões (peça do kit): os botões ficam rentes dentro da barra; a sombra nunca cai fora da barra.

### Página cheia sobre o cartão
![full page A vs B](../../../TestEvidence/rounds/U-KIT-LAYERS/walk/fullpage_A_vs_B.jpg)
- <b style="color:#1d4ed8">Decidido (29 Dez 23h, A):</b> o cartão esconde-se por baixo da página cheia aberta; a página entra no caminho pelo seu endereço. **Sem desfoque** no vidro (custo no telemóvel); onde o cromo pede mais separação, degradês suaves ou irregulares (à maneira da barra de topo).

### O que a ronda corrige (defeitos, demo = app, limpeza)
- Defeitos do passeio (§1 do ficheiro da ronda), demo = app (§2; o Best of da demo pelo dono da app, `media/review_card_media.md` §4) e a limpeza das ~110 linhas de `rounds/U-KIT-LAYERS.audit-kit.md` + 89 de `U-KIT-LAYERS.audit-clients.md` no dono; `kit_lint` ganha uma regra por categoria, cada uma vermelha num caso plantado.
- Já resolvido nas fatias: `TsTopBar.SetLook` → `ShowTitle`; «cta» da festa = `MainAct`; elipse da ficha só com largura máxima; blocos USS `time-control*`, `guide-cap`, `guide-root` aceites (só arrumam peças do kit).
- Prova: prints do passeio W4b dos ecrãs tocados nos 4 looks, `DemoEqualsApp`, seleção final PlayMode verde (incl. os vermelhos herdados listados no ficheiro da ronda), `round_check`.
- <b style="color:#b91c1c">Aberto (prints no fecho):</b> `ts-media-stage--solid`; tamanho dos discos do `TsTopBar` (`SetDiscs`); pílula «on» da fila do tempo da Média (md-03, contorno → estado ligado do kit, antes/depois); entrada do cartão na parede (Premium rise → grow do kit); véu claro do menu do cartão; face sólida pedida no plano das superfícies (linha 11); face do botão do aviso do sistema no Playful. <b style="color:#15803d">Rec.:</b> o default do kit em todos.

## Ronda U-KIT-SKELETONS · peças novas do kit (M/L, aberta, sem ficheiro de ronda)
Peças que faltam e que as fatias da LAYERS-2 deixaram listadas (as linhas cliente ficam na baseline até lá).
- Forma «rail» da barra de navegação; estados de procura do `TsShowFrame`; esqueleto da entrada; lugar da legenda por cima da doca viva; cabeça do painel do Guia (+ aba de arrastar, conversa que perde partes inteiras, linha de fichas que perde partes inteiras); fecho da cabeça da folha; forma da folha de opções; teclado que levanta.
- `TsListRow` forma de entrada de ponto; disco de canto do `TsMediaTile`; `Image` crua e desenrolar do `TsPlaceFloat`; peça de forma redonda (moeda da comparação de tamanhos, `SizeComparisonBlockView.cs:79`); números do Guia que pedem tokens K1.
- Os elementos do Cartão passam a peças do kit (os 78 seletores `.ts-el*`/`.ts-composed*`; sem renomear para os esconder).
- <b style="color:#15803d">Rec.:</b> escrever o ficheiro da ronda logo que a LAYERS-2 feche, com maqueta por peça (`page-build`).

## Rondas a seguir (ordem do BOARD: LAYERS-2 → U-LIFE-KIT-1 → SKELETONS → DEMO-DEDUP → ONE-SURFACE; as outras por planear)
- **U-LIFE-KIT-1 (L)** · kit de animações da parede na 1.2.7 «Wall life kit»; plano e decisões em `wall-life/_wall-life.md` §3.
- **U-KIT-DEMO-DEDUP (S)** · uma só demo canónica por variante de cada peça; as repetidas saem.
- **U-ONE-SURFACE (M)** · censo e fusão das superfícies (só vidro + elevado/afundado, CTA, véu, média) + `OneSurfaceSweepTests` em todos os ecrãs; plano `rounds/U-ONE-SURFACE.plan.md`.
- **U-KIT-TOPBAR-E (S/M)** · `--ts-topbar-over-media` hoje escuro nos 4 looks sem decisão; ponto automático sem título para no fundo dos botões (`TsTopBar.cs:324`); título longo sob ‹ (item PD/PlD); faixa de bordo duro na cabeça da página de item. <b style="color:#b91c1c">Aberto:</b> sobre a imagem. <b style="color:#15803d">Rec.:</b> seguir o modo (claro nos claros), numa folha de opções. Prints `validation/img/tb1_barra_topo.jpg`.
- **U-KIT-TYPE-WEIGHT** · peso do texto limitado pelo tamanho + guarda; hoje o papel `heading` é sempre negrito (Quick facts pesados no Playful). Print `validation/img/t1_peso_texto.jpg`.
- **U-TOOLS-REALPRINT (M, quase sem Unity)** · cada ronda lista os prints da app real dos ecrãs que usam a peça mudada; um só caminho de print a 1x (`ScreenPrint`); `token_lint`: valor escuro num look claro precisa de decisão datada em `valores.md`.
- **U-KIT-REALPRINT-1** · só prints da app real a 1x (lista em `validation/validation.md` «Prints da app real que faltam»).
- **U-KIT-HELPERS-FIX (S)** · seta 3D Premium pálida e achatada; título do painel do objetivo quase invisível no Playful claro; caixa branca do mini-plano debaixo da cabeça da doca aberta. Prints `TestEvidence/review_29dez/img/kit-03.jpg`, `kit-06.jpg`.
- **U-THEME-RENAME (M/L)** · os ~920 nomes `--ts-*` fora dos prefixos de nível passam aos nomes por nível (`tools/token_lint.baseline`); tokens mortos saem.
- **U-KIT-TOUCH-TOKEN (S)** · `--ts-touch-target` passa a um nome com prefixo (`--ts-el-*` ou `--ts-size-*`), os 5 .cs mudam juntos.
- **U-KIT-ENTER** (F6, F8, F9, F10) · **U-KIT-GUARD** (F13, F14, F20) · **U-KIT-MAP** (só docs) · por planear; fonte `TestEvidence/rounds/U-KIT-SCAN/fixes.md`.
- **Por domínio** (cada ronda baixa a sua baseline): U-CL-FIND, U-CL-SHELL, U-CL-WALL, Guia; o que cada uma leva está no apêndice (linha U-CL-FIND · U-CL-GUIDE · U-CL-WALL · U-CL-SHELL) e no doc do domínio.

### Por decidir com prints (da validação do kit, 29 Dez, `validation/validation.md`)
- <b style="color:#b91c1c">Aberto:</b> folha final dos Helpers (`../rondas/helpers_final.html`, a–f). <b style="color:#15803d">Rec.:</b> (a) luz da borda 0,5 dourada em elipse; (b) diagonal do boneco (alternativa seta reta); (c) «Next» = CTA do kit; (d) respirar 0,55/0,14; (e) traço na parede 5 pt; (f) raios ficam, provar no tablet. Prints `TestEvidence/review_29dez/img/kit-04.jpg` a `kit-06.jpg`.
- <b style="color:#b91c1c">Aberto:</b> texto a rolar meio visível por baixo do caminho (`kit-02.jpg`). <b style="color:#15803d">Rec.:</b> aceitar (o ponto automático foi decisão dele).
- <b style="color:#b91c1c">Aberto:</b> sub-row, badge do tipo escolhido e escolhas poço/período: tirar ou repor (`TestEvidence/rounds/U-APP-TOUR/tour_card.jpg`). <b style="color:#15803d">Rec.:</b> decidir a ver o próximo print real da galeria.
- <b style="color:#b91c1c">Aberto:</b> ícones `timeline` (fraco a 20 pt), `jump_to` (≈ `download`) e os 4 «proposto» `scale`, `move` (desenhado pela descrição), `reset`, `undo`; linha da barra de navegação. <b style="color:#15803d">Rec.:</b> uma folha com os seis.
- <b style="color:#b91c1c">Aberto:</b> aviso com duas ações (§7); placa do aviso: §7 diz placa sólida, `valores.md` (21 Dez, ele: «nenhum painel opaco») diz vidro. <b style="color:#15803d">Rec.:</b> face neutra nos dois botões; placa em vidro no tom inverso.
- <b style="color:#b91c1c">Aberto:</b> disco leve: AT-266 (ícone mais grosso) vs U-ICONS-STUDY2 (normal). <b style="color:#15803d">Rec.:</b> normal (a mais nova).
- <b style="color:#1d4ed8">Decidido (29 Dez, segundo o BOARD 10.0):</b> On tap Premium = o da app; página do item = barra da app + painel da demo; barra de topo sobre a imagem = a da app. <b style="color:#b91c1c">Aberto:</b> `rounds/U-KIT-ONE-LOOK.md` ainda dá estes três «pending his OK» / «open» e a TOPBAR-E recomenda seguir o modo: confirmar com ele. Gestos: «carregar o Azu» 0,35 s e menu 0,5 s ficam dois limiares (`kit-11.jpg`), confirmar no tablet. Revisão dele por fazer: U-KIT-ITEM e U-KIT-GESTURE.

## Regras de todos os ecrãs
- **Receita para planear uma página, uma funcionalidade ou um domínio** (22 Dez; vai em todos os pacotes):
  1. **Esqueleto:** procura no `kit.md` o esqueleto (nível 5) que serve; a página é esse esqueleto + dados. Não serve → compõe um esqueleto novo no kit a partir das maiores peças, com tudo de origem: `PathPage` (abre do botão, fecha para ele, caminho, ‹, volta como deixaste), movimento pela porta `UiMotion.Of`, toques pelo `TsTap`, rolar pelo `TsScroll`; só depois o usa a página.
  2. **Peças:** dentro do esqueleto, a maior peça do kit que serve (nível 4 antes de 3, 3 antes de 2); nunca a cópia de uma peça numa página. Falta uma peça → entra no kit primeiro, com a sua folha de opções.
  2b. **Ícones:** uma função mostra o ícone do registo (`TsIcons`, por id de função); falta uma função ou um desenho → entra primeiro no kit; uma página nunca nomeia um desenho (guardas `kit_lint` §15/§16 a partir da U-ICONS-1).
  3. **Aspeto:** só tokens; nenhuma cor, alfa ou tamanho na página; o grupo que só agrupa não pinta. Pormenores por decidir → folha de opções no Unity (só para escolher o default do kit), não valores inventados. Página cliente e demo sem argumentos de aspeto (`__AI_worker.md` §3).
  4. **Mundo:** o que vai à parede ou ao mundo passa pelo contentor no mundo (`PlaceWorldGroup`, `group.Lay`, página do item em `PagePlace.World`).
  4b. **Camadas do mundo** (U-WC2-DEPTH, 24 Dez; um só dono em código: `WorldStackRule`, lida só para ler na 1.2.8 › World layers, sem dados nem definições). O que está no mundo desenha-se pela **distância real à parede** (certa de qualquer ângulo); faixas fixas só onde a profundidade empata ou mente. O ecrã fica sempre por cima do mundo. Uma só porta: `WorldLayers.Seat(coisa, camada)` põe a ordem (e a marca da camada, `WorldLayerTag`, que o censo `WorldLayerCensusTests` lê); `WorldLayers.Root` dá o anfitrião às linhas de ecrã; `WorldLayers.Place` põe a distância. As linhas são a lista com tipo `WorldLayerId` (U-WORLD-LAYERS-1). Um cliente nunca escreve uma ordem nem um desvio ao longo da normal da parede (`WorldStackGuardTests`, `WorldDepthGuardTests` ficam vermelhas); a distância vem de `WorldDepth`; os documentos de ecrã leem `ScreenStack`.

     | Camada (da frente para trás) | Por | Quem desenha | O número que se muda | Definição que a esconde | Parede perdida | Cede o lugar |
     |---|---|---|---|---|---|---|
     | Sobreposições de dev (`Dev overlays`) | ecrã (`ScreenStack.Dev` 10000) | `FrameTimeReadout` | — | — (só dev) | — | — |
     | Avisos do sistema (`System notices`: uma camada do documento das páginas) | ecrã | `TsNotice` / `ArPopHost` | — | — | ficam | — |
     | Páginas, takeovers, folhas (`Pages, takeovers, sheets`) | ecrã (`ScreenStack.Pages` 10) | `AppScreensHost` | — | — | ficam | — |
     | UI de ecrã (`Screen UI`: barra de topo, doca, navegação, barra do item, controlo do tempo, passo do tour, Azu) | ecrã (`ScreenStack.Ui` 1, `Card` 2) | as páginas; `ScreenSeat` nas cenas | — | — | ficam | — |
     | Camada de ecrã do mundo (`World's screen layer`: chevrons, brilho da borda, ajudas de colocar, controlos da peça ✕ escala mover repor, moldura do lugar escolhido, chevron de guia do painel) | ecrã (`ScreenStack.World` −1, `WorldLayer.WorldRoot`) | `WorldLayers.Root`: `PlacingAidsView`, `PieceControlsView`, `ChosenPlaceGuide`, `WallPanelView` | — | `wall.pointers`, `wall.hints`, `wall.minimap` | as ajudas escondem; cantos de procura | — |
     | Setas da peça no mundo (`Piece controls`: as setas de mover H6, `TsMoveArrows`) | faixa (7200) | `PieceGizmoView` (pede `Helpers.Show(Move)`; não desenha) | — | — | escondem | — |
     | Ajudas 3D (`3D helpers`: seta 3D H3 `TsHelperArrow`, boneco H4-D + chevrons no chão `TsHelperFigure`; U-KIT-HELPERS-2) | faixa (7150) | `Helpers` (pedidas por `PlacingAidsView`; demo `HelpersWorldDemo`); sem distância à parede no censo | — | `wall.hints` | escondem | — |
     | Painel na parede (`Wall panel`: On tap, cartão) | faixa (7100) | `WallPanelView` | 1.2.8 › Classes › Wall panel › In front of the wall (10 cm; o On tap para aos 12) | — | congela no vidro | passo 0 (o foco) |
     | Peça segurada (`Held piece`) | faixa (7000…7009) | `WorldPiece` | — | — | congela | — |
     | Peças a flutuar (`Floating pieces`: e mais tarde os agentes e partículas do Wall Life) | profundidade (10 cm em diante) | `WorldPiece` | 1.2.8 › At once › In front by | `wall.life` (Wall Life) | as outras desvanecem, a ativa congela | — |
     | Peça encaixada (`Laid piece (snapped)`: 1 cm, ordena a 5,5 cm, pele da parede) | profundidade* | `WorldPiece` | — | — | desvanece (não a ativa) | — |
     | Marcadores, clusters, etiquetas (`Markers, clusters, labels`: 5 cm numa parede plana; numa sala 3D o ponto dos dados; a linha guia logo abaixo do seu marcador) | profundidade | `MarkerView`, `MarkerClusterView`, `MarkerLeaderLine` | 1.2.8 › Classes › Marker › In front of the wall (5 cm) | `wall.labels` (etiquetas) | desvanecem | passos 2-3 |
     | Linhas (`Lines`) | faixa (−20 / −19) | `WorldLineView` | — | — | desvanecem | fora da escada |
     | Superfície (`Surface (flush on the wall)`: ordem interna fixa mapa < então e agora < hora do dia < repintar < remendo < animação plana < moldura de destaque < See through; reservada) | superfície (−60…−32, passo 4) | `SeeThroughView` (`PictureQuadContent`, U-WC2-6b); a chegar: Wall Life K1/K2, `WallHighlightView` | — | `wall.life` | desvanece | fora da escada |
     | Fantasma (`Ghost (behind the wall)`: parte atrás da parede) | faixa (na malha da peça) | `PictureQuadContent` | — | — | — | — |
     | Foto da parede (`Wall photo (flat wall)`: parede plana) | faixa (−100) | `FlatWallView` | — | `wall.photo` | — | — |
     | 3D opaco (`Opaque 3D`: modelos (U-MD-3D-WORLD), peças com dobradiça a chegar) | opaco (buffer de profundidade) | `Object3DContent` | — | `wall.life` (dobradiças) | desvanece | fora da escada |

     Cada linha nomeia entre plicas a sua linha de `WorldStackRule.Layers`, pela mesma ordem e com o mesmo «Por» (`python tools/doc_check.py` fica vermelho se a tabela e o código divergirem). Guardas rápidas sem Unity: `kit_lint` §18 (ordem escrita fora de `WorldStackRule`), §19 (desvio ao longo da normal da parede fora de `WorldDepth`), §20 (ordem guardada em cenas e prefabs); cada uma com baseline que só encolhe, cada linha com a ronda que a tira.

     Peça a flutuar empurrada para menos de 5 cm vai para baixo dos marcadores. Entre coisas transparentes não há buffer de profundidade; o 3D opaco escreve-o e liga com o 1.º cliente 3D. As linhas reservadas têm um marcador de lugar no ▶ da 1.2.8 › World layers.
  5. **Escolhas do visitante:** chaves declaradas no `<Domínio>Registrations` e lidas pelo `AppSettings`; memória de página não é definição (vai no `PathPage`).
  6. **Editor e dados:** cada escolha do autor tem a sua linha (skill `editor-rows`); dados no esquema de `places/<id>.json` / `app/*.json`.
  7. **Prova:** prints nos 4 looks; as guardas verdes: `kit_lint` (§10 caminho e Back fora do router, §11 controlos crus do Unity, §12 movimento fora da porta, §13 rolar à mão, §14 mundo à mão, §18-20 ordem e profundidade do mundo à mão, §22 divisor, ecrã inteiro ou Back interno de uma página de item fora de `TsItemPage`), `kit_catalog --check` (esqueleto sem `PathPage`), `settings_lint` (chaves, `PlayerPrefs`), `token_lint`, `MotionGateGuardTests`; um ficheiro que a ronda toca sai da baseline (`round_check`). O plano escreve uma linha por passo: «do esqueleto» / «feito aqui» / «n/a + porquê».
- **Cinco níveis:** 1 superfícies · 2 linhas e luz · 3 elementos · 4 componentes · 5 páginas. Só os níveis 1 e 2 têm valores de aspeto; os outros escolhem-nos dentro do kit, nunca uma página cliente ou demo (AT-272; `__AI_worker.md` §3).
- **Dourado** só em três sítios: CTA, Guia e a indicação do caminho para um lugar (AT-217). Exceções escritas: a moldura do escolhido (abaixo), a festa do encaixe (Rim: brilho, luz à volta da peça, onda, faíscas e ✓ dourados, 1,2 s) e o painel do objetivo de jogo (estrelas, raios, CTA dourado) (U-KIT-HELPERS-3).
- **Festas (U-KIT-HELPERS-3):** um só dono, `Helpers.Celebrate(kind, target, owner)` (Snap · Resnap · Goal · Route); formas em `app/helpers.json › celebrate{snap, goal}` (Rim/Seal/Burst/Off; Stars/Medal/Confetti), editáveis na 1.2.7 Celebration com ▶ por forma; peça nova `TsStars` (L3, 0-3); Reduzir movimento = formas paradas; orçamento ≤ 4 draw calls, ≤ 40 partículas, sem flash de ecrã inteiro (`TestEvidence/rounds/U-KIT-HELPERS-3/cost.txt`). O painel do objetivo não é um aviso: fica na linha Screen UI do cliente, na placa do kit (`ComponentPicks.Search`, texto ≥ 5:1 sobre a parede nos 4 looks); toda forma de objetivo (Stars, Medal, Confetti) leva a ação do jogo no CTA, apanha os toques e fecha no CTA ou no ‹ (`Helpers.Back`, primeiro passo do Back da app). Valores de aspeto em `--ts-cmp-celebrate-*`; a medalha usa o par estável `--ts-wall-mark` / `--ts-on-wall-mark`.
- **Acento** (o que está escolhido): azul nos dois claros; marfim `#E2D8C6` no Premium escuro; azul-céu `#93B5EE` no Playful escuro (AT-253).
- **Cores dos grupos** (About, Media, Stories…) têm uma só casa, no tema; iguais na barra, no balão e nos botões (AT-269).
- **Cores de categoria** (21 Dez): uma paleta global de 8 cores com a maior distância de cor entre elas, para numerar e distinguir coisas (primeiro uso: os pontos da Média); os valores do modo claro valem nos 4 looks; texto sempre branco; cada cor o mais clara e suave que o contraste do texto deixa. Casa: nível 1 do tema (`--ts-surf-category-1..8`, valores em `valores.md`); escolhida a paleta B (21 Dez). O número é a identidade (para daltónicos a cor só ajuda). Disco com aro branco nos 4 looks.
- **Moldura do escolhido** (21 Dez): os cantos dourados suaves da maqueta são a moldura universal do que está escolhido numa imagem, foto ou 3D (4.º uso do dourado). Na parede (`WallHighlightView`) usa os seus traços: `--ts-cmp-show-frame-wall-stroke` 5 pt, `-wall-under` 1,5 pt, `-wall-glow-width` 14 pt (o ecrã fica nos 3 / 1 / 7); a respiração na parede nunca desce abaixo de `--ts-cmp-show-frame-wall-breath-low` 0,85 (cantos dourados firmes, H13) (U-KIT-HELPERS-5).
- **Moldura das peças no mundo** (U-WC2-7, frame A): foto e vídeo levam aro de vidro de cantos redondos (`--ts-cmp-piece-frame-rim` 3 pt, raio `--ts-radius-s`), linha escura por fora (`-under` 0,75 pt), o contorno do kit e a sombra `--ts-shadow-raised`, com uma luz fraca a correr sobre o aro e a linha, com halo (`--ts-cmp-piece-frame-run-alpha`, `-halo` 2 aros, uma volta em `--ts-duration-piece-frame-lap` 12 s, cada peça na sua fase); a escolhida: aro dourado (`-rim-gold` 0,85), contorno CTA, brilho dourado e luz dourada de cabeça branca (`-run-alpha-chosen` 0,9, `-lap-chosen` 6 s); 3D sem moldura; as tintas do Premium claro nos 4 looks (`ShowFrameRule.Piece`); Reduzir movimento = luz parada. Desenho: `PieceFrameView` (contentor), na malha da peça.
- **Luz suave** (U-KIT-HELPERS-5): o brilho da borda (elipse ou contorno), os raios do objetivo e os brilhos do vidro são uma só malha com alfa por vértice (`SoftFill`): sem bandas; a elipse fica centrada na corrida, a corrida colada à borda da área da câmara; a luz é o dourado da corrida (`--ts-cmp-edge-glow-light` → `--ts-wall-mark`, pico 0,5), a corrida do Toward nunca abaixo de `--ts-cmp-helper-toward-low` 0,85 (≥ 3:1 sobre a parede), o contorno (Rim) numa faixa por dentro da área (`--ts-cmp-edge-rim-spread`); raios a 0,4.
- **Playful** tem o mesmo vidro e relevo do Premium, com linha à mão a pincel fino em todos os elementos (AT-275). Playful escuro é azul-marinho, nunca roxo.
- **Azu** é sempre o explorador 3D, também onde um print mostra o azulejo antigo (AT-262).
- **Texto** a 5:1 ou mais contra o seu próprio fundo, botões, ícones e formas a 3:1, nos 4 looks e nas duas paredes de teste: normal e interior escuro (AT-264, KIT-FIX).
- **Uma peça por função.** Variante sem uso sai (AT-261).
- **Combinação repetida = peça do kit** (21 Dez): peças do kit combinadas da mesma maneira em 2 sítios ou mais (ex.: o ponto escolhido = número + moldura + número ao lado, na foto, 3D e 360) passam a ser uma peça do nível 4, com a regra de posição no kit; o domínio só a chama.
- **Texto que não cabe num botão** (22 Dez): perde partes inteiras, da menos importante para a mais importante (ex.: «All · N · 1755 ⌃» → «All · N ⌃» → «All ⌃»); nunca corta uma palavra nem sai do ecrã. Regra do kit, para todos os botões com resumo.
- **Ponto escolhido: moldura por omissão, o cliente pode pedir a sua** (22 Dez; argumento decidido por ele, a exceção que a regra do aspeto permite, `__AI_worker.md` §3): `TsPointLayer` mostra a moldura dourada por omissão; o cliente passa uma opção (sem moldura) e recebe o ponto escolhido para o realçar ele mesmo. No 3D o realce é pintar a sub-parte do modelo com uma cor suave e transparente, que vem de um token do kit (nunca um valor do domínio). Uma só opção na peça e um só token; a peça nunca sabe o que é um modelo 3D.
- **Esqueleto novo de página** (22 Dez): compõe um `PathPage` (U-KIT-PAGE). Abre a partir do botão que o abriu, fecha para ele, e o caminho, o ‹ e o regresso «como deixaste» vêm de graça; a página cliente só junta o seu estado próprio (`Capture`/`Restore`). O `PageView` já o faz por omissão. Guarda: `kit_lint` §10. O caminho em si (cabeça, lista, router) é do domínio Nav bar (`navbar/_navbar.md` §3).
- **Peça nova do kit** (22 Dez): se mexe, pergunta à porta única `UiMotion.Of(elemento, tipo)` (nunca um «reduzir movimento» seu); se se toca, responde pelo `TsPressable`/`TsTap` (pressão + som + vibração); se rola sozinha, usa `TsScroll.GlideTo`. A guarda `MotionGateGuardTests` fica vermelha se não. A página cliente não faz nada disto: vem com as peças.
- **Página nova ou esqueleto novo:** segue a skill `page-build` (esqueleto do kit primeiro, maiores peças, movimento/som/vibração do kit, caminho e estado pelo router, settings, Editor, dados, prints).
- **Desfazer / refazer** (21 Dez): só onde se edita: no runtime, as páginas que criam (Compose e afins), com um padrão partilhado do kit; no Editor offline, o do Editor (`DocumentHistory`). Nunca nas páginas de ver.
- Código das peças: `Framework/Services/Runtime/Ui/Components/`. Valores: `Theme.default.asset`. O Editor passa a 1.2.1 a 1.2.10 pela ordem dos níveis (AT-270); os números aqui já são os novos.

## Construído (rondas fechadas; o pormenor e o porquê no apêndice de `arquivo/decisions.md`)
- **Movimento, toque, gestos:** U-KIT-MOTION-1 (30ab7b7, porta `UiMotion.Of`) · U-KIT-HAPTIC · U-KIT-GESTURE + GESTURE-2 (porta `Gesture`, `GestureRule`, kit_lint §25).
- **Páginas:** U-KIT-PAGE A+B (de78b57, `PathPage`) · U-KIT-SKEL · U-KIT-ITEM (`TsItemPage` L5, kit_lint §22).
- **Barra de topo e doca:** U-KIT-TOPBAR (f3c432d) · U-TOPBAR-AUDIT + PRINTS · U-KIT-TOPBAR-C (80d9820) · U-KIT-TOPBAR-D (2ad7e8a; valores no §4) · U-KIT-DOCKHEAD (doca = `TsTopBar` InPanel sem título; ‹ fecha os filtros primeiro) · U-KIT-DOCK-ROOM.
- **Cartão no kit:** U-CL-CARD-2 (cabeça Peek/Half/Full/‹/menu = `TsTopBar`, kit_lint §24) · U-CL-CARD-SHEET (o cartão é um `TsSheet` forma «paragens») · U-CL-CARD-MOTION (‹ pela folha do kit + `PathPage.BackLast`; «Reduzir movimento» só do `UiMotion`).
- **Ícones:** U-ICONS-PLAN, -1 (95f3a7e, registo `TsIcons`, kit_lint §15/§16), -2 (traço Premium 1,5, escolhido por ele 24 Dez), -PLAYFUL e -PLAYFUL-B (duotom por família, `IconColourRule`), -PRINTS, -DEMO e -CARD (28 Dez).
- **Separadores:** U-KIT-SEP + SEP-1 (a931153: `TsDivider`, 5 formas, sem limite de níveis; Editor 1.2.3).
- **Helpers:** U-KIT-HELPERS-1..5 (`Helpers.Show`/`Celebrate`, `TsShowFrame`, `TsStars`, `SoftFill`).
- **Guardas e saúde:** U-KIT-GUARD2 (22 Dez, d78343f: baseline só encolhe, «Baseline: kept») · U-GLOBALS-S (fea5313, 878e60b) · U-NAV-LIST · U-VEIL-GLASS (véu em vidro) · U-HEALTH (7aa9cba) · U-TEST-SPEED (a229cc2) · U-WORLD-LAYERS-1 (06cb5ba: regra 4b).
- **Um só aspeto:** U-KIT-REAL-VS-DEMO (6d29392: defaults por peça escolhidos por ele, abaixo) · U-KIT-DEMO-SHEET (c90fc3b) · U-KIT-USE-AUDIT (0ac27d4, `kit_use_audit.md`) · U-KIT-ONE-LOOK + ONE-LOOK-CLIENTS (29 Dez: a barra do cartão em berço, `CardNavBarSettings.indicator` apagado; regra de uma mascote no botão do Guia, `GuideButtonRule`; kit_lint §27) · U-KIT-LAYERS W1-W4 (1f634db; a corrida final PlayMode passou para a LAYERS-2) · U-KIT-GLASS-SEEN parada a 29 Dez (A construída: vidro pela passagem gamma; o teste do vidro visto corre na LAYERS-2).
- <b style="color:#1d4ed8">Decidido (29 Dez, U-KIT-REAL-VS-DEMO):</b> barra principal = a da app (Explore = binóculos); pesquisa = o campo da app (micro + filtros dentro), só no ecrã da parede, nunca numa página de lugar; barra do cartão = a da demo (disco que sobe + barra que afunda, NB-101), a pílula só na folha de opções; barra de topo = a da demo; doca = a da demo (papel tb3), o painel do Guia em casa usa a doca do kit; avisos no tom inverso; galeria = a da demo; página Explore = a da demo (esqueleto Lista); painel da RA = `TsPanel` + `TsListRow`; papel do cartão pela folha do papel da GLASS-SEEN (opaco · 0,97 · dc-13).
- <b style="color:#1d4ed8">Decidido (29 Dez):</b> vidro único `--ts-surf-glass-a` 0,74 · 0,69 · 0,64 · 0,75 (PL · PD · PlL · PlD); um só efeito elevado ou afundado por papel; as outras faces só CTA, véu e média.
- **Pontas abertas das rondas fechadas:** cada uma com dono no apêndice (linhas U-KIT-ITEM, U-ICONS-DEMO, U-ICONS-2, U-GLOBALS-S, U-TOPBAR-AUDIT) e em `_todo.md`; por provar no aparelho: ícones ≤ 16 px, sol forte, som e vibração, custo das festas.

## 1. Superfícies
![agora](screens/superficies.jpg)

- **Fica:** três profundidades: elevado, plano, afundado. Um só vidro (ONE GLASS, 21 Dec): todas as faces (barras, pesquisa, painéis, placas, poços, discos, fichas) são `--ts-surf-glass-tint` a `--ts-surf-glass-a`, sem desfoque (29 Dez: custo no telemóvel). Valores decididos 29 Dez: 0,74 · 0,69 · 0,64 · 0,75; barras e painéis sobre conteúdo +0,25 (30 Dez, c). O passo e a profundidade mudam só a luz, o aro e a sombra, nunca a opacidade (AT-265). As maquetas não decidem a transparência.
- **Botões sem etiqueta** (21 Dez): por omissão nenhum botão mostra etiqueta, em todo o lado; uma página só a mostra pedindo-a pelo nome, para um caso essencial, e essas exceções ficam no catálogo do kit (U-KIT-CLEAN linha 9).
- **Cor por papel no Playful** (21 Dez): os balões do On Tap e os botões da barra do cartão voltam a ter a cor do seu papel (Guia, About, Media, Save) (confirmado na página, 21 Dez); exceção aprovada ao vidro único. Perdeu-se em KIT-U3 (19 Dez); corrige-se no kit (`ButtonStates.Paint`), com folha.
- **Contentor que só arruma** (21 Dez): não pinta face nenhuma (transparência total); só as superfícies pintam o vidro, para não somar opacidade.
- **Vidro opaco:** `--ts-surf-glass-solid` só nos usos listados aqui: o fundo «sólido» do palco de média (`.ts-media-stage--solid`, kit, MD-252) (o escolhido num poço passa a face cheia do acento, opção 3 de 30 Dez). (A faixa sólida dos filtros da barra de topo saiu na U-KIT-TOPBAR-C, 24 Dez: os filtros ficam sobre o mesmo degradê da barra.)
- **Comporta-se:** uma face dentro de outra sobe um passo: n1 sobre a parede, n2 sobre n1, n3 dentro de um afundado. Há mais dois tons: CTA (Guia) e invertido (aviso).
- **Peças:** `TsSurface` (profundidade · tom · passo), `TsVolume`.
- **Código:** `1_Surfaces/`
- **Editor:** 1.2.2 Superfícies
- **Dados:** tema, nomes `--ts-surf-*`
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `SurfaceRuleTests` (a criar), `ThemeTokenGuard`

![looks](screens/superficies-looks.jpg)

### Notas

## 2. Linhas e luz
![agora](screens/linhas.jpg)

- **Fica:** contorno com luz em cima e sombra em baixo, em todos os looks (AT-274); linha de luz que esvanece nos cantos. No Playful, pincel fino, suave e irregular, com pontas afiladas.
- **Comporta-se:** normal 1,5 px · fino 1 px · escolhido 2,5 px · CTA 2 px. O halo só existe no CTA e no estado do aviso.
- **Peças:** `TsRoughFrame`, `HandPenRule`, `TsGlint`, `TsHalo`.
- **Código:** `2_Lines/`
- **Editor:** 1.2.3 Linhas e luz
- **Dados:** tema, nomes `--ts-line-*`, `--ts-hand-*`, `--ts-glint-*`, `--ts-halo-*`
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `HandPenRuleTests`, `GlintRuleTests`

![looks](screens/linhas-looks.jpg)

![pincel a 2x](screens/pincel.jpg)

### Notas

## 3. Elementos
![agora](screens/elementos.jpg)

- **Fica:** discos, botões, fichas, campo, segmentado, teclas e pontos. Escolhido num disco = anel e ícone no acento; num botão ou ponto = face cheia do acento.
- **Comporta-se:** o disco leve é um estado, sem contorno e com ícone mais grosso (AT-266). O chevron tem a cor da linha de onde abre: acento, ou dourado com disco transparente (AT-277).
- **Peças:** `TsIconButton`, `TsButton`, `TsChip`, `TsField`, `TsSegmented`, `TsPeriodKey`, `TsAvatarButton`.
- **Código:** `3_Elements/`
- **Editor:** 1.2.4 Elementos
- **Dados:** escolhas, nunca valores
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `ButtonStateRuleTests` (a criar)

![looks](screens/elementos-looks.jpg)

### Notas

## 4. Barra de topo
![agora](screens/barra-topo.jpg)

- **Fica:** toda a largura do ecrã, sem cápsula: o degradê do topo da página, do máximo `--ts-surf-top-max` (0,93 claro · 0,94 escuro) a 0, plano até ao ponto automático (meio do elemento mais baixo da barra), sem desfoque (U-KIT-TOPBAR-D).
- **Comporta-se:** ✕ à esquerda, título, até 3 botões à direita; botões e título assentam no degradê. O caminho por baixo do título é do doc da Nav bar, §3.
- **Peças:** `TsTopBar`, `TsFade`, `TsIconButton`.
- **Código:** `4_Components/Page/`
- **Editor:** 1.2.5 Componentes · 1.2.2 › Barra de topo
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `TopBarPrintsTests`

![looks](screens/barra-topo-looks.jpg)

### Notas

## 5. Comandos em dois andares
![agora](screens/comandos.jpg)

- **Fica:** em cima os comandos próprios do item, num afundado; em baixo os comuns. Sem linha a dividir; 132 px de altura ao todo (AT-276).
- **Comporta-se:** sem palavras por baixo dos ícones, por omissão (AT-226). O que não se aplica esconde-se.
- **Peças:** `TsCommandRows`, `TsIconButton`, `TsTransport`.
- **Código:** `4_Components/Page/`
- **Editor:** 1.2.5 Componentes
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `CommandRowsLayoutTests` (a criar)

![looks](screens/comandos-looks.jpg)

### Notas

## 6. Sub-row
![agora](screens/sub-row.jpg)

- **Fica:** linha em cima na cor do acento, que esvanece nas pontas; chevron num disco leve, da mesma cor; períodos num afundado.
- **Comporta-se:** um período com mais datas abre uma segunda linha, com o chevron por baixo da tecla escolhida (AT-255).
- **Peças:** `SubRowView`, `TsTimeline`, `TsIconButton`.
- **Código:** `4_Components/Nav/`, `4_Components/Timeline/`
- **Editor:** 1.2.5 Componentes
- **Dados:** períodos do domínio Tempo
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `TimelineGalleryTests`

![looks](screens/sub-row-looks.jpg)

### Notas

## 7. Avisos do sistema
![agora](screens/alertas.jpg)

- **Fica:** placa no tom contrário ao modo (sólida aqui, vidro no `valores.md`: aberto, ronda «Por decidir com prints»); a cor do estado só no disco e no halo de baixo (AT-268). Nunca dourado.
- **Comporta-se:** entra por baixo da pesquisa. Só fechar, uma ação ou duas ações.
- **Peças:** `TsNotice`, `TsStatusDot`.
- **Código:** `4_Components/`
- **Editor:** 1.2.5 Componentes
- **Dados:** textos dos avisos da app
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `SystemNoticeDockSceneTests`

![looks](screens/alertas-looks.jpg)

### Notas
> PERGUNTA: o aviso final só mostra um «OK». Na V12, com duas ações, «Try again» era verde e «Download» preto. Recomendo a mesma face neutra nos dois, para a cor ficar só no estado.

## 8. Controlos
![agora](screens/controlos.jpg)

- **Fica:** segmentado e deslizador dentro de um poço afundado; trilho do deslizador sempre visível; interruptor com o acento quando ligado (AT-249). Print da V12.
- **Comporta-se:** no segmentado, a escolha é uma peça levantada no Premium e a face do acento com ✓ no Playful. Palavra que não cabe passa a lista de linhas.
- **Peças:** `TsSegmented`, `TsSwitch`, `TsSlider`, `TsButton`, `TsChip`, `TsListRow`.
- **Código:** `3_Elements/`
- **Editor:** 1.2.4 Elementos
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks; `KitV12GalleryTests`, `ButtonStatesSceneTests`

![looks](screens/controlos-looks.jpg)

### Notas

## 9. CTA e Guia aceso
![agora](screens/cta.jpg)

- **Fica:** print da V11, com o Azu antigo. Premium = aro dourado com brilho quente e curto. Playful = linha à mão forte com brilho dourado e os três riscos, sem aro (AT-247).
- **Comporta-se:** CTA + Selecionado = face do acento com a luz do CTA. O texto a dourado no claro usa a tinta `#7A5A1E`, para se ler.
- **Peças:** `TsAvatarButton`, `TsButton`, `TsHalo`, `TsNavBar`.
- **Código:** `3_Elements/`, `2_Lines/`
- **Editor:** 1.2.3 · 1.2.4
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks; `ButtonStatesSceneTests`, `GuideV11GalleryTests`

![looks](screens/cta-looks.jpg)

### Notas

## 10. Painel do Guia
![agora](screens/guia.jpg)

- **Fica:** print da V11, com o Azu antigo. Chão em nuvem suave, branco para dourado, a mexer devagar; sem grão, sem fitas, sem linhas; um cometa corre no bordo (AT-245/247).
- **Comporta-se:** em repouso mostra o convite, «TRY ASKING», perguntas e o campo. Com Reduzir movimento, a nuvem e o cometa param.
- **Peças:** `TsSurface` no tom CTA, `TsLight`, `TsComet`, `TsAvatarButton`, `TsField`.
- **Código:** `1_Surfaces/Light/`, `Ui/Effects/Comet/`
- **Editor:** 1.2.5 › Painel do Guia
- **Dados:** perguntas do lugar
- **Prova:** print ao lado deste nos 4 looks; `LivePanelViewTests`, `GuideV11GalleryTests`

![looks](screens/guia-looks.jpg)

### Notas

## 11. Conversa com o Guia
![agora](screens/conversa.jpg)

- **Fica:** print da V11, com o Azu antigo. Mensagens lisas, sem contorno: a do visitante no acento, a do Azu um tom ao lado; a frase a ser lida acesa a dourado (DC-288, AT-247).
- **Comporta-se:** a cabeça diz «Answering you…» com pausa; uma pergunta já feita não volta como sugestão (DC-313).
- **Peças:** `TsBubble`, `TsReadAlong`, `TsChip`, `TsField`.
- **Código:** `4_Components/Talk/`, `3_Elements/Type/`
- **Editor:** 1.2.5 · 7.1
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks; `GuideV11GalleryTests`

![looks](screens/conversa-looks.jpg)

### Notas

## 12. Cartões de escolha
![agora](screens/escolhas.jpg)

- **Fica:** print da V12, com o Azu antigo. Cartão escolhido = contorno no acento e ✓ no canto; o resto fica neutro. Um só botão cheio, em baixo.
- **Comporta-se:** tocar escolhe sem sair do ecrã; «Let's go» avança.
- **Peças:** `TsChoice`, `TsSegmented`, `TsButton`, `TsDots`.
- **Código:** `4_Components/Talk/`
- **Editor:** 1.2.5
- **Dados:** `VisitorProfile`
- **Prova:** print ao lado deste nos 4 looks; `KitV12GalleryTests`

![looks](screens/escolhas-looks.jpg)

### Notas

## 13. Mini do Guia
![agora](screens/mini.jpg)

- **Fica:** vidro no tom CTA, com contorno dourado; cara do Azu, o que está a mostrar e um botão.
- **Comporta-se:** ⌃ abre a conversa. O que o Mini diz e quando aparece é do domínio Guia.
- **Peças:** `TsMini`, `TsAvatarButton`.
- **Código:** `4_Components/Mini/`
- **Editor:** 1.2.5 Componentes
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks e nas 2 paredes; `MiniSceneTests`

![looks](screens/mini-looks.jpg)

### Notas

## 14. Transferências
![agora](screens/transferencias.jpg)

- **Fica:** print da V12. Uma placa com nome, tamanho, estado e uma ação; progresso dentro de um poço.
- **Comporta-se:** a mesma placa muda de estado: por transferir, à espera de Wi-Fi, a transferir, em pausa, pronta.
- **Peças:** `TsSurface`, `TsProgress`, `TsButton`.
- **Código:** `3_Elements/Messages/`
- **Editor:** 1.2.4 · 1.2.5
- **Dados:** pacote da visita
- **Prova:** print ao lado deste nos 4 looks; `PackPanelSceneTests`

![looks](screens/transferencias-looks.jpg)

### Notas

## 15. Balão do On tap (Playful)
![agora](screens/balao.jpg)

- **Fica:** print da V12; as cores dos quatro botões passam às dos grupos (AT-269). O balão guarda a cor da categoria; nome numa fita; fitas dos botões claras no claro e escuras no escuro; tudo com linha à mão (AT-250/251).
- **Comporta-se:** só o aspeto é decidido aqui. Que botões aparecem, e por que ordem, é do domínio On tap.
- **Peças:** `FullBalloonView`, `novo:TsPointer`.
- **Código:** `4_Components/Balloon/`
- **Editor:** 1.2.5 › Balão
- **Dados:** cor da categoria do lugar
- **Prova:** print ao lado deste nos 2 looks Playful; `FullBalloonSceneTests`

![looks](screens/balao-looks.jpg)

### Notas

## 16. Peças pequenas
![agora](screens/pecas.jpg)

- **Fica:** print da V12, com o Azu antigo. 1 balão pequeno · 2 seta de bordo para um lugar fora do ecrã · 3 ícones Animate · 4 texto que abre («Read the whole story») · 5 arco da mão que ensina o gesto · 6 moldura de «é aqui» · 7 Mini do Guia (o atual é o §13).
- **Comporta-se:** a seta de bordo é dourada porque indica caminho. A moldura é dourada quando é o Guia a mostrar; quando é o visitante que toca, usa a cor do ponto (MD-667).
- **Peças:** `EdgeIndicatorView`, `TsAnimatedIcon`, `TsOpenRow`, `TsDemoArc`, `TsShowFrame`, `TsMini`.
- **Código:** `4_Components/`, `3_Elements/Icons/`
- **Editor:** 1.2.5 Componentes
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks; `KitV12GalleryTests`, `ShowFrameSceneTests`

![looks](screens/pecas-looks.jpg)

### Notas

- 🔵 **Véu do gravador de voz:** sobe para ~0.94 no token do véu (`--ts-veil-glass`), o painel fica como está (ele, 30 Dez: «o mais simples»). → U-ONE-SURFACE.
