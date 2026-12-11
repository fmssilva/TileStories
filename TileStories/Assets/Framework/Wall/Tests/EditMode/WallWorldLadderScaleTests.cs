using System.Linq;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The world's class table, ladder, scale and panel state (src/world/world.js D.wall.world, WORLD_LADDER, wall-panel.js wpReachPx,
    // wpLineWidth, wpMoved, wpHome; WC-W0): the Lab's own table and answers, then each rule alone
    [Category("Wall")]
    public class WallWorldLadderScaleTests
    {
        [Test]
        public void TheClassTable_IsTheLabs_RowByRow_InTheTablesOrder()
        {
            Assert.AreEqual(LabWorldExpected.Classes.Select(r => r.Key), WorldClasses.All.Select(c => c.Key));
            foreach (var r in LabWorldExpected.Classes)
            {
                var c = WorldClasses.Of(r.Key);
                Assert.AreEqual(r.Cap, c.TurnCap, r.Key + " cap");
                Assert.AreEqual(r.Cm, c.Cm, r.Key + " cm");
                Assert.AreEqual(r.Min, c.Min?.Value, r.Key + " min");
                Assert.AreEqual(r.Max, c.Max?.Value, r.Key + " max");
                if (r.Min != null) Assert.AreEqual(r.MinUnit == "%" ? WorldUnit.Percent : WorldUnit.Px, c.Min.Value.Unit, r.Key + " min unit");
                if (r.Max != null) Assert.AreEqual(r.MaxUnit == "%" ? WorldUnit.Percent : WorldUnit.Px, c.Max.Value.Unit, r.Key + " max unit");
                Assert.AreEqual(r.Hide, c.Hide.ToString().ToLowerInvariant(), r.Key + " hide");
                Assert.AreEqual(r.LineCm, c.LineCm, r.Key + " line");
            }
            foreach (var n in LabWorldExpected.ClassNames)
            {
                var c = WorldClasses.Of(n[0]);
                Assert.AreEqual((n[1], n[2]), (c.Name, c.Who), n[0]);
            }
            Assert.IsNull(WorldClasses.Of("nothing"));
        }

        [Test]
        public void TheLadder_EveryPair_TheLabsAnswer_AndWhoGivesWayToWhom()
        {
            foreach (var t in LabWorldExpected.Ladder)
                Assert.AreEqual(t[2] == "yes", PriorityLadder.GivesWay(t[0], t[1]), t[0] + " to " + t[1]);
            foreach (var t in LabWorldExpected.GivesWayTo) Assert.AreEqual(t[1], PriorityLadder.GivesWayTo(t[0]), t[0]);
            Assert.IsTrue(PriorityLadder.GivesWay(WorldClasses.Label, WorldClasses.Panel), "a label gives way to the open panel");
            Assert.IsTrue(PriorityLadder.GivesWay(WorldClasses.Marker, WorldClasses.Azu));
            Assert.IsFalse(PriorityLadder.GivesWay(WorldClasses.Panel, WorldClasses.Marker), "the panel never gives way to a marker");
            Assert.IsFalse(PriorityLadder.GivesWay(WorldClasses.Marker, WorldClasses.Marker), "the same step: the level decides");
        }

        [Test]
        public void TheLadder_PanelAzuMarkersLabels_LinesAndPatchesNeverMove_AMarkersStepIs2()
        {
            Assert.AreEqual(new[] { "panel", "azu", "marker", "label" }, PriorityLadder.Steps);
            Assert.AreEqual(new[] { 0, 1, 2, 3, -1, -1, -1 }, WorldClasses.All.Select(c => PriorityLadder.StepOf(c.Key)));
            Assert.AreEqual("never moves", PriorityLadder.GivesWayTo(WorldClasses.Line));
            Assert.IsFalse(PriorityLadder.GivesWay(WorldClasses.Marker, WorldClasses.Line), "nobody gives way to a line");
            Assert.IsFalse(PriorityLadder.GivesWay(WorldClasses.Line, WorldClasses.Panel), "a line is off the ladder: it never gives way either");
            Assert.AreEqual(2, new WorldOccupant(WorldClasses.Marker, new SpotBox(0, 0, 1, 1)).Step);
        }

        [Test]
        public void AmongMarkers_TheLowerPriorityGivesWay_ATieGivesWayToNobody()
        {
            Assert.AreEqual(-1, PriorityLadder.WhoYields(3, 1), "level rank 3 (lower priority) yields to rank 1");
            Assert.AreEqual(1, PriorityLadder.WhoYields(1, 3));
            Assert.AreEqual(0, PriorityLadder.WhoYields(2, 2));
        }

        [Test]
        public void ReachWidthAndDistance_TheLabsAnswers_AndTheConversions()
        {
            foreach (var s in LabWorldExpected.Scales())
            {
                double pxcm = ScreenScale.PxPerCm(s.UnitsPerCm, s.FrameW, s.PlaneW);
                Assert.AreEqual(s.PxPerCm, pxcm, 1e-6);
                if (s.Kind == "reach")
                {
                    Assert.AreEqual(s.Reach, ScreenScale.ReachPx(s.LineCm, pxcm), 1e-6, "reach of " + s.LineCm + " cm at " + pxcm);
                    Assert.AreEqual(s.Distance, ScreenScale.DistanceM(s.DistanceW, pxcm), 1e-6, "distance at " + pxcm);
                }
                else Assert.AreEqual(s.Width, ScreenScale.LineWidthPx(s.LineCm, s.Min, pxcm), 1e-6, "line " + s.LineCm + " cm min " + s.Min);
            }
        }

        [Test]
        public void TheConversions_CmMPx_AndTheDefaultReach()
        {
            Assert.AreEqual(0.6, ScreenScale.CmToM(60), 1e-12);
            Assert.AreEqual(60, ScreenScale.MToCm(0.6), 1e-12);
            Assert.AreEqual(120, ScreenScale.CmToPx(60, 2));
            Assert.AreEqual(30, ScreenScale.PxToCm(60, 2));
            Assert.AreEqual(0, ScreenScale.PxToCm(60, 0), "no scale: 0, no division by zero");
            Assert.AreEqual(120, ScreenScale.ReachPx(60, 2));
            Assert.AreEqual(120, ScreenScale.ReachPx(0, 2), "no Line at most: 60 cm");
            Assert.AreEqual(120, ScreenScale.ReachPx(null, 2));
            Assert.AreEqual(6, ScreenScale.LineWidthPx(10, 1, 3), "never wider than 6 px");
            Assert.AreEqual(1, ScreenScale.LineWidthPx(0.1, 1, 1), "never under its minimum");
        }

        [Test]
        public void TheDistanceAndTheSize_AreEachOthersInverse()
        {
            double pxcm = 390 * 0.48 / 60;           // 60 cm take 48 % of 390 px: that is 1 m
            Assert.AreEqual(1.0, ScreenScale.DistanceM(390, pxcm), 0.001);
            Assert.AreEqual(0.48, WorldSizeRule.Frac(60, ScreenScale.DistanceM(390, pxcm)), 1e-9);
        }

        [Test]
        public void ThePanelsState_Moved_OnlyByADragOrAPinch_HomeResetsIt()
        {
            var st = new WallPanelState { Place = "ribeira_palace", Side = "r" };
            Assert.IsFalse(st.Moved);
            st.Dx = 0.4;
            Assert.IsFalse(st.Moved, "under half a px: still home");
            st.Dx = 12;
            Assert.IsTrue(st.Moved);
            st.Home();
            Assert.IsFalse(st.Moved);
            st.Zoom = 1.004;
            Assert.IsFalse(st.Moved);
            st.Zoom = 1.2;
            Assert.IsTrue(st.Moved, "a pinch alone moves it");
            st.Home();
            Assert.AreEqual((0d, 0d, 1d), (st.Dx, st.Dy, st.Zoom));
            Assert.AreEqual("r", st.Side, "home keeps the side the solver gave it");
            Assert.AreEqual((0.6, 3d, 1d), (WallPanelState.ClampZoom(0.1), WallPanelState.ClampZoom(9), WallPanelState.ClampZoom(1)));
        }

        // U-DC21 (W10): the Azu class is live -- Azu's own cell (guide.json azu.world, read and saved with guide.json) wins over the wall's
        // and the App tab's rows, the class's defaults under them; on the ladder he gives way to the open panel and the markers to him
        [Test]
        public void TheAzuClass_IsLive_HisOwnCellInGuideJson_WinsOverTheLevels()
        {
            var guide = WallDataFileMap.NodeFiles.First(f => f.Path == "guide.json");
            Assert.IsTrue(guide.Keys.Any(k => k.FileKey == "azu"), "guide.json reads and saves azu");
            var doc = new TileStories.Data.GuideDocument();
            Assert.IsNotNull(doc.azu.world, "his cell, empty by default");
            Assert.IsTrue(doc.azu.world.IsEmpty, "empty: everything inherits");
            var wall = new TileStories.Data.WorldDocument();
            wall.classes.azu.size_cm = 20;
            Assert.AreEqual(20, WorldClassResolver.Of(WorldClasses.Azu, doc.azu.world, wall).Cm, "the wall's row");
            doc.azu.world.size_cm = 25;
            Assert.AreEqual(25, WorldClassResolver.Of(WorldClasses.Azu, doc.azu.world, wall).Cm, "his own cell wins");
            var plain = WorldClassResolver.Of(WorldClasses.Azu);
            Assert.AreEqual((15d, 64d, 96d, WorldTurnMode.Face, WorldHide.Hide), (plain.Cm.Value, plain.Min.Value.Value, plain.Max.Value.Value, plain.TurnMode, plain.Hide));
            Assert.IsTrue(PriorityLadder.GivesWay(WorldClasses.Azu, WorldClasses.Panel), "Azu gives way to the open panel");
            Assert.IsTrue(PriorityLadder.GivesWay(WorldClasses.Marker, WorldClasses.Azu), "the markers to Azu");
        }
    }
}
