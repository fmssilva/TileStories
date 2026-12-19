namespace TileStories.Services
{
    // The App tab effect «Comet» (1.2.7, DC-217), pure: the one look of the guide's light -- a sharp head and a tail that fades -- for
    // the Live edge (DC-151, the RimSweep material mirrors Alpha), Azu's trail and the read-along tail. Positions are shares of the
    // comet's path: along the turn of a rim (0..1 clockwise from the top), or along a trail's length.
    public static class CometRule
    {
        public static float TailShare => KitTheme.Number("--ts-comet-tail-share");
        public static float HeadSoft => KitTheme.Number("--ts-comet-head-soft");
        public static float TailThin => KitTheme.Number("--ts-comet-tail-thin");

        public static float Alpha(float behind, float tail)
        {
            if (behind < 0f) return Clamp01(1f + behind / HeadSoft);
            if (tail <= 0f || behind > tail) return 0f;
            return AlongTail(behind / tail);
        }

        public static float AlongTail(float u)
        {
            if (u < 0f || u > 1f) return 0f;
            return 1f - u * u * (3f - 2f * u);
        }

        public static float WidthAt(float u, float headWidth) => headWidth * (1f - TailThin * Clamp01(u));

        public static bool StarAtHead(bool playful, bool reduceMotion) => playful && !reduceMotion;

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
