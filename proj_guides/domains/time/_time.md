# Tempo · plano do domínio por rondas (v5, 30 Dez)

Estado: a casa única do domínio Tempo. v5 = o v4 (29 Dez, 23h) reorganizado por rondas, com as decisões dele de 30 Dez (página v4) dentro da ronda a que pertencem; nenhum facto saiu (inventário e conflitos antigos no **Apêndice**). Página de validação: https://claude.ai/artifact/37g212jhove7SgPQFkenrp. Maquetas: `study/v4/` (`_src/build_v4.py` reusa o motor do v2); v2 e v1 só fonte. Prints relativos a esta pasta. Código relativo a `TileStories/Assets/Framework/`; `WT/` = `WallTime/`.

**Sincronia com a Pesquisa:** as rondas do Tempo correm dentro da sequência da Pesquisa + Filtros (`search-games/_search-games.md` Ronda 1 e Ronda 4). Aqui fica só o que é do Tempo; o que a Pesquisa faz com ele lê-se lá.

**Cores:** 🔵 decidido por ele (id, data) · 🔴 aberto · 🟢 recomendação (tomada até ele responder).

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`. Sem nota = fica como está.

## Como funciona o domínio
- **Um só tempo, global por parede:** `WT/Runtime/State/TimeState.cs` (um valor por eixo; só `SetTime`/`SetZoom`/`Home` escrevem; um evento `Changed`). Esse valor é uma **leitura**: um ano, ou um período (de–até) no eixo Anos; um ano é um período de largura zero. Todos os movimentos passam pelo varrimento único `TimeSweepRunner`. A parede, a galeria, a Pesquisa, o cartão e o Guia **leem o mesmo**; nenhum guarda um ano seu.
- **O Tempo diz QUANDO, os Marcadores dizem COMO:** o Tempo calcula o estado de cada lugar na leitura (`PlaceTimeRule`) a partir das datas do lugar e entrega-o; o aspeto (aro, etiqueta «−1755», «?», esbatido) e a Legenda «Map key» são dos Marcadores (`markers/study/v2`, MK-4, MK-9; a v5 deles refaz a legenda: «categoria do lugar» + «estado do lugar»). O Tempo não desenha nada na parede.
- **Tu, no Editor:** paragens e destaques da parede (3.1.4), épocas (8.2 › Eras), datas de cada lugar (3.3.1 › Built / Lost in / Today), data do que uma média mostra (5.1 › Depicts). O aspeto escolhe-se uma vez na página de demo da tab App (regra do aspeto, 29 Dez).
- **Ordem do BOARD:** Kit + Navegação → Cartão → Média → Contentor + On tap → **Marcadores + Tempo**. Rondas sem aspeto podem ir antes. Por evento, nunca por frame.

---

## Ronda U-TIME-PERIOD · a leitura (ano ou período) e quem entra · M · = ronda 0 da Pesquisa
Nome mantido: a Pesquisa depende dele. Sem aspeto (pode ir cedo). Depende: D1, D2 (🔵).

### Período escolhido: quem entra e que estado mostra (D1)
Escolher uma faixa de época no painel dá um período. Decide-se que lugares entram e em que ano cada um se desenha.
- RECOMENDADO A: `study/v4/img/p_strip.jpg` (linha «1755–1807 · Pombaline», barra azul entre as pontas) · `p_A_pomb.jpg` (cada lugar em 1755; Conceição Velha perdida) · `p_A_list.jpg` (o painel diz o resto: «lost 1755 · rebuilt 1770») · `p_A_med.jpg` (Medieval 1147–1415: o Limoeiro, 1367, aparece desenhado em 1367).
- B · ano capa escolhido por ti: `p_B_cover.jpg` (Conceição Velha = 1770), `p_B_editor.jpg` («Cover year by era» em 3.3.1, só as épocas em que o lugar vive; vazio = A). Mais fiel, mas até 213 lugares × 9 épocas.
- C · um só ano por período: `p_C_med.jpg` (1147: o Limoeiro vive no período mas fica escondido).
- 🔵 **D1 = A** (ele, 30 Dez, página v4): entram os lugares cuja vida **interseta** o período; cada um mostra o estado do seu **1.º ano dentro** (o início do período, ou o seu 1.º facto se nasce lá dentro); o painel lista tudo o que aconteceu dentro («In this period»). B só depois de 20 Jan e só como exceção (vazio = A) → U-TIME-LIFE. Substitui «sempre um ano» (D1 do v3); escolher uma época já não salta para a paragem principal.

### Uma só regra de «quem entra» para parede, galeria e Pesquisa (D2)
- RECOMENDADO: `study/v4/img/g_gallery.jpg` (galeria da Torre com o período da parede, Liberal: entram as 4 imagens cujo «Depicts» interseta o período). Hoje (Unity): `u_gal_timeline.jpg` (Timeline por períodos; rolar move o relógio; fica, só muda o teste de quem entra) — print em falta no disco.

| | Parede (lugares) | Galeria (média) | |
|---|---|---|---|
| O que lê | a leitura da parede | a mesma leitura | igual |
| O que a coisa tem | vida (1.º facto → perda/hoje) + eventos | «Depicts» (uma data ou de–até) | difere |
| Quem entra | vida ∩ leitura ≠ ∅ | «Depicts» ∩ leitura ≠ ∅ | **igual → `TimeSpanRule.Overlaps`** |
| Código de hoje | `PlaceTimeRule`: só um ano | época: 1.º ano do «Depicts» na época (`GalleryFilterRule.InEra`); paragem: a leitura cai no intervalo do registo (`TimeTagRule.Fits`) | difere (duas regras, nenhuma é interseção) |
| O que mostra | um estado (7) no ano capa | dentro/fora, sem estado | difere (fica) |
| Ordem | — | pelo 1.º ano do «Depicts» (`GalleryOrderRule`) | só da galeria |
| Teclas de período | paragens + faixas de época (`time.json`, `eras.json`) | as mesmas (`PeriodBarRule`) | igual |

- 🔵 **D2 = uma só regra de sobreposição** (ele, 30 Dez): «quem entra» = `TimeSpanRule.Overlaps(vida ou «Depicts», leitura)` em WT, também para a Pesquisa; o estado só na parede, a ordem só na galeria; a tecla de período da galeria escreve a leitura da parede. Um registo 1740–1760 passa a entrar em Barroco **e** em Pombalino (hoje só em Barroco). Nunca há um segundo valor de tempo.

### O que a ronda constrói
- `TimeState` único dono da leitura: `SetPeriod(from, to)` novo ao lado de `SetTime`; um só evento `Changed`.
- **`TimeSpanRule.Overlaps(span, leitura)`** novo em `WT/Runtime/Rules/When/`.
- **`CoverYearRule.Of(lugar, leitura)`** = 1.º ano dentro (início do período, ou o 1.º facto do lugar se nasce lá dentro; ano = o próprio ano).
- `PlaceTimeRule`: de 4 estados (`Before · Standing · Struck · Gone`, só um ano) para **7 estados** nesse ano. Regras de QUANDO (fixas, código): danificado até ao próximo «existe» ou 25 anos (o teu rascunho); em obra sem fim fecha aos 50 anos, salvo lista de obras longas (Santa Engrácia); sem data = antes do 1.º facto se esse facto é o painel, e 25 anos depois do último facto. 6 classes de evento (começa · existe · danifica · ruína · acaba · planeado); os outros tipos são só texto. Períodos semiabertos `[de, até)`: 1755 é Pombalino, não Barroco. Correções na fonte antes de converter: `panorama_strategy.md` §3.1.
- `EraRule.Of/Fits` única «época» e ordem por data em WT; a galeria passa a cliente (`PeriodBarRule`/`GalleryFilterRule.InEra` e o teste de paragem saem da Média). `WhatChangedRule` alimenta «In this period».
- EditMode: Conceição Velha 1755–1807, Limoeiro em Medieval, registo 1740–1760.
- Editor, definições, navegação: nada nesta ronda. Dados: `time.json` (eixos, paragens, casa `c1700`, `md` nos eventos), `eras.json`, `places/<id>.json › built[] · lost_in · today.state`; «Depicts» da média já é um intervalo (`when[]`).

## Ronda U-TIME-GUIDE · o que o Guia IA recebe · S
Depende: U-TIME-PERIOD.
- **Contexto do Ask** (novo, `AskContextRule`; hoje não leva o ano): `{leitura (ano ou de–até), época, paragem e frase, em casa?, contagens «13 lost · 11 damaged», os 5 primeiros de «What changed» / «In this period»}`.
- Já existe: «Go to a time» nos passos (`TimeRule.StepTimeOf`, `TourPlanRule.cs:97`). Planeado (M5c, rondas do Guia): `set_time` no Ask escreve pelo `TimeState` com `TimeMover.Ask` (ano ou período).
- Deixa: travessia de paragem (`StopCrossed`, primeira vez) → frase da época (`time.grows`, registado, sem vista).

## Ronda U-KIT-TIMEBAR · a peça do kit `TsTimeBar` · L
Depende: U-TIME-PERIOD; U-KIT-ONE-LOOK. Sai `TimeControlView` (apagado) e a barra própria de `GalleryFilterBar` (a galeria passa a cliente; ver Em falta, 2).

### `TsTimeBar`: linha e régua
- RECOMENDADO: `study/v2/img/kit_demo.jpg` (página de demo; valores por omissão = as recomendações) · a linha nos 4 looks `t2_A_pl.jpg`, `t2_A_pd.jpg`, `t2_A_ql.jpg`, `t2_A_qd.jpg` · tablet `t2_A_tab.jpg`. Base de hoje: `d_kit_timeline.jpg` (kit `TsTimeline`, print em falta no disco).
- Forma **«linha»** (fechada; mostra o ano ou o período com uma barra azul entre as pontas) e forma **«régua»** (painel e galeria; período = duas pegas + faixa da época acesa), feita de `TsAxis`, `TsPeriodKey`, «Time point» (1.2.4). Painel = `TsSheet` forma doca. Página de demo na tab App; clientes sem argumentos de aspeto.
- 🔵 Linha mínima sempre visível em baixo com o ano e um ⌃ (ideia dele, BOARD l. 9, 29 Dez); substitui `_4.8` Q7 («nunca um botão permanente no AR») e o fecho aos 25 s do `TimeControlView`.
- 🔵 Escala da régua: passos iguais com as datas escritas; Expert pode ver o espaço real (`_4.8` Q2, construído em `TimeControlRule.cs`). Prints: `t4_stops.jpg` (A, por paragens) · `t4_eras.jpg` (B: 1755–1758 quase colados) · `t4_linear.jpg` (C: 1700–2026 espremido em 1/3).
- 🔵 Painel = folha-doca que empurra o Azu (TI-01). Prints: `mo_1.jpg` → `mo_2.jpg` → `mo_3.jpg` (toque na linha → a doca sobe → aberta) · B `t3_B_page.jpg` (página inteira: deixas de ver a parede mudar) · C `t3_C_grow.jpg` (a linha cresce: sem lugar para «o que mudou» nem a Legenda).
- 🔵 Superfície dos painéis do Tempo sobre a parede: vidro c (+0,25 só em barras e painéis sobre conteúdo; ele, 30 Dez), sem blur (BOARD 29 Dez). Valor do kit, nunca do Tempo.

## Ronda U-MARK-STATES · os estados no marcador · S · dos Marcadores
Dona: `markers/_markers.md` §7 (ronda 4, = U-TIME-MARK). Depende: U-KIT-WORLD-MARK. O Tempo só entrega o contrato (ronda U-TIME-WALL).
- 🔴 **`TimeMarkersSettings` e a linha 2.4 «Through time»** (modo por parede hide/ghost/always, hollow/faded, tag): o `_markers.md` mantém-nos (construídos e decididos); este doc propunha tirá-los (regra do aspeto 29 Dez + MK-4: o aro da condição lê o ano). 🟢 Resolve-se na U-MARK-STATES: o que é aspeto vai para o default do kit, o que é sentido (a parede mostra estados no tempo ou não) fica na parede. Até lá vale o `_markers.md`.

## Ronda U-TIME-BAR · a linha no AR e o painel do Tempo · M
Depende: U-KIT-TIMEBAR; Contentor. **Sem zoom nem dia** (🔵 29 Dez: a simulação de um dia é da Vida da parede).

### O fluxo do visitante
1. Abre em c. 1700 («como pintado»): a linha diz o ano — `study/v2/img/sb1.jpg`, em casa `t2_A_home.jpg` («c. 1700 Baroque»).
2. Arrasta a linha → o ano muda (1756: a Conceição Velha fica oca «−1755») — `sb2.jpg`, `t3_drag_pl.jpg`.
3. Toca no ano ou no ⌃ → o painel doca sobe — `mo_1-3.jpg`, `t3_half_pl.jpg` (4 looks: `t3_half_pd/ql/qd.jpg`; tablet `t3_half_tab.jpg`, doca de 680 pt ao centro).
4. Toca numa faixa de época → período (D1): `study/v4/img/p_A_pomb.jpg`. Arrastar a pega amarela → volta a um ano.
5. Puxa o painel para cima → «In this period · 1755–1807» / «What changed» — `p_A_list.jpg` (`t3_full_pl.jpg` é o v2, só com o ano). Toca num lugar → On tap desse lugar (contentor do mundo); Back volta ao painel.
6. Linha «neste ano» + «Legend ›» → Map key; Back volta — `t8_A_panel.jpg`, `t8_legend.jpg` (pré-visualização; dos Marcadores).
7. ⌂ → c. 1700 (`sb4.jpg`). Fecha no ✕, Back ou a puxar; a leitura fica. Volta a casa também no fim de um tour e após 30 min (construído).
- Final: `final_phone.jpg` (1756, linha fechada) · `final_tab.jpg` (tablet, painel aberto).
- Hoje (Unity, sai): `u_time_closed.jpg` (chip «Through time»), `u_time_open_1755.jpg` (régua aberta) — prints em falta no disco.

### Onde fica a linha
- RECOMENDADO A · linha ao centro: `t2_A_pl.jpg` · B pílula à esquerda `t2_B_pl.jpg` (fica no canto do Azu e lê-se como botão) · C na barra `t2_C_pl.jpg` (o ponto cai atrás do Guide) · D chip debaixo da pesquisa `t2_D_pl.jpg` (longe do polegar, lê-se como filtro).
- 🟢 A (v2; no plano desde o v3, nunca contestado).
- 🟢 Entrada da Legenda: no painel do Tempo (A, `t8_A_panel.jpg`), não com (i) na linha fechada (`t8_B_info.jpg`) nem só nos filtros (`t8_C_filters.jpg`).
- 🔵 TI-02 (nomes no tablet sobem com uma linha vs escondidos pela folha, V1f4) passa para o LOD (quem aparece com a folha aberta).

### O que a ronda constrói
Linha no AR (pé do `WorldLayer`; hoje o `TimeControlView` é peça lateral do `WorldLayer`, DC-304, e o `WorldBarGuard` só o deixa a ele), ⌃ → painel doca, ⌂, faixas de época = período, linha «neste ano» + Legend ›, «What changed / In this period»; uma folha de cada vez (`one_control`). Definições: nenhuma chave do visitante (o ano não é preferência; SE-32 «Time on the wall» fica em «Later…»); respeita Reduzir movimento (sem fade/deslize), Calm (sem bolha), texto grande (o ano cresce). Editor: nada novo.

## Ronda U-TIME-WALL · a parede segue a leitura · M
Depende: U-TIME-PERIOD, U-MARK-STATES. Hoje `PlacePresenceRule` + `time_markers` estão construídos **sem leitor**: nenhum marcador muda com o ano.
- `WallTimeHost.Changed` → `Overlaps` + `CoverYearRule` + `PlaceTimeRule` → `PlaceMarkState` por lugar; fade 250 ms (`UiMotion`); entrada do LOD.
- **Contrato com os Marcadores:** o Tempo entrega por lugar `In` (entra na leitura?), `CoverYear`, `PlaceTimeState` nesse ano (7 estados), `LostIn`/ano de início (etiqueta) e `EventsInside[]` (o que aconteceu dentro do período, para uma marca «mudou aqui» se os Marcadores a quiserem) — via `PlaceMarkState` (puro, dos Marcadores). O LOD recebe o estado como entrada (`LodPlaceRule`), nunca escreve opacidade sua.
- Para 20 Jan, versão curta: escondido / de pé / danificado / perdido / sem data.

### Lugar ainda não construído, já perdido, sem data
- Prints (v2): ainda não construído `study/v2/img/t5_hide.jpg` (B, escondido) vs `t5_ghost.jpg` (A do v2, fantasma + ano); perdido `t6_hollow.jpg` (oco + «−1755») vs `t6_hide.jpg`, `t6_fade.jpg`; sem data `t7_mute.jpg` (esbatido) vs `t7_hide.jpg`, `t7_normal.jpg`. Referência dos estados: `markers/study/v2/img/states_sheet_pl.jpg` (a v5 dos Marcadores refaz a legenda) e `study/v2/img/ref_marcadores_m3_estados.jpg`.
- 🔵 Ainda não construído = **escondido** (`_4.8` Q3, confirmado no Lab; omissão Unity `Hide`; `not_yet` = escondido na tua camada; folha M3 dos Marcadores v2). O fantasma do v2 (T5) não entra.
- 🔵 Sem data = **estado próprio, visível** (o teu veredito, `time_layer/README.md` «Unknown must be a visible state»; `integration_plan` D12). O aspeto («?» em aro de pontos) é dos Marcadores; o «esbatido sem etiqueta» do v2 (T7) não entra.
- 🔵 O aspeto dos estados é dos Marcadores (ele, 29 Dez 23h, página v3); aqui só o contrato.

## Ronda U-TIME-CARD · o tempo no cartão · S
Depende: U-TIME-PERIOD.
- Prints: `study/v2/img/o_card_about.jpg` («Its life» com os estados nos pontos) · `o_card_life.jpg` (página «Its life») · hoje `u_card_chip.jpg` (chip «In 1755 ×», em falta no disco).
- 🔵 Construído e decidido (DC-12, DC-307): linha «Its life» (tocar num ponto move o relógio), chip «In 1755 ×» (= ⌂, volta a casa), bloco Timeline (`QuickFactsBlockView.cs`, `CardTimeChip.cs`, `TimelineBlockView.cs`). «Its life ›» = `PathPage`.
- A ronda: pontos de estado em «Its life», os do período acesos; página «Its life» na `TsTimeline`.

## Ronda U-FIND-2 · o grupo WHEN e «outros tempos» · M · da Pesquisa
Dona: `search-games/_search-games.md` Ronda 4 e as regras da Ronda 1. Depende: U-FIND-1 e U-TIME-PERIOD. O Tempo dá a leitura, `Overlaps`, `PlaceTimeRule`, `eras.json`/`time.json`/`EraRule` e `GalleryOrderRule`; a Pesquisa não guarda tempo seu. 🔵 D2 do v3 (chip «This era» no painel do Tempo, `sb3.jpg`) saiu: a Pesquisa é do seu domínio e a galeria já rola para o ano (MD-07).

## Ronda U-TIME-TODAY · «On this day» · S
Depende: U-TIME-PERIOD; dados. `md` nos eventos de `time.json`; usa a oferta de data já construída (`WT/Runtime/Rules/Offers`).

## Dados das épocas e do Panorama · rondas do `panorama_strategy.md`
U-TL-SOURCE, U-TL-CONVERT, U-TIME-DATA correm à parte e não se repetem aqui. A fonte dele `time_layer.json` (`_6.5_Panorama_Dev_Wall/time_layer/`: 213 lugares, 14 épocas, 36 eventos, 36 pessoas) nunca é lida pela app: o conversor `tools/wall_content_build.py` escreve `time.json`/`eras.json`/`places/`. Decisões P1-P6 em `integration_plan.md`.

### Que épocas (D3)
- RECOMENDADO A · as tuas épocas a partir de 1147: `study/v2/img/t3_half_pl.jpg` · B os 5 estilos de hoje: `d3_B_styles.jpg` (de 1755 até hoje é tudo «Pombaline»; em falta no disco). Hoje no Editor: `e_eras.jpg` (8.2 › Eras, em falta no disco).
- 🔵 **D3 = as 9 eras a partir de 1147** em `eras.json` (ele, 30 Dez); os 5 estilos da LivingRoom ficam para uma lente depois (`kind: style`). Formato: `eras.json › terms[] {key, kind, name, short, from, to}` (TI-07/08/11).

---

## Depois de 20 Jan (tablet + mapa)
- **U-TIME-LIFE · L** (depois dos testes): `lifecycle[]` no lugar, tabela «Life» em 3.3.1 (uma linha por evento), estado «planeado»; coluna «Cover year by era» (vazio = regra) e `cover{era: ano}` só se a D1 B for pedida.
- **U-CITY-BANDS · M** (depende U-TIME-LIFE): faixas céu/rio/ponta leste no contentor do mundo.
- **Lupa, jogos · L** (depois do Guia): as regras já existem (`Loupe`, …); só vistas. 3.1.4 já as mostra a cinza «Planned» (sons do ano, camas do dia, lupa, jogos).
- **Dia, zoom de 1755, «Um dia em 1700»** → Vida da parede (simulação de um dia = R10 + R4, `wall-life/_wall-life.md` ronda U-LIFE-KIT-1; usa as regras `Day`/`DayShow` do WT).

## Ordem e o que entra até 20 Jan
U-TIME-PERIOD → U-TIME-GUIDE → U-KIT-TIMEBAR → U-MARK-STATES → U-TIME-BAR → U-TIME-WALL → U-TIME-CARD → U-FIND-2 → U-TIME-TODAY · 20 Jan · U-TIME-LIFE → U-CITY-BANDS → lupa, jogos.
**Para 20 Jan:** U-TIME-PERIOD, U-TIME-GUIDE, U-KIT-TIMEBAR, U-MARK-STATES, U-TIME-BAR, U-TIME-WALL (curta), U-TIME-CARD. Editor: nada novo por parede antes de 20 Jan (3.1.4 e 8.2 existem; «Importance» decide que paragens têm nome; sai 2.4 › Through time só se a U-MARK-STATES o decidir).

### Notas

---

## Em falta ou contraditório (achado na reorganização, 30 Dez)
1. **Prints citados pela página v4 e ausentes do disco** (`study/v4/img/` só tem 8): `u_time_closed`, `u_time_open_1755`, `u_card_chip`, `u_gal_timeline`, `e_time_axes`, `e_place_331`, `e_eras`, `d_kit_timeline`, `d3_B_styles`. Os `m_*` e `mk_states_sheet_pl` existem como originais em `study/v2/img/` e `markers/study/v2/img/states_sheet_pl.jpg`.
2. **`GalleryFilterBar` com dois donos de ronda:** U-KIT-TIMEBAR («a galeria passa a cliente, sai a barra própria») e U-KIT-FILTERS da Pesquisa («`GalleryFilterBar` cliente»). Idem `InEra`: sai na U-TIME-PERIOD e na U-FILTER-CORE.
3. **Os 7 estados nunca têm nome** neste doc (só os 4 de hoje e as 6 classes de evento); a Pesquisa D2 usa 3 («de pé · danificado · perdido») e o «Para 20 Jan» 5.
4. **Posição da linha (T2) e entrada da Legenda (T8)** são recomendações do v2 nunca registadas como decisão dele.
5. **Dia, zoom de 1755 e «Um dia em 1700»:** a Vida da parede só tem R10 + R4 na demo da U-LIFE-KIT-1; nenhuma ronda dela constrói o eixo Dia nem o zoom de 1755 (talvez U-WL-MOMENTS: «the morning of 1 November» da 6.3).
6. **`_markers.md` l. 182** ainda cita «`_time.md` pede `TsPlaceMark` (7 estados)»: este doc pede `PlaceMarkState`.
7. **Ordem dos domínios:** BOARD l. 15 (Marcadores + Tempo em 6.º) vs l. 105 (Tempo depois do Guia IA).

---

## Apêndice · inventário (o que já existe, v4 29 Dez)
Marcas: **D** decidido (onde) · **C** construído (ficheiro) · **⚠** conflito · **?** aberto.

### A.1 Código e dados
| Peça | Onde | Marca |
|---|---|---|
| Relógio, varrimento, eventos `time` (change/travel), volta a casa após 30 min | `WT/Runtime/State/TimeState.cs`, `TimeSweepRunner.cs`, `TimeEvents.cs`, `WallTimeHost.cs` | C (M1, M4e1/e2) |
| Eixos Anos + Dia, paragens com importância, destaque 1755 (manhã de 1 Nov), ofertas de data, atos rápidos, sol | `WT/Runtime/Data/*`, `Rules/Axes`, `Zoom`, `Offers`, `Solar`; `Apps/LivingRoom/Data/time.json` | C; D `_4.8` Q1, Q4 |
| Escala da régua | `WT/Runtime/Control/TimeControlRule.cs` | D `_4.8` Q2 · C |
| Controlo «Through time» (chip → régua, «As painted», «Done», fecha aos 25 s) | `WT/Runtime/Control/Screen/TimeControlView.cs`, nas cenas LivingRoom/PanoramaDev | C, fora do kit → sai (U-KIT-TIMEBAR) |
| Uma só data: `TimeTag`/`When` e um só leitor (`ParseDate`, `TimeTagRule.Fits`, eixo vazio = Anos) | `WT/Runtime/Rules/When`, `Dates` | D TI-06 · C |
| Épocas `EraRule`; LivingRoom = 5 estilos (Medieval…Pombalino) | `WT/Runtime/Rules/Eras/EraRule.cs` | D TI-07/08/11 · C; D3 → 9 eras |
| Interesses no mesmo `eras.json` (`kind: interest`) | DC-332 (provisório) | D? (Arquiteto) |
| Estado de um lugar no ano; `today.state` standing/altered/gone | `WT/Runtime/Rules/Places/PlaceTimeRule.cs`, `Wall/Runtime/Data/PlaceData.cs` | C (4 estados, só um ano) → 7 + período (U-TIME-PERIOD) |
| Quem aparece no ano (`PlacePresenceRule`) + modo por parede `time_markers` | `WT/Runtime/Rules/Places/PlacePresenceRule.cs`, `Wall/Runtime/Data/TimeMarkersSettings.cs` | C, sem leitor; ⚠ U-MARK-STATES |
| O que mudou entre paragens, lupa, aspeto do dia, mostrador do dia, «Um dia em 1700», propostas de paragens, travessia de paragem | `WT/Runtime/Rules/WhatChanged`, `Loupe`, `Day`, `DayShow`, `Proposals`, `Crossing` | C regras, sem vista; `Day`/`DayShow`/zoom de 1755 → Vida da parede |
| Galeria: filtro por período (paragens, momentos, épocas), ordem por data, vista Timeline que move o relógio | `Media/Runtime/Rules/PeriodBarRule.cs`, `GalleryFilterRule.cs`, `Page/GalleryFilterBar.cs`, `MediaTimelineView.cs`; `WT/Runtime/Rules/Gallery/GalleryOrderRule.cs` | D MD-07/348/349/600 · C; D2 → `Overlaps` |
| Cartão: «Its life», chip «In 1755 ×», bloco Timeline | `Card/Runtime/Blocks/About/QuickFactsBlockView.cs`, `Card/Runtime/Time/Screen/CardTimeChip.cs`, `Blocks/Stories/TimelineBlockView.cs` | D DC-12, DC-307 · C |
| Vida da parede: um uso só toca se o `when` cabe e o lugar existe | `Wall/Runtime/WallLife/WallLifePlayer.cs:64` | C |
| Guia: passo «Go to a time»; o contexto do Ask não leva o ano | `Guide/Runtime/Rules/Tour/TourPlanRule.cs:97`, `Ask/AskContextRule.cs` | C passo; falta contexto (U-TIME-GUIDE) |
| Pesquisa: sem faceta de tempo | `Find/…/FilterFacetEvaluator.cs`; nó `app.screens.find.era-filter` («later») | U-FIND-2 |
| Panorama: sem `time.json`/`eras.json` | `_6.5_Panorama_Dev_Wall/time_layer/`; `integration_plan.md`, `panorama_strategy.md` | D P1-P6 · rondas de dados |

### A.2 Editor (construído)
3.1.4 The wall's time (eixos, paragens, destaques, dia, regras, ofertas, atos, sol; «Planned» a cinza: sons do ano, camas do dia, lupa, jogos) · 3.3.1 Identity › Built / Lost in / Today + linha da vida · 2.4 Markers › Through time (⚠ U-MARK-STATES) · 5.1 Depicts (`TimeTagPicker`) · 8.2 Terms › Eras (TI-10/12) · empurrar ao vivo para o Play (`LivePlayModeTimeApplier`). Ficheiros em `WT/Editor/`. Prints de hoje (em falta no disco): `e_time_axes.jpg`, `e_place_331.jpg`, `e_eras.jpg`.

### A.3 Lab
`lab_src/src/world/time-plan.js` (regras), `time-control.js` (régua + migalha do zoom), `time-wall.js` (marcadores pelo ano), `time-card.js`, `time-day*.js`, `time-loupe.js`, `time-journey.js`, `time-games.js`. Confirmado por ti (`_4.12` l. 13, 34). `time-panel.js`/`visit-time.js` são a duração da visita, não o tempo da parede.

### A.4 O que saiu dos estudos anteriores (regra «a mais nova vale»)
- v2 storyboard C (`sbC1.jpg`, `sbC2.jpg`: ano dourado + período azul, «Baroque cleared») e T1 (`t1_A_year`, `t1_B_period`, `t1_C_both`) → substituídos pela D1 v4.
- v2 T3 «tocar em Baroque → c. 1700» (`t3_era_pl.jpg`) → agora a faixa dá o período (D1).
- v2 T5 fantasma, T7 esbatido sem etiqueta → saem (ronda U-TIME-WALL).
- D2 do v3 (chip «This era») e D4 do v3 (zoom e dia no painel) → saem (rondas U-FIND-2 e U-TIME-BAR).
- Comentários dele de 29 Dez 23h (página v3): período vs ano → D1; aspeto dos marcadores → Marcadores; filtros da Média vs tempo → D2; dia → Vida da parede. De 30 Dez (página v4): aceita D1-D3; próximo = plano final por rondas em sincronia com a Pesquisa (este doc).

- **Architect, 30 Dez:** `GalleryFilterBar` e `InEra` têm um só dono: a ronda U-FILTER-CORE da Pesquisa (o Tempo só aponta). As 9 maquetas v4 que faltam no disco: refazer só se a página voltar a ser precisa.

- **Seam pedido pela U-WL-STAGE (30 Dez):** a paragem `quake` do `time.json` precisa do instante (1755-11-01 09:40); a Vida da parede lê-o por um seam do Tempo, nunca escreve a data no código da parede.
