// The gallery's Timeline view on the REAL LivingRoom painting (AT-209, M19).
// One grid by the set's Years periods, the clock's period lit at the top; a period chosen in the filters or by its header glides to the
// top, lit; a real drag writes the wall's clock, never followed back; the time control scrolls the view; a sweep stops on the drag.
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Wall;
using TileStories.Media;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Tests
{
    [Category("AppShell")]
    [Category("Media")]
    public class MediaTimelineSceneTests : SearchSceneFixture
    {
        private const string Folder = "U-CL/C7", Place = "painting";
        private MediaService Media => MediaService.Of(Session);
        private MediaGalleryPage Page => MediaGalleryMount.Current?.Page;
        private MediaTimelineView View => Page?.Timeline;
        private TimeState Clock => WallTimeHost.Of(Session)?.State;
        private TimeSweepRunner Sweeper => WallTimeHost.Of(Session)?.Sweeper;

        [UnityTearDown]
        public IEnumerator Restore()
        {
            Sweeper?.Stop();
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            Clock?.Home();
            MediaPagePrints.Leave(Session);
            yield return null;
        }

        private IEnumerator OpenCard()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Card.Sheet);
            SelectionEventBus.Select(Place);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
        }

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e?.panel, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return CardTestInput.Settle(0.3f);
            yield return CardTestInput.EffectsDone();
        }

        private int StopOf(string id) => Clock.Rule.YearsAxis.stops.FindIndex(s => s.id == id);

        private IEnumerator OpenTimeline(string clockAt = null)
        {
            yield return OpenCard();
            if (clockAt != null) Clock.SetTime(Clock.Rule.YearsId, StopOf(clockAt), TimeMover.Visitor);
            var bar = Card.Sheet.Slots.Bar;
            int index = bar.Entries.ToList().FindIndex(e => e.Item.Families != null && e.Item.Families.Count > 0 && e.Item.Families[0] == BuiltInFamilies.Media);
            Assert.GreaterOrEqual(index, 0, "the painting's bar has Media");
            for (int i = 0; i < 120 && bar.Drawing.Items[index + bar.Actions.Count].Button.worldBound.height <= 0f; i++) yield return null;
            yield return Tap(bar.Drawing.Items[index + bar.Actions.Count].Button);
            yield return CardTestInput.Settle(0.5f);
            Assert.IsNotNull(Page, "the gallery page is mounted");
            Assert.AreEqual(DisplayStyle.Flex, Page.Views.resolvedStyle.display, "precondition: the painting's set has a Timeline (dated records)");
            yield return Tap(Page.Views.Items[1]);
            yield return CardTestInput.Settle(0.6f);
            Assert.IsTrue(Page.TimelineShown);
            Assert.IsTrue(View.Shown, "the Timeline view in place of the grid");
            Assert.Greater(View.Lanes.Count, 2, "precondition: lanes");
        }

        private int WallLane() => TimelineClockRule.LaneAt(Clock.ValueOf(Clock.Rule.YearsId), View.LaneStops);

        private IEnumerator DragLanes(float dy)
        {
            var at = Page.Scroll.contentViewport.worldBound.center;
            yield return CardTestInput.TouchDrag(Page.Root.panel, at, new Vector2(0f, dy), 16);
            yield return CardTestInput.Settle(0.8f);
        }

        private float TopGap(int lane) => View.Timeline.LaneList[lane].Period.worldBound.y
            - (Page.Scroll.contentViewport.worldBound.y + (View.Timeline.TopRoom?.Invoke() ?? 0f));

        private void AssertLitAtTop(int lane, string what)
        {
            Assert.AreEqual(lane, View.Timeline.Now, what + ": the chosen period");
            Assert.AreEqual(lane, View.Timeline.LaneUnderLine(), what + ": ...the period at the top");
            Assert.AreEqual(0f, TopGap(lane), 2f, what + ": its header at the top, under the pinned bar");
            Assert.IsTrue(View.Timeline.LaneList[lane].Period.Cta, what + ": its header lit (CTA, AT-217)");
            Assert.IsTrue(View.Timeline.LaneList[lane].Period.ClassListContains(TsPeriodHead.Block + "--cta"), what + ": the CTA look");
            Assert.AreEqual(1, View.Timeline.LaneList.Count(l => l.Period.Cta), what + ": one period lit");
        }

        [UnityTest]
        public IEnumerator ThePeriods_AreTheSetsYearsStops_OneGrid_TheClocksPeriodLitAtTheTop()
        {
            yield return OpenTimeline("c1700");
            Debug.Log("[U-CL C7] periods: " + string.Join(" | ", View.Lanes.Select(l => l.StopId + " " + l.Label + " " + l.Name + " \u00b7 " + l.Items.Count)));
            CollectionAssert.AreEqual(View.Lanes.Select(l => l.StopId).ToList(), PeriodBarRule.Points(Media.Set, Clock.Rule, AppWords.Audience, "").Select(s => s.id).ToList(),
                "the periods are the period bar's points, one stop list");
            for (int i = 0; i < View.Lanes.Count; i++)
            {
                var period = View.Timeline.LaneList[i];
                Assert.AreEqual(View.Lanes[i].Items.Count, period.Grid.Query<VisualElement>(className: MediaTileView.Block).ToList().Count, View.Lanes[i].StopId + ": its records as tiles");
                Assert.AreEqual(DisplayStyle.Flex, period.Grid.resolvedStyle.display, View.Lanes[i].StopId + ": every period's grid shows");
                Assert.AreEqual(View.Lanes[i].Label, period.Period.Words, "the header names the period's date");
            }
            Assert.IsNull(View.Timeline.NowLine.panel, "no now line in the periods look");
            AssertLitAtTop(View.Lanes.ToList().FindIndex(l => l.StopId == "c1700"), "the wall's period on open");
            Assert.AreEqual(0, View.Writes, "opening never writes the clock");
        }

        [UnityTest]
        public IEnumerator ARealTap_OnAPeriodInTheFilters_ScrollsItsHeaderToTheTop_AndLightsIt()
        {
            yield return OpenTimeline("c1700");
            int lane = View.Lanes.ToList().FindIndex(l => l.StopId == "today");
            Assume.That(lane, Is.GreaterThan(View.Timeline.Now), "precondition: a later period");
            float before = TopGap(lane);
            Assert.Greater(before, 40f, "precondition: its header below the top");
            yield return Tap(Page.Field);
            Assert.IsTrue(Page.FiltersOpen, "the filter panel open");
            int dot = Page.Filters.Points.ToList().FindIndex(s => s.id == "today");
            Assert.GreaterOrEqual(dot, 0, "the panel's period row has it");
            yield return Tap(Page.Filters.Rows.PeriodDots[dot]);
            yield return CardTestInput.Settle(1f);
            Debug.Log("[U-CL C7] filter tap today: gap " + before + " -> " + TopGap(lane) + ", now " + View.Timeline.Now + ", years " + Clock.ValueOf(Clock.Rule.YearsId));
            Assert.IsFalse(Page.FiltersOpen, "the panel closes on the choice");
            AssertLitAtTop(lane, "chosen in the filters");
            Assert.IsNull(Media.State.Filter?.Period, "the Timeline view never filters by the period");
            Assert.AreEqual(View.LaneStops[lane], View.LaneStops[WallLane()], "the wall's clock at the period");
        }

        [UnityTest]
        public IEnumerator ScrollToPeriodOff_APeriodInTheFilters_FiltersTheList_NoGlide()
        {
            var (app, wall) = (Media.App, Media.Kit);
            try
            {
                Media.UseKit(app, new MediaKitDocument { changes = new MediaKitSettings { gallery = new MediaGallerySettings { scroll_to_period = MediaKitDefaults.Off } } });
                yield return OpenTimeline("c1700");
                int lanes = View.Lanes.Count;
                yield return Tap(Page.Field);
                int dot = Page.Filters.Points.ToList().FindIndex(s => s.id == "today");
                Assume.That(dot, Is.GreaterThanOrEqualTo(0), "precondition: the panel's period row has today");
                yield return Tap(Page.Filters.Rows.PeriodDots[dot]);
                yield return CardTestInput.Settle(1f);
                Assert.IsNotNull(Media.State.Filter?.Period, "off: the period filters, as in the grid");
                Assert.AreEqual("today", Media.State.Filter.Period.stops?.FirstOrDefault(), "...by the chosen period");
                Assert.Less(View.Lanes.Count, lanes, "the Timeline shows fewer periods");
                Assert.IsTrue(Page.TimelineShown, "still the Timeline view");
            }
            finally
            {
                if (Media.IsOpen) Media.Filter(new GalleryFilter(), Clock.Rule, System.DateTime.Now.Year);
                Media.UseKit(app, wall);
            }
        }

        [UnityTest]
        public IEnumerator ARealTap_OnAPeriodsHeader_ScrollsItToTheTop_AndWritesTheClock()
        {
            yield return OpenTimeline("c1700");
            int lane = View.Timeline.Now + 1;
            Assume.That(lane, Is.LessThan(View.Lanes.Count), "precondition: a next period");
            yield return Tap(View.Timeline.LaneList[lane].Period);
            yield return CardTestInput.Settle(1f);
            AssertLitAtTop(lane, "its header tapped");
            Assert.AreEqual(View.LaneStops[lane], View.LaneStops[WallLane()], "the wall's clock at the period");
            Assert.AreEqual(TimeMover.Visitor, Clock.By);
            Assert.AreEqual(0, View.Followed, "its own write never followed back");
        }

        [UnityTest]
        public IEnumerator TheTimeline_KeepsTheGridsOneBar_BareUntilTheFiltersOpen()
        {
            yield return OpenCard();
            var bar = Card.Sheet.Slots.Bar;
            int index = bar.Entries.ToList().FindIndex(e => e.Item.Families != null && e.Item.Families.Count > 0 && e.Item.Families[0] == BuiltInFamilies.Media);
            yield return Tap(bar.Drawing.Items[index + bar.Actions.Count].Button);
            yield return CardTestInput.Settle(0.5f);
            var line = Page.Line;
            Assert.AreSame(Page.Top, line.parent, "precondition: the grid's bar, bare");
            yield return Tap(Page.Views.Items[1]);
            yield return CardTestInput.Settle(0.6f);
            Assert.IsTrue(Page.TimelineShown, "the Timeline view");
            Assert.AreSame(line, Page.Line, "the same bar instance");
            Assert.IsTrue(Page.Line.parent == Page.Top || Page.Line.parent == Card.Sheet.Flow.Bar.FiltersBox, "the Timeline's bar is bare, as the grid's (MD-701): in place or pinned as the page scrolls");
            Assert.IsNull(Page.Panel.parent, "no plate round it");
            var head = Card.Sheet.Flow.Bar;
            int lines = Page.Root.Query<VisualElement>(className: MediaGalleryPage.Block + "__line").ToList().Count
                + (head.FiltersShown ? head.FiltersBox.Query<VisualElement>(className: MediaGalleryPage.Block + "__line").ToList().Count : 0);
            Assert.AreEqual(1, lines, "one bar in the page and its top bar");
            yield return Tap(Page.Field);
            Assert.AreSame(Page.Panel.Head, Page.Line.parent, "the filters open: the panel's head (MD-481)");
            yield return Tap(Page.Field);
            Assert.IsTrue(Page.Line.parent == Page.Top || Page.Line.parent == Card.Sheet.Flow.Bar.FiltersBox, "closed again: bare");
        }

        [UnityTest]
        public IEnumerator ARealDrag_AcrossAPeriod_WritesTheClock_AndIsNeverFollowedBack()
        {
            yield return OpenTimeline("c1700");
            int was = View.Timeline.Now;
            double before = Clock.ValueOf(Clock.Rule.YearsId);
            yield return DragLanes(-View.Timeline.LaneList[was].Box.worldBound.height - 24f);
            int now = View.Timeline.Now;
            Assert.AreNotEqual(was, now, "the drag put another period at the top");
            Assert.AreEqual(now, View.Timeline.LaneUnderLine());
            Assert.IsTrue(View.Timeline.LaneList[now].Period.Cta, "the period at the top lit");
            Assert.AreEqual(View.LaneStops[now], WallLane() >= 0 ? View.LaneStops[WallLane()] : -1, "the wall's clock is the period's stop");
            Assert.AreNotEqual(before, Clock.ValueOf(Clock.Rule.YearsId));
            Assert.AreEqual(TimeMover.Visitor, Clock.By);
            Assert.GreaterOrEqual(View.Writes, 1, "the view wrote it");
            Assert.AreEqual(0, View.Followed, "its own writes are never followed back (wroteIt)");
        }

        [UnityTest]
        public IEnumerator TheTimeControlMovingTheClock_ScrollsTheView_WithoutAWrite()
        {
            yield return OpenTimeline("c1700");
            int quake = View.Lanes.ToList().FindIndex(l => l.StopId == "quake");
            Assume.That(quake, Is.GreaterThanOrEqualTo(0), "precondition: a 1755 period");
            Clock.SetTime(Clock.Rule.YearsId, StopOf("quake"), TimeMover.Visitor);
            yield return CardTestInput.Settle(1f);
            AssertLitAtTop(quake, "the clock moved");
            Assert.AreEqual(1, View.Followed);
            Assert.AreEqual(0, View.Writes, "no write back");
        }

        [UnityTest]
        public IEnumerator ARunningSweep_StopsOnTheDrag_ThenOneWrite()
        {
            yield return OpenTimeline("c1700");
            Sweeper.Run(Clock.Rule.YearsId, StopOf("today"), TimeMover.Visitor);
            yield return null;
            Assume.That(Sweeper.Running, "precondition: a sweep runs");
            yield return DragLanes(View.Timeline.LaneList[View.Timeline.Now].Box.worldBound.height * 1.5f);
            Assert.IsFalse(Sweeper.Running, "the drag stopped the sweep");
            Assert.AreEqual(View.LaneStops[View.Timeline.Now], View.LaneStops[WallLane()], "the wall's clock is the period at the top");
        }

        private IEnumerator Print(string id)
        {
            for (int i = 0; i < 6; i++) yield return null;
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { string png = TestEvidence.PathFor(Folder, id + ".png"); File.WriteAllBytes(png, tex.EncodeToPNG()); SurfaceCensus.Evidence(png); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest]
        public IEnumerator TheTimeline_NoClipNoOverlap()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                var found = new System.Collections.Generic.List<string>();
                try
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return OpenTimeline("c1700");
                        yield return CardTestInput.Settle(0.6f);
                        found.AddRange(LayoutFit.NoClipNoOverlap(Page.Root).Select(f => pair + ": " + f));
                        foreach (var lane in View.Timeline.LaneList.Where(l => l.Period.worldBound.height > 0f).Take(2))
                        {
                            var head = lane.Period;
                            Assert.GreaterOrEqual(head.Name.worldBound.xMin - head.Key.worldBound.xMax, CardTestInput.TokenPx("--ts-space-2") - 0.5f, pair + ": the kit gap between the year chip and the title");
                        }
                        Page.Scroll.scrollOffset = new Vector2(0f, float.MaxValue);
                        yield return CardTestInput.Settle(0.4f);
                        var last = View.Timeline.LaneList.Last().Box.worldBound;
                        float barTop = Card.Sheet.Slots.Bar.Drawing.Row.worldBound.yMin;
                        Assert.LessOrEqual(last.yMax, barTop + 0.5f, pair + ": scrolled to its end, the last period ends above the card's bar (--ts-cmp-card-bar-clearance)");
                        Media.Close();
                        AppScreens.Router?.ClosePath();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.Settle(0.4f);
                    }
                }
                finally { MediaPagePrints.Look("premium_light"); }
                Assert.IsEmpty(found, string.Join("\n", found));
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PropMedia([Values("final")] string run)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    foreach (string wall in MediaPagePrints.Walls)
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, wall);
                        yield return OpenTimeline("c1700");
                        yield return CardTestInput.Settle(0.6f);
                        yield return MediaPagePrints.Shot(run, "s03_timeline", pair, wall);
                        Media.Close();
                        AppScreens.Router?.ClosePath();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.Settle(0.4f);
                    }
                }
                finally { MediaPagePrints.Leave(Session); }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Timeline([Values("pl", "pd", "yl", "yd")] string look)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                ThemeController.SetTheme(look[0] == 'p' ? "premium" : "playful");
                ThemeController.SetMode(look[1] == 'l' ? "light" : "dark");
                yield return OpenTimeline("c1700");
                yield return CardTestInput.Settle(0.6f);
                yield return Print("md11_" + look);
                Debug.Log("[U-CL C7] timeline " + look + ": now " + View.Timeline.Now + " gap " + TopGap(View.Timeline.Now) + " heads "
                    + string.Join(" ", View.Timeline.LaneList.Select(l => l.Period.worldBound.ToString())));
                yield return Tap(Page.Field);
                int dot = Page.Filters.Points.ToList().FindIndex(s => s.id == "quake");
                if (dot >= 0) yield return Tap(Page.Filters.Rows.PeriodDots[dot]);
                yield return CardTestInput.Settle(1f);
                yield return Print("md11_1755_" + look);
                Debug.Log("[U-CL C7] 1755 " + look + ": now " + View.Timeline.Now + " gap " + TopGap(View.Timeline.Now) + " bar " + Page.Bar + " pinned " + Page.Pinned.worldBound);
            }
        }
    }
}
