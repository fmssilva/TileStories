// WallViewRule: looking away shows the plan; a real loss fades, asks, finds.
// Ten frames a second over the AR session's states; the look (Away, Lowered) is fed to prove the loss never reads it (U-WC2-3, U-WC2-8d); the plan's Away (U-WC2-8e).
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WallViewRuleTests
    {
        private WallViewStatus _status;
        private readonly List<string> _asks = new List<string>();
        private readonly List<string> _closed = new List<string>();
        private readonly HashSet<string> _asked = new HashSet<string>();

        [SetUp]
        public void SetUp()
        {
            _status = new WallViewStatus();
            _asks.Clear();
            _closed.Clear();
            _asked.Clear();
        }

        private WallViewStep Run(double seconds, ArSessionState session, string place = "p1", LookState look = LookState.InView, bool guide = false, double settle = WallViewRule.SettleS)
        {
            WallViewStep last = null;
            for (int i = 0; i < System.Math.Round(seconds * 10); i++)
            {
                last = WallViewRule.Step(_status, new WallViewInput
                {
                    Dt = 0.1, Session = session, Look = look, Place = place, Asked = _asked.Contains(place), GuideSpeaking = guide, SettleS = settle,
                });
                _status = last.Next;
                if (last.Ask != "") _asks.Add(last.Ask);
                if (last.Closed != "") { _closed.Add(last.Closed); _asked.Add(last.Closed); }
            }
            return last;
        }

        private void Answer()
        {
            _asked.Add(_status.Asking);
            _status = WallViewRule.Answered(_status);
        }

        [Test]
        public void LookingAway_FadesNothing_NeverAsks()
        {
            foreach (var look in new[] { LookState.Away, LookState.Lowered, LookState.Edging })
            {
                var s = Run(60, ArSessionState.Tracking, look: look);
                Assert.AreEqual(WallView.OnWall, s.Next.View, look + ": still on the wall");
                Assert.IsFalse(s.Faded, look + ": nothing fades");
            }
            Run(60, ArSessionState.Limited, look: LookState.Away);
            Assert.AreEqual(WallView.OnWall, _status.View, "limited tracking is no loss");
            CollectionAssert.IsEmpty(_asks, "pointing away a minute never asks");
        }

        [Test]
        public void ALoss_FadesAt1s_NotBefore_ButAsksOnlyAt2s()
        {
            var s = Run(0.9, ArSessionState.Lost);
            Assert.AreEqual(WallView.Lost, s.Next.View);
            Assert.IsFalse(s.Faded, "0-1 s: nothing");
            s = Run(1.0, ArSessionState.Lost);
            Assert.IsTrue(s.Faded, "1.9 s lost: the wall's content faded");
            CollectionAssert.IsEmpty(_asks, "under 2 s: no question");
            Run(0.1, ArSessionState.Tracking);
            CollectionAssert.IsEmpty(_asks);
        }

        [Test]
        public void ARealLoss_AsksOncePerPlace_LostThenRelocalisingCountsAsOne()
        {
            Run(1.0, ArSessionState.Lost);
            Run(1.0, ArSessionState.Relocalising);
            CollectionAssert.AreEqual(new[] { "p1" }, _asks, "2 s lost then relocalising: asked once");
            Assert.AreEqual("p1", _status.Asking);
            Answer();
            Run(30, ArSessionState.Lost);
            Run(1, ArSessionState.Tracking);
            Run(30, ArSessionState.Lost);
            CollectionAssert.AreEqual(new[] { "p1" }, _asks, "answered: never again for p1 this visit");
            Run(1, ArSessionState.Tracking);
            Run(3, ArSessionState.Lost, place: "p2");
            CollectionAssert.AreEqual(new[] { "p1", "p2" }, _asks, "another place asks its own once");
        }

        [Test]
        public void NothingOnTheWall_NeverAsks_TheBackgroundIsNoLoss()
        {
            Run(10, ArSessionState.Lost, place: "");
            CollectionAssert.IsEmpty(_asks, "no page or piece on the wall: nothing to ask about");
            Run(1, ArSessionState.Tracking);
            Run(10, ArSessionState.Background);
            CollectionAssert.IsEmpty(_asks, "the background is never a loss");
        }

        [Test]
        public void TheQuestion_NeverClosesOrJumpsByItself_WhileLost()
        {
            Run(3, ArSessionState.Lost);
            Run(600, ArSessionState.Lost);
            Assert.AreEqual("p1", _status.Asking, "ten minutes later: still asking, nothing chosen for the visitor");
            Assert.AreEqual(WallView.Lost, _status.View);
            CollectionAssert.IsEmpty(_closed);
        }

        [Test]
        public void TheWallFoundAgain_ClosesTheQuestion_CountedAsAsked()
        {
            Run(3, ArSessionState.Lost);
            Run(0.1, ArSessionState.Tracking);
            CollectionAssert.AreEqual(new[] { "p1" }, _closed, "found: the question closes by itself");
            Assert.AreEqual("", _status.Asking);
            Run(1, ArSessionState.Tracking);
            Run(5, ArSessionState.Lost);
            CollectionAssert.AreEqual(new[] { "p1" }, _asks, "a flickering loss never asks twice");
        }

        [Test]
        public void TheQuestion_WaitsForTheGuidesSentence()
        {
            Run(5, ArSessionState.Lost, guide: true);
            CollectionAssert.IsEmpty(_asks, "the guide speaks: the question waits");
            Run(0.1, ArSessionState.Lost, guide: false);
            CollectionAssert.AreEqual(new[] { "p1" }, _asks, "the sentence ends: it shows");
            Run(1, ArSessionState.Lost, guide: true);
            Assert.AreEqual("p1", _status.Asking, "a question already shown stays");
        }

        [Test]
        public void Relocalised_SnappedPiecesFloat300Ms_ThenSettle_ReducedMotionAtOnce()
        {
            Run(1, ArSessionState.Lost);
            var s = Run(0.1, ArSessionState.Tracking);
            Assert.AreEqual(WallView.Settling, s.Next.View, "found: settling");
            Assert.IsTrue(s.Faded, "still held");
            s = Run(0.1, ArSessionState.Tracking);
            Assert.IsTrue(s.Faded, "200 ms: held");
            s = Run(0.2, ArSessionState.Tracking);
            Assert.AreEqual(WallView.OnWall, s.Next.View, "past 300 ms: settled");
            Assert.IsFalse(s.Faded);

            Run(1, ArSessionState.Lost);
            s = Run(0.1, ArSessionState.Tracking, settle: 0);
            Assert.AreEqual(WallView.OnWall, s.Next.View, "reduced motion: settles at once");
        }

        [Test]
        public void Found_OnlyAfterAFadedLoss_ShownFoundForS_ThenGone_SeenEarlier()
        {
            Run(0.5, ArSessionState.Lost);
            var s = Run(0.1, ArSessionState.Tracking);
            Assert.IsFalse(s.Found, "a glitch under Fades after: no Wall found");
            Assert.IsFalse(s.FoundShown);
            Run(1, ArSessionState.Tracking);
            Run(1.5, ArSessionState.Relocalising);
            s = Run(0.1, ArSessionState.Tracking);
            Assert.IsTrue(s.Found, "found after a fade: once");
            Assert.IsTrue(s.FoundShown);
            s = Run(3.8, ArSessionState.Tracking);
            Assert.IsFalse(s.Found, "raised once");
            Assert.IsTrue(s.FoundShown, "still within 4 s");
            s = Run(0.2, ArSessionState.Tracking);
            Assert.IsFalse(s.FoundShown, "gone by itself at 4 s");
            Run(2, ArSessionState.Lost);
            Run(0.1, ArSessionState.Tracking);
            _status = WallViewRule.FoundSeen(_status);
            Assert.AreEqual(-1, _status.FoundS, "OK closes it sooner");
            s = Run(0.1, ArSessionState.Tracking, place: "p1");
            Assert.IsFalse(s.FoundShown);
            s = Run(0.1, ArSessionState.Limited);
            Run(1.5, ArSessionState.Lost);
            s = Run(0.1, ArSessionState.Limited);
            Assert.IsTrue(s.Found, "limited tracking counts as found");
            s = WallViewRule.Step(_status, new WallViewInput { Dt = 0.1, Session = ArSessionState.Tracking, FoundForS = 0.15 });
            _status = s.Next;
            s = WallViewRule.Step(_status, new WallViewInput { Dt = 0.1, Session = ArSessionState.Tracking, FoundForS = 0.15 });
            Assert.IsFalse(s.FoundShown, "found_s is read");
        }

        [Test]
        public void StartUp_LocalisingNeverFades_NeverAsks_NeverFound()
        {
            var s = Run(60, ArSessionState.Localising);
            Assert.IsFalse(s.Faded, "the first search is no loss");
            CollectionAssert.IsEmpty(_asks, "start-up never asks");
            s = Run(0.1, ArSessionState.Tracking);
            Assert.IsFalse(s.Found, "the first lock is never Wall found");
            Assert.IsFalse(s.FoundShown);
        }

        [Test]
        public void FadeAfter_IsRead()
        {
            var s = WallViewRule.Step(new WallViewStatus(), new WallViewInput { Dt = 0.3, Session = ArSessionState.Lost, FadeAfterS = 0.25 });
            Assert.IsTrue(s.Faded, "fade_after_s 0.25: faded at 0.3 s");
        }
    
        private static WallPlanStatus Plan(WallPlanStatus s, double seconds, bool inArea, WallPlanMode mode = WallPlanMode.Auto, ArSessionState session = ArSessionState.Tracking, bool lowered = false, bool flat = false, double after = WallViewRule.PlanAfterS)
        {
            for (int i = 0; i < System.Math.Round(seconds * 10); i++)
                s = WallViewRule.Plan(s, new WallPlanInput { Dt = 0.1, Session = session, Lowered = lowered, Flat = flat, WallInArea = inArea, Mode = mode, PlanAfterS = after });
            return s;
        }

        [Test]
        public void Plan_ShowsAfterOneSecondAway_HidesAtOnceWhenTheWallIsBack()
        {
            var s = Plan(new WallPlanStatus(), 0.9, false);
            Assert.IsFalse(s.Shown, "0.9 s away: not yet");
            s = Plan(s, 0.1, false);
            Assert.IsTrue(s.Shown, "1 s away: the plan");
            s = Plan(s, 0.1, true);
            Assert.IsFalse(s.Shown, "any wall back: gone at once");
            Assert.AreEqual(0, s.AwayS, "the clock starts again");
            Assert.IsFalse(Plan(s, 0.5, false).Shown, "away again: another full second");
        }

        [Test]
        public void Plan_NeverLost_NeverLowered_NeverFlat_NeverOff()
        {
            foreach (var st in new[] { ArSessionState.Lost, ArSessionState.Relocalising, ArSessionState.Localising })
                Assert.IsFalse(Plan(new WallPlanStatus(), 5, false, session: st).Shown, st + ": the wall is not known, no plan");
            Assert.IsFalse(Plan(new WallPlanStatus(), 5, false, lowered: true).Shown, "lowered: no plan");
            Assert.IsFalse(Plan(new WallPlanStatus(), 5, false, flat: true).Shown, "flat wall: no plan");
            Assert.IsFalse(Plan(new WallPlanStatus(), 5, false, WallPlanMode.Off).Shown, "wall.minimap off: never");
            var shown = Plan(new WallPlanStatus(), 2, false);
            Assert.IsFalse(Plan(shown, 0.1, false, session: ArSessionState.Lost).Shown, "a real loss hides it at once (only the question then)");
            Assert.IsTrue(Plan(new WallPlanStatus(), 2, false, session: ArSessionState.Limited).Shown, "limited tracking still knows the wall");
        }

        [Test]
        public void Plan_Always_ShowsOnTheWallToo_ButNeverLostLoweredFlat()
        {
            Assert.IsTrue(Plan(new WallPlanStatus(), 0.1, true, WallPlanMode.Always).Shown, "always: on the wall too, at once");
            Assert.IsFalse(Plan(new WallPlanStatus(), 1, true, WallPlanMode.Always, ArSessionState.Lost).Shown, "always: never lost");
            Assert.IsFalse(Plan(new WallPlanStatus(), 1, true, WallPlanMode.Always, lowered: true).Shown, "always: never lowered");
            Assert.IsFalse(Plan(new WallPlanStatus(), 1, true, WallPlanMode.Always, flat: true).Shown, "always: never on the flat wall");
            Assert.AreEqual(WallPlanMode.Always, WallViewRule.ModeOf("always"));
            Assert.AreEqual(WallPlanMode.Off, WallViewRule.ModeOf("off"));
            Assert.AreEqual(WallPlanMode.Auto, WallViewRule.ModeOf("auto"));
        }

        [Test]
        public void Plan_After_IsRead()
        {
            Assert.IsFalse(Plan(new WallPlanStatus(), 1.5, false, after: 2).Shown, "plan_after_s 2: not at 1.5 s");
            Assert.IsTrue(Plan(new WallPlanStatus(), 2, false, after: 2).Shown, "plan_after_s 2: at 2 s");
        }
    }
}
