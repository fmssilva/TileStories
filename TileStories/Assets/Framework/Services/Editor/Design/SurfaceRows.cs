// App > 1.2.2 Surfaces: level-1 sliders, top bar max and hold point.
// One cell per Theme x Mode (U-CL KIT-U1, AT-263/265; Glass shows its seen value, GlassSeenRecord), the hold point once for every look; Cell, shared with the lines',
// elements' and bars' sliders, writes the asset in one Undo step and regenerates its sheet; Demo opens level 1, the top bar shapes or the Wash.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class SurfaceRows
    {
        public const string Node = "app.design-system.surfaces", Part = "ap:surf", OldPart = "ap:surf-old", Prefix = Node + ".";
        public const string HoldRow = Prefix + "top-hold", HoldShareRow = Prefix + "top-hold-share";
        public const string HoldAuto = "auto", HoldFixed = "fixed";
        public const float HoldFixedFirst = 0.6f;
        public const string DemoRow = Prefix + "demo-screen", GalleryScene = "Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryScene.unity";
        public const string WashPart = "ap:wash", WashRow = Prefix + "wash";

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> DemoOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["normal"] = ComponentGalleryHarness.Page.DemoLevel1,
            ["interior"] = ComponentGalleryHarness.Page.DemoLevel1Dark,
            ["top-bars"] = ComponentGalleryHarness.Page.DemoTopBarsShapes,
        };

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> WashDemoOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["normal"] = ComponentGalleryHarness.Page.CardMarks,
        };

        public static readonly IReadOnlyDictionary<string, string> TokenOf = new Dictionary<string, string>
        {
            [Prefix + "glass"] = SurfaceRule.GlassA,
            [Prefix + "blur"] = SurfaceRule.GlassBlur,
            [Prefix + "saturation"] = SurfaceRule.Saturate,
            [Prefix + "top-max"] = SurfaceRule.TopMax,
        };

        internal static ThemeAsset AssetForTest;
        internal static System.Action<ComponentGalleryHarness.Page> OpenForTest;
        private static string _wall = "", _washWall = "";
        private static ThemeAsset Asset => AssetForTest != null ? AssetForTest : ThemeController.Load(ThemeController.DefaultThemeKey);
        private static readonly Dictionary<string, (string Theme, string Mode)> LayoutCell = new();
        private static bool _regenerate;

        public static float? Own(ThemeAsset asset, string style, string mode, string token)
        {
            var set = SurfaceTokenImport.SetOf(asset, style, mode);
            if (set == null) return null;
            int c = set.colours.FindIndex(t => t.name == token);
            if (c >= 0) return set.colours[c].value.a;
            int l = set.lengths.FindIndex(t => t.name == token);
            if (l >= 0) return set.lengths[l].value.value;
            int n = set.numbers.FindIndex(t => t.name == token);
            if (n >= 0) return set.numbers[n].value;
            int h = set.shadows.FindIndex(t => t.name == token);
            return h >= 0 && set.shadows[h].value.layers?.Count > 0 ? set.shadows[h].value.layers[^1].colour.a : null;
        }

        public static bool Set(ThemeAsset asset, string style, string mode, string token, float value)
        {
            var set = SurfaceTokenImport.SetOf(asset, style, mode);
            if (set == null) return false;
            value = Mathf.Round(value * 100f) / 100f;
            int c = set.colours.FindIndex(t => t.name == token);
            if (c >= 0)
            {
                var t = set.colours[c];
                t.value.a = Mathf.Clamp01(value);
                set.colours[c] = t;
                return true;
            }
            int l = set.lengths.FindIndex(t => t.name == token);
            if (l >= 0)
            {
                var t = set.lengths[l];
                t.value.value = value;
                set.lengths[l] = t;
                return true;
            }
            int n = set.numbers.FindIndex(t => t.name == token);
            if (n >= 0)
            {
                var num = set.numbers[n];
                num.value = value;
                set.numbers[n] = num;
                return true;
            }
            return SetGlow(set, token, value);
        }

        private static bool SetGlow(ThemeTokenSet set, string token, float value)
        {
            int h = set.shadows.FindIndex(t => t.name == token);
            if (h < 0 || !(set.shadows[h].value.layers?.Count > 0)) return false;
            var shadow = set.shadows[h];
            var layers = new List<ThemeShadowLayer>(shadow.value.layers);
            var glow = layers[^1];
            glow.colour.a = Mathf.Clamp01(value);
            Color32 c = glow.colour;
            glow.colourText = "rgba(" + c.r + "," + c.g + "," + c.b + "," + glow.colour.a.ToString("0.##", CultureInfo.InvariantCulture) + ")";
            glow.colourRole = "";
            layers[^1] = glow;
            shadow.value = new ThemeShadow { layers = layers };
            set.shadows[h] = shadow;
            return true;
        }

        [EditorRow(DemoRow)]
        private static void DrawDemo(EditorPartContext ctx, EditorIndex.Row row) => Demo(row, ref _wall, DemoOf, OpenForTest);

        [EditorRow(WashRow)]
        private static void DrawWash(EditorPartContext ctx, EditorIndex.Row row) => Demo(row, ref _washWall, WashDemoOf, OpenForTest);

        public static void Demo(EditorIndex.Row row, ref string wall, IReadOnlyDictionary<string, ComponentGalleryHarness.Page> demoOf,
            System.Action<ComponentGalleryHarness.Page> openForTest)
        {
            string picked = EditorRowDrawers.Choice(row, wall, row.Options);
            if (GUILayout.Button("Open the demo screen", EditorStyles.miniButton)) picked = wall != "" ? wall : row.Default ?? "normal";
            if (picked == null || !demoOf.TryGetValue(picked, out var page)) return;
            wall = picked;
            if (openForTest != null)
            {
                openForTest(page);
                return;
            }
            EditorApplication.delayCall += () => Open(page);
        }

        public static void Open(ComponentGalleryHarness.Page page)
        {
            var harness = Object.FindFirstObjectByType<ComponentGalleryHarness>();
            if (harness == null && !EditorApplication.isPlaying)
            {
                if (Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
                {
                    EditorNotice.Queue("Save the open scene first", "The open scene has unsaved changes and the demo screen would replace it. Save the scene (Ctrl+S), then press the demo button again.");
                    return;
                }
                EditorSceneManager.OpenScene(GalleryScene);
                harness = Object.FindFirstObjectByType<ComponentGalleryHarness>();
            }
            if (harness == null) return;
            harness.Show(page, -1);
            UnityBehind.ShowGameView();
        }

        private static readonly Color OffColour = new(0.90f, 0.35f, 0.30f);

        [EditorRow(Prefix + "glass")]
        private static void DrawGlass(EditorPartContext ctx, EditorIndex.Row row)
        {
            Cell(ctx, row, Asset, TokenOf[row.Id], "Surfaces");
            var asset = Asset;
            if (asset == null) return;
            var table = asset.ToTable();
            string theme = ctx.Scope.Theme != "" ? ctx.Scope.Theme : table.Themes.FirstOrDefault() ?? "";
            string mode = ctx.Scope.Mode != "" ? ctx.Scope.Mode : asset.DefaultMode;
            string look = table.StyleOf(theme) + "_" + mode;
            var record = GlassSeenRecord.Read();
            var style = new GUIStyle(EditorStyles.miniLabel) { wordWrap = true };
            if (GlassSeenRecord.Off(look, record)) style.normal.textColor = OffColour;
            EditorGUILayout.LabelField(" ", GlassSeenRecord.Line(look, record), style);
        }

        [EditorRow(Prefix + "blur")]
        [EditorRow(Prefix + "saturation")]
        [EditorRow(Prefix + "top-max")]
        private static void Draw(EditorPartContext ctx, EditorIndex.Row row) => Cell(ctx, row, Asset, TokenOf[row.Id], "Surfaces");

        public static void Cell(EditorPartContext ctx, EditorIndex.Row row, ThemeAsset asset, string token, string undoName)
        {
            if (asset == null)
            {
                EditorRowDrawers.Passive(row, "no theme asset");
                return;
            }
            var table = asset.ToTable();
            string theme = ctx.Scope.Theme != "" ? ctx.Scope.Theme : table.Themes.FirstOrDefault() ?? "";
            string mode = ctx.Scope.Mode != "" ? ctx.Scope.Mode : asset.DefaultMode;
            if (Event.current.type == EventType.Layout) LayoutCell[row.Id] = (theme, mode);
            else if (LayoutCell.TryGetValue(row.Id, out var cell)) (theme, mode) = cell;
            string style = table.StyleOf(theme);
            var now = Own(asset, style, mode, token);
            if (now == null)
            {
                EditorRowDrawers.Passive(row, "not set in " + EditorRowDrawers.NameOf(style));
                EditorGUILayout.LabelField(" ", " ", EditorStyles.miniLabel);
                return;
            }
            var picked = EditorRowDrawers.Number(row, now.Value, false);
            string other = asset.ModeKeys.FirstOrDefault(m => m != mode);
            var otherValue = other != null ? Own(asset, style, other, token) : null;
            EditorGUILayout.LabelField(" ", otherValue == null ? " " : EditorRowDrawers.NameOf(theme) + " - " + EditorRowDrawers.NameOf(other) + ": "
                + otherValue.Value.ToString("0.##", CultureInfo.InvariantCulture), EditorStyles.miniLabel);
            if (picked == null) return;
            Undo.RecordObject(asset, undoName + ": " + row.Name);
            if (!Set(asset, style, mode, token, (float)picked.Value)) return;
            Saved(asset);
        }

        public static float? Hold(ThemeAsset asset) => asset == null ? null : asset.Styles.SelectMany(s => s.modes.Select(m => Own(asset, s.key, m.key, SurfaceRule.TopHold))).FirstOrDefault(v => v != null);

        public static void SetHold(ThemeAsset asset, float share, string undoName)
        {
            Undo.RecordObject(asset, undoName);
            bool any = false;
            foreach (var s in asset.Styles)
                foreach (var m in s.modes)
                    any |= Set(asset, s.key, m.key, SurfaceRule.TopHold, share);
            if (any) Saved(asset);
        }

        [EditorRow(HoldRow)]
        private static void DrawHold(EditorPartContext ctx, EditorIndex.Row row)
        {
            var asset = Asset;
            if (Hold(asset) is not { } now)
            {
                EditorRowDrawers.Passive(row, "no theme asset");
                return;
            }
            string picked = EditorRowDrawers.Choice(row, now > 0f ? HoldFixed : HoldAuto, row.Options);
            if (picked != null) SetHold(asset, picked == HoldFixed ? HoldFixedFirst : 0f, "Surfaces: " + row.Name);
        }

        [EditorRow(HoldShareRow)]
        private static void DrawHoldShare(EditorPartContext ctx, EditorIndex.Row row)
        {
            var asset = Asset;
            if (Hold(asset) is not { } now || now <= 0f)
            {
                EditorRowDrawers.Passive(row, "Auto: the middle of the bar's lowest line");
                return;
            }
            var picked = EditorRowDrawers.Number(row, now, false);
            if (picked != null) SetHold(asset, (float)picked.Value, "Surfaces: " + row.Name);
        }

        internal static void Saved(ThemeAsset asset)
        {
            asset.ForgetResolvers();
            if (!AssetDatabase.Contains(asset)) return;
            EditorUtility.SetDirty(asset);
            if (_regenerate) return;
            _regenerate = true;
            EditorApplication.delayCall += () =>
            {
                _regenerate = false;
                var shipped = asset;
                if (shipped == null) return;
                AssetDatabase.SaveAssetIfDirty(shipped);
                ThemeUssGenerator.Write(shipped);
            };
        }
    }
}
