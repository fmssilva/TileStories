using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;

namespace TileStories.Wall
{
    // Resolves a wall-defined `category` string into a fill colour and (optionally) an icon key.
    // One wall's table, built once from its category_styles (WallMarkerStyle.From); see
    // _2_2_Marker_Design.md section 4-5 for why this stays domain-owned data. Anything not declared
    // still falls through to the deterministic hash / KnownIcons lookup below.
    public sealed class CategoryPalette
    {
        // Maps heritage category names to their icon-key in IconLibrary.asset. The six default heritage
        // categories (seeded by the authoring tool when a wall has no category_styles) use the same key for
        // the category name and the icon key; maritime -> anchor and landscape -> leaf are non-default known ones.
        private static readonly Dictionary<string, string> KnownIcons = new()
        {
            { "royal_government", "IconRoyal&Government" },
            { "religious", "IconReligious" },
            { "military", "IconMilitary" },
            { "residential", "IconNobel&PrivateResidence" },
            { "economic", "IconIndustry&Trade" },
            { "infrastructure", "IconInfrastructures" },
            { "maritime", "anchor" },
            { "landscape", "leaf" },
        };

        private static readonly Color DefaultColor = new Color(0.35f, 0.33f, 0.30f);

        private readonly Dictionary<string, Color> _colorOverrides = new Dictionary<string, Color>();
        private readonly Dictionary<string, string> _iconOverrides = new Dictionary<string, string>();
        private readonly HashSet<string> _declaredCategories = new HashSet<string>();

        // Build the wall's table; null or empty = nothing declared (hash / KnownIcons decide everything)
        public CategoryPalette(IEnumerable<CategoryStyleEntry> entries)
        {
            if (entries == null) return;

            foreach (var entry in entries)
            {
                if (entry == null || string.IsNullOrEmpty(entry.key)) continue;

                _declaredCategories.Add(entry.key);

                if (!string.IsNullOrEmpty(entry.color_hex) &&
                    ColorUtility.TryParseHtmlString(entry.color_hex, out var parsedColor))
                {
                    _colorOverrides[entry.key] = parsedColor;
                }

                if (!string.IsNullOrEmpty(entry.icon_key))
                {
                    _iconOverrides[entry.key] = entry.icon_key;
                }
            }
        }

        // Resolve a DECLARED category's colour and icon; false for a category the wall does not declare
        public bool TryResolveConfigured(string category, out Color color, out string iconKey)
        {
            color = default;
            iconKey = null;

            if (string.IsNullOrWhiteSpace(category) || !_declaredCategories.Contains(category))
                return false;

            color = _colorOverrides.TryGetValue(category, out var overrideColor) ? overrideColor : HashColor(category);
            if (_iconOverrides.TryGetValue(category, out var overrideIcon))
                iconKey = overrideIcon;

            return true;
        }

        // Resolve any category's colour: the declared one, else the deterministic hash colour
        public Color ResolveColor(string category)
        {
            if (string.IsNullOrEmpty(category)) return DefaultColor;

            if (_colorOverrides.TryGetValue(category, out var overrideColor))
                return overrideColor;

            return HashColor(category);
        }

        // Resolve any category's icon key: the declared one, else a known icon, else "unknown"
        public string ResolveIconKey(string category)
        {
            if (string.IsNullOrEmpty(category)) return null;

            if (_iconOverrides.TryGetValue(category, out var overrideIcon))
                return overrideIcon;

            return KnownIcons.TryGetValue(category, out var key) ? key : "unknown";
        }

        // Fixed soft saturation and value so every generated colour reads "adult museum", never neon
        // (the Stage 2.3 HTML prototypes' manually-tuned range)
        private static Color HashColor(string category)
        {
            float hue = (StableHash(category) % 360) / 360f;
            return Color.HSVToRGB(hue, 0.38f, 0.55f);
        }

        // FNV-1a: deterministic across runs/platforms/.NET versions, unlike string.GetHashCode()
        public static int StableHash(string s)
        {
            unchecked
            {
                uint hash = 2166136261;
                foreach (char c in s)
                {
                    hash ^= c;
                    hash *= 16777619;
                }
                return (int)(hash & 0x7FFFFFFF);
            }
        }
    }
}
