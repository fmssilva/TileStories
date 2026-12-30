// Display type never breaks inside a word: the size at which the longest word fits the room (AT-118).
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public static class DisplayFitRule
    {
        public static readonly string[] Roles = { "display-xl", "display", "hero" };

        // a line narrower than this is a phone's: the hero takes its narrow size (TsText.NarrowClass)
        public static float NarrowBelow => KitTheme.Number("--ts-cmp-hero-narrow-below");
        public static bool Narrow(float width) => !float.IsNaN(width) && width > 0f && width < NarrowBelow;

        public static float Size(float size, float room, IEnumerable<float> wordWidths)
        {
            float widest = 0f;
            foreach (float w in wordWidths) widest = Mathf.Max(widest, w);
            return widest > room && room > 0f && size > 0f ? Mathf.Floor(size * room / widest) : size;
        }
    }
}
