# U-DC18 · One Azu · M · engine now · skin after LY2
Shared rules + names: `_README.md`. OK given 10 Dec (DC-192: the main bar's ✦ in the AppShell). Needs U-DC13 (`TsComet.Path`). Before U-DC20 (Azu leaves the button).

## Goal
Azu is in one place at a time; every other place of his shows the empty slot (the app's ✦ in 45 % ink with the ring: the Avatar button's new state «Out»); a jump between places leaves a short comet trail; the main bar's ✦ opens the guide panel from itself, Azu hops from home into the panel's head, the ✦ turns Selected and closes it.
**Done =** prints of the 6 places with and without Azu × 4 looks + the jump strip with the comet match the look source; `MascotPresenceTests`, `AvatarBadgeRuleTests`, `OneAzuSceneTests`, `GuidePanelPlacesTests` green in the copied XML; never two faces on screen (a test asserts it).

## Decisions (verbatim)
- [x] DC-190 · Lugar vazio = o ✦ da app em tinta 45 % com o aro (estado «Out» do Botão avatar, tab App); substitui o aro tracejado (DC-170) · rec. · DC6 · aceite 10 dez
- [x] DC-191 · Rasto: cometa dourado curto (≤ 60 pt, some em 0,25 s); Playful + 3 linhas de movimento e pó só no salto; nada fica no ecrã; Reduzir movimento sem rasto; Calmo/poupança só cometa · rec. · DC6 · aceite 10 dez
- [x] DC-192 · Um só Azu na app: `MascotPresence` (Guia) sabe onde está; os outros sítios mostram ✦; prioridade painel › mostrar › Mini › flutuar › casa; ✦ da barra principal: o painel cresce dele, o Azu salta de casa para a cabeça, o ✦ fica Selecionado e fecha (em vez do botão inerte cinzento) · rec. · DC6 · aceite 10 dez
- [x] DC-193 · Toques: o Azu fora = o seu botão (mesmos toques DC-65); lugar vazio toque = ❚❚ e a pausa trá-lo de volta; toque longo 0,35 s pega nele; largado ≤ 2 cm (0,79 in × dpi) do botão salta para dentro; noutro sítio fica até ao fim do lugar; arrastar sem toque longo rola; Premium não arrasta no cartão; a mão ensina uma vez «Drag me home» · rec. · DC6 · aceite 10 dez
- [x] DC-199 · Conflitos: ordem única visitante › painel aberto › guia a falar › guia a mostrar › oferta › resto; movimento: Reduzir movimento › Calmo/poupança › Estilo; regras novas: pinch do visitante acaba o zoom do guia; a leitura acende o texto à vista (bloco, senão legendas; bolha só no chat); o contorno para enquanto o Azu voa; os cantos ganham ao lugar do Azu; o gravador traz o Azu à cabeça do painel; só o toque longo pega no Azu · rec. · DC6 · aceite 10 dez
- [x] DC-217 · Um só efeito «Comet» da tab App (`TsComet`, 1.2.5) para o contorno vivo, o rasto do Azu e a cauda da frase · rec. · DC7 · aceite 10 dez
- Depends on (built): 
- [x] DC-57 · Um só «Botão Guia IA» em todo o lado (CTA e controlo): cara da mascote + selo em baixo com a ação ou o estado (▶ começar, ❚❚ pausa, ondas quando fala) + aro que mostra a duração do tour enquanto fala; o mesmo componente na cabeça do painel, na barra, a flutuar no meio ecrã e no Mini, só o tamanho muda; o painel deixa de ter o botão Play à parte · Dev 09 dez · comentários DC2 #2/#15 · elemento novo da tab App «Botão avatar» + Guia · aceite 10 dez
- [x] DC-64 · Tab App 1.2.4 «Botão avatar» (novo; Unity `TsAvatarButton` a partir do `GuideCapsule`): cara da mascote escolhida + aro (tempo do tour) + selo (ação/estado); S 44 · M 52 · L 64; estados CTA · a falar · pausa · a ouvir · a pensar + Selecionado · rec. · DC2-R · aceite 10 dez
- [x] DC-65 · Toque: na cabeça do painel o botão age (começar · pausa · retomar); noutros sítios sem tour abre o painel do guia a crescer do botão (DC-43/44/45); com tour pausa/retoma · rec. · DC2-R
- [x] DC-66 · Avatar Selecionado = acento por trás da mascote (AT-25); painel aberto = Selecionado; CTA+Selecionado = os dois · rec. · DC2-R
- [x] DC-73 · `MascotProfile` = o leitor único no Unity (id, nome, imagem, modelo; por público; o visitante pode mudar); o `url()` sai de `Mascot.uss`; teste guarda; Lab nome via `mascotName()` · rec. · DC2-R · aceite 10 dez

## See first
- Look source: LY2 validated prints when they exist; until then:
- `dc3/g6_seat.jpg` (b chosen: the Mini and the bar's Guide item show the ✦ in ink while Azu sits on the picture), `dc3/g6_trail_strip.jpg` (jump: 3 motion lines + dust → climbs the screen edge with the short comet → lands, the comet fading → nothing stays; b = comet chosen), `dc3/g6_one_strip.jpg` (main screen: tap ✦ → the panel grows from ✦ → Azu hops from home to the head → ✦ Selected), `dc3/g6_one_opts.jpg` (b: Selected and closes — chosen; a: inert grey — rejected), `dc3/g6_final.jpg` (✦ in the Mini and the bar).
- DC3 doc › DC6 §1-§4 (the table «Onde aparece a cara… / Com o Azu noutro sítio», the taps table), «Matriz de conflitos» rows «Azu fora × Mini ⌃ × painel aberto», «Azu fora × lugar vazio × pausa», «Cometa do rasto × cometa do contorno», «Um só Azu × ✦ da barra principal», «Gravador (véu) × Azu fora».

## Lab source to port
- `world/guide-button.js` `azJump`/`azArc` (:288-297): duration `--ts-duration-slow` × 1.6 = 0.576 s, in-out; frames near (0, scale 1, opacity 1) → mid at .5 (dx/2, dy/2 − 60 px, scale .75) → far (dx, dy, scale .3, opacity 0); Reduce Motion or mascot play off = a fade (2 × 0.2 s); Calm: fade only (0.36 s).
- No empty slot and no trail in the Lab src (`azIn()` keeps the mascot in the ✦, :22, :215): numbers from the decisions: ✦ in ink 45 % with the ring; trail ≤ 60 pt, gone in 0.25 s; Playful + 3 motion lines and a dust puff (0.2 s) only at the jump and the landing.

## Unity today
- Exists, change:
  - `Services/Runtime/Ui/Components/Buttons/AvatarBadgeRule.cs`: `AvatarState.Out` (empty slot: no face, the ✦ icon `sparkles` in `--ts-ink` at 45 %, the ring kept: the tour's time still runs; badge = what a tap does, unchanged: ❚❚ / ▶ per DC-193); `Word(Out)` = `gcap_pause`/`gcap_resume` per the tour.
  - `Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs`: draws Out (the face hidden, the ✦ shown; the CTA light stays, DC-75).
  - Clients that show Azu's face: `Guide/Runtime/Ask/Screen/GuidePanelView.cs` (the head, L), `Card/Runtime/Sheet/Screen/CardGuideButton.cs` (floating at Half, M — Card), the card bar's Guide item (Card, `CardNavModel` fixed item), `Guide/Runtime/Tour/Screen/GuideMiniFace.cs` (Mini, S), `Guide/Runtime/Mascot/Screen/MascotFigureView.cs` (home on the wall; still picture today).
  - `AppShell/Runtime/Main/GuidePanelHost.cs` + `MainScreenHost.cs`: the main bar's `menu` item (✦, `AppShellSettings` items): opens the panel growing from it (`OpenFromOrigin`, exists), Selected while open, a tap closes (today's toggle kept, Selected look added).
- New:
  - `Guide/Runtime/Mascot/MascotPresence.cs` (pure): `enum MascotPlace { Home, Panel, Show, Mini, Float, Bar, Out, Wall, Off }`; `Holder(PresenceInput)` → the one place holding Azu by priority **panel open › showing › Mini › floating › home** (DC-192); `Shows(place)` → Face | Star; mascot off (7.1) → every place Star; the recorder open → Panel (DC-199); `Moves(from, to)` → whether a jump plays and its kind (arc | fade).
  - `Services/Runtime/Ui/Components/Buttons/AvatarSlots.cs`: a tiny registry the Card and the Guide put their `TsAvatarButton`s in by slot key (`panel`, `float`, `bar`, `mini`); the Guide's presence host sets `Out` on every slot but the holder. Services-level so the Card's buttons join without the Card knowing the Guide.
  - `Guide/Runtime/Mascot/Screen/MascotJumpView.cs`: plays the jump (Lab arc numbers) with `TsComet.Path` behind (≤ 60 pt, fade 0.25 s); Playful: 3 motion lines + dust (2 sprites of the style); the panel rim's comet stops while Azu flies (DC-199: one movement at a time → `TsLight` Live layer `Pause()`).

## Data
- F: priority list, ✦ ink 45 %, trail 60 pt / 0.25 s, jump 0.576 s, dust 0.2 s.
- V: session only (where Azu is now). No A/P data. No Editor row (passive on purpose, DC6 «No Editor»).

## Editor
- None new (passive on purpose). Update the read-only help of 1.2.4 `app.design-system.ui-components.avatar-button` to name the state Out: "… states CTA, Talking, Paused, Listening, Thinking, Out (Azu is elsewhere: the app's ✦ in ink with the ring), plus Selected …". Index change: that help text.

## Steps
1. Engine: `AvatarState.Out` in the rule + tests; `MascotPresence` + tests.
2. `AvatarSlots`; the 5 clients register; the presence host (Guide, driven by the AppShell root's facts: panel open, show running, Mini shown, floating shown).
3. Skin: Out drawing; the jump view + comet trail + Playful lines; the main bar's ✦ Selected + growing panel.
4. Visual walk → tests.

## Visual walk
1. Main screen: tap ✦ → panel grows from ✦ → Azu hops home → head (4-frame strip); ✦ Selected; a tap on ✦ closes and Azu returns home? [yes/no per frame]
2. Card at Half with the panel open: the floating button and the bar item show ✦ (ink 45 %, ring kept), only the head shows Azu? [yes/no]
3. Mini shown with no panel: the Mini holds Azu; the floating button shows ✦? [yes/no]
4. Comet trail ≤ 60 pt, gone in ~0.25 s, nothing left on screen; Playful: 3 lines + dust at jump and landing only; Premium: comet only? [yes/no + measured length]
5. The panel's rim comet stands still while Azu flies (U-DC13 Live)? [yes/no]
6. Recorder opened while Azu is elsewhere: he comes to the panel's head? [yes/no]
7. Reduce Motion: a fade, no trail; Calm/saving: comet, no lines? [yes/no ×2]
8. Mascot off: every slot ✦? [yes/no]
9. 4 looks for 1-3: ✦ contrast ≥ 3:1 on the button's disc? [ratio]

## Tests (feature tier)
- EditMode (new): `MascotPresenceTests` (each priority pair; recorder → panel; mascot off → all stars; never two Face places in any input — a property test over all 2^n inputs). Changed: `AvatarBadgeRuleTests` (+ Out: icon, word, ring kept).
- PlayMode (new): `OneAzuSceneTests` (main screen: tap ✦ → panel open, head Face, ✦ Selected, home Star; tap again → closed, home Face; card Half + panel: float and bar Star). Existing: `GuidePanelPlacesTests`, `MiniSceneTests`.
- Guards: `UiKitGuardTests` (TsAvatarButton tolerance 1, DC-119), `NoMascotLiteralsTests`, `LiteralGuardSpecTests`, `DomainCategoryGuardTests`, `AssemblyLevelTests`.
- Filters: EditMode `test_names: ["TileStories.Editor.Tests.MascotPresenceTests","TileStories.Editor.Tests.AvatarBadgeRuleTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.NoMascotLiteralsTests","TileStories.Editor.Tests.LiteralGuardSpecTests","TileStories.Editor.Tests.DomainCategoryGuardTests","TileStories.Editor.Tests.AssemblyLevelTests"]`; PlayMode `test_names: ["TileStories.Tests.OneAzuSceneTests","TileStories.Tests.GuidePanelPlacesTests","TileStories.Tests.MiniSceneTests"]`.

## Risks / traps
- Two owners of «where is Azu»: only `MascotPresence` decides; views never hide a face on their own.
- The ✦ glyph is the app's icon (`sparkles`), never a mascot picture (`NoMascotLiteralsTests`).
- Card ↔ Guide: through `AvatarSlots` (Services) and the root; never a Guide reference in the Card.
- Taps on Out = the button's own taps (DC-193): no new tap meaning.

## Out of scope
- Azu leaving the button onto the card, sitting, dragging (U-DC20). The wall walk (U-DC21). Poses (U-DC19).

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-DC18/` + XML.

## LY2 notes (validated 10 dez, `decisions/layouts.md`; look source = LY2 prints + LY2b section once published)
- LY2-01 one Azu on every card screen: the bar Guide item and the Mini face show ✦ when Azu is elsewhere (MascotPresence clients).
