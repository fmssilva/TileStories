using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The one registry of everything unprompted (the Lab's services/unprompted.js UNPROMPTED + unpromptedDef, round L2e; _6.0 §2 and
    // §9): an instance composed at boot from each owner's Registrations (AppUnprompted.Build), every thing registered once.
    public sealed class UnpromptedRegistry
    {
        private readonly List<UnpromptedDecl> things = new List<UnpromptedDecl>();

        // In registration order
        public IReadOnlyList<UnpromptedDecl> All => things;

        // In the manager's order (class, then priority, higher first; a tie keeps registration order: the Lab's stable sort)
        public IReadOnlyList<UnpromptedDecl> InOrder => things.OrderBy(UnpromptedRule.Rank).ToList();

        public void Register(UnpromptedDecl decl)
        {
            if (decl == null || decl.Id == "") throw new ArgumentException("an unprompted thing needs an id");
            if (Of(decl.Id) != null) throw new ArgumentException("Unprompted " + decl.Id + " registered twice");
            if (decl.Pace == UnpromptedPace.Offer && decl.Kind == null) throw new ArgumentException("Unprompted " + decl.Id + ": an offer-paced thing needs its kind");
            things.Add(decl);
        }

        public UnpromptedDecl Of(string id) => things.FirstOrDefault(t => t.Id == id);
    }

    // The one manager of everything unprompted: its pure rules (the Lab's services/unprompted-plan.js unpromptedSystem, unpromptedRank,
    // unpromptedMay, unpromptedNext, and services/unprompted.js unpromptedAfter, unpromptedNotice, unpromptedShowing, unpromptedBusy,
    // unpromptedFree, unpromptedHolds, unpromptedDockOrder; round L2e). Everything the app shows without the visitor asking is one record
    // of the registry: its class, its priority and its pacing.
    //   - System notices (safety, notice) never wait: they stack in their dock by class and priority (a safety one first); a compact one
    //     (a mark) never holds the slot.
    //   - The rest share ONE slot: one at a time; never while a system notice (not a mark) or the visitor's own answer shows; never while
    //     the app is busy (the first pages, a sentence, the welcome, On tap); then the record's own pacing: once a visit, and the offer
    //     pace (OfferPaceRule: How often's gap, the visit's first 3 minutes, a Solemn scene, three asks, three Not nows, the shows).
    // Times are visit seconds (OfferPaceRule's). Pure: the state is the host's, passed in; only the methods named for it change it.
    public static class UnpromptedRule
    {
        // A system notice: it never waits for the slot
        public static bool IsSystem(UnpromptedDecl d) => d != null && (d.Class == UnpromptedClass.Safety || d.Class == UnpromptedClass.Notice);

        // The manager's order of a thing (smaller first): its class, then its priority, higher first
        public static int Rank(UnpromptedDecl d) => (int)d.Class * 100 - d.Priority;

        // May this thing show now? pace: the offer pace's state now (PaceNow); done: the things shown this visit
        public static PaceAnswer May(UnpromptedDecl d, UnpromptedSlot slot, OfferPaceState pace, ICollection<string> done, double now)
        {
            slot = slot ?? new UnpromptedSlot();
            if (d == null) return new PaceAnswer(false, "not registered");
            if (d.Class == UnpromptedClass.Safety) return new PaceAnswer(true, "");
            if (slot.Safety) return new PaceAnswer(false, "a safety notice shows");
            if (d.Class == UnpromptedClass.Notice) return new PaceAnswer(true, "");
            if (slot.Notices != null && slot.Notices.Count > 0) return new PaceAnswer(false, "a system notice shows first (" + slot.Notices[0] + ")");
            if (slot.Answer && d.Class != UnpromptedClass.Answer) return new PaceAnswer(false, "the visitor's own answer is open");
            if (!string.IsNullOrEmpty(slot.Showing) && slot.Showing != d.Id) return new PaceAnswer(false, "one at a time: " + slot.Showing + " shows");
            if (!string.IsNullOrEmpty(slot.Busy)) return new PaceAnswer(false, slot.Busy);
            if (d.Once && done != null && done.Contains(d.Id)) return new PaceAnswer(false, "once a visit");
            if (d.Pace == UnpromptedPace.Offer) return OfferPaceRule.May(pace, now, d.Kind ?? OfferKind.Look);
            return new PaceAnswer(true, "");
        }

        // Of the things due at once, the one that shows first (null: none may)
        public static UnpromptedDecl Next(IEnumerable<UnpromptedDecl> due, UnpromptedSlot slot, OfferPaceState pace, ICollection<string> done, double now) =>
            (due ?? Enumerable.Empty<UnpromptedDecl>()).OrderBy(Rank).FirstOrDefault(d => May(d, slot, pace, done, now).Ok);

        // The dock's order of two notices (smaller first): their class and priority; an id the registry lacks counts as a notice
        public static int DockOrder(UnpromptedRegistry reg, string a, string b) => RankOf(reg, a) - RankOf(reg, b);

        // The notices of a dock in its order
        public static List<string> Dock(UnpromptedRegistry reg, IEnumerable<string> ids) => (ids ?? Enumerable.Empty<string>()).OrderBy(i => RankOf(reg, i)).ToList();

        // The offer pace's state now: the visit's memory with How often, the visit's start and the Solemn scene from their owners. A
        // Solemn scene's end of 0 is none (the Lab's falsy 0: without it a visit's first 2 minutes would read "after a solemn scene")
        public static OfferPaceState PaceNow(UnpromptedState st, string often, double? t0, bool solemn, double? solemnEnd)
        {
            var p = (st?.Offer ?? new OfferPaceState()).Copy();
            p.Often = string.IsNullOrEmpty(often) ? "sometimes" : often;
            p.T0 = t0;
            p.Solemn = solemn;
            p.SolemnEnd = solemnEnd.HasValue && solemnEnd.Value != 0 ? solemnEnd : null;
            return p;
        }

        // A new visit starts the pace and the once-a-visit memory again (the Lab's unpromptedState)
        public static void ForVisit(UnpromptedState st, string visit)
        {
            if (st.Visit == visit) return;
            st.Visit = visit;
            st.Offer = new OfferPaceState();
            st.Done = new HashSet<string>();
        }

        // New visitor: nothing shown, the visit forgotten (the Lab's visitor.forgotten)
        public static void Forgotten(UnpromptedState st)
        {
            st.Visit = null;
            st.Showing = "";
        }

        // What happened to a thing (the Lab's unpromptedAfter); paceKind: the pace kind it counts as when not its own (a show's scene).
        // Returns the study event's ev (StudyEventRule.UnpromptedEv), or null
        public static string After(UnpromptedState st, UnpromptedDecl d, UnpromptedOutcome outcome, double now, OfferKind? paceKind = null)
        {
            if (d == null) throw new ArgumentException("an unprompted thing must be registered (UnpromptedRegistry)");
            var kind = paceKind ?? d.Kind;
            if ((d.Pace == UnpromptedPace.Offer || paceKind != null) && kind != null && PaceOutcome(outcome) is OfferOutcome o)
                st.Offer = OfferPaceRule.After(st.Offer, kind.Value, o, now);
            if (outcome == UnpromptedOutcome.Shown)
            {
                st.Done.Add(d.Id);
                if (!IsSystem(d))
                {
                    st.Showing = d.Id;
                    st.ShownAt = now;
                }
            }
            else if (st.Showing == d.Id && outcome != UnpromptedOutcome.Played) st.Showing = "";
            return StudyEventRule.UnpromptedEv(outcome);
        }

        // A system notice in or out of its dock (the Lab's unpromptedNotice); mark: a compact one, never holding the slot. Returns Shown
        // when it came in, Ended when it left, null when nothing changed for the study
        public static UnpromptedOutcome? Notice(UnpromptedState st, string id, bool on, bool mark)
        {
            bool was = st.Notices.Contains(id) || st.Marks.Contains(id);
            st.Notices.RemoveAll(x => x == id);
            st.Marks.RemoveAll(x => x == id);
            if (on) (mark ? st.Marks : st.Notices).Add(id);
            if (on && !was) return UnpromptedOutcome.Shown;
            if (!on && was) return UnpromptedOutcome.Ended;
            return null;
        }

        // The slot's client now (the Lab's unpromptedShowing): the thing shown last while its view is drawn (one without a view: until it
        // folds), else guidance's tip while one shows. A client no longer drawn leaves the slot
        public static string Showing(UnpromptedState st, UnpromptedRegistry reg, Func<string, bool> drawn, double now, bool tipShowing)
        {
            var d = string.IsNullOrEmpty(st.Showing) ? null : reg?.Of(st.Showing);
            if (d != null && (d.HoldsWhileDrawn ? drawn != null && drawn(d.Id) : now - st.ShownAt < OfferPaceRule.FoldS)) return d.Id;
            st.Showing = "";
            return tipShowing ? GuidanceTip : "";
        }

        public const string GuidanceTip = "guidance.tip";

        // The slot now (the Lab's unpromptedSlot)
        public static UnpromptedSlot Slot(UnpromptedState st, UnpromptedRegistry reg, string showing, bool answerOpen, string busy) => new UnpromptedSlot
        {
            Notices = st.Notices.ToList(),
            Safety = st.Notices.Any(n => reg?.Of(n)?.Class == UnpromptedClass.Safety),
            Showing = showing ?? "",
            Answer = answerOpen,
            Busy = busy ?? "",
        };

        // Why the app is busy for every slot client now ("" free), the first that holds
        public static string Busy(bool firstPagesRun, bool guideSpeaking, bool welcomePlays, bool onTapOpen) =>
            firstPagesRun ? "the first pages run" : guideSpeaking ? "never over a sentence: the guide is speaking"
            : welcomePlays ? "the welcome plays" : onTapOpen ? "On tap is open" : "";

        // The slot is free: an owner's own free moment builds on it (the Lab's unpromptedFree: the ambient offer, the in-tour asks)
        public static bool Free(UnpromptedSlot s) => s != null && (s.Notices == null || s.Notices.Count == 0) && !s.Safety && string.IsNullOrEmpty(s.Showing) && !s.Answer && string.IsNullOrEmpty(s.Busy);

        // What holds this client back, by its Editor name (a system notice first, then another client); null when nothing does
        // (guidance's status line reads it for its tip)
        public static string Holds(UnpromptedRegistry reg, UnpromptedSlot s, string id)
        {
            string n = s?.Notices != null && s.Notices.Count > 0 ? s.Notices[0] : null, o = s?.Showing;
            if (n != null) return reg?.Of(n)?.Name ?? n;
            if (!string.IsNullOrEmpty(o) && o != id) return reg?.Of(o)?.Name ?? o;
            return null;
        }

        // The Editor's read-only row (App > 1.5 Policy > What plays at once > Unprompted things): each thing's line and its (i)
        public static string ClassName(UnpromptedClass c) =>
            new[] { "Safety", "System notice", "The visitor's answer", "Ask", "Offer", "Remark", "Tip" }[(int)c];

        public static string PaceName(UnpromptedPace p) =>
            new[] { "the offer pace (How often, 7.4)", "Talkativeness (7.4)", "while its state holds", "its own ladder or timer", "once a visit" }[(int)p];

        public static (string Name, string Value, string Help) Row(UnpromptedDecl d) => (
            (d.Planned != "" ? "(planned, " + d.Planned + ") " : "") + d.Name,
            ClassName(d.Class) + " · " + PaceName(d.Pace) + " · node " + d.Node,
            "Its owner: " + d.Owner + ". " + (IsSystem(d) ? "A system notice: it shows at once, in the dock by its class and priority."
                : "It waits for the one slot: no notice, nothing else showing, the visitor's own answer closed."));

        private static int RankOf(UnpromptedRegistry reg, string id)
        {
            var d = reg?.Of(id);
            return d != null ? Rank(d) : (int)UnpromptedClass.Notice * 100;
        }

        private static OfferOutcome? PaceOutcome(UnpromptedOutcome o) =>
            o == UnpromptedOutcome.Shown ? OfferOutcome.Shown : o == UnpromptedOutcome.Taken ? OfferOutcome.Taken : o == UnpromptedOutcome.NotNow ? OfferOutcome.NotNow
            : o == UnpromptedOutcome.Ignored ? OfferOutcome.Ignored : o == UnpromptedOutcome.Played ? OfferOutcome.Played : (OfferOutcome?)null;
    }
}

namespace TileStories.Services
{
    // An unprompted thing's class, in the manager's one order (the Lab's UNPROMPTED_CLASSES): safety > notice > the visitor's own answer
    // > ask > offer > remark > tip. Safety and notice are the system notices: they never wait
    public enum UnpromptedClass
    {
        Safety,
        Notice,
        Answer,
        Ask,
        Offer,
        Remark,
        Tip,
    }

    // How a thing is paced once the slot is free (the Lab's UNPROMPTED_PACES): the offer pace (OfferPaceRule), guidance's scheduler by
    // Talkativeness, while its state holds (never queued), its owner's own ladder or timer, once a visit
    public enum UnpromptedPace
    {
        Offer,
        Tips,
        State,
        Own,
        Once,
    }

    // What happened to an unprompted thing (the Lab's unpromptedAfter outcomes): shown (it takes the slot), taken (answered), not now,
    // ignored (it folded unanswered), ended (it left the slot), played (a show or a scene played: the pace's 10 minutes)
    public enum UnpromptedOutcome
    {
        Shown,
        Taken,
        NotNow,
        Ignored,
        Ended,
        Played,
    }

    // One unprompted thing, registered once by its owner (the Lab's unpromptedDef record): its class, its offer kind (an offer-paced one's:
    // ask, ambient, look, show), its priority (higher first in its class), its pace, once a visit, whether it holds the slot while its view
    // is drawn (the Lab's el; without one it holds it until it folds, OfferPaceRule.FoldS), its Editor name, its owner's Editor node, its
    // Unity owner, the block it waits for when planned, silent (a state with nothing said: Bright light)
    public sealed class UnpromptedDecl
    {
        public readonly string Id;
        public readonly UnpromptedClass Class;
        public readonly OfferKind? Kind;
        public readonly int Priority;
        public readonly UnpromptedPace Pace;
        public readonly bool Once;
        public readonly bool HoldsWhileDrawn;
        public readonly string Name;
        public readonly string Node;
        public readonly string Owner;
        public readonly string Planned;
        public readonly bool Silent;

        public UnpromptedDecl(string id, UnpromptedClass cls, UnpromptedPace pace, int priority, string name, string node, string owner,
            OfferKind? kind = null, bool once = false, bool holdsWhileDrawn = false, string planned = "", bool silent = false)
        {
            Id = id ?? "";
            Class = cls;
            Pace = pace;
            Priority = priority;
            Name = name ?? "";
            Node = node ?? "";
            Owner = owner ?? "";
            Kind = kind;
            Once = once;
            HoldsWhileDrawn = holdsWhileDrawn;
            Planned = planned ?? "";
            Silent = silent;
        }
    }

    // The slot now (the Lab's unpromptedSlot): the system notices showing (marks left out), a safety one among them, the one slot's
    // client, the visitor's own answer open, why the app is busy ("" free)
    public sealed class UnpromptedSlot
    {
        public IReadOnlyList<string> Notices = Array.Empty<string>();
        public bool Safety;
        public string Showing = "";
        public bool Answer;
        public string Busy = "";
    }

    // The manager's memory (the Lab's ui.unp): the system notices in the dock, the compact ones (marks), the slot's client and when it
    // showed, the visit it counts for, the offer pace's state and the things shown this visit. The host's (AppShell's slot host) one
    // instance; UnpromptedRule changes it, nothing else does
    public sealed class UnpromptedState
    {
        public List<string> Notices = new List<string>();
        public List<string> Marks = new List<string>();
        public string Showing = "";
        public double ShownAt;
        public string Visit;
        public OfferPaceState Offer = new OfferPaceState();
        public HashSet<string> Done = new HashSet<string>();
    }
}
