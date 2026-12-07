using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The wall panel's pinch, move and double tap (PinchRule; the Lab's wall-panel.js wpGestures, WP_ZOOM 0.6-3, 320 ms)
    [Category("Services")]
    public class PinchRuleTests
    {
        [Test]
        public void TheSize_FollowsTheSpread_InsideItsLimits()
        {
            Assert.AreEqual(2, PinchRule.Zoom(1, 100, 200, 0.6, 3), 1e-9, "the fingers twice as far apart: twice the size");
            Assert.AreEqual(0.75, PinchRule.Zoom(1.5, 100, 50, 0.6, 3), 1e-9, "from the size at the gesture's start");
            Assert.AreEqual(3, PinchRule.Zoom(1, 100, 900, 0.6, 3), "at most its max");
            Assert.AreEqual(0.6, PinchRule.Zoom(1, 100, 10, 0.6, 3), "at least its min");
            Assert.AreEqual(1.2, PinchRule.Zoom(1.2, 0, 50, 0.6, 3), "no spread at the start: unchanged");
        }

        [Test]
        public void TheMove_FollowsTheFingersMiddle_AndTheDoubleTap_IsTwoTapsInsideItsTime()
        {
            Assert.AreEqual((15d, -5d), PinchRule.Move(5, 5, 100, 100, 110, 90));
            Assert.IsTrue(PinchRule.DoubleTap(1.0, 1.3));
            Assert.IsFalse(PinchRule.DoubleTap(1.0, 1.0 + PinchRule.DoubleTapSeconds), "at the window's end: two taps");
            Assert.IsFalse(PinchRule.DoubleTap(-1, 0.1), "no tap before");
        }
    }
}
