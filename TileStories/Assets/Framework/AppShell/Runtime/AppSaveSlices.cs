using TileStories.Card;
using TileStories.Find;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The visitor's save slices, composed from every domain's registrations (as AppDocumentFamilies.Build).
    // AppShell is the composition root: the one place that names each domain's Register. The boot, the Editor's load and the tests
    // call Build; a domain with visitor state adds its line here (CompositionRootGuardTests fails on a slice nobody composes).
    public static class AppSaveSlices
    {
        // Every domain's slices, Services' first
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

        // Hand the device its store: the slice files under the device's folder (the boot; the Editor at load)
        public static void ComposeStore() => DeviceStateStore.Compose(new SliceFileStore(DeviceStateStore.Root, Build()));
    }
}
