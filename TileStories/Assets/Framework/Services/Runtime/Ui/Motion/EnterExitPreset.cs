namespace TileStories.Services
{
    // One shared enter or exit preset (M2 step 0 #5, decision 4; round L1b: Rise, Pop, Fade, Grow, Reveal, Drop, Slide, Side + an exit
    // Fade, on the motion tokens; they replace the ~31 feature-local keyframes). Read from the Effects library's MotionPreset
    // (EnterExitPresetRule.Presets; PresetMove lives with the library's records). Its values are token names, so the knobs, Calm's
    // curves, Reduced's 0.2 s set and the cut set reach it; only the scale it grows from is its own number. Its motion kind is what
    // MotionRule gates it by.
    public sealed class EnterExitPreset
    {
        public readonly string Key;
        public readonly string Name;
        public readonly bool Exit;
        public readonly string MotionKind;
        public readonly PresetMove Move;
        // the distance it rises (a length token), the scale it grows from
        public readonly string DistanceToken;
        public readonly double FromScale;
        // Grow: the scale starts at the element's anchor (its marker, a bubble's tail), not its centre
        public readonly bool AtAnchor;
        // Side: the tilt it comes in with (a number token, degrees)
        public readonly string TiltToken;
        public readonly string DurationToken;
        public readonly string EaseToken;
        // the delay between one item and the next in a row (a duration token; "" = none)
        public readonly string StaggerToken;

        public EnterExitPreset(string key, string name, bool exit, PresetMove move, string distanceToken, double fromScale,
            string durationToken, string easeToken, string staggerToken = "", string motionKind = "entrance",
            bool atAnchor = false, string tiltToken = "")
        {
            Key = key;
            Name = name;
            Exit = exit;
            Move = move;
            DistanceToken = distanceToken ?? "";
            FromScale = fromScale;
            AtAnchor = atAnchor;
            TiltToken = tiltToken ?? "";
            DurationToken = durationToken;
            EaseToken = easeToken;
            StaggerToken = staggerToken ?? "";
            MotionKind = motionKind;
        }

        // The library's enter or exit preset as the USS-transition player reads it (its EnterExitShape)
        public static EnterExitPreset Of(MotionPreset m)
        {
            if (m?.Shape == null) throw new System.ArgumentException("motion: \"" + m?.Key + "\" is no shared enter or exit preset (no EnterExitShape)");
            return new EnterExitPreset(m.Key, m.Name, m.IsExit, m.Shape.Move, m.DistanceToken, m.Shape.FromScale, m.DurationToken,
                m.EaseToken, m.StaggerToken, m.MotionKind, m.AtAnchor, m.TiltToken);
        }

        // The USS classes UiMotion adds: the start (the from-state and the transition), then on the next frame the end; an exit is
        // removed on TransitionEndEvent
        public string StartClass => (Exit ? "ts-exit-" : "ts-enter-") + Key;
        // Side's start class for an item coming from the right
        public string StartClassRight => StartClass + "-r";
        public string EndClass => StartClass + (Exit ? "--out" : "--in");
    }

    // The form a preset plays in now: the whole preset, a dissolve (Reduced: opacity only, the fade's duration), a cut (at once, at
    // its end state), or still (shown at once, no transition: the look's still form)
    public enum PresetForm
    {
        Play,
        Fade,
        Cut,
        Still,
    }

    // A preset resolved for one item: what it starts from and ends at, how long, its easing keyword, its delay in a row
    public sealed class EnterExitPlan
    {
        public PresetForm Form;
        public double FromOpacity;
        public double ToOpacity;
        // the start's offset down (px; 0 = none; negative = from above), sideways (px; negative = from the left), tilt (degrees) and
        // scale (1 = none)
        public double FromTranslateY;
        public double FromTranslateX;
        public double FromRotateDeg;
        public double FromScale = 1;
        // Reveal: the picture starts hidden and is revealed upward through its frame (TsMaskedImage _Reveal 0 -> 1)
        public bool Reveal;
        // Grow: the scale starts at the anchor
        public bool AtAnchor;
        public double DurationS;
        public double DelayS;
        public string Ease = "";
        public string StartClass = "";
        public string EndClass = "";

        // Whether anything travels (a rise, a drop, a slide, a side, a growth, a reveal): never under Reduced, Cut or Still
        public bool Travels => FromTranslateY != 0 || FromTranslateX != 0 || FromRotateDeg != 0 || FromScale != 1 || Reveal;
    }
}
