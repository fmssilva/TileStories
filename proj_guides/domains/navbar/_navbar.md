# Nav bar e caminho · v1
Estado: maqueta
As duas barras de baixo (principal e do cartão) e o caminho no topo das páginas.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`, e cola o print por baixo. Sem nota = fica como está.

**Perguntas tuas:** §1 (que secções estão na barra; contraste das palavras), §2 (altura do ✦).

## 1. Barra do cartão
![agora](screens/barra-cartao.jpg)

- **Fica:** a escolhida sobe num disco cheio da cor da secção e a barra afunda por baixo (NB-101, AT-250). O Guia tem a cara do Azu explorador, com a luz do CTA, e não deforma a barra. Compacta: 56 px de altura, disco 50, ícones 20, Azu 38, palavra a 2 px do ícone; corpo de vidro (AT-267).
- **Comporta-se:** abre neutra, sem nada escolhido. Tocar salta para a secção. A Média abre a Sub-row por trás da barra. Todas as palavras têm a cor da secção; a escolhida vai a negrito.
- **Cores:** Guide dourado · About verde-azulado · Stories sépia · Media azul · Animate magenta · Games vermelho-coral · Visit verde (AT-66).
- **Peças:** `TsNavBar`, `TsAvatarButton` e `SubRowView` da tab App. A mesma peça serve as duas barras.
- **Código:** `4_Components/Nav/TsNavBar`, `NavBarShapeRule`
- **Editor:** 4.2 Sections · 1.2.5 › Navegação
- **Dados:** secções do cartão (máx. 6 na barra)
- **Prova:** print ao lado deste nos 4 looks; `CardFlowSceneTests`, `TsFieldNavBarTests`

![looks](screens/barra-cartao-looks.jpg)

### Notas
> PERGUNTA: há duas listas. O print tem Guide · About · Stories · Media · Games · Visit. A MD-228 diz Guide · About · Media · Animate · Stories · Games, com o Visit no fim do About, e ficou à espera do teu OK. Recomendo a segunda, se o Animate for uma das novidades que queres mostrar nos testes; nesse caso o print tem de ser refeito. Ver também a Média, §18.

> PERGUNTA: a NB-99 pede 7:1 nas palavras da barra. Com o vidro novo, nos dois looks claros, medi cerca de 4 a 5,5:1 nos prints (estimativa; o pior é na parede escura). Recomendo baixar o mínimo para 4,5:1 e escurecer só as cores que não chegam lá: 7:1 obrigava a barra a ser quase opaca.

## 2. Barra principal
![agora](screens/barra-principal.jpg)

- **Fica:** Explore · ✦ Guide · You. O ✦ é maior, a dourado, e não deforma a barra (NB-18/55/56). O corpo é a superfície n1 da tab App §1. Print da V12: as medidas e o vidro são os do §1.
- **Comporta-se:** neutra ao abrir. Com a conversa aberta, o ✦ passa a CTA + Selecionado. «Through time» e o zoom ficam por cima, nos cantos.
- **Peças:** `TsNavBar`, `TsIconButton` da tab App.
- **Código:** `4_Components/Nav/TsNavBar`
- **Editor:** 1.2.5 › Navegação · 1.3.4 Main AR screen
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks; `MainScreenSceneTests`

![looks](screens/barra-principal-looks.jpg)

### Notas
> DECIDIDO (Arquiteto, noite 19 dez): segue a maqueta medida: disco ✦ de 48 que sobe 16 pt acima da barra de 56, com a palavra «Guide» visível por baixo. 29 pt empurrava o painel do Guia e o Mini para cima. Confirma de manhã.

## 3. Caminho na cabeça da página
![agora](screens/caminho.jpg)

- **Fica:** título e, por baixo, «Home › lugar › … › anterior». A página atual nunca aparece no caminho (NB-79/80). Print com a pele antiga: vale a estrutura, o aspeto é o da tab App §4.
- **Comporta-se:** só aparece a partir do 3.º nível (NB-95). ✕ esvazia o caminho e volta à base. ‹ volta uma página; premir longo abre a lista (NB-85/90). Tocar num nome salta para lá.
- **Peças:** `TsTopBar` da tab App, `PathLineView`.
- **Código:** `Services/Runtime/Ui/Path/`, `AppShell` (`RouterRule`, `AppRouter`)
- **Editor:** 1.2.6 › The path (só leitura)
- **Dados:** só em memória, nunca gravado
- **Prova:** print ao lado deste; `AppPathSceneTests`
- **Feito (22 Dez, confirmado):** `PathCrumbFitRule.ShownFrom = 3`; na página de item o tipo · data vai na 1.ª linha do painel (MD-572) e, só no ecrã inteiro, na linha de baixo da barra (`TsTopBar.Spare`).

- **Quando não cabe (decidido 22 Dez, muda NB-79):** perde nomes inteiros, nunca corta a meio da palavra: «Home › … › página anterior». Primeiro saem os do meio (viram «…»); «Home» e a página anterior ficam sempre; se nem a anterior cabe inteira, só então ela leva reticências no fim. A mesma regra dos botões (partes inteiras, `_app-tab.md`). Dono: `PathCrumbFitRule` (ronda U-NAV-CRUMB).
- **Quem escreve no caminho (U-KIT-PAGE, 22 Dez):** só a peça do kit `PathPage` (Services/Runtime/Ui/Screens). Cada esqueleto de página compõe uma; a página faz uma chamada `Open(endereço, tipo, origem)` e a peça visita, guarda o estado ao sair (scroll e peças; a página junta o que é só dela) e repõe-no ao voltar (‹, premir longo, nome no caminho). Este domínio é dono do caminho e do seu aspeto (router, cabeça, lista); o kit é dono da ponte página ↔ caminho. Ninguém chama `Visit`/`Keep`/`PageReturned` à mão (guarda `kit_lint` §10).

**Decidido 22 Dez:** os resultados do Find entram no caminho como um tipo novo de página, «results» (U-KIT-SCAN F18). Constrói-se com o domínio da Pesquisa, mais tarde.

**Da revisão geral 29 Dez (a confirmar / defeitos):**
- Defeito: o caminho repete «Ribeira Palace › Ribeira Palace» no 360 e no 3D. Rec.: corrigir no router. `TestEvidence/rounds/U-APP-TOUR/tour_media.jpg`

### Notas

## 4. Caminho no cartão a meio ecrã
![agora](screens/caminho-meio.jpg)

- **Fica:** sem título na barra, porque já está na imagem; o caminho vai numa cápsula de vidro (NB-97/98). Print com a pele antiga: vale a estrutura.
- **Comporta-se:** a subir para ecrã inteiro, passa a ser a cabeça do §3. Na raiz mostra ⌄ em vez de ‹.
- **Peças:** `TsTopBar`, `PathLineView`.
- **Código:** `Services/Runtime/Ui/Path/`
- **Editor:** 1.2.6 › The path (só leitura)
- **Dados:** nada novo
- **Prova:** print ao lado deste; `AppPathSceneTests`, `CardTopFormatsSceneTests`

### Notas

## 5. Lista do caminho
![agora](screens/caminho-lista.jpg)

- **Fica:** «O teu caminho · N páginas»; em cima onde estás, por baixo as anteriores com miniatura (NB-92/93). Print com a pele antiga: vale a estrutura.
- **Comporta-se:** desce da cabeça da página. Uma linha = uma página; separadores, Full, pontos e Animate são estados, não linhas. Máximo 20, com a raiz fixa.
- **Peças:** `TsSheet`, `TsListRow`, `PathListView`.
- **Código:** `Services/Runtime/Ui/Path/`
- **Editor:** nenhum
- **Dados:** só em memória
- **Prova:** print ao lado deste; `AppPathSceneTests`

### Notas
- **22 Dez, maqueta com a pele nova:** `_4.2_TileStories_Lab/design_review/nav_path_list.html` (4 looks). Nenhuma peça nova.
- **Decidido por ele (22 Dez, noite):** painel = o vidro normal, como os outros painéis (não opaco); título «Path history» e por baixo 2 subtítulos ao mesmo nível, «Current page» (a linha da página atual, sem o prefixo «You are here:») e «Previous pages» (muda as palavras de NB-77/93); miniatura 56 pt, cantos `--ts-radius-m`, ícone do tipo num quadrado do mesmo tamanho; a página atual mostra a miniatura; lista longa rola e desvanece em cima e em baixo onde corta. Constrói: ronda U-NAV-LIST (depois da U-GLOBALS-S), que também atualiza o texto da linha 1.2.4 «The path» do Editor (ainda diz raiz ≤ 30 %).
- **U-NAV-LIST ✓ (22 Dez):** vidro, «Path history» + «Current page»/«Previous pages», `TsListRow` opção `IconWell` + token `--ts-size-row-thumb` 56 (também nas linhas do painel da Média), `TsScroll` com desvanecer nas pontas. Em aberto: (1) no vidro normal o texto da página por baixo vê-se através das linhas e do Cancel (Playful sobretudo) → **23 Dez, depois de ver o print: ele não quer o véu opaco; o véu fica em vidro, como antes da U-GLOBALS-S (reverter a forma «panel» do `TsVeil` na lista do caminho e no painel de filtros; ronda U-VEIL-GLASS). Histórico: véu mais escuro por baixo, no dono do kit (vale para todos os painéis com véu); feito na U-GLOBALS-S (878e60b): `TsVeil` forma «panel», token `--ts-surf-veil-panel`, opaco na cor do fundo do modo (Playful escuro azul-marinho); o vidro em 97 % ainda deixava ler o texto**; (2) o desvanecer do `TsScroll` é por linha inteira, uma linha cortada a meio fica opaca → ronda do kit no `TsScroll`; (3) Playful escuro: a linha Chosen do `TsListRow` é azul cheio, a maqueta tem cartão escuro com borda azul → folha de opções do `TsListRow`; (4) `AppShellRegistrations` ainda chama à sobreposição «Your path history» (1 linha, próxima ronda que toque o ficheiro).

**Auditoria 29 Dez:** a barra principal sem deformação cumpre NB-18/55/56 (o ✦ deforma só a barra do cartão). O ar fraco e transparente vem da falha do vidro (U-KIT-GLASS-SEEN). ❓ Ele disse que devia ser opaca e deformar: pergunta aberta.

**Validação final (29 Dez, `validation/validation.md`, página https://claude.ai/artifact/1ZTcQBtKjebAD9BEpRzHmf):** a barra do cartão na app real é uma pílula plana: a R8 (`1fcac25d5`, `NavBarRule.cs:176`) mudou a omissão de `raised` para `pill` antes da resposta dele, contra a AT-250. Correção: a NB-101 e a NB-06 valem para as **duas** barras (a escolhida afunda em berço); só o ✦ aceso não deforma (NB-18). A nota de cima («a barra principal sem deformação cumpre…») está errada. Rondas novas propostas: U-NAV-CRADLE (S), U-NAV-PATH (S). Perguntas P1-P7 para ele.

**Decisões dele (29 Dez, comentários na página de validação):**
- **Barra do cartão = a da demo** («mete a app igual à demo»): berço (AT-250/NB-101); a pílula fica só como opção do kit. Ronda U-KIT-ONE-LOOK.
- **Botão do Guia, regra de uma mascote:** há sempre uma só imagem da mascote no ecrã. Mascote no ecrã (painel, Azu a andar) → o botão mostra o símbolo IA ✦; sem mascote no ecrã → o botão mostra a cara da mascote. Vale para as duas barras.
- **Barra principal:** «aqui o Unity já parece bem».

