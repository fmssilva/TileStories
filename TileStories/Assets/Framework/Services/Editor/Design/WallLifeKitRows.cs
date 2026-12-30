// App > 1.2.7 Effects and motion > Wall life kit (U-LIFE-KIT-1).
// Each token row edits one --ts-mat-life-* value in the theme's shared set (one value in the four looks; SurfaceRows.Saved regenerates the stylesheet);
// Motion picks Full, Calm or Reduced for the stage, Play an effect plays a fixture use on the running wall (WallLifeKitDemo) with its cost, Option sheet prints the groups' options;
// Close stage stops the effect and gives the wall back as it was (the fixture's shapes, the visitor's motion, the camera, the places at rest); the Editor stays on its row and scroll.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class WallLifeKitRows
    {
        public const string Node = "app.design-system.motion", Part = "ap:wall-life-kit", Prefix = "app.design-system.wall-life.";
        public const string MotionRow = Prefix + "motion", PlayRow = Prefix + "play", OptionsRow = Prefix + "options", CloseRow = Prefix + "close";
        public const string PlayWords = "\u25b6 Play", OptionsWords = "\u25b6 Print the option sheet", CloseWords = "\u25a0 Stop and close the stage";
        public const string OptionsFolder = "TestEvidence/rounds/U-LIFE-KIT-1/options";

        internal static ThemeAsset AssetForTest;
        internal static System.Action<string> PlayForTest, MotionForTest;
        internal static System.Action OptionsForTest, CloseForTest;
        private static string _use = "";
        private static readonly Dictionary<string, string> Last = new Dictionary<string, string>();

        private static ThemeAsset Asset => AssetForTest != null ? AssetForTest : ThemeController.Load(ThemeController.DefaultThemeKey);

        public static string TokenOf(string rowId) => LifeLook.Prefix + rowId.Substring(rowId.LastIndexOf('.') + 1);

        [EditorRow(Prefix + "light.light")]
        [EditorRow(Prefix + "light.light-peak")]
        [EditorRow(Prefix + "light.halo-cm")]
        [EditorRow(Prefix + "light.pool-cm")]
        [EditorRow(Prefix + "light.sweep-s")]
        [EditorRow(Prefix + "light.lamp-step-s")]
        [EditorRow(Prefix + "colour.colour")]
        [EditorRow(Prefix + "colour.fill")]
        [EditorRow(Prefix + "colour.paint-light")]
        [EditorRow(Prefix + "colour.ground")]
        [EditorRow(Prefix + "colour.paint")]
        [EditorRow(Prefix + "colour.water")]
        [EditorRow(Prefix + "colour.leaf")]
        [EditorRow(Prefix + "colour.sky")]
        [EditorRow(Prefix + "colour.ink")]
        [EditorRow(Prefix + "colour.edge-cm")]
        [EditorRow(Prefix + "colour.edge-light")]
        [EditorRow(Prefix + "colour.edge-grain")]
        [EditorRow(Prefix + "colour.reveal-s")]
        [EditorRow(Prefix + "relief.lift-cm")]
        [EditorRow(Prefix + "relief.shadow")]
        [EditorRow(Prefix + "relief.shadow-cm")]
        [EditorRow(Prefix + "relief.rim")]
        [EditorRow(Prefix + "rhythm.enter-s")]
        [EditorRow(Prefix + "rhythm.settle")]
        [EditorRow(Prefix + "rhythm.breath-s")]
        [EditorRow(Prefix + "rhythm.breath")]
        [EditorRow(Prefix + "rhythm.gust-s")]
        [EditorRow(Prefix + "rhythm.sway-cm")]
        [EditorRow(Prefix + "rhythm.flow-s")]
        [EditorRow(Prefix + "rhythm.flow-cm")]
        [EditorRow(Prefix + "particles.dust")]
        [EditorRow(Prefix + "particles.dust-count")]
        [EditorRow(Prefix + "particles.dust-cm")]
        [EditorRow(Prefix + "particles.leaf-count")]
        [EditorRow(Prefix + "particles.shard-count")]
        [EditorRow(Prefix + "particles.shard-cm")]
        [EditorRow(Prefix + "particles.leaf-cm")]
        [EditorRow(Prefix + "particles.drift-cm")]
        [EditorRow(Prefix + "strength.dusk-shade")]
        [EditorRow(Prefix + "strength.dusk-warm")]
        [EditorRow(Prefix + "strength.dusk-dark")]
        [EditorRow(Prefix + "strength.dusk-mid")]
        [EditorRow(Prefix + "strength.dusk-tint")]
        [EditorRow(Prefix + "strength.crack")]
        [EditorRow(Prefix + "strength.quake-cm")]
        [EditorRow(Prefix + "strength.quake-hz")]
        [EditorRow(Prefix + "strength.crack-s")]
        [EditorRow(Prefix + "strength.joint-cm")]
        [EditorRow(Prefix + "strength.crack-cm")]
        [EditorRow(Prefix + "strength.chip-cm")]
        [EditorRow(Prefix + "strength.crack-share")]
        private static void DrawToken(EditorPartContext ctx, EditorIndex.Row row)
        {
            var asset = Asset;
            string token = TokenOf(row.Id);
            var shared = asset != null ? asset.Shared : null;
            int c = shared != null ? shared.colours.FindIndex(t => t.name == token) : -1, n = shared != null ? shared.numbers.FindIndex(t => t.name == token) : -1;
            if (c < 0 && n < 0)
            {
                EditorRowDrawers.Passive(row, "not in the theme's shared set");
                return;
            }
            if (c >= 0)
            {
                var picked = EditorRowDrawers.Colour(row, shared.colours[c].value);
                if (picked == null) return;
                Undo.RecordObject(asset, "Wall life kit: " + row.Name);
                var t = shared.colours[c];
                t.value = picked.Value;
                shared.colours[c] = t;
            }
            else
            {
                bool whole = row.Range != null && row.Range.Step >= 1;
                var picked = EditorRowDrawers.Number(row, shared.numbers[n].value, whole);
                if (picked == null) return;
                Undo.RecordObject(asset, "Wall life kit: " + row.Name);
                var t = shared.numbers[n];
                t.value = (float)picked.Value;
                shared.numbers[n] = t;
            }
            SurfaceRows.Saved(asset);
        }

        [EditorRow(MotionRow)]
        private static void DrawMotion(EditorPartContext ctx, EditorIndex.Row row)
        {
            var demo = Demo();
            bool playing = WorldRows.PlayingForTest?.Invoke() ?? Application.isPlaying;
            if (!playing || demo == null && MotionForTest == null)
            {
                EditorRowDrawers.Passive(row, WorldRows.PlayFirst);
                return;
            }
            string now = MotionForTest != null ? Last.GetValueOrDefault(row.Id, row.Default) : demo.MotionPicked;
            string picked = EditorRowDrawers.Choice(row, now, row.Options);
            if (picked == null) return;
            Last[row.Id] = picked;
            if (MotionForTest != null) MotionForTest(picked);
            else demo.Motion(picked);
        }

        [EditorRow(PlayRow)]
        private static void DrawPlay(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (_use == "") _use = row.Default ?? "";
            string picked = EditorRowDrawers.Choice(row, _use, row.Options);
            if (picked != null) _use = picked;
            bool playing = WorldRows.PlayingForTest?.Invoke() ?? Application.isPlaying;
            var demo = Demo();
            string cost = demo != null && demo.Shown != null ? "   " + demo.Cost() : "";
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? PlayWords + " on the Game view" + cost : WorldRows.PlayFirst, "");
            if (!playing || !go && picked == null) return;
            if (PlayForTest != null) PlayForTest(_use);
            else demo?.Play(demo.IndexOf(_use));
        }

        [EditorRow(OptionsRow)]
        private static void DrawOptions(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = WorldRows.PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? OptionsWords + " (" + OptionsFolder + ")" : WorldRows.PlayFirst);
            if (!playing || !go) return;
            if (OptionsForTest != null)
            {
                OptionsForTest();
                return;
            }
            var demo = Demo();
            if (demo == null) return;
            string folder = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../..", OptionsFolder));
            System.IO.Directory.CreateDirectory(folder);
            demo.StartCoroutine(demo.Options(folder, 1688, 780));
        }

        [EditorRow(CloseRow)]
        private static void DrawClose(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = WorldRows.PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? CloseWords : WorldRows.PlayFirst);
            if (!playing || !go) return;
            if (CloseForTest != null) CloseForTest();
            else Demo()?.Close();
        }

        private static WallLifeKitDemo Demo()
        {
            if (!Application.isPlaying) return null;
            var session = Object.FindFirstObjectByType<WallSession>();
            return session != null ? WallLifeKitDemo.Of(session) : null;
        }
    }
}
