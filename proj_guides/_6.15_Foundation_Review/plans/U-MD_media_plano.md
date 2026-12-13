# Plano Unity · Média de um lugar · U-MD0..U-MD15
Lei: `design_review/decisions/media.md` (MD-01..280 + MD-300..329; «Conjunto atual» no topo; ganha a mais recente). Desenho: `design_review/md2_media.html` › «Doc final · A Média consolidada» + rondas R13 → R1 (prints `md2_media/`, `md4_media_kit/`). Telemóvel ao alto · Premium claro primeiro.
- **Estado:** doc final validado 12 dez (MD-01..280; MD-275..280 dos comentários de 12 dez). Uma só folha decidida por ele a 12 dez (media.md › Decisões). Porta motor aberta.
- **Pacotes por bloco:** `plans/U-MD/` (como `U-DC/`): `_README.md` + `U-MD1..3` completos (fase 2a); `U-MD0`, `U-MD4..15` escritos na fase 2b (12 dez: motor completo, pele «look source: LY-MD prints when validated»; colheita = MD-319..329).
- **Cada bloco = uma ronda de worker:** motor (dados, regras puras com EditMode, serviço, linhas do Editor) → pele (vistas) → prints antes dos testes (skill `visual-check`). Testes = só os do bloco; CORE/FULL só por ordem do Arquiteto.
- **Porta motor:** com o doc final validado (aberta). **Porta pele:** com os looks + formatos (LY-MD) validados. Referência = o doc e os seus prints, nunca o Lab; tokens novos = «Unity à frente» com o ID MD.
- **Regra «reutilizar e fundir»** (Dev 12 dez, MD-311): cada bloco melhora o esqueleto que existe e funde o duplicado nele; nunca uma 2.ª versão (MD-275, MD-279).
- **Índice:** o Arquiteto aplica as linhas «Index change» de cada pacote (1.2.12 Media kit e 3.1.8 The wall's media no U-MD1; `_README.md` §4).

## Ordem dos blocos
| Bloco | O quê | Tam. | Tipo | Depende de |
|---|---|---|---|---|
| U-MD0 · Spike no tablet | peça encaixada + aba de botões em world space: legibilidade 1-4 m, alinhamento, sol, 60 fps, teto 1+1+3+1 (MD-196) | S | spike | – (não trava) |
| U-MD1 · Dados e serviço | assembly `TileStories.Media` (nível 7, MD-314); registo inteiro em `MediaRecords.cs` (estende o do U-DC16); `PlaceMediaSet` (`places/<id>.json › media`, implícito sem lista, MD-302); `app/media.json` (`app.media`) + `media-kit.json` (`media-kit`) (MD-313); `MediaService` + `IMediaPort` (Services) + `MediaState`; `Sets/` (Place · Wall; Route · Zone planeados); `PlaybackRule` (o `CardSoundRule` movido, MD-311); `CarouselRule`, `MediaHighlightsRule`, `MediaDepthRule`, `MediaKindsRule`; `MediaRecordsMove` escrito (corre no U-MD6/7, MD-303); Editor 1.2.12 (casa), 3.1.8, 5.1, 3.3.4 | L | motor | – (U-DC16 feito) |
| U-MD2 · Tab App · controlos | papéis de vidro `--ts-glass-media` · `--ts-glass-stage` · `--ts-glass-tab` (MD-312); `TsField` modo botão; `TsSegmented` Compact; `SubRowView` (poço elevado, teclas dos períodos, 2.ª linha); `TsListRow` expanded; `TsAnimatedIcon`; ícones Compose + par Ecrã ‖ Parede; `TsPictureLink` (Components/**Type**); `TsCountdownPill`; papel de efeito `celebrate` (ThemeAsset, MD-315) + `ConfettiRule`; cues `snapped` + `snap_hint` (`design.json › cues`); `GestureMap`; `FadeEdgeRule` + `FadePainter` | L | motor + pele | A1 feito (pele: A2) |
| U-MD3 · Tab App · páginas | **uma só folha:** `SheetStopRule` desce para Services.Ui, `TsSheet` dono da cabeça fina + altura livre (`DockHeadRule`, `DockHeightRule`), `PoiCardSheetView` cliente; `PageView` + `PagePlace` (= APP A7, um só nome); Sheet page + Item page; interruptor Ecrã ‖ Parede em todas as cabeças (MD-278); `CardOnWallView` cresce para anfitrião da World page (MD-311); `TsItemBar` + `ItemBarRule`; `TsOrnament` Tab + `OrnamentAnchorRule` + `CommandRowsRule` | L | motor + pele | U-MD2 |
| U-MD16 · Pontos e links | um só tipo «ponto com link» (`MediaPoint` + rect/time, `MediaRegion : MediaPoint`), `MediaPointRule`, `BacklinkRule`, `LinkCheckRule`, `ShowTargetRegistry.Nearest`, `MediaShowTargets` (m:, d:, p:), eventos link/show declarados, RegionDrawer chaveado (16a); Editor 5.1 «Points & links» + 9.6 (16b) | M | motor + Editor | U-MD1b, U-MD2a |
| U-MD4 · Galeria (4a motor `U-MD4a_go.md`: filtro, períodos sem eras, colapso, colunas, escala, pré-visualização; 4b pele) | `MediaGalleryPage`: grelha, Field-botão + painel (tipos, When, ordem), colapso, pinça (`GridDensityRule`) nos dois sítios e escala na doca (`GridScaleRule`; o zoom do visitante manda, só fica a quebra < 280 pt, MD-280), `GalleryFilterRule`, `PeriodBarRule` | L | motor + pele | U-MD1, 2, 3 |
| U-MD5 · Timeline | `TsTimeline` + `TimelineLaneRule` (Services.Ui) para Média, bloco Stories e By date (`TimelineBlockView` passa a cliente; `TimeLoupeRule` é a lupa, não a régua); escreve `TimeState`; barra interior simples (MD-318) | M | motor + pele | U-MD4, WallTime |
| U-MD6 · Item · moldura | `MediaItemPage` + `MediaItemPanel` (blocos, pontos, convites), foto, então e agora (corre `MediaRecordsMove` para o Antes/depois), Full, See through (`SeeThroughRule`), gestos; `MediaFrame` cliente do `TsMediaFrame` (DC-224); `ZoomPanRule` passa à Média e a pinça do `ZoomPanSurface` lê o `PinchRule` (W8); `CardShowMark` segue | L | motor + pele | U-MD3, 4 |
| U-MD7 · Item · tempo | vídeo, áudio (transcrição, imagem; corre `MediaRecordsMove` para o Audio Guide), animação no sítio (`AnimationViewRule`), `SegmentBarRule` sobre o `ChapterRule`; leitores e coordenadores (`CardSoundCoordinator`, `CardAudioCoordinator`) entram no `MediaService`; Mini ao sair (`CardMiniFace`) | L | motor + pele | U-MD6 |
| U-MD8 · Item · 3D e 360 | palco 30 % (`--ts-glass-stage`), Partes, Tour, giroscópio, Step in (sobre `PanoramaViewRule`, `PanoramaGyroRule`, `ModelTurntableBlockView`) | M | motor + pele | U-MD6 |
| U-MD9 · Animate | secção + página por grupo (`AnimateGroupRule`; predefinições = looks do Wall Life, animações da parede = usos do Wall Life, MD-328), Over the wall, parede a tocar na linha da cabeça | M | motor + pele | U-MD4, 7 |
| U-MD10 · World page | **porta: revisão do World container (MD-276; a lista do que a revisão entrega abre o pacote)**; voo = `WorldFlyRule` do WC (MD-329, o `FlyToWorld` E5 não existe); voo, 4 verbos (`WorldMediaRule`), ajudas e encaixe a 10 % (`SnapAidRule`, novo no WC: `SnapRule` não existe), aba no mundo, doca, cues `snapped`/`snap_hint` disparados, vitória; o Guia dá a voz (`SnapHintVoice` = cliente do Guia; aqui só os eventos) | L | motor + pele | U-MD3, 6, revisão WC |
| U-MD11 · Fora da parede | `WallViewRule` + a pergunta, relocalizar (Fit → Float), impressora (`ScrollFlyRule`), links com miniatura (comportamento do `TsPictureLink`) | M | motor + pele | U-MD10, U-MD0 |
| U-MD12 · Cartão e entradas | Best of (look do `GalleryBlockView`, ordem MD-319), blocos «uau», entradas e origens (tabela `MediaOrigin.Kind`, MD-326), `MediaShowTargets` (regista `m:` e `p:` no `ShowTargetRegistry`) | M | motor + pele | U-MD1, 6 |
| U-MD13 · Parede inteira ★ | a zona da cidade com todos os pinos, «Media · N», «Where it was» (Media passa a referir Geo) | M | motor + pele | U-MD1, Geo |
| U-MD14 · Ajuda da 1.ª vez | grupo Page help + passos por modelo de página | S | motor + pele | M5 `GuidanceCatalog` (não existe), U-MD3 |
| U-MD15 · Ronda DC | as 6 adaptações (MD-260) + DC-16/25 (barra de 6, Sub-row Off); cada peça DC tocada listada (MD-279) | M | pele | U-MD10 |

- **12 dez (líder da Média):** U-MD1 parte-se em U-MD1a (dados, `U-MD1a_go.md`) e U-MD1b (regras, fontes, serviço, Editor); MD-330..359 têm casa (Rastreio); U-MD4 tem uma porta nova: eras no Unity (MD-349). Estado vivo: `U-MD/_ledger.md`.

## Ordem, paralelo e portas
- Ordem: U-MD1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 12 → 13 → 14 → 15. U-MD0 corre quando houver tablet (não trava). U-MD1 e U-MD2 podem trocar (não dependem um do outro).
- U-MD3 é a base de todas as páginas (também DC, Histórias, Jogos). U-MD6 antes de U-MD7/8/10. U-MD10 antes de U-MD11 e da ronda DC.
- **Um dono do Unity de cada vez.** Ao lado: leituras, prints do Lab, pacotes.
- **Refactors primeiro, sem pontes:** `CardSoundRule` → `PlaybackRule` (U-MD1); `SheetStopRule` → Services.Ui e o cartão cliente do `TsSheet` (U-MD3, passo 1 verde antes de mexer na superfície); leitores e `ZoomPanRule` saem do Card no bloco que os usa (U-MD6/7); `MediaFrame` cliente no U-MD6; registos do Audio Guide / Antes/depois no bloco que muda a vista (MD-303); a Sub-row da Média sai da barra no U-MD15.

## Correções (auditoria do código, 12 dez)
| # | O plano / doc dizia | O código tem | Fica |
|---|---|---|---|
| 1 | `SnapRule` existe (MD-250) | não existe (nem `SnapAidRule`, `LayOnWallFitRule`) | `SnapAidRule` novo no WC (U-MD10) |
| 2 | `ReadAlongRule` por fazer | `Services/Runtime/Rules/Voice/ReadAlongRule.cs` (+ `ReadAlongBandRule`, `ReadAlongPlaceRule`, `TsReadAlong`) | reutilizar |
| 3 | `CueRegistry` (MD-124) | `UiCueRule` + `UiCueService`; papéis `success_sound`/`success_haptic` em `EffectRoles` | cue nova = um id (U-MD2) |
| 4 | dados das cues `app/sound.json › cues[]` (MD-124) | `design.json › cues` (`UiCueSettings`) | `design.json › cues` |
| 5 | `MediaService`, `IMediaPort`, `MediaSet`, `MediaState`, `TsOrnament`, `TsItemBar`, `PageView`, `PagePlace` | não existem | novos (U-MD1, U-MD3) |
| 6 | parede `Data/media.json` (MD-32) | a família «media» já é a dos registos (`media/<id>.json`, U-DC16) | `media-kit.json` (MD-313) |
| 7 | assembly «entre Geo e Card» (MD-30) | `Media/Runtime/` só tem `Data/` (asmref → TileStories.Data); o Card não refere o Geo | `TileStories.Media` nível 7, refere Data · Services · Services.Ui · LookKit · Wall · WallTime (MD-314) |
| 8 | «4.6 Media viewer», «5.2 The presentation» (MD-31) | 4.6 = Card Controls (linha «Picture viewer · Video player»); 5.2 = Media looks (grupo «The presentation», «Picture viewer», «The video player's options») | estas linhas passam ao 1.2.12 (entradas `moved`) |
| 9 | 1.2.8 «um UXML por modelo + PageTemplate (ScriptableObject)» (coluna unity do índice) | decisão FX 2 e APP A7: C# | `PageView` + `PagePlace` em C# (Index change, U-MD3) |
| 10 | a doca = `TsSheet` + `SheetStopRule` (MD-191, 264) | duas folhas: `TsSheet` (Services) e `PoiCardSheetView` (Card, `SheetStopRule` no Card, sem `TsSheet`) | uma só folha (Dev 12 dez): U-MD3 |
| 11 | `TsPictureLink` em `Components/Text` (MD-205) | a pasta é `Components/Type/` | `Components/Type/TsPictureLink` |
| 12 | `app/effects.json › celebration` (MD-144) | não existe; efeitos = `EffectRoles` + papéis no ThemeAsset | papel `celebrate` (MD-315) |
| 13 | «nenhuma regra da Média tem teste» (doc final g) | existem `MediaRulesTests`, `AudioMediaTests`, `VideoMediaTests`, `MediaRegionsDataTests`, `MediaSourceTests`, `PanoramaBlockViewTests`, `GeneratedModelAndPanoramaTests` (Card), `CardMediaLibrary*Tests`, `PinchRuleTests`, `GlassRoleGuardTests` (Services) | guardas a manter verdes; as regras novas trazem os seus |
| 14 | OpenFromOrigin novo (MD-273) | `UiEffects.OpenFromOrigin` / `OpenFromOriginWhenLaidOut` / `CloseToOrigin` (FX) | só chamar |
| 15 | `PinchRule` = W8 por fazer | existe (`Services/Runtime/Ui/Shared/PinchRule.cs`), só o `WallPanelView` o usa; `ZoomPanSurface`/`ZoomPanRule` têm pinça própria | juntar no U-MD6 |
| 16 | `MediaFrame` cliente do `TsMediaFrame` (DC-224) | por fazer: o `TsMediaFrame` só aparece na galeria de componentes | U-MD6 |
| 17 | «Card on the wall» / World page nova | existe `Card/Runtime/OnWall/World/CardOnWallView.cs` (cliente do WC) | cresce para anfitrião da World page (U-MD3, MD-311) |
| 18 | uma reprodução de cada vez = nova (MD-27) | `CardSoundRule` + `CardSoundCoordinator` + `CardAudioCoordinator` + `MiniPlayerRule`; `PictureLuminance` (MD-04) existe | `PlaybackRule` (U-MD1) e coordenadores no `MediaService` (U-MD7); `PictureLuminance` reutilizado |
| 19 | aba e disco ⌃ em `--ts-glass-over` (MD-251, 167) | `GlassRoleGuardTests` proíbe `--ts-glass-over` como enchimento | papel `--ts-glass-tab` (MD-312); `Roles` ganha media · stage · tab |
| 20 | MD-266 todo «fora · DC» | o estado `PageControls` da cabeça é do `TsSheet` | estado da cabeça no U-MD3; o Read along fica DC |
| 21 | `SnapHintVoice` no U-MD10 | MD-123 é do Guia | U-MD10 só dá os eventos; a voz = Guia |
| 22 | `TsNavBar` passa a `Navigation/` (APP A4) | está em `Components/Nav/` | fica em `Nav/` |
| 23 | «In the world» | dois nós: 1.2.11 (app) e 2.5 (parede) | escrever sempre número + nome |
| 24 | 3.3.4 e 5.1 «the Media Library window» (coluna unity) | não existe janela; o `RegionDrawer` (3.3.6) existe | `MediaKitRows` + `RegionDrawer` (Index change) |
| 25 | `item.item_bar` em `app/media.json` (doc final f) | o 1.2.8 Item page já tem a opção (MD-247) | uma casa: `design.json › templates` (MD-304) |
| 26 | migrações dos registos num passo do migrador | o `WallDataMigrator` migra um ficheiro de cada vez, não cria ficheiros | `MediaRecordsMove` (como `WorldDocumentMove`), MD-303 |
| 27 | o item sem o ícone da parede (MD-229) | MD-278 (12 dez): o interruptor em todas as cabeças | MD-278 ganha (U-MD3) |
| 28 | U-MD1: `gallery.single_opens` On (MD-109) | MD-131 (mais recente): Off por omissão | corrigido no U-MD1 (código + linha do Editor) |
| 29 | U-MD1: `MediaPart` só com nome | Partes precisam de `nodes`, `color`, `text` (MD-12, 56) | o U-MD8 acrescenta os campos |
| 30 | «FX FlyToWorld (E5)» (MD-195) | não existe; o FX só tem efeitos de ecrã | `WorldFlyRule` do WC (MD-329, porta U-MD10) |
| 31 | régua de zoom dos períodos = nova | `TimeLoupeRule` existe mas é a lupa; `TimeStop`, `TimeHighlight.zoom`, `GalleryOrderRule`, `DepictsRule`, `TimeState` existem | reutilizar os dados do Tempo (MD-327); sem `moments[]` |
| 32 | animações com ficheiros e orçamento próprios (MD-79, 199) | Wall Life (`WallLifeDocument`, `WallLifeDirector`, `WallLifeLookRule`) + `EffectBudgetRule` | predefinições = looks, parede = usos (MD-328) |
| 33 | `CardMiniFace` livre para a face Média | editado na árvore pelo dono atual do Unity (12 dez) | U-MD7 / U-MD15 partem da versão dele |
| 34 | a zona da cidade (MD-15, 39) | o Geo só tem `WallGeoreference` + `GeoSiteHost`; `ZoneData` = secções da parede | U-MD13: só a camada da Média (`IZoneSurface`); a vista da zona é do Geo |
| 35 | `GuidanceCatalog` para a ajuda (MD-240) | não existe (M5); existem `UnpromptedRule`/`UnpromptedRegistry`, `AppUnprompted`, `TsDemoHand`, `GuideShowDirector` | U-MD14 espera o M5 |

## Fora daqui (entregas a outros domínios)
| ID | O quê | Dono |
|---|---|---|
| 78, 105 (Compose) | a página Compose | Álbum |
| 122, 220, 238 (Games) | «Put it in place» com níveis; página do jogo | Jogos |
| 219, 238 (Stories) | a página da história no mesmo esqueleto | Histórias |
| 123, 162, 177, 239, 259 | voz do encaixe, 1.ª vez na parede, paragens da visita | Guia |
| 126, 188, 189 | docs do WC, Lugar no mundo, Zonas, `w:` com filho | WC / WM |
| 200, 211 | o 1.º toque e as abas do On tap | On tap (OT) |
| 213, 237, 193 | About na doca, Read along (o conteúdo; o estado da cabeça, MD-266, é do U-MD3) | DC |
| 228 | barra de 6, Visit no About | NB / DC |
| 170 (auditoria) | as bandas brancas fora da Média (`.ts-composed__fade`, `TsChipRow`, `TsTopBar`, `OpenSectionView`; a regra entra no U-MD2) | DC / tab App |
| 146, 165, 183, 204, 225, 245, 262 | listas «para outros domínios» | os domínios nomeados |

## Rastreio · cada ID → bloco ou dono (verificado por script: 0 IDs sem casa)
| IDs | Onde |
|---|---|
| 180, 210 | U-MD0 |
| 17, 19, 24, 25, 26, 27, 28, 29, 30, 31, 32, 38, 81, 109, 111, 113, 114, 244, 270, 273, 300, 302, 303, 311, 313, 314, 317 | U-MD1 |
| 02, 04, 20, 100, 137, 144, 148, 154, 155, 166, 167, 168, 169, 170, 184, 185, 186, 187, 205, 241, 277, 305, 306, 307, 308, 312, 315, 316 | U-MD2 |
| 59, 65, 82, 95, 125, 145, 164, 174, 182, 191, 194, 198, 203, 223, 226, 227, 247, 251, 253, 257, 264, 266 (estado da cabeça), 267, 278, 301, 304, 309, 310 | U-MD3 |
| 05, 51, 75, 99, 103, 107, 115, 120, 127, 128, 129, 130, 131, 133, 134, 147, 149, 150, 248, 268, 280, 322, 323, 327 | U-MD4 |
| 06, 07, 21, 318 | U-MD5 |
| 03, 22, 33 (pele, após formatos), 41, 42, 43, 44, 60, 62, 66, 71, 72, 84, 96, 98, 101, 110, 118, 136, 151, 230, 233, 254, 272, 320, 321 | U-MD6 |
| 10, 11, 23, 35, 64, 73, 83, 97, 102, 116, 119, 138, 139, 140, 153, 231, 274, 324 | U-MD7 |
| 12, 14, 48, 56, 132, 252 | U-MD8 |
| 68, 79, 80, 199, 236, 255, 256, 263, 265, 328 | U-MD9 |
| 54, 85, 104, 121, 124, 161, 171, 173, 179, 196, 216, 221, 229, 243, 249, 250, 276 (porta), 329 | U-MD10 |
| 176, 195, 206, 207, 234, 325 | U-MD11 |
| 112, 141, 142, 143, 156, 319, 326 | U-MD12 |
| 15, 39, 53 | U-MD13 |
| 240, 242 | U-MD14 |
| 258, 260, 275, 279 | U-MD15 (275 e 279 = regra de todos os blocos; a lista das peças DC tocadas fecha aqui) |
| 78, 105, 122, 123, 126, 146, 162, 165, 177, 183, 188, 189, 193, 200, 204, 211, 213, 219, 220, 225, 228, 237, 238, 239, 245, 259, 262 | fora (tabela acima) |
| 01, 50, 152, 181, 201, 202, 222, 224, 246, 261, 269 | processo / registo (nada a construir) |
| 08, 09, 13, 16, 18, 34, 36, 37, 40, 45, 46, 47, 49, 52, 55, 57, 58, 61, 63, 67, 69, 70, 74, 76, 77, 86, 87, 88, 89, 90, 91, 92, 93, 94, 106, 108, 117, 135, 157, 158, 159, 160, 163, 172, 175, 178, 190, 192, 197, 208, 209, 212, 214, 215, 217, 218, 232, 235, 271 | substituídas (nada a construir; ver a linha que as substitui) |
| C1 | feito |
| 330, 331, 332, 333, 346 (dados), 348, 350, 351, 352, 353, 354, 355, 356, 357 (dados) | U-MD1a (`U-MD1a_go.md`) |
| 282, 283, 289, 337, 338, 340 (ecrã), 349 (porta das eras) | U-MD4 |
| 339 | U-MD5 |
| 281, 286 | U-MD6 |
| 287, 288, 343, 347 (Mini), 357 (Editor «New look…») | U-MD7 |
| 345 (pele) | U-MD8 |
| 358 | U-MD9 (+ lugar na barra no U-MD15) |
| 340 (doca) | U-MD10 |
| 346 (listas) | U-MD4, U-MD12 |
| 284, 342 | U-MD3 |
| 285, 334, 341, 345 (ícone) | U-MD2 |
| 347 (peças do Guia) | U-MD15 |
| 335, 336 | todas as peles (regra) |
| 344 | LY-MD 2b (estudo; a escolha entra no U-MD6) |
| 359 | registo (casas corrigidas) |
| 360, 361 | U-MD1a (como construído) |
| 362, 363, 364 | U-MD1b (`U-MD1b_go.md`) |
| 365-380 | U-MD1b (como construído) |
| 381-386 | U-MD2a (`U-MD2a_go.md`); U-MD2b = a pele do U-MD2 |
| 387-393 | LY-MD 2b (à espera da validação) → U-MD2b / U-MD3b / U-MD6 |
| 394-397 | U-MD2a (como construído) |
| 398-402 | U-MD3a (`U-MD3a_go.md`); U-MD3b = a pele do U-MD3 |
| 403-416 | MD17 → U-MD16a/16b + peles (MD-416) |
| 417-422 | U-MD3a (como construído) |
| 423-429 | U-MD16a (`U-MD16a_go.md`); U-MD16b = Editor 5.1 Points & links + 9.6 |
| 430-436 | U-MD16a (como construído, 9e4fca1) |
| 437-445 | U-MD16b (`U-MD16b_go.md`) |
| 446-452 | U-MD4a (`U-MD4a_go.md`); U-MD4b = a pele do U-MD4 (depois do LY-MD 2b + MD-388); eras depois da porta (MD-349) |
| 453-459 | U-MD16b (como construído, d1021ca) |
| 460-465 | U-MD4a (como construído, 970ac03; TI-06 no Tempo) |
| 466-474 | U-MD8a (`U-MD8a_go.md`); U-MD8b = a pele do U-MD8 |
| 475-492 | MD18 (aceite 12 dez noite) → U-MD6a (motor: 476 lugares, 484/485 toque, 488 estado) + U-MD6b/2b peles; 492 → Tempo |
| 493-498 | U-MD8a (Arquiteto/como planeado) |
| 499-519 | MD19 (aceite; 514 → opção D, 515 desenho do MD20) → U-MD6a (506 motor, 514-518 dados) + U-MD15 (Guia) + U-MD6b |
| 520-530 | U-MD6a (`U-MD6a_go.md`); U-MD6b = a pele do U-MD6 |
| 531-538 | MD20 Guia (Mini ‹ dobra · ⌃ abre, Mini da visita, `GuideShowRule.Fold`, ordem DC-199) → U-MD15 |
| 539-545 | MD20 caminho → U-AP1 (AppShell, NB-60..84; `../U-AP1/U-AP1_go.md`); 545 construído no U-MD6a |
| 546-554 | U-AP1 (leituras do líder; 554 → U-MD6b: tipo · data na 1.ª linha do painel) |
| 555-560 | U-MD7a (`U-MD7a_go.md`); U-MD7b = a pele do U-MD7 |
- Um ID pode aparecer noutro pacote como «em parte» (ex.: MD-124 cues no U-MD2, disparo no U-MD10; MD-229 e MD-280 citados no U-MD3); a casa é a desta tabela.
