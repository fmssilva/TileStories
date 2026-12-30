# U-MD-DOC-AB · merged: o que saiu das fontes e para onde foi (21 Dez)

Alvo = secção de `proj_guides/domains/media/_media.md`. Linhas contadas no commit base 0910f3f (decisions.md, plano longo e faseA) ou no ficheiro antes desta ronda.

## A. `_media.md` (cabeçalho e notas)
| Antes | Para onde |
|---|---|
| l.2 `Estado: maqueta` | cabeçalho novo + tabela «Estado por bloco» |
| l.5 «Dois tipos de print…» | parágrafo «Este é o único doc» e «Cada secção tem…» (prints maqueta + Unity 4 looks) |
| l.9 «Perguntas tuas: §3, §6 (duas)… Prints em falta §10, §26» | cabeçalho: perguntas §6/§9/§11/§16/§18; prints em falta §1, §2, §10, §26 |
| l.13 «Os planos U-MD que citam §2.3…» | apagada (nota de arqueologia; os planos U-MD estão no arquivo) |
| l.15 «Escolhas do Arquiteto» (vídeo alto §1, painel baixo §5, barra sem placa §2, contador §4, grelha por períodos §3) | §1, §5, §2, §4, §3 (aceites por omissão, linhas ✓); fica só a do §25 |
| l.57 PERGUNTA halo dourado (§3) | §3 «Decidido 21 Dez» (face do acento, Q3) |
| l.99 PERGUNTA «Video · 0:55» (§6) | §6 Por decidir Q1 |
| l.101 PERGUNTA «0:12 / 0:55» (§6) | §6 linha «Tempos só ao arrastar» ✓ (MD-586) |
| l.154 FALTA print da planta (§10) | §10 linha ✗ «Print com a planta aberta» |
| l.194 nota moldura dourada (§13) | §13 linha «Moldura do ponto…» ~ e Decidido (MD-671) |
| l.96 `screens/item-aspeto-looks.jpg` (§6) | substituída por `unity/md-06.jpg` (4 looks Unity) |
| l.17–194 texto de §1–§13 (Fica/Comporta-se/Peças/Código/Editor/Dados/Prova) | reescrito nas secções 1–13: nomes de peças corrigidos (`MediaTileView`, `TsPanelBar`, `TsPictureLink`, `TsIconButton.Animate`, sem `TsChip`/`TsOpenRow`/`TsDemoHand`/`TsAnimatedIcon`), «7 tipos» → 6 + Então e agora, `GalleryOrderRule` em WallTime, dados `places/<id>.json › media` |

## B. `_todo.md` (antes desta ronda, 48 linhas)
| Linha | Para onde |
|---|---|
| 3 (aplicar `start_heading`; mostrar MD-459; `ElementMediaRule.FrameAspect`; port das Eras) | §10 (✓ MD-620), §13 (linha Editor MD-459), §6 (linha Código: juntar `FrameAspect` com `ItemFrameRule`); port das Eras feito (§3 ✓ períodos). O resto da linha ficou em `_todo.md` |
| 5 (cabeça do item vs md-09; ícone «antes e agora» minúsculo) | §6 Q1; §11 linha ~ do ícone |
| 6 (perguntas de 14 dez 1–5) | (1) Selected ✓ → §6 e §12 ✓ (`FormChecked`); (2) see through → §11 Q3; (3) `short_name` → §13 ✓; (4) tempos → §6 ✓ (MD-586); (5) tinta «Coming soon» fica em `_todo.md` |
| 7 (merge MediaFrame → TsMediaFrame; painel sem About) | §6 linhas `TsMediaFrame` ✓ e painel de texto ✓ |
| 8 (2.ª metade: md-16 painel em repouso mais baixo) | §6 Q5 |
| 9 (MD-11 evento de parte; MD-415/437; MD-231; Selected; Captions/Speeds; Labels) | §13 linha ✗ pontos no tempo; §6 linha Editor (Captions, Speeds, Labels MD-585); §6 ✓ tempos e Selected |
| 10 (U-MD7c: título do capítulo maior, borda do «1x») | substituída pelos prints finais md-07/08 (U-CL-PROP-MEDIA); sem linha própria |
| 11, 13–18 (MD-L3: go-plans; MD-602; `short_name`; Selected; Explore all; Eras) | MD-602 e Explore all ficam em `_todo.md` (§25); o resto é histórico dos go-plans, em `decisions.md`/Git; `short_name` → §13; Selected → §6 |
| 20–27 (U-MD8b: MD-617, MD-620, MD-612, stand-in, lista «In this picture», cor Animate) | §10 ✓ (617, 620), §9 ✓ (612), §6 Q5, §12 linha ✗ cor Animate (com o contraste e as 6 variantes) |
| 29–39 (U-MD2b: MD-483, disco 30 vs 22 pt, trilho, 3D «spark», Roomy, Playful compacto, `when` da LivingRoom, sensibilidade do arrasto, U-MD5b) | §2 (MD-483, Q5 trilho e disco), §1 (glifo 3D), §4 (Q6 Roomy), §2 Decidido (Q4), §3 Dados (`when`), §9 Código (`TurntableRule.DegreesPerPoint`); U-MD5b é implementação feita (§3 ✓ `TimelineClockRule`) |
| 41–48 (MD-L4/L5: portas e perguntas do U-MD4b) | §1/§4/§2 (onde fica a galeria MD-638 ✓, ↗ Full ✓, Filter bar look 2 looks MD-641 ✓); portas e go-plans são histórico |

## C. Linhas apagadas dos 3 arquivos
| Ficheiro:linha | Primeiros caracteres | Para onde |
|---|---|---|
| arquivo/decisions.md:587 | - [ ] MD-554 · MD-281 (tipo · data) vai para a 1.ª linha do `MediaItem | §6 |
| arquivo/decisions.md:588 | - [ ] MD-555 · U-MD7 parte-se: U-MD7a motor (agora: a mudança da repro | §7 |
| arquivo/decisions.md:589 | - [ ] MD-556 · A mudança (MD-27, 311): `Media/Runtime/Playback/` receb | §7 |
| arquivo/decisions.md:590 | - [ ] MD-557 · `SegmentBarRule` (MD-97, 231, 343): `Layout(capítulos,  | §7 |
| arquivo/decisions.md:591 | - [ ] MD-558 · `AudioPictureRule` (MD-64, 102, 324): `Of(registo)` → E | §8 |
| arquivo/decisions.md:592 | - [ ] MD-559 · `AnimationViewRule` (MD-116, 139, 140, 153): `OnAnimate | §12 |
| arquivo/decisions.md:593 | - [ ] MD-560 · Editor U-MD7a: 1.2.12 › Animation view › «Scrolls to th | §12 |
| arquivo/decisions.md:594 | - [ ] MD-561 · `SegmentBarRule`: um primeiro capítulo depois de 0 abre | §7 |
| arquivo/decisions.md:595 | - [ ] MD-562 · `AudioPictureRule`: o Carrossel mostra a imagem do capí | §8 |
| arquivo/decisions.md:596 | - [ ] MD-563 · `ClipLengthReader` fica no Cartão (lê os campos de um b | §7/§8 |
| arquivo/decisions.md:597 | - [ ] MD-564 · `audio_when_another_starts` (texto do Cartão) lê-se com | §7/§8 |
| arquivo/decisions.md:600 | - [ ] MD-567 · Caminho na Média (NB-95): a galeria (nível 2) não tem c | §6 |
| arquivo/decisions.md:603 | - [ ] MD-570 · O U-MD6b leva a parte «página do item» do U-MD3b (nada  | §6 |
| arquivo/decisions.md:604 | - [ ] MD-571 · A página do item no ecrã é aberta pelo AppShell (`AppMe | §6 |
| arquivo/decisions.md:605 | - [ ] MD-572 · Prints de referência com a cabeça antiga (md-12, md-16, | §6 |
| arquivo/decisions.md:606 | - [ ] MD-573 · U-MD7b: as peças de tempo do item (vídeo, áudio, animaç | §7/§9 |
| arquivo/decisions.md:607 | - [ ] MD-574 · U-MD8b passo 1: o dono das pré-visualizações (`Card/Run | §7/§9 |
| arquivo/decisions.md:608 | - [ ] MD-575 · U-MD9 parte-se: **U-MD9a motor** (agora; a porta do mot | §12/bloco D (§18) |
| arquivo/decisions.md:609 | - [ ] MD-576 · Com o U-MD5 também de motor aberto, a ordem dos motores | §12/bloco D (§18) |
| arquivo/decisions.md:611 | - [ ] MD-577 · Discos da cabeça da página: o tamanho é do cliente (`Pa | §6 |
| arquivo/decisions.md:612 | - [ ] MD-578 · Ícones da página do item à frente do Lab no `UiIcons`:  | §6 |
| arquivo/decisions.md:613 | - [ ] MD-579 · Blocos About no painel do item: a Média não referencia  | §6 |
| arquivo/decisions.md:614 | - [ ] MD-580 · `MediaRecordsMove` ganha um filtro de tipos (before_aft | §6 |
| arquivo/decisions.md:615 | - [ ] MD-581 · Um só deslizador de então e agora: `ThenNowRule` (Média | §11 |
| arquivo/decisions.md:616 | - [ ] MD-582 · `TsPictureLink` (MD-205) entra no Services.Ui na forma  | §13 |
| arquivo/decisions.md:617 | - [ ] MD-583 · A página do item monta-se numa camada de páginas do `Ap | §6 |
| arquivo/decisions.md:618 | - [ ] MD-584 · Palavras da Média num ficheiro próprio `Media/Runtime/W | §6 |
| arquivo/decisions.md:619 | - [ ] MD-585 · Rótulos dos botões (MD-478): «Always» fixo por agora; a | §6 |
| arquivo/decisions.md:620 | - [ ] MD-586 · O rótulo «0:21 / 0:55» sempre visível (MD-231) é substi | §6 |
| arquivo/decisions.md:621 | - [ ] MD-587 · A velocidade é um comando `speed` do `KindCommandsRule` | §7/§8 |
| arquivo/decisions.md:622 | - [ ] MD-588 · As animações desenham-se por uma costura (`AnimationOve | §12 |
| arquivo/decisions.md:623 | - [ ] MD-589 · `TsListRow` ganha Expanded, About e Progress (a lista « | §7/§8 |
| arquivo/decisions.md:624 | - [ ] MD-590 · As faixas da Média levam uma marca (`AudioTrack/VideoTr | §7/§8 |
| arquivo/decisions.md:625 | - [ ] MD-591 · Words no áudio liga a transcrição no painel (linha aces | §7/§8 |
| arquivo/decisions.md:626 | - [ ] MD-592 · O movimento audio_guide (MD-303) escreve o título EN do | §7/§8 |
| arquivo/decisions.md:627 | - [ ] MD-593 · O disco do Effect mostra `preview.image`, senão um mate | §7/§8 |
| arquivo/decisions.md:628 | - [ ] MD-594 · Uma tecla do tempo ligada (CC, Words) usa o aspeto esco | §7/§8 |
| arquivo/decisions.md:629 | - [ ] MD-595 · Full de um tipo do tempo: uma linha, 1x ‹10 ▶ 10› CC +  | §7/§8 |
| arquivo/decisions.md:630 | - [ ] MD-596 · A transcrição mostra as linhas do capítulo até à acesa  | §7/§8 |
| arquivo/decisions.md:633 | - [ ] MD-599 · U-MD3b sem a aba de botões: `TsOrnament`, `OrnamentAnch | §4/§3 |
| arquivo/decisions.md:634 | - [ ] MD-600 · U-MD5 parte-se: **U-MD5a motor** = `TimelineLanesRule`  | §4/§3 |
| arquivo/decisions.md:676 | - [ ] MD-640 · Pontos dourados nos azulejos e «● N» só no mundo (a par | §4 |
| arquivo/decisions.md:677 | - [ ] MD-641 · Linha 1.2.12 › Filter bar look: só os looks com print n | §2 |
| arquivo/decisions.md:679 | - [ ] MD-642 · Planta do 360 com botão próprio: um botão à esquerda na | §10 |
| arquivo/decisions.md:683 | - [ ] MD-646 · Retomar: o ponto atual no 3D, 360, vídeo e animação fic | §7 |
| arquivo/decisions.md:684 | - [ ] MD-647 · Partes e pormenores = número e cor no mesmo disco (o di | §9 |
| arquivo/decisions.md:686 | - [ ] MD-649 · A Sub-row tem UM desenho, o do DC-82 (linha azul no top | §2 |
| arquivo/decisions.md:687 | - [ ] MD-650 · Cabeça da doca: só a fina (MD-264), com mais ~1 mm (6 p | §4 |
| arquivo/decisions.md:692 | - [ ] MD-655 · Planta do 360: «Plan» é o 1.º botão da linha do 360, Se | §10 |
| arquivo/decisions.md:693 | - [ ] MD-656 · O vidro em baixo à esquerda (MD-617) mostra a planta do | §10 |
| arquivo/decisions.md:694 | - [ ] MD-657 · Dados da planta: `media.plans[] {id, name, image, order | §10 |
| arquivo/decisions.md:696 | - [ ] MD-659 · Capa por tipo: vídeo/animação = um momento (omissão 0:0 | §7 |
| arquivo/decisions.md:697 | - [ ] MD-660 · Pré-visualização na galeria: vídeo/animação de–até 3–6  | §7 |
| arquivo/decisions.md:698 | - [ ] MD-661 · Começa em: vídeo/animação/áudio = início · a capa · um  | §7 |
| arquivo/decisions.md:699 | - [ ] MD-662 · Continuar?: ao voltar a um vídeo, áudio, animação ou vi | §7 |
| arquivo/decisions.md:700 | - [ ] MD-663 · Partes e pormenores: um só sinal, o disco numerado na c | §9/§13 |
| arquivo/decisions.md:701 | - [ ] MD-664 · Regiões em todos os tipos: caixa na foto; caixa + entra | §9/§13 |
| arquivo/decisions.md:702 | - [ ] MD-665 · Modo de realce por item, campo `points_look` (`highligh | §9/§13 |
| arquivo/decisions.md:705 | - [ ] MD-667 · O realce de uma parte/pormenor escolhido usa a moldura  | §13 |
| arquivo/decisions.md:708 | - [x] MD-670 · Dev 14 dez: «On the wall / On screen» fica guardado ent | §6/§7 |
| arquivo/decisions.md:709 | - [x] MD-671 (dev 14 dez: sim · a moldura de câmara TsShowFrame na cor | §13 |
| arquivo/media_plano_longo.md:17-133 | ### Página do item (todos os tipos) | §1–§13 (ecrãs md-01..md-12, página do item) |
| arquivo/media_plano_longo.md:159-165 | ### md-16 · Points and links | §13 (md-16) |
| arquivo/media_plano_longo.md:203-209 | ### md-22 · Filters open | §2 (md-22 filtros) |
| arquivo/media_plano_longo.md:251-258 | ### md-28 · The dock that shrinks | §5 (md-28 doca que encolhe) |
| arquivo/media_faseA.md:127-163 | ### 5.1 A secção Média (mosaico + Timeline + filtros) | §1, §2, §6–§10 (5.1 secção, 5.2 timeline, 5.3 visualizador, 5.4 3D, 5.5 360) |

Em `decisions.md` ficaram, de propósito, por não serem só dos §1–13: MD-643, 644, 645 (capa dos 3D/360 só em parte coberta), 648, 651–654 (escolhas do visitante: Settings), 658, 666, 668, 669. As ids apagadas continuam nos comentários do código e na coluna Id de `_media.md`.