using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine.UIElements;

namespace TileStories.Editor.Tests
{
    // TsTimeline's parts (MD-06, 21; md-11; AT-209): only the now lane opens, the lanes look carries the rail and the now line; the periods
    // look keeps every section open, a TsPeriodHead over a TsMediaGrid, the now one lit (CTA), no now line; the events look draws a rail to
    // the next dot only, horizontal events sit in the Track.
    [Category("Services")]
    public class TsTimelineTests
    {
        private static TsTimeline SixLanes(int now)
        {
            var t = new TsTimeline(TsTimeline.Lanes);
            foreach (string label in new[] { "c. 1500", "1580s", "c. 1700", "1755", "1758", "Today" })
            {
                var lane = t.AddLane(label, "name \u00b7 1");
                lane.Content.Add(new VisualElement());
            }
            t.SetNow(now);
            return t;
        }

        [Test]
        public void OnlyTheNowLaneOpens_EveryOtherLaneIsItsTitleLine()
        {
            var t = SixLanes(2);
            Assert.AreEqual(2, t.Now);
            for (int i = 0; i < t.LaneList.Count; i++)
            {
                var lane = t.LaneList[i];
                Assert.AreEqual(i == 2, lane.IsNow, "lane " + i);
                Assert.AreEqual(i == 2, lane.Box.ClassListContains(TsTimeline.Block + "__lane--now"), "lane " + i + " class");
                Assert.AreEqual(i == 2 ? DisplayStyle.Flex : DisplayStyle.None, lane.Content.style.display.value, "lane " + i + ": its tiles only when open");
                Assert.AreEqual(2, lane.Head.childCount, "one title line: the date and the name with its count");
            }
            Assert.IsTrue(t.LaneList[0].Box.ClassListContains(TsTimeline.Block + "__lane--first"));
            var date = t.LaneList[0].Label;
            Assert.AreEqual("label", date.Role, "the date at the label's size (md-11: 16 pt bold)");
            Assert.IsTrue(date.ClassListContains(TsTimeline.Block + "__label"));
            CollectionAssert.Contains(ThemeController.Load(ThemeController.DefaultThemeKey).Type.displaySelectors, "." + TsTimeline.Block + "__label",
                "the date in the display face (the theme's display selectors)");
        }

        [Test]
        public void ThePeriodsLook_EverySectionOpen_AHeaderOverAGrid_TheNowOneLit_NoNowLine()
        {
            var t = new TsTimeline(TsTimeline.Periods);
            int picked = -1;
            t.NowPicked += i => picked = i;
            foreach (string date in new[] { "c. 1500", "c. 1700", "1755" })
                t.AddPeriod(date, "name", "\u00b7 2").Grid.Add(new TsMediaTile());
            t.SetNow(1);
            Assert.IsTrue(t.NowLine.ClassListContains(TsTimeline.Block + "__now--off"), "no now line");
            Assert.IsNull(t.Rail.parent, "no rail");
            for (int i = 0; i < 3; i++)
            {
                var period = t.LaneList[i];
                Assert.IsInstanceOf<TsPeriodHead>(period.Head, "the kit's period header");
                Assert.AreSame(period.Period, period.Box[0], "the header first");
                Assert.AreSame(period.Grid, period.Box[1], "the kit's grid under it");
                Assert.AreSame(period.Grid, period.Content);
                Assert.AreNotEqual(DisplayStyle.None, period.Content.style.display.value, "period " + i + ": every section shows its tiles");
                Assert.AreEqual(i == 1, period.Period.Cta, "period " + i + ": only the now one lit");
                Assert.AreEqual(i == 1, period.Period.ClassListContains(TsPeriodHead.Block + "--cta"), "period " + i + ": the CTA class");
                Assert.AreEqual(i == 0, period.Box.ClassListContains(TsTimeline.Block + "__period--first"));
            }
            Assert.AreEqual("1755", t.LaneList[2].Period.Words);
            Assert.AreEqual("\u00b7 2", t.LaneList[2].Period.Count.Words);
            t.Choose(2);
            Assert.AreEqual(2, picked, "choosing a period picks it");
            Assert.AreEqual(2, t.Now);
            Assert.IsTrue(t.LaneList[2].Period.Cta && !t.LaneList[1].Period.Cta, "the light moves to it");
        }

        [Test]
        public void NoNowLane_AllClosed_AndClearLeavesNoLane()
        {
            var t = SixLanes(-1);
            Assert.AreEqual(-1, t.Now);
            Assert.IsTrue(t.LaneList.All(l => !l.IsNow && l.Content.style.display.value == DisplayStyle.None));
            t.ClearLanes();
            Assert.AreEqual(0, t.LaneList.Count);
            Assert.IsFalse(t.Children().Any(c => c.ClassListContains(TsTimeline.Block + "__lane")));
            t.SetNow(4);
            Assert.AreEqual(-1, t.Now, "no lane to open");
        }

        [Test]
        public void TheLanesLook_HasTheRail_TheEventsLookHasNone()
        {
            var lanes = SixLanes(0);
            Assert.AreEqual(lanes, lanes.Rail.parent);
            Assert.IsNotNull(lanes.NowLine.Q(className: TsTimeline.Block + "__now-dash"));
            Assert.AreEqual(lanes.NowTag.parent, lanes.NowLine);
            var events = new TsTimeline(TsTimeline.Events);
            Assert.IsNull(events.Rail.parent);
            Assert.IsNull(events.Track.parent, "vertical: no swipe track");
        }

        [Test]
        public void Events_TheRailRunsToTheNextDot_NoneAfterTheLast_AndTheNowPointIsMarked()
        {
            var t = new TsTimeline(TsTimeline.Events);
            t.AddEvent("1147", "The siege", false);
            t.AddEvent("1755", "The earthquake", false);
            var now = t.AddEvent("Now", "", true);
            Assert.AreEqual(3, t.EventList.Count);
            Assert.AreEqual(Visibility.Visible, t.EventList[0].Rail.style.visibility.value);
            Assert.AreEqual(Visibility.Visible, t.EventList[1].Rail.style.visibility.value);
            Assert.AreEqual(Visibility.Hidden, now.Rail.style.visibility.value);
            Assert.IsTrue(now.Box.ClassListContains(TsTimeline.Block + "__event--now"));
            Assert.AreEqual(DisplayStyle.None, now.Title.style.display.value, "Now has no title of its own");
            Assert.AreEqual(t, t.EventList[0].Box.parent, "vertical: down the element");
        }

        [Test]
        public void HorizontalEvents_SitInTheTrack_AndAReusedEventComesBackClean()
        {
            var t = new TsTimeline(TsTimeline.Events, TsTimeline.Horizontal);
            Assert.AreEqual(t, t.Track.parent);
            var e = t.AddEvent("1147", "The siege", false);
            Assert.AreEqual(t.Track.contentContainer, e.Box.parent);
            e.Box.style.width = 200f;
            t.ClearEvents();
            Assert.IsNull(e.Box.parent);
            var again = t.AddEvent("1755", "", false);
            Assert.AreSame(e, again, "pooled");
            Assert.AreEqual(StyleKeyword.Null, again.Box.style.width.keyword, "its swipe width given back to the USS");
            t.Direction = TsTimeline.Vertical;
            Assert.IsNull(t.Track.parent);
            Assert.AreEqual(t, again.Box.parent, "turning vertical moves the events out of the track");
        }

        [Test]
        public void Fit_MarksOnlyTheLastEvent_SoItEndsAtTheEdge()
        {
            var t = new TsTimeline(TsTimeline.Events, TsTimeline.Horizontal) { Fit = true };
            Assert.IsTrue(t.ClassListContains(TsTimeline.FitClass));
            var built = t.AddEvent("built 1500", "", false);
            var lost = t.AddEvent("lost 1755", "", false);
            var today = t.AddEvent("today", "", true);
            Assert.IsFalse(built.Box.ClassListContains(TsTimeline.LastEventClass));
            Assert.IsFalse(lost.Box.ClassListContains(TsTimeline.LastEventClass));
            Assert.IsTrue(today.Box.ClassListContains(TsTimeline.LastEventClass), "the last event holds the edge");
        }
    }
}
