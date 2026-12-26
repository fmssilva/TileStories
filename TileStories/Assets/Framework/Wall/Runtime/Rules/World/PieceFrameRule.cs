// A world photo's or video's frame: its bands and its light.
// Frame A (U-WC2-FRAME-STUDY, §20i): a glass rim, a dark under-line, the kit outline (chosen: the CTA outline and a faint gold glow), sizes in points; a light of CometRule runs round the rim and Halo rims past it, one lap per --ts-duration-piece-frame-lap(-chosen), each piece at its own phase; still = it stays where it is.
// Pure: PieceFrameView turns it into quads; Head and Alpha are shares of the perimeter, clockwise from the top left corner.
using TileStories.Services;
using UnityEngine;

namespace TileStories.Wall
{
    public static class PieceFrameRule
    {
        public const string RimToken = "--ts-cmp-piece-frame-rim", UnderToken = "--ts-cmp-piece-frame-under";
        public const string RunToken = "--ts-cmp-piece-frame-run-alpha", RunChosenToken = "--ts-cmp-piece-frame-run-alpha-chosen";
        public const string LapToken = "--ts-duration-piece-frame-lap", LapChosenToken = "--ts-duration-piece-frame-lap-chosen";
        public const string HaloToken = "--ts-cmp-piece-frame-halo";
        public const float Golden = 0.618034f;

        public static float RimPt => KitTheme.Number(RimToken);
        public static float UnderPt => KitTheme.Number(UnderToken);
        public static float RunAlpha(bool chosen) => KitTheme.Number(chosen ? RunChosenToken : RunToken);
        public static float LapS(bool chosen) => KitTheme.Number(chosen ? LapChosenToken : LapToken);
        public static float Halo => KitTheme.Number(HaloToken);

        public static float Phase(int order) => Wrap(order * Golden);

        public static float Head(double now, float phase, float lapS, bool still) =>
            still || lapS <= 0f ? phase : Wrap(phase + (float)(now / lapS % 1.0));

        public static float Alpha(float u, float head, float tail)
        {
            float behind = Wrap(head - u);
            if (behind > 0.5f) behind -= 1f;
            return CometRule.Alpha(behind, tail);
        }

        public static float Wrap(float v)
        {
            v %= 1f;
            return v < 0f ? v + 1f : v;
        }
    }
}
