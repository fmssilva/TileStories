using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // TimelineLanesRule: the lanes, their counts and order, the Undated lane.
    // TimelineLanesRule (MD-06, 327, 333, 348, 600): the lanes are the Years stops a record fits (PeriodBarRule.Points), the items the records that fit each stop (GalleryFilterRule.Fits) in GalleryOrderRule's order. The md-11 set on the Lab wall's stops:
    // c. 1500 · 1 · 1580s · 2 · c. 1700 · 3 · 1755 · 3 · 1758 · 1 · Today · 2 (the span 1700-1760 sits in three lanes) · Undated · 1.
    [Category("Media")]
    public class TimelineLanesRuleTests
    {
        private static MediaRecord Rec(string id, params string[] stops) =>
            new MediaRecord { id = id, kind = MediaRecordKinds.Picture, when = { new TimeTag { stops = stops.ToList() } } };

        private static MediaRecord Span(string id, string from, string to) =>
            new MediaRecord { id = id, kind = MediaRecordKinds.Picture, when = { new TimeTag { from = from, to = to } } };

        private static MediaSet Palace() => new MediaSet("poi:palace", new List<MediaRecord>
        {
            Rec("a", "y1500"), Rec("b", "y1580"), Rec("c", "y1580"), Rec("g", "quake"), Span("s", "1700", "1760"), Rec("d", "c1700"),
            Rec("e", "c1700"), Rec("f", "quake"), Rec("h", "today"), Rec("i", "today"),
            new MediaRecord { id = "u", kind = MediaRecordKinds.Animation },
        });

        private static List<TimelineLane> Lanes(MediaSet set, string audience = TimeFixedRules.AudienceExpert, string length = "") =>
            TimelineLanesRule.Lanes(set, LabWallTimeFixture.Rule(), audience, length, LabWallTimeFixture.NowYear, "en", "Undated");

        private static List<TimelineLane> Dated(MediaSet set, string audience = TimeFixedRules.AudienceExpert) =>
            Lanes(set, audience).Where(l => l.StopId != TimelineLanesRule.UndatedId).ToList();

        [Test]
        public void TheRibeiraPalaceSet_HasSixLanes_AsMd11_WithTheirCounts()
        {
            var lanes = Dated(Palace());
            CollectionAssert.AreEqual(new[] { "y1500", "y1580", "c1700", "quake", "rebuild", "today" }, lanes.Select(l => l.StopId).ToArray());
            CollectionAssert.AreEqual(new[] { "c. 1500", "1580s", "c. 1700", "1755", "1758", "Today" }, lanes.Select(l => l.Label).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 3, 1, 2 }, lanes.Select(l => l.Items.Count).ToArray());
            Assert.AreEqual("The court moves to the river", lanes[0].Name);
            Assert.AreEqual("The earthquake", lanes[3].Name);
        }

        [Test]
        public void TheLanesAreThePeriodBarsPoints_NeverASecondStopList()
        {
            var set = Palace();
            var time = LabWallTimeFixture.Rule();
            CollectionAssert.AreEqual(PeriodBarRule.Points(set, time, "expert", "").Select(s => s.id).ToArray(), Dated(set).Select(l => l.StopId).ToArray());
            CollectionAssert.AreEqual(PeriodBarRule.Points(set, time, "fun", "").Select(s => s.id).ToArray(), Dated(set, TimeFixedRules.AudienceFun).Select(l => l.StopId).ToArray());
            CollectionAssert.AreEqual(new[] { "c1700", "quake", "today" }, Dated(set, TimeFixedRules.AudienceFun).Select(l => l.StopId).ToArray(), "Fun sees importance 1 only");
        }

        [Test]
        public void ASpanSitsInEveryLaneItFits_AndItemsFollowTheDateOrder()
        {
            var lanes = Lanes(Palace());
            CollectionAssert.AreEqual(new[] { "d", "e", "s" }, lanes[2].Items.Select(r => r.id).ToArray(), "«c. 1700» reads a little before 1700, so the two stop records come first, in the author's order, then the span");
            CollectionAssert.AreEqual(new[] { "s", "g", "f" }, lanes[3].Items.Select(r => r.id).ToArray());
            CollectionAssert.AreEqual(new[] { "s" }, lanes[4].Items.Select(r => r.id).ToArray());
        }

        [Test]
        public void UndatedRecords_CloseTheList_InALastUndatedLane_OnlyWhenSomeExist()
        {
            var lanes = Lanes(Palace());
            var last = lanes.Last();
            Assert.AreEqual(TimelineLanesRule.UndatedId, last.StopId, "the undated lane is the last");
            Assert.AreEqual("Undated", last.Label);
            CollectionAssert.AreEqual(new[] { "u" }, last.Items.Select(r => r.id).ToArray());
            Assert.AreEqual(1, lanes.Count(l => l.Items.Any(r => r.id == "u")), "an undated record sits only in the undated lane");
            var allDated = new MediaSet("poi:p", Palace().Items.Where(r => r.id != "u").ToList());
            Assert.IsFalse(Lanes(allDated).Any(l => l.StopId == TimelineLanesRule.UndatedId), "no undated record, no undated lane");
        }

        [Test]
        public void WordsFollowTheVisitor_TodayKeepsItsNameAsLabel()
        {
            var fun = Lanes(Palace(), TimeFixedRules.AudienceFun);
            Assert.AreEqual("Long ago", fun[0].Name, "Fun's own words for c. 1700");
            Assert.AreEqual("c. 1700", fun[0].Label);
            var pt = TimelineLanesRule.Lanes(Palace(), LabWallTimeFixture.Rule(), TimeFixedRules.AudienceExpert, "", LabWallTimeFixture.NowYear, "pt", "Sem data");
            Assert.AreEqual("Hoje", pt[5].Label);
        }

        [Test]
        public void NoDatedRecordOrNoSetOrNoTime_NoLanes()
        {
            var undated = new MediaSet("poi:p", new List<MediaRecord> { new MediaRecord { id = "x" }, new MediaRecord { id = "y" } });
            Assert.IsEmpty(Lanes(undated));
            Assert.IsEmpty(Lanes(null));
            Assert.IsEmpty(TimelineLanesRule.Lanes(Palace(), null, "", "", 2026, "en"));
        }
    }
}
