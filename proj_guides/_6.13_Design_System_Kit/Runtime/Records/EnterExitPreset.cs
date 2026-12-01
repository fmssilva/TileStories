namespace TileStories.Services
{
    // How a preset moves besides its opacity: not at all, rising from below by a distance, or growing from a scale
    public enum PresetMove
    {
        None,
        Rise,
        Scale,
    }

    // One shared enter or exit preset (M2 step 0 #5, decision 4: Rise, Pop, Fade + an exit Fade, on the motion tokens; they replace the
    // ~31 feature-local keyframes: tapRise, onbin; gdin, fdlPop, tapPop; tapFade, ts-fade-out). Its values are token names, so the
    // knobs, Reduced's 0.2 s set and the cut set reach it; only the scale it grows from is its own number. Its motion kind is what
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
        public readonly string DurationToken;
        public readonly string EaseToken;
        // the delay between one item and the next in a row (a duration token; "" = none)
        public readonly string StaggerToken;

        public EnterExitPreset(string key, string name, bool exit, PresetMove move, string distanceToken, double fromScale,
            string durationToken, string easeToken, string staggerToken = "", string motionKind = "entrance")
        {
            Key = key;
            Name = name;
            Exit = exit;
            Move = move;
            DistanceToken = distanceToken ?? "";
            FromScale = fromScale;
            DurationToken = durationToken;
            EaseToken = easeToken;
            StaggerToken = staggerToken ?? "";
            MotionKind = motionKind;
        }

        // The USS classes UiMotion adds: the start (the from-state and the transition), then on the next frame the end; an exit is
        // removed on TransitionEndEvent
        public string StartClass => (Exit ? "ts-exit-" : "ts-enter-") + Key;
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
        // the start's offset down (px; 0 = none) and scale (1 = none)
        public double FromTranslateY;
        public double FromScale = 1;
        public double DurationS;
        public double DelayS;
        public string Ease = "";
        public string StartClass = "";
        public string EndClass = "";

        // Whether anything travels (a rise or a growth): never under Reduced, Cut or Still
        public bool Travels => FromTranslateY != 0 || FromScale != 1;
    }
}
