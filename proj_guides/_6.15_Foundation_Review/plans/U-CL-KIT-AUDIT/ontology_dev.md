# U-CL KIT-AUDIT · ontology for the developer (type and token-family level)

Each section: **mockup first, Unity second** (the same instance on the paired demo page, 4 looks: Premium light, Premium dark, Playful light, Playful dark), then the verdict.
«sem maquete» = the type is drawn on none of the 11 final screens (`onscreen_types.tsv`); «não construído» = the mock draws it, the demo page does not build it. ✓ only where both images show the same element and they were compared.

Sections: 103 · sem maquete 39 · ≠ corrigir 34 · ✓ igual 18 · 🔴 decisão 11 · não construído 1

## type:FullBalloonView · FullBalloonView
![mockup](review/dev/FullBalloonView_mock.png)

![unity](review/dev/FullBalloonView_unity.png)

Verdict: 🔴 decisão: the AT-250 open balloon (ontap0-028, 034..050: eyebrow, title, category discs, ribbons, strings) is not built; the OnTap world draws pin balloons
Diferenças: Map rows ontap0-043/044/046 (reviewer): the ribbons now take the paper face in Playful (AT-261: tape = --ts-sheet-open with ink, as the mock); the Unity crops show other ribbons than the mock at that place, so those are not the same instance.

| Opção | O que muda | Recomendação |
|---|---|---|
| A construir o balão aberto no FullBalloonView | the on-tap cluster becomes the AT-250 mock | Recomendado: the decided mock is the open balloon |
| B manter os balões-pino e mudar a maquete | the mock follows Unity | Não recomendado: reverses a decision |
Como: compared: the same instances (map rows ontap0-044, ontap0-046, ontap0-043, ontap0-037, ontap0-034, ontap0-036, ontap0-038, ontap0-040), mockup row over Unity row, 4 looks
Inclui (12): uss:ts-full-balloon, uss:ts-full-balloon__body, uss:ts-full-balloon__line, uss:ts-full-balloon__words, uss:ts-full-balloon__words--ink, uss:ts-full-balloon__words--role-destructive, uss:ts-full-balloon__words--role-guide, uss:ts-full-balloon__words--role-media, uss:ts-full-balloon__words--role-play, uss:ts-full-balloon__words--role-save, uss:ts-full-balloon__words--role-saved, uss:ts-full-balloon__words--role-story

## type:GuidePanelView · GuidePanelView
![mockup](review/dev/GuidePanelView_mock.png)

![unity](review/dev/GuidePanelView_unity.png)

Verdict: ≠ corrigir
Diferenças: all looks · chat0-013/014/015/016/018/020 · mock shows visitor bubble 'Where was the palace?', Azu answer with yellow highlight on 'The tall tower on the right', and a 2nd chip 'What happened in 1755?' · Unity shows none of these (only the Azu text + one 'Show me on the wall' chip); Unity avatar is larger with an orange play badge, mock avatar has no badge; all looks · card0-004/005 · mock title is plain ink · Unity Premium dark/Playful dark title shows a gold underline-glow and avatar has orange play badge; Playful light/dark · card0-004/005 · mock panel rim is thin, Unity rim heavier/double and extra gold sparks at the corner
Como: compared: the same instances (map rows chat0-013, chat0-014, chat0-015, chat0-016, chat0-018, chat0-020, card0-004, card0-005), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map

## type:SubRowView · SubRowView
![mockup](review/dev/SubRowView_mock.png)

![unity](review/dev/SubRowView_unity.png)

Verdict: 🔴 decisão: period-key look «glow_underline» exists only as an app-settings option; the mock keys are raised
Diferenças: Map rows media0-035/036/037, bars2-000/015 (reviewer): the mock's chosen era stop is an open ring with a gold rim and a caret under «1755», Unity a filled disc; the mock track is a thin line where Unity draws a well; Playful rims heavier. AT-261: row = TsSurface bar, periods = TsSurface well, inner plate = TsSurface nested, the raised well's edge = TsSurface.Rim (new form, Premium; Playful draws by hand), keys = TsPeriodKey (shared with TsPeriodHead).

| Opção | O que muda | Recomendação |
|---|---|---|
| A apagar a classe e o nome da opção | removes an unused look | Recomendado: no mock, no client sets it |
| B manter como opção da app | keeps a look no mock draws | Não recomendado |
Como: compared: the same instances (map rows media1-035, bars2-000, media0-035, media1-045, bars2-015, media0-037, media1-037, media0-036), mockup row over Unity row, 4 looks
Inclui (51): uss:ts-subrow, uss:ts-subrow--end, uss:ts-subrow--head, uss:ts-subrow--inner, uss:ts-subrow--keys-header, uss:ts-subrow--keys-tabs, uss:ts-subrow--layout-row, uss:ts-subrow--layout-scroll, uss:ts-subrow--lines-long, uss:ts-subrow--open, uss:ts-subrow--over, uss:ts-subrow--panel, uss:ts-subrow--period-glow_underline, uss:ts-subrow--period-outline, uss:ts-subrow--period-raised, uss:ts-subrow--periods, uss:ts-subrow--well-glow, uss:ts-subrow--well-raised, uss:ts-subrow--well-sunk, uss:ts-subrow__arc, uss:ts-subrow__cell, uss:ts-subrow__cell--open, uss:ts-subrow__close, uss:ts-subrow__dot-cell, uss:ts-subrow__dots, uss:ts-subrow__inner, uss:ts-subrow__inner-body, uss:ts-subrow__inner-close, uss:ts-subrow__inner-rule, uss:ts-subrow__inner-title, uss:ts-subrow__key, uss:ts-subrow__key--on, uss:ts-subrow__key-words, uss:ts-subrow__keys, uss:ts-subrow__kind, uss:ts-subrow__main, uss:ts-subrow__mist, uss:ts-subrow__paper, uss:ts-subrow__periods, uss:ts-subrow__row, uss:ts-subrow__rule, uss:ts-subrow__slide, uss:ts-subrow__stop, uss:ts-subrow__stop--moment, uss:ts-subrow__stop--on, uss:ts-subrow__stop-line, uss:ts-subrow__stop-mark, uss:ts-subrow__stop-words, uss:ts-subrow__subs, uss:ts-subrow__tab, uss:ts-subrow__track

## type:TsAnimatedIcon · TsAnimatedIcon
![mockup](review/dev/TsAnimatedIcon_mock.png)

![unity](crops/sheets/type_TsAnimatedIcon_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (2): const:UssClass, variant:Glyph

## type:TsAvatarButton · TsAvatarButton
![mockup](review/dev/TsAvatarButton_mock.png)

![unity](review/dev/TsAvatarButton_unity.png)

Verdict: ≠ corrigir
Diferenças: all looks · card0-012/cta0-000/chat0-021 · mock play badge has no rim, avatar ring thin (Premium gold hairline; Playful one thin hand-drawn ink loop) · Unity badge gets a thick dark ring (dark looks) / white rim (light), avatar ring heavier, chat0-021 has an extra grey outer ring in dark looks;Playful light/dark · cta0-001 disc · mock yellow badge bare, Unity adds white/dark outline ring (character art differs in Unity: content, not judged);Playful · item0-035/cta0-000 · mock hand-drawn ring wobbly and thin, Unity ring thicker and cleaner
Como: compared: the same instances (map rows card0-012, cta0-000, item0-035, item1-035, chat0-021, cards0-031, cta0-001), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (21): const:Block, part:Face, variant:Size, variant:State, variant:Selected, variant:Out, variant:Progress, variant:Level, variant:ReduceMotion, variant:Mirror, uss:ts-avbtn, uss:ts-avbtn--accent-badge, uss:ts-avbtn--cta, uss:ts-avbtn--no-badge, uss:ts-avbtn--normal, uss:ts-avbtn--selected, uss:ts-avbtn__badge, uss:ts-avbtn__disc, uss:ts-avbtn__face, uss:ts-avbtn__icon, uss:ts-avbtn__ring

## type:TsBackdrop · TsBackdrop
![mockup](review/dev/TsBackdrop_mock.png)

![unity](crops/sheets/type_TsBackdrop_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (13): const:Block, const:Start, const:Figure, const:Words, const:Panel, const:FarClass, part:Veil, uss:ts-backdrop, uss:ts-backdrop--figure, uss:ts-backdrop--words, uss:ts-backdrop__pic, uss:ts-backdrop__pic--far, uss:ts-backdrop__veil

## type:TsBadge · TsBadge
![mockup](review/dev/TsBadge_mock.png)

![unity](review/dev/TsBadge_unity.png)

Verdict: 🔴 decisão: não construído: the mock's place tag «The Domed church» (chat0-011/012) and the Parts sheet's 7 parts (parts0) are built on no demo page
Diferenças: AT-261: the item bar's mark is now a TsBadge (tag).

| Opção | O que muda | Recomendação |
|---|---|---|
| A construir a página Parts (e a etiqueta no chat) com peças do kit | DemoV12Parts gets the 7 mock parts: open balloon, tag with arrow, media discs with About tape, story panel, picture path, corner marks, «Showing you» | Recomendado: then every parts item is compared like the rest |
| B não construir; julgar estas peças nos ecrãs de domínio no PROPAGATE | no kit page for them | Não recomendado: leaves 7 mock parts with no Unity instance |
Como: compared: the same instances (map rows chat0-011, parts0-004, chat0-012), mockup row over Unity row, 4 looks
Inclui (21): const:Block, const:Forms, const:Pill, const:PillShapes, variant:Form, variant:Tight, variant:Icon, uss:ts-badge, uss:ts-badge--caption, uss:ts-badge--glass, uss:ts-badge--icon, uss:ts-badge--soon, uss:ts-badge--strong, uss:ts-badge--tag, uss:ts-badge--wall, uss:ts-badge__check, uss:ts-badge__words, uss:ts-pill, uss:ts-pill--round, uss:ts-pill--tag, uss:ts-pill--tight

## type:TsBubble · TsBubble
![mockup](review/dev/TsBubble_mock.png)

![unity](review/dev/TsBubble_unity.png)

Verdict: ≠ corrigir
Diferenças: all looks · chat0-033 visitor bubble · mock shows filled bubble (navy light / beige dark Premium; navy / light-blue Playful) with 'Where was the palace?' · Unity draws no bubble (blank gradient only); all looks · chat0-034/036/037 · mock shows yellow marker highlight behind 'The tall tower on the right' · Unity shows plain text, no highlight; chat0-031 · mock thread shows visitor bubble above the Azu bubble · Unity shows only the Azu bubble; chat0-024 · Unity heading text slightly lighter/greyer than mock ink (unsure, minor); chat0-035/032 Azu label and chat0-034 bubble face/colours match
Como: compared: the same instances (map rows chat0-031, chat0-034, chat0-036, chat0-037, chat0-033, chat0-035, chat0-032, chat0-024), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (23): const:Block, const:Tails, variant:Live, part:LiveLayer, variant:Tail, variant:Note, variant:Picture, uss:ts-bubble, uss:ts-bubble--flat, uss:ts-bubble--mine, uss:ts-bubble--note, uss:ts-bubble--solid, uss:ts-bubble--tail-down, uss:ts-bubble--tail-none, uss:ts-bubble--unsigned, uss:ts-bubble__acts, uss:ts-bubble__in, uss:ts-bubble__picture, uss:ts-bubble__rough, uss:ts-bubble__sign, uss:ts-bubble__tail, uss:ts-bubble__text, uss:ts-bubble__who

## type:TsButton · TsButton
![mockup](review/dev/TsButton_mock.png)

![unity](review/dev/TsButton_unity.png)

Verdict: ≠ corrigir
Diferenças: all looks · media0-014 (All · 12) · mock shows a thick accent ring (blue light, outer pale-blue halo; dark rim) and a chevron-up glyph / Unity shows a white pill with grey rim, no accent ring, no chevron;Playful light+dark · alerts0-008 / controls0-043 / bars1-008 / ontap0-014 / ontap0-017 · mock shows a small hand-drawn arc glint at the upper-left of the pill / Unity shows none;Premium dark · same rows · mock face is solid near-black with a light rim / Unity face is slightly lighter grey with a thicker rim;cards0-041 Let's go and cta0-002 Start the tour · match (no difference seen)
Como: compared: the same instances (map rows cards0-041, ontap0-017, cta0-002, alerts0-008, controls0-043, bars1-008, ontap0-014, media0-014), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (22): const:Block, const:Kinds, const:Sizes, const:Roles, variant:Kind, variant:Size, variant:Icon, uss:ts-btn, uss:ts-btn--checked, uss:ts-btn--cta, uss:ts-btn--full, uss:ts-btn--glass, uss:ts-btn--main, uss:ts-btn--outline, uss:ts-btn--outline-bold, uss:ts-btn--positive, uss:ts-btn--s, uss:ts-btn--strong, uss:ts-btn--text, uss:ts-btn--tonal, uss:ts-btn--tone-system, uss:ts-btn__words

## type:TsButtonStack · TsButtonStack
![mockup](review/dev/TsButtonStack_mock.png)

![unity](crops/sheets/type_TsButtonStack_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (6): const:Block, const:StackedClass, const:FirstClass, uss:ts-button-stack, uss:ts-button-stack--stacked, uss:ts-button-stack__first

## type:TsChevron · TsChevron
![mockup](review/dev/TsChevron_mock.png)

![unity](review/dev/TsChevron_unity.png)

Verdict: ≠ corrigir
Diferenças: Premium light · item0-007/controls0-004/media0-006/media1-006 · mock disc has soft raised relief with grey rim, Unity disc flatter with thick white outer ring;Premium dark · same rows · mock has thin grey ring on dark disc, Unity no ring;Playful light · same rows · mock glint arc top-left clearly visible and ink ring wobbly, Unity glint barely visible and ring cleaner;media1-046 and bars2-001 chev.disc · mock is a flat thin-outlined ring (no relief), Unity draws a raised 3D disc with shadow (all 4 looks)
Como: compared: the same instances (map rows item0-007, item1-007, controls0-004, media0-006, media1-006, media1-046, bars2-001, item0-008), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (23): const:Block, const:Primary, const:Secondary, const:Up, const:Down, const:Left, const:Right, const:Forms, const:Directions, part:Button, part:Disc, variant:Passive, const:RowClose, const:OnPaper, const:OnTab, const:Wears, variant:Form, variant:Direction, uss:ts-chevron, uss:ts-chevron--on-paper, uss:ts-chevron--on-tab, uss:ts-chevron--row-close, uss:ts-chevron--secondary

## type:TsChip · TsChip
![mockup](review/dev/TsChip_mock.png)

![unity](review/dev/TsChip_unity.png)

Verdict: 🔴 decisão: TsChip.Value (ts-chip__value): 0 clients, no mock chip shows a value
Diferenças: Map rows card0-024..027, chat0-040/041 (reviewer): Premium suggestion chips flat cream in Unity, the mock's white/black face with rim and drop; Playful line heavier. chat0-043: the demo row holds fewer chips, so that Unity crop is empty.

| Opção | O que muda | Recomendação |
|---|---|---|
| A apagar Value | removes the value slot | Recomendado: no use, no mockup |
| B manter como catálogo | keeps it | Não recomendado: no use |
Como: compared: the same instances (map rows chat0-043, card0-024, card0-026, card0-027, chat0-042, chat0-040, card0-025, chat0-041), mockup row over Unity row, 4 looks
Inclui (17): const:Block, const:Kinds, variant:Kind, variant:On, variant:Icon, const:FamilyPrefix, variant:Value, uss:ts-chip, uss:ts-chip--filter, uss:ts-chip--icon-disc, uss:ts-chip--on, uss:ts-chip--suggestion, uss:ts-chip__check, uss:ts-chip__dot, uss:ts-chip__hit, uss:ts-chip__value, uss:ts-chip__words

## type:TsChipRow · TsChipRow
![mockup](review/dev/TsChipRow_mock.png)

![unity](review/dev/TsChipRow_unity.png)

Verdict: 🔴 decisão: TsChipRow: 0 app clients, but the V11 chat mock draws the suggestion strip (chat0-038/039/043)

| Opção | O que muda | Recomendação |
|---|---|---|
| A manter; o GuidePanelView adopta-o no PROPAGATE | the guide's suggestion strip becomes the kit row | Recomendado: the mock draws it |
| B apagar com a célula da demo | removes the kit row | Não recomendado: the mock strip then has no kit part |
Como: compared: the same instances (map rows chat0-038, card0-054, card0-058), mockup row over Unity row, 4 looks
Inclui (9): const:Block, uss:ts-chiprow, uss:ts-chiprow--end, uss:ts-chiprow--fade-off, uss:ts-chiprow--over, uss:ts-chiprow--wrap, uss:ts-chiprow__fade, uss:ts-chiprow__scroll, uss:ts-chiprow__wrap

## type:TsChoice · TsChoice
![mockup](review/dev/TsChoice_mock.png)

![unity](review/dev/TsChoice_unity.png)

Verdict: ≠ corrigir
Diferenças: cards0-007/014/030/036 (reviewer): Playful option rims heavier/doubled vs the mock's thin single hand line. AT-261: the icon disc is TsIconButton (glass); «Guide me» is TsAvatarButton with Azu's face and no badge, as the mock (v12_final_cards).
Como: compared: the same instances (map rows cards0-030, cards0-036, cards0-007, cards0-014, cards0-039, cards0-032, cards0-040, cards0-033), mockup row over Unity row, 4 looks
Inclui (12): const:Block, const:Layouts, variant:Layout, uss:ts-choice, uss:ts-choice--grid, uss:ts-choice__icon, uss:ts-choice__mark, uss:ts-choice__opt, uss:ts-choice__opt--on, uss:ts-choice__sub, uss:ts-choice__text, uss:ts-choice__words

## type:TsComet · TsComet
![mockup](review/dev/TsComet_mock.png)

![unity](review/dev/TsComet_unity.png)

Verdict: ≠ corrigir
Diferenças: card0-008 (reviewer): Premium dark comet rim is a strong gold glow in Unity, a thin gold rim in the mock; Playful rim heavier. The avatar art (robot vs explorer) and the thread text are demo content, not the comet.
Como: compared: the same instances (map rows chat0-017, card0-008), mockup row over Unity row, 4 looks

## type:TsCommandRows · TsCommandRows
![mockup](review/dev/TsCommandRows_mock.png)

![unity](review/dev/TsCommandRows_unity.png)

Verdict: ≠ corrigir
Diferenças: item0/1-010 (my re-check): Playful: the play disc wears a dark hand ring in Unity, the mock's is a plain filled disc; well, round buttons, time text match. item0-017: the Unity crop holds the well's end, the time text matches.
Como: compared: the same instances (map rows item0-010, item1-010, item0-017, item1-017), mockup row over Unity row, 4 looks
Inclui (21): const:Block, const:Floors, const:Banded, const:One, const:Forms, part:Item, part:Rule, part:All, variant:Form, uss:ts-commands, uss:ts-commands--banded, uss:ts-commands--floors, uss:ts-commands--one, uss:ts-commands__all, uss:ts-commands__floor, uss:ts-commands__floor--all, uss:ts-commands__floor--item, uss:ts-commands__gap, uss:ts-commands__item, uss:ts-commands__rule, uss:ts-commands__slot

## type:TsCompare · TsCompare
![mockup](review/dev/TsCompare_mock.png)

![unity](crops/sheets/type_TsCompare_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (17): const:Block, part:Now, part:ThenClip, part:Then, part:Handle, part:Knob, part:ThenTag, part:NowTag, uss:ts-compare, uss:ts-compare--framed, uss:ts-compare__clip, uss:ts-compare__handle, uss:ts-compare__knob, uss:ts-compare__picture, uss:ts-compare__tag, uss:ts-compare__tag--now, uss:ts-compare__tag--then

## type:TsDemoArc · TsDemoArc
![mockup](review/dev/TsDemoArc_mock.png)

![unity](crops/sheets/type_TsDemoArc_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (2): const:Block, uss:ts-demo-arc

## type:TsDemoHand · TsDemoHand
![mockup](review/dev/TsDemoHand_mock.png)

![unity](crops/sheets/type_TsDemoHand_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (9): const:LayerClass, const:VeilClass, const:LabelClass, const:LayerName, part:Label, part:Veil, uss:ts-demo-hand, uss:ts-demo-hand__label, uss:ts-demo-hand__veil

## type:TsDemoRing · TsDemoRing
![mockup](review/dev/TsDemoRing_mock.png)

![unity](crops/sheets/type_TsDemoRing_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (2): const:Block, uss:ts-demo-ring

## type:TsDivider · TsDivider
![mockup](review/dev/TsDivider_mock.png)

![unity](crops/sheets/type_TsDivider_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (10): const:Block, const:Track, const:Rail, const:Forms, variant:Form, uss:ts-divider, uss:ts-divider--across, uss:ts-divider--down, uss:ts-divider--rail, uss:ts-divider--track

## type:TsDots · TsDots
![mockup](review/dev/TsDots_mock.png)

![unity](review/dev/TsDots_unity.png)

Verdict: ≠ corrigir
Diferenças: all looks · cards0-000 dots · mock shows hollow ring dots with first dot filled black/white and bold '1 of 4'; Unity shows all dots filled (first coloured blue/cream/light-blue, others muted grey) with thin '1 of 4' text;pl+pd · pill border · mock thin wavy light line; Unity thick wavy navy/cream ink outline plus corner glint;prem light · rim · mock grey rim with soft shadow, Unity similar (ok)
Como: compared: the same instances (map rows cards0-000), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (13): const:Block, const:Shapes, variant:Shape, variant:Upto, variant:Pill, variant:CountText, uss:ts-dots, uss:ts-dots--on-scrim, uss:ts-dots--pill, uss:ts-dots--round, uss:ts-dots__count, uss:ts-dots__dot, uss:ts-dots__dot--now

## type:TsEmptyState · TsEmptyState
![mockup](review/dev/TsEmptyState_mock.png)

![unity](crops/sheets/type_TsEmptyState_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (12): const:Block, part:Illustration, part:Pill, part:Title, part:Line, part:Actions, uss:ts-empty, uss:ts-empty__actions, uss:ts-empty__illustration, uss:ts-empty__line, uss:ts-empty__pill, uss:ts-empty__title

## type:TsFade · TsFade
![mockup](review/dev/TsFade_mock.png)

![unity](crops/sheets/type_TsFade_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (4): const:Block, const:StopsProperty, const:ColourProperty, uss:ts-fade

## type:TsField · TsField
![mockup](review/dev/TsField_mock.png)

![unity](review/dev/TsField_unity.png)

Verdict: 🔴 decisão: field states focus/error/disabled/loading: 0 clients, no mockup draws them
Diferenças: Map rows alerts0-000, chat0-044/046 (reviewer): the alerts search bar of the demo page shows a mic disc before the tune disc, the mock only tune (demo content); Playful dark mock has a small glint arc at the field's top left, Unity none; Premium chat: the round light under the field is GuidePanelView's comet light, not the field.

| Opção | O que muda | Recomendação |
|---|---|---|
| A apagar os quatro estados | removes focus, error, disabled, loading | Não recomendado: the coming name forms need an error look |
| B manter focus, error, disabled; apagar loading (e TsSpinner) | keeps the three states forms need | Recomendado: onboarding and Editor name forms will validate |
Como: compared: the same instances (map rows ontap0-004, card0-019, chat0-044, alerts0-000, bars1-000, ontap0-000, chat0-000, chat0-046), mockup row over Unity row, 4 looks
Inclui (53): const:Block, const:Kinds, const:Sizes, const:Contexts, const:Materials, const:States, const:Lifts, part:OpenHalo, const:OpenHaloToken, variant:Lead, variant:Rest, variant:Size, variant:Chosen, variant:Open, const:DotToken, variant:Kind, variant:Context, variant:Material, variant:State, variant:Value, variant:Placeholder, variant:PlaceholderShort, variant:Lines, variant:Lift, variant:Error, uss:ts-field, uss:ts-field--button, uss:ts-field--chosen, uss:ts-field--chrome, uss:ts-field--compact, uss:ts-field--disabled, uss:ts-field--error, uss:ts-field--focus, uss:ts-field--focused, uss:ts-field--lift-raised, uss:ts-field--material-glass, uss:ts-field--material-solid, uss:ts-field--multiline, uss:ts-field--open, uss:ts-field--search, uss:ts-field--tools, uss:ts-field-group, uss:ts-field-group--button, uss:ts-field__clear, uss:ts-field__filter, uss:ts-field__glass, uss:ts-field__input, uss:ts-field__msg, uss:ts-field__spinner, uss:ts-field__tool, uss:ts-field__tools, uss:ts-field__words, uss:ts-field__words-box

## type:TsGlint · TsGlint
![mockup](review/dev/TsGlint_mock.png)

![unity](review/dev/TsGlint_unity.png)

Verdict: ≠ corrigir
Diferenças: cannot be fully compared: most Unity crops show a whole panel or page instead of the small element (media0-008, media0-009, media0-019, cards1-001 clipped), so only these were judged;Premium+Playful · media0-010 · mock shows the selected node as a gold-ringed open circle / Unity shows a filled blue (cream in dark) node;all looks · media0-010 · mock shows "All · 12" with a strong accent ring / Unity shows a plain thin outlined pill;Playful · cards1-001 · mock shows normal-weight "Downloads" title / Unity shows a bolder title
Como: compared: the same instances (map rows media0-008, bars2-027, cards1-017, bars2-000, cards1-001, bars2-028), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (2): const:Block, uss:ts-glint

## type:TsGrabber · TsGrabber
![mockup](review/dev/TsGrabber_mock.png)

![unity](crops/sheets/type_TsGrabber_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (5): const:Block, part:Bar, variant:Tap, uss:ts-grabber, uss:ts-grabber__bar

## type:TsHalo · TsHalo
![mockup](review/dev/TsHalo_mock.png)

![unity](review/dev/TsHalo_unity.png)

Verdict: ≠ corrigir
Diferenças: bars2-017 disc.sel · Premium light · mock blue disc with grey rim ring and white inner highlight, Unity flat blue disc no rim;bars2-017 · Premium dark · mock cream disc with white rim, Unity cream disc with dark glow halo and no rim;bars2-017 · Playful light/dark · mock disc has hand-drawn ink rim, Unity plain disc no ink;cta0-002 · Premium light/dark · mock gold ring is a thin single rim, Unity ring looks thicker/double gold;cta0-004 · Playful light/dark · Unity shows stray extra ink stroke/white dash inside the halo not in mock;media1-008 is a whole-page crop, too small to judge
Como: compared: the same instances (map rows cta0-014, cta0-002, alerts0-016, bars1-016, cta0-004, bars2-017), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (17): const:Block, const:Disc, const:Pill, const:Box, const:Balloon, const:HaloToken, variant:Shape, variant:Radius, variant:Sparks, variant:Thin, variant:Strength, variant:Soft, variant:SoftColour, variant:BandWidth, const:LiveGlowToken, const:LiveGlowBlurToken, uss:ts-halo

## type:TsHills · TsHills
![mockup](review/dev/TsHills_mock.png)

![unity](crops/sheets/type_TsHills_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (8): const:Block, const:HillClass, const:HillsToken, part:Back, part:Front, uss:ts-hill, uss:ts-hill--back, uss:ts-hills

## type:TsIcon · TsIcon
![mockup](review/dev/TsIcon_mock.png)

![unity](review/dev/TsIcon_unity.png)

Verdict: ≠ corrigir
Diferenças: prem dark + pl dark · alerts0-005 gear · mock dark face #2a/navy, Unity face lighter translucent (brown-grey / grey-purple) letting background through;pl light/dark · alerts0-005 · mock glint arc is thick curl, Unity thinner (minor);all looks · bars1-003 · mock crop shows underlying text/empty beige (no icon visible), Unity shows round sliders icon with rim: cannot compare, mock crop is wrong area;Unity round icon has a visible ring rim/outline in dark looks that mock does not show (bars1-003)
Como: compared: the same instances (map rows alerts0-005, alerts0-034), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (9): const:UssClass, const:SpriteClass, const:StrokeToken, const:StrokeScaleToken, variant:Key, variant:Filled, variant:Ink, variant:Sprite, uss:ts-icon

## type:TsIconButton · TsIconButton
![mockup](review/dev/TsIconButton_mock.png)

![unity](review/dev/TsIconButton_unity.png)

Verdict: ≠ corrigir
Diferenças: Premium light/dark · cta0-011 (selected disc) · mock shows solid navy disc with white sparkle (light) / beige disc with dark sparkle (dark), gold rim · Unity shows pale grey-blue disc (light) / dark grey disc (dark), looks disabled; Playful light/dark · item0-013/item1-013 (disc.sel) and bars0-012/013 · mock has a plain disc, no inner arc, · Unity draws a white/pale inner arc glint and a thicker pale ring on the dark look (mock dark has no ring); Playful dark · item0-024/item1-024 · mock thin white wobbly ring · Unity thick grey ring; all looks · bars0-012/013 · mock info disc deep green (light) / mint #84e0d6 (dark) · Unity teal/cyan, brighter and bluer; ontap0-027 and Premium item0-013/024 otherwise match
Como: compared: the same instances (map rows ontap0-027, cta0-011, item0-013, item1-013, item0-024, item1-024, bars0-012, bars0-013), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (44): const:Block, const:Kinds, const:Sizes, const:Contexts, const:InHead, const:Faces, variant:HitFloor, variant:Icon, variant:Kind, variant:Size, variant:Context, variant:Face, variant:Label, variant:LabelRole, variant:LabelWeight, variant:Status, variant:HaloShape, uss:ts-ibtn, uss:ts-ibtn--checked, uss:ts-ibtn--cta, uss:ts-ibtn--face-balloon, uss:ts-ibtn--face-round, uss:ts-ibtn--face-seal, uss:ts-ibtn--fixed, uss:ts-ibtn--hosted, uss:ts-ibtn--in-field, uss:ts-ibtn--in-head, uss:ts-ibtn--l, uss:ts-ibtn--main, uss:ts-ibtn--over-media, uss:ts-ibtn--plain, uss:ts-ibtn--role-guide, uss:ts-ibtn--role-media, uss:ts-ibtn--role-save, uss:ts-ibtn--role-saved, uss:ts-ibtn--role-story, uss:ts-ibtn--s, uss:ts-ibtn--selected, uss:ts-ibtn--solid, uss:ts-ibtn--strong, uss:ts-ibtn--tone-danger, uss:ts-ibtn__disc, uss:ts-ibtn__hit, uss:ts-ibtn__label

## type:TsIllustration · TsIllustration
![mockup](review/dev/TsIllustration_mock.png)

![unity](crops/sheets/type_TsIllustration_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (20): const:Block, const:Kinds, part:Grid, part:Hole, part:Flying, part:Disc, uss:ts-illustration, uss:ts-illustration--camera-off, uss:ts-illustration--effect, uss:ts-illustration__disc, uss:ts-illustration__disc--material, uss:ts-illustration__flying, uss:ts-illustration__flying--landed, uss:ts-illustration__grid, uss:ts-illustration__hole, uss:ts-illustration__ring, uss:ts-illustration__ring--1, uss:ts-illustration__ring--2, uss:ts-illustration__ring--3, uss:ts-illustration__tile

## type:TsItemBar · TsItemBar
![mockup](review/dev/TsItemBar_mock.png)

![unity](review/dev/TsItemBar_unity.png)

Verdict: ≠ corrigir
Diferenças: all looks · item0-036 and item1-036 · mock shows "1 of 12" fully bold / Unity shows only "1" bold and "of 12" regular;Playful light+dark · item0-036 / item1-036 · mock shows a plain rectangle / Unity shows a curved corner arc with a small edge mark at the right;note · item1-036 mock crop is a different region (dark and cream panel corners, looks swapped), so only the Unity side could be read
Como: compared: the same instances (map rows item0-036, item1-036), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (19): const:Block, const:Surface, part:Thumb.Picture, part:Bar, part:Content, part:Guide, part:Strip, part:Count, uss:ts-itembar, uss:ts-itembar__content, uss:ts-itembar__count, uss:ts-itembar__frame, uss:ts-itembar__guide, uss:ts-itembar__mark, uss:ts-itembar__mark--icon, uss:ts-itembar__picture, uss:ts-itembar__thumb, uss:ts-itembar__thumb--current, uss:ts-itembar__thumbs

## type:TsLight · TsLight
![mockup](review/dev/TsLight_mock.png)

![unity](crops/sheets/type_TsLight_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (28): const:GlassMaterialPath, const:SweepMaterialPath, const:SweepArcToken, const:RimBandToken, variant:Clock, const:LiveLight1, const:LiveLight2, const:LiveLight3, const:CometToken, const:CometWidthToken, const:CometReachToken, const:LiveClass, const:LightsClass, const:RimClass, const:StarClass, const:StarInkToken, variant:Reduced, variant:Saving, part:LiveLayer.Lights, part:LiveLayer.Rim, part:LiveLayer.Star, variant:LiveLayer.Mood, variant:LiveLayer.Level, variant:LiveLayer.ShowAt, variant:LiveLayer.Paused, uss:ts-frame, uss:ts-live, uss:ts-ring

## type:TsList · TsList
![mockup](review/dev/TsList_mock.png)

![unity](crops/sheets/type_TsList_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (2): const:Block, uss:ts-list

## type:TsListRow · TsListRow
![mockup](review/dev/TsListRow_mock.png)

![unity](review/dev/TsListRow_unity.png)

Verdict: ≠ corrigir
Diferenças: cards1-011 · all looks · mock row/header text present, Unity NOT BUILT;cards1-012 · all looks · NOT BUILT;cards1-005 · all looks · NOT BUILT;controls0-011 ico · all looks · mock glyph is ink black/white, Unity glyph is blue (Premium light/Playful) or cream (dark) tinted;text rows (controls0-028/029/012/013) match in style, only size differs
Como: compared: the same instances (map rows cards1-011, cards1-012, controls0-028, controls0-029, cards1-005, controls0-012, controls0-013, controls0-011), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (26): const:Block, const:BareClass, variant:Bare, variant:Line, variant:Icon, variant:Picture, variant:Expanded, variant:About, variant:Progress, const:EndDiscClass, variant:Trailing, uss:ts-row, uss:ts-row--bare, uss:ts-row--chosen, uss:ts-row--chosen-plain, uss:ts-row--last, uss:ts-row--two, uss:ts-row__about, uss:ts-row__end, uss:ts-row__end--disc, uss:ts-row__icon, uss:ts-row__line, uss:ts-row__pic, uss:ts-row__progress, uss:ts-row__text, uss:ts-row__words

## type:TsLiveGround · TsLiveGround
![mockup](review/dev/TsLiveGround_mock.png)

![unity](review/dev/TsLiveGround_unity.png)

Verdict: ≠ corrigir
Diferenças: all looks · card0-011 live-ground-frost · Unity adds a gold/amber glowing edge frame around the card (mock has no gold rim, soft glass edge);all looks · avatar · mock shows robot mascot with play dot, Unity shows a human-explorer character;pl light/dark · mock thin soft rim, Unity thick wavy ink outline (navy / cream) and corner glints;prem light · mock warm cream gradient, Unity white-cream with warm edge: ok
Como: compared: the same instances (map rows chat0-082, card0-061, card0-011), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (5): const:Block, const:BlobClass, const:FrostClass, uss:ts-live-ground, uss:ts-live-ground__frost

## type:TsLoader · TsLoader
![mockup](review/dev/TsLoader_mock.png)

![unity](crops/sheets/type_TsLoader_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (1): const:BeatToken

## type:TsMark · TsMark
![mockup](review/dev/TsMark_mock.png)

![unity](crops/sheets/type_TsMark_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (4): const:Block, part:Text, uss:ts-mark, uss:ts-mark__words

## type:TsMaskedImage · TsMaskedImage
![mockup](review/dev/TsMaskedImage_mock.png)

![unity](crops/sheets/type_TsMaskedImage_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (10): const:Block, const:MaterialPath, const:Motifs, variant:OwnRise, variant:RadiusToken, variant:Picture, variant:Motif, variant:Reveal, uss:ts-masked, uss:ts-masked--scrim

## type:TsMaterial · TsMaterial
![mockup](review/dev/TsMaterial_mock.png)

![unity](crops/sheets/type_TsMaterial_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (4): const:Kinds, const:Prefix, const:TapeClass, uss:ts-mat-tape

## type:TsMediaFrame · TsMediaFrame
![mockup](review/dev/TsMediaFrame_mock.png)

![unity](review/dev/TsMediaFrame_unity.png)

Verdict: ≠ corrigir
Diferenças: item0-034 (reviewer): the item bar's Guide avatar wears the orange play badge, the mock's has none. Thumbs are now TsMediaFrame.Thumb (AT-261); «1 of 12» and rims match.
Nota: Owner: TsItemBar's Guide disc (TsAvatarButton BadgeShown=false, the form AT-261 added for TsChoice).
Como: compared: the same instances (map rows item0-034, item1-034), mockup row over Unity row, 4 looks
Inclui (17): const:Block, part:Picture, variant:Bleed, variant:Progress, part:Fill, const:ThumbRadii, uss:ts-media, uss:ts-media--bleed, uss:ts-media--flush, uss:ts-media__fill, uss:ts-media__frame, uss:ts-media__picture, uss:ts-media__progress, uss:ts-thumb, uss:ts-thumb--ground, uss:ts-thumb--round, uss:ts-thumb--s

## type:TsMediaGrid · TsMediaGrid
![mockup](review/dev/TsMediaGrid_mock.png)

![unity](crops/sheets/type_TsMediaGrid_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (11): const:Block, const:RowClass, const:ColumnClass, const:HoleClass, const:NextClass, uss:ts-media-grid, uss:ts-media-grid--big-span, uss:ts-media-grid__column, uss:ts-media-grid__hole, uss:ts-media-grid__row, uss:ts-media-grid__tile--next

## type:TsMediaTile · TsMediaTile
![mockup](review/dev/TsMediaTile_mock.png)

![unity](crops/sheets/type_TsMediaTile_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (34): const:Block, const:Shapes, const:Sizes, part:Picture, part:Live, part:Chip, part:Tag, part:Play, part:Full, part:Wide, part:WideLine, part:WideTitle, part:WallDot, variant:Shape, variant:Size, variant:Mark, uss:ts-media-tile, uss:ts-media-tile--big, uss:ts-media-tile--gallery, uss:ts-media-tile--mark, uss:ts-media-tile--no-picture, uss:ts-media-tile--s, uss:ts-media-tile--stage, uss:ts-media-tile--wide, uss:ts-media-tile__chip, uss:ts-media-tile__full, uss:ts-media-tile__live, uss:ts-media-tile__picture, uss:ts-media-tile__play, uss:ts-media-tile__tag, uss:ts-media-tile__wall-dot, uss:ts-media-tile__wide, uss:ts-media-tile__wide-play, uss:ts-media-tile__wide-words

## type:TsMini · TsMini
![mockup](review/dev/TsMini_mock.png)

![unity](crops/sheets/type_TsMini_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (20): const:Block, uss:ts-mini, uss:ts-mini--pop-media, uss:ts-mini__caption, uss:ts-mini__close, uss:ts-mini__controls, uss:ts-mini__end, uss:ts-mini__foot, uss:ts-mini__mark, uss:ts-mini__open, uss:ts-mini__pic, uss:ts-mini__pop, uss:ts-mini__pop-eyebrow, uss:ts-mini__pop-pic, uss:ts-mini__pop-title, uss:ts-mini__pop-words, uss:ts-mini__row, uss:ts-mini__sub, uss:ts-mini__title, uss:ts-mini__words

## type:TsNavBar · TsNavBar
![mockup](review/dev/TsNavBar_mock.png)

![unity](review/dev/TsNavBar_unity.png)

Verdict: 🔴 decisão: the chosen disc's halo (white glow, NavBarView Halo=true): the mock discs have rim and drop, no glow
Diferenças: Map rows media0-051, media1-059, alerts0-013, bars1-013 (reviewer): Premium card bar: the mock's chosen disc sits in a deeper curved notch; home-bar labels Explore/You bolder in the mock. AT-261 rebuilt the chosen and lit discs on TsIconButton (forms Fixed/Hosted): the kit button's ring, glint and volume draw them. Home bar compared with home bar (alerts0/bars1), card bar with card bar (media0/1).

| Opção | O que muda | Recomendação |
|---|---|---|
| A apagar Halo e Blur | the disc keeps rim and drop, like the mock | Recomendado: no mock draws a glow |
| B manter como opção da barra do card | keeps an option no mock shows | Não recomendado |
| C manter só em Premium escuro | keeps it where it shows most | Não recomendado: a look with no mock |
Como: compared: the same instances (map rows bars0-000, media0-051, media1-059, ontap0-032, card0-028, alerts0-013, bars1-013, ontap0-023), mockup row over Unity row, 4 looks
Inclui (90): const:Block, const:ItemClass, const:ChosenClass, const:OverHeroClass, const:HaloClass, const:BoldClass, const:Bottom, const:Top, const:Floating, const:FullWidth, const:FillSolid, const:FillGlass, const:FillClear, const:IndicatorRaised, const:IndicatorPill, const:IndicatorUnderline, const:IndicatorNone, const:Shapes, const:Fills, const:Indicators, const:HiRaised, const:HiLit, const:HighlightOne, const:HighlightNone, const:HiLooks, const:HighlightValues, variant:Look.Position, variant:Look.Shape, variant:Look.Fill, variant:Look.Indicator, variant:Look.Depth, variant:Look.Labels, variant:Look.Bold, variant:Look.ChosenFilled, variant:Look.HiLook, variant:ItemLook.Words, variant:ItemLook.Icon, variant:ItemLook.SelectedIcon, variant:ItemLook.IconToken, variant:ItemLook.ChosenToken, variant:ItemLook.ChosenWordsToken, variant:ItemLook.DiscInkToken, variant:ItemLook.Face, part:Item.Button, part:Item.Icon, part:Item.Label, part:Surface, part:Body, part:Frame, part:Row, part:Pill, part:Underline, part:Disc, part:DiscFrame, part:DiscBlur, part:Blur, part:DiscIcon, part:Hi, part:HiFace, part:HiIcon, variant:ReduceMotion, variant:Clock, uss:ts-navbar, uss:ts-navbar--bold, uss:ts-navbar--fill-clear, uss:ts-navbar--fill-glass, uss:ts-navbar--fill-solid, uss:ts-navbar--full_width, uss:ts-navbar--halo, uss:ts-navbar--indicator-raised, uss:ts-navbar--labels-text, uss:ts-navbar--over-hero, uss:ts-navbar--top, uss:ts-navbar__body, uss:ts-navbar__body--off, uss:ts-navbar__disc, uss:ts-navbar__disc-blur, uss:ts-navbar__disc-icon, uss:ts-navbar__face, uss:ts-navbar__frame, uss:ts-navbar__hi, uss:ts-navbar__icon, uss:ts-navbar__item, uss:ts-navbar__item--chosen, uss:ts-navbar__item--face, uss:ts-navbar__label, uss:ts-navbar__pill, uss:ts-navbar__row, uss:ts-navbar__surface, uss:ts-navbar__underline

## type:TsNotice · TsNotice
![mockup](review/dev/TsNotice_mock.png)

![unity](review/dev/TsNotice_unity.png)

Verdict: ≠ corrigir
Diferenças: alerts0-021 sglow · all looks · mock shows a coloured glow strip (orange/blue/green) along the edge, Unity shows none (just text bar);alerts0-020 · Premium looks · Unity card has a blurred coloured glow/shadow band at the bottom edge not visible in mock;alerts0-025 · Playful/Premium light · mock sub text lighter weight/colour than Unity (Unity heavier);icons alerts0-022/023 match
Como: compared: the same instances (map rows alerts0-020, alerts0-021, alerts0-025, alerts0-024, alerts0-022, alerts0-023), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (38): const:Block, const:LookOption, const:Kinds, const:Statuses, const:Looks, variant:Kind, variant:Status, variant:Sub, variant:Icon, variant:Compact, variant:Below, variant:Closed, variant:Look, variant:Tapped, uss:ts-message, uss:ts-message--below, uss:ts-message--compact, uss:ts-message--icon, uss:ts-message--notice-disc, uss:ts-message--notice-tile, uss:ts-message--ok, uss:ts-message--stack, uss:ts-message--system, uss:ts-message--toast, uss:ts-message--warn, uss:ts-message--wide, uss:ts-message__act, uss:ts-message__acts, uss:ts-message__acts--none, uss:ts-message__close, uss:ts-message__close--none, uss:ts-message__icon, uss:ts-message__light, uss:ts-message__status, uss:ts-message__sub, uss:ts-message__sub--none, uss:ts-message__text, uss:ts-message__words

## type:TsOpenRow · TsOpenRow
![mockup](review/dev/TsOpenRow_mock.png)

![unity](crops/sheets/type_TsOpenRow_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (11): const:Block, const:Plain, const:Nudge, const:Shine, const:Emphases, part:Words, part:Chevron, variant:Clock, uss:ts-open-row, uss:ts-open-row__chevron, uss:ts-open-row__words

## type:TsPanel · TsPanel
![mockup](review/dev/TsPanel_mock.png)

![unity](review/dev/TsPanel_unity.png)

Verdict: ≠ corrigir
Diferenças: prem light · media1-010 lvP · Unity panel looks washed/faded (chips and text lighter) vs mock crisp; knob 1755 is solid blue vs mock gold-ring knob (media0-010 too, all looks: Unity knob solid blue/cream, mock has gold ring around knob);all looks · cards1-001 Downloads · Unity text weight heavier (bold Downloads/The visit) and playful outline thicker ink vs mock thinner; crop in Unity cut (shows only top);pl · outline in item0-009/media panels · Unity thicker/darker wavy ink outline than mock thin line (judged at small scale, unsure);rows media0-008, media1-008, controls0-006, item0-009, item1-009 appear to match at the scale visible (small crops)
Como: compared: the same instances (map rows media0-008, media1-008, controls0-006, item0-009, item1-009, media1-010, media0-010, cards1-001), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (15): const:Block, const:Kinds, const:Sizes, variant:Kind, variant:Size, variant:Cta, variant:Live, part:LiveLayer, part:Head, uss:ts-panel, uss:ts-panel--head, uss:ts-panel--raised, uss:ts-panel--size-l, uss:ts-panel--size-s, uss:ts-panel__head

## type:TsPanelBar · TsPanelBar
![mockup](review/dev/TsPanelBar_mock.png)

![unity](review/dev/TsPanelBar_unity.png)

Verdict: ≠ corrigir
Diferenças: item0-000, controls0-000 (my re-check): Playful title truncates «The royal processi…» in Unity where the mock shows it whole; Playful close/map discs carry a heavier ring. Premium matches. item1-000: the mock crop holds the sheet caption, not comparable.
Como: compared: the same instances (map rows item0-000, item1-000, controls0-000, media0-000, media1-000), mockup row over Unity row, 4 looks
Inclui (30): const:Block, const:Gradient, const:Opaque, const:Glass, const:OverMedia, const:Page, const:Auto, const:Floating, const:Top, const:Bottom, const:SlotClass, const:Surfaces, const:Sides, variant:PictureReach, variant:Foot, variant:StatusBar, variant:Surface, variant:Side, uss:ts-panelbar, uss:ts-panelbar--bottom, uss:ts-panelbar--floating, uss:ts-panelbar--glass, uss:ts-panelbar--gradient, uss:ts-panelbar--opaque, uss:ts-panelbar--over-media, uss:ts-panelbar--page, uss:ts-panelbar--row, uss:ts-panelbar--titled, uss:ts-panelbar--top, uss:ts-panelbar__fade

## type:TsParts · TsParts
![mockup](review/dev/TsParts_mock.png)

![unity](crops/sheets/type_TsParts_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (10): const:FrameClass, const:RingClass, const:PressedClass, const:FocusClass, const:KeyFocusClass, const:ContractNames, uss:ts--focus, uss:ts--key-focus, uss:ts--pressed, uss:ts-motion-reduced

## type:TsPeriodHead · TsPeriodHead
![mockup](review/dev/TsPeriodHead_mock.png)

![unity](crops/sheets/type_TsPeriodHead_unity.png)

Verdict: sem maquete
Nota: Drawn on the Timeline demo page only. AT-261: its key is TsPeriodKey, the same part as the sub-row's era keys (TsPeriodKey ✓ igual on bars2-019..021).
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (11): const:Block, part:Key, part:Date, part:Name, part:Count, uss:ts-period, uss:ts-period--cta, uss:ts-period__count, uss:ts-period__date, uss:ts-period__key, uss:ts-period__name

## type:TsPeriodKey · TsPeriodKey
![mockup](review/dev/TsPeriodKey_mock.png)

![unity](review/dev/TsPeriodKey_unity.png)

Verdict: ≠ corrigir
Diferenças: media0-036/037, bars2-021 (my re-check): Playful keys: the hand line is doubled in Unity, single in the mock; Playful «Today» gets a hand outline the mock does not draw. Premium keys match (raised, rim, caps).
Como: compared: the same instances (map rows media0-037, media0-036, bars2-021, bars2-020, bars2-019), mockup row over Unity row, 4 looks
Inclui (3): const:Block, const:OnClass, uss:ts-period-key

## type:TsPictureLink · TsPictureLink
![mockup](review/dev/TsPictureLink_mock.png)

![unity](crops/sheets/type_TsPictureLink_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (9): const:Block, variant:Picture, variant:Tag, uss:ts-plink, uss:ts-plink__next, uss:ts-plink__picture, uss:ts-plink__picture--none, uss:ts-plink__tag, uss:ts-plink__words

## type:TsPointMarker · TsPointMarker
![mockup](review/dev/TsPointMarker_mock.png)

![unity](crops/sheets/type_TsPointMarker_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (12): const:Block, variant:Number, variant:Path, uss:ts-pointmarker, uss:ts-pointmarker--chosen, uss:ts-pointmarker--link, uss:ts-pointmarker--path, uss:ts-pointmarker__arrow, uss:ts-pointmarker__badge, uss:ts-pointmarker__chosen, uss:ts-pointmarker__disc, uss:ts-pointmarker__path

## type:TsPressable · TsPressable
![mockup](review/dev/TsPressable_mock.png)

![unity](review/dev/TsPressable_unity.png)

Verdict: ≠ corrigir
Diferenças: TsPressable is the press base with no face of its own: its 34 on-screen instances are the segments, choices, list rows and buttons, so the ≠ found on them are in those sections (TsSegmented, TsChoice, TsListRow, TsButton); the press itself (scale, tap) is motion, not drawn on a still mock.
Nota: Fixes go to the wearing types, never to the base.
Como: compared: the same instances (map rows ), mockup row over Unity row, 4 looks
Inclui (6): variant:Role, const:Tones, variant:Tone, variant:Cta, variant:Strong, variant:Form

## type:TsProgress · TsProgress
![mockup](review/dev/TsProgress_mock.png)

![unity](review/dev/TsProgress_unity.png)

Verdict: 🔴 decisão: the «segments» shape: 0 clients, no mockup; the mock's download bar (cards1-014) is not built on the Cards page
Diferenças: AT-261: the bar track is now TsSurface well (the mock's recessed track).

| Opção | O que muda | Recomendação |
|---|---|---|
| A apagar a forma e as partes seg | smaller kit | Não recomendado: no evidence either way |
| B manter como catálogo até uma navegação a adoptar | keeps a ready chapter bar | Recomendado: costs nothing, no mock against it |
| C apagar e refazer a partir dos passos do TsDots | one dots part | Não recomendado: rebuild cost now |
Como: compared: the same instances (map rows cards1-014), mockup row over Unity row, 4 looks
Inclui (27): const:Block, const:Shapes, variant:Value, variant:Listening, uss:ts-progress, uss:ts-progress--marks, uss:ts-progress--thin, uss:ts-progress--time, uss:ts-progress__band, uss:ts-progress__clock, uss:ts-progress__clock--end, uss:ts-progress__clock--start, uss:ts-progress__fill, uss:ts-progress__knob, uss:ts-progress__name, uss:ts-progress__name--current, uss:ts-progress__names, uss:ts-progress__seg, uss:ts-progress__seg--on, uss:ts-progress__seg--read, uss:ts-progress__segs, uss:ts-progress__span, uss:ts-progress__span--current, uss:ts-progress__span-fill, uss:ts-progress__time-track, uss:ts-progress__touched, uss:ts-progress__track

## type:TsReadAlong · TsReadAlong
![mockup](review/dev/TsReadAlong_mock.png)

![unity](review/dev/TsReadAlong_unity.png)

Verdict: ≠ corrigir
Diferenças: chat0-037: the mock marks «The tall tower on the right» with an amber pill and gold underline; the V11 chat demo shows the words plain (its bubble starts no read-along). The kit's light head/tail alpha was fixed (see tokgroup:read).
Nota: Owner of the remaining ≠: the V11 chat demo cell (start a read-along on the answer).
Como: compared: the same instances (map rows chat0-037), mockup row over Unity row, 4 looks
Inclui (13): const:LayerClass, const:HeadToken, const:TailToken, const:UnderlineToken, const:RadiusToken, part:Text, part:Layer, variant:Mode, variant:Trail, variant:Glide, variant:Clock, variant:Reduced, uss:ts-read-along

## type:TsRing · TsRing
![mockup](review/dev/TsRing_mock.png)

![unity](crops/sheets/type_TsRing_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan

## type:TsRoughFrame · TsRoughFrame
![mockup](review/dev/TsRoughFrame_mock.png)

![unity](review/dev/TsRoughFrame_unity.png)

Verdict: ≠ corrigir
Diferenças: Playful light/dark · item0-028 · mock shows a thin single hand-drawn rim and regular-weight title · Unity shows a thicker doubled rim and bolder title; Playful light/dark · cards0-030 · mock thin rim, no badge · Unity heavier doubled wobbly rim and orange play badge on avatar; alerts0-013 Playful dark · Unity adds an extra arc at the left edge; Premium looks and bars0-000 match
Como: compared: the same instances (map rows card0-051, bars2-027, bars0-000, alerts0-013, bars2-028), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (11): const:Block, const:Sides, part:Comet, variant:CometAt, variant:Seed, variant:FaceOverride, variant:TailAt, variant:Tail, variant:TailSide, const:SeedSkip, const:CtaLineToken

## type:TsScreen · TsScreen
![mockup](review/dev/TsScreen_mock.png)

![unity](crops/sheets/type_TsScreen_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (22): const:Block, const:PageForm, const:PaperForm, const:SheetForm, const:OverForm, const:Forms, const:GroundToken, variant:ScreenForm, variant:Backdrop, part:Safe, part:PageHead, part:PageBody, part:PageFoot, variant:Dock, variant:DockAboveFoot, uss:ts-screen, uss:ts-screen--page, uss:ts-screen--paper, uss:ts-screen__body, uss:ts-screen__foot, uss:ts-screen__head, uss:ts-screen__safe

## type:TsScroll · TsScroll
![mockup](review/dev/TsScroll_mock.png)

![unity](crops/sheets/type_TsScroll_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (7): const:Block, const:CentreClass, const:FadeStripToken, enum:Mask, variant:FillPage, uss:ts-scroll, uss:ts-scroll--centre

## type:TsSegmented · TsSegmented
![mockup](review/dev/TsSegmented_mock.png)

![unity](review/dev/TsSegmented_unity.png)

Verdict: ≠ corrigir
Diferenças: all looks · media0-011 / media1-011 · mock shows a small arc glint at the upper-left of the track / Unity shows none;Playful · cards0-020 / cards0-024 / controls0-008 / media0-011 · mock shows a thin hand-drawn outline / Unity shows a heavier doubled scribble outline;(all other parts: face, check glyph, selected fills, dark grey chosen face match)
Como: compared: the same instances (map rows cards0-020, cards0-024, controls0-008, media0-011, media1-011, cards0-021, cards0-022, controls0-009), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (16): const:Block, const:Selections, const:Sizes, variant:Selected, variant:Size, uss:ts-seg, uss:ts-seg--compact, uss:ts-seg--list, uss:ts-seg--selected-auto, uss:ts-seg--selected-fill, uss:ts-seg__count, uss:ts-seg__count--none, uss:ts-seg__item, uss:ts-seg__item--on, uss:ts-seg__track-volume, uss:ts-seg__words

## type:TsSheet · TsSheet
![mockup](review/dev/TsSheet_mock.png)

![unity](crops/sheets/type_TsSheet_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (36): const:Block, const:Stops, const:DockClass, const:DraggingClass, const:RowClass, const:RowOnClass, const:EdgeClass, const:NoRowClass, const:GapClass, variant:Head, variant:Progress, variant:BlockKey, variant:BlockCm, uss:ts-sheet, uss:ts-sheet--dock, uss:ts-sheet--dragging, uss:ts-sheet--fit, uss:ts-sheet--full, uss:ts-sheet--grabber-off, uss:ts-sheet--half, uss:ts-sheet--head-off, uss:ts-sheet--no-row, uss:ts-sheet--peek, uss:ts-sheet--side, uss:ts-sheet--stacked, uss:ts-sheet__body, uss:ts-sheet__dim, uss:ts-sheet__dim--on, uss:ts-sheet__edge, uss:ts-sheet__gap, uss:ts-sheet__grab, uss:ts-sheet__head, uss:ts-sheet__layer, uss:ts-sheet__row, uss:ts-sheet__row-layer, uss:ts-sheet__row-layer--on

## type:TsShowFrame · TsShowFrame
![mockup](review/dev/TsShowFrame_mock.png)

![unity](review/dev/TsShowFrame_unity.png)

Verdict: não construído
Diferenças: parts0-019 (the picture's glass disc with dashed path) is built on no demo page; AT-261 rebuilt the close on TsIconButton (glass, over media).
Nota: The build is the 🔴 option in type:TsBadge (the Parts page).
Como: compared: the same instances (map rows parts0-019), mockup row over Unity row, 4 looks
Inclui (14): const:Block, const:CloseName, const:GoldToken, const:UnderToken, const:ScanToken, const:ScanRoundToken, const:ShowLook, const:ScanLook, part:CloseDisc, variant:Tint, variant:Look, uss:ts-show-frame, uss:ts-show-frame__close, uss:ts-show-frame__close-disc

## type:TsSlider · TsSlider
![mockup](review/dev/TsSlider_mock.png)

![unity](review/dev/TsSlider_unity.png)

Verdict: ≠ corrigir
Diferenças: all looks · controls0-024 deep slider track · Unity crop shows text 'Text size / 46%' header, not the track: mock shows track with fill and knob (instance mismatch / track not captured);all looks · controls0-022 row · mock text 'Text size' smaller/lighter weight vs Unity bigger bolder? (crop size differs; same weight, ok);all looks · controls0-025 fill · Unity crop shows 'Text size' text instead of the blue fill bar with grey rim, cannot compare;all looks · controls0-023 value · mock '46 %' bold black ink (cream in dark) with space; Unity '46%' blue (light) / cream dark, coloured not ink;all looks · controls0-026 knob · matches (white disc with grey rim, dark disc in dark)
Como: compared: the same instances (map rows controls0-024, controls0-022, controls0-025, controls0-026, controls0-023), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (14): const:Block, variant:Value, uss:ts-slider, uss:ts-slider--value-hidden, uss:ts-slider__end, uss:ts-slider__ends, uss:ts-slider__head, uss:ts-slider__knob, uss:ts-slider__label, uss:ts-slider__pin, uss:ts-slider__pin-words, uss:ts-slider__track, uss:ts-slider__track-volume, uss:ts-slider__value

## type:TsSpinner · TsSpinner
![mockup](review/dev/TsSpinner_mock.png)

![unity](crops/sheets/type_TsSpinner_unity.png)

Verdict: 🔴 decisão: TsSpinner has 0 app clients; only TsField's loading state holds one

| Opção | O que muda | Recomendação |
|---|---|---|
| A apagar, com o estado loading do TsField | removes TsSpinner, its USS and TsField State loading | Recomendado: no client, no mockup, plan A.2 lists it unused |
| B manter | keeps it as TsField's one loader | Não recomendado: keeps a part nobody draws |
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (4): const:Block, const:TurnClass, uss:ts-spinner, uss:ts-spinner--turn

## type:TsStatusDot · TsStatusDot
![mockup](review/dev/TsStatusDot_mock.png)

![unity](review/dev/TsStatusDot_unity.png)

Verdict: ≠ corrigir
Diferenças: Premium light · bars2-017 (halo.sel) · mock shows navy disc with white rim and soft drop shadow · Unity shows flat navy disc, no rim; Premium dark · bars2-017 · mock beige disc with white rim · Unity beige disc with large glow halo and black crescent shadow; Playful dark · bars2-017 · mock light-blue disc with white rim · Unity flat disc, no rim; all looks · bars2-018 (empty dot) · mock thick ring: dark brown (light), beige on near-black fill (dark), navy-ish (Playful), pale lilac on navy (Playful dark) · Unity ring thinner and greyer, fill greyer (dark fill grey-brown not near-black); chat0-010 green dot matches
Como: compared: the same instances (map rows bars2-017, bars2-018, chat0-010), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (42): const:Block, const:BeatClass, const:BeatToken, const:Kinds, const:Statuses, const:Sizes, const:Families, const:NoticeTones, variant:Kind, variant:Tone, variant:Size, variant:Status, uss:ts-status-dot, uss:ts-status-dot--beat, uss:ts-status-dot--chosen, uss:ts-status-dot--corner, uss:ts-status-dot--error, uss:ts-status-dot--event, uss:ts-status-dot--family, uss:ts-status-dot--gone, uss:ts-status-dot--limited, uss:ts-status-dot--look, uss:ts-status-dot--moment, uss:ts-status-dot--off, uss:ts-status-dot--ok, uss:ts-status-dot--on, uss:ts-status-dot--record, uss:ts-status-dot--s, uss:ts-status-dot--status, uss:ts-status-dot--stop, uss:ts-status-dot--tone-community, uss:ts-status-dot--tone-guides, uss:ts-status-dot--tone-info, uss:ts-status-dot--tone-media, uss:ts-status-dot--tone-ok, uss:ts-status-dot--tone-play, uss:ts-status-dot--tone-stories, uss:ts-status-dot--tone-visit, uss:ts-status-dot--tone-warn, uss:ts-status-dot--wall, uss:ts-status-dot__half, uss:ts-status-dot__mark

## type:TsStatusRow · TsStatusRow
![mockup](review/dev/TsStatusRow_mock.png)

![unity](review/dev/TsStatusRow_unity.png)

Verdict: ✓ igual
Diferenças: controls0-039/040 (my re-check): eyebrow «AR STATUS» / Playful «AR status» and «The wall is found» match in the 4 looks; the crops cut the second line the same way on both sides.
Como: compared: the same instances (map rows controls0-040, controls0-039), mockup row over Unity row, 4 looks
Inclui (9): const:Block, part:Disc, part:Eyebrow, part:Title, part:Close, uss:ts-statusrow, uss:ts-statusrow__eyebrow, uss:ts-statusrow__title, uss:ts-statusrow__words

## type:TsSurface · TsSurface
![mockup](review/dev/TsSurface_mock.png)

![unity](review/dev/TsSurface_unity.png)

Verdict: 🔴 decisão: surface kind «ink»: 0 clients (only its demo cell), no mockup draws it
Diferenças: Map rows bars2-000, media0/1-035, media1-045 (reviewer): Playful hand line heavier than the mock's; Premium dark sub-row well darker than the mock's lifted grey with light rim.

| Opção | O que muda | Recomendação |
|---|---|---|
| A apagar o kind ink | removes ts-surface--ink and its demo cell | Recomendado: no client, no mockup |
| B manter | keeps a dark face for pictures | Não recomendado: pictures already use TsIconButton over-media and TsBadge glass |
Nota: AT-261 added the three kinds the bars need: bar (--ts-glass-bar), sheet (--ts-glass-sheet), stack (--ts-glass-stack), worn by TsTopBar capsule/pinned, SubRowView's row, the recorder plates.
Como: compared: the same instances (map rows bars2-027, bars2-000, media0-035, bars2-015, bars2-028, bars2-016), mockup row over Unity row, 4 looks
Inclui (31): const:Block, const:Kinds, const:Sizes, const:HandClass, const:OpenTopClass, const:OverContentClass, const:OverWorldClass, const:StripClass, const:StripTopClass, const:RuleClass, uss:ts-over-content, uss:ts-over-world, uss:ts-surface, uss:ts-surface--bar, uss:ts-surface--card, uss:ts-surface--glass, uss:ts-surface--hand, uss:ts-surface--ink, uss:ts-surface--nested, uss:ts-surface--off, uss:ts-surface--open-top, uss:ts-surface--sheet, uss:ts-surface--size-l, uss:ts-surface--size-s, uss:ts-surface--solid, uss:ts-surface--stack, uss:ts-surface--stage, uss:ts-surface--strip, uss:ts-surface--strip-top, uss:ts-surface--well, uss:ts-surface__rule

## type:TsSwitch · TsSwitch
![mockup](review/dev/TsSwitch_mock.png)

![unity](review/dev/TsSwitch_unity.png)

Verdict: ≠ corrigir
Diferenças: all looks · controls0-014/015/016 switch-on · mock shows pill track with outer grey rim/well, inner dark inset shadow, knob inside; Unity shows an ellipse (not pill) blue/cream/light-blue track with no outer rim/well and no inner dark well;dark looks · knob · Unity knob has dithered/jagged ring edge, mock smooth grey rim; pl dark mock knob navy with soft light rim, Unity knob navy with jagged white edge;prem dark/pl dark · track · mock has black well around cream/light-blue track, Unity has none
Como: compared: the same instances (map rows controls0-014, controls0-015, controls0-016), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (4): const:Block, uss:ts-switch, uss:ts-switch__knob, uss:ts-switch__track-volume

## type:TsText · TsText
![mockup](review/dev/TsText_mock.png)

![unity](review/dev/TsText_unity.png)

Verdict: 🔴 decisão: type roles «ornament» and «stat»: 0 client uses, no mockup draws them
Diferenças: Map rows cards0-004/006/019/023/029 (reviewer): Playful eyebrows on the Cards page carry a thick hand underline the mock does not draw.

| Opção | O que muda | Recomendação |
|---|---|---|
| A apagar os dois papéis e os seus tokens de tamanho | smaller type table | Recomendado: no client, no mockup |
| B manter até a tabela do Editor deixar «stat» | keeps two unused roles | Não recomendado |
Como: compared: the same instances (map rows cards0-005, cards0-004, cards1-000, cards0-029, cards0-019, cards0-006, cards0-023, bars2-021), mockup row over Unity row, 4 looks
Inclui (51): const:Block, const:Roles, const:Weights, const:Aligns, const:Ons, const:CapsClass, const:FlushClass, const:LeadRuleClass, const:WallDotToken, const:GoldClass, variant:Words, variant:Role, variant:Weight, variant:Align, variant:On, const:RuleLengthToken, const:RuleWidthToken, const:RuleInkToken, variant:LeadRule, variant:WallDot, variant:text, uss:ts-type, uss:ts-type--align-center, uss:ts-type--align-end, uss:ts-type--align-start, uss:ts-type--body, uss:ts-type--caps, uss:ts-type--caption, uss:ts-type--chip, uss:ts-type--display, uss:ts-type--display-xl, uss:ts-type--ellipsis, uss:ts-type--eyebrow, uss:ts-type--flush, uss:ts-type--gold, uss:ts-type--heading, uss:ts-type--italic, uss:ts-type--key, uss:ts-type--label, uss:ts-type--lead, uss:ts-type--lead-rule, uss:ts-type--on-picture, uss:ts-type--on-scrim, uss:ts-type--open, uss:ts-type--ornament, uss:ts-type--small, uss:ts-type--stat, uss:ts-type--tab, uss:ts-type--title, uss:ts-type--weight-bold, uss:ts-type--weight-regular

## type:TsTextPanel · TsTextPanel
![mockup](review/dev/TsTextPanel_mock.png)

![unity](review/dev/TsTextPanel_unity.png)

Verdict: ≠ corrigir
Diferenças: Playful light+dark · item0-028 / item1-028 · mock shows a thin white hand-drawn panel rim / Unity shows a heavier, wavier rim;Premium · item0-028 · mock panel face is a lighter frosted glass / Unity face slightly more opaque (dark look a bit lighter);note · item1-028, item1-032, item1-033, item1-031 mock crops are broken (show the study page text/broken images, not the mock), so only the item0 rows were comparable; title, body and eyebrow type matched
Como: compared: the same instances (map rows item0-028, item1-028, item0-032, item1-032, item0-033, item1-033, item0-031, item1-031), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (12): const:Block, part:Grabber, part:Eyebrow, part:Title, part:Body, part:Chevron, uss:ts-textpanel, uss:ts-textpanel__body, uss:ts-textpanel__chevron, uss:ts-textpanel__eyebrow, uss:ts-textpanel__grabber, uss:ts-textpanel__title

## type:TsTiles · TsTiles
![mockup](review/dev/TsTiles_mock.png)

![unity](crops/sheets/type_TsTiles_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (13): const:Block, const:TileClass, const:LowClass, const:DelayTokens, uss:ts-tiles, uss:ts-tiles__corner, uss:ts-tiles__corner--a, uss:ts-tiles__corner--b, uss:ts-tiles__dot, uss:ts-tiles__tile, uss:ts-tiles__tile--even, uss:ts-tiles__tile--low, uss:ts-tiles__tile--odd

## type:TsTimeline · TsTimeline
![mockup](review/dev/TsTimeline_mock.png)

![unity](crops/sheets/type_TsTimeline_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (52): const:Block, const:Lanes, const:Events, const:Periods, const:Vertical, const:Horizontal, const:Looks, const:Directions, variant:Lane.Period, variant:Lane.Grid, variant:Lane.IsNow, variant:Event.Dot, variant:Event.IsNow, variant:Look, variant:Direction, variant:ReduceMotion, part:Rail, part:Lead, part:Track, part:NowLine, variant:TopRoom, part:NowTag, uss:ts-timeline, uss:ts-timeline--horizontal, uss:ts-timeline--lanes, uss:ts-timeline--periods, uss:ts-timeline__card, uss:ts-timeline__content, uss:ts-timeline__date, uss:ts-timeline__dot, uss:ts-timeline__event, uss:ts-timeline__event-body, uss:ts-timeline__event-marker, uss:ts-timeline__event-rail, uss:ts-timeline__head, uss:ts-timeline__label, uss:ts-timeline__lane, uss:ts-timeline__lane--first, uss:ts-timeline__lane--now, uss:ts-timeline__lane-marker, uss:ts-timeline__lead, uss:ts-timeline__name, uss:ts-timeline__now, uss:ts-timeline__now--off, uss:ts-timeline__now-dash, uss:ts-timeline__now-tag, uss:ts-timeline__period, uss:ts-timeline__period--first, uss:ts-timeline__rail, uss:ts-timeline__ring, uss:ts-timeline__title, uss:ts-timeline__track-content

## type:TsTopBar · TsTopBar
![mockup](review/dev/TsTopBar_mock.png)

![unity](review/dev/TsTopBar_unity.png)

Verdict: ≠ corrigir
Diferenças: controls0-003, media0/1-003 (my re-check): Premium title «The Ribeira Palace» / «Settings» drawn a lighter weight in Unity than the mock's semibold serif; Playful matches. The capsule and pinned ground are TsSurface bar/sheet since AT-261 (not on these title rows).
Como: compared: the same instances (map rows controls0-003, media0-003, media1-003, item0-003, item1-003, item0-004, item1-004), mockup row over Unity row, 4 looks
Inclui (50): const:RootClass, const:Row, const:Large, const:InPanel, const:Pinned, const:Forms, const:PinnedInClass, const:LineClass, const:HandLineClass, const:BandInClass, part:Close, part:Where, part:Back, part:Down, part:BackChevron, part:DownChevron, part:Head, part:Title, part:Bar, part:LeadPart, part:Band, variant:Surface, const:OverMediaClass, const:CapsuleClass, const:HeadPathOnlyClass, const:TitleOutClass, variant:OverMedia, variant:Form, variant:Subtitle, variant:TitleIn, uss:ts-topbar, uss:ts-topbar--capsule, uss:ts-topbar--in-panel, uss:ts-topbar--large, uss:ts-topbar--pinned, uss:ts-topbar--pinned-in, uss:ts-topbar__band-in, uss:ts-topbar__button, uss:ts-topbar__head, uss:ts-topbar__head--path-only, uss:ts-topbar__large, uss:ts-topbar__lead, uss:ts-topbar__line, uss:ts-topbar__line-hand, uss:ts-topbar__row, uss:ts-topbar__subtitle, uss:ts-topbar__title, uss:ts-topbar__title--out, uss:ts-topbar__trail, uss:ts-topbar__where

## type:TsTransport · TsTransport
![mockup](review/dev/TsTransport_mock.png)

![unity](crops/sheets/type_TsTransport_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (5): const:Block, const:Keys, const:Sizes, uss:ts-transport, uss:ts-transport__key--main

## type:TsVeil · TsVeil
![mockup](review/dev/TsVeil_mock.png)

![unity](crops/sheets/type_TsVeil_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (5): const:Block, const:Forms, variant:Form, uss:ts-veil, uss:ts-veil--scrim

## type:TsVoiceRecorder · TsVoiceRecorder
![mockup](review/dev/TsVoiceRecorder_mock.png)

![unity](crops/sheets/type_TsVoiceRecorder_unity.png)

Verdict: sem maquete
Nota: Checked against v11_chat and v11_cta: neither final screen draws the recorder; no mock part maps to it. AT-261: plate, pill and lock = TsSurface stack; the voice glow = TsHalo whose strength follows the voice.
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (25): const:Block, variant:Clock, part:Avatar, variant:Saving, variant:GlowLevel, uss:ts-vrec, uss:ts-vrec--paused, uss:ts-vrec--previewing, uss:ts-vrec__dot, uss:ts-vrec__head, uss:ts-vrec__held, uss:ts-vrec__hint, uss:ts-vrec__lock, uss:ts-vrec__pill, uss:ts-vrec__pill--cancel, uss:ts-vrec__pill-icon, uss:ts-vrec__pill-words, uss:ts-vrec__plate, uss:ts-vrec__plate-foot, uss:ts-vrec__plate-top, uss:ts-vrec__play, uss:ts-vrec__time, uss:ts-vrec__title, uss:ts-vrec__veil, uss:ts-vrec__wave

## type:TsVoiceWave · TsVoiceWave
![mockup](review/dev/TsVoiceWave_mock.png)

![unity](crops/sheets/type_TsVoiceWave_unity.png)

Verdict: sem maquete
Como: no mockup instance: judged on the code (clients), the demo page and the plan
Inclui (6): const:Block, variant:Clock, variant:Speaking, variant:ReduceMotion, variant:Levels, variant:Played

## type:TsVolume · TsVolume
![mockup](review/dev/TsVolume_mock.png)

![unity](review/dev/TsVolume_unity.png)

Verdict: ≠ corrigir
Diferenças: most rows (media0-008, media0-009, media0-019, media0-022) · Unity crop shows the whole panel / different region than the mock part (eyebrow MEDIA, sub key All, 3D); not comparable, mapping mismatch;all looks · media0-010 lvP · mock timeline knob at 1755 has a gold ring, Unity knob solid blue (light) / cream (dark) with no gold ring;pl · bars2-000 · mock track ends are small rings with thin line, Unity end discs larger and track thicker (sizes aside, track well looks heavier); knob blue/cream matches;pl light/dark · outer panel ink outline in Unity thicker than mock
Como: compared: the same instances (map rows media0-008, media0-010, bars2-027, bars2-000, media0-009, bars2-028), mockup row over Unity row, 4 looks — Sonnet reviewer briefed with the map
Inclui (3): const:Block, const:Chosen, uss:ts-volume

## tokgroup:faces · Faces: glass, panel, sheet, stack, nested, well, surface, card, scrim, veil
![mockup](review/dev/tok_faces_mock.png)

![unity](review/dev/tok_faces_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: =d 9, =s 12, equal 121, no-mock 4, retired 26 · retired = token retired by AT-261 (one token per role) · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (14): --ts-app-*, --ts-bg-*, --ts-card-*, --ts-clear-*, --ts-glass-*, --ts-nested-*, --ts-panel-*, --ts-result-*, --ts-scrim-*, --ts-sheet-*, --ts-surface-*, --ts-tint-*, --ts-veil-*, --ts-well-*

## tokgroup:accent · Accent and role colours
![mockup](review/dev/tok_accent_mock.png)

![unity](review/dev/tok_accent_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: =d 3, equal 105, no-mock 12 · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (12): --ts-accent-*, --ts-action-*, --ts-correct-*, --ts-cta-*, --ts-danger-*, --ts-gold-*, --ts-positive-*, --ts-role-*, --ts-system-*, --ts-tonal-*, --ts-warning-*, --ts-wrong-*

## tokgroup:ink · Ink and text colours
![mockup](review/dev/tok_ink_mock.png)

![unity](review/dev/tok_ink_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: equal 56, no-mock 4 · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (8): --ts-display-*, --ts-eyebrow-*, --ts-highlight-*, --ts-ink-*, --ts-label-*, --ts-link-*, --ts-on-*, --ts-text-*

## tokgroup:read · Read-along
![mockup](review/dev/tok_read_mock.png)

![unity](review/dev/tok_read_unity.png)

Verdict: ≠ corrigir
Diferenças: --ts-read-head/-tail have no mock TK value in parity_after.tsv. The mock's .58/.44 were stored as Unity alpha, which blends in linear and reads paler; AT-261 set light .735/.60 (seen-equal). Dark .24/.18 kept for the 4.5:1 word contrast (LY2-07).
Nota: Remaining ≠ is the demo instance (type:TsReadAlong).
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (2): --ts-read-*, --ts-readalong-*

## tokgroup:type · Type: fonts, families, sizes, formats
![mockup](review/dev/tok_type_mock.png)

![unity](review/dev/tok_type_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: equal 100, no-mock 8, size 4 · size = AT-260 decided: sizes are not targets · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (4): --ts-family-*, --ts-fmt-*, --ts-font-*, --ts-size-*

## tokgroup:space · Space, radius, pill, rows, sections
![mockup](review/dev/tok_space_mock.png)

![unity](review/dev/tok_space_unity.png)

Verdict: sem maquete
Diferenças: parity_after.tsv: no-mock 12 · no-mock = token without a mock TK value (judged on the type sections)
Como: no mock value for these tokens
Inclui (9): --ts-block-*, --ts-head-*, --ts-pill-*, --ts-radius-*, --ts-row-*, --ts-section-*, --ts-space-*, --ts-top-*, --ts-touch-*

## tokgroup:motion · Motion: durations, easing, springs, stagger
![mockup](review/dev/tok_motion_mock.png)

![unity](review/dev/tok_motion_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: equal 84
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (10): --ts-duration-*, --ts-ease-*, --ts-fade-*, --ts-gone-*, --ts-press-*, --ts-scrub-*, --ts-spring-*, --ts-stagger-*, --ts-tap-*, --ts-wow-*

## tokgroup:volume · Volume and relief: elevation, shadow, depth, lip, rim
![mockup](review/dev/tok_volume_mock.png)

![unity](review/dev/tok_volume_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: =d 1, equal 63
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (5): --ts-depth-*, --ts-elevation-*, --ts-lip-*, --ts-rim-*, --ts-shadow-*

## tokgroup:glint · Glints, shine, glow, halo, light
![mockup](review/dev/tok_glint_mock.png)

![unity](review/dev/tok_glint_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: =d 48, equal 104, no-mock 49 · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (10): --ts-aurora-*, --ts-glint-*, --ts-glow-*, --ts-halo-*, --ts-light-*, --ts-live-*, --ts-shine-*, uss:ts-celebrate, uss:ts-celebrate__chip, uss:ts-celebrate__stamp

## tokgroup:hand · Playful hand line: hand, outline, wobble, line, hair, tilt
![mockup](review/dev/tok_hand_mock.png)

![unity](review/dev/tok_hand_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: =d 1, equal 70, no-mock 4 · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (6): --ts-hair-*, --ts-hand-*, --ts-line-*, --ts-outline-*, --ts-tilt-*, --ts-wobble-*

## tokgroup:bars · Bars: bar, navbar, topbar, panelbar, itembar, tab, statusrow, chrome
![mockup](review/dev/tok_bars_mock.png)

![unity](review/dev/tok_bars_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: =d 3, equal 131, no-mock 12, retired 24, size 8 · size = AT-260 decided: sizes are not targets · retired = token retired by AT-261 (one token per role) · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (9): --ts-bar-*, --ts-chrome-*, --ts-commands-*, --ts-itembar-*, --ts-navbar-*, --ts-panelbar-*, --ts-statusrow-*, --ts-tab-*, --ts-topbar-*

## tokgroup:subrow · Sub-row, periods, era keys, timeline
![mockup](review/dev/tok_subrow_mock.png)

![unity](review/dev/tok_subrow_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: =d 1, =s 1, equal 142, no-mock 64 · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (4): --ts-era-*, --ts-period-*, --ts-subrow-*, --ts-timeline-*

## tokgroup:buttons · Buttons and chips
![mockup](review/dev/tok_buttons_mock.png)

![unity](review/dev/tok_buttons_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: =d 11, =s 1, equal 40, no-mock 24, retired 6, size 12 · size = AT-260 decided: sizes are not targets · retired = token retired by AT-261 (one token per role) · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (8): --ts-button-*, --ts-chevron-*, --ts-chip-*, --ts-choice-*, --ts-chosen-*, --ts-focus-*, --ts-state-*, --ts-tag-*

## tokgroup:controls · Controls: switch, slider, segmented, track, field, handle
![mockup](review/dev/tok_controls_mock.png)

![unity](review/dev/tok_controls_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: equal 28, no-mock 48 · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (9): --ts-control-*, --ts-field-*, --ts-grabber-*, --ts-handle-*, --ts-seg-*, --ts-segment-*, --ts-slider-*, --ts-switch-*, --ts-track-*

## tokgroup:guide · Guide and talk: avatar, bubble, wave, recorder, comet
![mockup](review/dev/tok_guide_mock.png)

![unity](review/dev/tok_guide_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: equal 56
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (7): --ts-avatar-*, --ts-bubble-*, --ts-comet-*, --ts-guide-*, --ts-recorder-*, --ts-talk-*, --ts-wave-*

## tokgroup:wall · Wall, world, on-tap balloons, tape
![mockup](review/dev/tok_wall_mock.png)

![unity](review/dev/tok_wall_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: =d 1, equal 303, no-mock 16, retired 8 · retired = token retired by AT-261 (one token per role) · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (24): --ts-arch-*, --ts-balloon-*, --ts-best-*, --ts-contact-*, --ts-edge-*, --ts-fullballoon-*, --ts-hills-*, --ts-locate-*, --ts-map-*, --ts-mat-*, --ts-minimap-*, --ts-ontap-*, --ts-path-*, --ts-point-*, --ts-tape-*, --ts-wall-*, --ts-world-*, uss:ts-edge-indicator, uss:ts-edge-indicator__name, uss:ts-edge-indicator__paint, uss:ts-edge-indicator__photo, uss:ts-edge-indicator__photo-clip, uss:ts-edge-indicator__ring, uss:ts-edge-indicator__small

## tokgroup:media · Media: picture, video, thumb, tile, compare, show frame
![mockup](review/dev/tok_media_mock.png)

![unity](review/dev/tok_media_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: =d 1, equal 53, no-mock 4 · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (11): --ts-audio-*, --ts-compare-*, --ts-frame-*, --ts-illustration-*, --ts-media-*, --ts-picture-*, --ts-show-*, --ts-thumb-*, --ts-tile-*, --ts-time-*, --ts-video-*

## tokgroup:messages · Messages: progress, dots, status, notice
![mockup](review/dev/tok_messages_mock.png)

![unity](review/dev/tok_messages_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: equal 8, no-mock 40 · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (5): --ts-dot-*, --ts-notice-*, --ts-notify-*, --ts-progress-*, --ts-status-*

## tokgroup:surfaces2 · Backdrop, hero, entry, dock, drawer, open, lean, alpha
![mockup](review/dev/tok_surfaces2_mock.png)

![unity](review/dev/tok_surfaces2_unity.png)

Verdict: ✓ igual
Diferenças: parity_after.tsv: equal 184, no-mock 8 · no-mock = token without a mock TK value (judged on the type sections)
Como: compared by value: every token against the mock's TK tables in the 4 looks (parity_after.tsv; =s seen-equal alpha, =d decided ahead with its AT)
Inclui (16): --ts-alpha-*, --ts-backdrop-*, --ts-demo-*, --ts-dock-*, --ts-drawer-*, --ts-entry-*, --ts-hero-*, --ts-icon-*, --ts-lean-*, --ts-open-*, --ts-scroll-*, --ts-textpanel-*, uss:ts-pageview, uss:ts-pageview--sheet, uss:ts-pageview__page, uss:ts-pageview__row

## tokgroup:palette · The palette (--ts-pal-*)
![mockup](review/dev/tok_palette_mock.png)

![unity](review/dev/tok_palette_unity.png)

Verdict: sem maquete
Diferenças: no token of the group is in parity_after.tsv (colour/face families only)
Como: no mock value for these tokens
Inclui (1): --ts-pal-*

## looks:switches · Look switches: style, mode, format, motif, buttons classes
![mockup](map_sheets/pair_cards_0.png)

![unity](map_sheets/pair_controls_0.png)

Verdict: ≠ corrigir
Diferenças: The switches set the 4 looks; the look-wide ≠ found across the type sections: Playful hand line heavier or doubled than the mock's thin single line (TsChoice, TsSegmented, TsTextPanel, TsRoughFrame, TsText, TsSurface); Premium dark faces a little lighter or darker than the mock in places (TsIcon, SubRowView well).
Nota: Owner of the hand-line weight: the hand tokens (tokgroup:hand) and TsRoughFrame, never the domain page.
Como: every map row is printed in the 4 looks these switches set; the pair sheets show mockup phone over Unity page
Inclui (17): uss:ts-(state), uss:ts-app, uss:ts-buttons-bold, uss:ts-buttons-soft, uss:ts-fmt-phone-l, uss:ts-fmt-tablet-l, uss:ts-fmt-tablet-p, uss:ts-glass-vol, uss:ts-mat-balloon, uss:ts-mat-frame, uss:ts-mode-dark, uss:ts-motif-arch, uss:ts-motif-cartouche, uss:ts-motif-scallop, uss:ts-style-balloons, uss:ts-style-glass, uss:ts-touch-tape

## pages:demo · The App tab's demo pages
![mockup](map_sheets/pair_media_0.png)

![unity](map_sheets/pair_item_0.png)

Verdict: ≠ corrigir
Diferenças: 14 V-pages hold the mapped Unity instances (DemoV11Card/Chat/Cta, DemoV12Item, Alerts, Controls, Cards, CardBar, HomeBar, SubRow, Media1, Media2, OnTap, Parts); the other 34 are kit catalogue pages without a mockup. Not built on the V-pages: DemoV12Parts (7 parts), the place tag on DemoV11Chat, the download list and bar on DemoV12Cards (cards1-011..014), the open balloon on DemoV12OnTap. Demo content that differs from the mock (not a kit ≠): avatar art, the chat thread (visitor bubble, read-along not started), the extra mic disc on the alerts search bar.
Nota: The build of the missing parts is the 🔴 in type:TsBadge and type:FullBalloonView.
Como: pair sheets (map_sheets/pair_*.png): each mock phone over its Unity page
Inclui (48): page:Kit, page:Start, page:Hello, page:Choose, page:Consent, page:Controls, page:Lists, page:Talk, page:Overlays, page:Media, page:Downloads, page:Guardian, page:Assent, page:Camera, page:CameraOff, page:Effects, page:Nav, page:Fields, page:States, page:Avatar, page:Recorder, page:Read, page:PageBars, page:PageMarks, page:MediaControls, page:Sheet, page:Timeline, page:Explore, page:TplSheet, page:TplFull, page:TplList, page:TplForm, page:TplAr, page:Marks, page:DemoV11Card, page:DemoV11Chat, page:DemoV11Cta, page:DemoV12Item, page:DemoV12Alerts, page:DemoV12Controls, page:DemoV12Cards, page:DemoV12CardBar, page:DemoV12HomeBar, page:DemoV12SubRow, page:DemoV12Media1, page:DemoV12Media2, page:DemoV12OnTap, page:DemoV12Parts

