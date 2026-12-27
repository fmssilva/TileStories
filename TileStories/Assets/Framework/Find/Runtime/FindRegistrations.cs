// Find's registrations: its setting key, its save slice and its metric events.
// The composition root calls each Register (AppSettingsKeys, AppSaveSlices, AppMetricEvents).
using TileStories.Services;

namespace TileStories.Find
{
    public static class FindRegistrations
    {
        private const string Owner = "Find";

        public const string View = "find.view";

        public static void Register(SettingsRegistry keys) =>
            keys.Declare(new SettingKey(View, Owner, SettingArea.Visit, SettingKind.Choice, "", options: "list|map", editorRow: "app.screens.find", reader: "ViewModeControl (U-SET2)", inSettings: false));

        public static void Register(SaveSliceRegistry slices) =>
            slices.Register(new SaveSliceDecl("find", Owner, new[] { RecentSearchesManager.PREFS_KEY, ViewModeControl.LastViewPrefsKey }, block: "M10"));

        public static void Register(MetricEventList events) =>
            events.Register(new MetricEventDecl("search", new[] { "use" }, "M2a", "what = text | filter (never the words typed)", Owner));
    }
}
