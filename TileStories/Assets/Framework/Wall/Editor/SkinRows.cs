// Skin row: 1.2.8 › Skin, every world look token, read only.
// One line a token (frame, ghost, shadow, move arrows, chevron at the edge, the squeezed panel, See through, flight trail, the figure's light) with today's value, the App tab's theme
// (change them in the theme, never here); each line's ▶ stages its part on the running wall (SkinDemo.Show, framed again a tick later once the page's rows are laid out, SkinDemo.Reframe; Play first). The full page's blur sits under Full background. U-WC2-7.
using System;
using System.Globalization;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class SkinRows
    {
        public const string SkinRow = WorldRows.AppPrefix + "skin";
        public const string ShowWords = "▶ Show";

        internal static Func<SkinDemo.Part, bool> ShowForTest;

        public static string Value(string token) => KitTheme.Number(token).ToString("0.##", CultureInfo.InvariantCulture);

        [EditorRow(SkinRow)]
        private static void Draw(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = WorldRows.PlayingForTest?.Invoke() ?? Application.isPlaying;
            EditorRowDrawers.Passive(row, playing ? "Each token's ▶ stages its part on the Game view" : WorldRows.PlayFirst);
            using (new UnityEditor.EditorGUI.IndentLevelScope())
                foreach (var (part, name, tokens) in SkinDemo.Parts)
                    foreach (string token in tokens)
                    {
                        bool go;
                        using (new UnityEditor.EditorGUI.DisabledScope(!playing))
                            go = POIEditorToolWindow.DrawLinkField(name + " · " + token, Value(token) + "   " + ShowWords, row.Help);
                        if (!go || !playing) continue;
                        if (ShowForTest != null) ShowForTest(part);
                        else
                        {
                            var session = UnityEngine.Object.FindFirstObjectByType<WallSession>();
                            SkinDemo.Show(session, part);
                            if (SkinDemo.Paged(part)) UnityEditor.EditorApplication.delayCall += () => SkinDemo.Reframe(session, part);
                        }
                    }
        }
    }
}
