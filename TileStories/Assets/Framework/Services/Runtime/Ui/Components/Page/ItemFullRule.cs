// The item page's full view, pure (MD-72, 286, 529; U-KIT-ITEM).
// The commands show for the client's seconds (none: the kit's 2), then only ⌃ and the head's ‹ stay;
// a touch shows them again and restarts; under Reduce motion they go and come as a cut.
namespace TileStories.Services
{
    public static class ItemFullRule
    {
        public const float DefaultControlsS = 2f;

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

        public static Result Of(float sinceShownS, bool touched, bool reduceMotion, float controlsS)
        {
            float limit = controlsS > 0f ? controlsS : DefaultControlsS;
            if (touched) return new Result(View.Shown, true, reduceMotion);
            return new Result(sinceShownS < limit ? View.Shown : View.Hidden, false, reduceMotion);
        }
    }
}
