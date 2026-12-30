# Nav bar e caminho · plano por rondas (v2, 30 Dez)
Estado: maqueta
As duas barras de baixo (principal e do cartão) e o caminho no topo das páginas. O aspeto das peças é da tab App (`../app-tab/_app-tab.md`); aqui só o que é da navegação. Histórico: `arquivo/decisions.md` (NB) e o seu apêndice; validação de 29 Dez: `validation/validation.md`.

**Cores:** <b style="color:#1d4ed8">Decidido</b> = pelo developer (id ou data) · <b style="color:#b91c1c">Aberto</b> · <b style="color:#15803d">Rec.</b> = a recomendação.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`, e cola o print por baixo. Sem nota = fica como está.

**O fluxo do visitante:** 1) na parede, barra principal Explore · ✦ Guide · You › 2) toca num lugar → cartão a meio ecrã, barra do cartão neutra › 3) toca numa secção → o disco sobe, a barra afunda, a página salta para lá › 4) abre uma página (galeria, item, vista cheia) → o caminho aparece a partir do 3.º nível › 5) ‹ volta uma página, premir ‹ abre a lista, um nome salta para lá, ✕ esvazia e volta à parede com o marcador escolhido.

## Ronda U-NAV-CRADLE · a barra do cartão em berço, ao vivo (S, aberta)
![barra do cartão, escolhida](validation/img/01_barra_cartao_escolhida.jpg)
- <b style="color:#1d4ed8">Decidido (29 Dez, «mete a app igual à demo»):</b> a barra do cartão é a da demo, em berço (AT-250, NB-06, NB-101: a escolhida sobe num disco cheio, a barra afunda −1); a pílula fica só como opção do kit. Construído na U-KIT-ONE-LOOK (`CardNavBarSettings.indicator` apagado).
- Falta: a barra do cartão só lê a Deformação ao reabrir o cartão → seguir ao vivo como a principal (U-NB-CHK 09 Dez); Premium escolhido sem o aro duplo + halo (NB-57/59, `nb2/final_*.jpg`); prints reais 1-3 do `validation/validation.md` §7 nos 4 looks.
- Dono: `Services/Runtime/Ui/Components/Nav/TsNavBar.cs`, `NavBarLookRule`.

## Ronda U-NAV-PATH · o caminho certo (S, aberta)
![caminho na app](validation/img/06_caminho.jpg)
- Nome repetido «Ribeira Palace › Ribeira Palace» no 360 e no 3D (`TestEvidence/rounds/U-APP-TOUR/tour_media.jpg`; parte na U-MD-TIDY). <b style="color:#15803d">Rec.:</b> corrigir no router (`RouterRule.Crumb`).
- 2.ª linha da lista com tipo · detalhe; linha atual no Playful escuro (cheia de azul vs cartão escuro de borda azul da maqueta) → folha de opções do `TsListRow`; provar a NB-95 com o print 5; prints 4-10 do §7 da validação.
- Também: o desvanecer do `TsScroll` é por linha inteira (uma linha cortada fica opaca) → dono `TsScroll`; `AppShellRegistrations` ainda chama à sobreposição «Your path history» (1 linha).

## Ronda U-CARD-PAGES · galeria e vista cheia no caminho (M, do Cartão, depois da U-KIT-LAYERS-2)
- <b style="color:#1d4ed8">Decidido (30 Dez):</b> a galeria e a vista cheia passam à camada de páginas da app, sempre páginas novas no caminho; ‹ funciona sempre da mesma maneira. Tocar na imagem ou no modelo de topo do cartão abre a página do item da Média.
- <b style="color:#1d4ed8">Decidido (29 Dez 23h, A):</b> página cheia sobre o cartão = o cartão fica escondido por baixo; a página entra no caminho pelo seu endereço.

## Rondas de outros domínios que tocam a navegação
- **Pesquisa:** <b style="color:#1d4ed8">Decidido (22 Dez):</b> os resultados do Find entram no caminho como um tipo novo de página, «results» (U-KIT-SCAN F18); constrói-se com o domínio da Pesquisa.
- **U-CL-SHELL:** Explore abre vazio, sem barra principal e sem ✕/‹ (`validation/img/09_explore_base.jpg`). <b style="color:#1d4ed8">Decidido (29 Dez):</b> página Explore = a da demo (esqueleto Lista); ícone Explore = binóculos da app.
- **R8b:** «Media» some da barra do cartão no Full escuro (`NavBarRule.Entries` / `MediaService`), a investigar.

## Por decidir (validação 29 Dez, §9)
- <b style="color:#1d4ed8">Ele (29 Dez):</b> barra principal «aqui o Unity já parece bem». <b style="color:#b91c1c">Aberto (P1, P6):</b> se isto fecha também a deformação e a largura. <b style="color:#15803d">Rec.:</b> P1 manter a NB-18 (o ✦ aceso em repouso não deforma; o berço aparece com uma escolhida); P6 a largura da maqueta, com a margem da barra do cartão.
- <b style="color:#b91c1c">Aberto (P3):</b> cor das palavras: «todas na cor da secção» (§1) vs AT-83 «as não escolhidas no tom do ícone». <b style="color:#15803d">Rec.:</b> todas na cor da secção, mínimo 4,5:1.
- <b style="color:#b91c1c">Aberto (NB-99):</b> pede 7:1 nas palavras; com o vidro, ~4 a 5,5:1 nos looks claros (estimativa, pior na parede escura). <b style="color:#15803d">Rec.:</b> mínimo 4,5:1 e escurecer só as cores que não chegam; 7:1 obrigava a barra a ser quase opaca.
- <b style="color:#b91c1c">Aberto (P4):</b> secções da barra: o print tem Guide · About · Stories · Media · Games · Visit; a MD-228 diz Guide · About · Media · Animate · Stories · Games (Visit no fim do About). <b style="color:#15803d">Rec.:</b> a lista de hoje até existir o Animate; depois a MD-228 (refazer o print; ver a Média §18).
- <b style="color:#b91c1c">Aberto (P5):</b> altura do ✦: o Arquiteto (19 Dez) seguiu a maqueta medida, disco ✦ de 48 a subir 16 pt acima da barra de 56, com «Guide» visível por baixo (29 pt empurrava o painel do Guia e o Mini). <b style="color:#15803d">Rec.:</b> confirmar 16 pt; a app bate com a maqueta.
- <b style="color:#b91c1c">Aberto (P7):</b> texto meio visível por baixo do caminho ao rolar. <b style="color:#15803d">Rec.:</b> aceitar (o ponto automático foi escolha dele).

## Construído
- U-NAV-CRUMB (3a4a707): `PathCrumbFitRule.ShownFrom = 3`; nomes inteiros quando não cabe. U-KIT-PAGE: `PathPage` é a única ponte página ↔ caminho. U-NAV-LIST (a10d5eb): a lista com a pele nova. U-VEIL-GLASS: o véu da lista volta a vidro. U-KIT-ONE-LOOK (29 Dez): berço no cartão e a regra de uma mascote (`GuideButtonRule`). U-OT2: brilho Playful no canto, fio Premium fecha uma vez, halo AT-25 no CTA escolhido, 3 estados de botão (AT-22).
- <b style="color:#1d4ed8">Decidido (29 Dez):</b> **regra de uma mascote** no botão do Guia, nas duas barras: há sempre uma só imagem da mascote no ecrã; mascote no ecrã (painel, Azu a andar) → o botão mostra o ✦; sem mascote → a cara da mascote.

## 1. Barra do cartão
![agora](screens/barra-cartao.jpg)

- **Fica:** a escolhida sobe num disco cheio da cor da secção e a barra afunda por baixo (NB-101, AT-250). O Guia tem a cara do Azu explorador (ou o ✦, pela regra de uma mascote), com a luz do CTA, e não deforma a barra. Compacta: 56 px de altura, disco 50, ícones 20, Azu 38, palavra a 2 px do ícone; corpo de vidro (AT-267).
- **Comporta-se:** abre neutra, sem nada escolhido. Tocar salta para a secção. A Média abre a Sub-row por trás da barra. Todas as palavras têm a cor da secção (P3 aberta); a escolhida vai a negrito.
- **Cores:** Guide dourado · About verde-azulado · Stories sépia · Media azul · Animate magenta · Games vermelho-coral · Visit verde (AT-66).
- **Peças:** `TsNavBar`, `TsAvatarButton` e `SubRowView` da tab App. A mesma peça serve as duas barras.
- **Código:** `4_Components/Nav/TsNavBar`, `NavBarShapeRule`
- **Editor:** 4.2 Sections · 1.2.5 › Navegação
- **Dados:** secções do cartão (máx. 6 na barra)
- **Prova:** print ao lado deste nos 4 looks; `CardFlowSceneTests`, `TsFieldNavBarTests`, `PoiCardNavBarSceneTests`

![looks](screens/barra-cartao-looks.jpg)

### Notas

## 2. Barra principal
![agora](screens/barra-principal.jpg)

- **Fica:** Explore · ✦ Guide · You. O ✦ é maior, a dourado, e em repouso não deforma a barra (NB-18/55/56); uma escolhida (Explore, You) afunda em berço como no cartão (NB-06, NB-101). O corpo é a superfície n1 da tab App §1. Print da V12: as medidas e o vidro são os do §1.
- **Comporta-se:** neutra ao abrir. Com a conversa aberta, o ✦ passa a CTA + Selecionado. «Through time» fica por cima, no canto.
- **Peças:** `TsNavBar`, `TsIconButton` da tab App.
- **Código:** `4_Components/Nav/TsNavBar`
- **Editor:** 1.2.5 › Navegação · 1.3.4 Main AR screen
- **Dados:** nada novo
- **Prova:** print ao lado deste nos 4 looks; `MainScreenSceneTests`

![looks](screens/barra-principal-looks.jpg)

### Notas

## 3. Caminho na cabeça da página
![agora](screens/caminho.jpg)

- **Fica:** título e, por baixo, «Home › lugar › … › anterior». A página atual nunca aparece no caminho (NB-79/80). Print com a pele antiga: vale a estrutura, o aspeto é o da tab App §4.
- **Comporta-se:** só aparece a partir do 3.º nível (NB-95). ✕ esvazia o caminho e volta à base. ‹ volta uma página; premir longo abre a lista (NB-85/90). Tocar num nome salta para lá. Na página de item o tipo · data vai na 1.ª linha do painel (MD-572) e, só no ecrã inteiro, na linha de baixo da barra (`TsTopBar.Spare`).
- **Quando não cabe** (<b style="color:#1d4ed8">decidido 22 Dez</b>, muda NB-79): perde nomes inteiros, nunca corta a meio da palavra: «Home › … › página anterior». Primeiro saem os do meio (viram «…»); «Home» e a página anterior ficam sempre; se nem a anterior cabe inteira, só então ela leva reticências no fim. A mesma regra dos botões (`_app-tab.md`). Dono: `PathCrumbFitRule`.
- **Quem escreve no caminho:** só a peça do kit `PathPage` (`Services/Runtime/Ui/Screens`). Cada esqueleto de página compõe uma; a página faz uma chamada `Open(endereço, tipo, origem)` e a peça visita, guarda o estado ao sair (scroll e peças; a página junta o que é só dela) e repõe-no ao voltar (‹, premir longo, nome no caminho). Este domínio é dono do caminho e do seu aspeto (router, cabeça, lista); o kit é dono da ponte página ↔ caminho. Ninguém chama `Visit`/`Keep`/`PageReturned` à mão (guarda `kit_lint` §10).
- **Peças:** `TsTopBar` da tab App, `PathLineView`.
- **Código:** `Services/Runtime/Ui/Path/`, `AppShell` (`RouterRule`, `AppRouter`)
- **Editor:** 1.2.6 › The path (só leitura)
- **Dados:** só em memória, nunca gravado
- **Prova:** print ao lado deste; `AppPathSceneTests`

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

- **Fica** (<b style="color:#1d4ed8">decidido 22 Dez, noite</b>; maqueta `_4.2_TileStories_Lab/design_review/nav_path_list.html`, 4 looks): painel = o vidro normal, como os outros painéis; título «Path history» e por baixo 2 subtítulos ao mesmo nível, «Current page» (a linha da página atual, sem «You are here:») e «Previous pages» (muda as palavras de NB-77/93); miniatura 56 pt (`--ts-size-row-thumb`, `TsListRow` opção `IconWell`), cantos `--ts-radius-m`, ícone do tipo num quadrado do mesmo tamanho; a página atual mostra a miniatura; lista longa rola e desvanece em cima e em baixo (`TsScroll`).
- **Comporta-se:** desce da cabeça da página. Uma linha = uma página; separadores, Full, pontos e Animate são estados, não linhas. Máximo 20, com a raiz fixa.
- **Véu:** <b style="color:#1d4ed8">decidido 23 Dez</b> (depois do print): vidro, não opaco. No Playful escuro o texto da página ainda se lê através (`validation/img/08_lista_caminho.jpg`) → vidro visto da U-KIT-LAYERS-2.
- **Peças:** `TsSheet`, `TsListRow`, `PathListView`.
- **Código:** `Services/Runtime/Ui/Path/`
- **Editor:** nenhum (a linha 1.2.4 «The path» ainda dizia raiz ≤ 30 %: confirmar que a U-NAV-LIST a atualizou)
- **Dados:** só em memória
- **Prova:** print ao lado deste; `AppPathSceneTests`

### Notas
