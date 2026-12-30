# Pesquisa + Filtros · v2 (30 Dez)

Estado: a casa única do domínio Pesquisa + Filtros (pasta `search-games`; Jogos ficam para o seu domínio). Começa pelo inventário do que já está DECIDIDO ou CONSTRUÍDO; as maquetas novas estão em `study/v2/img/` (`study/v2/_src/build_v2.py`, sem blur). O estudo de 29 Dez (`study/study.md`, `study/img/`) fica só como fonte. Página de validação (plano → prints → decisões abertas): https://claude.ai/artifact/YQG5LxdwqQ4QhqfMHcXehQ. Código relativo a `TileStories/Assets/Framework/`.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`. Sem nota = fica como está.

## 1. Como funciona o domínio
- **Um só localizador** (`Find/Runtime/Index/POISearchIndex.cs`, construído e testado): nome, palavras-chave, sinónimos, resumo, categorias; prefixo, erros de escrita, «Found by». Serve o campo, o Guia (resposta offline), e depois os jogos.
- **Escrever acende a parede:** os lugares encontrados ficam com aro dourado, os outros esbatem (Marcadores D6/D9, decidido); nunca desaparecem. Sob o campo, ≤ 5 linhas + «See all» + «Ask Azu». Tocar numa linha abre o On tap desse lugar; fora do ecrã, o guia da borda (contentor do mundo, B). A câmara nunca é movida.
- **Um só modelo de filtro para a app:** um `FilterState` (o que escolheste) + uma regra pura `FacetRule` (qualquer valor dentro de um grupo, todos os grupos entre si, contagens por chip). A parede, a lista de resultados e a galeria da Média usam a mesma regra e o mesmo painel (`TsFilterPanel`).
- **O tempo não é um filtro à parte:** o grupo WHEN do painel é a peça do Tempo e escreve o tempo da parede (`TimeState`). Quem entra decide-o a regra única do Tempo, `TimeSpanRule.Overlaps` (Tempo D2, aceite 30 Dez). Ver §4.
- **A lista é uma página:** «results» (tipo de página decidido 22 Dez, `navbar/_navbar.md` l. 59): abre na doca a meia altura sobre a parede, e a ecrã inteiro fica no caminho `Home › Results`. Lugares deste tempo · lugares de outros tempos · média.
- **Tu, no Editor:** App › Find (1.3.7): palavras, erros, sinónimos, grupos que o visitante vê, sugestões. Por lugar: Category + «Also» e as palavras-chave (3.3.1). O aspeto escolhe-se uma vez na tab App (regra do aspeto, 29 Dez).

## 2. Inventário (o que já existe)
Marcas: **D** decidido · **C** construído · **⚠** conflito (resolvido pela regra «a mais nova vale», ou aberto) · **?** aberto.

### 2.1 Decisões antigas (docs `_2.6`, `_4.6`, `_4.6.1`, `_4.7`, `_4.12`, `_6.0`, Lab, domínios)
| Tema | O que diz | Fonte | Marca |
|---|---|---|---|
| Ordenação dos achados | nome 1.0 · palavras 0.7 · sinónimos 0.6 · resumo 0.4 · categorias 0.3; exato ×1, prefixo ×0.9, erro ×0.8/×0.6 (4+/8+ letras) | `_2.6` l. 129-143 | D · C Unity |
| Erros de escrita no Lab | 1 erro só a partir de 5 letras; substring de 3 letras | `_4.6` S1, `find-plan.js` | ⚠ → **fica a regra Unity** (construída + testada, `SearchEngineTests`) |
| Rejeitados | stemming, BM25, pesquisa semântica | `_2.6.4` l. 828 | D |
| Sugestões | ≤ 5 linhas (4 em texto L), letras escritas a negrito, distância, «Ask Azu» por último; combobox ARIA | `_4.6` S1 | D · C Lab; Unity a fazer como opção do kit |
| Campo vazio em foco | Unity: categorias da parede; Lab: Recentes › Perto de ti › Destaques › chips | `_2.6` l. 61 vs `_4.6` S10 | ⚠ aberto → **D7** |
| Facetas | 4 grupos (categoria, emblema, estado, nível) OU dentro, E entre; relaxar «Remove filter: X» | `_2.6` l. 57-59 | C Unity; ⚠ grupos → **D2** |
| Campo de palavra-chave «Filter» | é um grupo seu | `_2.6` decisão 14 | D · C |
| Categorias + «Also» (≤ 2), contagem por chip, chip a 0 mais calmo | `_4.6` S4, `_4.7` §6.6 | D · C Lab |
| Interesses ≠ categorias | sobem dos blocos | `_4.7` l. 812 | D; grupo depois |
| Fora do filtro | Unity esconde por omissão (`dim_alpha` 0.3) | `_2.6` l. 103 | ⚠ → **esbatido** (Marcadores D9, mais novo); «esconder» sai |
| Vistas List / Map / Highlight | um conjunto, 3 modos | `_2.6` l. 55 | C; sai (a parede é o resultado + página «results») |
| Página de resultados | rejeitada | `_4.6` l. 665 | ⚠ → **«results» decidido 22 Dez** (navbar) vence |
| Linha tocada fora do ecrã | On tap + guia da borda B; nunca mover a câmara | `_world-container.md` l. 32; `_4.6` l. 556 | D |
| Mapa da pesquisa + lupa | faixa + lupa 160 pt | `_4.6.1` B5 | C Lab; sai (o plano da parede é do contentor do mundo, `TsMiniPlan`) |
| Ordem | nenhuma (só ranking); galeria: Story · Oldest · Newest (MD-639) | `_4.6`, `_media.md` l. 123 | ? listas → **D6** |
| Voz | Unity: transcritor só de Editor; Lab: o micro enche o campo, pergunta → Ask | `_2.6` l. 249, `_4.6` S9 | ⚠ → **DC-314 (decidido): sem voz própria, o micro abre o painel do Guia**; o Find não guarda código de voz |
| Recentes | no aparelho, «Forget» limpa; fatia `find` | `_6.0` l. 194, `_settings.md` l. 114 | D · C |
| Filtros guardados? | nunca: são da visita, não definição | `_settings.md` l. 113 (SE-10) | D |
| Ícone de filtros | sempre dentro do campo | AR-02/03 (6 Dez) | D |
| Seleção, zoom ao selecionar | bus + um só escritor de alfa; zoom saiu (U-AR-NOZOOM) | `_2.6` l. 50-54, 162 | C; seleção → On tap, estados → Marcadores |
| Período da galeria | tocar num período filtra e move o relógio | MD-51/168, `_media.md` l. 131 | D · C |
| Era como filtro | «later», dados só | EDITOR_INDEX l. 1046; `_time.md` l. 35 | ? → §4 (WHEN = peça do Tempo) |
| My list, Go, reordenar | | `_4.6` S5-S7 | C Lab; → domínio Percursos |
| Respostas escondidas num jogo | a pesquisa esconde-as, dá a pista | `_4.6` S8 | C Lab; → domínio Jogos |
| Editor | Global › Select, Filter & Search: 8 grupos, 36 campos, 1 teste real por campo | `_2.6` l. 93-106 | C; encolhe (§3 Editor) |
| Superfícies | sem blur (blur = 0 nos 4 looks; tu, 30 Dez: caro no Unity); painéis sobre conteúdo = superfície mais opaca; barras = gradiente suave | `valores.md` l. 11, BOARD l. 16 | D blur · ? valor do kit (U-KIT-GLASS-SEEN) |

### 2.2 Unity (construído)
| Peça | Onde | Linhas | Estado |
|---|---|---|---|
| Localizador, palavras, tokens, distância | `Find/Runtime/Index/POISearchIndex.cs`, `SearchKeywordSources.cs`, `Rules/SearchTokenizer.cs`, `SearchTextDistance.cs` | 538 | **fica** |
| Sessão por parede, conjunto de resultados, recentes, sugeridos | `Find/Runtime/Query/FindHost.cs`, `ResultSetCoordinator.cs`, `RecentSearchesManager.cs`, `SuggestedSearchesManager.cs` | 403 | fica (recebe o `FilterState`) |
| Modelo de filtro A (marcadores) | `Find/Runtime/Rules/FilterFacetEvaluator.cs`: categoria, emblema, estado, nível, campos «Filter»; OU/E; relaxar | 174 | vira cliente do `FacetRule` |
| Modelo de filtro B (galeria) | `Media/Runtime/Rules/GalleryFilterRule.cs` (um tipo E um período; `InEra` = cópia própria do teste de época) + `Page/GalleryFilterBar.cs` + `PeriodBarRule.cs` | 351 | vira cliente; `InEra` sai para `Overlaps` |
| Única regra de ordem | `WallTime/Runtime/Rules/Gallery/GalleryOrderRule.cs` | 46 | fica no Tempo; a lista de resultados usa-a |
| Ecrã próprio da pesquisa | `Find/Runtime/Screen/Search/SearchUIHost.cs` (`UIDocument` próprio; `MainScreenHost` encontra-o com `FindFirstObjectByType` a cada 15 frames) + `SearchOverlayView.cs` | 427 | sai → `TsTopBar.Search` (hoje sem nenhum cliente) |
| Duplicados do kit | `FilterTrayView` (2.º corpo de filtros), `ResultsListView` (2.ª lista), `MinimapView` + `MinimapLayout` (2.º `TsMiniPlan`), `ViewModeControl` + `ViewModeParser` | 628 | saem |
| Voz própria | `VoiceSearchController`, `VoiceActivityIndicatorView`, `DebugTranscriber`, `TranscriberFactory` (o kit já tem `TsVoiceRecorder`, `TsVoiceWave`) | 231 | sai (DC-314) |
| Seleção | `Wall/Runtime/Selection/SelectionEventBus.cs`, `SelectionHighlightController.cs` (único escritor do alfa) | 167 | → On tap + estados dos Marcadores (`PlaceGroupRule`) |
| Definições | `FindRegistrations.cs`: chave `find.view`, fatia `find`, métrica `search` | 22 | `find.view` sai |
| Dados | `WallConfigData.select_filter_search` (162 linhas de opções), `search_fields`; a `wall.json` da LivingRoom não tem nenhuma: tudo vem das omissões C# | — | encolhe; migração = omissões + `defaults_pinned.json` + `EditorIndex.json` |
| Editor | `PoiEditor/…/POIEditorToolWindow.SearchFilter.cs` + `…SearchFilterHelp.cs` | 748 | encolhe |
| Testes | `SearchEngineTests`, `SearchUiRulesTests`, `SearchSettingsFieldTests`, `SearchSceneTests`, `SearchFilterEditorTabTests`; `SearchSceneFixture` (571 linhas) é a base de ~120 ficheiros de teste | — | o fixture muda só por dentro |
| Kit pronto | `TsFilterPanel` (eyebrow, head, kinds, body, foot; só a galeria usa), `TsTopBar.Search` / `.Filters`, `TsField` («search»), `TsChip`, `TsChipRow`, `TsListRow`, `TsScrollPage` (com lugar de filtros), `TsMiniPlan` | — | usar como está |
- `Find/Runtime` = 2 725 linhas; saem ~1 110 (+ 152 se o `SearchOverlayView` passar para a opção de sugestões do kit). `tools/owners.json` não tem dono para pesquisa, filtro ou ordem.

### 2.3 Lab
`lab_src/src/world/find-plan.js` (regras: um localizador, `facetFilter`, `findFacetCounts`, `findNear`), `find.js` (o campo, linhas, Recentes, Perto de ti, chips com contagens, pílula «Religious ✕»), `explore.js` (filtros do Explorar), `wall-strip.js`/`wall-loupe.js` (mapa da pesquisa: sai). Facetas do Lab: `cats, ints, fates, today, eras, sec` — o desenho mais completo.

## 3. As 6 dimensões
| Dimensão | O que a Pesquisa + Filtros tem |
|---|---|
| Design / kit | Nada novo de aspeto no domínio. **No kit:** (1) `TsFilterPanel.AddGroup(título, chips com contagem, nota)` com `TsChipRow` + `TsChip` (filtro); (2) **botão-resumo** «Religious · Pombaline · 2 ⌄» + ✕ em `TsTopBar.Filters` (o padrão da galeria; só com um filtro ligado); (3) **sugestões sob o `TsField` de pesquisa** (opção do kit: `TsPanel` de `TsListRow`, cabeçalhos de secção, «See all», «Ask»); (4) cabeçalho de grupo na lista («IN C. 1700 · 3»). Superfície: painéis e sugestões sobre a parede = a superfície «sobre conteúdo» (mais opaca, sem blur); a faixa da barra de topo = gradiente suave (valores do kit, U-KIT-GLASS-SEEN). Esbatido e aro dourado = estados dos Marcadores. Página de demo na tab App em 4 looks; clientes sem argumentos de aspeto. |
| Código | **Filtro** → `Services/Runtime/Filter/`: `FilterState` (grupos → valores), `FacetRule` (passa? OU dentro, E entre; `Counts` com o próprio grupo de lado; `Relax` = o último a tirar), `IFacetSource` (Parede: categoria + Also, Today, campos «Filter»; Média: tipo). **Tempo não é faceta:** o filtro lê a leitura do `TimeState` e chama `TimeSpanRule.Overlaps` (dono: Tempo). **Find** guarda o localizador, `ResultSetCoordinator` e uma `FindSession` por parede (pergunta, filtro, resultados; sai o estado de `SearchUIHost`), monta a página «results» em `TsScrollPage` + `PathPage`, e entrega o conjunto aos Marcadores (`Place(id).Enter(result | dimmed)`). Média indexada no localizador (título, tipo, lugar). Saem os ficheiros de §2.2 marcados «sai». `owners.json`: «search» → Find, «filter» → `Services/Runtime/Filter`. Por evento, nunca por frame. |
| Editor | App › Find (1.3.7) fica com: **Search** (palavras, partes, erros, textos sem resultados) · **Filters** (que grupos o visitante vê: Category · When · Today · campos «Filter») · **Suggestions** (máx. linhas, recentes, linha Ask, campo vazio) · **Keywords & Synonyms** · **Test** (demo). Saem: Selection → On tap · Minimap → 1.2.8 · Voice → Guia · Results & Views → nada. Por lugar (3.3.1 Identity): Category ganha «Also» (≤ 2). 36 → ~15 campos, cada um com o seu teste real. |
| Dados | Framework: as regras (código) e as omissões de `select_filter_search` (encolhe; sem migração de ficheiros na LivingRoom, só `defaults_pinned.json` + `EditorIndex.json`). Parede: `places/<id>.json › category` + **novo `also_categories` (≤ 2)**, `search_keywords`, `today.state`; `wall.json › search_fields[].filterable`; datas do Tempo (`built`, `lost_in`) e da Média (`when` / «Depicts»), lidas, nunca copiadas. Nunca filtráveis: emblema, estado do contorno, nível, posição. |
| Definições | Nenhuma linha na página de Definições. Sai `find.view`. A fatia `find` guarda só os recentes (Forget limpa). Filtros = só a visita. Texto grande: as sugestões passam a 4 linhas. Reduzir movimento: o esbater é imediato. |
| Navegação | «results» = tipo de página: `Home › Results`; o endereço guarda a pergunta + o filtro. Doca a meia altura → arrastar = ecrã inteiro (mesma página). Linha de lugar → On tap na parede, a doca baixa. Lugar de outro tempo → o relógio vai ao seu ano capa (`TimeMover.Find`) e depois On tap. Linha de média → página do item (`Home › Results › item`, da Média); ‹ volta aos resultados como os deixaste (`PathPage`). ‹ em «results» → a parede, pergunta e filtro ainda ligados; ✕ no campo limpa os dois. Na doca, ‹ fecha primeiro o painel de filtros (regra DOCKHEAD). |

## 4. Sincronia com o Tempo (uma regra, uma superfície)
| Peça | Dono | O que o outro faz |
|---|---|---|
| A leitura (ano ou período) | Tempo: `TimeState` (`SetTime`, `SetPeriod`) | a Pesquisa e a galeria **escrevem-na** pelo grupo WHEN; nunca guardam um ano seu |
| «Quem entra» | Tempo: `TimeSpanRule.Overlaps(vida ou «Depicts», leitura)` | o filtro chama-a; não há `InEra` nem segundo teste |
| Épocas e paragens (teclas) | Tempo: `eras.json`, `time.json`, `EraRule` | o grupo WHEN mostra-as como `TsPeriodKey` (mesma peça do painel do Tempo, depois `TsTimeBar`) |
| Ordem por data | Tempo: `GalleryOrderRule` (passa a `DateOrderRule`) | a lista de resultados e a galeria usam a mesma |
| Grupos de facetas, contagens, relaxar | Pesquisa: `FilterState`, `FacetRule` | o Tempo não filtra nada |
| A superfície | Kit: `TsFilterPanel` | o painel do Tempo é outro (`TsSheet` doca); o grupo WHEN é a mesma peça nos dois |
- **Regras de sincronia:**
  1. Uma só leitura no ecrã: a linha do Tempo mostra-a; o botão-resumo dos filtros mostra só os grupos que não são tempo (nunca «1755–1807» duas vezes).
  2. «Clear» no painel limpa os grupos de facetas e **não** mexe no relógio; o ⌂ da linha do Tempo leva a c. 1700 (Tempo, construído).
  3. A pesquisa encontra lugares de **todos** os tempos; a lista separa «IN <leitura>» e «OTHER TIMES» com `Overlaps`; um lugar de outro tempo leva o relógio ao seu ano capa (`CoverYearRule`) antes do On tap.
  4. A galeria: tecla de período = mesma escrita da leitura (MD-51 já faz isto); a sua Timeline escreve um ano (construído).
  5. Contagens nas teclas WHEN (quantos entram em cada época) = `FacetRule.Counts` com `Overlaps` por época: depois, se pedires.
- O doc do Tempo (`time/_time.md` §3.3, ronda 8) aponta para aqui; a U-FIND-2 é a única ronda que liga os dois.

## 5. Plano de ação (rondas por ordem)
Sem aspeto podem ir cedo; com aspeto, depois de U-KIT-ONE-LOOK + U-KIT-GLASS-SEEN (superfície sobre conteúdo) e U-MARK-STATES (estados result/dimmed).

| # | Ronda | Tam. | Faz | Depende |
|---|---|---|---|---|
| 0 | U-TIME-PERIOD (do Tempo) | M | leitura ano/período, `Overlaps`, `CoverYearRule`, `EraRule.Fits` e ordem em WT | Tempo D1-D2 ✓ |
| 1 | **U-FILTER-CORE** | M | `Services/Runtime/Filter/` (`FilterState`, `FacetRule`, `IFacetSource`); `FilterFacetEvaluator` e `GalleryFilterRule` passam a clientes; `InEra` sai; `owners.json`; EditMode (Religioso + Perdido; Also; contagens; relaxar; registo 1740–1760 entra em Barroco e Pombalino). Sem mudança visível | 0, D1 |
| 2 | **U-KIT-FILTERS** | M | grupos no `TsFilterPanel`, botão-resumo, sugestões sob `TsField`, cabeçalho de grupo da lista; demo na tab App em 4 looks → prints para ti; `GalleryFilterBar` cliente | 1; U-KIT-ONE-LOOK, U-KIT-GLASS-SEEN |
| 3 | **U-FIND-1** | L | pesquisa do ecrã principal por `TsTopBar.Search`; `FindSession`; sugestões + campo vazio (D7); estados na parede pelos Marcadores; botão-resumo + painel na parede; saem `SearchUIHost` (documento + USS), bandeja, lista, vistas, minimapa, voz (micro → Guia, DC-314), `find.view`, `FindFirstObjectByType`; seleção → On tap | 2; U-MARK-STATES |
| 4 | **U-FIND-2** | M | página «results» (doca Half / Full, caminho, Back como deixaste); média no localizador; ordem (D6); grupo WHEN = peça do Tempo; «outros tempos» → relógio ao ano capa (era a U-TIME-FIND) | 3, 0 |
| 5 | **U-FIND-EDITOR** | S/M | App › Find encolhe; linhas mudam para On tap / Guia / 1.2.8; «Also» em 3.3.1; `also_categories`; omissões + testes de campo re-apontados | 3 |
| depois | grupo Interesses (`_4.7`), respostas escondidas (Jogos), pesquisa do Explorar (V7g), My list (Percursos) | S cada | | os seus domínios |

**Riscos:** `SearchSceneFixture` é base de ~120 testes (mudar só por dentro, correr a seleção dele) · a média indexada precisa do id do lugar em cada registo · legibilidade sobre a câmara até a superfície «sobre conteúdo» estar decidida (Pesquisa Playful escuro ilegível, BOARD l. 8).

## 6. Decisões abertas (só estas)
- **D1 · Um só modelo de filtro para parede, galeria e resultados.** Rec.: **sim** — `FilterState` + `FacetRule` em `Services/Runtime/Filter/`; hoje há 2 no Unity + 1 no Lab.
- **D2 · Que grupos o visitante vê.** Rec.: **Category (principal + Also) · When (peça do Tempo) · Today (de pé / alterado / perdido) · cada campo marcado «Filter».** Emblema, estado do contorno e nível saem da UI do visitante (palavras do autor). Interesses quando houver dados.
- **D3 · O tempo na pesquisa.** Rec.: **um só tempo — o da parede.** WHEN escreve a leitura; a lista separa «este tempo» / «outros tempos» por `Overlaps`; tocar num de outro tempo leva o relógio ao seu ano; «Clear» não mexe no relógio. Não: a pesquisa com o seu próprio tempo (dois valores no ecrã).
- **D4 · Filtro fechado.** Rec.: **um botão-resumo** + ✕ em `TsTopBar.Filters`, só com um filtro ligado (= galeria). Não: linha de chips soltos.
- **D5 · O que se encontra na v1.** Rec.: **lugares + registos de média** (título, tipo, lugar). Secções e detalhes depois.
- **D6 · Ordem.** Rec.: **só nas listas:** Nearest (por omissão, com câmara) · Story order · Oldest · Newest (datas do Tempo). A parede não tem ordem.
- **D7 · Campo vazio em foco.** Rec.: **Recentes (≤ 3) › Perto de ti (≤ 3) › categorias › Ask Azu** (Lab S10); sai o «category_distribution» do Unity.

### Notas
