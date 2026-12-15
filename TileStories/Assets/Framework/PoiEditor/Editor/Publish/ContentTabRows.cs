// 9.2 Content's two views: its lines and the readiness report
using System.Linq;
using TileStories.Wall;

namespace TileStories.Editor
{
    // 9 Publish > 9.2 Content (stores nothing; both rows read the wall's documents each draw):
    //   - Its lines: one line per home row whose check names 9.2 (PublishChecks.Lines): its state, its count, Go to its home node;
    //     the things it names under it (the first ItemsShown);
    //   - The readiness report: per section, its places, those with a card and those with a guide script (ContentReadinessRule).
    public static class ContentTabRows
    {
        public const string Group = "publish.content";
        // A line names at most this many things; the rest are counted
        public const int ItemsShown = 5;
        private const float ItemIndent = 18f;

        [EditorRow("publish.content.lines")]
        public static void DrawLines(EditorPartContext ctx, EditorIndex.Row row) => DrawLines(ctx, row, Group);

        // One Publish node's lines (9.2 here, 9.7 Before a build: BeforeABuildRows)
        public static void DrawLines(EditorPartContext ctx, EditorIndex.Row row, string group)
        {
            var lines = PublishChecks.Lines(EditorIndex.Shared, group, ctx.Documents, PublishChecks.All);
            if (lines.Count == 0) EditorRowDrawers.Passive(row, "No row carries a check for " + EditorIndex.Shared.NumberOf(group) + " yet");
            foreach (var line in lines)
            {
                if (POIEditorToolWindow.DrawLinkField(StateMark(line) + line.Name, Summary(line) + "   Go to " + line.NodeNumber + " " + line.NodeName + " >",
                        row.Help + " Its home: " + line.NodeNumber + " " + line.NodeName + "."))
                    ctx.SelectNode(line.NodeId);
                foreach (string item in line.Items.Take(ItemsShown)) POIEditorToolWindow.DrawReadOnlyField("", item, "", ItemIndent, hideLabel: true);
                if (line.Count > ItemsShown) POIEditorToolWindow.DrawReadOnlyField("", "and " + (line.Count - ItemsShown) + " more", "", ItemIndent, hideLabel: true);
            }
        }

        [EditorRow("publish.content.the-readiness-report")]
        public static void DrawReadiness(EditorPartContext ctx, EditorIndex.Row row)
        {
            var documents = ctx.Documents;
            if (documents?.Config == null) return;
            foreach (var s in ContentReadinessRule.Sections(documents.Config, documents.Items(WallRegistrations.Zones)))
                POIEditorToolWindow.DrawReadOnlyField(s.Name, s.Places + (s.Places == 1 ? " place" : " places") + " · " + s.WithCard + " with a card · "
                    + s.WithGuideScript + " with a guide script", row.Help);
        }

        // "[ok] ", "[!] " or "" (not checked yet) before a line's name
        public static string StateMark(PublishLine line) =>
            line.State == PublishLine.States.Ready ? "[ok] " : line.State == PublishLine.States.ToLookAt ? "[!] " : "";

        // A line's state in words: "Ready", "3 to look at (blocks the build)", "Checked later"
        public static string Summary(PublishLine line) =>
            line.State == PublishLine.States.NotChecked ? "Checked later"
            : line.State == PublishLine.States.Ready ? "Ready"
            : line.Count + " to look at" + (line.Severity == "blocks-build" ? " (blocks the build)" : "");
    }
}
