using NUnit.Framework;
using TileStories.LookKit;

namespace TileStories.Editor.Tests
{
    // The path line fits whole names only.
    [Category("Services")]
    public class PathCrumbFitRuleTests
    {
        private const float Parts = 154f, Sep = 10f, Dots = 14f, Home = 38f;

        [Test]
        public void AllWhole_WhenTheyFit()
        {
            var f = PathCrumbFitRule.Fit(Home, 40f, 40f, Dots, Sep, Parts, false);
            Assert.AreEqual(40f, f.Place);
            Assert.AreEqual(40f, f.Previous);
            Assert.IsFalse(f.Ellipsis || f.PlaceInEllipsis || f.Cut, "nothing gives way");
        }

        [Test]
        public void Place_JoinsTheEllipsis_WhenNotAllFit_AndThePreviousStaysWhole()
        {
            var f = PathCrumbFitRule.Fit(Home, 90f, 30f, Dots, Sep, Parts, false);
            Assert.IsTrue(f.PlaceInEllipsis && f.Ellipsis, "the middle name gave way to «…»");
            Assert.AreEqual(0f, f.Place);
            Assert.AreEqual(30f, f.Previous, "the previous whole");
            Assert.IsFalse(f.Cut);
        }

        [Test]
        public void Previous_EndsInEllipsis_OnlyWhenItAloneDoesNotFit()
        {
            var f = PathCrumbFitRule.Fit(Home, 90f, 140f, Dots, Sep, Parts, false);
            Assert.IsTrue(f.PlaceInEllipsis);
            Assert.AreEqual(Parts - Home - Sep - Dots - Sep, f.Previous, 0.01f);
            Assert.IsTrue(f.Cut, "ends in «…» only because it is cut");
        }

        [Test]
        public void Previous_Whole_WhenItFitsAfterTheMiddleBecame()
        {
            var f = PathCrumbFitRule.Fit(Home, 90f, 70f, Dots, Sep, Parts, true);
            Assert.IsTrue(f.PlaceInEllipsis);
            Assert.AreEqual(70f, f.Previous);
            Assert.IsFalse(f.Cut);
        }

        [Test]
        public void Base_NeverCut()
        {
            var f = PathCrumbFitRule.Fit(Home, 90f, 140f, Dots, Sep, 30f, true);
            Assert.AreEqual(Home, f.Base);
            Assert.AreEqual(0f, f.Previous, "the rest is gone, never below 0");
        }

        [Test]
        public void PreviousIsTheRoot_PlaceOnly_TakesTheRest()
        {
            var whole = PathCrumbFitRule.Fit(Home, 60f, 0f, Dots, Sep, Parts, false);
            Assert.AreEqual(60f, whole.Place);
            Assert.IsFalse(whole.Cut);
            var cut = PathCrumbFitRule.Fit(Home, 200f, 0f, Dots, Sep, Parts, false);
            Assert.AreEqual(Parts - Home - Sep, cut.Place, 0.01f);
            Assert.IsTrue(cut.Cut && !cut.PlaceInEllipsis, "the root place is never hidden in «…»");
        }

        private static float W(string s) => s.Length * 6f;

        [Test]
        public void EndsInEllipsis_StopsAtAWholeWord()
        {
            Assert.AreEqual("St George's…", PathCrumbFitRule.EndsInEllipsis("St George's Castle Hill", W, 90f));
        }

        [Test]
        public void EndsInEllipsis_ALongSingleWord_IsCutByLetters()
        {
            Assert.AreEqual("Extraordi…", PathCrumbFitRule.EndsInEllipsis("Extraordinarily", W, 60f));
        }

        [Test]
        public void EndsInEllipsis_NoRoom_IsJustTheEllipsis()
        {
            Assert.AreEqual("…", PathCrumbFitRule.EndsInEllipsis("Castle", W, 3f));
        }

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
