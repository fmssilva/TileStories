// Tests for ArSessionRule and LookAwayRule
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The AR session's states (_6.0 section 8; _4.3 F1's Lost, _4.5.1 section 4.3's walk-off) and look-away (src/world/look-away.js,
    // test12o [look])
    [Category("Wall")]
    public class WallSessionRuleTests
    {
        private static ArSessionStep S(ArSessionStatus prev, double dt, DeviceTracking device = DeviceTracking.Tracking, bool localised = false, bool front = true) =>
            ArSessionRule.Step(prev, new ArSessionInput { Dt = dt, Device = device, Localised = localised, Foreground = front });

        private static ArSessionStatus Tracking()
        {
            var s = S(null, 0.1, localised: true);
            Assert.AreEqual(ArSessionState.Tracking, s.Next.State);
            return s.Next;
        }

        [Test]
        public void Localising_UntilTheFirstLock_NothingShown_ThenTracking()
        {
            var a = S(null, 0.1);
            Assert.AreEqual((ArSessionState.Localising, false, false, TrackingHint.FindTheWall), (a.Next.State, a.ContentShown, a.WallSteady, a.Hint));
            var b = S(a.Next, 0.1, DeviceTracking.None, localised: true);
            Assert.AreEqual(ArSessionState.Localising, b.Next.State, "a lock while the device does not track is no lock");
            var c = S(b.Next, 0.1, DeviceTracking.Limited, localised: true);
            Assert.AreEqual((ArSessionState.Limited, true, true, TrackingHint.MoveSlowly), (c.Next.State, c.ContentShown, c.WallSteady, c.Hint));
            var d = S(c.Next, 0.1);
            Assert.AreEqual((ArSessionState.Tracking, TrackingHint.None), (d.Next.State, d.Hint), "back to Tracking by the device");
            Assert.IsTrue(d.Next.HadWall);
        }

        [Test]
        public void Lost_TheContentFadesAfter1S_ThenRelocalising_WallStepsWaitUntilTheLock()
        {
            var lost = S(Tracking(), 0.1, DeviceTracking.None);
            Assert.AreEqual((ArSessionState.Lost, true, false, TrackingHint.None), (lost.Next.State, lost.ContentShown, lost.WallSteady, lost.Hint));
            var at09 = S(lost.Next, 0.9, DeviceTracking.None);
            Assert.IsTrue(at09.ContentShown, "0.9 s lost: still shown");
            var at10 = S(at09.Next, 0.1, DeviceTracking.None);
            Assert.AreEqual((false, TrackingHint.PointAtTheWall), (at10.ContentShown, at10.Hint), "1 s lost: faded");
            var reloc = S(at10.Next, 0.1);
            Assert.AreEqual((ArSessionState.Relocalising, true, false, TrackingHint.FindTheWall), (reloc.Next.State, reloc.ContentShown, reloc.WallSteady, reloc.Hint));
            var still = S(reloc.Next, 5);
            Assert.AreEqual(ArSessionState.Relocalising, still.Next.State, "relocalising waits for the lock");
            var again = S(still.Next, 0.1, DeviceTracking.None);
            Assert.AreEqual(ArSessionState.Lost, again.Next.State);
            var found = S(S(again.Next, 0.1).Next, 0.1, localised: true);
            Assert.AreEqual((ArSessionState.Tracking, true, 0.0), (found.Next.State, found.WallSteady, found.Next.GoneS));
        }

        [Test]
        public void TheTrackersFailuresAlone_NeverLoseTheWall()
        {
            var s = Tracking();
            for (int i = 0; i < 50; i++) s = S(s, 0.1).Next;
            Assert.AreEqual(ArSessionState.Tracking, s.State, "the visitor reading the real label beside the wall is not lost");
        }

        [Test]
        public void Background_ResumeRelocalises_WithTheGap_AWalkOffAfter2Min()
        {
            var bg = S(Tracking(), 0.02, front: false);
            Assert.AreEqual((ArSessionState.Background, false, false), (bg.Next.State, bg.ContentShown, bg.WallSteady));
            var back = S(bg.Next, 30);
            Assert.AreEqual((ArSessionState.Relocalising, 30.0, false), (back.Next.State, back.ResumedAfterS.Value, back.WalkedOff), "the gap for WallTime's PauseHome");
            var longGap = S(S(Tracking(), 0.02, front: false).Next, 150, localised: true);
            Assert.AreEqual((ArSessionState.Tracking, true, 150.0), (longGap.Next.State, longGap.WalkedOff, longGap.ResumedAfterS.Value),
                "away 2.5 min is a walk-off, even when the step back finds the wall at once");
            Assert.IsNull(S(Tracking(), 0.1).ResumedAfterS);
            var twice = S(S(S(Tracking(), 0.02, front: false).Next, 5, front: false).Next, 30);
            Assert.AreEqual(35.0, twice.ResumedAfterS.Value, 1e-9, "every second in the background counts");
        }

        [Test]
        public void WalkOff_OnceAt120SGone_LostAndRelocalisingCount()
        {
            var s = S(Tracking(), 0.1, DeviceTracking.None).Next;
            var a = S(s, 59.9, DeviceTracking.None);
            var b = S(a.Next, 60);
            Assert.AreEqual(ArSessionState.Relocalising, b.Next.State);
            Assert.AreEqual((false, false), (a.WalkedOff, b.WalkedOff), "119.9 s gone");
            var c = S(b.Next, 0.1);
            Assert.IsTrue(c.WalkedOff, "120 s gone");
            Assert.IsFalse(S(c.Next, 0.1).WalkedOff, "once");
            var fresh = S(S(null, 0.1, front: false).Next, 500);
            Assert.AreEqual((ArSessionState.Localising, false, 0.0), (fresh.Next.State, fresh.WalkedOff, fresh.Next.GoneS), "before the wall was found nothing walks off");
        }

        private static LookAwayStatus L(LookAwayStatus prev, double dt = 0.1, bool dead = true, bool leash = true, bool onScreen = true, bool tracking = true, double tilt = 0, bool rest = false) =>
            LookAwayRule.Step(prev, new LookAwayInput { Dt = dt, Dead = dead, Leash = leash, OnScreen = onScreen, Tracking = tracking, TiltDeg = tilt, Rest = rest });

        [Test]
        public void LookAway_TheFiveStates_FromTheirInputs()
        {
            Assert.AreEqual(LookState.InView, L(null).State);
            Assert.AreEqual(LookState.Edging, L(null, dead: false).State);
            Assert.AreEqual(LookState.Away, L(null, dead: false, leash: false).State, "past the leash");
            Assert.AreEqual(LookState.Edging, L(new LookAwayStatus { State = LookState.Edging, OffS = 0.8 }, dead: false, onScreen: false).State, "0.9 s off the screen");
            Assert.AreEqual(LookState.Away, L(new LookAwayStatus { State = LookState.Edging, OffS = 0.9 }, dead: false, onScreen: false).State, "1.0 s: the grace");
            Assert.AreEqual(LookState.InView, L(new LookAwayStatus { LowS = 1.3 }, tilt: 60).State, "1.4 s tilted is a glance");
            Assert.AreEqual(LookState.Lowered, L(new LookAwayStatus { LowS = 1.4 }, tilt: 60).State, "1.5 s: the rest view");
            Assert.AreEqual(LookState.Lowered, L(null, rest: true).State, "Rest at once");
            Assert.AreEqual(LookState.Lost, L(null, tracking: false).State);
        }

        [Test]
        public void LookAway_TheReturnOnlyInTheDeadZone_AStepWaitsOnlyWhenItsStageNeedsTheWall()
        {
            Assert.AreEqual(LookState.Away, L(new LookAwayStatus { State = LookState.Away }, dead: false).State, "within the leash but out of the dead zone: still away");
            Assert.AreEqual(LookState.InView, L(new LookAwayStatus { State = LookState.Away }).State);
            Assert.AreEqual(LookState.Lost, L(new LookAwayStatus { State = LookState.Lost }, dead: false).State);
            Assert.AreEqual(LookState.Edging, L(new LookAwayStatus { State = LookState.Lowered }, dead: false).State, "lowered comes back edging");
            Assert.AreEqual("True,False,False,True,False", string.Join(",", LookAwayRule.Waits(LookState.Away, "wall"), LookAwayRule.Waits(LookState.Away, "balloon"),
                LookAwayRule.Waits(LookState.Edging, "wall"), LookAwayRule.Waits(LookState.Lost, "out"), LookAwayRule.StageNeedsWall("full")));
            Assert.IsTrue(LookAwayRule.Tied(LookState.Edging));
            Assert.IsFalse(LookAwayRule.Tied(LookState.Away));
        }

        [Test]
        public void TheSessionFeedsTheLook_RelocalisingIsLost_AWallStepWaits()
        {
            var reloc = S(S(Tracking(), 0.1, DeviceTracking.None).Next, 0.1);
            var look = L(null, tracking: reloc.WallSteady);
            Assert.AreEqual(LookState.Lost, look.State);
            Assert.IsTrue(LookAwayRule.Waits(look.State, "wall"), "relocalising waits");
            Assert.IsFalse(LookAwayRule.Waits(look.State, "balloon"), "a voice-only step goes on");
        }
    }
}
