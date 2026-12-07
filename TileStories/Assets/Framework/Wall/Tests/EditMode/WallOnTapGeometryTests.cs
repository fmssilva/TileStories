// Tests for On tap's geometry: the arc
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The composed float's geometry (src/world/on-tap-compose.js tcpArc; round L2b): the arc's discs as the Lab's own functions answer
    // (LabComposeExpected, generated), the arc and the model kept clear by the solver. The line's points are WorldLineRule's
    // (WallWorldLineRuleTests: OT-94 dropped the route round the model, WP-59 the ring); the turn WallPanelTurnRule's (OT-90)
    [Category("Wall")]
    public class WallOnTapGeometryTests
    {
        [Test]
        public void TheArc_AsTheLab_UnderOrOverTheMarker_ItsBox()
        {
            foreach (var sc in LabComposeExpected.Arcs())
            {
                var arc = OnTapArcRule.Layout(new SpotPoint(sc.X, sc.Y), sc.N, 764);
                Assert.AreEqual(sc.Down, arc.Down, sc.Name);
                Assert.AreEqual(sc.BoxX, arc.Box.X, 1e-5, sc.Name);
                Assert.AreEqual(sc.BoxY, arc.Box.Y, 1e-5, sc.Name);
                Assert.AreEqual(sc.BoxW, arc.Box.W, 1e-5, sc.Name);
                Assert.AreEqual(sc.BoxH, arc.Box.H, 1e-5, sc.Name);
                Assert.AreEqual(sc.N, arc.Centres.Count);
                for (int i = 0; i < sc.N; i++)
                {
                    Assert.AreEqual(sc.Centres[2 * i], arc.Centres[i].X, 0.051, sc.Name + " x" + i);
                    Assert.AreEqual(sc.Centres[2 * i + 1], arc.Centres[i].Y, 0.051, sc.Name + " y" + i);
                    Assert.AreEqual(OnTapArcRule.RadiusPt, Math.Sqrt(Math.Pow(arc.Centres[i].X - sc.X, 2) + Math.Pow(arc.Centres[i].Y - sc.Y, 2)), 1e-9);
                }
            }
            Assert.IsNull(OnTapArcRule.Layout(new SpotPoint(0, 0), 0, 764), "no buttons, no arc");
        }

        [Test]
        public void TheArcsItems_TheRowOrRingTurnsKinds_AndTheSolverKeepsClearOfTheArcAndTheModel()
        {
            var kinds = new[] { new TapButton("then_now", "compare", "tap_then_now"), new TapButton("gallery", "gallery", "tap_gallery") };
            var row = new[] { "card", "guide", "save", "a", "b", "c" }.Select(k => new TapButton(k, "", "")).ToList();
            row[2] = new TapButton("media", "image", "tap_media", true, true, kinds);
            Assert.AreEqual(5, OnTapArcRule.Items(row, false).Count, "the row's cap");
            CollectionAssert.AreEqual(new[] { "then_now", "gallery" }, OnTapArcRule.Items(row, true).Select(b => b.Action), "Ring turn: Media's kinds take the slots");

            var band = new TileStories.Services.ScreenBand(16, 112, 374, 764, 80, null);
            var anchor = new SpotPoint(195, 420);
            var arc = OnTapArcRule.Layout(anchor, 4, band.Y1);
            var model = new SpotBox(120, 300, 60, 100);
            var own = new SpotBox(175, 405, 40, 30);
            var obs = OnTapArcRule.Obstacles(new[] { own }, arc, model);
            Assert.AreEqual(3, obs.Count);
            var spot = WorldSpotRule.Solve(anchor, 160, 90, new WorldSpotLook(), 8, 200, obs, band);
            Assert.IsNotNull(spot);
            Assert.IsFalse(WorldSpotRule.Hit(spot.Box, arc.Box, 8), "clear of the arc's box");
            Assert.IsFalse(WorldSpotRule.Hit(spot.Box, model, 8), "clear of the model's box (decided)");
            Assert.AreEqual(1, OnTapArcRule.Obstacles(null, null, model).Count);
        }
    }
}
