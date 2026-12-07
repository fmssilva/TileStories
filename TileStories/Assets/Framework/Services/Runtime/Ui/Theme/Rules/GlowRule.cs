namespace TileStories.Services
{
    // The glows per style family x mode: one table every gold light reads.
    // The App tab's glow tokens (AT-43, decided OT5; the page's injects design_review/ot5/src/inject8.js X.TOK): the CTA halo, the bar's
    // lit item, the edge glow, the small panel's ring and the burst all read this one table; the colour is the wall's gold
    // (--ts-wall-mark). A style that draws glass (Premium) lights a crisp ring and a soft halo; one that draws none (Playful) a thin rim
    // and two gold drop glows. Dark modes: the same gold, far less light (never a lighthouse).
    public static class GlowRule
    {
        public readonly struct GlowLook
        {
            // ring: width (px), alpha; halo: alpha, blur (px), spread (px); edge glow: peak and mid alpha; burst light
            public readonly float RingW, RingA, HaloA, HaloBlur, HaloSpread, EdgePeak, EdgeMid, Burst;
            // Playful's rim (the alpha of its colour: white in light, the cream ink in dark) and its two drop glows: radius (px), alpha
            public readonly bool Rim;
            public readonly float RimA, Drop1, Drop1A, Drop2, Drop2A;

            public GlowLook(float ringW, float ringA, float haloA, float haloBlur, float haloSpread, float edgePeak, float edgeMid, float burst,
                bool rim = false, float rimA = 0f, float drop1 = 0f, float drop1A = 0f, float drop2 = 0f, float drop2A = 0f)
            {
                RingW = ringW; RingA = ringA; HaloA = haloA; HaloBlur = haloBlur; HaloSpread = haloSpread; EdgePeak = edgePeak; EdgeMid = edgeMid; Burst = burst;
                Rim = rim; RimA = rimA; Drop1 = drop1; Drop1A = drop1A; Drop2 = drop2; Drop2A = drop2A;
            }
        }

        public static readonly GlowLook PremiumLight = new(2f, 1f, 0.42f, 12f, 2f, 0.72f, 0.24f, 1f);
        public static readonly GlowLook PremiumDark = new(1.5f, 0.78f, 0.22f, 10f, 0f, 0.40f, 0.12f, 0.55f);
        public static readonly GlowLook PlayfulLight = new(2f, 1f, 0.40f, 11f, 1f, 0.66f, 0.22f, 1f, true, 1f, 5f, 0.70f, 11f, 0.38f);
        public static readonly GlowLook PlayfulDark = new(1.5f, 0.75f, 0.20f, 9f, 0f, 0.38f, 0.10f, 0.65f, true, 0.45f, 4f, 0.46f, 9f, 0.20f);

        // The look's glows: glass = the style draws glass (Premium's family), dark = the mode's ink is light
        public static GlowLook Of(bool glass, bool dark) => glass ? (dark ? PremiumDark : PremiumLight) : (dark ? PlayfulDark : PlayfulLight);
    }
}
