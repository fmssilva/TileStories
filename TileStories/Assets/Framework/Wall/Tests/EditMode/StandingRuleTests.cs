// Visitor position rule, the gallery's one Snap and the chevron pair.
// StandingRule (U-WC2-5): his example at a ~67° field, a portrait phone, the own distance, the safe spots and Too close, TooFar asks to come closer; 0.2 m hysteresis, the 1.5 s wait, the pill's 4 s and 30 s;
// WorldLayer.Admit: a gallery's pieces laid together are one Snap entry; EdgeIndicatorView.PairedAt keeps the pair apart and on screen.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class StandingRuleTests
    {
        private static StandingStatus Run(StandingStatus s, double along, double back, StandSpot best, double seconds, double step = 0.1, bool tracking = true)
        {
            for (double t = 0; t < seconds - 1e-9; t += step)
                s = StandingRule.Step(s, new StandingInput { Dt = step, Along = along, Back = back, Best = best, TooCloseM = 1, Tracking = tracking });
            return s;
        }

        [Test]
        public void Distance_HisExample_At67Degrees_AndAPortraitPhone()
        {
            Assert.AreEqual(6.0, StandingRule.Distance(4, 0, 67, 67), 0.15, "4 m wide → about 6 m at f 50 %");
            Assert.AreEqual(2.1, StandingRule.Distance(1.4, 0, 67, 67), 0.15, "1.4 m wide → about 2 m");
            double hfov = StandingRule.Hfov(60, 390.0 / 844.0);
            Assert.AreEqual(29.9, hfov, 0.3, "a portrait phone's horizontal field from its vertical one and its aspect");
            double portrait = StandingRule.Distance(4, 2.5, hfov, 60);
            Assert.AreEqual(4 / (2 * System.Math.Tan(hfov * System.Math.PI / 360) * 0.5), portrait, 1e-6, "portrait: the width governs, the larger distance");
            Assert.Greater(portrait, StandingRule.Distance(4, 0, 67, 67));
            Assert.AreEqual(StandingRule.Distance(4, 0, 67, 67, 0.6), StandingRule.Distance(4, 0, 67, 67, 0.9), 1e-9, "fill clamped to 40–60 %");
            Assert.Less(StandingRule.Distance(4, 0, 67, 67, 0.6), StandingRule.Distance(4, 0, 67, 67, 0.4), "a larger fill stands nearer");
        }

        [Test]
        public void Best_OwnWins_SnapsToTheSpotThatReaches_ElseTheNearest_NeverInsideTooClose()
        {
            Assert.AreEqual(6.0, StandingRule.Best(2, 6, -1, null, 1).Back, 1e-9, "no spots: the ideal itself");
            Assert.AreEqual(3.5, StandingRule.Best(2, 6, 3.5, null, 1).Back, 1e-9, "the own distance wins over Auto");
            Assert.AreEqual(1.5, StandingRule.Best(2, 0.4, -1, null, 1).Back, 1e-9, "never inside Too close + the OK band");
            var spots = new List<StandSpot> { new(0, 2.6, -2, 2), new(4, 3, 2, 6), new(4.5, 6, 2, 6), new(10, 6, 8, 12) };
            var b = StandingRule.Best(3, 6, -1, spots, 1);
            Assert.AreEqual(4.5, b.Along, 1e-9, "of the spots reaching the piece, the nearest to the ideal (3, 6)");
            Assert.AreEqual(6, b.Back, 1e-9);
            var far = StandingRule.Best(7, 3, -1, spots, 1);
            Assert.AreEqual(4.0, far.Along, 1e-9, "no spot reaches 7 m: the nearest spot of all");
        }

        [Test]
        public void Step_WaitsOneAndAHalfSeconds_Hysteresis_OkAtOnce_Sides()
        {
            var best = new StandSpot(0, 4);
            var s = Run(null, 0, 3.3, best, 1.4);
            Assert.AreEqual(StandingHint.Ok, s.Hint, "0.7 m too near: nothing before 1.5 s");
            s = Run(s, 0, 3.3, best, 0.3);
            Assert.AreEqual(StandingHint.StepBack, s.Hint, "after 1.5 s: Step back");
            s = Run(s, 0, 3.6, best, 0.5);
            Assert.AreEqual(StandingHint.StepBack, s.Hint, "0.4 m off: still inside the 0.2 m hysteresis, the hint stays");
            s = Run(s, 0, 3.75, best, 0.1);
            Assert.AreEqual(StandingHint.Ok, s.Hint, "0.25 m off: OK at once");
            s = Run(s, 0, 3.6, best, 3);
            Assert.AreEqual(StandingHint.Ok, s.Hint, "0.4 m off from OK: inside the 0.5 m band, no hint");
            Assert.AreEqual(StandingHint.ComeCloser, Run(null, 0, 5, best, 2).Hint, "too far: Come closer");
            Assert.AreEqual(StandingHint.Left, Run(null, 1, 4, best, 2).Hint, "the visitor right of the spot: a step to the left");
            Assert.AreEqual(StandingHint.Right, Run(null, -1, 4, best, 2).Hint);
            Assert.AreEqual(StandingHint.Ok, Run(null, 1, 4, best, 2, tracking: false).Hint, "the wall not tracked: no hint");
            Assert.AreEqual(EdgeSide.Bottom, StandingRule.Side(StandingHint.StepBack));
            Assert.AreEqual(EdgeSide.Top, StandingRule.Side(StandingHint.ComeCloser));
            Assert.AreEqual(EdgeSide.Left, StandingRule.Side(StandingHint.Left));
        }

        [Test]
        public void TooFar_TheGalleryRaisedAPiece_AsksToComeCloser_AfterTheWait_TooCloseStillWins()
        {
            var best = new StandSpot(0, 3);
            StandingStatus s = null;
            for (int i = 0; i < 20; i++) s = StandingRule.Step(s, new StandingInput { Dt = 0.1, Along = 0, Back = 3, Best = best, TooCloseM = 1, TooFar = true });
            Assert.AreEqual(StandingHint.ComeCloser, s.Hint, "at the best spot but the floor raised a piece: come closer");
            Assert.AreEqual(StandingHint.ComeCloser, s.Pill, "its pill once");
            s = StandingRule.Step(s, new StandingInput { Dt = 0.1, Along = 0, Back = 0.8, Best = best, TooCloseM = 1, TooFar = true });
            Assert.AreEqual(StandingHint.TooClose, s.Hint, "Too close wins over TooFar");
        }

        [Test]
        public void TooClose_AtOnce_LeavesOnlyPastTheHysteresis_ItsPillStays()
        {
            var best = new StandSpot(0, 3);
            var s = Run(null, 0, 0.8, best, 0.1);
            Assert.AreEqual(StandingHint.TooClose, s.Hint, "nearer than Too close: at once, no wait");
            Assert.AreEqual(StandingHint.TooClose, s.Pill);
            s = Run(s, 0, 1.1, best, 10);
            Assert.AreEqual(StandingHint.TooClose, s.Hint, "1.1 m: not 0.2 m past Too close yet");
            Assert.AreEqual(StandingHint.TooClose, s.Pill, "a safety pill holds as long as it is true");
            s = Run(s, 0, 1.25, best, 0.1);
            Assert.AreNotEqual(StandingHint.TooClose, s.Hint, "0.25 m past: it leaves");
            Assert.AreNotEqual(StandingHint.TooClose, s.Pill);
        }

        [Test]
        public void Pill_OnANewHint_Holds4s_MoveThisWayAtMostOnceIn30s()
        {
            var best = new StandSpot(0, 4);
            var s = Run(null, 0, 3, best, 1.8);
            Assert.AreEqual(StandingHint.StepBack, s.Pill, "a new hint: its pill");
            s = Run(s, 0, 3, best, 4.1);
            Assert.AreEqual(StandingHint.Ok, s.Pill, "after 4 s only the chevron");
            Assert.AreEqual(StandingHint.StepBack, s.Hint);
            s = Run(s, 0, 4, best, 0.1);
            s = Run(s, 0, 3, best, 1.8);
            Assert.AreEqual(StandingHint.StepBack, s.Hint);
            Assert.AreEqual(StandingHint.Ok, s.Pill, "the same hint within 30 s: no second pill");
            s = Run(s, 0, 4, best, 0.1);
            s = Run(s, 0, 5, best, 1.8);
            Assert.AreEqual(StandingHint.ComeCloser, s.Hint, "another direction: its chevron");
            Assert.AreEqual(StandingHint.Ok, s.Pill, "the same phrase (Move this way) within 30 s: no pill");
            s = Run(s, 0, 4, best, 30);
            s = Run(s, 0, 3, best, 1.8);
            Assert.AreEqual(StandingHint.StepBack, s.Pill, "after 30 s: its pill again");
        }

        [Test]
        public void AGalleryEntry_IsOneSnap_ALoneSecondSnapSendsTheFirstBack()
        {
            var go = new GameObject("standing-budget");
            try
            {
                var layer = go.AddComponent<WorldLayer>();
                int back = 0;
                var a = layer.Admit(WorldVerb.Snap, () => back++, "gallery");
                layer.Admit(WorldVerb.Snap, () => back++, "gallery");
                Assert.AreEqual(0, back, "two pieces of one gallery: one Snap entry, nothing goes back");
                Assert.AreEqual(1, layer.Laid.Count);
                a();
                Assert.AreEqual(1, layer.Laid.Count, "the entry stays while one of its pieces does");
                layer.Admit(WorldVerb.Snap, () => back++);
                Assert.AreEqual(1, back, "another Snap sends the whole entry back (its one piece left)");
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void ThePair_SitsOneAndAHalfPlatesAlongTheEdge_NeverCovering_KeptOnScreen()
        {
            const float chevron = 24f, w = 390f, h = 844f;
            float d = chevron * 1.4f;
            var (c, i) = EdgeIndicatorView.PairedAt(EdgeSide.Right, new Vector2(360, 300), new Vector2(326, 300), w, h, chevron);
            Assert.AreEqual(300 + d * 1.5f, c.y, 1e-3, "below the lead, 1.5 plates along");
            Assert.AreEqual(360, c.x, 1e-3, "the same side");
            Assert.AreEqual(c.y, i.y, 1e-3, "its icon in the same row");
            Assert.GreaterOrEqual(c.y - 300, d, "never covering the lead's plate");
            var (low, _) = EdgeIndicatorView.PairedAt(EdgeSide.Right, new Vector2(360, h - 20), new Vector2(326, h - 20), w, h, chevron);
            Assert.Less(low.y, h - 20, "at the screen's foot it goes the other way, on screen");
        }
    }
}
