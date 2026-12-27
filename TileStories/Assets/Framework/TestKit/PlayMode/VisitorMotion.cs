// The visitor's motion choice in a scene test, set as Settings does.
// Restore gives the phone's own choice back; no-op when nothing was picked.
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Tests
{
    public static class VisitorMotion
    {
        private static bool _picked;

        public static void Pick(string pick)
        {
            _picked = true;
            AppProfileHost.Service?.Set(ProfileService.Motion, pick, ProfileService.SettingsSource);
        }

        public static void Reduced() => Pick(ServicesSettings.MotionReduced);

        public static void Calm() => Pick(ServicesSettings.MotionCalm);

        public static void Full() => Pick(ServicesSettings.MotionFull);

        public static void Restore()
        {
            if (!_picked) return;
            _picked = false;
            AppProfileHost.Service?.Set(ProfileService.Motion, ServicesSettings.MotionPhone, ProfileService.SettingsSource);
        }
    }
}
