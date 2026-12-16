using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The app's one router: every screen, sheet stop, overlay and path change goes through RouterRule here.
    // One RouterState; each call asks the pure rule and raises one Changed per change it made, in order, and PageReturned for a page shown
    // again (a "page" change going back). The launch's rule (AppFlowRule) moves the same state and hands its changes to Raise. Nothing is
    // saved and nothing is logged (the v1 event list has no screen event). WallPictureOn: the camera's picture is there (true until the
    // camera's own block). InnerBack: the shown page's own steps (the card's menu, row, Full → Half → Peek, its close), asked after the
    // overlays and before the path's line (MD-548 with Q1; set by the screens host). OwnsBackKey: the screens host reads the Back key.
    public sealed class AppRouter : IScreenRouter
    {
        private readonly AppScreenSet _set;

        public RouterState State { get; } = new RouterState();
        public bool WallPictureOn { get; set; } = true;
        public Func<bool> InnerBack { get; set; }
        public bool OwnsBackKey { get; set; }
        // An address's name (MD-518, NB-74: never stored): a screen key → its word; else the show-target registry's last node
        public Func<string, string> NameOf { get; set; } = DefaultName;
        // An address's picture for the path's list (a media path, "" none: the row shows its kind's icon); composed at boot (AppScreens)
        public Func<string, string> PictureOf { get; set; } = _ => "";

        // One change of what the phone shows
        public event Action<RouterChange> Changed;
        public event Action<string, object> PageReturned;
        public event Action PathChanged;

        public AppRouter(AppScreenSet set) => _set = set ?? throw new ArgumentNullException(nameof(set));

        public string View => State.View;
        public string Stop => State.Stop;

        public void Go(string screen, string stop = null, bool reset = false) => Raise(RouterRule.Go(State, screen, _set.Screens, stop, reset));

        public void SheetTo(string stop) => Raise(RouterRule.SheetTo(State, stop, WallPictureOn, _set.Screens));

        public bool Open(string overlay) => Overlay(overlay, true);

        public bool Close(string overlay) => Overlay(overlay, false);

        public bool IsOpen(string overlay) => RouterRule.IsOpen(State, overlay);

        // Back: the top overlay, the shown page's own steps, one line of the path (the root: the path closed), the open sheet, the screen
        // before; null when there is nothing to go back to
        public string Back()
        {
            if (State.Overlays.Count == 0 && InnerBack?.Invoke() == true) return "inner";
            var changes = new List<RouterChange>();
            string left = RouterRule.Back(State, WallPictureOn, _set.Screens, _set.Overlays, changes);
            Raise(changes);
            return left;
        }

        public void Visit(string address, string kind, string jump = "", bool start = false, object state = null) =>
            Raise(RouterRule.Visit(State, address, kind, jump, start, state));

        public void Keep(string address, object state, string now = null)
        {
            RouterRule.Keep(State, address, state, now);
            NotePath(false);
        }

        public bool ReturnTo(string address)
        {
            var changes = RouterRule.ReturnTo(State, address);
            Raise(changes);
            return changes.Count > 0;
        }

        public void ClosePath() => Raise(RouterRule.ClosePath(State, WallPictureOn, _set.Screens));

        public string Here => State.History.Count >= 2 ? State.History[State.History.Count - 1].Address : "";

        public void BeginGuide() => RouterRule.BeginGuide(State);

        public void EndGuide() => RouterRule.EndGuide(State);

        // The head's path in names: the base's word, the root's place (else its own name), the previous page's name
        public PathCrumbNames Crumb()
        {
            var c = RouterRule.Crumb(State);
            if (c == null) return null;
            string place = PlaceOf(c.Root);
            return new PathCrumbNames
            {
                Base = Name(c.BaseScreen), BaseKey = c.BaseScreen, Place = place != "" ? Name(place) : Name(c.Root), Previous = Name(c.Previous), Skipped = c.Skipped, Pages = c.Pages,
            };
        }

        public IReadOnlyList<PathRow> List()
        {
            var rows = new List<PathRow>();
            var lines = RouterRule.List(State);
            for (int i = 0; i < lines.Count; i++)
            {
                var l = lines[i];
                rows.Add(new PathRow
                {
                    Address = l.Address, Name = Name(l.Address), Kind = l.Kind, Jump = l.Jump, From = l.From, Here = i == 0, Start = i == lines.Count - 1,
                    Picture = PictureOf?.Invoke(l.Address) ?? "", Icon = IconOf(l.Kind),
                });
            }
            return rows;
        }

        // A page kind's icon in the path's list (MD-549; the app names its kinds, the kit's list only shows the icon)
        public static string IconOf(string kind) => kind switch
        {
            "card" => "pin",
            "gallery" => "gallery",
            "item" or "viewer" => "image",
            "story" => "tour",
            "game" => "star",
            _ => "",
        };

        // Tell the listeners of changes a rule already made on State (the launch's); a page shown again also raises PageReturned
        public void Raise(IEnumerable<RouterChange> changes)
        {
            bool path = false;
            foreach (var c in new List<RouterChange>(changes))
            {
                Changed?.Invoke(c);
                if (c.Kind == RouterRule.PageChange && c.Back) PageReturned?.Invoke(c.To, c.State);
                path |= c.Kind == RouterRule.PageChange || c.Id == PathList.Overlay;
            }
            NotePath(path);
        }

        // PathChanged once when the path or the list moved (`changed`: a page change was raised) since the last note
        private void NotePath(bool changed)
        {
            string mark = PathMark();
            if (!changed && mark == _lastMark) return;
            _lastMark = mark;
            PathChanged?.Invoke();
        }

        // What a head and the list draw from: the path's pages and whether the list is open (a change raises PathChanged once)
        private string _lastMark = "";
        private string PathMark()
        {
            var parts = new List<string>(State.History.Count + 1);
            foreach (var l in State.History) parts.Add(l.Address);
            parts.Add(RouterRule.IsOpen(State, PathList.Overlay) ? "list" : "");
            return string.Join("|", parts);
        }

        private bool Overlay(string overlay, bool on)
        {
            var changes = new List<RouterChange>();
            bool now = RouterRule.SetOverlay(State, overlay, on, _set.Overlays, changes);
            Raise(changes);
            return now;
        }

        private string Name(string address) => string.IsNullOrEmpty(address) ? "" : NameOf?.Invoke(address) ?? "";

        // The place of a root page ("poi:<id>" of "poi:<id>/s:media"), "" when it is not a place's
        public static string PlaceOf(string address)
        {
            var segments = ShowTarget.Parse(address ?? "");
            return segments != null && segments.Count > 0 && segments[0].Prefix == ShowTarget.Place ? segments[0].ToString() : "";
        }

        // The framework's names: a base's word (the wall, Explore, You); a page's name from the app's show targets: its deepest node that
        // resolves (a viewer page under a block takes the block's name); "" when nothing resolves
        public static string DefaultName(string address)
        {
            if (address == RouterRule.Main) return AppWords.Get("main_bar_wall");
            if (address == RouterRule.Explore) return AppWords.Get("explore_title");
            if (address == RouterRule.You) return AppWords.Get("main_bar_you");
            var targets = AppShowTargets.Current;
            var segments = ShowTarget.Parse(address ?? "");
            if (targets == null || segments == null) return "";
            for (int n = segments.Count; n >= 1; n--)
            {
                var nodes = targets.Resolve(ShowTarget.Format(segments.GetRange(0, n)));
                if (nodes != null && nodes.Count > 0) return nodes[nodes.Count - 1].Name ?? "";
            }
            return "";
        }
    }
}
