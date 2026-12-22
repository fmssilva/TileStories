// The app's one settings service: every domain asks here, never the store.
// AppShell composes it from every domain's keys (AppSettingsKeys); before that, Services' own keys alone.
namespace TileStories.Services
{
    public static class AppSettings
    {
        private static SettingsService _service;

        public static SettingsService Service => _service ??= ServicesOnly();

        public static void Use(SettingsService service)
        {
            _service?.Clear();
            _service = service;
        }

        public static SettingsService Over(SettingsRegistry registry, System.Func<bool> adaptive = null) =>
            new SettingsService(registry, () => DeviceStateStore.Current, adaptive);

        private static SettingsService ServicesOnly()
        {
            var keys = new SettingsRegistry();
            ServicesRegistrations.Register(keys);
            return Over(keys);
        }
    }
}
