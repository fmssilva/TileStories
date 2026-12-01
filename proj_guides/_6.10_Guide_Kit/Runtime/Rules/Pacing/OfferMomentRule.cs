using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Guide
{
    // The guide's unprompted moments: when the moment is free, the answer-open state, the ambient offer and the in-tour asks (the Lab's
    // src/guide/ask.js answerOpen; src/world/tour-asks.js askFree, askMay, asksDue, askOutcome (suggest-plan.js); src/world/route-
    // ambient.js ambRule, ambFree, ambTick's once-a-place, route-plan.js routeWake). Editor rows guide.the-mascot-speaks-up.azu-s-offers
    // (the asks with their moments), guide.the-mascot.speech-on-screen-and-captions.ask-when-the-sound-is-off, and 6.0's The ambient offer.
    //   - The answer is open while Ask's answer card or Ask about the view shows: every unprompted offer waits; it comes once the answer
    //     closes and its own pause has passed again, or never; it never opens over an answer.
    //   - An ask comes only at a free moment on the wall: no route, tour, On tap, sentence, answer, tip, offer, scene or game.
    //   - The ambient offer: with no route and no tour, a place with a card held in the middle of the view for its seconds (12; the
    //     author's 6-30) makes Azu offer its tour, once a place a visit, never over a card, a panel, a tip, a sentence or an offer.
    //   - The one pace (Services.OfferPaceRule) is asked after these, and the moment's Busy is fed from them.
    //   - An ask: the author's and the visitor's (may), not answered ever, not asked this visit; Not now or silence keeps the default;
    //     an answer writes the setting and is never asked again.
    // The ambient offer's owner is the Guide (README question 3): Azu speaks it and 7.4's How often paces it; Routes gives "a route is
    // playing". Pure.
    public static class OfferMomentRule
    {
        public const double AmbientDefaultS = 12;
        public const double AmbientMinS = 6;
        public const double AmbientMaxS = 30;

        // The answer is open (Lab answerOpen): Ask's answer card, or Ask about the view's overlay
        public static bool AnswerOpen(bool askAnswerOpen, bool askAboutTheViewOpen) => askAnswerOpen || askAboutTheViewOpen;

        // The one pace's Busy from the moment: an answer open, a sentence, a tip, an offer or a scene holds every offer
        public static bool Busy(MomentFacts f) => f == null || f.AnswerOpen || f.Speaking || f.TipShowing || f.OfferShowing || f.SceneShowing;

        // A free moment for an ask (Lab askFree)
        public static bool AskFree(MomentFacts f) =>
            f != null && f.OnWallMain && !f.RoutePlaying && !f.TourPlaying && !f.OnTapOpen && !Busy(f) && !f.GamePlaying;

        // A free moment for the ambient offer (Lab ambFree, and ambLookedAt's main view with the card closed)
        public static bool AmbientFree(MomentFacts f) =>
            f != null && f.OnWallMain && !f.RoutePlaying && !f.TourPlaying && !f.OnTapOpen && !Busy(f);

        // The ambient offer's seconds: the author's, 1 s or more, else the default (Lab ambRule); the Editor's slider keeps 6-30
        public static double AmbientSeconds(float authored) => authored >= 1 ? authored : AmbientDefaultS;

        // The dwell after one tick (Lab routeWake): a new place restarts the clock; the same place for its seconds wakes it
        public static Dwell Step(Dwell w, string id, double now, double seconds)
        {
            if (string.IsNullOrEmpty(id)) return new Dwell { Id = null, Since = 0, Woke = null };
            if (w == null || w.Id != id) return new Dwell { Id = id, Since = now, Woke = null };
            return new Dwell { Id = id, Since = w.Since, Woke = now - w.Since >= seconds ? id : null };
        }

        // The places the ambient offer may look at: with a card, not coming soon, not offered this visit
        public static bool AmbientCandidate(bool hasCard, bool soon, ISet<string> offeredThisVisit, string id) =>
            hasCard && !soon && !(offeredThisVisit?.Contains(id) ?? false);

        // May this ask come: the author's and the visitor's (may), never answered, not asked this visit (Lab askMay)
        public static bool AskMay(InTourAsk a, AskMemory mem, bool may) =>
            a != null && may && !(mem?.Done.Contains(a.Id) ?? false) && !(mem?.AskedThisVisit.Contains(a.Id) ?? false);

        // The asks due now, in their declared order: unprompted, their moment passed, allowed (Lab asksDue)
        public static List<InTourAsk> Due(IEnumerable<InTourAsk> asks, AskMemory mem, System.Func<InTourAsk, bool> may) =>
            (asks ?? Enumerable.Empty<InTourAsk>()).Where(a => a != null && !a.Prompted && (mem?.Due.Contains(a.Id) ?? false) && AskMay(a, mem, may?.Invoke(a) ?? true)).ToList();

        // An in-tour ask answered (Lab askOutcome): pick null is silence (ignored), "notnow" sets nothing, an answer's value sets it
        public static AskAnswer Answer(InTourAsk a, string pick)
        {
            if (pick == null) return new AskAnswer(false, "", OfferOutcome.Ignored);
            if (pick == "notnow") return new AskAnswer(false, "", OfferOutcome.NotNow);
            return a != null && a.Answers.Contains(pick) ? new AskAnswer(true, pick, OfferOutcome.Taken) : new AskAnswer(false, "", OfferOutcome.Ignored);
        }

        // How long an ask stays before it folds: the pace's 8 s after its line is said
        public static double FoldAfterS(double lineSecs) => OfferPaceRule.FoldS + lineSecs;
    }
}
