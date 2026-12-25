// The kit mini-plan's Wall form: Fit and the cone's reach.
// The wall bar across the tile (a far wider wall too; the visitor to scale, at the edge with an arrow when off), dots a gap apart, the scale = the 1 m bar's length; the cone reaches the nearest wall (U-WC2-8e).
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class MiniPlanWallTests
    {
        private static MiniPlanWall Plan(Vector2 viewer) => new()
        {
            Segments = new List<(Vector2 A, Vector2 B)> { (Vector2.zero, new Vector2(4f, 0f)) },
            Places = new List<Vector2> { new(1f, 0f), new(3f, 0f) },
            Lit = 1,
            Viewer = viewer,
        };

        [Test]
        public void Fit_KeepsWallPlacesAndViewerInside_WallOnTop()
        {
            var box = new Rect(10f, 10f, 100f, 80f);
            var plan = Plan(new Vector2(2f, 3f));
            var fit = TsMiniPlan.Fit(plan, box);
            foreach (var p in new[] { plan.Segments[0].A, plan.Segments[0].B, plan.Places[0], plan.Viewer })
            {
                var at = fit.To(p);
                Assert.IsTrue(at.x >= box.xMin - 1e-3f && at.x <= box.xMax + 1e-3f && at.y >= box.yMin - 1e-3f && at.y <= box.yMax + 1e-3f, p + " inside the tile");
            }
            Assert.Less(fit.To(plan.Segments[0].A).y, fit.To(plan.Viewer).y, "the wall above the visitor");
            Assert.AreEqual(Mathf.Min(100f / 4f, 80f / 3f), fit.Scale, 1e-3f, "one metre in px: the 1 m bar's length");
        }

        [Test]
        public void Fit_FartherVisitor_SmallerScale()
        {
            var box = new Rect(0f, 0f, 100f, 100f);
            Assert.Greater(TsMiniPlan.Fit(Plan(new Vector2(2f, 2f)), box).Scale, TsMiniPlan.Fit(Plan(new Vector2(2f, 8f)), box).Scale, "the plan stays to scale");
        }

        [Test]
        public void Fit_AFarWiderWall_SpansTheTile_TheVisitorToScale()
        {
            var box = new Rect(0f, 0f, 100f, 100f);
            var wide = new MiniPlanWall
            {
                Segments = new List<(Vector2 A, Vector2 B)> { (Vector2.zero, new Vector2(24f, 0f)) },
                Places = new List<Vector2> { new(3f, 0f), new(20f, 0f) },
                Lit = 0,
                Viewer = new Vector2(3f, 1.6f),
            };
            var fit = TsMiniPlan.Fit(wide, box);
            Assert.AreEqual(box.xMin, fit.To(wide.Segments[0].A).x, 1e-3f, "the wall bar starts at the tile's inner left");
            Assert.AreEqual(box.xMax, fit.To(wide.Segments[0].B).x, 1e-3f, "and ends at its inner right: the whole wall");
            Assert.AreEqual(box.yMin, fit.To(wide.Segments[0].A).y, 1e-3f, "on top");
            Assert.AreEqual(1.6f * 100f / 24f, fit.To(wide.Viewer).y - box.yMin, 1e-3f, "the visitor 1.6 m below it, to scale");
            var (_, off) = TsMiniPlan.ViewerAt(fit, wide.Viewer, box, 4f);
            Assert.IsFalse(off, "inside: no arrow");
        }

        [Test]
        public void ViewerAt_OffTheTile_ClampedToItsEdge_WithTheArrow()
        {
            var box = new Rect(0f, 0f, 100f, 100f);
            var plan = Plan(new Vector2(40f, 2f));
            var fit = TsMiniPlan.Fit(plan, box);
            var (at, off) = TsMiniPlan.ViewerAt(fit, plan.Viewer, box, 4f);
            Assert.IsTrue(off, "far to the side: the arrow");
            Assert.AreEqual(96f, at.x, 1e-3f, "at the tile's right edge, less the margin");
            Assert.AreEqual(fit.To(plan.Viewer).y, at.y, 1e-3f, "its depth kept");
        }

        [Test]
        public void Dots_AGapApart_NeverOnTheLitOne()
        {
            var box = new Rect(0f, 0f, 100f, 100f);
            var plan = new MiniPlanWall { Segments = new List<(Vector2 A, Vector2 B)> { (Vector2.zero, new Vector2(24f, 0f)) }, Viewer = new Vector2(12f, 5f), Lit = 4 };
            for (int i = 0; i < 36; i++) plan.Places.Add(new Vector2(i * 0.66f, 0f));
            var fit = TsMiniPlan.Fit(plan, box);
            var dots = TsMiniPlan.Dots(plan, fit, new Vector2(0f, 3f), 4f);
            var lit = fit.To(plan.Places[4]) + new Vector2(0f, 3f);
            Assert.Greater(dots.Count, 5, "the wall's places still read");
            for (int i = 0; i < dots.Count; i++)
            {
                Assert.GreaterOrEqual(Vector2.Distance(dots[i], lit), 4f, "never under the beacon");
                for (int j = i + 1; j < dots.Count; j++) Assert.GreaterOrEqual(Vector2.Distance(dots[i], dots[j]), 4f, "separate dots");
            }
        }

        [Test]
        public void Reach_IsTheNearestWall()
        {
            Assert.AreEqual(3f, TsMiniPlan.Reach(Plan(new Vector2(2f, 3f))), 1e-4f, "straight in front: its distance");
            Assert.AreEqual(5f, TsMiniPlan.Reach(Plan(new Vector2(7f, 4f))), 1e-4f, "past the wall's end: to its corner");
        }
    }
}
