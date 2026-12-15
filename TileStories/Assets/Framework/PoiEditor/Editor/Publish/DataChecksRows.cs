// 9.6 Data checks' lines
namespace TileStories.Editor
{
    // 9 Publish > 9.6 Data checks > Its lines (stores nothing): one line per home row whose check names 9.6 (PublishChecks.Lines), drawn as
    // 9.2's (ContentTabRows.DrawLines): its state, its count, Go to its home, the things it names. A "warn" line never blocks the build
    // (a media's broken links, MD-443); a "blocks-build" line says so.
    public static class DataChecksRows
    {
        public const string Group = "publish.data-checks";

        [EditorRow("publish.data-checks.lines")]
        public static void DrawLines(EditorPartContext ctx, EditorIndex.Row row) => ContentTabRows.DrawLines(ctx, row, Group);
    }
}
