using NUnit.Framework;
using TileStories.LookKit;

namespace TileStories.Editor.Tests
{
    // The path line's fit (NB-79, NB-83): all whole › place ≤ 30 % › place joins «…» › previous fades; the base never cut.
    // NB-83's phone line: 202 pt; the parts get 154 pt (the ⌄ beside them), « › » 10 pt, «…» 14 pt, «Home» 38 pt, the root place 61 pt at 30 %.
    [Category("Services")]
    public class PathCrumbFitRuleTests
    {
        private const float Line = 202f, Parts = 154f, Sep = 10f, Dots = 14f, Home = 38f;

        [Test]
        public void AllWhole_WhenTheyFit()
        {
            var f = PathCrumbFitRule.Fit(Home, 40f, 40f, Dots, Sep, Parts, false, Line);
            Assert.AreEqual(40f, f.Place);
            Assert.AreEqual(40f, f.Previous);
            Assert.IsFalse(f.Ellipsis || f.PlaceInEllipsis || f.Fade, "nothing gives way, nothing fades");
        }

        [Test]
        public void Place_CutTo30Percent_WhenThePreviousThenFitsWhole()
        {
            var f = PathCrumbFitRule.Fit(Home, 90f, 30f, Dots, Sep, Parts, false, Line);
            Assert.AreEqual(0.30f * Line, f.Place, 0.01f, "the place at its 30 % share");
            Assert.AreEqual(30f, f.Previous, "the previous whole");
            Assert.IsFalse(f.Fade);
        }

        [Test]
        public void Place_JoinsTheEllipsis_AndThePreviousFadesWhenCut()
        {
            var f = PathCrumbFitRule.Fit(Home, 90f, 140f, Dots, Sep, Parts, false, Line);
            Assert.IsTrue(f.PlaceInEllipsis && f.Ellipsis, "the place gave way to «…»");
            Assert.AreEqual(0f, f.Place);
            Assert.AreEqual(Parts - Home - Sep - Dots - Sep, f.Previous, 0.01f);
            Assert.IsTrue(f.Fade, "fades only because it is cut");
        }

        [Test]
        public void Previous_NoFade_WhenItFitsAfterThePlaceJoined()
        {
            var f = PathCrumbFitRule.Fit(Home, 90f, 70f, Dots, Sep, Parts, true, Line);
            Assert.IsTrue(f.PlaceInEllipsis);
            Assert.AreEqual(70f, f.Previous);
            Assert.IsFalse(f.Fade);
        }

        [Test]
        public void Base_NeverCut()
        {
            var f = PathCrumbFitRule.Fit(Home, 90f, 140f, Dots, Sep, 30f, true, Line);
            Assert.AreEqual(Home, f.Base);
            Assert.AreEqual(0f, f.Previous, "the rest is gone, never below 0");
        }

        [Test]
        public void PreviousIsTheRoot_PlaceOnly_TakesTheRest()
        {
            var whole = PathCrumbFitRule.Fit(Home, 60f, 0f, Dots, Sep, Parts, false, Line);
            Assert.AreEqual(60f, whole.Place);
            Assert.IsFalse(whole.Fade);
            var cut = PathCrumbFitRule.Fit(Home, 200f, 0f, Dots, Sep, Parts, false, Line);
            Assert.AreEqual(Parts - Home - Sep, cut.Place, 0.01f);
            Assert.IsTrue(cut.Fade && !cut.PlaceInEllipsis, "the root place is never hidden in «…»");
        }

        // NB-83: a long path keeps 82 pt of the previous with «Home» first (R), against 58 pt with the root place first (A, AP1)
        [Test]
        public void Nb83_LongPath_Home82_Against_Place58()
        {
            var r = PathCrumbFitRule.Fit(Home, 120f, 140f, Dots, Sep, Parts, true, Line);
            Assert.AreEqual(82f, r.Previous, 0.01f);
            var a = PathCrumbFitRule.Fit(61f, 0f, 140f, Dots, Sep, Parts, true, Line);
            Assert.AreEqual(58f, a.Previous, 1.5f);
        }

        // NB-83: keeping the place at 30 % on a long path would leave 11 pt («The ») → the place joins «…»
        [Test]
        public void Nb83_Place30Percent_WouldLeave11pt_SoItJoins()
        {
            float left = Parts - Home - Sep - 0.30f * Line - Sep - Dots - Sep;
            Assert.AreEqual(11f, left, 0.5f, "the measured case");
            var f = PathCrumbFitRule.Fit(Home, 120f, 140f, Dots, Sep, Parts, true, Line);
            Assert.IsTrue(f.PlaceInEllipsis);
            Assert.Greater(f.Previous, left);
        }

        // NB-95: no path on the card (1) or its section's page (2); from the 3rd page on (an item inside a section) it shows
        [Test]
        public void Nb95_PathShows_FromTheThirdPage()
        {
            Assert.IsFalse(PathCrumbFitRule.Shown(0), "no path");
            Assert.IsFalse(PathCrumbFitRule.Shown(1), "the card");
            Assert.IsFalse(PathCrumbFitRule.Shown(2), "the section's page");
            Assert.IsTrue(PathCrumbFitRule.Shown(3), "an item inside it");
            Assert.IsTrue(PathCrumbFitRule.Shown(20));
        }
    }
}
