using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The one pace (src/world/suggest-plan.js; tests/test13w [pace], test13z [pace], test14b [notnow]), the guide's moments (src/guide/
    // ask.js answerOpen, src/world/tour-asks.js, src/world/route-ambient.js) and the tips' fixed gates (src/guidance/scheduler.js gdGate)
    public class GuidePacingTests
    {
        private const double Min = 60;
        private static PaceAnswer Pace(OfferPaceState st, double minutes, OfferKind k) => OfferPaceRule.May(st, minutes * Min, k);

        [Test]
        public void AnAmbientOfferAt3_HoldsTheAskUntil7_OneEvery4Minutes()
        {
            var st = OfferPaceRule.After(new OfferPaceState { T0 = 0 }, OfferKind.Ambient, OfferOutcome.Shown, 3 * Min);
            var a4 = Pace(st, 4, OfferKind.Ask);
            Assert.AreEqual((false, "the gap", (double?)(7 * Min)), (a4.Ok, a4.Why, a4.At));
            Assert.IsTrue(Pace(st, 7, OfferKind.Ask).Ok);
            Assert.AreEqual(OfferKind.Ask, OfferPaceRule.First(new[] { OfferKind.Look, OfferKind.Ambient, OfferKind.Ask }));
            Assert.AreEqual(OfferKind.Ambient, OfferPaceRule.First(new[] { OfferKind.Look, OfferKind.Ambient }));
            Assert.IsNull(OfferPaceRule.First(new OfferKind[0]));
        }

        [Test]
        public void AtMostThreeAsks_ThreeNotNowsEndTheRest_NotTheFirstMinutes_ButTheAmbientAtOnce()
        {
            var s = new OfferPaceState { T0 = 0 };
            foreach (var t in new[] { 3.0, 8, 13 }) s = OfferPaceRule.After(s, OfferKind.Ask, OfferOutcome.Shown, t * Min);
            Assert.AreEqual((false, "three asks", true), (Pace(s, 30, OfferKind.Ask).Ok, Pace(s, 30, OfferKind.Ask).Why, Pace(s, 30, OfferKind.Look).Ok));
            var nn = new OfferPaceState { T0 = 0 };
            for (int i = 0; i < 3; i++) nn = OfferPaceRule.After(nn, OfferKind.Look, OfferOutcome.NotNow, 5 * Min);
            Assert.AreEqual(("three not nows", true), (Pace(nn, 30, OfferKind.Look).Why, Pace(nn, 30, OfferKind.Ask).Ok), "an ask still comes");
            var t0 = new OfferPaceState { T0 = 0 };
            Assert.AreEqual((false, false, true, true), (Pace(t0, 2, OfferKind.Ask).Ok, Pace(t0, 2, OfferKind.Look).Ok, Pace(t0, 0.5, OfferKind.Ambient).Ok, Pace(t0, 3, OfferKind.Ask).Ok));
        }

        [Test]
        public void NothingDuringASolemnScene_OrFor2MinutesAfter_NorWhileBusy()
        {
            var sol = new OfferPaceState { T0 = 0, Solemn = true };
            var end = new OfferPaceState { T0 = 0, SolemnEnd = 10 * Min };
            Assert.AreEqual((false, false, false, false, true), (Pace(sol, 10, OfferKind.Ask).Ok, Pace(sol, 10, OfferKind.Ambient).Ok, Pace(end, 11, OfferKind.Ask).Ok, Pace(end, 11, OfferKind.Ambient).Ok, Pace(end, 12, OfferKind.Ask).Ok));
            Assert.AreEqual((false, "busy"), (Pace(new OfferPaceState { T0 = 0, Busy = true }, 30, OfferKind.Ambient).Ok, Pace(new OfferPaceState { T0 = 0, Busy = true }, 30, OfferKind.Ambient).Why));
        }

        [Test]
        public void TwoIgnoredDoubleTheGap_RarelyIs8Minutes_OffNever_AnAnswerResetsTheIgnored()
        {
            var ig = OfferPaceRule.After(new OfferPaceState { T0 = 0 }, OfferKind.Look, OfferOutcome.Shown, 5 * Min);
            ig = OfferPaceRule.After(ig, OfferKind.Look, OfferOutcome.Ignored, 5 * Min);
            ig = OfferPaceRule.After(ig, OfferKind.Look, OfferOutcome.Ignored, 5 * Min);
            Assert.AreEqual((false, true), (Pace(ig, 12, OfferKind.Look).Ok, Pace(ig, 13, OfferKind.Look).Ok));
            Assert.IsFalse(Pace(new OfferPaceState { T0 = 0, Often = "rarely", Last = 5 * Min }, 12, OfferKind.Look).Ok);
            Assert.AreEqual((false, "off"), (Pace(new OfferPaceState { T0 = 0, Often = "off" }, 30, OfferKind.Ask).Ok, Pace(new OfferPaceState { T0 = 0, Often = "off" }, 30, OfferKind.Ask).Why));
            Assert.AreEqual(0, OfferPaceRule.After(ig, OfferKind.Look, OfferOutcome.Taken, 6 * Min).Ignored);
            Assert.AreEqual(2, ig.Ignored, "After returns a new state");
        }

        [Test]
        public void AShow_OnceAVisit_NotWithin10MinutesOfAScene_NeverTwoInARow_HowOftenDoesNotHoldIt()
        {
            Assert.IsTrue(Pace(new OfferPaceState { T0 = 0 }, 30, OfferKind.Show).Ok);
            Assert.AreEqual("one show a visit", Pace(new OfferPaceState { T0 = 0, Shows = 1 }, 30, OfferKind.Show).Why);
            var p2 = Pace(new OfferPaceState { T0 = 0, LastBig = 20 * Min, LastBigKind = OfferKind.Scene }, 28, OfferKind.Show);
            Assert.AreEqual((false, (double?)(30 * Min)), (p2.Ok, p2.At));
            Assert.IsTrue(Pace(new OfferPaceState { T0 = 0, LastBig = 20 * Min, LastBigKind = OfferKind.Scene }, 30, OfferKind.Show).Ok);
            Assert.AreEqual("never two shows in a row", Pace(new OfferPaceState { T0 = 0, LastBig = 5 * Min, LastBigKind = OfferKind.Show }, 40, OfferKind.Show).Why);
            Assert.AreEqual((true, false), (Pace(new OfferPaceState { T0 = 0, Often = "off" }, 30, OfferKind.Show).Ok, Pace(new OfferPaceState { T0 = 0, Solemn = true }, 30, OfferKind.Show).Ok));
            var s = OfferPaceRule.After(OfferPaceRule.After(new OfferPaceState(), OfferKind.Show, OfferOutcome.Shown, 1), OfferKind.Show, OfferOutcome.Played, 2);
            var t = OfferPaceRule.After(new OfferPaceState(), OfferKind.Scene, OfferOutcome.Played, 3);
            Assert.AreEqual((1, (double?)2, (OfferKind?)OfferKind.Show, (OfferKind?)OfferKind.Scene, 0), (s.Shows, s.LastBig, s.LastBigKind, t.LastBigKind, t.Shows));
            var once = OfferPaceRule.After(new OfferPaceState { T0 = 0 }, OfferKind.Show, OfferOutcome.Shown, 20 * Min);
            Assert.AreEqual((false, false), (Pace(once, 21, OfferKind.Show).Ok, Pace(once, 110, OfferKind.Show).Ok), "offered once (Not now closes it): never again this visit");
        }

        [Test]
        public void TheAnswerOpen_HoldsEveryUnpromptedOffer_ItNeverOpensOverAnAnswer()
        {
            Assert.AreEqual((true, true, false), (OfferMomentRule.AnswerOpen(true, false), OfferMomentRule.AnswerOpen(false, true), OfferMomentRule.AnswerOpen(false, false)));
            var f = new MomentFacts { AnswerOpen = OfferMomentRule.AnswerOpen(true, false) };
            Assert.IsFalse(OfferMomentRule.AskFree(f));
            Assert.IsFalse(OfferMomentRule.AmbientFree(f));
            var st = new OfferPaceState { T0 = 0, Busy = OfferMomentRule.Busy(f) };
            Assert.AreEqual("busy", OfferPaceRule.May(st, 30 * Min, OfferKind.Ambient).Why, "the pace's Busy is fed by the moment");
            Assert.IsTrue(OfferMomentRule.AskFree(new MomentFacts()));
        }

        [Test]
        public void AFreeMoment_NoRouteTourOnTapSentenceTipOfferSceneOrGame()
        {
            Assert.IsFalse(OfferMomentRule.AskFree(new MomentFacts { RoutePlaying = true }));
            Assert.IsFalse(OfferMomentRule.AskFree(new MomentFacts { TourPlaying = true }));
            Assert.IsFalse(OfferMomentRule.AskFree(new MomentFacts { OnTapOpen = true }));
            Assert.IsFalse(OfferMomentRule.AskFree(new MomentFacts { Speaking = true }));
            Assert.IsFalse(OfferMomentRule.AskFree(new MomentFacts { TipShowing = true }));
            Assert.IsFalse(OfferMomentRule.AskFree(new MomentFacts { OfferShowing = true }));
            Assert.IsFalse(OfferMomentRule.AskFree(new MomentFacts { SceneShowing = true }));
            Assert.IsFalse(OfferMomentRule.AskFree(new MomentFacts { OnWallMain = false }));
            Assert.AreEqual((false, true), (OfferMomentRule.AskFree(new MomentFacts { GamePlaying = true }), OfferMomentRule.AmbientFree(new MomentFacts { GamePlaying = true })));
            Assert.IsFalse(OfferMomentRule.AmbientFree(new MomentFacts { Speaking = true }));
        }

        [Test]
        public void TheAmbientOffer_APlaceHeldForItsSeconds_OnceAPlaceAVisit()
        {
            Assert.AreEqual((12.0, 20.0), (OfferMomentRule.AmbientSeconds(0), OfferMomentRule.AmbientSeconds(20)));
            var w = OfferMomentRule.Step(null, "palace", 0, 12);
            w = OfferMomentRule.Step(w, "palace", 11.9, 12);
            Assert.IsNull(w.Woke);
            Assert.AreEqual("palace", OfferMomentRule.Step(w, "palace", 12, 12).Woke);
            Assert.IsNull(OfferMomentRule.Step(OfferMomentRule.Step(w, "torreao", 12, 12), "torreao", 20, 12).Woke, "another place restarts the clock");
            Assert.IsNull(OfferMomentRule.Step(w, null, 30, 12).Id);
            var seen = new HashSet<string> { "palace" };
            Assert.AreEqual((false, true, false, false), (OfferMomentRule.AmbientCandidate(true, false, seen, "palace"), OfferMomentRule.AmbientCandidate(true, false, seen, "torreao"),
                OfferMomentRule.AmbientCandidate(false, false, seen, "x"), OfferMomentRule.AmbientCandidate(true, true, seen, "y")));
        }

        [Test]
        public void TheInTourAsks_DueOnceAVisit_NeverAgainOnceAnswered_SilenceKeepsTheDefault()
        {
            var quiz = new InTourAsk { Id = "quiz", Moment = "stopEnd:2", Answers = new List<string> { "stops", "off" } };
            var together = new InTourAsk { Id = "together", Moment = "gameStart", Prompted = true, Answers = new List<string> { "yes", "no" } };
            var mem = new AskMemory();
            mem.Due.Add("quiz");
            mem.Due.Add("together");
            Assert.AreEqual("quiz", string.Join(",", OfferMomentRule.Due(new[] { quiz, together }, mem, a => true).ConvertAll(a => a.Id)), "a prompted ask is not paced");
            Assert.IsEmpty(OfferMomentRule.Due(new[] { quiz }, mem, a => false), "the author's or the visitor's may");
            mem.AskedThisVisit.Add("quiz");
            Assert.IsFalse(OfferMomentRule.AskMay(quiz, mem, true));
            var sil = OfferMomentRule.Answer(quiz, null);
            var nn = OfferMomentRule.Answer(quiz, "notnow");
            var yes = OfferMomentRule.Answer(quiz, "stops");
            Assert.AreEqual((false, OfferOutcome.Ignored, false, OfferOutcome.NotNow, true, "stops", OfferOutcome.Taken), (sil.Set, sil.Outcome, nn.Set, nn.Outcome, yes.Set, yes.Value, yes.Outcome));
            Assert.AreEqual(OfferOutcome.Ignored, OfferMomentRule.Answer(quiz, "maybe").Outcome);
            Assert.AreEqual(11.0, OfferMomentRule.FoldAfterS(3), "8 s after its line");
        }

        [Test]
        public void TheTipsFixedGates_NeverOverASentence_NeverOverAPanel_TheirTimes()
        {
            Assert.AreEqual("Guidance is Off", GuidanceGateRule.Gate(new GuidanceFacts { On = false }, 0));
            StringAssert.StartsWith("never over a sentence", GuidanceGateRule.Gate(new GuidanceFacts { Speaking = true }, 0));
            Assert.AreEqual("quiet while Ask about the view is open", GuidanceGateRule.Gate(new GuidanceFacts { Panel = "Ask about the view" }, 0));
            StringAssert.StartsWith("one at a time", GuidanceGateRule.Gate(new GuidanceFacts { Showing = "a tip", Speaking = true }, 0), "the gates in order");
            Assert.IsNotNull(GuidanceGateRule.Gate(new GuidanceFacts { MovedAt = 10 }, 10.6));
            Assert.IsNull(GuidanceGateRule.Gate(new GuidanceFacts { MovedAt = 10 }, 10.75));
            Assert.IsNotNull(GuidanceGateRule.Gate(new GuidanceFacts { TouchAt = 10 }, 10.7));
            Assert.IsNull(GuidanceGateRule.Gate(new GuidanceFacts { TouchAt = 10, CardOpening = true }, 10.1), "a card opening answers the visitor's own act");
            Assert.IsNotNull(GuidanceGateRule.Gate(new GuidanceFacts { CardAt = 10 }, 11.4));
            Assert.IsNull(GuidanceGateRule.Gate(new GuidanceFacts { CardAt = 10 }, 11.5));
            Assert.IsNull(GuidanceGateRule.TourGate("never", new GuidanceFacts()));
            Assert.AreEqual("quiet in a tour (During a tour: Never)", GuidanceGateRule.TourGate("never", new GuidanceFacts { InTour = true }));
            Assert.IsNotNull(GuidanceGateRule.TourGate("between", new GuidanceFacts { InTour = true }));
            Assert.IsNull(GuidanceGateRule.TourGate("between", new GuidanceFacts { InTour = true, BetweenSteps = true }));
        }
    }
}
