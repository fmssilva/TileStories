# gaps · bloco D (Animate §18–19): o que falta, por prioridade

Tamanho: S = 1 dono, padrão existente; M = feature dentro de padrões; L = peça nova / vários donos. Provas em `audit.md`; ids e linhas obsoletas em `merge_list.md`.
Resumo: o motor, o bloco do cartão, a cor e as linhas do Editor estão feitos (✓); falta **a página Animate e a parede a tocar** (U-MD9b part 2 do plano), os dados de rascunho e o pintor das «luzes». A cor feita não é a da maqueta (Q1). Não repito M1–M8 do bloco C (a World page): a animação de um item na parede depende de C-M1.

## MUST (decidido e a faltar)
| # | Gap | Decidido em | Recomendação | Tam. |
|---|---|---|---|---|
| G-D4 | Dados de rascunho no LivingRoom: 4 animações de imagem + 1 de 3D + «The earthquake» `w:` com `length` 40 e transcrição; `wall-life.json` com 2 usos + look `map layer` («The real map · 1650», `paco_map.jpg`) | MD-633 | Primeiro passo, sem código; um registo por ficheiro (MD-311). Sem eles nenhum print nem teste da página é possível | S |
| G-D1 | `AnimatePage` (md-14): `MediaGalleryPage` em Lista com o conjunto `AnimateSetSource`; segmentado por grupo com contagens, «Any time» só com > 6, linhas com miniatura/título/«onde · quando · duração»/▶, a que toca = anel + ❚❚; montar como a galeria (`AppMediaHost`); o bloco `animate` passa a desenhar e `InNav` liga com a regra «sem animações = sem entrada»; palavras EN/PT | MD-255, 263, 265, 575 | Reutilizar `MediaGalleryPage` e `TsListRow`; nada de peça nova. Parte em: (a) página + bloco, (b) filtro «Any time» | M |
| G-D2 | «Over the wall» dentro de Wall: chips de `OverTheWallRule.Chips`; Real map = `EffectDirector.Told` do uso `map layer` + pílula «The real map · 1650» + moldura dourada; chip de hora = `TimeState` pelo sweeper; Today volta | MD-199, 265, 621 | Vem com G-D1 e G-D4; só «1755 · Today» hoje (uma paragem com cena) | M |
| G-D5 | A parede a tocar (md-29): linha ▶ de Wall → `EffectDirector.Told`; `DockHeadRule … PageControls` com `TsSheet.ControlRow` (❚❚ Checked · ■ · Style · tempo \| Compose coming-soon · Full) e `TsSheet.Progress`; sobrelinha «PLAYING · …» + frase acesa (`TsReadAlong`); pílula da hora no topo da parede; ■ devolve os filtros; recusa do orçamento = `TsNotice` com a razão | MD-256→267, 264, 328, 633 | Tudo em peças que já existem; o novo é a cola (uma regra pura `WallPlayingRule`) e a pílula da hora (Q4). Depois de G-D1 | M–L |
| G-D6 | Luzes da animação: dar um pintor (`AnimationOverlay.Painter`) que desenha o uso do Wall Life sobre a imagem do item e nas miniaturas; sem ele o quadro fica parado (md-08, md-12) | MD-588, 632 | Pintor no AppShell (composição, como diz o guard `StaticStateGuardTests.cs:28`) a ler os looks do Wall Life; só depois há luzes para ver. Pode correr depois de G-D4 | M |
| G-D7 | Provas: nenhum teste PlayMode da página e nenhum print Unity de §18/§19 (4 looks); `AnimateEditorRowsTests` print walk só no escuro | — | Um PlayMode por item de G-D1/G-D5 + md-14/md-29 nos 4 looks (`ly_ani_*`, `ly_wall_w_*`) no fecho de cada fatia | M |

## CHECK com o dev (ambíguo ou depende dele)
| # | Pergunta | Rec. | Tam. |
|---|---|---|---|
| Q1 | **Cor da família Animate**: a maqueta md-14 e MD-632 pedem tijolo rgb(147,50,34) (dark rgb(233,164,145)); o Unity tem magenta rgb(140,43,124) (dark 255,166,235) desde U-MD9b p1 («magenta», AT-66). Qual fica? | Tijolo da maqueta (é a decidida pelo dev com a print md-14); trocar os 12 valores em `ThemeTableImport` e checar o contraste ≥ 7:1 da etiqueta na barra | S |
| Q2 | PERGUNTA §18: Animate só como página própria se estiver na barra? | Sim, é a aba da barra de 6 (MD-228); a entrada só aparece se o lugar tem animações (`CardNavModel`) | S |
| Q3 | «Pontos no tempo do vídeo/animação» (MD-415/437) estão no Q8 do §12 «bloco D» | Mover para U-MD-B2 (regiões no tempo); sai do D | — |
| Q4 | Pílula da hora «1 November 1755 · 9:40» no topo da parede: dono? não achei uma já feita (só `TimeControlView`) | Peça do kit nova (`TsTimePill`?) ou do WallTime; só se repete no Animate e nas Histórias → peça do kit (regra 21 Dez) | S–M |
| Q5 | Ordem: G-D1 já, ou esperar a World page (C-M1)? | G-D1…G-D5 só tocam no ecrã e na doca (md-14, md-29 no ecrã); não dependem da World page. Fazer já; a animação de um item nos azulejos espera o C-M1 | — |
| Q6 | Compose em Animate = «Coming soon» (Compose é do Álbum): confirmar | Sim (MD-489) | S |
| Q7 | Linha com Style: o que muda o «Style» na parede (as `styles[]` são ids de looks do Wall Life)? | Abre a lista dos looks do uso; com 1 estilo some | S |

## DROP (vencido; limpar no fecho)
| # | Item | Porquê |
|---|---|---|
| D1 | `TsOrnament` com âncora `DockTop`, `OrnamentAnchorRule` | MD-267: a linha da cabeça (`DockHeadRule`) |
| D2 | Compose e Styles na lista; List ‖ Timeline no Animate; grupos «The wall around it · Its items» | MD-263, 265 |
| D3 | `places/<id>.json › animate[]`, `zones/<id>.json › animate[]`, `world.json › wall_layer.animate[]`, `card.json › dock.animate_view` | MD-328 (usos do Wall Life) e MD-255 (View por bloco) |
| D4 | `TsTransport` e `PlaybackRule` como peças/código do §19 | B7 (merge_list) |
| D5 | `TsAnimatedIcon` como peça do §18 | B4: usa-se `TsIconButton.Animate` |
| D6 | Pontos no tempo no bloco D | Q3 |

## Não verificado (honestidade)
- Sem Unity: nenhum teste corrido, nenhum print aberto fora das maquetas; «✓» = existe teste/regra com esse nome (grep em `*.cs`). Ausência = o nome não aparece em `Assets/` (pode existir com outro nome).
- Não li por dentro `MediaGalleryPage`, `EffectDirector`, `TimeSweepRunner`, `CardNavModel`: a viabilidade de G-D1/G-D5 (reutilizar a galeria, a doca e o director) é palpite do padrão.
- Não verifiquei se o look «racha» (cracks) existe no Wall Life; não corri `compile.py` (nada editado).
