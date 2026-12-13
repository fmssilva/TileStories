# U-MD14 · Help the first time: the «Page help» group and steps per page template · S · engine + skin · gated on M5 `GuidanceCatalog`
Shared rules + names: `_README.md` §1-§5. **Gate: M5 `GuidanceCatalog` built** (absent today: nada encontrado `class GuidanceCatalog|GuidanceScheduler|PageHelp` under `Framework/**`). Depends on U-MD3 (page templates), U-MD2 (`TsCountdownPill`), the blocks that own each hidden feature (U-MD4, U-MD6, U-MD7, U-MD10, U-MD11).

## Goal
- **Not a new domain** (MD-240): a group **«Page help»** in the Guidance catalogue (7.4, kind App), one item per hidden feature; each page template declares its steps (target, hand gesture, balloon, Azu's line); each page's Editor has a block «Help for the visitor» = a view of the same items (the Card Controls › Hints pattern).
- **When:** first opening of the page, after 1.5 s still, 1× per visit and 2× ever, never over a sentence, follows the Tips level (All · Essentials · Off).
- **Steps:** the hand glides and taps (`TsDemoHand`), the target reacts (e.g. the filter panel opens), balloon + Azu's voice, the countdown pill «Closes in 5 s» (`TsCountdownPill`), back to rest.
- **Initial list** (MD-242): Media filter · grid pinch · drag then & now · turn the 3D · Turn with the phone (360) · See through · the sheet's grip · Read along · the picture link · Screen ‖ Wall switch.

**Done =**
- **Strip:** the Media tab's help (4 frames as `m14_help_1..4`): hand to the filter, tap + panel, balloon + voice, pill; it does not come again this visit; Tips Off = never.
- **Fixtures** green in the copied XML.

## Decisions (verbatim, ticked)
- [x] MD-240 · Ajuda da 1.ª vez: NÃO é um domínio novo: é um grupo do Guidance (7.4, kind App) «Page help», com um item por funcionalidade escondida; cada modelo de página declara os seus passos (alvo, gesto da mão, balão, frase do Azu); no Editor de cada página um bloco «Help for the visitor» = vista dos mesmos itens (o padrão de Card Controls › Hints, `card/hints.js`); quando: na 1.ª abertura da página, depois de 1,5 s parado, 1× por visita e 2× para sempre, nunca sobre uma frase, nível de Tips (All · Essentials · Off); passos: a mão desliza e toca (`TsDemoHand`, existe) → o painel abre → balão + voz do Azu → pílula «Closes in 5…1 · Keep open» · Editor 7.4 › The groups and their items › Page help (+ «The coach mark», que estava «later») · 1.2.8 › cada modelo › Help for the visitor (vista) · código Lab `guidance/` (catalog, scheduler `gdPick`, present) · Unity `UnpromptedRegistry` + `TsDemoHand`/`DemoHandRule` + `GuideShowDirector` (existem) + `GuidanceCatalog`/`GuidanceScheduler` (M5, planeados) · dados `guide.json › guidance.items[page_help.*]`, visitante `gdVisitor` · rec. · MD14 (comentário e)
- [x] MD-242 · Ajuda da 1.ª vez em funcionalidades escondidas (lista inicial): filtro da Media, pinça da grelha (MD-133), arrastar o então e agora, rodar o 3D, Turn with the phone do 360, See through, a pega da folha, Read along, o link com miniatura, o interruptor Screen ‖ Wall · rec. · MD14 (comentário e)

### ID checklist
- **Applied here:** MD-240 (group, steps per template, Editor view, timing, Tips level, hand + balloon + voice + pill); MD-242 (the 10 items, each step list next to its block's target).
- **N/A:** none.

## What exists today (reuse, never a second one)
- **Who speaks when:** `Services/Runtime/Rules/Unprompted/UnpromptedRule.cs` (480 lines: pure scheduler: one at a time, cooldowns, never over a sentence) + `UnpromptedRegistry` (sources register); `AppShell` `AppUnprompted` (the composition root; `Host.May`). Tests: `ServicesUnpromptedTests`, `AppUnpromptedTests`, `UnpromptedRowsTests`.
- **The hand:** `Services/Runtime/Ui/Components/Show/TsDemoHand.cs` + `DemoHandRule` (glide 0.62 s, press 0.12 s, ring). Tests: `DemoHandRuleTests`.
- **Showing a path:** `Guide/Runtime/Show/GuideShowDirector.cs` (327 lines: plays a `show` path with the hand through `ShowTargetRegistry` Reach steps; `TsShowFrame` at the end). Tests: `GuideShowRuleTests`, `GuideShowSceneTests`.
- **Voice:** `GuideVoiceService` (Notice lines, «speaking now»).
- **Missing (M5):** `GuidanceCatalog` (Overall → Kind → Group → Item), `GuidanceScheduler` over it, visitor memory per item, the Tips level as a catalogue rule. The Lab has them (`guidance/catalog.js`, `gdPick`, `card/hints.js`).

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named».
- **Doc final:** table row «Ajuda da 1.ª vez + pílula de contagem» `m14_help_2` (MD-240, 241, 242); Editor tree «7.4 The mascot speaks up + Page help»; data rows `guide.json › guidance.items[page_help.*]`, `gdVisitor.page_help.*`.
- **R11** («R11 · 6 · Ajuda da 1.ª vez · Versão recomendada»): `m14_help_1`, `m14_help_2`, `m14_help_3`, `m14_help_4`; options B (own Help domain) / C (per page rules) rejected.

## Lab source to port
- `guidance/catalog.js` (+ Page help group), `card/hints.js` (the Editor view pattern), `guide/demo-hand.js` (already in `TsDemoHand`).

## Unity today
- **Exists, reuse:** the list above.
- **New** (after M5):
  - `Guide/Runtime/Guidance/PageHelpItems.cs`: the 10 items as catalogue records (`page_help.media_filter`, `…grid_pinch`, `…then_now_drag`, `…model_turn`, `…pano_gyro`, `…see_through`, `…sheet_grip`, `…read_along`, `…picture_link`, `…screen_wall`), each `{template, target address, gesture, balloon key, voice key, shows}`.
  - `Services/Runtime/Ui/Page/PageHelpSteps.cs` (pure, in U-MD3's PageView family): a page template declares its steps; `PageView` raises «first open + 1.5 s still» to the scheduler.
  - `Guide/Runtime/Guidance/PageHelpRunner.cs`: plays one item: `GuideShowDirector` path + balloon + voice + `TsCountdownPill` 5 s.
- **If M5 is not before the pilot:** see question 1 (report).

## Data
- **F:** `page_help {once_visit 1, ever 2, idle_s 1.5}`; pill 5 s.
- **A:** `guide.json › guidance.items[page_help.*] {target, gesture, words, voice, shows}` (7.4).
- **V (profile):** `gdVisitor.page_help.<item> {seen_visit, seen_ever}`.

## Editor
- **7.4 The mascot speaks up › Page help:** one row per item (On · how often · words · voice).
- **1.2.8 Page templates › each › Help for the visitor:** view of the template's items (links to 7.4; the Card Controls › Hints pattern; no second copy).
- **8.2 Terms:** the balloons; the Azu lines (rendered per the voice rule).
- **Index change:** `guide.the-mascot-speaks-up.page-help`, `app.design-system.page-templates.*.help-for-the-visitor`; counts + EDITOR_INDEX.md.

## Steps
1. After M5: catalogue items + `PageHelpSteps` + tests.
2. `PageHelpRunner` on the director, voice and pill.
3. The 10 items, each with its block's target address.
4. Visual walk, then tests.

## Visual walk
1. First Media tab open, 1.5 s still: hand to the filter, tap (ring), the panel opens, balloon + Azu line, «Closes in 5 s». [strip ×4]
2. Reopen this visit: nothing. Third visit: nothing (2× ever). [yes/no]
3. The Azu speaking: help waits. Tips Off: never; Essentials: only items marked essential. [yes/no ×2]
4. One print per remaining item's first step. [9 prints]

## Tests (feature tier)
- **EditMode, new:** `PageHelpStepsTests`, `PageHelpItemsTests` (every item's target resolves in `ShowTargetRegistry`).
- **EditMode, kept green:** `ServicesUnpromptedTests`, `AppUnpromptedTests`, `UnpromptedRowsTests`, `DemoHandRuleTests`, `GuideShowRuleTests`, the M5 catalogue's tests.
- **PlayMode, new:** `PageHelpSceneTests` (the Media filter help end to end; the once rule).
- **PlayMode, kept green:** `GuideShowSceneTests`.
- **Planted break, seen red once:** help shown over a sentence → `PageHelpSceneTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.PageHelpStepsTests","TileStories.Editor.Tests.PageHelpItemsTests","TileStories.Editor.Tests.ServicesUnpromptedTests","TileStories.Editor.Tests.AppUnpromptedTests","TileStories.Editor.Tests.UnpromptedRowsTests","TileStories.Editor.Tests.DemoHandRuleTests","TileStories.Editor.Tests.GuideShowRuleTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.PageHelpSceneTests","TileStories.Tests.GuideShowSceneTests"]`

## Risks / traps
- Never a second scheduler: Page help goes through the catalogue + `UnpromptedRule` (one at a time).
- Targets are addresses (`b:`, `m:`, `w:`, page parts): a renamed element breaks the help → `PageHelpItemsTests` resolves them all.

## Out of scope
- M5 itself (the catalogue, the Tips level, visitor memory). The coach mark design (7.4's, Guide).

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-MD14/` + XML.

## LY-MD notes
- The balloon and the pill on the dock and over the camera; light and dark.

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- No new line here; MD-242's hidden features list gains «New look…» only if U-MD9 asks (author-side, not visitor help).

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-21. Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).
