using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The one pace of every unprompted offer (the Lab's src/world/suggest-plan.js OFFER_PACE, offerPace, paceAfter, offerFirst; study
    // _4.7 v1 section 5 F1, section 6.7 rules 4-5; _4.5 section 5.1 E2 for the shows; Unity PROPOSED OfferPace). Editor row
    // guide.the-mascot-speaks-up.azu-s-offers (How often: Rarely, Sometimes, Off). Pure: every input is an argument, times are visit
    // seconds.
    //   - At most one unprompted offer every 4 minutes (Rarely: 8); two ignored in a row double the gap; Off: none.
    //   - An ask or a look not before the visit's 3rd minute (the ambient offer answers the visitor's own lingering: at once).
    //   - At most three asks a visit; three Not nows end the suggestions (an ask still comes).
    //   - Nothing while something holds the moment (Busy: never over an answer, a sentence, a card, a panel, a game, another offer),
    //     during a Solemn scene, or for 2 minutes after it.
    //   - Two due at once: the ask first, then the ambient offer, then a look.
    //   - A show: once a visit, never within 10 minutes of another show or a scene, never two shows in a row; How often and the first
    //     minutes do not hold it (the finale is the route's).
    // It lives in Services (the lowest owner): WallTime's day offer (L5), Guide's asks and ambient offer (L9), Stories' shows (L10)
    // and Routes' look suggestions (L11) all ask it. Its words (why) are the Editor's and the log's, never the visitor's.
    public static class OfferPaceRule
    {
        public const double SometimesGapMin = 4;
        public const double RarelyGapMin = 8;
        public const double FirstMin = 3;
        public const double SolemnMin = 2;
        public const int AsksMax = 3;
        public const int NotNowMax = 3;
        public const int IgnoredToDouble = 2;
        public const double FoldS = 8;
        public const int ShowMax = 1;
        public const double ShowGapMin = 10;

        // When two are due at once, the one that speaks first comes first here
        public static readonly IReadOnlyList<OfferKind> Order = new[] { OfferKind.Ask, OfferKind.Ambient, OfferKind.Look };

        // How often's gap in minutes; Off (or a word the list lacks) none
        public static double? GapMin(string often)
        {
            switch (string.IsNullOrEmpty(often) ? "sometimes" : often)
            {
                case "sometimes": return SometimesGapMin;
                case "rarely": return RarelyGapMin;
                default: return null;
            }
        }

        // May an offer of this kind speak now (Lab offerPace)
        public static PaceAnswer May(OfferPaceState st, double now, OfferKind kind)
        {
            st = st ?? new OfferPaceState();
            double? gap = GapMin(st.Often);
            if (gap == null && kind != OfferKind.Show) return new PaceAnswer(false, "off");
            if (st.Busy) return new PaceAnswer(false, "busy");
            if (st.Solemn) return new PaceAnswer(false, "solemn");
            if (st.SolemnEnd != null && now - st.SolemnEnd.Value < SolemnMin * 60)
                return new PaceAnswer(false, "after a solemn scene", st.SolemnEnd.Value + SolemnMin * 60);
            if (kind == OfferKind.Show)
            {
                if (st.Shows >= ShowMax) return new PaceAnswer(false, "one show a visit");
                if (st.LastBigKind == OfferKind.Show) return new PaceAnswer(false, "never two shows in a row");
                if (st.LastBig != null && now - st.LastBig.Value < ShowGapMin * 60)
                    return new PaceAnswer(false, "a show or a scene less than " + ShowGapMin + " min ago", st.LastBig.Value + ShowGapMin * 60);
                return new PaceAnswer(true, "");
            }
            if (kind == OfferKind.Ask && st.Asks >= AsksMax) return new PaceAnswer(false, "three asks");
            if (kind != OfferKind.Ask && st.NotNow >= NotNowMax) return new PaceAnswer(false, "three not nows");
            if (kind != OfferKind.Ambient && st.T0 != null && now - st.T0.Value < FirstMin * 60)
                return new PaceAnswer(false, "the visit's first minutes", st.T0.Value + FirstMin * 60);
            double g = gap.Value * 60 * (st.Ignored >= IgnoredToDouble ? 2 : 1);
            if (st.Last != null && now - st.Last.Value < g) return new PaceAnswer(false, "the gap", st.Last.Value + g);
            return new PaceAnswer(true, "");
        }

        // The pace's state after an offer (Lab paceAfter): a new state, the old one untouched
        public static OfferPaceState After(OfferPaceState st, OfferKind kind, OfferOutcome outcome, double now)
        {
            var s = (st ?? new OfferPaceState()).Copy();
            if (kind == OfferKind.Show || kind == OfferKind.Scene)
            {
                if (kind == OfferKind.Show && outcome == OfferOutcome.Shown) s.Shows++;
                if (outcome == OfferOutcome.Played)
                {
                    s.LastBig = now;
                    s.LastBigKind = kind;
                }
                return s;
            }
            switch (outcome)
            {
                case OfferOutcome.Shown:
                    s.Last = now;
                    if (kind == OfferKind.Ask) s.Asks++;
                    break;
                case OfferOutcome.Ignored:
                    s.Ignored++;
                    break;
                case OfferOutcome.NotNow:
                    s.NotNow++;
                    s.Ignored = 0;
                    break;
                case OfferOutcome.Taken:
                    s.Ignored = 0;
                    break;
            }
            return s;
        }

        // Of the kinds due at the same moment, the one that speaks first (Lab offerFirst); null when none
        public static OfferKind? First(IEnumerable<OfferKind> kinds)
        {
            var due = (kinds ?? Enumerable.Empty<OfferKind>()).Where(k => Order.Contains(k)).ToList();
            if (due.Count == 0) return null;
            return due.OrderBy(k => Order.ToList().IndexOf(k)).First();
        }
    }
}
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
