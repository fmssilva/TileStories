using System.Collections.Generic;
using TileStories.LookKit;
using UnityEngine;

namespace TileStories.Card
{
    // The card's top strip behind its top row (X · Screen | Wall · Down), pure (LY2-38, developer 11 Dec; supersedes LY2-31/35/37): ONE strip
    // at Half and Full, from the sheet's top to Margin under the lowest point of the row's buttons, a plain linear ramp -- the card's own
    // colour at TopAlpha (NB-96: 90 %; never denser than the card itself) at the top, nothing at its foot. No wave, no cap. Full, past the
    // hero (LY2-32, LY2-41), the page is cut under the row: the card's colour OPAQUE to the strip's foot (the card's own glass alpha let
    // 16 % of the text through, audit 1.10), then CutRamp to nothing -- text never passes behind the buttons. PoiCardSheetView paints both with the Look Kit's Fade.
    public static class TopStripRule
    {
        // ~2 mm under the buttons' lowest point (LY2-38)
        public const float Margin = 12f;
        // The page's entry under the cut (LY2-32)
        public const float CutRamp = 22f;
        // NB-96: the strip's top, 90 % of the sheet's colour
        public const float TopAlpha = 0.9f;

        // The strip's height: the buttons' foot (their lowest point, in the sheet's space) + Margin; 0 before the row is laid out
        public static float Height(float buttonsFoot) =>
            float.IsNaN(buttonsFoot) || buttonsFoot <= 0f ? 0f : buttonsFoot + Margin;

        // The strip's stops: the card's colour at TopAlpha at the top, clear at `height` (linear in between)
        public static List<FadeStop> Strip(Color card, float height)
        {
            var top = card;
            top.a = Mathf.Min(card.a, TopAlpha);
            var clear = card;
            clear.a = 0f;
            return new List<FadeStop> { new(0f, top), new(Mathf.Max(0f, height), clear) };
        }

        // The cut's stops: the card's colour opaque through `height` (the strip's foot), then CutRamp to clear
        public static List<FadeStop> Cut(Color card, float height)
        {
            var solid = card;
            solid.a = 1f;
            var clear = card;
            clear.a = 0f;
            height = Mathf.Max(0f, height);
            return new List<FadeStop> { new(0f, solid), new(height, solid), new(height + CutRamp, clear) };
        }
    }
}
