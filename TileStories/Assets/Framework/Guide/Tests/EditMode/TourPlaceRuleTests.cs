// The saved place: offer, Forget after, recap, and its guide-slice round trip.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // The saved place: offer, Forget after, recap, and its guide-slice round trip.
    // TourPlaceRule on the Lab's palace tour (src/guide/saved-place.js svState, svOffer, svRecapOf), and the record through the real
    // slice store under an IsolatedVisitorState: kept in the guide slice's file, read back by a new store, cleared by New visitor.
    [Category("Guide")]
    public class TourPlaceRuleTests
    {
        private const double Day = 86400000;
        private static List<GuideStep> AtRest() => TourPlaceRule.AtRest(LabGuideFixture.PalaceSteps(), t => t == null || t.len != ShownRule.Never);

        private static TourPlace Kept(string step, string visit = "v1", long t = 0, string source = "written") =>
            new TourPlace { step = step, source = source, visit = visit, t = t };

        [Test]
        public void Offer_ThisVisitsStopFirst_ThenAnEarlierVisitsPlace_NOfM()
        {
            var steps = AtRest();
            Assert.AreEqual(12, steps.Count, "precondition: the palace's twelve steps at rest");
            var stop = TourPlaceRule.Offer(steps, "written", ("g4", 7), Kept("g2"), "v2", 0, true, "7");
            Assert.AreEqual((TourOfferKind.ThisVisit, "g4", 5, 12, 7), (stop.Kind, stop.Step, stop.N, stop.Of, stop.Word), "this visit's Stop: its step and sentence");
            Assert.IsTrue(TourPlaceRule.Offer(steps, "written", ("g4", 7), null, "v2", 0, false, "7").Offered, "Continue the tour Off: a Stop is still offered");
            var earlier = TourPlaceRule.Offer(steps, "written", null, Kept("g4", "v1", 0), "v2", 2 * Day, true, "7");
            Assert.AreEqual((TourOfferKind.EarlierVisit, "g4", 5, 0), (earlier.Kind, earlier.Step, earlier.N, earlier.Word), "an earlier visit: the step, no word");
            Assert.AreEqual(TourOfferKind.None, TourPlaceRule.Offer(steps, "written", null, Kept("g4", "v2"), "v2", 0, true, "7").Kind, "kept in this visit: the next visit's");
            Assert.AreEqual(TourOfferKind.None, TourPlaceRule.Offer(steps, "written", null, Kept("g4"), "v2", 0, false, "7").Kind, "Continue the tour Off");
            Assert.AreEqual(TourOfferKind.None, TourPlaceRule.Offer(steps, "written", null, null, "v2", 0, true, "7").Kind);
        }

        [Test]
        public void Offer_ForgottenAfterItsDays_OrChanged_AnotherSourceTheStepGoneOrTheFirst()
        {
            var steps = AtRest();
            Assert.AreEqual((1, 7, 30, 0, 7), (TourPlaceRule.Days("1"), TourPlaceRule.Days("7"), TourPlaceRule.Days("30"), TourPlaceRule.Days("never"), TourPlaceRule.Days("x")));
            TourOfferKind K(double age, string forget, string step = "g4", string source = "written") =>
                TourPlaceRule.Offer(steps, "written", null, Kept(step, "v1", 0, source), "v2", age, true, forget).Kind;
            Assert.AreEqual((TourOfferKind.EarlierVisit, TourOfferKind.Expired), (K(7 * Day, "7"), K(7 * Day + 1, "7")), "7 days, then forgotten");
            Assert.AreEqual((TourOfferKind.Expired, TourOfferKind.EarlierVisit), (K(1.5 * Day, "1"), K(29 * Day, "30")));
            Assert.AreEqual(TourOfferKind.EarlierVisit, K(400 * Day, "never"), "Never");
            Assert.AreEqual(TourOfferKind.Changed, K(Day, "7", source: "card"), "another source");
            Assert.AreEqual(TourOfferKind.Changed, K(Day, "7", step: "gone"), "its step gone");
            Assert.AreEqual(TourOfferKind.Changed, K(Day, "7", step: "g0"), "the first step: nothing to continue");
        }

        [Test]
        public void Keeps_AStepReached_NotAnIntroRecapTeaserOrTheEnd_AtRestLeavesOutNever()
        {
            var s = LabGuideFixture.PalaceSteps();
            Assert.AreEqual((false, true, false), (TourPlaceRule.Keeps(s[0]), TourPlaceRule.Keeps(s[1]), TourPlaceRule.Keeps(s[11])), "the teaser and the end are not kept");
            Assert.IsFalse(TourPlaceRule.Keeps(new GuideStep { act = "recap" }));
            s[3].tags = new ShownTags { len = ShownRule.Never };
            s.Insert(0, new GuideStep { id = "i", act = "intro" });
            Assert.AreEqual(11, TourPlaceRule.AtRest(s, t => t == null || t.len != ShownRule.Never).Count, "Never and the intro are not counted");
            var kept = TourPlaceRule.Keep(s[2], "written", "v1", 42);
            Assert.AreEqual(("g1", "written", "v1", 42L), (kept.step, kept.source, kept.visit, kept.t));
        }

        [Test]
        public void Recap_TheStepBeforesFirstSentenceOfFiveWords_InWhereWeWere()
        {
            var steps = AtRest();
            string Says(GuideStep s) => TourPlanRule.Says(s, "en", "expert", "Azu");
            Assert.AreEqual("Where we were: it was the royal home for about two hundred and fifty years, until it was lost on the first of November, 1755.",
                TourPlaceRule.Recap(steps, "g2", Says, "Where we were: {0}.", "en"), "its end mark dropped, a common first word lower-cased");
            Assert.AreEqual("Where we were: Want to see the palace as it really was.", TourPlaceRule.Recap(steps, "g4", Says, "Where we were: {0}.", "en"),
                "a name-like first word keeps its capital");
            Assert.AreEqual("", TourPlaceRule.Recap(steps, "g0", Says, "Where we were: {0}.", "en"), "no step before");
            var shortOnes = new List<GuideStep> { new GuideStep { id = "a", text = LabGuideFixture.T("Yes! Look.", "") }, new GuideStep { id = "b" } };
            Assert.AreEqual("", TourPlaceRule.Recap(shortOnes, "b", Says, "{0}", "en"), "no sentence of five words");
        }

        [Test]
        public void TheRecord_KeptInTheGuideSlicesFile_ReadBackByANewStore_ClearedByNewVisitor()
        {
            using var visitor = new IsolatedVisitorState();
            var slices = AppSaveSlices.Build();
            string key = GuideRegistrations.TourPlaceKey("painting");
            Assert.AreEqual("guide", slices.OwnerOf(key)?.Id, "the guide slice declares a place's key");
            Assert.AreEqual("guidance", slices.OwnerOf(GuideRegistrations.Visits)?.Id, "the guidance keys stay guidance's");
            var store = new SliceFileStore(visitor.Root, slices);
            store.Set(key, JsonUtility.ToJson(Kept("g4", "v1", 1234)));
            var again = new SliceFileStore(visitor.Root, AppSaveSlices.Build());
            Assert.IsTrue(again.TryGet(key, out string json), "a new store (the next launch) reads it back");
            var back = JsonUtility.FromJson<TourPlace>(json);
            Assert.AreEqual(("g4", "written", "v1", 1234L), (back.step, back.source, back.visit, back.t));
            Assert.IsTrue(Directory.GetFiles(visitor.Root, "*guide*", SearchOption.AllDirectories).Any(f => Path.GetFileNameWithoutExtension(f) == "guide"), "its own slice file");

            var cleared = VisitorReset.NewVisitor(slices, again, null);
            CollectionAssert.Contains(cleared.ToList(), "guide");
            Assert.IsFalse(again.TryGet(key, out _), "New visitor clears it");
        }
    }
}
