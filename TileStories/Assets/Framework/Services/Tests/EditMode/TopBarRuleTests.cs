// The top bar's surfaces (AT-65, AT-214): the Gradient solid under the row, the Page ramp, the status-bar veil, the picture switch.
using NUnit.Framework;
using TileStories.LookKit;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class TopBarRuleTests
    {
        [TestCase(42f, 6f, 48f)]
        [TestCase(0f, 6f, 0f)]
        [TestCase(float.NaN, 6f, 0f)]
        public void TheSolidReach_IsTheButtonsFoot_PlusUnder(float foot, float under, float reach) =>
            Assert.AreEqual(reach, TopBarRule.SolidTo(foot, under), 1e-4f);

        [Test]
        public void ThePageSurface_IsSolidAtItsAlpha_ThenRampsToNothing_ThroughTheKnee()
        {
            var sheet = new Color(0.98f, 0.97f, 0.95f, 0.7f);
            var stops = TopBarRule.Page(sheet, 0.94f, 48f, 22f);
            Assert.AreEqual(0.94f, FadeRule.ColourAt(stops, 0f).a, 1e-4f, "AT-65: the sheet's colour at --ts-topbar-alpha, whatever the sheet's own alpha");
            Assert.AreEqual(0.94f, FadeRule.ColourAt(stops, 47f).a, 1e-4f, "solid to the reach");
            Assert.AreEqual(0.94f * 0.55f, FadeRule.ColourAt(stops, 48f + 22f * 0.35f).a, 1e-4f, "AT-65: x 0.55 at 35 % of the ramp");
            Assert.AreEqual(0f, FadeRule.ColourAt(stops, 70f, below: false).a, 1e-4f, "nothing at the ramp's foot");
            Assert.AreEqual(sheet.r, FadeRule.ColourAt(stops, 10f).r, 1e-4f, "the sheet's own colour");
        }

        [Test]
        public void TheGradientSurface_IsSolidUnderTheWholeRow_ThenFadesThroughTheKnee()
        {
            var from = new Color(0.1f, 0.1f, 0.1f, 0.9f);
            var stops = TopBarRule.Gradient(from, 80f, 48f);
            Assert.AreEqual(0.9f, FadeRule.ColourAt(stops, 0f).a, 1e-4f, "AT-204: 90 % at the top");
            Assert.AreEqual(0.9f, FadeRule.ColourAt(stops, 47.9f).a, 1e-4f, "AT-214: the page's colour solid under the whole row (its bottom line too)");
            Assert.AreEqual(0.9f * 0.55f, FadeRule.ColourAt(stops, 48f + 32f * 0.35f).a, 1e-4f, "x 0.55 at 35 % of the ramp");
            Assert.AreEqual(0f, FadeRule.ColourAt(stops, 80f, below: false).a, 1e-4f, "clear at the bar's foot");
        }

        [TestCase(float.NaN, 0f)]
        [TestCase(-5f, 0f)]
        [TestCase(120f, 80f)]
        public void TheGradient_ClampsTheRowFoot_IntoTheBar(float rowFoot, float solid)
        {
            var stops = TopBarRule.Gradient(new Color(1f, 1f, 1f, 0.9f), 80f, rowFoot);
            Assert.AreEqual(solid, stops[1].Offset, 1e-4f, "solid to the row's foot, inside the bar");
        }

        [Test]
        public void TheVeil_FadesBehindTheStatusBarOnly_AndNoneWithoutOne()
        {
            var dark = new Color(0.05f, 0.05f, 0.04f, 0.8f);
            var stops = TopBarRule.Veil(dark, 0.38f, 24f);
            Assert.AreEqual(0.38f, FadeRule.ColourAt(stops, 0f).a, 1e-4f, "AT-65: 38 % at the top");
            Assert.AreEqual(0f, FadeRule.ColourAt(stops, 24f, below: false).a, 1e-4f, "nothing under the status bar");
            Assert.IsNull(TopBarRule.Veil(dark, 0.38f, 0f), "no status bar, no veil");
        }

        [TestCase(300f, 60f, true)]
        [TestCase(50f, 60f, false)]
        [TestCase(float.NaN, 60f, false)]
        public void TheBar_IsOverThePicture_WhileThePictureReachesPastItsFoot(float pictureBottom, float barFoot, bool over) =>
            Assert.AreEqual(over, TopBarRule.OverPicture(pictureBottom, barFoot));
    }
}
