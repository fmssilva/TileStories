using NUnit.Framework;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // DemoHandRule (DC-179, DC-218; the Lab's guide/demo-hand.js + tour-scroll.js): the approach comes from below right unless that covers
    // words or leaves the screen; the arc ends on the target; the timings; the turn within 45 degrees; the scroll's time by distance.
    [Category("Services")]
    public class DemoHandRuleTests
    {
        private static readonly Rect Phone = new Rect(0f, 0f, 390f, 844f);

        [Test]
        public void TheApproach_ComesFromBelowRight_WhenNothingIsInTheWay()
        {
            var s = DemoHandRule.Approach(new Vector2(160f, 400f), Phone);
            Assert.AreEqual(55f, s.Angle);
            Assert.AreEqual(DemoHandRule.From, Vector2.Distance(s.From, new Vector2(160f, 400f)), 1e-3f, "88 pt away");
            Assert.Greater(s.From.x, 160f);
            Assert.Greater(s.From.y, 400f);
        }

        [Test]
        public void TheApproach_PicksTheLeastCoveredSide_WhenWordsAreBelowRight()
        {
            var words = new[] { new Rect(150f, 400f, 240f, 200f) };
            var s = DemoHandRule.Approach(new Vector2(150f, 400f), Phone, words);
            Assert.AreNotEqual(55f, s.Angle);
            float covered = 0f;
            foreach (float u in new[] { 0f, 0.5f, 1f })
                covered += DemoHandRule.Overlap(DemoHandRule.Box(Vector2.Lerp(s.From, new Vector2(150f, 400f), u), s.Turn), words[0]);
            var below = DemoHandRule.Approach(new Vector2(150f, 400f), Phone);
            float coveredBelow = 0f;
            foreach (float u in new[] { 0f, 0.5f, 1f })
                coveredBelow += DemoHandRule.Overlap(DemoHandRule.Box(Vector2.Lerp(below.From, new Vector2(150f, 400f), u), below.Turn), words[0]);
            Assert.Less(covered, coveredBelow, "the chosen side covers fewer words than below right");
        }

        [Test]
        public void TheApproach_StaysOnTheScreen_AtItsEdge()
        {
            var tip = new Vector2(380f, 830f);
            var s = DemoHandRule.Approach(tip, Phone);
            Assert.Less(s.From.x, tip.x, "from the left at the right edge");
            Assert.Less(s.From.y, tip.y, "from above at the foot");
        }

        [Test]
        public void TheArc_StartsAtItsStart_EndsOnTheTip_AndBendsSideways()
        {
            var from = new Vector2(200f, 500f);
            var tip = new Vector2(150f, 420f);
            Assert.AreEqual(from, DemoHandRule.Glide(from, tip, 0f));
            Assert.AreEqual(tip, DemoHandRule.Glide(from, tip, 1f));
            var mid = DemoHandRule.Glide(from, tip, 0.5f);
            var straight = Vector2.Lerp(from, tip, DemoHandRule.OutCubic(0.5f));
            Assert.Greater(Vector2.Distance(mid, straight), 1f, "a slight arc, not a line");
            Assert.AreEqual(DemoHandRule.Bend, Vector2.Distance(DemoHandRule.Control(from, tip), (from + tip) / 2f), 1e-3f);
        }

        [Test]
        public void TheTimings_AreTheLabs()
        {
            Assert.AreEqual(0.62f, DemoHandRule.GlideS);
            Assert.AreEqual(0.12f, DemoHandRule.PressS);
            Assert.AreEqual(0.14f, DemoHandRule.UpS);
            Assert.AreEqual(0.26f, DemoHandRule.LiftS);
            Assert.AreEqual(0.25f, DemoHandRule.BetweenS);
            Assert.AreEqual(1.2f, DemoHandRule.TapS, 1e-4f, "one tap in all");
            Assert.AreEqual(DemoHandRule.MaxOpacity, DemoHandRule.GlideOpacity(0.5f), "at most 72 %");
            Assert.AreEqual(DemoHandRule.PressScale, DemoHandRule.PressScaleAt(1f));
            Assert.AreEqual(DemoHandRule.RippleFrom, DemoHandRule.RippleScale(0f), 1e-4f);
            Assert.AreEqual(1f, DemoHandRule.RippleScale(1f), 1e-4f);
            Assert.AreEqual(0f, DemoHandRule.RippleOpacity(1f), 1e-4f);
        }

        [TestCase(0f, 0.5f)]
        [TestCase(100f, 0.525f)]
        [TestCase(600f, 0.9f)]
        [TestCase(2000f, 1.2f)]
        public void AScroll_TakesItsTimeByDistance(float distance, float seconds)
        {
            Assert.AreEqual(seconds, DemoHandRule.ScrollSeconds(distance), 1e-4f);
        }

        [Test]
        public void TheTurn_PointsAlongTheWay_Within45Degrees()
        {
            Assert.AreEqual(0f, DemoHandRule.Turn(new Vector2(100f, 200f), new Vector2(100f, 100f)), 1e-3f, "from straight below: upright");
            Assert.AreEqual(-45f, DemoHandRule.Turn(new Vector2(200f, 100f), new Vector2(100f, 100f)), 1e-3f, "from the right: 0.6 x -90 = -54 -> -45");
            Assert.AreEqual(45f, DemoHandRule.Turn(new Vector2(0f, 100f), new Vector2(100f, 100f)), 1e-3f);
        }

        // MD-156: the drag form (the Best of's ring): eased in-out from start to end in DragS, whole, then fading in the lift's time
        [Test]
        public void TheDragForm_EasesAcross_StaysWhole_ThenFadesInTheLiftsTime()
        {
            var from = new Vector2(10f, 60f);
            var to = new Vector2(110f, 60f);
            Assert.AreEqual((from, 1f), DemoHandRule.Drag(from, to, 0f));
            Assert.AreEqual(60f, DemoHandRule.Drag(from, to, 0.5f).Position.x, 1e-3f, "half way at half time");
            Assert.Less(DemoHandRule.Drag(from, to, 0.25f).Position.x, 35f, "slow at first (in-out)");
            Assert.AreEqual((to, 1f), DemoHandRule.Drag(from, to, 1f));
            float half = 1f + DemoHandRule.LiftS / DemoHandRule.DragS / 2f;
            Assert.AreEqual(0.5f, DemoHandRule.Drag(from, to, half).Opacity, 1e-3f);
            Assert.AreEqual((to, 0f), DemoHandRule.Drag(from, to, 2f), "gone, resting on its end");
            Assert.AreEqual(40f, DemoHandRule.RingSize);
            Assert.AreEqual(0.55f, DemoHandRule.RingOpacity, 1e-3f, "MD-685: the ring more transparent, measured on m10_b_motion (face ~62 % sRGB = 0.55 blended linear)");
        }
    }
}
