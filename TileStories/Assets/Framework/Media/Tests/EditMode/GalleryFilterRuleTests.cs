using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // GalleryFilterRule (MD-05, 111, 128, 131, 149, 327, 348, 448, 449): the kinds a set has in the kit's order, the one filter (kind, period,
    // order), a record with no `when` only under all time, the three orders; the item page's list reads the same filter (CarouselRule).
    [Category("Media")]
    public class GalleryFilterRuleTests
    {
        private static string[] Ids(System.Collections.Generic.IEnumerable<MediaRecord> rs) => rs.Select(r => r.id).ToArray();

        private static string[] Apply(GalleryFilter f) => Ids(GalleryFilterRule.Apply(GalleryFixtures.Set(), f, GalleryFixtures.Time(), 2026));

        [Test]
        public void Kinds_AreThePresentOnes_InTheKitsOrder()
        {
            var kinds = GalleryFilterRule.Kinds(GalleryFixtures.Set(), MediaKitDefaults.KindsOrder);
            CollectionAssert.AreEqual(new[] { "model", "animation", "then_now", "picture", "video" }, kinds.Select(k => k.Kind).ToArray());
            CollectionAssert.AreEqual(kinds, MediaKindsRule.Counts(GalleryFixtures.Set(), MediaKitDefaults.KindsOrder), "one source: MediaKindsRule");
        }

        [Test]
        public void TheKindFilter_NeedsTwoKinds_AndTheTimeline_ThreeDatedRecords()
        {
            var time = GalleryFixtures.Time();
            Assert.IsTrue(GalleryFilterRule.ShowsKindFilter(GalleryFixtures.Set()));
            var photos = new MediaSet("poi:p", new[] { new MediaRecord { id = "a" }, new MediaRecord { id = "b" } });
            Assert.IsFalse(GalleryFilterRule.ShowsKindFilter(photos), "one kind: no filter");
            Assert.IsFalse(GalleryFilterRule.ShowsKindFilter(null));
            Assert.IsTrue(GalleryFilterRule.HasTimeline(GalleryFixtures.Set(), time), "m1, m2 and m5 are dated");
            var two = new MediaSet("poi:p", GalleryFixtures.Set().Items.Take(2).ToList());
            Assert.IsFalse(GalleryFilterRule.HasTimeline(two, time), "two dated: no Timeline");
        }

        [Test]
        public void AllAndAKind_AnimationsIsOnlyAFilter_AndASingleItemStaysItsOwnList()
        {
            CollectionAssert.AreEqual(new[] { "m1", "m2", "m3", "m4", "m5" }, Apply(new GalleryFilter()), "All = no kind: the set's order");
            CollectionAssert.AreEqual(new[] { "m2" }, Apply(new GalleryFilter { Kind = "video" }));
            CollectionAssert.AreEqual(new[] { "m3" }, Apply(new GalleryFilter { Kind = "animation" }), "Animations: a filter like the others");
            CollectionAssert.AreEqual(new[] { "m4" }, Apply(new GalleryFilter { Kind = "then_now" }));
            Assert.IsEmpty(Apply(new GalleryFilter { Kind = "audio" }));
            Assert.IsEmpty(GalleryFilterRule.Apply(null, null, null, 0));
        }

        [Test]
        public void ByStop_AStopTagAndASpanFit_ARecordWithNoWhenNever_AMomentOnlyItsOwnMoment()
        {
            CollectionAssert.AreEqual(new[] { "m1", "m2" }, Apply(new GalleryFilter { Period = GalleryFixtures.Stop("s1755") }),
                "1755 is inside 1700-1760; m3 and m4 have no `when`; the 3D's moment needs its zoom open");
            CollectionAssert.AreEqual(new[] { "m2" }, Apply(new GalleryFilter { Period = GalleryFixtures.Stop("s1700") }), "the span only");
            Assert.IsEmpty(Apply(new GalleryFilter { Period = GalleryFixtures.Stop("s1900") }));
        }

        [Test]
        public void ByEra_TheRecordsOwnDateLiesInTheEra_FromInclusive_ToExclusive_NoWhenNever()
        {
            CollectionAssert.AreEqual(new[] { "m2" }, Apply(new GalleryFilter { Period = PeriodBarRule.Era(GalleryFixtures.Before) }), "1700-1760 is dated 1730");
            CollectionAssert.AreEqual(new[] { "m1", "m5" }, Apply(new GalleryFilter { Period = PeriodBarRule.Era(GalleryFixtures.After) }),
                "the stop 1755 starts the era; the 3D's moment 1755-1758 is inside it; m3 and m4 have no `when`");
            Assert.IsEmpty(Apply(new GalleryFilter { Period = PeriodBarRule.Era("er_gone") }), "an era the wall lacks fits nothing");
        }

        [Test]
        public void AnEraTaggedRecord_FitsAStopPeriodInsideItsEra_AndTapsOnTheSameEraAgainClearIt()
        {
            var time = GalleryFixtures.Time();
            var record = new MediaRecord { id = "e", kind = MediaRecordKinds.Picture, when = { new TimeTag { era = GalleryFixtures.After } } };
            Assert.IsTrue(GalleryFilterRule.Fits(record, GalleryFixtures.Stop("s1900"), time), "1900 is in the era after 1755");
            Assert.IsFalse(GalleryFilterRule.Fits(record, GalleryFixtures.Stop("s1700"), time));
            Assert.IsTrue(GalleryFilterRule.Fits(record, PeriodBarRule.Era(GalleryFixtures.After), time), "dated by the era's start");
            var once = PeriodBarRule.Tap(new GalleryFilter(), PeriodBarRule.Era(GalleryFixtures.After));
            Assert.AreEqual(GalleryFixtures.After, once.Period.era);
            Assert.IsNull(PeriodBarRule.Tap(once, PeriodBarRule.Era(GalleryFixtures.After)).Period, "the same era again = all time");
            Assert.IsNotNull(PeriodBarRule.Tap(once, PeriodBarRule.Era(GalleryFixtures.Before)).Period, "another era replaces it");
        }

        [Test]
        public void ByMoment_TheStopTaggedPhotoOf1755_ShowsUnderTheQuakeMoment_AndTheOtherZoomStopIsNotIt()
        {
            CollectionAssert.AreEqual(new[] { "m1", "m2", "m5" }, Apply(new GalleryFilter { Period = GalleryFixtures.Moment(GalleryFixtures.Z0940) }),
                "m1 (stop 1755) and m2 (1700-1760) fit the moment's year; m5 fits its own zoom stop");
            CollectionAssert.AreEqual(new[] { "m1", "m2" }, Apply(new GalleryFilter { Period = GalleryFixtures.Moment(GalleryFixtures.Z1000) }),
                "the 3D is at 09:40, not at 10:00");
        }

        [Test]
        public void AUnreadablePeriod_FitsNothing_AndNoPeriodFitsEverythingDatedOrNot()
        {
            Assert.IsTrue(GalleryFilterRule.Fits(new MediaRecord(), null, GalleryFixtures.Time()), "all time");
            Assert.IsFalse(GalleryFilterRule.Fits(GalleryFixtures.Set().Items[0], new TimeTag { axis = "years", from = "1700", to = "1760" }, GalleryFixtures.Time()),
                "an era-shaped period waits for the Time/Words port (MD-349)");
            Assert.IsFalse(GalleryFilterRule.Fits(GalleryFixtures.Set().Items[0], GalleryFixtures.Stop("s_gone"), GalleryFixtures.Time()), "a stop Time does not have");
        }

        [Test]
        public void TheThreeOrders_StoryOldestNewest_UndatedAfterInTheAuthorsOrder()
        {
            CollectionAssert.AreEqual(new[] { "m1", "m2", "m3", "m4", "m5" }, Apply(new GalleryFilter { Order = GalleryFilterRule.Story }));
            CollectionAssert.AreEqual(new[] { "m2", "m1", "m5", "m3", "m4" }, Apply(new GalleryFilter { Order = GalleryFilterRule.Oldest }),
                "1700, 1755, 1755 (a tie keeps the author's order), then the undated");
            CollectionAssert.AreEqual(new[] { "m5", "m1", "m2", "m3", "m4" }, Apply(new GalleryFilter { Order = GalleryFilterRule.Newest }),
                "the dated ones reversed, the undated after in the author's order");
            CollectionAssert.AreEqual(new[] { "m2", "m1" }, Apply(new GalleryFilter { Order = GalleryFilterRule.Oldest, Period = GalleryFixtures.Stop("s1755") }),
                "a period and an order together");
        }

        [Test]
        public void IsAll_IsNoKindAndNoPeriod_TheOrderDoesNotCount()
        {
            Assert.IsTrue(GalleryFilterRule.IsAll(null));
            Assert.IsTrue(GalleryFilterRule.IsAll(new GalleryFilter { Order = GalleryFilterRule.Newest }));
            Assert.IsFalse(GalleryFilterRule.IsAll(new GalleryFilter { Kind = "video" }));
            Assert.IsFalse(GalleryFilterRule.IsAll(new GalleryFilter { Period = GalleryFixtures.Stop("s1755") }));
        }

        [Test]
        public void TheItemPagesList_IsTheSameFilter()
        {
            var f = new GalleryFilter { Period = GalleryFixtures.Stop("s1755"), Order = GalleryFilterRule.Oldest };
            CollectionAssert.AreEqual(new[] { "m2", "m1" }, CarouselRule.ListFor(GalleryFixtures.Set(), f, true, GalleryFixtures.Time(), 2026));
            Assert.AreEqual(5, CarouselRule.ListFor(GalleryFixtures.Set(), f, false, GalleryFixtures.Time(), 2026).Count, "from anywhere but a gallery: All");
        }

        // U-MD4b (MD-637, MD-388): the Field-button's words; the formats are the words table's, here plain stand-ins
        [Test]
        public void Summary_LeadIsTheKindAndTheCount_RestIsThePeriod_TheDockAddsAllTimeAndTheWall()
        {
            Assert.AreEqual(("All | 12", ""), GalleryFilterRule.Summary("{0} | {1}", "All", 12, "", false, "{0} | dot {1}", "all time", 6), "the screen: no period, no rest");
            Assert.AreEqual(("Animations | 3", "1755"), GalleryFilterRule.Summary("{0} | {1}", "Animations", 3, "1755", false, "{0} | dot {1}", "all time", 6));
            Assert.AreEqual(("All | 12", "all time | dot 6"), GalleryFilterRule.Summary("{0} | {1}", "All", 12, "", true, "{0} | dot {1}", "all time", 6), "the dock (md-02)");
            Assert.AreEqual(("All | 4", "1755 | dot 6"), GalleryFilterRule.Summary("{0} | {1}", "All", 4, "1755", true, "{0} | dot {1}", "all time", 6), "the dock: the period in place of all time");
        }

        // U-MD4b: the records with a place on the wall, read the way the item page's bar reads it (CommonSlotsRule.HasWallPlace)
        [Test]
        public void OnWall_CountsTheRecordsThatSayWhereTheyGoInTheWorld()
        {
            var set = new MediaSet("poi:p", new List<MediaRecord>
            {
                new MediaRecord { id = "a", world = { verb = MediaWorldVerbs.Fit } }, new MediaRecord { id = "b" }, new MediaRecord { id = "c", world = { verb = MediaWorldVerbs.Float } },
            });
            Assert.AreEqual(2, GalleryFilterRule.OnWall(set));
            Assert.AreEqual(0, GalleryFilterRule.OnWall(null));
            Assert.IsTrue(CommonSlotsRule.HasWallPlace(set.Items[0]) && !CommonSlotsRule.HasWallPlace(set.Items[1]), "one reader for both");
        }
    }
}
