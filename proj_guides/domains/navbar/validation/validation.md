# Navegação · validação final (domínio 2)
29 Dez · só leitura (nada mudado no código nem nas decisões). Prints: app real = `TestEvidence/rounds/U-APP-TOUR/raw/` (LivingRoom, 390×844, 29 Dez); demo = `TileStories/TestEvidence/DesignSystem/demo*` (29 Dez).

**Como ler:** uma linha = uma decisão. Confirmas linha a linha: ✅ bate · ❌ defeito · ⚠ falta print real · ❓ nunca decidido por ti.
As imagens estão em `img/`; cada uma diz MAQUETA / DEMO UNITY / APP UNITY, o look e o estado.

## 0. A tua queixa: «a barra do cartão está antiga e não deforma»
**Tens razão.** `img/01_barra_cartao_escolhida.jpg`
- **Decidido por ti:** AT-250 (17 Dez, palavras tuas: «Mantém a afundar, deformação −1 no botão selecionado») + NB-06 (as duas barras) + NB-19/20 + NB-101. A escolhida sobe num disco cheio da cor da secção e a barra afunda por baixo (berço).
- **A demo do kit faz isso** (DEMO UNITY: About sobe, a barra afunda).
- **A app real não:** pílula clara com um disco pequeno dentro e a barra plana.
- **Quem mudou:** a R8, commit `1fcac25d5` (U-CL-CARD-3-D, 29 Dez, manhã). Em `Card/Runtime/Rules/Navigation/NavBarRule.cs:176` o indicador por omissão do cartão passou de `raised` para `pill`. Também o `Nav.uss` (pílula) e o `TsNavBar.cs:125` (lavagem da pílula).
- **Porquê:** seguiu a maqueta dc-15, que é **mais antiga** (U-DC23, ~14 Dez) e mostra uma pílula. A pergunta foi-te feita («Pergunta ao developer, da R7», `_detail-card.md` l. 325), mas a R8 foi construída **pela recomendação** antes da tua resposta. Isso contraria a AT-250.
- **Por isso a demo passa e a app falha:** a demo usa `raised` e o cartão lê a sua própria omissão, `pill`.

## 1. Barra do cartão
| ID | Decisão | Maqueta | Demo | Real | Estado |
|---|---|---|---|---|---|
| AT-250, NB-06/19/20/101 | Escolhida = disco cheio da cor da secção que sobe; a barra afunda por baixo (−1) | `screens/barra-cartao.jpg` | demov12cardbar | 04-card-about/stories-bar | ❌ a app real mostra a pílula plana (R8, `1fcac25d5`) |
| DC-15 (antiga) | Pílula clara com disco e palavra dentro | dc-15 | — | igual à app | ❓ a AT-250 substituiu-a; nunca escolheste a pílula |
| AT-66/82, NB-99 | Disco na cor da secção (tom claro nos looks escuros, como a maqueta) | barra-cartao-looks | ✅ 4 looks | ✅ o tom; mas dentro da pílula, sem subir | ✅ cor · ❌ forma (linha acima) |
| AT-83 vs §1 | Palavras: escolhida = cor da secção a negrito; as outras = `_navbar.md` diz «cor da secção», a AT-83 diz «tom do ícone» | barra-cartao-looks | palavras coloridas | Premium claro: palavras quase cinzentas | ❓ as duas regras chocam (ver P3) |
| NB-02/05 | Abre neutra, nada escolhido | — | — | 03-card-full (4 looks) | ✅ |
| NB-18, DC-43 | O Guia é o 1.º, aceso, e não deforma | barra-cartao | ✅ | ✅ | ✅ |
| DC-192/353 | Só uma cara do Azu: com o Azu no painel a barra mostra ✦, sem painel mostra a cara | — | — | 03 Full = ✦, 04 = Azu | ✅ |
| AT-267 | Compacta: 56 de altura, disco 50, ícones 20, Azu 38, palavra a 2 px | — | ✅ | ✅ a olho | ✅ |
| AT-267, R8 | Corpo de vidro (folha Sheet, Premium opaco desde a R8) | quase opaco | vidro | vidro fraco | ❌ é o vidro a metade (U-KIT-GLASS-SEEN) |
| MD-228 vs print | Lista das secções | Guide · About · Stories · Media · Games · Visit | igual | igual; Media some no Full escuro | ❌ Media some (BOARD, R8b) · ❓ lista (P4) |
| §1 | Media abre a Sub-row por trás da barra | — | — | — | ⚠ |
| `_todo` | A barra do cartão lê a Deformação ao vivo, não só ao reabrir | — | — | — | ⚠ por provar |

- `img/01_barra_cartao_escolhida.jpg`: compara o disco a subir (em cima) com a pílula plana (em baixo).
- `img/02_barra_cartao_looks.jpg`: compara o corpo e as palavras nos 4 looks (a linha à mão por cima da barra no Playful é o bloco «Quick facts» por trás, não a barra).
- `img/03_guia_na_barra_cartao.jpg`: confirma ✦ com o Azu no painel e a cara do Azu sem o painel.

## 2. Barra principal (Explore · ✦ Guide · You)
| ID | Decisão | Maqueta | Demo | Real | Estado |
|---|---|---|---|---|---|
| NB-04/100 | Explore · ✦ Guide · You; o ✦ leva a palavra «Guide» | barra-principal-looks | ✅ | ✅ | ✅ |
| NB-05 | Neutra ao abrir; ✦ aceso | ✅ | ✅ | ✅ | ✅ |
| NB-18/55 | ✦ maior e aceso, **não deforma** a barra | ✅ | ✅ | ✅ | ✅ |
| Arq. 19 Dez | Disco ✦ 48 que sobe 16 pt acima da barra de 56 | ✅ | ✅ | ✅ a olho | ❓ «confirma de manhã»: nunca confirmaste |
| NB-56/58 | ✦ dourado (Premium claro em ouro mais escuro) | ✅ | ✅ | ✅ | ✅ |
| NB-06, NB-101 | A escolhida (Explore ou You aberto) **deforma** em berço. A NB-101 diz mesmo «Barra principal» | — | — | nenhum print com Explore/You escolhido | ⚠ (ver P1) |
| §2 + NB-59 | Corpo = superfície n1 da tab App, quase opaco como na V12 | quase opaco | vidro | vidro fraco, deixa ver a parede | ❌ é o vidro a metade (U-KIT-GLASS-SEEN) |
| §2 | Com a conversa aberta, o ✦ passa a CTA + Selecionado | — | — | — | ⚠ |
| U-ICONS-2 | Ícone do Explore = binóculos (escolha tua nos ícones); a maqueta V12 tem ≡ | ≡ | ≡ | binóculos | ✅ a demo ficou para trás |
| — | Largura: a maqueta é mais estreita e centrada; a app vai quase de borda a borda | estreita | estreita | larga | ❓ nunca decidido |

- `img/04_barra_principal.jpg`: compara o corpo (opaco na maqueta, vidro fraco na app), a subida do ✦ e a largura.
- `img/09_explore_base.jpg`: na app real o Explore abre vazio e sem a barra principal, por isso não há print do berço com Explore escolhido.

**Nota para o doc:** o `_navbar.md` §2, a auditoria de 29 Dez e o BOARD dizem que a NB-101 é «da barra do cartão». Não é. O texto da NB-101 diz «Barra principal: mantém a forma que deforma no grupo escolhido», e a NB-06 diz «nas duas barras». Só o ✦ aceso não deforma (NB-18).

## 3. Barra de topo (TsTopBar)
| ID | Decisão | Maqueta | Demo | Real | Estado |
|---|---|---|---|---|---|
| TOPBAR-C (1) | Largura toda do contentor, até ao topo, sem cápsula nem cantos | barra-topo-looks | ✅ | item foto/3D: faixa clara retangular com bordo duro, acaba antes do ‹ | ❌ |
| TOPBAR-C (2), TOPBAR-D | Degradê suave de 0 (em baixo) até 93 % no claro / 94 % no escuro (em cima); ponto automático = meio do elemento mais baixo | ✅ | ✅ | cartão Full/Half em look claro = degradê escuro | ❌ `--ts-topbar-over-media` escuro nos 4 looks, nunca decidido (U-KIT-TOPBAR-E) |
| `_app-tab.md` §4 | «90 % a 0 em 132 px» (AT-273) | — | — | — | ❓ o texto está velho; vale a TOPBAR-D (93/94, automático) |
| TOPBAR-C (3,4) | Tudo dentro: ✕/‹, título, até 3 botões do kit | ✅ | ✅ | ✅ | ✅ |
| NB-90 | ✕ esquerda · título numa linha com «…» · caminho por baixo · ‹ direita | ✅ | ✅ | ✅ | ✅ |
| MD-572, `Spare` | Tipo · data na linha de baixo só no ecrã inteiro | — | — | 08-fullscreen «Photo · 1662» | ✅ |
| TOPBAR-C (5), U-KIT-TOPBAR | Linha de filtros opcional dentro; só muda a altura e entra a linha A | — | demotopbars | — | ⚠ |
| 3c (BOARD) | Cabeça do Explore com ✕/‹ | ap-06 | — | Explore sem ✕/‹ | ❌ (também ❓: ficou «sem resposta, segue a rec.») |
| kit-02 | Texto meio visível por baixo do caminho ao rolar | — | ✅ igual | ✅ igual | ❓ rec. aceitar (`_app-tab.md` l. 54) |

- `img/05_barra_topo.jpg`: na linha de baixo vê a faixa clara com bordo duro (item) e o degradê escuro sobre a imagem num look claro (cartão Full).

## 4. Caminho na cabeça (migalhas)
| ID | Decisão | Maqueta | Demo | Real | Estado |
|---|---|---|---|---|---|
| NB-79/80/82 | «Home › lugar › … › anterior»; a base é «Home», «Explore» ou «You»; a atual nunca aparece | caminho.jpg | ✅ | ✅ «Home › … › St George's Castle» | ✅ |
| 22 Dez (muda NB-79) | Não cabe → saem nomes inteiros do meio («…»); «Home» e a anterior ficam; só a anterior leva «…» no fim | ✅ | ✅ | ✅ | ✅ |
| NB-95 | Só a partir do 3.º nível (cartão 1, secção 2, item 3+) | — | — | 3D mostra; foto/vídeo/áudio não mostram | ❓ pode ser certo (item aberto direto do cartão = 2.º nível) ou defeito: falta um print com 3 níveis certos |
| — | Defeito: «Ribeira Palace › Ribeira Palace» no 360 e no 3D | — | — | 07-item-3d | ❌ (BOARD → U-MD-TIDY) |
| NB-97/98 | A meio ecrã, o caminho vai numa cápsula de vidro sobre a imagem; no ecrã inteiro é texto | caminho-meio | — | cartão raiz sem cápsula (certo pela NB-95) | ⚠ falta um cartão a meio ecrã aberto por link (3.º nível) |
| NB-85/90 | ✕ esvazia o caminho e volta à base | — | — | — | ⚠ |
| NB-60/72, U-KIT-PAGE | Um dono: `RouterRule`; só o `PathPage` escreve no caminho (kit_lint §10) | — | — | — | ✅ código (baseline 0) · sem print |

- `img/06_caminho.jpg`: compara «Home › … › anterior» (certo) com o nome repetido no 3D e com a foto sem caminho.
- `img/07_caminho_meio_ecra.jpg`: compara a cápsula da maqueta com o cartão raiz sem cápsula. O cartão raiz está certo; a cápsula fica por provar.

## 5. Lista do caminho
| ID | Decisão | Maqueta | Demo | Real | Estado |
|---|---|---|---|---|---|
| 22 Dez (muda NB-77/93) | «Path history», com «Current page» e «Previous pages» ao mesmo nível | nav_path_list | — | ✅ | ✅ |
| U-VEIL-GLASS | Vidro normal, não opaco | vidro | — | Premium claro ✅; Playful escuro deixa ler a página | ❌ é o vidro a metade (U-KIT-GLASS-SEEN) |
| 22 Dez | Miniatura 56 pt, cantos `--ts-radius-m`, ícone do tipo num quadrado igual; a atual mostra a miniatura | ✅ | — | ✅ | ✅ |
| NB-92 | 2.ª linha = tipo · detalhe («Gallery · 12 media», «Where you started · the card») | ✅ | — | só «Card» / «Page» | ❌ o tipo sai genérico, sem o detalhe |
| `_navbar` §5 (3) | Playful escuro: a atual = cartão escuro com borda azul | ✅ | — | azul cheio | ❌ (folha de opções do `TsListRow`) |
| §5 (2) | O desvanecer corta a linha a meio, não a linha inteira | ✅ | — | — | ⚠ |
| NB-85/90/94 | ‹ premido 0,5 s abre a lista; tocar num nome salta para lá | — | — | — | ⚠ só teste |
| NB-72 | Máximo de 20, com a raiz fixa | — | — | 6+ linhas | ✅ (`RouterRule`) |

- `img/08_lista_caminho.jpg`: compara a 2.ª linha das entradas, a linha atual no Playful escuro e o texto da página visto através da lista.

## 6. Voltar e regressar (U-KIT-PAGE)
| ID | Decisão | Real | Estado |
|---|---|---|---|
| NB-85 | Ordem do Back: sobreposições › degraus do cartão (Full → Half → Peek) › cartão raiz fecha como ✕ › página não-raiz recua uma linha. O ‹ e o Back do sistema fazem o mesmo | — | ⚠ só testes (`AppPathSceneTests`) |
| NB-86 | Só uma tecla Back (`AppScreensHost`) | — | ✅ código |
| U-KIT-PAGE F1 | A página abre a partir do botão e volta para ele | — | ⚠ sem print antes/depois |
| U-KIT-PAGE F2, NB-63 | Volta como a deixaste (scroll, secção, filtro, ponto, ecrã inteiro); o som e o vídeo voltam em pausa | — | ⚠ sem print antes/depois |
| U-KIT-DOCKHEAD | O ‹ fecha primeiro os filtros | — | ⚠ |
| NB-87 | O carrossel conta como uma linha; o endereço segue o item mostrado | — | ✅ código |

## 7. Prints da app real que faltam
1. Cartão, secção escolhida (About, Stories, Media + Sub-row), nos 4 looks. Hoje só há 2 looks.
2. Barra principal com Explore escolhido e com You escolhido (berço), nos 4 looks. Hoje o Explore abre vazio e sem a barra.
3. Barra principal com a conversa aberta (✦ = CTA + Selecionado), nos 4 looks.
4. Cartão a meio ecrã aberto por link (3.º nível), com a cápsula do caminho; Premium claro e Playful escuro.
5. Página de item a 3 níveis certos (cartão › galeria › item), para provar a NB-95.
6. Caminho longo a dobrar («Home › … › anterior…») num telemóvel estreito.
7. ✕ antes e depois (o caminho esvazia, volta à base com o marcador Selecionado).
8. Back passo a passo: Full → Half → Peek → fechar, e página → página anterior.
9. «Como deixaste»: galeria rolada → item → ‹ (antes e depois, mesmo scroll e filtro).
10. Premir ‹ 0,5 s abre a lista.
11. Barra de topo com a linha de filtros aberta, na app real, nos 4 looks.
12. Lista do caminho em Premium escuro e Playful claro.

## 8. Correções por rondas (dono · já na fila?)
| # | Ronda | O quê | Dono | Na fila |
|---|---|---|---|---|
| A | **U-NAV-CRADLE (S, nova)** | O cartão volta ao berço: omissão `raised` (a pílula fica como opção); a barra segue a Deformação ao vivo; prints reais 1-3 | `Card/Runtime/Rules/Navigation/NavBarRule.cs:176`, `Services/Runtime/Ui/Components/Nav/TsNavBar.cs`, `NavBarLookRule` | ❌ não (a GLASS-SEEN deixa a deformação de fora) |
| B | U-KIT-GLASS-SEEN | Vidro visto = token: corpo das duas barras e lista do caminho no Playful escuro | `TsVolume` / `PanelSettings` (`UiBlend`) | ✅ a correr |
| C | U-KIT-TOPBAR-E | Sobre a imagem segue o modo (claro nos looks claros); ponto automático na base dos botões sem título | tema `--ts-topbar-over-media`, `TsTopBar.cs:324` | ✅ na fila |
| D | juntar à U-KIT-TOPBAR-E (rec.) | Página de item: faixa retangular com bordo duro, que não vai à largura toda | `TsTopBar` / `TsItemPage` (cabeça) | ❌ não está escrito na ronda |
| E | **U-NAV-PATH (S, nova)** | Nome repetido no caminho; a 2.ª linha da lista com tipo · detalhe; a linha atual no Playful escuro (folha `TsListRow`); provar a NB-95 com o print 5; prints 4-10 | `AppShell/Runtime/Rules/Router/RouterRule.cs` (`Crumb`), `Services/Runtime/Ui/Path/PathListView`, `TsListRow` | parcial: o nome repetido está na U-MD-TIDY |
| F | U-CL-SHELL | Explore: página vazia, sem barra principal e sem ✕/‹ | `ExploreView`, `MainScreenHost` | ❓ ronda existe no plano, sem data |
| G | doc (Arquiteto) | `_navbar.md` §1/§2 e a auditoria leem mal a NB-101; o `_app-tab.md` §4 diz 90 %/132 px (vale a TOPBAR-D); o `_todo.md` está velho | docs | — |
| H | R8b seguimento | «Media» some da barra no Full escuro | `NavBarRule.Entries` / `MediaService` | ✅ BOARD (R8b, investigar) |

## 9. Perguntas para ti (com recomendação)
- **P1 · A barra principal também deforma?** Já está decidido que **sim para a escolhida** (NB-06, NB-101: Explore ou You abertos afundam em berço). O que está decidido que **não** é o ✦ aceso em repouso (NB-18). Pediste «opaca e a deformar».
  - **Rec.:** manter a NB-18. O ✦ em repouso não deforma; o berço aparece quando há uma escolhida (Explore, You, ou o ✦ com a conversa aberta).
  - A opacidade vem da U-KIT-GLASS-SEEN, a ver nos prints dela.
  - Se queres a barra afundada sob o ✦ também em casa, é decisão nova: muda a NB-18.
- **P2 · Barra do cartão: berço ou pílula?** **Rec.:** berço (a tua AT-250). A pílula da dc-15 fica só como opção no Editor.
- **P3 · Cor das palavras da barra.** O `_navbar.md` diz «todas na cor da secção»; a AT-83 diz «as não escolhidas no tom do ícone». **Rec.:** todas na cor da secção, com mínimo de 4,5:1 (a pergunta NB-99 do §1).
- **P4 · Secções da barra.** **Rec.:** a lista de hoje até existir o Animate; depois a MD-228.
- **P5 · ✦ a 16 pt acima da barra** (decisão do Arquiteto, 19 Dez). **Rec.:** confirmar; a app bate com a maqueta.
- **P6 · Largura da barra principal** (a maqueta é mais estreita do que a app). **Rec.:** a da maqueta, com margem lateral igual à da barra do cartão.
- **P7 · Texto meio visível por baixo do caminho ao rolar.** **Rec.:** aceitar (o ponto automático foi escolha tua).
