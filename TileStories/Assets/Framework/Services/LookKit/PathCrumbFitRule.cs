using System.Collections.Generic;
using UnityEngine;

namespace TileStories.LookKit
{
    // The path line's fit: whole names only, the middle as «…».
    public struct PathCrumbFit
    {
        public float Base, Place, Previous;
        public bool Ellipsis;
        public bool PlaceInEllipsis;
        public bool Cut;
    }

    public static class PathCrumbFitRule
    {
        public const int ShownFrom = 3;
        public static bool Shown(int pages) => pages >= ShownFrom;

        public static PathCrumbFit Fit(float baseWidth, float place, float previous, float ellipsis, float separator, float available, bool hasSkipped)
        {
            var fit = new PathCrumbFit { Base = baseWidth, Place = place, Previous = previous, Ellipsis = hasSkipped };
            float skipped = hasSkipped ? separator + ellipsis : 0f;
            float placePart = place > 0f ? separator + place : 0f;
            float previousPart = previous > 0f ? separator + previous : 0f;
            if (baseWidth + placePart + skipped + previousPart <= available) return fit;

            if (previous <= 0f)
            {
                fit.Place = Mathf.Min(place, Mathf.Max(0f, available - baseWidth - skipped - (place > 0f ? separator : 0f)));
                fit.Cut = fit.Place < place;
                return fit;
            }

            if (place > 0f)
            {
                fit.Place = 0f;
                fit.PlaceInEllipsis = true;
                fit.Ellipsis = true;
            }

            float rest = available - baseWidth - (fit.Ellipsis ? separator + ellipsis : 0f) - separator;
            fit.Previous = Mathf.Clamp(rest, 0f, previous);
            fit.Cut = fit.Previous < previous;
            return fit;
        }

        public static string EndsInEllipsis(string words, System.Func<string, float> width, float room)
        {
            if (string.IsNullOrEmpty(words)) return "";
            int end = words.Length;
            while (end > 0 && width(words.Substring(0, end).TrimEnd() + Ellipsis) > room) end--;
            if (end == 0) return Ellipsis;
            string cut = words.Substring(0, end);
            int space = cut.LastIndexOf(' ');
            if (end < words.Length && words[end] != ' ' && space > 0) cut = cut.Substring(0, space);
            return cut.TrimEnd() + Ellipsis;
        }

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
