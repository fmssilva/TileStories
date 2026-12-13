# U-MD7 · Item page · time: video, audio, animation in place; one playback in MediaService; the Mini on leaving · L · engine now · skin after LY-MD
Shared rules + names: `_README.md` §1-§5. Gate: engine open; skin = LY-MD validated. Depends on U-MD6 (`MediaItemPage`, `MediaItemPanel`, the command lists, `FullViewRule`) and U-MD1 (`PlaybackRule`, `MediaService.Play`, `IMediaPlayer`, `MediaRecordsMove`).

## Goal
- **Video, audio and animation** on the one item page:
  - video: progress on the frame's bottom edge in **one segment per chapter** (3 pt gap, the current taller; names under it on screen), times under it; kind row 1× · −10 · ❚❚ · +10 · CC · ⤢ (no ⚙);
  - audio = exactly the video, only the picture changes: **Effect** «playing» (rings + bars, default) · Image · Carousel · Silent video; transcript synced (tap a line = seek); a chapter with `part` lights the wall;
  - animation in place: Animate on a photo with animations plays the first at once over the same frame; only the kind row swaps to ❚❚ · progress · time · Style; the panel scrolls to the list «Watch it come alive · N» (300 ms spring), rows `TsListRow` expanded, the playing row marked; loops by preset.
- **One playback (MD-27, MD-311):** the card's players and coordinators enter `MediaService`: `CardVideoService`, `CardAudioService` + `CardAudioPlayer`, `CardSoundCoordinator`, `CardAudioCoordinator` become Media's (one owner, `PlaybackRule` decides).
- **Leaving while playing** (audio or video) = the Mini holds the sound with cover and chapter (MD-35, MD-274; Floating video = Editor option, Off). `CardMiniFace` gains the Media face (one Mini, `IMiniFace`).
- `MediaRecordsMove` runs for **audio_guide** (MD-303): the block's clip + transcript → a record with `transcript`.

**Done =**
- **Prints:** video item (one row vs two rows; segments; chapter name 1 s in the time label on a tap), audio item (Effect, Image, Carousel; transcript lit line), animation in place (playing, the list scrolled, Style), leaving while playing → the Mini (audio and video); card audio/video blocks before/after the move (identical).
- **Fixtures** green in the copied XML; the audio_guide move diff on LivingRoom.

## Decisions (verbatim, ticked)
- [x] MD-10 · Vídeo: capítulos em segmentos, legendas on, ±10 s, PiP → Mini · rec. · → em parte substituída por MD-23, MD-73 (comandos; o vídeo pequeno)
- [x] MD-11 · Áudio: transcrição sincronizada (tocar salta) + capítulo com `part` acende a parede · rec.
- [x] MD-23 · O vídeo que fica pequeno flutua à direita por baixo da pesquisa (pausa, progresso, ✕), nunca sobre a barra · rec. · MD2 · [!] com MD-35 (uma reprodução, o Mini): por decidir → MD-274
- [x] MD-35 · Fechar o visualizador com áudio a tocar → o Mini mostra capa, capítulo, ▶‖ e progresso; um toque reabre no mesmo ponto · rec. · MD4
- [x] MD-64 · Áudio = exatamente o vídeo; só muda a imagem: o autor escolhe imagem, carrossel ou efeito simples «a tocar» · pedido dele · MD2 r2 · → em parte substituída por MD-102 (a imagem do áudio)
- [x] MD-73 · Vídeo: progresso na borda de baixo com capítulos, tempos por baixo; linha 1× · −10 ❚❚ +10 · CC · ⤢ (sem ⚙) · rec. · MD6
- [x] MD-83 · A linha do tempo do vídeo mostra os intervalos dos capítulos/secções · pedido dele · MD2 r3
- [x] MD-97 · Barra do vídeo = um segmento por capítulo (3 px de folga, o atual mais alto), nomes por baixo · rec. · MD7
- [x] MD-102 · Imagem do áudio = Efeito (por omissão) · Imagem · Carrossel · Vídeo sem som; substitui o Automático do MD-74 · rec. · MD7
- [x] MD-116 · Animate numa foto com animações = no sítio: a moldura anima a mesma foto, a 1.ª (ordem do autor) toca logo; Animate aceso (estado «open»); as miniaturas dão lugar às animações em chips; linha ❚❚ · progresso · tempo · Style; Calm com Reduzir movimento; Animate aceso ou ‹ volta ao carrossel no mesmo item · Editor 1.2.12 › Animation view: Loop (On) · Plays the first at once (On) · código `AnimationViewRule` (puro) no `MediaPage` · rec. · MD8 · → em parte substituída por MD-139, MD-140 (sem chips; repetir por predefinição)
- [x] MD-119 · Animação: comandos ❚❚ · progresso arrastável · tempo · Style (estilos da predefinição) · loop; On the wall leva a animação a tocar nos azulejos; Compose · Full como em todas · Editor 5.1 uma animação › Base · Owner · Effect preset · Styles · Calm; 5.2 Looks by kind › Effect presets · rec. · MD8 · → em parte substituída por MD-140, MD-230
- [x] MD-138 · Lista das animações no painel: título «Watch it come alive · N» (PT «Vê-a ganhar vida · N»); cada linha com o ícone Animate; a que toca fica marcada com ❚❚ · Editor 7/8 palavras (Languages & Terms) · rec. · MD9 (comentário 8)
- [x] MD-139 · Animate (estrutura dele): a mesma página do item; só a linha do tipo troca para os comandos da animação (❚❚ · progresso · tempo · Style); carrossel, painel e linha comum iguais; escolhe-se cada animação na lista do painel; o painel fica o normal do item (sobre o item e a animação) · código `AnimationViewRule` só troca a linha · rec. · MD9 (muda MD-116/117: saem os chips no lugar das miniaturas)
- [x] MD-140 · Repetir: por predefinição do efeito (ambiente repete: luzes, água; história toca 1× e acaba em «Again»); autoplay da 1.ª ao tocar Animate · Editor 5.2 › Effect presets › Loops (On/Off) · 5.1 uma animação › Loops (empty = o da predefinição) · 1.2.12 › Animation view › Plays the first at once (On) · dados `preset.loops`, `animation.loops?` · rec. · MD9 (muda o Loop global do MD-116)
- [x] MD-153 · Animate: tocar rola o painel de descrição até à lista (mola 300 ms; Reduzir movimento = salto) e marca a 1.ª como escolhida e a tocar; Animate em Selected; a página fica centrada no item · Editor 1.2.12 › Animation view › Scrolls to the list (On) · código `AnimationViewRule.OnAnimate` → `ScrollTo(list)` · rec. · MD10 (comentário 5; estende MD-139)
- [x] MD-231 · Linha do tempo na borda de baixo da peça (vídeo, áudio, animação): um segmento por capítulo (3 pt de folga, o atual mais alto), sem nomes; o tempo «0:21 / 0:55» numa etiqueta por cima da ponta esquerda; arrastar ou tocar num segmento salta e mostra o nome do capítulo 1 s nessa etiqueta; o nome do capítulo atual fica na sobrelinha do painel («Chapter 2 of 4 · The square») · código `SegmentBarRule` (o do vídeo) · rec. · MD14 (comentário c)
- [x] MD-274 · Fechar a página com um vídeo a tocar = o Mini segura o som com a capa e o capítulo, como o áudio (MD-35, uma só reprodução, MD-27); o vídeo pequeno a flutuar (MD-23) fica opção do Editor (Off) · Editor 1.2.12 › Item page › Leaving while playing (Mini (default) · Floating video) · rec. · MD-FINAL (conflito MD-23 ↔ MD-35)
- [x] MD-324 · Efeito «a tocar» do áudio (imagem por omissão, MD-102) = anéis + barras ao ritmo da voz; Reduzir movimento = parados · rec. · U-MD packets (colheita R3·2, m6_au_playing) · U-MD7
Cited (home U-MD2, the list row used here):
- [x] MD-154 · Cada linha da lista colapsada: pré-visualização · título · duração · ▶; se a animação tem descrição própria, chevron à direita (⌄/⌃); tocar no chevron ou na linha abre-a; a que toca fica marcada (fundo + barra de progresso) · Editor 5.1 uma animação › About (opcional) · código `TsListRow` + estado novo «expanded» (elemento da tab App, 1.2.4 List and row) · dados `animation.about?` · rec. · MD10 (comentário 5)

### ID checklist
- **Applied here:**
  - MD-73 + MD-83 + MD-97 + MD-231 (video bar: segments per chapter, 3 pt gap, current taller; screen = names under it; edge/world = no names, time label «0:21 / 0:55» over the left end, tap/drag a segment = seek + chapter name 1 s in the label; the current chapter in the panel's overline «Chapter 2 of 4 · The square») via `SegmentBarRule` over `ChapterRule`.
  - MD-10 live parts (chapters, captions on, ±10 s) and MD-11 (synced transcript, tap = seek; a chapter's `part` lights the wall: an event for U-MD10/Wall).
  - MD-64 + MD-102 + MD-324 (audio = video; picture Effect (default) · Image · Carousel · Silent video; the Effect = rings + bars).
  - MD-116/139/140/153 live parts (Animate in place; only the kind row swaps; plays the first at once; scrolls the panel to the list; Selected; loops by the preset; `animation.loops?` overrides).
  - MD-119 live part (animation commands ❚❚ · draggable progress · time · Style; On the wall / Compose / Full as in all).
  - MD-138 («Watch it come alive · N» / PT «Vê-a ganhar vida · N»; each row with the Animate icon; the playing row ❚❚).
  - MD-35 + MD-274 (the Mini holds the sound; Leaving while playing Mini (default) · Floating video).
- **Cited:** MD-154 (`TsListRow` expanded, U-MD2; the list's rows here). MD-27 one playback (U-MD1 rule; the owners move here).
- **N/A: superseded parts:** MD-10 «PiP → Mini» and MD-23 floating video as default (→ MD-73, MD-274); MD-116 chips (→ MD-139); MD-119 «loop» global (→ MD-140); MD-230 for the world rows (U-MD10).

## Depends on (built)
- Card (moves here): `Card/Runtime/Video/CardVideoService.cs` (220 lines, the one video owner; `IVideoOutput`, `UnityVideoOutput`, `ICardVideo`), `Card/Runtime/Video/Screen/CardVideoPlayer.cs`, `Card/Runtime/Video/CardSoundCoordinator.cs` (45), `Card/Runtime/Audio/CardAudioService.cs` (392, the one audio owner; fades, queue), `ICardAudio`, `ClipLengthReader`, `Card/Runtime/Audio/Screen/CardAudioPlayer.cs` (87), `CardAudioCoordinator.cs` (56), `Card/Runtime/Rules/Audio/MiniPlayerRule.cs` (16), `AudioSwitchRule.cs`, `Card/Runtime/Rules/Video/ChapterRule.cs` (56), `Card/Runtime/Rules/Blocks/TimeCodeRule.cs`.
- Card views that stay (clients of the owners): `Blocks/Media/VideoPanel.cs` (245, one player drawn by inline + full), `VideoBlockView`, `Blocks/Guides/AudioGuideBlockView.cs` (192), `AudioScrubber.cs` (86).
- Services: `Services/Runtime/Audio/VttRule.cs` (127, WebVTT parse + `TextAt`); `TsReadAlong` + `ReadAlongBandRule` + `ReadAlongRule` (the lit line, DC as built).
- Mini (DC as built): `Services/Runtime/Ui/Components/Mini/TsMini.cs`, `IMiniFace`, `Card/Runtime/Audio/Screen/CardMiniFace.cs` (161 lines; **being edited in the working tree by the current Unity owner**: rebase on it, never overwrite).
- U-MD1: `PlaybackRule` (moved `CardSoundRule`), `IMediaPlayer`, `MediaService.Play/Playing/PlaybackChanged`, `MediaRecordsMove`.
- U-MD2: `TsAnimatedIcon`, `TsListRow` expanded. U-MD6: `MediaItemPage`, `MediaItemPanel`, `FullViewRule`.

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named».
- **Doc final:** b rows «Item · vídeo» (`m15_it_video_s` / `m15_it_video_w`), «Item · áudio» (`mf_it_audio_s` / `mf_it_audio_w`), «Item · animação (lista no painel)» (`m15_it_anim_s` / `m15_it_anim_w`), «Mini com o áudio» (`02_place_mini`); c «Leitores e linha do tempo» (move to Media; `SegmentBarRule` over `ChapterRule`); g «Barra de itens vs barra do cartão vs Mini» (no Mini print in the world).
- **R12** («R12 · 1»): `m15_it_video_s` (two rows; Compose in the common), `m15_it_video_w` (timeline on the edge), `m15_it_anim_s`, `m15_it_anim_w`; `m15_cap_video`.
- **R11** («2 · … 7 tipos»): `m14_it_video_s` / `_w`, `m14_it_audio_s` / `_w` (Words lit), `m14_it_anim_s` / `_w`; the timeline text (segments, no names, label 1 s).
- **R7** («R7 · 3 · Animate rola até à lista»): `m10_i_c2`, `m10_a_play`, `m10_a_exp` (expanded row).
- **R6** («R6 · 3 · Animate: o ícone, a lista e a vista»): `m9_icon_pl`, `m9_icon_yl`, `m9_k_anim`, `m9_k_video`, `m9_k_audio`.
- **R5** («R5 · 2 · A vista da Animação»): `m8_b_pic`, `m8_b_anim`, `m8_b_menu` (rejected).
- **R4** («R4 · 5 · Áudio: os níveis de imagem no Editor»): `m7_au_video`; `m7_h_video`.
- **R3** («R3 · 2 · Vídeo tipo YouTube e áudio = vídeo», «A imagem do áudio: 3 opções»): `m6_t_video`, `m6_t_audio`, `m6_au_carousel`, `m6_au_playing` (rings + bars, MD-324), `m6_t_anim`.
- **R1** (record): `06_video`, `07_video_small` (MD-23, now an option), `08_audio`.

## Lab source to port
- None saved for the Media item (mockups). The card's audio/video behaviour is already ported (Card `_3.1 step 9A/9B`).

## Unity today
- **Exists, move (MD-311; no copy left in Card):**
  - `CardVideoService`, `IVideoOutput`, `UnityVideoOutput`, `ICardVideo` → `Media/Runtime/Playback/` (namespace `TileStories.Media`, names kept or `MediaVideoService` only if the developer asks; the packet keeps the names to keep the diff small).
  - `CardAudioService`, `ICardAudio`, `ClipLengthReader`, `CardAudioPlayer` → `Media/Runtime/Playback/`.
  - `CardSoundCoordinator` + `CardAudioCoordinator` → folded into `MediaService` (its `PlaybackRule` loop and the card-comings hook); the hosts (`PoiCardHost`, Phase A harness) call `MediaService` instead.
  - `ChapterRule`, `TimeCodeRule` (the time parse it needs), `MiniPlayerRule`, `AudioSwitchRule` → `Media/Runtime/Rules/`.
  - Card views (`VideoPanel`, `VideoBlockView`, `AudioGuideBlockView`, `AudioScrubber`, `CardVideoPlayer`) stay in Card as clients through `BlockBindContext.Audio/Video` (now Media's interfaces).
  - `MediaRecordsMove` runs for audio_guide on LivingRoom (dry run, run, diff; MD-303).
- **Exists, change:** `CardMiniFace` → shows a Media item when the playing thing is a Media item (cover = the record's picture, chapter name, ▶/❚❚, progress; tap = reopen the item at the same point). One face per owner stays the `IMiniFace` pattern; no second Mini.
- **New** (nada encontrado: `class SegmentBarRule|AnimationViewRule|AudioPictureRule|MediaVideoPiece|MediaAudioPiece|AnimationPiece` under `Framework/**`):
  - `Media/Runtime/Rules/SegmentBarRule.cs` (pure, over `ChapterRule`): `(chapters, duration, widthPt, gapPt=3, current) → segment rects, current taller; hit → (chapter, time)`; label text «0:21 / 0:55» + chapter name for 1 s.
  - `Media/Runtime/Rules/AudioPictureRule.cs` (pure, MD-102): `(record.audio_picture?, images, silentVideo) → Effect | Image | Carousel | Video`; Carousel changes with the chapter.
  - `Media/Runtime/Rules/AnimationViewRule.cs` (pure, MD-116/139/140/153): `OnAnimate(state, animations, playsFirst, scrollsToList) → {playing id, kindRow = AnimationRow, scrollTo = list}`; `Loops(preset, record)`; `Next/End` → «Again» for one-shot.
  - `Media/Runtime/Page/Pieces/VideoPiece.cs`, `AudioPiece.cs` (Effect «playing» drawn with `TsAnimatedIcon`-style frames: rings + bars; Reduce Motion = still), `AnimationOverlay.cs` (plays over the frame; the base picture stays).
  - The common animation player for the record kind `animation` over a picture is the Wall Life look renderer (U-MD9, MD-328) when the base is a picture; here only the item page's host.

## Data
- **F:** ±10 s; segment gap 3 pt; chapter label 1 s; spring 300 ms; Effect default; Mini on leaving.
- **A:** `app/media.json › item.leaving` (U-MD1) · `animate.plays_first` (On) · `animate.scrolls_to_list` (On).
- **P (record):** `chapters[]`, `transcript` (+ by language), `audio_picture?` ("effect" · "image" · "carousel" · "video", empty = Effect), `animation {preset, loops?, about?}` (U-MD1 fields; `audio_picture` joins `MediaRecord` here).
- **V (session):** playback position and chapter live in `MediaService` (doc final f); the expanded row.

## Editor
- **1.2.12 Media kit › Item page:** the video player's options and the player part of «Picture viewer · Video player» (the 4.6 / 5.2 `moved` entries land here: captions on, video tap, speed list, transcript On); Leaving while playing (U-MD1 row, now live).
- **1.2.12 › Animation view:** Plays the first at once (`app.media:animate.plays_first`, On) · Scrolls to the list (`animate.scrolls_to_list`, On).
- **5.1 a record:** Chapters (time + name cells) · Transcript (file + by language) · Image of the audio (Effect · Image · Carousel · Video, MD-102) · Animation › Loops (empty = the preset's, MD-140) · About (optional, MD-154).
- **5.2 Effect presets › Loops** (On/Off): the Wall Life look's knob (MD-328; U-MD9 owns the presets view).
- **Index change:** `app.design-system.media-kit.item-page-video-player`, `.animation-view-plays-first`, `.animation-view-scrolls-to-list`; `library.all-media.record-image-of-the-audio`, `.record-chapters`, `.record-transcript`, `.record-animation-loops`; the 4.6 / 5.2 video rows' `moved` targets; counts + EDITOR_INDEX.md.

## Steps
1. **Engine A, the move:** players, services, coordinators and rules to Media; `PlaybackRule` loop inside `MediaService`; hosts updated. Card audio/video EditMode + PlayMode green before anything else.
2. **Engine B:** `SegmentBarRule`, `AudioPictureRule`, `AnimationViewRule` + tests; record field `audio_picture`; Editor rows.
3. **Engine C:** `MediaRecordsMove` for audio_guide (dry run, run, diff).
4. **Skin A:** video piece + segment bar + commands (one/two rows) in the item page.
5. **Skin B:** audio piece (Effect / Image / Carousel), transcript lit line (`TsReadAlong` reused), tap = seek.
6. **Skin C:** animation in place + the panel list; the Mini on leaving (audio, video).
7. Visual walk, then tests.

## Visual walk
1. Video: one segment per chapter, 3 pt gap, current taller; names under on screen; tap a segment = seek + label shows the chapter 1 s. [measured + frames]
2. Kind row 1× · −10 · ❚❚ · +10 · CC · ⤢; video width → two rows (`CommandRowsRule`). [print]
3. Audio: Effect rings + bars at the voice's rhythm (RM = still); Image; Carousel changes with the chapter; transcript line lit, tap = seek. [prints ×3 + log]
4. A chapter with `part` raises the event (log line; the wall lighting is U-MD10). [log]
5. Animate on a photo with 3 animations: the first plays at once over the frame; kind row swaps; the panel scrolls to «Watch it come alive · 3» (300 ms), row marked ❚❚ with progress; Style; loops per preset; a one-shot ends on «Again». [strip]
6. One playback: start a video while an audio plays → the audio pauses (and the other way). [log]
7. Leave the item while playing: the Mini shows cover, chapter, ▶/❚❚, progress; a tap reopens at the same point. Option Floating video (Off) shows the small video right under the search. [prints ×2]
8. Card audio/video blocks before/after the move: identical. [diff]

## Tests (feature tier)
- **EditMode, new:** `SegmentBarRuleTests`, `AudioPictureRuleTests`, `AnimationViewRuleTests` (plays first, scroll, loops by preset/override, Again), `MediaPlaybackServiceTests` (two players → `PlaybackRule`; leaving → Mini wanted), `MediaRecordsMoveAudioGuideTests`.
- **EditMode, changed (namespace/using only):** `CardVideoRulesTests` (ChapterRule cases), `AudioRulesTests`, `CardAudioServiceTests`, `AudioMediaTests`, `VideoMediaTests`, `MiniRuleTests`, `PlaybackRuleTests` (U-MD1).
- **PlayMode, new:** `MediaItemTimeSceneTests` (real taps: segment seek, ±10, CC, transcript tap, Animate, leaving → Mini, reopen at the point).
- **PlayMode, kept green (the move's guard):** `PoiCardAudioSceneTests`, `PoiCardVideoSceneTests`, `PoiCardRealAudioTests`, `PoiCardRealVideoTests`, `CardAudioGalleryTests`, `CardVideoGalleryTests`, `MiniSceneTests`, `ReadAlongSceneTests`.
- **Planted break, seen red once:** `PlaybackRule` lets two players run → `MediaPlaybackServiceTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.SegmentBarRuleTests","TileStories.Editor.Tests.AudioPictureRuleTests","TileStories.Editor.Tests.AnimationViewRuleTests","TileStories.Editor.Tests.MediaPlaybackServiceTests","TileStories.Editor.Tests.MediaRecordsMoveAudioGuideTests","TileStories.Editor.Tests.CardVideoRulesTests","TileStories.Editor.Tests.AudioRulesTests","TileStories.Editor.Tests.CardAudioServiceTests","TileStories.Editor.Tests.AudioMediaTests","TileStories.Editor.Tests.VideoMediaTests","TileStories.Editor.Tests.MiniRuleTests","TileStories.Editor.Tests.PlaybackRuleTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.MediaItemTimeSceneTests","TileStories.Tests.PoiCardAudioSceneTests","TileStories.Tests.PoiCardVideoSceneTests","TileStories.Tests.PoiCardRealAudioTests","TileStories.Tests.PoiCardRealVideoTests","TileStories.Tests.CardAudioGalleryTests","TileStories.Tests.CardVideoGalleryTests","TileStories.Tests.MiniSceneTests","TileStories.Tests.ReadAlongSceneTests"]`
  - The kept-green list is long: run it in parts ≤ 15 min, alone, under the heavy lock.

## Risks / traps
- The move is the risk (≈ 900 lines of owners + every card media fixture). Step 1 lands green before any new view.
- The card's `audio_when_another_starts` and `keep_audio_on_close` settings keep working: they become `MediaService` reads of the card's settings through the host (Card → Media), never Media → Card.
- `CardMiniFace` is in the current Unity owner's working tree: rebase on it.
- Real audio/video fixtures need the device-free outputs (`ManualVideoOutput`, as `MediaSpikeRig` does in tests).

## Out of scope
- The world tab's timeline on the piece's edge and the world piece (U-MD10). The Animate page and the wall's animations (U-MD9). The Guide's voice (Guide). Speed 1× in the world (only in Full, MD-230).

## Report
round-close + ID checklist + visual-walk table + the move's file table (from → to) + audio_guide move diff + prints `TestEvidence/U-MD7/` + XML.

## LY-MD notes
- The Mini in the world has no print (doc final g): its seat on the dock is the DC round (MD-260·2, U-MD15).

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- New lines here: MD-343 (chapter names on the time line optional: only the marks when they do not fit; the name shows on touch; `SegmentBarRule`), MD-347 (Mini and small panels checked against the built DC pieces: `TsMini` + `CardMiniFace`, the Guide button always present, before the skin), MD-355 (`length` feeds «0:55» and the head), MD-288 («Words», never «CC», on audio).
- **Dev 12 Dec (MD-328 b + MD-357):** an animation's preset and styles are Wall Life look ids. 5.1 an animation › Effect preset = a picker of the Wall Life library's looks + **«New look…»**: it creates a new `EffectDefinition` in the Wall Life library (today `wall-life.json › looks`, 5.2 Media looks; Undo one step), then picks it; never a copy or override inside the record. New animation elements or tokens a look needs go through Wall Life / the App tab, not the item. Calm and Reduce Motion = the look's `calm` / `reduced` forms (`animation.calm` is gone).
- Tests add: `MediaAnimationLookRowsTests` (New look writes one look to the library, the record holds only its id; a second record can pick it).

## Update 13 Dec · Média lead (MD-555..560; binding over this packet)
- Split: **U-MD7a engine** (`U-MD7a_go.md`) = steps 1-2 of this packet without the Mini face and without the audio_guide run, plus the «Scrolls to the list» rows; **U-MD7b skin** = steps 3-7 (pieces, rows, transcript, Animate list, Mini face, MD-303 run, PlayMode) after U-MD6b + LY-MD.
- `CardSoundCoordinator` is not folded into `MediaService` as a second copy: `MediaService`'s own loop (U-MD6a) and it merge into one plain C# `MediaPlayback` (MD-556). `CardAudioCoordinator` stays in Card (card comings/goings, `CardMiniFace`).
- `AudioSwitchRule` takes a bool (`CardOptions` stays Card's). The look's «repeats» is U-MD9's; `AnimationViewRule.Loops` takes it as an argument (MD-559).
- The 5.1 rows (Chapters, Transcript, Image of the audio) already exist (U-MD1b); only the «Scrolls to the list» row is new (MD-560).

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-03, md-04, md-08, md-24. Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).

## Update 13 Dec · MD-L2 (binding over this packet)
- Go-plan: `U-MD7b_go.md` (MD-573: new Media pieces; `VideoPanel`/`VideoBlockView`/`AudioGuideBlockView` stay Card clients; the Mini face = `CardMiniFace` extended). Look reference: md-03, 04, 08, 24, 23.
