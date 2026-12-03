using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The visit's one slot for everything unprompted, over UnpromptedRule.
    // The visit's one slot (the Lab's ui.unp with unpromptedMayNow, unpromptedAfter, unpromptedNotice): one UnpromptedState for the
    // visit, its time in visit seconds and its visit from the clock handed in (AppVisit's), a new visit starting the pace and the
    // once-a-visit memory again. A view asks May(id) before it shows, tells Show / Answer; a system notice tells SystemNotice as it docks
    // and leaves. Each study outcome is one `unprompted <ev>` line with what = the record's id. Plain C#: AppUnprompted composes it.
    public sealed class AppUnpromptedHost
    {
        private readonly Func<double> _now;
        private readonly Func<string> _visit;
        private readonly Dictionary<string, Func<bool>> _drawn = new Dictionary<string, Func<bool>>();

        public readonly UnpromptedRegistry Registry;
        public readonly UnpromptedState State = new UnpromptedState();

        // Why the app is busy for every slot client now ("" free: UnpromptedRule.Busy)
        public Func<string> Busy = () => "";

        // The offer pace's How often (Guide 7.4: none in Unity yet, the pace's default)
        public Func<string> Often = () => "sometimes";

        // One per change of the slot or the dock
        public event Action Changed;

        // now: visit seconds; visit: the visit's id (a change is a new visit)
        public AppUnpromptedHost(UnpromptedRegistry registry, Func<double> now, Func<string> visit)
        {
            Registry = registry ?? new UnpromptedRegistry();
            _now = now ?? (() => 0);
            _visit = visit ?? (() => "");
        }

        // A record that holds the slot while its view is drawn hands its view's test here (the consent's page, the pack's offer)
        public void Drawing(string id, Func<bool> drawn) => _drawn[id] = drawn;

        // The slot now: the system notices docked, the client holding it, why the app is busy
        public UnpromptedSlot Slot
        {
            get
            {
                Follow();
                string showing = UnpromptedRule.Showing(State, Registry, IsDrawn, _now(), false);
                return UnpromptedRule.Slot(State, Registry, showing, false, Busy != null ? Busy() : "");
            }
        }

        // May this record show now, and why not
        public PaceAnswer Why(string id)
        {
            var slot = Slot;
            var pace = UnpromptedRule.PaceNow(State, Often != null ? Often() : null, 0, false, null);
            return UnpromptedRule.May(Registry.Of(id), slot, pace, State.Done, _now());
        }

        public bool May(string id) => Why(id).Ok;

        // The record's view appeared: it takes the slot (a system notice: SystemNotice)
        public void Show(string id) => Answer(id, UnpromptedOutcome.Shown);

        // What became of it: taken, not now, ignored, ended (each study outcome logged once)
        public void Answer(string id, UnpromptedOutcome outcome)
        {
            Follow();
            Log(UnpromptedRule.After(State, Registry.Of(id), outcome, _now()), id);
            Changed?.Invoke();
        }

        // A system notice in or out of the dock; mark: a compact one (it never holds the slot)
        public void SystemNotice(string id, bool on, bool mark = false)
        {
            Follow();
            var outcome = UnpromptedRule.Notice(State, id, on, mark);
            if (outcome == null) return;
            Log(StudyEventRule.UnpromptedEv(outcome.Value), id);
            Changed?.Invoke();
        }

        // The dock's notices in their order (marks included), silent ones left out: they draw nothing
        public List<string> Dock()
        {
            var ids = new List<string>(State.Notices);
            ids.AddRange(State.Marks);
            ids.RemoveAll(i => Registry.Of(i) != null && Registry.Of(i).Silent);
            return UnpromptedRule.Dock(Registry, ids);
        }

        // New visitor: nothing shown, the visit forgotten
        public void NewVisitor()
        {
            UnpromptedRule.Forgotten(State);
            Changed?.Invoke();
        }

        private bool IsDrawn(string id) => _drawn.TryGetValue(id, out var drawn) && drawn != null && drawn();

        private void Follow() => UnpromptedRule.ForVisit(State, _visit() ?? "");

        private static void Log(string ev, string id)
        {
            if (ev != null) AppMetrics.Log("unprompted", ev, id);
        }
    }
}
