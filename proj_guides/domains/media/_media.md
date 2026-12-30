# Média · plano do domínio (v2, 30 Dez)
A galeria de um lugar, a página de cada item (7 tipos) e as suas versões na parede. Domínio aberto: A (galeria) fechado, B (item) e C (parede) quase, D (Animate) por fazer, E (entradas) em parte.

**Como ler.** Secções = rondas, pela ordem. Em cada ronda, por funcionalidade: título · 2-4 linhas · prints (maqueta `screens/`, Unity 4 looks `unity/md-NN.jpg`: Premium claro/escuro, Playful claro/escuro; correspondência em `unity/README.md`) · a decisão logo por baixo. 🔵 decidido por ele (id, data) · 🔴 aberto · 🟢 recomendação (tomada até ele dizer outra coisa). As provas Unity (funcionalidade · ✓/~/✗ · teste ou print · id) e as linhas Peças/Código/Editor/Dados/Settings de cada ecrã estão no **Apêndice A** (§101-§126 = os §1-§26 antigos; `python tools/feature_check.py media 101-105` = galeria). Histórico no **Apêndice B**.

**Um só doc da Média.** Os docs velhos (`arquivo/`) já não guardam nada em vigor. **Cartão ↔ Média** (o que o cartão mostra da Média, como abre, rondas U-CARD-*) vive em `../detail-card/_detail-card.md`; aqui só se aponta. Os números 1.2.x do Editor já são os da tab App (AT-270).

**Como corrigir:** escreve em `### Notas` da secção, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`, e cola o print por baixo. Sem nota = fica como está.

## 0. O fluxo do visitante
1. No cartão, About: o bloco **Best of** (1 grande + 2) logo a seguir aos Quick Facts → toca num mosaico → **página do item**; toca no resto do bloco, em «Explore all» ou no botão **Media** da barra → **galeria** (§1).
2. Galeria: Grid ‖ Timeline, «All · N» abre os **filtros** (tipo, período, ordem); pinça 1-6 colunas → toca num mosaico → item com a lista filtrada; ‹ volta com o filtro.
3. Página do item: palco + comandos + painel de texto + barra de itens; desliza para o seguinte; pontos numerados abrem a sua entrada; **Full** expande; **On the wall** põe a peça na parede (foto, vídeo, então-e-agora, animação, 3D; 360 e áudio ficam no ecrã).
4. Sai com som → **Mini**; toca → volta ao mesmo ponto. O Guia pode abrir a mesma página com cantos dourados (`d:`).
5. Com «Wall»: a galeria abre na **doca** sobre a parede e imprime as peças; tocar numa peça abre o seu item nela; ‹ deixa o item, depois a parede.

## Estado por tipo (29 Dez, revisão geral)
| Tipo | Ecrã | Parede | Falta (ronda) |
|---|---|---|---|
| Foto | ✓ | ✓ encaixa/flutua, See through | pontos na peça e etiqueta do sítio, md-31 (§8) |
| Vídeo | ~ | ~ barra + legenda ✓ | fila de capítulos nos vídeos vindos do cartão (§5); tamanho da peça (§8); Continuar / capa / «começa em» (§7) |
| Áudio | ✓ (29 Dez) | fica no ecrã | capa do Mini sem poster, `MediaService.Holding` nunca limpo, duração/capítulos na linha (§5) |
| 3D | ~ (print 21 Dez) | ✓ | modelo leve < 8 MB para a lâmpada (§8); retomar a visita (§7) |
| 360 | ~ (print 21 Dez) | fica no ecrã | «Plan» + planta do autor, retomar (§7) |
| Então e agora | ✓ (print 21 Dez) | ? código aceita, sem print | print na parede (§8) |
| Animação | ~ lista toca, imagem parada | ✗ | luzes, cor da família, página Animate, parede a tocar, dados (§9) |

## Rondas
| § | Ronda | Faz | Estado |
|---|---|---|---|
| 1 | U-MD-A-BUILD (bloco A) | galeria, filtros, linha do tempo, doca, fita | ✓ 9d91bff (22 Dez) |
| 2 | U-MD-B1 + B1-FIX (bloco B) | bloco do item, os 7 tipos, pontos | ✓ de3aed0 (21 Dez) |
| 3 | U-KIT-ITEM (tab App) | esqueleto `TsItemPage`; a Média cliente fina | ✓ (25 Dez) |
| 4 | U-MD10 · U-MD11 · U-MD-3D-WORLD · U-MD-FULL-FIX · U-KIT-FIX-E · U-WC2-6b (bloco C) | item, galeria e 3D na parede pelo contentor; Full e See through | ✓ (26 Dez) |
| 5 | **U-MD-TIDY** (S/M) | títulos, nomes, capítulos, mosaico em branco, desvanecer, etiquetas, Mini; reprint dos 7 tipos | 🔴 a seguir (sem ficheiro de ronda) |
| 6 | U-MD-ANIMATE-COLOR (S) | família `animate` tijolo, não magenta | 🔴 por fazer |
| 7 | U-MD-B2 (M) | escolhas lembradas, «Continue?», capa, começa em, planta do 360, regiões no tempo | 🔴 depois das Definições (U-SET1 ✓ 45a3202; U-SET2/U-SET3 por fazer) e da maqueta da planta |
| 8 | Fecho do bloco C | prints que faltam na parede, tamanho da peça, pontos na peça, verbo vazio | 🔴 |
| 9 | Bloco D · Animate | página Animate, parede a tocar, luzes, dados | 🔴 depois da U-MD-TIDY, com Marcadores/regiões/Vida da parede |
| 10 | Bloco E · entradas e Guia | §20 pílula (S), leitura sozinha (M); §22, 23, 25 ✓ | 🔴 em parte |
| 11 | Parede inteira | §26 | 🔴 no fim do domínio |
| 12 | Cartão ↔ Média | U-CARD-PAGES, U-CARD-AR-3D, U-CARD-TIDY | → `_detail-card.md` |
| 13 | Pedidas pela Vida da parede | **U-MD-RECORD-2** (L, antes de 20 Jan: campos `still, fallback, make, evidence, review, tier`, tipos novos, `world.blend`, verificações) · **U-MD-THENNOW-WALL** (S, print do então-e-agora ON) · **U-MD-360-THENNOW** (S, depois de 20 Jan) | → `wall-life/_wall-life.md` rondas 4, 9 e «Depois» |

Auditorias só de leitura feitas: C (`TestEvidence/rounds/U-MD-C-AUDIT/gaps.md`, 7 perguntas), D (`U-MD-D-AUDIT/gaps.md`, G-D1-D7), E (`U-MD-E-AUDIT/gaps.md`, G-E1-E6).

## 1. Ronda U-MD-A-BUILD · Galeria · ✓ construída
**Construído (9d91bff, 22 Dez; folha `TestEvidence/rounds/U-MD-A-BUILD/blockA_sheet.jpg`):** a galeria no esqueleto `TsScrollPage`, filtros num só painel, linha do tempo por períodos com faixa «Undated», doca sobre a parede e fita; vídeo alto e áudio em linha; sem data no fim; `feature_check.py` (63 ✓ · 2 n/a). Provas: Apêndice A §101-§105.

### 1.1 Galeria no cartão
Grade de mosaicos com sobrelinha «MEDIA», Grid ‖ Timeline em palavras e um só botão de filtro; a 1.ª peça grande; vídeo alto (2 filas com 2 quadrados ao lado); 3D e 360 em fundo bege; áudio em linha larga. Pinça 1-6 colunas; a linha do filtro fica presa ao descer; até 3 vídeos/animações à vista tocam em ciclo sem som. Sem itens: `TsEmptyState` com o desenho do azulejo.
- Prints: `screens/md-01-gallery-s.jpg` | `unity/md-01.jpg`, `unity/md-01b.jpg` (a linha do áudio).
- 🔵 21 Dez: vídeo alto e áudio no print final dos 4 looks (M3, feito).
- 🔵 22 Dez (confirma MD-681/141/244): o mosaico grande é o 1.º item com estrela (Editor 5.1 › Highlight ☆), de qualquer tipo; sem estrela, o 1.º da lista. O Best of do cartão lê **a mesma regra** (`MediaHighlightsRule`), 1 grande + 2: uma regra, duas vistas (§10.6).
- 🔵 MD-638/677: vive dentro do cartão com ⌄, sem caminho. **Muda com 🔵 30 Dez:** a galeria passa à camada de páginas da app, no caminho (U-CARD-PAGES, `_detail-card.md`).
- 🟢 (29 Dez, tomada, U-MD10/3D-WORLD): 360 e áudio ficam no ecrã; foto, vídeo, então-e-agora, animação e 3D vão à parede. O 360 na parede = a peça janela de 🔵 MD-216 (`_world-container.md` l.241) só com a U-WL-PORTAL-1, depois de 20 Jan (`wall-life/_wall-life.md` C1); até lá fica no ecrã. `TestEvidence/review_29dez/img/media-12.jpg`, `media-14.jpg`.

### 1.2 Painel de filtros
Um só painel no vidro único, com a linha de cima como cabeça («All · 12»); tipos em fila (All · 3D · 360° · Animations · Then & Now · Photos · Videos · Audio, MD-683); períodos como teclas elevadas com pontos e a 2.ª linha por baixo da tecla escolhida; ordem ⇅ Story → Oldest → Newest (MD-639). Tocar num período filtra e move o relógio da parede; outra vez = All. Fechado, a barra fica nua.
- Prints: `screens/filtros.jpg`, `screens/filtros-looks.jpg` | `unity/md-02.jpg`, `unity/md-02b.jpg` (2.ª linha aberta).
- 🔵 21 Dez: vidro único, sem 2.ª superfície (Q1); 2.ª linha fechada por omissão, com print aberta (Q7); Segmented compacto do Playful sem traço à mão (Q4); sai a linha de acento no topo da 2.ª linha (MD-483).
- 🔵 22 Dez (comentário no `md-02b`): o ponto do período escolhido fica do tamanho de hoje, um só token (Q5); os anos perdem o «c.»; o botão de resumo nunca corta palavras: perde partes inteiras, «All · N · 1755 ⌃» → «All · N ⌃» → «All ⌃» (regra do kit, `_app-tab.md`).
- 🔵 22 Dez: a 320 no Playful as datas ficam a 4 pt umas das outras: aceite.

### 1.3 Linha do tempo
A mesma grelha agrupada por períodos; cada um com `TsPeriodHead` (ano, nome, contagem, fio até ao fim; opção B, AT-226). O período da parede fica aberto no topo, aceso com a face do acento. Rolar escreve o relógio da parede; a faixa final «Undated» nunca o escreve. Sem 3 datados: «Coming soon».
- Prints: `screens/timeline.jpg` | `unity/md-03.jpg`, `unity/md-03b.jpg` (o fim: Undated).
- 🔵 21 Dez: o ano da parede usa a face do acento (Q3). M1 (faixa «Undated») e M2 (fio no `TsPeriodHead`) feitos.
- 🔵 22 Dez (comentário no `md-03`): fica como está no Unity (cada ano = botão do ano, resumo, total, fio); o ano escolhido pode ganhar o CTA dourado (opção); escolher um período rola até esse ano. Com a Grade aberta, escolher um período não muda de vista: a Grade mostra só esse período.
- 🔵 22 Dez: a barra de topo aceita a barra de filtros lá dentro (altura ajusta, degradê acompanha, sai o espaço a mais, linha suave com brilho ao centro): opção do `TsTopBar` (kit), feita na U-KIT-TOPBAR / U-KIT-DOCKHEAD (`TsTopBar.Filters`).
- 🔴 Defeito (29 Dez): a barra de tempo quase não se vê. 🟢 subir o contraste no dono (kit). `TestEvidence/review_29dez/img/media-07.jpg`

### 1.4 Galeria com a parede à vista (doca)
A mesma galeria num painel (doca) sobre a parede, com pontos dourados nos azulejos e nos mosaicos; pega no topo; na cabeça só «Grid ‖ Timeline» e «All · N». Puxar a pega mostra mais; a doca assenta num ímã; 6 pt entre a pega e os botões.
- Prints: `screens/md-02-gallery-wall.jpg` (ainda com «● N» na cabeça: 🔴 a refazer) | `unity/md-04.jpg`.
- 🔵 21 Dez: «● N» só na fita (Q2); a pega vê-se (Q8); sem «Roomy» (Q6).
- 🟢 (29 Dez, tomada, U-MD11): na parede a 1.ª peça ao abrir, mais ao rolar; item aberto põe as outras fantasma; a 2.ª peça no mesmo sítio flutua. `TestEvidence/review_29dez/img/media-13.jpg`

### 1.5 Galeria com o painel baixo (fita)
Com pouca altura a grelha vira uma fita de uma linha, «N media · ● N on the wall» + botão de filtros. 400 pt ou mais: 3 colunas · 280-400: 4 · menos de 280 ou deitado: fita (MD-248/280/700). A pinça do visitante ganha sempre. O botão da fita sobe a doca com os filtros abertos.
- Prints: `screens/md-28-dock-shrink.jpg` | `unity/md-05.jpg`.
- 🔵 21 Dez: nada novo.

### Notas

## 2. Ronda U-MD-B1 (+ B1-FIX) · Página do item e pontos · ✓ construída
**Construído (de3aed0, 21 Dez):** todas as páginas de item num **bloco do item com um só painel de vidro** (palco + comandos, sem painel intermédio, barra do item afundada, botões no vidro normal); pontos com cor por número e efeito de escolhido numa só peça do kit `TsPointLayer` (B1-FIX; foto, 3D e 360 só a chamam); «Make it yours» no fim do painel; testes em falta (arrastar do então-e-agora, nome do capítulo, toque no ponto) e linhas do Editor. Provas: Apêndice A §106-§113. As regiões no tempo (vídeo) passaram para a U-MD-B2 (§7).

### 2.1 Base e aspeto (a forma de todas as páginas de item)
Cabeça · peça na moldura · comandos em dois andares (barra à largura toda do painel) · painel de texto · barra de itens. A mesma página para os 6 tipos de registo (foto, vídeo, áudio, 3D, 360, animação; então-e-agora = foto com a 2.ª imagem, MD-247/475). Passar de item não sai da página; cada item guarda ponto, scroll e tempo (só sessão). Tempos só ao arrastar (MD-586). Sair com som → o Mini.
- Prints: `screens/item-aspeto.jpg`, `screens/item-aspeto-looks.jpg` (ver aqui: palco + uma barra de comandos, sem painel à volta das duas barras; o título grande no painel) | `unity/md-06.jpg` (antes da B1: o painel intermédio que saiu).
- 🔵 21 Dez: caminho a partir do 3.º nível, contando desde Home (Q1); tipo · data só no painel; barra de comandos à largura toda mesmo com 1 botão (Q2); bloco **a1** (folha `b1_options_a`): sem painel à volta dos comandos, andar do item afundado, botões base no vidro; botões sem etiqueta (regra do kit); as escolhas do visitante são do dono global das Definições, a Média só lê e escreve chaves (M1).
- 🔴 Etiquetas nas teclas: 21 Dez «sem etiqueta», mas as maquetas e a U-KIT-ITEM pedem «Animate · 3 / Compose / On the wall / Full». 🟢 etiqueta quando cabe (regra «When they fit» do kit) → §5. `TestEvidence/review_29dez/img/media-03.jpg`, `media-06.jpg`

### 2.2 Vídeo
Linha de capítulos por baixo da imagem; comandos velocidade, ↺10, ▶, ↻10, CC. O nome do capítulo aparece como título do painel; legendas ligadas por omissão.
- Prints: `screens/md-03-item-video.jpg` (ver aqui: «Make it yours» no fim do painel) | `unity/md-07.jpg`.
- 🔵 21 Dez: entre o vídeo e a barra de comandos não há espaço por omissão; só com as etiquetas dos capítulos ligadas (folha `b1_options_a`, a1). M2 (continuar, capa, começa em) → §7.
- 🔴 Defeitos (29 Dez): título cortado; vídeo vindo do cartão sem a fila de capítulos → §5. `TestEvidence/rounds/U-APP-TOUR/tour_media.jpg`, `TestEvidence/review_29dez/img/media-07.jpg`

### 2.3 Áudio
A mesma página do vídeo; a imagem é o efeito de ondas, uma foto, um carrossel ou um vídeo. O botão chama-se «Words»; a frase lida fica acesa e o painel segue-a; tocar numa linha salta lá; Reduzir movimento = efeito parado.
- Prints: `screens/md-04-item-audio.jpg` | `unity/md-08.jpg`.
- 🔵 21 Dez: nada novo. Retomar → §7.

### 2.4 3D
Modelo num palco 4:3 (vidro ver-através ou sólido); «Parts · 4» e «Tour · 4» na linha de cima; «Drag to turn» como botão de vidro. Um dedo roda, dois aproximam, roda do rato faz zoom, toque duplo = vista de entrada; a visita guiada percorre os passos e acaba.
- Prints: `screens/md-05-item-3d.jpg` (ver aqui: título «The Ribeira Palace», «Make it yours» no fim, sem lista aberta) | `unity/md-09.jpg`.
- 🔵 21 Dez: lista dos pontos fechada; tocar num ponto (modelo ou lista) abre a sua secção e seleciona-o (Q5); realce como §2.7.
- 🔴 Defeito (29 Dez): no 3D por partes as etiquetas sobrepõem-se ao ponto 2 → §5. `TestEvidence/rounds/U-APP-TOUR/tour_media_2.jpg`

### 2.5 360°
Janela com a sala, nunca preta; «Turn with the phone»; etiquetas para as salas ao lado; mini-planta em baixo à esquerda com bússola e cone. Arrastar olha, pinça = campo de visão, toque duplo = vista de entrada; «Step in» = ecrã inteiro.
- Prints: `screens/md-06-item-360.jpg` | `unity/md-10.jpg`.
- 🔵 21 Dez: a planta faz-se em duas fatias: botão + estado lembrado (depende de M1), depois dados + planta → §7.

### 2.6 Então e agora
Duas imagens com o ano de cada lado; Slide ‖ Fade; arrastar a pega compara. Um só deslizador serve a página do item e o cartão.
- Prints: `screens/md-07-item-then-now.jpg` (ver aqui: Slide/Fade sem olho; o texto do painel) | `unity/md-11.jpg`.
- 🔵 21 Dez: sem o olho «ver através» (Q3).
- 🔴 Ícone «antes e agora» na barra de itens sai minúsculo (glifo de dados): no kit (U-MD6b parte 2).

### 2.7 Foto, pontos e ligações
Números na imagem iguais aos do texto; o ponto escolhido abre a sua entrada no painel; a ligação nomeia-se pelo nome do ponto, nunca por um id. Foto larga enche a moldura, alta usa a altura toda. Um ponto pode levar a outro item e voltar.
- Prints: `screens/md-16-points-links.jpg` (ver aqui: lista fechada, ponto 2 aberto, ligação «3D · The palace in 3D», moldura no escolhido) | `unity/md-13.jpg`; folhas `b1_options_b`, `b1_palette`, `b1_sheet.jpg`.
- 🔵 21 Dez (folha `b1_options_b`, substitui o modo de realce por item, Q4): **cor por número** (paleta global B, `valores.md`; a mesma no ponto e na lista; número sempre branco; sem linha Colour nem Points look) · **escolhido** (comentário no print de fecho, noite): aro branco sempre; escolhido = 2.ª linha azul por fora + brilho branco por trás, igual nos 4 looks (azul também no Premium escuro); sem a placa do chevron · **ao escolher:** a moldura dourada aparece e o número passa para o lado da moldura · **moldura** sempre a dourada suave do kit, nunca na cor do ponto · **3D:** a parte escolhida pinta-se na cor do ponto, transparente e suave · **lista:** abrir não muda margens; vários abertos, realce só no último tocado.
- 🔴 Editor 5.1 › Points & links (linhas empilhadas, MD-459): por mostrar a ele. Linha «Shown» por fazer (M4).

### 2.8 Animação (na página do item)
A animação toca por cima da mesma imagem; só muda a linha de cima (barra de tempo + «Style»). Tocar em Animate arranca a 1.ª e desliza o painel até «Watch it come alive · N» (MD-139/153).
- Prints: `screens/md-08-item-animation.jpg` | `unity/md-12.jpg` (sem pintor: imagem parada).
- 🔵 22 Dez (confirma MD-139/153/154): o botão Animate **não abre página**: rola até «Watch it come alive», toca a 1.ª e abre a sua linha; é do esqueleto do item (U-KIT-ITEM, §3).
- 🟢 Q6 luzes e Q8 cor da família + pontos no tempo (MD-415/437): ficam no bloco D (§9).

### Notas

## 3. Ronda U-KIT-ITEM · Esqueleto do item (tab App) · ✓ construída
**Construído (25 Dez):** esqueleto `TsItemPage` (L5) com `TsItemPanel`, `TsPlayList`, `TsPointList`, `TsStage`, `TsFloatPlayer`, regras `ItemSplitRule` + `ItemFullRule`; a Média é cliente fina (`FullViewRule` e `MediaPage.uss` saíram); demo na tab App; Editor 1.2.6 «Item page». Altura do painel e scroll por item (`MediaItemState.Item`, um `ItemPageState`); item novo abre em repouso; painel escondido fica escondido de item para item; voltar de um link aberto em Full volta em Full, comandos 2 s.

### 3.1 O comportamento é do esqueleto
- 🔵 22 Dez: ecrã inteiro, paragens do painel e as listas que tocam (Animate) são do **esqueleto do kit**, nunca de cada página.
- 🔵 22 Dez (substitui as 3 paragens de MD-43/71): um só divisor entre o bloco do item e o painel; arrastar muda as duas alturas de forma contínua, o item encaixa sempre por inteiro; bloco do item ≥ ~4 cm (token do kit); 2 ímanes ao largar (base natural do item = repouso; < ~1 cm → esconde, fica o ⌃, que devolve a última altura); gesto rápido para cima = máximo, para baixo = esconde; Reduzir movimento = íman imediato; altura no estado da página (router). **No mundo:** bloco e painel separam-se; o item vive na parede (`world-container/_world-container.md` §16).
- 🔵 22 Dez (ecrã inteiro = estado da mesma página, fora do caminho): guarda e repõe alturas e scroll; sai por ‹ no canto superior direito (sempre à vista), pelo botão Full (ícone de encolher) ou pelo «voltar» do telemóvel (`PathPage.BackInside`, U-KIT-PAGE); arrastar a imagem para baixo **não** sai; com os comandos escondidos tocar mostra-os; o ✕ fecha a página.
- 🔴 Por fazer (→ §5): desvanecer no topo do scroll do painel; etiquetas das teclas (`TsCommandRows`). Telemóvel deitado com painel ao lado: ronda própria (hoje esconde, fica ⌃).

### Notas

## 4. Rondas do bloco C · O item e a galeria na parede · ✓ construídas
**Construído (26 Dez).** Tudo pelo contentor no mundo v2 (`world-container/_world-container.md` §11, §19b); a Média não tem código de mundo. Provas: Apêndice A §114-§117.
- **U-MD10:** a página do item abre na parede com uma chamada, `Item.OpenIn(MediaSettings.PlaceChoice)` (`PagePlace.World`); teclas que não cabem saem inteiras (`TsCommandRows.FitTo`); em foto a peça fica acima da doca com a barra por baixo; «On its tiles» (`PlaceInvite`).
- **U-MD11:** com «Wall» (`media.place`) a galeria abre na doca e imprime pelo esqueleto (`TsScrollPage.PlaceIn` + `Print` → `WorldStage.Print` → `PagePrint`): 1.ª peça ao abrir, mais ao rolar a fita (a linha é a borda esquerda da fita); um redesenho reaproveita a peça do mesmo item; tocar numa peça impressa abre o item nela; ‹ deixa o item, depois a parede; o `_last` da sessão saiu. Vídeo na peça com barra de tempo e legenda (md-13); teclas com nome na cápsula do Full (md-23); o Guia `m:<n>` debaixo de um bloco abre a imagem n; o cartão sobre a parede deixa passar o toque; item aberto → as outras recuam (`WorldLayer.StandAlone`); 2.ª peça Fit num sítio ocupado flutua (`WorldMediaRule.Floated`); depois de um filtro a fila segura as devoluções (`RelistHoldS`); no Full estreito saem as palavras, depois teclas inteiras (Full fica). LivingRoom: m_painting_3/4 flutuam, m_painting_5 Fit. Editor 1.2.8 «The gallery on the wall» ▶ (`GalleryWorldDemo`), 1.2.6 «Scroll page in the world» ▶.
- **U-MD-3D-WORLD:** o 3D vai à parede como uma imagem (`group.Lay`, corpo `Object3DContent`): flutua sobre um anel tracejado (elipse ao pé, tokens `--ts-cmp-model-ring-*`), virado para o visitante até 30° (classe «3D object»), uma volta em `--ts-duration-model-lap` (30 s; Reduzir movimento: parado); com 3 pares de pontos (`world.match`) encaixa, o 4.º mede; tamanho `model.size_m` (0 = unidades em metros), fora do sítio 20-60 % do lado curto; sem moldura; rodar livre (`HandlingLimits.ForModel`); opaco esconde abaixo de meio alfa (Q5); `world.depth` (`WorldDepth.FrontOf`); o Full mostra o modelo mesmo sem cartão (`PoiCardHost.Files`); vídeo na parede: barra no bordo de baixo, legenda numa placa escura acima (`--ts-size-caption-world`); cantos dourados de um 3D encaixado = cantos do sítio (SnapAidRule). LivingRoom: m_lamp_5. Editor 1.2.8 «3D in the world» ▶ (`Object3DWorldDemo`), 5.2 › In the world. «See it here in 3D» do cartão: ver `_detail-card.md` (U-CARD-AR-3D).
- **U-MD-FULL-FIX · U-KIT-FIX-E · U-WC2-6b:** Full em cápsula de vidro, pontos sempre à vista (na borda fora do recorte), linha «Photo · 1662», sem quadrado; ícone escolhido no Playful e ponto inteiro na borda; See through no contentor.

### 4.1 Item na parede
A peça deita-se nos azulejos; cápsula de comandos por baixo; painel de texto em baixo; a mesma ordem de comandos do ecrã (MD-230); a linha do tempo corre no bordo da peça; o 3D flutua sobre um anel.
- Prints: `screens/md-13-item-wall-video.jpg`, `screens/md-27-item-wall-3d.jpg`.
- 🟢 (29 Dez, tomada, U-MD-3D-WORLD): o 3D na parede como acima. `TestEvidence/review_29dez/img/media-14.jpg`
- 🔴 Verbo vazio: o Editor diz «Not in the world», o runtime (`WorldMediaRule`) faz «auto». 🟢 alinhar ao Editor → §8. `TestEvidence/review_29dez/img/mundo-15.jpg`

### 4.2 Ecrã inteiro e See through
Imagem de bordo a bordo, comandos numa cápsula, barra de itens em baixo; os comandos somem ao fim de 2 s, um toque traz. «See through» vira régua no mesmo sítio, começa em 50 % (MD-233): a peça no seu sítio, translúcida sobre a câmara ou a foto da parede; o fundo do Full vem do mundo (MD-321).
- Prints: `screens/md-23-full-see-through.jpg` | `unity/md-15-full.jpg` (comandos à vista, escondidos, See through 50 %).
- 🔵 22 Dez: os pontos ficam sempre à vista, mesmo com os comandos escondidos.

### 4.3 Pousar na parede
Encaixa sozinho com ~10 % da zona à vista (MD-121). Premium: selo dourado que se desenha; Playful: confetes e «Yes!»; Reduzir movimento: brilho parado e «In place». Fora da parede, uma só pergunta: ecrã ou continuar.
- Prints: `screens/md-26-lay-on-wall.jpg`.
- 🔵 22 Dez: §14-17 fazem-se pelo contentor no mundo v2; aqui só o que a Média entrega. O selo e as faíscas dourados do Premium são exceção escrita à regra do dourado (`_app-tab.md`).

### 4.4 Peça ao lado ou parede perdida
A peça fora da vista tem uma seta no bordo com nome e ano. Parede perdida (MD-234, 22 Dez: ganha ao texto velho): ≥ 1 s as peças esvaem-se em 300 ms, ancoradas; ≥ 4 s a pergunta «You're not pointing at the wall.» / «Turn back to the wall and don't miss a thing. Or do you want to see it all on screen?» [See it on screen] [Continue on the wall]; ao reencontrar voltam em 300 ms; nunca salta sozinho para o ecrã.
- Prints: `screens/md-31-wall-lost.jpg`.

### Notas

## 5. Ronda U-MD-TIDY · Arrumar a página do item · 🔴 a seguir
Ordem dele (29 Dez): R8b → **U-MD-TIDY** → marcadores + regiões. Sem ficheiro de ronda ainda. Faz (cada linha com o seu print de origem):
1. Título do item: nunca o id (`m_anim_1`) nem o nome do ficheiro (`castle_then.jpg`, `paco_before_1755.jpg`): frase da legenda, senão o tipo (`_todo.md`, U-CARD-MEDIA-DATA); títulos cortados; caminho «Ribeira Palace › Ribeira Palace». `TestEvidence/rounds/U-APP-TOUR/tour_media.jpg`
2. Nome por língua no registo (como `panorama.name`) e ajuda do 5.1 › Name corrigida (o `HeadlineRule` mostra-o ao visitante).
3. Fila de capítulos do md-03 na página do vídeo (também nos vídeos vindos do cartão; os dados já têm 3).
4. Mosaico em branco na barra de itens; desvanecer no topo do scroll do painel (linha cortada por baixo do ⌄).
5. Etiquetas das teclas (§2.1, 🟢 «When they fit»).
6. 3D por partes: etiquetas sobrepostas ao ponto 2.
7. Mini do som: capa do lugar ou ícone do tipo quando o registo não tem poster; `MediaService.Holding` limpo (modo fila); linha de áudio com «3:11 · 3 chapters» (md-01/md-25).
8. Reprint dos 7 tipos, ecrã e parede, 4 looks (sem prints de 3D, 360 e então-e-agora desde o esqueleto de 25 Dez). `TestEvidence/review_29dez/img/media-09.jpg`, `media-10.jpg`, `media-11.jpg`
- 🟢 Tamanho S/M; dono `MediaItemPage`/`MediaItemPanel` + kit (`TsItemPanel`, `TsCommandRows`).

## 6. Ronda U-MD-ANIMATE-COLOR · Cor da família Animate · 🔴 por fazer (S)
A família `animate` está magenta no Unity; MD-632 decide **tijolo** (contraste ≥ 7:1). Dono `ThemeTableImport`/tema; precisa do token e das 6 variantes por modo (tema, contraste 3:1); amostrar do md-14. (Defeito do estudo Vida da parede, 29 Dez; ronda em `wall-life/study/study.md`.)

## 7. Ronda U-MD-B2 · Lembrar, continuar, capa, planta · 🔴 depois das Definições
Antes precisa da maqueta da planta do 360 (skill `design-study`). Prova no fim: md-07 a md-10, md-13 + print com a planta aberta.

### 7.1 Escolhas do visitante lembradas (M1)
Velocidade, legendas, ecrã ou parede, «Plan» e rodar com o telemóvel voltam como o visitante deixou, entre visitas: chaves `visitor.view.*` do registo único (Definições); a página lê «valor do visitante ?? omissão da app». Colunas da pinça: `MediaState.ColumnsPinned` (fatia `prefs`, MD-654). O filtro nunca se guarda.
- 🔵 MD-651..654, 670. Hoje ✗: `AppMediaHost` só guarda `place.last` na sessão (`AppMediaHost.cs:307-333`).

### 7.2 «Continue / From the start» (M2)
Ao voltar a um vídeo, áudio, animação ou visita 3D/360 deixados a meio: cartão de vidro sobre a média, nada toca até escolher «Continue» (principal) / «From the start» (tonal); só se parou depois de 5 s (ou 5 %) e antes de 95 %; acima de 95 % começa do início; posição por item na fatia `media` (`ts.media.resume.<id>`), limpa por «New visitor»; omissão da app em 1.2.9 › Item page › Ask to continue (Ask · Always go on · Always from the start).
- 🔵 MD-662, 646, 670. Hoje ✗: só `MediaItemState.At` na sessão; sem palavras em `Media.words.json`.

### 7.3 Capa e «Começa em» (M2)
Capa: vídeo/animação = um momento (omissão 0:05) ou uma imagem; 3D/360 = a vista de entrada ou uma imagem; `preview.cover_at` (s); Editor 5.1 › Cover. Começa em: vídeo/animação/áudio = início · a capa · um momento (`start_at`); 3D/360 = vista de entrada; Editor 5.1 › Starts at. Pré-visualização 3D/360: volta lenta, um caminho de vistas (`preview.path[]`, «+ Add this view») ou uma imagem.
- 🔵 MD-659, 660, 661. Hoje ✗ (`MediaPreview` só tem `image, from, to`).

### 7.4 Planta do 360 (M3a, M3b)
(a) Botão «Plan»: 1.º da linha, ligado por omissão, lembrado; sem planta não aparece (hoje o canto mostra `TsMiniPlan` sempre). (b) Planta do autor: `media.plans[] {id, name, image, order}` no lugar, `panorama.on_plan {plan, x, y}`; o vidro em baixo à esquerda mostra a planta com os pontos das vistas e o cone; chips de piso só com 2+ plantas; divisão, ala ou praça (4 esquinas) são plantas; uma só vista = bússola; tocar abre a planta grande com nomes; tocar num ponto vai à vista; escondida no Full; Editor 5.1 › On plan.
- 🔵 MD-642, 655-657, 644; 21 Dez: duas fatias. 🔴 maqueta da planta por fazer.

### 7.5 Regiões no tempo e evento de parte
Vídeo e animação: caixa + `time`; marca na barra e realce enquanto dura (vinda da B1, linha 4b); evento de parte («parte 2» no Mini ou na página).
- 🔵 MD-415, 437, 664, 11; 21 Dez (B1): passam para a B2.

## 8. Fecho do bloco C · O que falta na parede · 🔴
- Prints: então-e-agora na parede; animação na parede (com §9).
- Pontos na peça e etiqueta do sítio (md-31).
- Tamanho da peça de vídeo no mundo: ~56 % da largura vs ~88 % na md-13 (dono do tamanho da classe foto/vídeo).
- Verbo vazio alinhado ao Editor (§4.1).
- Modelo leve (< 8 MB) para a lâmpada, para o m_lamp_11 voltar a `media.items` (o scan da sala é só Editor, 15 MB).
- 🔴 «Continue on screen» tem 2.ª via para a galeria dentro do cartão (seguimento da 8d) → sai aqui.

## 9. Bloco D · Animate · 🔴 depois da U-MD-TIDY
Regras e Editor ✓; luzes, página (md-14), parede a tocar (md-29), cor da família (§6) e dados ✗ (`U-MD-D-AUDIT/gaps.md` G-D1-D7). Faz-se com o domínio marcadores/regiões/Vida da parede (`wall-life/_wall-life.md`). As perguntas da auditoria D (cor tijolo/magenta, entrada só com animações, pílula da hora…) decidem-se aqui.

### 9.1 Página Animate
Animações por grupo: primeiro a parede, depois o que se põe por cima; a que toca fica marcada; filtro por sítio e por época.
- Prints: `screens/md-14-animate.jpg`.
- 🔵 22 Dez: a única página própria das animações = a galeria com o conjunto Animate (MD-255), no **mesmo esqueleto da galeria** (`MediaGalleryPage`), com os seus filtros (grupo «Wall · Pictures · 3D», «Any time» só com mais de 6; MD-265). Mais tarde, depois dos blocos A-C.
- 🔵 MD-68/358: o botão Animate da barra do cartão abre esta página (o bloco `animate` do cartão é um esboço vazio; ver `_detail-card.md`).

### 9.2 Animação a tocar na parede
A parede toda anima; a hora da história em cima; comandos na cabeça do painel; a frase lida acesa; parar devolve a parede ao normal.
- Prints: `screens/md-29-wall-playing.jpg`.

### 9.3 Luzes da animação
`Painter` sem pintor: hoje a imagem fica parada (MD-588, 632).
- 🟢 Q6 e Q8 ficam aqui (29 Dez: «manter lá»). `TestEvidence/review_29dez/img/media-05.jpg`

## 10. Bloco E · Entradas e Guia · 🔴 em parte
§22, 23, 25 ✓ (prints 4 looks); §20, 21, 24 ✗/~ (`U-MD-E-AUDIT/gaps.md` G-E1-E6). 🔵 22 Dez: as 3 perguntas do E (Mini por cima da barra, §24 para a Guidance, maqueta do §20) decidem-se com prints quando se chegar aqui.

### 10.1 Texto com ligação para a parede (§20)
O About no mesmo painel sobre a parede; uma pílula no texto com miniatura e «on the wall» (MD-205); tocar traz a peça à frente, outra vez devolve-a (MD-206). Ler sozinho: o texto rola e a frase acende; um dedo faz pausa (MD-193).
- Prints: `screens/md-15-about.jpg`. 🟢 pílula (S), leitura sozinha (M).

### 10.2 O Guia a mostrar uma peça (§21, dono Guia)
Moldura dourada na peça porque é o Guia que mostra; o Mini diz o que mostra; ‹ recolhe no botão do Guia, ⌃ abre a conversa; no ecrã o Mini fica por cima da barra de itens, no painel sobre a parede no lugar dela (MD-569).
- Prints: `screens/md-20-guide.jpg`.
- 🔵 22 Dez: o Guia a apontar para uma imagem com ficha abre a **página do item da Média** (a única), onde o visitante escolheu ver (Screen ou Wall); feito na U-MD10 para imagem, então-e-agora, animação e vídeo (3D na U-MD-3D-WORLD; 360 e áudio no ecrã); a página escreve a escolha em `PlaceChanged`; «On its tiles» põe na parede e esconde-se lá ou quando o tipo não vai ao mundo. LivingRoom: `m_painting_2` (fit `w:painting`), `m_painting_8` (float).
- 🟢 (29 Dez, tomada, R6): `d:` do Guia = página do item com cantos dourados, nunca zoom no cartão. `TestEvidence/review_29dez/img/media-04.jpg`

### 10.3 Sair com a média a tocar (§22)
Mini com capa, capítulo, progresso e pausa; tocar reabre no mesmo ponto; ✕ para.
- Prints: `screens/md-24-media-mini.jpg`.
- 🟢 (29 Dez, tomada, R3): o áudio do lugar é uma linha de áudio da Média; minimizado com som mostra a cara do som, sem som a do lugar. `TestEvidence/review_29dez/img/media-01.jpg`, `media-16.jpg`

### 10.4 Ainda não existe (§23)
«Coming soon», uma frase calma e uma saída para o que já existe; nunca um ecrã vazio; uma ligação em falta abre o mais próximo que existe (MD-488/489).
- Prints: `screens/md-17-not-found.jpg`. 🔴 pílula «Coming soon»: o texto da maqueta é mais escuro que `--ts-gold-ink` → 🟢 token novo `--ts-soon-ink` (`_todo.md`).

### 10.5 Ajuda da primeira vez (§24, dono Guidance)
Uma mão mostra o gesto no sítio; uma pílula conta e fecha sozinha; uma vez por visita e duas no total; nunca por cima de uma frase do Guia (MD-240).
- Prints: `screens/md-21-first-help.jpg`. Ainda não existe (domínio Guidance, 7.4).

### 10.6 Entradas para a Média: Best of no cartão (§25)
No About do cartão, logo a seguir aos Quick Facts: «— MEDIA · 12», uma frase, 1 grande + 2 (`MediaHighlightsRule`, a regra da §1.1), «Explore all 12 ›»; lugar pobre (< 4) = faixa; no máx. 1 bloco «uau» («Comes alive · 3»; ≥ 2 do mesmo tipo; cartão ≤ 6 blocos; MD-142). Mosaico → página do item; resto do bloco e «Explore all» → galeria (MD-684/697). Só o 1.º mosaico toca sozinho; vídeo/animação em ciclo mudo, 3D/360 em volta lenta (≤ 3, parado com Reduzir movimento, MD-698). Segue o modo do cartão (Expandable quando todos os outros o são, MD-676). Com um 4.º destaque o 2.º lugar pequeno parte-se em dois (MD-602).
- Prints: `screens/md-25-entries.jpg` (ver aqui: só o painel da esquerda; o do meio é do On tap e o da direita é o §20, ambos na forma antiga); looks `_4.2_TileStories_Lab/design_review/md2_media/ly_best_*.jpg`.
- 🔵 MD-141, 156, 602, 669, 676, 681, 684, 697; 22 Dez (§1.1, uma regra duas vistas). 🟢 (29 Dez, tomada): logo a seguir aos Quick Facts, 3 mosaicos, tocar em qualquer parte abre a galeria. `TestEvidence/review_29dez/img/media-02.jpg`
- Editor 3.3.4 «Media blocks on the card» (Auto · Best of only · None), 5.1 › Highlight ☆, 1.2.9 › Best of; dados `places/<id>.json › media` (`items` explícito, `blocks` "" / best_of / none) + `highlight` no registo; o cartão não guarda nada; settings só as da Média (`media.place`, `media.speed`, `sound.captions`). Navegação: mosaico → página do item na camada de páginas, caminho «Home › lugar › Media», lista All, ‹ volta ao cartão no mesmo scroll (`PathPage`, MD-326). Como o cartão o monta e o que saiu do cartão: `_detail-card.md` (R2).
- 🔴 A demo da tab App monta o Best of à mão e o teste demo = app não o cobre → U-KIT-LAYERS-2 (`review_card_media.md` §4).

### Notas

## 11. Parede inteira (§26) · 🔴 no fim do domínio
A zona da cidade com um pino por item, no sítio onde foi feito; cursor do tempo em baixo; «Media · 14» abre a galeria da parede.
- Prints: `screens/md-30-whole-wall.jpg` (🔴 falta print novo com o aspeto atual, MD-568; 🟢 deixar para o fim). Por auditar.

### Notas

## 12. Cartão ↔ Média → `../detail-card/_detail-card.md`
O dono destes factos é o doc do Cartão; aqui só a lista:
- 🔵 28 Dez: o cartão só tem pré-visualizações da Média; tocar abre a página da Média e acaba aí; as vistas cheias antigas do cartão apagaram-se (R1-R4, R6).
- 🔵 30 Dez: galeria e vista cheia de um bloco → camada de páginas da app, no caminho; tocar no herói (imagem ou modelo) abre a página do item → **U-CARD-PAGES**.
- **U-CARD-AR-3D:** «See it here in 3D» abre a página do item 3D na parede (§4).
- **U-CARD-TIDY:** `RegionRectRule` passa do Cartão para `Media/Runtime/Rules`.
- Revisão de 30 Dez: `review_card_media.md`.

# Apêndice A · Ecrãs, funcionalidades e provas
Uma secção por ecrã (§1xx = o §xx antigo). Tabela: funcionalidade · Unity (✓ feito e provado · ~ parcial · ✗ falta · ? por conferir · n/a) · prova · id.

## 101. Galeria no cartão
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Página no esqueleto do kit `TsScrollPage`; vazio = `TsEmptyState` com o desenho dele (Art) | ✓ | `EveryRuntimeFile_HoldsNoMoreThanItsAllowance`; `TheGallery_NoClipNoOverlap`; `unity/md-01.jpg` | U-KIT-SCAN C4, C5 |
| Grid ‖ Timeline em palavras + um só botão-filtro (`TsField`); o Segmented só com 3 ou mais datados | ✓ | `TheKindFilter_NeedsTwoKinds_AndTheTimeline_ThreeDatedRecords`; `unity/md-01.jpg` | MD-168, 184, 480 |
| Sobrelinha «MEDIA», sem caminho | ✓ | `TheGallery_IsTheCardsOwnPage_NoPathLine_TheCardsDown_AndTheGuideKeepsAzu` | MD-567, 638 |
| Vive dentro do cartão com ⌄; faixa e barra ficam | ✓ | `TheGalleryPage_PutsTheCardsHead_OnThePageSurface`; `TheBarsMedia_OpensTheGallery_All_OverTheBlocks_AndAnotherGroupClosesIt` | MD-638, 677 |
| 1.ª peça grande (1.º destaque com estrela, senão o 1.º) | ✓ | `TheFirstTile_IsBigAtTwoColumns_TheOthersSquare`; `Lead_TheFirstStarredOfAnyKind_ElseTheFirstRecord` | MD-131, 681 |
| Vídeo alto = 2 filas com 2 quadrados ao lado (a 2 colunas, 1 vez) | ✓ | `Shapes_TheFirstVideoStartingARow_WithTwoSquaresAfter_StandsTall_Once`; `unity/md-01.jpg` | MD-678 |
| 3D e 360 em fundo bege nos 4 looks (o 3D mostra o glifo «spark»: o `UiIcons` não tem cubo) | ✓ | `unity/md-01.jpg` | MD-679 |
| Áudio em linha larga (miniatura · «AUDIO · 3:11 · 3 CHAPTERS» · título · ▶) | ✓ | `Audio_IsWideWhileTheTilesCarryWords_SquareFromFourColumnsAndInTheStrip`; `TheAudioRow_ShowsItsKindLine_OverItsTitle_InsideTheRow`; `unity/md-01b.jpg` | MD-678 |
| Chips de tipo («Video · 0:55», «3D model», «360° view», «Animation», «Then & now») | ✓ | `unity/md-01.jpg` | MD-131 |
| ↗ (Full) no mosaico grande | ✓ | `unity/md-01.jpg` | md-01 |
| Pinça 1–6 colunas, pontos de densidade 1 s, a partir de 4 só a marca | ✓ | `TheNearestWholeColumnCount_FromOneToSix`; `OnlyTheMark_FromFourColumns`; `Pinch_TogetherGivesMoreColumns_DotsShow_ColumnsPinned` | MD-133, 323, 338, 451 |
| Linha do filtro presa no topo ao descer | ✓ | `ScrollingDownByMoreThanOnePoint_Collapses_ASmallerStepDoesNot`; `Collapse_ScrollPinsTheLine_FieldOpensOver_VeilCloses_TopOpens` | MD-130, 323, 450 |
| Pré-visualização de vídeo/animação em ciclo sem som (≤ 3 à vista; 3D/360 volta lenta) | ✓ | `Lease_OnePerTile_CappedAt3_ReleasedOneServesTheNext`; `Previews_EveryVideoInViewLoops_PoolCapped_OffScreenPaused_ReduceMotionStill` | MD-698, 660 |
| Tocar no mosaico abre o item com a lista filtrada; ‹ volta com o filtro | ✓ | `ATile_OpensItsItem_WithTheFilteredList_AndBackReturnsWithTheFilter` | MD-247 |
| Item único = mosaico grande (`single_opens` desligado por omissão) | ✓ | `SingleOpens_AGalleryThatOpensWithOneRecord_IsThatItem_NeverWhenAFilterNarrowsIt` | MD-131, 525 |
| Editor 1.2.9 › Gallery (12 linhas × App + Parede) | ✓ | `AnAppValue_WritesOnlyItsField_TheWallsOwnWinsOverIt_AndResetInheritsAgain`; `GalleryLookRows_FilterBarPeriodsSecondLine_OwnField_WallWins_ResetInherits` | MD-129, 131, 133, 134, 147, 464, 641 |
| Dados `places/<id>.json › media` | ✓ | `APlaceWithMedia_ReadsItsSet_AndItsFileKeepsOnlyWhatIsSet` | MD-109 |
| Pontos dourados «wall dot» só no mundo (não no ecrã) | ✓ | `unity/md-01.jpg` (sem pontos); `unity/md-04.jpg` (com) | MD-640 |

- **Peças:** `TsScrollPage` (L5), `TsMediaGrid`, `TsSegmented`, `TsField`, `TsDots`, `TsEmptyState`; `MediaTileView` é o ligador da Média ao `TsMediaTile`.
- **Código:** `Framework/Media/Runtime/Page/` (`MediaGalleryPage`, `GalleryFilterBar`), `GalleryTileRule`, `GridDensityRule`, `GalleryCollapseRule`, `VideoPreviewPool`.
- **Editor:** 1.2.9 › Gallery (subrow, single, kinds order, columns, collapse, scroll-to-period, filter-bar-look, periods-look, second-line, autoplay, hand-demo, world-breaks) · 3.1.8 «This wall changes» (as mesmas 12) · 3.3.4
- **Dados:** `places/<id>.json › media` (`items`); `app/media.json › gallery.*`; `media-kit.json › changes.gallery.*`
- **Settings:** colunas da pinça `MediaState.ColumnsPinned` (§7.1); o filtro nunca se guarda.

## 102. Painel de filtros
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| UM painel (o vidro único, nunca sólido) com a linha de cima como cabeça; fechado a barra fica nua | ✓ | `TheOpenFilters_AreOneKitPanel_RoundTheLine_ClosedTheLineIsBare`; `TheTimeline_KeepsTheGridsOneBar_BareUntilTheFiltersOpen`; `unity/md-02.jpg` | MD-481, 686; vence MD-688/701 |
| Botão «All · 12» (Field, texto + ícone), «All items (N)» / «<tipo> (N)» + período | ✓ | `Summary_LeadIsTheKindAndTheCount_RestIsOnlyThePeriod`; `unity/md-02b.jpg` | MD-168, 184, 480, 699 |
| Estados do Field: premido afunda, escolhido = aro + acento, aberto = ⌃ + halo | ✓ | `unity/md-02.jpg`; `unity/md-02b.jpg` | MD-184, 627 |
| Segmented compacto: no Playful sem traço à mão (Q4) | ✓ | `unity/md-02.jpg` | Q4 |
| Tipos em fila com ícone (o tipo em destaque aceso), na ordem do kit | ✓ | `Kinds_AreThePresentOnes_InTheKitsOrder`; `TheRail_FollowsTheKitsKindsOrder_NotTheSets` | MD-128, 155, 683 |
| Ajuste da fila (inteiros + meio com desvanecer) | ✓ | `TheWholeOnesFromTheWidths_ThenTheNextHalf`; `unity/md-02.jpg` | MD-128 |
| Períodos: eras como teclas elevadas + pontos (1 linha); escolhido = acento (um só token para o ponto, Q5) | ✓ | `State_TheWallsPeriodIsGold_TheChosenTheAccent_BothIsBoth`; `unity/md-02b.jpg` | MD-185, 120, 134 |
| 2.ª linha por baixo da tecla escolhida (1755 ⌃), fechada por omissão; aberta ao escolher | ✓ | `HasInner_IsAStopInsideAHighlightWithZoomStops`; `unity/md-02.jpg` (fechada); `unity/md-02b.jpg` (aberta) | MD-147, 148, 166, 167, 649 |
| Pé: «⇅ Story order» roda Story → Oldest → Newest; «N shown»; ⌃ fechar | ✓ | `TheThreeOrders_StoryOldestNewest_UndatedAfterInTheAuthorsOrder`; `unity/md-02.jpg` | MD-639, 449, 483 |
| Painel Over (aberto a partir do colapso, com véu) | ✓ | `FieldTap_OpensOver_VeilOrScroll_Closes`; `Collapse_ScrollPinsTheLine_FieldOpensOver_VeilCloses_TopOpens` | MD-130, 450 |
| Tocar num período filtra e move o relógio da parede | ✓ | `TheField_OpensThePanel_AKindFilters_APeriodFiltersAndMovesTheClock` | MD-51, 168 |
| «All» limpa; tocar de novo no tipo/período volta a All | ✓ | `Tap_ChoosesAPeriod_TheSamePeriodAgainIsAllTime_TheKindAndOrderStay`; `IsAll_IsNoKindAndNoPeriod_TheOrderDoesNotCount` | MD-149, 75 |
| Look da barra: Default (subrow) · Titled sections; períodos Header · Tabs | ✓ | `Looks_HeaderSpansTheEraKeys_TabsAndTitledSections` | MD-134, 150, 641 |
| Dados: só na sessão do visitante (nunca guardado; vive com a pilha) | ✓ | `Filter_SetsTheGalleryList_RaisesChanged_AndIsRefusedWithoutAGallery` | MD-447, 465 |
| Editor 1.2.9 › Gallery › Kinds order · Periods look · Filter bar look · second line | ✓ | `TheKindsOrder_IsTheFrameworks_UntilAMoveMakesItOwn_AndResetInheritsAgain`; `GalleryLookRows_FilterBarPeriodsSecondLine_OwnField_WallWins_ResetInherits` | MD-128, 134 |

- **Peças:** `TsFilterPanel`, `SubRowView`, `TsField`, `TsSegmented` (não há `TsChip`).
- **Código:** `Framework/Media/Runtime/Page/` (`GalleryFilterBar`), `GalleryFilterRule`, `PeriodBarRule`; `GalleryOrderRule` em `Framework/WallTime/Runtime/Rules/Gallery/` (MD-327).
- **Editor:** 1.2.9 › Gallery › Kinds order · Periods look · Filter bar look · Periods: second line
- **Dados:** só na sessão do visitante (`MediaState.Filter`). **Settings:** — (o filtro nunca se guarda)

## 103. Linha do tempo
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Mesma grelha agrupada por períodos (paragens do eixo Years), um cabeçalho por período | ✓ | `TheRibeiraPalaceSet_HasSixLanes_AsMd11_WithTheirCounts`; `ThePeriods_AreTheSetsYearsStops_OneGrid_TheClocksPeriodLitAtTheTop`; `unity/md-03.jpg` | MD-703, 327, 600 |
| Cabeçalho = ano + nome + contagem + linha até ao fim (o `TsDivider` do kit dentro do `TsPeriodHead`) | ✓ | `TheTimeline_NoClipNoOverlap`; `unity/md-03.jpg` | AT-226, MD-692, M2 |
| Período da parede aberto no topo e aceso (face do acento) | ✓ | `ThePeriods_AreTheSetsYearsStops_OneGrid_TheClocksPeriodLitAtTheTop` | MD-703, 693 |
| Escolher período desliza até ele (opção ligada); desligada = filtra | ✓ | `ARealTap_OnAPeriodInTheFilters_ScrollsItsHeaderToTheTop_AndLightsIt`; `ScrollToPeriodOff_APeriodInTheFilters_FiltersTheList_NoGlide` | MD-703, AT-209 |
| Rolar escreve o relógio da parede; o relógio move a vista; o sweep pára | ✓ | `ARealDrag_AcrossAPeriod_WritesTheClock_AndIsNeverFollowedBack`; `TheTimeControlMovingTheClock_ScrollsTheView_WithoutAWrite`; `ARunningSweep_StopsOnTheDrag_ThenOneWrite` | MD-07, 600 |
| Sem datas, o item vai para o fim, numa faixa «Undated» (só quando há algum) que nunca escreve o relógio | ✓ | `UndatedRecords_CloseTheList_InALastUndatedLane_OnlyWhenSomeExist`; `TheUndatedLane_IsNeverTheWalls_AndNeverWritesTheClock`; `unity/md-03b.jpg` | MD-449, M1 |
| Sem 3 datados → «Coming soon» e separador escondido | ✓ | `TheKindFilter_NeedsTwoKinds_AndTheTimeline_ThreeDatedRecords`; `NoDatedRecordOrNoSetOrNoTime_NoLanes` | MD-19 |
| Editor 1.2.9 › Gallery (scroll-to-period) | ✓ | `AnAppValue_WritesOnlyItsField_TheWallsOwnWinsOverIt_AndResetInheritsAgain` | MD-703 |
| Dados `when` (TimeTag) | ✓ | `AYear_AStop_AndAMoment_EachReadThroughTime` | MD-348 |
| Cabeçalho do cartão aberto de uma faixa (About) | n/a | é do tipo «lanes», não da vista por períodos | MD-635 |

- **Peças:** `TsTimeline` (forma Periods), `TsPeriodHead` (com o `TsDivider`), `TsMediaGrid`.
- **Código:** `Framework/Media/Runtime/Page/` (`MediaTimelineView`), `TimelineLanesRule`, `TimelineClockRule`.
- **Editor:** 1.2.9 › Gallery › Scroll to the period. **Dados:** `data:when` do registo; a palavra «Undated» (chave md_tl_undated). **Settings:** —

## 104. Galeria com a parede à vista
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Mesma galeria num painel (doca) por cima da parede | ✓ | `TheCardsDisc_PutsTheSamePage_InTheDockOverTheWall_AndBack` | MD-107, 226 |
| Pontos dourados dos itens nos azulejos e no mosaico | ✓ | `OnWall_CountsTheRecordsThatSayWhereTheyGoInTheWorld`; `unity/md-04.jpg` | MD-640 |
| Na doca alta só «All · N», sem «● N» (o contador vive na fita, §105) | ✓ | `unity/md-04.jpg` | MD-702, 699, Q2 |
| Puxar a pega mostra mais; doca sem altura fixa, com ímã | ✓ | `ASlowDrag_RestsWhereTheFingerLeftIt_AFlickSnaps`; `TheHandleTap_TogglesTheBlocksHeightAndHalf` | MD-248, 400, 450 |
| 6 pt entre a pega e a linha de botões | ✓ | `TheThinHead_Measures`; `ADrag_2PtAboveTheRow_MovesTheDock_NotAButton` | MD-650, 264 |
| Pega visível (traço no topo do painel, `TsGrabber` do `TsSheet`) | ✓ | `TheThinHead_Measures`; `unity/md-04.jpg` | md-02, Q8 |
| Mosaicos na doca: só a marca do tipo; mosaico grande 2×2 a 3 colunas | ✓ | `InTheDock_AtThreeColumns_TheBigTileIsTwoByTwo_WithTwoBeside_MarksOnly` | MD-451, 678 |
| Linha de filtros dentro da doca (cabeça da doca) | ✓ | `TheHead_IsFilterRowFromTwoKindsOrOverSixItems_ElseNone`; `unity/md-04.jpg` | MD-264, 401 |
| Desvanecer da fila cortada na doca | ✓ | `unity/md-04.jpg` | MD-700 |
| Editor 1.2.9 › Breakpoints · 4.3 Dock height by family | ✓ | `Breakpoints_AreAPair_FirstOverSecond_ABadPairWritesNothingAndSaysWhy_ResetInherits` | MD-464 |
| Dados `card.json › dock.height_cm` | ✓ | `AChangeAndABlocksOwnValues_AreWrittenAlone_AndReadBack` | MD-418 |

- **Peças:** `TsSheet` (doca, com `TsGrabber`), `TsMediaGrid`, `TsSegmented`, `TsField`.
- **Código:** `Framework/Media/Runtime/Page/` (`MediaGalleryPage.PlaceIn`), `GridScaleRule`
- **Editor:** 1.2.9 › Breakpoints · 4.3 › Dock height by family. **Dados:** `data:card.json › dock.height_cm`; `data:app/media.json › gallery.world_breaks`. **Settings:** —

## 105. Galeria com o painel baixo
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| 400 pt ou mais: 3 colunas; 280–400: 4 colunas; menos de 280 ou deitado: fita numa linha | ✓ | `InTheDock_TheHeightDecides`; `TheDock_ScalesWithItsHeight_ByARealHandleDrag_AndSideways` | MD-248, 268, 280, 463 |
| Fita: «N media · ● N on the wall» + botão de filtros (sliders) | ✓ | `OnWall_CountsTheRecordsThatSayWhereTheyGoInTheWorld`; `unity/md-05.jpg` | MD-388, 637, 702 |
| Tocar no botão da fita sobe a doca com o painel aberto | ✓ | `TheStripsButton_RaisesTheDock_WithThePanelOpen_APeriodMovesTheClock` | MD-248 |
| A pinça do visitante ganha sempre (só fica o ponto fita) | ✓ | `AfterAPinch_TheVisitorsColumnsWin_OnlyTheStripBreakStays`; `APinch_InTheDock_KeepsItsColumns_LowIsStillTheStrip` | MD-280 |
| A doca pousa onde a fita cabe (ímã), sem vidro por baixo | ✓ | `TheDock_ScalesWithItsHeight_ByARealHandleDrag_AndSideways`; `unity/md-05.jpg` | MD-700 |
| Fita: a pré-visualização de vídeo mexe como a grelha | ✓ | `Previews_EveryVideoInViewLoops_PoolCapped_OffScreenPaused_ReduceMotionStill` | MD-698 |
| Mosaico da fita (`--ts-media-strip-tile`), pontos dourados | ✓ | `Audio_IsWideWhileTheTilesCarryWords_SquareFromFourColumnsAndInTheStrip`; `unity/md-05.jpg` | md-28 |
| Editor 1.2.9 › Breakpoints | ✓ | `TheBreaks_AreTheKitsPair_AnythingElseReadsAsTheFrameworks`; `Breakpoints_AreAPair_FirstOverSecond_ABadPairWritesNothingAndSaysWhy_ResetInherits` | MD-464 |
| Dados | n/a | nada novo | — |

- **Peças:** `TsSheet`, `TsMediaGrid`, `TsListRow` (a linha da fita), `TsIconButton`.
- **Código:** `GridScaleRule`, `GridDensityRule`, `MediaGalleryPage` (a linha e o ímã da fita). **Editor:** 1.2.9 › Breakpoints. **Dados:** nada novo. **Settings:** —

## 106. Página do item: base e aspeto
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Uma só página para os 6 tipos (picture · video · audio · model · panorama · animation; then&now é picture com `now`) | ✓ | `MediaItemPage` + `KindCommandsRule`; prints md-06..12; `MediaKindsRule.ThenNow` | MD-247, 475 |
| Cabeça: ✕ · nome · ⊞ (on the wall) · ‹; discos M (44 pt) | ✓ | `view.Bar.SetDiscs("m")`; print | MD-577, 569 |
| Sob o título: caminho «Home › lugar › Media» a partir do 3.º nível; tipo · data só na 1.ª linha do painel | ✓ | `MediaItemPage.ShowLines()` deixa o subtítulo da barra vazio e põe tipo · data só no painel; o caminho vem do router (`PathCrumbFitRule.ShownFrom = 3`); md-06 e md-13 mostram «Home › Ribeira Palace › Media» (B1) | MD-567, 554, 572 |
| Peça na moldura `TsMediaFrame`, nunca mais achatada que 2:1, altura máxima `--ts-media-stage-tallest` | ✓ | `ItemFrameRule`, `ItemFrameRuleTests`; print (foto larga enche, alta usa a altura) | MD-614, 616 |
| Comandos em dois andares (andar do tipo + barra base de «slots») | ✓ | `TsCommandRows`, `KindCommandsRule`, `KindCommandsRuleTests` | MD-475, 230, 524 |
| Barra de comandos à largura toda do painel (`TsCommandRows.Fill`) | ✓ | `TsItemPage` (o esqueleto); print: pílula larga; a foto tem 1 só botão (◉) e fica quase vazia | dev 21 Dez |
| Slots base: Animate · Compose · On the wall (CTA dourado) · Full / Step in (360), com ícones animados | ✓ | `CommonSlotsRule`, `button.Animate(…)`; GS IP `Full_ShowsItsCommands…`; só prova estática | MD-341, 475, 626 |
| Painel de texto: cabeça fina com pega e ⌄; título, texto, crédito, About, «On its tiles», «In this picture · N» | ✓ | `MediaItemPanel`; IP `AnItemsAboutBlocks_ShowInItsPanel`; prints | MD-478..489, 579, 631 |
| «How we know ›» escondido até haver sobreposição | ✓ | `MediaItemPanel` | MD-690 |
| Barra de itens `TsItemBar` (miniaturas, «n of N»); deslizar abre o seguinte | ✓ | IP `ASwipeOnTheItemBar_OpensTheNextItem_AndBackGoesOnePageBack` | MD-475, 520 |
| Passar de item não sai da página; cada item guarda ponto, scroll e tempo (só sessão) | ✓ | `MediaItemState`, `MediaItemState.Copy`; IP acima | MD-528, 516, 111 |
| O visitante volta a encontrar velocidade, legendas e ecrã ou parede como deixou, entre visitas | ✗ | não existe registo de escolhas: `AppMediaHost` só guarda `place.last` na sessão (`AppMediaHost.cs:307-333`); gap M1, dono = Settings (§7.1) | MD-651..654, 670 |
| Mini-reprodutor ao sair com som; sobe e volta ao mesmo ponto | ✓ | IT `LeavingWhilePlaying_TheMiniHoldsTheSound_AndUpBringsThePageBackAtTheSamePoint` | MD-590, 569 |
| Ecrã inteiro: comandos escondem-se e um toque traz de volta; ⌃ | ✓ | do kit: `TsItemPage` + `ItemFullRule` (U-KIT-ITEM); IP `Full_ShowsItsCommands_HidesThem_AndATouchBringsThemBack`, `ItemSkeletonSceneTests` | MD-595, 523 |
| Palavras do item num ficheiro próprio | ✓ | `Media/Runtime/Words/Media.words.json` (90 chaves `md_*`) | MD-584 |
| Editor 1.2.9 › Item page: Leaving · 3D stage · Point label · Full controls · Captions · Speeds · Invitations | ✓ | `MediaKitRows` + `EditorIndex.json`: Invitations (App e parede), Captions at start e Speeds também na parede; ET `MediaKitRowsTests.Invitations_AndTheWallsCaptionsAndSpeeds_WriteOnlyTheirField_ResetInherits` (B1). Fica de fora: 1.2 Buttons › Labels «When they fit» (MD-585, kit) e 1.2.6 › Item page por conferir | MD-591, 614 |
| Dados `places/<id>.json › media` (o conjunto) + o registo `MediaRecord` em `Data/media/` (hoje solto, um por ficheiro; casa única DH-16 `Data/media/<dono>/…`, a mudança é da U-PANO-READY) | ~ | `PlaceMediaSetDataTests`, `MediaRecordDataTests` | MD-109 |
| Peças `TsPanelBar` (via `PageView.Bar`), `TsMediaFrame`, `TsCommandRows`, `TsPanel("glass")`, `TsItemBar` | ~ | `MediaItemPage`; o nome antigo era `TsTopBar` | MD-570 |
| Código `Framework/Media/Runtime/Page/` (`MediaItemPage` 798 linhas, `MediaItemPanel` 541) | ✓ | ficheiros existem; `MediaItemPage.cs` é grande: a ver na revisão de saúde do código; juntar `ElementMediaRule.FrameAspect` do Cartão com `ItemFrameRule` (mesma regra) | — |
| Look: vidro único, sem cor nem alfa próprios na Média | ✓ | prints nos 4 looks; `KitUseGuardTests` (Media) | dev 21 Dez |
| Tempos só ao arrastar (sem «0:12 / 0:55» sempre à vista) | ✓ | print md-07 sem tempo; `TimeBar` mostra ao tocar | MD-586 |

- **Peças:** `TsPanelBar`, `TsMediaFrame`, `TsCommandRows`, `TsPanel`, `TsItemBar`, `TsMini`.
- **Código:** `Framework/Media/Runtime/Page/` (`MediaItemPage`, `MediaItemPanel`: clientes finos do esqueleto `TsItemPage`), `ItemFrameRule`, `KindCommandsRule`, `CommonSlotsRule`; ecrã inteiro e divisor no kit (`ItemFullRule`, `ItemSplitRule`).
- **Editor:** 1.2.9 › Item page · 1.2.6 › Item page. **Dados:** `data:places/<id>.json › media`
- **Settings:** velocidade, legendas, ecrã ou parede e rodar com o telemóvel: `visitor.view.*` (§7.1, por registar).

## 107. Vídeo
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Linha de capítulos (segmentos) por baixo da imagem, nomes numerados «1 The river» | ✓ | `SegmentBarRule` + `SegmentBarRuleTests`; IT `ATapOnASegment_SeeksToItsChapter`; print | MD-557, 561 |
| Comandos: velocidade «1x», ↺10, ▶/❚❚, ↻10, CC (+ ✓ quando ligado) | ✓ | `KindCommandsRule`; IT `Video_PlusAndMinusTenMoveTheTime_OneXStepsTheSpeed_AndCCTogglesTheCaption`; forma Checked em `ButtonStateRule.FormChecked` | MD-587, 594, 607, 475 |
| Legenda sobre a imagem com CC; ligadas por omissão | ✓ | `item.captions`; IT acima | MD-591 |
| O nome do capítulo aparece como título do painel, com o número, enquanto toca | ✓ | IT `AChaptersName_ShowsAsThePanelsTitle_WithItsNumber_WhileItPlays` (B1); a duração de 1 s não é medida | §107 |
| Painel: «Video · today · 0:55», «CHAPTER 2 OF 4», título, texto | ✓ | print; «today» vem de `MediaWhenRule.HeadDate`, a confirmar | MD-554, 561 |
| «Continue / From the start» (§7.2) | ✗ | sem palavras em `Media.words.json`; só `MediaItemState.At` na sessão (M2) | MD-662, 646, 670 |
| Capa por tipo, `preview.cover_at`, Editor 5.1 › Cover (§7.3) | ✗ | `MediaPreview` só tem `image, from, to` (M2) | MD-659, 670 |
| «Começa em» `start_at`, Editor 5.1 › Starts at (§7.3) | ✗ | sem campo (M2) | MD-661 |
| Pré-visualização na galeria: vídeo/animação de–até 3–6 s sem som; 3D/360 volta lenta, caminho de vistas ou imagem | ~ | `MediaPreview.from/to`, `VideoPreviewPool`; Editor «Preview» ✓; `preview.path[]` não existe | MD-660, 698 |
| Vídeo flutuante ao sair (opção, desligada por omissão) | ✓ | `FloatingVideo`, `item.leaving` | MD-593 |
| Editor 5.1 › Chapters · Transcript · Preview | ~ | `MediaRecordRows`; faltam Cover e Starts at; o caminho de pré-visualização (MD-660) não existe | MD-659..661 |
| Dados `chapters`, `preview` | ✓ | `MediaChapter {at, name, part}`, `MediaPreview` | — |
| Peças `TsTransport`, `TsCommandRows` | ✓ | `VideoPiece`, `ItemPlayback` | — |
| Código `SegmentBarRule`, `ChapterRule` | ✓ | ficheiros + testes | — |

- **Peças:** `TsTransport`, `TsCommandRows`, `TsProgress` (forma do tempo, com os capítulos).
- **Código:** `Framework/Media/Runtime/Page/Pieces/` (`VideoPiece`), `SegmentBarRule`, `ChapterRule`
- **Editor:** 5.1 › Chapters · Transcript · Preview · (a fazer) Cover · Starts at. **Dados:** `data:chapters`, `data:preview`
- **Settings:** velocidade e legendas (`visitor.view.*`); posição por item `ts.media.resume.<id>` (§7.2).

## 108. Áudio
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Mesma página do vídeo; imagem = efeito de ondas · foto · carrossel · vídeo | ✓ | `AudioPictureRule` + testes; `AudioPiece` (`TsIllustration` anéis + `TsVoiceWave`); print | MD-558, 562, 593 |
| Botão «Words» (não «CC»); a frase lida fica acesa no painel | ✓ | `KindCommandsRule.Words`; IT `Audio_ATapOnATranscriptLine_SeeksThere_AndThatLineLights`; `TsReadAlong` | MD-591, 596 |
| Toque numa linha da transcrição salta lá | ✓ | IT acima | MD-596 |
| O painel segue a linha acesa quando passa a dobra; a transcrição mostra até à acesa | ✓ | `MediaItemPanel` (`LitLine`); `TimeRowsTests` | MD-596 |
| Em repouso a 1.ª linha do painel mostra o texto inteiro | ✓ | IT `Audio_AtRest_ThePanelsFirstLineShowsWhole` | — |
| Carrossel muda com o capítulo; sem capítulos divide por igual | ✓ | `AudioPictureRuleTests` | MD-562 |
| Velocidades «Narration · Wide · Off» (`item.speeds`) | ✓ | `AudioSpeedRule` (via `CardAudio`), linha `item-speeds` | MD-587, 591 |
| Reduzir movimento = efeito parado | ✓ | `AudioPictureRule` | MD-558 |
| Editor 5.1 › Image of the audio · Transcript | ✓ | `MediaRecordRows` image-of-the-audio, transcript | MD-558 |
| Dados: registo do áudio | ✓ | `MediaRecord.audio_picture`, `transcript`, `transcript_by_language` | — |
| Peças `TsTransport`, `TsReadAlong`, `TsVoiceWave` | ✓ | idem | — |
| Retomar / «Continue?» | ✗ | §7.2 (M2) | MD-646, 662 |

- **Peças:** `TsTransport`, `TsReadAlong`, `TsVoiceWave`, `TsIllustration`.
- **Código:** `Framework/Media/Runtime/Page/Pieces/` (`AudioPiece`), `AudioPictureRule`, `AudioSpeedRule`
- **Editor:** 5.1 › Image of the audio · Transcript. **Dados:** `data:audio_picture`, `data:transcript`. **Settings:** velocidade e «Words» (`set:visitor.view.*`).

## 109. 3D
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Modelo num palco 4:3 (`--md-model-aspect`), vidro ver-através ou sólido (`item.stage_3d`) | ✓ | `ModelPiece`; IV `ADragTurnsTheModel…`; print | MD-614 |
| «Drag to turn» = botão de vidro com glifo `turn3d` (só glifo em Full) | ✓ | `ModelPiece.Hint` (`md_drag_to_turn`); print (`TsDemoHand` não é usado na página do item) | MD-614 |
| Linha de cima «Parts · 4» «Tour · 4» (botões com forma ligada) | ✓ | `KindCommandsRule.Parts/Tour`; `PartsKey/TourKey` `FormChecked`; print | MD-614, 607 |
| Um dedo roda, dois aproximam, roda do rato faz zoom, toque duplo = vista de entrada | ✓ | IV `ADragTurnsTheModel_NeverTheItem_TheWheelZooms_ADoubleTapIsTheEntryView`; `TurntableRule` | MD-14, 611 |
| Cada parte = disco com número e cor; a lista no painel usa os mesmos | ✓ | `PartsOverlayRule` + testes; IV `Parts_PaintsAndNamesEveryPart_ATapOnOneChoosesIt_ThePanelSaysIt`; print | MD-612, 647, 663 |
| Cor do ponto: a cor de categoria do seu número (paleta global B, sem escolha por ponto) | ✓ | `SurfaceRule.Category(n)` + `TsPointMarker` (`--category-N`); parte escolhida pintada suave (`ModelPiece.PointTint`, `--ts-surf-category-tint`); IP `APoint_OpensItsRowAndSelectsIt…`; md-09, md-13 (B1) | MD-663 |
| Lista dos pontos fechada; tocar abre a secção e seleciona o ponto | ✓ | `PointOpenRule` + `PointOpenRuleTests`; IV `ThreeD_ItsPoints_AreMarkersOnTheModel_ATapRaisesItsEntry`; md-09 lista fechada (B1) | MD-618 |
| Visita (Tour): passos com as palavras do painel, acaba | ✓ | IV `Tour_StepsThroughItsStops_WithThePanelsWords_AndEnds`; `ModelTourRule` | MD-14, 495 |
| Retomar a visita guiada deixada a meio | ✗ | sem estado de visita guardado (§7.2) | MD-646, 662, 670 |
| Pontos do modelo (`at`/`part`) = `TsPointMarker` no palco, escondidos atrás do modelo; toque = `PointTapRule` | ✓ | IV `ThreeD_ItsPoints_AreMarkersOnTheModel_ATapRaisesItsEntry` | MD-619 |
| A luz do palco roda com quem olha | ✓ | `IPreviewParts.ViewerLight`; print | MD-615 |
| Linha base: Animate · Compose · On the wall · Full | ✓ | print | MD-341 |
| Convites no painel («On its tiles», «Make it yours» no fim) e `item.invitations` | ✓ | `InviteBlocksRule` + testes; linha Invitations; md-07 e md-09 mostram «Make it yours» no fim (B1) | MD-L2 |
| Editor 5.1 › 3D model (Entry view · Parts · Tour) · 1.2.9 › 3D stage | ✓ | `MediaModelPanoramaRows`; `item-3d-stage` | — |
| Dados `model` | ✓ | `MediaModel {entry_view, size_m, stands, parts, points, tour}` | — |
| Realce de partes com a moldura de câmara na cor da parte | ~ | `TsShowFrame` existe (`PicturePiece`); no 3D só discos, tinta e fantasma (`PartsOverlayRule`). Vencido pelo 🔵 21 Dez (moldura sempre dourada, §2.7) | MD-667, 671 |
| Modo de realce por item (points_look): substituído pelo realce único de 21 Dez | ✓ | `TsPointLayer` (kit) + `TsPointMarker`; `PartsOverlayRule` (tinta); U-MD-B1-FIX | MD-647, 665 |

- **Peças:** `TsPointLayer` (os pontos com o escolhido), `TsCommandRows`.
- **Código:** `Framework/Media/Runtime/Page/Pieces/` (`ModelPiece`), `PartsOverlayRule`, `ModelTourRule`, `TurntableRule` (uma só sensibilidade: `ModelPiece.DegreesPerUnit` aponta para `TurntableRule.DegreesPerPoint` = 0,3)
- **Editor:** 5.1 › 3D model (Entry view · Parts · Tour) · 1.2.9 › 3D stage. **Dados:** `data:model`. **Settings:** posição da visita (`set:ts.media.resume.<id>`).

## 110. 360°
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Janela sobre o vidro do palco (`--md-pano-aspect`), nunca preta | ✓ | `PanoramaPiece`; print | MD-616 |
| Arrastar olha, pinça = campo de visão, toque duplo = vista de entrada | ✓ | IV `ThreeSixty_InAWindow_ADragLooksAround…` | MD-616 |
| «Turn with the phone» (botão com rótulo; ligado ✓) + giroscópio | ✓ | `TurnKey` `FormChecked`; IV `TurnWithThePhone_ASimulatedSensorTurnsTheView_StepInIsFull`; `PanoramaGyroRule`; print: pílula larga com o botão à esquerda | MD-616, 607 |
| Etiquetas para as salas ao lado («Chapel ›») | ✓ | `MediaLink`; IV `ThreeSixty_APointRaisesItsText_ThePathPointGoesToItsView`; print | MD-14, 619 |
| Pontos do 360 com número (miniaturas recortadas na direção) | ✓ | `MediaPointRule`; print | MD-619 |
| «Step in» passa a ecrã inteiro | ✓ | `CommonSlotsRule.StepIn`; IV acima | §110 |
| Botão «Plan» (§7.4 a) | ✗ | não há `md_plan`; o canto mostra `TsMiniPlan` sempre (M3a, depende de M1) | MD-642, 655 |
| Mini-planta em baixo à esquerda: bússola + cone | ✓ | `TsMiniPlan`, `PanoramaPlanRule.Cone`; `MiniPlanViewTests`; print | MD-617 |
| Planta do autor (§7.4 b) | ✗ | nenhum `plans`/`on_plan` nos dados (M3b) | MD-656, 657, 644 |
| Grupos e ordem de vistas («UPPER FLOOR · 1 OF 5»), norte | ✓ | `PanoramaGroupRule` + testes; `MediaModelPanoramaRows` (name, group, order, north); print | MD-14, 495 |
| O tour também se retoma onde ficou | ✗ | §7.2 (M2) | MD-646, 670 |
| `start_heading` sai do bloco e vai para o registo | ✓ | `MediaRecordsMove`; `MediaRecordsMovePanoramaTests` | MD-620 |
| Print com a planta aberta | ✗ | só depois da planta (M3) | §110 |
| Editor 5.1 › 360 view (Name · Group · Order · North) | ✓ | linhas ViewName/Group/Order/North/PanoEntry | — |
| Dados `panorama` | ✓ | `MediaPanorama`; falta `on_plan` | — |

- **Peças:** `TsPointMarker`, `TsMiniPlan`, `TsIconButton`, `TsCommandRows`.
- **Código:** `Framework/Media/Runtime/Page/Pieces/` (`PanoramaPiece`), `PanoramaGroupRule`, `PanoramaPlanRule`, `PanoramaGyroRule`
- **Editor:** 5.1 › 360 view (Name · Group · Order · North) · (a fazer) On plan. **Dados:** `data:panorama`; `novo:media.plans[]`, `novo:panorama.on_plan`
- **Settings:** «Plan» ligado e rodar com o telemóvel (`visitor.view.*`); posição do tour (`ts.media.resume.<id>`).

## 111. Então e agora
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Duas imagens com o ano de cada lado («1750» · «Today») | ✓ | `ThenNowPiece` (`TsCompare`); print | MD-110 |
| Slide ‖ Fade (`TsSegmented`) | ✓ | `SlideFade`; `ThenNowRule` | MD-110, 581 |
| Arrastar a pega compara | ✓ | IP `ThenAndNow_HasNoEye_AndADragMovesTheLine` (B1) | MD-110 |
| Sem olho «ver através» na linha do antes e agora (Q3) | ✓ | `KindCommandsRule` = `[slide_fade]`; `KindCommandsRuleTests`; IP `ThenAndNow_HasNoEye…`; md-11 (B1) | MD-230 |
| Na parede, deita-se por cima dos azulejos | n/a | é do §114 (bloco C) | MD-15, 575 |
| Um só deslizador entre a página do item e o cartão | ✓ | `ThenNowRule` | MD-581 |
| Editor 5.1 › Now (then & now) | ✓ | `MediaRecordRows` P + «now» | MD-110 |
| Dados: registo com as duas imagens (`then_now.now`) | ✓ | `MediaThenNow {now, …}` | — |
| Ícone «antes e agora» na barra de itens sai minúsculo (glifo de dados) | ~ | por corrigir no kit (U-MD6b parte 2) | MD-577 |
| Prova própria do then&now em teste | ✓ | IP `ThenAndNow_HasNoEye_AndADragMovesTheLine` (B1) | M6 |

- **Peças:** `TsCompare`, `TsSegmented`. **Código:** `Framework/Media/Runtime/Page/Pieces/` (`ThenNowPiece`), `ThenNowRule`
- **Editor:** 5.1 › Now (then & now). **Dados:** `data:then_now.now` no registo. **Settings:** —

## 112. Animação
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| A animação toca por cima da mesma imagem; só muda a linha de cima: barra de tempo + «Style» | ✓ | `AnimationOverlay`, `AnimationViewRule`; print (▶ + «0:09 / 0:20» + Style); sem pintor o quadro fica parado | MD-116, 139, 588 |
| Tocar em Animate arranca a 1.ª e desliza o painel até «Watch it come alive · N» | ✓ | IT `Animate_PlaysTheFirstOverThePicture_SwapsTheKindRow_AndScrollsThePanelToTheList`; `animate.scrolls_to_list` | MD-139, 153, 560 |
| Lista de animações com ▶/❚❚, «Again», loops / «plays once · 1755» | ✓ | `TsListRow` Expanded/Progress; `AnimationViewRule` | MD-559, 589 |
| Luzes da animação (md-08) | ✗ | adiado: `Painter` sem pintor; bloco D (§9.3) | MD-588, 632 |
| Ícone Animate animado (6 imagens, 0,9 s) | ✓ | `button.Animate(IconOf(…))` | MD-626 |
| Selecionado ✓ no Animate | ✓ | `slot.Strong = AnimateSelected`, `FormChecked` | MD-607 |
| Cor da família `animate` (`--ts-family-animate`) e barra | ✗ | §6 | MD-623, 632 |
| Editor 1.2.9 › Animate · 5.1 › Animation | ✓ | `animate-plays-first`, `animate-scrolls-to-list`, `animate-filter`, `animate-view`; `AnimateEditorRowsTests` | MD-560 |
| Dados `animation` | ✓ | `MediaAnimation {base, owner, preset, styles, loops}` | — |
| Peças `TsListRow`; ícone animado via `TsIconButton.Animate` (`TsAnimatedIcon` não é usado na Média) | ~ | `TsListRow` ✓ | MD-626 |

- **Peças:** `TsListRow`, `TsIconButton.Animate`, `TsTransport`. **Código:** `Framework/Media/Runtime/Page/` (`AnimationOverlay`), `AnimationViewRule`
- **Editor:** 1.2.9 › Animate · 5.1 › Animation. **Dados:** `data:animation`. **Settings:** —

## 113. Foto, pontos e ligações
| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| Números na imagem iguais aos do texto, na cor do número; lista fechada; tocar abre a linha e seleciona (vários abertos, realce no último) | ✓ | `TsPointMarker`, `PointOpenRule`; IP `APoint_OpensItsRowAndSelectsIt_SeveralStayOpen_TheHighlightOnTheLast_TheSameAgainCloses`; md-13 (B1) | MD-467, 664 |
| Foto larga enche a moldura; foto alta usa a altura toda | ✓ | `ItemFrameRule` | MD-614 |
| Moldura do ponto escolhido: sempre a moldura dourada do kit | ✓ | `PicturePiece` sem tinta própria; IP `APoint_OpensItsRow…` confere `--ts-wall-mark`; md-13 (B1) | MD-667, 671 |
| Um ponto pode levar a outro item (`opens`) e voltar (backlink) | ✓ | `BacklinkRule`, `PointTapRule`; `MediaPointRuleTests` | MD-336, 489 |
| Ligação cujo destino não existe: nomeia pelo nome do ponto, nunca um id; CTA «See the palace's 11» | ✓ | IP `ComingSoon_NamesTheLinksPoint_NeverAnId_AndItsCtaLandsOnTheGalleryInTheCard`; `short_name` em `PlaceData` (também §123) | MD-523, 689, 605 |
| Regiões em todos os tipos: caixa na foto; caixa + `time` no vídeo e animação; sítio no 360; nós no 3D | ~ | `MediaPoint.rect/time/at/yaw/pitch`; `RegionRectRule`; caixa na foto ✓; sem prova da marca na barra nem do realce no vídeo (§7.5) | MD-664 |
| Cor do ponto pelo número (paleta global B); sem linha Colour no Editor; «Shown» por fazer | ~ | `SurfaceRule.Category`; a linha Shown não existe (M4) | MD-663, 664 |
| Realce por item (points_look) | ✓ | substituído pelo realce único (21 Dez): `TsPointLayer` | MD-665 |
| Etiqueta do ponto (1.2.9 › Point label) | ✓ | `item-point-label` | — |
| Editor 5.1 › Points & links (linhas empilhadas) | ~ | `MediaPointRows` (PointsRow, LinkedFromRow); `MediaPointsRowTests`, `MediaPointChecksTests`; por mostrar ao developer | MD-459 |
| Dados `points` | ✓ | `MediaPoint` | — |
| Peças `TsPointLayer` (números + moldura dourada + número ao lado da moldura, uma peça do kit para foto, 3D e 360), `TsPictureLink` (a entrada usa-o; `TsOpenRow` não é usado) | ✓ | `PicturePiece`, `ModelPiece`, `PanoramaPiece` só chamam a peça; `PointMarkerPlaceRuleTests`; U-MD-B1-FIX | MD-582 |
| Pontos no tempo (vídeo/animação) e evento de parte («parte 2» no Mini ou na página) | ✗ | §7.5 (U-MD-B2) | MD-415, 437, 11 |

- **Peças:** `TsPointLayer` (com `TsPointMarker` e `TsShowFrame` por dentro), `TsPictureLink`.
- **Código:** `Framework/Media/Runtime/Rules/` (`PointTapRule`, `MediaPointRule`, `BacklinkRule`; `RegionRectRule` ainda no Cartão → U-CARD-TIDY), `Page/Pieces/PicturePiece`
- **Editor:** 5.1 › Points & links · 1.2.9 › Point label · (a fazer) Shown. **Dados:** `data:points` (`code:MediaPoint`); a cor vem do número (sem `data:color`); sem modo de realce por item. **Settings:** —

## 114. Item na parede
- **Peças:** `TsCommandRows`, `TsPanel`, `TsItemBar`.
- **Código:** o contentor do mundo (`Wall/Runtime/Panel/World/`: `PageItemLaid`, `PictureQuadContent`, `Object3DContent`; _world-container.md §19b); a Média só entrega os dados ao esqueleto (`TsItemPage.OpenIn`).
- **Editor:** 1.2.8 In the world · 5.1 › In the world. **Dados:** `data:spot`, `data:world`. **Prova:** `code:MediaItemPageSceneTests`, `code:MediaWorldPageSceneTests`.

## 115. Ecrã inteiro e transparência
- **Peças:** `TsCommandRows`, `TsSlider`.
- **Código:** `ItemFullRule` e `ItemSeeThroughRule` (kit: o `TsItemPage` mostra a chave e a régua só a um item Encaixar com sítio, U-WC2-6b; a Média só chama `Item.UseItem(id, imagem)`); o desenho no mundo é do contentor (`SeeThroughView`, _world-container.md R10); `ZoomPanRule`.
- **Editor:** 1.2.9 › Full screen commands. **Dados:** nada novo.
- **Prova:** `unity/md-15-full.jpg`; `MediaItemPageSceneTests` (`Full_…`, `TheMediaMini_XStopsTheSound_AndRemovesTheMini`), `SeeThroughSceneTests`.

## 116. Pousar na parede
- **Peças:** `CelebrateEffect`, `novo:TsDialog`. **Código:** `Services/Runtime/Ui/Effects/Celebrate/`, `Wall`.
- **Editor:** 1.2.7 › Celebration · 1.2.8. **Dados:** `data:app/world.json › placing.snap_overlap` (uma regra de encaixe pela sobreposição; contentor §20). **Prova:** `code:CelebrateEffectTests`.

## 117. Peça ao lado ou parede perdida
- **Peças:** `EdgeIndicatorView`, `TsNotice`. **Código:** `Wall/Runtime/Rules/World/`.
- **Editor:** 1.2.8 › Guiding to the place. **Dados:** nada novo. **Prova:** `code:ShowPathSceneTests`.

## 118. Página Animate
- **Peças:** `TsListRow`, `TsSegmented`, `TsAnimatedIcon`. **Código:** `AnimateGroupRule`, `OverTheWallRule`.
- **Editor:** 1.2.9 › Animate (Filter · View). **Dados:** `data:animation`. **Prova:** `code:MediaItemPageSceneTests`.

## 119. Animação a tocar na parede
- **Peças:** `TsTransport`, `TsReadAlong`, `TsListRow`. **Código:** `AnimationViewRule`, `PlaybackRule`.
- **Editor:** nenhum. **Dados:** nada novo. **Prova:** `code:MediaItemPageSceneTests`.

## 120. Texto com ligação para a parede
- **Peças:** `TsPictureLink`, `TsReadAlong`. **Código:** `Media/TsPictureLink.cs`, `Wall` (`WallShowTargets`).
- **Editor:** 1.2.6 · 1.2.5. **Dados:** nada novo. **Prova:** `code:ReadAlongSceneTests`, `code:ShowPathSceneTests`.

## 121. O Guia a mostrar uma peça
- **Peças:** `TsMini`, `TsShowFrame`. **Código:** `Media/Runtime/Show/` (`MediaShowTargets`); `WorldMediaRule.Takes`.
- **Editor:** 7.1. **Dados:** nada novo.
- **Prova:** `GuideShowSceneTests`, `MiniSceneTests`; `ShowPathSceneTests.TheHand_TapsTheBarItem…` (espera a página do item, U-NAV-CRUMB), `ShowPathSceneTests.TheGuidesLink_ToAPictureWithAWorldCell_…`, `MediaWorldPageSceneTests`.

## 122. Sair com a média a tocar
- **Peças:** `TsMini`, `TsTransport`. **Código:** `MiniPlayerRule`.
- **Editor:** 1.2.9 › Leaving while playing. **Dados:** só na sessão. **Prova:** `code:MiniSceneTests`.

## 123. Ainda não existe
- **Peças:** `TsEmptyState`, `TsIllustration`, `TsBadge`. **Código:** `LinkCheckRule`.
- **Editor:** 1.2.6 › States › Empty · 9.6. **Dados:** nada novo. **Prova:** `code:MediaItemPageSceneTests`.

## 124. Ajuda da primeira vez
- **Peças:** `TsDemoHand`, `novo:TsCountdownPill`. **Código:** ainda não existe (domínio Guidance).
- **Editor:** 7.4 Guidance. **Dados:** nada novo. **Prova:** teste a criar com o ecrã.

## 125. Entradas para a Média
- **Peças:** `TsMediaGrid` + `TsMediaTile` (por `MediaTileView`), `TsText`, `TsListRow` «Explore all», `TsAnimatedIcon` (uau), `TsDemoHand`.
- **Código:** `Card/Runtime/Blocks/Media/MediaPreviewView.cs`, `BlockStackBuilder.AddMediaBlocks`, `Media/Runtime/Rules/MediaHighlightsRule.cs`, `MediaTileView`, `MediaTileMotion`.
- **Editor:** 1.2.9 › Best of · 3.3.4 · 5.1 › Highlight ☆. **Dados:** `data:highlight`.
- **Prova:** `MediaEntriesSceneTests`, `MediaBestOfPrintsTests`.

## 126. Parede inteira
- **Peças:** `TsSlider`, `TsSegmented`, `TsPointMarker`. **Código:** `RegionLookupRule`, `MediaSets`.
- **Editor:** 3.1.8. **Dados:** `data:spot`. **Prova:** teste a criar com o ecrã.

# Apêndice B · Histórico
- **Plano da U-MD-B1 (21 Dez), passos:** (1) folhas de opções (a) e (b), maqueta | 4 looks → paragem; (2) kit primeiro: paleta de 8 cores de categoria no tema + moldura dourada universal, folha das 8 cores com contraste → paragem curta; (3) construir no esqueleto (§6) e aplicar §7, 9, 11, 13 (texto certo e sem olho, título + «Make it yours», lista fechada, ligação «3D · The palace in 3D», caminho na barra, cor por ponto + linha do Editor); (4) testes e linhas do Editor em falta; (5) prints md-06..13 nos 4 looks. Decisões já tomadas antes: Q1, Q2, Q3, lista fechada, «Make it yours» no fim, botões sem etiqueta.
- **Visto nos prints de 21 Dez e corrigido na B1:** vídeo sem «Make it yours»; 3D sem o título «The Ribeira Palace» nem «Make it yours», lista sem Parts; então-e-agora com o texto da foto («The royal procession…») em vez do seu («The palace stood where the square opens today»); a ligação «3D · The palace in 3D» do ponto 2 está feita (abaixo da meia altura do painel; `b1_sheet.jpg`).
- **U-MD10, por fazer na altura e feito na U-MD11:** barra de progresso e legenda do vídeo na peça (md-13); etiquetas das teclas na cápsula do Full (md-23); o Guia `m:1` abria a imagem errada (base do índice `m:`).
- **U-MD11:** «3D nunca» na impressora valeu até à U-MD-3D-WORLD (desde então o 3D também imprime). A lista de ligações da página do item (Q6) passou para a U-CL-CARD-WORLD.
- **Fila de dependências de 21 Dez:** U-KIT-CLEAN ✓ 7c65b96 (nomes antigos, cores no kit, catálogo, botões sem etiqueta, contraste); U-SETTINGS «plano feito d9ecb05, espera o sim» (depois U-SET1 ✓ 45a3202).
- **Escolhas do Arquiteto (21 Dez) sem nota dele, que ficaram:** bloco da Média a seguir aos Quick Facts, 3 mosaicos, o toque que abre a galeria (§10.6). Perguntas abertas de então: §16, §18 (fechadas pelas decisões de 22 Dez). Prints em falta de então: §10 planta, §26.
- **Estado por bloco (antes de 29 Dez):** A 63 ✓ · 2 n/a; B 77 ✓ · 16 ~ · 17 ✗ · 1 n/a (29 Dez «quase»); C «espera o contentor» (velho desde U-MD10/11/3D-WORLD).
- **Q5 da folha A** (tamanho do ponto do período, `unity/md-02b.jpg`) e **§3 molduras nas teclas sem luz**: fechadas pelos comentários de 22 Dez (§1.2, §1.3).
- **Decidido 28 Dez** (Cartão só com pré-visualizações) e **30 Dez** (U-CARD-PAGES, toque no herói): movidos para `_detail-card.md`.

# Em falta ou contraditório (30 Dez, reorganização)
1. **Onde vivem os registos:** resolvido (30 Dez, U-DATA-LFS, Q-DH16 tomado pelo líder da Vida da parede): `places/<id>.json › media` guarda só o conjunto do lugar; o registo vive numa só casa, a DH-16, `Apps/<Wall>/Data/media/<dono>/` (app, wall, zones/<id>, places/<id>). Os registos soltos de hoje mudam na U-PANO-READY. Campos novos: `record_contract.md`.
2. **Moldura do ponto:** o texto antigo do §13 («cor do ponto quando o visitante toca; dourada só com o Guia», MD-667/671) e a linha «moldura de câmara por parte» do 3D contradiziam o 🔵 21 Dez (sempre dourada): ficou o 21 Dez.
3. **Pontos no tempo:** a tabela do §13 dizia «ronda própria (U-MD7b)», a B1 (21 Dez) passou-os à U-MD-B2: ficou a B2 (§7.5).
4. **Galeria fora do caminho** (MD-567/638/677, testes `TheGallery_IsTheCardsOwnPage_NoPathLine…`, `TheGalleryPage_PutsTheCardsHead…`) vs 🔵 30 Dez (no caminho): os testes mudam na U-CARD-PAGES.
5. **Etiquetas das teclas:** 🔵 21 Dez «sem etiqueta» vs maquetas e U-KIT-ITEM: 🟢 «When they fit», à espera dele.
6. **U-MD-TIDY** não tem ficheiro de ronda: o âmbito do §5 junta BOARD, `_todo.md`, revisão 29 Dez e tour; falta o tamanho e a ordem final.
7. Por conferir: a lista de ligações da página do item (Q6 da U-MD11 → U-CL-CARD-WORLD ✓) foi mesmo feita? As «molduras nas teclas sem luz» (§3, folha A) e o Q5 deram-se por fechados pelos comentários de 22 Dez.
8. As 7 perguntas da auditoria C (`U-MD-C-AUDIT/gaps.md`) não estão aqui uma a uma; o estado de cada uma está por trazer.
9. Prints em falta: planta do 360 (maqueta), `md-02-gallery-wall.jpg` sem «● N», então-e-agora e animação na parede, reprint dos 7 tipos, §26 parede inteira, galeria e herói da U-CARD-PAGES.
10. `feature_check.py`: as tabelas são agora §101-§126 (`media 101-105` = a antiga `media 1-5`); contextos antigos que citam `_media.md S6` etc. apontam para os números velhos.
- **P6 · cópia das fontes (decidido 30 Dez):** `TileStories/SourceMedia` copiada para o OneDrive pessoal › `TileStories_backup/SourceMedia` (951 ficheiros, hashes iguais ao `sources.json`); cópia manual `robocopy /E` depois de média nova; nunca o projeto inteiro no OneDrive (Unity e `.git` não suportam pastas sincronizadas).
