using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // A theme's values for one look, for C# (_3.3 R12.1): the card's family colours (CardTokenColours), the markers' and the materials'
    // colours later. Reads the SAME data the theme stylesheet is generated from, so C# and USS can never disagree -- and never reads a
    // stylesheet (a token on the app root is not in an element's customStyle, R8 S1). Plain C#: built by ThemeAsset.ResolverFor; the
    // sets are laid in order (shared, card, the mode's, then each picked knob option's shared and mode values), a later value winning,
    // and a role (a token naming another) reads its target's value, as var() does.
    public sealed class ThemeResolver
    {
        private readonly Dictionary<string, Color> _colours = new();
        private readonly Dictionary<string, float> _numbers = new();
        private readonly Dictionary<string, float> _pixels = new();
        private readonly Dictionary<string, string> _roles = new();
        private readonly Dictionary<string, string> _easings = new();
        // The tokens a part asked for that this look lacks, each logged once (U-CL K9b, C2-3: no per-part fallback; ThemeReadTests)
        private readonly HashSet<string> _missing = new();
        private readonly Dictionary<string, ThemeShadow> _shadows = new();
        private readonly Dictionary<string, ThemeFadeStops> _stops = new();

        public ThemeResolver(params ThemeTokenSet[] sets)
        {
            foreach (var set in sets) Add(set);
        }

        private void Add(ThemeTokenSet set)
        {
            if (set == null) return;
            foreach (var token in set.colours) Lay(token, _colours, token.value);
            foreach (var token in set.shadows) Lay(token, _shadows, token.value);
            foreach (var token in set.fadeStops) Lay(token, _stops, token.value);
            foreach (var token in set.numbers) Lay(token, _numbers, token.value);
            foreach (var token in set.tints) Lay(token, _numbers, token.value);
            // - a duration reads as its seconds (a view's own tween: the tiles loader's beat)
            foreach (var token in set.durations) Lay(token, _numbers, token.value);
            // - an easing reads as its EasingMode's name (UiMotion's transitions parse it back): a resolver names no UI type
            foreach (var token in set.easings) LayName(token.name, token.role, token.value.ToString());
            // - a share of an element's size means nothing without the element: only px lengths are read
            foreach (var token in set.lengths)
            {
                if (string.IsNullOrEmpty(token.name)) continue;
                if (!string.IsNullOrEmpty(token.role)) { _roles[token.name] = token.role; _pixels.Remove(token.name); }
                else if (token.value.unit == ThemeLengthUnit.Px) { _pixels[token.name] = token.value.value; _roles.Remove(token.name); }
            }
        }

        private void Lay<T>(ThemeToken<T> token, Dictionary<string, T> into, T value)
        {
            if (string.IsNullOrEmpty(token.name)) return;
            if (!string.IsNullOrEmpty(token.role)) { _roles[token.name] = token.role; into.Remove(token.name); }
            else { into[token.name] = value; _roles.Remove(token.name); }
        }

        private void LayName(string name, string role, string value)
        {
            if (string.IsNullOrEmpty(name)) return;
            if (!string.IsNullOrEmpty(role)) { _roles[name] = role; _easings.Remove(name); }
            else { _easings[name] = value; _roles.Remove(name); }
        }

        // A token a part reads that this look lacks: the part draws nothing for it; logged once per look (C2-3, U-CL K9b)
        public void Missing(string token)
        {
            if (!string.IsNullOrEmpty(token) && _missing.Add(token)) TsLog.Warn("theme: this look holds no " + token + " (its part draws nothing for it)");
        }

        // A role's last target (four hops at most, as ThemeTableRule)
        private string Target(string token)
        {
            for (int hops = 0; hops < 4 && token != null && _roles.TryGetValue(token, out var next); hops++) token = next;
            return token;
        }

        // The px length `token` has in this look (the rim's band); false when the theme holds no such px length
        public bool TryPixels(string token, out float pixels)
        {
            pixels = 0f;
            return !string.IsNullOrEmpty(token) && _pixels.TryGetValue(Target(token), out pixels);
        }

        // The number `token` has in this look (a material's setting: the rim light's arc; a tint); false when the theme holds none
        public bool TryNumber(string token, out float number)
        {
            number = 0f;
            return !string.IsNullOrEmpty(token) && _numbers.TryGetValue(Target(token), out number);
        }

        // The easing `token` ("--ts-ease") has in this look, as its EasingMode's name ("EaseOutCubic"); false when the theme holds none
        public bool TryEasing(string token, out string easing)
        {
            easing = "";
            return !string.IsNullOrEmpty(token) && _easings.TryGetValue(Target(token), out easing);
        }

        // The shadow list `token` ("--ts-glass-volume") has in this look, typed (U-CL K9b, D-26); false when the theme holds none
        public bool TryShadow(string token, out ThemeShadow shadow)
        {
            shadow = default;
            return !string.IsNullOrEmpty(token) && _shadows.TryGetValue(Target(token), out shadow);
        }

        // The fade stops `token` ("--ts-backdrop-veil-figure") has in this look (U-CL K9b); false when the theme holds none
        public bool TryStops(string token, out ThemeFadeStops stops)
        {
            stops = default;
            return !string.IsNullOrEmpty(token) && _stops.TryGetValue(Target(token), out stops);
        }

        // The colour `token` ("--ts-accent") has in this look; false when the theme holds no such colour
        public bool TryColour(string token, out Color colour)
        {
            colour = default;
            return !string.IsNullOrEmpty(token) && _colours.TryGetValue(Target(token), out colour);
        }
    }
}
