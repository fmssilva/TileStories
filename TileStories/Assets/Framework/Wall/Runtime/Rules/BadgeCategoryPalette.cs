using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;

namespace TileStories.Wall
{
    // Resolves optional badge taxonomy keys into badge icon/tint settings: one wall's table (WallMarkerStyle.From).
    public sealed class BadgeCategoryPalette
    {
        public readonly struct BadgeDefinition
        {
            public readonly Color Color;
            public readonly string IconKey;

            public BadgeDefinition(Color color, string iconKey)
            {
                Color = color;
                IconKey = iconKey;
            }
        }

        private readonly Dictionary<string, BadgeDefinition> _definitions = new Dictionary<string, BadgeDefinition>();

        // Build the wall's table; null or empty = no badge categories
        public BadgeCategoryPalette(IEnumerable<BadgeCategoryEntry> entries)
        {
            if (entries == null)
                return;

            foreach (var entry in entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.key))
                    continue;

                Color color = new Color(0.70f, 0.70f, 0.70f, 1f);
                if (!string.IsNullOrWhiteSpace(entry.color_hex) &&
                    ColorUtility.TryParseHtmlString(entry.color_hex, out var parsed))
                {
                    color = parsed;
                }

                _definitions[entry.key] = new BadgeDefinition(color, entry.icon_key);
            }
        }

        // Resolve a badge category by key; false when the wall does not declare it
        public bool TryResolve(string key, out BadgeDefinition definition)
        {
            definition = default;
            if (string.IsNullOrWhiteSpace(key))
                return false;

            return _definitions.TryGetValue(key, out definition);
        }
    }
}
