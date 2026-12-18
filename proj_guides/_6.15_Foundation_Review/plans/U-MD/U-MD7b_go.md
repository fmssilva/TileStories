# U-MD7b · O tempo do item, the skin: video, audio and animation on the item page, the Media Mini · L · skin
Brief for one worker round (**Opus**: three pieces on the new item page, the Mini's Media face in the card's one Mini, and the audio_guide data move on LivingRoom).

Read it whole first. Then read:
- `U-MD7.md` (the packet, with its 12 and 13 Dec updates: binding where they differ; this brief is binding over both);
- `U-MD7a_go.md` (built 6250fb1: `MediaPlayback`, the moved players, `SegmentBarRule`, `AudioPictureRule`, `AnimationViewRule`);
- `U-MD6b_go.md` (the page you build on: `PageView`, `TsItemBar`, `MediaItemPage`, `MediaItemPanel`);
- `_ledger.md`; `proj_guides/domains/media/arquivo/decisions.md`: the lines below and MD-569..576.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1), `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Media --focus Runtime/Playback Runtime/Rules Runtime/Page Runtime/Service`
- `python tools/ctx.py Card --focus Runtime/Audio Runtime/Blocks/Media`
- `python tools/ctx.py Services --focus Runtime/Ui/Components`

Never a bare `ctx.py Media`; never raise a cap.

**Runs after** U-MD6b part 2 (the item page exists). One Unity owner at a time.

## Look reference (`tools/sheet.py`; the mockup is the skin, never the Lab)
- Canonical prints: **md-03** (video: caption, numbered segment bar, 1× · −10 · ❚❚ · +10 · CC, panel «Video · today · 0:55», «CHAPTER 2 OF 4 · THE SQUARE»), **md-04** (audio: rings + bars, «Words», «TRANSCRIPT · CHAPTER 2» with the lit line), **md-08** (animation: ❚❚ · slider · 0:08/0:20 · Style; panel at «WATCH IT COME ALIVE · 3»), **md-24** (Media Mini on the AR screen), **md-23** (Full: the time kinds keep one row of commands).
- Sheet: `python tools/sheet.py proj_guides/domains/media/screens/screens.json --unity-dir <your prints> --out <scratch> --only md-03,md-04,md-08,md-24,md-23`.
- Heads: md-03/04/08 already carry md-09's head; md-23's head reads as md-09's (MD-572).
- Looks + formats: `_media.md` §1 (`ly_is_video_*`, `ly_is_audio_*`, `ly_is_anim_*`, `ly_mini_a_*`).
- **No current print:** the audio's Image, Carousel and Silent video pictures (md-04 shows Effect only); the video's two-row command layout; the Mini with a video cover (md-24 shows audio); the animation's end «Again»; the Floating video option (Off by default, MD-274). Build from the lines; report each as «no print: lines X».

## Goal
- **Video piece:** the segment bar on the frame's bottom edge (`SegmentBarRule`: one segment per chapter, 3 pt gap, current taller; names under it numbered «2 The square», only marks when they do not fit, the name on touch, MD-343/561); the time label «0:21 / 0:55»; the kind row 1× · −10 · ❚❚ · +10 · CC; caption overlay; tap zone 32 pt with ≥ 12 pt clear below (MD-477).
- **Audio piece:** exactly the video, only the picture changes (`AudioPictureRule`: Effect rings + bars default, MD-324; Image; Carousel by chapter, MD-562; Silent video); «Words», never «CC» (MD-288); transcript in the panel with the lit line (`TsReadAlong` reused), tap a line = seek.
- **Animation in place:** Animate on a picture with animations plays the first over the same frame; only the kind row swaps to ❚❚ · progress · time · Style; the panel scrolls (300 ms spring) to «Watch it come alive · N», rows = `TsListRow` expanded, the playing row marked; loops by the look (`AnimationViewRule`, MD-559); a one-shot ends on «Again».
- **Leaving while playing** (audio or video) = the Mini holds the sound with cover, title, «2 of 3 · 1:28», ❚❚, Guide, ⌃ and the chapter marks (MD-287/389): `CardMiniFace` gains the Media face (MD-573; one Mini, `IMiniFace`).
- **audio_guide move** (MD-303): `MediaRecordsMove` on LivingRoom: dry run, run, diff.
- The card's `VideoPanel`, `VideoBlockView`, `AudioGuideBlockView`, `AudioScrubber` stay Card clients and do not change on screen (MD-573).

**Not here:** the card's full-screen video page → item page (U-MD12); the Animate page and the wall playing (U-MD9b); the Guide's Mini position (MD-569, U-MD15); new Wall Life looks («New look…» = U-MD9).

**Done =** the five sheets with diff lists; the walk all yes; card audio/video prints identical before/after; the audio_guide diff on LivingRoom; fixtures green in the copied XML.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- [ ] MD-573 · U-MD7b: as peças de tempo do item (vídeo, áudio, animação sobre a moldura, barra de segmentos, linha do tipo, linha acesa da transcrição, linhas «Watch it come alive · N») são peças novas da Média sobre as peças da tab App; `VideoPanel`, `VideoBlockView`, `AudioGuideBlockView` e `AudioScrubber` ficam clientes do Cartão (a página de vídeo em ecrã inteiro do cartão aponta para a página do item no U-MD12); a face Média do Mini = o `CardMiniFace` alargado (um Mini, `IMiniFace`; o Cartão já lê a Média), nunca uma segunda face · líder Média (MD-L2) · U-MD7b
- [ ] MD-572 · Prints de referência com a cabeça antiga (md-12, md-16, md-17, md-23: «Photo · 1662» na cabeça, caminho D no md-17) leem-se com a cabeça do md-09 (caminho «Home › lugar › Media» a partir do 3.º nível, tipo · data na 1.ª linha do painel; MD-554, MD-567, que ganham ao MD-486); o resto de cada print vale tal como está · líder Média (MD-L2) · U-MD6b/7b/8b
- [ ] MD-343 · Nomes das secções na linha do tempo do vídeo/áudio opcionais (só as marcas quando não cabem; o nome aparece ao tocar) · dev 12 dez · rec. · U-MD6
- [ ] MD-561 · `SegmentBarRule`: um primeiro capítulo depois de 0 abre a barra com um segmento sem nome (0 até ao 1.º capítulo, nenhum capítulo); sem capítulos = um segmento inteiro sem nome; no ecrã os nomes vêm numerados («2 The square»), cada segmento enche-se até onde já tocou · worker U-MD7a (Arquiteto aceitou) · U-MD7a
- [ ] MD-477 · Barra de tempo: faixa de toque 32 pt (16 pt para cada lado); ≥ 12 pt livres por baixo antes do 1.º botão (nos vídeos com capítulos = os nomes, não tocáveis); token Unity-ahead --ts-scrub-clear · rec. · MD18
- [ ] MD-324 · Efeito «a tocar» do áudio (imagem por omissão, MD-102) = anéis + barras ao ritmo da voz; Reduzir movimento = parados · rec. · U-MD packets (colheita R3·2, m6_au_playing) · U-MD7
- [ ] MD-102 · Imagem do áudio = Efeito (por omissão) · Imagem · Carrossel · Vídeo sem som; substitui o Automático do MD-74 · rec. · MD7
- [ ] MD-562 · `AudioPictureRule`: o Carrossel mostra a imagem do capítulo (o índice do capítulo, preso à última imagem); sem capítulos a duração divide-se por igual pelas imagens; Imagem, Carrossel ou Vídeo sem imagem = Efeito · worker U-MD7a (Arquiteto aceitou) · U-MD7a
- [ ] MD-288 · Áudio no ecrã: o botão das palavras diz «Words», como no mundo (MD-230), não «CC» · rec. · LY-MD (12 dez)
- [ ] MD-559 · `AnimationViewRule` (MD-116, 139, 140, 153): `OnAnimate(estado, animações, plays_first, scroll_to_list)` → {a que toca, linha do tipo = animação, rolar até à lista}; `Loops(registo.loops, repete do look)` (vazio = o do look; o look sem valor = repete); fim de uma que não repete = «Again»; o «repete» do look vem da Wall Life (U-MD9); aqui só entra como argumento · líder Média · U-MD7a
- [ ] MD-274 · Fechar a página com um vídeo a tocar = o Mini segura o som com a capa e o capítulo, como o áudio (MD-35, uma só reprodução, MD-27); o vídeo pequeno a flutuar (MD-23) fica opção do Editor (Off) · Editor 1.2.12 › Item page › Leaving while playing (Mini (default) · Floating video) · rec. · MD-FINAL (conflito MD-23 ↔ MD-35)
- [ ] MD-287 · Mini com vídeo (MD-274) = a face do Mini como foi feita (TsMini, DC-85): ✕ · capa (fotograma com a marca ▶, ou 🎧 no áudio) · título + «Chapter 2 of 4 · …» · ❚❚ (principal) · ⌃; por baixo a linha do tempo com as marcas dos capítulos e «0:21 / 0:55»; a imagem para, o som continua · rec. · LY-MD (12 dez)
- [ ] MD-389 · Mini com média (MD-287 + MD-347): o Mini construído (Lab card/mini-player.js, no lugar da barra) com o Botão Guia do DC; ✕ · capa + marca do tipo · título numa linha · «2 of 3 · 1:28» · ❚❚ (vidro, Selecionado) · Guia · ⌃; a linha do tempo com as marcas dos capítulos no rodapé do Mini · rec. · LY-MD (12 dez)
- [ ] MD-347 · Mini e painéis pequenos confirmados contra as peças que já existem (DC: botão do Guia sempre presente, Mini do DC) antes da pele · dev 12 dez · LY-MD 2b + U-MD13
- [ ] MD-303 · Audio Guide e Antes/depois → registos num movimento único do Editor (`MediaRecordsMove`, como o `WorldDocumentMove`), corrido no bloco que muda a vista (U-MD6 então e agora, U-MD7 áudio), nunca antes; o U-MD1 dá só o esquema e o ensaio (o `WallDataMigrator` migra um ficheiro de cada vez e não cria registos) · rec. · U-MD packets (auditoria; afina MD-110 e o plano) · U-MD1
- [ ] MD-556 · A mudança (MD-27, 311): `Media/Runtime/Playback/` recebe `CardVideoService`, `IVideoOutput`, `UnityVideoOutput`, `ICardVideo`, `CardAudioService`, `ICardAudio`, `ClipLengthReader`, `CardAudioPlayer` (nomes mantidos, como o pacote; .meta com eles); `ChapterRule`, `TimeCodeRule`, `MiniPlayerRule`, `AudioSwitchRule` → `Media/Runtime/Rules/` (`AudioSwitchRule` recebe `queue` bool: `CardOptions` fica do Cartão); `CardSoundCoordinator` → `MediaPlayback` (C# simples, o único ciclo do `PlaybackRule`; o `MediaService` tem um, o arnês da Fase A constrói um); `CardAudioCoordinator` fica no Cartão (idas e vindas do cartão, `CardMiniFace`) e pergunta ao `MiniPlayerRule` da Média · líder Média · U-MD7a
- [ ] MD-569 · O Mini do Guia nas páginas da Média = o Mini e os painéis do domínio Guia/DC, sem esqueleto novo. Posição pelo espaço: página no ecrã com espaço → o Mini assenta acima da barra (a barra fica); página no mundo / doca com pouco espaço → o Mini fica sobre a barra principal (toma o lugar dela). Regra única de posição, dona = o anfitrião do painel do guia (GuidePanelHost) · dev 13 dez · U-MD15
- [x] DC-310 · Com o Mini do guia (ou o painel a flutuar) sobre o cartão, a barra do cartão fica e o Mini/painel assenta por cima dela; a barra não se esconde com o scroll enquanto o guia flutua (LY2 s04/s07/s08, LY2-09; substitui DC-141) · Arquiteto GO Q3 · U-DC23

### How the lines land here
- **Applied:** MD-573, MD-343/561/477 (segment bar view), MD-324/102/562 (audio picture), MD-288, MD-559 (animation in place), MD-274/287/389/347 (Mini face; Floating video = the Editor option, Off), MD-303 (audio_guide).
- **Later:** U-MD12 (the card's full-screen video page), U-MD9b (Animate page), U-MD15 (MD-569).
- **MD-569 (dev 13 Dec):** the Guide's Mini reuses the Guide/DC Mini and panels; position by space (screen page with room → above the bar, the bar stays; world/dock with little space → over the main bar). Here: the **Media** Mini on leaving is the card's one Mini (`CardMiniFace`, MD-573) and never shows together with the Guide's (MD-491); nothing in this round positions the Guide's Mini (U-MD15).

## What exists
| Piece | State |
|---|---|
| `MediaPlayback`, `CardVideoService`, `CardAudioService`, `CardAudioPlayer`, `IVideoOutput`, `UnityVideoOutput` | existe: Media/Runtime/Playback (U-MD7a) |
| `SegmentBarRule`, `AudioPictureRule`, `AnimationViewRule`, `ChapterRule`, `TimeCodeRule`, `MiniPlayerRule` | existe: Media/Runtime/Rules |
| `TsMini` (136) + `IMiniFace`; `CardMiniFace` (164); `GuideMiniFace` (199); `CardAudioCoordinator` (57) | existe: Services.Ui; Card/Runtime/Audio/Screen; Guide; Card |
| `TsReadAlong` (431) + `ReadAlongBandRule`; `VttRule` | existe: Services |
| `TsListRow`, `TsList`, `TsButton`, `TsSegmented` | existe: Services.Ui |
| `VideoPanel` (246), `VideoElement` (192), `VideoBlockView` (177), `AudioGuideBlockView` (193), `AudioScrubber` | existe: Card (stay; deps Card-only) |
| `MediaRecordsMove` (audio_guide path) | existe: Media/Editor (dry-run tested in U-MD1b) |
| `VideoPiece`, `AudioPiece`, `AnimationOverlay`, `TsSegmentBar`, a Media Mini face | nada encontrado: `class VideoPiece\|AudioPiece\|AnimationOverlay\|TsSegmentBar\|MediaMiniFace` under `Framework/**` |

## Files
- create: `Media/Runtime/Page/Pieces/VideoPiece.cs`, `AudioPiece.cs` (Effect frames rings + bars; Reduce Motion = still), `AnimationOverlay.cs` (over the frame; the base picture stays); `Services/Runtime/Ui/Components/Media/TsSegmentBar.cs` (the view of `SegmentBarRule`; also the Mini's foot line); `Media/Runtime/Page/TimeRows.cs` (kind rows per kind from `KindCommandsRule` ids).
- change: `MediaItemPanel.cs` (transcript block, «Watch it come alive · N» list, chapter line); `Card/Runtime/Audio/Screen/CardMiniFace.cs` (Media face: cover from the record's picture, title, «n of N · time», chapter marks; tap = reopen the item at the same point through `MediaService`).
- Editor: 1.2.12 › Item page › Leaving while playing (Mini (default) · Floating video) live; the 4.6/5.2 `moved` video rows land here (`editor-rows`); counts + EDITOR_INDEX.md.
- data run: LivingRoom audio_guide blocks → records with `transcript`.

## Steps
1. Card audio/video prints before (the gallery's audio/video pages, `CardVideoGalleryTests`, `CardAudioGalleryTests`).
2. Video piece + `TsSegmentBar` + rows → sheet md-03.
3. Audio piece (Effect, then Image, Carousel, Silent video) + transcript lit line, tap = seek → sheet md-04.
4. Animation in place + the list → sheet md-08.
5. Mini Media face → sheet md-24; Full for a time kind → md-23.
6. audio_guide move (dry run, run, diff).
7. Card prints after: identical. Visual walk, then tests.

## Visual walk
1. md-03: segments with a 3 pt gap, current taller; names numbered; narrow = marks only, name on touch; 0:21 / 0:55. [sheet + frames]
2. Tap −10 / +10 / ❚❚ / 1×; CC toggles the caption. [log]
3. md-04: rings + bars move with the voice; Reduce Motion = still; «Words». [sheet + frames]
4. Image / Carousel (picture changes with the chapter) / Silent video. [prints ×3, no print to match]
5. Transcript: lit line follows; tap a line = seek there. [frames + log]
6. md-08: Animate plays the first at once; row swap; panel scrolls 300 ms to the list; playing row marked; one-shot ends on «Again». [sheet + frames]
7. Leave while playing (audio, video): the Mini holds the sound, cover, «2 of 3 · 1:28», chapter marks; tap = back at the same point. [sheet md-24 + print]
8. Card audio/video blocks before/after: identical. [diff]
9. Four looks. [prints]

## Tests (feature tier)
- **EditMode, new:** `TimeRowsTests` (rows per kind: video CC, audio Words, animation Style), `CardMiniFaceMediaTests` (cover, words, tap target).
- **EditMode, kept:** `SegmentBarRuleTests`, `AudioPictureRuleTests`, `AnimationViewRuleTests`, `MediaPlaybackTests`, `PlaybackRuleTests`, `CardAudioServiceTests`, `CardVideoRulesTests`, `AudioMediaTests`, `VideoMediaTests`, `MediaRecordsMoveTests`, `RulePurityTests`, `AssemblyLevelTests`, `EditorRowBindingTests`.
- **PlayMode, new:** `MediaItemTimeSceneTests` (real taps: ±10, segment tap = seek, transcript line = seek, Animate → list scroll, leave → Mini → reopen).
- **PlayMode, kept:** `PoiCardAudioSceneTests`, `PoiCardVideoSceneTests`, `PoiCardRealAudioTests`, `PoiCardRealVideoTests`, `CardAudioGalleryTests`, `CardVideoGalleryTests`, `MediaItemPageSceneTests`, `MediaServiceSceneTests`.
- **Planted break, seen red once:** the audio row says «CC» → `TimeRowsTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.TimeRowsTests","TileStories.Editor.Tests.CardMiniFaceMediaTests","TileStories.Editor.Tests.SegmentBarRuleTests","TileStories.Editor.Tests.AudioPictureRuleTests","TileStories.Editor.Tests.AnimationViewRuleTests","TileStories.Editor.Tests.MediaPlaybackTests","TileStories.Editor.Tests.PlaybackRuleTests","TileStories.Editor.Tests.CardAudioServiceTests","TileStories.Editor.Tests.CardVideoRulesTests","TileStories.Editor.Tests.AudioMediaTests","TileStories.Editor.Tests.VideoMediaTests","TileStories.Editor.Tests.MediaRecordsMoveTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.MediaItemTimeSceneTests","TileStories.Tests.PoiCardAudioSceneTests","TileStories.Tests.PoiCardVideoSceneTests","TileStories.Tests.PoiCardRealAudioTests","TileStories.Tests.PoiCardRealVideoTests","TileStories.Tests.CardAudioGalleryTests","TileStories.Tests.CardVideoGalleryTests","TileStories.Tests.MediaItemPageSceneTests","TileStories.Tests.MediaServiceSceneTests"]`
  - Check each name's namespace in its file before the run.

## Out of scope
U-MD12 (card video page → item page), U-MD9 (Animate page, «New look…»), U-MD8b (3D/360), U-MD10 (the time kinds on the wall, md-13), U-MD15 (MD-569, the Guide in Média).

## Stop condition
- Stop and report when the five sheets, the walk, the move diff and the XML are done.
- A card audio/video case changes its result = revert that step, report (never edit a case to pass).
- A print cannot be matched = stop that screen, ask (`visual-check` §1), go on.
- The Mini face needs a second `TsMini` = stop and report (one Mini, MD-573).

## Report
`round-close`, plus: the ID checklist; per screen the sheet path and diff list; screens built with no print; card prints before/after; the audio_guide diff; planted-break evidence; XML paths; learning notes.

## Open questions (recommendation taken; go on)
1. A Media item playing while the card's own audio block plays: one playback (`PlaybackRule`) decides, as today (rec.); no new rule.
2. The Mini's cover for a video: the poster frame with the ▶ mark (MD-287, rec.) vs the current frame. Rec. poster.
