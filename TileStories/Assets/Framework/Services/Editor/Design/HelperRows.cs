// App > 1.2.5 Level 4: Components > Helpers (U-KIT-HELPERS-1, -2).
// Run length, Edge light and the figure's Size are the index's field rows (app/helpers.json, AppHelpersSettings); this part draws the Helpers page row
// and the 3D helpers' ▶ rows, each a next step on the running wall (HelpersWorldDemo, WorldStatesDemo.Handling): pointer, figure, move arrows; Wall highlight is read only.
using System.Collections.Generic;
using UnityEngine;
using TileStories.DevTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class HelperRows
    {
        public const string Node = "app.design-system.ui-components", Part = "ap:helpers", Prefix = "app.design-system.helpers.";
        public const string RunLengthRow = Prefix + "run-length", EdgeLightRow = Prefix + "edge-light", PageRow = Prefix + "helpers-page",
            PointerRow = Prefix + "pointer-arrow", FigureRow = Prefix + "visitor-figure", FigureSizeRow = Prefix + "figure-size", MoveRow = Prefix + "move-arrows",
            WallHighlightRow = Prefix + "wall-highlight";
        public const string PointerWords = "▶ The eight directions on the wall", FigureWords = "▶ Next way on the Game view", MoveWords = "▶ Next view on the Game view";

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> PageOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["normal"] = ComponentGalleryHarness.Page.Helpers,
            ["interior"] = ComponentGalleryHarness.Page.HelpersDark,
        };

        public static readonly DemoView[] MoveViews = { DemoView.Front, DemoView.Left45 };

        internal static System.Action<ComponentGalleryHarness.Page> OpenForTest;
        internal static System.Action<string, int> StepForTest;
        private static string _wall = "";
        private static int _figure, _move;

        public static int FigureSteps => HelpersWorldDemo.Walks.Length + 1;

        [EditorRow(WallHighlightRow)]
        private static void DrawWallHighlight(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, WallHighlightLine());

        public static string WallHighlightLine() =>
            "the show frame on the wall, one line mesh: corners as on screen, " + ShowFrameRule.WallStroke + " pt gold + " + ShowFrameRule.WallUnder
            + " pt dark line over a " + ShowFrameRule.WallGlowWidth + " pt gold glow at " + ShowFrameRule.Glow + "; no forms, nothing dimmed";

        [EditorRow(PageRow)]
        private static void DrawPage(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _wall, PageOf, OpenForTest);

        [EditorRow(PointerRow)]
        private static void DrawPointer(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (Pressed(row, PointerWords)) Step(PointerRow, 0, s => HelpersWorldDemo.Pointers(s));
        }

        [EditorRow(FigureRow)]
        private static void DrawFigure(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!Pressed(row, FigureWords + " (" + FigureStep(_figure) + ")")) return;
            int at = _figure;
            _figure = (_figure + 1) % FigureSteps;
            Step(FigureRow, at, s =>
            {
                if (at < HelpersWorldDemo.Walks.Length) HelpersWorldDemo.Figure(s, HelpersWorldDemo.Walks[at].Way);
                else HelpersWorldDemo.Figure(s, Vector2.zero, 0f);
            });
        }

        public static string FigureStep(int at) => at < HelpersWorldDemo.Walks.Length ? HelpersWorldDemo.Walks[at].Name : "arrival";

        [EditorRow(MoveRow)]
        private static void DrawMove(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!Pressed(row, MoveWords + " (" + MoveViews[_move % MoveViews.Length] + ")")) return;
            int at = _move % MoveViews.Length;
            _move++;
            Step(MoveRow, at, s =>
            {
                HelpersWorldDemo.Clear();
                WorldStatesDemo.Handling(s, MoveViews[at], arrows: true);
            });
        }

        private static bool Pressed(EditorIndex.Row row, string words)
        {
            bool playing = WorldRows.PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new UnityEditor.EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? words : WorldRows.PlayFirst);
            return go && playing;
        }

        private static void Step(string row, int at, System.Action<WallSession> show)
        {
            if (StepForTest != null)
            {
                StepForTest(row, at);
                return;
            }
            var session = Object.FindFirstObjectByType<WallSession>();
            if (session != null) show(session);
        }
    }
}
