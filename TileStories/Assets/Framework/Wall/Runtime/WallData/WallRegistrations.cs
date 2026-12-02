using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Wall
{
    // Wall's document families (the config's node files and its places folder, from WallDataFileMap) and its metric events.
    // WallConfigData keeps these families and gains none: a new document is a record family of its own domain. Their owner is
    // Wall while the config is one record; each moves to its domain when WallConfigData is split.
    public static class WallRegistrations
    {
        // The version every family of the wall's config is written at
        public const int ConfigVersion = 1;
        private const string Owner = "Wall";

        // The config's families, in the map's order, then the places
        public static readonly IReadOnlyList<WallDocumentFamily> ConfigFamilies = WallDataFileMap.NodeFiles
            .Select(file => WallDocumentFamily.ConfigNode(file.Family, file.Path, ConfigVersion, Owner,
                file.Path == WallDataFileMap.AppDesignFile ? WallDocumentScope.App : WallDocumentScope.Wall))
            .Append(WallDocumentFamily.ConfigItems(WallDataFileMap.PlaceFamily, WallDataFileMap.PlacesFolder, ConfigVersion, Owner, WallDocumentScope.Wall))
            .ToList();

        // Register Wall's families
        public static void Register(WallDocumentFamilyRegistry families)
        {
            foreach (var family in ConfigFamilies) families.Add(family);
        }

        // place tap: the visitor tapped a place's marker (MarkerSelectable)
        public static void Register(MetricEventList events) =>
            events.Register(new MetricEventDecl("place", new[] { "tap" }, "M2a", "what = the place's id", Owner));

        // The config family that owns a document key, or null (a record family's file, or no family's)
        public static WallDocumentFamily FamilyOf(string key) => ConfigFamilies.FirstOrDefault(f => f.Owns(key));
    }
}
