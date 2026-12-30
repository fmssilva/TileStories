using UnityEngine;
using TileStories.Services;

namespace TileStories.Card
{
    // The header's two parts (_3.3 R10.9, R11 v3-v4, P4.4a), pure: the BAR -- the grab zone and one row holding the card's title beside the
    // round buttons, pinned, never taller than that row -- and the HERO, first in what scrolls: the picture full-width with the title, one
    // line and the card's actions on it (a plain plate for the text-only looks). The view measures, these answer:
    public static class HeroRule
    {
        public const float Tolerance = 1f;

        public static float HalfView(SheetStopRule.Stops stops)
        {
            float halfView = stops.Half - stops.Peek;
            return float.IsNaN(halfView) ? 0f : Mathf.Max(0f, halfView);
        }

        public static float FullView(SheetStopRule.Stops stops)
        {
            float fullView = stops.Full - stops.Peek;
            return float.IsNaN(fullView) ? 0f : Mathf.Max(0f, fullView);
        }

        public static float Height(SheetStopRule.Stops stops, float minHeight) =>
            Mathf.Max(Mathf.Max(0f, minHeight), float.IsNaN(stops.Full) ? 0f : stops.Full);

        public static float Height(SheetStopRule.Stops stops, float minHeight, bool pieceAfter, SheetStopRule.Stop stop, float fullShare)
        {
            if (!pieceAfter) return Height(stops, minHeight);
            float half = float.IsNaN(stops.Half) ? 0f : stops.Half;
            float hero = half;
            if (stop == SheetStopRule.Stop.Full && !float.IsNaN(stops.Full) && !float.IsNaN(fullShare))
                hero = Mathf.Max(half, Mathf.Clamp01(fullShare) * stops.Full);
            return Mathf.Max(Mathf.Max(0f, minHeight), hero);
        }

        public static float WordsBottom(float heroHeight) => Mathf.Max(0f, float.IsNaN(heroHeight) ? 0f : heroHeight);

        public static float WordsBottom(float heroHeight, float visible, float clearance)
        {
            float hero = WordsBottom(heroHeight);
            float seen = float.IsNaN(visible) || visible <= 0f ? hero : Mathf.Min(hero, visible);
            return Mathf.Max(0f, seen - Mathf.Max(0f, float.IsNaN(clearance) ? 0f : clearance));
        }

        public static float VisibleAt(SheetStopRule.Stops stops, SheetStopRule.Stop stop) =>
            stop == SheetStopRule.Stop.Full ? stops.Full : stops.Half;

        public static bool BarShowsTitle(SheetStopRule.Stop stop, float scrollY, float heroTitleBottom)
        {
            if (stop == SheetStopRule.Stop.Peek) return true;
            if (float.IsNaN(heroTitleBottom) || float.IsNaN(scrollY)) return false;
            return scrollY >= heroTitleBottom - Tolerance;
        }

        public static bool InView(float scrollY, float heroBottom) =>
            !float.IsNaN(heroBottom) && heroBottom - (float.IsNaN(scrollY) ? 0f : scrollY) > Tolerance;

        public static float VisiblePart(float scrollY, float heroBottom) =>
            InView(scrollY, heroBottom) ? heroBottom - (float.IsNaN(scrollY) ? 0f : scrollY) : 0f;

        public static float NarrowBelow => DisplayFitRule.NarrowBelow;
        public static bool IsNarrow(float heroWidth) => !float.IsNaN(heroWidth) && heroWidth > 0f && heroWidth < NarrowBelow;
    }
}
