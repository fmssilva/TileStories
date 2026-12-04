// DefaultCategoryStyles.cs
//
// Returns the six heritage category defaults the POI Editor seeds into a
// wall's config when it has no category_styles yet. Editor-only data — runtime
// reads whatever config.json provides, never these defaults.
//
// Extracted from the duplicated seeding in LoadConfig (ConfigFileIO.cs) and
// DrawMarkerGlobalSection (GlobalScene.cs) so the defaults live in one place
// and are directly unit-testable. Follows the sibling-factory convention
// documented in _5.3_Defaults.md: future badge/outline defaults will be
// separate sibling files (DefaultBadgeCategories.cs, DefaultOutlineLevels.cs),
// not a generic abstraction, since each table uses a different entry type.

using System.Collections.Generic;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class DefaultCategoryStyles
    {
        // The six heritage building categories: key (what POIs store), label (what visitors read), icon key, colour.
        // icon_key values match entries registered in IconLibrary.asset so the
        // editor table previews resolve to real sprites.
        public static List<CategoryStyleEntry> Create()
        {
            return new List<CategoryStyleEntry>
            {
                new CategoryStyleEntry
                {
                    key = "royal_government",
                    label = PlaceText.Words("Royal Government"),
                    icon_key = "IconRoyal&Government",
                    color_hex = "#D97706",
                    details = "Royal & Government"
                },
                new CategoryStyleEntry
                {
                    key = "religious",
                    label = PlaceText.Words("Religious"),
                    icon_key = "IconReligious",
                    color_hex = "#7C3AED",
                    details = "Sacred Architecture"
                },
                new CategoryStyleEntry
                {
                    key = "military",
                    label = PlaceText.Words("Military"),
                    icon_key = "IconMilitary",
                    color_hex = "#DC2626",
                    details = "Defense & Fortifications"
                },
                new CategoryStyleEntry
                {
                    key = "residential",
                    label = PlaceText.Words("Residential"),
                    icon_key = "IconNobel&PrivateResidence",
                    color_hex = "#DB2777",
                    details = "Noble & Private Housing"
                },
                new CategoryStyleEntry
                {
                    key = "economic",
                    label = PlaceText.Words("Economic"),
                    icon_key = "IconIndustry&Trade",
                    color_hex = "#059669",
                    details = "Trade, Industry & Harbor"
                },
                new CategoryStyleEntry
                {
                    key = "infrastructure",
                    label = PlaceText.Words("Infrastructure"),
                    icon_key = "IconInfrastructures",
                    color_hex = "#0284C7",
                    details = "Public Utilities & Works"
                },
            };
        }
    }
}
