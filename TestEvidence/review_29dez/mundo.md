# Contentor no mundo + Parede + On tap (chave `mundo`) · revisão 29 Dez
Fontes: `git log` 25-29 Dez, `domains/world-container/_world-container.md` (§19, §19b, §19c, §20-§20i), `domains/ontap/_ontap.md` + `_todo.md`, `BOARD.md`, `domains/rondas/skin_final.html`, `_4.1.8_Markers_And_Regions_Design.md`, `_4.1.4_Wall_Life_Spec.md`, `design_review/decisions/wall-markers.md`, `kit_use_audit.md`, prints em `TestEvidence/rounds/`.
Nota: as demos do mundo correm em 2 salas de teste: o **Panorama** (parede de azulejo plana) e a **LivingRoom** (uma sala 3D digitalizada, por isso aparecem manchas cinzentas e pretas atrás das peças). Isso é o cenário de teste, não é defeito da app.

## 1. Feito desde 25 Dez (dia 24: camadas do mundo LAYERS-1 06cb5ba = uma só porta para a profundidade e a ordem)
| Ronda | O que mudou (visitante/developer) | Commit |
|---|---|---|
| U-WC2-8f2 | várias peças = **parede de quadros**: a principal fica, as outras a 80/60 %, no mínimo 3 cm, em camadas à frente; Editor 5.1 «Size in the world» · «Frame in the world» | d2caa67 |
| U-WORLD-FACES | **paredes em U e redondas**: cada marcador, peça e painel fica à frente do seu troço de parede, também depois de uma esquina | 7fb55e3 |
| U-WC2-SELECT-1 | **o que fica visível** quando falta espaço: fixa › recém-chegada › principal › mexidas à mão › pela importância do bloco › a mais antiga volta primeiro | b020db8 |
| U-WC2-8i | **boneco 3D da posição** do visitante: 7 estados (esq., dir., longe, perto, diagonal, chegada dourada ✓, Toward) | df42aab |
| U-WC2-8d | **parede perdida v2**: esvai ao fim de 1 s, a pergunta ao fim de 2 s (1× por lugar), «Wall found» verde durante 4 s, cantos do scan | 535ee33 |
| U-WC2-8j | as pílulas «Move this way» e «A step back from the wall» passam para **junto do boneco**, já não ficam no topo | 06d9e90 |
| U-WC2-8e | **planta da parede** em cima à direita quando se aponta para fora ≥ 1 s (parede à escala, o visitante e o cone de visão) | 12fd961 |
| U-WC2-6 | Editor: **sítio do item na parede** com «Place it» (pegas na Scene) ou «Match 3 points», «Best seen from» + «Stand here», avisos 9.6 | c47f0da |
| U-WC2-6b | **See through** (régua de transparência; ao vivo sobre a câmara, offline sobre a foto); fundo do ecrã inteiro (câmara ao vivo, foto desfocada offline) | 3b7626d |
| U-WC2-7 | **pele**: todos os valores de aspeto passam a tokens; moldura A (cantos redondos, sombra, dourado na escolhida); Editor 1.2.8 Skin | 7bf8118 |
| U-WC2-7b | **folha de opções da pele** (6 escolhas) na página de revisão, com prints como as maquetas | b1598c1 · bf44a26 |
| U-CL-WALL-WORLD | **On tap pelo contentor** (uma chamada só): linha, entrada e saída, painel levantado ≤ 12 cm, encostado à borda (2 m apertado, 4 m pequeno), o Azu sai do caminho, ‹ fecha o On tap primeiro | a616828 |
| U-CL-GUIDE-WORLD | **Azu filho do lugar**: anda com o lugar, moldura do lugar escolhido, rasto num só relógio, sai do caminho quando há pouco espaço | edacc2d |
| U-MD-3D-WORLD | **3D no mundo**: modelo a flutuar sobre um anel ou encaixado por 3 pontos, vira-se para o visitante, sem moldura (cliente Média, desenho do contentor) | fc66c2b |
| U-WALL-FLATCAM | parede plana (foto) ↔ câmara: os 2 defeitos não se repetem, ficaram testes | ef4d1bd |
| U-CL-WALL | **aspeto do On tap** passa para a peça do kit `TsPlaceFloat` (painel Premium, balão Playful); etiqueta do marcador já não aparece espelhada | 31ce39f |
| U-ONTAP-SEAT | um toque no painel já não se perde: o painel não muda de sítio debaixo do dedo; o Azu deixa de «empurrar» o painel no Playful | 962251f |
| U-CL-CARD-WORLD | **cartão na parede (tablet)** pelo mesmo contentor: «Parede» troca o On tap no mesmo painel, ‹ volta ao Mini, realce do «show» (barra/anel/zoom) pelos Helpers | 7a8dc81 |
Clientes do mesmo contentor, contados no domínio Média: U-MD10 (página do item no mundo, dee7542) e U-MD11 (galeria impressa na parede, 783fe41).

## 2. Prints (`img/mundo-NN.jpg`)
- **01** · [MAQUETA ot5 | APP UNITY] On tap aberto · U-CL-WALL 26 Dez. **O que avaliar:** o painel Premium (vidro, foto no topo, 4 botões) e o balão Playful contra a ot5. **Estado:** ~ Premium igual. No Playful o balão é **mais pequeno**, **sem subtítulo** e com faixa dourada no título (a ot5 não tem faixa).
- **02** · [APP UNITY] On tap a 4 m (forma pequena), ao lado de uma peça pousada, apontado para fora · U-CL-WALL. **O que avaliar:** a forma pequena com chevron e brilho; o painel ao lado da peça sem a tapar. **Estado:** ~ em Away o **mini-mapa tapa o canto do painel** (ver os dois Premium); o brilho da borda é uma mancha grande.
- **03** · [MAQUETA | APP UNITY] Faixa do título no Playful, de perto · U-CL-WALL. **O que avaliar:** a faixa dourada e o tamanho do balão. **Estado:** ~ falta a tua decisão (ver §3).
- **04** · [APP UNITY] Playful antes/depois da U-ONTAP-SEAT · 27 Dez. **O que avaliar:** onde fica o Azu. **Estado:** ✗ no «depois» o **Azu fica em cima do título do balão** (seguimento do Guia).
- **05** · [MAQUETA wp1 | APP UNITY] Cartão na parede, tablet, Premium claro: aberto · troca · borda · forma pequena · barra de realce · zoom · chip · U-CL-CARD-WORLD 28 Dez. **O que avaliar:** o cartão preso à linha e o realce dourado (barra/anel). **Estado:** ~ o cartão do Unity mostra os factos em vez da lista «Stories here» da maqueta (é o conteúdo do Cartão, não o contentor). O burst só foi provado com a célula a 2,5 m.
- **06** · [APP UNITY | MAQUETA dc-12] Azu no mundo: casa · a andar · moldura · On tap · com pouco espaço, Premium e Playful claros · U-CL-GUIDE-WORLD 26 Dez. **O que avaliar:** a moldura dourada do lugar escolhido e o Azu que nunca tapa o painel. **Estado:** ✓ comportamento certo. As etiquetas grandes «The Camera» são o aspeto antigo dos marcadores (domínio seguinte).
- **07** · [MAQUETA md-23/wc2 s6 | DEMO UNITY] See through e fundo do Full · U-WC2-6b 25 Dez. **O que avaliar:** a régua «See through» e o fundo desfocado (offline) contra a câmara (ao vivo). **Estado:** ~ o título da demo aparece como «**m_see**» (o id em vez do nome: dado da demo); a peça ao vivo fica sobre a sala 3D.
- **08** · [MAQUETA FINAL | APP UNITY] Moldura A das fotos no mundo · U-WC2-7b 26 Dez. **O que avaliar:** cantos redondos, sombra, a escolhida a dourado. **Estado:** ~ o dourado e o brilho estão um pouco **mais finos** do que na maqueta (rec.: afinar no tablet).
- **09** · [DEMO UNITY] Folha da pele, escolha 6: texto do cartão no Playful claro (1,0:1 · 1,5:1 · 8,5:1) · U-WC2-7b. **O que avaliar:** a legibilidade do título. **Estado:** ✗ hoje 1,0:1 (não se lê); a rec. «vidro mais tingido» ainda não foi aplicada. As outras 5 folhas estão em `proj_guides/domains/rondas/skin_final.html`.
- **10** · [MAQUETA | APP UNITY] Parede perdida: pergunta e «Wall found» · U-WC2-8d 25 Dez. **O que avaliar:** o aviso de sistema (ícone, 2 botões suaves, OK). **Estado:** ~ o aviso é **mais estreito** do que a maqueta (que usa a largura toda) e o OK não tem linha própria (passou para a pele, ainda aberto).
- **11** · [MAQUETA n1 | DEMO UNITY] Planta da parede ao apontar para fora · U-WC2-8e 25 Dez. **O que avaliar:** a planta no canto, o cone, a parede em U. **Estado:** ~ a planta bate certo. No Panorama a barra da parede sai **em troços** e o brilho da borda é uma **elipse grande** (maqueta: só um chevron na borda).
- **12** · [DEMO UNITY] Boneco da posição + pílula, telemóvel Premium claro · U-WC2-8j 25 Dez. **O que avaliar:** a pílula ao lado do boneco, as setas no chão, a chegada. **Estado:** ✓. A diagonal lê-se mal (vai para a folha dos Helpers).
- **13** · [DEMO UNITY | MAQUETA STUDY5] Parede de quadros (1-3 peças) · U-WC2-8f2 25 Dez. **O que avaliar:** a composição principal + menores. **Estado:** ~ é anterior à moldura A (a moldura nova vê-se no 08). No telemóvel cabem só ~3 peças.
- **14** · [MAQUETA | APP UNITY] 3D a flutuar sobre o anel e encaixado por 3 pontos · U-MD-3D-WORLD 26 Dez. **O que avaliar:** o anel tracejado, o modelo no sítio e a barra de comandos. **Estado:** ✓ (sala 3D atrás).
- **15** · [EDITOR UNITY] Place it · Match 3 points · 4.º ponto · Stand here · avisos 9.6 · U-WC2-6 25 Dez. **O que avaliar:** os ≤ 3 cliques e as palavras. **Estado:** ~ a imagem a 50 % quase não se vê sobre a foto. O verbo vazio diz «Not in the world», mas o código trata-o como «auto».
- **16** · [DEMO UNITY] Paredes em U e redonda (vista técnica) · U-WORLD-FACES 25 Dez. **O que avaliar:** cada coisa à frente do seu troço. **Estado:** ✓ (prova técnica, não é um ecrã da app).
- **17** · [APP UNITY] Uma só câmara ao vivo e na foto · U-WALL-FLATCAM 26 Dez. **O que avaliar:** a troca ao vivo ↔ foto. **Estado:** ✓ a troca está certa. Na foto, a etiqueta «St George's Castle» aparecia **espelhada**; ficou corrigida na U-CL-WALL (`rounds/U-CL-WALL/flat_label.jpg`). O Panorama usa uma foto de stock (azulejo padrão).

## 3. Decisões a confirmar
**🔔 Perguntas abertas, à espera de ti (página de revisão):**
1. Folha da pele (`domains/rondas/skin_final.html`, prints 08/09):
   - fantasma atrás da parede: **0,45**;
   - chevron do painel na borda: **0,5**;
   - quanto encolhe o painel apertado: **0,7**;
   - transparência inicial do See through: **0,5**;
   - desfoque do fundo do Full: **24**;
   - Playful claro: **vidro mais tingido** (8,5:1).
   - Moldura A: deixar o dourado mais fino e afinar no tablet.
2. Faixa dourada do título no Playful (OT-130 vs a maqueta ot5) · rec.: **seguir a maqueta, sem faixa** · print 03.
3. Balão do Playful mais pequeno do que a ot5 e sem subtítulo · rec.: **ronda de aspeto do On tap** para o fazer crescer pelos tokens `--ts-cmp-place-float-*` · prints 01/03.
4. Parede plana: ligar inclinar/profundidade com perspetiva falsa? · rec.: **não** (§19c Q5).
5. «Um toque na peça fecha a régua» do See through (MD-233): a regra existe, mas ninguém a chama, porque a página fica com os toques · rec.: **ronda do kit**; até lá fecha com ✓, ‹ ou ao fim de 4 s · print 07.
6. Azu sentado em cima do título no Playful · rec.: **o Azu anda à volta do painel** e não pousa sobre o título (Guia) · print 04.

**Decididas pelo Arquiteto pela recomendação, ainda não vistas por ti:**
- §19c, seguidas:
  - perda a sério = esvai a parede e a página fica;
  - na visita só há Repor + toast «Reset · Undo» de 4 s;
  - rodar só com gestos (sem 4.º botão);
  - pinça do painel 0,6-3× e da peça 0,25-4×;
  - parede plana sem inclinar nem profundidade;
  - `CardPreviewStage` isento por escrito.
- On tap:
  - perdido com só o On tap aberto = congela, sem pergunta (Q2);
  - a chave dos chevrons é `wall.pointers`, não `wall.hints` (Q3);
  - sem sítio livre na borda → o painel passa à forma pequena;
  - a planta da parede senta-se fora dos painéis abertos (26 Dez) · print 02.
- Cartão na parede: falhas G1-G5 resolvidas primeiro no contentor; o realce do «show» (barra/anel/zoom) passa a ser dos Helpers (opção A) · print 05.
- U-WC2-6: um só campo `match` para imagem e 3D; «Place it» também pousa uma peça a flutuar e grava só a largura; um só ▶ · print 15.
- 3D: classe de tamanho 20-60 %; o 3D não leva moldura · print 14.
- Ficam para o tablet (R12), com o valor da maqueta: sombra, setas de mover, rasto do voo, luz do boneco, luz que corre na moldura.

## 4. Estado do domínio
- **Contentor no mundo: quase fechado.** O motor (§19 R1-R11) e todos os clientes atuais (§19b) estão feitos: On tap, cartão, Azu, Média 2D/3D, galeria. As exceções de dono estão a 0.
- **On tap: quase fechado.** Falta a ronda de aspeto do Playful.

**Falta, por ordem:**
1. Aplicar as tuas 6 escolhas da pele e corrigir o contraste do Playful claro (print 09).
2. Ronda de aspeto do On tap Playful: faixa e tamanho do balão. O mini-mapa tapa o painel em Away (`WallPlanFlow.Seat`).
3. Seguimentos da pele ainda abertos:
   - aviso do sistema com a largura toda e o OK numa linha própria (print 10);
   - barra da parede contínua na planta;
   - brilho da borda = elipse grande (print 11);
   - boneco meio por baixo da barra no telemóvel deitado;
   - chevron da página por cima do título do cartão na borda.
4. **R12 sessão no tablet:** afinar 1 s/2 s, 15°/cm, ímanes, custo do fantasma e do boneco, falsas perdas, multi-toque real, burst do cartão. Nada disto foi medido num aparelho.
5. `domain-review` (fecho do domínio): juntar §11-§20i (127 KB, muito histórico) num plano curto e escrever o `_todo.md` (o atual é de 13 Dez).
6. Pequenos:
   - ninguém pausa o vídeo ao sair da parede;
   - o painel apertado que vai para a doca não tem teste;
   - o disco do cacho «fixo na parede» ainda roda com a raiz;
   - o Panorama não tem foto própria;
   - `WorldPiece.cs` tem ~1080 linhas;
   - vermelhos de ordem dos testes → U-HEALTH.

**Para o próximo domínio do mundo (marcadores · regiões · animações na parede), o que já estava planeado e ainda não existe:**
- **Marcadores** (existem no Unity: `MarkerView`, LOD, deslocamento, cachos, orientação; o aspeto é anterior ao kit):
  - **U-KIT-WORLD-MARK** (M, auditoria do kit, lacunas 3-4) ainda por fazer. Hoje os marcadores têm cores, sprites, pulsos e anéis próprios, sem porta de movimento, e a linha do marcador num `LineRenderer` próprio (W1-W6).
  - Estilos de ponto da 4.1.8 (Glass chip, Pin dot, Medallion, Tile, Storybook) só no Lab.
  - Etiquetas «The Camera» em Oswald grande nos prints = o aspeto antigo.
  - Tamanho em cm por nível com mínimo de 44 px (WM-03/10) e LOD (WM-06): por afinar no tablet.
  - O resolver e o Tuck mexem os dois na etiqueta.
- **Regiões: não são desenhadas no Unity em runtime.** Só existem o `RegionDrawer` do Editor e os realces pelos Helpers.
  - Os 9 estilos de região da 4.1.8 (Soft glow, Hairline, Focus brackets, Route, Wash, Media window, Quiet, Spotlight, Inner light) só existem no Lab (`world.js`).
  - A camada «Superfície» está reservada no `WorldStackRule`.
  - A zona (`ZoneWorldGroup`) é só dados e endereço `w:`.
- **Vida da parede / animações:**
  - Existem no Unity: `EffectDirector`, `WallLifePlayer`, looks, regra de disparos e orçamento.
  - Faltam: os 6/7 tipos como registos e modelos (repintar, animação plana, peça com dobradiça, agente num caminho, partículas, convidado de ecrã: WM-02, 4.1.4), a exportação e importação do «wall canvas», e o orçamento editável (WM-01). (A confirmar no código: até onde os disparos reveal/loop/focus/every estão ligados.)
  - Média bloco D «Animate»: só as regras e o Editor estão feitos. Faltam a página, a parede a animar e os dados (`U-MD-D-AUDIT/gaps.md` G-D1-D7).
  - O estado «Parede a animar» já existe na tabela de estados do lugar (§12).

## 5. Próximo sugerido
1. Já: as tuas 6 escolhas da pele + a ronda de aspeto do On tap Playful (S/M). Depois o `domain-review` do contentor, para o fechar.
2. A seguir, o domínio **Marcadores + Regiões + Vida da parede**, por esta ordem: U-KIT-WORLD-MARK (marcador e linha no kit) → regiões no runtime → tipos da Vida da parede + Animate da Média. É a base que os Percursos, os Jogos e o Guia IA vão chamar, por isso faz sentido vir antes deles.
3. R12 (tablet) quando houver sessão marcada. Pode ir junto com a sessão dos marcadores (tamanho e LOD também precisam do aparelho).
