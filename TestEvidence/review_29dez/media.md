# Média — revisão 29 Dez
Galeria · página do item (todos os tipos) · o item no mundo · Animate. Fontes: git log 25–29 Dez, `domains/media/_media.md` + `_todo.md`, auditorias C/D/E (`TestEvidence/rounds/U-MD-*-AUDIT/gaps.md`), BOARD, `_detail-card.md` R1–R7, prints das rondas.

## 1. Feito desde 25 Dez
| Ronda | O que mudou (visitante / developer) | Commit |
|---|---|---|
| U-WC2-6 | O sítio do item na parede marca-se no Editor (Place it / casar 3 pontos na Scene, «Best seen from», ▶ Stand here, avisos 9.6) | c47f0da (25) |
| U-KIT-ITEM | A página do item passa a ser uma peça do kit (`TsItemPage`): ecrã inteiro, divisor contínuo com ímanes, lista de pontos, lista Animate, painel escondido (⌃). A Média só entrega os dados. Demo 1.2.6 | 999e324 (25) |
| U-WC2-6b | See through = régua na página; a peça translúcida desenha-se no seu sítio da parede (ao vivo e parede plana); o fundo do Full vem do mundo | 3b7626d (25) |
| U-MD10 | A página do item abre **na parede** (foto, vídeo, então-e-agora, animação): peça nos azulejos, cápsula de teclas por baixo, painel em baixo; convite «On its tiles» | dee7542 (26) |
| U-MD11 | Com «Wall», a galeria **imprime as peças na parede** ao rolar a fita; tocar numa abre o item, as outras ficam fantasma até ‹; Full estreito larga palavras e depois teclas | 783fe41 (26) |
| U-MD-3D-WORLD | O **3D vai para a parede** como uma imagem: flutua sobre anel tracejado a rodar devagar, ou encaixa com 3 pontos; vídeo na parede com barra de tempo + placa de legenda (md-13); «See it here in 3D» do cartão usa o mesmo caminho | fc66c2b (26) |
| U-WALL-FLATCAM | Verificação: câmara ao vivo ↔ foto da parede sem duplicar a página (não reproduz; testes ficam) | ef4d1bd (26) |
| U-ITEM-BACK | O 1.º toque no ‹ do item volta sempre atrás (o toque já não vira pressão longa) | 8c4bc49 (26) |
| Decisão 28 Dez (ele) | O Cartão só mostra pré-visualizações da Média; todas as vistas de média antigas do cartão apagam-se | c3867af (28) |
| R1 U-CARD-MEDIA-DATA | Os blocos de média do cartão viram registos da Média (5 lugares, 11 registos novos, `media.items`) | 4a09609 (28) |
| R2 U-CARD-MEDIA-PREVIEW | No cartão a Média só aparece pela pré-visualização «Best of» (md-25); 8 vistas antigas apagadas; botões AR → Visit | 6456dba (29) |
| R3 U-CARD-AUDIO-MINI | Sem bloco «Guia áudio»: o áudio do lugar é a linha de áudio da Média (md-04); sair com som → Mini da Média, ⌃ volta ao mesmo ponto (md-24) | 813bc55 (29) |
| R4 U-CARD-ELEMENT-TAPS | Imagem/par/carrossel de uma história abre a página do item da Média do seu ficheiro; vídeo da história = mosaico mudo da Média que abre o item | b5c661b (29) |
| R6 U-CARD-FULLVIEW-PAGE + REPOINT + SHOW-FIX | O `d:` do Guia abre a página do item da Média com cantos dourados no pormenor (sem zoom no cartão); com a página já aberta vai direto; o Guia aponta mosaicos do Best of | e58f5b3 · 50e539e · be9ef6a (29) |
| R7 U-CL-CARD-3-C | Botão «Media» da barra do cartão conta os registos do lugar | 260c1de (29) |

## 2. Prints (img/media-NN.jpg)
- **01** · [MAQUETA] md-01 | [APP UNITY] 29 Dez R3 · Galeria no cartão. **O que avaliar:** 1.º mosaico grande, rótulos «Then & now / Video · 0:55», linha de áudio no fim. **Estado:** ~ linha de áudio sem miniatura nem «3:11 · 3 chapters»; vídeo não fica alto (não começa a fila).
- **02** · [MAQUETA] md-25 (só a esquerda) | [APP UNITY] 29 Dez R2 + SHOW-FIX · Best of no cartão. **O que avaliar:** 1 grande + 2, «Explore all N», posição a seguir aos factos; cantos dourados do Guia num mosaico. **Estado:** ~ escolhe vídeo/then&now/foto (estrela) em vez de animação/3D/360 da maqueta; sem chip «Comes alive · 3».
- **03** · [MAQUETA] item-aspeto | [APP UNITY] 25 Dez U-KIT-ITEM, 4 looks · Página do item (foto). **O que avaliar:** um só vidro (palco + teclas), andar do tipo afundado à largura toda, painel com pega e ⌄. **Estado:** ~ teclas sem etiqueta (a maqueta tem «Animate · 3 / Compose / On the wall / Full»); última linha do painel cortada em baixo.
- **04** · [MAQUETA] md-16 | [APP UNITY] 25 Dez (toque) · 29 Dez (Guia) · Pontos e ligação. **O que avaliar:** cor por número, aro + linha azul no escolhido, moldura/cantos dourados, «3D · The palace in 3D». **Estado:** ✓ pontos e cantos; ✗ «m_anim_1 / m_anim_2» (ids) como nomes de animação; ✗ mosaico em branco na barra de itens (29 Dez); ~ linha «left» cortada no topo do painel.
- **05** · [MAQUETA] md-08 | [APP UNITY] 25 Dez · Animate dentro da página. **O que avaliar:** barra de tempo + «Style», lista «Watch it come alive · 3» com a que toca. **Estado:** ~ lista e controlo ✓, mas a imagem fica parada (sem luzes: bloco D); «the chapel.» cortado no topo do painel.
- **06** · [MAQUETA] md-23 | [APP UNITY] 25 Dez · Ecrã inteiro e painel escondido. **O que avaliar:** cápsula de teclas, só ‹ e ⌃ depois de 2 s, pontos sempre à vista. **Estado:** ✓ (teclas sem etiqueta, como em 03).
- **07** · [MAQUETA] md-03 | [APP UNITY] 21 Dez (Ribeira) e 29 Dez (vídeo vindo do cartão) · Vídeo. **O que avaliar:** fila de capítulos sob a imagem, barra de tempo, CC, «CHAPTER n OF N». **Estado:** ~ 21 Dez ✓ com capítulos; ✗ 29 Dez sem fila de capítulos (dados têm 3) e barra de tempo quase invisível (só o ponto); ✗ mosaico em branco na barra de itens.
- **08** · [MAQUETA] md-04 | [APP UNITY] 29 Dez R3 · Áudio. **O que avaliar:** ondas, «Words» ligado, frase lida acesa no painel. **Estado:** ~ sem capa no centro (registo sem poster), sem «TRANSCRIPT · CHAPTER 2», último mosaico da barra em branco.
- **09** · [MAQUETA] md-05 | [APP UNITY] 21 Dez · 3D no ecrã. **O que avaliar:** «Drag to turn», «Parts · 4 / Tour · 4», título e lista fechada. **Estado:** ~ igual em estrutura; ⚠ sem print desde o esqueleto (25 Dez); miniaturas dos pontos e da barra = discos vazios/glifos.
- **10** · [MAQUETA] md-06 | [APP UNITY] 21 Dez · 360°. **O que avaliar:** «Turn with the phone», «Chapel ›», mini-planta. **Estado:** ~ sem botão «Plan» nem planta do autor (✗ decidido, por fazer); ⚠ sem print desde o esqueleto.
- **11** · [MAQUETA] md-07 | [APP UNITY] 21 Dez e 28 Dez · Então e agora. **O que avaliar:** anos de cada lado, Slide‖Fade, texto certo do painel. **Estado:** ✓ 21 Dez; ✗ 28 Dez `castle_then.jpg` como título (regra do título).
- **12** · [MAQUETA] md-31 | [APP UNITY] 26 Dez U-MD10 · Item na parede + See through. **O que avaliar:** peça com moldura sobre os azulejos, cápsula por baixo, régua See through. **Estado:** ~ sem pontos numerados na peça nem etiqueta «its spot · 1662»; vídeo a flutuar ✓.
- **13** · [MAQUETA] md-02 | [APP UNITY] 26 Dez U-MD11 · Galeria impressa na parede. **O que avaliar:** fita «10 media · ● 5 on the wall», peças a sair ao rolar, as outras fantasma com o item aberto. **Estado:** ~ a 1.ª peça encaixada fica muito pequena; peças impressas sobem até à barra de topo (BOARD).
- **14** · [MAQUETA] md-27 | [APP UNITY] 26 Dez · 3D na parede. **O que avaliar:** anel tracejado ao pé, sem moldura, cantos dourados só ao encaixar. **Estado:** ✓ (fundo negro/rasgado = scan da sala de testes ao vivo, não defeito).
- **15** · [MAQUETA] md-13 | [APP UNITY] 26 Dez · Vídeo a tocar na parede. **O que avaliar:** barra de tempo no bordo de baixo da peça, legenda numa placa logo acima. **Estado:** ~ peça ~56 % da largura vs ~88 % na maqueta; sem «CHAPTER 2 OF 4».
- **16** · [MAQUETA] md-24 | [APP UNITY] 29 Dez R3 · Mini da Média ao sair com som. **O que avaliar:** capa, «10 of 10 · 0:03», ❚❚, ⌃, Azu. **Estado:** ~ capa vazia (ícone de auscultadores) quando o registo não tem poster.
- **17** · [DEMO UNITY] tab App 1.2.6 «Item page», 25 Dez · O esqueleto do kit. **O que avaliar:** repouso, pontos, Animate, painel no mundo. **Estado:** ~ no estado «pontos» o palco não mostra os números nem a moldura.

## 3. Decisões a confirmar
**Tomadas pela recomendação (ainda não viste):**
1. Best of logo a seguir aos Quick Facts, 3 mosaicos (1 + 2), tocar em qualquer parte abre a galeria (§25) → **02**.
2. O cartão já não tem blocos de média do autor; «Show on the wall» e «See it here in 3D» passam para Visit (R2, perg. 1 e 3) → **02**.
3. Áudio do lugar = linha de áudio da Média; minimizado com som mostra a cara do som, sem som a do lugar (R3) → **01, 16**.
4. Imagem de história sem registo na Média não abre nada (R4, perg. 4) → **07**.
5. `d:` do Guia = página do item da Média com cantos dourados, nunca zoom no cartão (R6) → **04**.
6. 360 e áudio ficam no ecrã (não vão à parede); foto, vídeo, então-e-agora, animação e 3D vão (U-MD10/3D-WORLD) → **12, 14**.
7. Galeria na parede: 1.ª peça ao abrir, mais ao rolar; item aberto põe as outras fantasma; 2.ª peça no mesmo sítio flutua (U-MD11) → **13**.
8. 3D na parede: 20–60 % do lado curto fora do sítio, anel elipse ao pé, sem moldura, volta em 30 s, cantos dourados = sítio (U-MD-3D-WORLD) → **14**.

**Abertas (rec. entre parênteses):**
9. **Etiquetas nas teclas do item:** decidido 21 Dez «sem etiqueta», mas as maquetas e o seguimento da U-KIT-ITEM pedem «Animate · 3 / Compose / On the wall / Full» (rec.: com etiqueta quando cabe, regra «When they fit» do kit) → **03, 06**.
10. Título do item sem nome nem legenda curta (rec.: 1.ª frase da legenda, senão o tipo; nunca o ficheiro) → **11**.
11. Nome do registo por língua, como `panorama.name` (rec.: sim; corrigir ajuda 5.1 › Name) → **04**.
12. Legenda por conjunto quando o mesmo ficheiro serve 2 lugares (Castle Keep vs castelo) (rec.: uma por registo até haver caso real).
13. Luzes da animação e cor da família Animate → bloco D (rec.: manter lá) → **05**.
14. Token `--ts-soon-ink` para a pílula «Coming soon» (rec.: sim, tom da maqueta md-17).
15. Verbo vazio no mundo: o Editor diz «Not in the world», o runtime faz «auto» (rec.: alinhar ao Editor).
16. Chaves «Audio Overlap» e `audio_android_output_poll` saem do cartão para as definições da Média (rec.: no fecho das Definições).

## 4. Estado do domínio — **aberto** (A fechado; B e C quase; D por fazer)
Por tipo (ecrã · parede):
| Tipo | Ecrã | Parede | Falta |
|---|---|---|---|
| Foto | ✓ | ✓ encaixa/flutua, See through | pontos na peça e etiqueta do sítio (md-31) |
| Vídeo | ~ | ~ barra + legenda ✓ | fila de capítulos nos vídeos vindos do cartão; tamanho da peça; Continuar / capa / «começa em» |
| Áudio | ✓ (29 Dez) | fica no ecrã | capa do Mini e do palco sem poster; `MediaService.Holding` nunca limpo; duração/capítulos na linha |
| 3D | ~ (print 21 Dez) | ✓ | modelo leve (< 8 MB) para a lâmpada; moldura de câmara por parte; retomar tour |
| 360 | ~ (print 21 Dez) | fica no ecrã | botão «Plan» + planta do autor (`media.plans`, `on_plan`); retomar |
| Então e agora | ✓ (print 21 Dez) | ? (código aceita, sem print) | print na parede |
| Animação | ~ lista toca, imagem parada | ✗ | luzes (pintor), cor da família, página Animate (md-14), parede a tocar (md-29), dados de rascunho (G-D1..D7) |

Por ordem de importância:
1. **Bloco D Animate** inteiro por fazer (luzes, página md-14, parede a tocar md-29, cor da família).
2. **Sem prints de 3D, 360 e então-e-agora no ecrã desde o esqueleto** (25 Dez); nenhum print de então-e-agora/animação na parede.
3. Defeitos vistos: ids como nomes (`m_anim_1`), título = nome do ficheiro, mosaico em branco na barra de itens, linha cortada no topo do painel (falta o desvanecer), fila de capítulos em falta, barra de tempo quase invisível.
4. **B2** (espera Definições): lembrar escolhas do visitante, «Continue / From the start», capa e «começa em», planta do 360, pontos no tempo do vídeo.
5. Bloco E: pílula «on the wall» no About (md-15), ler sozinho, ajuda da 1.ª vez (Guidance), §26 parede inteira (sem print).
6. Telemóvel deitado com o painel ao lado; parede perdida/encaixe (§16–17) são do contentor, sem print da Média.
7. Doc: a tabela «Estado por bloco» do `_media.md` está velha (C diz «espera o contentor», mas MD10/11/3D-WORLD já fizeram o essencial).

## 5. Próximo sugerido
1. **U-MD-TIDY (S/M):** regra do título, nome por língua, fila de capítulos, mosaico em branco, desvanecer do painel, decisão das etiquetas → e **reprint dos 7 tipos no ecrã e na parede, 4 looks** (fecha B e C).
2. Depois **bloco D Animate** — encaixa com o domínio «marcadores, regiões e animações no mundo» que estás a pensar: o pintor das luzes e a parede a tocar são o mesmo motor.
3. B2 (Continuar/capa/planta) só depois das Definições (U-SET2/3).
