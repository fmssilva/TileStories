namespace TileStories.Services
{
    // The glows per style family x mode: one set of theme tokens every gold light reads.
    // The App tab's glow tokens (AT-43, decided OT5; the page's injects design_review/ot5/src/inject8.js X.TOK): the CTA halo, the bar's
    // lit item, the edge glow, the small panel's ring and the burst all read them; the colour is the wall's gold (--ts-wall-mark). A style
    // that draws glass (Premium) lights a crisp ring and a soft halo; one that draws none (Playful) a thin rim and two gold drop glows. Dark
    // modes: the same gold, far less light (never a lighthouse). U-CL K9b (C2-1): the values are the theme's, per style x mode (the Lab's
    // --ts-glow-* rows; Playful's rim and drops Unity-ahead), read for the look an element sits under -- no style or mode inferred here.
    public static class GlowRule
    {
        public const string RingW = "--ts-glow-ring-w", RingA = "--ts-glow-ring-a", HaloA = "--ts-glow-halo-a", HaloBlur = "--ts-glow-halo-blur",
            HaloSpread = "--ts-glow-halo-spread", EdgePeak = "--ts-glow-edge-peak", EdgeMid = "--ts-glow-edge-mid", Burst = "--ts-glow-burst",
            Rim = "--ts-glow-rim", RimA = "--ts-glow-rim-a", Drop1 = "--ts-glow-drop-1", Drop1A = "--ts-glow-drop-1-a", Drop2 = "--ts-glow-drop-2",
            Drop2A = "--ts-glow-drop-2-a";

        // Every glow token a look holds (ThemeReadTests: each one in every style x mode)
        public static readonly string[] Tokens = { RingW, RingA, HaloA, HaloBlur, HaloSpread, EdgePeak, EdgeMid, Burst, Rim, RimA, Drop1, Drop1A, Drop2, Drop2A };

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

        // The look's glows (nothing lit without a theme: every value 0)
        public static GlowLook Of(ThemeResolver theme)
        {
            float N(string token)
            {
                if (theme == null) return 0f;
                if (theme.TryNumber(token, out float v) || theme.TryPixels(token, out v)) return v;
                theme.Missing(token);
                return 0f;
            }
            float Px(string token) => theme != null && theme.TryPixels(token, out float v) ? v : N(token);
            return new GlowLook(Px(RingW), N(RingA), N(HaloA), N(HaloBlur), N(HaloSpread), N(EdgePeak), N(EdgeMid), N(Burst),
                N(Rim) > 0f, N(RimA), N(Drop1), N(Drop1A), N(Drop2), N(Drop2A));
        }
    }
}
