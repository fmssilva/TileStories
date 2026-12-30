# Marcadores · plano do domínio (v7, 30 Dez)
Estado: **tudo decidido** (o último «sim» dele: 30 Dez 02h30, a todas as recomendações em aberto da v6). Um ponto em aberto que nunca teve recomendação aprovada: `also[]` no marcador (ronda 2). Casa única do domínio. Secções = rondas; em cada ronda, as maquetas e logo por baixo as decisões. Página: https://claude.ai/artifact/LPLLNtAirroyD4NPGyqqqg (fonte e prints novos em `study/v7/`; os anteriores em `study/v2`, `v4`, `v5`, `v6`). Inventário por fonte e por tema: Apêndice A.

**Marcas das decisões** (na página: azul, vermelho, verde): **DECIDIDO** `<id> · <data>` = decidido por ele · **ABERTO** = falta a decisão dele · **REC.** = a recomendação (tomada até ele responder).

**Limites.** Marcadores = o ponto de cada lugar na parede (disco, símbolo, aro da condição, selo, nome do nível), o seu tamanho, os seus estados, a legenda («Map key») e as regiões no que tocam ao lugar. **Não é deste domínio:** quantos se veem, nomes/etiquetas, clusters, «Places here», linhas guia → **LOD** (`domains/lod/study/`); filtros e pesquisa → `search-games`; o ano do relógio → **Tempo**; o painel aberto → **On tap**; pôr/ordenar no mundo → **World container**.

## Ronda 0 · Ponto de partida (CONSTRUÍDO)
1. **Criação:** `WallSession.SpawnPlace(POIData)` instancia `POI_Marker.prefab` → `MarkerView.Initialise(...)` (uGUI no mundo). Não passa por `PlaceWorldGroup.Lay`.
2. **Aspeto:** `MarkerVisualSettings.Resolve(markers.json)` + `WallMarkerStyle` (CategoryPalette, BadgeCategoryPalette, StatusRamp, MarkerHierarchyResolver) → `MarkerVisualResolver.Resolve(POIData)` = face (cor + símbolo da categoria), aro (condição), selo, tamanho do nível.
3. **Mundo:** `MarkerView.StackOn` → `WorldLayers.Seat(canvas, WorldLayerId.Markers, 5 cm, MarkRank 1)`; ordem só em `WorldStackRule`; peça pousada por cima → `SinkUnder`; painel aberto → `SetGivenWay` (escada WP-48).
4. **Densidade:** `LODController` (bandas 2/7 m, corte por prioridade, encolher/cluster) e `MarkerOverlapResolver` → domínio LOD.
5. **Toque:** `MarkerSelectable.OnPointerClick` → (inerte? sai) → `OnTapHost.Tap` → `PlaceWorldGroup.Open(PanelAsk)` → `WallPanelView`; sem receita → `SelectionEventBus.Select` → cartão (`PoiCardHost`), seleção, Wall Life, minimapa, lista.
6. **Guia:** `WallShowTargets` resolve `w:<placeId>` = o marcador (moldura Show em `group.Spot()`, fora do ecrã → `EdgeIndicatorView`); `ChosenPlaceGuide` desenha os cantos.
7. **Hoje, por dimensão:** aspeto no domínio (`MarkerVisualSettings` + `markers.json` v4: forma, cores, rácios, giro, efeitos; PNG por `icon_key`; 3 conjuntos de cores); no ecrã só `TsRingMark` (aro) e `TsPointMarker` (disco numerado) · Editor 2.1 cor + PNG por parede, 2.2 cinco níveis com efeitos/Spin/Reveal/Facing, 2.4 forma, ícone, selo, contorno, Through time, 1.2.8 Marker «Planned W5», LOD «Crowding Radius (px)» · settings: registo `WallRegistrations` (`wall.labels` com leitor «later», `wall.pointers`, `wall.life`, `wall.minimap`, `wall.photo`, `wall.hints`), `MotionReduce`, `LookText`; nenhuma chave de densidade/toque; os efeitos não leem o Reduce Motion · navegação: toque → `OnTapHost.Tap` → painel/cartão (`PathPage`, `Services/Runtime/Ui/Screens/PathPage.cs:68`); sem legenda; o +N não leva a lado nenhum. Pormenor linha a linha: Apêndice A.

**Prints de hoje:** `study/v6/img/hoje/app_home.jpg` (app real: 5 níveis, PNG, halo e pulso por nível) · `ed_categories.jpg` (Editor 2.1: cor e PNG por parede) · `ed_markers24.jpg` (2.2 Níveis, 2.4 Effects/Badge/Outline/Through time) · `demo_ringmarks.jpg` (`TsRingMark`, o aro de 5 traços) · `study/v4/img/lab_wall_4looks.jpg` (Lab: quase sem marca: sem aro de condição nem ícone de categoria) · `study/v4/img/app_ontap.jpg`, `app_under_piece.jpg`, `app_home_pd.jpg` (On tap; marcadores cedem sob a peça; o marcador não muda com o look).

**Plano de rondas:** DECIDIDO · 30 Dez 00h («parece bem»). Ordem: DOCS → LOOK → SIZE → STATES → GUIDE → MAP-KEY → CLOSER → REGION-1 → fecho. Tamanhos e números finais afinam-se na sessão de tablet (20 Jan); até lá as rondas usam a recomendação.

## Ronda 1 · U-MARK-DOCS (S · depois das respostas, já dadas)
O plano escrito passa a dizer o que está decidido; nada de código.
- Este doc → linhas MK em `decisions/wall-markers.md`; BOARD + DOMAINS.
- Índice `EDITOR_INDEX.md` 2.1-2.5/1.2.8 corrigido (Apêndice A, C): as 4 linhas que o Unity não tem, as 9 que o índice não tem; `g:8` Zoom sai do Lab (`tree.js:130`); `ap:world` 1.2.11 → 1.2.8 no Lab; ajuda (i) dos níveis (diz «tamanho pela distância = futuro»).
- v2 e os 10 docs antigos (`_1.2`, `_2.0`, `_2.1`, `_2.2.1`-`_2.2.4`, `_2.3`-`_2.5`) e o plano de dados (`data.md` §5, `files.md` §2, `markers.schema.json`) com uma linha no topo «substituído por `domains/markers/_markers.md` nos pontos do Apêndice A»; em especial `_2.4:448` (substituído pela D16), `_2.3:240` (sem linhas de partida → D17), `_2.2.3:113` (opaco → D10/D12), `_2.2.1:240` e `_2.2.2:205` (cor = dados do domínio → D14), `_2.3:32` (sem compensar o tamanho → D1).
- Abertos herdados, levados como tarefas: passagem Tier 1 da MarkerGallery (`_2.3:496`), volta no aparelho (`_2.4:21`, `_2.1` §13.4 rodar para paisagem).

## Ronda 2 · U-MARK-LOOK (M · D3, D9, D13-D15, D18)
O aspeto do marcador sai do domínio para o kit: tokens, símbolos `TsIcons`, cores 1-8, uma marca de ecrã, e a página demo «Marcador da parede» sem argumentos.

**Prints** (`study/v4/img/`, `study/v6/img/`)
- `v4_final.jpg` · RECOMENDADO · a parede em 1756 nos 4 looks. **Ver aqui:** o look muda só a face, a placa e o traço; as cores e as linhas não mudam.
- `v4_icons.jpg` · os PNG de hoje vs o vetor do registo (traço no Premium, carimbo cheio no Playful). **Ver aqui:** a âncora PNG some nos looks claros; o vetor lê-se nos 4.
- `v4_scale.jpg` · RECOMENDADO · painel «Escala real» (página demo), 0,7-6 m, 1 px = 1 pt. **Ver aqui:** N1 ≥ N2 ≥ N3 a todas as distâncias; o ponto N3 nunca passa de 20 pt; hoje o selo de 17 pt é maior que a marca.
- `v4_small_thresh.jpg` · RECOMENDADO · limiar 24 pt (Premium e Playful claros). **Ver aqui:** abaixo de 24 pt o ícone passa a ponto e o estado fica na linha.
- `v6_d18.jpg` · RECOMENDADO · as duas casas da marca. **Ver aqui:** à esquerda o contentor que já existe (vira, não dimensiona); à direita `TsPointMarker` com símbolo e linha em 5 usos (Map key, Closer look, chip, cartão, média).

**Decisões**
- **DECIDIDO** D3 · 29 Dez: aspeto do marcador no kit + página demo «Marcador da parede» (níveis × condição × categorias, «Escala real», 4 looks, sem argumentos); sem linhas de aspeto por parede (substitui DH-07). Nela, uma tabela completa símbolos × categorias × estados nos 4 looks; o look muda só onde faz sentido; **um ícone-bola nunca é mais visível que um marcador de nível superior** (pedido 29 Dez).
- **DECIDIDO** D13 · 29 Dez 23h: símbolos = vetor do registo (`TsIcons`) em todos os looks (Premium traço, Playful carimbo cheio do kit); os PNG saem; um só conjunto (o `symbol` do cartão). O símbolo próprio por POI passa a chave `TsIcons`; `CategoryPalette.KnownIcons` sai (aceite 30 Dez 02h30).
- **DECIDIDO** D14 · 29 Dez 23h: cores = paleta global do kit `--ts-surf-category-1..8`; a categoria guarda só o nº da cor (2.1). A 9.ª categoria repete o nº 1-8 com aviso no Editor; a cor por hash sai (aceite 30 Dez 02h30).
- **DECIDIDO** D15 · 29 Dez 23h: limiar ícone→ponto 24 pt; N1/N2 sempre com ícone (chão 28/24 pt), N3 sempre ponto (teto 20 pt); selo = 0,36 × marca e só com ícone; valores nas células do Editor da D1.
- **DECIDIDO** D9 · 29 Dez 23h + consequência aceite 30 Dez 02h30: pesquisa/período = aro dourado por fora; halo só do Guia. Com a D10 a linha é da categoria: o aro dourado da condição (Uniform #E3BD72; no Lab tinta dourada) sai; o dourado fica só para resultado/Guia.
- **DECIDIDO** D18 · 30 Dez 02h30: **na parede** o contentor exterior existe (raiz `POI_Marker`, Canvas uGUI no mundo, `MarkerBillboard` vira: wall_fixed · yaw_only · always_facing_camera, por nível; Label e Badge com «para cima» próprio; dentro do `PlaceWorldGroup`, camada, 5 cm) e fica; falta-lhe dimensionar (ronda 3, sem peça nova). **No ecrã** (Map key, «Closer look», chips, filtros, cartão) o contentor do mundo não serve (Transform, `Camera.main`, metros): `TsPointMarker` ganha o símbolo (`TsIcons`), a linha do `TsRingMark` (a mesma `RingMarkRule` que o mundo passa a usar), o selo e uma **entrada de categoria separada do número** (hoje a cor vem do número, `SurfaceRule.Category`); só conteúdo (lugar, número ou símbolo, estado). Substitui as marcas de ecrã do Lab (`fdl-disc` da lupa, o símbolo do `placeRow`, o ponto dos ponteiros de borda). (Muda a rec. v5, que fazia crescer o `TsRingMark`.)
- **DECIDIDO** · 30 Dez 02h30 (rec. da auditoria v6): o aro é sempre um círculo (nunca segue a forma, `_2.2.1:120`, `_2.2.3:253`) e sempre ligado, com teste, **antes** de `marker_outline_mode` sair (a omissão do código é `"none"`: tirar a chave apaga todos os aros).
- **DECIDIDO** · 30 Dez 02h30: a migração `markers.json` v4→v6 usa um só método: o Save do Editor + ida e volta JSON (o «config nunca se edita à mão» de `_2.2.4:194` ganha a «edição de texto em passo» de `_2.0:181`).
- **ABERTO** `also[]` no marcador (`PlaceData.also[]`, até 2 categorias extra; Lab `places.js`): uma cor ou várias? **REC.:** o marcador mostra só a categoria principal (a cor diz uma coisa só); as extra contam nos filtros, na pesquisa e no cartão.
- Tarefa herdada (`_2.2.4:307`): o halo/aro dourado mal se vê em paredes claras → prova de contraste na página demo (sun wall), por token.

**O que muda (por dimensão)**
- **Kit:** tokens (cores de categoria 1-8, linha, selo, halo, opacidade do perdido); símbolos `TsIcons`; `TsPointMarker` com entrada de categoria, símbolo, linha e selo (D18); página demo «Marcador da parede». Painéis sobre a parede usam a superfície «sobre conteúdo» do kit (valor: U-KIT-LAYERS).
- **Código:** `MarkerRingView`/`StatusRamp` usam `RingMarkRule` (uma regra do traço, mundo e ecrã; os PNG do traço saem; `RingMarkRule` ganha **ondulada** e **nenhuma**, o pontilhado sai ou remapeia, sementes migradas; o gancho `line_wavy` de `MarkerRingView.cs:17-22` deixa de ser preciso); `KnownIcons` e hash saem; o minimapa (`MinimapView.cs:126`) e a sobrelinha do On tap (`OnTapView.cs:137`, `MarkerView.CategoryIcon`) passam à marca nova; valores escritos uma vez (lista no Apêndice A, B «valores de aspeto»); aplicadores Live Play Mode + `LiveSyncFieldMatrixTests` por coluna.
- **Editor:** 2.1 = nome por língua, símbolo (do registo), nº da cor 1-8; as linhas de aspeto (forma, cor/tam. do ícone, rácios, fonte, «Add font») saem para a tab App. A `FontKeyLibrary` **fica** (é a fonte das fontes do tema do kit); sai só a fonte do marcador por parede.
- **Dados:** `markers.json` v6: ficam `category_styles` (nome, símbolo, nº da cor), `condition`, `hierarchy_levels`, `time_markers`; saem `badge_shape`, `effect_defaults` (antes, `preview` muda para um bloco dev, senão as 3 grelhas de demonstração morrem), `marker_outline_mode` (só depois do aro sempre ligado), `label_font_*`, `label_gap_ratio`, cores e PNG; + `files.md` §2, `data.md` §5, `markers.schema.json`.

## Ronda 3 · U-MARK-SIZE (L · D1, D2, D4, D16d, D17)
= WC W5 + W9. O marcador ganha tamanho real com teto e chão no ecrã, 3 níveis, e um só número de toque.

**Prints**
- `study/v2/img/size_D_phone.jpg` · RECOMENDADO · opção D a 1, 2, 4 e 8 m. **Ver aqui:** as réguas (real · teto · chão · toque 44 pt) por nível; perto vale o real, longe o chão.
- `study/v4/img/v4_scale.jpg` (ronda 2) mostra os mesmos tetos/chãos lado a lado.

**Decisões**
- **DECIDIDO** D1 · 29 Dez (opção D): tamanho real na parede por nível + teto mín/máx no ecrã; os tetos são campos do Editor na secção da hierarquia (junto ao tamanho por nível). Substitui `_2.3:32` («`size_cm` é o tamanho real, ponto»).
- **DECIDIDO** · 29 Dez: os números (cm por nível) são parâmetros do Editor por parede; nada de «LivingRoom vs Panorama».
- **DECIDIDO** D2 · 29 Dez: 3 níveis em todo o lado; os níveis de POI são globais (uma definição, tudo a usa). Nunca confundir com os níveis dos blocos de conteúdo (que também contam para tempos de tours e seleção de POIs).
- **DECIDIDO** D17 · 29 Dez 23h: 3 níveis fixos e globais (nome, prioridade, cm, teto/chão editáveis); o developer não acrescenta níveis (a D17 tira o «+ Add a level · Remove» do Lab).
- **DECIDIDO** D17b · 30 Dez 02h30: ficam nome, prioridade, detalhes, cm, teto/chão, Facing Override (tirá-lo foi «pesado e rejeitado», `_2.3:250-260`), Reveal (atraso/duração, por nível de propósito, `_2.3:86-89`; segue o Reduce Motion), palavras (alimentam a pesquisa, `_2.3:371`); saem efeitos e Spin (D6) e «Aa» (D3; a acessibilidade, razão do override `_2.0:105`, passa a `LookText` + o chão da D15); «Show label» passa ao LOD.
- **DECIDIDO** D17c · 30 Dez 02h30: os 3 níveis, nomes, prioridade e colunas de comportamento são globais (tab App); cm e teto/chão são por parede (2.2).
- **DECIDIDO** D16d · 30 Dez 02h30 (pedido dele 30 Dez 00h: um só token, 44 pt se as boas práticas confirmarem): um só número, **44 pt**, num só dono: o token `--ts-touch-target` = 44 (substitui a U-CL K9a «nenhum token a move» e a chamada 15 B1 «48»); `UIAccessibility.MinTapTarget` passa a lê-lo, numa só mudança para os 5 utilizadores (`TsButton`, `TsChip`, `TsProgress`, `ShowFrameRule`, `AvatarBadgeRule`) e o Lab (`core/theme.js:30`); no mundo px = pt × `AppFormatHost.DpiNow` / 160 (nunca `DpPerCm`, que é constante); **o nome conta como área de toque** (já conta: prefab :388, :635). Base: Apple HIG 44 × 44 pt; WCAG 2.2 SC 2.5.5 (AAA) 44 × 44, SC 2.5.8 (AA) 24 × 24 com espaçamento; Material 48 × 48 dp (recomendação); polegar numa mão 9,2-9,6 mm (Parhi, Karlson & Bederson, MobileHCI 2006). 44 pt ≈ 7 mm; a margem até ~9 mm vem do toque mais largo que a marca e do «Closer look» nas zonas densas.
- **DECIDIDO** D4 · 29 Dez 23h: o marcador fica uGUI (`MarkerView`) dentro do `PlaceWorldGroup`; camada e distância pelo `WorldStackRule`; o LOD fala com o grupo, nunca com o Canvas; revê-se no tablet. (v1 D1 propunha UI Toolkit; WC dec. 10 manteve uGUI.)

**O que muda**
- **Código:** um passo de tamanho escreve o **diâmetro do símbolo** e refaz os 7 leitores à mão (rects de `MarkerLayout.Apply`, letra do nome, camadas dos efeitos, diâmetro do cluster, `GetVisualRadiusWorld` + `WallPanelView.cs:634`, tamanhos fixos da raiz 0,30 × 0,15 m e do nome 0,25 × 0,06 m), sem Layout Group (`_2.1:686`); a escala da raiz fica do Reveal e do LOD (contrato `_2.3:529`); `PxForCm` com o **FOV real** da câmara (vertical no AR; hoje supõe 64° horizontal), a lente da parede plana (zoom 1-6×) e o escorço dos marcadores `wall_fixed`/`yaw_only`; `MinMarkerPx` deixa de ser px; clusters seguem a mesma regra (hoje maior membro × 1,2, ≥ 44 px só em teste); níveis 5→3 com a U-LOD-DATA; o `MarkerBillboard` fica e não se renomeia (o prefab guarda o GUID `862249da…`); aplicadores + matriz.
- **Editor:** 2.2 = 3 níveis com as colunas da D17b; teto/chão: um dono, a 2.2 (a 1.2.8 Marker fica só de leitura, «≥ o token do toque», em pt, mais «In front (cm)» à frente da parede; hoje é editável em px = dois donos); `ValidateHierarchyLevelSizeRange` (0,5-100 cm) cobre também teto/chão.
- **Dados:** `hierarchy_levels` (3: nome, prio, cm, teto/chão).
- LOD (`_2.5:293`, aberto velho): o limiar fixo de 40 px por par passa a vir das pegadas projetadas quando o teto/chão existir (decide o LOD).

## Ronda 4 · U-MARK-STATES (M · D5, D6, D10-D12; = U-TIME-MARK)
Uma escala de condição para a marca, o selo, o cartão, Compare Points e o mapa da cidade; os estados de atenção da app; efeitos por estado.

**Prints** (`study/v4/img/`)
- `v4_states_pl.jpg` · RECOMENDADO · símbolos × categorias × estados (também `_pd`, `_ql`, `_qd`). **Ver aqui:** «No tempo» = quanto está de pé (cheio, grua, longo, médio, curto + ano, ondulado + ?, relógio + ano, depois do painel + ano a azul); «Atenção» = escolhido, destaque, resultado, alvo de jogo, fora do filtro.
- `v4_states_opts.jpg` · A (recomendada, contorno cheio = de pé) vs B (v3, de pé sem aro). **Ver aqui:** em B os pontos cinza/azuis não dizem nada.
- `mq_attention.jpg` · RECOMENDADO · escolhido, destaque do Guia, pesquisa, alvo de jogo, filtro. **Ver aqui:** um só efeito em ciclo (destaque); dourado = a app mostra-te.

**Decisões**
- **DECIDIDO** D10 · 29 Dez 23h: uma linha na cor da categoria; o padrão = quanto está de pé: cheio (de pé) · traço longo (danificado) · médio (ruína) · curto (perdido) · nenhum (em obra, ainda por vir). Responde à proposta dele de 29 Dez (cheio = intacto; sem linha + selo = em obra). Substitui `_2.2.3:113` («todos opacos»).
- **DECIDIDO** D11 · 29 Dez 23h: «sem data» e «dano não avaliado» = um estado «Não se sabe»: linha fina ondulada + «?». A tabela Condição única tem **uma** chave fixa «Não se sabe» para onde `unknown` (contorno) e `unknown_damage` (selo) apontam.
- **DECIDIDO** D12 · 29 Dez 23h: «planeado» = «a construir no futuro» (sem linha, meio transparente como o perdido, selo relógio com seta para a frente, ano; referência `references/state_future_build_clock.png`, só referência, pedido 29 Dez); «ainda não existe» = valor Hide da linha «Before built» (Ghost = desenho do futuro); Hide por omissão.
- **DECIDIDO** D5 = D10 + D11 (a tabela Condição única, P14; Badge + Outline do Unity viram as linhas Condition).
- **DECIDIDO** D6 · 29 Dez 23h: efeitos por estado, não por nível: repouso quieto; escolhido = face cheia + 1 ondulação; destaque do Guia = o único ciclo; resultado/alvo = aro dourado; filtro = esbatido; CTA só nos botões; Reduce Motion/Calm param o ciclo; as colunas de efeito saem da 2.2.
- **DECIDIDO** · 29 Dez: véu do escolhido quase inexistente ou nenhum; nunca tapar a parede.
- **DECIDIDO** · 30 Dez 02h30 (consequências da auditoria v6): além dos efeitos, o giro do aro sai e o Reveal e os fades do LOD/seleção seguem `MotionReduce`; no máximo 3 ciclos à vista (política do Lab, `effects.js:294`); esbatido pelo filtro (0,3) **continua tocável** (só o LOD escondido/fundido tira o toque, `_2.4:172`; corrige o Lab `world.js:453`, que não toca abaixo de alfa 0,5).
- Conflito entre domínios resolvido aqui: `_time.md` pede `TsPlaceMark` (7 estados) e tira o Ghost; aqui `TsPlaceMark` sai (a marca é a da D18) e o Ghost está construído e fica.

**No contentor do mundo (nunca desenhado por clientes)**
- Cada lugar tem um `PlaceWorldGroup` (`WorldLayer.Of(session).Place(id)`); o marcador é a **identidade** desse grupo (MD-188: marcador + nome · região · modelo). Hoje nasce no `WallSession`; passa a ser registado no grupo, que o põe por `WorldLayers.Seat` na camada **Markers** (região: camada **Surface**, reservada).
- O estado do lugar decide o marcador por uma regra pura (`PlaceGroupRule`): repouso, escolhido, Dentro (outros esbatidos), a pousar (inerte), a animar (escondido), perdido (esvai), **em destaque** (novo, para o Guia) e **resultado** (pesquisa/período).
- Clientes (On tap, Cartão, Tempo, Pesquisa, Jogos, Guia, Wall Life) só pedem `Place(id).Enter(estado)` ou um endereço `w:<id>`. Nunca instanciam, pintam ou movem um marcador (kit_lint §14, §18-20).

**O que muda**
- **Código:** tabela Condição única; a regra 4 do selo de recurso (`_2.2.2:105`) e os selos por passo do Lab saem («nunca só cor» = o padrão da linha); `PlacePresenceRule` ligado ao marcador (hoje `At`/`Alpha` só testes); estados de atenção a partir do que existe (`SelectionAlphaRule`, `SelectionHighlightController:71`, esbatido a 0,3); estado por `PlaceMarkState` (tempo + condição + atenção); efeitos por estado; aplicadores + matriz.
- **Editor:** 2.4 = só Condição (uma tabela) + Through time; por lugar: condição (o slider Status % sai, D10). `RecomputeLevelPercentSpacing` sai.
- **Dados:** `condition` (= `badge_categories` + `outline_levels` numa tabela); `time_markers` (nenhuma parede o tem hoje; omissão Hide/Hollow/Short).
- **Settings:** os efeitos em ciclo leem `MotionReduce`; nenhuma chave nova.

## Ronda 5 · U-MARK-GUIDE (S · depois da 4; rondas do Guia 6-13 Jan)
O Guia IA lê e aponta lugares por uma porta só.
**Print:** `study/v4/img/mq_attention.jpg`, 2.ª moldura. **Ver aqui:** o destaque do Guia = brilho dourado a respirar, 1 por vista.
- Uma porta: o resolvedor Show (`IShowResolver`, `WallShowTargets`) com endereços `w:<id>` (lugar), `w:<id>/d:<região>` (região, falta; DC-275 à espera), `w:<id>@x,y,w,h` (área).
- Verbos: **apontar** (moldura Show; fora do ecrã → borda), **destacar** (`Enter(Featured)`: o único laço que respira), **escolher** (= toque), **ler o estado** (categoria, condição no ano, nível, se está à vista: lista «In view», DC-340).
- O Guia nunca mexe em `MarkerView`; tudo passa pelo grupo do lugar. O Guia pode abrir o «Closer look» de uma zona (ronda 6b).
- Fora do ecrã: MK-8 estende o `EdgeIndicatorView` (ponto da categoria, por nível, no máx. 2), não um chip novo.

## Ronda 6 · U-MAP-KEY (M · D8; depois da 4)
Uma legenda única, página do kit com caminho próprio; substitui as 4 parciais (`StatusBlockView`, `WallLocatorBlockView` (este lugar, tu; feita à mão com `TsGrid` + `TsBeside`), Lab `csLegend`, `conditionHtml`).

**Prints**
- `study/v7/img/v7_key.jpg` · RECOMENDADO (A, final) · aberta pelos Filtros (começa no 1) e pelo Tempo (começa no 2). **Ver aqui:** «Two things to remember» em cima; **1 · Place category** (cor + símbolo, cada cor com nome); **2 · Place state** (a linha); no fim «Also on the wall · the app, not the place».
- `study/v6/img/v5_key.jpg` · A vs B (duas abas). **Ver aqui:** B esconde metade.
- `study/v6/img/v5_key_tablet.jpg` · tablet: painel lateral, 2 colunas.

**Decisões**
- **DECIDIDO** D8 · 30 Dez 02h30: A = uma folha com o «como se lê» em cima e duas secções numeradas, mais as 3 marcas da app; o Tempo abre-a na secção 2, os Filtros na 1; Back volta a quem a abriu. B (abas) não.
- **DECIDIDO** · 30 Dez 02h30 (comentário dele; já pedido a 29 Dez 23h): as duas dimensões com nome claro, **«Categoria do lugar»** (EN: «Place category») e **«Estado do lugar»** («Place state»), focadas no que o visitante tem de decorar, com o uso das cores explícito:
  - em cima, «as 2 coisas a decorar»: 1 · cor + símbolo = Categoria do lugar; 2 · a linha à volta = Estado do lugar, no ano que vês; o selo no canto junta um detalhe (?, grua, relógio);
  - **1 · Categoria do lugar:** 7 categorias com o nome da cor: Palácios e tribunais = Ocre (cor 5), Igrejas e conventos = Violeta (7), Castelos e muralhas = Vermelho (1), Casas = Magenta (4), Comércio e mercados = Oliva (6), Água e obras = Azul (3), Praças e jardins = Verde (2); paleta do kit (D14). Regra escrita: cada cor é uma categoria e nunca muda com o estado nem com o ano;
  - **2 · Estado do lugar:** de pé = linha cheia · danificado = traço longo · ruína = traço médio · perdido = traço curto, meio transparente, ano em que se perdeu · em obra/reparação = sem linha + grua · ainda por vir = meio transparente + relógio + ano · não se sabe = linha fina ondulada + ?; «ainda não construído nesse ano» não se mostra. Regra escrita: a linha tem a cor da categoria, só o padrão diz o estado. Partilhada com o Tempo: os mesmos 7 estados do `PlaceTimeRule` (+ «planeado» = «ainda por vir»);
  - **Também na parede (a app, não o lugar):** cheio = o lugar que escolheste · aro dourado = a app mostra-te (Guia, pesquisa, jogo) · esbatido = fora do teu filtro.
- Legenda global = Marcadores + Tempo (pedido v4): os efeitos entram só como estados da app (escolhido, destaque, resultado, filtro; CTA nos botões), as cores vêm da tab App.

**O que muda:** kit = página + marca D18 · código lê categorias e a escala de estados, sem dados próprios · Editor: nenhuma linha (nomes e cores vêm da 2.1) · dados: nenhum · settings: `LookText` · navegação: caminho próprio (`PathPage`).

## Ronda 6b · U-MARK-CLOSER (M · D16; com LOD «Places here» e Pesquisa «o mapa»)
O visitante longe (5 m, sentado) vê pontos pequenos e juntos: a 5 m os 12 lugares da zona Castelo e Sé cabem em ~110 pt e o toque de 44 pt apanha 4. Um toque ambíguo abre a folha «Closer look» = a lupa do Lab numa folha.

**Fluxo do visitante (DECIDIDO, v7_closer_e2e)**
toque na parede (2+ pontos debaixo do dedo, ou o +N) → **Half**: imagem da zona + moldura Show na parede → toque numa marca da imagem ou numa linha → **Full**: a lista rola até ao lugar, a linha abre com o On tap → About / Media / Guide → página do dono (‹ «Closer look») → **‹** → a folha como a deixaste → **‹** (ou toque na cabeça da linha) → a linha fecha → **‹** ou **✕** → a parede (a moldura sai, nada escolhido). ✕ em qualquer passo fecha tudo. Com 1 só ponto debaixo do dedo: sem folha, o On tap abre direto na parede.

**Prints**
- `study/v7/img/v7_closer_e2e.jpg` · RECOMENDADO · a maqueta final de ponta a ponta, 7 passos. **Ver aqui:** a ordem dos passos, o que cada ‹ fecha, a moldura na parede só com a folha aberta.
- `study/v7/img/v7_row_ontap.jpg` · RECOMENDADO · a On tap na parede vs a mesma peça na linha aberta. **Ver aqui:** a peça é igual (imagem por trás, título à frente, botões redondos em baixo, Guide com aro dourado), recuada à largura do texto da linha, sem linha ao marcador.
- `study/v6/img/v5_d16_versions.jpg` · hoje, V1 «Places here», V2 lupa no sítio, **V3 Closer look (recomendada)**, V4 lupa + lista.
- `study/v6/img/lab_loupe_open.jpg`, `lab_loupe_zoom.jpg`, `lab_loupe_pick.jpg` · LAB · a lupa do mapa da pesquisa. **Ver aqui:** o zoom calculado (cada par ≥ 44 pt), o cluster «2», a escolha → On tap na doca.
- `study/v6/img/v6_tap_options.jpg` · B (recomendada) / A / C. **Ver aqui:** só a escolha de onde abre; o conteúdo da linha em B foi substituído pela peça On tap (v7_row_ontap).
- `study/v6/img/v6_tap_cases.jpg` · casos a-e (1 ponto, filtro, sem receita, toque de 44 pt, tablet). **Ver aqui:** os casos; o corpo da linha é o de v7_row_ontap.
- `study/v6/img/v5_d16_tablet.jpg` (folha lateral) · `v5_d16_looks.jpg` (4 looks da folha).

**Decisões**
- **DECIDIDO** D16a · 30 Dez 02h30: **V3 = a lupa já construída no Lab** (`wall-loupe.js` + `loupe-plan.js`, mapa da pesquisa, chamadas 143 k / 145 B4) **numa folha «Closer look»**: uma peça do kit `WallLoupeView` (UI Toolkit, `uvRect` da textura da parede) + regras puras `WallGeometry`/`WallLoupeRules` (par ≥ 44 pt, arredondado a 10 pt/m, no máx. 8×, mais perto = cluster «2» que amplia ao toque, folga 6 pt) para os dois anfitriões (o mapa da pesquisa e o «Closer look»); dentro, LOD denso: todos os lugares, nomes ligados, marcas compactas (≤ 30 pt); a folha junta a lista para o leitor de ecrã; zoom calculado, sem número no Editor. Substitui `_2.4:448` («zoom FOV em vez de lupa»; o zoom FOV saiu a 23 Dez). Pedido dele (29 Dez 23h): lupa quadrada ou num painel, LOD mais denso e mais nomes lá dentro, UX simples e fácil de implementar. V1 só nomes (longe não sabes qual é qual); V2 tapa a parede e é pequena, sem lista; V4 = duas superfícies («um controlo de cada vez»).
- **DECIDIDO** D16b · 30 Dez 02h30: abre com 2+ pontos debaixo do dedo ou no +N do LOD; com 1 ponto vai direto ao On tap na parede.
- **DECIDIDO** D16c · 30 Dez 02h30: a imagem = a da parede quando a parede a tem (a mesma da lupa da pesquisa, nítida), senão o fotograma congelado recortado à zona (a LivingRoom, mapa Immersal, não tem imagem); marcas redesenhadas por cima (marca D18). Muda a rec. v5 «sempre congelada».
- **DECIDIDO** D16e · 30 Dez 02h30: tocar num lugar dentro do «Closer look» abre **dentro da folha** (B): a lista rola até ele, a linha fica escolhida e abre o conteúdo On tap; o lugar fica Selected na imagem e na parede. A perde a zona e os vizinhos (e a 5 m o balão nasce de um ponto de 12 pt); C empilha duas folhas e tapa a imagem. A lupa do mapa da pesquisa mantém o seu (fecha o campo e abre o On tap na doca): é outro anfitrião.
- **DECIDIDO** · 30 Dez 02h30 (comentário dele): o On tap aberto dentro da linha é a **MESMA peça On tap Premium** (`TsPlaceFloat`, forma Panel, OT-01..134: imagem por trás, título à frente, botões em baixo), **recuada dentro do chevron**; sem painel duplicado: o `OnTapView` só a enche, sem linha ao marcador nem âncora no mundo.
- **DECIDIDO** · 30 Dez 02h30: a maqueta final de ponta a ponta é `v7_closer_e2e.jpg` (pedido dele).

**Todos os casos**
| Caso | O que acontece |
|---|---|
| Toque na parede com 0 pontos | nada (fecha o que estiver aberto, como hoje) |
| 1 ponto debaixo do dedo | sem folha: On tap na parede, direto (hoje) |
| 2+ pontos ou o +N | folha «Closer look» em Half: imagem da zona, moldura Show na parede |
| Toque numa marca da imagem (Half) | a folha sobe a Full; a lista rola até ao lugar; a linha fica escolhida e abre a peça On tap (Guide · About · Media · Save); o lugar fica Selected na imagem e na parede |
| Toque numa linha da lista (Full) | o mesmo |
| Toque noutro lugar | o aberto fecha, o novo abre (um de cada vez = «um painel por lugar» do On tap) |
| Toque na cabeça da linha aberta | fecha-a; o lugar volta ao repouso |
| Lugar com estado no ano (perdido, em obra, por vir, não se sabe) | a marca da linha e da imagem mostram o estado e o ano (marca D18); o sobretítulo da peça diz o estado |
| Filtro ligado | fora do filtro: esbatidos (0,3) na imagem e no fim da lista («Outside your filter · N»); continuam tocáveis |
| Lugar sem receita On tap | a linha mostra › em vez de ⌄ e abre o cartão (`SelectionEventBus.Select`, o caminho de hoje) |
| About · Media · Guide | abrem a página do dono no caminho (cartão, média, Guia); o ‹ diz «Closer look»; Back volta à folha como a deixaste (linha aberta, posição da lista) |
| Save | fica na folha (aviso curto do kit) |
| Back (‹ do sistema) | um passo de cada vez: página → folha com a linha aberta → linha fechada → parede (a moldura sai) |
| ✕ | fecha tudo; o lugar volta ao repouso |
| Câmara perde a parede com a folha aberta | a imagem é parada: a folha continua a servir; a moldura esconde-se; ao fechar volta a regra «Lost» do On tap |
| Reduce Motion | a folha e a linha abrem sem movimento (presets do kit; Lab: fade 0,2 s) |
| Leitor de ecrã | a lista é a ordem de leitura; cada marca da imagem é um botão com o nome; as mesmas ações |
| Text L | a lupa do Lab cresce (160 → 200 pt); a folha e a peça seguem `LookText` |
| Tablet | folha lateral (`TsSheet` Side); a parede e o lugar escolhido ficam à vista |
| Guia abre uma zona (`w:@x,y,w,h`) | a mesma folha, sem toque |
| Alvo de cada marca na imagem | ≥ o token do toque (44 pt, D16d); mais perto = cluster «2» que amplia; o nome conta como área de toque |

**O que muda**
- **Kit:** `TsSheet` (Half/Full; Side no tablet), `WallLoupeView` (a lupa, também do mapa da pesquisa), `TsPointLayer` + a marca D18, `TsList`/`TsListRow` (linha que abre), `TsPlaceFloat` (Panel), `TsShowFrame`. Sem câmara extra, sem render texture ao vivo.
- **Código:** toque ambíguo (`OnTapRule.Hit` ligado ao runtime, caso 2+; hoje só testes, o toque real é uGUI `MarkerSelectable`); subscritor de `SelectionEventBus.SelectCluster` (hoje ninguém o ouve: o toque no +N está morto); o recorte do fotograma; a projeção dos lugares na imagem (posições do `PlaceWorldGroup`); o `OnTapView` enche o `TsPlaceFloat` numa linha da folha; o lugar entra em Chosen pelo `PlaceWorldGroup`; moldura Show na zona. Não cria um 3.º teto de zoom (hoje `FlatWallRule.MaxZoom 6` e `ShowFrameRule` 4).
- **Editor:** nenhuma linha nova (a receita On tap do nível diz os botões). **Dados:** nenhum. **Settings:** `MotionReduce`, `LookText`. **Navegação:** a folha no caminho (`PathPage`), Back por passos.
- **Ligações:** LOD (o +N e o raio de aglomerado são dele; «Places here» do LOD passa a ser a lista do «Closer look»), On tap (a peça), contentor do mundo (posições), Guia (zona), Pesquisa (a mesma lupa).

## Ronda 7 · U-REGION-1 (L · D7; tablet 20 Jan)
A região desenhada no Unity (hoje só o Lab a desenha).
**Print:** `study/v4/img/mq_regions.jpg` · RECOMENDADO · repouso Quiet · escolhido Soft glow · destaque Spotlight. **Ver aqui:** em repouso a região não se vê; o realce é do lugar com região (sem moldura extra).
- **DECIDIDO** D7 · 29 Dez 23h: regiões Quiet em repouso · Soft glow no escolhido · Spotlight no destaque.
- **Marcador** = o ponto tocável (sempre ≥ o token do toque). **Região** = a forma do lugar no painel (`WallShape`), sem toque próprio em repouso. Presença por lugar: ponto / região / ambos (o Lab já faz; no Unity entra com a 1.ª região desenhada; LivingRoom 0/26 com região, Panorama 36/36). Toque na região → mesma porta `OnTapHost.Tap` (`OnTapRule` já escolhe «ponto mais perto, senão região menor»; falta o `TapCandidate` em runtime).
- Código: `WorldRegionView` na camada Surface; presença ponto/região/ambos; toque na região ligado.
- **Vida da parede** (`wall-life/_wall-life.md` ronda 6): a U-WL-STAGE não espera por esta ronda (usa `WallShape` + `RegionMaskRule`) e só **lê** `regions[].role`; os papéis escreve-os esta ronda. O aspeto do Spotlight é daqui; a R6 só junta o efeito na imagem da parede.

## Ronda 8 · U-MARK-CLOSE (S · depois de todas)
Skill `domain-review`: merge no plano, arquivo dos docs de trabalho (`study/`), `_todo.md`, apagar a informação do domínio das fontes velhas.

## Apêndice A · Inventário (v6, revisto pela auditoria `study/audit_v6.md`)
Nas linhas abaixo, «§8 D…», «§10 D…», «§12» e «rec.» apontam para a decisão com esse id, que agora vive na sua ronda (todas DECIDIDAS a 30 Dez 02h30); «§7 ronda N» = a Ronda N deste doc.

### A.1 Por fonte (v6, 30 Dez · cada fonte lida inteira) · estado: CONSTRUÍDO · DECIDIDO · CONFLITO (com a regra de hoje) · ABERTO · MORTO (sem chamador)
Regra de hoje = §10 (D1-D17) + a regra do aspeto de 29 Dez (aspeto só no kit, sem linhas de aspeto por parede). Nenhum dos 10 docs antigos se diz substituído; todos descrevem aspeto por parede. Caminhos de código nos docs são da estrutura antiga (`Assets/Framework/Runtime/UI/World/Markers/…`); hoje: `Framework/Wall/Runtime/Markers/World/`, `Wall/Runtime/Rules/`, `PoiEditor/Editor/MarkerConfig/`.

**A · Docs antigos (`proj_guides/`)**
| Fonte | O que diz / decide / constrói | Estado |
|---|---|---|
| `_1.2_Marker_Positioning` §2-3 | uma posição `POIData.position` (nula → origem); `position_verified` só no Editor; `POIPositionResolver.TryResolvePosition` | CONSTRUÍDO (`Wall/Runtime/Rules/POIPositionResolver.cs`) |
| `_1.2` §4-6, :98 | Editor: tranca do verificado volta à última posição aceite (`_lastVerifiedPositions`); ordem Rotação → XYZ → Verificado; `CapturePositions`, `IsRigInSyncWithConfig`, Clear Rig seguro, apagar POI com confirmação; guarda de build/play contra o rig esquecido na cena | CONSTRUÍDO |
| `_1.2` §7 | saem `x_norm/y_norm`, rascunho/preciso, âncoras de calibração | DECIDIDO |
| `_2.0_Labels_And_Fonts` :23-34 | por parede `label_gap_ratio`, `label_font_size_ratio`, `label_font_key`; por nível `override_label_style` (botão «Aa») | CONSTRUÍDO; CONFLITO (aspeto por parede/nível) |
| `_2.0` :35-59, 79-85, 137-147 | `FontKeyLibrary` (chave → TMP + `uiFont` TextCore) = **também a fonte das fontes do tema do kit** (papéis `ThemeAsset.type`, atlas estáticos, `ShippedTextGlyphTests`); uma parede pode trocá-la; «Add font»; 13 chaves (7 + 6 do sistema de desenho, `LabelsAndFontsHelp.cs:18-31`); omissão `liberation_sans` | CONSTRUÍDO; a biblioteca **fica** (é do kit); sai só a fonte do marcador por parede (`label_font_key`, «Add font») = CONFLITO nessa parte |
| `_2.0` :93-103, 232-238 | espaço e letra = rácios do diâmetro do símbolo; letra = `SizeCm/100 × rácio` | CONSTRUÍDO |
| `_2.0` :3-12 | ecrã (UI Toolkit) só «amanhã» e só para o cartão; nada de marca no ecrã | DECIDIDO (velho) → D18 |
| `_2.0` :177, 336-343 | «5 níveis» no config; adiados: rostos por parede, .ttf no Editor, etiqueta por POI | CONFLITO (D17: 3 níveis) |
| `_2.0` :70-74 · `_2.2.4` :180, 237, 280 · `_2.3` :265-268 | **`effect_defaults.preview`** = o único interruptor de 3 entradas do Editor («Add effects / Hierarchy / Labels demo grid» + Base marker); os testes que carregam o config de fábrica repõem-no | CONSTRUÍDO (dev); antes de `effect_defaults` sair, `preview` muda para um bloco dev próprio (o Data Kit já o tira de `markers.json`, `files.md:71`), senão as grelhas morrem |
| `_2.0` :105-120 | porque existe o override de etiqueta por nível: **acessibilidade** (o texto de um nível fica legível) | DECIDIDO (velho); quando o override sai, o substituto é `LookText` + o chão da D15 |
| `_2.2.1_Marker_Design` :25-36, 120-129 | `marker_shape` por parede (círculo, quadrado arred., hexágono, losango, estrela, nenhum); **o aro é sempre um círculo**, nunca segue a forma (também `_2.2.3:253`) | CONSTRUÍDO; forma CONFLITO (D3); aro-círculo fica (rec., U-MARK-LOOK) |
| `_2.2.1` :133-145 | «a categoria é dado livre da parede, **para sempre**; nunca um `switch` de categoria»; quantas quiser; sem lista = cor por hash | DECIDIDO (velho); com a D14 (8 cores) a 9.ª categoria **repete** o nº 1-8 com aviso no Editor e a cor por hash sai (rec.) |
| `_2.2.1` :147-152 · `_2.3` :73-77 | **símbolo próprio por POI** (`has_custom_symbol`, `custom_symbol_key`, chave PNG): o único override visual por POI | CONSTRUÍDO; D13: passa a ser uma chave `TsIcons` (rec.) |
| `_2.2.1` :42-49 | anel e selo `raycastTarget=false`; `MarkerSelectable` na **raiz** recebe o toque; o símbolo é a âncora de oclusão | CONSTRUÍDO |
| `_2.2.1` :56-60, 91-95, 172-182 | espessura do aro nos PNG; `icon_color_hex` #F2ECD3, `icon_size_ratio` 0,56; `MarkerVisualResolver` puro → `MarkerVisualState`; `SpriteKeyLibrary` para ícones, formas e traços | CONSTRUÍDO; CONFLITO (D13: vetor, PNG saem) |
| `_2.2.1` :240-244, 377-378 | adiado: `AppTheme`/`DesignTokens.cs` («cores dos marcadores são dados do domínio, não token»); a ajuda (i) dos níveis diz «tamanho pela distância = futuro» (:244) | CONFLITO direto com D3/D14 e D1 → substituído |
| `_2.2.1` :196-207 · `_2.2.4` :153-164 · `_2.3` :347-372 · `_2.1` :768-783 | **Config ao vivo em Play:** `LivePlayModeConfigPush` → despachante → 5 aplicadores (Marker, Effects, Orientation, PoiLevel, Lod/Displacement), cada um com a impressão digital das suas colunas; `LiveSyncFieldMatrixTests` = um teste por campo do Editor | CONSTRUÍDO; toda a coluna que a U-MARK-LOOK/SIZE/STATES tira ou junta muda uma impressão digital e o seu teste |
| `_2.2.1` :326-371 | tabelas com chave gerada + rótulo (`category_N`, `outline_N`, `badge_N`); `TaxonomyRowKeys.RepairKeys` | CONSTRUÍDO; fica |
| `_2.2.2_Badge_Design` :3-42 | selo = 2.º eixo; `marker_use_badge`, `badge_shape`, `badge_corner` (4 cantos, omissão top_right), `badge_size_ratio` 0,20-0,50 (0,36); tabela `badge_categories`; 4 regras de precedência (oculto → «?» → categoria → cor do estado) | CONSTRUÍDO; CONFLITO (P14: uma Condição; aspeto no kit) |
| `_2.2.2` :88-94, 205-206 | selo e símbolo usam `MarkerCircleGlyphView`; «cores do selo = dados do domínio, nunca token» | CONSTRUÍDO; CONFLITO (D14) |
| `_2.2.2` :105-109 · `_2.2.3` :147-150 | **regra 4, selo de recurso:** estado conhecido sem categoria de selo → selo na cor do estado com o ícone da categoria (teste `NoBadgeCategoryPoi_KnownStatus_FallsBackToStatusColouredBadge`) | CONSTRUÍDO; sai com a D15 (selo só ?, grua, relógio); «nunca só cor» fica pelo padrão da linha (D10) |
| `_2.2.3_Outline_Design` :37-51, 152-171 | 3 modos de cor do aro: `uniform` (#E3BD72), `same_hue` (escurece a face e esbate o ícone), `per_type` | CONSTRUÍDO; CONFLITO (D10: linha na cor da categoria) |
| `_2.2.3` :111-131, 19-24 | `outline_levels` sem limite de linhas; **`status_pct` por POI** (slider Status %, % auto-espaçadas, resolvido primeiro por `status_level_key`; `same_hue` escurece pelo %); 5 traços (solid, dash_long, dash_medium, dash_short, dotted) em PNG; `ring_size_ratio` 1,00-1,35 (1,18); giro 0-360°/s (60) | CONSTRUÍDO; CONFLITO (escala fixa D10/D11: o % sai, a condição é um dos passos; aspeto no kit) |
| `_2.2.3` :113-115 | «todos os níveis são **opacos**; um aro nunca esvai» | DECIDIDO (velho); substituído por D10/D12 (perdido e por vir meio transparentes) |
| `_2.2.3` :116-119, 147-150 · `_2.2.1` :352-354 · `_2.2.2` :59, 103 | «estado desconhecido» = selo «?» cinza + aro pontilhado cinza, por chave fixa (`unknown` no contorno, `unknown_damage` no selo; «Status unknown» escolhe as duas, `ApplyUnknownStatusDefaults`); `StatusRamp` = a paleta única da condição (6 passos) | CONSTRUÍDO; CONFLITO (D11: linha ondulada na cor); a tabela Condição única precisa de **uma** chave fixa «Não se sabe» para onde as duas apontam |
| `_2.2.4_Markers_Effects` :25-26, 71-91 | 6 efeitos (Pulse, Ripple Rings/Discs, Halo Ring/Disc, Beacon) **por nível**, empilháveis; `effects_enabled` (chamado «reduce motion», não lê o do sistema) | CONSTRUÍDO; CONFLITO (D6: por estado; Reduce Motion) |
| `_2.2.4` :125-141, 274 | matemática dos efeitos; tamanhos em diâmetros do símbolo (logo seguem um teto/chão do símbolo); limites medidos 1,17-1,83 raios | CONSTRUÍDO |
| `_2.2.4` :148-149, 170-186 · `_2.3` :86-89 · `_2.2.1` :257 | **Reveal por nível** (`reveal_delay_s`, `reveal_duration_s`, de propósito por nível; omissão 0,35 s; LivingRoom 0/0,2/0,5/0,8/1,0 s) = fade + escala da raiz 0→1; Rotate (giro do aro) por nível; `effect_defaults` com `tint_color_hex` #F2CA71 por bloco; LivingRoom: os 5 níveis em ciclo | CONSTRUÍDO; Reveal **fica** no nível e segue o Reduce Motion (§10 D17, D6); giro sai (D6); tinta e ciclos CONFLITO (D6, aspeto no kit) |
| `_2.2.4` :307-309 | halo dourado mal se vê em paredes claras; adiados: shimmer, bob, multiplicador de velocidade | ABERTO (velho) |
| `_2.3_Marker_Hierarchy` :3-6, 46-68 | níveis livres («quantos quiser»): chave, nome, prioridade, detalhes, `size_cm`, label, efeitos, rotate, reveal, `facing_mode_override`, palavras (alimentam o índice de pesquisa, :371) | CONSTRUÍDO; número livre CONFLITO (D17); colunas que ficam: §10 D17 |
| `_2.3` :240-248 | «**sem linhas de partida**: os níveis são da parede»; + Add semeia 12 cm / 0,35 s | DECIDIDO (velho); substituído por D17 (3 fixos, semeados) |
| `_2.3` :218, 342 | `ValidateHierarchyLevelSizeRange`: aviso suave 0,5-100 cm na linha | CONSTRUÍDO; a U-MARK-SIZE estende-o ao teto/chão |
| `_2.3` :32-33, 557 | **fora do âmbito:** compensar o tamanho no ecrã pela distância; «`size_cm` é o tamanho real, ponto» | DECIDIDO (velho) → substituído por D1 |
| `_2.3` :169-186, 529-551 | Reveal escreve `localScale` da **raiz**; contrato «acaba em 1 e larga»; «a escala da raiz é o único multiplicador e fica 1» | CONSTRUÍDO; restrição para o tamanho (§12) |
| `_2.3` :250-260, 297-319 | Facing por nível (o topo vira para a câmara, os outros deitados na parede): **tirá-lo foi «pesado e rejeitado»**; grelha de demonstração só pan/zoom porque `MarkerBillboard` segue `Camera.main` | CONSTRUÍDO + DECIDIDO; **fica** (§10 D17) |
| `_2.3` :496-506 · `_2.4` :21-23 | passagem visual Tier 1 da MarkerGallery por fazer; volta no aparelho por fazer | ABERTO |
| `_2.3` :388-402 | LivingRoom 30/20/15/10/7 cm, pulso + rotate em todos | CONSTRUÍDO (dados); CONFLITO (D6, D17) |
| `_2.4_Marker_LOD` :5, 182-195 | zoom da câmara AR **retirado 23 Dez** (U-AR-NOZOOM); parede plana mantém pinça 1-6× e os marcadores mantêm o tamanho no ecrã | DECIDIDO; :308, 383, 392, 448-449 ainda falam do zoom (velho) |
| `_2.4` :38-45, 495 | «expandir o cluster ao toque e a lupa local = futuro domínio seleção/zoom» | ABERTO → é a D16 (Closer look) |
| `_2.4` :448 | decisão: «zoom global do FOV em vez de uma lupa local ou de **uma textura recortada da câmara**» | DECIDIDO (velho); o zoom FOV saiu a 23 Dez → substituído pela D16 (a lupa volta) |
| `_2.4` :62-140 | pipeline cada 0,2 s; bandas 2/7 m; aglomerado 40 px; 5 respostas (Shrink & Fade escreve escala + alfa da **raiz**, chão 0,4) | CONSTRUÍDO (domínio LOD) |
| `_2.4` :147-174, 195 · `_2.5` :119 | clusters Pie/Dominante/Contagem «+N» (o doc diz «cores fixas»; o código faz uma rampa de um só tom da cor dominante, `MarkerClusterView.cs:214-240`); tamanho em metros = **maior símbolo dos membros** × 1,2, **≥ 44 px** medido em teste, sem chão em runtime; sempre virados à câmara; o raycast segue o estado final do fade; parede plana: a lente segue o zoom e os marcadores guardam o tamanho no ecrã; linha guia = cor da categoria × opacidade | CONSTRUÍDO; CONFLITO (aspeto no kit; 44 sem chão); a U-MARK-SIZE leva o cluster e a lente da parede plana; a linha guia lê o token da D14 |
| `_2.5_Marker_Displacement` :3-36 | afasta sobreposições depois do LOD; fora do âmbito: toque/lupa, pesquisa | CONSTRUÍDO |
| `_2.5` :27, 293-297 | limiar fixo 40 px cego ao tamanho; proposta: limiar por par a partir das pegadas projetadas | ABERTO (velho; muda com o teto/chão da D1) |
| `_2.5` :59-60, 81-87, 109-122 | Marker/Both movem a **posição da raiz**; Label only compensa o roll e `lossyScale`; linhas guia (reta/tracejada/cotovelo) na cor da categoria × opacidade | CONSTRUÍDO |
| `_2.1_Marker_Orientation` §2, §4 | duas perguntas independentes: «para cima» (`world_up` · `screen_up`, + `up_reference`) e Facing (`wall_fixed` · `yaw_only` · `always_facing_camera`, `facing_basis`); omissões: Facing **always_facing_camera**, base `view_plane`, «para cima» `world_up` (escolha dele); a LivingRoom usa **yaw_only** (:20); pitch 80° fixo; suavização 0,12 s fixa | CONSTRUÍDO |
| `_2.1` §4.5 | cortados de propósito: `roll_snap_mode`, pitch exposto, suavização exposta, `badge_corner_mode` (o selo segue a raiz) | DECIDIDO; não voltam |
| `_2.1` §4.3, §6.3-6.4 | Facing por nível; Label e Badge com «para cima» próprio (`MarkerChildOrientation`, só roda Z); clusters sempre à câmara | CONSTRUÍDO |
| `_2.1` §4.4, §10 | `update_mode` every_frame (omissão); escrita só em `LateUpdate`; o deslocamento da etiqueta compensa o roll da raiz | CONSTRUÍDO |
| `_2.1` §8, §9, §13.5 | Editor 2.5 Orientation (4 sub-secções), Facing X/Y/Z por POI com tranca; pré-visualização em Scene; tudo ao vivo em Play | CONSTRUÍDO |
| `_2.1` §12, :686-688, :694-696, :811 | fora: tamanho pela distância (→ LOD), gestor central, override por POI; **sem Layout Group nem Content Size Fitter no prefab** (conteúdo fixo); **nunca renomear `MarkerBillboard`** (o prefab guarda o GUID `862249da…`); referência WCAG 2.5.5 «44 px» | DECIDIDO; o «sem Layout Group» e o GUID valem em todas as U-MARK |
| `_2.1` §13.4 | teste no aparelho (rodar para paisagem) | ABERTO |
| `_6.0_Unity_Plan_Inputs/data.md` §5 :461-467, 484 · `_6.3_M1_Data_Kit/files.md` §2 :60-74 · `schemas/markers.schema.json` | plano de dados: `markers.json` = «**todo o aspeto** e comportamento dos marcadores»; move as chaves de aspeto «como estão» e planeia `tag_looks`, `condition_scale`, `effect picks` novos; `PlaceData.also[]` (até 2 categorias extra) | CONFLITO (D3/D6) → a U-MARK-DOCS marca-o substituído; a migração v4→v6 atualiza os três; `also[]` no marcador = ABERTO (uma cor ou várias?) |
| `_2.2.4` :194 vs `_2.0` :181 · `_2.5` :55-56 | «o config nunca se edita à mão» vs «edição de texto do `config.json` em passo»; label_only esconde a etiqueta de menor prioridade no teto (`ResolveLabelsToHide`) | a migração usa um só método: pelo Save do Editor + ida e volta JSON (rec.); o segundo fica (LOD) |

**B · Código Unity (`Framework/`)**
| Fonte | O que faz | Estado |
|---|---|---|
| `Wall/.../World/POI_Marker.prefab` | raiz (0,30 × 0,15 m) = Canvas uGUI no mundo + `POIAnchor`, `MarkerView`, `MarkerBillboard`, `MarkerRevealEffect`, `CanvasGroup`, `MarkerSelectable`, `LineRenderer` + `MarkerLeaderLine`; filhos Label (0,25 × 0,06 m, +`MarkerChildOrientation`), Symbol, Ring, Badge (+`MarkerChildOrientation`); efeitos e Halo/Ripple/Icon criados em runtime; **o texto do Label e o fundo do Symbol recebem o toque** (`m_RaycastTarget: 1`, :388, :635): a área de toque = símbolo + nome | CONSTRUÍDO = **o contentor exterior** (vira; não dimensiona) |
| `POI_Cluster.prefab` · `MarkerClusterView` · `MarkerClusterSelectable` | disco +N (pie/dominante/contagem), diâmetro = maior membro × rácio; toque → `SelectionEventBus.SelectCluster` | CONSTRUÍDO; toque MORTO (ninguém subscreve) |
| `MarkerView.cs` | `Initialise`, `ApplyVisuals` (símbolo = `SizeCm/100` m, :181; letra = `SizeCm/100 × rácio`, :188), efeitos, deslocamentos, `Face/StandOn/StackOn/SinkUnder`, `SetDensityFactor` → escala da raiz; escolhido força alfa 1 e escala 1 por cima do esconder/encolher do LOD (:734-735); toca até alfa > 0,001 (:659, 736); `CategoryIcon` (PNG) também lido pelo On tap; comentário «prefab sem efeitos não anima» é falso | CONSTRUÍDO; `LabelWords`, `HasLabelOffset`, `LabelRect`, `LabelTextEnabled` sem chamador fora dos testes |
| `MarkerBillboard.cs` · `MarkerChildOrientation.cs` · `Rules/MarkerOrientationResolver.cs` | virar a raiz em `LateUpdate` (3 modos + por nível), filhos por nome «Label»/«Badge» | CONSTRUÍDO (só mundo) |
| `MarkerLayout.cs` | rácios aro 1,18 · selo 0,36 em (0,7, 0,7) · espaço 0,075; `ScreenPixelsToWorld` | CONSTRUÍDO; rácios repetidos 4× (prefab, `MarkerVisualSettings`, `MarkerView.GetVisualRadiusWorld`) |
| `MarkerRingView.cs` · `MarkerCircleGlyphView.cs` · `MarkerCircleSpriteFactory.cs` | aro por PNG (5 chaves) + giro; chaves próprias (ex. `line_wavy`) passam à biblioteca de ícones (`MarkerRingView.cs:17-22`, `NormalizeLineStyle`): o único gancho hoje para a linha ondulada da D11; forma + ícone; sprites gerados | CONSTRUÍDO; chaves do traço repetidas em `MarkerVisualsParser` e `RingMarkRule`; os ganchos PNG saem com a D13 |
| `Marker{Pulse,Ripple,Halo,Reveal}Effect.cs` · `MarkerEffect.cs` | efeitos; tinta #F2CA71 repetida em `EffectDefaults` | CONSTRUÍDO; CONFLITO (D6) |
| `MarkerLeaderLine.cs` | linha guia do deslocado | CONSTRUÍDO |
| `LODController.cs` | bandas, aglomerado, respostas, clusters, displacement | CONSTRUÍDO (LOD); `GetNeighborCount` (:230) MORTO (sem chamador, nem testes) |
| `MarkerVisualSettings.cs` · `WallMarkerStyle.cs` · `WallSymbolLibraries.cs` | aspeto da parede a partir de `markers.json`; paletas; bibliotecas Addressables por parede | CONSTRUÍDO; CONFLITO (D3) |
| `Rules/MarkerVisualResolver` · `StatusRamp` · `MarkerHierarchyResolver` · `CategoryPalette` · `BadgeCategoryPalette` · `MarkerVisualsParser` | estado visual puro; rampa da condição; níveis (omissão 12 cm; prioridade ≤ 0 = posição na tabela, :189-210, como no Lab); cor por hash; **`CategoryPalette.KnownIcons`** (:16-26): mapa fixo categoria → ícone, 8 entradas (maritime → anchor, landscape → leaf) | CONSTRUÍDO; `KnownIcons` CONFLITO (`_2.2.1:133`, D13) → sai na U-MARK-LOOK; `ParseShape`, `ParseOutlineMode`, `StatusRamp.ActiveLevels` só testes |
| `Data/WallConfigData.cs:25` · `MarkerVisualSettings.cs:82-84` · `MarkerVisualResolver.cs:73, 92` | omissão do código **`marker_outline_mode = "none"`** (chave em falta = sem aro); o aro precisa também de `outline_levels`; o selo «?» aparece sempre que há `outline_levels`, **mesmo com `marker_use_badge` desligado** (contra `_2.2.2:100`) | CONSTRUÍDO; tirar a chave apaga todos os aros → a U-MARK-LOOK põe o aro sempre ligado (com teste) antes |
| `Rules/SelectionAlphaRule.cs` · `Selection/SelectionHighlightController.cs:71` | **esbatido já construído:** seleção esbate os outros a 0,3, filtro sem par esbate | CONSTRUÍDO = base do «filtro = esbatido» e do «escolhido» da D6 (U-MARK-STATES) |
| `Find/Runtime/Screen/Minimap/MinimapView.cs:126-129` · `OnTap/.../OnTapView.cs:137` | outros leitores do aspeto do marcador: o minimapa lê `CategoryPalette` (cor por hash + PNG); a sobrelinha do On tap usa `MarkerView.CategoryIcon` (PNG) | CONSTRUÍDO; a U-MARK-LOOK muda os dois (D13/D14) |
| valores de aspeto escritos mais de uma vez (além do §2.2) | sementes do selo #22C55E/#F97316/#991B1B/#71717A (4.º conjunto de cores, vermelho-verde, `DefaultBadgeCategories.cs:32-56`); rampa de 6 passos (`StatusRamp.cs:32, 41-48`); cinza do desconhecido **#8C8F94** (`MarkerVisualResolver.cs:60`, não #71717A); same-hue 0,62/0,72/0,09/0,28; cinza do selo 0,70 e #B3B3B3 no Editor; hash S0,38/V0,55; disco e rácios do cluster 0,58/0,5/0,32/0,14; margem do efeito ×1,35; largura do nome 0,42 m; corte do nome aos 29 caracteres (`MarkerView.cs:248, 322, 622`); #E3BD72 também em `WallMarkerStyle.cs:154` e `MarkerDesign.cs:244`; #F2CA71 6×; rácios 6× | ERRO (escritos mais de uma vez) → U-MARK-LOOK |
| `Rules/ClusterGrouping` · `MarkerOverlapResolver` | union-find duplicado (`<` vs `<=`) | CONSTRUÍDO; duplicação |
| `Rules/World/WorldSizeRule.cs` | `Frac`, `PxForCm` (cm a d m → px com limites da classe) supõe um **FOV horizontal de 64°** (:16; a câmara AR dá o vertical); `MinMarkerPx = 44` (**px**, não pt); `DpPerCm` = **constante** 160/2,54 (:37), não o dpi do ecrã (esse é `AppShell/Runtime/Format/AppFormatHost.cs:23` `DpiNow`) | CONSTRUÍDO; para marcadores só testes |
| `Records/WorldRecords.cs:83-84` (`WorldClasses.Marker`) | Up, mín. 44 px, esconde sob controlos | DECIDIDO; no runtime lidos só o `lift_cm` e a ordem do `PriorityLadder.Steps` (`Rules/World/PriorityLadder.cs:14`); Up/mín./esconder MORTOS |
| `Rules/World/WorldDepth` · `Panel/World/WorldLayers` · `WorldStackRule` | 5 cm à frente, `MarkRank 1` | CONSTRUÍDO |
| `Rules/OnTap/OnTapRule.cs` · `OnTapRecords.TapCandidate` | `Hit` (ponto mais perto em meio toque, senão região menor); `PlacementOf` Docked/Anchored | só testes; o toque real é uGUI `MarkerSelectable` |
| `OnTap/World/OnTapHost.cs` · `Panel/World/PlaceWorldGroup.cs` | `Tap` → `Open(PanelAsk)`; o painel pode ir à doca (`PlaceSeen.Dock`) | CONSTRUÍDO |
| `Session/WallSession.cs` | `SpawnPlace` (instancia sob `MarkerSpawnRoot`), `ConfigureBillboard`, `ReconcileMarkers`; `InitialiseMarker` usado só pelo código dev (`Wall/Dev/WallDemoHost.cs:79, 81, 83`: demo field, deslocamento, pesquisa) | CONSTRUÍDO; `InitialiseMarker` CONSTRUÍDO (dev) |
| `WallTime/.../PlacePresenceRule.cs` · `Data/TimeMarkersSettings.cs` | alfa/ghost/hollow/ano no marcador; `LifeWait` | `LifeWait` CONSTRUÍDO (`WallTimeHost.cs:148`); `At` e `Alpha` só testes; a linha do Editor sem leitor |
| `Services/.../Messages/TsRingMark.cs` + `RingMarkRule.cs` | aro UI Toolkit (5 traços, Painter2D) no cartão (Status, Collect, Compare Points) | CONSTRUÍDO (kit L3) |
| `Services/.../Page/TsPointMarker.cs` | disco numerado, escolhido, brilho, modo caminho; **a cor vem do número** (`SurfaceRule.Category(número)`, :46; `SurfaceRule.cs:55` roda os tokens), não da categoria do lugar; usado por `TsPointLayer`/`TsPointList`, média, onboarding | CONSTRUÍDO (kit); para a D18 precisa de uma entrada de categoria separada do número |
| `Services/Runtime/Ui/Shared/UIAccessibility.cs:57-60` | `MinTapTarget = 44`: **decisão gravada no código** (U-CL K9a, C1-5, AT-191, «regra de acessibilidade, não aspeto: nenhum token a move»); usado por `TsButton:52`, `TsChip:23`, `TsProgress:120`, `ShowFrameRule:23`, `AvatarBadgeRule:20`; o token `--ts-touch-target` 48 está em `Theme.default.asset:370` (chamada 15 B1) | CONSTRUÍDO; dois donos para o mesmo número (D16d) |
| `Wall/Dev/*Gallery*`, `*PreviewSpawner*`, `DemoField*`, `DisplacementDemo*` | galerias e grelhas de demonstração (só Editor) | CONSTRUÍDO (dev) |
| Testes | 26 EditMode + 25 PlayMode em `Wall/Tests`, + `WallTimePresenceTests`, `MarkerDesignAuthoringTests` | CONSTRUÍDO |

**C · Linhas do POI Editor (Unity) · `PoiEditor/Editor/MarkerConfig/`**
| Fonte | Linha · colunas → `markers.json ›` | Estado |
|---|---|---|
| `MarkerDesign.cs:46-63` (part `cat:table`, nó 2.1) | Background shape · Icon color · Icon size · biblioteca de ícones → `marker_shape`, `icon_color_hex`, `icon_size_ratio` | CONSTRUÍDO; sem linha no índice; CONFLITO (aspeto) |
| `MarkerDesign.cs:74-102` + `Kit/DefaultCategoryStyles.cs` | Categorias: rótulo, notas, Symbol (PNG), Color (hex), Line symbol, palavras; nomes por língua; sementes 6 (#D97706…) → `category_styles` | CONSTRUÍDO; CONFLITO (D13/D14) |
| `GlobalScene.cs:83-323` (`g:6`, nó 2.2) | Níveis: nome, prioridade (≥ 1), detalhes, cm, label, Aa, Ripple/Halo/Pulse, Spin, Reveal, Facing, palavras; + Add (12 cm); grelha de teste → `hierarchy_levels` | CONSTRUÍDO; CONFLITO (D6, D17) |
| `LabelsAndFonts.cs` (`g:0`, nó 2.3) | espaço, tamanho, fonte, Add font, override por nível → `label_*` | CONSTRUÍDO; CONFLITO (aspeto) |
| `MarkerDesign.cs:145-199` + `DefaultBadgeCategories.cs` (`cond:table`, 2.4) | Badge: ligar, forma, canto, tamanho, tabela (4: intact, partial_damage, destroyed, unknown_damage) | CONSTRUÍDO; CONFLITO (P14) |
| `MarkerDesign.cs:223-414` + `DefaultOutlineLevels.cs` (`cond:table`, 2.4) | Outline: modo de cor, cor, tamanho do aro, giro, tabela (4: intact solid · partial_damage dash_long · destroyed dash_short · unknown dotted) | CONSTRUÍDO; CONFLITO (P14, D10, D11) |
| `PoiEditor/Editor/Places/POIEditorToolWindow.SpecificMarker.cs:372-522` | linhas do marcador **por lugar**: Hierarchy Level, Use Custom Symbol (o seletor escreve um PNG na biblioteca da parede, :385-421), Badge category, Has status, Status level, Status %, Status unknown; linha só de leitura «Effects: …» (`_2.2.4:227`) | CONSTRUÍDO; CONFLITO (P14, D13, D17) |
| `MarkerDesign.cs:435-442` (`RecomputeLevelPercentSpacing`) | volta a espaçar as % das sementes a cada + / apagar | CONSTRUÍDO; sai com o % (D10) |
| `Effects.cs` + `EffectsTest.cs` + `EffectUsageSummary.cs` (`mk:looks`, 2.4) | Enable effects + 6 blocos (período, amplitude, alfas, tinta), «Used by» → `effect_defaults` | CONSTRUÍDO; CONFLITO (D6) |
| `WallTime/Editor/MarkerTimeRow.cs` (`mk:time`, 2.4) | Before built Hide/Ghost/Always · Gone Hollow/Faded · ano Short/Full/On focus → `time_markers` | CONSTRUÍDO (Editor); sem leitor |
| `Wall/Editor/WorldRows.cs:525, 532, 659-660, 711-762` (1.2.8 Marker; `wc:labels`, `wc:markers`) | células **editáveis** da classe Marker: Turn Up/Face/Cap, **At least (px) 44** / At most, Under an open control, In front (cm); o resumo 2.3/2.4 diz «Planned W5» | CONSTRUÍDO (Editor); só `lift_cm` lido em runtime; teto/chão em px aqui e em cm na 2.2 = dois donos (§10 D1) |
| `Orientation.cs` (`g:2`, 2.5) | Vertical Alignment, Facing, Update Cost, Test → `orientation_settings` | CONSTRUÍDO |
| `LodZoom.cs` + `LodEditorRules.cs` (`g:7`, 2.5) | LOD (sem secção Zoom, apesar do nome) → `lod_settings`, `demo_field` | CONSTRUÍDO |
| `Displacement.cs` (`g:9`, 2.5) | deslocamento + linhas guia → `displacement_settings` | CONSTRUÍDO |
| `SearchFilter.cs` (`g:10`) | facetas Categoria/Badge/Status/Nível → `select_filter_search` | CONSTRUÍDO (domínio Pesquisa) |
| `*Help.cs`, `DemoGridExclusivity.cs` | ajudas (i) e uma grelha de cada vez | CONSTRUÍDO |
| `EDITOR_INDEX.md` 2.1-2.5, 1.2.8 | índice: 2.2 Hub/Landmark/Detail + camadas + receita On tap + «+ Add a level · Remove» (o Unity não tem; a D17 tira o + / −); 2.3 Shown/chip/halo/posição (o Unity só tem espaço/tamanho/fonte); 2.4 `default_label_look` (não existe), «Through time lido por `PlacePresenceRule`» (não é), «Symbols (sprites do aro)» (sai com a D13), «Marker looks» + picks de omissão (contra a D3), «Classic is named Pin (P16)» (nota de renome velha); sem linhas para aro/selo/forma; o índice já não tem `g:8` | CONFLITO → U-MARK-DOCS |

**D · Páginas de marcadores do Lab (`lab_src/src/`)**
| Fonte | O que mostra / decide | Estado |
|---|---|---|
| `world/places.js:21-60, 128-133, 203-211` | 6 categorias `category_1..6` (cor **hex livre**, `world-rows.js:97`, ícone UI); sem categoria = `CAT_NONE` branco + «?» (o Unity usa cor por hash); `also` (até 2 extra); traços full/dashed/short/dotted/broken; cores = `--ts-status-0..5`; **uma** escala de 5 (intact, altered = tracejado, damaged, ruin = pontilhado, lost = partido esbatido), cada passo com o seu selo-glifo num disco de estado («nunca só cor», chamada 75 a); `placeFate`; `placeRow` = símbolo da categoria na linha da lista (outra marca de ecrã) | Lab; CONFLITO com as 2 tabelas do Unity e com D10/D11 (sem «altered», sem ondulada), D14 (hex livre), D15 (selo por passo) |
| `world/places.js:85-93` | níveis Hub/Landmark/Detail (camadas ponto/região/label, aspetos, receita On tap, reveal); prioridade 0 = posição (como o runtime Unity; só o Editor do Unity obriga ≥ 1) | Lab; colunas CONFLITO (D17) |
| `world/world.js:25-105, 76-81, 85-100, 109-188` · `visit-time.js:18` | presença ponto/região/ambos; **o Lab desenha regiões** (draw-on, respirar, cometa, varrimento, foco); esbatidos (foco 0,55, filtro 0,3, tour 0,55); lugar preparado em profundidade alfa 0,5 e tamanho 0,75; ponto × 0,75 quando «ambos»; reveal 0,4 s + atraso do nível, regiões 0,25 s em escada; alfa do tempo; interesse ×1,3/×0,8 | Lab; alimenta D7 / U-REGION-1 |
| `world/world.js:201-281` · `on-tap-compose.js:119-123, 146-158, 420-422` · `on-tap.js:203-204` | `drawWallPoint` (forma, anel = linha da condição em tinta dourada da parede :231-236, selo, efeitos, perdido, escolhido); etiquetas placa/chip/halo; **marcador com o On tap aberto:** Show / Small dot (14 pt num anel de 24) / Hide e `focus` por receita (ring/pulse/spotlight/none) | Lab; CONFLITO D6 (escolhido = face cheia + 1 ondulação) e D9/D10 (dourado = só resultado) |
| `world/world.js:297-326, 403, 407, 424, 452-467` | classe Marker (up, ≥ 44 px, esconde); o token do toque do Lab é **48 px** (`core/theme.js:30`, chamada 15 B1); 44 só como recurso (`world.js:403, 424`), `WORLD_DEF.marker.min` e o par da lupa; `worldHit` lê o 48 (raio 24 px): ponto em meio alvo, senão região menor; alfa < 0,5 não toca; arrasto ≥ 10 px não é toque | DECIDIDO no Lab; «alfa < 0,5 não toca» CONFLITO com o Unity (toca até 0,001) e com o §12 (filtro esbatido 0,3 continua tocável) → rec. §10 |
| `core/effects.js:198-224, 292-301` | biblioteca de aspetos editável por parede, escolhida por nível/lugar/forma: ponto (Glass chip, Pin dot, Medallion com halo, Tile, Tile disc), 9 de região, 6 efeitos mk_* (`mk_pin` em ciclo em repouso); omissão pt_glass/rg_soft/mk_pin; política **no máximo 3 ciclos à vista**, a guarda de frames desce os efeitos a calmo e depois a parado | Lab; CONFLITO D3/D6; o teto de 3 ciclos entra na D6 (§10) |
| `world/markers.js` | marcadores da Ribeira, Pin/Found, esconder sob controlo, teste do arrasto | Lab |
| `world/time-wall.js:7-8, 23-81` · `world.js:215-218` | `timeMarkers` hide/hollow/short; ghost 0,3, faded 0,45; anéis e selos de condição ficam em todas as datas (chamada 184 b); pop 0,45 s; o lugar contado nunca se esconde; no Fun sem etiqueta de ano perdido; perdido = contorno oco tracejado a tinta com símbolo fraco; linha `mk:time`; «Lost in» 3.3.1 | espelha o Unity (ordem das linhas e o traço «-»/«–» diferem); DECIDIDO no Lab; conferir com D10/D12 na U-MARK-STATES |
| `world/place-numbers.js:10` · `world/labels.js` · `pointing.js:32-38, 62` · `markers.js:42` | números (off), interesse `mk:rank` (`TOPIC_RANK`); deslocamento com os nomes do Unity; ponteiros de borda (ponto da categoria, por nível, no máx. 2 = MK-8); `D.wall.markers.world` (2.4 In the world); marcadores DOM são botões com aria-label | Lab; `mk:rank` sem Unity |
| `editor/world-rows.js:17-145, 390` · `places.js:128-133` | `cat:table` (sem palavras nem notas), `cond:table` (Nome, Traço 1-5, Selo, Cor), `lv:looks` (+ Add a level / Remove, chamada 153 e), `mk:looks`, `pl:look` (3.3.3: aspeto **por lugar e por forma**: Shows as, Point look, Region look, On tap), `wc:*` | DECIDIDO no Lab; CONFLITO com as colunas do Unity, D3 (aspeto por lugar) e D17 (+ / −) |
| `editor/global-tab.js`, `editor/tree.js:46, 49, 99, 102, 126-130` · `world.js:289` | secções `g:0..g:10` vazias como no Unity + `g:8` Zoom (só no `tree.js:130`; o índice já não o tem); `ap:world` ainda arquivado em **1.2.11** (o índice diz 1.2.8) | CONFLITO (Zoom sai; 1.2.11 → 1.2.8) |
| `world/city-screen.js:97-99` | legenda da cidade a partir da escala de condição | Lab só (→ Map key, D8) |
| `world/wall-loupe.js:1-22, 44, 78` · `world/loupe-plan.js:1-15` (`LOUPE_RULES`) · `world/find.js:316-323` (1.3.7 The map) | **lupa construída no Lab** (mapa da pesquisa): quadrado de 160 pt (200 em Text L) 28 pt acima da faixa da parede, segue o dedo; escala 84 pt/m **ou a que deixa cada par de lugares a ≥ 44 pt** (arredondada a 10 pt/m), no máx. 8× a faixa, passos 3/5,3/8×, pinça; lugares a < 44 pt = um cluster «2» que amplia ao toque; folga de toque 6 pt (arrastar move a lupa); nomes nas margens com linha curta; tocar escolhe → o campo fecha e abre o On tap (cartão resumo, na doca se o lugar está fora do ecrã); leitor de ecrã (faixa ajustável por secção, lugares = botões), Fun (lupa redonda), Text L, Reduce Motion (fade 0,2 s); marca própria `fdl-disc`; Unity PROPOSTO: `WallLoupeView` (UI Toolkit, `uvRect` da textura da parede), `WallGeometry` + `WallLoupeRules` puros | Lab CONSTRUÍDO (chamadas 143 k, 145 B4); antepassado da D16 (§11-§12) e cliente da D18 |

**Achados do inventário v6 (revistos pela auditoria de 30 Dez, `study/audit_v6.md`; entram nas rondas, §7):** (1) o contentor exterior **existe** e vira (raiz `POI_Marker` + `MarkerBillboard`), mas **não dimensiona**: a escala da raiz é do Reveal e do LOD; o diâmetro `SizeCm/100` é lido **uma vez** em `ApplyVisuals` por 7 leitores (rects do aro/selo/nome em `MarkerLayout.Apply`, letra do nome, camadas dos efeitos, diâmetro do cluster, raio de sobreposição/painel `GetVisualRadiusWorld` + `WallPanelView.cs:634`, e os tamanhos fixos da raiz 0,30 × 0,15 m e do nome 0,25 × 0,06 m), sem Layout Groups; `PxForCm` supõe FOV horizontal 64° e ignora a lente da parede plana e o escorço dos marcadores deitados na parede. (2) O toque tem **4 números e 2 donos**: `UIAccessibility.MinTapTarget` 44 (decisão U-CL K9a «nenhum token a move», 5 utilizadores), token 48 (chamada 15 B1), `MinMarkerPx` 44 **px**, `DpPerCm` constante (não é o dpi; o dpi é `AppFormatHost.DpiNow`); a área de toque do marcador inclui o nome. (3) Os 10 docs antigos e o plano de dados (`data.md` §5, `files.md` §2, `markers.schema.json`) continuam a dizer «aspeto por parede», «cor = dados do domínio», «sem compensar tamanho» → marcados «substituído» na U-MARK-DOCS. (4) Duplicações: rácios 6×, traços 3×, #F2CA71 6×, #E3BD72 3×, 4 conjuntos de cores de categoria/estado, union-find 2×, fade 2×; `CategoryPalette.KnownIcons` fixa categorias. (5) Mortos: `PlacePresenceRule.At/Alpha`, `OnTapRule.Hit`, Up/mín./esconder da classe Marker, `ParseShape/ParseOutlineMode`, `GetNeighborCount`, `SelectCluster` sem ouvinte (`InitialiseMarker` e `LifeWait` estão vivos). (6) Tirar `marker_outline_mode` apaga os aros (omissão `"none"`); tirar `effect_defaults` mata as 3 grelhas de demonstração (`preview`). (7) Cada coluna que muda passa pelos aplicadores Live Play Mode e pelo `LiveSyncFieldMatrixTests`. (8) O Lab já tem a lupa (`wall-loupe.js`) com a regra do par a 44 pt e o cluster «2»: a D16 parte dela.

### A.2 Por tema (v5, mantido)
| Tema | Estado | Onde |
|---|---|---|
| 6 categorias (rótulo por língua, cor, símbolo, «Line symbol», palavras) | CONSTRUÍDO | Editor 2.1 `cat:table` (`MarkerDesign.cs`), `markers.json › category_styles`, seeds `Kit/DefaultCategoryStyles.cs`; DC-311/317 |
| Contorno = categoria; ponto de cor da categoria nos nomes Playful | DECIDIDO | c3cd5ba22; WM-09, WM-11 (Dev ✅) |
| Estados = **dois eixos independentes**: aro (condição, 5 traços, cor Uniform/SameHue/PerType, ratio 1.18, giro 60°/s) e selo (tabela `badge_categories`, canto, ratio 0.36, desligado por omissão, **exceto o «?»**, que aparece sempre que há `outline_levels` (`MarkerVisualResolver.cs:73, 92`); sem a chave `marker_outline_mode` não há aro (omissão `"none"`)) | CONSTRUÍDO | Editor 2.4 Badge + Outline; `MarkerRingView`, `StatusRamp`, `DefaultOutlineLevels.cs`, `DefaultBadgeCategories.cs`; `_2.2.2`, `_2.2.3` |
| Condição = **uma só escala** (alimenta aro, selo, Status do cartão, Compare Points, mapa da cidade); Badge + Outline do Unity viram as linhas Condition | DECIDIDO, por construir | EDITOR_INDEX 2.4 `cond:table` (P14) |
| Estado nunca só por cor (traço do aro + glifo) | DECIDIDO | `_4.1.8:27-29` |
| Níveis: tabela com Nome, Prioridade, **Size (cm)**, Show label, Aa, Ripple/Halo/Pulse, Spin ring, Reveal, Facing, Keywords | CONSTRUÍDO | Editor 2.2 `g:6` (`GlobalScene.cs`), `HierarchyLevelEntry` |
| Tamanhos: LivingRoom 30/20/15/10/7 cm (5 níveis), Panorama 9/7/6/5/4; omissão 12 cm | CONSTRUÍDO (dados) | `Apps/*/Data/markers.json › hierarchy_levels` |
| Tamanho = cm por nível (casa 2.2) + mínimo 44 px na classe Marker | DECIDIDO, por ligar (W5) | WM-10, WC plano dec. 7; `WorldClasses.Marker` (Min 44 px, Max vazio); `WorldSizeRule.PxForCm` já existe, ninguém chama |
| 3 níveis Hub/Landmark/Detail (Lab, índice) vs 5 no Unity | CONFLITO → ABERTO §8 D2 | EDITOR_INDEX 2.2; LOD Q5 (`importance`) |
| Efeitos escolhidos por nível (Ripple/Halo/Pulse/Beacon) | CONSTRUÍDO; CONFLITO com «efeitos por estado» (v1 D11, v2) → §8 D6 | 2.2; `MarkerEffect*` |
| Tempo no marcador: Before built Hide/Ghost/Always · Gone Hollow/Faded · ano | CONSTRUÍDO + linha Editor DECIDIDA; **não ligado** (`PlacePresenceRule.At` sem chamador) | 2.4 Through time `MarkerTimeRow.cs`; `TimeMarkersSettings`; `PlacePresenceRule` |
| Marcadores 5 cm à frente; camada Markers; ordem só no `WorldStackRule`; sob peça afundam | CONSTRUÍDO | U-WC2-MARK, U-WC2-DEPTH, U-WORLD-LAYERS-1, U-MD11 |
| Escada painel › Azu › marcadores › etiquetas; cedem sob painel | CONSTRUÍDO | WP-48, WP-137 `WallPanelView.GiveWay` |
| Classe Marker: vira «Up», ≥ 44 px, esconde sob controlos | DECIDIDO, por ligar (W5) | `WorldRecords.cs`, 1.2.8 (`WorldRows.cs` diz «Planned W5») |
| Marcadores ficam uGUI | DECIDIDO (WC dec. 10); v1 D1 propunha UI Toolkit → §8 D4 | `WC_world_container_plano.md:175` |
| Toque → On tap; marcador fica visível e «Selected» na cor da categoria; 2.º toque fecha; vazio fecha | CONSTRUÍDO | OT-128, OT-98, WP-54; `MarkerSelectable`, `OnTapHost` |
| Estados do lugar (repouso, On tap, Dentro, a pousar, a animar, perdido, a mexer) com a região por estado | CONSTRUÍDO (regra) / região sem desenho | `PlaceGroupRule`, `_world-container.md` §12 |
| Regiões: `POIData.regions` (`WallShape`), toque «ponto mais perto senão região menor» | CONSTRUÍDO (dados + regra); **no Unity nada desenha (o Lab desenha, §2.1 D), toque não ligado**; LivingRoom 0/26 com região, Panorama 36/36 | `WallShape.cs`, `OnTapRule.cs` (`TapCandidate` só em testes) |
| Presença por nível: ponto / região / ambos; receita On tap por nível | CONSTRUÍDO só no Lab | `lab_src/src/world/world.js` `placePresence`, `lv:looks` |
| Guia: endereço `w:<id>`, moldura Show, fora do ecrã | CONSTRUÍDO | DC-272, DC-275, `WallShowTargets`, `ChosenPlaceGuide` |
| Guia: endereço de região `w:<id>/d:<região>`; «em destaque» | ABERTO | DC-275 (à espera); v1 §2.6 |
| Lugares de teste fora da parede | CONSTRUÍDO | WM-12 `WallDataFiles.DropDevFixtures` |
| Legenda | **nada** (4 legendas parciais: `StatusBlockView`, `WallLocatorBlockView`, Lab `csLegend`, `conditionHtml`) → §8 D8 | — |
| Kit: `TsRingMark` + `RingMarkRule` (5 traços) duplicam `MarkerRingView` + `StatusRamp` | CONFLITO (duplicação) → §7 ronda 2 | `Services/Runtime/Ui/Components/Messages/` |
| Aspeto por parede em `markers.json` (forma, cor/tam. do ícone, ratio do aro/selo, fonte, efeitos) | DECIDIDO DH-07, **CONFLITO com a regra do aspeto de 29 Dez** (sem linhas de aspeto por parede) → §8 D3 | 2.1 Marker, 2.3, 2.4 |
| Interesse da visita ×1.3/×0.8 | CONSTRUÍDO só no Lab (`lab_src/src/world/place-numbers.js:10`); não no Unity; v1 D12 propunha esbater | 2.4 `mk:rank` → fica no domínio Pesquisa |
| **Cores das categorias: 3 conjuntos** (dados #FFC786…, sementes do Editor #D97706…, kit `--ts-surf-category-1..8`) + cor por hash se faltar | CONFLITO → §8 D14 | `Apps/LivingRoom/Data/markers.json:73-158`; `PoiEditor/Editor/Kit/DefaultCategoryStyles.cs:33-73`; `app-tab/valores.md` (cores de categoria); `Wall/Runtime/Rules/CategoryPalette.cs:98-101` |
| Símbolos: **dois conjuntos** — marcador = PNG «fotorrealistas» por `icon_key` (`Markers/World/Icons/`, biblioteca por parede); cartão = vetor por `symbol`. Lab só vetor. Nenhum muda por look | CONFLITO → §8 D13 | `MarkerView.cs:200-275`; `HeroLineRule.cs:36`; `lab_src/src/world/world.js:218` |
| Chaves `crown/shield/columns/bridge/leaf` das bibliotecas de ícones apontam para PNG inexistentes; o Panorama usa `anchor` em 2 categorias (7.ª `squares_landscape`) | ERRO | `Markers/World/IconLibrary.asset:18-29`; `Apps/LivingRoom/Content/Symbols/living_room_IconLibrary.asset`; `Apps/Panorama/Data/markers.json:173-189` |
| Duas escalas de condição: Unity intact/partial_damage/destroyed/lost/unknown (selo sem `lost`); Lab intact/altered/damaged/ruin/lost; `unknown` = dano não avaliado (23 lugares LivingRoom) ≠ «sem data» do Tempo, mesmo aro | CONFLITO → P14, §8 D11 | `markers.json:4-69,246-327`; `lab_src/src/world/places.js:48-50`; `domains/time/_time.md:46,62` |
| Estados do tempo: «em obra», «depois do painel», «planeado», «ainda não existe»; «a construir no futuro» só aqui (§10) + `references/state_future_build_clock.png`, sem campo nem código | ABERTO → §8 D12 | `_time.md:45-54`; `study/v2/_src/mk2.js:264-265` |
| `_time.md` pede `TsPlaceMark` (7 estados) e tira o Ghost; aqui `TsPlaceMark` sai e o Ghost está construído | CONFLITO entre domínios (resolve-se na U-MARK-STATES) | `_time.md:45,47,53,78`; `TimeMarkersSettings.cs` |
| `markers.json` é **v4** (não v5); nenhuma parede tem `time_markers` (omissão Hide/Hollow/Short); `default_label_look` do índice 2.4 não existe nos dados | CORRIGIR | `markers.json:3`; `WallDataFileMap.cs:55`; `EDITOR_INDEX.md:1364` |
| Escolhido com 3 aspetos: Unity face na cor; Lab `--ts-ontap-halo/line`; kit `TsPointMarker` linha azul `--ts-surf-category-chosen` | CONFLITO (kit decide, D3) | `MarkerVisualResolver.cs:117-129`; `world.js:228`; `Ui/Components/Page/TsPointMarker.cs` |
| `TsPointMarker` (kit: disco numerado; a cor vem do número, não da categoria) = 2.ª peça «marcador» no kit | CONSTRUÍDO | `kit.md:91` |
| Predefinições de ponto do Lab (Glass chip 32, Pin dot 16, Medallion 44, Tile 36, Tile disc 40); Hub = Medallion+halo, Landmark = só região, Detail = Pin dot; `_4.1.8` diz tamanho fixo em pt + toque 48 e «Storybook» | CONSTRUÍDO só no Lab: a marca do Lab tem **tamanho fixo no ecrã** (`size_pt` × 1/zoom, `world.js:204`; `WORLD_DEF.marker.cm` nulo; `lv:looks` sem cm) → CONFLITO com D1; `_4.1.8` velho (CONFLITO com D1) | `lab_src/src/core/effects.js:198-206`; `places.js:85-87`; `_4.1.8:33-49` |
| Efeitos: por nível (pulso ligado nos 5 níveis da LivingRoom); nenhum por estado/filtro/CTA; **não leem Reduce Motion/Calm** (o Lab para-os) | CONSTRUÍDO; ERRO (motion) → §8 D6 | `MarkerView.cs:339-381`; `Markers/World/Marker*Effect.cs`; `effects.js:221-224` |
| Toque: alvo = o símbolo **e o nome** (os dois com `m_RaycastTarget: 1`, prefab :388, :635) (`SizeCm/100`), sem chão; Min 44 px da classe não lido; **44 vs 48** (`UIAccessibility.MinTapTarget` 44, token `--ts-touch-target` 48; Lab: token 48 (`core/theme.js:30`), 44 só como recurso); sem limiar ícone→ponto; sem lupa; cluster Unity 40 px ≥ 5 vizinhos | CONFLITO → §8 D15, D16 | `MarkerView.cs:181`; `WorldRecords.cs:83-84`; `UIAccessibility.cs:59`; `Theme.default.asset:365`; `world.js:403,424,452`; `lod/study/study.md:30-46` |
| Toque no +N (cluster): `MarkerClusterSelectable` → `SelectionEventBus.SelectCluster(ids)`; **ninguém subscreve** em runtime (só testes); «zoom-on-select» só num comentário | ERRO (toque morto) → D16 liga aqui | `Wall/Runtime/Markers/World/MarkerClusterSelectable.cs:19`; `Selection/SelectionEventBus.cs:7,15,40` |
| «Places here» (lista do toque ambíguo) | nada no Unity (só no estudo LOD) | `lod/study/study.md:43,46` |
| Lupa / zoom de uma zona | nada no Unity; **o Lab tem a lupa do mapa da pesquisa** (`wall-loupe.js`, regra do par a 44 pt, §2.1 D); parede plana tem pinça 1-6× (`FlatWallRule.MaxZoom 6`), moldura Show tem `MaxZoom 4` (dois tetos de zoom) | `FlatWall/World/FlatWallView.cs:166,233`; `Rules/FlatWallRule.cs:12`; `Ui/Components/Show/ShowFrameRule.cs:16` |
| Raio de aglomerado 40 px no Editor do LOD («Crowding Radius (px)») | CONSTRUÍDO (LOD) | `PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.LodZoom.cs:208`; `WallRuntimeSettings.cs:138` |
| Marca desenhada no ecrã (legenda, listas, chips): só `TsRingMark` (aro), `TsPointMarker` (disco numerado), `TsStatusDot`, `TsListRow` WallDot; nenhuma tem face + símbolo + linha + selo | ABERTO → §8 D18 | `kit.md:73,91,119,123` |
| Legenda do Localizador no cartão (2 itens: este lugar, tu) feita à mão com `TsGrid` + `TsBeside` | CONSTRUÍDO; sai para a Map key (D8) | `Card/Runtime/Blocks/Visit/WallLocatorBlockView.cs:54-56,169-171` |
| **Valores de aspeto escritos mais de uma vez** (regra «uma vez, no token»; lista completa da auditoria em §2.1 B, linha «valores de aspeto»): tinta do aro #E3BD72, tinta dos efeitos #F2CA71, rácios 0.36/1.18/0.56, giro 60°/s, cor do ícone #F2ECD3, pulso/ripple/halo, cinza #71717A (4×), alfas do tempo 0.3/0.45, cm de omissão 12 | ERRO (bug) → U-MARK-LOOK | `WallConfigData.cs:27-49`; `MarkerVisualSettings.cs:48-60`; `StatusRamp.cs:32,41`; `MarkerRingView.cs:66`; `MarkerCircleGlyphView.cs:14`; `WallRuntimeSettings.cs:58-108`; `Marker{Pulse,Ripple,Halo}Effect.cs`; `PlacePresenceRule.cs:51-52`; `MarkerHierarchyResolver.cs:56`; Lab `world.js:18-19`, `time-wall.js:28` |
| `soon: true` em 35/36 lugares do Panorama: só o Editor lê | CONSTRUÍDO (dados), sem leitor | `LiveSyncFieldMatrixTests.cs:351`; `places.js:162` |

## Apêndice B · Do estudo v2 (MK-1..10): o que ficou
- Ficou: MK-1/2 (→ D1), MK-7 (→ D9), MK-8 (fora do ecrã: estende o `EdgeIndicatorView`, não um chip novo; ronda 5), MK-9 (→ D8), MK-10 (→ D7).
- Saiu ou mudou: `TsPlaceMark` e `MarkSizeRule` novos (existem `MarkerView` e `WorldSizeRule.PxForCm`); linhas novas de tamanho na 1.2.8 (o cm já vive na 2.2); «tirar `TimeMarkersSettings`» (linha Editor decidida e construída: liga-se, não se tira); MK-4 «uma linguagem» já é a P14 (Condição única); MK-5/MK-6 são valores da tabela, não desenho novo; MK-3 (nomes) é do LOD.

## Apêndice C · Histórico (só datas; o conteúdo vive nas rondas)
- 29 Dez: v2 (MK-1..10, `study/v2/`), v3 (doc da casa), comentários dele na v3 → D1-D3, números por parede, véu, estado futuro; v4 (`study/v4/`, inventário + D10-D17).
- 29 Dez 23h: comentários na v4 → D4, D6, D7, D9, D10-D15, D17 aceites; D16 e legenda a estudar mais; v5 (`study/v5/`, passagem pelas 6 dimensões, Closer look, legenda em 2 dimensões).
- 30 Dez 00h: comentários na v5 → plano de rondas «parece bem»; inventário obrigatório com auditor; toque num só token; D18 a partir do contentor que existe; fluxo do toque no Closer look. v6 (`study/v6/`, `study/audit_v6.md`).
- 30 Dez 02h30: comentários na v6 → todas as recomendações aceites (D8, D16a-e, D17b-c, D18 e as consequências da auditoria); maqueta final do Closer look; On tap na linha = a mesma peça; legenda «Categoria do lugar» / «Estado do lugar»; doc e página por rondas. v7 (`study/v7/`).
