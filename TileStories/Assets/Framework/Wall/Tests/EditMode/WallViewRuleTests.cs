// WallViewRule: looking away changes nothing; a real loss asks once.
// Ten frames a second over the AR session's states; the look (Away, Lowered) is fed to prove it is never read.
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
                Assert.IsFalse(s.FloatPieces, look + ": the pieces stay as they are");
            }
            Run(60, ArSessionState.Limited, look: LookState.Away);
            Assert.AreEqual(WallView.OnWall, _status.View, "limited tracking is no loss");
            CollectionAssert.IsEmpty(_asks, "pointing away a minute never asks");
        }

        [Test]
        public void ABriefLoss_FloatsThePieces_ButNeverAsks()
        {
            var s = Run(1.9, ArSessionState.Lost);
            Assert.AreEqual(WallView.Lost, s.Next.View);
            Assert.IsTrue(s.FloatPieces, "lost: the pieces float");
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
            Assert.IsTrue(s.FloatPieces, "still afloat");
            s = Run(0.1, ArSessionState.Tracking);
            Assert.IsTrue(s.FloatPieces, "200 ms: afloat");
            s = Run(0.2, ArSessionState.Tracking);
            Assert.AreEqual(WallView.OnWall, s.Next.View, "past 300 ms: settled");
            Assert.IsFalse(s.FloatPieces);

            Run(1, ArSessionState.Lost);
            s = Run(0.1, ArSessionState.Tracking, settle: 0);
            Assert.AreEqual(WallView.OnWall, s.Next.View, "reduced motion: settles at once");
        }
    }
}
