# Tempo · v1

Estado: stub do domínio (29 Dez). O relógio único da parede existe no Unity; o filtro e a ordenação por época ainda não são de toda a app. Caminhos de código relativos a `TileStories/Assets/Framework/`.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`. Sem nota = fica como está.

## Estado

**Há um «tempo global» planeado? Sim.** Um `TimeState` por parede, em memória: uma posição por eixo (anos, dia), o zoom aberto e quem o mexeu. Só `SetTime`/`SetZoom` o escrevem; todas as superfícies o leem. O que não está decidido nem feito é um **filtro** global: o relógio diz «em que ano está a parede», o filtro diz «que coisas mostro», e hoje são dois estados.

| Peça | Dono (ficheiro:linha) | Unity |
|---|---|---|
| O relógio | `WallTime/Runtime/State/TimeState.cs:56` (`SetTime` :107, `SetZoom` :126, `Home` :144) | ✓ |
| Um por parede, eras, varrimento, volta a casa após pausa | `WallTime/Runtime/State/WallTimeHost.cs:16` (`Of` :38, `Use` :56) | ✓ |
| Controlo «Through time» | `WallTime/Runtime/Control/Screen/TimeControlView.cs:14` (escreve :155), nas cenas LivingRoom e PanoramaDev | ✓, fora do kit (T1-T4) |
| Data de um registo (`when` → texto) | `Media/Runtime/Rules/MediaWhenRule.cs` | ✓ |
| Filtro da galeria (tipo · período · ordem) | estado `Media/Runtime/Service/MediaState.cs:60`; regra `Media/Runtime/Rules/GalleryFilterRule.cs:26` (`Fits` :39, eras :50) | ✓ só Média |
| Períodos (pontos, momentos, eras) | `Media/Runtime/Rules/PeriodBarRule.cs:23` | ✓ só Média |
| Ordem por data | `WallTime/Runtime/Rules/Gallery/GalleryOrderRule.cs:11` | ✓ regra geral, só a Média a chama |
| Vida de um lugar no tempo (construído, perdido, estado) | `WallTime/Runtime/Rules/Places/PlaceTimeRule.cs:115` | ✓ regra |
| Marcadores através do tempo | dados `Wall/Runtime/Data/TimeMarkersSettings.cs:8`, regra `WallTime/Runtime/Rules/Places/PlacePresenceRule.cs:49` | ✗ os marcadores não mudam com o ano |
| Dados | `Apps/LivingRoom/Data/time.json`, `eras.json`; `when` nos registos de `media/` | ✓ LivingRoom; Panorama sem `time.json` |

### Quem usa o relógio hoje
| Quem | O que faz | Onde |
|---|---|---|
| Controlo «Through time» | escreve | `TimeControlView.cs:155` |
| Galeria: escolher um período | filtra **e** move o relógio | `Media/Runtime/Page/MediaGalleryPage.cs:454` (escreve :474) |
| Galeria: vista Timeline | rolar escreve o relógio; o relógio rola a vista (não muda o filtro) | `MediaTimelineView.cs:106`, `:113`; `TimelineClockRule.cs:10` |
| Cartão: linha «Its life» | tocar num ponto move o relógio | `Card/Runtime/Blocks/About/QuickFactsBlockView.cs:95` |
| Cartão: chip «In <ano> ×» | lê; tocar volta a casa | `Card/Runtime/Time/Screen/CardTimeChip.cs:47` |
| Vida da parede | um uso só toca se o seu `when` cabe e o lugar existe | `WallTimeHost.cs:72`, `:148` |
| Varrimento entre anos | lê a vida dos lugares | `WallTimeHost.cs:65` |
| Métricas | eventos `time` | `WallTime/Runtime/State/TimeEvents.cs` |

**Não usam:** marcadores, Pesquisa/Explore (sem faceta de tempo em `Find/`), blocos do cartão (sem `when`), Guia (`set_time` é do M5c), jogos, percursos, «See through»/remendos da parede.

## Decisões
Fontes: `_4.8_Timeline_Study.md` (§5.1 estado e `When`, §5.3 quem lê, §5.4 como se chega ao tempo), `_4.11_Unity_Plan_Input.md` (l. 285-287), `_4.2_TileStories_Lab/design_review/decisions/time.md`, `domains/media/arquivo/decisions.md`.

- **Um relógio por parede** (4.8 §5.1, 4.11): só em memória; só `setTime`/varrimento escrevem; volta a casa no fim de um tour, no ⌂ e após 30 min de pausa.
- **Um só formato de data, `When`/`TimeTag`** (4.8 §5.1): em registos de média, usos da parede, blocos, passos do Guia, perguntas e sons; um só leitor de datas (`ParseDate`).
- **Pesquisa/Explore** (4.8 §5.3, §6.2 L2): filtram por era, **não** pelo estado do relógio. Planeado, não construído.
- **Marcadores** (4.8 §5.3, §6.3): aparecem, somem ou ficam «perdidos» conforme o ano. Planeado, não construído.
- **Média:** MD-07 rolar a Timeline move o relógio (o chip «In <ano> ×» da galeria saiu, MD-168); MD-600 sem ciclo; MD-348 o período é do Tempo, nunca um tipo de data da Média; MD-349 uma era é um período.
- **Tempo:** TI-01 (controlo empurra o Azu), TI-02 (nomes no tablet, rec.), TI-03 (tempo em palavras simples), TI-04 (pendentes Unity: ordem do 3.3.1, «The axes», looks do dia), TI-06 (eixo "" em `TimeTagRule.Fits`, por decidir), TI-07..TI-12 (eras, `EraRule`, Editor 8.2).

### Notas

## O que falta
Para haver filtro e ordenação por época fáceis na galeria e na parede:
1. **Um dono do «cabe neste período»**: hoje `Fits`, as eras e `Reading` vivem na Média (`GalleryFilterRule`, `PeriodBarRule`); passam para `WallTime` e a Média, a parede e a Pesquisa chamam-nos.
2. **Uma só escolha de período para a app**, ao lado do relógio (não dentro dele), lida pela galeria, parede e Pesquisa. **Por decidir.** Rec.: escolher um período move o relógio (como hoje na galeria); mexer no relógio não filtra nada; «All time» limpa o filtro sem mexer no relógio.
3. **Parede:** `MarkerView` lê `PlacePresenceRule`/`PlaceTimeRule` como camada sobre o LOD; decidir o que faz um marcador fora do período (esbater ou esconder; rec. esbater).
4. **Lugares com data:** o período de um lugar deriva de Built/Lost (sem campo novo); falta conferir os dados de cada lugar.
5. **Pesquisa/Explore:** faceta «era» e ordenação por data (`GalleryOrderRule.ByDate`).
6. **Componente de kit** para o filtro de período (hoje `GalleryFilterBar` é da Média) e o controlo do tempo no kit.
7. **Cartão:** blocos com `when` primeiro (C do 4.8), Timeline do bloco a seguir o relógio.
8. **Panorama:** `time.json` e `eras.json` da parede final.

## Rondas propostas
| # | Ronda | Tamanho | Faz | Depende de |
|---|---|---|---|---|
| 1 | U-TIME-PERIOD | M | regra de período em `WallTime` + estado único do período; a galeria passa a cliente (nada muda à vista) | decisão do ponto 2 |
| 2 | U-TIME-WALL | M | marcadores através do tempo e filtro na parede | U-KIT-WORLD-MARK e o domínio dos marcadores |
| 3 | U-TIME-FIND | S/M | era e ordem por data na Pesquisa/Explore | 1; Pesquisa no kit |
| 4 | U-TIME-KIT | M | controlo do tempo e barra de períodos no kit (T1-T4) | 1 |
| depois do estudo | 4.8 P10.T3-T5 | L | zoom de 1755, dia/noite, lupa, jogos, `set_time` do Guia | Vida da parede, Guia IA |
