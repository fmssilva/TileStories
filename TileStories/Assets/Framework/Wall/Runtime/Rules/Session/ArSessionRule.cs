// The AR session as a state machine: tracking, lost, relocalising, resume
// Localising > Tracking/Limited > Lost (device tracking None) > Relocalising until the next lock; Background aside; the tracker's failed attempts alone never lose the wall.
// A loss hides nothing (§20: the markers stay; WallViewRule asks the question); lost or away WalkOffS is a walk-off. Pure: WallArSession keeps the status.
namespace TileStories.Wall
{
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
            double goneTotal = wasGone ? prev.GoneS + dt : 0;
            status.GoneS = gone ? goneTotal : 0;
            return new ArSessionStep
            {
                Next = status,
                ContentShown = next == ArSessionState.Tracking || next == ArSessionState.Limited || next == ArSessionState.Relocalising
                    || next == ArSessionState.Lost,
                WallSteady = next == ArSessionState.Tracking || next == ArSessionState.Limited,
                WalkedOff = wasGone && goneTotal >= rules.WalkOffS && prev.GoneS < rules.WalkOffS,
                ResumedAfterS = resumed,
                Hint = next == ArSessionState.Localising || next == ArSessionState.Relocalising ? TrackingHint.FindTheWall
                    : next == ArSessionState.Limited ? TrackingHint.MoveSlowly
                    : next == ArSessionState.Lost && status.StateS >= rules.LostHintS ? TrackingHint.PointAtTheWall
                    : TrackingHint.None,
            };
        }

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
