using System.Linq;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The world's size and turn (src/world/world.js worldSizePx, worldTurn; V9 section 2; WC-W0): the Lab's own answers for every class
    // at ten distances and two screens, and for the turn at eleven angles; then the V9 table, the 44 px minimum and the caps by hand
    [Category("Wall")]
    public class WallWorldSizeTurnRuleTests
    {
        private static WorldTurnMode ModeOf(string m) =>
            m == "cap" ? WorldTurnMode.Cap : m == "face" ? WorldTurnMode.Face : m == "up" ? WorldTurnMode.Up : m == "plane" ? WorldTurnMode.Plane : WorldTurnMode.Inherit;

        [Test]
        public void EverySize_TheLabsPx_EveryClass_DistanceAndScreen()
        {
            var all = LabWorldExpected.Sizes();
            Assert.GreaterOrEqual(all.Count, 140);
            foreach (var s in all)
            {
                var c = WorldClasses.Of(s.Class);
                double px = s.Cm.HasValue ? WorldSizeRule.PxForCm(c, s.Cm.Value, s.D, s.W) : WorldSizeRule.Px(c, s.D, s.W);
                Assert.AreEqual(s.Px, px, 1e-6, s.Class + " cm " + s.Cm + " at " + s.D + " m on " + s.W);
            }
        }

        [Test]
        public void ThePanel_V9sTable_60cmAt08m60Percent_1m48_15m32_24m20()
        {
            var p = WorldClasses.Of(WorldClasses.Panel);
            Assert.AreEqual(0.48, WorldSizeRule.Frac(60, 1.0), 0.001, "unclamped: 60 cm at 1 m");
            foreach (var (d, share) in new[] { (0.8, 0.60), (1.0, 0.48), (1.5, 0.32), (2.4, 0.20) })
                Assert.AreEqual(share, WorldSizeRule.Px(p, d, 390) / 390, 0.002, d + " m");
            Assert.AreEqual(0.60, WorldSizeRule.Px(p, 0.3, 390) / 390, 1e-9, "close up: the 60 % ceiling");
            Assert.AreEqual(0.20, WorldSizeRule.Px(p, 10, 390) / 390, 1e-9, "far: the 20 % floor");
            Assert.AreEqual(0.20, WorldSizeRule.Px(p, 10, 834) / 834, 1e-9, "a tablet: the same shares of its width");
        }

        [Test]
        public void TheMarker_NeverUnder44px_WhateverItsLevelsCm()
        {
            var m = WorldClasses.Of(WorldClasses.Marker);
            Assert.AreEqual(44, WorldSizeRule.Px(m, 5, 390), "no cm of its own: the minimum");
            Assert.AreEqual(44, WorldSizeRule.PxForCm(m, 3, 10, 390), "3 cm at 10 m is a speck: 44");
            Assert.AreEqual(WorldSizeRule.Frac(20, 0.5) * 390, WorldSizeRule.PxForCm(m, 20, 0.5, 390), 1e-9, "20 cm close up: its real size, no maximum");
            Assert.Greater(WorldSizeRule.PxForCm(m, 20, 0.5, 390), 44);
            Assert.AreEqual(44, WorldSizeRule.MinMarkerPx);
        }

        [Test]
        public void TheLimits_MaxFirstThenMin_AndAPercentIsOfTheScreensWidth()
        {
            var azu = WorldClasses.Of(WorldClasses.Azu);
            Assert.AreEqual(96, WorldSizeRule.Px(azu, 0.2, 390), "15 cm very close: the 96 px ceiling");
            Assert.AreEqual(64, WorldSizeRule.Px(azu, 8, 390), "far: the 64 px floor");
            var crossed = new WorldClassEntry("x", "X", "", WorldTurnMode.Plane, 0, 60, new WorldLimit(100, WorldUnit.Px), new WorldLimit(50, WorldUnit.Px), WorldHide.Stay);
            Assert.AreEqual(100, WorldSizeRule.Px(crossed, 1, 390), "a minimum above the maximum: the minimum wins (the Lab's order)");
            Assert.AreEqual(78, new WorldLimit(20, WorldUnit.Percent).Px(390), 1e-9);
            Assert.AreEqual(0, WorldSizeRule.Px(WorldClasses.Of(WorldClasses.Patch), 1, 390), "no cm, no limits: nothing");
            Assert.AreEqual(1, WorldSizeRule.Px(WorldClasses.Of(WorldClasses.Line), 4, 390) , 0.01, "0.4 cm at 4 m: its 1 px minimum");
        }

        [Test]
        public void TheDistance_NeverUnder5cm_AndTheContentsScaleIsItsWidthOverTheDesignWidth()
        {
            Assert.AreEqual(WorldSizeRule.Frac(60, 0.05), WorldSizeRule.Frac(60, 0), "d 0 reads as 5 cm, no division by zero");
            Assert.AreEqual(1, WorldSizeRule.DesignScale(390), 1e-9, "the phone card's 390 px design width");
            Assert.AreEqual(0.6, WorldSizeRule.DesignScale(234), 1e-9);
            Assert.AreEqual(390, WorldSizeRule.DesignWidth);
        }

        [Test]
        public void EveryTurn_TheLabsAnswer()
        {
            foreach (var t in LabWorldExpected.Turns())
            {
                double? turn;
                if (t.Class.Contains("@"))
                {
                    var parts = t.Class.Split('@');
                    turn = WallPanelTurnRule.Turn(t.Yaw, WorldTurnMode.Cap, double.Parse(parts[1]));
                }
                else
                {
                    var c = WorldClasses.Of(t.Class);
                    turn = WallPanelTurnRule.Turn(t.Yaw, c);
                    var row = LabWorldExpected.Classes.Single(r => r.Key == t.Class);
                    Assert.AreEqual(ModeOf(row.Turn), c.TurnMode, t.Class + " mode");
                }
                if (t.Turn == null) Assert.IsNull(turn, t.Class + " " + t.Yaw);
                else Assert.AreEqual(t.Turn.Value, turn.Value, 1e-9, t.Class + " yaw " + t.Yaw);
            }
        }

        [Test]
        public void ThePanelsCap_Yaw0_20_30_45_Minus60_Gives_0_20_30_30_Minus30()
        {
            var p = WorldClasses.Of(WorldClasses.Panel);
            var got = new double[] { 0, 20, 30, 45, -60 }.Select(y => WallPanelTurnRule.Turn(y, p).Value).ToArray();
            Assert.AreEqual(new double[] { 0, 20, 30, 30, -30 }, got);
            Assert.AreEqual(new double[] { 0, 0, 0, 15, -30 }, new double[] { 0, 20, 30, 45, -60 }.Select(y => WallPanelTurnRule.Seen(y, WallPanelTurnRule.Turn(y, p).Value)).ToArray(),
                "what the panel does not follow: the wall's seen angle");
            Assert.AreEqual(-30, WallPanelTurnRule.Turn(-60, WorldTurnMode.Cap, -30), "a negative cap reads as its size");
        }

        [Test]
        public void OtherModes_FaceAllTheWay_PlaneNone_InheritNoneOfItsOwn()
        {
            Assert.AreEqual(70, WallPanelTurnRule.Turn(70, WorldTurnMode.Face, 90));
            Assert.AreEqual(70, WallPanelTurnRule.Turn(70, WorldTurnMode.Up, 90));
            Assert.AreEqual(0, WallPanelTurnRule.Turn(70, WorldTurnMode.Plane, 0));
            Assert.IsNull(WallPanelTurnRule.Turn(70, WorldTurnMode.Inherit, null), "a label takes its marker's turn");
            Assert.IsTrue(WallPanelTurnRule.FacesPhone(WorldTurnMode.Cap, 90));
            Assert.IsTrue(WallPanelTurnRule.FacesPhone(WorldTurnMode.Face, null));
            Assert.IsFalse(WallPanelTurnRule.FacesPhone(WorldTurnMode.Cap, 30));
            Assert.IsFalse(WallPanelTurnRule.FacesPhone(WorldTurnMode.Plane, 0));
        }
    }
}
