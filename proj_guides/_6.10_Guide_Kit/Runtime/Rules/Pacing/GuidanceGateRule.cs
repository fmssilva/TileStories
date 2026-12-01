namespace TileStories.Guide
{
    // The fixed gates of the mascot's tips (the Lab's src/guidance/scheduler.js gdGate and gdTourGate; _3.8 section 3.3 step 1; Unity
    // GuidanceScheduler's gates). Editor rows guide.the-mascot-speaks-up.overall and the-groups-and-their-items (During a tour). No
    // option breaks them; a pulled item passes the limits, never the gates:
    //   Guidance On; not during an Editor demo; quiet while the first pages run; the visitor's Tips Off; quiet in a route the visitor
    //   leads; one at a time; never over a sentence; quiet while a system state shows; a panel open (Ask about the view among them, so
    //   never over an answer) or the dock at Full; the phone moving and 0.7 s after; then, unless a card is opening (the visitor's own
    //   act answered), a touch or a scroll in the last 0.8 s and the card's first 1.5 s.
    //   In a tour: quiet, except an item allowed Between steps, at a pause between two steps.
    // The scheduler's limits, scores and the visit's stage (gdPick) are left for the guidance block (PORT_MAP section 8). Pure; times
    // in visit seconds. The why words are the Editor's Why not now?, never the visitor's.
    public static class GuidanceGateRule
    {
        public const double MoveS = 0.7;
        public const double TouchS = 0.8;
        public const double CardS = 1.5;

        // Why no tip may show now, or null (Lab gdGate)
        public static string Gate(GuidanceFacts c, double now)
        {
            if (c == null || !c.On) return "Guidance is Off";
            if (c.Demo) return "an Editor demo is showing";
            if (!string.IsNullOrEmpty(c.Pages)) return "quiet while " + c.Pages + " shows";
            if (c.TipsOff) return "the visitor turned Tips Off (Settings > The guide > Tips)";
            if (!string.IsNullOrEmpty(c.Route)) return "quiet during " + c.Route;
            if (!string.IsNullOrEmpty(c.Showing)) return "one at a time: " + c.Showing + " is showing";
            if (c.Speaking) return "never over a sentence: the guide is speaking";
            if (!string.IsNullOrEmpty(c.State)) return "quiet while a system state shows (" + c.State + ")";
            if (!string.IsNullOrEmpty(c.Panel)) return "quiet while " + c.Panel + " is open";
            if (c.DockFull) return "quiet while the dock is at Full";
            if (c.MovedAt != null && now - c.MovedAt.Value < MoveS) return "quiet while the phone moves (and 0.7 s after)";
            if (c.CardOpening) return null;
            if (c.TouchAt != null && now - c.TouchAt.Value < TouchS) return "quiet while the visitor acts (it waits 0.8 s)";
            if (c.ScrollAt != null && now - c.ScrollAt.Value < TouchS) return "quiet while the visitor scrolls (and 0.8 s after)";
            if (c.CardAt != null && now - c.CardAt.Value < CardS) return "quiet in the card's first 1.5 s";
            return null;
        }

        // The tour's gate for one item (Lab gdTourGate): duringTour "between" lets it show at a pause between two steps
        public static string TourGate(string duringTour, GuidanceFacts c)
        {
            if (c == null || !c.InTour) return null;
            if (duringTour != "between") return "quiet in a tour (During a tour: Never)";
            if (!c.BetweenSteps) return "quiet in a tour: it waits for a pause between two steps";
            return null;
        }
    }
}
