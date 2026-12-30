# Auditoria de completude · plano Pesquisa + Filtros v2 (30 Dez)

Auditor só de leitura. Alvo: `../_search-games.md` + `v2/index.html` (prints `v2/img/`). Fontes lidas: docs numerados (`_2.6`, `_2.6.4`, `_4.6`, `_4.6.1`, `_4.7`, `_4.10`, `_4.11`, `_4.12`, `_6.0`, `_4.2_Lab_Merge_Plan.md` chamadas 137-150), Lab (`design_review/decisions/*.md`, `v7g_explorar_procurar.html` + `v7g/`, `lab_src/EDITOR_INDEX.md`, `SCREENS_MAP.md`, `src/world/find*.js`, `wall-strip.js`, `wall-loupe.js`), domínios (markers, time, media, navbar, app-tab, world-container, settings, guide, `_todo_geral.md`), BOARD + histórico git, Unity `Framework/Find/`, `TsTopBar.Search/.Filters`, `TsFilterPanel`, `GalleryFilterBar`, Editor `POIEditorToolWindow.SearchFilter.cs`.

**Resumo:** 6 contradições (3 contra decisões do developer), 17 em falta, 4 decididas que o plano volta a perguntar, 12 maquetas antigas a reusar. O plano faz bem o inventário do Unity e a sincronia com o Tempo. Mas trata a pesquisa aberta como «linhas + botão-resumo» e deixa cair as duas peças que o developer pediu e escolheu: a **linha de chips visível sob o campo** e o **mapa da parede com a lupa na pesquisa**.

---

## A · Contradições (o plano diz o contrário de uma decisão)

| # | Fonte | O que foi decidido | O plano | Correção |
|---|---|---|---|---|
| A1 | `_4.2_Lab_Merge_Plan.md`:453 (chamada 137 e, **palavras do developer**); :457 (141 a, Q6 = a); `_4.6`:304-326 (S4), :723 (Q6); construído no Lab P10.7c (:465), `find.js` `findChipsHtml` | **Linha de chips das categorias visível logo sob o campo/mapa quando a pesquisa abre**: várias de uma vez, cada uma com contagem («Religious 3»), «All» limpa, chip a 0 esbatido mas no lugar, **a secção também é chip** («By the river ✕»). Fechada, o filtro fica como **pílula no campo** («Religious ✕»). Editor: Category filter = Under the map (omissão) / Behind the filter button / Always / Off | D4: só um botão-resumo em `TsTopBar.Filters`; «Não: linha de chips soltos» (opção D). Os chips só existem dentro do `TsFilterPanel`, atrás do ícone. `v2_01_typing.jpg` não mostra nenhum chip | Pesquisa **aberta**: `TsChipRow` de categorias (+ secção) com contagens logo sob o campo, como em `v7g/findType_premium.jpg`. O painel fica para os grupos que não cabem numa linha (WHEN, Today, campos «Filter», 1755). Pesquisa **fechada**: o botão-resumo pode ficar. Isso é a pílula S4 na forma da galeria, por isso D4 passa a «fechado = resumo, aberto = linha direta». Retirar a opção D como «rejeitada»: foi escolhida pelo developer |
| A2 | 137 e (dev: «the wall's mini-map opens with the search, the matches marked on it»); 141 b (**ideia do developer**: lupa quadrada sobre o mini-mapa); 143 k + 145 B4 (**escolhido**: «the strip at the panel's foot, the square loupe above the finger»); `_4.6.1`:276-321 (B5), :712-720 (§6.1); construído no Lab P10.7c (`wall-strip.js` `wstFindHtml`, `wall-loupe.js`, `loupe-plan.js`) | O mapa da pesquisa é uma faixa com a parede inteira no pé do painel, logo acima do teclado. Mostra os achados acesos, os filtrados esbatidos, a janela da câmara e as secções (que servem de filtro). Arrastar abre a lupa de 160 pt (200 em texto L), que segue o dedo e cujos lugares se tocam | §2.1 l. 34 e §5 ronda 3: «Mapa da pesquisa + lupa → sai (o plano da parede é do contentor do mundo)». Não há mapa em nenhum print v2 | Repor. A faixa e a lupa ficam no pé das sugestões; a faixa é a forma «Search» do `TsMiniPlan` (Wall), uma peça e não uma 2.ª. O contentor do mundo é dono do desenho; a Pesquisa dá os achados, o filtro e as secções. A lupa usa a mesma peça que o «Closer look» dos Marcadores (D16, `_markers.md`:224-229): ver C3. Se quiseres mudá-lo, apresenta-o como decisão **nova** que reverte 145 B4, com prints. Nunca como «sai» |
| A3 | Lab `v7g_explorar_procurar.html` («o mapa é da pesquisa; o ecrã RA só o coloca»; «Fontes da pesquisa: uma pesquisa para a app toda»); 150 b («What it finds» passa a **Everything**, decidido); `EDITOR_INDEX.md`:1026-1049 (What it finds: Places · +sections · Everything) | A pesquisa encontra lugares, **secções**, detalhes, percursos e momentos, agrupados por tipo (PLACES · TOURS · MOMENTS em `v7g/findType_premium.jpg`) | D5: «lugares + registos de média; secções e detalhes depois» | D5 tem de partir de 150 b. v1 = lugares + secções + média; percursos e momentos entram quando os seus domínios existirem, já com o cabeçalho de tipo. As linhas agrupadas por tipo já estão desenhadas (V7g) |
| A4 | `_markers.md` §10 (D6/D9 aceites) + tabela §10: «fora do filtro: esbatidos … **no fim da lista ("Outside your filter · N")**; continuam tocáveis» | A lista tem um grupo final com os de fora do filtro | A lista só separa «IN <leitura>» / «OTHER TIMES» / média | Juntar o grupo «Outside your filter · N» (último, recolhido) à página «results» e ao cabeçalho de grupo do kit (§3 item 4) |
| A5 | `_4.6`:665 (página de resultados rejeitada); V7g opção C «Página inteira de pesquisa» rejeitada («perde a parede») | — | «results» a ecrã inteiro, porque é a decisão mais nova (navbar, 22 Dez) | Está certo (a decisão mais nova vale), mas a página deve dizer que reverte `_4.6` §6 e a V7g C. A meia altura tem de deixar a parede visível (a razão da rejeição). Com a decisão de hoje (galeria e vista completa na camada de páginas da app, no caminho), «results» entra nessa mesma camada |
| A6 | Agora (developer, 30 Dez): vidro **c** = +0.25 só nas barras e nos painéis sobre conteúdo | — | §1 Superfícies, §3 e §5: «? valor do kit (U-KIT-GLASS-SEEN)», que é risco e dependência abertos | Marcar como decidido (c) e tirar o «aberto» do risco de legibilidade |

## B · Em falta (desenhado ou decidido antes, ausente no plano)

| # | Fonte | O quê | Correção |
|---|---|---|---|
| B1 | `_4.6`:306-307 (S4), Q6 a (141 a); `EDITOR_INDEX.md` g:10s «Filters: Cats+Sections · Cats · Sections · Off»; Lab `ui.find.section` | **Filtro por secção** (tocar num capítulo da faixa ou o chip «By the river ✕») | Grupo/chip «Section» em D2 e no `IFacetSource` da Parede |
| B2 | `_4.7` §6.6 (:834, P10.7e); Lab `findSheetHtml` («1755 fate: Lost / Damaged / Survived»); `_0_work_plan.md`:1889 (estado/destino) | **Faceta do destino em 1755** | D2: dizer se fica (rec.: sim, dados `today`/`lost_in` já lidos) ou porque sai |
| B3 | 147 Q1-Q2 (decidido: interesses = um tipo de Terms, os 7); Lab `ints` | Os interesses já têm modelo decidido. «Quando houver dados» está desatualizado | Apontar a fonte de dados (Terms) e a ronda |
| B4 | BOARD (git 8d7bf2d03, developer 29 Dez: «Legend panel opened from Time and from Filters»); `_markers.md`:222 (D8, MK-9) | **O painel de filtros abre a legenda «Map key» na secção 1** (tipo de lugar) | Ligação no `TsFilterPanel` (cabeçalho Kinds → «Map key») + linha na §4/§3 Navegação |
| B5 | `_markers.md` §9 MK-8 (estende `EdgeIndicatorView`, ≤ 3 por borda, para **resultados**); `_world-container.md`:32 | **Resultados fora do ecrã mostram as marcas da borda**, não só a linha tocada | Ronda U-FIND-1: o conjunto de resultados alimenta o `EdgeIndicatorView` |
| B6 | `_4.6` S4 :308; S3; `find.js` `findCatOk` (marcadores, ponteiros e mini-mapa) | O filtro também esbate os pontos do **plano da parede/mini-mapa** e os ponteiros | Dizer que o `TsMiniPlan` lê o mesmo conjunto (Marcadores dão o estado) |
| B7 | `_4.7`:572 **W5 (tomado)**; `_4.6` S10; `find.js` | Campo vazio: Recentes › **For you** › Perto de ti / **Highlights** (nível 1); Recentes só Expert (V7g) | D7 deixa cair For you e Highlights: ver C1 |
| B8 | `_4.6` S1, P10.7b (146 a); `find-plan.js` `findQuery` | Ordem das sugestões: tipo → palavras → **perto de ti (secção, distância)** → nível → ordem da parede. O Unity só pontua o texto | Desempate «perto de ti + nível» no `ResultSetCoordinator` (não é a D6 das listas) |
| B9 | 150 a (decidido) | Azu diz cada linha da pesquisa em voz alta uma vez por visita | Linha nas Definições/Guia ou «fica como no Lab» |
| B10 | `_4.6`:156, :205; S1 combobox; 150 | Região viva para o leitor de ecrã («4 places. 1 in your list.») | Na opção de sugestões do kit |
| B11 | Lab `find.js` (sem resultados: linha do Azu + um «Did you mean»; `find_none_filter`); SE-31 (o mesmo padrão nas Definições) | Estado **sem resultados** e **filtro vazio** | Print + texto; reusar o estado da pesquisa das Definições (`st1s/st1b_05c_search_none.jpg`) |
| B12 | `_4.6` S4 e S1 (Perfis): Fun = chips como mosaicos grandes com símbolo, micro e chips primeiro; texto L = chips em 2 linhas | Variantes por perfil e texto L | Uma linha por perfil na §3 Design |
| B13 | AR-01/AR-04/AR-07 (`ar-screen.md`); LY-11/LY-18 (`layouts.md`); DC-58/68/93 (`detail-card.md`); `_todo_geral.md`:5 («Find adota o avião/micro do TsField, DC-93») | Uma barra «Search or ask» com avião de envio; Playful com ícones nus; largura máx. ~620 / tokens 480-360; a barra fica visível com o cartão aberto; «Cancel» no anfitrião (V7g) | Lista «já decidido» no `TsTopBar.Search` + DC-93 na ronda U-FIND-1 |
| B14 | `_todo_geral.md`:3 («V7g: 4 perguntas do Explorar/Procurar/Tu → domínio Pesquisa») | As perguntas V7g a confirmar: fontes, faixa do mapa, chips só com a pesquisa aberta, Recentes só Expert, casa 6.5 | Responder cada uma em §2.1 (ver A1-A3, B7) em vez de adiar «pesquisa do Explorar» |
| B15 | `app-tab/arquivo/decisions.md`:47 (AT-40); `../_todo.md` + `nav-*.jpg` nesta pasta | Estudo de navegação até ao marcador (indicador fora do ecrã com distância, faixa-bússola, seta 3D, trilho, brilho da borda), guardado para este domínio | Linha no inventário: fica para Jogos ou entra no «tocar num resultado fora do ecrã» |
| B16 | Editor: `EDITOR_INDEX.md` g:10s/g:10f; `_4.6.1` B5 Editor («Opens with the search: as a strip»); W5 «For you On/Off» | Linhas decididas que o §3 Editor não lista: What it finds · posição do filtro de categoria · The map with search · For you | Juntar às ~15 linhas |
| B17 | `_4.11`:733 (`TopicRankRule`: filtro ligado → os seus lugares ×1.3, os outros ×0.8) vs Marcadores D12 (o ×1.3/×0.8 sai) | O tamanho com o filtro ligado | Uma linha: sai (D12), só o esbatido |

## C · Decidido, mas o plano volta a perguntar

| # | Pergunta no plano | Já decidido em | Correção |
|---|---|---|---|
| C1 | D7 campo vazio | S10 + **W5 tomado** (`_4.7`:572); a parte das categorias = chips S4 (141 a) | Tirar das abertas: Recentes › For you › Perto de ti / Highlights, com a linha de chips por cima. O único resto aberto é «category_distribution do Unity sai» |
| C2 | D4 chips vs botão | 137 e / 141 a / P10.7c (linha visível) e MD-168/184 (galeria: um botão «All · 12») | Não é «ou»: aberto = linha, fechado = resumo (A1). Alinhar o texto do resumo com MD-184 (número primeiro) |
| C3 | Lupa (sai) | 145 B4; e a lupa existe agora também como «Closer look» dos Marcadores (D16 V3, rec.; V2 «lupa quadrada» foi lá preterida) | Perguntar só **uma** coisa nova: a lupa da faixa e o «Closer look» são uma peça? (rec.: sim, a folha com a foto da zona como lupa da faixa) |
| C4 | D5 o que se encontra | 150 b «Everything» | Ver A3 |
| — | D1, D3, D6 | genuinamente abertas (D6 estende MD-639 da galeria: está certo dizê-lo) | manter |

## D · Maquetas e construído a reusar (a página v2 não mostra nenhuma)

| Caminho | Mostra | Usar para |
|---|---|---|
| `_4.2_TileStories_Lab/design_review/v7g/findOpen_premium.jpg`, `findType_premium.jpg` (+ `_playful`, `_dark`), `findExplore_*`, `findNone_*`, `findB/C_premium.jpg` | Linha de chips com contagem sob o campo, Recentes, Perto de ti, grupos PLACES / TOURS / MOMENTS, Ask Azu, Cancel; opções B e C rejeitadas | Base das telas 1-2 (A1, A3); citar as opções rejeitadas |
| `_4.2_TileStories_Lab/v7g_explorar_procurar.html` | Decisões V7g «a confirmar» | B14 |
| Lab vivo (artifact R5wHW9543kLu6Rf5XHfpmN): cenas `fs_suggest`, `fs_loupe`, `fs_keys`, `fs_explore` (`find-scenes.js`) | Faixa + lupa B5 e chips construídos | Capturar prints da faixa/lupa (não existe nenhum print delas) → tela nova «mapa da pesquisa» |
| `domains/time/study/mockups/prints/search_period.jpg` | **Linha direta sob o campo:** «Baroque 1640–1755 ✕ · Religious · ⇅ Oldest» + linha «7 places stood in 1640–1755 · oldest first» | A linha de filtros visível de A1 + a ordem D6 + a contagem |
| `domains/time/study/mockups/prints/gallery_filters.jpg`, `time/study/v2/img/t8_C_filters.jpg` | WHEN no painel | Tela 4 (grupo WHEN) |
| `domains/markers/study/mockups/prints/m3_search_phone.jpg`, `_tablet.jpg`, `m3_filter_*.jpg` | Aro dourado, esbatido (decididos) | Tela 3, já decidida: não redesenhar |
| `domains/markers/study/v2/img/legend_from_filters.jpg` | Filtros → Map key | B4 |
| `domains/markers/study/v2/img/offchip.jpg`, `offchip_opts.jpg` | Marcas fora do ecrã | B5 |
| `domains/media/arquivo/screens/md-22-filters-open.jpg`, `_4.2_TileStories_Lab/design_review/at1/u_atf/c-filters.jpg` | Painel da galeria construído (kinds, períodos, «Story order», «12 shown») | Tela 8 e o padrão do painel |
| `domains/app-tab/unity/u4a_barras_filters.jpg` | `TsTopBar.Filters` construído (TOPBAR-C/D) | Onde vive o resumo fechado |
| `_4.2_TileStories_Lab/design_review/st1/search_premium_light.jpg` (= `u_gl1/`) | Unity de hoje (List/Map/Highlight) | «Antes» |
| `domains/search-games/nav-*.jpg` | Estudo de navegação AT-40 | B15 |
| `_4.2_TileStories_Lab/design_review/st1s/st1b_05*_search*.jpg` | Pesquisa das Definições (escrever, voz, sem resultados) | B11, um só padrão |

## E · O que mudar no plano (por ordem)
1. Reescrever §1 «Escrever acende a parede» e a tela 1. Ordem do painel aberto: campo → **linha de chips (categorias + secção, contagens)** → ≤ 5 linhas agrupadas por tipo → Ask Azu → **faixa da parede com lupa**. Fechado: resumo + ✕ (A1, A2, A3).
2. Tirar da §2.1 os «sai» do mapa + lupa e da opção D. Reclassificar como **D · Lab (dev 137 e / 141 / 145 B4)**.
3. D2 + secção + 1755 + interesses pelos Terms (B1-B3). D5 = Everything faseado (A3). D7 fechado por W5 (C1). Nova pergunta única: a lupa da faixa e o «Closer look» são uma peça (C3).
4. Acrescentar: Map key a partir dos Filtros, marcas da borda para resultados, esbatido no plano da parede, «Outside your filter · N», sem resultados, perfis, região viva, voz do Azu (B4-B12).
5. A página v2 ganha uma secção «Maquetas anteriores» com os caminhos de D e prints novos tirados do Lab (faixa + lupa). Vidro = c decidido (A6).
6. Rondas: U-KIT-FILTERS ganha a opção «linha de chips sob o campo» do `TsTopBar.Search` e a forma Search do `TsMiniPlan`. U-FIND-1 ganha a faixa + lupa, o `EdgeIndicatorView` para resultados, DC-93 e as linhas do Editor de B16.
