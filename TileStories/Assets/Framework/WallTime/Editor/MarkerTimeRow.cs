using TileStories.Data;

namespace TileStories.Editor
{
    // 2.4 Markers > Through time: the wall's one mode for its markers through time.
    // markers.json time_markers (TimeMarkersSettings), read by PlacePresenceRule: Before it was built, Once it is gone, Its year by the name.
    public static class MarkerTimeRow
    {
        public static readonly string[] BeforeKeys = { TimeMarkerModes.Hide, TimeMarkerModes.Ghost, TimeMarkerModes.Always };
        public static readonly string[] BeforeWords = { "Hide", "Ghost", "Always shown" };
        public static readonly string[] AfterKeys = { TimeMarkerModes.Hollow, TimeMarkerModes.Faded };
        public static readonly string[] AfterWords = { "Hollow", "Faded" };
        public static readonly string[] TagKeys = { TimeMarkerModes.Short, TimeMarkerModes.Full, TimeMarkerModes.OnFocus };
        public static readonly string[] TagWords = { "Short \"-1755\"", "Full \"until 1755\"", "On focus" };

        [EditorRow("global.markers.through-time")]
        public static void Draw(EditorPartContext ctx, EditorIndex.Row row)
        {
            var config = ctx.Documents?.Config;
            if (config == null) return;
            var mode = config.time_markers ??= new TimeMarkersSettings();
            mode.mode = POIEditorToolWindow.DrawReferencePopupField("Before it was built", mode.mode, BeforeKeys, BeforeWords, false,
                "While the wall's time is before a place's Built year: its marker hides, shows as a ghost, or always shows.");
            mode.after = POIEditorToolWindow.DrawReferencePopupField("Once it is gone", mode.after, AfterKeys, AfterWords, false,
                "After its Lost year: its marker shows hollow (an outline) or faded.");
            mode.tag = POIEditorToolWindow.DrawReferencePopupField("Its year by the name", mode.tag, TagKeys, TagWords, false,
                "A lost place's year beside its name: short, in full, or only when the marker is focused.");
        }
    }
}
