// App > 1.2.7 Effects and motion > Celebration (U-KIT-HELPERS-3).
// Snap in place and Game goal are the index's field rows (app/helpers.json celebrate, AppHelpersSettings); this part draws the Celebration page row and the
// play row: a form picked then played on the running wall (CelebrateDemo), its particles beside it against the phone budget.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using TileStories.DevTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class CelebrationRows
    {
        public const string Node = "app.design-system.motion", Part = "ap:celebrate", Prefix = "app.design-system.celebration.";
        public const string SnapRow = Prefix + "snap", GoalRow = Prefix + "goal", PageRow = Prefix + "page", PlayRow = Prefix + "play";
        public const string PlayWords = "\u25b6 Play";

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> PageOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["normal"] = ComponentGalleryHarness.Page.Celebrations,
            ["interior"] = ComponentGalleryHarness.Page.CelebrationsDark,
        };

        internal static System.Action<ComponentGalleryHarness.Page> OpenForTest;
        internal static System.Action<int> PlayForTest;
        private static string _wall = "", _form = CelebrateDemo.Forms[0].Name;

        [EditorRow(PageRow)]
        private static void DrawPage(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _wall, PageOf, OpenForTest);

        [EditorRow(PlayRow)]
        private static void DrawPlay(EditorPartContext ctx, EditorIndex.Row row)
        {
            string picked = EditorRowDrawers.Choice(row, _form, row.Options);
            if (picked != null) _form = picked;
            int at = Mathf.Max(0, CelebrateDemo.Of(_form));
            bool playing = WorldRows.PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? PlayWords + " " + CelebrateDemo.Forms[at].Name + " on the Game view (" + Cost(at) + ")" : WorldRows.PlayFirst, "");
            if (!playing || !go && picked == null) return;
            if (PlayForTest != null)
            {
                PlayForTest(at);
                return;
            }
            var session = Object.FindFirstObjectByType<WallSession>();
            if (session != null) CelebrateDemo.Play(session, at);
        }

        public static string Cost(int at)
        {
            var f = CelebrateDemo.Forms[at];
            int most = Mathf.Max(CelebrateRule.Particles(f.Kind, f.Form, false, f.Stars), CelebrateRule.Particles(f.Kind, f.Form, true, f.Stars));
            return most + " particles of " + CelebrateRule.ParticleBudget;
        }
    }
}
