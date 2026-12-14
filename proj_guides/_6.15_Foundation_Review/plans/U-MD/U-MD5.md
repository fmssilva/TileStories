# U-MD5 · Timeline: one App tab element for Media, the Stories block and By date; it moves the wall's clock · M · engine now · skin after LY-MD
Shared rules + names: `_README.md` §1-§5. Gate: engine open; skin = LY-MD validated (the doc final has only the R1 print: «Timeline: só o print da R1 (look antigo) → print na ronda de looks», doc final g). Depends on U-MD4 (the Grid ‖ Timeline toggle, `GalleryFilterRule.HasTimeline`, the filter state) and WallTime (built).

## Goal
- **One Timeline element** (App tab 1.2.3 Elements › Timeline, MD-06) used by three clients: the Media gallery's Timeline view, the card's Stories timeline block (`TimelineBlockView` becomes a client) and By date.
- Lanes = the wall's Years axis stops; each record sits at the year it depicts (`depicts`).
- Only the lane on the «now» line opens its media; the others are one line «year · name · N» so the wall shows between them (MD-21).
- **Scrolling moves the wall's clock** (`TimeState`, `TimeMover.Visitor`); returning home = the period control of U-MD4 (the «In <year> ×» chip is gone, MD-168).
- The inner bar of a period stays simple (MD-318): a moment's second line is U-MD4's `SubRowView` inner line, not a zoom ruler.

**Done =**
- **Prints:** the gallery's Timeline at the wall's home (c. 1700) and scrolled to 1755 (the wall behind the glass changes); the Stories timeline block before/after becoming a client (identical except decided changes); By date if it exists in the build.
- **Fixtures** green in the copied XML.

## Decisions (verbatim, ticked)
- [x] MD-06 · Uma só Timeline (elemento da tab App) para o bloco Stories, a faixa By date e a Média; fonte = Depicts dos registos; faixas = eixo Years da parede · rec.
- [x] MD-07 · Rolar a Timeline move o relógio da parede (TimeState); chip «In <ano> ×» volta a casa · rec. · → em parte substituída por MD-168 (sai o chip «In <ano> ×»)
- [x] MD-21 · Timeline: só a faixa na linha do agora abre a sua média; as outras são uma linha «ano · nome · N», para a parede se ver entre elas · rec. · MD2
- [x] MD-318 · Barra interior dos períodos: simples agora (sem a régua de zoom do Tempo); a régua `TimeLoupe` entra quando o domínio Tempo a construir (afina MD-103) · rec. · U-MD packets (Q8, OK do Arquiteto) · U-MD5

### ID checklist
- **Applied here:** MD-06 (one element, three clients; lanes = the Years axis; source = `depicts`), MD-07 live part (scroll → `TimeState`), MD-21 (only the now lane opens), MD-318 (the inner bar stays simple; no zoom ruler here).
- **N/A: superseded part:** MD-07 «chip "In <ano> ×"» (→ MD-168).
- **Kept:** MD-05/19 (Timeline only with ≥ 3 dated records) is `GalleryFilterRule.HasTimeline` (U-MD4).

## Depends on (built)
- WallTime (`TileStories.WallTime`): `TimeState` (`SetTime(axisId, v, TimeMover)`, `Changed`, `ValueOf`, `Zoom`), `TimeEvents`, `WallTimeHost`, `TimeSweepRunner` (the one sweeper), `TimeAxisDefinition`, `TimeStop`, `TimeHighlight`, `DepictsRule` + `DepictsSource`, `GalleryOrderRule.ByDate/Years`, `TimeControlView` (the wall clock's control: track over stops, As painted = home).
- Card: `Card/Runtime/Blocks/Stories/TimelineBlockView.cs` (150 lines: dated events, vertical or horizontal track, Highlight Now; look by classes in `Stories.uss`).
- U-MD4: `MediaGalleryPage` (toggle), filter state.

## See first
Look source: «LY-MD prints when validated; until then the doc final + the round prints named».
- **Doc final:** b row «Timeline (vista da galeria)» `02_timeline` (R1, old look); c rows «Timeline (um elemento)»; g «Lacunas» (Timeline print in the looks round).
- **R1** («Visto2-3 · Timeline sobre a câmara: a parede segue o tempo»): `02_timeline` (c. 1700 · As painted), `03_timeline_1755` (scrolled; the wall at 1755 behind the glass).
- **R1** «Por peça · A · Secção + Timeline» (four dimensions: Editor 1.2.3 Elements › Timeline; code «lê galleryByDate, escreve setTime(…,"visitor")»).
- **R2** (MD2 r2): MD-21 (only the now lane opens).
- **R4** («R4 · 6 · Períodos»): `m7_p_rec`, `m7_p_inner` (the inner bar; MD-318 keeps it simple).
- **R11** («R11 · 4 · Todos os botões»): «Grid ‖ Timeline — o mesmo; a Timeline move o relógio da parede (MD-07)» in both places.

## Lab source to port
- The Lab has `galleryByDate` (ported as `GalleryOrderRule`) and the time control; the Media Timeline view was a mockup only (doc final j).

## Unity today
- **Exists, reuse:** `GalleryOrderRule.ByDate/Years` (lanes and order), `DepictsRule` (a record → its date), `TimeState.SetTime(..., TimeMover.Visitor)` (the clock), `TimeSweepRunner` (smooth moves; a drag stops it, as `TimeControlView` does), `TimeAxisDefinition` (Years axis stops).
- **Exists, change:** `TimelineBlockView` becomes a client of the new element: it hands its events (date, title, text) and its look (vertical · horizontal); its pool and classes move into the element; the Stories prints stay identical (before/after).
- **New** (nada encontrado: `class TsTimeline|TimelineView|TimelineRule|TimelineLaneRule` under `Framework/**`):
  - `Services/Runtime/Ui/Components/Timeline/TsTimeline.cs` (App tab element 1.2.3; Services.Ui: knows lanes and items, never WallTime): lanes (year label, name, count) · items per lane · a «now» line · `Scrolled(float laneIndex)` event · vertical / horizontal.
  - `Services/Runtime/Ui/Components/Timeline/TimelineLaneRule.cs` (pure): `(lanes, scrollY, nowLineY) → nowLane, open lane items, collapsed lanes as one line «year · name · N»` (MD-21).
  - `Media/Runtime/Page/MediaTimelineView.cs`: the gallery's Timeline (client): lanes from `GalleryOrderRule.Years` over the filtered list; `Scrolled` → `TimeState.SetTime(years, laneValue, Visitor)`; `TimeState.Changed` from elsewhere (time control, guide) → scroll to the lane (no feedback loop: the mover is checked).
  - By date: a client the same way when its domain builds it (named, not built here unless it exists in the build).

## Data
- **F:** lane line height, now-line position (the screen's upper third).
- **A/P:** none new. Lanes = the wall's `time.json` Years axis; records' `depicts` (U-MD1).
- **V:** the wall's time is `TimeState` (session, already); the gallery's last view (Grid ‖ Timeline) in `MediaState` (session).

## Editor
- **1.2.3 Elements › Timeline** (new row group, read only + ▶ demo): «One timeline for Media, the Stories block and By date; its lanes are the wall's Years (3.1.4)».
- **Index change:** `app.design-system.elements.timeline` (ro, unity column `TsTimeline` + `TimelineLaneRule`); the Stories timeline block row's unity column names `TsTimeline` as its element.

## Steps
1. **Engine:** `TimelineLaneRule` + tests; `MediaTimelineView`'s pure part (lane value ↔ `TimeState`) as a small rule `TimelineClockRule` (`(laneValue, by) → SetTime or none`) + tests.
2. **Skin A:** `TsTimeline` in the component gallery (vertical, horizontal).
3. **Skin B:** `TimelineBlockView` on `TsTimeline` with before/after prints of the Stories block.
4. **Skin C:** the gallery's Timeline view; scroll moves the wall.
5. Visual walk, then tests.

## Visual walk
1. Lanes = the Years stops; only the now lane shows its tiles; the others read «1662 · The print · 3». [yes/no]
2. Scroll to 1755: `TimeState` value 1755 (log), the wall behind the glass changes; the time control (if open) agrees. [log + print]
3. Moving the clock elsewhere (time control) scrolls the Timeline to the lane, without a loop. [log]
4. Stories block before/after: identical except decided changes. [diff per print]

## Tests (feature tier)
- **EditMode, new:** `TimelineLaneRuleTests` (now lane, collapsed lines, empty lanes hidden), `TimelineClockRuleTests` (visitor scroll writes; time moved by others does not echo back).
- **EditMode, kept green:** `WallTimeGalleryOrderRuleTests`, `WallTimeDepictsRuleTests`, `WallTimeStateTests`, `RulePurityTests`, `UiKitGuardTests`, `AssemblyLevelTests` (Services.Ui never references WallTime).
- **PlayMode, new:** `MediaTimelineSceneTests` (a real scroll moves `TimeState`; a time-control move scrolls the view).
- **PlayMode, kept green:** `CardStoryGalleryTests`, `CardStoryMediaGalleryTests` (the Stories blocks incl. the timeline).
- **Planted break, seen red once:** `TimelineClockRule` echoes a non-visitor move → `TimelineClockRuleTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.TimelineLaneRuleTests","TileStories.Editor.Tests.TimelineClockRuleTests","TileStories.Editor.Tests.WallTimeGalleryOrderRuleTests","TileStories.Editor.Tests.WallTimeDepictsRuleTests","TileStories.Editor.Tests.WallTimeStateTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.UiKitGuardTests","TileStories.Editor.Tests.AssemblyLevelTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.MediaTimelineSceneTests","TileStories.Tests.CardStoryGalleryTests","TileStories.Tests.CardStoryMediaGalleryTests"]`

## Risks / traps
- The element lives in Services.Ui and must not reference WallTime (level): the Media client and the Card client do the WallTime reads.
- One clock writer per move: `TimeMover.Visitor` from the Timeline; never fight `TimeSweepRunner` (a drag stops it, as `TimeControlView` does).
- `TimeLoupeRule` (WallTime/Rules/Loupe) is the Time domain's loupe over the wall, not the inner bar's zoom ruler; MD-318 keeps the inner bar simple.

## Out of scope
- The zoom ruler (Time domain, MD-318). By date's own page (its domain). The period keys (U-MD4).

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-MD5/` (Stories before/after) + XML.

## LY-MD notes
- The Timeline has no current print (doc final g): the looks round prints it first; skin waits for those prints.

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- New lines here: MD-339 (the panel of each period/date of the Timeline = the About block, composable, the common titles and separators; never its own panel), MD-337 for the Timeline's sticky row.
- Lanes read each record's `when` (MD-348; `MediaWhenRule` gives the year), not a `depicts` string.
- MD-338 and MD-340 are U-MD4's (MD-359); MD-346 previews are U-MD4/U-MD12's lists.

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-11. Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).

## Update 14 Dec · MD-L3 (binding over this packet)
- Split (MD-600): **U-MD5a** engine = `U-MD5a_go.md` (`TimelineLanesRule`, `TimelineNowRule`, `TimelineClockRule`); **U-MD5b** skin after U-MD4b = `TsTimeline`, the gallery view, the Stories client, MD-337/339, the 1.2.3 row. Lanes are stops, never eras: the eras port does not gate 5a.

## Update 14 Dec · MD-L4 (binding over this packet)
- U-MD5a built (eed7b66). **U-MD5b** = `U-MD5b_go.md` after U-MD4b: step 1 dated draft records (MD-634), `TsTimeline`, `MediaTimelineView`, the Stories client, MD-337 (the gallery's collapse), MD-339 read as MD-635.
