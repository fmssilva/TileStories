# Guide / Azu · decisions in force
State: the guide's panel, voice, tours and shows built (U-DC*, M5a); the Azu in the world a client of the world container since U-CL-GUIDE-WORLD. One line per topic, the newest decision; sources named. Before this doc the decisions lived in `_4.2_TileStories_Lab/design_review/decisions/detail-card.md` (DC), `guide-voice.md` (GV), `wall-panel.md` (WP) and `domains/world-container/_world-container.md` (§).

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

Next rounds:
| Round | What | Size |
|---|---|---|
| U-GUIDE-SCREEN-KIT | the screen jump (`MascotJumpView`) leaves the domain: a kit part or `Helpers.Show(Trail)` on the screen layer for its comet, its ink by tokens; clears its 3 `kit_lint.baseline` lines | S/M, Unity |

Demo: App › 1.2.8 › Azu in the world (▶). Tests: `AzuWorldSceneTests`, `ChosenPlaceGuideSceneTests`, `OneAzuSceneTests`, `GuideShowSceneTests`, `ShowPathSceneTests`, `AzuWorldSpotTests`, `MascotPresenceTests`.

## Em aberto (revisão geral 29 Dez; a confirmar e defeitos)
- Azu depois do «show» no cartão: sentado (o cartão deixa espaço) ou de pé? Teste vermelho (`AzuOnCard` Sit, U-HEALTH). Rec.: de pé, não mexe no cartão. `TestEvidence/review_29dez/img/app-04.jpg`
- Azu no balão do On tap Playful pousa sobre a foto e o título. Rec.: contornar o painel e pousar ao lado. `TestEvidence/review_29dez/img/app-06.jpg`
- Painel do Guia com conversa: deixa ver o texto, sobe a ~15 % do topo e a cabeça está errada. Rec.: superfície opaca (dono: kit), teto de 40 % com rolagem sob a cabeça, cabeça «Answering you…» (DC-342/362/365). `TestEvidence/review_29dez/img/app-03.jpg`
- Bolha «Drag me home» por cima do texto (Playful escuro). Rec.: só aparece fora do conteúdo. `TestEvidence/review_29dez/img/app-04.jpg`
- Tomadas pela rec. na U-CL-GUIDE-WORLD: o Azu é sempre UI do ecrã sem balão no mundo; sem espaço sai em vez de tapar; rasto 0,25 s; no Premium fica em casa e olha (DC-197). `TestEvidence/review_29dez/img/app-01.jpg` `TestEvidence/review_29dez/img/app-08.jpg`
- Sem bloco «Audio guide» no cartão: o áudio do lugar é a linha de áudio da Média (R3). Rec.: manter. `TestEvidence/review_29dez/img/app-04.jpg`
- Aviso no Editor quando duas pistas `d:` ficam a menos de ~4 palavras (a mão não chega a andar). Rec.: sim, na ronda do Guia/Editor. `TestEvidence/review_29dez/img/app-05.jpg`
