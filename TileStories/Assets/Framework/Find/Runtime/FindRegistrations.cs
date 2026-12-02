using TileStories.Services;

namespace TileStories.Find
{
    // Find's registrations: its save slice and its metric events.
    // The composition root calls each Register (AppSaveSlices.Build, AppMetricEvents.Build); CompositionRootGuardTests holds that.
    public static class FindRegistrations
    {
        private const string Owner = "Find";

        // find: the recent searches and the last result view, cleared by New visitor (a participant never sees the last one's searches)
        public static void Register(SaveSliceRegistry slices) =>
            slices.Register(new SaveSliceDecl("find", Owner, new[] { RecentSearchesManager.PREFS_KEY, ViewModeControl.LastViewPrefsKey }, block: "M10"));

        // search use (SearchUIHost)
        public static void Register(MetricEventList events) =>
            events.Register(new MetricEventDecl("search", new[] { "use" }, "M2a", "what = text | filter (never the words typed)", Owner));
    }
}
