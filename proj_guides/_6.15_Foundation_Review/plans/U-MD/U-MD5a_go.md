# U-MD5a · Timeline, the engine: lanes from the wall's Years stops, the now lane, the clock link · S · engine (no skin)
Brief for one worker round (**Sonnet** is enough: three pure rules over built data, no move, no view, no Editor row).

Read it whole first. Then read:
- `U-MD5.md` (the packet, with «Update 12 Dec» and «Update 13 Dec»: binding where they differ; this brief is binding over all three);
- `_ledger.md`; `proj_guides/domains/media/arquivo/decisions.md`: the lines below, MD-576 (order) and MD-597..606 (MD-L3).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `unity-test-run`, `round-close`. No `visual-check`: no pixels this round (engine only, MD-600).

**ctx:**
- `python tools/ctx.py Media --focus Runtime/Rules Runtime/Service`
- `python tools/ctx.py WallTime --focus Runtime/Rules/Gallery Runtime/Rules/When Runtime/State`
- `python tools/ctx.py Services --focus Runtime/Rules`

Never a bare `ctx.py Media`; never raise a cap.

**Runs after** U-MD9a (MD-576), never in the same round as it. It also needs Unity free from U-MD8b-1 and U-MD8b-2 (one owner).

## Look reference
Engine only. The rules serve **md-11** (`proj_guides/domains/media/screens/md-11-timeline.jpg`; looks `ly_tl_s_pd/yl/yd`). Read it to check the rules' output, nothing more:
- lanes «c. 1500 The court moves to the river · 1», «1580s The Torreão rises · 2», «c. 1700 As painted · 3», «1755 The earthquake · 3», «1758 The rebuilding · 1», «Today · 2»;
- the dashed «now · c. 1700» line;
- only the now lane opens its tiles.

## Goal (MD-600: U-MD5 splits; this round = the engine)
- **`TimelineLanesRule`** (Media/Runtime/Rules, pure): `Lanes(set, time, audience, length) → List<TimelineLane {StopId, Label, Name, Items}>`.
  - The lanes are the Years axis's visible stops that at least one record fits: **reuse `PeriodBarRule.Points`**, never a second stop list.
  - A lane's items are the set's records that fit the stop: **`GalleryFilterRule.Fits(r, PeriodBarRule.Stop(axis, id), time)`**, in `GalleryOrderRule.ByDate` order.
  - Label = the stop's date words. Name = the stop's name (Visitor words). The «· N» count is the skin's.
  - A record that fits two stops sits in both (this is how `Fits` reads; say so in the report).
  - Lanes come from each record's `when` through `MediaWhenRule` (MD-348), never a `depicts` string (packet «Update 12 Dec»).
- **`TimelineNowRule`** (Services/Runtime/Rules, pure, generic: knows no WallTime): `NowLane(laneTops[], laneHeights[], scrollY, nowLineY) → index` (the lane under the now line; above the first = 0, below the last = last) + `Collapsed(index, nowLane) → bool` (MD-21: every lane but the now lane is one line).
- **`TimelineClockRule`** (Media/Runtime/Rules, pure): the two directions between the timeline and the wall's clock, with no loop.
  - `OnScroll(nowLaneStopIndex, wallIndex) → write?`: write `TimeState.SetTime(years, index, TimeMover.Visitor)` only when the lane changed.
  - `OnClock(TimeMoved moved, lanes) → scroll-to lane or none`: a move `By == Visitor` that this view wrote is never echoed back. A move by anyone else (time control, guide, sweep) gives the lane to scroll to.
  - A `TimeSweepRunner` sweep in progress: the view never writes. A visitor drag stops the sweep, as `TimeControlView` does (read it; do not copy it; name its rule in the report).

**Not here** (U-MD5b, after U-MD4b, MD-600):
- `TsTimeline` (App tab 1.2.3 Elements › Timeline);
- the gallery's Timeline view in `MediaGalleryPage`;
- `TimelineBlockView` (Stories) as its client;
- MD-339 (a lane's panel = the About block);
- MD-337 (the sticky filter row);
- the 1.2.3 row and the index line.

**Done =** the three rules green with their tests; the data examples' outputs in the report; nothing in Card, Services.Ui or the index changed.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- [ ] MD-06 · Uma só Timeline (elemento da tab App) para o bloco Stories, a faixa By date e a Média; fonte = Depicts dos registos; faixas = eixo Years da parede · rec.
- [ ] MD-07 · Rolar a Timeline move o relógio da parede (TimeState); chip «In <ano> ×» volta a casa · rec. · → em parte substituída por MD-168 (sai o chip «In <ano> ×»)
- [ ] MD-21 · Timeline: só a faixa na linha do agora abre a sua média; as outras são uma linha «ano · nome · N», para a parede se ver entre elas · rec. · MD2
- [ ] MD-318 · Barra interior dos períodos: simples agora (sem a régua de zoom do Tempo); a régua `TimeLoupe` entra quando o domínio Tempo a construir (afina MD-103) · rec. · U-MD packets (Q8, OK do Arquiteto) · U-MD5
- [ ] MD-327 · Dados dos períodos = os do Tempo (existem): pontos = `TimeStop` do eixo Years (com `imp`); eras = Terms kind Era (MD-300); momento com 2.ª linha = `TimeHighlight` com `zoom.stops`; sai o `moments[]` novo do MD-147; a ordem por tempo = `GalleryOrderRule.ByDate` (WallTime) · rec. · U-MD packets (auditoria)
- [ ] MD-333 · Datas de qualquer média (`when` da foto, do vídeo, da parte, da vista) = referência ao domínio Tempo (WallTime: TimeStop do eixo Years, Terms kind Era, TimeHighlight); a Média não cria datas próprias (confirma MD-327) · rec. · Architect · U-MD1
- [ ] MD-339 · Painel de cada período/data da Timeline = o bloco About (composable, títulos e separadores comuns), não um painel próprio · dev 12 dez · rec. · U-MD5
- [ ] MD-348 · Datas da Média = `List<TimeTag>` do WallTime (…) · U-MD1a (read the whole line in media.md)
- [ ] MD-349 · Eras: no Unity não há Terms kind Era (…); até o domínio Tempo/Palavras as portar, uma era no `when` = intervalo `{from, to}`; depois o `TimeTag` ganha `era` (dono WallTime) e os períodos do U-MD4 leem-nas · rec. · líder Média · U-MD4 (porta)
- [ ] MD-576 · Com o U-MD5 também de motor aberto, a ordem dos motores é U-MD9a primeiro (…) e o U-MD5a a seguir; os dois nunca na mesma ronda (um dono do Unity) · líder Média (MD-L2) · U-MD9a/U-MD5
- [ ] MD-600 · (MD-L3) U-MD5 parte-se: U-MD5a motor = `TimelineLanesRule`, `TimelineNowRule`, `TimelineClockRule`; U-MD5b pele (depois do U-MD4b) = `TsTimeline`, a vista da galeria, o bloco Stories cliente, MD-337/339, linha 1.2.3.
- TI-06 (time.md) · `TimeTagRule.Fits` with axis "" (Media reads `MediaWhenRule.Tags` first): keep as is.

### How the lines land here
- **Applied:**
  - MD-06: lanes = the Years stops; the source is the records' `when`, not Depicts (MD-348).
  - MD-07: the live part, scroll → `TimeState` (Visitor).
  - MD-21: the now lane rule.
  - MD-327 and MD-333: the stops are the Time domain's; order by `GalleryOrderRule`.
  - MD-576 and MD-600.
- **Later:**
  - U-MD5b: MD-339, MD-337, the element and its three clients.
  - U-MD4b: the eras as filter periods (MD-349). Lanes are stops, never eras (md-11), so the eras port never blocks this round.
- **Kept as is:**
  - MD-318: no zoom ruler.
  - MD-05/19: `GalleryFilterRule.HasTimeline` (U-MD4a).

## What exists
| Piece | State |
|---|---|
| `PeriodBarRule.Points/Stop/State` | existe: Media/Runtime/Rules/PeriodBarRule.cs (U-MD4a) |
| `GalleryFilterRule.Fits/HasTimeline/Apply` | existe: Media/Runtime/Rules/GalleryFilterRule.cs (U-MD4a) |
| `MediaWhenRule.Tags/Date/HeadDate` | existe: Media/Runtime/Rules/MediaWhenRule.cs (U-MD1b) |
| `GalleryOrderRule.ByDate/Years`, `TimeTagRule.Fits`, `TimeRule.Visible`, `TimeStop` | existe: WallTime |
| `TimeState.SetTime/Changed`, `TimeMoved {Axis, V, Was, By}`, `TimeMover`, `TimeSweepRunner` | existe: WallTime/Runtime/State, Rules/Common |
| `TimeControlView` (the drag stops the sweep) | existe: WallTime/Runtime/Control/Screen (read only) |
| `TimelineBlockView` (Stories) | existe: Card/Runtime/Blocks/Stories (not touched: U-MD5b) |
| `TimelineLanesRule`, `TimelineNowRule`, `TimelineClockRule`, `TsTimeline`, `TimelineLaneRule` | nada encontrado: `class Timeline(Lane|Lanes|Now|Clock)Rule\|TsTimeline\|MediaTimelineView` under `Framework/**` |

## Files
- create: `Media/Runtime/Rules/TimelineLanesRule.cs`, `Media/Runtime/Rules/TimelineClockRule.cs`, `Services/Runtime/Rules/Timeline/TimelineNowRule.cs`; tests `Media/Tests/EditMode/TimelineLanesRuleTests.cs`, `TimelineClockRuleTests.cs`, `Services/Tests/EditMode/TimelineNowRuleTests.cs`.
- change: none.

## Shapes
```csharp
public sealed class TimelineLane { public string StopId; public string Label; public string Name; public List<MediaRecord> Items; }
public static class TimelineLanesRule { public static List<TimelineLane> Lanes(MediaSet set, TimeRule time, string audience, string length, int nowYear); }
public static class TimelineNowRule { public static int NowLane(IReadOnlyList<float> tops, IReadOnlyList<float> heights, float scrollY, float nowLineY); public static bool Collapsed(int lane, int nowLane); }
public static class TimelineClockRule {
    public static bool OnScroll(int nowLaneStopIndex, double wallIndex, bool sweeping);          // true = write SetTime(years, index, Visitor)
    public static int OnClock(TimeMoved moved, IReadOnlyList<int> laneStopIndexes, bool wroteIt); // lane to scroll to, -1 = none
}
```

## Data examples (LivingRoom or `LabWallTimeFixture`)
- The Ribeira Palace set: lanes as md-11 (6), counts 1 · 2 · 3 · 3 · 1 · 2. If the fixture's stops differ, report the real list; never change data.
- A set with no dated record → no lanes (`HasTimeline` false already).
- Scroll so the 1755 lane is under the now line → `OnScroll` true once, then false while it stays.
- A time-control move to 1758 → `OnClock` = the 1758 lane. The view's own Visitor write → -1.

## Steps
1. `TimelineNowRule` + tests.
2. `TimelineLanesRule` + tests (reuse `Points`/`Fits`; no new stop reading).
3. `TimelineClockRule` + tests.
4. Tests.

## Tests (feature tier)
- **EditMode, new:** `TimelineLanesRuleTests`, `TimelineNowRuleTests`, `TimelineClockRuleTests`.
- **EditMode, kept:** `PeriodBarRuleTests`, `GalleryFilterRuleTests`, `MediaWhenRuleTests`, `WallTimeGalleryOrderRuleTests`, `WallTimeStateTests`, `RulePurityTests`, `AssemblyLevelTests`.
- **Planted break, seen red once:** `OnClock` echoes the view's own Visitor write → `TimelineClockRuleTests` red.
- **Filter:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.TimelineLanesRuleTests","TileStories.Editor.Tests.TimelineNowRuleTests","TileStories.Editor.Tests.TimelineClockRuleTests","TileStories.Editor.Tests.PeriodBarRuleTests","TileStories.Editor.Tests.GalleryFilterRuleTests","TileStories.Editor.Tests.MediaWhenRuleTests","TileStories.Editor.Tests.WallTimeGalleryOrderRuleTests","TileStories.Editor.Tests.WallTimeStateTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests"]`
  - Check each name's namespace in its file before the run. No PlayMode.

## Out of scope
- U-MD5b (element, views, Stories client, MD-337/339, 1.2.3 row).
- The eras (MD-349; the eras port round).
- By date (its domain).
- The zoom ruler (MD-318).

## Stop condition
- Stop and report when the three rules are green in the copied XML.
- Lanes need a stop reading that `PeriodBarRule.Points` does not give → report; never write a second reader.
- `Services` needs a WallTime type for `TimelineNowRule` → that is wrong; keep it generic.

## Report
`round-close`, plus: the ID checklist; the data examples' outputs; planted-break evidence; XML path; learning notes.

## Open questions (recommendation taken; go on)
1. A record fitting two stops (a span) sits in both lanes (rec.: yes, as `Fits` reads; the count says it) vs only the first.
2. Above the first lane the now lane is the first (rec.) vs none.
