// The visitor's save slices from every domain, and their store.
// AppShell is the composition root: the one place that names each domain's Register (CompositionRootGuardTests holds it).
// ComposeStore also composes the setting keys: their old names are the prefs file's migration steps.
using TileStories.Card;
using TileStories.Find;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    public static class AppSaveSlices
    {
        public static SaveSliceRegistry Build()
        {
            var slices = new SaveSliceRegistry();
            ServicesRegistrations.Register(slices);
            CardRegistrations.Register(slices);
            FindRegistrations.Register(slices);
            GuideRegistrations.Register(slices);
            AppShellRegistrations.Register(slices);
            return slices;
        }

        public static void ComposeStore()
        {
            var keys = AppSettingsKeys.Build();
            DeviceStateStore.Compose(new SliceFileStore(DeviceStateStore.Root, Build(), SettingsMigration.Steps(keys)));
            AppSettingsKeys.Compose(keys);
        }
    }
}
