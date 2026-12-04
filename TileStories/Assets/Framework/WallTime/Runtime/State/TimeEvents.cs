using System;
using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.WallTime
{
    // What the wall's clock tells beyond its own Changed (plain C#; WallTimeHost owns one per clock and ticks it):
    //   - StopCrossed: each stop a move reaches (StopCrossRule), First the first time this visit the clock reached it (Guide's line once);
    //   - the study's `time` events (_6.0 section 4.6, M4): `change` once the clock has rested SettleSeconds after a move that was not the
    //     Editor's (the Lab's study.js 800 ms; what = the axis = its year on the Years axis, else its stop, and who moved it), `travel` as a
    //     highlight's zoom opens (what = the highlight), `travel_end` as it closes (ms = the time in it).
    public sealed class TimeEvents
    {
        public const string Feature = "time";
        public const string Change = "change", Travel = "travel", TravelEnd = "travel_end";

        // A move rests this long before its `change` is written (the Lab's 800 ms)
        public const double SettleSeconds = 0.8;

        private readonly TimeState _state;
        private readonly Func<double> _seconds;
        private readonly Action<string, string, string, double?> _log;
        private readonly HashSet<string> _reached = new HashSet<string>();
        private (string Axis, double V, TimeMover By, double At)? _pending;
        private (string Id, double At, bool Told)? _travel;

        public event Action<StopCrossing> StopCrossed;

        // seconds: the app's clock (tests pass their own); log: the metrics port (feature, ev, what, ms)
        public TimeEvents(TimeState state, Func<double> seconds, Action<string, string, string, double?> log)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _seconds = seconds ?? throw new ArgumentNullException(nameof(seconds));
            _log = log ?? ((f, e, w, ms) => { });
            _state.Changed += OnChanged;
        }

        // Stop listening (the host's clock is replaced or destroyed)
        public void Detach() => _state.Changed -= OnChanged;

        // The moves' `change` once they rest; call every frame
        public void Tick()
        {
            if (_pending == null || _seconds() - _pending.Value.At < SettleSeconds) return;
            var p = _pending.Value;
            _pending = null;
            _log(Feature, Change, What(p.Axis, p.V) + " (" + p.By.ToString().ToLowerInvariant() + ")", null);
        }

        private void OnChanged(TimeMoved moved)
        {
            if (moved.Axis == TimeState.ZoomAxis)
            {
                Zoom(moved);
                return;
            }
            if (moved.By != TimeMover.Editor) _pending = (moved.Axis, moved.V, moved.By, _seconds());
            if (moved.Was == null) return;
            var axis = _state.Rule.Axis(moved.Axis);
            foreach (var (index, direction) in StopCrossRule.Crossed(axis, moved.Was.Value, moved.V))
            {
                string stop = axis.stops[index].id;
                StopCrossed?.Invoke(new StopCrossing(moved.Axis, stop, direction, moved.By, _reached.Add(moved.Axis + "/" + stop)));
            }
        }

        private void Zoom(TimeMoved moved)
        {
            string was = moved.WasZoom?.HighlightId;
            string now = moved.ZoomId;
            if (was == now) return;
            if (_travel != null && was != null)
            {
                if (_travel.Value.Told) _log(Feature, TravelEnd, _travel.Value.Id, (_seconds() - _travel.Value.At) * 1000.0);
                _travel = null;
            }
            if (string.IsNullOrEmpty(now)) return;
            bool told = moved.By != TimeMover.Editor;
            _travel = (now, _seconds(), told);
            if (told) _log(Feature, Travel, now, null);
        }

        // "years=1755" on the Years axis (the year at the position), "day=dusk" elsewhere (the stop nearest)
        private string What(string axisId, double v)
        {
            var rule = _state.Rule;
            var axis = rule.Axis(axisId);
            if (axis == null) return axisId;
            if (axis.kind == TimeAxisKinds.Years)
            {
                var y = rule.Year(axis, v);
                if (y != null) return axisId + "=" + Math.Round(y.Value).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            var stops = TimeRule.StopsOf(axis);
            return axisId + "=" + (stops.Count > 0 ? stops[TimeRule.StopAt(axis, v)].id : "");
        }
    }
}
