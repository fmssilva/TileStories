# Pontas soltas · detail-card
Cada uma com dono ou recomendação; vinda do Refresh §10.9 (13 dez).
- **Cartão (Detail card):** faixa escura vazia por baixo de «Listen» no meio ecrã (some com o DC3) · fundo cinzento do cartão a meio no Playful (DC-10) · sobretítulo «ABOUT» encostado à esquerda no tablet na parede · `card-audio__words` 17 px numa linha de 48 → flake de 1 px no LocateFab (some com DC-88).
- Reds fora dos blocos (desde U-DC7?): PM NavBar `StickyActionShown`, Card nav `ALiveEdit` (sem secção Ar), `ASwitchToAnotherPoint` (5 vs 4), `AFamilyOfOne` (sem Guides) → ronda curta Sonnet do dono Card.
- **Visitar um lugar (do Unity):** print do Editor (escuro) da linha Scroll Depth (próxima ronda de prints do Editor) · teste PlayMode do «Off» do Scroll Depth (PoiCardHeroSceneTests) · folha lateral/carril em paisagem LY2-43 (bloco Formatos) · fita Playful inexistente no Unity LY2-42 (Estilos) · «Seven months of opera» 2,2:1 no tablet Premium (pele U-DC13) · ▶ por foldout no Editor não existe (ronda de ferramentas do Editor) · apontar do Azu quase igual ao parado (pedir clip na revisão do modelo) · luzes próprias da figura 3D (U-DC20) · renomear imagem corta os pormenores (Média) · SubRow da «More» (quando existir) · ctx Guide/Card acima do limite (ctx/--focus) · `GuideCardStrip` ainda com `Marked` (pele U-DC13) · ReadAlongSceneTests no tier Guide · modelo do Azu sem pose `sit_on` nem `point` real (pedir na revisão do modelo) · luzes quentes da figura só com o rig 3D (U-DC21) · DC-219 cometa do lado da coisa (pele U-DC13) · valores do toque longo/largar no `DropHomeRule` até haver mapa de gestos (Média) · véu do gravador desfocado ao vivo → congelado numa ronda de performance · chip que não cabe fica escondido (sem linha a rolar por agora) · alvo maior que a área da câmara pode passar a banda · CTX Guide, Wall e Services acima do limite (decidir ctx/--focus/dividir) · regiões da foto da parede `w:…/d:` (Média) · som `card.card.sound.locate` a renomear (ronda de som) · DiscShare 0,66 medido → ler do sprite (ronda dos marcadores) · print do Editor 7.1 «Walks to what it shows» (escuro) por tirar · U-DC21 só fotos LivingRoom (sol/sombra por testar) · ✓ imagens de referência: as 19 apagadas de vez (dev, 80687c0)
- **«SEE IT AS» (DC-04, audit 3.7):** sem dados de lentes nem vista no Unity; precisa de bloco próprio (rec.: com o domínio Marcadores/Vida da parede). 13 dez.
- **Folhas dc-11/dc-15 do U-DC25** geradas mas não abertas pelo worker; vê-las na próxima ronda de pele.
- **Do U-DC26 (13 dez):** bloco DC-323 (story → família Stories; a barra acende Stories; **aceite por ele 23 Dez**, entra na U-CL-CARD) · legenda do Mini ~16 % mais larga que a maqueta (3 linhas vs 2) · frase acesa no texto do bloco e não só no Mini (ReadAlongPlaceRule) · «Read the story · 4 min ›» chevron · contraste ✕/⌄ sobre a imagem a meio ecrã por medir · `CardTopFormatsSceneTests.Prints_ChosenPlace` NRE no teardown do SearchSceneFixture (explícito, não CORE) · altura do herói no ecrã inteiro com o painel (Q-A, pergunta ao dev).
- **Do U-DC27 (13 dez):** ✓ herói por paragem (cabeça 387 pt no ecrã inteiro, DC-325) · ✓ faixa de azulejos da secção inteira em repouso (DC-326, U-DC28) · «SEE IT AS» por baixo do painel (DC-04, bloco próprio) · ✓ texto de ajuda do Header diz a altura por paragem (U-DC28) · o esvair Half ↔ Full sem prints em movimento.

## U-FX2 (14 dez, 4e2188d) — open
- Strips in an open section (gallery strip, Nearby): taken (a) scroll to the screen edges, first item on the 24 pt column. No mockup shows it → confirm with the developer (print). Alt (b): clip to the column.
- Captions under hotspot/zoom start ≈28 pt and the video time row 36 pt, not on the 24 pt column → card-body skin round.
- full_bleed element option: its PlayMode test is Ignored (M2b); still runs to the edges.
- Tablet/landscape prints of the media frames not taken.

## U-FX4 (14 dez, ff7cb7e) — open
- dc-03 sheet (`TileStories/TestEvidence/U-FX4/dc-03-guide-panel-rest.jpg`): in the mockup the hero picture runs on under the guide panel and «SEE IT AS», fading out at the tile strip; in Unity it ends just below the panel's head (foot 467 pt). The developer chose «altura da imagem como na maqueta» (DC-324), so this is a wrong vs the mockup → next card skin round (with «SEE IT AS», DC-04). Not a developer question.
- dc-03: the head row's title ("The Ribeira Palace" beside ✕) is missing in Unity; check against AP1c (A) in the next card skin round.

## MD-L4 (14 dez) — go-plan U-DC29
- `plans/U-DC/U-DC29_go.md` (DC-328..331): parte 1 o herói até à faixa (dc-03), legendas na coluna, prints tablet/deitado; parte 2 «See it as». O título na fila da cabeça do dc-03 = decidido pelo DC-312 (DC-330), não se constrói.

## MD-L5 (14 dez)
- DC-331 = (a) termos de kind `interest` (escolha provisória do Arquiteto, DC-332; o dev revê às 10:00): escrito na parte 2 do `U-DC29_go.md`; se mudar, a parte 2 refaz só o passo 1.

- **From U-WC2-MARK review (24 Dec):** `CardOnWallView.cs:64` still has its own sortingOrder loop over `OnTapHost.SortingOrder`. Drop it in the card round; `WallPanelView.Stack` (via `WorldStackRule`) is the only owner of world draw orders.
- **Barra de topo (auditoria 24 Dez):** U-CL-CARD-2: o ✕ do cartão entra no `TsTopBar` (hoje `TsIconButton("close")` ao lado, `PoiCardSheetView.cs:213-221`); `NavMenuHeader` (`NavItems.cs` ~110) → `TsTopBar` InPanel; decidir se o slot de topo da navegação (`NavSlots.Top`) vai para `TsTopBar.Filters`. U-CL-CARD-3: chips do Takeover (`TakeoverView.cs:56-61`) → `View.Bar.Filters(...)`; renomear as classes `-head/-top/-band` dos blocos (G-H A6/A7/A9-A11).
- **Prints U-TOPBAR-PRINTS (24 Dez):** cabeça do cartão meio/inteiro com faixa opaca vazia e bordo duro sobre a imagem, ✕ fora da barra; a cabeça da doca do mundo tem o mesmo padrão → corrigir as duas numa só cabeça `TsTopBar` de largura inteira na U-CL-CARD-2.
- **Visto nos prints da U-WC2-DEPTH (24 Dez):** cartão About no Playful claro sobre a parede: texto escuro sobre fundo escuro, ilegível → primeira coisa na U-CL-CARD-2 (cor do texto pelo token do look, não local).

## U-ICONS-2 (24 dez) — open
- The card's own top bar (✕/⌄, Share) has no icon labels yet (opts out); its labels → U-CL-CARD-2.
