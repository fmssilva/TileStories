using System.Linq;
using NUnit.Framework;
using TileStories.Guide;

namespace TileStories.Editor.Tests
{
    // FitChipsRule (LY2-36, DC-283): the first always, then the shortest that fit whole; never a cut one.
    [Category("Guide")]
    public class FitChipsRuleTests
    {
        [Test]
        public void TheFirstAlwaysStands_EvenWiderThanTheLine()
        {
            CollectionAssert.AreEqual(new[] { 0 }, FitChipsRule.Pick(new[] { 500f, 40f }, 300f, 8f, 3));
        }

        [Test]
        public void AfterTheFirst_TheShortestFirst_WhileTheyFitWhole()
        {
            // line 300: first 100, 60 sorts first (168), then 90 (266); that is `most`
            Assert.AreEqual(new[] { 0, 3, 1 }, FitChipsRule.Pick(new[] { 100f, 90f, 150f, 60f }, 300f, 8f, 3).ToArray());
        }

        [Test]
        public void ALongerOneThatDoesNotFit_IsLeftOut_AndAShorterLaterOneTakesItsPlace()
        {
            Assert.AreEqual(new[] { 0, 2 }, FitChipsRule.Pick(new[] { 150f, 200f, 100f }, 270f, 8f, 3).ToArray());
        }

        [Test]
        public void NeverMoreThanMost_AndNothingForNoCandidates()
        {
            Assert.AreEqual(2, FitChipsRule.Pick(new[] { 10f, 10f, 10f, 10f }, 500f, 8f, 2).Count);
            Assert.IsEmpty(FitChipsRule.Pick(new float[0], 500f, 8f, 3));
        }
    }
}
