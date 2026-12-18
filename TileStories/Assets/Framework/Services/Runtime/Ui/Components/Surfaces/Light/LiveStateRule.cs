// What the guide is doing now, as its Live panels show it (DC-153): resting, listening (the recorder's veil), thinking, speaking,
namespace TileStories.Services
{
    public enum GuideMood { Rest, Listen, Think, Speak, Show, Offer }

    public readonly struct LiveLook
    {
        public readonly int Comets;
        public readonly float PeriodS;
        public readonly bool OneTurn;
        public readonly float? StopAngle;
        public readonly float WidthScale;
        public readonly float GlowScale;
        public readonly bool Lights;
        public readonly bool LightsMove;
        public readonly bool CtaRingThin;

        public LiveLook(int comets, float periodS, bool oneTurn, float? stopAngle, float widthScale, float glowScale, bool lights, bool lightsMove)
        {
            Comets = comets;
            PeriodS = periodS;
            OneTurn = oneTurn;
            StopAngle = stopAngle;
            WidthScale = widthScale;
            GlowScale = glowScale;
            Lights = lights;
            LightsMove = lightsMove;
            CtaRingThin = comets > 0;
        }

        public override string ToString() =>
            "comets " + Comets + ", " + PeriodS + " s" + (OneTurn ? ", one turn" : "") + (StopAngle.HasValue ? ", stop " + StopAngle.Value : "")
            + ", width x" + WidthScale + ", glow x" + GlowScale + (Lights ? LightsMove ? ", lights drift" : ", lights still" : ", no lights");
    }

    public static class LiveStateRule
    {
        public const string LightComet = "comet";
        public const string LightStill = "still";
        public const string LightOff = "off";
        public static readonly string[] Lights = { LightComet, LightStill, LightOff };

        public static float RestPeriodS => KitTheme.Number("--ts-duration-live-rest");
        public static float ThinkPeriodS => KitTheme.Number("--ts-duration-live-think");
        public static float LightsCycleS => KitTheme.Number("--ts-duration-live-lights");
        public const float ClockFps = 30f;
        public static float SpeakWidthMax => KitTheme.Number("--ts-live-speak-width-max");
        public static float SpeakGlowMin => KitTheme.Number("--ts-live-speak-glow-min");
        public static float SpeakGlowMax => KitTheme.Number("--ts-live-speak-glow-max");

        public static bool Saving(MotionResolved motion, DeviceTier tier) => motion.Calm || tier == DeviceTier.Low;

        public static bool Active(GuideMood mood) => mood == GuideMood.Listen || mood == GuideMood.Think || mood == GuideMood.Speak;

        public static LiveLook For(GuideMood mood, float level, bool reduceMotion, bool saving, string liveLight, float? showAt = null)
        {
            level = level < 0f ? 0f : level > 1f ? 1f : level;
            string pick = liveLight == LightStill || liveLight == LightOff ? liveLight : LightComet;
            if (pick == LightOff) return new LiveLook(0, 0f, false, null, 1f, 1f, false, false);
            bool still = reduceMotion || pick == LightStill || (saving && !Active(mood));
            float speakGlow = mood == GuideMood.Speak ? (still ? Mid() : SpeakGlowMin + (SpeakGlowMax - SpeakGlowMin) * level) : 1f;
            if (still) return new LiveLook(0, 0f, false, null, 1f, speakGlow, true, false);
            bool lightsMove = !saving;
            return mood switch
            {
                GuideMood.Think => new LiveLook(2, ThinkPeriodS, false, null, 1f, 1f, true, lightsMove),
                GuideMood.Speak => new LiveLook(1, RestPeriodS, false, null, 1f + (SpeakWidthMax - 1f) * level, speakGlow, true, lightsMove),
                GuideMood.Show => new LiveLook(1, RestPeriodS, false, Wrap(showAt ?? 0f), 1f, 1f, true, lightsMove),
                GuideMood.Offer => new LiveLook(1, RestPeriodS, true, null, 1f, 1f, true, lightsMove),
                _ => new LiveLook(1, RestPeriodS, false, null, 1f, 1f, true, lightsMove),
            };
        }

        private static float Mid() => (SpeakGlowMin + SpeakGlowMax) * 0.5f;

        private static float Wrap(float share) => share - (float)System.Math.Floor(share);
    }
}
