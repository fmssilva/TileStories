namespace TileStories.Services
{
    // The App tab effect «Comet» (1.2.5, DC-217), pure: the one look of the guide's light -- a sharp head and a tail that fades -- for
    // the Live edge (DC-151, the RimSweep material mirrors Alpha), Azu's trail and the read-along tail. Positions are shares of the
    // comet's path: along the turn of a rim (0..1 clockwise from the top), or along a trail's length.
    //   - Alpha: 1 at the head, a soft-out fade (1 - smoothstep) to 0 at the tail's end, a short soft edge ahead of the head;
    //   - Width: the head's width (the theme's --ts-live-comet-width: Premium 2, Playful 3), thinning to half at the tail's end;
    //   - Playful wears a ✦ at the head; Reduce Motion never (DC-152, DC4 effects table).
    public static class CometRule
    {
        // The tail's length as a share of a rim's turn (about 80°: the DC4 strip's tail)
        public static float TailShare => KitTheme.Number("--ts-comet-tail-share");
        // The soft edge ahead of the head, share of the turn (the RimSweep material's 0.01)
        public static float HeadSoft => KitTheme.Number("--ts-comet-head-soft");
        // How much of the head's width the tail loses by its end
        public static float TailThin => KitTheme.Number("--ts-comet-tail-thin");

        // The light at `behind` (share of the path behind the head; negative = ahead of it) for a tail `tail` long
        public static float Alpha(float behind, float tail)
        {
            if (behind < 0f) return Clamp01(1f + behind / HeadSoft);
            if (tail <= 0f || behind > tail) return 0f;
            return AlongTail(behind / tail);
        }

        // The light at `u` along the comet's own length: 1 at the head (0), 0 at the tail's end (1), never rising
        public static float AlongTail(float u)
        {
            if (u < 0f || u > 1f) return 0f;
            return 1f - u * u * (3f - 2f * u);
        }

        // The comet's width at `u` along its length, for a head `headWidth` wide
        public static float WidthAt(float u, float headWidth) => headWidth * (1f - TailThin * Clamp01(u));

        // Whether the head wears the Playful ✦
        public static bool StarAtHead(bool playful, bool reduceMotion) => playful && !reduceMotion;

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
