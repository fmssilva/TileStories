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
    // The gallery's Timeline view on the real painting: lanes, the clock both ways, prints.
    // The gallery's Timeline view on the REAL LivingRoom painting (U-MD5b, md-11): the lanes are the set's Years stops, the clock's lane
    // under the now line; a real finger drag that crosses a lane writes the wall's clock (Visitor) and is never followed back; a move of
    // the clock by another (the time control) scrolls the view; a running sweep stops on the drag. The Explicit prints feed the md-11
    // sheets (TestEvidence/U-MD5b/after, x2).
    [Category("AppShell")]
    [Category("Media")]
    public class MediaTimelineSceneTests : SearchSceneFixture
    {
        private const string Folder = "U-MD5b/after", Place = "painting";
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
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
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

        // The painting's card at Full, the bar's Media tapped for real, then the Segmented's Timeline tapped for real
        private IEnumerator OpenTimeline(string clockAt = null)
        {
            yield return OpenCard();
            if (clockAt != null) Clock.SetTime(Clock.Rule.YearsId, StopOf(clockAt), TimeMover.Visitor);
            var bar = Card.Sheet.Slots.Bar;
            int index = bar.Entries.ToList().FindIndex(e => e.Item.Families != null && e.Item.Families.Count > 0 && e.Item.Families[0] == BuiltInFamilies.Media);
            Assert.GreaterOrEqual(index, 0, "the painting's bar has Media");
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

        // A finger drag on the lanes by `dy` panel units (+ = down: earlier lanes come under the line)
        private IEnumerator DragLanes(float dy)
        {
            var at = View.Timeline.LaneList[View.Timeline.Now].Card.worldBound.center;
            yield return CardTestInput.TouchDrag(Page.Root.panel, at, new Vector2(0f, dy), 16);
            yield return CardTestInput.Settle(0.8f);
        }

        [UnityTest]
        public IEnumerator TheLanes_AreTheSetsYearsStops_TheClocksLaneUnderTheLine()
        {
            yield return OpenTimeline("c1700");
            Debug.Log("[U-MD5b] lanes: " + string.Join(" | ", View.Lanes.Select(l => l.StopId + " " + l.Label + " " + l.Name + " \u00b7 " + l.Items.Count
                + " (" + string.Join(", ", l.Items.Select(r => r.id)) + ")")));
            CollectionAssert.AreEqual(View.Lanes.Select(l => l.StopId).ToList(), PeriodBarRule.Points(Media.Set, Clock.Rule, AppWords.Audience, "").Select(s => s.id).ToList(),
                "the lanes are the period bar's points, one stop list");
            int c1700 = View.Lanes.ToList().FindIndex(l => l.StopId == "c1700");
            Assert.AreEqual(c1700, View.Timeline.Now, "the clock's lane is open");
            Assert.AreEqual(c1700, View.Timeline.LaneUnderLine(), "...under the now line");
            var open = View.Timeline.LaneList[c1700];
            Assert.AreEqual(View.Lanes[c1700].Items.Count, open.Content.Query<VisualElement>(className: MediaTileView.Block).ToList().Count, "its records as the gallery's tiles");
            Assert.IsTrue(View.Timeline.LaneList.Where((l, i) => i != c1700).All(l => l.Content.childCount == 0 && l.Content.resolvedStyle.display == DisplayStyle.None),
                "every other lane is its line");
            StringAssert.EndsWith(View.Lanes[c1700].Label, View.Timeline.NowTag.Words, "the tag names the now lane");
            Assert.AreEqual(0, View.Writes, "opening never writes the clock");
        }

        // U-MD4c (M18, MD-701): the Timeline keeps the grid's one bar, bare (no plate); the filter panel wraps it only while open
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
            Assert.AreSame(Page.Top, Page.Line.parent, "the Timeline's bar is bare, as the grid's (MD-701)");
            Assert.IsNull(Page.Panel.parent, "no plate round it");
            Assert.AreEqual(1, Page.Root.Query<VisualElement>(className: MediaGalleryPage.Block + "__line").ToList().Count, "one bar in the page");
            yield return Tap(Page.Field);
            Assert.AreSame(Page.Panel, Page.Line.parent, "the filters open: the panel's head (MD-481)");
            yield return Tap(Page.Field);
            Assert.AreSame(Page.Top, Page.Line.parent, "closed again: bare");
        }

        [UnityTest]
        public IEnumerator ARealDrag_AcrossALane_WritesTheClock_AndIsNeverFollowedBack()
        {
            yield return OpenTimeline("c1700");
            int was = View.Timeline.Now;
            double before = Clock.ValueOf(Clock.Rule.YearsId);
            yield return DragLanes(-View.Timeline.LaneList[was].Box.worldBound.height * 1.1f);
            int now = View.Timeline.Now;
            Assert.AreNotEqual(was, now, "the drag put another lane under the line");
            Assert.AreEqual(now, View.Timeline.LaneUnderLine());
            Assert.AreEqual(View.LaneStops[now], WallLane() >= 0 ? View.LaneStops[WallLane()] : -1, "the wall's clock is the lane's stop");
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
            Assume.That(quake, Is.GreaterThanOrEqualTo(0), "precondition: a 1755 lane");
            Clock.SetTime(Clock.Rule.YearsId, StopOf("quake"), TimeMover.Visitor);
            yield return CardTestInput.Settle(1f);
            Assert.AreEqual(quake, View.Timeline.Now, "the view follows the clock");
            Assert.AreEqual(quake, View.Timeline.LaneUnderLine(), "...its lane under the line");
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
            Assert.AreEqual(View.LaneStops[View.Timeline.Now], View.LaneStops[WallLane()], "the wall's clock is the lane under the line");
        }

        private IEnumerator Print(string id)
        {
            for (int i = 0; i < 6; i++) yield return null;
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { File.WriteAllBytes(TestEvidence.PathFor(Folder, id + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        // md-11 in the four looks at c. 1700 (md11_<look>); Premium light also scrolled to 1755 (walk 2) and further (the sticky row, walk 6)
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
                Debug.Log("[U-MD5b] md-11 " + look + ": line " + View.Timeline.NowLine.worldBound + " now " + View.Timeline.Now + " lanes "
                    + string.Join(" ", View.Timeline.LaneList.Select(l => l.Card.worldBound.ToString())));
                if (look != "pl") yield break;
                yield return DragLanes(-View.Timeline.LaneList[View.Timeline.Now].Box.worldBound.height * 1.1f);
                Debug.Log("[U-MD5b] walk 2: years " + Clock.ValueOf(Clock.Rule.YearsId) + " lane " + View.Lanes[View.Timeline.Now].StopId + " writes " + View.Writes);
                yield return Print("md11_scrolled_pl");
                yield return DragLanes(-View.Timeline.LaneList[View.Timeline.Now].Box.worldBound.height * 2.2f);
                Debug.Log("[U-MD5b] walk 6: bar " + Page.Bar + " pinned " + Page.Pinned.worldBound + " line " + Page.Line.worldBound);
                yield return Print("md11_sticky_pl");
            }
        }
    }
}
