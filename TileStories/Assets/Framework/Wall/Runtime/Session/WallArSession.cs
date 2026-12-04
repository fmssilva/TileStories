// The AR session's memory over ArSessionRule and its typed events
using System;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    // Plain C# (testable with new): WallArSessionHost hands it each frame's facts, it keeps the status, asks ArSessionRule and raises
    // what changed, each once:
    //   - StateChanged (before, now): one `[ArSession]` log line and one study event `ar state` (what = the state; the first lock's
    //     line carries ms = the time from the session's start to it);
    //   - ContentChanged (the markers fade out / back), SteadyChanged (IArWall.IsLocalised, LookAwayRule's Tracking);
    //   - Resumed (seconds away: WallTime's home after a pause, M4), WalkedOff (once per walk-off: a route or tour stops, M5 / M10).
    // A wall with no AR session (the flat wall, no tracker) steps StepAway instead: only its Resumed, nothing else changes.
    public sealed class WallArSession
    {
        public const string MetricFeature = "ar", MetricEv = "state";

        public readonly ArSessionRules Rules = new ArSessionRules();

        public ArSessionStatus Status { get; private set; } = new ArSessionStatus();
        // The last step's answer (null before the first)
        public ArSessionStep Last { get; private set; }
        public bool ContentShown { get; private set; } = true;
        public bool WallSteady { get; private set; }
        // Seconds since the session started (SessionStarted, else the first step)
        public double RunS { get; private set; }
        // Seconds from the start to the first lock (null until it)
        public double? LocaliseS { get; private set; }

        public event Action<ArSessionState, ArSessionState> StateChanged;
        public event Action<bool> ContentChanged;
        public event Action<bool> SteadyChanged;
        public event Action<double> Resumed;
        public event Action WalkedOff;

        private double? _awayS;

        // The AR session started now (the camera allowed): the time to the first lock counts from here
        public void Started()
        {
            if (!LocaliseS.HasValue) RunS = 0;
        }

        // One frame
        public ArSessionStep Step(ArSessionInput input)
        {
            var before = Status;
            var step = ArSessionRule.Step(before, input, Rules);
            RunS += input.Dt > 0 ? input.Dt : 0;
            Status = step.Next;
            bool first = Last == null;
            Last = step;

            if (first || before.State != step.Next.State)
            {
                double? ms = null;
                if (!before.HadWall && step.Next.HadWall && !LocaliseS.HasValue)
                {
                    LocaliseS = RunS;
                    ms = RunS * 1000;
                }
                TileStories.Services.TsLog.Info("[ArSession] " + step.Next.State + (first ? "" : " (was " + before.State + ")")
                    + (ms.HasValue ? " first lock in " + LocaliseS.Value.ToString("F1") + "s" : ""));
                AppMetrics.Log(MetricFeature, MetricEv, NameOf(step.Next.State), ms);
                StateChanged?.Invoke(before.State, step.Next.State);
            }
            if (step.ContentShown != ContentShown)
            {
                ContentShown = step.ContentShown;
                ContentChanged?.Invoke(ContentShown);
            }
            if (step.WallSteady != WallSteady)
            {
                WallSteady = step.WallSteady;
                SteadyChanged?.Invoke(WallSteady);
            }
            if (step.ResumedAfterS.HasValue) Resumed?.Invoke(step.ResumedAfterS.Value);
            if (step.WalkedOff) WalkedOff?.Invoke();
            return step;
        }

        // One frame of a wall with no AR session: the background alone, so the step back to the front raises Resumed
        public void StepAway(bool foreground, double dt)
        {
            var (awayS, resumed) = ArSessionRule.Away(_awayS, foreground, dt);
            _awayS = awayS;
            if (resumed.HasValue) Resumed?.Invoke(resumed.Value);
        }

        // The state's word in the study's lines and the dev panel (lower case, as the Lab's stand-ins)
        public static string NameOf(ArSessionState state) => state.ToString().ToLowerInvariant();
    }
}
