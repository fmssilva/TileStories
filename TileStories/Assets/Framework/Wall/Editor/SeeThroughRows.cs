// See through rows: 1.2.8 › See through and Full background, read only.
// See through's ▶ steps SeeThroughDemo on the running wall (the first value, the others, closed; live or on the flat wall, whichever the wall shows);
// Full background names what a full page stands on (the camera with the marks inert live, the picture blurred on the flat wall) and the blur's token (U-WC2-7). U-WC2-6b.
using System;
using System.Globalization;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class SeeThroughRows
    {
        public const string SeeRow = WorldRows.AppPrefix + "see-through", GroundRow = WorldRows.AppPrefix + "full-background";
        public const string StepWords = "▶ See through on the Game view", GroundWords = "Live: the camera, the marks inert · Flat wall: the picture, blurred";

        internal static Func<bool> StepForTest;

        public static string What() => "A picture or an animation with a spot (w:) on its place: the key, then the ruler from "
            + N(KitTheme.Number(ItemSeeThroughRule.FirstToken) * 100f) + " % (--ts-cmp-see-through); the piece drawn on its spot, the page cleared to the ruler and Done";

        [EditorRow(SeeRow)]
        private static void DrawSee(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = WorldRows.PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new UnityEditor.EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? StepWords + Now() : WorldRows.PlayFirst);
            if (go && playing)
            {
                if (StepForTest != null) StepForTest();
                else SeeThroughDemo.Next(UnityEngine.Object.FindFirstObjectByType<WallSession>());
            }
            using (new UnityEditor.EditorGUI.IndentLevelScope())
                POIEditorToolWindow.DrawReadOnlyField("What happens", What());
        }

        private static string Now() => SeeThroughDemo.Open == null ? "" : " (" + N(SeeThroughDemo.Open.Amount * 100f) + " %)";

        [EditorRow(GroundRow)]
        private static void DrawGround(EditorPartContext ctx, EditorIndex.Row row)
        {
            EditorRowDrawers.Passive(row, GroundWords);
            using (new UnityEditor.EditorGUI.IndentLevelScope())
                POIEditorToolWindow.DrawReadOnlyField("Blur · " + TsItemPage.GroundBlurToken, N(KitTheme.Number(TsItemPage.GroundBlurToken)) + " px (the flat wall's picture under a full page; the App tab's theme)");
        }

        private static string N(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
    }
}
