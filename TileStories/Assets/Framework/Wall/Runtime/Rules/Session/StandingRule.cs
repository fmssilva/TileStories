// Visitor position: a piece's best spot and the hint to reach it.
// Pure (U-WC2-5, _world-container.md §14): the piece fills a share of the screen (d = L / (2·tan(fov/2)·fill), the larger of width and height), an own distance wins,
// the spot snaps to the wall's safe spots; Step turns the visitor's place into OK, Too close, Step back, Come closer (also while the arrangement is TooFar) or a step aside, with hysteresis, a wait and the pill's pace; Way adds the other axis when it is out of the band too (a diagonal).
using System;
using System.Collections.Generic;

namespace TileStories.Wall
{
    public static class StandingRule
    {
        public const double FillDefault = 0.5, FillMin = 0.4, FillMax = 0.6;
        public const double OkBandM = 0.5, HysteresisM = 0.2, WaitS = 1.5;
        public const double PillHoldS = 4, PillAgainS = 30;

        public static double Hfov(double vfovDeg, double aspect) =>
            2 * Math.Atan(Math.Tan(vfovDeg * Math.PI / 360) * aspect) * 180 / Math.PI;

        public static double Distance(double widthM, double heightM, double hfovDeg, double vfovDeg, double fill = FillDefault)
        {
            fill = Math.Clamp(fill <= 0 ? FillDefault : fill, FillMin, FillMax);
            double Fit(double len, double fov) => fov > 0 && len > 0 ? len / (2 * Math.Tan(fov * Math.PI / 360) * fill) : 0;
            return Math.Max(Fit(widthM, hfovDeg), Fit(heightM, vfovDeg));
        }

        public static StandSpot Best(double pieceAlong, double autoM, double ownM, IReadOnlyList<StandSpot> spots, double tooCloseM)
        {
            double back = Math.Max(ownM > 0 ? ownM : autoM, tooCloseM + OkBandM);
            var ideal = new StandSpot(pieceAlong, back);
            if (spots == null || spots.Count == 0) return ideal;
            bool any = false;
            foreach (var s in spots) any |= s.Reaches(pieceAlong);
            StandSpot best = default;
            double near = double.MaxValue;
            foreach (var s in spots)
            {
                if (any && !s.Reaches(pieceAlong)) continue;
                double d = Math.Sqrt((s.Along - ideal.Along) * (s.Along - ideal.Along) + (s.Back - ideal.Back) * (s.Back - ideal.Back));
                if (d < near) (near, best) = (d, s);
            }
            return best;
        }

        public static StandingStatus Step(StandingStatus prev, StandingInput inp)
        {
            prev ??= new StandingStatus();
            var next = new StandingStatus
            {
                Hint = prev.Hint, Pending = prev.Pending, PendingS = prev.PendingS, Now = prev.Now + Math.Max(0, inp.Dt),
                Pill = prev.Pill, PillUntil = prev.PillUntil, PillAt = (double[])prev.PillAt.Clone(),
            };
            var want = inp.Tracking ? Want(prev.Hint, inp) : StandingHint.Ok;
            if (want == StandingHint.Ok || want == StandingHint.TooClose || want == prev.Hint || prev.Hint == StandingHint.TooClose)
            {
                next.Hint = want;
                next.Pending = want;
                next.PendingS = 0;
            }
            else
            {
                next.PendingS = want == prev.Pending ? prev.PendingS + inp.Dt : 0;
                next.Pending = want;
                if (next.PendingS >= WaitS) next.Hint = want;
            }
            if (next.Hint == StandingHint.TooClose) next.Pill = StandingHint.TooClose;
            else if (next.Hint != prev.Hint)
            {
                next.Pill = StandingHint.Ok;
                double last = next.PillAt[PillSlot(next.Hint)];
                if (next.Hint != StandingHint.Ok && (last < 0 || next.Now - last >= PillAgainS))
                {
                    next.Pill = next.Hint;
                    next.PillUntil = next.Now + PillHoldS;
                    next.PillAt[PillSlot(next.Hint)] = next.Now;
                }
            }
            else if (next.Pill != StandingHint.Ok && next.Pill != StandingHint.TooClose && next.Now >= next.PillUntil) next.Pill = StandingHint.Ok;
            if (next.Pill == StandingHint.TooClose && next.Hint != StandingHint.TooClose) next.Pill = StandingHint.Ok;
            return next;
        }

        private static int PillSlot(StandingHint h) => h == StandingHint.TooClose ? (int)StandingHint.TooClose : (int)StandingHint.StepBack;

        private static StandingHint Want(StandingHint was, StandingInput inp)
        {
            bool close = was == StandingHint.TooClose ? inp.Back < inp.TooCloseM + HysteresisM : inp.Back < inp.TooCloseM;
            if (close) return StandingHint.TooClose;
            if (inp.TooFar) return StandingHint.ComeCloser;
            double back = inp.Back - inp.Best.Back, along = inp.Along - inp.Best.Along;
            double Band(StandingHint h, StandingHint other) => was == h || was == other ? OkBandM - HysteresisM : OkBandM;
            double outBack = Math.Abs(back) - Band(StandingHint.StepBack, StandingHint.ComeCloser);
            double outAlong = Math.Abs(along) - Band(StandingHint.Left, StandingHint.Right);
            if (outBack <= 0 && outAlong <= 0) return StandingHint.Ok;
            if (outBack >= outAlong) return back < 0 ? StandingHint.StepBack : StandingHint.ComeCloser;
            return along > 0 ? StandingHint.Left : StandingHint.Right;
        }

        public static (double Along, double Into) Way(StandingHint h) => h switch
        {
            StandingHint.StepBack or StandingHint.TooClose => (0, -1),
            StandingHint.ComeCloser => (0, 1),
            StandingHint.Left => (-1, 0),
            StandingHint.Right => (1, 0),
            _ => (0, 0),
        };

        public static (double Along, double Into) Way(StandingHint h, double offAlong, double offBack)
        {
            var w = Way(h);
            if (h == StandingHint.Ok || h == StandingHint.TooClose) return w;
            if (w.Along == 0 && Math.Abs(offAlong) > OkBandM) w.Along = offAlong > 0 ? -1 : 1;
            if (w.Into == 0 && Math.Abs(offBack) > OkBandM) w.Into = offBack < 0 ? -1 : 1;
            return w;
        }

        public static Services.EdgeSide Side(StandingHint h) => h switch
        {
            StandingHint.StepBack or StandingHint.TooClose => Services.EdgeSide.Bottom,
            StandingHint.ComeCloser => Services.EdgeSide.Top,
            StandingHint.Left => Services.EdgeSide.Left,
            StandingHint.Right => Services.EdgeSide.Right,
            _ => Services.EdgeSide.None,
        };

        public const string MoveWord = "stand_move", TooCloseWord = "stand_too_close";

        public static string Word(StandingHint h) => h switch
        {
            StandingHint.Ok => "",
            StandingHint.TooClose => TooCloseWord,
            _ => MoveWord,
        };

        public static readonly string[] Words = { MoveWord, TooCloseWord };
    }
}
