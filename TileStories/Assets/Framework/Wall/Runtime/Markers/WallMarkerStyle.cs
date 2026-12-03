using UnityEngine;
using TileStories.Data;

namespace TileStories.Wall
{
    // One wall's marker look tables as one instance: categories, badges, the condition ramp, the levels.
    // Built once from the wall's config (From) and carried on its MarkerVisualSettings, so two walls never
    // share a palette (the old per-wall statics did). Immutable: a config change builds a new one.
    public sealed class WallMarkerStyle
    {
        public readonly CategoryPalette Categories;
        public readonly BadgeCategoryPalette Badges;
        public readonly StatusRamp Status;
        public readonly MarkerHierarchyResolver Levels;

        // The framework look with nothing authored: hash colours, no badges, the stock ramp, no levels
        public static readonly WallMarkerStyle Default = new WallMarkerStyle();

        // Compose a style from its tables; a missing table is the framework default one
        public WallMarkerStyle(CategoryPalette categories = null, BadgeCategoryPalette badges = null,
            StatusRamp status = null, MarkerHierarchyResolver levels = null)
        {
            Categories = categories ?? new CategoryPalette(null);
            Badges = badges ?? new BadgeCategoryPalette(null);
            Status = status ?? new StatusRamp(null, MarkerOutlineMode.Uniform, Color.white);
            Levels = levels ?? new MarkerHierarchyResolver(null);
        }

        // Build the four tables from a wall's config; null = the framework default
        public static WallMarkerStyle From(WallConfigData config)
        {
            if (config == null) return Default;

            MarkerVisualsParser.TryParseOutlineMode(config.marker_outline_mode, out var mode);
            return new WallMarkerStyle(
                new CategoryPalette(config.category_styles),
                new BadgeCategoryPalette(config.badge_categories),
                new StatusRamp(config.outline_levels, mode, ParseUniformColor(config.outline_uniform_color_hex)),
                new MarkerHierarchyResolver(config.hierarchy_levels));
        }

        // Falls back to the framework's own gold when the hex is missing or malformed, mirroring the
        // schema default (WallConfigData.outline_uniform_color_hex) rather than a bare gray.
        private static Color ParseUniformColor(string hex)
        {
            if (!string.IsNullOrWhiteSpace(hex) && ColorUtility.TryParseHtmlString(hex, out var parsed))
                return parsed;
            ColorUtility.TryParseHtmlString("#E3BD72", out var fallback);
            return fallback;
        }
    }
}
