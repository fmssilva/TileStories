// The wall panel's lift: parity with On tap's depth, its cap.
// PanelLiftRule (the container's, U-CL-WALL-WORLD) gives what OnTapDepthRule (the Lab's tapDepth) gives with no refit: flat 0, raised one plane capped
// at 12 cm (OT-36), layered the words' plane for the panel and each part slid by its share's difference from the words, seen at an angle.
using System;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class PanelLiftRuleTests
    {
        private static readonly TapLayerK K = OnTapDecl.LayerK;

        [TestCase("flat", 4.0)]
        [TestCase("lifted", 4.0)]
        [TestCase("lifted", 10.0)]
        [TestCase("lifted", 30.0)]
        [TestCase("layered", 4.0)]
        [TestCase("layered", 30.0)]
        public void ThePanelsPlane_IsOnTapsDepth(string pick, double cellCm)
        {
            var lab = OnTapDepthRule.Of(pick, default, 0, 0, 0, 1, null, K, cellCm);
            var lift = PanelLiftRule.Of(pick);
            Assert.AreEqual(lab.Z, PanelLiftRule.PlaneCm(lift, cellCm, OnTapDecl.LiftMaxCm), 1e-9, "the plane");
            Assert.AreEqual(lab.WordsZ, PanelLiftRule.PanelCm(lift, cellCm, OnTapDecl.LiftMaxCm, K.Words), 1e-9, "the panel (the words' plane)");
        }

        [TestCase(4.0, 20.0)]
        [TestCase(30.0, -35.0)]
        public void ALayeredPart_SlidesByItsPlanesDifferenceFromTheWords(double cellCm, double seenDeg)
        {
            var lab = OnTapDepthRule.Of("layered", default, 0, 0, 0, 1, null, K, cellCm);
            double k = Math.Tan(seenDeg * Math.PI / 180);
            Assert.AreEqual(-(lab.PicZ - lab.WordsZ) * k, PanelLiftRule.ShiftPx(PanelLift.Layered, cellCm, OnTapDecl.LiftMaxCm, K.Words, K.Pic, 1, seenDeg, 1e6), 1e-9, "the picture");
            Assert.AreEqual(-(lab.BtnsZ - lab.WordsZ) * k, PanelLiftRule.ShiftPx(PanelLift.Layered, cellCm, OnTapDecl.LiftMaxCm, K.Words, K.Btns, 1, seenDeg, 1e6), 1e-9, "the buttons");
        }

        [Test]
        public void ARaisedPanel_StopsAtItsCap_AndAShiftAtItsMaxPx()
        {
            Assert.AreEqual(10, PanelLiftRule.PanelCm(PanelLift.Raised, 10, 12, 1), 1e-9, "10 cm under the cap");
            Assert.AreEqual(12, PanelLiftRule.PanelCm(PanelLift.Raised, 30, 12, 1), 1e-9, "30 cm stops at 12");
            Assert.AreEqual(4, PanelLiftRule.PanelCm(PanelLift.Raised, 4, double.MaxValue, 1), 1e-9, "no cap: the cell's own");
            Assert.AreEqual(0, PanelLiftRule.PanelCm(PanelLift.Flat, 30, 12, 1), "flat: on the wall");
            Assert.AreEqual(0, PanelLiftRule.ShiftPx(PanelLift.Raised, 30, 12, 0.65, 0.35, 40, 40, 12), "one plane: nothing slides");
            Assert.AreEqual(12, Math.Abs(PanelLiftRule.ShiftPx(PanelLift.Layered, 30, 12, 0.65, 0.35, 40, 40, 12)), 1e-9, "a wide angle stops at max px");
            Assert.AreEqual(PanelLift.Raised, PanelLiftRule.Of("lifted"), "the Lab's lifted is raised");
        }
    }
}
