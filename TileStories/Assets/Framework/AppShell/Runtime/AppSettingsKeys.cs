// The visitor's setting keys, composed from every domain's registrations (as AppSaveSlices.Build).
// AppShell names each domain's Register(SettingsRegistry); Compose hands the app its one SettingsService (AppSettings).
using TileStories.Find;
using TileStories.Guide;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    public static class AppSettingsKeys
    {
        public static SettingsRegistry Build()
        {
            var keys = new SettingsRegistry();
            ServicesRegistrations.Register(keys);
            GuideRegistrations.Register(keys);
            WallRegistrations.Register(keys);
            MediaRegistrations.Register(keys);
            FindRegistrations.Register(keys);
            return keys;
        }

        public static void Compose() => Compose(Build());

        public static void Compose(SettingsRegistry keys)
        {
            AppSettings.Use(AppSettings.Over(keys, () => AppMetrics.Session == null || AppMetrics.Session.Adaptation));
            if (AppProfile.Service != null) AppProfileHost.Compose();
        }
    }
}
