using NUnit.Framework;
using UnityEngine;
using TileStories.LookKit;

namespace TileStories.Editor.Tests
{
    // The one fade owner (U-MD2a, MD-65/170/306/382): which edges fade, the strip's width, the ink never denser than its ground, the mask.
    [Category("Services")]
    public class FadeEdgeRuleTests
    {
        private static readonly Color Cream = new(0.957f, 0.937f, 0.902f, 0.82f);

        [TestCase(0f, 300f, 900f, FadeEdges.End)]
        [TestCase(300f, 300f, 900f, FadeEdges.Both)]
        [TestCase(600f, 300f, 900f, FadeEdges.Start)]
        [TestCase(0f, 300f, 300f, FadeEdges.None)]
        [TestCase(0.5f, 300f, 300.5f, FadeEdges.None)]
        public void TheEdges_AreTheOnesWithMoreContent_WithAPointOfSlack(float scroll, float viewport, float content, FadeEdges want) =>
            Assert.AreEqual(want, FadeEdgeRule.Edges(scroll, viewport, content));

        [Test]
        public void TheWidth_IsTheComponentsOwn_ElseTheStrips28()
        {
            Assert.AreEqual(28f, TileStories.Services.KitTheme.Number("--ts-fade-strip"), "the strip's width is the theme's (U-CL A5)");
            Assert.AreEqual(28f, FadeEdgeRule.Width(0f, 28f));
            Assert.AreEqual(40f, FadeEdgeRule.Width(40f, 28f));
            Assert.AreEqual(FadeMode.Mask, FadeEdgeRule.ModeOver(true), "over glass or the camera the content fades");
            Assert.AreEqual(FadeMode.Ink, FadeEdgeRule.ModeOver(false), "over a plain ground a band of it does");
        }

        [Test]
        public void TheInk_IsTheGroundAtItsOwnAlpha_AtTheEdge_ClearInward_NeverDenser()
        {
            var o = FadeEdgeRule.Ink(Cream, FadeEdges.End, 300f, 28f, true);
            Assert.IsTrue(o.Across);
            Assert.AreEqual(0.82f, FadeRule.ColourAt(o.Stops, 300f).a, 1e-4f, "the ground's own alpha at the edge");
            Assert.AreEqual(0f, FadeRule.ColourAt(o.Stops, 272f).a, 1e-4f, "clear 28 pt in");
            Assert.AreEqual(0f, FadeRule.ColourAt(o.Stops, 0f).a, 1e-4f, "nothing at the other end");
            for (float x = 0f; x <= 300f; x += 1f)
                Assert.LessOrEqual(FadeRule.ColourAt(o.Stops, x).a, Cream.a + 1e-4f, "never denser than the ground, at " + x);
            Assert.AreEqual(Cream.r, FadeRule.ColourAt(o.Stops, 300f).r, 1e-4f, "the ground's colour");
        }

        [Test]
        public void TheInk_OfBothEdges_FadesBoth_AndOfNone_IsEmpty()
        {
            var both = FadeEdgeRule.Ink(Cream, FadeEdges.Both, 300f, 28f, false);
            Assert.AreEqual(0.82f, FadeRule.ColourAt(both.Stops, 0f).a, 1e-4f);
            Assert.AreEqual(0.82f, FadeRule.ColourAt(both.Stops, 300f).a, 1e-4f);
            Assert.AreEqual(0f, FadeRule.ColourAt(both.Stops, 150f).a, 1e-4f, "the middle is clear");
            Assert.IsFalse(both.Across);
            Assert.AreEqual(0, FadeEdgeRule.Ink(Cream, FadeEdges.None, 300f, 28f, true).Stops.Count);
        }

        [Test]
        public void TheMask_IsTheContentsAlpha_OneInside_LinearToZeroAtAFadingEdge()
        {
            Assert.AreEqual(0.5f, FadeEdgeRule.AlphaAt(286f, 300f, FadeEdges.End, 28f), 1e-4f);
            Assert.AreEqual(1f, FadeEdgeRule.AlphaAt(100f, 300f, FadeEdges.End, 28f));
            Assert.AreEqual(0f, FadeEdgeRule.AlphaAt(300f, 300f, FadeEdges.End, 28f), 1e-4f);
            Assert.AreEqual(0.25f, FadeEdgeRule.AlphaAt(7f, 300f, FadeEdges.Both, 28f), 1e-4f);
            Assert.AreEqual(1f, FadeEdgeRule.AlphaAt(7f, 300f, FadeEdges.End, 28f), "a side with no more content stays solid");
        }
    }
}
