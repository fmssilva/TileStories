using System.Collections.Generic;
using UnityEngine;

namespace TileStories.LookKit
{
    // How the path line under a page's title fits (NB-79, NB-83): "<base> › <place> › … › <previous>".
    public struct PathCrumbFit
    {
        public float Base, Place, Previous;
        public bool Ellipsis;        // «…» shown (pages skipped, or the place joined it)
        public bool PlaceInEllipsis; // the place gave way to «…»
        public bool Fade;            // the last part is cut: it fades at its end (only when cut)
    }

    // Pure: the order the path line gives way (NB-79): all whole › the place at most RootShare of the line if the previous then fits whole ›
    // the place joins «…» and the previous takes the rest, fading only when cut. The base is never cut. With no previous (it is the root) the
    // place is the last part and takes the rest. Shared by every page head (Card, Media) — RootShare refines NB-76 (a drawing constant).
    public static class PathCrumbFitRule
    {
        public const float RootShare = 0.30f;

        // NB-95: the path shows from the 3rd page on (an item or a page inside a section); the card (1) and its section's page (2) show none
        public const int ShownFrom = 3;
        public static bool Shown(int pages) => pages >= ShownFrom;

        // Widths are natural (what each needs whole; 0 = not there). `shareOf` = the line the place's share is taken of (≤ 0: `available`)
        public static PathCrumbFit Fit(float baseWidth, float place, float previous, float ellipsis, float separator, float available,
            bool hasSkipped, float shareOf = 0f, float rootShare = RootShare)
        {
            var fit = new PathCrumbFit { Base = baseWidth, Place = place, Previous = previous, Ellipsis = hasSkipped };
            float skipped = hasSkipped ? separator + ellipsis : 0f;
            float placePart = place > 0f ? separator + place : 0f;
            float previousPart = previous > 0f ? separator + previous : 0f;
            if (baseWidth + placePart + skipped + previousPart <= available) return fit;

            if (previous <= 0f)
            {
                fit.Place = Mathf.Max(0f, available - baseWidth - skipped - (place > 0f ? separator : 0f));
                fit.Place = Mathf.Min(fit.Place, place);
                fit.Fade = fit.Place < place;
                return fit;
            }

            if (place > 0f)
            {
                float cap = Mathf.Min(place, rootShare * (shareOf > 0f ? shareOf : available));
                if (baseWidth + separator + cap + skipped + previousPart <= available)
                {
                    fit.Place = cap;
                    return fit;
                }
                fit.Place = 0f;
                fit.PlaceInEllipsis = true;
                fit.Ellipsis = true;
            }

            float rest = available - baseWidth - (fit.Ellipsis ? separator + ellipsis : 0f) - separator;
            fit.Previous = Mathf.Clamp(rest, 0f, previous);
            fit.Fade = fit.Previous < previous;
            return fit;
        }

        // What the line reads, in order (MD-539, NB-81): the base; the place while it keeps any width; «…» (Ellipsis) for skipped pages or
        // the place that joined them; the previous page. On the root page itself (pages ≤ 1) only the base: the current page is never in it
        public const string Ellipsis = "…";

        public static List<string> Parts(string baseWord, string place, string previous, int pages, PathCrumbFit fit)
        {
            var parts = new List<string> { baseWord ?? "" };
            if (pages <= 1) return parts;
            if (!string.IsNullOrEmpty(place) && fit.Place > 0f) parts.Add(place);
            if (fit.Ellipsis) parts.Add(Ellipsis);
            if (!string.IsNullOrEmpty(previous) && fit.Previous > 0f) parts.Add(previous);
            return parts;
        }
    }
}
