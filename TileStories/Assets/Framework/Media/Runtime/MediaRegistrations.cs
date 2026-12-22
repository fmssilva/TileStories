using System.Linq;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Media
{
    // Media's registrations: setting keys, two document families, metric events.
    // The composition root calls each Register (AppSettingsKeys, AppDocumentFamilies, AppMetricEvents); the records themselves
    // (media/<id>.json) stay WallRegistrations.Media's family.
    public static class MediaRegistrations
    {
        private const string Owner = "Media";

        public static readonly WallDocumentFamily<AppMediaDocument> AppMedia =
            new WallDocumentFamily<AppMediaDocument>("app.media", "app/media.json", 1, Owner, WallDocumentScope.App);

        public static readonly WallDocumentFamily<MediaKitDocument> Kit =
            new WallDocumentFamily<MediaKitDocument>("media-kit", "media-kit.json", 1, Owner, WallDocumentScope.Wall);

        public static void Register(SettingsRegistry keys) => MediaSettings.Register(keys);

        public static void Register(WallDocumentFamilyRegistry families)
        {
            families.Add(AppMedia);
            families.Add(Kit);
        }

        public static void Register(MetricEventList events)
        {
            events.Register(EventListV1.Reference.Single(d => d.Feature == "link"));
        }
    }
}
