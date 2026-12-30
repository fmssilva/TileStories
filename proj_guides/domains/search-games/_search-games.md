# Pesquisa + Filtros · v4 (30 Dez) · por rondas, decisões sob os prints · ~10 min

Casa única do domínio Pesquisa + Filtros (pasta `search-games`; os Jogos têm domínio próprio). Parte do que já decidiste: chamadas 137 e, 141 a-b, 143 k, 145 B4, 147 Q1-Q2, 150 a-c (`_4.2_Lab_Merge_Plan.md`); estudos `_4.6` (S1-S11), `_4.6.1` (B5, §6.1), `_4.7` (§6.6, W5); a V7g; o Lab (P10.7b-e); Marcadores, Tempo, Média, Navegação, Contentor do mundo; o Unity de hoje. Auditoria de completude: `study/audit_v2.md`. v4 aplica os teus comentários de 30 Dez 02h30 (filtros agrupados e uma família com o Tempo e a galeria: **D6**; uma só lista: **D7**; cada decisão sob os seus prints).

**Página:** https://claude.ai/artifact/YQG5LxdwqQ4QhqfMHcXehQ (a mesma forma: rondas, prints, decisão por baixo).
**Prints:** `study/v4/img/` (novas: `v4_*`, `study/v4/_src/build_v4.py`) · `study/v3/img/` (`v3_*` maquetas v3; `r_*` maquetas anteriores e prints do Lab, tal como estão) · `../time/study/v4/img/`. O Lab só prova o funcionamento; o aspeto vem das maquetas.
**Cores:** 🔵 decidido por ti (id, data) · 🔴 aberto · 🟢 recomendação (tomada até decidires). Código relativo a `TileStories/Assets/Framework/`.
**Como corrigir:** escreve em `### Notas` com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`. Sem nota = fica.

## Em poucas linhas
- **Uma pesquisa para a app toda:** um campo «Search or ask» (`TsTopBar.Search`) e um motor servem o ecrã RA, o Explorar, o Guia e as pistas dos jogos.
- **A parede é a resposta:** os achados acendem, os outros esbatem-se mas tocam-se; o mesmo no plano da parede e nas marcas da borda. A câmara nunca se move.
- **Uma só lista de resultados** (D7): a folha da pesquisa É a lista, em três alturas (a escrever → teclado em baixo → página «Results»), sempre com os mesmos chips, as mesmas linhas e a faixa da parede no pé.
- **Uma família de filtros** (D1 + D6): um modelo (`FilterState` + `FacetRule`) e um painel (`TsFilterPanel`) para a Pesquisa e a galeria; o Tempo não filtra, dá a leitura que os dois usam.
- **Superfície:** 🔵 (tu, 30 Dez, opção c): +0,25 só nas barras e nos painéis sobre conteúdo, sem blur. Os painéis da pesquisa, o «More» e a lista usam-na.

## Ronda 0 · U-TIME-PERIOD (do Tempo) · M
- Faz: leitura ano/período no `TimeState`, `TimeSpanRule.Overlaps`, `CoverYearRule`, ordem por data em WT. Dono e prints: `../time/_time.md` ronda 1. Depende: Tempo D1-D2 🔵 (tu, 30 Dez).
- É o que a Pesquisa lê para «no ano mostrado», o WHEN e os lugares de outros tempos (Ronda 1).

## Ronda 1 · U-FILTER-CORE · M · sem mudança visível (pode ir cedo, como a 0)
Um modelo de filtro para a parede, a galeria e a lista; a regra de tempo é a do Tempo. Depende: 0, D1-D3.

### Um só modelo de filtro (D1)
Hoje há 2 modelos no Unity (`FilterFacetEvaluator` dos marcadores; `GalleryFilterRule` da galeria, com `InEra` = cópia do teste de época) e 1 no Lab (`facetFilter`).

![Painel da pesquisa v4](study/v4/img/v4_04_panel.jpg) ![Galeria hoje](study/v3/img/r_md22_filters.jpg)

- 🔴 **D1** · 🟢 Rec.: **sim**: `FilterState` + `FacetRule` em `Services/Runtime/Filter/` (OU dentro de um grupo, E entre grupos; `Counts` com o próprio grupo de lado; `Relax` para o filtro vazio). `IFacetSource` por domínio: Parede (tipo + Also, secção, interesses, campos «Filter»), Tempo (estado no ano mostrado), Média (tipo). Find e galeria passam a clientes; `FilterFacetEvaluator` é cliente; `InEra` sai.

### Grupo de estado: «In the year shown» (D2)
O Lab tem dois grupos, «1755 fate» (Lost · Damaged · Survived) e «Today».

![Painel: WHEN + estado no ano](study/v4/img/v4_04_panel.jpg) ![Marcadores: Filtros → Map key](study/v3/img/r_mk_legend_filters.jpg)

- 🔴 **D2** · 🟢 Rec.: **um só grupo «In the year shown»** (de pé · danificado · perdido), lido do Tempo (`PlaceTimeRule`) na leitura atual. Relógio em 1756 = destino em 1755; em «Today» = hoje. É a forma que a maqueta dos Marcadores já usa.

### O tempo na pesquisa (D3)
![Opção rejeitada: a pesquisa com o seu tempo](study/v3/img/opt_owntime.jpg)

- 🔴 **D3** · 🟢 Rec.: **um só tempo, o da parede.** O WHEN escreve a leitura; «Clear» não mexe no relógio. Rejeitada: a pesquisa com o seu próprio tempo (dois tempos no ecrã).

**Sincronia com o Tempo (uma regra, uma superfície):**
| Peça | Dono | O outro |
|---|---|---|
| A leitura (ano ou período) | Tempo · `TimeState` | Pesquisa e galeria escrevem-na pelo WHEN; nunca guardam um ano seu |
| Quem entra | Tempo · `TimeSpanRule.Overlaps` | o filtro e a lista chamam-na; sai `InEra` |
| Estado no ano mostrado (de pé · danificado · perdido) | Tempo · `PlaceTimeRule` | o grupo «In the year shown» lê-o (D2) |
| Teclas de época e paragem | Tempo · `eras.json`, `time.json`, `EraRule` | WHEN mostra-as com `TsPeriodKey` |
| Ordem por data | Tempo · `GalleryOrderRule` | a lista e a galeria usam a mesma |
| Facetas, contagens, relaxar | Pesquisa · `FacetRule` | o Tempo não filtra nada |

1. Só uma leitura no ecrã: a linha do Tempo mostra-a; a pílula mostra só os filtros que não são tempo.
2. «Clear» limpa as facetas e não mexe no relógio; o ⌂ da linha do Tempo volta a c. 1700.
3. A pesquisa encontra lugares de todos os tempos. Com `Overlaps`, um lugar fora da leitura leva a etiqueta do seu ano na lista (D7) e, tocado, leva o relógio ao seu ano capa.
4. Na galeria, a tecla de período escreve a mesma leitura (🔵 MD-51/168, construído).

O `_time.md` (ronda 8) aponta para aqui.

**Dimensões desta ronda:**
- Código: `Services/Runtime/Filter/` (`FilterState`, `FacetRule`, `IFacetSource`); por evento, nunca por frame. `owners.json`: «filter» → `Services/Runtime/Filter` (hoje não há dono para pesquisa nem filtro).
- Dados: parede `places/<id>.json › category` + **`also_categories` (≤ 2)** (🔵 147 Q1), `section`, interesses = Terms `kind: interest`, os 7 (🔵 147 Q2); `wall.json › search_fields[].filterable`. Tempo (lido): `built`, `lost_in`, `today.state`, `eras.json`, `time.json`. Média (lida): tipo, `when`, lugar. **Nunca** filtráveis pelo visitante: emblema, estado do contorno, nível, posição (o Lab, mais novo, não as tem; o Editor guarda-as).
- Definições: nenhuma; filtros só da visita (🔵 SE-10).
- Testes EditMode: Religioso + Perdido; Also; secção; registo 1740–1760 em Barroco e Pombalino.

## Ronda 2 · U-KIT-FILTERS · L · peças do kit
Tudo o que se vê é do kit (página de demo na tab App, 4 looks; clientes sem argumentos de aspeto). Depende: 1; U-KIT-ONE-LOOK; a ronda do kit que aplica o vidro c.

### A família de filtros: Pesquisa · Tempo · Galeria (D6, pedido teu 30 Dez)
O que é igual e o que muda entre os três. Prints: o painel da pesquisa reagrupado, o painel da galeria construído, o painel do Tempo e a galeria com o período da parede (estudo do Tempo).

![Pesquisa v4: por pergunta](study/v4/img/v4_04_panel.jpg) ![Galeria hoje](study/v3/img/r_md22_filters.jpg) ![Tempo: painel](../time/study/v4/img/p_A_list.jpg) ![Tempo: galeria com o período da parede](../time/study/v4/img/g_gallery.jpg) ![Painel v3 (antes)](study/v3/img/v3_04_panel.jpg)

| | Pesquisa (lugares) | Galeria (média) | Tempo | Fica |
|---|---|---|---|---|
| Modelo | `FilterState` | `FilterState` | não filtra: a leitura | **igual** (D1) |
| Painel | `TsFilterPanel` | `TsFilterPanel` | `TsSheet` doca (o relógio) | igual nos dois filtros; o Tempo é outra peça |
| Abrir | linha de chips sob o campo + «⚙ More» | botão «All · 12» | a linha do Tempo ⌃ | **difere**: a pesquisa tem o campo por cima (🔵 S4); a galeria o seu botão (🔵 MD-480) |
| Fechado | pílula «Religious ✕» no campo | «All · 12» / «Photos (6) · 1755» | a linha com o ano | difere pelo anfitrião; a mesma pílula do kit |
| WHAT | trilho de tipos de lugar (discos com ícone) + interesses | trilho de tipos de média | — | **a mesma peça** (trilho de discos, ordem do kit) |
| WHEN | teclas de época (`TsPeriodKey`) | teclas + 2.ª linha | faixas de época + pegas | **a mesma peça e o mesmo valor**: escreve a leitura da parede |
| Estado | «In the year shown» | — | (os Marcadores mostram-no) | só lugares |
| WHERE | secções | — | — | só lugares |
| Pé | ⇅ ordem · N shown · ⌃ | ⇅ ordem · N shown · ⌃ | — | **igual** (o da galeria) |
| Aplicar | ao vivo (a parede responde) | ao vivo | ao vivo | **igual**: sai o «Show N places» |
| Ordem | Nearest · Story · Oldest · Newest | Story · Oldest · Newest | — | a mesma peça; Nearest só com câmara (D5) |
| Ligação | «What the marks mean ›» → Map key | — | «Legend ›» → Map key | a mesma ligação |
| Linhas da lista | `TsListRow` | mosaicos | `TsListRow` («In this period») | a mesma linha |

- 🔴 **D6** · 🟢 Rec.: **uma família**: o mesmo `TsFilterPanel` na pesquisa e na galeria, com **os grupos por pergunta** WHAT (tipo + Also · interesses) · WHEN (teclas da parede + «In the year shown» por baixo) · WHERE (secções) e o **pé da galeria** (⇅ · N shown · ⌃); tudo ao vivo; cada um com o seu abridor. O Tempo partilha só as teclas de época e a leitura. Também vista: B · linha de chips também na galeria (como `g_gallery` do Tempo), que reabre MD-480 construído: fica para depois, se quiseres.

### A pesquisa aberta e a pílula
![A escrever](study/v4/img/v4_01_list_typing.jpg) ![V7g a escrever](study/v3/img/r_v7g_findType.jpg) ![Lab a escrever](study/v3/img/r_lab_typed.jpg)

- 🔵 (137 e, 141 a, `_4.6` S4; Lab P10.7c): **a linha de chips** logo sob o campo, com a pesquisa aberta (V7g V3 #9): contagem para as palavras escritas («Religious 3»), várias ao mesmo tempo, «All» limpa, chip a 0 mais calmo no seu lugar, secção = chip («By the river ✕»), por último «⚙ More».
- 🔵 (S4): fechada com filtro → **pílula no campo** «Religious ✕» (o número primeiro no resumo, como MD-184); ✕ limpa o filtro. Sai o botão-resumo em `TsTopBar.Filters` do v2.
- 🔵 (DC-58/68/93, AR-02/03): ícone de filtros sempre dentro do campo; envio = «avião»; o micro abre o Guia (DC-314), sem voz própria.

### A faixa da parede e a lupa
![Lab: faixa + lupa](study/v3/img/r_lab_loupe.jpg)

- 🔵 (145 B4; `_4.6.1` B5, §6.1; 141 b, 143 k ideia tua): faixa no pé do painel (achados acesos, filtrados esbatidos, janela da câmara, secções numeradas que filtram). Tocar e arrastar abre **a lupa quadrada** de 160 pt (200 com texto L), 28 pt acima do dedo; segue o dedo, fica quando largas; − / +; os lugares dentro tocam-se; ✕, uma letra nova ou limpar fecham-na.
- 🔵 (`_markers.md` U-MARK-CLOSER, D16): a lupa é a mesma peça `WallLoupeView` da «Closer look» dos Marcadores; quem chegar primeiro constrói-a no kit.
- A V7g propunha a faixa como linha «The wall's map» que só abre ao tocar: não entra, fica a tua B5. A colisão vista no Lab resolve-se no kit: no máx. 3 linhas com a faixa e o teclado abertos.

**Peças do kit desta ronda:** (1) forma aberta do `TsTopBar.Search` (campo + «Cancel» + `TsChipRow`, chip com contagem, chip a 0 calmo, «⚙ More»); (2) a pílula no campo; (3) sugestões sob o campo: `TsListRow` agrupadas com cabeçalho de tipo, Ask por último, região viva; (4) `TsFilterPanel` com grupos (`AddGroup`) por pergunta, a ligação Map key e o pé da galeria; (5) a forma Search do `TsMiniPlan` (a faixa) + `WallLoupeView`; (6) cabeçalho de grupo da lista e grupo recolhido; (7) `GalleryFilterBar` passa a cliente. Já prontos: `TsFilterPanel` (só a galeria o usa), `TsTopBar.Search`/`.Filters` (Search sem cliente hoje), `TsField` search, `TsChip`, `TsChipRow`, `TsListRow`, `TsScrollPage`, `TsMiniPlan`, `TsPeriodKey`, `EdgeIndicatorView`. Estados da parede = Marcadores. Saída: prints da demo em 4 looks para ti.

## Ronda 3 · U-FIND-1 · L · a pesquisa no ecrã RA e no Explorar
Depende: 2; U-MARK-STATES.

**Fluxo:** toca no campo → (vazio) Recentes · For you · Perto de ti → escreve → a parede acende os achados → toca numa linha → On tap do lugar (fora do ecrã: guia da borda B) → «Cancel» → fechada, a pílula mantém o filtro.

![Vazia](study/v3/img/v3_02_empty.jpg) ![A escrever](study/v4/img/v4_01_list_typing.jpg) ![Fechada com filtro](study/v3/img/v3_03_closed.jpg) ![Marcas na borda](study/v3/img/r_mk_offchip.jpg) ![Achados na parede](study/v3/img/r_mk_m3_search.jpg)

### Campo vazio
![Vazia](study/v3/img/v3_02_empty.jpg) ![Lab: aberta](study/v3/img/r_lab_open.jpg)

- 🔵 (S10 + W5 tomado, `_4.7` l. 572): chips › Recentes › **For you** (sinais da visita) › Perto de ti › Destaques (nível 1) › Ask. Nunca «trending».
- 🔵 (S10, V7g, `_6.0` l. 194, `_settings.md` l. 114): Recentes só Expert (o Fun não tem), 3 à vista, cada uma com ✕, no aparelho; Forget limpa.

### A escrever
- 🔵 (S1; 150 b «Everything»; V7g): no máximo 5 linhas agrupadas por tipo (4 com texto L): PLACES · SECTIONS · DETAILS (fora dos jogos) · MEDIA; TOURS · MOMENTS quando esses domínios se registarem. «Ask Azu» sempre por último.
- 🔵 (`_2.6` l. 129-143, construído e testado no Unity): ordenação: nome 1.0 · palavras 0.7 · sinónimos 0.6 · resumo 0.4 · categorias 0.3; prefixo; erros de escrita pela regra Unity (a do Lab, 1 erro a partir de 5 letras, não entra).
- 🔵 (`_4.6` S1, 146 a; Lab): desempate tipo → palavras → **perto de ti** (secção, metros) → nível → ordem da parede. Falta no Unity.
- 🔵 (150 a): o Azu diz cada linha em voz alta na primeira vez que aparece na visita (Fun e Expert). Leitor de ecrã: combobox APG e região viva («4 places. 1 in your list.»); a faixa é um elemento ajustável (`_4.6` S1, l. 156).

### Forma aberta sobre a câmara (D4)
![v4: vidro c, parede à vista](study/v4/img/v4_01_list_typing.jpg) ![V7g: folha sólida, parede escurecida](study/v3/img/r_v7g_findOpen.jpg)

- 🔴 **D4** · 🟢 Rec.: **o painel no vidro c, até ao teclado, sem escurecer a parede**, «Cancel» à direita; a roda e o botão RA saem enquanto procuras. Com a parede escurecida (V7g, rec. nunca confirmada) perdem-se os achados acesos ao escrever, que são a resposta (137 e); o vidro c já dá a leitura que o sólido dava.

### A parede responde · fechada com filtro
![Fechada com filtro](study/v3/img/v3_03_closed.jpg) ![Marcas na borda](study/v3/img/r_mk_offchip.jpg) ![Achados na parede, 4 looks](study/v3/img/r_mk_m3_search.jpg)

- 🔵 (Marcadores D6/D9, §12): achados com aro dourado; os outros esbatidos 0,3 mas tocáveis (o Unity de hoje esconde: sai). O mesmo estado no plano da parede (`TsMiniPlan`) e nos ponteiros. O tamanho ×1.3/×0.8 (`TopicRankRule`, `_4.11` l. 733) não entra.
- 🔵 (MK-8; `_world-container.md` l. 32): achados fora do ecrã → marcas na borda (`EdgeIndicatorView`), no máx. 3 por borda.
- 🔵 (`_world-container.md` l. 32; `_4.6` l. 556): linha tocada → On tap do lugar; fora do ecrã, o guia da borda B. A câmara nunca se move. A seleção (`SelectionEventBus`, `SelectionHighlightController`) passa ao On tap + estados dos Marcadores; o zoom ao selecionar já saiu (U-AR-NOZOOM).

### Sem resultados
![V7g: sem resultados](study/v3/img/r_v7g_findNone.jpg)

- 🔵 (S10; V7g `findNone`; SE-31 = o mesmo padrão nas Definições): a linha do Azu («Nothing called “dragon” on this wall. Did you mean Dome?»), um só «Did you mean», a linha Ask e os chips. Filtro vazio: «No religious places by the river. Clear a filter?» (`Relax`).

### Perfis e acessibilidade
- 🔵 (S4, S10, B5): Fun = chips em mosaicos grandes com símbolo, lupa de aro grosso com um só zoom, sem Recentes. Texto L = 4 linhas, chips em 2 linhas, lupa de 200 pt. Reduce Motion = sem deslize.

**O que sai nesta ronda** (Unity de hoje, `r_unity_today`): o ecrã próprio `SearchUIHost` (`UIDocument` próprio; `MainScreenHost` encontra-o a cada 15 frames) + `SearchOverlayView`; duplicados do kit `FilterTrayView`, `ResultsListView`, `MinimapView` + `MinimapLayout`, `ViewModeControl` + `ViewModeParser` (as vistas List / Map / Highlight saem: a parede é o resultado); a voz própria (`VoiceSearchController`, `VoiceActivityIndicatorView`, `DebugTranscriber`, `TranscriberFactory`); a definição `find.view`. `Find/Runtime` tem 2 725 linhas; saem cerca de 1 110.

![Unity hoje](study/v3/img/r_unity_today.jpg)

**Dimensões desta ronda:**
- Código: Find guarda o motor (+ secções, detalhes, média; desempate; respostas escondidas já aceites), `ResultSetCoordinator`, `FindSession` por parede; o conjunto vai aos Marcadores (`Place(id).Enter(result | dimmed)`), ao `TsMiniPlan` e ao `EdgeIndicatorView`. `owners.json`: «search» → Find. Por evento.
- Definições: nenhuma linha; a fatia `find` guarda só os recentes.
- Navegação: «Cancel» ou ‹ fecha e mantém o filtro (pílula); linha → On tap; secção → filtra (chip ✕); lupa → On tap; ✕ no campo limpa a pergunta.
- Risco: `SearchSceneFixture` é a base de cerca de 120 ficheiros de teste: muda só por dentro e corre-se a sua seleção.

## Ronda 4 · U-FIND-2 · M · uma só lista de resultados (era a U-TIME-FIND)
Depende: 3, 0.

**Fluxo (uma lista, três alturas):** escreve (≤ 5 linhas + «See all 9») → Enter / «See all» / teclado em baixo: a mesma folha cresce até à linha do Tempo → arrasta para cima: página «Results» (`Home › Results`) → toca numa linha → On tap / página do item → ‹ volta como deixaste.

![1 · a escrever](study/v4/img/v4_01_list_typing.jpg) ![2 · teclado em baixo](study/v4/img/v4_02_list_half.jpg) ![3 · página Results](study/v4/img/v4_03_list_full.jpg)

- 🔵 (navbar 22 Dez, `navbar/_navbar.md` l. 59; reverte `_4.6` §6 e a V7g C): os resultados entram no caminho como página «results». 🔵 (tu, 30 Dez): páginas novas na camada de páginas da app, no caminho.
- 🔵 (Marcadores §12, D6/D9): no fim da lista, «Outside your filter · N», recolhido.
- 🔴 **D7** (pedido teu: a lista a meia altura do v3 contradizia a lista com a faixa) · 🟢 Rec.: **a folha da pesquisa É a lista**, em três alturas, sempre com: a mesma linha de chips (filtros ligados com ✕, contagens, **⇅ ordem**, «⚙ More»; é a «linha direta»), uma linha de contagem, os mesmos grupos por tipo PLACES · SECTIONS · MEDIA · OUTSIDE YOUR FILTER, e a faixa da parede no pé. Os lugares de outro tempo ficam em PLACES com a etiqueta do ano («1890 ›»), depois dos da leitura; tocar leva o relógio ao seu ano capa, depois On tap. Fechada, a pílula «3 here · 2 off screen · list ⌃» (`v3_03_closed`) abre esta mesma lista a meia altura. Saem a doca «RESULTS» separada (`v3_05_dock`) e os grupos «IN c. 1700 / OTHER TIMES».

![v3: a doca separada (sai)](study/v3/img/v3_05_dock.jpg) ![Tempo: período + ordem (forma da linha direta)](study/v3/img/r_time_search_period.jpg) ![V7g C: página que perde a parede (sai)](study/v3/img/r_v7g_findC.jpg)

### A ordem (D5)
![Lista com ⇅ Nearest](study/v4/img/v4_02_list_half.jpg) ![Galeria: ⇅ Story order](study/v3/img/r_md22_filters.jpg)

- 🔴 **D5** · 🟢 Rec.: **só nas listas**, a mesma peça da galeria (estende MD-639): Nearest (por omissão, com câmara) · Story order · Oldest · Newest. As sugestões a escrever seguem o desempate fixo; a parede não tem ordem.

**Dimensões desta ronda:**
- Kit: `TsScrollPage` + `PathPage` para a página; WHEN do Tempo no painel.
- Navegação: «See all» ou Enter → a lista cresce; arrastar → «Results» (o endereço guarda pergunta + filtro); ‹ volta à parede com a pergunta e o filtro ligados. Média → página do item (`Home › Results › item`); ‹ volta como deixaste (`PathPage`). «More» → painel; «What the marks mean ›» → Map key; ‹ volta ao painel.
- Dados: média indexada precisa do id do lugar em cada registo (risco).
- Risco: com o teclado aberto, a faixa e as linhas disputam a altura: no máximo 3 linhas com a faixa à vista.

## Ronda 5 · U-FIND-EDITOR · S/M
Depende: 3. Sem aspeto: as linhas escolhem conteúdo e comportamento.

```
App › Find (1.3.7)
  ▾ Search box     What it finds (Places · +sections · Everything = omissão, 150 b) · ≤ 5 linhas · Ask por último
                   · Recent On/Off · For you On/Off (W5) · frases sem resultados (Aa no sítio)
  ▾ Filters        Category filter (Under the field = omissão · Behind the filter button · Always · Off, S4)
                   · grupos que o visitante vê (tipo · secção · no ano mostrado · WHEN · interesses · campos «Filter»)
  ▾ Wall mini-map  Opens with the search: as a strip / Off (B5); tamanhos da lupa = tokens
  ▸ Keywords & Synonyms
  ▸ Test
  ✗ Selection (→ On tap) · ✗ Voice (→ Guia) · ✗ Results & Views
Places › 3.3.1 Identity: Category + «Also» (≤ 2) · nomes das secções: Places › 3.2
```
- Cada campo com o seu teste real (36 → cerca de 18). Hoje: `POIEditorToolWindow.SearchFilter*.cs` (748 linhas, 36 campos); `select_filter_search` só tem omissões C# (a `wall.json` da LivingRoom não o tem) e encolhe para omissões + `defaults_pinned.json` + `EditorIndex.json`.

## Depois (os seus domínios)
- Visitas e momentos no motor (os seus domínios registam-se). · Respostas escondidas (Jogos; `_4.6` S8, construído no Lab; o motor já as aceita). · Lista pessoal, Go, reordenar (Percursos; `_4.6` S5-S7). · Navegação até ao marcador (AT-40, `_todo.md`, `nav-*.jpg`) → Jogos; à Pesquisa chegam a marca da borda (MK-8) e o guia B.

### Notas

---

## Apêndice A · Inventário por fonte
Marcas: **D** decidido · **C** construído · **⚠** conflito resolvido (a mais nova vale, ou a tua escolha explícita) · **?** aberto.

| Tema | O que diz | Fonte | Marca |
|---|---|---|---|
| Pesquisa como entrada para percursos | sugestões a escrever, mini-mapa com a pesquisa, categorias como filtros, cartão-resumo, lista + Go | 137 e (tu) | D · C Lab P10.7b-e |
| Q1-Q4, Q6-Q9 do `_4.6` | várias categorias com contagens + secções; o micro enche o campo; a pesquisa esconde as respostas num jogo | 141 a | D · C Lab |
| Lupa sobre o mini-mapa | ideia tua | 141 b, 143 k | D |
| Faixa no pé do painel + lupa quadrada acima do dedo | B5 escolhida | 145 B4; `_4.6.1` B5, §6.1 | D · C Lab (`wall-strip.js`, `wall-loupe.js`, `loupe-plan.js`) |
| Faixa como linha «The wall's map» que abre ao tocar | rec. V7g, nunca confirmada | V7g | ⚠ fica B5 (145) |
| Uma lupa, dois anfitriões | «Closer look» = a lupa do Lab numa folha, `WallLoupeView` | `_markers.md` U-MARK-CLOSER | D |
| Ordenação dos achados | nome 1.0 · palavras 0.7 · sinónimos 0.6 · resumo 0.4 · categorias 0.3 | `_2.6` l. 129-143 | D · C Unity |
| Erros de escrita no Lab | 1 erro a partir de 5 letras | `_4.6` S1 | ⚠ fica a regra Unity |
| Desempate | tipo → palavras → perto de ti → nível → ordem da parede | `_4.6` S1, 146 a | D · C Lab; falta Unity |
| O que encontra | Everything; cada domínio regista o seu | 150 b; V7g; EDITOR_INDEX 1.3.7 | D |
| Linhas por tipo, ≤ 5, Ask por último | PLACES · TOURS · MOMENTS | S1; V7g (`r_v7g_findType`) | D |
| Campo vazio | Recentes › For you › Perto de ti › Destaques › chips | S10; W5 (`_4.7` l. 572) | D |
| Recentes | só Expert, 3, ✕, no aparelho, Forget | S10, V7g, `_6.0` l. 194, `_settings.md` l. 114 | D |
| Chips sob o campo | contagem, várias, All, a 0 calmo, secção = chip | S4, 141 a | D · C Lab P10.7c |
| Chips só com a pesquisa aberta | | V7g (V3 #9) | D |
| Filtro fechado = pílula no campo | esbate parede, ponteiros, mini-mapa | S4 | D · C Lab |
| Botão-resumo em `TsTopBar.Filters` | proposta v2 | v2 D4 | ⚠ sai (pílula S4) |
| Facetas do Lab | categorias (+Also ≤ 2), interesses, destino 1755, hoje, épocas, secção | `_4.7` §6.6, P10.7e (`find.js` `findSheetHtml`) | C Lab → Ronda 1 + D2 |
| Interesses | Terms, os 7 | 147 Q2 | D |
| Categoria + «Also» (≤ 2) | | 147 Q1 | D |
| Facetas Unity: emblema, contorno, nível | | `_2.6` l. 57-59 | ⚠ saem da UI do visitante |
| Fora do filtro | Unity esconde; Marcadores: esbatido 0,3, tocável, «Outside your filter · N» | `_2.6` l. 103; `_markers.md` §10, l. 298, l. 342 | ⚠ esbatido |
| Tamanho com filtro ×1.3/×0.8 | `TopicRankRule` | `_4.11` l. 733; `_markers.md` l. 176 | ⚠ não entra |
| Filtros → Map key | legenda pelo painel, secção 1 | BOARD 29 Dez (tu); `_markers.md` D8, MK-9 | D |
| Achados fora do ecrã | marca na borda, ≤ 3 | MK-8; `_world-container.md` l. 32 | D |
| Linha tocada | On tap + guia B; câmara fixa | `_world-container.md` l. 32; `_4.6` l. 556 | D |
| Vistas List / Map / Highlight | Unity hoje | `_2.6` l. 55 | ⚠ saem |
| Página de resultados | rejeitada (`_4.6` §6, V7g C) | navbar 22 Dez | ⚠ «results» vence; v4: a mesma lista (D7) |
| Forma aberta sobre a câmara | folha sólida, parede escurecida | V7g (rec.) | ? → D4 |
| Voz | micro → Guia; envio = avião | DC-314, DC-93 | D |
| Linhas lidas pelo Azu | uma vez por visita | 150 a | D · C Lab |
| Região viva, teclas | combobox APG | `_4.6` S1, l. 156 | D · C Lab |
| Sem resultados / filtro vazio | Azu, um «Did you mean», Ask, chips | S10; `r_v7g_findNone`; SE-31 | D · C Lab |
| Perfis | Fun mosaicos, sem Recentes; texto L; RM | S4, S10, B5 | D |
| Filtros não são definição | só a visita | SE-10, `_settings.md` l. 113 | D |
| Período da galeria move o relógio | | MD-51/168 | D · C |
| Pesquisa com período + ordem por data | linha direta + «7 places stood in…» | Tempo v1 (`r_time_search_period`) | maqueta → D7 |
| Ordem | galeria Story · Oldest · Newest | MD-639 | ? → D5 |
| Filtros da galeria | um painel, vidro único, «All · 12», tipos em fila, períodos com 2.ª linha, ⇅, N shown | `_media.md` §2 (MD-481/686, 168/184/480/699, 128/683, 147-167/649, 639/449/483) | D · C → D6 |
| Seleção, zoom ao selecionar | bus + um escritor de alfa; zoom saiu | `_2.6`; U-AR-NOZOOM | C → On tap + U-MARK-STATES |
| Lista pessoal, Go, reordenar | | `_4.6` S5-S7 | C Lab → Percursos |
| Respostas escondidas | | `_4.6` S8 | C Lab → Jogos |
| Navegação até ao marcador | indicador, bússola, seta 3D, trilho | AT-40, `_todo.md`, `nav-*.jpg` | → Jogos |
| Superfícies | vidro c | tu, 30 Dez | D |
| Uma lista, uma família de filtros | comentários na página v3 | tu, 30 Dez 02h30 | ? → D6, D7 |

## Apêndice B · Unity hoje
| Peça | Onde | Linhas | Estado |
|---|---|---|---|
| Motor | `Find/Runtime/Index/POISearchIndex.cs`, `SearchKeywordSources.cs`, `Rules/SearchTokenizer.cs`, `SearchTextDistance.cs` | 538 | fica; ganha desempate, secções, detalhes, média |
| Sessão, conjunto, recentes, sugeridos | `Find/Runtime/Query/FindHost.cs`, `ResultSetCoordinator.cs`, `RecentSearchesManager.cs`, `SuggestedSearchesManager.cs` | 403 | fica (recebe o `FilterState`) |
| Filtro A (marcadores) | `Find/Runtime/Rules/FilterFacetEvaluator.cs` | 174 | cliente do `FacetRule` |
| Filtro B (galeria) | `Media/Runtime/Rules/GalleryFilterRule.cs` (`InEra`), `Page/GalleryFilterBar.cs`, `PeriodBarRule.cs` | 351 | cliente; `InEra` sai |
| Ordem | `WallTime/Runtime/Rules/Gallery/GalleryOrderRule.cs` | 46 | do Tempo |
| Ecrã próprio | `Find/Runtime/Screen/Search/SearchUIHost.cs` + `SearchOverlayView.cs` | 427 | sai → `TsTopBar.Search` |
| Duplicados do kit | `FilterTrayView`, `ResultsListView`, `MinimapView` + `MinimapLayout`, `ViewModeControl` + `ViewModeParser` | 628 | saem (a faixa é o `TsMiniPlan` Search) |
| Voz própria | `VoiceSearchController`, `VoiceActivityIndicatorView`, `DebugTranscriber`, `TranscriberFactory` | 231 | sai (DC-314) |
| Seleção | `Wall/Runtime/Selection/SelectionEventBus.cs`, `SelectionHighlightController.cs` | 167 | → On tap + Marcadores |
| Definições | `FindRegistrations.cs` (`find.view`, fatia `find`, métrica `search`) | 22 | sai `find.view` |
| Dados e Editor | `select_filter_search`; `POIEditorToolWindow.SearchFilter*.cs` (748 linhas, 36 campos) | — | encolhem (Ronda 5) |
| Testes | `SearchEngineTests`, `SearchUiRulesTests`, `SearchSettingsFieldTests`, `SearchSceneTests`, `SearchFilterEditorTabTests`; `SearchSceneFixture` base de ~120 ficheiros | — | o fixture só muda por dentro |

O Lab nunca chegou ao Unity: faixa, lupa, chips sob o campo, pílula, desempate, For you, agrupar por tipo, secções como filtro, «Outside your filter».

## Apêndice C · Lab (P10.7b-e)
`lab_src/src/world/`: `find-plan.js` (motor, `facetFilter`, `findFacetCounts`, `findNear`), `find.js` (campo, chips, pílula, folha de filtros, Recentes, Perto de ti, For you), `wall-strip.js` + `wall-loupe.js` + `loupe-plan.js`, `find-scenes.js` (`fs_suggest`, `fs_keys`, `fs_loupe`). Prints: `r_lab_open`, `r_lab_typed`, `r_lab_loupe`.
