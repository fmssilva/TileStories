using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // Wall's document families (the config's node files and its places folder, from WallDataFileMap) and its metric events.
    // WallConfigData keeps these families and gains none: a new document is a record family of its own domain. Their owner is
    // Wall while the config is one record; each moves to its domain when WallConfigData is split.
    public static class WallRegistrations
    {
        private const string Owner = "Wall";

        private static readonly Dictionary<string, int> Versions = new Dictionary<string, int>
        {
            ["wall"] = 3, ["markers"] = 4, ["card"] = 2, ["card-library"] = 2, ["terms"] = 2, ["words"] = 2, ["guide"] = 2,
            [WallDataFileMap.PlaceFamily] = 3,
        };

        public static int VersionOf(string family) => Versions.TryGetValue(family ?? "", out int version) ? version
            : throw new System.ArgumentException("'" + family + "' is no family of the wall's config: it has no version", nameof(family));

        public static readonly IReadOnlyList<WallDocumentFamily> ConfigFamilies = WallDataFileMap.NodeFiles
            .Select(file => WallDocumentFamily.ConfigNode(file.Family, file.Path, VersionOf(file.Family), Owner, WallDocumentScope.Wall))
            .Append(WallDocumentFamily.ConfigItems(WallDataFileMap.PlaceFamily, WallDataFileMap.PlacesFolder, VersionOf(WallDataFileMap.PlaceFamily), Owner,
                WallDocumentScope.Wall))
            .ToList();

        public static readonly WallDocumentFamily<WallLifeDocument> Life =
            new WallDocumentFamily<WallLifeDocument>("wall-life", "wall-life.json", 1, Owner, WallDocumentScope.Wall);

        public static readonly WallItemsFamily<ZoneData> Zones =
            new WallItemsFamily<ZoneData>("zone", "zones", 1, Owner, WallDocumentScope.Wall, zone => zone.id);

        public static readonly WallItemsFamily<MediaRecord> Media =
            new WallItemsFamily<MediaRecord>("media", "media", 1, Owner, WallDocumentScope.Wall, r => r.id);

        public static readonly WallDocumentFamily<WorldDocument> World =
            new WallDocumentFamily<WorldDocument>("world", "world.json", 1, Owner, WallDocumentScope.Wall);

        public static readonly WallDocumentFamily<AppWorldDocument> AppWorld =
            new WallDocumentFamily<AppWorldDocument>("app.world", "app/world.json", 1, Owner, WallDocumentScope.App);

        public static readonly WallDocumentFamily<OnTapSettings> OnTap =
            new WallDocumentFamily<OnTapSettings>("app.on-tap", "app/on-tap.json", 1, Owner, WallDocumentScope.App);

        public static void Register(WallDocumentFamilyRegistry families)
        {
            foreach (var family in ConfigFamilies) families.Add(family);
            families.Add(Life);
            families.Add(Zones);
            families.Add(Media);
            families.Add(World);
            families.Add(AppWorld);
            families.Add(OnTap);
        }

        public static void Register(MetricEventList events)
        {
            events.Register(new MetricEventDecl("place", new[] { "tap" }, "M2a", "what = the place's id", Owner));
            events.Register(new MetricEventDecl(WallArSession.MetricFeature, new[] { WallArSession.MetricEv }, "M3",
                "what = the session's state (localising, tracking, limited, lost, relocalising, background, flat); the first lock: ms", Owner));
        }

        public static void Register(UnpromptedRegistry things) =>
            things.Register(new UnpromptedDecl(MainHintId, UnpromptedClass.Notice, UnpromptedPace.State, 20,
                "Point your phone at the tiles (the wall out of view); the flat wall's mark", "app.screens.main-ar-screen", "MainHintView"));

        public const string MainHintId = "main.hint";

        public static void Register(OfflineFormRegistry forms) =>
            forms.Define(new OfflineForm("wall", "The wall, the markers, the cards and their pictures", Owner, new[] { "main", "explore", "card" }));

        public static WallDocumentFamily FamilyOf(string key) => ConfigFamilies.FirstOrDefault(f => f.Owns(key));
    }
}
