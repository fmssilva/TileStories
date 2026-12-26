// The lost wall applied: fade, Lost places, question, found notice.
// One per WorldLayer, ticked with it: steps WallViewRule over the AR session; Faded turns the session's content channel off and puts every place in the world in Lost
// (the page kept, the active piece frozen on the glass, the rest faded); Found plays one light haptic and shows FoundShown; Asking is the question's place (ArPopHost), asked once per place per visit (AppVisit's start), never for a place that only held its On tap (it freezes, U-CL-WALL-WORLD Q2).
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Wall
{
    public enum OffWallAnswer { Screen, Continue, Back }

    public sealed class OffWallFlow
    {
        private readonly WorldLayer _layer;
        private readonly HashSet<string> _continued = new HashSet<string>();
        private readonly Dictionary<PlaceWorldGroup, PlaceState> _lost = new();
        private WallViewStatus _status = new WallViewStatus();
        private string _asked = "";
        private long _visit;

        internal OffWallFlow(WorldLayer layer) => _layer = layer;

        public static float SettleS => KitTheme.Number("--ts-duration-piece-settle");

        public WallView View => _status.View;
        public string Asking => _status.Asking;
        public bool Faded => _status.Faded;
        public bool FoundShown => _status.FoundS >= 0;
        public bool Continuing { get; private set; }
        public bool GuideSpeaking { get; set; }
        public Func<ArSessionState?> SessionStandIn { get; set; }
        public IReadOnlyCollection<string> Continued => _continued;

        public event Action<string> Asked;
        public event Action Found;
        public event Action Changed;

        public bool WasAsked(string place) => !string.IsNullOrEmpty(place) && _continued.Contains(place);

        public void Answer(OffWallAnswer answer)
        {
            string place = _status.Asking;
            if (place == "") return;
            _continued.Add(place);
            _status = WallViewRule.Answered(_status);
            Continuing = answer != OffWallAnswer.Screen;
            if (answer == OffWallAnswer.Screen)
                foreach (var g in _layer.Places.ToList()) g?.ReturnAll();
            Log("answered " + answer + " for " + place);
            Changed?.Invoke();
        }

        public void FoundSeen()
        {
            if (!FoundShown) return;
            _status = WallViewRule.FoundSeen(_status);
            Changed?.Invoke();
        }

        public void Forget()
        {
            _continued.Clear();
            _status = new WallViewStatus();
            Continuing = false;
            Restore();
        }

        internal void Tick(double dt)
        {
            var session = _layer.Session;
            if (session == null) return;
            NewVisit();
            var host = session.TryGetComponent(out WallArSessionHost ar) ? ar : null;
            var state = State();
            var group = OnTheWall();
            string place = group?.PoiId ?? "";
            bool still = !UiMotion.Plays(null, MotionRule.Transition);
            var step = WallViewRule.Step(_status, new WallViewInput
            {
                Dt = dt,
                Session = state,
                Place = place,
                Asked = WasAsked(place),
                GuideSpeaking = GuideSpeaking,
                FadeAfterS = WorldClassResolver.FadeAfterOf(_layer.World, _layer.App),
                AskAfterS = WorldClassResolver.AskAfterOf(_layer.World, _layer.App),
                FoundForS = WorldClassResolver.FoundForOf(_layer.World, _layer.App),
                SettleS = still ? 0 : SettleS,
            });
            var was = _status;
            _status = step.Next;
            if (step.Faded) Fade();
            else if (was.Faded) Restore();
            if (host != null) host.Faded = step.Faded;
            if (step.Closed != "")
            {
                _continued.Add(step.Closed);
                Log("the wall found: the question closes for " + step.Closed);
            }
            if (step.Ask != "")
            {
                _asked = step.Ask;
                Log("asks for " + step.Ask);
                Asked?.Invoke(step.Ask);
            }
            if (step.Found)
            {
                Continuing = false;
                UiCueService.Haptic(UiCueRule.WallFound, HapticKind.Light);
                Log("found again: the notice for " + WorldClassResolver.FoundForOf(_layer.World, _layer.App) + " s");
                Found?.Invoke();
            }
            if (was.View != _status.View || was.Asking != _status.Asking || was.Faded != _status.Faded || (was.FoundS >= 0) != FoundShown) Changed?.Invoke();
        }

        internal ArSessionState State()
        {
            var session = _layer.Session;
            var host = session != null && session.TryGetComponent(out WallArSessionHost ar) ? ar : null;
            return SessionStandIn?.Invoke() ?? (host != null ? host.State : ArSessionState.Tracking);
        }

        internal string OpenPlace => OnTheWall()?.PoiId ?? "";

        private void NewVisit()
        {
            long t0 = AppVisit.Clock?.T0 ?? 0;
            if (t0 == _visit) return;
            if (_continued.Count > 0) Log("a new visit: every place may ask again");
            _visit = t0;
            _continued.Clear();
        }

        internal bool Holds(PlaceWorldGroup g, PlaceState state, out PlaceState was)
        {
            was = PlaceState.Rest;
            if (!Faded || g == null) return false;
            was = _lost.TryGetValue(g, out var before) ? before : g.State == PlaceState.Lost ? PlaceState.Rest : g.State;
            _lost[g] = state;
            return true;
        }

        private void Fade()
        {
            int joined = 0;
            foreach (var g in _layer.Places.ToList())
            {
                if (g == null || g.State == PlaceState.Lost || !InTheWorld(g)) continue;
                if (!_lost.ContainsKey(g)) _lost[g] = g.State;
                g.Enter(PlaceState.Lost);
                joined++;
            }
            if (joined > 0) Log("faded: " + joined + " place(s) join Lost, the wall's content out");
        }

        private void Restore()
        {
            var back = _lost.ToList();
            _lost.Clear();
            foreach (var (g, before) in back)
            {
                if (g == null) continue;
                g.Enter(before == PlaceState.Lost ? PlaceState.Rest : before);
                if (before == PlaceState.Placing) g.Settled();
            }
            foreach (var g in _layer.Places.ToList())
                if (g != null && g.State == PlaceState.Lost) g.Enter(PlaceState.Rest);
            if (back.Count > 0) Log("found: " + back.Count + " place(s) back");
        }

        private static bool InTheWorld(PlaceWorldGroup g)
        {
            foreach (var p in g.Pieces)
                if (p != null) return true;
            return g.Panel != null;
        }

        private PlaceWorldGroup OnTheWall()
        {
            if (_status.Asking != "" || _status.View == WallView.Lost)
                foreach (var g in _lost.Keys)
                    if (g != null && (g.PoiId == _asked || _layer.Active != null && g.Pieces.Contains(_layer.Active))) return g;
            PlaceWorldGroup inside = null;
            foreach (var g in _layer.Places)
            {
                if (g == null) continue;
                if (_layer.Active != null && g.Pieces.Contains(_layer.Active)) return g;
                if (inside == null && (g.Pieces.Count > 0 || g.State == PlaceState.Inside || g.State == PlaceState.Placing || g.State == PlaceState.Handling || g.State == PlaceState.Lost && !OnlyOnTap(g))) inside = g;
            }
            return inside;
        }

        private bool OnlyOnTap(PlaceWorldGroup g) => g.Pieces.Count == 0 && _lost.TryGetValue(g, out var before) && before == PlaceState.OnTap;

        private static void Log(string line)
        {
            if (DevLog.IsOn(LogDomain.Wall)) DevLog.Detail(LogDomain.Wall, "[OffWall] " + line);
        }
    }
}
