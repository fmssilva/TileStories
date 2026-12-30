# Tempo · v4 (29 Dez, 23h)

Estado: a casa única do domínio Tempo. Começa pelo inventário do que já está DECIDIDO ou CONSTRUÍDO; as maquetas novas estão em `study/v4/` (`_src/build_v4.py` reusa o motor do v2); v2 e v1 ficam só como fonte. Página de validação (plano → prints → decisões abertas): https://claude.ai/artifact/37g212jhove7SgPQFkenrp. Código relativo a `TileStories/Assets/Framework/`; `WT/` = `WallTime/`.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`. Sem nota = fica como está.

## 1. Como funciona o domínio
- **Um só tempo, global por parede:** `WT/Runtime/State/TimeState.cs` (um valor por eixo; só `SetTime`/`SetZoom`/`Home` escrevem; um evento `Changed`). Com a D1 esse valor passa a ser uma **leitura**: um ano, ou um período (de–até) no eixo Anos; um ano é um período de largura zero. Continua a ser um só valor. Todos os movimentos passam pelo varrimento único `TimeSweepRunner`. A parede, a galeria, a Pesquisa, o cartão e o Guia **leem o mesmo**; nenhum guarda um ano seu.
- **Em baixo, uma linha mínima** com o ano (ou o período, «1755–1807 · Pombaline»), a época e um ⌃. Arrastar muda o ano; tocar numa faixa de época no painel escolhe esse período (D1); tocar no ano ou no ⌃ abre o **painel do Tempo** (folha-doca, empurra o Azu: TI-01). Abre e volta em c. 1700 («como pintado») no ⌂, no fim de um tour e após 30 min (construído).
- **O Tempo diz QUANDO, os Marcadores dizem COMO:** o Tempo calcula o estado de cada lugar no ano (`PlaceTimeRule`) a partir das datas do lugar e entrega-o; o aspeto (aro, etiqueta «−1755», «?», esbatido) e a Legenda «Map key» são do domínio Marcadores (`markers/study/v2`, MK-4, MK-9). O Tempo não desenha nada na parede.
- **Período escolhido (D1):** entram os lugares cuja vida **interseta** o período; cada um mostra o estado do seu **1.º ano dentro** (o início do período, ou o seu 1.º facto se nasce lá dentro); o painel lista tudo o que aconteceu dentro («In this period»). O «ano capa» escolhido por ti fica para depois de 20 Jan, só como exceção.
- **Uma só regra de «quem entra»** para a parede, a galeria e (depois) a Pesquisa: `TimeSpanRule.Overlaps(vida ou «Depicts», leitura)` (D2). A parede pede depois o estado; a galeria só guarda o item. Nunca há um segundo valor de tempo.
- **Tu, no Editor:** paragens e destaques da parede (3.1.4), épocas (8.2 › Eras), datas de cada lugar (3.3.1 › Built / Lost in / Today), data do que uma média mostra (5.1 › Depicts). O aspeto da linha escolhe-se uma vez na página de demo da tab App (regra do aspeto, 29 Dez). Painéis do Tempo sobre a parede: a superfície mais opaca para painéis sobre conteúdo, sem blur (decisão do kit em curso, 29 Dez).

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
| Estado de um lugar no ano: `Before · Standing · Struck · Gone`; `today.state` standing/altered/gone | `WT/Runtime/Rules/Places/PlaceTimeRule.cs`, `Wall/Runtime/Data/PlaceData.cs` | C (4 estados, só um ano) → 7 + período (U-TIME-PERIOD) |
| Quem aparece no ano (`PlacePresenceRule`) + modo por parede `time_markers` (hide/ghost/always, hollow/faded, tag) | `WT/Runtime/Rules/Places/PlacePresenceRule.cs`, `Wall/Runtime/Data/TimeMarkersSettings.cs` | C, **sem leitor**: nenhum marcador muda com o ano; o modo por parede sai (regra do aspeto 29 Dez + MK-4) |
| O que mudou entre paragens, lupa, aspeto do dia, mostrador do dia, «Um dia em 1700», propostas de paragens, travessia de paragem | `WT/Runtime/Rules/WhatChanged`, `Loupe`, `Day`, `DayShow`, `Proposals`, `Crossing` | C regras, **sem vista**; `Day`/`DayShow`/zoom de 1755: a vista é da **Vida da parede** (simulação de um dia, tu, 29 Dez) |
| Galeria: filtro por período (paragens, momentos, épocas), ordem por data, vista Timeline que move o relógio | `Media/Runtime/Rules/PeriodBarRule.cs`, `GalleryFilterRule.cs`, `Page/GalleryFilterBar.cs`, `MediaTimelineView.cs`; `WT/Runtime/Rules/Gallery/GalleryOrderRule.cs` | D MD-07/348/349/600 · C; ⚠ D2: era = 1.º ano do «Depicts» dentro da época; paragem = a leitura cai no intervalo do registo (dois testes diferentes, nenhum é interseção) |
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
- **«Sempre um ano» (D1 do v3)** substituído pelo teu comentário de 29 Dez 23h: o período existe (D1 v4). Escolher uma época já não salta para a paragem principal.
- **D2 do v3 (chip «This era»)** sai: a Pesquisa é do seu domínio (U-FIND-2) e a galeria já rola para o ano (MD-07). **D4 do v3** sai: sem zoom nem dia no painel do Tempo; a simulação de um dia é da Vida da parede (`_wall-life.md` §Notas).

## 3. As 6 dimensões
| Dimensão | O que o Tempo tem |
|---|---|
| Design / kit | **novo `TsTimeBar`** (L4, kit): forma «linha» (fechada; mostra o ano ou o período com uma barra azul entre as pontas) e forma «régua» (painel e galeria; período = duas pegas + faixa da época acesa), feito de `TsAxis`, `TsPeriodKey`, «Time point» (1.2.4). Painel = `TsSheet` forma doca, superfície «sobre conteúdo» (mais opaca, sem blur; valor do kit). Página de demo na tab App; clientes sem argumentos de aspeto. Saem `TimeControlView` e a barra própria de `GalleryFilterBar`. O aspeto dos estados e da legenda é dos Marcadores (v5 refaz a legenda: «categoria do lugar» + «estado do lugar»). |
| Código | `TimeState` único dono da **leitura** (ano ou período; `SetPeriod(from, to)` novo ao lado de `SetTime`; um só evento `Changed`) · **`TimeSpanRule.Overlaps(span, leitura)`** novo em `WT/Runtime/Rules/When/`, a única regra de «quem entra» (parede, galeria, Pesquisa) · **`CoverYearRule.Of(lugar, leitura)`** = 1.º ano dentro (início do período, ou o 1.º facto do lugar se nasce lá dentro; ano = o próprio ano) · `PlaceTimeRule` 7 estados nesse ano · `WhatChangedRule` alimenta «In this period» · `EraRule.Of/Fits` única «época» (sai `PeriodBarRule`/`GalleryFilterRule.InEra` da Média para WT) · por evento, nunca por frame. |
| Editor | Nada novo por parede antes de 20 Jan: 3.1.4 e 8.2 existem; «Importance» decide que paragens têm nome. Sai 2.4 › Through time (ver Notas: conflito com Marcadores). Depois de 20 Jan: tabela «Life» em 3.3.1 (uma linha por evento) e, só se a D1 B for pedida, a coluna «Cover year by era» (vazio = regra). |
| Dados | Framework: regras (código). Parede: `time.json` (eixos, paragens, casa `c1700`, `md` nos eventos), `eras.json`, `places/<id>.json › built[] · lost_in · today.state` (→ `lifecycle[]` e, se B, `cover{era: ano}` depois). Média: `«Depicts»` já é um intervalo (`when[]`). Fonte dele `time_layer.json` nunca lida pela app: o conversor `tools/wall_content_build.py` escreve. |
| Definições | Nenhuma chave do visitante (o ano não é preferência; SE-32 «Time on the wall» fica em «Later…»). Respeita Reduzir movimento (sem fade/deslize), Calm (sem bolha), texto grande (o ano cresce). |
| Navegação | A linha é parte do ecrã AR (não é página). Painel: abre na linha, fecha no ✕, Back ou a puxar; a leitura fica. Faixa de época → período; arrastar a pega amarela → volta a um ano; ⌂ → c. 1700. «In this period» → toque num lugar → On tap desse lugar (contentor do mundo); Back volta ao painel. «Legend ›» → Map key; Back volta. Galeria: tecla de período escreve a leitura da parede (período); rolar a Timeline escreve um ano (já construído). Cartão: «Its life ›» = `PathPage`; chip «In 1755 ×» = ⌂. |

### 3.1 Entrega aos Marcadores (o contrato)
- O Tempo entrega por lugar: `In` (entra na leitura?), `CoverYear`, `PlaceTimeState` nesse ano (7 estados), `LostIn`/ano de início (etiqueta) e `EventsInside[]` (o que aconteceu dentro do período, para uma marca «mudou aqui» se os Marcadores a quiserem) — via `PlaceMarkState` (puro, dos Marcadores). O aspeto (aro, etiqueta, legenda) é do Marcadores v5; o Tempo não desenha.
- Regras de QUANDO (fixas, código): danificado até ao próximo «existe» ou 25 anos (o teu rascunho); em obra sem fim fecha aos 50 anos, salvo lista de obras longas (Santa Engrácia); sem data = antes do 1.º facto se esse facto é o painel, e 25 anos depois do último facto. 6 classes de evento (começa · existe · danifica · ruína · acaba · planeado); os outros tipos são só texto. Períodos semiabertos `[de, até)`: 1755 é Pombalino, não Barroco. Correções na fonte antes de converter: `panorama_strategy.md` §3.1.
- O LOD recebe o estado como entrada (`LodPlaceRule`), nunca escreve opacidade sua.

### 3.2 O que o Guia IA recebe
- **Contexto do Ask** (novo, `AskContextRule`): `{leitura (ano ou de–até), época, paragem e frase, em casa?, contagens «13 lost · 11 damaged», os 5 primeiros de «What changed» / «In this period»}`.
- **Ações**: «Go to a time» já existe nos passos (`StepTimeOf`); `set_time` no Ask (M5c, planeado) escreve pelo `TimeState` com `TimeMover.Ask` (ano ou período).
- **Deixas**: travessia de paragem (`StopCrossed`, primeira vez) → frase da época (`time.grows`, registado, sem vista).

### 3.3 Parede vs galeria: uma regra ou duas? (pedido 29 Dez 23h)
| | Parede (lugares) | Galeria (média) | |
|---|---|---|---|
| O que lê | a leitura da parede | a mesma leitura | igual |
| O que a coisa tem | vida (1.º facto → perda/hoje) + eventos | «Depicts» (uma data ou de–até) | difere |
| Quem entra | vida ∩ leitura ≠ ∅ | «Depicts» ∩ leitura ≠ ∅ | **igual → `TimeSpanRule.Overlaps`** |
| Código de hoje | `PlaceTimeRule`: só um ano | época: 1.º ano do «Depicts» na época (`GalleryFilterRule.InEra`); paragem: a leitura cai no intervalo do registo (`TimeTagRule.Fits`) | difere (duas regras, nenhuma é interseção) |
| O que mostra | um estado (7) no ano capa | dentro/fora, sem estado | difere (fica) |
| Ordem | — | pelo 1.º ano do «Depicts» (`GalleryOrderRule`) | só da galeria |
| Teclas de período | paragens + faixas de época (`time.json`, `eras.json`) | as mesmas (`PeriodBarRule`) | igual |
- **Conclusão:** «quem entra» é uma só regra; «que estado» só existe na parede; a ordem só na galeria. Um registo 1740–1760 passa a entrar em Barroco **e** em Pombalino (hoje só em Barroco).

## 4. Plano de ação (rondas por ordem)
Ordem do BOARD: Kit + Navegação → Cartão → Média → Contentor + On tap → **Marcadores + Tempo**. Rondas sem aspeto podem ir antes. Dados: rondas do `panorama_strategy.md` (U-TL-SOURCE, U-TL-CONVERT, U-TIME-DATA) correm à parte e não se repetem aqui.

| # | Ronda | Tam. | Faz | Depende |
|---|---|---|---|---|
| 1 | **U-TIME-PERIOD** (nome mantido: a Pesquisa depende dele) | M | leitura = ano ou período no `TimeState` (`SetPeriod`); `TimeSpanRule.Overlaps` + `CoverYearRule`; `EraRule.Fits` + ordem por data em WT, a galeria passa a cliente (`InEra` e o teste de paragem saem); `PlaceTimeRule` 7 estados; EditMode (Conceição Velha 1755–1807, Limoeiro em Medieval, registo 1740–1760) | D1, D2 |
| 2 | **U-TIME-GUIDE** | S | leitura, época, contagens e «What changed» no contexto do Ask | 1 |
| 3 | **U-KIT-TIMEBAR** | L | `TsTimeBar` (linha + régua, ano e período) + página de demo; galeria cliente; `TimeControlView` apagado | 1; U-KIT-ONE-LOOK |
| 4 | **U-MARK-STATES** (dos Marcadores) | S | os estados no marcador; `TimeMarkersSettings`/2.4 conforme a U-MARK-STATES decidir | U-KIT-WORLD-MARK |
| 5 | **U-TIME-BAR** | M | linha no AR (pé do `WorldLayer`), ⌃ → painel doca, ⌂, faixas de época = período, linha «neste ano» + Legend ›, «What changed / In this period»; uma folha de cada vez (`one_control`). **Sem zoom nem dia** | 3; Contentor |
| 6 | **U-TIME-WALL** | M | `WallTimeHost.Changed` → `Overlaps` + `CoverYearRule` + `PlaceTimeRule` → `PlaceMarkState` por lugar; fade 250 ms (`UiMotion`); entrada do LOD | 1, 4 |
| 7 | **U-TIME-CARD** | S | pontos de estado em «Its life», os do período acesos; página «Its life» na `TsTimeline` | 1 |
| 8 | U-FIND-2 (da Pesquisa) | M | grupo WHEN com `Overlaps` e ordem por data; sincronia em `search-games/_search-games.md` §4 (uma leitura, WHEN escreve-a, «outros tempos») | 1 |
| 9 | U-TIME-TODAY | S | `md` nos eventos, «On this day» (oferta existente) | 1; dados |
| — | 20 Jan: tablet + mapa | | | |
| 10 | U-TIME-LIFE | L | `lifecycle[]` no lugar, tabela «Life» no Editor, estado «planeado»; coluna «Cover year by era» só se D1 B | depois dos testes |
| 11 | U-CITY-BANDS | M | faixas céu/rio/ponta leste no contentor do mundo | 10 |
| depois | lupa, jogos | L | as regras já existem; só vistas | Guia |
| — | dia, zoom de 1755, «Um dia em 1700» | — | **Vida da parede** (simulação de um dia; usa as regras `Day`/`DayShow` do WT) | `_wall-life.md` |

**Para 20 Jan:** 1, 2, 3, 4, 5, 6 (curta: escondido / de pé / danificado / perdido / sem data), 7.

## 5. Decisões abertas (só estas)
- **D1 · Período escolhido: quem entra e que estado mostra.** Rec.: **A · entram os lugares cuja vida interseta o período; cada um no seu 1.º ano dentro (início do período, ou o seu 1.º facto se nasce lá dentro); o painel lista tudo o que aconteceu dentro.** B (ano capa por lugar e período, no Editor) só depois de 20 Jan e só como exceção (vazio = A). C (um só ano por período) não: esconde lugares que vivem no período (Limoeiro em Medieval).
- **D2 · Uma regra de tempo para a galeria e a parede.** Rec.: **sim para «quem entra» (`TimeSpanRule.Overlaps` em WT, também para a Pesquisa); o estado fica só na parede e a ordem só na galeria;** a tecla de período da galeria escreve a leitura da parede.
- **D3 · Que épocas** (hoje 5 estilos na LivingRoom; a tua camada tem 14 épocas). Rec.: **as tuas épocas a partir de 1147 (9)** em `eras.json`; os estilos ficam para uma lente depois (`kind: style`).

### Notas

- **Conflito com Marcadores (29 Dez, Architect):** o `_markers.md` mantém `TimeMarkersSettings` e a linha 2.4 «Through time» (construídos e decididos); este doc propunha tirá-los. Resolve-se na U-MARK-STATES: o que é aspeto vai para o default do kit, o que é sentido (a parede mostra estados no tempo ou não) fica na parede. Até lá vale o `_markers.md`.

### 29 Dez, 23h — comentários dele na página v3 (tratados no v4)
- Período vs ano → D1 (v4) + prints `study/v4/img/p_*`.
- Aspeto de marcadores, categorias e estados → Marcadores (v5 refaz a legenda); aqui só o contrato §3.1.
- Filtros da Média vs tempo → §3.3 + D2.
- D2 do v3 → saiu (§2.4). D4 do v3 → saiu; o dia é da Vida da parede (§2.4, §4).

### 30 Dez — decisões dele (página v4)
- **Aceita as recomendações:** D1 = A (período → lugares que intersetam, cada um no 1.º ano dentro do período; ano-capa do Editor só depois de 20 Jan), D2 = uma só regra de sobreposição (parede, galeria, Pesquisa), D3 = as 9 eras.
- **Próximo:** plano final nas 6 dimensões com rondas, depois do estudo Pesquisa + Filtros (há sobreposição forte: o tempo é um filtro); os dois ficam sincronizados.
