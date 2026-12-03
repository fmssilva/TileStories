// On tap's button row fit: normal, tight or wrap
using System;

namespace TileStories.Wall
{
    // The piece's row and the clear picture (the Lab's on-tap-compose.js tcpFit, round L3c; Compose › Buttons place In the body on a
    // Fan-out piece): the row never passes its edge: too wide (a long word, a larger text), the pill drops its icon (tight); still too wide,
    // the pill takes a line of its own over the discs (wrap). The words' plate is padded by the row's plate. A bleed piece taller than the
    // screen's band (over what FitScale may still shrink) gives up clear picture first, never under the ramp's MinClearPt; a landscape
    // Fan-out lays its picture beside the words and gives up none.
    public static class OnTapRowRule
    {
        // TAP_SCALE.fit: a float a little taller than the band is drawn this much smaller at most, else it docks
        public const double FitScale = 0.92;

        // rowW the row's width as laid out, tightW its width with the pill's icon dropped, clientW the room on the piece (1 px of slack, as the Lab)
        public static TapRowFit Fit(double rowW, double tightW, double clientW) =>
            rowW <= clientW + 1 ? TapRowFit.Normal : tightW <= clientW + 1 ? TapRowFit.Tight : TapRowFit.Wrap;

        // The words' top margin (the clear picture above them, pt) for a float of floatH on a band of bandH
        public static double ClearPicturePt(double marginPt, double floatH, double bandH, bool bleed, bool landscape, TapRampDecl decl = null)
        {
            if (!bleed || landscape) return marginPt;
            double over = floatH - bandH / FitScale;
            return over > 0 ? Math.Max((decl ?? OnTapDecl.Ramp).MinClearPt, marginPt - over) : marginPt;
        }
    }
}
