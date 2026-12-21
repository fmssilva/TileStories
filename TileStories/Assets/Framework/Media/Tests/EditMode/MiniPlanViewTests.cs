using NUnit.Framework;
using UnityEngine;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The 360 window's geometry (MD-14, 472).
    // The mini-plan's cone polygon and a point's place on the window.
    [Category("Media")]
    public class MiniPlanViewTests
    {
        private static readonly Vector2 Centre = new Vector2(50f, 50f);
        private const float Radius = 40f;

        [Test]
        public void TheCone_StartsAtTheViewer_ItsArcRunsClockwiseFromFromToTo_AtTheRadius()
        {
            var (from, to) = PanoramaPlanRule.Cone(0f, 0f, 90f);
            var cone = TsMiniPlan.ConePolygon(from, to, Centre, Radius);
            Assert.AreEqual(Centre, cone[0], "the cone's tip is the viewer");
            for (int i = 1; i < cone.Count; i++) Assert.AreEqual(Radius, Vector2.Distance(cone[i], Centre), 1e-3f, "every arc point on the ring");
            Assert.Less(cone[1].x, Centre.x, "it starts left of north (315)");
            Assert.Greater(cone[cone.Count - 1].x, Centre.x, "and ends right of it (45)");
            var middle = cone[1 + (cone.Count - 2) / 2];
            Assert.AreEqual(Centre.x, middle.x, 1e-3f, "a view at the wall's north looks straight up the plan");
            Assert.Less(middle.y, Centre.y);
        }

        [Test]
        public void TheCone_FollowsTheYaw_AndAcrossNorthStaysItsOwnWidth()
        {
            var (from, to) = PanoramaPlanRule.Cone(30f, 60f, 40f);
            var cone = TsMiniPlan.ConePolygon(from, to, Centre, Radius);
            var middle = cone[1 + (cone.Count - 2) / 2];
            Assert.AreEqual(TsMiniPlan.At(Centre, Radius, 90f).x, middle.x, 0.5f, "north 30 + yaw 60 = due east on the plan");
            var wrap = PanoramaPlanRule.Cone(350f, 0f, 40f);
            var across = TsMiniPlan.ConePolygon(wrap.From, wrap.To, Centre, Radius);
            float span = Vector2.SignedAngle(across[1] - Centre, across[across.Count - 1] - Centre);
            Assert.AreEqual(40f, Mathf.Abs(span), 0.5f, "across north the cone keeps its 40 degrees, never the long way round");
        }

        [Test]
        public void APoint_WhereTheViewLooks_IsTheWindowsMiddle_RightIsRight_UpIsUp_BehindIsNone()
        {
            var view = new PanoramaViewState(20f, 5f, 70f);
            var middle = PanoramaViewRule.ScreenOf(view, 1.4f, 20f, 5f);
            Assert.IsNotNull(middle);
            Assert.AreEqual(0.5f, middle.Value.x, 1e-4f);
            Assert.AreEqual(0.5f, middle.Value.y, 1e-4f);
            Assert.Greater(PanoramaViewRule.ScreenOf(view, 1.4f, 30f, 5f).Value.x, 0.5f, "a point to the right sits right of the middle");
            Assert.Less(PanoramaViewRule.ScreenOf(view, 1.4f, 20f, 15f).Value.y, 0.5f, "a point above sits higher");
            Assert.IsNull(PanoramaViewRule.ScreenOf(view, 1.4f, 200f, 5f), "behind the viewer: not on the window");
            var edge = PanoramaViewRule.ScreenOf(view, 1f, 20f, 5f + 35f);
            Assert.AreEqual(0f, edge.Value.y, 1e-3f, "half the field of view up = the window's top edge");
        }
    }
}
