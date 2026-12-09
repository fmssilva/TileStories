using UnityEngine;

namespace TileStories.Card
{
    // The protection strip behind the card's top row (DC-96: X · Screen | Wall · chevron), pure: from the sheet's top down to the foot of the
    // row's buttons, no extra margin, the sheet's own paper at TopAlpha at the top fading to nothing at the foot (top_shade.png's ramp) -- the lightest strip that
    // still parts the row from a bright picture (the buttons keep their own glass faces). PoiCardSheetView sizes the TopShade with it.
    public static class TopStripRule
    {
        // The paper's share at the strip's top (DC-96 A: 36 % -> 0, the lightest of the two printed)
        public const float TopAlpha = 0.36f;

        // The strip's height: down to the buttons' foot (their bottom edge, in the sheet's space), never below 0
        public static float Height(float buttonsFoot) => float.IsNaN(buttonsFoot) ? 0f : Mathf.Max(0f, buttonsFoot);

        // The strip's colour: the sheet's paper (its colour, any alpha it has replaced) at TopAlpha -- the top of the ramp it tints
        public static Color Tint(Color paper)
        {
            paper.a = TopAlpha;
            return paper;
        }
    }
}
