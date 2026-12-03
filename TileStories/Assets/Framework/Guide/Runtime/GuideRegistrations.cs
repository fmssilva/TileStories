using TileStories.Services;

namespace TileStories.Guide
{
    // Guide's registrations: the guidance save slice (the visits and the first pages' memory).
    // AppSaveSlices.Build calls Register. The launch (AppShell) reads and writes the keys below through DeviceStateStore.Current;
    // New visitor clears the slice, so the next launch is a first run again. The tips' memory joins with the guide's own block.
    public static class GuideRegistrations
    {
        private const string Owner = "Guide";

        // The slice's keys, every one under the prefix the slice declares
        public const string Prefix = "ts.guidance.";
        public const string Visits = Prefix + "visits";
        public const string PagesVisit = Prefix + "pages.visit", PagesHow = Prefix + "pages.how", PagesSkipped = Prefix + "pages.skipped";

        // guidance: how many launches, and how the first pages ended (seen at which visit, Show me how it works, Skip)
        public static void Register(SaveSliceRegistry slices) =>
            slices.Register(new SaveSliceDecl("guidance", Owner, new[] { Prefix }, block: "M2b1", parts: new[] { "tips" }));
    }
}
