# Pesquisa + Filtros · v3 (30 Dez, depois da auditoria de completude)

Estado: a casa única do domínio Pesquisa + Filtros (pasta `search-games`; os Jogos têm domínio próprio). O plano **parte do que já decidiste**: as chamadas 137 e, 141 a-b, 143 k, 145 B4, 147 Q1-Q2 e 150 a-c (`_4.2_Lab_Merge_Plan.md`), os estudos `_4.6` (S1-S11), `_4.6.1` (B5, §6.1) e `_4.7` (§6.6, W5), a página V7g, o Lab construído (P10.7b-e), os domínios Marcadores, Tempo, Média, Navegação e Contentor do mundo, e o Unity de hoje. A auditoria `study/audit_v2.md` lista o que o v2 deixou cair. Agora está tudo aqui (§2.1).

As maquetas estão em `study/v3/img/`. As `r_*` são maquetas anteriores ou prints do Lab, reusadas tal como estão. As `v3_*` são novas, só onde não havia nenhuma, e foram feitas com `study/v3/_src/build_v3.py`. O v2 e o estudo de 29 Dez ficam só como fonte.

**Página de validação** (plano → interfaces → só as decisões abertas): https://claude.ai/artifact/YQG5LxdwqQ4QhqfMHcXehQ.

O código é relativo a `TileStories/Assets/Framework/`.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`. Sem nota = fica como está.

## 1. Como funciona o domínio (o que decidiste, junto)

**Uma pesquisa para a app toda.** Um campo «Search or ask» e um motor servem o ecrã RA, o Explorar, o Guia e as pistas dos jogos (`_4.6` S11, V7g).
- O campo é o `TsTopBar.Search` do kit.
- O ícone de filtros fica sempre dentro do campo (AR-02/03).
- Há um botão de envio, «avião» (DC-58/68/93).
- O micro abre o Guia (DC-314): a Pesquisa não tem voz própria.

**Aberta: tudo à mão sem sair da parede** (137 e, 141 a-b, 145 B4). De cima para baixo:
1. O campo e «Cancel».
2. **A linha de chips** logo sob o campo (S4):
   - as categorias com a contagem para as palavras escritas («Religious 3»);
   - várias ao mesmo tempo; «All» limpa;
   - um chip a 0 fica mais calmo, mas no seu lugar;
   - as secções também são chips («By the river ✕»);
   - por último, «⚙ More», que abre o painel completo.
3. **No máximo 5 linhas agrupadas por tipo** (4 com texto L): PLACES · SECTIONS · DETAILS (fora dos jogos) · MEDIA. Depois TOURS · MOMENTS, quando esses domínios se registarem (150 b «Everything», V7g).
4. «Ask Azu» sempre por último (S1).
5. **A faixa da parede no pé do painel** (B5), com:
   - os achados acesos e os filtrados esbatidos;
   - a janela da câmara;
   - as secções numeradas, que também filtram.
6. Tocar e arrastar a faixa abre **a lupa quadrada** de 160 pt (200 com texto L), 28 pt acima do dedo. A lupa segue o dedo e fica quando o largas. Tem − / +, e os lugares dentro dela tocam-se (`_4.6.1` §6.1).

**Vazio** (S10 + W5): chips › Recentes (Expert; o Fun não tem) › **For you** (com sinais da visita) › Perto de ti › Destaques (nível 1) › Ask. Nunca «trending».

**A escrever, a parede responde.** Os achados ganham aro dourado e os outros ficam esbatidos (0,3) mas tocáveis (Marcadores D6/D9 e §12). O mesmo estado vai para:
- o plano da parede (`TsMiniPlan`);
- as **marcas na borda** dos achados fora do ecrã (MK-8, o `EdgeIndicatorView`; no máximo 3 por borda).

A câmara nunca é movida (`_4.6`). Tocar numa linha abre o On tap do lugar; se o lugar estiver fora do ecrã, aparece o guia da borda B (contentor do mundo).

**Fechada com filtro.** Fica uma **pílula no campo** («Religious ✕»), e a parede, o plano e as marcas continuam a esbater os outros (S4). ✕ na pílula limpa o filtro.

**O painel «More».** É o `TsFilterPanel` com os grupos que não cabem numa linha (§3 Dados). Leva «What the marks mean ›», que abre a legenda «Map key» na secção 1, tipo de lugar (pedido teu de 29 Dez; Marcadores D8, MK-9). No fim, «Show N places».

**A lista é a página «results»** (decidido a 22 Dez, `navbar/_navbar.md` l. 59). Esta decisão reverte a rejeição do `_4.6` §6 e da opção C da V7g, e por isso a meia altura deixa a parede à vista.
- Abre na doca a meia altura e chega a ecrã inteiro na camada de páginas da app, com caminho `Home › Results` (decisão de hoje: páginas novas no caminho).
- Ordem dos blocos: uma linha direta com os filtros ligados (com ✕) e a ordem («⇅ Nearest»); uma linha de contagem; depois os grupos «IN <tempo>» · «OTHER TIMES» · MEDIA · **«Outside your filter · N»** (o último, recolhido; Marcadores §12).

**O tempo é o da parede.** O grupo WHEN e o estado «no ano mostrado» são peças do Tempo. Quem entra decide-o `TimeSpanRule.Overlaps` (Tempo D2, aceite). Ver §4.

**Sem resultados.** Aparece a linha do Azu («Nothing called “dragon” on this wall. Did you mean Dome?»), um só «Did you mean», a linha Ask e os chips. Com o filtro vazio: «No religious places by the river. Clear a filter?» (S10, V7g `findNone`).

**Perfis e acessibilidade:**
- Fun: chips em mosaicos grandes com símbolo; lupa de aro grosso com um só zoom.
- Texto L: 4 linhas, chips em 2 linhas, lupa de 200 pt.
- RM: sem deslize.
- Leitor de ecrã: combobox APG e região viva («4 places. 1 in your list.»). A faixa é um elemento ajustável.
- O Azu diz cada linha em voz alta na primeira vez que aparece na visita (150 a).

**Superfície** (tu, 30 Dez, opção **c**): +0,25 só nas barras e nos painéis sobre conteúdo, sem blur. Os painéis da pesquisa, o «More» e a doca usam-na.

## 2. Inventário
Marcas: **D** decidido · **C** construído · **⚠** conflito resolvido (a mais nova vale, ou a tua escolha explícita) · **?** aberto (§6).

### 2.1 Decisões e estudos (por fonte)
| Tema | O que diz | Fonte | Marca |
|---|---|---|---|
| Pesquisa como entrada para percursos | sugestões a escrever, mini-mapa com a pesquisa, categorias como filtros, cartão-resumo, lista + Go | 137 e (tu) | D · C Lab P10.7b-e |
| Q1-Q4, Q6-Q9 do `_4.6` | várias categorias com contagens + secções; o micro enche o campo; a pesquisa esconde as respostas num jogo | 141 a | D · C Lab |
| Lupa sobre o mini-mapa | ideia tua | 141 b, 143 k | D |
| Faixa no pé do painel + lupa quadrada acima do dedo | B5 escolhida | 145 B4; `_4.6.1` B5, §6.1 | D · C Lab (`wall-strip.js`, `wall-loupe.js`, `loupe-plan.js`; print `r_lab_loupe`) |
| A faixa passa a linha «The wall's map» que abre ao tocar | rec. V7g, nunca confirmada | V7g | ⚠ fica a tua B5 (145); a colisão vista no Lab resolve-se no kit (no máx. 3 linhas com a faixa e o teclado abertos) |
| Uma lupa, dois anfitriões | a «Closer look» dos Marcadores = a lupa do Lab numa folha, mesma peça `WallLoupeView` | `_markers.md` U-MARK-CLOSER | D (plano dos Marcadores) |
| Ordenação dos achados | nome 1.0 · palavras 0.7 · sinónimos 0.6 · resumo 0.4 · categorias 0.3; prefixo, erros | `_2.6` l. 129-143 | D · C Unity (testado) |
| Erros de escrita no Lab | 1 erro a partir de 5 letras | `_4.6` S1 | ⚠ fica a regra Unity (construída + testada) |
| Desempate | tipo → palavras → **perto de ti** (secção, metros) → nível → ordem da parede | `_4.6` S1, 146 a | D · C Lab; falta no Unity (§5 ronda 3) |
| O que encontra | Everything: lugares, secções, detalhes (fora dos jogos), + visitas, histórias, momentos, cada domínio regista a sua | 150 b; V7g; EDITOR_INDEX 1.3.7 | D |
| Linhas agrupadas por tipo, ≤ 5, Ask por último | PLACES · TOURS · MOMENTS | S1; V7g (`r_v7g_findType`) | D · maqueta |
| Campo vazio | Recentes › For you › Perto de ti › Destaques › chips | S10; W5 tomado (`_4.7` l. 572) | D |
| Recentes | só Expert, 3 à vista, cada uma com ✕; no aparelho; Forget limpa | S10, V7g, `_6.0` l. 194, `_settings.md` l. 114 | D |
| Chips sob o campo | contagem, várias, All, a 0 calmo, secção = chip | S4, 141 a | D · C Lab P10.7c |
| Chips só com a pesquisa aberta | | V7g (V3 #9) | D |
| Filtro fechado = pílula no campo | «Religious ✕»; continua a esbater a parede, os ponteiros e o mini-mapa | S4 | D · C Lab |
| Botão-resumo em `TsTopBar.Filters` | proposta do v2 | v2 D4 | ⚠ sai: a pílula S4 já decidida faz o mesmo dentro do campo |
| Facetas do Lab | categorias (+Also ≤ 2), interesses, destino 1755, hoje, épocas, secção | `_4.7` §6.6, P10.7e (`find.js` `findSheetHtml`) | C Lab → §3 Dados + D2 |
| Interesses | um tipo de Terms, os 7 | 147 Q2 | D |
| Categoria + «Also» (≤ 2) | | 147 Q1 | D |
| Facetas Unity: emblema, estado do contorno, nível | | `_2.6` l. 57-59 | ⚠ saem da UI do visitante (o Lab, mais novo, não as tem); o Editor guarda-as |
| Fora do filtro | Unity esconde; Marcadores: esbatido 0,3, tocável, no fim da lista «Outside your filter · N» | `_2.6` l. 103; `_markers.md` §10, l. 298, l. 342 | ⚠ esbatido (mais novo) |
| Tamanho com filtro ×1.3/×0.8 | `TopicRankRule` | `_4.11` l. 733; `_markers.md` l. 176 | ⚠ não entra: o filtro só esbate (Marcadores D6/D9) |
| Filtros → Map key | legenda aberta pelo painel de Filtros, secção 1 | BOARD 29 Dez (tu); `_markers.md` D8, MK-9; print `r_mk_legend_filters` | D (entrada) · forma da legenda = Marcadores D8 |
| Achados fora do ecrã | marca na borda, ≤ 3 por borda | MK-8; `_world-container.md` l. 32; print `r_mk_offchip` | D |
| Linha tocada | On tap + guia da borda B; nunca mover a câmara | `_world-container.md` l. 32; `_4.6` l. 556 | D |
| Vistas List / Map / Highlight | Unity hoje (`r_unity_today`) | `_2.6` l. 55 | ⚠ saem: a parede é o resultado + a faixa + a página «results» |
| Página de resultados | rejeitada (`_4.6` §6, V7g C `r_v7g_findC`) | navbar 22 Dez | ⚠ «results» vence (mais nova); a meia altura deixa a parede à vista |
| Forma aberta sobre a câmara | folha sólida até ao teclado, parede escurecida, «Cancel», a roda e o botão RA saem | V7g (rec., não confirmada) | ? → **D4** (o vidro c de hoje muda a premissa) |
| Voz | sem voz própria, o micro abre o Guia; envio = avião | DC-314, DC-93 | D |
| Linhas lidas pelo Azu | uma vez por visita, Fun e Expert | 150 a | D · C Lab |
| Região viva, teclas | combobox APG | `_4.6` S1, l. 156 | D · C Lab |
| Sem resultados / filtro vazio | textos do Azu, um «Did you mean», Ask, chips | S10; `r_v7g_findNone`; SE-31 (mesmo padrão nas Definições) | D · C Lab |
| Perfis | Fun mosaicos, sem Recentes; texto L 4 linhas, chips em 2 linhas; RM | S4, S10, B5 | D |
| Filtros não são definição | só a visita | SE-10, `_settings.md` l. 113 | D |
| Período da galeria move o relógio | | MD-51/168 | D · C |
| Pesquisa com o período + ordem por data | linha direta «Baroque 1640–1755 ✕ · Religious · ⇅ Oldest» + «7 places stood in…» | Tempo v1 (`r_time_search_period`) | maqueta → «results» (§1) |
| Ordem | nenhuma na pesquisa; a galeria tem Story · Oldest · Newest (MD-639) | `_media.md` | ? → **D5** |
| Seleção, zoom ao selecionar | bus + um escritor de alfa; o zoom saiu (U-AR-NOZOOM) | `_2.6` | C → estados dos Marcadores (U-MARK-STATES), seleção → On tap |
| Lista pessoal, Go, reordenar | | `_4.6` S5-S7 | C Lab → domínio Percursos |
| Respostas escondidas | a pesquisa esconde-as, dá a pista | `_4.6` S8 | C Lab → Jogos (o motor já as aceita) |
| Navegação até ao marcador (indicador com distância, bússola, seta 3D, trilho) | guardado aqui | AT-40, `_todo.md`, `nav-*.jpg` | → Jogos; para a Pesquisa chegam a marca da borda (MK-8) e o guia B |
| Superfícies | sem blur; c = +0,25 nas barras e painéis sobre conteúdo | tu, 30 Dez | D |

### 2.2 Unity (construído hoje)
| Peça | Onde | Linhas | Estado |
|---|---|---|---|
| Motor de pesquisa | `Find/Runtime/Index/POISearchIndex.cs`, `SearchKeywordSources.cs`, `Rules/SearchTokenizer.cs`, `SearchTextDistance.cs` | 538 | fica; ganha o desempate (perto de ti, nível), secções, detalhes e média |
| Sessão, conjunto, recentes, sugeridos | `Find/Runtime/Query/FindHost.cs`, `ResultSetCoordinator.cs`, `RecentSearchesManager.cs`, `SuggestedSearchesManager.cs` | 403 | fica (recebe o `FilterState`) |
| Filtro A (marcadores) | `Find/Runtime/Rules/FilterFacetEvaluator.cs` | 174 | vira cliente do `FacetRule` |
| Filtro B (galeria) | `Media/Runtime/Rules/GalleryFilterRule.cs` (`InEra` = cópia do teste de época), `Page/GalleryFilterBar.cs`, `PeriodBarRule.cs` | 351 | vira cliente; `InEra` sai |
| Ordem | `WallTime/Runtime/Rules/Gallery/GalleryOrderRule.cs` | 46 | do Tempo; usada pela lista |
| Ecrã próprio | `Find/Runtime/Screen/Search/SearchUIHost.cs` (`UIDocument` próprio; `MainScreenHost` encontra-o a cada 15 frames) + `SearchOverlayView.cs` | 427 | sai → `TsTopBar.Search` (hoje sem nenhum cliente) |
| Duplicados do kit | `FilterTrayView`, `ResultsListView`, `MinimapView` + `MinimapLayout`, `ViewModeControl` + `ViewModeParser` | 628 | saem (a faixa é a forma Search do `TsMiniPlan`, não o `MinimapView`) |
| Voz própria | `VoiceSearchController`, `VoiceActivityIndicatorView`, `DebugTranscriber`, `TranscriberFactory` | 231 | sai (DC-314) |
| Seleção | `Wall/Runtime/Selection/SelectionEventBus.cs`, `SelectionHighlightController.cs` | 167 | → On tap + estados dos Marcadores |
| Definições | `FindRegistrations.cs` (`find.view`, fatia `find`, métrica `search`) | 22 | sai `find.view` |
| Dados e Editor | `select_filter_search` (só omissões C#; a `wall.json` da LivingRoom não o tem); `POIEditorToolWindow.SearchFilter*.cs` (748 linhas, 36 campos) | — | encolhem (§3) |
| Testes | `SearchEngineTests`, `SearchUiRulesTests`, `SearchSettingsFieldTests`, `SearchSceneTests`, `SearchFilterEditorTabTests`; `SearchSceneFixture` é a base de cerca de 120 ficheiros | — | o fixture só muda por dentro |
| Kit pronto | `TsFilterPanel` (só a galeria o usa), `TsTopBar.Search`/`.Filters`, `TsField` search, `TsChip`, `TsChipRow`, `TsListRow`, `TsScrollPage`, `TsMiniPlan`, `TsPeriodKey`, `EdgeIndicatorView` | — | usar como estão |

- `Find/Runtime` tem 2 725 linhas, das quais saem cerca de 1 110.
- O Lab nunca chegou ao Unity: a faixa, a lupa, os chips sob o campo, a pílula, o desempate, o «For you», o agrupar por tipo, as secções como filtro e o «Outside your filter».
- `owners.json` ainda não tem dono para pesquisa nem para filtro.

### 2.3 Lab (construído, P10.7b-e)
`lab_src/src/world/`: `find-plan.js` (motor, `facetFilter`, `findFacetCounts`, `findNear`), `find.js` (campo, chips, pílula, folha de filtros, Recentes, Perto de ti, For you), `wall-strip.js` + `wall-loupe.js` + `loupe-plan.js` (faixa e lupa), `find-scenes.js` (`fs_suggest`, `fs_keys`, `fs_loupe`). Prints de hoje: `r_lab_open`, `r_lab_typed`, `r_lab_loupe`.

O Lab serve só de prova do funcionamento: a referência do aspeto são as maquetas.

## 3. As 6 dimensões
| Dimensão | O que a Pesquisa + Filtros tem |
|---|---|
| Design / kit | Nenhum aspeto no domínio. **No kit** (página de demo na tab App em 4 looks; clientes sem argumentos de aspeto): (1) a forma **aberta** do `TsTopBar.Search`: campo + «Cancel» + **linha de chips sob o campo** (`TsChipRow`, chip com contagem, chip a 0 calmo, «⚙ More»); (2) **a pílula no campo** quando fechado; (3) **sugestões sob o campo**: `TsListRow` agrupadas com cabeçalho de tipo, Ask por último, região viva; (4) `TsFilterPanel` com grupos (`AddGroup`), a ligação «What the marks mean ›» e o pé «Show N»; (5) a forma **Search do `TsMiniPlan`** (a faixa: achados, esbatidos, janela da câmara, secções) + a **lupa `WallLoupeView`**, a mesma peça da «Closer look» dos Marcadores (quem chegar primeiro constrói-a no kit); (6) cabeçalho de grupo da lista e grupo recolhido. Superfície: vidro c. Estados da parede = Marcadores. |
| Código | `Services/Runtime/Filter/`: `FilterState`, `FacetRule` (OU dentro, E entre, `Counts` com o grupo de lado, `Relax`), `IFacetSource` (Parede: tipo + Also, secção, interesses, campos «Filter»; Tempo: estado no ano mostrado; Média: tipo). O tempo não é faceta: `TimeState` + `Overlaps`. Find: o motor (+ secções, detalhes, média; desempate perto de ti → nível → ordem; respostas escondidas aceites), `ResultSetCoordinator`, `FindSession` por parede, página «results» (`TsScrollPage` + `PathPage`), o conjunto entregue aos Marcadores (`Place(id).Enter(result | dimmed)`), ao `TsMiniPlan` e ao `EdgeIndicatorView`. `owners.json`: «search» → Find, «filter» → `Services/Runtime/Filter`. Por evento, nunca por frame. |
| Editor | App › Find (1.3.7): **Search box**: What it finds (Places · +sections · **Everything** por omissão, 150 b), ≤ 5 linhas, Ask por último, Recent (On/Off), **For you** (On/Off, W5), as frases sem resultados (Aa no sítio) · **Filters**: Category filter (**Under the field** por omissão · Behind the filter button · Always · Off, S4); que grupos o visitante vê (tipo · secção · no ano mostrado · WHEN · interesses · campos «Filter») · **Wall mini-map**: Opens with the search: as a strip / Off (B5); tamanhos da lupa = tokens · **Keywords & Synonyms** · **Test**. Saem: Selection → On tap; Voice → Guia; Results & Views. 3.3.1: Category + «Also» (≤ 2). Nomes das secções: Places › 3.2. Cada campo tem o seu teste real (36 → cerca de 18). |
| Dados | Parede: `places/<id>.json › category` + **`also_categories` (≤ 2)**, `section`, `search_keywords`, interesses (Terms `kind: interest`, os 7); `wall.json › search_fields[].filterable`; nomes das secções (3.2). Tempo (lido): `built`, `lost_in`, `today.state`, `eras.json`, `time.json`. Média (lida): tipo, `when`, lugar. Recentes: fatia `find` no aparelho. `select_filter_search` encolhe (só omissões + `defaults_pinned.json` + `EditorIndex.json`). Nunca filtráveis pelo visitante: emblema, estado do contorno, nível, posição. |
| Definições | Nenhuma linha. Sai `find.view`. A fatia `find` guarda só os recentes (Forget limpa). Filtros só da visita. Texto L e Reduce Motion como em §1. |
| Navegação | Aberta: «Cancel» ou ‹ fecha e mantém o filtro (pílula). Linha → On tap (fora do ecrã: guia da borda B). Lugar de outro tempo → o relógio vai ao seu ano capa, depois On tap. Secção → filtra (chip ✕). Lupa → tocar num lugar abre o On tap; ✕, uma letra nova ou limpar fecham-na. «See all» ou Enter → página «results» (`Home › Results`, na camada de páginas da app; o endereço guarda pergunta + filtro); ‹ volta à parede, com a pergunta e o filtro ainda ligados. Média → página do item (`Home › Results › item`); ‹ volta como deixaste (`PathPage`). «More» → painel; «What the marks mean ›» → Map key, e ‹ volta ao painel. ✕ no campo limpa a pergunta; ✕ na pílula limpa o filtro. |

## 4. Sincronia com o Tempo (uma regra, uma superfície)
| Peça | Dono | O outro |
|---|---|---|
| A leitura (ano ou período) | Tempo · `TimeState` | Pesquisa e galeria escrevem-na pelo WHEN; nunca guardam um ano seu |
| Quem entra | Tempo · `TimeSpanRule.Overlaps` | o filtro e a lista chamam-na; sai `InEra` |
| Estado no ano mostrado (de pé · danificado · perdido) | Tempo · `PlaceTimeRule` | o grupo «In the year shown» lê-o (ver D2) |
| Teclas de época e paragem | Tempo · `eras.json`, `time.json`, `EraRule` | WHEN mostra-as com `TsPeriodKey` |
| Ordem por data | Tempo · `GalleryOrderRule` | a lista e a galeria usam a mesma |
| Facetas, contagens, relaxar | Pesquisa · `FacetRule` | o Tempo não filtra nada |

Regras:
1. Só há uma leitura no ecrã. A linha do Tempo mostra-a; a pílula mostra só os filtros que não são tempo.
2. «Clear» limpa as facetas e não mexe no relógio. O ⌂ da linha do Tempo volta a c. 1700.
3. A pesquisa encontra lugares de todos os tempos. A lista separa «IN <leitura>» de «OTHER TIMES» com `Overlaps`, e um lugar de outro tempo leva o relógio ao seu ano capa.
4. Na galeria, a tecla de período escreve a mesma leitura (MD-51, construído).

O `_time.md` (ronda 8) aponta para aqui; a U-FIND-2 é a ronda que liga os dois domínios.

## 5. Plano de ação (rondas por ordem)
As rondas sem aspeto (0 e 1) podem ir cedo. As com aspeto vão depois de U-KIT-ONE-LOOK, da ronda do kit que aplica o vidro c, e de U-MARK-STATES.

| # | Ronda | Tam. | Faz | Depende |
|---|---|---|---|---|
| 0 | U-TIME-PERIOD (do Tempo) | M | leitura ano/período, `Overlaps`, `CoverYearRule`, ordem em WT | Tempo D1-D2 ✓ |
| 1 | **U-FILTER-CORE** | M | `Services/Runtime/Filter/`; grupos tipo + Also, secção, estado no ano mostrado, interesses, campos, tipo de média; contagens; relaxar; Find e galeria passam a clientes; `InEra` sai; EditMode (Religioso + Perdido; Also; secção; registo 1740–1760 em Barroco e Pombalino). Sem mudança visível | 0, D1-D2 |
| 2 | **U-KIT-FILTERS** | L | forma aberta do `TsTopBar.Search` (chips sob o campo, Cancel, pílula), sugestões agrupadas + região viva, grupos do `TsFilterPanel` + Map key + Show N, forma Search do `TsMiniPlan` + `WallLoupeView` (com a U-MARK-CLOSER), grupo recolhido da lista; demo em 4 looks → prints para ti; `GalleryFilterBar` cliente | 1; U-KIT-ONE-LOOK |
| 3 | **U-FIND-1** | L | pesquisa do ecrã RA e do Explorar por `TsTopBar.Search`; `FindSession`; motor com desempate, secções, detalhes, média; vazio (Recentes, For you, Perto de ti, Destaques); faixa + lupa; estados na parede, no plano e nas marcas da borda; pílula; sem resultados; perfis; Azu lê as linhas; micro → Guia, envio DC-93; saem o ecrã próprio, a bandeja, a lista, as vistas, o minimapa, a voz e `find.view`; seleção → On tap | 2; U-MARK-STATES |
| 4 | **U-FIND-2** | M | página «results» (doca Half / Full, caminho, Back como deixaste; linha direta, contagem, grupos, «Outside your filter»); ordem (D5); WHEN do Tempo; «outros tempos» → relógio (era a U-TIME-FIND) | 3, 0 |
| 5 | **U-FIND-EDITOR** | S/M | App › Find com as linhas de §3; «Also» em 3.3.1; `also_categories`; omissões e testes de campo | 3 |
| depois | visitas e momentos no motor (os seus domínios registam-se) · respostas escondidas (Jogos) · lista pessoal e Go (Percursos) | S cada | | os seus domínios |

**Riscos:**
- O `SearchSceneFixture` é a base de cerca de 120 testes: muda só por dentro, e corre-se a seleção dele.
- A média indexada precisa do id do lugar em cada registo.
- Com o teclado aberto, a faixa e as linhas disputam a altura: no máximo 3 linhas com a faixa à vista (o Lab mostra a colisão).

## 6. Decisões abertas (só estas)
- **D1 · Um só modelo de filtro para a parede, a galeria e a lista.** Hoje há 2 no Unity e 1 no Lab. Rec.: **sim**: `FilterState` + `FacetRule` em `Services/Runtime/Filter/`.
- **D2 · Um só grupo de estado em vez de «1755 fate» + «Today»** (os dois do Lab). Rec.: **«In the year shown»** (de pé · danificado · perdido), lido do Tempo na leitura atual.
  - Com o relógio em 1756 é o destino em 1755; em «Today» é o hoje.
  - É a forma que a maqueta dos Marcadores já usa (`r_mk_legend_filters`).
- **D3 · O tempo na pesquisa.** Rec.: **um só tempo, o da parede**. O WHEN escreve a leitura, a lista separa «este tempo» / «outros tempos» por `Overlaps` e «Clear» não mexe no relógio.
  - Rejeitado: a pesquisa com o seu próprio tempo (`opt_owntime`), que põe dois tempos no ecrã.
- **D4 · Forma aberta sobre a câmara.** A V7g (`r_v7g_findOpen`) propôs uma folha sólida até ao teclado e a parede escurecida. Rec.: **o painel na superfície c (sobre conteúdo), até ao teclado, sem escurecer a parede**, com «Cancel» à direita; a roda e o botão RA saem enquanto procuras.
  - Razão: com a parede escurecida perdem-se os achados acesos ao escrever, que são a resposta na parede (137 e). O vidro c de hoje já dá a leitura que o sólido dava.
- **D5 · Ordem.** Estende a MD-639 da galeria. Rec.: **só nas listas**: Nearest (por omissão, com câmara) · Story order · Oldest · Newest. As sugestões seguem o desempate fixo. A parede não tem ordem.

### Notas

## 30 Dez 02h30 — comentários dele (página v3)
- Agrupar melhor os filtros; decidir o que é igual e o que muda entre os filtros da Pesquisa, do Tempo e da Galeria, e as melhores interfaces para os três.
- A lista a meia altura («linha direta… contagem…») contradiz a lista de resultados com minimapa mostrada acima: uma só lista de resultados, coerente.
- Decisões junto do seu domínio, debaixo dos seus prints/maquetas.

