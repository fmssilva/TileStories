using System.Linq;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Media
{
    // Media's registrations: its two document families and its metric events. The composition root calls each Register
    // (AppDocumentFamilies.Build, AppMetricEvents.Build);
    // CompositionRootGuardTests holds that. The records themselves (media/<id>.json) stay WallRegistrations.Media's family: the record's
    // schema is Media's (Runtime/Data), the family was born with it (U-DC16) and has one home.
    public static class MediaRegistrations
    {
        private const string Owner = "Media";

        // App > 1.2.12 Media kit: Apps/<Wall>/Data/app/media.json (the kit's values for every wall of the app)
        public static readonly WallDocumentFamily<AppMediaDocument> AppMedia =
            new WallDocumentFamily<AppMediaDocument>("app.media", "app/media.json", 1, Owner, WallDocumentScope.App);

        // Places > 3.1.8 The wall's media: Apps/<Wall>/Data/media-kit.json (the whole wall's set and what this wall changes)
        public static readonly WallDocumentFamily<MediaKitDocument> Kit =
            new WallDocumentFamily<MediaKitDocument>("media-kit", "media-kit.json", 1, Owner, WallDocumentScope.Wall);

        // Register Media's families
        public static void Register(WallDocumentFamilyRegistry families)
        {
            families.Add(AppMedia);
            families.Add(Kit);
        }

        // link (MD-410, 428): declared only; the blocks that open links emit (U-MD6+), Feedback keeps and shows (SU-06)
        public static void Register(MetricEventList events)
        {
            events.Register(EventListV1.Reference.Single(d => d.Feature == "link"));
        }
    }
}
