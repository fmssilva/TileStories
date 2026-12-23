// The wall view: looking away changes nothing; a real loss asks once.
// Real loss = the localiser no longer knows the wall (Lost or Relocalising) for AskAfterS; the look (Away, Lowered) is never read.
// The question waits for the Guide's sentence, never closes by itself while lost; the wall found again settles pieces for SettleS. Pure.
namespace TileStories.Wall
{
    public static class WallViewRule
    {
        public const double AskAfterS = 2, SettleS = 0.3;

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
            }
            else if (IsLoss(inp.Session))
            {
                next.View = WallView.Lost;
                next.LostS = prev.View == WallView.Lost ? prev.LostS + dt : dt;
                string place = inp.Place ?? "";
                if (prev.Asking != "") next.Asking = prev.Asking;
                else if (place != "" && !inp.Asked && !inp.GuideSpeaking && next.LostS >= inp.AskAfterS)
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
            }
            step.FloatPieces = next.View != WallView.OnWall;
            return step;
        }

        public static WallViewStatus Answered(WallViewStatus status)
        {
            status = status ?? new WallViewStatus();
            return new WallViewStatus { View = status.View, LostS = status.LostS, SettledS = status.SettledS, Asking = "" };
        }
    }
}
