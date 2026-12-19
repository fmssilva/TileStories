// A theme's values for one look, for C# (_3.3 R12.1): the card's family colours (CardTokenColours), the markers' and the materials'
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public sealed class ThemeResolver
    {
        private readonly Dictionary<string, Color> _colours = new();
        private readonly Dictionary<string, float> _numbers = new();
        private readonly Dictionary<string, float> _pixels = new();
        private readonly Dictionary<string, string> _roles = new();
        private readonly Dictionary<string, string> _easings = new();
        private readonly HashSet<string> _missing = new();
        private readonly Dictionary<string, ThemeShadow> _shadows = new();
        private readonly Dictionary<string, ThemeFadeStops> _stops = new();
        private readonly Dictionary<string, string> _picks = new();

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
            foreach (var token in set.durations) Lay(token, _numbers, token.value);
            foreach (var token in set.easings) LayName(token.name, token.role, token.value.ToString());
            foreach (var token in set.picks) Lay(token, _picks, token.value ?? "");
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

        public void Missing(string token)
        {
            if (!string.IsNullOrEmpty(token) && _missing.Add(token)) TsLog.Warn("theme: this look holds no " + token + " (its part draws nothing for it)");
        }

        private string Target(string token)
        {
            for (int hops = 0; hops < 4 && token != null && _roles.TryGetValue(token, out var next); hops++) token = next;
            return token;
        }

        public bool TryPixels(string token, out float pixels)
        {
            pixels = 0f;
            return !string.IsNullOrEmpty(token) && _pixels.TryGetValue(Target(token), out pixels);
        }

        public bool TryNumber(string token, out float number)
        {
            number = 0f;
            return !string.IsNullOrEmpty(token) && _numbers.TryGetValue(Target(token), out number);
        }

        public bool TryEasing(string token, out string easing)
        {
            easing = "";
            return !string.IsNullOrEmpty(token) && _easings.TryGetValue(Target(token), out easing);
        }

        public bool TryShadow(string token, out ThemeShadow shadow)
        {
            shadow = default;
            return !string.IsNullOrEmpty(token) && _shadows.TryGetValue(Target(token), out shadow);
        }

        public bool TryStops(string token, out ThemeFadeStops stops)
        {
            stops = default;
            return !string.IsNullOrEmpty(token) && _stops.TryGetValue(Target(token), out stops);
        }

        public bool TryPick(string token, out string pick)
        {
            pick = "";
            return !string.IsNullOrEmpty(token) && _picks.TryGetValue(Target(token), out pick);
        }

        public bool TryColour(string token, out Color colour)
        {
            colour = default;
            return !string.IsNullOrEmpty(token) && _colours.TryGetValue(Target(token), out colour);
        }
    }
}
