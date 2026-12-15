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

        // The version each family of the wall's config is written at (its files' "version"; a bump comes with its step in
        // WallDataMigrator)
        private static readonly Dictionary<string, int> Versions = new Dictionary<string, int>
        {
            ["wall"] = 3, ["markers"] = 4, ["card"] = 2, ["card-library"] = 2, ["terms"] = 2, ["words"] = 2, ["guide"] = 2,
            [WallDataFileMap.PlaceFamily] = 3,
        };

        // A config family's version; throws naming a family the table does not hold
        public static int VersionOf(string family) => Versions.TryGetValue(family ?? "", out int version) ? version
            : throw new System.ArgumentException("'" + family + "' is no family of the wall's config: it has no version", nameof(family));

        // The config's families, in the map's order, then the places
        public static readonly IReadOnlyList<WallDocumentFamily> ConfigFamilies = WallDataFileMap.NodeFiles
            .Select(file => WallDocumentFamily.ConfigNode(file.Family, file.Path, VersionOf(file.Family), Owner, WallDocumentScope.Wall))
            .Append(WallDocumentFamily.ConfigItems(WallDataFileMap.PlaceFamily, WallDataFileMap.PlacesFolder, VersionOf(WallDataFileMap.PlaceFamily), Owner,
                WallDocumentScope.Wall))
            .ToList();

        // Wall Life: Apps/<Wall>/Data/wall-life.json (the wall's looks over the seed, its own uses, its budget; EffectDirector reads it)
        public static readonly WallDocumentFamily<WallLifeDocument> Life =
            new WallDocumentFamily<WallLifeDocument>("wall-life", "wall-life.json", 1, Owner, WallDocumentScope.Wall);

        // The zones: Apps/<Wall>/Data/zones/<id>.json, one ZoneData each (a section or a find; Editor node 3.2). Their sections are
        // derived (WallSectionRule.Sections), never stored
        public static readonly WallItemsFamily<ZoneData> Zones =
            new WallItemsFamily<ZoneData>("zone", "zones", 1, Owner, WallDocumentScope.Wall, zone => zone.id);

        // The media records: Apps/<Wall>/Data/media/<id>.json, one MediaRecord each. The schema owner is the Media domain: the record and
        // its parts live in Media/Runtime/Data (TileStories.Data); Media's own families (app.media, media-kit) are MediaRegistrations'.
        // A missing folder = no records
        public static readonly WallItemsFamily<MediaRecord> Media =
            new WallItemsFamily<MediaRecord>("media", "media", 1, Owner, WallDocumentScope.Wall, r => r.id);

        // The world container's override for this wall: Apps/<Wall>/Data/world.json (Marker Config > 2.5 In the world; WP-60, WP-67). A
        // missing file = nothing changed: the App tab's (WorldClassResolver)
        public static readonly WallDocumentFamily<WorldDocument> World =
            new WallDocumentFamily<WorldDocument>("world", "world.json", 1, Owner, WallDocumentScope.Wall);

        // The world container's definition for the app: Apps/<App>/Data/app/world.json (App > 1.2.11 In the world; WP-67). A missing
        // file = every field empty = the framework's (WorldClasses)
        public static readonly WallDocumentFamily<AppWorldDocument> AppWorld =
            new WallDocumentFamily<AppWorldDocument>("app.world", "app/world.json", 1, Owner, WallDocumentScope.App);

        // On tap's app settings: Apps/<Wall>/Data/app/on-tap.json (OnTapSettings: its item lists, its In the world cell, the composer).
        // A missing file = the framework's defaults
        public static readonly WallDocumentFamily<OnTapSettings> OnTap =
            new WallDocumentFamily<OnTapSettings>("app.on-tap", "app/on-tap.json", 1, Owner, WallDocumentScope.App);

        // Register Wall's families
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

        // place tap: the visitor tapped a place's marker (MarkerSelectable); ar state: the AR session's state changed (WallArSession: what =
        // the state, the first lock's line ms = the time to it; "flat" for the flat wall)
        public static void Register(MetricEventList events)
        {
            events.Register(new MetricEventDecl("place", new[] { "tap" }, "M2a", "what = the place's id", Owner));
            events.Register(new MetricEventDecl(WallArSession.MetricFeature, new[] { WallArSession.MetricEv }, "M3",
                "what = the session's state (localising, tracking, limited, lost, relocalising, background, flat); the first lock: ms", Owner));
        }

        // What Wall shows unasked (App > 1.5 > What plays at once > Unprompted things): the main AR screen's hint (record main.hint,
        // the Lab's screen/main.js; drawn by AppShell's ArPopHost out of the AR button)
        public static void Register(UnpromptedRegistry things) =>
            things.Register(new UnpromptedDecl(MainHintId, UnpromptedClass.Notice, UnpromptedPace.State, 20,
                "Point your phone at the tiles (the wall out of view); the flat wall's mark", "app.screens.main-ar-screen", "MainHintView"));

        // The main AR screen's hint's record id
        public const string MainHintId = "main.hint";

        // The wall without a network: on the phone, it works the same (App > 1.5 > Without a network; the Lab's offlineFormDef record)
        public static void Register(OfflineFormRegistry forms) =>
            forms.Define(new OfflineForm("wall", "The wall, the markers, the cards and their pictures", Owner, new[] { "main", "explore", "card" }));

        // The config family that owns a document key, or null (a record family's file, or no family's)
        public static WallDocumentFamily FamilyOf(string key) => ConfigFamilies.FirstOrDefault(f => f.Owns(key));
    }
}
