using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // A theme's values in one mode, for C# (_3.3 R12.1): the card's family colours today (CardTokenColours), the markers' and the
    // materials' colours later. Reads the SAME data the theme stylesheet is generated from, so C# and USS can never disagree -- and
    // never reads a stylesheet (a token moved up to the app root is not in the card's customStyle, R8 S1). Plain C#: built by
    // ThemeAsset.ResolverFor; a mode's value wins over a shared one of the same name.
    public sealed class ThemeResolver
    {
        private readonly Dictionary<string, Color> _colours = new();
        private readonly Dictionary<string, float> _numbers = new();
        private readonly Dictionary<string, float> _pixels = new();

        public ThemeResolver(ThemeTokenSet shared, ThemeTokenSet mode)
        {
            Add(shared);
            Add(mode);
        }

        private void Add(ThemeTokenSet set)
        {
            if (set == null) return;
            foreach (var token in set.colours)
                if (!string.IsNullOrEmpty(token.name)) _colours[token.name] = token.value;
            foreach (var token in set.numbers)
                if (!string.IsNullOrEmpty(token.name)) _numbers[token.name] = token.value;
            // - a share of an element's size means nothing without the element: only px lengths are read
            foreach (var token in set.lengths)
                if (!string.IsNullOrEmpty(token.name) && token.value.unit == ThemeLengthUnit.Px) _pixels[token.name] = token.value.value;
        }

        // The px length `token` has in this mode (the rim's band); false when the theme holds no such px length
        public bool TryPixels(string token, out float pixels)
        {
            pixels = 0f;
            return !string.IsNullOrEmpty(token) && _pixels.TryGetValue(token, out pixels);
        }

        // The number `token` has in this mode (a material's setting: the rim light's arc); false when the theme holds no such number
        public bool TryNumber(string token, out float number)
        {
            number = 0f;
            return !string.IsNullOrEmpty(token) && _numbers.TryGetValue(token, out number);
        }

        // The colour `token` ("--ts-accent") has in this mode; false when the theme holds no such colour
        public bool TryColour(string token, out Color colour)
        {
            colour = default;
            return !string.IsNullOrEmpty(token) && _colours.TryGetValue(token, out colour);
        }
    }
}
