// Look-away and return: when the visitor looked off the wall
namespace TileStories.Wall
{
    // Look-away and return (the Lab's src/world/look-away.js, pure; _4.3 F1; Unity: LookAwayRule; Editor row app.policy.comfort).
    // Five states of the visitor's look at the place a tour tells:
    //   - In view: the place inside the screen's dead zone;
    //   - Edging: out of the dead zone, within the leash;
    //   - Away: past the leash, or off the screen for the grace (1 s) or more; a voice-only step goes on, a step that needs the wall
    //     waits at its sentence's end;
    //   - Lowered: the phone tilted past the Lowered tilt for 1.5 s or more, or a tap on Rest; the rest view;
    //   - Lost: the wall not steady while still pointing (ArSessionStep.WallSteady false); as Away, relocalising waits.
    // Return: from Away or Lost only once the place is back inside the dead zone, so a place at the leash's edge never flickers.
    // A step needs the wall when its stage is On the wall or more (Around, Through, Out of): derived from the stage, never a switch.
    // It lives with the AR session (Wall) because the session's states feed it; the tour (Guide) and the route (Routes) read it.
    public static class LookAwayRule
    {
        // How long the phone stays lowered before the rest view (s): a glance down is not a rest (the Lab's LOWER_HOLD_S)
        public const double LowerHoldS = 1.5;

        // One frame (Lab lookAwayStep)
        public static LookAwayStatus Step(LookAwayStatus prev, LookAwayInput inp, LookAwayConfig cfg = null)
        {
            prev = prev ?? new LookAwayStatus();
            cfg = cfg ?? new LookAwayConfig();
            double dt = inp.Dt;
            double off = inp.OnScreen ? 0 : prev.OffS + dt;
            double low = inp.TiltDeg >= cfg.TiltDeg ? prev.LowS + dt : 0;
            LookState st;
            if (inp.Rest || low >= LowerHoldS) st = LookState.Lowered;
            else if (!inp.Tracking) st = LookState.Lost;
            else if (!inp.Leash || off >= cfg.GraceS) st = LookState.Away;
            else if ((prev.State == LookState.Away || prev.State == LookState.Lost || prev.State == LookState.Lowered) && !(inp.Dead && inp.OnScreen))
                st = prev.State == LookState.Lowered ? LookState.Edging : prev.State == LookState.Lost ? LookState.Lost : LookState.Away;
            else st = inp.Dead ? LookState.InView : LookState.Edging;
            return new LookAwayStatus { State = st, OffS = off, LowS = low };
        }

        // The stages that need the wall in view (the stage ladder's first four, the Lab's world/tour-stage.js)
        public static bool StageNeedsWall(string stage) => stage == "around" || stage == "through" || stage == "out" || stage == "wall";

        // Whether the step waits at its sentence's end: the wall is out of sight and the step needs it
        public static bool Waits(LookState state, string stage) => (state == LookState.Away || state == LookState.Lost) && StageNeedsWall(stage);

        // The string holds (the balloon tied to its place)
        public static bool Tied(LookState state) => state == LookState.InView || state == LookState.Edging;
    }
}
