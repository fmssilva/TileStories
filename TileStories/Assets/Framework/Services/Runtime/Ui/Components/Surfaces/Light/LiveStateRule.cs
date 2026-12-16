namespace TileStories.Services
{
    // What the guide is doing now, as its Live panels show it (DC-153): resting, listening (the recorder's veil), thinking, speaking,
    // showing a thing, offering
    public enum GuideMood { Rest, Listen, Think, Speak, Show, Offer }

    // How a Live panel moves now (TsLight's Live layer reads it): comets round the edge (0 = none: the whole CTA ring), the time of one
    // turn, one turn then still (the offer), where the head stands (share of the turn from the top, clockwise; null = turning), the
    // comet's width and the outer glow as multiples of the CTA's, whether the lights behind drift and whether they show at all, and
    // whether the CTA ring goes thin (the comet is the focus)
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

    // The Live state of the guide's panels (DC-150..154, DC-199), pure: the guide's mood, the voice level, the motion settings and the
    // app's «Live light» pick → how the panel moves. The motion order (DC-199): Reduce Motion › Calm/saving › Style:
    //   - Reduce Motion: today's CTA panel (the whole ring) and still lights; the glow stands at the speaking range's middle;
    //   - Calm or a Low device (saving): a comet only while the guide is active (listening, thinking, speaking); lights still;
    //   - the pick: Comet (default) · Still (lights stand, the edge stays lit) · Off (the CTA light only, no lights).
    // Moods: rest 1 comet / 9 s · listen 1 comet (the veil is the look) · think 2 comets / 2.4 s · speak width and glow follow the voice ·
    // show the comet stops on the thing's side · offer one turn on entry, then still at the top.
    public static class LiveStateRule
    {
        public const string LightComet = "comet";
        public const string LightStill = "still";
        public const string LightOff = "off";
        public static readonly string[] Lights = { LightComet, LightStill, LightOff };

        // One turn at rest, and while thinking (DC-151, DC-153)
        public static float RestPeriodS => KitTheme.Number("--ts-duration-live-rest");
        public static float ThinkPeriodS => KitTheme.Number("--ts-duration-live-think");
        // The breathing lights' cycle (DC-152)
        public static float LightsCycleS => KitTheme.Number("--ts-duration-live-lights");
        // The clock that pushes time into the materials (as the card's light: 33 ms)
        public const float ClockFps = 30f;
        // Speaking: the comet's width and the outer glow follow the voice level 0..1 (DC-153), as multiples of the CTA's
        public static float SpeakWidthMax => KitTheme.Number("--ts-live-speak-width-max");
        public static float SpeakGlowMin => KitTheme.Number("--ts-live-speak-glow-min");
        public static float SpeakGlowMax => KitTheme.Number("--ts-live-speak-glow-max");

        // Calm or a Low device: the saving path (U-DC12)
        public static bool Saving(MotionResolved motion, DeviceTier tier) => motion.Calm || tier == DeviceTier.Low;

        // The moods in which the guide is active: the only ones that keep a comet while saving (DC-154)
        public static bool Active(GuideMood mood) => mood == GuideMood.Listen || mood == GuideMood.Think || mood == GuideMood.Speak;

        // How a Live panel moves for `mood` at voice `level` (0..1), under the motion settings and the app's `liveLight` pick (unknown or
        // empty = Comet); `showAt` is the shown thing's side as a share of the turn from the top, clockwise (Show only; null = the top)
        public static LiveLook For(GuideMood mood, float level, bool reduceMotion, bool saving, string liveLight, float? showAt = null)
        {
            level = level < 0f ? 0f : level > 1f ? 1f : level;
            string pick = liveLight == LightStill || liveLight == LightOff ? liveLight : LightComet;
            if (pick == LightOff) return new LiveLook(0, 0f, false, null, 1f, 1f, false, false);
            // - no motion: Reduce Motion, the Still pick, or saving outside the active moods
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

        // The glow's still strength: the middle of the speaking range (DC4: «parado na força média»)
        private static float Mid() => (SpeakGlowMin + SpeakGlowMax) * 0.5f;

        private static float Wrap(float share) => share - (float)System.Math.Floor(share);
    }
}
