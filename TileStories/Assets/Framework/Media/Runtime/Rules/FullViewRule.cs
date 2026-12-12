using TileStories.Data;

namespace TileStories.Media
{
    // Full screen's commands (MD-72, 286, 529), pure: at 0 s the head, one row of commands and the item bar show; after the kit's
    // seconds (item.full_controls_s, 1-3, empty 2) only the up arrow stays; a touch shows them again and the timer starts over;
    // under Reduce motion they go and come as a cut (no fade). The Guide button leaves with them (U-MD15 reads Shown).
    public static class FullViewRule
    {
        public enum View { Shown, Hidden }

        public readonly struct Result
        {
            public readonly View View;
            public readonly bool Restart;
            public readonly bool Cut;

            public Result(View view, bool restart, bool cut)
            {
                View = view;
                Restart = restart;
                Cut = cut;
            }
        }

        // `sinceShownS` = seconds since the commands last showed; `touched` = the visitor touched the screen this step
        public static Result Of(float sinceShownS, bool touched, bool reduceMotion, float controlsS)
        {
            float limit = controlsS > 0f ? controlsS : MediaKitDefaults.FullControlsS;
            if (touched) return new Result(View.Shown, true, reduceMotion);
            return new Result(sinceShownS < limit ? View.Shown : View.Hidden, false, reduceMotion);
        }
    }
}
