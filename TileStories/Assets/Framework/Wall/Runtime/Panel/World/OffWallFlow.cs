// The lost wall applied: the place's group, its pieces, the question.
// One per WorldLayer, ticked with it: steps WallViewRule over the AR session; a real loss puts the place on the wall in Lost (pieces Float), the wall found
// again holds them --ts-duration-piece-settle then settles; Asking is the question's place (ArPopHost shows it), Answer remembers it for the visit.
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public enum OffWallAnswer { Screen, Continue, Back }

    public sealed class OffWallFlow
    {
        private readonly WorldLayer _layer;
        private readonly HashSet<string> _continued = new HashSet<string>();
        private WallViewStatus _status = new WallViewStatus();
        private PlaceWorldGroup _lostGroup;
        private PlaceState _before;

        internal OffWallFlow(WorldLayer layer) => _layer = layer;

        public static float SettleS => KitTheme.Number("--ts-duration-piece-settle");

        public WallView View => _status.View;
        public string Asking => _status.Asking;
        public bool GuideSpeaking { get; set; }
        public Func<ArSessionState?> SessionStandIn { get; set; }
        public IReadOnlyCollection<string> Continued => _continued;

        public event Action<string> Asked;
        public event Action Changed;

        public bool WasAsked(string place) => !string.IsNullOrEmpty(place) && _continued.Contains(place);

        public void Answer(OffWallAnswer answer)
        {
            string place = _status.Asking;
            if (place == "") return;
            _continued.Add(place);
            _status = WallViewRule.Answered(_status);
            Log("answered " + answer + " for " + place);
            Changed?.Invoke();
        }

        public void Forget()
        {
            _continued.Clear();
            _status = new WallViewStatus();
            _lostGroup = null;
        }

        internal void Tick(double dt)
        {
            var session = _layer.Session;
            if (session == null) return;
            var state = SessionStandIn?.Invoke() ?? (session.TryGetComponent(out WallArSessionHost ar) ? ar.State : ArSessionState.Tracking);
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
                AskAfterS = WorldClassResolver.AskAfterOf(_layer.World, _layer.App),
                SettleS = still ? 0 : SettleS,
            });
            var was = _status;
            _status = step.Next;
            if (step.FloatPieces && _lostGroup == null && group != null)
            {
                _lostGroup = group;
                _before = group.State;
                group.Enter(PlaceState.Lost);
                Log("lost: " + place + " floats (was " + _before + ")");
            }
            else if (!step.FloatPieces && _lostGroup != null)
            {
                var g = _lostGroup;
                _lostGroup = null;
                if (g.State == PlaceState.Lost) g.Enter(_before);
                Log("found: " + g.PoiId + " settles");
            }
            if (step.Closed != "")
            {
                _continued.Add(step.Closed);
                Log("the wall found: the question closes for " + step.Closed);
            }
            if (step.Ask != "")
            {
                Log("asks for " + step.Ask);
                Asked?.Invoke(step.Ask);
            }
            if (was.View != _status.View || was.Asking != _status.Asking) Changed?.Invoke();
        }

        private PlaceWorldGroup OnTheWall()
        {
            if (_lostGroup != null) return _lostGroup;
            PlaceWorldGroup inside = null;
            foreach (var g in _layer.Places)
            {
                if (g == null) continue;
                foreach (var p in g.Pieces)
                    if (p != null) return g;
                if (inside == null && (g.State == PlaceState.Inside || g.State == PlaceState.Placing || g.State == PlaceState.Handling)) inside = g;
            }
            return inside;
        }

        private static void Log(string line)
        {
            if (DevLog.IsOn(LogDomain.Wall)) DevLog.Detail(LogDomain.Wall, "[OffWall] " + line);
        }
    }
}
