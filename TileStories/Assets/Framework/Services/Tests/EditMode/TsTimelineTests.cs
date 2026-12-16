using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine.UIElements;

namespace TileStories.Editor.Tests
{
    // TsTimeline's parts: the lanes look and the events look (MD-06, md-11).
    // TsTimeline's parts (MD-06, 21; md-11): only the now lane opens (a closed lane = its one title line, its content hidden), the lanes
    // look carries the rail and the now line, the events look draws a rail to the next dot only, horizontal events sit in the Track.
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
            // - md-11 (AT-162): the date in the display face at the label's size (body, bold): the label role + the theme's display list
            var date = t.LaneList[0].Label;
            Assert.AreEqual("label", date.Role, "the date at the label's size (md-11: 16 pt bold)");
            Assert.IsTrue(date.ClassListContains(TsTimeline.Block + "__label"));
            CollectionAssert.Contains(ThemeController.Load(ThemeController.DefaultThemeKey).Type.displaySelectors, "." + TsTimeline.Block + "__label",
                "the date in the display face (the theme's display selectors)");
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
    }
}
