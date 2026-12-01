using System.Collections.Generic;

namespace TileStories.Guide
{
    // What is happening on the phone now, as the guide's unprompted moments read it (the Lab's askFree / ambFree / gdGate inputs). The
    // host fills it each tick from the domains' states; every flag is a reason for quiet.
    public sealed class MomentFacts
    {
        // On the wall's main view, the card closed (the asks and the ambient offer come only there)
        public bool OnWallMain = true;
        public bool RoutePlaying;
        public bool TourPlaying;
        public bool OnTapOpen;

        // The guide is saying a line (any line: a tour's, a tip's, an answer's)
        public bool Speaking;

        // Ask's answer card or Ask about the view is open (AnswerOpenRule)
        public bool AnswerOpen;

        // A tip or a page of the first pages is showing; an offer or the onboarding is on screen
        public bool TipShowing;
        public bool OfferShowing;

        // Wall Life's showcase scene, a game (the rally, the hunt, the quest)
        public bool SceneShowing;
        public bool GamePlaying;
    }

    // An in-tour ask declared beside its setting (the Lab's TOUR_ASKS): its id, the moment that makes it due, whether it is prompted by
    // the visitor's own act (not paced, not counted), and its answers' values
    public sealed class InTourAsk
    {
        public string Id = "";
        public string Moment = "";
        public bool Prompted;
        public List<string> Answers = new List<string>();
    }

    // The visitor's and the visit's memory of the asks (P.asksDone ever; sgMem().asked and .due this visit)
    public sealed class AskMemory
    {
        public HashSet<string> Done = new HashSet<string>();
        public HashSet<string> AskedThisVisit = new HashSet<string>();
        public HashSet<string> Due = new HashSet<string>();
    }

    // An in-tour ask answered: whether a setting is written, its value, and the pace's outcome
    public readonly struct AskAnswer
    {
        public readonly bool Set;
        public readonly string Value;
        public readonly TileStories.Services.OfferOutcome Outcome;

        public AskAnswer(bool set, string value, TileStories.Services.OfferOutcome outcome)
        {
            Set = set;
            Value = value ?? "";
            Outcome = outcome;
        }
    }

    // The ambient offer's dwell: the place held in the middle of the view, since when, and the place it woke for
    public sealed class Dwell
    {
        public string Id;
        public double Since;
        public string Woke;
    }

    // The guidance tips' fixed gates' inputs (the Lab's gdGate context; times in visit seconds)
    public sealed class GuidanceFacts
    {
        public bool On = true;
        public bool Demo;
        public string Pages = "";
        public bool TipsOff;
        public string Route = "";
        public string Showing = "";
        public bool Speaking;
        public string State = "";
        public string Panel = "";
        public bool DockFull;
        public double? MovedAt;
        public bool CardOpening;
        public double? TouchAt;
        public double? ScrollAt;
        public double? CardAt;

        // In a tour: whether this is a pause between two steps
        public bool InTour;
        public bool BetweenSteps;
    }
}
