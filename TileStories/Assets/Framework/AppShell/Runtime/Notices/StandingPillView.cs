// Where to stand: the pill beside the visitor figure.
// Reads the wall's StandingFlow: a best-view hint (wall.stand, Tip) waits for the one slot and never shows over a sentence of the guide, one at a time;
// Too close (wall.too_close) is a safety notice, shown at once whatever the settings. A toast or system TsNotice, compact, with the person icon, on the notices layer at StandingFlow.PillAt, never in the dock.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    public sealed class StandingPillView
    {
        public const string Icon = TsIcons.You, PillName = "standing-pill";

        private string _drawn = "";
        private bool _shown;

        public TsNotice Notice { get; private set; }
        public string Showing { get; private set; } = "";
        public Rect? At { get; private set; }

        public Func<StandingFlow> Flow = () => AppLaunchHost.Wall != null && AppLaunchHost.Wall.TryGetComponent(out WorldLayer layer) ? layer.Standing : null;

        public void Reset()
        {
            _drawn = "";
            Notice?.RemoveFromHierarchy();
            Notice = null;
            Showing = "";
            At = null;
        }

        public void Sync(VisualElement layer, SystemNoticeDock dock, AppUnpromptedHost slot, bool open)
        {
            if (layer == null || slot == null) return;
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
            if (key != _drawn)
            {
                _drawn = key;
                Notice?.RemoveFromHierarchy();
                Showing = id;
                Notice = id == "" ? null : Make(pill);
                if (Notice != null)
                {
                    Notice.name = PillName;
                    Notice.style.position = Position.Absolute;
                    Notice.style.visibility = Visibility.Hidden;
                    layer.Add(Notice);
                }
            }
            Place(layer, dock, flow, open);
        }

        private void Place(VisualElement layer, SystemNoticeDock dock, StandingFlow flow, bool open)
        {
            At = null;
            if (Notice == null) return;
            var size = Notice.layout.size;
            var notices = dock != null && dock.childCount > 0 ? new[] { dock.worldBound } : null;
            var at = open && flow != null && !float.IsNaN(size.x) ? flow.PillAt(size, notices) : null;
            Notice.style.visibility = at.HasValue ? Visibility.Visible : Visibility.Hidden;
            if (!at.HasValue) return;
            var origin = layer.worldBound.position;
            Notice.style.left = at.Value.x - origin.x;
            Notice.style.top = at.Value.y - origin.y;
            At = at;
        }

        public static TsNotice Make(StandingHint hint) =>
            hint == StandingHint.TooClose
                ? new TsNotice(AppWords.Get(StandingRule.Word(hint)), "system", "warn") { Icon = Icon, Compact = true }
                : new TsNotice(AppWords.Get(StandingRule.Word(hint)), "toast") { Icon = Icon, Compact = true };
    }
}
