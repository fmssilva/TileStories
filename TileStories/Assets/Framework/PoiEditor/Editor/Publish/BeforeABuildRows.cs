// 9.7 Before a build's lines
namespace TileStories.Editor
{
    // 9 Publish > 9.7 Before a build > Its lines (stores nothing): one line per home row whose check names 9.7 (PublishChecks.Lines),
    // drawn as 9.2's (ContentTabRows.DrawLines): its state, its count, Go to its home, the things it names. A "warn" line never blocks
    // the build (the mascot's missing poses, DC-198); a "blocks-build" line says so.
    public static class BeforeABuildRows
    {
        public const string Group = "publish.before-a-build";

        [EditorRow("publish.before-a-build.lines")]
        public static void DrawLines(EditorPartContext ctx, EditorIndex.Row row) => ContentTabRows.DrawLines(ctx, row, Group);
    }
}
