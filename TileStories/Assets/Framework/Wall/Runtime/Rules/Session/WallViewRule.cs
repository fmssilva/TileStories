// The wall view: pointing away shows the plan; loss fades, asks, finds.
// Real loss = Lost or Relocalising: 0 to FadeAfterS nothing, then the wall's content fades (Faded); at AskAfterS the question, once per place, waiting for the Guide, never closing
// by itself; found after a fade: Found, shown FoundForS. Plan (R8): auto after PlanAfterS with the whole wall out of the free area, always while known; never lost, lowered, flat, off. Pure.
namespace TileStories.Wall
{
    public static class WallViewRule
    {
        public const double FadeAfterS = 1, AskAfterS = 2, FoundForS = 4, SettleS = 0.3, PlanAfterS = 1;
        private const double Eps = 1e-6;

        public static bool IsLoss(ArSessionState s) => s == ArSessionState.Lost || s == ArSessionState.Relocalising;

        public static WallViewStep Step(WallViewStatus prev, WallViewInput inp)
        {
            prev = prev ?? new WallViewStatus();
            inp = inp ?? new WallViewInput();
            double dt = inp.Dt > 0 ? inp.Dt : 0;
            var next = new WallViewStatus();
            var step = new WallViewStep { Next = next };
            if (inp.Session == ArSessionState.Background)
            {
                next.View = prev.View;
                next.LostS = prev.LostS;
                next.SettledS = prev.SettledS;
                next.Asking = prev.Asking;
                next.Faded = prev.Faded;
                next.FoundS = prev.FoundS;
            }
            else if (IsLoss(inp.Session))
            {
                next.View = WallView.Lost;
                next.LostS = prev.View == WallView.Lost ? prev.LostS + dt : dt;
                next.Faded = prev.View == WallView.Lost && prev.Faded || next.LostS + Eps >= inp.FadeAfterS;
                string place = inp.Place ?? "";
                if (prev.Asking != "") next.Asking = prev.Asking;
                else if (place != "" && !inp.Asked && !inp.GuideSpeaking && next.LostS + Eps >= inp.AskAfterS)
                {
                    next.Asking = place;
                    step.Ask = place;
                }
            }
            else
            {
                step.Closed = prev.Asking;
                double settled = prev.View == WallView.Lost ? 0 : prev.View == WallView.Settling ? prev.SettledS + dt : 0;
                bool settling = (prev.View == WallView.Lost || prev.View == WallView.Settling) && settled < inp.SettleS;
                next.View = settling ? WallView.Settling : WallView.OnWall;
                next.SettledS = settling ? settled : 0;
                next.Faded = settling && prev.Faded;
                step.Found = prev.View == WallView.Lost && prev.Faded;
                double found = step.Found ? 0 : prev.FoundS >= 0 ? prev.FoundS + dt : -1;
                next.FoundS = found >= 0 && found + Eps < inp.FoundForS ? found : -1;
            }
            step.Faded = next.Faded;
            step.FoundShown = next.FoundS >= 0;
            return step;
        }

        public static WallPlanStatus Plan(WallPlanStatus prev, WallPlanInput inp)
        {
            prev = prev ?? new WallPlanStatus();
            inp = inp ?? new WallPlanInput();
            if (inp.Session == ArSessionState.Background) return new WallPlanStatus { AwayS = prev.AwayS, Shown = prev.Shown };
            bool known = inp.Session == ArSessionState.Tracking || inp.Session == ArSessionState.Limited;
            if (inp.Mode == WallPlanMode.Off || inp.Flat || inp.Lowered || !known) return new WallPlanStatus();
            if (inp.Mode == WallPlanMode.Always) return new WallPlanStatus { Shown = true };
            if (inp.WallInArea) return new WallPlanStatus();
            double away = prev.AwayS + (inp.Dt > 0 ? inp.Dt : 0);
            return new WallPlanStatus { AwayS = away, Shown = away + Eps >= inp.PlanAfterS };
        }

        public static WallPlanMode ModeOf(string setting) => setting == "always" ? WallPlanMode.Always : setting == "off" ? WallPlanMode.Off : WallPlanMode.Auto;

        public static WallViewStatus Answered(WallViewStatus status)
        {
            var s = Copy(status);
            s.Asking = "";
            return s;
        }

        public static WallViewStatus FoundSeen(WallViewStatus status)
        {
            var s = Copy(status);
            s.FoundS = -1;
            return s;
        }

        private static WallViewStatus Copy(WallViewStatus status)
        {
            status = status ?? new WallViewStatus();
            return new WallViewStatus { View = status.View, LostS = status.LostS, SettledS = status.SettledS, Asking = status.Asking, Faded = status.Faded, FoundS = status.FoundS };
        }
    }
}
