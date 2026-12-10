# U-DC14 · App tab · `TsReadAlong` (the lit reading) · M · engine now · skin after LY2
Shared rules + names: `_README.md`. OK given: DC-176 (one App tab component; TourCaption + HelloView become clients). Needs U-DC13's `CometRule` (the tail's fall-off).

## Goal
One component lights the sentence being said in any text: a continuous band per line (spaces lit too), a 6-word tail fading 0 → 34 % gold, the head 46 % with a sliding underline. Clients only apply it to their text: tour captions, the Hello page, the guide panel (Mini line, chat bubble) and the card block's own text. Where it lights is one rule: the block in view, else the captions; the bubble only in the chat.
**Done =** prints (block, caption, Mini line, Hello) × 4 looks + a 3-frame strip match the look source; no `<mark` and no per-word label left anywhere; `ReadAlongBandRuleTests`, `ReadAlongPlaceRuleTests`, `NoMarkTagTests`, `TsReadAlongViewTests`, `TourRunnerTests`, `GuideTourSceneTests` green in the copied XML.

## Decisions (verbatim)
- [x] DC-175 · A frase: faixa contínua por linha (espaços acesos), cauda de 6 palavras 0→34 % dourado, cabeça 46 % + sublinhado a deslizar a meio da palavra; ao mudar de linha a cauda fica na de cima; Reduzir movimento = palavra a palavra · rec. · DC5 · OK dele 10 dez
- [x] DC-176 · Unity: `TsReadAlong` (tab App) pinta as faixas com Painter2D a partir de `TextElement.PostProcessTextVertices`; cabeça `ReadAlongRule.Head`; `<mark>` rejeitado; ⚠ junta `TourCaption` (Guia) e o `<mark>` do `HelloView` (AppShell) — limpeza entre domínios, precisa do OK dele · rec. · DC5 · OK dele 10 dez: componente geral da tab App (token + componente), clientes só aplicam aos seus textos (visitas planeadas e guia ao vivo)
- [x] DC-199 · Conflitos: ordem única visitante › painel aberto › guia a falar › guia a mostrar › oferta › resto; movimento: Reduzir movimento › Calmo/poupança › Estilo; regras novas: pinch do visitante acaba o zoom do guia; a leitura acende o texto à vista (bloco, senão legendas; bolha só no chat); o contorno para enquanto o Azu voa; os cantos ganham ao lugar do Azu; o gravador traz o Azu à cabeça do painel; só o toque longo pega no Azu · rec. · DC6 · aceite 10 dez
- [x] DC-217 · Um só efeito «Comet» da tab App (`TsComet`, 1.2.5) para o contorno vivo, o rasto do Azu e a cauda da frase · rec. · DC7 · aceite 10 dez
- Depends on (built): 
- [x] DC-95 · Token da tab App «Gold ink» (dourado 62 % + tinta) para marcas finas sobre painel claro (onda, aro do ponto de gravação); o brilho CTA fica dourado puro · rec. · DC3
- [x] DC-101 · «Gold ink» só nos estilos claros; no escuro as marcas finas usam o dourado puro (9,6:1 Premium, 8,4:1 Playful) · rec. · DC3b

## See first
- Look source: LY2 validated prints when they exist; until then:
- `dc3/g5_read_cmp.jpg` (left: today's word-by-word with holes; right: the chosen continuous band, tail fading, the current word lit + underline), `dc3/g5_read_strip.jpg` (the head slides mid-word; at a line break the tail stays at the end of the line above and the head starts at the next line's start: never a diagonal), `dc3/g4_sh_text.jpg` (a sentence lit in a block: 9.0:1).
- DC3 doc › DC5 §3 «A frase», «Unity 6.3 · como, custo» row «Linha contínua + cometa», DC6 «Matriz de conflitos» row «Leitura acesa × legendas × bolha».

## Lab source to port
- `guide/highlight.js` (one painter, `hlGlide` :33-49): modes comet|sentence|fill|word, defaults `hl="comet"`, `trail=6`, `glide=true` (:17); tail value per word `t = max(0, 1-(p-x-1)/trail)` (:40); after the line ends the tail fades over 700 ms (:37); quad lerps from the previous word's rect with in-out cubic `hlEase` (:24), duration `hlMs = clamp(wordMs·0.55, 90, 260)` ms (:26); line wrap: a y jump > 0.5·h restarts from a 6 px sliver at the new word's x.
- `guide/highlight.css`: quad padding `1px 4px`, radius `--ts-radius-s` (6 px), fill `--ts-highlight`, underline `inset 0 -2px 0` accent; word wash ≤ 50 % of the highlight (`calc(var(--t)*50%)`); inks: block `--ts-ink-2`→`--ts-ink`, captions `--ts-on-scrim-2`→`--ts-on-scrim`. The decided values replace these: tail 0 → 34 % gold, head 46 % + Gold ink underline (DC-175, DC-95/101).
- `guide/readalong.js` `hlTick` (:14-25): head target `k + min(.97, elapsed/wordMs)`, smoothing `p += (tgt-p)·min(1, dt/90)`, dt capped 100 ms, runs 400 ms after the line — **already ported** as `ReadAlongRule.Target/Head` (Services): reuse, never re-port.
- Reduce Motion: no glide (word by word), the tail stays.

## Unity today
- Exists, reuse: `Services/Runtime/Rules/Voice/ReadAlongRule.cs` (`WordAt`, `Target`, `Head`, `MaxShare` .97).
- Clients to change: `Guide/Runtime/Tour/Screen/TourCaption.cs` (today one `Label` per word + said/now classes → one `TextElement` + `TsReadAlong`; `TourCaption.uss` loses the per-word rules; `UiKitGuardTests` line `TourCaption.uss` = 3 follows), `Guide/Runtime/Tour/GuideTourHost.cs` (calls `Light(k)` → sets the head), `AppShell/Runtime/Onboarding/Screen/HelloView.cs` (`Marked()` builds `<mark=#…><u>` → delete; `TsReadAlong` on `_line`/`_ask`), `Guide/Runtime/Ask/Screen/GuidePanelView.cs` (the Mini's line and the guide's bubble), `Guide/Runtime/Tour/Screen/GuideMiniFace.cs` (Mini caption row), the card block text: `Card/Runtime/Sheet/Screen/PoiCardHost.cs` gains `TextElement ReadTextOf(string poi, string block)` (the block's body text element, null if none in view) — the AppShell root attaches the reading to it.
- New: `Services/Runtime/Ui/Components/Type/TsReadAlong.cs` — attaches to any `TextElement` (`TsReadAlong.On(TextElement text)` returns a handle; `Head` (double, words), `Words` (the word boxes), `Detach()`); reads glyph quads through `TextElement.PostProcessTextVertices` (`Action<GlyphsEnumerable>`; each glyph 4 vertices = its box; spaces have no glyph → bands join the boxes of one line); paints bands with `Painter2D` `fillGradient` on a sibling layer behind the text (`pickingMode Ignore`), repainted only while the head moves.
- New: `Services/Runtime/Ui/Components/Type/ReadAlongBandRule.cs` (pure): input word boxes (rects) + head (double) + trail (int) → per line one band `{x0, x1, y, h, alphaFrom, alphaTo}` (tail start → head) + the head word's rect (46 %) + the underline span; a line break keeps the tail on the line above. Alpha ramp from `CometRule` (U-DC13).
- New: `Guide/Runtime/Rules/Voice/ReadAlongPlaceRule.cs` (pure): `Where(bool blockInView, bool captionsOn, bool chatOpen)` → Block | Captions | Bubble | None (DC-199: block in view › captions; the bubble only while the chat is open).
- Guard new: `TestKit/EditMode/Guards/NoMarkTagTests.cs` (no `<mark` in any `.cs` under Framework/ but `TsReadAlong.cs` comments; no per-word `Label` lists in caption code: grep `WordLabels`).

## Data
- A: `guide.json › speech {highlight, trail, glide}` new group `SpeechSettings` in `Guide/Runtime/Data/GuideDocument.cs` (+ `G("speech")` in `WallDataFileMap`). Example: `"speech": {"highlight": "comet", "trail": 6, "glide": true}`. `highlight` = comet (default) | sentence | fill | word (the Lab's 4); `trail` 2-14 (6); `glide` true. Readers: `TsReadAlong` (through the Guide host that hands the settings), `ReadAlongRule.Head(glide)`.
- Tokens: `--ts-read-head` (gold 46 %), `--ts-read-tail` (gold 34 % at its strongest) per mode, Gold ink underline (exists, DC-106). Same Lab-first rule as U-DC13 (see Risks). F: none new. V: none.

## Editor
- 7.1.3 › `guide.the-mascot.speech-on-screen-and-captions.highlight-what-is-read` «Highlight what is read»: becomes 3 bound rows (today Lab-only): `...highlight-style` «Highlight style» `field: guide:speech.highlight` options comet «Comet» (default) · sentence «Sentence» · fill «Fill» · word «Word»; `...trail` «Trail» `field: guide:speech.trail` range 2-14, default 6, «words»; `...glide` «Glide» `field: guide:speech.glide` On/Off. Help (app-agnostic): "How the words being said light up wherever they show: Comet (a light runs along the line, the last words fading behind it), Sentence, Fill or Word. Reduce Motion lights word by word." One ▶ on the 7.1.3 foldout (plays a line in the caption and in a block).
- 1.2.4 Components: new passive line «Read-along» (id `app.design-system.ui-components.read-along`, read only: look = the theme's read tokens; used by captions, panels, blocks, pages).
- Index change: the 4 ids; EDITOR_INDEX.md regenerated.

## Steps
1. Spike inside the block (≤ 1 h): reflect `TextElement.PostProcessTextVertices` and `GlyphsEnumerable`/`Glyph.vertices` with `unity_reflect`; a throw-away test that logs one line's glyph boxes. Stop and report if the API is not there.
2. Engine: `ReadAlongBandRule` + tests; `ReadAlongPlaceRule` + tests; `SpeechSettings` + Editor rows.
3. `TsReadAlong` in the component gallery (`Services/Dev/ComponentGallery`) on a 3-line text: Phase A prints.
4. Clients one by one: TourCaption → HelloView (delete `Marked`) → GuidePanelView (Mini line, bubble) → card block text through `PoiCardHost.ReadTextOf` + the AppShell wiring with `ReadAlongPlaceRule`.
5. `NoMarkTagTests`; visual walk; tests.

## Visual walk
1. Gallery, Premium light, a 3-line text, head mid-line 2: one band per line from the tail's start to the head, spaces lit, no holes? [yes/no]
2. Tail: 6 words, strongest 34 % next to the head, 0 at its end; head word 46 % + underline sliding mid-word (3-frame strip)? [yes/no ×2]
3. Line break: the tail stays at the end of line 1, the head starts at line 2's start, never diagonal? [yes/no]
4. Block text read on the card (tour), 4 looks: contrast at the head ≥ 4.5:1 on real pixels (DC5 measured 8.7:1)? [ratio per look]
5. Captions (block out of view) and the Mini line: the same band; the bubble lights only while the chat is open? [yes/no ×2]
6. Hello page: no rich-text mark; same band? [yes/no]
7. Reduce Motion: word by word, tail stays? [yes/no]
8. 7.1.3 rows: Comet/Sentence/Fill/Word and Trail 2/14 each change the Game view at once (dark-skin Editor captures, default width + 620 pt)? [yes/no per option]

## Tests (feature tier)
- EditMode (new): `ReadAlongBandRuleTests` (one line; two lines with the tail across the break; spaces joined; trail 2/6/14; head share .97 cap), `ReadAlongPlaceRuleTests` (block › captions › none; bubble only with the chat), `NoMarkTagTests` (guard), `TsReadAlongApiTests` (pins `PostProcessTextVertices` signature by reflection: the UITK version trap). Changed: `TourRunnerTests`, `GuideVoicePlayerTests` (head calls), `UiKitGuardTests` (TourCaption.uss line).
- PlayMode (new): `TsReadAlongViewTests` (caption, block, bubble; Reduce Motion = word by word; detach leaves no layer). Existing: `GuideTourSceneTests`.
- Guards: `UiKitGuardTests`, `LiteralGuardSpecTests`, `DomainCategoryGuardTests`, `EditorRowBindingTests`, `ScopedCellsGuardTests`.
- Filters: EditMode `test_names: ["TileStories.Editor.Tests.ReadAlongBandRuleTests","TileStories.Editor.Tests.ReadAlongPlaceRuleTests","TileStories.Editor.Tests.NoMarkTagTests","TileStories.Editor.Tests.TsReadAlongApiTests","TileStories.Editor.Tests.TourRunnerTests","TileStories.Editor.Tests.GuideVoicePlayerTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.LiteralGuardSpecTests","TileStories.Editor.Tests.DomainCategoryGuardTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.ScopedCellsGuardTests","TileStories.Editor.Tests.ThemeParityTests"]`; PlayMode `test_names: ["TileStories.Tests.TsReadAlongViewTests","TileStories.Tests.GuideTourSceneTests"]`.

## Risks / traps
- `PostProcessTextVertices` is the newest UITK text API and moves between versions: step 1 + `TsReadAlongApiTests` pin it. Fallback if missing: `TextElement.MeasureTextSize` per word run (slower, same bands) — report before using it.
- Painting under the text: the band layer is a sibling behind the `TextElement` with the same layout box; never a background on the text (it would re-lay the line).
- New tokens = Unity-ahead, values from the mockup (as U-DC13); no Lab work.
- Repaint only while the head moves (`MarkDirtyRepaint` on head change), never every frame idle.
- Cross-domain: Guide never reads the card: the block text reaches `TsReadAlong` through the AppShell root (`PoiCardHost.ReadTextOf`).

## Out of scope
- The voice engine and word times (exist). Bubble look (`TsBubble`, exists). Lab changes.

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-DC14/` + XML + the API spike's finding.

## LY2 notes (validated 10 dez, `decisions/layouts.md`; look source = LY2 prints + LY2b section once published)
- LY2-07 dark: head band ~28 % (done in ReadAlongBandRule, a5fe80d); check the Playful-dark tail (34 %, 4.44:1) on real pixels; 30 % if it fails.
