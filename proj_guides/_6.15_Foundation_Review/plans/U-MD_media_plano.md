# Plano Unity · Média de um lugar · U-MD0..U-MD15
Lei: `design_review/decisions/media.md` (MD-01..274; «Conjunto atual» no topo; ganha a mais recente). Desenho: `design_review/md2_media.html` › «Doc final · A Média consolidada» (prints `md2_media/`, `md4_media_kit/`). Telemóvel ao alto · Premium claro primeiro.
- **Estado:** doc final por validar (11 dez). Nada arranca antes do OK dele.
- **Pacotes por bloco:** depois da ronda de looks + formatos, em `plans/U-MD/` (como `U-DC/`): brief, secções e prints do doc, linhas inteiras, 4 dimensões, passos, testes, fora do âmbito.
- **Cada bloco = uma ronda de worker:** motor (dados, regras puras com EditMode, serviço, linhas do Editor) → pele (vistas) → prints antes dos testes (skill `visual-check`). Testes = só os do bloco; CORE/FULL só por ordem do Arquiteto.
- **Porta motor:** com o doc final validado. **Porta pele:** com os looks + formatos validados. Referência = o doc e os seus prints, nunca o Lab; tokens novos = «Unity à frente» com o ID MD.
- **Antes do U-MD1:** o Arquiteto junta ao índice 1.2.12 Media kit e 3.1.8 The wall's media (`EditorIndex.json`).

## Ordem dos blocos
| Bloco | O quê | Tam. | Tipo | Depende de |
|---|---|---|---|---|
| U-MD0 · Spike no tablet | peça encaixada + aba de botões em world space: legibilidade 1-4 m, alinhamento, sol, 60 fps | S | spike | – (não trava) |
| U-MD1 · Dados e serviço | registo inteiro (`world {verb, w?}`, `then_now`, `highlight`, `parts[]`, `animation{}`, `about[]`, `transcript`, `spot`), `MediaSet`, `app/media.json` + `Data/media.json`, `MediaService` + `IMediaPort`, `MediaState`, `Sets/`, migrações (Audio Guide, Antes/depois → registos), regras `CarouselRule`, `MediaHighlightsRule`; Editor 1.2.12 (casa), 3.1.8, 5.1 | L | motor | – (a fatia `MediaRecord` do U-DC16 existe) |
| U-MD2 · Tab App · controlos | `TsField` modo botão, `TsSegmented` Compact, `SubRowView` (poço elevado, teclas dos períodos, 2.ª linha), `TsListRow` expanded, `TsAnimatedIcon`, `TsPictureLink`, `TsCountdownPill`, tokens `--ts-glass-media`/`--ts-glass-stage`, `GestureMap`, efeito Celebrate + cue Snapped, regra do desvanecer | L | motor + pele | APPU A1 (pele: A2) |
| U-MD3 · Tab App · páginas | `PageView` + `PagePlace` (= APPU A7), Sheet page (cabeça fina, `DockHeadRule`, altura livre), Item page, `TsItemBar` + `ItemBarRule`, `TsOrnament` Tab + `OrnamentAnchorRule` + `CommandRowsRule` | L | motor + pele | U-MD2, APPU A7 |
| U-MD4 · Galeria | `MediaGalleryPage`: grelha, Field-botão + painel (tipos, When, ordem), colapso, pinça (`GridDensityRule`), escala na doca (`GridScaleRule`), `GalleryFilterRule`, `PeriodBarRule` | L | motor + pele | U-MD1, 2, 3 |
| U-MD5 · Timeline | um elemento para Média, bloco Stories e By date (`TimelineBlockView` passa a cliente); escreve `TimeState` | M | motor + pele | U-MD4, WallTime |
| U-MD6 · Item · moldura | `MediaItemPage` + `MediaItemPanel` (blocos, pontos, convites), foto, então e agora, Full, See through (`SeeThroughRule`), gestos; `MediaFrame` cliente do `TsMediaFrame`; `ZoomPanRule` passa à Média | L | motor + pele | U-MD3, 4 |
| U-MD7 · Item · tempo | vídeo, áudio (transcrição, imagem), animação no sítio (`AnimationViewRule`), `SegmentBarRule` sobre o `ChapterRule`; leitores passam à Média; Mini ao sair | L | motor + pele | U-MD6 |
| U-MD8 · Item · 3D e 360 | palco 30 %, Partes, Tour, giroscópio, Step in (sobre `PanoramaViewRule`, `ModelTurntableBlockView`) | M | motor + pele | U-MD6 |
| U-MD9 · Animate | secção + página por grupo (`AnimateGroupRule`), Over the wall, parede a tocar na linha da cabeça | M | motor + pele | U-MD4, 7 |
| U-MD10 · World page | voo, 4 verbos (`WorldMediaRule`), ajudas e encaixe a 10 % (`SnapAidRule`, novo), aba no mundo, doca, cue, vitória, `SnapHintVoice` | L | motor + pele | U-MD3, 6, WC W2 |
| U-MD11 · Fora da parede | `WallViewRule` + a pergunta, relocalizar (Fit → Float), impressora (`ScrollFlyRule`), links com miniatura | M | motor + pele | U-MD10, U-MD0 |
| U-MD12 · Cartão e entradas | Best of (look do `GalleryBlockView`), blocos «uau», entradas e origens, `MediaShowTargets` (m: d: p:) | M | motor + pele | U-MD1, 6 |
| U-MD13 · Parede inteira ★ | a zona da cidade com todos os pinos, «Media · N», «Where it was» | M | motor + pele | U-MD1, Geo |
| U-MD14 · Ajuda da 1.ª vez | grupo Page help + passos por modelo de página | S | motor + pele | M5 `GuidanceCatalog`, U-MD3 |
| U-MD15 · Ronda DC | as 6 adaptações (MD-260) + DC-16/25 (barra de 6, Sub-row Off) | M | pele | U-MD10 |

## Ordem, paralelo e portas
- Ordem: U-MD1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 12 → 13 → 14 → 15. U-MD0 corre quando houver tablet (não trava). U-MD1 e U-MD2 podem trocar (não dependem um do outro).
- U-MD3 é a base de todas as páginas (também DC, Histórias, Jogos). U-MD6 antes de U-MD7/8/10. U-MD10 antes de U-MD11 e da ronda DC.
- **Um dono do Unity de cada vez.** Ao lado: leituras, prints do Lab, pacotes.
- **Refactors primeiro, sem pontes:** leitores e `ZoomPanRule` saem do Card no bloco que os usa (U-MD6/7); `MediaFrame` passa a cliente no U-MD6; a Sub-row da Média sai da barra no U-MD15.

## Fora daqui (entregas a outros domínios)
| ID | O quê | Dono |
|---|---|---|
| 78, 105 (Compose) | a página Compose | Álbum |
| 122, 220, 238 (Games) | «Put it in place» com níveis; página do jogo | Jogos |
| 219, 238 (Stories) | a página da história no mesmo esqueleto | Histórias |
| 123, 162, 177, 239, 259 | voz do encaixe, 1.ª vez na parede, paragens da visita | Guia |
| 126, 188, 189 | docs do WC, Lugar no mundo, Zonas, `w:` com filho | WC / WM |
| 200, 211 | o 1.º toque e as abas do On tap | On tap (OT) |
| 213, 237, 193, 266 | About na doca, Read along | DC |
| 228 | barra de 6, Visit no About | NB / DC |
| 170 (auditoria) | as bandas brancas fora da Média (a regra entra no U-MD2) | DC / tab App |
| 146, 165, 183, 204, 225, 245, 262 | listas «para outros domínios» | os domínios nomeados |

## Rastreio · cada ID → bloco ou dono (verificado por script: 0 IDs sem casa)
| IDs | Onde |
|---|---|
| 180, 210 | U-MD0 |
| 17, 19, 24, 25, 26, 27, 28, 29, 30, 31, 32, 38, 81, 109, 111, 113, 114, 244, 270, 273 | U-MD1 |
| 02, 04, 20, 100, 137, 144, 148, 154, 155, 166, 167, 168, 169, 170, 184, 185, 186, 187, 205, 241 | U-MD2 |
| 59, 65, 82, 95, 125, 145, 164, 174, 182, 191, 194, 198, 203, 223, 226, 227, 247, 251, 253, 257, 264, 267 | U-MD3 |
| 05, 51, 75, 99, 103, 107, 115, 120, 127, 128, 129, 130, 131, 133, 134, 147, 149, 150, 248, 268, 271 | U-MD4 |
| 06, 07, 21 | U-MD5 |
| 03, 22, 33 (pele, após formatos), 41, 42, 43, 44, 60, 62, 66, 71, 72, 84, 96, 98, 101, 110, 118, 136, 151, 230, 233, 254, 272 | U-MD6 |
| 10, 11, 23, 35, 64, 73, 83, 97, 102, 116, 119, 138, 139, 140, 153, 231, 274 | U-MD7 |
| 12, 14, 48, 56, 132, 252 | U-MD8 |
| 68, 79, 80, 199, 236, 255, 256, 263, 265 | U-MD9 |
| 54, 85, 104, 121, 124, 161, 171, 173, 179, 196, 216, 221, 229, 243, 249, 250 | U-MD10 |
| 176, 195, 206, 207, 234 | U-MD11 |
| 112, 141, 142, 143, 156 | U-MD12 |
| 15, 39, 53 | U-MD13 |
| 240, 242 | U-MD14 |
| 258, 260 | U-MD15 |
| 78, 105, 122, 123, 126, 146, 162, 165, 177, 183, 188, 189, 193, 200, 204, 211, 213, 219, 220, 225, 228, 237, 238, 239, 245, 259, 262, 266 | fora (tabela acima) |
| 01, 50, 152, 181, 201, 202, 222, 224, 246, 261, 269 | processo / registo (nada a construir) |
| 08, 09, 13, 16, 18, 34, 36, 37, 40, 45, 46, 47, 49, 52, 55, 57, 58, 61, 63, 67, 69, 70, 74, 76, 77, 86, 87, 88, 89, 90, 91, 92, 93, 94, 106, 108, 117, 135, 157, 158, 159, 160, 163, 172, 175, 178, 190, 192, 197, 208, 209, 212, 214, 215, 217, 218, 232, 235 | substituídas (nada a construir; ver a linha que as substitui) |
| C1 | feito |
