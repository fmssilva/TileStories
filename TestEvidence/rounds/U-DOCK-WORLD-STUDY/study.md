# U-DOCK-WORLD-STUDY · A galeria no mundo (doca) e a barra de topo com filtros

## Resumo (PT-PT)
- **Hoje no Unity a barra de pesquisa já não se vê com a galeria no mundo.** O cartão vai a Full e a pesquisa sai do caminho (`PoiCardHost`: «steps aside while the card is at full»). Em cima fica a **cabeça do cartão** (✕ · «Ribeira Palace» · disco Ecrã‖Parede · ⌄). Em baixo fica a **doca** (`TsSheet` dock): pega, uma linha «Grid ‖ Timeline» + «All · N ⚙» e a grelha; por baixo, a barra de navegação. Ou seja, a barra de topo cheia por cima do mundo já existe e já tapa o sítio da pesquisa. O que está em aberto é só **onde vive a linha de filtros e o painel aberto**.
- **Recomendado: C · a mesma peça `TsTopBar` com a opção Filters, dentro da doca.** Fechada fica igual a hoje. Abertos, os filtros abrem na cabeça da doca, debaixo da linha A, presos (não rolam com a grelha), e a doca sobe. Em cima fica só a cabeça mínima do cartão. Fica um só dono do aspeto da faixa de filtros (ecrã e mundo), o painel fica ao alcance do polegar, junto ao botão que o abriu, e a câmara fica livre numa só faixa em cima (177 pt com os filtros abertos).
- **A** (painel aberto sobe para a barra de topo) parte o gesto: toca-se em baixo e abre em cima. Deixa 106 pt de câmara. **B** (barra cheia em cima, doca só com a grelha) tira 55 pt de câmara mesmo fechada e deixa 52 pt com os filtros abertos. As duas ficam fora.
- **O item no mundo ainda não existe no Unity.** A página do item é só de ecrã: página opaca com a barra ✕ · título · disco «On the wall» · ‹. O disco aparece mas não tem ação (`PageView` cria a barra sem `onWhere`). A versão no mundo (esqueleto do item em `PagePlace.World`, doca = painel de descrição) é a U-KIT-ITEM → U-MD10. Com C, essa doca usa a mesma cabeça: a linha de controlos da página fica no mesmo sítio da linha de filtros.
- Prints: `dock_world.jpg` (montagem: Unity hoje + C, A e B, fechado e aberto, nos 4 looks); página `dock_world.html`.

## 1. O que existe hoje (Unity, código + prints)
| Parte | Dono (ficheiro › função) | O que mostra |
|---|---|---|
| Galeria no mundo | `AppShell/Runtime/AppMediaHost.cs` › `MediaGalleryMount.Put(PagePlace.World)` | cria `TsSheet(true)` «md-gallery-dock» no `PageSlot` do cartão; `Page.PlaceIn(Dock)`; cartão → Full; `sheet.ShowPage(true, Media, overWall)` |
| Cabeça em cima | `Card/Runtime/Sheet/Screen/PoiCardSheetView.ShowPage` | a barra do cartão (`Flow.Bar`): ✕ · título · disco Where com o ícone «toScreen» · ⌄; a faixa `TopBand` visível sobre a parede |
| Pesquisa | `PoiCardHost` (campo «search UI … steps aside while the card is at full») | escondida enquanto a galeria está no mundo |
| Cabeça da doca | `Services/…/Surfaces/TsSheet.cs` (dock: `_row` com 2 camadas `FilterRow` / `ControlRow`) + `DockHeadRule.Of(kinds, items, playing)` | linha de filtros a partir de 2 tipos ou mais de 6 itens; senão nenhuma; controlos da página quando toca |
| O que vai para a linha | `Media/Runtime/Page/MediaGalleryPage.Seat` | doca alta: `Line` = `TsSegmented` «Grid ‖ Timeline» + `TsField` «All · N ⚙»; doca baixa (< 280 pt ou deitado): `StripHead` = `TsListRow` «N media · ● N on the wall» + `TsIconButton` filtros |
| Filtros abertos na doca | `MediaGalleryPage.Seat` (InDock + FiltersOpen) | `TsFilterPanel` (sem título) com `GalleryFilterBar` inserido **no topo da rolagem da doca**: rola com a grelha e não fica preso à cabeça |
| Página de ecrã (sheet page) no mundo | `Services/Runtime/Ui/Screens/PageView.SetPlace(World)` | a mesma ideia: `SheetHead` em cima; `HeadRow` → `Dock.FilterRow`; `Dock.Head = FilterRow` (hoje só nas galerias de demo) |
| Filtros no ecrã (decidido 22-23 Dez) | `Services/…/Page/TsTopBar.cs` › `Filters(row)` (U-KIT-TOPBAR) | faixa de filtros debaixo da linha A, banda sólida até ao pé + cauda; galeria de ecrã fixa e aberta |
| Item (ecrã) | `Media/Runtime/Page/MediaItemPage.cs` em `PageView` Over | barra Auto ✕ · título · Where «On the wall» (visível, sem ação) · ‹; sem forma de mundo (U-MD10) |

**Duplicações encontradas:**
1. Há duas faixas de filtros com aspeto próprio: `TsTopBar.Filters` no ecrã e `TsSheet.__row` + `__row-layer` na doca.
2. O painel aberto tem duas casas: preso pela barra no ecrã, inserido na rolagem na doca.
3. A cabeça do cartão no mundo tem uma faixa opaca vazia com bordo duro. É o mesmo defeito da cabeça do cartão, já atribuído à U-CL-CARD-2.

**Prints abertos:**
- `TestEvidence/rounds/U-TOPBAR-PRINTS/topbars.jpg` e `pages_full.jpg` (linhas dock_open, media_gallery, media_item, topbar_pinned, topbar_filters_open)
- `TestEvidence/rounds/U-KIT-TOPBAR/topbar.jpg`
- `proj_guides/domains/media/unity/md-04.jpg`
- `proj_guides/domains/media/screens/md-02-gallery-wall.jpg`

## 2. Opções (prints em `dock_world.jpg`; área livre da câmara medida entre o pé da barra de topo e o topo da doca, com 8 pt de margem de cada lado)
| Opção | Fechado | Filtros abertos | Câmara livre (fechado / aberto) | Veredito |
|---|---|---|---|---|
| **C · `TsTopBar` (forma InPanel) com Filters dentro da doca** | igual a hoje | painel preso na cabeça da doca, debaixo da linha A; a doca sobe; a grelha continua por baixo | 321 / 177 pt | **RECOMENDADO** |
| A · doca com a sua linha; o painel sobe para `TsTopBar.Filters` da barra de topo | igual a hoje | painel em cima, botão «All · 13 ⌃» em baixo | 321 / 106 pt | fora: o toque é em baixo e o resultado aparece em cima; tapa a parede dos dois lados |
| B · barra de topo cheia (título + linha A + linha de filtros) em cima; doca só com a grelha | filtros em cima | painel em cima | 266 / 52 pt | fora: tapa a câmara mesmo fechada; longe do polegar; a doca perde a sua cabeça (a pega fica sem linha) |

## 3. As 6 dimensões da recomendada (C)
- **Design/kit:**
  - A cabeça da doca passa a ser o `TsTopBar` que o `TsSheet` já constrói (`_top`, forma `InPanel`), sem título (o título vive na cabeça do cartão), com `Filters(row)`.
  - A faixa não pinta nada dentro da doca: a doca já é a superfície (regra «um contentor de grupo não pinta»).
  - A linha A só aparece entre a linha e o painel aberto.
  - O painel aberto é o mesmo `TsFilterPanel` + `GalleryFilterBar` do ecrã.
  - Movimento: o `SheetMotion` da doca sobe até caber o painel (Half), com o mesmo preset de abrir do painel no ecrã, pelo `UiMotion.Of`.
  - Nenhuma peça nova no kit. É uma opção do `TsTopBar` («InPanel + Filters») com a sua folha de opções (fechado / aberto, 4 looks).
- **Esqueleto de código:**
  - `TsSheet` (dock) deixa as camadas `_row`/`_filters`/`_controls`/`_gap` e passa a ligar o seu `Top.Filters(row)`.
  - `DockHeadRule` continua a decidir o que vai na linha (filtros, controlos ou nada) e `TsSheet.Head` põe o conteúdo certo no `Top.Filters`.
  - `MediaGalleryPage.Seat` deixa de inserir o painel na rolagem: no ecrã e no mundo vai sempre para a faixa da barra (no mundo, a da doca).
  - `PageView.SetPlace(World)` faz o mesmo. Um só caminho para os dois sítios.
  - Guarda nova no `kit_lint`: nenhuma página mexe em `TsSheet.FilterRow`/`HeadRow`; a linha entra só por `TsSheet.Head` + `Top.Filters`.
- **Editor:** nada novo para o developer. As linhas que existem ficam: 1.2.6 › Sheet page (read only) e › Sheet › Free height (read only) passam a dizer «a cabeça da doca é o Top bar com Filters». 1.2.5 › Filters panel, body / inner box servem os dois sítios. 1.2.9 › Breakpoints e 4.3 › Dock height by family ficam iguais.
- **Dados:** nada novo. Continuam `card.json › dock.height_cm`, `app/media.json › gallery.world_breaks` e o filtro escolhido em `MediaLineState.Filter`.
- **Definições (visitante):** nada novo. As colunas da pinça continuam em `MediaSettings.PinnedColumns` (grupo 5 Media). Painel aberto ou fechado é estado de página, não é uma definição.
- **Navegação:** o disco Ecrã‖Parede continua na cabeça do cartão. Muda de sítio na mesma linha do caminho e o filtro escolhido viaja. O painel aberto fecha ao mudar de sítio, como hoje no `PlaceIn`. ‹ fecha primeiro o painel aberto e depois a página (como no ecrã).

## 4. Perguntas (cada uma com recomendação)
1. Linha de filtros da doca = `TsTopBar.Filters`? **Recomendado: sim, na forma C** (dentro da doca, não na barra de topo). Assim há um só dono do aspeto da faixa no ecrã e no mundo.
2. Painel aberto no mundo: preso na cabeça da doca ou dentro da rolagem (hoje)? **Recomendado: preso.** Fica igual ao ecrã e não desaparece ao rolar a grelha.
3. A doca sobe sozinha ao abrir os filtros? **Recomendado: sim, até Half, e volta à altura anterior ao fechar.** A fita já faz isto hoje («sobe a doca com o painel aberto»).
4. Linha A dentro da doca: sempre ou só com o painel aberto? **Recomendado: só aberto.** Fechada, a doca já separa a linha da grelha pela sua própria cabeça.
5. Título: fica na cabeça do cartão em cima ou desce para a doca (topo da câmara livre)? **Recomendado: fica em cima.** ✕, ⌄ e Ecrã‖Parede ficam onde estão no cartão e em todas as páginas.
6. A faixa opaca vazia da cabeça do cartão no mundo? **Recomendado: corrigir na U-CL-CARD-2** (uma só cabeça), não aqui.
7. Doca baixa (fita): a linha «N media · ● N on the wall ⚙» passa também pelo `Top.Filters`? **Recomendado: sim, a mesma faixa com outro conteúdo.** O botão continua a subir a doca com o painel aberto.
8. Item no mundo (U-MD10): a doca do item usa a mesma cabeça (controlos da página no `Top.Filters`)? **Recomendado: sim.** `DockHead.PageControls` passa a ser só o conteúdo da faixa, sem camada própria.
9. Onde se faz? **Recomendado: uma ronda S/M do kit (U-KIT-DOCKHEAD) antes da U-CL-CARD-2.** Toca em `TsSheet`, `MediaGalleryPage.Seat`, `PageView.SetPlace` e nos testes `TsSheetDockTests`, `DockSheetSceneTests`, `DockHeadRuleTests`, `MediaGallerySceneTests.Prints_Dock` (4 looks, fechado e aberto). Os prints de cima são a referência.

## 5. Ficheiros
- `dock_world.html` (página do estudo)
- `dock_world.jpg` (montagem)
- `<cena>_<look>.jpg`: `c_closed`, `c_open`, `a_closed`, `a_open`, `b_closed`, `b_open`, `t_open` × `pl` `pd` `yl` `yd`
- `free_band.json` (pt de câmara livre por print)
- `inject.js` / `scenes.js` / `capture.js` / `montage.py`: capturas por cima de uma cópia limpa do Lab do HEAD (`C:/tsdw`, design-study §4); nada em `src`.
