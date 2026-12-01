namespace TileStories.Services
{
    // The kinds of unprompted offer the one pace holds (the Lab's offerPace kinds): an in-tour ask, the ambient offer (a place held in
    // view), a look suggestion, a show (a moment, the route's finale), and a scene (only recorded: it starts the 10 minutes)
    public enum OfferKind
    {
        Ask,
        Ambient,
        Look,
        Show,
        Scene,
    }

    // What became of an offer (the Lab's paceAfter outcomes): shown (it counts), taken (answered), ignored (it folded unanswered after
    // its 8 s), not now, played (a show or a scene that played)
    public enum OfferOutcome
    {
        Shown,
        Taken,
        Ignored,
        NotNow,
        Played,
    }

    // The visit's pace memory, in visit seconds (the Lab's st, in ms). SERVICES-OWNED: every domain that offers unprompted (Guide,
    // WallTime's day offer, Stories, Routes) reads the one pace; the host keeps one per visit.
    public sealed class OfferPaceState
    {
        // How often (7.4 Azu's offers): rarely | sometimes | off
        public string Often = "sometimes";
        public double? T0;
        public double? Last;
        public int Ignored;
        public int NotNow;
        public int Asks;
        public bool Solemn;
        public double? SolemnEnd;

        // Something holds every offer now: a game, a sentence, a card, a panel, the welcome, another offer, an answer open
        public bool Busy;
        public int Shows;
        public double? LastBig;
        public OfferKind? LastBigKind;

        public OfferPaceState Copy() => (OfferPaceState)MemberwiseClone();
    }

    // May an offer speak now: ok, and why not ("" when ok), and when it may (visit seconds) when known
    public readonly struct PaceAnswer
    {
        public readonly bool Ok;
        public readonly string Why;
        public readonly double? At;

        public PaceAnswer(bool ok, string why, double? at = null)
        {
            Ok = ok;
            Why = why ?? "";
            At = at;
        }
    }
}
