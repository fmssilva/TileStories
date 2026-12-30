using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // Wall's registrations: its document families, setting keys and metric events.
    // WallConfigData keeps these families and gains none: a new document is a record family of its own domain. Their owner is
    // Wall while the config is one record; each moves to its domain when WallConfigData is split.
    public static class WallRegistrations
    {
        private const string Owner = "Wall";

        private static readonly Dictionary<string, int> Versions = new Dictionary<string, int>
        {
            ["wall"] = 3, ["markers"] = 4, ["card"] = 3, ["card-library"] = 2, ["terms"] = 2, ["words"] = 2, ["guide"] = 2,
            [WallDataFileMap.PlaceFamily] = 3,
        };

        public const string Labels = "wall.labels", Pointers = "wall.pointers", TileLife = "wall.life", Minimap = "wall.minimap", Photo = "wall.photo",
            Hints = "wall.hints";

        public static void Register(SettingsRegistry keys)
        {
            const SettingScope both = SettingScope.Visitor | SettingScope.Wall;
            keys.Declare(new SettingKey(Labels, Owner, SettingArea.Wall, SettingKind.Bool, "on", scope: both, editorRow: "app.screens.settings-and-you", reader: "the wall's labels (later)"));
            keys.Declare(new SettingKey(Pointers, Owner, SettingArea.Wall, SettingKind.Bool, "on", scope: both, editorRow: "app.screens.settings-and-you", reader: "WorldPiece (placing edge), EdgeGuide (later)"));
            keys.Declare(new SettingKey(TileLife, Owner, SettingArea.Wall, SettingKind.Bool, "on", scope: both, editorRow: "app.screens.settings-and-you", reader: "Wall Life (later)"));
            keys.Declare(new SettingKey(Minimap, Owner, SettingArea.Wall, SettingKind.Choice, "auto", options: "auto|always|off", scope: both, editorRow: "app.screens.settings-and-you", reader: "WallPlanFlow (the wall plan when pointing away)"));
            keys.Declare(new SettingKey(Photo, Owner, SettingArea.Wall, SettingKind.Bool, "off", editorRow: "app.screens.settings-and-you", reader: "the wall in AR (later)"));
            keys.Declare(new SettingKey(Hints, Owner, SettingArea.Wall, SettingKind.Bool, "on", scope: both, editorRow: "app.design-system.in-the-world", reader: "WorldPiece (outline, arrow), StandingFlow (person chevron, pill)"));
        }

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

        public static void Register(UnpromptedRegistry things)
        {
            things.Register(new UnpromptedDecl(MainHintId, UnpromptedClass.Notice, UnpromptedPace.State, 20,
                "Point your phone at the tiles (the wall out of view); the flat wall's mark", "app.screens.main-ar-screen", "MainHintView"));
            things.Register(new UnpromptedDecl(StandId, UnpromptedClass.Tip, UnpromptedPace.State, 10,
                "Where to stand: Step back, Come closer, a step aside (the piece in hand)", "app.design-system.in-the-world", "StandingPillView", holdsWhileDrawn: true));
            things.Register(new UnpromptedDecl(TooCloseId, UnpromptedClass.Safety, UnpromptedPace.State, 10,
                "Too close to the wall: a step back (whatever the settings)", "places.the-wall.standing", "StandingPillView"));
        }

        public const string MainHintId = "main.hint", StandId = "wall.stand", TooCloseId = "wall.too_close";

        public static void Register(OfflineFormRegistry forms) =>
            forms.Define(new OfflineForm("wall", "The wall, the markers, the cards and their pictures", Owner, new[] { "main", "explore", "card" }));

        public static WallDocumentFamily FamilyOf(string key) => ConfigFamilies.FirstOrDefault(f => f.Owns(key));
    }
}
