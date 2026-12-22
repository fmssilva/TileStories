# U-WC2-PLAN · plano do contentor no mundo v2 (folha do plano, L)
Base 6162235 · só plano (sem código, sem Unity) · o desenho decidido vai para `proj_guides/domains/world-container/_world-container.md` §12–§19; aqui ficam as opções, as pesquisas e as provas.
Lido: `context.md` (L0, kit, regras), `_world-container.md` §1–§11, `_estudos.md`, `wc_close_check.md`, `_media.md` §14–§17, `U-MD-C-AUDIT/gaps.md`, `U-MD10.md`, `U-MD11.md`, MD-121/124/144/180/188/189/195/207/210/216/226/227/229/230/233/234/249/250/251/270/276/321/325/329/332 (`media/arquivo/decisions.md`), Lab `EDITOR_INDEX.md` 1425-1445 + `PROTOTYPE_STRUCTURE.md` (standing-spots.js), `settings/_settings.md` + `U-SETTINGS/keys.md`, `_app-tab.md` (U-KIT-ITEM 22 Dez), `EditorIndex.json` (1.2.8, 3.1.3, 3.3.2, 3.3.5, 5.1, 0.5), código `Wall/Runtime/{Rules/World,Rules/Session,Panel/World,Show,Data}`, `Media/Runtime/Data/MediaKinds.cs`, `Services/Runtime/{Navigation/PagePlace*,Ui/Screens/PageView}`, `AppShell/Runtime/AppMediaHost.cs`, `TsNotice`, `Wall/Dev`.
**Falhas do pack** (para o Arquiteto): `context.md` aponta `_world-container.md` §14–17 (não existem; o round quer `_media.md` §14–17) e `gaps.md#1425-1445` (vazio; as linhas são do `lab_src/EDITOR_INDEX.md`). O nó «In the world» é hoje **1.2.8** no índice (o §4 do doc e as MD ainda dizem 1.2.11): este plano usa 1.2.8.

## 1. Código · hierarquia, donos, regras (acc. 1)
### 1.1 Hierarquia: 3 opções
| | Opção | A favor | Contra |
|---|---|---|---|
| **A (rec.)** | 4 níveis MD-188/189: **Parede** (`WorldLayer`) › **Zonas** › **Lugares** (`PlaceWorldGroup`) › **Peças** (o contentor de hoje); cada pai decide os filhos por estado com uma regra pura | um sítio por decisão; o On tap, o cartão, a média e o Azu deixam de se excluir à mão (hoje D8 vive no `WallPanelView`) | 2 classes novas |
| B | plano: só `WorldLayer` + peças com etiquetas, uma `WorldStateRule` global | menos código | a coerência do lugar (um painel por lugar, Azu ao lado) volta a ser de cada cliente |
| C | A sem zonas | o que se constrói já | — |
**Rec.: A, com o nível Zona declarado (dados + endereço `w:zona`) mas construído só quando o 1.º cliente o pedir (Animate/Histórias)** = na prática C agora, A sem migração depois.

### 1.2 Donos (cada peça: existe / nada encontrado)
Pesquisas: `grep "class|enum|struct <nome>"` em `Framework/**/*.cs` + `ctx.py --find` («snap to its place», «placing hints», «standing spot», «step back», «wall lost», «off the wall», «fly to the wall», «printer», «inert markers», «place in the world»).
| Peça | Dono | Estado |
|---|---|---|
| Raiz, faixa, 1 passe/frame, níveis app/parede | `Wall/Runtime/Panel/World/WorldLayer.cs` | existe: ganha estado da parede, pausa (inerte), orçamento |
| Peça (caixa, lugar, tamanho, virar, gestos, linha, guia de borda) | `WallPanelView` + `IWallPanelContent` + `UiDocumentContent` | existe: ganha o estado «a pousar» |
| Lugar no mundo | `Panel/World/PlaceWorldGroup.cs` + `Rules/World/PlaceGroupRule.cs` (puro) | nada encontrado; D8 (um painel por lugar) muda-se para aqui |
| Zona no mundo | `ZoneWorldGroup` | nada encontrado; adiado (só dados) |
| Peças inertes | `WorldLayer.Hold()` (contagem) lido por `MarkerSelectable`, `MarkerClusterSelectable`, `WallShowTargets` | nada encontrado (`inert markers` 0); `MarkerView.SetGivenWay` existe para o aspeto |
| Orçamento 1 Encaixar + 1 Sobrepor + 3 Flutuar + 1 Passar | `Rules/World/WorldBudgetRule.cs` | nada encontrado |
| Encaixe e ajudas | `Rules/World/SnapAidRule.cs` (puro: quad do sítio, faixa → Guiar · Alvo · Encaixado a 10 %) | nada encontrado (`SnapRule` do MD-250 não existe) |
| Verbos | `Rules/World/WorldMediaRule.cs` (verbo → caixa, profundidade, caminho) | nada encontrado; dados `MediaWorld {verb,w,depth,path}` existem |
| Imagem no seu sítio | `Panel/World/PictureQuadContent.cs` (4 cantos no plano da parede = um quad; sem homografia) | nada encontrado |
| Objeto 3D | `Panel/World/Object3DContent.cs` | nada encontrado (previsto §5) |
| Vista da parede | `Rules/World/WallViewRule.cs` (puro sobre `ArSessionRule` + `LookAwayRule`) + `Panel/World/OffWallFlow.cs` | nada encontrado; `ArSessionRule`, `LookAwayRule` existem |
| A pergunta | `TsNotice` com `AddAction` ×2 no `AppShell/Runtime/Main/ArPopHost.cs` | existem os dois (a «falta TsNotice com botões» do gaps M4 caiu) |
| Voo / impressora | `Rules/World/WorldFlyRule.cs`, `Rules/World/WorldPrintRule.cs` | nada encontrado (`FlyToWorld` do MD-195 nunca existiu) |
| Posição do visitante | `Rules/Session/StandingRule.cs` (ao lado de `LookAwayRule`) | nada encontrado (Lab: `standing-spots.js`) |
| Moldura, guia de borda, vitória | `TsShowFrame`, `EdgeGuideRule`/`EdgeIndicatorView`/`ChosenPlaceGuide`, `CelebrateEffect` | existem |
| Página no mundo | `PageView.SetPlace(PagePlace.World)`, `PagePlaceRule` | existem; o esqueleto do item é da U-KIT-ITEM |

## 2. Design · maquetas para a U-WC2-STUDY (acc. 2)
Cada uma: 4 looks (Premium/Playful × claro/escuro), telemóvel vertical; **ver aqui** = o que decidir.
1. **Estados do lugar** (tira de 6): repouso · On tap · dentro · a pousar · parede a animar · perdida. Ver aqui: o que se vê de cada filho e dos outros lugares (tabela §12 do doc).
2. **Chegada com ajudas** (foto): a voar do ecrã, contorno tracejado dourado do sítio, seta, sítio fora do ecrã = guia de borda, encaixe (clarão + cantos), vitória Premium/Playful/Reduzir movimento. Ver aqui: a ordem das ajudas e o que sai quando um jogo as desliga.
3. **Página no mundo, a mesma para todos** (foto, vídeo, 3D no anel, 360 janela, então e agora, animação por cima): a peça nos azulejos, a aba de comandos por baixo, a doca = o mesmo painel com os 2 ímanes da U-KIT-ITEM. Ver aqui: que só o verbo muda.
4. **Posição do visitante**: «Step back», «Come closer», «A step to the right», bom sítio alcançado. Ver aqui: pílula sob a linha de cima vs frase do Azu; uma de cada vez.
5. **Parede perdida**: 1 s esvaída, 4 s a pergunta (palavras do MD-234), rastreio perdido. Ver aqui: a pergunta como `TsNotice` com 2 ações.
6. **Fundo do ecrã inteiro**: (a) a própria imagem desfocada · (b) transparente, câmara atrás com marcadores inertes. Ver aqui: qual ao vivo, qual offline.
7. **Impressora**: 3 quadros (sai da doca inclinada, voa com rasto, pousa); marca «↑ on the wall» no texto.
8. **Parede inerte enquanto se mexe numa peça**: marcadores como estão vs esbatidos (`SetGivenWay`).
9. **Anel «na parede» no Playful** (pergunta da FIX-C): dourado vs acento.
10. **Editor**: 5.1 › In the world (cantos na foto da parede, âncora 3D, «Best seen from»), 1.2.8 com os grupos novos, 3.1.3 Standing. Ver aqui: que cada coisa se faz em ≤ 3 cliques.

## 3. Editor do developer (acc. 3)
**Opções para os cantos:** A (rec.) na própria linha do Editor, sobre a foto da parede (2D, rápido, sem Unity a correr), com as pegas a espelhar no Scene view; B só no Scene view (preciso, mas lento e precisa da cena); C só números (difícil).
- **5.1 › um registo › In the world** (existe: verbo): + **Its place on the wall** = escolher `w:` (lugar ou zona) + «Draw on the wall photo»: arrastar = retângulo, as pegas dos cantos = 4 cantos livres; vazio = a caixa do `w:` (zero trabalho por omissão); «Show in Scene» foca as pegas. + **Anchor** (3D): `at` na parede, rodar (anel), levantar (cm), com `size_m`/`stands` que existem; pega de posição + anel no Scene view. + **Best seen from**: «Auto ≈ 5,8 m» a cinzento (de `size` e da regra), valor próprio em m; «Stand here» põe a câmara do Editor a essa distância (como o «Stand at» do `WallPrintsBackdrop`). + ▶ pré-visualizar.
- **0.5 Scene view › Handles** (existe): + cantos de uma média, âncora de um modelo, sítios de pé.
- **1.2.8 In the world** (existe): + grupos **Place states** (só leitura) · **Placing hints** (Auto · Off; Snaps at 10 %; Outline · Arrow · Edge guide · Celebrate) · **Off the wall** (Fade after 1 s · Question after 4 s · Once per place) · **Flight** (300/400/450 ms) · **At once** (1·1·3·1) · **Visitor position** (Fill 60 % · Tolerance 25 % · Hint after 1,5 s) · **Full background** (Live · Offline) · **Media in the world** (só leitura); ▶ por grupo abre a cena de demo. **2.5** = os mesmos campos vazios (alteração da parede).
- **3.1.3 Standing** (planeado no índice): sítios seguros (planta, alcance, + Add/Remove), Too close 1 m, sítio do espetáculo (paridade Lab).
- **3.3.2** + linha «Main on the wall» (marcador · região · modelo · animação, MD-188); **3.3.5 On the wall**: as peças do lugar com o seu sítio.
- **8.2 Terms**: a pergunta, «Step back», «Come closer», «A step to the left/right», «In place».
- **9 Publish**: aviso se um Encaixar não tem `w:` nem cantos, se um sítio ideal cai fora de todos os sítios seguros.

## 4. Dados (acc. 4)
| Nível | Ficheiro › chave | Novo |
|---|---|---|
| app | `app/world.json` (`AppWorldDocument`, existe) | `placing {hints, snap_area, outline, arrow, edge, celebrate}`, `off_wall {fade_s, question_s, once_per_place}`, `fly {switch_ms, item_ms, print_ms}`, `budget {fit, over, float, pass}`, `standing {fill, tolerance, hold_s}`, `full_bg {live, offline}` |
| parede | `world.json` (alteração, mesma forma) · `wall.json › standing {spots[{name, x_cm, back_m, reach}], too_close_m, show_spot}` | standing (Lab `D.wall.spots`, `tooCloseM`) |
| zona | `zones/<id>.json › world` | só reservado |
| lugar | `places/<id>.json › world {identity {main, region?, model?, anim?}}` | MD-188 |
| peça (média) | `MediaWorld` (existe) + `corners[4]` (`WallKnot`, cm da parede; vazio = caixa do `w:`) + `stand_m` (−1 = auto) · `MediaModel` (existe) + `anchor {at, yaw_deg, lift_cm}` | |
| jogo | `games/<id>.json › aids {outline, arrow, edge, auto_snap, snap_area}` (dos Jogos, passa a máscara) | mais tarde |
| visitante | sessão: `WallPanelState`, peças pousadas, `off_wall.continued[lugar]` (memória, não chave) | |
Distância ideal automática: `d = largura / (2·tan(hfov/2)·fill)`, fill 0,6: 4 m de largura → 5,8 m; 1,4 m → 2,0 m (os dois exemplos dele). Os cantos no plano da parede dispensam homografia no mundo (quad no plano); offline o See through recorta a foto da parede pelos mesmos cantos.

## 5. Settings (acc. 5; termos do `_settings.md` §1, grupo 3 «A parede»)
| id | store | tipo | omissão | âmbito | Editor (omissão do autor) | leitor |
|---|---|---|---|---|---|---|
| `wall.hints` (novo) | R | bool | on | visitor, wall | 1.2.8 › Placing hints / Visitor position (via 1.3.3 Defaults) | `SnapAidRule` (contorno, seta), `StandingRule` (pílulas) |
| `wall.pointers` (existe no plano) | R | bool | on | visitor, wall | 1.3.3 | guia de borda até ao sítio |
Lidas, não novas: `motion.reduce` (voo, impressora, vitória, íman), `sound.vibration` + `sound.cues` (encaixe), `media.place` (Média). **Não são chaves:** o encaixe em si e a pergunta (comportamento), «Continue on the wall» por lugar (memória), as ajudas por dificuldade (autor do jogo), a distância ideal (autor). Uma só chave nova (opção: 2, `wall.placing_hints` + `wall.stand_hints`; rec. 1, menos escolhas). Espera a U-SET1 (registo).

## 6. Rondas (acc. 6) → `_world-container.md` §19 (tabela)
STUDY → WC2-1 hierarquia → WC2-2 pousar → WC2-3 vista da parede → WC2-4 voo/impressora → WC2-5 posição → WC2-6 Editor → WC2-7 pele → clientes (U-MD10 com U-KIT-ITEM, U-MD11, On tap/cartão, Azu, 3D; Jogos e Compose depois). Cada uma ≤ 6 linhas de aceitação.

## 7. Perguntas (com recomendação; sigo a rec. até ele dizer)
Q1 hierarquia A com zonas adiadas · Q2 uma chave `wall.hints` · Q3 marcadores inertes esbatidos ou iguais → STUDY 8 (rec. iguais, só sem toque: menos ruído) · Q4 a aba debaixo da peça = opção `Form` do `TsCommandRows` (rec.; uma peça por função) em vez de `TsOrnament` novo (MD-251) · Q5 fundo do Full: (b) ao vivo, (a) offline → STUDY 6 · Q6 anel «na parede» no Playful: acento, não dourado (o dourado é CTA/Guia/caminho) → STUDY 9 · Q7 demos: um palco de dev no Panorama impresso (`IWallDemoStages`) aberto pelo ▶ das linhas da 1.2.8, uma cena por ronda (rec.) vs uma página na galeria de componentes (não testa o mundo).
