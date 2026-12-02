using System.Linq;
using UnityEditor;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor
{
    // The study's read-only Editor rows (App > 1.7 Feedback, 1.3.3 > Help and about), each showing its composed registry.
    //   - The event list v1: every registered feature and its events (AppMetricEvents.Build).
    //   - The event's fields: the one schema, in order (MetricsEventRule.Fields).
    //   - The session's file: its name and its folder on the device.
    //   - What the app remembers: one line per registered save slice, its owner and what New visitor does (AppSaveSlices.Build).
    public static class StudyRows
    {
        [EditorRow("app.feedback.event-list")]
        private static void DrawEventList(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, EventListLine());

        // "session start / end; app consent / error; ..."
        public static string EventListLine() =>
            string.Join("; ", AppMetricEvents.Build().All.Select(f => f.Feature + " " + string.Join(" / ", f.Evs)));

        [EditorRow("app.feedback.the-event-s-fields")]
        private static void DrawEventFields(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, EventFieldsLine());

        public static string EventFieldsLine() => string.Join(" . ", MetricsEventRule.Fields);

        [EditorRow("app.feedback.session-file")]
        private static void DrawSessionFile(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, SessionFileLine());

        // "tilestories-session-<id>.jsonl in <the device's folder>/sessions/"
        public static string SessionFileLine() =>
            SessionLineRule.FileName("<id>") + " in <the device's folder>/" + SessionFileSink.FolderName + "/";

        [EditorRow("app.screens.settings-and-you.what-the-app-remembers")]
        private static void DrawRemembers(EditorPartContext ctx, EditorIndex.Row row)
        {
            var lines = RemembersLines();
            EditorRowDrawers.Passive(row, lines.Length + " slices");
            using (new EditorGUI.IndentLevelScope())
                foreach (var (slice, what) in lines)
                    EditorGUILayout.LabelField(slice, what, EditorStyles.wordWrappedMiniLabel);
        }

        // One line per registered slice: its owner, then what New visitor does to it
        public static (string Slice, string What)[] RemembersLines() =>
            AppSaveSlices.Build().All
                .Select(s => (s.Id, s.Owner + " . " + (s.Forget == ForgetKind.Keep ? "kept by New visitor" : "cleared by New visitor")))
                .ToArray();
    }
}
