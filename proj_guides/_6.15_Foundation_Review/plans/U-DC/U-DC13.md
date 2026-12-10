# U-DC13 · App tab · `TsLight`, the Live state, the Comet, the living veil · L · engine now · skin after LY2
Shared rules + names: `_README.md`. OK given: DC-160 (CardLight → App tab). Needs U-DC12's table (technique per row); if U-DC12 has not run, use the defaults below and keep the Calm/saving switch (DC-227).

## Goal
The light of the guide's panels becomes an App tab piece: `TsLight` (owner of RimSweep + SectionGlass, moved out of the Card), a Live state over CTA that the guide's four surfaces declare (card panel, floating chat, Mini, offer bubble), the one Comet effect, the guide's mood driving it, and the recorder's living veil. The card becomes a client of `TsLight`.
**Done =** prints of the 4 surfaces × rest/listening/thinking/speaking/showing/offer × 4 looks match the look source; the card's section glass and rim light unchanged (before/after prints + `CardLightSceneTests` green); `LiveStateRuleTests`, `CometRuleTests`, `TsLightOwnerTests`, `VoiceLevelRuleTests`, `LivePanelViewTests`, `TsVoiceRecorderViewTests`, `UiKitGuardTests`, `NoNewResourcesFolderTests` green in the copied XML.

## Decisions (verbatim)
- [x] DC-150 · Painel vivo: estado «Live» da tab App por cima do CTA, declarado pelos painéis do guia (cartão, chat a flutuar, Mini, oferta): cometa no contorno + luzes a respirar + brilho que segue a voz · rec. · DC4 · aceite 10 dez
- [x] DC-151 · Contorno = um cometa dourado (cabeça viva, cauda a esvair), 1 volta / 9 s; o anel CTA fica fino em Live; o multicolor Gemini rejeitado (choca com DC-61) · rec. · DC4 · aceite 10 dez
- [x] DC-152 · Luzes a respirar: 3 formas (dourado, um toque do acento, creme), ciclo de 24 s; Aurora (1.2.10) também no claro, só em painéis Live; a Playful com formas de papel e ✦ na cabeça do cometa · rec. · DC4 · aceite 10 dez
- [x] DC-153 · Estados: repouso 1 cometa lento · a ouvir o véu vivo · a pensar 2 cometas (2,4 s) · a falar brilho e largura seguem a voz · a mostrar o cometa para do lado da coisa · oferta 1 volta e para · rec. · DC4 · aceite 10 dez
- [x] DC-154 · Reduzir movimento = o painel CTA de hoje, luzes paradas; poupança/Calmo = cometa só em estados ativos · rec. · DC4 · aceite 10 dez
- [x] DC-155 · Véu vivo: vidro do modo (claro fosco B nos estilos claros, vidro escuro 70 % A nos escuros), painel por baixo desfocado, luz dourada a respirar atrás do Azu com a voz; placas nítidas (DC-99); substitui o véu opaco .98 (DC-112) · rec. · DC4 · aceite 10 dez
- [x] DC-160 · Unity: reusar os materiais UI Shader Graph `RimSweep` e `SectionGlass` (hoje do `CardLight`, Card); o dono passa à tab App (`TsLight`) — limpeza entre domínios, precisa do OK dele; véu com `filter: blur`; primeiro um spike de custo no tablet · rec. · DC4 · OK dele 10 dez (spike de custo no tablet primeiro)
- [x] DC-161 · Editor: 1.2.7 Panel estados Normal · CTA · Live; 1.2.10 Aurora nos dois modos + linha «Live light» (Comet · Still · Off); 7.2 Focus também no mostrar do chat, barra dourada; «a mascote aponta» no Mini → «olha» · rec. · DC4 · aceite 10 dez
- [x] DC-108 · Nível da voz por agora = envelope de padrão (`GuideVoiceWave.Level`); depois o RMS do clip a tocar no `GuideCapsule` (o `TsAvatarButton.Level` já recebe 0..1) · rec. · U-DC5 · aceite 10 dez
- [x] DC-120 · Apagar `card_glass.png` (+ .meta): nada o usa desde o DC-10 · rec. · próxima limpeza · aceite 10 dez
- [x] DC-121 · Tolerância do `CardTokens.uss` desce de 97 para 94 · rec. · U-DC7 · aceite 10 dez
- [x] DC-119 · O guarda UiKit dá ao `TsAvatarButton.cs` uma tolerância de 1 (a escala da cara vem da voz em cada frame, como o `UiEffectDriver`) · rec. · U-DC7 · OK dele 10 dez
- [x] DC-217 · Um só efeito «Comet» da tab App (`TsComet`, 1.2.5) para o contorno vivo, o rasto do Azu e a cauda da frase · rec. · DC7 · aceite 10 dez
- [x] DC-199 · Conflitos: ordem única visitante › painel aberto › guia a falar › guia a mostrar › oferta › resto; movimento: Reduzir movimento › Calmo/poupança › Estilo; regras novas: pinch do visitante acaba o zoom do guia; a leitura acende o texto à vista (bloco, senão legendas; bolha só no chat); o contorno para enquanto o Azu voa; os cantos ganham ao lugar do Azu; o gravador traz o Azu à cabeça do painel; só o toque longo pega no Azu · rec. · DC6 · aceite 10 dez
- Depends on (built): 
- [x] DC-55 · «Panel › CTA (aceso)» = estado geral da tab App (aro + halo dourados, AT-43), não só deste painel · Dev 09 dez ✅ · DC2 🔔2 · tab App · aceite 10 dez
- [x] DC-75 · Botão avatar: o brilho CTA dourado fica também quando Selecionado e a falar · Dev 09 dez · comentário DC2-R · tab App
- [x] DC-83 · Botão avatar: luz CTA em todos os estados; selo = o que o toque faz (▶ / ❚❚ / ■); a voz na largura do aro + escala da cara (3→6 pt, ≤ 6 %); Reduzir movimento parado · rec. · DC2-S
- [x] DC-99 · Gravador sobre o véu escuro «Listening»: as placas claras ganham vidro, volume e brilho (Panel glass + luz, não branco chapado) · pedido dele · DC3
- [x] DC-112 · Véu do gravador: .98 no Unity para dar os 94 % do Lab (mistura linear) · aplicado U-DC6

## See first
- Look source: LY2 validated prints when they exist; until then:
- `dc3/g4_live_panel.jpg` (card panel at rest: comet on the rim, warm lights behind), `dc3/g4_st_speak.jpg` (chat speaking: glow breathes with the voice), `dc3/g4_live_mini.jpg` (Mini showing: comet stopped on the side of the thing), `dc3/g4_live_offer.jpg` (offer: one turn then still), `dc3/g4_live_strip.jpg` (one 9 s turn in 4 frames; entry: the comet is born at the Avatar button), `dc3/g4_states.jpg` (rest · listening · thinking 2 comets · speaking), `dc3/g4_rim_opts.jpg` (A chosen; the Reduce Motion frame = today's CTA panel + still lights), `dc3/g4_looks_panel.jpg` (4 looks: Playful flat paper shapes, thicker comet with ✦ at its head; dark = Aurora).
- Veil: `dc3/g4_veil_b.jpg` (light looks: frosted light glass over the blurred panel, gold light behind Azu), `dc3/g4_veil_a.jpg` (dark looks: dark glass 70 %), `dc3/g4_veil_strip.jpg` (voice low → high → mid → peak), `dc3/g4_veil_looks.jpg`.
- DC3 doc › DC4 «Guia vivo · Versão recomendada», «Véu do Listening», «Efeitos no Unity 6.3», «No Editor», «No código».

## Lab source to port
- The Lab src has NO Live state, rim comet, breathing lights or living veil (grep `comet|Live light|ts-cta` in `lab_src/src/guide/panel-look.*` → only the 6-word read-along tail). Port the numbers of the decisions and the DC4 table:
  - rest: 1 comet, 1 turn / 9 s; thinking: 2 comets (opposite), 1 turn / 2.4 s; speaking: outer glow + comet width follow the voice; showing: the comet stops on the thing's side; offer: 1 turn on entry then still; lights: 3 shapes (gold, a touch of accent, cream) drifting, cycle 24 s; clock 30 fps (33 ms, as `CardLight`).
- What exists to reuse: `guide/panel-look.css` (:10-14) Aurora drift = two radial gradients (`48% 70% at 92% 8%` and `60% 60% at 50% 115%`, 70 % falloff, size 170 %, 26 s alternate) and `animation:none` under Reduced and Calm — the light layout to start from; `guide/capsule.js` `gcapLoop` (:20-23) voice bars; `services/voice.js` `voiceLevel` (:224-228: recorded `min(1, lvl·1.4)`).
- Token values (Live lights per mode, the light-mode Aurora): not in the Lab theme (`--ts-aurora-light` is transparent in light, `core/theme.js:299-300`). See Risks: tokens first.

## Unity today
- Move (git mv, keep the .meta GUIDs): `Card/Runtime/Sheet/Screen/Light/RimSweep.shadergraph`, `SectionGlass.shadergraph` → `Services/Runtime/Ui/Components/Surfaces/Light/`; `Card/Runtime/Resources/TileStories/Card/RimSweep.mat`, `SectionGlass.mat` → `Services/Runtime/Resources/TileStories/Ui/Light/` (an existing shipping Resources root: no new folder for the guard).
- Replace: `Card/Runtime/Sheet/Screen/Light/CardLight.cs` → `Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs` (class `TsLight`, namespace `TileStories.Services`). Same API (`Glass`, `Sweep`, `Clock`, `SetReduceMotion`, `SweepBand`, `Tick`) but no Card type: the client hands colour **token names** (`Sweep(element, sweepToken, bandFallback)`; `Glass(element, lightToken, light2Token, seed)`), `SectionSheetRule.SweepOf/LightOf/Light2Of` and the `BlockFrame.RimClass` fallback stay in the Card (`RimLightView`/`SectionSheets` call them). Colours via `ThemeController.TryResolverFor(...).TryColour` (what `CardTokenColours` wraps). Delete `CardLight.cs` (+ .meta).
- Clients change: `Card/Runtime/Sheet/Screen/BlockStackView.cs` (`Light = new TsLight(Scroll)`), `SectionSheets.cs` (property type), `Light/RimLightView.cs` (`TsLight`), `Card/Tests/PlayMode/CardLightSceneTests.cs`, `TestKit/PlayMode/CardTestInput.cs`, `TestKit/EditMode/RedesignQuarantine.cs`, `Card/Tests/EditMode/FamilyIconAndWordsTests.cs` (each names `CardLight`: rename).
- New in `TsLight`: `LiveLayer Live(VisualElement surface, string shape)` — a sibling layer at index 0 of the surface (behind content, never a material on a parent: it would paint the children) holding the comet (rim) + lights (glass); `LiveLayer { GuideMood Mood; float Level; float? StopAngle; void Remove(); }`.
- New `Services/Runtime/Ui/Components/Surfaces/Light/LiveStateRule.cs` (pure): `enum GuideMood { Rest, Listen, Think, Speak, Show, Offer }`; `LiveLook For(GuideMood mood, float level, bool reduceMotion, bool saving, string liveLight)` → `{ int Comets; float PeriodS; bool OneTurn; float? StopAngle; float WidthScale; float GlowScale; bool LightsMove; bool CtaRingThin }`. Saving = `MotionResolved.Calm || AppDevice.Tier == DeviceTier.Low` (threshold from U-DC12). Order (DC-199): Reduce Motion › Calm/saving › Style.
- New `Services/Runtime/Ui/Effects/Comet/CometRule.cs` (pure: the comet's alpha along its length: head 1 at u=0, tail to 0 at u=1 with a soft-out curve; head width; Playful ✦ at the head) + `TsComet.cs` (the App tab effect, 1.2.5): two renderers — `Rim` (closed rounded box: drives the RimSweep material with `_Peaks`, `_StopAt`, `_Tail` from `CometRule`) and `Path` (open polyline: `Painter2D` `strokeGradient`, for U-DC18's trail). If U-DC12 found Painter2D cheaper on the rim, `Rim` uses `Path` round the box instead — one class either way.
- `Services/Runtime/Ui/Components/Surfaces/TsPanel.cs`: `Live` (bool, declares the layer through `TsLight`), `Mood`, `Level`; CTA ring thinner under Live (`ts-panel--live` class). `Services/Runtime/Ui/Components/Mini/` (the Mini's surface) and `Talk/TsBubble.cs` gain the same `Live` declaration (one call into `TsLight.Live`).
- Guide clients: `Guide/Runtime/Ask/Screen/GuidePanelView.cs` (declares Live; `State.Mood` from its host), `Guide/Runtime/Tour/Screen/GuideMiniFace.cs` (Mini Live), `AppShell/Runtime/Main/CardAskOfferView.cs` (offer: Live with `GuideMood.Offer`), `AppShell/Runtime/Main/GuidePanelHost.cs` (sets the mood: player Speaking → Speak, recorder open → Listen, Ask waiting → Think, a show running → Show, else Rest).
- Voice RMS (DC-108): `Services/Runtime/Audio/IAudioOutput.cs` + `UnityAudioOutput.cs` gain `float Level` (RMS of `AudioSource.GetOutputData` 256 samples, every frame while playing); new pure `Services/Runtime/Rules/Voice/VoiceLevelRule.cs` (RMS → 0..1, attack 40 ms / release 160 ms, gain like the Lab's ×1.4); `Guide/Runtime/Mascot/Screen/GuideCapsule.cs` reads it instead of `TsVoiceWave.Level` (pattern kept as the fallback when no clip plays: the live voice with no output).
- Veil (DC-155): `Services/Runtime/Ui/Components/Talk/TsVoiceRecorder.cs` + `Talk.uss` `.ts-vrec__veil`: the veil = the mode's glass (light looks: frosted light glass; dark looks: dark glass 70 %) over the panel body with `style.filter` blur 6 px (live, or snapshot-frozen per U-DC12), a radial gold light behind the Avatar button scaled by `Level`; plates stay crisp (DC-99). `--ts-veil` .98 (DC-112) leaves.
- Cleanups: delete `Card/Runtime/Sheet/Screen/card_glass.png` (+ .meta) (DC-120); `TestKit/EditMode/Guards/UiKitGuardTests.cs`: `CardTokens.uss` 97 → 94 (DC-121), add `Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs` = 1 (DC-119), add `TsLight.cs`/`TsComet.cs` only if they need a literal (justify each); `NoNewResourcesFolderTests` Card line text: «the card's one material (PanoramaUnlit), loaded by name».

## Data
- F: periods (9 s, 2.4 s, 24 s), 30 fps clock, RMS attack/release — constants in `LiveStateRule`/`VoiceLevelRule`.
- A: `app/design.json › components.liveLight` = `"comet"` (default) | `"still"` | `"off"` (`AppComponentPicks.liveLight`); `components.aurora` stays where it is (1.2.10 Aurora row) and now applies in both modes, Live panels only. Example: `{"components": {"liveLight": "comet"}}`. Reader: `AppDesignHost` → `TsLight.LiveLight` (static pick, like the nav picks).
- Tokens (theme, per mode): `--ts-live-light-1` (gold), `--ts-live-light-2` (accent touch), `--ts-live-light-3` (cream), `--ts-live-comet-width` (Premium 2, Playful 3), `--ts-veil-glass` (light: frosted, dark: 70 %). V: none.

## Editor
- 1.2.7 Panels › `app.design-system.panels.cta` «Panel · States» (passive, read only): words → "Normal · CTA · Live: a panel that invites wears the gold CTA light; the guide's panels are Live: a gold comet round the edge, slow lights behind the words and a glow that follows the voice. Their owner declares it." `unity`: "TsPanel.Cta / TsPanel.Live (TsLight, TsComet)".
- 1.2.10 Materials › `app.design-system.materials.glass-aurora` «Aurora»: help → "On (the default) · Off: the guide's Live panels carry slow lights behind the words, warm in light mode, the aurora in dark; capped so the words keep 7:1; never on another panel." + `field: app.design:components.aurora` if not bound yet (check the row's binding first).
- New row in 1.2.10: id `app.design-system.materials.live-light`, «Live light», `field: app.design:components.liveLight`, `cell: none`, options `comet` «Comet» (default) · `still` «Still» · `off` «Off», help "How the guide's Live panels move: Comet (a gold light runs round the edge, faster while it thinks), Still (the lights stand, the edge stays lit) or Off (the CTA light only). Reduce Motion always stands still." ▶ on 1.2.7's Panel foldout (opens the guide panel Live on the Game view).
- 1.2.5 Effects: new passive line «Comet» (id `app.design-system.effects.comet`, read only: who uses it: the Live edge, Azu's trail, the read-along tail).
- Index change: the 3 ids above + 1.2.7 help; EDITOR_INDEX.md regenerated.

## Steps
1. Engine A — the move: shadergraphs + materials moved (GUIDs kept), `TsLight` from `CardLight` (token names in), Card clients renamed; compile; `CardLightSceneTests` green before anything else (prints of 2 sections before/after: identical).
2. Engine B — `LiveStateRule` + `CometRule` + their tests; `VoiceLevelRule` + `IAudioOutput.Level`.
3. Engine C — shader props: RimSweep `_Peaks` (1|2), `_StopAt` (−1 or 0..1 of the perimeter), `_Tail` (tail length share); SectionGlass `_Hue3` (alpha 0 = off: the card's look is unchanged). Defaults keep the card byte-identical in prints.
4. Data + Editor rows (1.2.7 help, 1.2.10 Live light, Aurora both modes, 1.2.5 Comet line).
5. Skin A — `TsLight.Live` + `TsPanel.Live`; the 4 surfaces declare it; the host sets the mood; Reduce Motion + Calm/saving paths.
6. Skin B — the living veil; cleanups (card_glass.png, guard numbers).
7. Visual walk → tests.

## Visual walk (numbered, falsifiable; formats: phone portrait first, then the 4 formats for the card panel and the Mini)
1. Card panel at rest, Premium light: one gold comet with a sharp head and a fading tail on the rim, the CTA ring thinner than today? lights drift behind the words, words never move? [yes/no ×3]
2. Same × Premium dark, Playful light, Playful dark: Playful = flat paper shapes, thicker comet, ✦ at the head; dark = aurora blue + gold? title contrast ≥ 7:1 at the lights' peak (measured pixels)? [ratio per look]
3. Thinking: 2 comets, a turn in ~2.4 s (4-frame strip)? [yes/no + measured period]
4. Speaking: glow width changes with a real clip (3 frames low/mid/peak); stands still with Reduce Motion? [yes/no]
5. Mini showing: the comet stopped on the side of the shown thing? [side seen]
6. Offer: one turn on entry then still (strip)? [yes/no]
7. Reduce Motion: today's CTA panel (whole ring) + still lights? Calm/saving: comet only while listening/thinking/speaking? [yes/no ×2]
8. Live light = Still / Off (1.2.10): the change shows at once on the Game view? [yes/no each]
9. Veil, light looks: frosted light glass, panel blurred under it, plates crisp, gold light behind Azu growing with the voice; dark looks: dark glass 70 %; «Listening…» ≥ 4.5:1 (measured: target ≥ 14:1 per DC4)? [ratios]
10. Card section glass + rim light: before/after identical (no Live leak into the card)? [yes/no]
11. Editor (dark skin, default width + 620 pt): 1.2.7 States help, 1.2.10 Live light + Aurora, 1.2.5 Comet line; each row's ▶/live sync shows its effect? [yes/no per row]

## Tests (feature tier)
- EditMode (new): `LiveStateRuleTests` (each mood → comets/period/stop/one-turn; Reduce Motion → still + CTA ring whole; saving → comet only in Listen/Think/Speak; Off/Still picks), `CometRuleTests` (alpha 1 at head, 0 at tail end, monotone; Playful ✦), `VoiceLevelRuleTests` (silence 0, full-scale ~1, attack/release times), `TsLightOwnerTests` (guard: no file outside `Services/Runtime/Ui/Components/Surfaces/Light/` and `Services/Runtime/Ui/Effects/Comet/` names `RimSweep` or `SectionGlass`; `CardLight` appears nowhere). Changed: `UiKitGuardTests` (94; TsAvatarButton 1), `NoNewResourcesFolderTests` (Card line text).
- PlayMode (new): `LivePanelViewTests` (the 4 surfaces declare Live; mood changes period/comets; Reduce Motion stills; Remove leaves no layer). Existing: `CardLightSceneTests` (renamed type), `TsVoiceRecorderViewTests` (veil now glass + blur).
- Guards to run: `UiKitGuardTests`, `LiteralGuardSpecTests`, `DomainCategoryGuardTests`, `NoNewResourcesFolderTests`, `AssemblyLevelTests`, `EditorRowBindingTests`.
- Filters: EditMode `test_names: ["TileStories.Editor.Tests.LiveStateRuleTests","TileStories.Editor.Tests.CometRuleTests","TileStories.Editor.Tests.VoiceLevelRuleTests","TileStories.Editor.Tests.TsLightOwnerTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.LiteralGuardSpecTests","TileStories.Editor.Tests.DomainCategoryGuardTests","TileStories.Editor.Tests.NoNewResourcesFolderTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.ThemeParityTests"]`; PlayMode `test_names: ["TileStories.Tests.LivePanelViewTests","TileStories.Tests.CardLightSceneTests","TileStories.Tests.TsVoiceRecorderViewTests"]`.

## Risks / traps
- **New tokens = Unity-ahead (decided 10 Dec):** the reference is the approved mockup (DC3 doc prints, then LY2), never the Lab. New tokens (Live, read-along, frame) take their values from the mockup and go in as named Unity-ahead tokens (`ThemeTableImport.UnityAdds` / the Unity-ahead list in `ThemeParityTests` + `design_review/unity_ahead_tokens.md`, each with its DC ID). No Lab work.
- Shader Graph edits: open the graph in Unity (MCP `manage_shader`/the graph editor), never hand-edit the JSON; reflect the UI Shader Graph nodes (`Element Layout UV`, `Render Type Branch`) first. A wrong default changes the card's look: step 1's before/after prints are the guard.
- A material on a parent paints its children: the Live layer is always a sibling at index 0.
- `git mv` the assets with their .meta (GUIDs): a re-created .mat loses the shader reference.
- Colours go in linear (`colour.linear`), as `CardLight` does today.
- Keep the 33 ms clock (`schedule.Execute(...).Every(33)`); no `Update` loop per panel.
- Moving a file the UiKit guard lists (`RimLightView.cs` = 3 stays in the Card) — paths in the guard must follow any move.

## Out of scope
- The read-along tail (U-DC14 uses `CometRule`), Azu's trail (U-DC18 uses `TsComet.Path`), show-frame corners (U-DC15). The card's rim light behaviour (unchanged). Any Lab change (only the tokens item, if the Architect orders it).

## Report
round-close + the ID checklist (each ID → the print or test that shows it) + the visual-walk table + prints `TestEvidence/U-DC13/` + the copied XML (EditMode, PlayMode) + whether U-DC12's numbers changed a default.

## From U-DC12 (spike 5a58b6e, Editor numbers; tablet only tunes defaults, DC-227)
- Rim comet = RimSweep material, `_Clock` push 33 ms; no Painter2D comet (+0.5 ms CPU at 4 panels). Think state = 2nd peak in the same material (`_Peaks`), not a 2nd layer.
- Lights = SectionGlass at 33 ms clock.
- Veil blur frozen by default: blur once on open (2nd PanelSettings → RenderTexture, disable, show in an Image); live only if content under the veil moves; saving = no blur, denser glass.
- Saving: `DeviceTier.Low` or Calm → no rest comet, lights stopped (comets only in active states, DC-154); Reduce Motion = today's CTA rim, lights stopped.
- A code-built material layer needs a background, or UITK makes no mesh and the material paints nothing.

## LY2 notes (validated 10 dez, `decisions/layouts.md`; look source = LY2 prints + LY2b section once published)
- LY2-02 Playful: ask bar falls back to the short phrase «Ask me anything» when it does not fit (DC-104); a test measures the box.
- LY2-17 little height (phone landscape): thread keeps ≥ ~85 pt (3 cm); drop the suggested-questions row first, then the status row; only the Azu button (left) and ⌄ (right) stay, no solid bar over the chat.
- LY2-18 Playful chat panel (dark + light): lighter, fewer lines, more space; suggested questions must not look like message cards. Look = LY2b recommended version (skin waits for it).
- From U-DC14: `GuideCardStrip` still underlines with `GuideMiniRule.Marked` (`<u>`) → move it onto `TsReadAlong`, delete `Marked`, add `<u>` to `NoMarkTagTests`.
- LY2c (LY2-30..34, pending his OK; look = `ly2/c28_*`, `c29_*`): Playful guide panel = Premium blurred gold lights + same motion, only the outline/comet differs; chat messages flat, suggestion chips + ask bar «Levantadas» (Field raised form, no hairline; dark: face 15-24 % lighter + top light .32 + deeper shadow) in both styles and everywhere chips/ask bar appear (one App tab element); Premium dark chip text ≥ 5:1.
- LY2c accepted 10 dez (LY2-30, 33, 34) + LY2-36: suggestion chips and ask bar on the same plane (same z, same elevation family); no shadow clipped by a sibling or by the container (give the row room for the shadow / no overflow clip). The top strip (LY2-31) is re-studied in LY2d → not in this block.
