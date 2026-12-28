// The gesture part's rules and steps, each catching its mutant.
// Swipe: the slop is a strict «past». Press: a cancel ends the drag. Pinch-pan: the spread's change about the middle, the wheel doubling.
// Hold-carry: the hold lifts on a later frame; a move past the slop before it hands the finger to the scroll and never lifts.
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class GesturePartTests
    {
        [Test]
        public void Swipe_ClaimsOnlyPastTheSlop_AndOnlyAlongItsAxis()
        {
            Assert.IsFalse(SwipeGrabRule.ClaimsPointer(new Vector2(SwipeGrabRule.Slop, 0f)), "exactly the slop: not yet");
            Assert.IsTrue(SwipeGrabRule.ClaimsPointer(new Vector2(SwipeGrabRule.Slop + 0.5f, 0f)), "just past it: claimed");
            Assert.IsFalse(SwipeGrabRule.ClaimsVertical(new Vector2(SwipeGrabRule.Slop + 5f, 2f)), "sideways is not the sheet's");
            Assert.IsTrue(SwipeGrabRule.ClaimsVertical(new Vector2(2f, -(SwipeGrabRule.Slop + 5f))), "up past the slop: the sheet's");
        }

        [Test]
        public void Press_FollowsFromTheTouch_ACancelEndsIt_ASecondFingerIsIgnored()
        {
            var press = new PressDrag(new VisualElement());
            int started = 0, ended = 0, cancelled = 0;
            Vector2 from = default, at = default;
            press.Started += _ => started++;
            press.Moved += (f, a) => { from = f; at = a; };
            press.Ended += _ => ended++;
            press.Cancelled += () => cancelled++;

            Assert.IsTrue(press.Down(1, new Vector2(10f, 20f)));
            Assert.IsFalse(press.Down(2, new Vector2(50f, 50f)), "a second finger is not this drag's");
            Assert.IsTrue(press.Move(1, new Vector2(10f, 60f)));
            Assert.AreEqual(new Vector2(10f, 20f), from, "the move is told from the touch's start");
            Assert.AreEqual(new Vector2(10f, 60f), at);
            press.Cancel();
            Assert.AreEqual(1, cancelled, "a cancel (or a lost capture) ends the drag");
            Assert.IsFalse(press.IsDragging);
            Assert.IsFalse(press.Up(1, Vector2.zero), "after the cancel the lift is nobody's");
            Assert.AreEqual(0, ended);

            Assert.IsTrue(press.Down(3, Vector2.zero), "free again");
            Assert.IsTrue(press.Up(3, Vector2.one));
            Assert.AreEqual(2, started);
            Assert.AreEqual(1, ended);

            press.Takes = () => false;
            Assert.IsFalse(press.Down(4, Vector2.zero), "a part that takes nothing now");
        }

        [Test]
        public void PinchPan_TheSpreadsChangeSinceTheLastMove_AboutTheMiddle_TheWheelDoubles()
        {
            Assert.AreEqual(1.5f, GestureRule.PinchFactor(100f, 150f), 1e-5f, "apart: bigger by the spread's change");
            Assert.AreEqual(0.5f, GestureRule.PinchFactor(100f, 50f), 1e-5f, "together: smaller");
            Assert.AreEqual(1f, GestureRule.PinchFactor(0f, 50f), "no spread yet: no change");
            Assert.AreEqual(new Vector2(20f, 40f), GestureRule.Mid(new Vector2(0f, 0f), new Vector2(40f, 80f)));
            Assert.AreEqual(50f, GestureRule.Span(Vector2.zero, new Vector2(30f, 40f)), 1e-5f);
            Assert.AreEqual(2f, GestureRule.WheelFactor(-GestureRule.WheelNotchesPerDoubling), 1e-5f, "12 notches toward you: twice");
            Assert.AreEqual(0.5f, GestureRule.WheelFactor(GestureRule.WheelNotchesPerDoubling), 1e-5f, "12 away: half");
        }

        [Test]
        public void HoldCarry_LiftsOnALaterFrameAfterTheHold_ThenCarries_AndDrops()
        {
            float now = 0f;
            var hold = new HoldCarry(new VisualElement()) { Clock = () => now };
            Vector2? lifted = null, carried = null, dropped = null;
            int taps = 0;
            float scrolled = 0f;
            hold.Lifted += a => lifted = a;
            hold.Carried += a => carried = a;
            hold.Dropped += a => dropped = a;
            hold.Tapped += () => taps++;
            hold.Scrolled += dy => scrolled += dy;

            Assert.IsTrue(hold.Down(1, new Vector2(100f, 100f)));
            hold.Move(1, new Vector2(100f + GestureRule.CarrySlop, 100f));
            Assert.IsFalse(hold.HandedOff, "exactly the slop: still a hold");
            now = GestureRule.CarryHold - 0.01f;
            hold.Tick(1);
            Assert.IsNull(lifted, "before the hold");
            now = GestureRule.CarryHold;
            hold.Tick(2);
            Assert.IsNull(lifted, "due: lifts on a later frame, so a slow frame's release lands first");
            hold.Tick(3);
            Assert.IsNotNull(lifted, "held: lifted");
            Assert.IsTrue(hold.IsCarrying);
            hold.Move(1, new Vector2(300f, 400f));
            Assert.AreEqual(new Vector2(300f, 400f), carried);
            Assert.AreEqual(0f, scrolled, "carried: the page does not scroll");
            hold.End(new Vector2(300f, 400f));
            Assert.AreEqual(new Vector2(300f, 400f), dropped);
            Assert.AreEqual(0, taps);
        }

        [Test]
        public void HoldCarry_AMovePastTheSlopBeforeTheHold_Scrolls_AndNeverLifts_AStillShortPressIsATap()
        {
            float now = 0f;
            var hold = new HoldCarry(new VisualElement()) { Clock = () => now };
            bool lifted = false;
            int taps = 0;
            float scrolled = 0f;
            hold.Lifted += _ => lifted = true;
            hold.Tapped += () => taps++;
            hold.Scrolled += dy => scrolled += dy;

            hold.Down(1, new Vector2(100f, 100f));
            hold.Move(1, new Vector2(100f, 100f - GestureRule.CarrySlop - 1f));
            hold.Move(1, new Vector2(100f, 60f));
            Assert.IsTrue(hold.HandedOff);
            Assert.AreEqual(-40f, scrolled, 1e-4f, "every move's dy goes to the scroll from the hand-off on");
            now = 2f;
            hold.Tick(1);
            hold.Tick(2);
            Assert.IsFalse(lifted, "handed off: never lifted");
            hold.End(new Vector2(100f, 60f));
            Assert.AreEqual(0, taps, "a scroll is no tap");

            hold.Down(2, Vector2.zero);
            hold.End(Vector2.zero);
            Assert.AreEqual(1, taps, "a short still press: a tap");

            hold.CanCarry = () => false;
            now = 0f;
            hold.Down(3, Vector2.zero);
            now = 1f;
            hold.Tick(10);
            hold.Tick(11);
            Assert.IsFalse(lifted, "a guide who cannot be carried is not lifted");
            Assert.IsTrue(hold.HandedOff, "his hold becomes a scroll");
        }
    }
}
