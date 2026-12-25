// The AR session's memory over ArSessionRule and its typed events.
// Plain C#: WallArSessionHost hands it each frame's facts; it keeps the status and raises each change once: StateChanged (one [ArSession] line, study event ar state),
// ContentChanged, SteadyChanged, Resumed, WalkedOff; StepAway for a wall with no AR session; Restart: a new session from Localising (the demo's Start, U-WC2-8d).
using System;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class WallArSession
    {
        public const string MetricFeature = "ar", MetricEv = "state";

        public readonly ArSessionRules Rules = new ArSessionRules();

        public ArSessionStatus Status { get; private set; } = new ArSessionStatus();
        public ArSessionStep Last { get; private set; }
        public bool ContentShown { get; private set; } = true;
        public bool WallSteady { get; private set; }
        public double RunS { get; private set; }
        public double? LocaliseS { get; private set; }

        public event Action<ArSessionState, ArSessionState> StateChanged;
        public event Action<bool> ContentChanged;
        public event Action<bool> SteadyChanged;
        public event Action<double> Resumed;
        public event Action WalkedOff;

        private double? _awayS;

        public void Started()
        {
            if (!LocaliseS.HasValue) RunS = 0;
        }

        public void Restart()
        {
            Status = new ArSessionStatus();
            Last = null;
            LocaliseS = null;
            RunS = 0;
        }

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

        public void StepAway(bool foreground, double dt)
        {
            var (awayS, resumed) = ArSessionRule.Away(_awayS, foreground, dt);
            _awayS = awayS;
            if (resumed.HasValue) Resumed?.Invoke(resumed.Value);
        }

        public static string NameOf(ArSessionState state) => state.ToString().ToLowerInvariant();
    }
}
