# Tempo · v2 (estudo v3, 29 Dez)

Estado: a casa única do domínio Tempo. Começa pelo inventário do que já está DECIDIDO ou CONSTRUÍDO; o estudo v2 (`study/v2/`) e o v1 (`study/study.md`) ficam como fonte das maquetas, não como decisão. Página de validação (plano → prints → decisões abertas): o Arquiteto publica-a. Código relativo a `TileStories/Assets/Framework/`; `WT/` = `WallTime/`.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`. Sem nota = fica como está.

## 1. Como funciona o domínio
- **Um só tempo, global por parede:** `WT/Runtime/State/TimeState.cs` (um valor por eixo; só `SetTime`/`SetZoom`/`Home` escrevem; um evento `Changed`). Todos os movimentos passam pelo varrimento único `TimeSweepRunner`. A parede, a galeria, a Pesquisa, o cartão e o Guia **leem o mesmo**; nenhum guarda um ano seu.
- **O visitante vê sempre um ano** (D1): em baixo, uma linha mínima com o ano, a época do ano e um ⌃. Arrastar muda o ano; tocar no ano ou no ⌃ abre o **painel do Tempo** (folha-doca, empurra o Azu: TI-01). Abre e volta em c. 1700 («como pintado») no ⌂, no fim de um tour e após 30 min (construído).
- **O Tempo diz QUANDO, os Marcadores dizem COMO:** o Tempo calcula o estado de cada lugar no ano (`PlaceTimeRule`) a partir das datas do lugar e entrega-o; o aspeto (aro, etiqueta «−1755», «?», esbatido) e a Legenda «Map key» são do domínio Marcadores (`markers/study/v2`, MK-4, MK-9). O Tempo não desenha nada na parede.
- **A época é o nome do troço onde o ano está** (`EraRule.Of`). Uma lista pode seguir «esta época» (D2); nunca há um segundo valor de tempo.
- **Tu, no Editor:** paragens e destaques da parede (3.1.4), épocas (8.2 › Eras), datas de cada lugar (3.3.1 › Built / Lost in / Today), data do que uma média mostra (5.1 › Depicts). O aspeto da linha escolhe-se uma vez na página de demo da tab App (regra do aspeto, 29 Dez).

## 2. Inventário (o que já existe)
Marcas: **D** decidido (onde) · **C** construído (ficheiro) · **⚠** conflito · **?** aberto.

### 2.1 Código e dados
| Peça | Onde | Marca |
|---|---|---|
| Relógio, varrimento, eventos `time` (change/travel), volta a casa após 30 min | `WT/Runtime/State/TimeState.cs`, `TimeSweepRunner.cs`, `TimeEvents.cs`, `WallTimeHost.cs` | C (M1, M4e1/e2) |
| Eixos Anos + Dia, paragens com importância, destaque 1755 (manhã de 1 Nov), ofertas de data, atos rápidos, sol | `WT/Runtime/Data/*`, `Rules/Axes`, `Zoom`, `Offers`, `Solar`; `Apps/LivingRoom/Data/time.json` | C; D `_4.8` Q1, Q4 |
| Escala da régua: passos iguais com as datas escritas; Expert pode ver o espaço real | `WT/Runtime/Control/TimeControlRule.cs` | D `_4.8` Q2 · C |
| Controlo «Through time» (chip → régua, «As painted», «Done», fecha aos 25 s) | `WT/Runtime/Control/Screen/TimeControlView.cs`, nas cenas LivingRoom/PanoramaDev; peça lateral do `WorldLayer` (DC-304), `WorldBarGuard` só o deixa a ele | C, fora do kit → sai (U-KIT-TIMEBAR) |
| Uma só data: `TimeTag`/`When` e um só leitor (`ParseDate`, `TimeTagRule.Fits`, eixo vazio = Anos) | `WT/Runtime/Rules/When`, `Dates` | D TI-06 · C |
| Épocas: `eras.json › terms[] {key, kind, name, short, from, to}`, `EraRule` | `WT/Runtime/Rules/Eras/EraRule.cs`; LivingRoom = 5 estilos (Medieval…Pombalino) | D TI-07/08/11 · C; ⚠ D3 |
| Interesses no mesmo `eras.json` (`kind: interest`) | DC-332 (provisório) | D? (Arquiteto) |
| Estado de um lugar no ano: `Before · Standing · Struck · Gone`; `today.state` standing/altered/gone | `WT/Runtime/Rules/Places/PlaceTimeRule.cs`, `Wall/Runtime/Data/PlaceData.cs` | C (4 estados) → 7 (U-TIME-PERIOD) |
| Quem aparece no ano (`PlacePresenceRule`) + modo por parede `time_markers` (hide/ghost/always, hollow/faded, tag) | `WT/Runtime/Rules/Places/PlacePresenceRule.cs`, `Wall/Runtime/Data/TimeMarkersSettings.cs` | C, **sem leitor**: nenhum marcador muda com o ano; o modo por parede sai (regra do aspeto 29 Dez + MK-4) |
| O que mudou entre paragens, lupa, aspeto do dia, mostrador do dia, «Um dia em 1700», propostas de paragens, travessia de paragem | `WT/Runtime/Rules/WhatChanged`, `Loupe`, `Day`, `DayShow`, `Proposals`, `Crossing` | C regras, **sem vista** |
| Galeria: filtro por período (paragens, momentos, épocas), ordem por data, vista Timeline que move o relógio | `Media/Runtime/Rules/PeriodBarRule.cs`, `GalleryFilterRule.cs`, `Page/GalleryFilterBar.cs`, `MediaTimelineView.cs`; `WT/Runtime/Rules/Gallery/GalleryOrderRule.cs` | D MD-07/348/349/600 · C; ⚠ D2 |
| Cartão: linha «Its life» (tocar num ponto move o relógio), chip «In 1755 ×» (volta a casa), bloco Timeline | `Card/Runtime/Blocks/About/QuickFactsBlockView.cs`, `Card/Runtime/Time/Screen/CardTimeChip.cs`, `Blocks/Stories/TimelineBlockView.cs` | D DC-12, DC-307 · C |
| Vida da parede: um uso só toca se o `when` cabe e o lugar existe | `Wall/Runtime/WallLife/WallLifePlayer.cs:64` | C |
| Guia: passo «Go to a time» (`TimeRule.StepTimeOf`); o contexto do Ask **não** leva o ano | `Guide/Runtime/Rules/Tour/TourPlanRule.cs:97`, `Ask/AskContextRule.cs` | C passo; falta contexto |
| Pesquisa: sem faceta de tempo | `Find/…/FilterFacetEvaluator.cs`; nó `app.screens.find.era-filter` («later») | planeado U-FIND-2 |
| Panorama: sem `time.json`/`eras.json`; a camada dele (213 lugares, 14 épocas, 36 eventos, 36 pessoas) entra pelo conversor | `_6.5_Panorama_Dev_Wall/time_layer/`; `integration_plan.md`, `panorama_strategy.md` | D P1-P6 · rondas de dados |

### 2.2 Editor (construído)
3.1.4 The wall's time (eixos, paragens, destaques, dia, regras, ofertas, atos, sol; «Planned» a cinza: sons do ano, camas do dia, lupa, jogos) · 3.3.1 Identity › Built / Lost in / Today + linha da vida · 2.4 Markers › Through time (sai) · 5.1 Depicts (`TimeTagPicker`) · 8.2 Terms › Eras (TI-10/12) · empurrar ao vivo para o Play (`LivePlayModeTimeApplier`). Ficheiros em `WT/Editor/`.

### 2.3 Lab
`lab_src/src/world/time-plan.js` (regras), `time-control.js` (régua + migalha do zoom), `time-wall.js` (marcadores pelo ano), `time-card.js`, `time-day*.js`, `time-loupe.js`, `time-journey.js`, `time-games.js`. Confirmado por ti (`_4.12` l. 13, 34). `time-panel.js`/`visit-time.js` são a duração da visita, não o tempo da parede.

### 2.4 Conflitos resolvidos pela regra «a mais nova vale»
- **Linha sempre visível** (BOARD l. 9, tu, 29 Dez) substitui `_4.8` Q7 («nunca um botão permanente no AR») e o fecho aos 25 s do `TimeControlView`.
- **Lugar ainda não construído = escondido** (`_4.8` Q3, confirmado no Lab; omissão Unity `Hide`; `not_yet` = escondido na tua camada; folha M3 dos Marcadores v2). O fantasma do v2 (T5) não entra.
- **Lugar sem data = estado próprio, visível** (o teu veredito, `time_layer/README.md` «Unknown must be a visible state»; `integration_plan` D12). O aspeto («?» em aro de pontos) é dos Marcadores; o «esbatido sem etiqueta» do v2 (T7) não entra.
- **Modo por parede `time_markers` e a linha 2.4 saem**: regra do aspeto (29 Dez) + MK-4 (o aro da condição lê o ano).
- **TI-02** (nomes no tablet sobem com uma linha vs escondidos pela folha, V1f4): passa para o LOD (quem aparece com a folha aberta).

## 3. As 6 dimensões
| Dimensão | O que o Tempo tem |
|---|---|
| Design / kit | **novo `TsTimeBar`** (L4, kit): forma «linha» (fechada) e forma «régua» (painel e galeria), feito de `TsAxis`, `TsPeriodKey`, «Time point» (1.2.4). Painel = `TsSheet` forma doca. Página de demo na tab App; clientes sem argumentos de aspeto. Saem `TimeControlView` e a barra própria de `GalleryFilterBar`. Estados dos marcadores = `TsPlaceMark` (Marcadores). |
| Código | `TimeState` único dono do ano · `EraRule.Of/Fits` única «época do ano» (sai `PeriodBarRule`/`GalleryFilterRule` da Média para WT) · `PlaceTimeRule` 7 estados (ainda não · em obra · de pé · danificado · ruína · perdido · sem data; depois: planeado) · `WhatChangedRule` alimenta «What changed» · por evento, nunca por frame. |
| Editor | Nada novo por parede: 3.1.4 e 8.2 existem; «Importance» decide que paragens têm nome. Sai 2.4 › Through time. Depois de 20 Jan: tabela «Life» em 3.3.1 (uma linha por evento). Sem linha «Time bar On/Off»: a linha aparece se a parede tem eixo Anos. |
| Dados | Framework: regras (código). Parede: `time.json` (eixos, paragens, casa `c1700`, `md` nos eventos), `eras.json`, `places/<id>.json › built[] · lost_in · today.state` (→ `lifecycle[]` depois). Fonte dele `time_layer.json` nunca lida pela app: o conversor `tools/wall_content_build.py` escreve. |
| Definições | Nenhuma chave do visitante (o ano não é preferência; SE-32 «Time on the wall» fica em «Later…»). Respeita Reduzir movimento (sem fade/deslize), Calm (sem bolha), texto grande (o ano cresce). |
| Navegação | A linha é parte do ecrã AR (não é página). Painel: abre na linha, fecha no ✕, Back ou a puxar; o ano fica. «What changed» → toque num lugar → On tap desse lugar (contentor do mundo); Back volta ao painel. «Legend ›» → Map key em «Through time»; Back volta. Cartão: «Its life ›» = `PathPage`; chip «In 1755 ×» = ⌂. |

### 3.1 Entrega aos Marcadores (o contrato)
- O Tempo entrega por lugar: `PlaceTimeState` (7 estados) + `LostIn`/ano de início (para a etiqueta) — via `PlaceMarkState` (puro, dos Marcadores), que junta estado no ano + condição + atenção.
- Regras de QUANDO (fixas, código): danificado até ao próximo «existe» ou 25 anos (o teu rascunho); em obra sem fim fecha aos 50 anos, salvo lista de obras longas (Santa Engrácia); sem data = antes do 1.º facto se esse facto é o painel, e 25 anos depois do último facto. 6 classes de evento (começa · existe · danifica · ruína · acaba · planeado); os outros tipos são só texto. Correções na fonte antes de converter: `panorama_strategy.md` §3.1.
- O LOD recebe o estado como entrada (`LodPlaceRule`), nunca escreve opacidade sua.

### 3.2 O que o Guia IA recebe
- **Contexto do Ask** (novo, `AskContextRule`): `{ano, época, paragem e frase, em casa?, contagens «13 lost · 11 damaged», os 5 primeiros de «What changed»}`.
- **Ações**: «Go to a time» já existe nos passos (`StepTimeOf`); `set_time` no Ask (M5c, planeado) escreve pelo `TimeState` com `TimeMover.Ask`.
- **Deixas**: travessia de paragem (`StopCrossed`, primeira vez) → frase da época (`time.grows`, registado, sem vista).

## 4. Plano de ação (rondas por ordem)
Ordem do BOARD: Kit + Navegação → Cartão → Média → Contentor + On tap → **Marcadores + Tempo**. Rondas sem aspeto podem ir antes. Dados: rondas do `panorama_strategy.md` (U-TL-SOURCE, U-TL-CONVERT, U-TIME-DATA) correm à parte e não se repetem aqui.

| # | Ronda | Tam. | Faz | Depende |
|---|---|---|---|---|
| 1 | **U-TIME-PERIOD** (= U-TIME-RULES do v1; nome mantido: a Pesquisa depende dele) | M | `EraRule.Fits` + ordem por data em WT, a Média passa a cliente (nada muda à vista); `PlaceTimeRule` 7 estados derivados dos dados de hoje; regra D2; EditMode | D1, D2 |
| 2 | **U-TIME-GUIDE** | S | ano, época, contagens e «What changed» no contexto do Ask | 1 |
| 3 | **U-KIT-TIMEBAR** | L | `TsTimeBar` (linha + régua) + página de demo; galeria cliente; `TimeControlView` apagado | 1; U-KIT-ONE-LOOK |
| 4 | **U-MARK-STATES** (dos Marcadores) | S | os estados no `TsPlaceMark`; sai `TimeMarkersSettings` e 2.4 | U-KIT-WORLD-MARK |
| 5 | **U-TIME-BAR** | M | linha no AR (pé do `WorldLayer`), ⌃ → painel doca, ⌂, linha «neste ano» + Legend ›, «What changed», zoom/dia (D4); uma folha de cada vez (`one_control`) | 3; Contentor |
| 6 | **U-TIME-WALL** | M | `WallTimeHost.Changed` → `PlaceTimeRule` → `PlaceMarkState` por lugar; fade 250 ms (`UiMotion`); entrada do LOD | 1, 4 |
| 7 | **U-TIME-CARD** | S | pontos de estado em «Its life»; página «Its life» na `TsTimeline` | 1 |
| 8 | U-FIND-2 (da Pesquisa, inclui a antiga U-TIME-FIND) | M | grupo WHEN e ordem por data | 1 |
| 9 | U-TIME-TODAY | S | `md` nos eventos, «On this day» (oferta existente) | 1; dados |
| — | 20 Jan: tablet + mapa | | | |
| 10 | U-TIME-LIFE | L | `lifecycle[]` no lugar, tabela «Life» no Editor, estado «planeado» | depois dos testes |
| 11 | U-CITY-BANDS | M | faixas céu/rio/ponta leste no contentor do mundo | 10 |
| depois | lupa, aspetos do dia, «Um dia em 1700», jogos | L | as regras já existem; só vistas | Vida da parede, Guia |

**Para 20 Jan:** 1, 2, 3, 4, 5, 6 (curta: escondido / de pé / danificado / perdido / sem data), 7.

## 5. Decisões abertas (só estas)
- **D1 · Sempre um ano?** Rec.: **sim, um só valor**; a época é o nome do troço; escolher uma época = saltar para a sua paragem principal.
- **D2 · As listas e o tempo** (a galeria já filtra por período e move o relógio). Rec.: **um chip «This era», desligado por omissão; ligado, a lista segue a época do ano**; as teclas de período da galeria passam a ser as faixas da régua (tocar = mover o ano).
- **D3 · Que épocas** (hoje 5 estilos na LivingRoom; a tua camada tem 14 épocas). Rec.: **as tuas épocas a partir de 1147 (9)** em `eras.json`; os estilos ficam para uma lente depois (`kind: style`).
- **D4 · O zoom de 1755 e o dia no painel** (construídos, sem lugar na linha nova). Rec.: **tecla «1 Nov 1755 · The morning ›» só em Expert/Deep; linha do dia só se a parede tem eixo Dia.**

### Notas

- **Conflito com Marcadores (29 Dez, Architect):** o `_markers.md` mantém `TimeMarkersSettings` e a linha 2.4 «Through time» (construídos e decididos); este doc propunha tirá-los. Resolve-se na U-MARK-STATES: o que é aspeto vai para o default do kit, o que é sentido (a parede mostra estados no tempo ou não) fica na parede. Até lá vale o `_markers.md`.

### 29 Dez, 23h — comentários dele na página v3
- **Período vs ano (T1):** cada lugar tem a sua fita temporal. Ano → o estado desse ano. Período → mostrar os lugares que **intersetam** o período, com a info de todos os anos dentro dele; estado mostrado = o do início do período, **ou** o developer escolhe o «ano capa» de cada lugar por período. Estudar e recomendar.
- **Aspeto de marcadores, categorias e estados → domínio Marcadores** (o Tempo só diz o ano/estado).
- **Filtros da Média vs tempo:** ver se a lógica dos filtros da galeria (fotos ao longo do tempo) e a do tempo da parede se partilham ou são mesmo diferentes.
- **D2 não percebido:** a Pesquisa é outro domínio e a galeria já rola para o ano escolhido — rever o que fica realmente por decidir (provavelmente nada).
- **D4:** o zoom do dia não é preciso no tempo global. Uma simulação de um dia ao nível da parede (controlo do tempo da simulação) pertence à **Vida da parede**.
- Próximo: v4 com estes pontos.
