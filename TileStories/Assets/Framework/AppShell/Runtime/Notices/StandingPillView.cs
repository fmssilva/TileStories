// Where to stand: the short pill in the dock, through the slot.
// Reads the wall's StandingFlow: a best-view hint (wall.stand, Tip) waits for the one slot and never shows over a sentence of the guide, one at a time;
// Too close (wall.too_close) is a safety notice, shown at once whatever the settings. A toast or system TsNotice, compact, with the person icon.
using System;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    public sealed class StandingPillView
    {
        public const string Icon = TsIcons.You;

        private string _drawn = "";
        private bool _shown;

        public TsNotice Notice { get; private set; }
        public string Showing { get; private set; } = "";

        public Func<StandingFlow> Flow = () => AppLaunchHost.Wall != null && AppLaunchHost.Wall.TryGetComponent(out WorldLayer layer) ? layer.Standing : null;

        public void Reset() => _drawn = "";

        public void Sync(SystemNoticeDock dock, AppUnpromptedHost slot)
        {
            if (dock == null || slot == null) return;
            var flow = Flow();
            var pill = flow != null ? flow.Pill : StandingHint.Ok;
            bool tooClose = pill == StandingHint.TooClose;
            slot.SystemNotice(WallRegistrations.TooCloseId, tooClose);
            bool want = pill != StandingHint.Ok && !tooClose;
            if (want && !_shown && slot.May(WallRegistrations.StandId))
            {
                _shown = true;
                slot.Drawing(WallRegistrations.StandId, () => Notice != null && Notice.panel != null && Showing == WallRegistrations.StandId);
                slot.Show(WallRegistrations.StandId);
            }
            else if (_shown && (!want || slot.Slot.Busy != ""))
            {
                _shown = false;
                slot.Answer(WallRegistrations.StandId, UnpromptedOutcome.Ended);
            }
            string id = tooClose ? WallRegistrations.TooCloseId : _shown ? WallRegistrations.StandId : "";
            string key = id + "|" + (id != "" ? StandingRule.Word(pill) + "|" + AppWords.Language : "");
            if (key == _drawn) return;
            _drawn = key;
            if (Showing != "" && Showing != id) dock.Put(Showing, null);
            Showing = id;
            Notice = id == "" ? null : Make(pill);
            if (id != "") dock.Put(id, Notice);
        }

        public static TsNotice Make(StandingHint hint) =>
            hint == StandingHint.TooClose
                ? new TsNotice(AppWords.Get(StandingRule.Word(hint)), "system", "warn") { Icon = Icon, Compact = true }
                : new TsNotice(AppWords.Get(StandingRule.Word(hint)), "toast") { Icon = Icon, Compact = true };
    }
}
