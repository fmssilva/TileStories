# merge_list · bloco D (Animate §18–19): contradições, ids vencidos e linhas a apagar no fecho do bloco

Fontes: `D` = `domains/media/arquivo/decisions.md`, `M` = `domains/media/_media.md`, `T` = `_todo.md`, `P` = `arquivo/media_plano_longo.md`, `R` = `unity/README.md`, `G` = `_6.15_Foundation_Review/plans/U-MD/U-MD9b_go.md`, `U` = `_4.2_TileStories_Lab/design_review/unity_ahead_tokens.md`. Regra: o id mais novo ganha. Não editei nada.

## A. Contradições vivas (a decidir ou corrigir no `_media.md`)
| # | Velho | Novo (ganha) | Efeito | Onde |
|---|---|---|---|---|
| B1 | Cor `--ts-family-animate` = tijolo rgb(147,50,34) (MD-623, MD-632, `U` l.48, `G`) | **Unity já tem magenta rgb(140,43,124)** (`ThemeTableImport.cs:91,126`, «MD-623 + AT-66 … magenta»; commit 5a0f222, depois «Unity-ahead» em 576de3c) | o doc diz «✗ adiada ao bloco D» e a `U` diz tijolo; o código tem outra cor | M §12 linha «Cor da família», U l.48; pergunta Q1 |
| B2 | M §18/§19 Prova «`MediaItemPageSceneTests`» | esse ficheiro só cria registos `m_anim_*` (l.61); o teste do Animate está em `MediaItemTimeSceneTests.cs:248` e é do item | prova errada nas duas secções | M §18, §19 Prova |
| B3 | M §12 prova «IT `Animate_PlaysTheFirstOver…`» (sem ficheiro) | `AppShell/Tests/PlayMode/MediaItemTimeSceneTests.cs:248` | nome do ficheiro em falta | M §12 |
| B4 | M §18 Peças `TsListRow`, `TsSegmented`, `TsAnimatedIcon` | a página usa também `TsField` (botão «Any time»), `TsChipRow`/`TsChip` (Over the wall), `TsPointMarker` (pinos), `TsIconButton` (disco ▶), `TsSheet` (cabeça); `TsAnimatedIcon` não é usado na Média (M §12 já o diz: usa `TsIconButton.Animate`) | lista de peças incompleta e com uma peça a mais | M §18 |
| B5 | M §19 Peças `TsTransport`, `TsReadAlong`, `TsListRow` | MD-267: comandos = `TsSheet.ControlRow` + `TsSheet.Progress` + `TsIconButton` Checked; `TsTransport` não é a linha da cabeça (o item usa `TsIconButton` + `TsSlider`, `AnimationOverlay.BuildRow`) | peça errada | M §19; G «wall playing» |
| B6 | M §18 Editor «1.2.9 › Animate (Filter · View)» | correto, mas faltam 1.2.9 › Plays first / Scrolls to list, 3.1.8 «Changes › Animate» e 4.3 Blocks › Animate (Filter · View) | linha incompleta | M §18 Editor |
| B7 | M §19 Código `AnimationViewRule`, `PlaybackRule` | `PlaybackRule` é «um só leitor» (áudio/vídeo); a animação da parede toca pelo Wall Life (`EffectDirector.Told`, MD-328), e a linha da cabeça por `DockHeadRule` + `TsSheet` | código errado: a regra §19 é nova (`WallPlayingRule`?) ou só cola | M §19 Código |
| B8 | P l.26-32 md-14 «Editor: 1.2.12 › Animate; 5.2 Effect presets (Wall Life)» | índice atual: 1.2.9 › Animate; Effect presets = look do Wall Life (MD-328) | números velhos | P l.32 |
| B9 | M §18 PERGUNTA «só existe como página própria se o Animate estiver na barra» | MD-199/228/358/575: Animate é a aba na barra de 6 (Guide · About · Media · Animate · Stories · Games); só `InNav=false` até haver página (MD-623) | resolvida pelas decisões; o que falta é ligar (G-D1) | M §18 Notas |
| B10 | M §12 «Q8 · … pontos no tempo do vídeo/animação (MD-415/437): bloco D» | MD-415 = `tap_point` (GestureMap), MD-437 = linha de Editor 5.1 «Points & links»; regiões no tempo = U-MD-B2 (`_media.md` plano linha 4) | não é do Animate; mudar para o plano B2 | M §12 Q8 |
| B11 | M §12 «hoje a imagem fica parada» / «✗ Luzes da animação» | continua verdade; o gancho existe (`AnimationOverlay.Painter`, `MediaTileMotion.cs:221`) mas ninguém o atribui | duas tarefas: pintor (G-D6) + dados com looks | M §12 |
| B12 | `U-MD9b_go` «Part 1 … runs after U-MD4b p1b» e «Part 2 after U-MD4b part 2 (dock mount)» | part 1 construída (5a0f222: família, Checked, bloco, New look); part 2 não | estado de `_media.md` (bloco D «auditoria a correr») e README §18/19 «fica para a ronda da parede» ficam por actualizar | M «Estado por bloco» D; R §18-19 |

## B. Decisões vencidas (id velho → novo): não ler no fecho
| Velho | Novo |
|---|---|
| MD-46, 55, 68 (efeito como tipo / Animações = página própria com várias portas) | MD-79, 80, 199, 255, 265 |
| MD-69, 49 (Versions do 3D) | MD-80 (chip «Animations») |
| MD-94, 99, 115 (botão Animações na galeria / Sub-row) | MD-129, 131 (só um filtro) |
| MD-117 (chips no lugar das miniaturas; menu antes de tocar) | MD-139 |
| MD-199 (aba Animate com Compose e Estilos; `places/<id>.json › animate[]`, `zones/…`, `world.json › wall_layer.animate[]`) | MD-255, 263, 265 + MD-328 (usos do Wall Life, sem `animate[]` novos) |
| MD-217 (leitor na folha), MD-218 (teclas do tempo B, cenas C) | MD-256 → MD-267 (linha da cabeça); MD-255 |
| MD-236 (mesma lista com On the wall · This place · Over the wall · Styles, Compose CTA) | MD-255, 263, 265 |
| MD-255 (Compose na cabeça, List ‖ Timeline, grupos «The wall around it · Its items», Styles na lista) | MD-263, 265, 269 (grupos Wall · Pictures · 3D, mapa dentro de Wall) |
| MD-256 (barra EM CIMA da doca, `TsOrnament` com âncora `DockTop`) | MD-267 (`DockHead`, a linha da cabeça); `TsOrnament`/`OrnamentAnchorRule` não existem e **não são para construir** |
| MD-257 (Read along / A hint · Skip em cima da doca) | MD-266, 267 |
| MD-158 (ornamento Animate/See through/Compose na RA) | MD-197 → 208 → 251 |
| Dados `places/<id>.json › animate[]`, `card.json › dock.animate_view` (MD-217) | MD-328 (sem) + 4.3 Blocks › Animate › View (MD-255) |
| MD-623 «a família entra com o tipo de bloco» | feito em 5a0f222 (U-MD9b p1); o `InNav` liga com a página |

## C. Linhas das fontes a apagar no fecho do bloco D (depois de escrita a secção limpa)
- `M` §12: «Luzes da animação» e «Cor da família» na tabela, e as perguntas Q6/Q8 (movem-se para §18/§19 ou ficam resolvidas); a frase «ficam para o bloco D».
- `M` «Estado por bloco» D + linha 5 do plano («D a correr»).
- `R` §18 e §19 («Ainda não construída…») → substituir pelo print.
- `D` linhas: MD-68, 79, 80 (parte), 94, 99, 115, 117, 137-140 (já em §12), 153, 199, 217, 218, 236, 255-257, 263-267, 269, 328, 357-358, 575, 622, 623, 632, 633 → arquivo; `P` l.26-32 e l.120-125 (md-14, md-29), tabela de ids l.438-657 das linhas Animate; `G` U-MD9b_go (apagar quando a part 2 fechar).
- `U` l.48: só depois de decidida a cor (Q1).
- `T` `_todo.md`: nada específico do Animate (sem linhas a apagar); a linha «Chip dourado In place» é do bloco C.
