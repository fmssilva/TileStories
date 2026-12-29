# Cartão (detail card) · revisão 29 Dez
Doc: `proj_guides/domains/detail-card/_detail-card.md` (plano R0–R10). R8 (U-CL-CARD-3-D) **a correr agora**, sem prints finais: não entra aqui.

**Decisão de 28 Dez («o cartão só mostra blocos de pré-visualização da Média; um toque abre a página da Média; as vistas de média/item do cartão saem») — verdadeira no código.** Não há nenhum ficheiro nem referência a GalleryBlockView, Zoom/Hotspot/Video/BeforeAfter/ModelTurntable/Panorama/PreviewBlockView, PictureViewer, ZoomPanSurface, VideoPanel, AudioGuideBlockView, CardAudioCoordinator, OpenTakeover. Em `Card/Runtime/Blocks/Media/` ficam só `MediaPreviewView` + `RetiredMediaBlocks` (a lista dos tipos que saltam ao ler e saem ao gravar). Sobras: `BlockMediaRule` (Parede) ainda lê `zoom_image` (→ ronda da Parede); o «See it here in 3D» ainda não abre a página 3D da Média (ficou para depois).

## 1. Feito desde 25 Dez
- **U-CL-CARD-2** (27 Dez, 2008d05): a cabeça do cartão (✕ · título · ⌄ · menu) passa a ser a barra de topo do kit; a faixa opaca e o ✕ solto saem; ícones do cartão por função.
- **U-CL-CARD-SHEET** (27 Dez, 657c87e): o cartão é a folha do kit com paragens Peek/Half/Full (arrasto, mola); o rolar é o do kit.
- **U-CL-CARD-MOTION** (27 Dez, 7ae1359): ‹ do telemóvel fecha o cartão pelo caminho da app; «Reduzir movimento» só pela definição da app (a do cartão saiu).
- **U-CL-CARD-WORLD** (28 Dez, 7a8dc81): o cartão na parede (tablet) abre pelo contentor do mundo; ‹ → Mini; o realce do Guia («show») pelos ajudantes do kit; chips dos vizinhos do kit.
- **U-ICONS-CARD** (28 Dez, fc9b46c): 9 ícones novos no registo do kit (time, tickets, timeline, chat…); o cartão só pede funções.
- **U-CL-CARD-3 A→E2b** (28 Dez, a3d10cd…6a0a835): todos os blocos próprios (About, Stories, Games, Visit, Meta, elementos, texto das histórias) redesenhados só com peças do kit; peças novas TsRingMark, TsReadingLight, TsPageLink, TsAxis, TsListRow.Value; tamanhos de texto pelo tema.
- **R1 U-CARD-MEDIA-DATA** (28 Dez, 4a09609): o que os blocos de média guardavam passou para os registos da Média; 5 lugares com lista `media.items` explícita (11 registos novos).
- **R2 U-CARD-MEDIA-PREVIEW** (29 Dez, 6456dba): o cartão só mostra a Média pelo Best of (md-25); 8 vistas do autor e seus testes apagados; RA → secção Visit.
- **R3 U-CARD-AUDIO-MINI** (29 Dez, 813bc55): sem bloco «Guia áudio»; o áudio do lugar é a linha de áudio da Média → página md-04; sair com som → Mini da Média (md-24); minimizado sem som = cara do lugar (dc-06).
- **R4 U-CARD-ELEMENT-TAPS** (29 Dez, b5c661b): imagem/par/carrossel de uma história → página do item da Média (sem registo: nada); vídeo da história = mosaico mudo em ciclo que abre o item; visualizador próprio apagado.
- **R6 U-CARD-FULLVIEW-PAGE** (29 Dez, e58f5b3): «Read the story ›» abre a página do kit (TsScrollPage.Over) com os chips dos irmãos e deslizar para o lado; o `d:` do Guia abre a página do item com cantos dourados (já não faz zoom dentro do cartão).
- **U-CARD-TESTS-REPOINT** (29 Dez, 50e539e) + **U-CARD-SHOW-FIX** (29 Dez, be9ef6a): testes do Guia apontam à pré-visualização; `d:` com o item já aberto vai direto ao pormenor; o Guia pode marcar um mosaico do Best of.
- **R7 U-CL-CARD-3-C** (29 Dez, 260c1de): navegação = barra (TsNavBar) + bloco «Contents»; 7 navegações alternativas e o menu apagados; botão Média conta os registos do lugar; chip do tempo e chip do modelo posto do kit; corrigido: o salto da barra abria a página no fim.

## 2. Prints
- `img/cartao-01.jpg` · [MAQUETA] dc-02 | [APP UNITY] Full, 4 looks · R7, 29 Dez · **O que avaliar:** barra de topo (✕ · disco · ⌄ sobre o herói), herói, painel do Guia, faixa de azulejos. · **Estado:** ~ a maqueta mostra o cartão já rolado (título na barra); o disco Ecrã‖Parede da maqueta é no Unity um ícone de mapa; o título fica só no herói até rolar (decidido DC-312).
- `img/cartao-02.jpg` · [MAQUETA] dc-15 | [APP UNITY] About + barra (hoje «raised», opção «pill») · R7, 29 Dez · **O que avaliar:** a secção escolhida na barra (pergunta dc-15) e os factos. · **Estado:** ✗ «Its life»: «today» cortado à direita («t…») nos 4 looks; ~ 6 factos vs 2 na maqueta (são dados); ~ o nome do marcador da parede («Ribeira Pa…») vê-se através do papel no Premium claro; ~ texto do bloco seguinte lê-se através da barra; pílula: ✗ escura e cortada (R8 corrige).
- `img/cartao-03.jpg` · [MAQUETA] dc-01 | [APP UNITY] Half, chip do tempo, chip do modelo posto · R7, 29 Dez · **O que avaliar:** a folha a meio ecrã, o chip «In 1755 ×» sob o painel do Guia, o chip «Placed by the wall». · **Estado:** ~ o print Half do Unity está rolado até ao About (não mostra o herói como o dc-01); chips ✓ no sítio.
- `img/cartao-04.jpg` · [MAQUETA] md-25 | [APP UNITY] Best of → item → ‹ → galeria · R2, 29 Dez · **O que avaliar:** o bloco «MEDIA · 10» (1 grande + 2, frase, «Explore all 10 ›»), o toque, o regresso ao mesmo scroll, a galeria com ⌄. · **Estado:** ~ falta o mosaico «Comes alive» (uau) e o 3D·360 em pequeno porque este lugar não os tem; título do item = nome do ficheiro «paco_before_1755.jpg» ✗ (regra do título → Média).
- `img/cartao-05.jpg` · [APP UNITY] linha de áudio, página do áudio, Mini com som | [MAQUETA] md-24, dc-06 | minimizado sem som 4 looks · R3, 29 Dez · **O que avaliar:** o Mini (capa, título, ❚❚, Azu, ⌃) e a cara do lugar no Mini. · **Estado:** ~ capa do Mini em branco (sem poster → Média); linha de áudio sem duração/capítulos do md; Mini sem som ✓ como dc-06.
- `img/cartao-06.jpg` · [APP UNITY] cartão quase vazio (Feira da Ladra) Half e Full · R3, 29 Dez · **O que avaliar:** o painel «Ask me about…» sobre o herói. · **Estado:** ✗ o nome do lugar fica fantasma e cortado por baixo do painel; abridor «About» sem conteúdo (R8 S7 corrige, sem print final ainda).
- `img/cartao-07.jpg` · [MAQUETA] dc-14 | [APP UNITY] bloco História · R6, 29 Dez · **O que avaliar:** o bloco História (imagem, sobretítulo, título, 3 linhas, botões, «Read the story ›», «Stories here»). · **Estado:** ✗ faltam «Watch» e «Tell it on the wall» e a lista «STORIES HERE»; ~ «Read the story · 4 min» com disco em vez de chevron; a barra acende «About» com a História à vista; a marca do mapa da parede vê-se através do papel.
- `img/cartao-08.jpg` · [APP UNITY] vista cheia de uma história, 4 looks · R6, 29 Dez · **O que avaliar:** a cabeça da página (✕ ‹ + chips dos irmãos), capitular. · **Estado:** ~ parada, a barra só tem ✕ e ‹ (sem título nem caminho, ao contrário da demo 10) → kit.
- `img/cartao-09.jpg` · [APP UNITY] toque numa imagem/vídeo de história → item da Média → ‹ · R4, 29 Dez · **O que avaliar:** o vídeo da história como mosaico mudo com «0:54», a página do item, ‹ volta à mesma linha. · **Estado:** ✓.
- `img/cartao-10.jpg` · [DEMO UNITY] TsScrollPage.Over + Turns (Pages) · R6, 29 Dez · **O que avaliar:** cabeça com título + caminho, chips fixos, pé «Next/Previous». · **Estado:** ✓ (no Premium escuro, o 2.º print mostrava o título da 1.ª página → kit).
- `img/cartao-11.jpg` · [MAQUETA] wp1/ot1 | [APP UNITY] cartão na parede: abrir, trocar, borda, burst, realce, chip · CARD-WORLD, 28 Dez · **O que avaliar:** o painel na parede e o Mini por baixo. · **Estado:** ~ a maqueta mostra «Stories here» no painel; Unity mostra os factos; não visto no aparelho.
- `img/cartao-12.jpg` · [DEMO UNITY] folha de opções: traço do anel (0,06 · 0,035 · 0,1) e luz de leitura (hoje · mais larga · cor) · CARD-3 A, 28 Dez · **O que avaliar:** qual anel e qual luz. · **Estado:** decisão (ver §3); a R8 já aplica a recomendação.
- `img/cartao-13.jpg` · [APP UNITY] Guia `d:` na página do item (cantos dourados) + marca num mosaico do Best of · SHOW-FIX, 29 Dez · **O que avaliar:** cantos dourados no pormenor certo; mosaico 3 marcado. · **Estado:** ✓ (dc-09: o aspeto vive agora na página do item).
- `img/cartao-14.jpg` · [APP UNITY] texto das histórias antes/depois (lista, nota, citação, capitular) · E2b, 28 Dez · **O que avaliar:** nota «What was inside» (barra + painel), capitular que segue o tamanho do texto. · **Estado:** ✓.
- `img/cartao-15.jpg` · [DEMO UNITY] ícones do cartão por função · ICONS-CARD, 28 Dez · **O que avaliar:** `timeline` (fraco a 20 pt) e `jump_to` (≈ download). · **Estado:** ~ por decidir.

## 3. Decisões a confirmar
1. Blocos de média do autor saem; só Best of/faixa/uau + ☆ (pergunta 1) — tomada (R2) → `cartao-04`.
2. As 7 navegações alternativas e o menu apagados; «Next Up» fica linha «later» no Editor (pergunta 2) — tomada (R7) → `cartao-02`.
3. «Show on the wall» e «See it here in 3D» passam para a secção Visit (pergunta 3) — tomada (R2); o 3D ainda não abre a página 3D da Média.
4. Imagem de história sem registo na Média não abre nada (pergunta 4) — tomada (R4) → `cartao-09`.
5. Campos sem casa no registo saem (`fit`, `auto_spin`, `before/after_label`) e a legenda do registo ganha à do bloco — tomada (R1).
6. Minimizado com som: o Mini mostra o som da Média (não a cara do lugar) — tomada (R3) → `cartao-05`.
7. Mostrar: só `d:` abre a página do item; `m:`, `@area` e pontos ficam com cantos na imagem do cartão, sem zoom — tomada (R6) → `cartao-13`.
8. **Pílula escolhida da barra = dc-15** (pílula clara no tom do acento, disco na cor da secção) em vez do disco «raised» — rec., a R8 está a fazê-la → `cartao-02`.
9. **Anel 0,1 e luz de leitura mais larga + cor da família** — rec., a R8 aplica → `cartao-12`.
10. Barra: ficam Guide·About·Stories·Media·Games·Visit até existir o Animate (pergunta 5, Nav bar) — aberta, rec. a do print.
11. Ícones `timeline` e `jump_to`: desenhos novos? — aberta → `cartao-15`.
12. DC-332 «See it as» = termos `interest` da parede (provisória 14 Dez) + maqueta da fila — aberta, antes da R10.
13. «Watch» do bloco História: o que abre (vídeo da Média ou visita do Guia) — aberta → `cartao-07`.

## 4. Estado do domínio — quase (≈ 75 %)
Feito: folha, cabeça, motion/Back, parede, ícones, todos os blocos no kit, Média só por pré-visualização, áudio/Mini, toques nas imagens, vista cheia, Guia a mostrar, navegação. Falta, por ordem:
1. **R8 (a correr):** papel = superfície do kit, luz de leitura, `CardTokens.uss` apagado (já apagado no disco, por commitar), pílula dc-15, cartão quase vazio (`cartao-06`), `Gesture.Watch`.
2. **R8b U-CL-CARD-3-D2:** lavagem de secção `TsWash`, limpeza das baselines do cartão.
3. **Bloco História como dc-14:** «Watch», «Tell it on the wall», «Stories here» não existem no Unity (sem dono de ronda: a BOARD manda para R9/R10).
4. **R9 herói até à faixa** (DC-329, dc-03) e **R10 «See it as»** (sem maqueta, sem código: `LensBarView` não existe).
5. Defeitos vistos: «today» cortado em «Its life» (`cartao-02`); marca/nome da parede a ver-se através do papel no Premium claro (`cartao-02`, `07`); vista cheia sem título na barra (`cartao-08`); título do item = nome do ficheiro (`cartao-04`, Média); capa do Mini em branco (`cartao-05`, Média); a barra acende a secção errada com a História à vista (`cartao-07`, a confirmar com a linha de leitura).
6. «See it here in 3D» → página 3D da Média; `BlockMediaRule` ainda lê `zoom_image`; «Learn more» e «Suggest a correction» do pé por conferir (dc-13/DC-14).
7. Por ver no aparelho: cartão na parede, multi-toque.

## 5. Próximo sugerido
Fechar R8 → R8b e tirar a montagem final `card_blocks.jpg` (dc-02/13/14/15, 4 looks) para ele aprovar de uma vez; depois uma ronda S «bloco História como dc-14» (Watch/Tell/Stories here) antes de R9/R10, que ficam à espera da maqueta «See it as».
