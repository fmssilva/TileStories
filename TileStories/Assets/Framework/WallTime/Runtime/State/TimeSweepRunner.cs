using System;
using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.WallTime
{
    // The wall's one sweep runner: moves the clock along a sweep's knots, beat by beat.
    // The Lab's world/time-control.js timeGlide, the one runner every host uses: plain C#, WallTimeHost owns one and ticks it each
    // frame. Run plans TimeRule.Sweep from where the axis is to a position (the wall's places, so each Built and Lost
    // year arrives on its own beat; Calm slower; Reduce Motion holds each beat, a cut) and each Tick moves the clock along its knots;
    // Beat tells each beat's places as the sweep reaches it. A new Run or Stop ends the sweep where it is (a drag takes over).
    public sealed class TimeSweepRunner
    {
        private readonly TimeState _state;
        private readonly Func<double> _seconds;
        private readonly Func<IReadOnlyList<PlaceTimeFacts>> _places;
        private readonly Func<(bool Calm, bool Reduce)> _motion;
        private string _axis;
        private double _target, _t0;
        private TimeMover _by;
        private int _beat;
        private Action _done;

        // The sweep running now (null: none)
        public TimeSweep Sweep { get; private set; }
        public bool Running => Sweep != null;

        // The sweep reached a beat: its year and the places arriving on it
        public event Action<SweepEvent> Beat;

        // seconds: the app's clock (tests pass their own); places: the wall's places now; motion: Calm and Reduce Motion now
        public TimeSweepRunner(TimeState state, Func<double> seconds, Func<IReadOnlyList<PlaceTimeFacts>> places, Func<(bool Calm, bool Reduce)> motion)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _seconds = seconds ?? throw new ArgumentNullException(nameof(seconds));
            _places = places ?? (() => Array.Empty<PlaceTimeFacts>());
            _motion = motion ?? (() => (false, false));
        }

        // Sweep an axis to a position for a mover; done once it arrives (never when a later Run or Stop takes over)
        public void Run(string axisId, double to, TimeMover by, Action done = null)
        {
            Stop();
            var axis = _state.Rule.Axis(axisId);
            if (axis == null) return;
            var (calm, reduce) = _motion();
            var sweep = _state.Rule.Sweep(axis, _state.ValueOf(axisId), to, _places(), calm, reduce);
            (_axis, _target, _by, _done, _beat, _t0) = (axisId, to, by, done, 0, _seconds());
            Sweep = sweep;
            // - no distance (or a cut): there at once, its beats told together
            if (sweep.DurationSeconds <= 0) Arrive();
        }

        // End the sweep where the clock is now (its done is never called)
        public void Stop()
        {
            Sweep = null;
            _done = null;
        }

        // Move the clock to the sweep's position now; call every frame
        public void Tick()
        {
            var sweep = Sweep;
            if (sweep == null) return;
            double t = _seconds() - _t0;
            TellBeats(t);
            if (Sweep != sweep) return;   // a beat's listener stopped it
            if (t >= sweep.DurationSeconds)
            {
                Arrive();
                return;
            }
            _state.SetTime(_axis, TimeMath.Round3(TimeRule.SweepAt(sweep, t)), _by);
        }

        private void Arrive()
        {
            var sweep = Sweep;
            TellBeats(double.MaxValue);
            if (Sweep != sweep) return;
            var done = _done;
            _state.SetTime(_axis, _target, _by);
            Sweep = null;
            _done = null;
            done?.Invoke();
        }

        // Every beat whose second has come, in order, once
        private void TellBeats(double t)
        {
            var sweep = Sweep;
            // - the index moves before the call: `Beat?.Invoke(events[_beat++])` skips its argument with no listener, and the loop never ended
            while (Sweep == sweep && _beat < sweep.Events.Count && sweep.Events[_beat].T <= t)
            {
                var e = sweep.Events[_beat++];
                Beat?.Invoke(e);
            }
        }
    }
}
