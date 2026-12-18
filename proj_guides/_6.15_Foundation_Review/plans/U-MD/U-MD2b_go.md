# U-MD2b · App tab controls, the skin: filter field, compact segmented, Sub-row looks, animated icons, countdown pill, celebration, Selected ✓ · L · skin
Brief for one worker round (**Opus**). Every piece is an App tab element in Services.Ui/LookKit with its 1.2.x row and a Component Gallery page, never inside Media (MD-145, 203, 223).

What U-MD6b, U-MD7b and U-MD2a already built is **not** redone (MD-608):
- `TsPictureLink` default form;
- `TsListRow` Expanded · About · Progress;
- `TsPanelBar`, `TsChevron`;
- the glass roles;
- `ConfettiRule`, `AnimatedIconRule`, `GestureMap`, `FadeEdgeRule`.

Read it whole first. Then read:
- `U-MD2.md` (the packet, with its 12 and 13 Dec updates: binding where they differ; this brief is binding over all);
- `U-MD2a_go.md` (built a081fda: the engine you skin);
- `_ledger.md`; `domains/media/_todo.md` (the 14 Dec questions); `proj_guides/domains/media/arquivo/decisions.md`: the lines below and MD-597..608 (MD-L3).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: sheet + diff list), `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Services --focus Runtime/Ui/Components Runtime/Ui/Effects Runtime/Rules LookKit Editor/Design`
- `python tools/ctx.py Media --focus Runtime/Page` (the base bar's icons only)

Never raise a cap.

**Runs after** U-MD8b-2 (it also changes `MediaItemPage`), and before U-MD3b (MD-606). Never together with U-MD12 or U-MD5a (one Unity owner). Never edits `Media/Runtime/Page/Pieces` or the preview folders.

## Look reference (`tools/sheet.py`; the mockup is the skin, never the Lab)
- Canonical prints (MD-598: MD-565 is the skin gate):
  - **md-10** (`md-10-dock-head.jpg`, R13 halves): Grid ‖ Timeline compact + the Field button «All · 12 · all time · story» with the filter icon; Wall 3 · Pictures 4 · 3D 1 + «Any time».
  - **md-22** (`md-22-filters-open.jpg`): one panel that includes the top line (MD-481); kinds, periods (raised keys), order.
  - **md-16** (`md-16-points-links.jpg`): the list rows' end discs and the number + lupe rows (built; check only).
  - **md-28** (`md-28-dock-shrink.jpg`): the compact row at 440 / 300 / strip.
  - The component table `_media.md` §2.1 (each piece local or global).
  - Looks: `ly_dock_300_*`, `ly_dock_strip_*`; md-22 has no looks set: Premium light, then the four looks by tokens.
- Sheet: `python tools/sheet.py proj_guides/domains/media/screens/screens.json --unity-dir <your prints> --out <scratch> --only md-10,md-22,md-28`. Build a page in the Component Gallery that stands the row and the open panel up as md-10/md-22 show them, with demo data. The gallery page is the client until U-MD4b.
- **No current print** (build from the lines; mark «no print: lines X»):
  - the Celebration (`m9_w_pl`, `m9_w_yl`, `m9_w_rm` in `md2_media.html` R6 are the only drawings);
  - the countdown pill (`m14_help_2`, R11);
  - the animated On the wall and Compose icons (MD-341);
  - the to-screen icon (MD-334).
- **Selected ✓ (MD-607):** md-08 (Animate on), md-23 (Full on) and md-24 (❚❚) show the mockup's Selected: accent ring, light face, ✓ before the word. MD-155 says «Selected (✓ + palavras mais fortes)». The App tab's Selected today is «painted strong» (AT-25). Build the **Checked** form of Selected and print both side by side, marked [!] for the developer; do not switch the app's default until he answers.

## Goal
1. **`TsField` button mode** (MD-168/184):
   - the whole Field is one target; text «number + what»; the text fades under the icon by an alpha mask (`FadeEdgeRule`, never a band);
   - states on the container through `ButtonStateRule`: pressed 97 % sunk · chosen ring + accent text and icon · open = chosen + halo + ⌃ + notch;
   - the icon loses its own disc;
   - `Size` regular · compact (40 pt, MD-264); words sized to the text, right-aligned (MD-480).
2. **`TsSegmented` `Size` compact** (MD-186/264/480):
   - one row, 40 pt in the thin head;
   - Grid ‖ Timeline **with words** in every look, Playful included (MD-480 wins over MD-186's «dois ícones»);
   - the chosen has the accent face; never stacked; no hand stroke in Playful.
3. **`SubRowView` looks** (MD-148/166/167/185, MD-483):
   - well `raised` (default) · `sunk` · `glow`;
   - the inner line (4 round corners; the ⌃ in a `--ts-glass-tab` disc 36 pt / 44 hit, centred on the accent top line);
   - period keys `raised` (default) · `glow_underline` · `outline`: 2 pt gaps, 22 pt dots, chosen in accent, moment in CTA gold;
   - the chevrons are `TsChevron` Secondary (MD-483);
   - picks `AppComponentPicks.wellLook`, `periodLook`;
   - Playful light: secondary controls light (MD-336/392).
4. **`TsAnimatedIcon`** (MD-137/341/386) on `AnimatedIconRule` (built):
   - Animate (6 · 0.9 s · 2 loops · rests on frame 3); On the wall (the arrow goes and comes back); Compose (the sparkles twinkle);
   - Reduce Motion = the rest frame;
   - the item page's base bar uses the three (in `MediaItemPage`, where the base bar is drawn; not in Pieces).
5. **Icons:** `toScreen` (MD-334: the arrow leaving the tiles, the pair of `onWall`, 45°, never an «A»); Unity-ahead.
6. **`TsCountdownPill`** (MD-241): ring that empties (`TsRing`) + «Closes in N» + [Keep open] tonal; it goes at the end, on Keep open or on any tap in its panel (event); Reduce Motion = the number only.
7. **Celebration** (MD-144/305/315): `EffectRoles.Celebrate` + ThemeAsset role per style (Gold seal · Confetti pop · Off) + `CelebrateEffect` (`Services/Runtime/Ui/Effects/Celebrate/`).
   - Premium: the seal draws with an animated stroke, a shine and 10 slow gold sparks, «In place», 1.0 s.
   - Playful: 34 confetti on `ConfettiRule`, «Yes!», 1.2 s.
   - Reduce Motion: a still shine + «In place». Haptic success + the `snapped` cue.
   - Called as `UiEffects.Play(el, EffectRoles.Celebrate)`. Its first real caller is U-MD10.
8. **Selected «Checked» form** (MD-607): a form of the existing Selected (no 5th state; `ButtonStateRule.State` keeps 4), chosen per use like «Selected: thumb».
   - The page's local `md-page__key--on` (MD-594) becomes its client (one look, MD-335).
   - The app default stays «strong» until the developer answers.

**Not here:**
- the picture link's other forms and the 1.2.4 Text link row (MD-582: later);
- the «Coming soon» ink token (the developer's Q5; a token row when he answers);
- `GalleryFilterRule.Summary` and the gallery page (U-MD4b);
- the thin head (U-MD3b);
- firing Snapped (U-MD10).

**Done =**
- the md-10/md-22/md-28 sheets judged;
- gallery prints of each element in the four looks (phone portrait);
- the no-print pieces printed and listed;
- the Selected ✓ pair printed [!];
- Editor rows in dark-skin prints;
- the filters green in the copied XML.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- [ ] MD-02, 04, 20, 100, 124, 137, 144, 148, 154, 155, 166, 167, 168, 169, 170, 184, 185, 186, 187, 205, 241, 264, 277, 305, 306, 307, 308, 312, 315, 316: verbatim in `U-MD2.md` «Decisions»; tick each there.
- [ ] MD-334 · Ícone «no ecrã» também com seta, par do «na parede» (…): um só par de ícones na app (MD-277/285) · dev 12 dez · LY-MD 2b + U-MD2
- [ ] MD-335 · Botões e estados (CTA + Selecionado, Selecionado, CTA, Normal) = só os tokens e elementos da tab App; nenhum estilo local (…) · dev 12 dez · todos os blocos
- [ ] MD-336 · Playful leve: chevrons e controlos secundários (sub-row, abrir/fechar) muito leves, transparentes, minimalistas (…) · dev 12 dez · LY-MD 2b + U-MD skins
- [ ] MD-341 · Ícones animados (como o Animate): On the wall = seta que vai e volta à parede; Compose = estrelas de edição a cintilar; parados com «Reduzir movimento» · dev 12 dez · LY-MD 2b + U-MD2
- [ ] MD-381..386 (U-MD2a engine as built: split, fade, gestures, cues, glass values, icon and confetti maths).
- [ ] MD-392 · Controlos secundários leves (MD-336) nos looks Premium escuro, Playful claro e Playful escuro (…) = o botão de ícone «plain» da tab App (…) · LY-MD (12 dez)
- [ ] MD-394..397 (U-MD2a as built: cue defaults, glass roles in the theme, tab glass passive, gestures rows).
- [ ] MD-480 · Barra de filtros da galeria, igual em todos os formatos e looks: Grid ‖ Timeline com texto (nunca menu, nunca só ícones, Playful incluído; afina MD-186/392) · espaço ≥ 12 pt · Field-button do tamanho das palavras (…) encostado à direita (…); sem placa; ~12 pt até ao 1.º azulejo · rec. · MD18
- [ ] MD-481 · Filtros abertos = um só painel que inclui a linha de cima (a linha é a cabeça do painel); sem bico nem linha azul (substitui MD-127/150 «painel pendurado») · rec. · MD18
- [ ] MD-483 · Nova família «Chevron» da tab App (…) a Sub-row reutiliza-se por variantes Raised (aberta, linha de acento) e Sunk (dentro de outra), com o chevron Secondary · rec. · MD18 → `TsChevron` built (U-MD6b); the Sub-row variants are here.
- [ ] MD-578 · Ícones da página do item à frente do Lab no `UiIcons`: «on_wall» (…), «compose» (…) e «animate» (…) · U-MD6b → built; animated here.
- [ ] MD-582 · `TsPictureLink` (MD-205) entra no Services.Ui na forma por omissão (…); as outras formas e a linha 1.2.4 › Text link › Picture link ficam para depois · U-MD6b → kept later.
- [ ] MD-589 · `TsListRow` ganha Expanded, About e Progress (…) · U-MD7b → built (MD-154 done).
- [ ] MD-594 · Uma tecla do tempo ligada (CC, Words) usa o aspeto escolhido da maqueta (anel no acento, fundo claro, ✓ antes da palavra), classe da página `md-page__key--on` · U-MD7b → its client after MD-607.
- [ ] MD-598, MD-606, MD-607, MD-608 (MD-L3; media.md).

### How the lines land here
- **Applied:**
  - MD-168/184/264/480 (Field button); MD-186/480 (Segmented compact with words); MD-148/166/167/185/336/392/483 (Sub-row looks); MD-481 (one panel with its top line: the Sub-row's open form).
  - MD-137/341/386 (animated icons) and MD-334 (to-screen).
  - MD-241 (pill); MD-144/305/315 (Celebration); MD-155/607 (Selected Checked form); MD-335.
- **Built, kept:** MD-02/20/312/385/395/396 (glass), MD-100/307/316/383/397 (gestures), MD-170/306/382 (fade), MD-154/589 (row), MD-205/582 (picture link default), MD-124/384/394 (cues), MD-277/285/578 (icons).
- **Later:** MD-205's other forms (MD-582), the Coming soon ink (Q5), the gallery adopting the row (U-MD4b), firing Snapped (U-MD10).
- **[!] for the developer:** MD-607 (Checked vs strong Selected; the default stays until he answers); MD-480 beats MD-186's «dois ícones» (latest wins: words in Playful).

## What exists
| Piece | State |
|---|---|
| `TsField` (text/search kinds, forms, tools; no button mode) | existe: Services/Runtime/Ui/Components/Fields/TsField.cs |
| `TsSegmented` (selections thumb/fill/auto; no Size) | existe: …/Controls/TsSegmented.cs |
| `SubRowView` (no well/inner/period looks) | existe: …/Nav/SubRowView.cs |
| `TsIconButton` + `ButtonStateRule` (4 states; Selected = strong) | existe: …/Buttons |
| `TsChevron`, `TsPanelBar`, `TsPictureLink` (default), `TsListRow` (Expanded/About/Progress), `TsSegmentBar` | existe (U-MD6b, U-MD7b) |
| `AnimatedIconRule` (Animate def only; its header says On the wall / Compose come with U-MD2b) | existe: Services/Runtime/Rules/Motion (U-MD2a); add the two defs (MD-341/386) + their tests |
| `ConfettiRule` | existe: Services/Runtime/Rules/Effects (U-MD2a) |
| `FadeEdgeRule` + `FadePainter` | existe: Services/LookKit |
| `UiIcons` `onWall`, `compose`, `animate`, `grid`, `lines` | existe; `toScreen` nada encontrado |
| `TsRing`, `TsButton` tonal, `TsHalo`, `UiEffects.Play`, `EffectRoles` | existe |
| `TsAnimatedIcon`, `TsCountdownPill`, `CelebrateEffect`, `EffectRoles.Celebrate`, `wellLook`/`periodLook` picks | nada encontrado: `class TsAnimatedIcon\|TsCountdownPill\|CelebrateEffect\|wellLook\|periodLook\|Celebrate` under `Framework/**` |

## Files
- change:
  - `Services/Runtime/Ui/Components/Fields/TsField.cs`, `Controls/TsSegmented.cs`, `Nav/SubRowView.cs`, `Buttons/TsIconButton.cs` (+ their USS);
  - `Icons/UiIcons.cs`;
  - `Services/Runtime/Rules/Motion/AnimatedIconRule.cs` (defs if absent);
  - `Services/Runtime/Rules/Effects/EffectRoles.cs` + the ThemeAsset role picks (via the ThemeAsset API, never by hand);
  - `Services/Runtime/Data/AppDesignSettings.cs` (`wellLook`, `periodLook`);
  - `Media/Runtime/Page/MediaItemPage.cs`, `TimeRows.cs` + `MediaPage.uss` (base bar animated icons; `md-page__key--on` → client);
  - the Component Gallery pages; `design_review/unity_ahead_tokens.md` + `ThemeTableImport.UnityAdds` for any new token.
- create:
  - `Services/Runtime/Ui/Components/Icons/TsAnimatedIcon.cs`;
  - `Services/Runtime/Ui/Components/Messages/TsCountdownPill.cs`;
  - `Services/Runtime/Ui/Effects/Celebrate/CelebrateEffect.cs`;
  - tests below.

## Index change (applied by the Architect at the go)
- 1.2.4:
  - `app.design-system.ui-components.filter-field`, `.segmented-size`, `.sub-row-well-look`, `.sub-row-period-keys`, `.countdown-pill`;
  - `.button-selected-form` (Strong · Checked; MD-607, read only until the developer answers).
- 1.2.3: `.ui-icons.animate` (animated, ro), `.ui-icons.screen-wall-pair`.
- 1.2.5: `app.design-system.motion.celebration`.
- (`.list-row-expanded` and `.picture-link` are already done or later.)
- Counts + `EDITOR_INDEX.md`.

## Steps
1. Field button, Segmented compact (gallery page + md-10 row sheet).
2. Sub-row looks + the open panel (md-22 sheet).
3. Animated icons + `toScreen`; the base bar uses them.
4. Countdown pill; Celebration (role, effect).
5. Selected Checked form; `md-page__key--on` → client; the [!] pair.
6. Editor rows; sheets; walk; tests.

## Visual walk (phone portrait, Premium light first, then the four looks; **dark skin** for Editor rows, default + 620 pt)
1. Field button: normal · pressed 97 % sunk · chosen ring · open (halo, ⌃, notch); text fades by alpha under the icon. [yes/no ×4; md-10 sheet]
2. Segmented compact 40 pt, words in all looks, accent face; md-28's 440 / 300 widths fit. [measured]
3. Sub-row: raised well is the lightest surface on the bar glass; inner line with the ⌃ disc; keys 2 pt / dots 22 pt; one panel with the top line (md-22). [md-22 sheet]
4. Animated icons: Animate 0.9 s × 2 then frame 3; On the wall and Compose per MD-341; Reduce Motion = still. [frames counted]
5. Countdown pill: the ring empties over N s; Keep open tonal; a tap in its panel removes it. [yes/no]
6. Celebration: Premium seal 1.0 s with 10 sparks; Playful 34 confetti 1.2 s; RM still. [strips]
7. Selected Strong vs Checked side by side (md-08/23/24 keys). [print, [!]]
8. Contrast ≥ 4.5:1 on the final pixels of every text (Field text, keys, pill). [ratios]
9. Editor rows change the gallery at once. [yes/no per row]

## Tests (feature tier)
- **EditMode, new:** `FieldButtonStateTests`, `SubRowLooksTests`, `CelebrateRoleTests` (role per style; Off).
- **EditMode, kept:** `ButtonStateRuleTests`, `AnimatedIconRuleTests`, `ConfettiRuleTests`, `UiCueTests`, `EffectRoleRuleTests`, `ThemeParityTests`, `UiKitGuardTests`, `LiteralGuardSpecTests`, `RulePurityTests`, `EditorRowBindingTests`, `AssemblyLevelTests`; in `TileStories.Tests` (EditMode): `GlassRoleGuardTests`, `ThemeTokenGuardTests`.
- **PlayMode, new:** `MediaControlsGalleryTests` (real taps: Field press/chosen/open, Segmented size, Sub-row measured, pill closes on a tap); `CelebrateEffectTests` (0 / 0.5 / 1 s strips, both styles, RM).
- **PlayMode, kept:** `ComponentKitViewTests`, `TsFieldNavBarTests`, `MediaItemPageSceneTests` (base bar icons).
- **Planted break, seen red once:** the Field's text fade painted as an opaque band → `FieldButtonStateTests` red.
- **Filters:**
  - EditMode: `["TileStories.Editor.Tests.FieldButtonStateTests","TileStories.Editor.Tests.SubRowLooksTests","TileStories.Editor.Tests.CelebrateRoleTests","TileStories.Editor.Tests.ButtonStateRuleTests","TileStories.Editor.Tests.AnimatedIconRuleTests","TileStories.Editor.Tests.ConfettiRuleTests","TileStories.Editor.Tests.UiCueTests","TileStories.Editor.Tests.EffectRoleRuleTests","TileStories.Editor.Tests.ThemeParityTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.LiteralGuardSpecTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Tests.GlassRoleGuardTests","TileStories.Tests.ThemeTokenGuardTests"]`
  - PlayMode: `["TileStories.Tests.MediaControlsGalleryTests","TileStories.Tests.CelebrateEffectTests","TileStories.Tests.ComponentKitViewTests","TileStories.Tests.TsFieldNavBarTests","TileStories.Tests.MediaItemPageSceneTests"]`
  - Check each name's namespace in its file before a run.

## Out of scope
- U-MD3b (thin head, dock); U-MD4b (gallery page, `Summary`, periods with eras); U-MD10 (firing Snapped, world celebration).
- The picture link's other forms (MD-582); the Coming soon ink (Q5).
- The MD-170 audit outside Media.

## Stop condition
- Stop and report when the three sheets are judged, every element is printed in the four looks, the walk is yes and the filters are green.
- A piece cannot match its print with App tab tokens → stop, report both prints (never adapt; `visual-check` §1).
- The Checked form would need a 5th `ButtonStateRule` state → stop, report.

## Report
`round-close`, plus:
- the ID checklist;
- sheet paths + diff lists;
- the token table as built (role/token, style × mode);
- the Selected pair [!];
- planted-break evidence; XML paths; learning notes.

## Open questions (recommendation taken; go on)
1. Grid ‖ Timeline in Playful: words (MD-480, latest; rec.) vs two icons (MD-186).
2. Selected: build Checked as a form and keep Strong as the default until the developer answers (rec.) vs switch now.
