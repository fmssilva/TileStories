// The Lab's shadow and fade-stop text <-> the theme's typed values (U-CL K9b, D-26): "inset 0 1px 0 rgba(255,255,255,.9), 0 3px 6px #000" into layers and back
// byte for byte; Layers gives the ones Unity draws (a literal or graded "linear-gradient(top, [mid N%,] bottom)" colour, seen, two lengths at least).
// Stop lists ("0.002 0.055, 0.143 0.149") are a fade's (share, alpha) pairs, not shadows.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace TileStories.Services
{
    public static class ThemeShadowText
    {
        public const string None = "none";

        public static ThemeShadow Parse(string text)
        {
            var shadow = new ThemeShadow { layers = new List<ThemeShadowLayer>() };
            string t = (text ?? "").Trim();
            if (t == "" || t == None) return shadow;
            foreach (string part in Split(t, ','))
            {
                var layer = new ThemeShadowLayer { colour = default, spreadRole = "", colourRole = "", colourText = "" };
                var lengths = new List<float>();
                var words = Split(part, ' ').ToList();
                if (words.Count > 0 && IsColour(words[words.Count - 1]))
                {
                    layer.colourText = words[words.Count - 1];
                    words.RemoveAt(words.Count - 1);
                    if (VolumeRule.TryColour(layer.colourText, out var c) || VolumeRule.TryGradient(layer.colourText, out c, out _)) layer.colour = c;
                    layer.colourRole = RoleOf(layer.colourText);
                }
                foreach (string w in words)
                {
                    if (w == "inset") { layer.inset = true; continue; }
                    string role = RoleOf(w);
                    if (role != "" && lengths.Count == 3) { layer.spreadRole = role; lengths.Add(0f); continue; }
                    lengths.Add(TryLength(w, out float v) ? v : throw new System.ArgumentException("'" + w + "' is not a shadow length: " + text));
                }
                layer.lengths = lengths.Count;
                layer.x = lengths.Count > 0 ? lengths[0] : 0f;
                layer.y = lengths.Count > 1 ? lengths[1] : 0f;
                layer.blur = lengths.Count > 2 ? lengths[2] : 0f;
                layer.spread = lengths.Count > 3 ? lengths[3] : 0f;
                shadow.layers.Add(layer);
            }
            return shadow;
        }

        public static string Write(ThemeShadow shadow)
        {
            if (shadow.layers == null || shadow.layers.Count == 0) return None;
            return string.Join(", ", shadow.layers.Select(l =>
            {
                var words = new List<string>();
                if (l.inset) words.Add("inset");
                float[] n = { l.x, l.y, l.blur, l.spread };
                for (int i = 0; i < l.lengths && i < 4; i++)
                    words.Add(i == 3 && !string.IsNullOrEmpty(l.spreadRole) ? "var(" + l.spreadRole + ")" : Length(n[i]));
                if (!string.IsNullOrEmpty(l.colourText)) words.Add(l.colourText);
                return string.Join(" ", words);
            }));
        }

        public static List<ShadowLayer> Layers(ThemeShadow shadow)
        {
            var drawn = new List<ShadowLayer>();
            if (shadow.layers == null) return drawn;
            foreach (var l in shadow.layers)
            {
                if (l.lengths < 2 || !string.IsNullOrEmpty(l.spreadRole)) continue;
                string text = l.colourText ?? "";
                bool graded = VolumeRule.TryGradient(text, out var top, out var mid, out float midAt, out var bottom);
                if (!graded && !VolumeRule.TryColour(text, out _)) continue;
                if (!(l.colour.a > 0f) && !(graded && bottom.a > 0f)) continue;
                drawn.Add(new ShadowLayer { Inset = l.inset, X = l.x, Y = l.y, Blur = l.blur, Spread = l.spread, Colour = graded ? top : l.colour, Mid = mid, MidAt = midAt, Bottom = bottom, Graded = graded });
            }
            return drawn;
        }

        public static bool IsStops(string text)
        {
            var parts = Split((text ?? "").Trim(), ',').ToList();
            return parts.Count > 0 && parts.All(p =>
            {
                var w = p.Split(' ');
                return w.Length == 2 && w.All(x => float.TryParse(x, NumberStyles.Float, CultureInfo.InvariantCulture, out _));
            });
        }

        public static ThemeFadeStops ParseStops(string text)
        {
            var stops = new ThemeFadeStops { stops = new List<Vector2>() };
            foreach (string p in Split((text ?? "").Trim(), ','))
            {
                var w = p.Split(' ');
                if (w.Length == 2 && float.TryParse(w[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float share)
                    && float.TryParse(w[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float alpha))
                    stops.stops.Add(new Vector2(share, alpha));
            }
            return stops;
        }

        public static string WriteStops(ThemeFadeStops stops) =>
            stops.stops == null ? "" : string.Join(", ", stops.stops.Select(s => ThemeAssetTable.Number(s.x) + " " + ThemeAssetTable.Number(s.y)));

        private static string Length(float v) => v == 0f ? "0" : ThemeAssetTable.Number(v) + "px";

        private static bool IsColour(string w) =>
            w.StartsWith("#") || w.StartsWith("rgb") || w == "transparent" || w.StartsWith("var(") || w.StartsWith("color-mix(") || w.StartsWith("linear-gradient(");

        private static string RoleOf(string w) => w.StartsWith("var(") && w.EndsWith(")") && w.IndexOf(')') == w.Length - 1 ? w.Substring(4, w.Length - 5) : "";

        private static bool TryLength(string w, out float v) =>
            float.TryParse(w.EndsWith("px") ? w.Substring(0, w.Length - 2) : w, NumberStyles.Float, CultureInfo.InvariantCulture, out v);

        private static IEnumerable<string> Split(string s, char by)
        {
            int depth = 0, from = 0;
            for (int i = 0; i <= s.Length; i++)
            {
                char c = i < s.Length ? s[i] : by;
                if (c == '(') depth++;
                else if (c == ')') depth--;
                else if (c == by && depth == 0)
                {
                    string part = s.Substring(from, i - from).Trim();
                    if (part != "") yield return part;
                    from = i + 1;
                }
            }
        }
    }
}
