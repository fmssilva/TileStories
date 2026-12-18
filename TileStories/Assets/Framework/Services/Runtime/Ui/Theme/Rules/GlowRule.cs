// The glows per style family x mode: one set of theme tokens every gold light reads.
namespace TileStories.Services
{
    public static class GlowRule
    {
        public const string RingW = "--ts-glow-ring-w", RingA = "--ts-glow-ring-a", HaloA = "--ts-glow-halo-a", HaloBlur = "--ts-glow-halo-blur",
            HaloSpread = "--ts-glow-halo-spread", EdgePeak = "--ts-glow-edge-peak", EdgeMid = "--ts-glow-edge-mid", Burst = "--ts-glow-burst",
            Rim = "--ts-glow-rim", RimA = "--ts-glow-rim-a", Drop1 = "--ts-glow-drop-1", Drop1A = "--ts-glow-drop-1-a", Drop2 = "--ts-glow-drop-2",
            Drop2A = "--ts-glow-drop-2-a";

        public static readonly string[] Tokens = { RingW, RingA, HaloA, HaloBlur, HaloSpread, EdgePeak, EdgeMid, Burst, Rim, RimA, Drop1, Drop1A, Drop2, Drop2A };

        public readonly struct GlowLook
        {
            public readonly float RingW, RingA, HaloA, HaloBlur, HaloSpread, EdgePeak, EdgeMid, Burst;
            public readonly bool Rim;
            public readonly float RimA, Drop1, Drop1A, Drop2, Drop2A;

            public GlowLook(float ringW, float ringA, float haloA, float haloBlur, float haloSpread, float edgePeak, float edgeMid, float burst,
                bool rim = false, float rimA = 0f, float drop1 = 0f, float drop1A = 0f, float drop2 = 0f, float drop2A = 0f)
            {
                RingW = ringW; RingA = ringA; HaloA = haloA; HaloBlur = haloBlur; HaloSpread = haloSpread; EdgePeak = edgePeak; EdgeMid = edgeMid; Burst = burst;
                Rim = rim; RimA = rimA; Drop1 = drop1; Drop1A = drop1A; Drop2 = drop2; Drop2A = drop2A;
            }
        }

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
