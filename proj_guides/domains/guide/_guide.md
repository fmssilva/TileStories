# Guia / Azu · plano por rondas (v2, 30 Dez)
Estado: o painel, a voz, as visitas e os «shows» construídos (U-DC*, M5a); o Azu no mundo é cliente do contentor desde a U-CL-GUIDE-WORLD; o Ask ainda não responde. Antes deste doc as decisões viviam em `_4.2_TileStories_Lab/design_review/decisions/detail-card.md` (DC), `guide-voice.md` (GV), `wall-panel.md` (WP) e `domains/world-container/_world-container.md` (§). O estudo do Guia IA (29 Dez, fontes, 6 dimensões, custos): `study/study.md`.

**Cores:** <b style="color:#1d4ed8">Decidido</b> = pelo developer (id ou data) · <b style="color:#b91c1c">Aberto</b> · <b style="color:#15803d">Rec.</b> = a recomendação.

**O fluxo do visitante (Ask, alvo dos testes 25-31 Jan):** 1) toca no ✦ › 2) o painel abre com o convite, «TRY ASKING», até 3 perguntas sugeridas e o campo › 3) escreve ou toca numa sugestão › 4) a resposta vem só da biblioteca da parede, falada (voz do Azure) e escrita, com a linha «De: <lugar · bloco>» que abre o sítio e até 2 seguimentos › 5) se fala de um lugar, a moldura dourada mostra-o na parede, o Azu vai ao lado e o painel dobra no Mini «Showing you» › 6) sem rede: «Não consigo chegar à internet; encontrei isto na app» + ligações da pesquisa local.

## Rondas do Ask até 20 Jan (do `study/study.md` §4; o Ask hoje guarda a pergunta e mais nada, `GuidePanelHost.cs:293`)
| # | Ronda | O quê | Tamanho | Unity | Quando | Depende de |
|---|---|---|---|---|---|---|
| 1 | **U-GUIDE-PROXY** | Worker `/ask` (Claude, SSE, prompt com persona + regras + biblioteca em cache), `/voice-token`, token de sessão, limites, teto de gasto; testes do servidor com respostas gravadas | S | não | 30 Dez-3 Jan | chave Anthropic criada por ele (D1, D2) |
| 2 | **U-GUIDE-EVAL** | 50 perguntas PT + EN (adulto, criança, fora do tema, armadilhas «inventa uma data») e o guião que as corre no proxy; relatório Haiku vs Sonnet | S | não | 2-5 Jan | 1; textos do Panorama (ou LivingRoom como ensaio) |
| 3 | **U-GUIDE-ASK-KIT** | peças novas no kit com demo e omissão: `TsSourceLine`, cartão de ligação, estado «a responder» do `TsBubble`; o painel do Guia só com peças do kit, sem argumentos de aspeto; superfície opaca e teto 40 %; cabeça «Answering you…»; limpa as 18 linhas da baseline | M | sim | 6-8 Jan | a limpeza do kit (U-KIT-LAYERS-2; a cabeça do painel é peça da U-KIT-SKELETONS) |
| 4 | **U-GUIDE-ASK-1** | `AskTransport`, `AskTurnRule`, `AskClient`; `GuidePanelHost` liga pergunta → resposta → conversa → voz; citações e fontes; offline por `POISearchIndex`; biblioteca gerada pelo menu do Editor; linhas do Editor (persona, fontes, servidor); painel dev sem chaves | M | sim | 8-11 Jan | 1, 3 |
| 5 | **U-GUIDE-ASK-SHOW** | `AskToolRegistry` com `show_place` / `show_block` / `show_links`, ids validados, dobra no Mini «Showing you», o Azu vai ao lado | S | sim | 12-13 Jan | 4 |
| 6 | **Tablet (14 Jan)** | sessão no aparelho: rede da sala, primeira palavra, voz das respostas, offline, criança | — | build | 13-14 Jan | 4, 5; `device-session` |
| 7 | **U-GUIDE-MIC** (opcional) | perguntar falando: backend Android do `ITranscriber`, pedido de micro e caminho «recusado» | S/M | sim | 15-16 Jan | D6 |
| 8 | **U-GUIDE-FIX** | correções da sessão de 14 Jan e da avaliação | S | sim | 16-19 Jan | 6 |

![painel do Guia com conversa](../../../TestEvidence/review_29dez/img/app-03.jpg)
- <b style="color:#b91c1c">Aberto (D1, ronda 1):</b> chaves só no servidor já para os testes (o mínimo do PUB de Fevereiro passa a Janeiro). <b style="color:#15803d">Rec.:</b> sim, Cloudflare Worker grátis; o tablet nunca guarda as chaves de Claude nem de Azure. Muda o `_6.0` §9.
- <b style="color:#b91c1c">Aberto (D2, ronda 1):</b> criar a chave Anthropic e um teto de gasto. <b style="color:#15803d">Rec.:</b> criar já, teto 20 USD/mês (os testes custam ~2 USD com Haiku).
- <b style="color:#b91c1c">Aberto (D3, ronda 2):</b> modelo. <b style="color:#15803d">Rec.:</b> Claude Haiku 5.5; Sonnet só se o Haiku falhar a avaliação PT-PT (confirmar o id do Sonnet: os docs dizem `claude-sonnet-5-5`, o atual é `claude-sonnet-5-6`, mesmo preço).
- <b style="color:#b91c1c">Aberto (D4, ronda 4):</b> conhecimento geral fora da biblioteca. <b style="color:#15803d">Rec.:</b> desligado para crianças; nos adultos ligado, com a etiqueta «conhecimento geral» e nunca com datas, nomes ou números fora da biblioteca.
- <b style="color:#b91c1c">Aberto (D5, ronda 4):</b> falar as respostas. <b style="color:#15803d">Rec.:</b> sim, por omissão, com a voz do Azure da visita; desliga-se com o mudo do Mini; sem chave nova nas Definições até depois dos testes.
- <b style="color:#b91c1c">Aberto (D6, ronda 7):</b> perguntar falando nos testes. <b style="color:#15803d">Rec.:</b> não; só escrever e tocar nas sugestões (mais uma autorização, mais um consentimento, mais um risco no tablet).
- <b style="color:#b91c1c">Aberto (D7):</b> ordem do Unity. <b style="color:#15803d">Rec.:</b> as rondas 3-5 (6-13 Jan) logo depois da limpeza do kit e antes de U-MARK-PLACE / U-WL-STAGE; se não couber, marcadores e vida da parede vão para depois dos testes e o Ask fica.
- <b style="color:#b91c1c">Aberto (D8, ronda 2):</b> textos PT + EN dos lugares do Panorama (hoje 1/36 com cartão). <b style="color:#15803d">Rec.:</b> fechar até 5 Jan, para a avaliação correr sobre a parede verdadeira; sem eles o Ask só diz «não sei».
- <b style="color:#b91c1c">Aberto (D9):</b> o que fica fora até depois dos testes. <b style="color:#15803d">Rec.:</b> a foto da câmara para o modelo, o painel de contexto GU1 completo, o M5b e os percursos pelo agente.
- Riscos: o dono único do Unity (as rondas 3-5 e 7-8 competem com marcadores, regiões e vida da parede).

## Defeitos e escolhas do Guia (revisão 29 Dez; o painel na U-GUIDE-ASK-KIT, o Azu numa ronda do Guia por escrever)
- <b style="color:#b91c1c">Aberto:</b> painel do Guia com conversa: deixa ver o texto, sobe a ~15 % do topo e a cabeça está errada. <b style="color:#15803d">Rec.:</b> superfície do kit, teto de 40 % com rolagem sob a cabeça, cabeça «Answering you…» (DC-342/362/365). Print `../../../TestEvidence/review_29dez/img/app-03.jpg`.
- <b style="color:#b91c1c">Aberto:</b> Azu depois do «show» no cartão: sentado (o cartão deixa espaço) ou de pé? (teste vermelho `AzuOnCard` Sit, U-HEALTH). <b style="color:#15803d">Rec.:</b> de pé, não mexe no cartão. `../../../TestEvidence/review_29dez/img/app-04.jpg`
- <b style="color:#b91c1c">Aberto:</b> Azu no balão do On tap Playful pousa sobre a foto e o título (e atravessa o balão ao andar, U-ONTAP-SEAT). <b style="color:#15803d">Rec.:</b> andar à volta do painel e pousar ao lado. `../../../TestEvidence/review_29dez/img/app-06.jpg`, `../../../TestEvidence/review_29dez/img/mundo-04.jpg`
- <b style="color:#b91c1c">Aberto:</b> bolha «Drag me home» por cima do texto (Playful escuro). <b style="color:#15803d">Rec.:</b> só aparece fora do conteúdo. `../../../TestEvidence/review_29dez/img/app-04.jpg`
- <b style="color:#b91c1c">Aberto:</b> aviso no Editor quando duas pistas `d:` ficam a menos de ~4 palavras (a mão não chega a andar). <b style="color:#15803d">Rec.:</b> sim, na ronda do Guia/Editor. `../../../TestEvidence/review_29dez/img/app-05.jpg`
- <b style="color:#15803d">Rec. tomada (U-CL-GUIDE-WORLD):</b> o Azu é sempre UI do ecrã, sem balão no mundo; sem espaço sai em vez de tapar; rasto 0,25 s; no Premium fica em casa e olha (DC-197). `../../../TestEvidence/review_29dez/img/app-01.jpg`, `../../../TestEvidence/review_29dez/img/app-08.jpg`
- <b style="color:#15803d">Rec.:</b> sem bloco «Audio guide» no cartão: o áudio do lugar é a linha de áudio da Média (R3). `../../../TestEvidence/review_29dez/img/app-04.jpg`
- `GuidePanelPlacesTests.TheAskLine` ×2 vermelho desde 22d9fe8 (`GuidePanelView.cs:131` põe sempre a linha curta no lugar Card; DC-104 quer a longa onde cabe): decidir e alinhar.

## Construído · decisões em vigor (uma linha por tema, a mais nova; fontes nomeadas)
- Rondas: U-DC*, M5a (painel, voz, visitas, shows); U-CL-GUIDE-WORLD (o Azu filho do lugar; uma passagem de projeção; rasto num só relógio; volume da voz); U-GUIDE-SCREEN-KIT (o salto no ecrã é cliente fino: rasto por `Helpers.Show(Trail)`, linhas e pó do Playful em `TsComet.Puff`, tokens `--ts-cmp-comet-puff-*`; o Guia sai do `kit_lint.baseline`); U-KIT-ONE-LOOK (regra de uma mascote no botão do Guia, `GuideButtonRule`, <b style="color:#1d4ed8">decidido 29 Dez</b>).

| Topic | In force | Source (newest wins) |
|---|---|---|
| One Azu | `MascotPresence` (Guide) knows where he is; every other place shows the ✦; priority: the visitor (recorder) › the open panel › out (card, wall) › the show › the Mini › floating › the bar › home; never two faces | DC-192, DC-199, DC-353 |
| Home | the band's bottom-left corner, 8 pt in; climbs in 8 pt steps (≤ 3 touch targets) off markers, names, an open panel, the «Through time» chip; the bar's ✦ only while he is not on the wall | DC-300 (replaces DC-251) |
| Home ↔ wall | one plane: he walks, never jumps; to and from the guide panel he jumps (arc + comet) | DC-301, DC-253 |
| Walks or looks | `guide.json azu.world.walks`, a cell per style (`walk` / `look`); Reduce motion never holds him home: he appears there | DC-302 |
| A child of the place | the place's group gives his spot from its state (`PlaceGroupRule` › Azu): Rest = home · On tap = beside the panel · Inside = beside the laid piece · Placing = home, looking at the spot · Wall animating, lost = not shown; the place a show or the Half card guides holds him (beside its frame); one holder (`WorldLayer.AzuHolder`), the Azu draws, walks and steps out (`AzuWorldView`) | §19b Guide row, §12, U-CL-GUIDE-WORLD |
| At a shown place | Premium: stays home and looks; Playful: the nearest free spot beside the thing (off the model, regions, labels, On tap, the panel), looking at it; corners, never the old beacon | DC-197 (replaces DC-177/178) |
| Markers and Azu | his spot flees the markers; no marker hides for him (one `SetGivenWay` writer: the panel); over a marker with no way out, the tap passes through him | DC-303 |
| Side rows | the «Through time» chip and the open time control are side rows (`WorldRow.Side`): his home and the wall panels stay off them | DC-304, §19 rules |
| Crowded | no room at home: he steps out rather than cover an open panel or a side row; his spot is taken in the panel's slide (`WorldLayer.AzuSpot`) | U-CL-WALL-WORLD |
| Ladder | open panel › Azu › markers › labels; the corners win over his spot | WP-48, DC-199 |
| Layer | the Azu is Screen UI (`ScreenStack.Ui`); the chosen frame and the panel chevron are the world's screen layer, under the screen UI | §20h (U-WORLD-LAYERS-1) |
| Chosen frame | the kit's Show frame (`TsShowFrame`, Helpers Highlight) on the place's frame (`group.Spot()`: its marker's box on the marker's face, ≥ 44 pt), held to the band; off screen the edge guide first (Helpers Toward, the true bearing); one projection pass in `WorldLayer` | DC-210, DC-214, §20d/§20f, U-WC2-8b, U-CL-GUIDE-WORLD |
| A Guide link to a picture | opens the item page, on the screen or the wall by `media.place` | §19b, U-MD10 |
| Trail | the kit's one Comet (`TsComet`): short, gold, ≤ 60 pt, gone in `--ts-duration-trail-fade` (0.25 s, owned by `TsComet.FadeS`, read by `MascotPresence.TrailFadeS` and the walk); nothing stays on the screen; Playful 3 motion lines + dust on the jump only; Calm: the comet; Reduce motion: no trail | DC-191, DC-217, DC-298, U-CL-GUIDE-WORLD |
| Taps | the Azu out = his button (DC-65's taps); the empty place's tap = ❚❚; long press 0.35 s takes him; dropped ≤ 2 cm from the button he jumps in | DC-193, DC-219 |
| Voice and notices | the off-wall question waits for his line; the words alone 1.5 s raise the «no voice» notice; the voice plays at `sound.voice_volume` (0 when muted) | §19 R7 (U-WC2-8d), `GuideVoicePlayer`, U-CL-GUIDE-WORLD |
| Look | the Azu is always the 3D explorer | AT-262 |

Conflicts settled (newest taken): `_world-container.md` §2 row 4 (07 Dez, the Azu balloon in the world from `wpSpotSolve`, WP-50/51) vs §20h (24 Dez, the Azu stays Screen UI) and §19b → Screen UI, no balloon in the world. Round file «`ChosenPlaceGuide` (`Project` ×1)» vs the code: it already aimed through `WorldLayer.Aim` (U-CL-WALL-WORLD); what changed is the frame's source (`group.Spot()`).

The old trail flake (U-KIT-HELPERS-1, «Expected 0 But was 16», t 6.65 s, early in play mode): not reproduced in 31 arrivals (10 plain, 10 on 0.2 s frames, 10 after a 0.4–1.3 s hitch; `trail_trace.tsv`). Cause found: after a hitch `Time.unscaledTime` (the fade's clock) lags `realtimeSinceStartup` (the old test's wait) by up to 0.38 s, more than the test's 0.1 s margin, so the test looked before the fade had run. Fixed at both ends: the comet owns its fade (`TsComet.Settle`, one clock, empties at the end; the jump and the walk call it), the test waits on the same clock, and a target lost for one frame is held (`WorldLayer.SteadyFrames`). Still unproven: the exact frame sequence of the original red (no trace of it exists), and a device frame rate. Inside by a real item page: his role and holder are proven (beside the laid piece), but while the page is open the page holds him (One Azu), so his spot beside the piece is not seen in a print. Beside the On tap panel he keeps clear of what the panel draws (`WallPanelView.Drawn`, the balloon's round photo included), not only its layout box.

Demo: App › 1.2.8 › Azu in the world (▶). Tests: `AzuWorldSceneTests`, `ChosenPlaceGuideSceneTests`, `OneAzuSceneTests`, `GuideShowSceneTests`, `ShowPathSceneTests`, `AzuWorldSpotTests`, `MascotPresenceTests`.
