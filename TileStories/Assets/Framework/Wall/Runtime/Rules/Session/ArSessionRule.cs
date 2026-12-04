// The AR session as a state machine: tracking, lost, relocalising, resume
namespace TileStories.Wall
{
    // The AR session as a state machine (_6.0 section 8; redteam.md "AR session lifecycle as a state machine"; Editor row
    // app.screens.main-ar-screen.hint-when-the-wall-is-out-of-view). Pure: the host (over ARSession, the wall tracker and
    // OnApplicationPause) passes each frame's facts and keeps the status. The Lab decided what the states mean for the visitor:
    //   - Lost: tracking lost while still pointing; the content fades after 1 s; as Away, relocalising waits (_4.3 F1);
    //   - lost or in the background 2 min is a walk-off: the route or tour stops with its resume point (_4.5.1 section 4.3);
    //   - looking away, lowering the phone or a brief loss is never an interruption (_4.5.1 section 4.3).
    // The transitions:
    //   Localising -> Tracking on the first lock (Limited if the device is limited then);
    //   Tracking <-> Limited by the device's tracking; either -> Lost when the device loses tracking;
    //   Lost -> Relocalising when the device tracks again (the wall's pose may have drifted);
    //   Relocalising -> Tracking or Limited on the next lock (back to Lost if the device loses tracking again);
    //   any -> Background when the app leaves the front; out of it -> Relocalising (the wall was found before) or Localising.
    // The tracker's failed attempts alone never make the wall lost: the device keeps the wall's pose while the visitor reads the real
    // label beside it (README question 4: today's ImmersalWallTracker calls it lost after 10 failures).
    public static class ArSessionRule
    {
        public static ArSessionStep Step(ArSessionStatus prev, ArSessionInput inp, ArSessionRules rules = null)
        {
            prev = prev ?? new ArSessionStatus();
            rules = rules ?? new ArSessionRules();
            double dt = inp.Dt > 0 ? inp.Dt : 0;
            bool hadWall = prev.HadWall;
            ArSessionState next;
            double? resumed = null;
            if (!inp.Foreground) next = ArSessionState.Background;
            else if (prev.State == ArSessionState.Background)
            {
                resumed = prev.StateS + dt;
                next = hadWall ? ArSessionState.Relocalising : ArSessionState.Localising;
            }
            else if (!hadWall) next = inp.Localised && inp.Device != DeviceTracking.None ? Found(inp.Device) : ArSessionState.Localising;
            else if (inp.Device == DeviceTracking.None) next = ArSessionState.Lost;
            else if (prev.State == ArSessionState.Lost || prev.State == ArSessionState.Relocalising) next = inp.Localised ? Found(inp.Device) : ArSessionState.Relocalising;
            else next = Found(inp.Device);
            // a step out of the background that also brings a lock is found at once
            if (resumed.HasValue && inp.Localised && inp.Device != DeviceTracking.None) next = Found(inp.Device);
            if (next == ArSessionState.Tracking || next == ArSessionState.Limited) hadWall = true;

            var status = new ArSessionStatus
            {
                State = next,
                StateS = next == prev.State ? prev.StateS + dt : 0,
                HadWall = hadWall,
            };
            bool gone = hadWall && IsGone(next);
            bool wasGone = prev.HadWall && IsGone(prev.State);
            // the time gone up to this step: a return from a long background is a walk-off even when this step finds the wall
            double goneTotal = wasGone ? prev.GoneS + dt : 0;
            status.GoneS = gone ? goneTotal : 0;
            return new ArSessionStep
            {
                Next = status,
                ContentShown = next == ArSessionState.Tracking || next == ArSessionState.Limited || next == ArSessionState.Relocalising
                    || (next == ArSessionState.Lost && status.StateS < rules.LostFadeS),
                WallSteady = next == ArSessionState.Tracking || next == ArSessionState.Limited,
                WalkedOff = wasGone && goneTotal >= rules.WalkOffS && prev.GoneS < rules.WalkOffS,
                ResumedAfterS = resumed,
                Hint = next == ArSessionState.Localising || next == ArSessionState.Relocalising ? TrackingHint.FindTheWall
                    : next == ArSessionState.Limited ? TrackingHint.MoveSlowly
                    : next == ArSessionState.Lost && status.StateS >= rules.LostFadeS ? TrackingHint.PointAtTheWall
                    : TrackingHint.None,
            };
        }

        // A wall with no AR session (the flat wall, a wall with no tracker): only the background is followed. awayS: the seconds in the
        // background so far (null: in front). Returns the next awayS and, on the step back to the front, the seconds away (as Step's
        // ResumedAfterS: the time in the background plus this step's)
        public static (double? AwayS, double? ResumedAfterS) Away(double? awayS, bool foreground, double dt)
        {
            dt = dt > 0 ? dt : 0;
            if (!foreground) return (awayS.HasValue ? awayS.Value + dt : 0, null);
            return (null, awayS.HasValue ? awayS.Value + dt : (double?)null);
        }

        private static ArSessionState Found(DeviceTracking device) =>
            device == DeviceTracking.Limited ? ArSessionState.Limited : ArSessionState.Tracking;

        private static bool IsGone(ArSessionState s) =>
            s == ArSessionState.Lost || s == ArSessionState.Relocalising || s == ArSessionState.Background;
    }
}
