# Tempo · estudo do domínio (29 Dez)

Estado: estudo, sem Unity, nada construído. Maquetas: `mockups/index.html` (29 prints, telemóvel ao alto). Caminhos de código relativos a `TileStories/Assets/Framework/`. Base: `../_time.md` (o que existe, donos com linha), `../integration_plan.md` (dados), `_6.5_Panorama_Dev_Wall/time_layer/` (o estudo dele), `_4.8_Timeline_Study.md`, `_6.6_M1_WallTime_Kit/`, `media/_media.md` (barra de períodos e Timeline decididas), `markers/study/study.md` §2.6, `wall-life/study/study.md`.

**Fora deste estudo:** que lugares recebem dados reais e como (agente de dados do Panorama); o painel de filtros e a página da Pesquisa (estudo Pesquisa e filtros). O Tempo dá-lhes a **regra do período** e a **peça do kit da barra de períodos**.

**Como corrigir:** escreve em `### Notas` no fim, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`.

<div style="border:3px solid #c00;border-radius:8px;padding:10px 14px;margin:12px 0">

**<span style="color:#c00">DECISÕES PARA TI (só isto precisa de resposta)</span>**

1. **<span style="color:#c00">D1 · Período e relógio: como se ligam?</span>** <span style="color:#1a7f37">**Rec.: escolher um período move o relógio; mexer no relógio nunca filtra; se o relógio sair do período escolhido, a escolha volta a «All time».**</span> Assim o ano da parede e a lista nunca se contradizem.
2. **<span style="color:#c00">D2 · Lugares ainda não construídos no ano escolhido</span>** (prints `absent_N1`, `absent_N2`). <span style="color:#1a7f37">**Rec.: N1 escondidos.** O fantasma «futuro» enche a parede de pontos que o painel não mostra.</span>
3. **<span style="color:#c00">D3 · Lugares já perdidos</span>** (prints `absent_G1`-`G4`). <span style="color:#1a7f37">**Rec.: G2 contorno tracejado de destruído + «−1755».** Ruína (G3) só quando o lugar É ruína (Carmo, Teatro Romano). Meio transparente (G1) confunde-se com «fora do filtro»; escondido (G4) perde o melhor gancho («aqui esteve…»).</span>
4. **<span style="color:#c00">D4 · Lugares sem data (131 sem início, 103 sem destino depois de 1755)</span>** <span style="color:#1a7f37">**Rec.: ponto pontilhado com «?», sem nome; nunca «de pé» calado.** Só o modo Expert escreve «por investigar».</span>
5. **<span style="color:#c00">D5 · Lugares de hoje e de depois do painel</span>** (prints `city_today`, `city_open`). <span style="color:#1a7f37">**Rec.: o mesmo chip, com a bolinha em aro e o ano** («Estrela Basilica 1790»); os que ficam fora da pintura vão para faixas céu/rio/ponta leste **só depois de 20 Jan** (Panorama). Até lá, na LivingRoom, só os que caem dentro da parede.</span>
6. **<span style="color:#c00">D6 · O controlo do tempo na parede</span>** (prints `control_*`, `opt_B/C/D`). <span style="color:#1a7f37">**Rec.: A, uma doca com a barra de períodos do kit**: teclas das eras + régua das paragens + ⌂ c.1700 + uma linha «1756 · 13 lugares perdidos».</span> B (só régua) perde as eras; C (rolo) esconde o caminho; D (imagens) fica para o perfil Fun.
7. **<span style="color:#c00">D7 · Uma só peça de kit para períodos</span>** <span style="color:#1a7f37">**Rec.: `TsPeriodBar` no kit**, a mesma na galeria, na doca da parede e entregue à Pesquisa; o `TimeControlView` de hoje (T1-T4, fora do kit) sai.</span>
8. **<span style="color:#c00">D8 · O aspeto dos marcadores no tempo é do kit, não da parede</span>** <span style="color:#1a7f37">**Rec.: os estados (em obra, danificado, ruína, perdido, sem data, depois do painel, planeado) são estados do `TsPlaceMark`, escolhidos na folha de opções da tab App; sai a linha por parede `TimeMarkersSettings` (mode/after/tag).**</span> Segue a tua regra de 29 Dez: a demo decide, os clientes não escolhem.
9. **<span style="color:#c00">D9 · Período escolhido na parede</span>** <span style="color:#1a7f37">**Rec.: os lugares que mudam nesse período acendem (halo dourado), os outros esbatem a 40 %, nada se esconde.**</span> Igual ao filtro dos marcadores (D12 do estudo dos marcadores).
10. **<span style="color:#c00">D10 · Lugares planeados («Soon»)</span>** (print `planned`). <span style="color:#1a7f37">**Rec.: sim, mas depois de 20 Jan**; aparece a paragem «Soon» no fim da régua só se a parede tiver algum, sempre com «dates may change».</span>
11. **<span style="color:#c00">D11 · Eventos «a verificar» na app</span>** <span style="color:#1a7f37">**Rec.: o visitante só vê eventos com fonte.** Para 20 Jan chegam os 20 lugares «hero» depois de cada um ter a sua linha de fonte. A etiqueta TO CHECK das maquetas é para ti, não para o visitante.</span>
12. **<span style="color:#c00">D12 · Rondas antes de 20 Jan</span>** <span style="color:#1a7f37">**Rec.: U-TIME-RULES → U-KIT-PERIODBAR → U-TIME-WALL (só escondido/perdido/danificado) → U-TIME-CARD (Torre).** O resto depois (§4).</span>

</div>

---

## 1. O modelo

### 1.1 Um relógio e uma escolha de período
| Estado | O que diz | Quem escreve | Cor na barra | Vive |
|---|---|---|---|---|
| **Relógio** (`TimeState`, existe) | «em que ano está a parede» | régua, teclas, cartão, Timeline da Média, Guia (`set_time`, M5c), varrimento | **dourado** (já decidido na Média: o ano da parede é dourado) | memória; volta a c.1700 no ⌂, no fim de um tour e após 30 min |
| **Escolha de período** (novo, `PeriodChoice`, ao lado do relógio, nunca dentro) | «o que as listas mostram» | uma tecla de era na doca, na galeria ou na Pesquisa | **acento** (escolhido = acento) | memória, ao lado do relógio; «All time» limpa |

**Regras (D1):**
1. Escolher um período **filtra** galeria e Pesquisa **e move o relógio** para a paragem principal desse período (a «casa» da era; sem paragem, o seu início).
2. Mexer no relógio **nunca filtra**.
3. Se o relógio sai do período escolhido, a escolha volta a **All time** (não fica uma lista de 1640-1755 com a parede em 1900). Dentro do período, o relógio mexe à vontade.
4. «All time» limpa a escolha e **não** mexe no relógio. ⌂ volta o relógio a c.1700 e, pela regra 3, limpa a escolha se c.1700 estiver fora.

**Re-verificação da recomendação do `_time.md` («mexer no relógio não filtra nada»):** mantém-se, com a regra 3. Sem ela há dois estados que se contradizem; com «o relógio filtra» (opção C) a galeria salta a cada arrasto e o visitante perde o que estava a ver. É o par do Street View que o `_4.8` §3.1 já usa: a data que vês e o «voltar ao mais recente» (⌂) são dois controlos.

**Na parede, o período (D9):** os marcadores já mostram o estado no ano do relógio. O período acrescenta só ênfase: lugares com um evento dentro do período acendem; os outros esbatem a 40 %. É o «mostrar a mudança, não tudo» do estudo dele (README §5.2).

### 1.2 Estados de um lugar através do tempo
O estado **deriva** dos eventos do lugar, nunca se guarda por ano (regra do estudo dele, §3). Hoje o `PlaceTimeRule` tem 4 (`Before · Standing · Struck · Gone`); passa a 8.

| Estado | Quando | Marcador (rec.) | Print |
|---|---|---|---|
| Ainda não existe | antes do 1.º `built`/`built_start`/`founded` | **escondido** (D2) | `absent_N1` |
| Sem data de início | o 1.º facto é o painel, ano < 1700 | ponto pontilhado «?», sem nome (D4) | `wall_1300` |
| Em obra | entre `built_start` e `built_end` | chip com bolinha tracejada + «building» | `wall_1300` (Sé) |
| De pé | normal | chip normal | `wall_1700` |
| Danificado | `damaged` (25 anos, rascunho dele) | chip + selo laranja de estado (`--ts-halo-state`) | `wall_1756` |
| Ruína | `ruin`, ou perdido que hoje é ruína/museu | contorno partido + «ruin» | `states_*` (Carmo) |
| Perdido | `destroyed`/`demolished`/`replaced`/`closed` | **contorno tracejado + «−1755»** (D3) | `absent_G2` |
| Destino por investigar | sem facto depois de 1755, +25 anos | ponto pontilhado «?» (D4) | `wall_2026` |
| Depois do painel / de hoje | 1.º evento depois de 1700 | chip com bolinha em aro + ano (D5) | `city_today` |
| Planeado | evento `planned` no futuro | chip pontilhado + «planned»/ano (D10) | `planned` |

Ainda dois estados que não são do lugar: **fora do período** (esbatido 40 %) e **muda neste período** (halo dourado). Folha de todos: `states_PL/PD/PlL/PlD`.

**Lugares perdidos antes do painel** (Teatro Romano, enterrado até 1798): escondidos na parede; aparecem numa lente «Lugares perdidos» (depois) e quando voltam a existir (ruína/museu).

### 1.3 Como cada superfície lê o tempo
| Superfície | Lê | Escreve | Hoje | Muda |
|---|---|---|---|---|
| Marcadores na parede | relógio → estado (§1.2); período → ênfase | — | não leem (`_time.md`) | `PlaceGroupRule` lê `PlaceTimeRule`; desenho = estados do `TsPlaceMark` |
| Doca «Through time» | os dois | relógio (régua) e período (teclas) | `TimeControlView`, fora do kit | `TsSheet` doca + `TsPeriodBar` |
| Cartão · «Its life» | relógio (ponto «on the wall») | relógio (tocar um ano) | linha no About (`QuickFactsBlockView.cs:95`) | eixo = `TsAxis` com os estados; página «Its life» = `TsTimeline` eventos (prints `card_about`, `card_life`) |
| Cartão · chip «In 1755 ×» | relógio | ⌂ | `CardTimeChip` = `TsChip` | fica |
| Galeria (Média) | período (filtro), relógio (dourado) | os dois (decidido MD-07/51) | ✓ só Média | passa a cliente de `PeriodRule` + `TsPeriodBar`, nada muda à vista (prints `gallery_*`) |
| Pesquisa / Explore | período (faceta), ordem por data | período | ✗ | recebe `PeriodRule.Fits` + `GalleryOrderRule.ByDate`; o painel é do estudo Pesquisa (print `search_period` só mostra o que se entrega) |
| Guia | relógio, período | relógio (`set_time`), período (novo `set_period`) | ✗ (M5c) | o Guia diz «Now the Manueline kings build by the river» ao passar uma era (`_4.8` W3) |
| Vida da parede | `when` de cada uso | — | ✓ (`WallTimeHost.cs:72`) | nada |

**«Cabe no período»** (uma regra, `PeriodRule.Fits`): um registo de média cabe se o seu `when` toca o período; um lugar cabe se esteve de pé (ou em obra, ou ruína) em algum ano do período; um lugar perdido dentro do período também cabe.

### 1.4 «On this day» (hoje na história)
- Já existe a oferta `date_offers` (1 Nov) e o registo `time.offer` (`WallTimeRegistrations`). Falta o **dia e mês** nos eventos: os 36 eventos da camada só têm ano.
- **Dado novo:** `md` (`"11-01"`) num evento de `time.json` e num evento de lugar (`lifecycle[]`). Vazio = não entra no «On this day».
- **Datas a pôr primeiro (a verificar):** 25 Out 1147 (conquista), 1 Dez 1640, 13 Fev 1668, 31 Mar 1755 (Ópera do Tejo), 1 Nov 1755, 1 Fev 1908, 5 Out 1910, 28 Mai 1926, 25 Abr 1974, 25 Ago 1988, 22 Mai 1998 (Expo), 13 Dez 2007, 3 Set 2025. A abertura da Ponte 25 de Abril (6 Ago 1966) para o lugar.
- **Cuidado:** o 3 Set 2025 (Ascensor da Glória) teve mortos. Uma tragédia recente não entra como marca nem como oferta sem revisão editorial; no estado do lugar fica «danificado» sem festa.

## 2. As peças nas 6 dimensões

| Peça | Design / kit (omissões na demo) | Código (dono) | Editor | Dados | Definições do visitante | Navegação |
|---|---|---|---|---|---|---|
| **Regra do período** | n/a | **novo** `WallTime/Runtime/Rules/Period/PeriodRule.cs` (`Fits`, `Eras`, `Points`, `Reading`), tirado de `Media/Runtime/Rules/GalleryFilterRule.cs:39` e `PeriodBarRule.cs:23`; a Média, a parede e `Find/` chamam-na | n/a | lê `eras.json`, `time.json`, `when`, eventos do lugar | n/a | n/a |
| **Escolha de período** | n/a | **novo** `WallTime/Runtime/State/PeriodChoice.cs` ao lado do `TimeState`, com a regra D1.3 | n/a | só memória | nenhuma chave (não é uma preferência: reset no ⌂ e após 30 min) | «como deixaste» = o relógio e a escolha ficam até ao ⌂ |
| **`TsPeriodBar`** (kit, L4, novo; D7) | teclas `TsPeriodKey` (existem) + régua com paragens (`--ts-disc-point` 16 px; o ano da parede = dourado `--ts-halo-point`; o escolhido = acento) + ⌂ «C.1700» + uma linha de resumo. Uma página de demo na tab App com as opções: com/sem eras, a 2.ª linha do zoom (1 Nov 1755) aberta/fechada, rótulos (todos / só os 5 principais). **O valor escolhido na demo é o de todos os clientes, sem argumentos** | `Services/Runtime/Ui/Components/Timeline/TsPeriodBar.cs`; clientes: `GalleryFilterBar` (Média), doca da parede, Pesquisa | 1.2.x «Period bar» (a linha da demo, uma para a app) | lê `PeriodRule.Points/Eras` | Calm: só paragens; Reduzir movimento: salta, sem deslizar; texto grande: só o ano atual grande, teclas em pontos ≥ 44 pt (`_4.8` W1) | Back fecha a doca |
| **Doca «Through time»** | `TsSheet` forma doca + `TsPeriodBar`; empurra o Azu para cima (TI-01) | `WallTime/Runtime/Control/Screen/TimeControlView.cs` sai; a doca é cliente fino (só dados) | 3.1 The wall › Time (eixos, paragens: existe) | `time.json` (paragens) | as do `TsPeriodBar` | abre pelo ✦ (Through time), pela pílula do tempo, pelo cartão; ✕ ou Back fecha; a pílula «1756 · After the earthquake ⌂ ⌃» fica enquanto o relógio não está em casa |
| **Estados no marcador** (D8) | estados do `TsPlaceMark` (U-KIT-WORLD-MARK): aro tracejado (`TsRingMark` dashed), selo de estado (`TsStatusDot` limited/gone), contorno tracejado, pontilhado, halo. Folha de opções «Marca do lugar» na tab App | `PlaceGroupRule` (Wall) lê `PlaceTimeRule` → estado; `PlacePresenceRule` decide quem aparece; `TimeMarkersSettings` (`Wall/Runtime/Data/TimeMarkersSettings.cs:8`) **apagado** | sai a linha 2.4 «Through time» por parede; fica só leitura na 1.2.9 Effect defaults › Marker | n/a | Reduzir movimento: o estado entra por fade; Calm: sem halo a respirar | tocar → On tap, como hoje |
| **Contador** «1756 · 13 lost · 11 damaged» | `TsText` label numa placa `g2` (kit) | `PlacePresenceRule` conta | n/a | derivado | leitor de ecrã lê-o (é a «lista do que mudou», README §5.2) | n/a |
| **«Its life» no cartão** | `TsAxis` (existe) com os estados nos pontos (em obra tracejado, danificado laranja, c.1700 dourado, hoje acento); a página «Its life» = `TsTimeline` forma eventos datados + `TsPeriodKey` por ano + miniatura `TsMediaTile` s | `Card/Runtime/Blocks/About/QuickFactsBlockView.cs` (eixo), página nova só se a `TsTimeline` não servir | 3.3.1 Identity › Built/Lost/Today (existe); depois uma tabela «Life» (uma linha por evento) | `lifecycle[]` (§2.1) | n/a | «Its life · 13 moments ›» abre uma `PathPage`; tocar num ano move o relógio e fica na página; ‹ volta ao mesmo sítio do cartão |
| **Faixas fora do painel** (D5, depois de 20 Jan) | banda céu/rio = superfície do mundo, chips iguais; gaveta da ponta leste = `TsChip` com a distância | contentor do mundo (`PlaceWorldGroup`, `group.Lay`) | 3.1 › The wall › Bands (on/off, altura) | `position.band` (`wall/sky/river/edge_east`, já na camada) | n/a | n/a |
| **«On this day»** | oferta existente | `TimeOfferRule` | 3.1 › Time › Events (dia e mês) | `md` nos eventos | as ofertas já respeitam Calm | n/a |

### 2.1 Mudanças no formato de dados (as chaves; preencher é do agente de dados)
- **Lugar:** `lifecycle[] {year, type, md?, note, evidence, approx, source}` substitui `built[]`, `lost_in`, `today.state` (`Wall/Runtime/Data/PlaceData.cs:105`). Até à U-TIME-LIFE, os 8 estados derivam do formato de hoje + a condição de 1755.
- **Tipos de evento que o estado lê** (os 27 da camada reduzem-se a 6 classes): começa (`built_start`), existe (`built`, `built_end`, `opened`, `founded`, `rebuilt`), danifica (`damaged`), ruína (`ruin`), acaba (`destroyed`, `demolished`, `replaced`, `closed`), planeado (`planned`, novo). Os outros (`function_change`, `listed`, `event`, `renamed`…) são só texto da vida e **nunca mudam o estado**.
- **`evidence`** fica para o autor (Editor), nunca para o visitante (D11).
- **`time.json › events[]`** ganha `md`.
- **Defeitos na camada de tempo dele** (para o agente de dados corrigir em `tools/build_time_layer.py` antes de converter):
  - `function_change` faz renascer um lugar perdido: Trindade e São Francisco ficam «gone» em 1756 e «standing» em 1900.
  - `built_start` sem `built_end` = em obra para sempre: Carmo «em obra» de 1389 a 1755.
  - Galerias Romanas «de pé» de 1300 a 1756, mas estavam enterradas (achadas em 1771).
  - Santa Engrácia: a obra de 1682-1966 (as «obras de Santa Engrácia») lê-se «de pé».
  - Sucessor no mesmo sítio: a Ópera do Tejo (x 1542) e a Praça do Comércio (x 1668) caem a 100-200 cm do Paço da Ribeira (x 1757). Um lugar da cidade que sucede ou fica junto de um lugar do painel deve herdar a posição desse lugar.
  - Torre: 1519 no JSON, 1520 no protótipo (D4 do `integration_plan.md`).

### 2.2 O que se reaproveita (nada se constrói de novo sem dono)
- `TimeState`, `WallTimeHost`, `PlaceTimeRule`, `PlacePresenceRule`, `EraRule`, `GalleryOrderRule`, `TimeOfferRule` (`_time.md`, tabela de donos).
- Kit: `TsPeriodKey`, `TsPeriodHead`, `TsTimeline`, `TsAxis`, `TsRingMark`, `TsStatusDot`, `TsChip` (Value), `TsSheet` (doca), `SubRowView` (`PeriodLook`).
- Média: a barra de períodos decidida (filtros, md-02b) e a Timeline (md-03) já fazem o par dourado/acento. A `TsPeriodBar` é essa barra tirada da Média para o kit.

## 3. Maquetas
`mockups/index.html` (decisões no topo); fonte `mockups/build_mockups.py` (corre outra vez: `python proj_guides/domains/time/study/mockups/build_mockups.py`). Parede = recortes do painel real do Panorama; Torre = media do protótipo dele (créditos em `SourceMedia/.../media/credits.json`).

| Pedido | Prints |
|---|---|
| Controlo do tempo em 4 looks | `control_PL` (RECOMENDADO), `control_PD`, `control_PlL`, `control_PlD`; opções `opt_B`, `opt_C`, `opt_D` |
| Parede em 1300 / 1700 / 1756 / 2026 | `wall_1300_PL`, `wall_1700_PL`, `wall_1756_PL`, `wall_2026_PL` |
| Opções para lugares que não existem no ano | `absent_N1` (rec), `absent_N2`, `absent_G1`, `absent_G2` (rec), `absent_G3`, `absent_G4` |
| Estados do marcador (kit) | `states_PL`, `states_PD`, `states_PlL`, `states_PlD` |
| Galeria e Pesquisa por período | `gallery_period`, `gallery_filters`, `search_period` |
| «Its life» da Torre de Belém | `card_about`, `card_life` |
| Um lugar de hoje que não está no painel | `city_today`, `city_open`; planeado `planned` |

**O que ainda não está bom nas maquetas:** o Playful é aproximado (contorno à mão por filtro, não o pincel do kit); a faixa do céu em AR é um desenho, não se sabe como se vê numa sala (por isso fica para o Panorama); a régua com 8 paragens a 390 pt mostra só 5 rótulos.

## 4. Rondas por ordem
Ordem do BOARD: Kit (U-KIT-DEMO-SHEET → U-KIT-ONE-LOOK) e Navegação primeiro; Marcadores + Tempo são o 6.º domínio. As rondas de regra (sem aspeto) podem ir antes; as de aspeto esperam pelo kit limpo e pelo marcador do kit.

| # | Ronda | Tam. | Faz | Depende | Antes de 20 Jan? |
|---|---|---|---|---|---|
| 1 | **U-TIME-RULES** | M | `PeriodRule` em WallTime (a Média passa a cliente, nada muda à vista); `PeriodChoice` com D1; `PlaceTimeRule` com os 8 estados derivados do formato de hoje; EditMode | D1, D2-D4 | **sim** |
| 2 | **U-KIT-PERIODBAR** | L (peça de kit partilhada) | `TsPeriodBar` + página de demo com opções → tu escolhes; galeria e doca da parede como clientes sem argumentos; `TimeControlView` apagado | 1; U-KIT-ONE-LOOK | **sim**, se a fila do kit deixar (risco médio) |
| 3 | **U-TIME-MARK** (= U-MARK-STATES do estudo dos marcadores, juntas) | S | os estados do §1.2 no `TsPlaceMark`, folha de opções; `TimeMarkersSettings` apagado | U-KIT-WORLD-MARK, U-MARK-1 | só se a U-MARK-1 fechar até ~12 Jan |
| 4 | **U-TIME-WALL** | M | marcadores leem o estado; contador; ênfase do período; pílula do tempo | 1, 3 | versão curta (escondido / de pé / danificado / perdido) **sim** |
| 5 | **U-TIME-CARD** | S | eixo «Its life» com estados; página «Its life» na `TsTimeline`; a Torre como prova | 1; dados da Torre (agente de dados) | **sim** |
| 6 | **U-TIME-FIND** | S | entrega `PeriodRule` + ordem por data ao estudo da Pesquisa | 1; Pesquisa no kit | depende da Pesquisa |
| 7 | **U-TIME-TODAY** | S | `md` nos eventos; «On this day» | 1 | opcional |
| — | 20 Jan: tablet + mapa Immersal | | | | |
| 8 | **U-TIME-LIFE** | L | `lifecycle[]` no lugar; tabela «Life» no Editor (uma linha por evento); migração | depois dos testes | não |
| 9 | **U-CITY-BANDS** | M | faixas céu/rio/ponta leste no contentor | 8; Panorama | não |
| 10 | **U-TIME-SOON** | S | estado planeado, paragem «Soon» | 8; D10 | não |

**Para os testes de 20 Jan cabe:** o relógio e o período a falarem a uma só voz (1), a barra do kit na galeria e na parede (2), a parede a mudar com o ano em 4 estados (4 curta) e a vida da Torre no cartão (5). É o «viajar no tempo» que o estudo da vida da parede chama o momento forte, sem média nova.

## 5. Fontes
- O estudo dele: `_6.5_Panorama_Dev_Wall/time_layer/README.md` (§2 trabalhos de referência com links: Venice Time Machine, NYPL Space/Time Directory, OldMapsOnline, Histropedia, City & Spectacle, Lisboa Story Centre; §5 ideias de «wow»; §6 qualidade dos dados).
- `_4.8_Timeline_Study.md` §3 (Brehmer et al. 2017, escala sequencial; Barton & Levstik 1996, mudanças visíveis antes de datas; Street View «voltar ao mais recente» = ⌂).
- Decisões em vigor: `_time.md` § Decisões (TI-01..12, MD-07/168/348/349/600).

### Notas
