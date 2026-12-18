# U-MD7a · O tempo do item, the engine: one playback in Media (the move), the segment bar, the audio's picture, Animate in place · L · engine (no skin)
Brief for one worker round (**Opus**: it moves ~900 lines of the card's audio and video owners into Media under every card media fixture, and merges two playback loops into one; the three rules are pure).

Read it whole first. Then read:
- `U-MD7.md` (the packet, with «Update 12 Dec»: binding where they differ; this brief is binding over both);
- `_ledger.md`;
- `proj_guides/domains/media/arquivo/decisions.md`: the lines below, MD-555..560 (this round's);
- `U-MD6a_go.md` (`MediaService.Play/Release`, `IMediaPlayer`, the voice: built de608b7).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `editor-rows` (two kit rows), `visual-check` (Editor rows only), `unity-playmode-fixture` (the rows' real-click tests), `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Card --focus Runtime/Audio Runtime/Video Runtime/Rules/Audio Runtime/Rules/Video Runtime/Sheet/Screen`
- `python tools/ctx.py Media --focus Runtime/Rules Runtime/Service Editor`
- `python tools/ctx.py Services --focus Runtime/Audio`

Never a bare `ctx.py Media`; never raise a cap.

**Runs after** U-AP1a (both touch `PoiCardHost`; one Unity owner at a time). `Card/Runtime/Audio/Screen/CardMiniFace.cs` is in another owner's working tree: **never touch it** in this round (the Mini's Media face is U-MD7b).

## Goal
- **One playback, one owner (MD-27, MD-311).** The card's audio and video owners move into Media (names kept, MD-556).
  - `CardSoundCoordinator` merges with `MediaService`'s own loop into one plain C# `MediaPlayback`:
    - `MediaService` holds one;
    - the card's owners register with it as `IMediaPlayer`;
    - a host without a `MediaService` (the gallery harness) builds one.
  - The card's views stay Card's clients.
  - Nothing changes on screen.
- **Three pure rules** for U-MD7b's pieces: `SegmentBarRule` (MD-557), `AudioPictureRule` (MD-558), `AnimationViewRule` (MD-559).
- **Two kit rows:** «Scrolls to the list», for the app and the wall (MD-560).

**Not here:**
- the video, audio and animation pieces and their command rows;
- the transcript's lit line on the item page;
- the Mini's Media face;
- the audio_guide move's run on LivingRoom (MD-303);
- the PlayMode item scenes.

All of these are U-MD7b, after U-MD6b and the LY-MD prints.

**Done =**
- Every card audio/video EditMode and PlayMode fixture is green in the copied XML with **unchanged** cases (only `using`/namespace lines change).
- The three rule fixtures and the playback merge fixtures are green.
- The two rows are printed (dark skin) with their real-click tests.
- The planted break was seen red once.
- `git grep CardSoundCoordinator` = none.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- [ ] MD-10 · Vídeo: capítulos em segmentos, legendas on, ±10 s, PiP → Mini · rec. · → em parte substituída por MD-23, MD-73 (comandos; o vídeo pequeno)
- [ ] MD-11 · Áudio: transcrição sincronizada (tocar salta) + capítulo com `part` acende a parede · rec.
- [ ] MD-23 · O vídeo que fica pequeno flutua à direita por baixo da pesquisa (pausa, progresso, ✕), nunca sobre a barra · rec. · MD2 · [!] com MD-35 (uma reprodução, o Mini): por decidir → MD-274
- [ ] MD-27 · Um só `MediaService` (Open · Go · Back · Close de volta à origem), uma reprodução de cada vez, eventos para o contexto do guia · rec. · MD3
- [ ] MD-35 · Fechar o visualizador com áudio a tocar → o Mini mostra capa, capítulo, ▶‖ e progresso; um toque reabre no mesmo ponto · rec. · MD4
- [ ] MD-64 · Áudio = exatamente o vídeo; só muda a imagem: o autor escolhe imagem, carrossel ou efeito simples «a tocar» · pedido dele · MD2 r2 · → em parte substituída por MD-102 (a imagem do áudio)
- [ ] MD-73 · Vídeo: progresso na borda de baixo com capítulos, tempos por baixo; linha 1× · −10 ❚❚ +10 · CC · ⤢ (sem ⚙) · rec. · MD6
- [ ] MD-83 · A linha do tempo do vídeo mostra os intervalos dos capítulos/secções · pedido dele · MD2 r3
- [ ] MD-97 · Barra do vídeo = um segmento por capítulo (3 px de folga, o atual mais alto), nomes por baixo · rec. · MD7
- [ ] MD-102 · Imagem do áudio = Efeito (por omissão) · Imagem · Carrossel · Vídeo sem som; substitui o Automático do MD-74 · rec. · MD7
- [ ] MD-116 · Animate numa foto com animações = no sítio: a moldura anima a mesma foto, a 1.ª (ordem do autor) toca logo; Animate aceso (estado «open»); as miniaturas dão lugar às animações em chips; linha ❚❚ · progresso · tempo · Style; Calm com Reduzir movimento; Animate aceso ou ‹ volta ao carrossel no mesmo item · Editor 1.2.12 › Animation view: Loop (On) · Plays the first at once (On) · código `AnimationViewRule` (puro) no `MediaPage` · rec. · MD8 · → em parte substituída por MD-139, MD-140 (sem chips; repetir por predefinição)
- [ ] MD-119 · Animação: comandos ❚❚ · progresso arrastável · tempo · Style (estilos da predefinição) · loop; On the wall leva a animação a tocar nos azulejos; Compose · Full como em todas · Editor 5.1 uma animação › Base · Owner · Effect preset · Styles · Calm; 5.2 Looks by kind › Effect presets · rec. · MD8 · → em parte substituída por MD-140, MD-230
- [ ] MD-138 · Lista das animações no painel: título «Watch it come alive · N» (PT «Vê-a ganhar vida · N»); cada linha com o ícone Animate; a que toca fica marcada com ❚❚ · Editor 7/8 palavras (Languages & Terms) · rec. · MD9 (comentário 8)
- [ ] MD-139 · Animate (estrutura dele): a mesma página do item; só a linha do tipo troca para os comandos da animação (❚❚ · progresso · tempo · Style); carrossel, painel e linha comum iguais; escolhe-se cada animação na lista do painel; o painel fica o normal do item (sobre o item e a animação) · código `AnimationViewRule` só troca a linha · rec. · MD9 (muda MD-116/117: saem os chips no lugar das miniaturas)
- [ ] MD-140 · Repetir: por predefinição do efeito (ambiente repete: luzes, água; história toca 1× e acaba em «Again»); autoplay da 1.ª ao tocar Animate · Editor 5.2 › Effect presets › Loops (On/Off) · 5.1 uma animação › Loops (empty = o da predefinição) · 1.2.12 › Animation view › Plays the first at once (On) · dados `preset.loops`, `animation.loops?` · rec. · MD9 (muda o Loop global do MD-116)
- [ ] MD-153 · Animate: tocar rola o painel de descrição até à lista (mola 300 ms; Reduzir movimento = salto) e marca a 1.ª como escolhida e a tocar; Animate em Selected; a página fica centrada no item · Editor 1.2.12 › Animation view › Scrolls to the list (On) · código `AnimationViewRule.OnAnimate` → `ScrollTo(list)` · rec. · MD10 (comentário 5; estende MD-139)
- [ ] MD-154 · Cada linha da lista colapsada: pré-visualização · título · duração · ▶; se a animação tem descrição própria, chevron à direita (⌄/⌃); tocar no chevron ou na linha abre-a; a que toca fica marcada (fundo + barra de progresso) · Editor 5.1 uma animação › About (opcional) · código `TsListRow` + estado novo «expanded» (elemento da tab App, 1.2.4 List and row) · dados `animation.about?` · rec. · MD10 (comentário 5)
- [ ] MD-231 · Linha do tempo na borda de baixo da peça (vídeo, áudio, animação): um segmento por capítulo (3 pt de folga, o atual mais alto), sem nomes; o tempo «0:21 / 0:55» numa etiqueta por cima da ponta esquerda; arrastar ou tocar num segmento salta e mostra o nome do capítulo 1 s nessa etiqueta; o nome do capítulo atual fica na sobrelinha do painel («Chapter 2 of 4 · The square») · código `SegmentBarRule` (o do vídeo) · rec. · MD14 (comentário c)
- [ ] MD-274 · Fechar a página com um vídeo a tocar = o Mini segura o som com a capa e o capítulo, como o áudio (MD-35, uma só reprodução, MD-27); o vídeo pequeno a flutuar (MD-23) fica opção do Editor (Off) · Editor 1.2.12 › Item page › Leaving while playing (Mini (default) · Floating video) · rec. · MD-FINAL (conflito MD-23 ↔ MD-35)
- [ ] MD-303 · Audio Guide e Antes/depois → registos num movimento único do Editor (`MediaRecordsMove`, como o `WorldDocumentMove`), corrido no bloco que muda a vista (U-MD6 então e agora, U-MD7 áudio), nunca antes; o U-MD1 dá só o esquema e o ensaio (o `WallDataMigrator` migra um ficheiro de cada vez e não cria registos) · rec. · U-MD packets (auditoria; afina MD-110 e o plano) · U-MD1
- [ ] MD-311 · Regra «reutilizar e fundir» (Dev 12 dez) aplicada aos duplicados do código: moldura = `TsMediaFrame` (o `MediaFrame` do cartão passa a cliente, DC-224, U-MD6); pinça = `PinchRule` (o `ZoomPanSurface`/`ZoomPanRule` leem-no, U-MD6); reprodução = `MediaService` (o `CardSoundRule` passa a `PlaybackRule` no U-MD1, os coordenadores entram no U-MD7); cartão na parede = o `CardOnWallView` cresce para anfitrião da World page (U-MD3); folha = `TsSheet` (U-MD3) · rec. · U-MD packets (Dev 12 dez) · U-MD1/U-MD3/U-MD6/U-MD7
- [ ] MD-324 · Efeito «a tocar» do áudio (imagem por omissão, MD-102) = anéis + barras ao ritmo da voz; Reduzir movimento = parados · rec. · U-MD packets (colheita R3·2, m6_au_playing) · U-MD7
- [ ] MD-288 · Áudio no ecrã: o botão das palavras diz «Words», como no mundo (MD-230), não «CC» · rec. · LY-MD (12 dez)
- [ ] MD-343 · Nomes das secções na linha do tempo do vídeo/áudio opcionais (só as marcas quando não cabem; o nome aparece ao tocar) · dev 12 dez · rec. · U-MD6
- [ ] MD-347 · Mini e painéis pequenos confirmados contra as peças que já existem (DC: botão do Guia sempre presente, Mini do DC) antes da pele · dev 12 dez · LY-MD 2b + U-MD13
- [ ] MD-355 · `length` (segundos) nos registos de vídeo, áudio e animação (DC-34), para «0:55» (MD-111) e o subtítulo (MD-281); o Editor lê-o do ficheiro; 0 = desconhecido · rec. · líder Média (colheita DC-34) · U-MD1a
- [ ] MD-506 · Som: a voz do Guia entra no `PlaybackRule` como mais um leitor: quando o Azu fala, o vídeo/áudio/Read along pausa (pílula «Paused · Azu is talking») e retoma sozinho no fim se foi ele que pausou; escrever a pergunta não pausa; Animate (mudo) continua · ⚠ Guia + Média: precisa do OK dele · rec. · MD19
- [ ] MD-527 · Voz do Guia no `PlaybackRule` (MD-506): o leitor ganha `IsVoice`; a voz que começa pausa o que toca e lembra-o; quando acaba retoma só esses (o que o visitante pausou não retoma); Animate e loops mudos nunca contam; `IMediaPlayer` ganha `IsVoice` e `Resume()`; o leitor da voz regista-se no U-MD15 (MD-513); a pílula «Paused · Azu is talking» é da pele · líder Média · U-MD6a
- [ ] MD-555 · U-MD7 parte-se: U-MD7a motor (agora: a mudança da reprodução única para a Média, `SegmentBarRule`, `AudioPictureRule`, `AnimationViewRule`, a linha «Scrolls to the list») · U-MD7b pele (peças vídeo/áudio/animação na página do item, Mini com a face da Média, correr a mudança audio_guide MD-303, PlayMode) depois do U-MD6b e das impressões LY-MD · líder Média · U-MD7a
- [ ] MD-556 · A mudança (MD-27, 311): `Media/Runtime/Playback/` recebe `CardVideoService`, `IVideoOutput`, `UnityVideoOutput`, `ICardVideo`, `CardAudioService`, `ICardAudio`, `ClipLengthReader`, `CardAudioPlayer` (nomes mantidos, como o pacote; .meta com eles); `ChapterRule`, `TimeCodeRule`, `MiniPlayerRule`, `AudioSwitchRule` → `Media/Runtime/Rules/` (`AudioSwitchRule` recebe `queue` bool: `CardOptions` fica do Cartão); `CardSoundCoordinator` → `MediaPlayback` (C# simples, o único ciclo do `PlaybackRule`; o `MediaService` tem um, o arnês da Fase A constrói um); `CardAudioCoordinator` fica no Cartão (idas e vindas do cartão, `CardMiniFace`) e pergunta ao `MiniPlayerRule` da Média · líder Média · U-MD7a
- [ ] MD-557 · `SegmentBarRule` (MD-97, 231, 343): `Layout(capítulos, duração, largura, folga 3 pt, atual)` → um segmento por capítulo, o atual mais alto; nomes por baixo só no ecrã e só se couberem todos, senão só as marcas e o nome ao tocar; `Hit(x)` → capítulo + tempo; `Label(t, duração, capítulo tocado há < 1 s)` → «0:21 / 0:55» ou o nome do capítulo · líder Média · U-MD7a
- [ ] MD-558 · `AudioPictureRule` (MD-64, 102, 324): `Of(registo)` → Effect (vazio) · Image · Carousel · Video; Carousel muda com o capítulo (`PictureAt(registo, t)`); Reduzir movimento = o Efeito parado; sem imagem nenhuma = Effect · líder Média · U-MD7a
- [ ] MD-559 · `AnimationViewRule` (MD-116, 139, 140, 153): `OnAnimate(estado, animações, plays_first, scroll_to_list)` → {a que toca, linha do tipo = animação, rolar até à lista}; `Loops(registo.loops, repete do look)` (vazio = o do look; o look sem valor = repete); fim de uma que não repete = «Again»; o «repete» do look vem da Wall Life (U-MD9); aqui só entra como argumento · líder Média · U-MD7a
- [ ] MD-560 · Editor U-MD7a: 1.2.12 › Animation view › «Scrolls to the list» (`animate.scroll_to_list`, On) e o mesmo em 3.1.8 This wall changes (os dados e o `MediaKitRule` já existem; só faltam as linhas) · líder Média · U-MD7a

### How the lines land here
- **Applied:**
  - MD-27 and MD-311 (the move and one loop);
  - MD-506 and MD-527 (the voice stays in the one loop: the merge must keep `MediaServiceTests`' voice cases);
  - MD-555..560;
  - the rule parts of MD-73, 83, 97, 231, 343 (segments) · MD-64, 102, 324 (the audio's picture) · MD-116, 139, 140, 153 (Animate in place) · MD-35/274 (`MiniPlayerRule` moved, the decision unchanged).
- **U-MD7b (skin):**
  - the pieces and rows of MD-10, 11, 73, 119, 138, 154, 231, 288 («Words», never «CC», on audio), 324 (rings + bars drawn), 343, 355 («0:55» from `length`);
  - MD-347 (the Mini against `TsMini` + `CardMiniFace`);
  - MD-35/274 (the Mini on leaving: the face);
  - MD-303 (the audio_guide run);
  - MD-23 (Floating video option, Off).
- **Elsewhere:** U-MD9 (Animate page, look presets, «New look…» MD-357, the look's «repeats»); U-MD10 (the world piece's time line; a chapter's `part` lighting the wall); U-MD15 (the Guide's voice player registering).

## What exists (read before planning; «existe: <owner>» / «nada encontrado: <searches>»)
| Step | Finding |
|---|---|
| Video owner | **existe:** `Card/Runtime/Video/`: `CardVideoService` (220 lines), `IVideoOutput` (31), `UnityVideoOutput` (122), `ICardVideo` (70). Users: Card Runtime 5, Card Tests 9, `Card/Dev` 1, `DevTools/Device` 1 (asmdef reference needed). |
| Audio owner | **existe:** `Card/Runtime/Audio/`: `CardAudioService` (392; `IAudioOutput` from Services), `ICardAudio` (64), `ClipLengthReader` (56), `Screen/CardAudioPlayer` (87, MonoBehaviour: the one AudioSource; `OutputRouteWatcher` from Services). |
| Loops | **existe twice (the merge):** `Card/Runtime/Video/CardSoundCoordinator` (46; built by `CardOwners` :22 and `Card/Dev/CardGalleryHarness`) and `MediaService.Play/Release/Evaluate` (`Media/Runtime/Service/MediaService.cs` :300-345; `_players`, `_was`, `_pausedByVoice`, `PlaybackChanged`). Both run `Media/Runtime/Rules/PlaybackRule`. |
| Card glue (stays) | **existe:** `Card/Runtime/Audio/Screen/CardAudioCoordinator` (56; uses `CardMiniFace`, `CardSettings`, `CardStrings`) and `Card/Runtime/Sheet/Screen/CardOwners` (owner wiring :47-99). |
| Rules | **existe:** `Card/Runtime/Rules/Video/ChapterRule` (56), `Rules/Blocks/TimeCodeRule` (35; also used by `PoiEditor/Editor` ×2), `Rules/Audio/MiniPlayerRule` (16), `Rules/Audio/AudioSwitchRule` (39; reads `CardOptions.AudioQueue` from `Card/Runtime/Data/CardConfigData.cs`). Their tests: `CardVideoRulesTests` (Card), `Services/Tests` (MiniPlayerRule, AudioSwitchRule cases: grep). |
| New rules | **nada encontrado:** `class SegmentBarRule\|AudioPictureRule\|AnimationViewRule` under `Framework/**` (grep: none). |
| Data | **existe (U-MD1a):** `MediaRecord.chapters` (`MediaChapter {at, name, part}`), `transcript` + `transcript_by_language`, `audio_picture`, `picture[]`, `length`; `MediaAnimation {base, owner, preset, styles, loops ""/on/off}` (`Media/Runtime/Data/MediaKinds.cs:211`); kit `animate.plays_first`, `animate.scroll_to_list` + `MediaKitRule` (:45-46, :77-78). **nada encontrado:** a «repeats» value on a Wall Life look (`EffectDefinition`: id, name, kind, motion, knobs, calm, reduced, still, cost, cue: no loops; U-MD9's). |
| Rows | **existe:** 1.2.12 › Animation view › «Plays the first at once» (`app.design-system.media-kit.animate-plays-first`, `EditorIndex.json:3942`; 3.1.8 twin :10258; `MediaKitRows` :100); 5.1 Chapters · Transcript · Image of the audio (`MediaRecordRows` :228-258). **nada encontrado:** the «Scrolls to the list» row (grep `scroll-to-list\|scrolls-to-list`: none). |
| Move tool | **existe:** `Media/Editor/MediaRecordsMove.cs` (142; audio_guide clip + captions → an audio record, dry run built in U-MD1b): not run here. |
| Fakes | **existe:** `Card/Dev/ManualVideoOutput`, `DevTools/ManualAudioOutput` (device-free outputs). |

## Files
**Move (`git mv` the `.cs` with its `.meta`: the GUIDs stay; namespace → `TileStories.Media`; names kept):**
- `Card/Runtime/Video/{CardVideoService,IVideoOutput,UnityVideoOutput,ICardVideo}.cs` → `Media/Runtime/Playback/`
- `Card/Runtime/Audio/{CardAudioService,ICardAudio,ClipLengthReader}.cs` → `Media/Runtime/Playback/`
- `Card/Runtime/Audio/Screen/CardAudioPlayer.cs` → `Media/Runtime/Playback/` (its scene/prefab references are by GUID: check `git grep <guid>` before and after)
- `Card/Runtime/Rules/Video/ChapterRule.cs`, `Rules/Blocks/TimeCodeRule.cs`, `Rules/Audio/{MiniPlayerRule,AudioSwitchRule}.cs` → `Media/Runtime/Rules/`
- `AudioSwitchRule.Decide(..., string mode)` → `(..., bool queue)`. Card passes `mode == CardOptions.AudioQueue`. `CardAudioService`'s setting reader turns into a `Func<bool>`.

**Create:**
- `Media/Runtime/Playback/MediaPlayback.cs`. It is plain C# and the one loop:
  - `Play(IMediaPlayer)`, `Release`, `Playing`, `event Changed`;
  - the body of today's `MediaService.Evaluate`, moved, with the voice's resume (MD-506/527).
  - `MediaService` holds `public MediaPlayback Playback { get; }`, and its `Play/Release/Playing/PlaybackChanged` delegate to it (callers unchanged).
- Adapters `CardAudioService : IMediaPlayer` and `CardVideoService : IMediaPlayer`, either implemented on the owners (preferred: they are Media's now) or as two small adapters if a member clashes.
- `Media/Runtime/Rules/SegmentBarRule.cs`, `AudioPictureRule.cs`, `AnimationViewRule.cs` (pure).

**Change:**
- `Card/Runtime/Sheet/Screen/CardOwners.cs`: no `CardSoundCoordinator`. The two owners register with `MediaService.Of(session).Playback` (or the harness's own `MediaPlayback`).
- `Card/Dev/CardGalleryHarness.cs`: builds a `MediaPlayback`.
- Every `using`. Asmdefs: `DevTools/Device` and `Card/Dev` → `TileStories.Media`. Check that `AssemblyLevelTests` still passes (Card → Media is downward; Media never names Card).
- `Media/Editor/MediaKitRows.cs` + `EditorIndex.json`: the two rows (MD-560), the same pattern as «Plays the first at once»; `render_index.py`.

**Delete:** `Card/Runtime/Video/CardSoundCoordinator.cs` (+ `.meta`): its job is `MediaPlayback`'s.

## The rules' shapes
```csharp
// SegmentBarRule (MD-557): rects in points, left to right; gap between; the current one taller
public readonly struct Segment { public readonly float X, Width; public readonly bool Current; public readonly string Name; }
public static List<Segment> Layout(IReadOnlyList<MediaChapter> chapters, float duration, float width, float gap = 3f, float now = 0f);
public static bool NamesFit(IReadOnlyList<Segment> segments, Func<string, float> measure);   // all or none (MD-343)
public static (int chapter, float time) Hit(IReadOnlyList<Segment> segments, float x, float duration);
public static string Label(float now, float duration, string touchedName, float touchedAgo);   // «0:21 / 0:55» or the name for 1 s
// AudioPictureRule (MD-558)
public enum Picture { Effect, Image, Carousel, Video }
public static Picture Of(MediaRecord audio);                      // "" or unknown = Effect; Image/Carousel with no picture = Effect
public static string PictureAt(MediaRecord audio, float t);       // the carousel's picture of the chapter at t
public static bool EffectMoves(bool reduceMotion) => !reduceMotion;
// AnimationViewRule (MD-559)
public readonly struct Opened { public readonly string Playing; public readonly bool ScrollToList; }
public static Opened OnAnimate(IReadOnlyList<MediaRecord> animations, bool playsFirst, bool scrollsToList);   // author order
public static bool Loops(string recordLoops, bool? lookRepeats);  // "on"/"off" win; "" = the look's; the look silent = true
public static bool ShowsAgain(bool loops, bool ended) => !loops && ended;
```
- With no chapters there is one segment, the whole width, unnamed. Chapters past the duration are cut. A zero duration → no segments (the bar hides).

## Data examples
```json
{ "id": "rp-video", "kind": "video", "length": 55, "chapters": [ {"at": 0, "name": "The square"}, {"at": 21, "name": "The palace"}, {"at": 40, "name": "1755"} ] }
{ "id": "bells", "kind": "audio", "audio_picture": "carousel", "picture": ["bells-1.jpg", "bells-2.jpg", "bells-3.jpg"], "chapters": [ {"at": 0, "name": "The tower"}, {"at": 70, "name": "The ringers", "part": "w:tower"} ] }
{ "id": "rp-anim-1", "kind": "animation", "animation": { "base": {"m": "rp-1662"}, "preset": "wl-water-shimmer", "loops": "" } }
```
- Layout at 300 pt, 3 pt gap, now = 25 → widths ≈ (300 − 6) × [21, 19, 15]/55 = 112.2 · 101.6 · 80.2. The second is Current.
- `PictureAt(bells, 80)` = `bells-2.jpg`.
- `Loops("", null)` = true; `Loops("off", true)` = false.

## Steps
1. **The move only** (no behaviour change): `git mv`, namespaces, usings, asmdefs, the `AudioSwitchRule` bool.
   - Card audio/video EditMode, then the PlayMode list below: all green before step 2.
   - Record the GUID check.
2. **The merge:** `MediaPlayback`; `MediaService` delegates; the owners as `IMediaPlayer`; `CardSoundCoordinator` deleted.
   - New `MediaPlaybackTests` (two owners → one plays; voice pause/resume kept; release mid-play; a harness without `MediaService`).
   - **Planted break:** `MediaPlayback` skips `PlaybackRule.Pause` → the two-players case is red; restore.
3. **The three rules** + fixtures (the examples above + the empty cases).
4. **The two rows**, index, `render_index.py`; real-click tests; the walk.
5. The whole filter; copy the XML.

## Visual walk (Editor; **dark skin**; default width and 620 pt; `visual-check`)
1. 1.2.12 › Animation view: «Scrolls to the list» under «Plays the first at once», On greyed as the framework's. [yes/no]
2. Setting it Off writes only `animate.scroll_to_list "off"` (diff shown); «Own · Reset»; one Undo removes it. [yes/no]
3. 3.1.8 This wall changes: the same row, «inherits · the App tab». [yes/no]
4. At 620 pt: no clipped labels; the (i) column aligned. [yes/no]

An ugly print blocks the commit.

## Tests (feature tier)
- **EditMode, new:** `SegmentBarRuleTests`, `AudioPictureRuleTests`, `AnimationViewRuleTests`, `MediaPlaybackTests`.
- **EditMode, changed (using/namespace lines only; the same cases):** `CardVideoRulesTests`, `CardAudioServiceTests`, `AudioMediaTests`, `VideoMediaTests`, the `Services/Tests` cases of `MiniPlayerRule`/`AudioSwitchRule` (the bool argument), `PlaybackRuleTests`, `MediaServiceTests` (voice cases unchanged), `MediaKitRowsTests` (+ the two rows), `MediaKitRuleTests`.
- **PlayMode, the move's guard (unchanged; in parts ≤ 15 min, alone):** `PoiCardAudioSceneTests`, `PoiCardVideoSceneTests`, `PoiCardRealAudioTests`, `PoiCardRealVideoTests`, `CardAudioGalleryTests`, `CardVideoGalleryTests`, the Mini scene tests (grep `MiniProbe` users), `MediaServiceSceneTests`.
- **Guards:** `RulePurityTests` (the three rules, `MediaPlayback` holds no Unity object), `AssemblyLevelTests`, `DomainShapeTests` (Media gains `Playback/`: update its expected folder list only if the test lists folders, citing MD-556), `StaticStateGuardTests`, `EditorRowBindingTests`, `LiveSyncFieldMatrixTests` (the new rows: rows or reasons, as MD-418/422).
- **Planted break:** step 2. Seen red once.
- **Run rules:**
  - check each class's namespace on disk; no CORE, no FULL;
  - heavy lock, ≥ 1.5 GB free; restart Unity if it has been up > 12 h;
  - wait on the Editor log's `[TestRun] ended`; copy `TestResults.xml` after each run.

## See first
- `md2_media.html`, read for behaviour (not looks):
  - doc final c «Leitores e linha do tempo»;
  - R14 c (MD-231: segments, the label 1 s);
  - R11 · 2 (`m14_it_video_w`: the bar on the edge, no names);
  - R12 · 1 (`m15_it_video_s`);
  - R3 · 2 (`m6_au_carousel`, `m6_au_playing`);
  - R7 · 3 (`m10_a_play`: Animate scrolls to the list);
  - R6 · 3 (`m9_k_anim`).
- `U-MD7.md` «Unity today» and «Risks / traps».
- **Code:** every file in «What exists».

## Out of scope
- **U-MD7b:**
  - the pieces (video, audio with Effect/Image/Carousel/Silent video, animation over the frame);
  - the kind rows (1× · −10 · ❚❚ · +10 · CC/Words · ⤢; Animate's ❚❚ · progress · time · Style);
  - the transcript lit line and tap = seek on the item page;
  - «Watch it come alive · N» and its rows;
  - the Mini's Media face (`CardMiniFace`, MD-347);
  - Floating video;
  - the audio_guide run (MD-303);
  - `MediaItemTimeSceneTests`.
- **Elsewhere:** U-MD9 (looks, «New look…», the look's repeats); U-MD10 (world time line, `part` lighting); renaming the moved `Card*` classes (a question below).

## Stop condition
Stop and report when any of these happens:
- All of the above is green in the copied XML, the walk is all yes, LivingRoom `Data/` is clean, and `CardSoundCoordinator` is gone.
- Any card audio/video case changes its result after step 1 or 2: revert that step and report (never edit a case to pass).
- A moved file needs a Card type that cannot move (beyond `CardOptions`): leave that file in Card, note it, go on.
- A guard goes red and needs a change outside these files: report; do not widen.

## Report
`round-close`, plus:
- the ID checklist;
- the move table (from → to, GUID kept yes/no);
- the loop before/after (who registers what);
- the voice evidence;
- the rule examples' outputs;
- the dark-skin print paths with each walk answer;
- the planted-break evidence;
- the XML paths;
- tokens used;
- learning notes.

Questions go in the report, each with your recommendation; then go on.
- **Open (lead's recommendation: keep the names now, rename in one later cleanup round if the developer asks):** should the moved owners become `MediaAudioService` / `MediaVideoService`?
