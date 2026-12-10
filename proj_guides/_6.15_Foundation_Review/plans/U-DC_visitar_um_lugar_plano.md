# Plano Unity · Visitar um lugar (cartão + Guia no lugar) · U-DC4..U-DC21
Lei: `design_review/decisions/detail-card.md` DC-01..201 (+ as linhas DC-210.. que o Arquiteto regista da DC7). Desenho: `design_review/dc3_visitar_lugar.html` (doc vivo; secção DC7 = esta análise; prints `dc3/`). Telemóvel ao alto primeiro.
- Numeração: U-DC0..3 já existem (U-DC1 = fluxo do cartão). Este plano: U-DC4..U-DC21. U-DC11 mantém o número (marcador) mas corre depois do U-DC20.
- **Fora deste plano (DC-98):** Média (secção por dentro, visualizadores, Sub-row da Média, 3D → MD), Jogos e Visitar/«Learn more». O agente (ferramentas `list_targets`/`show`) → Ask M15: este plano entrega o contrato.
- **Barra de navegação (DC-97/118):** o `TsNavBar` como está.
- **OK dele antes de começar (limpezas entre domínios):** U-DC4 (DC-74 ✓), U-DC11 (DC-88 ✓), U-DC13 (DC-160 ✓), U-DC14 (DC-176 ✓), **U-DC15 (DC-200: registo em Services + a moldura sai do Card + `regions[]` no registo de média, dono MD) ⚠ por pedir**, **U-DC18 (o ✦ da barra principal, AppShell) ⚠ por pedir**.
- Cada bloco = uma ronda de worker: motor (dados, regras, linhas do Editor, testes) → pele → prints antes dos testes (skill `visual-check`). Testes = só os do bloco; CORE/FULL só por ordem do Arquiteto.

## Feito
| Bloco | O quê | Commit |
|---|---|---|
| ✓ U-DC4 | painel do guia e ação `"menu"` no Guia; `ActionDef.Opens`; `OverlayDef` por formato + `Cta` (DC-55, 74, 109) | 84c3db6 |
| ✓ U-DC5 | `MascotProfile`, `TsAvatarButton`, `TsPanel` CTA + Top row inset, ícone send, Gold ink (DC-57, 61, 62, 64-66, 69, 72, 73, 75, 76, 83, 93, 95, 101, 106, 107, 110, 111) | 84c3db6 |
| ✓ U-DC6 | `TsVoiceRecorder`, `TsField` 1-3 linhas, barra de perguntar levantada (DC-58, 68, 78, 81, 84, 90, 92, 99, 100, 102, 104, 112-117, 163) | 0ff9015 |
| ✓ U-DC7 | secções Guide·About·Stories·Media·Games·Visit, item Guia, Guia a flutuar, faixa do topo, herói sem Listen (DC-01..06, 10..16, 20, 31, 43, 44, 54, 56, 59, 79, 96, 97, 103, 118, 119, 142, 183) | 1c8e73b |
| ✓ U-DC8 | `GuidePanelView` em 3 sítios, `AskContextRule`, `SuggestedAsksRule`, herói a altura Half (DC-19, 21, 40, 41, 45-47, 49, 50, 67, 125, 126) | e0dc148 |
| ✓ U-DC9 | `show_block`/`show_media`, `GuideShowRule`, `GuideThread`, `CardShowMark` anel (DC-77, 85-87, 127-137) | 89854f1 |
| ✓ U-DC10 | oferta «card.ask» (DC-22, 48, 72, 138-143) | b212f14, d3c7d03 |

## Ordem que falta (dependências)
U-DC12 spike → U-DC13 luz/Live → U-DC14 leitura acesa → **U-DC15 moldura + alvos** → U-DC16 molduras do autor → U-DC17 a mão navega → U-DC18 um só Azu → U-DC19 contrato da mascote → U-DC20 Azu no cartão → U-DC11 marcador + moldura no mundo (com o WC) → U-DC21 Azu na parede (com o WC).
- O spike não trava nada (DC-227 rec.): U-DC13 nasce com o interruptor Calmo/poupança; os números do tablet só mudam omissões.
- U-DC15 é a base de U-DC16/17/20/11/21 e do M15 (agente). U-DC18 antes de U-DC20 (o Azu sai do botão). U-DC19 antes de U-DC20 (poses).

## U-DC12 · Spike: custo no tablet · S
- **Objetivo:** medir antes de escolher a técnica: cometa no contorno (`Painter2D` por frame vs material `RimSweep`), luzes a respirar (`SectionGlass`), véu com `filter: blur` sobre o painel, figura 3D do Azu por `RenderTexture`, 4 painéis Live ao mesmo tempo.
- **IDs:** DC-160 (spike primeiro), DC-154 (limiares de poupança).
- **Ficheiros:** cena e script só de DevTools (`DevTools/Spikes/LiveCostSpike`), apagáveis; nada em Runtime.
- **Dados/Editor:** nenhum.
- **Provas:** Profiler no Editor (ms CPU/GPU por técnica, 120 frames); no tablet só na DeviceBuild da véspera de uma sessão (skill `device-session`), nunca uma build só para isto.
- **Sai:** tabela ms por técnica + recomendação (técnica, limiar de poupança) no relatório.
- **Riscos:** `filter` do UITK 6.3 só desfoca o próprio elemento (não o que está por trás, DC-180): o véu desfoca o painel por baixo como elemento.

## U-DC13 · Tab App · `TsLight`, painel Live, véu vivo · L · ⚠ DC-160 ✓
- **Objetivo:** a luz dos painéis do guia passa a peça da tab App: estado Live por cima do CTA, cometa, luzes, estados, véu vivo.
- **IDs:** DC-145, 146, 150-155, 160, 161 (1.2.7 + 1.2.10), 108 (nível da voz = RMS do clip), 120, 121, 217 (efeito Cometa).
- **Ficheiros/donos:** `Card/Runtime/Sheet/Screen/Light/CardLight.cs` + `RimSweep`/`SectionGlass.shadergraph` → `Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs` (o Card passa a cliente: `SectionSheets`, `RimLightView`); `TsPanel` estado Live; `TsComet` (novo, `Painter2D` `strokeGradient`, usado também pelo rasto U-DC18); `LiveStateRule` (puro: estado → cometas, velocidade, largura pela voz); véu do `TsVoiceRecorder` (substitui o .98 da DC-112); `GuideCapsule` RMS → `TsAvatarButton.Level`. Limpeza: apagar `card_glass.png` (+ .meta) (DC-120); tolerância `CardTokens.uss` 97 → 94 (DC-121).
- **Dados:** F constantes (1 volta/9 s, 24 s, 2,4 s); A `app/design.json › panels.live_light` (Comet · Still · Off).
- **Editor:** 1.2.7 Panels › Panel · States (só leitura) Normal · CTA · Live; 1.2.10 Materials › Aurora nos dois modos + «Live light».
- **Testes:** EditMode `LiveStateRuleTests` (repouso · a ouvir · a pensar · a falar · a mostrar · oferta; Reduzir movimento; poupança), guarda de dono `TsLightOwnerTests` (só `TsLight` carrega `RimSweep`/`SectionGlass`), `UiKitGuardTests` (tolerâncias); PlayMode `LivePanelViewTests` (4 painéis declaram Live; Reduzir movimento parado), os do `SectionSheets` que já existem.
- **Prints:** painel do cartão, flutuante, Mini, oferta em Live × repouso/a ouvir/a falar × 4 estilos; véu claro/escuro.
- **Riscos:** custo (U-DC12); cores lineares no material (já resolvido no `CardLight`).

## U-DC14 · Tab App · `TsReadAlong` (leitura acesa) · M · ⚠ DC-176 ✓
- **Objetivo:** um só componente acende a frase em qualquer texto; os clientes só o aplicam.
- **IDs:** DC-175, 176, 199 (regra «a leitura acende o texto à vista: bloco, senão legendas; bolha só no chat»).
- **Ficheiros/donos:** `Services/Runtime/Ui/Components/Type/TsReadAlong.cs` (faixas `Painter2D` a partir de `TextElement.PostProcessTextVertices`, cabeça `ReadAlongRule.Head`), `ReadAlongBandRule` (puro: faixas por linha, cauda de 6 palavras 0→34 %, cabeça 46 %); clientes: `TourCaption` (sai a label por palavra), `HelloView` (sai o `<mark>`), `GuidePanelView` (linha do Mini, bolha), texto do bloco (Card); `ReadAlongPlaceRule` (Guia, puro: onde acende).
- **Dados:** A `guide.json › speech.highlight` (existe, 7.1.3).
- **Editor:** 7.1.3 › Highlight (existe; lê o componente); 1.2.4 › Read-along (look, só tokens).
- **Testes:** EditMode `ReadAlongBandRuleTests`, `ReadAlongPlaceRuleTests`, guarda `NoMarkTagTests` (nenhum `<mark` fora do componente); PlayMode `TsReadAlongViewTests` (legenda, bloco, bolha; Reduzir movimento = palavra a palavra).
- **Prints:** bloco a ser lido, legenda, Mini, HelloView × 4 estilos; tira de 3 frames.
- **Riscos:** `PostProcessTextVertices` muda com a versão do UITK: um teste fixa a API.

## U-DC15 · Moldura de câmara + alvos endereçáveis · L · ⚠ OK dele (DC-200/210..216)
- **Objetivo:** a moldura de câmara é um componente da tab App; tudo o que se pode mostrar tem um endereço único, um resolvedor e, por nó, o passo com que o visitante lá chega.
- **IDs:** DC-200, 210, 211, 213 (contrato), 215, 221, 173, 174, 196, 156, 158, 130 (sai o anel), 199 (pinch do visitante acaba o zoom do guia; os cantos ganham ao Azu).
- **Ficheiros/donos:**
  - tab App: `Services/Runtime/Ui/Components/Show/TsShowFrame.cs` (4 cantos 3 pt CTA + linha escura, 28 % do lado menor, 12-26 pt, ≥ 44 pt num ponto, ✕ suave a 1,2 s; retângulo ou quadrilátero em perspetiva) + `ShowFrameRule` (puro: cantos, forma do pormenor, «pequeno», fator de zoom = mín(0,8·L/l, 0,8·A/a, 4), caber na faixa).
  - Services: `Ui/Show/ShowTarget.cs` (caminho: ler/escrever, puro), `ShowTargetRegistry` (cada domínio regista o resolvedor do seu prefixo, como o `ActionRegistry`), `ShowNode {kind, id, name, reach, rect|quad ao vivo, details[]}`; `Reach {control: bar_item | sub_row | scroll | link | tab | sheet_stop | marker | world_move | none, anchor}`.
  - Card: `CardShowTargets` (resolve `poi:` → `s:` → `b:` → `m:` → `d:`; o `reach` de cada nó: cartão = `sheet_stop` Half, secção = `bar_item`, bloco = `scroll`, média = `link` (pré-visualização → página), pormenor = `none`); `CardShowMark` passa a pôr `TsShowFrame` (sai o `.card-hero__ring`) ou a barra dourada à esquerda (bloco, DC-156); zoom pela forma no `ZoomPanSurface` (já 1-4×).
  - Guia: `CardShowActions.show_block`/`show_media` ficam como atalhos que escrevem um caminho; ação nova `show {target, says}` no registo; `AskContext.Here` (o caminho do que está à vista).
- **Dados:** F constantes; A `app/design.json › components.show_frame` (look); A `guide.json › focus.into_pictures` (Corners, zoom when small · Corners · Bar); P alvos ad hoc só em memória.
- **Editor:** 1.2.4 Components › Show frame (look); 7.2 › Focus › Into pictures + «On a block: Gold bar» (DC-161); 7.5 › «What the guide can show» (só leitura: a árvore de alvos do lugar escolhido, gerada, › para cada casa).
- **Testes:** EditMode `ShowTargetTests` (ler/escrever, `b:`/`r:` antigos iguais), `ShowFrameRuleTests` (forma, «pequeno», fator, 44 pt, faixa), `ShowTargetRegistryTests` (prefixo desconhecido = erro com nome; resolvedor do Card com `reach` por nó), `CardShowActionsTests` (atalhos = caminho); PlayMode `ShowFrameSceneTests` (foto: cantos; pormenor pequeno: zoom e volta; pinch do visitante acaba o zoom), `GuideShowSceneTests` (existe: bloco = barra dourada).
- **Prints:** cantos em pormenor quadrado/vertical/horizontal antes e depois do zoom; barra dourada; 4 estilos; Editor 1.2.4 + 7.2 + 7.5 (escuro).
- **Riscos:** o caminho em texto pode partir com um bloco renomeado → os ids são chaves, nunca nomes; o teste de ida e volta guarda-o.

## U-DC16 · Molduras do autor: regiões nomeadas · M · ⚠ dono do esquema = MD
- **Objetivo:** o autor desenha uma vez o pormenor de uma imagem e dá-lhe nome; visitas, guia ao vivo, pontos numerados (MD-43) e hotspots usam o mesmo.
- **IDs:** DC-181, 182 (muda: `cues[] {at, target}`), 212.
- **Ficheiros/donos:** registo de média `regions[] {id, name (células de língua), rect [x,y,w,h] 0-1}` (`Services` registos de média; esquema da MD); `GuideStep.cues[] {at, target}` (`GuideScript.cs`); resolvedor `d:` lê as regiões; POI Editor: desenhador de região (arrastar um retângulo na imagem, nome por língua, ▶ mostra a moldura no Game view).
- **Dados:** `Data/media/<home>.json › items[].regions[]`; `places/<id>.json › tour.steps[].cues[] {at, target}`.
- **Editor:** 5.1 All media › uma imagem › Details (o desenhador); 3.3.7 Guide script › Spots it names = escolher da lista (nomes, nunca ids) + ▶.
- **Testes:** EditMode `MediaRegionsDataTests` (forma, recortes 0-1, nomes), `CueTargetTests` (palavra → alvo; alvo apagado = aviso com nome «x (missing)»); Editor real `RegionDrawerTests` (arrastar, nome, Undo, gravar); PlayMode `CueFrameSceneTests` (o passo de demonstração «g3» do Paço: palácio · torreão · fonte, cada palavra põe a moldura na sua região).
- **Prints:** POI Editor 5.1 com o desenhador (escuro, 620 pt e largura normal); 3.3.7 com a escolha.
- **Riscos:** o desenhador é a peça mais cara do Editor (spike dentro do bloco: IMGUI sobre a pré-visualização da imagem).

## U-DC17 · A mão navega · M
- **Objetivo:** um caminho → a lista ordenada de passos visíveis que a mão faz (toca o item da barra, rola, toca a pré-visualização, a página abre, a moldura); o mesmo para visitas do Editor e respostas do agente.
- **IDs:** DC-164, 179, 216, 218 (mão = peça da tab App), 199 (o visitante ganha: um toque salta para o fim), 123 (verificar o teste de janela real de «Bar Actions»).
- **Ficheiros/donos:** `Guide/Runtime/Rules/Show/ShowPathRule.cs` (puro: do sítio onde o visitante está até ao alvo, sobe ao ancestral comum e desce pelos `reach` dos nós; ≤ 3 passos à vista, os outros = 1.º e último + esmaecer com a etiqueta do caminho ~3 s); `Services/Runtime/Ui/Components/Show/TsDemoHand.cs` (a mão: desenho único, arco ease-out, toque cinzento); `GuideShowDirector` (toca os passos: chama o controlo real de cada `reach`).
- **Dados:** F tempos; A `guide.json › focus.hand` (On · Off) se faltar.
- **Editor:** 7.2 › The tour's movement (existe): «The hand shows the way» (On por omissão); 1.2.4 › Demo hand (look).
- **Testes:** EditMode `ShowPathRuleTests` (mesmo bloco = 0 passos; outra secção = barra → rolar; página = barra → rolar → tocar; > 3 = esmaecer; na parede = `marker`/`world_move`), PlayMode `ShowPathSceneTests` (real: a barra muda de secção, rola, a página abre, a moldura; um toque do visitante salta para o fim).
- **Prints:** tira de 4 frames do caminho; esmaecer com etiqueta.

## U-DC18 · Um só Azu · M · ⚠ OK dele (✦ da barra principal, AppShell)
- **Objetivo:** o Azu está num só sítio; os outros mostram o lugar vazio ✦; o rasto ao saltar.
- **IDs:** DC-170, 190, 191, 192, 193 (toques do lugar vazio), 199 (prioridade; o gravador traz o Azu à cabeça do painel; o contorno para enquanto o Azu voa), 217 (cometa do rasto = `TsComet`).
- **Ficheiros/donos:** `Guide/Runtime/Mascot/MascotPresence.cs` (novo, puro: casa · botão · fora · parede; prioridade painel › mostrar › Mini › flutuar › casa); `TsAvatarButton` estado Out (✦ em tinta 45 % + aro); clientes `GuideCapsule`, `CardGuideButton`, item Guia, `GuideMiniFace`, `GuidePanelView`; AppShell ✦ da barra principal: Selecionado + fecha.
- **Dados:** V sessão.
- **Editor:** nenhum (passivo, de propósito).
- **Testes:** EditMode `MascotPresenceTests` (prioridades, nunca duas caras), `AvatarBadgeRuleTests` (+ Out); PlayMode `OneAzuSceneTests` (abrir o painel do ✦: o Azu salta, o ✦ Selecionado fecha).
- **Prints:** os 6 sítios com e sem o Azu × 4 estilos; tira do salto com o cometa.

## U-DC19 · Contrato da mascote · M
- **Objetivo:** lista fixa de poses com nome; recursos; avisos; trocar de mascote sem código.
- **IDs:** DC-198.
- **Ficheiros/donos:** `Guide/Runtime/Mascot/MascotContract.cs` (puro: poses, obrigatória `idle`, recurso de cada uma); `MascotProfile` diz o clip/imagem de cada pose; controlador base + `AnimatorOverrideController` por mascote; Humanoid opcional enche as que faltam.
- **Dados:** F lista; A `app/guide.json › mascot.catalog[].poses`.
- **Editor:** 7.1.1 › Poses (uma linha por pose, cheia pelos nomes do modelo, ▶, aviso com o recurso); 9.7 › poses em falta.
- **Testes:** EditMode `MascotContractTests` (só idle obrigatória; recurso por pose), `MascotPosesDataTests`; Editor real `PosesRowTests` (▶, aviso).
- **Riscos:** os modelos de hoje têm pernas de um só osso → `sit_on` só com Humanoid ou imagem própria (data da mascote 6 jan).

## U-DC20 · O Azu no cartão · L
- **Objetivo:** Playful: o Azu sai do botão, senta-se na imagem ou fica de pé na borda; arrastar e largar; Premium: o Mini olha.
- **IDs:** DC-157, 171, 172, 177 (parte do cartão), 181 (7.1.4 On the card), 193 (toque longo, arrastar, largar ≤ 2 cm), 194, 195, 199 (só o toque longo pega no Azu; os cantos ganham), 219 (gestos na lista da tab App).
- **Ficheiros/donos:** `Guide/Runtime/Mascot/AzuPlacement.cs` (puro: borda da imagem mais perto do pormenor, nunca sobre ele nem sobre os cantos nem sobre palavras; recurso de pé); `MascotFigureView` (poses, arrastar); o gesto em `ScreenUIHit.Claim`.
- **Dados:** A `guide.json › mascot.on_card {premium, playful}`, `mascot.pick_up`; F 0,35 s, 2 cm (`Screen.dpi`).
- **Editor:** 7.1.4 › On the card (célula por Estilo); Tap on the mascot › Long press: pick up; 7.5 palavra «Drag me home».
- **Testes:** EditMode `AzuPlacementTests` (sentado, de pé, sem lugar → botão), `DropHomeRuleTests` (2 cm); PlayMode `AzuOnCardSceneTests` (sair, sentar, arrastar real, largar perto = volta).
- **Prints:** sentado / de pé / Premium olha × claro/escuro; tira do arrastar.
- **Riscos:** custo do 3D por RenderTexture (U-DC12); sem `sit_on` fica de pé.

## U-DC11 · Marcador sempre guiado + moldura no mundo · M · dono: contentor do mundo · DC-88 ✓
- **Objetivo:** o lugar escolhido a meio ecrã é cliente do `EdgeGuideRule`; a moldura de câmara num alvo da parede em perspetiva; os passos no mundo.
- **IDs:** DC-80, 87, 88, 122, 197 (parede: cantos em vez do farol), 214, C3 (fecha).
- **Ficheiros/donos:** `Wall/Runtime/Rules/World/EdgeGuideRule.cs` (+ «ecrã» = a câmara por cima do cartão); `WallShowTargets` (resolvedor `w:`: marcador/região → quadrilátero projetado por frame via `WorldLayer`; `reach` = `world_move` (virar/andar até lá, Guiar na borda) e `marker`); saem `LocatePin`, `LocateFabView`, `LocateFabRule`, a parte Locate de `CardConfigData`/`NavBarRule`, o separador `CardLocate` (+ os 3 testes ignorados, DC-122).
- **Editor:** 2.5 / 1.2.11 (nada novo: a moldura usa o look 1.2.4).
- **Testes:** EditMode `EdgeGuideRuleTests` (+ ecrã por cima do cartão), `WorldShowFrameRuleTests` (4 cantos projetados, ≥ 44 pt, na faixa); PlayMode `ChosenPlaceGuideSceneTests`.
- **Prints:** marcador à vista com cantos, fora (borda + seta), tapado pelo cartão.

## U-DC21 · O Azu na parede · L · com o WC (cliente 4)
- **Objetivo:** o Azu sai de casa e anda no plano da parede até ao lado do alvo; cantos no alvo; fora do ecrã = borda com o Azu.
- **IDs:** DC-178, 197 (Premium em casa a olhar; Playful no lugar livre mais perto), 191 (rasto na parede).
- **Ficheiros/donos:** cliente 4 do world container (`WorldSpotRule` + escada), `AzuPlacement` (parede), `MascotPresence` (parede).
- **Dados:** A `guide.json › azu.world`.
- **Testes:** EditMode lugar livre fora do modelo/regiões/etiquetas/On tap/painel; PlayMode a andar até ao marcador.
- **Riscos:** o 3D no mundo e a sessão do tablet (nada espera por ela).

## Fora daqui (entregas a outros domínios)
| ID | O quê | Dono |
|---|---|---|
| DC-08, 17, 18, 24-30, 32-35, 51 (Média), 53, 63 | Média por dentro, visualizador, Sub-row da Média, 3D com média | MD |
| DC-177/197 (3D) | ponto no 3D: o modelo vira + cantos; Azu ao lado | MD (usa `TsShowFrame` + resolvedor `p:`) |
| DC-212 (esquema) · DC-223 · DC-224 | `regions[]` no registo; página de média = modelo 1.2.8; duplicados `MediaFrame`/`TsMediaFrame`, `ZoomPanRule` no Card | MD |
| DC-213 | ferramentas `list_targets` + `show` | Guia IA · Ask M15 |
| DC-214 (Lay it on the wall) | a moldura como alvo de encaixe (MD-85/104) | WC + MD |
| DC-60, 70, 82, 89, 94 | aspeto da Sub-row na tab App | Tab App (AT) |
| DC-71 | Realce da barra = CTA | Barra (NB) `_todo` |
| DC-14 (conteúdo do pé) | «Learn more» | Visitar |
| DC-31 (conteúdo) | Jogos | Jogos |
| DC-124 | `CardGalleryTests` ~27 min | revisão de testes (Arquiteto) |
| DC-139 (frase própria por pergunta) | mais tarde, se valer a pena | Guia IA |
| DC-C1 | marcadores através da folha | WC / WP-138 |
| DC-C2 | face à mão tapa palavras | Estilos |

## Rastreio · cada ID → bloco ou dono
| IDs | Onde |
|---|---|
| 01-06, 10-16, 20, 31, 43, 44, 54, 56, 59, 79, 96, 97, 103, 118, 119, 142, 183 | ✓ U-DC7 |
| 07 (→ 41), 09 (→ 42), 42, 162, 180 | substituídas / rejeitadas (nada a construir) |
| 19, 21, 40, 41, 45-47, 49, 50, 67, 125, 126 | ✓ U-DC8 |
| 22, 48, 72, 138-143 | ✓ U-DC10 |
| 23, 52 | fechadas pela DC-118 (a barra do Unity como está) |
| 55, 74, 109 | ✓ U-DC4 |
| 57, 61, 62, 64-66, 69, 73, 75, 76, 83, 93, 95, 101, 106, 107, 110, 111 | ✓ U-DC5 |
| 58, 68, 78, 81, 84, 90, 92, 99, 100, 102, 104, 112-117, 163 | ✓ U-DC6 |
| 77, 85-87 (87 também U-DC11), 127-137 | ✓ U-DC9 (130 muda no U-DC15) |
| 91, 98, 105 | aprovações / limites (sem bloco) |
| 108, 120, 121, 145, 146, 150-155, 160, 161 (1.2.7/1.2.10), 217 | U-DC13 |
| 175, 176 | U-DC14 |
| 130, 156, 158, 161 (7.2), 173, 174, 196, 200, 210, 211, 213 (contrato), 215, 221 | U-DC15 |
| 181 (regiões), 182, 212 | U-DC16 |
| 123, 159 (→ 179), 164, 179, 216, 218 | U-DC17 |
| 147, 165, 170, 184, 190-192, 193 (toques) | U-DC18 |
| 198 | U-DC19 |
| 157, 171, 172, 177 (cartão), 181 (7.1.4), 193 (arrastar), 194, 195, 219 | U-DC20 |
| 199 | repartida: U-DC14 (leitura), U-DC15 (pinch, cantos), U-DC17 (visitante salta), U-DC18 (prioridade, gravador, contorno), U-DC20 (toque longo) |
| 80, 88, 122, 197 (parede), 214, C3 | U-DC11 |
| 178, 197 (Azu na parede) | U-DC21 |
| 201 | esta análise (DC7); os seus resultados = DC-217..224 nos blocos acima e nos donos |
| fora (tabela acima) | MD · AT · NB · Visitar · Jogos · Guia IA · WC · Estilos |
