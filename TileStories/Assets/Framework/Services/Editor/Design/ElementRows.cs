// App > 1.2.4 Level 3: the Icons part, then the Buttons.
// Each element row picks its level-1 surface per Theme x Mode; its line marks stay and show beside the pick (U-CL KIT-U3).
// Disc sizes are sliders; the icon line is read here, the Icons page opens here, a Label per icon function (U-ICONS-2).
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.AppShell;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class ElementRows
    {
        public const string Node = "app.design-system.elements", Part = "ap:elements", Prefix = Node + ".";
        public const string DemoRow = Prefix + "demo-screen", SheetsRow = Prefix + "element-sheets", RingMarkRow = Prefix + "ring-mark";
        public const string IconsPart = "ap:icons", IconsRow = "app.design-system.ui-icons", StrokeRow = Prefix + "icon-stroke", IconsPageRow = Prefix + "icons-page";
        public const string LabelsRow = Prefix + "icon-labels";

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> IconsPageOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["icons"] = ComponentGalleryHarness.Page.Icons,
        };

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> DemoOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["normal"] = ComponentGalleryHarness.Page.DemoLevel3,
            ["interior"] = ComponentGalleryHarness.Page.DemoLevel3Dark,
        };

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> SheetsOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["disc-states"] = ComponentGalleryHarness.Page.DemoDiscStates,
            ["controls"] = ComponentGalleryHarness.Page.DemoV12Controls,
        };

        public static readonly string[] PickRows =
        {
            "disc-normal", "disc-light", "disc-coloured", "disc-chosen", "disc-cta", "disc-cta-chosen", "disc-path", "chevron-accent", "chevron-cta",
            "button-main", "button-glass", "button-tonal", "button-positive", "field-button", "field-content",
            "segmented-well", "segmented-key", "switch-track", "switch-on", "switch-knob", "slider-track", "slider-fill", "slider-knob",
            "chip", "chip-on", "dot", "status-disc", "period-key", "period-key-on", "badge", "progress-track", "progress-fill",
        };

        public static readonly IReadOnlyDictionary<string, string> MeasureOf = new Dictionary<string, string>
        {
            [Prefix + "disc-s"] = "--ts-disc-s",
            [Prefix + "disc-m"] = "--ts-disc-m",
            [Prefix + "disc-l"] = "--ts-disc-l",
            [Prefix + "disc-label-gap"] = "--ts-disc-label-gap",
            [Prefix + "disc-point"] = "--ts-disc-point",
        };

        public static string TokenOf(string rowId) => ButtonStateRule.PickPrefix + rowId.Substring(Prefix.Length);

        internal static ThemeAsset AssetForTest;
        internal static System.Action<ComponentGalleryHarness.Page> OpenForTest;
        private static string _wall = "", _sheet = "", _icons = "", _ringWall = "";
        private static ThemeAsset Asset => AssetForTest != null ? AssetForTest : ThemeController.Load(ThemeController.DefaultThemeKey);
        private static readonly Dictionary<string, (string Theme, string Mode)> LayoutCell = new();
        private static bool _save;

        public static string OwnPick(ThemeAsset asset, string style, string mode, string token)
        {
            var set = SurfaceTokenImport.SetOf(asset, style, mode);
            int i = set?.picks.FindIndex(t => t.name == token) ?? -1;
            return i >= 0 ? set.picks[i].value : null;
        }

        public static string SurfaceOf(string pick) => string.Join(" ", (pick ?? "").Split(' ').Where(w => w != "" && !w.StartsWith("+")));
        public static string MarksOf(string pick) => string.Join(" ", (pick ?? "").Split(' ').Where(w => w.StartsWith("+")));

        public static bool SetSurface(ThemeAsset asset, string style, string mode, string token, string surface)
        {
            var set = SurfaceTokenImport.SetOf(asset, style, mode);
            int i = set?.picks.FindIndex(t => t.name == token) ?? -1;
            if (i < 0) return false;
            string marks = MarksOf(set.picks[i].value);
            string words = marks == "" ? surface : surface + " " + marks;
            ElementPick.Parse(words);
            var t = set.picks[i];
            t.value = words;
            set.picks[i] = t;
            return true;
        }

        [EditorRow(DemoRow)]
        private static void DrawDemo(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _wall, DemoOf, OpenForTest);

        [EditorRow(RingMarkRow)]
        private static void DrawRingMark(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _ringWall, LineRows.MarksDemoOf, OpenForTest);

        [EditorRow(IconsPageRow)]
        private static void DrawIconsPage(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _icons, IconsPageOf, OpenForTest);

        [EditorRow(StrokeRow)]
        private static void DrawStroke(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, StrokeLine(Asset));

        public static EditorIndex.Row LabelRowOf(EditorIndex.Row table, IconFunction fn)
        {
            string kit = AppWords.Table.Has(ThemeController.IconWordPrefix + fn.Id) ? AppWords.Get(ThemeController.IconWordPrefix + fn.Id) : "";
            return new EditorIndex.Row
            {
                Id = table.Id + "." + fn.Id, Name = fn.Meaning, Part = table.Part, Kind = table.Kind,
                Help = "The word under the " + fn.Meaning.ToLowerInvariant() + " icon (drawing " + fn.Drawing + "). Empty: the kit's word"
                    + (kit != "" ? " «" + kit + "»" : "") + ". Shown only when Show icon labels is on.",
            };
        }

        [EditorRow(LabelsRow)]
        private static void DrawLabels(EditorPartContext ctx, EditorIndex.Row row)
        {
            var icons = ctx.Record(AppShellRegistrations.Icons);
            int own = icons.labels?.Count(l => l != null && l.word != "") ?? 0;
            EditorRowDrawers.Passive(row, own + " of " + TsIcons.All.Count + " with the author's word");
            if (!ctx.Foldout(row.Id, row.Name + " (" + TsIcons.All.Count + ")")) return;
            using (new EditorGUI.IndentLevelScope())
                foreach (var fn in TsIcons.All)
                {
                    string now = EditorRowDrawers.Text(LabelRowOf(row, fn), icons.LabelOf(fn.Id));
                    if (now != null) icons.SetLabel(fn.Id, now.Trim());
                }
        }

        public static string StrokeLine(ThemeAsset asset)
        {
            if (asset == null) return "no theme asset";
            var cells = new List<string>();
            foreach (var style in asset.Styles)
                foreach (var mode in style.modes)
                {
                    var theme = asset.ResolverFor(mode.key, new[] { "style-" + style.key });
                    string line = theme.TryPixels(TsIcon.StrokeToken, out float s) ? s.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) : "?";
                    string bold = theme.TryNumber(TsIcon.BoldToken, out float b) || theme.TryPixels(TsIcon.BoldToken, out b) ? b.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) : "?";
                    cells.Add(EditorRowDrawers.NameOf(style.key) + " " + EditorRowDrawers.NameOf(mode.key) + " " + line + ", bold " + bold);
                }
            return string.Join(" . ", cells);
        }

        [EditorRow(SheetsRow)]
        private static void DrawSheets(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _sheet, SheetsOf, OpenForTest);

        [EditorRow(Prefix + "disc-s")]
        [EditorRow(Prefix + "disc-m")]
        [EditorRow(Prefix + "disc-l")]
        [EditorRow(Prefix + "disc-label-gap")]
        [EditorRow(Prefix + "disc-point")]
        private static void DrawMeasure(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Cell(ctx, row, Asset, MeasureOf[row.Id], "Elements");

        [EditorRow(Prefix + "disc-normal")]
        [EditorRow(Prefix + "disc-light")]
        [EditorRow(Prefix + "disc-coloured")]
        [EditorRow(Prefix + "disc-chosen")]
        [EditorRow(Prefix + "disc-cta")]
        [EditorRow(Prefix + "disc-cta-chosen")]
        [EditorRow(Prefix + "disc-path")]
        [EditorRow(Prefix + "chevron-accent")]
        [EditorRow(Prefix + "chevron-cta")]
        [EditorRow(Prefix + "button-main")]
        [EditorRow(Prefix + "button-glass")]
        [EditorRow(Prefix + "button-tonal")]
        [EditorRow(Prefix + "button-positive")]
        [EditorRow(Prefix + "field-button")]
        [EditorRow(Prefix + "field-content")]
        [EditorRow(Prefix + "segmented-well")]
        [EditorRow(Prefix + "segmented-key")]
        [EditorRow(Prefix + "switch-track")]
        [EditorRow(Prefix + "switch-on")]
        [EditorRow(Prefix + "switch-knob")]
        [EditorRow(Prefix + "slider-track")]
        [EditorRow(Prefix + "slider-fill")]
        [EditorRow(Prefix + "slider-knob")]
        [EditorRow(Prefix + "chip")]
        [EditorRow(Prefix + "chip-on")]
        [EditorRow(Prefix + "dot")]
        [EditorRow(Prefix + "status-disc")]
        [EditorRow(Prefix + "period-key")]
        [EditorRow(Prefix + "period-key-on")]
        [EditorRow(Prefix + "badge")]
        [EditorRow(Prefix + "progress-track")]
        [EditorRow(Prefix + "progress-fill")]
        private static void DrawPick(EditorPartContext ctx, EditorIndex.Row row) => PickCell(ctx, row, Asset, TokenOf(row.Id), "Elements");

        public static void PickCell(EditorPartContext ctx, EditorIndex.Row row, ThemeAsset asset, string token, string undoName)
        {
            if (asset == null)
            {
                EditorRowDrawers.Passive(row, "no theme asset");
                return;
            }
            var (theme, mode, style) = Scope(ctx, row, asset);
            string now = OwnPick(asset, style, mode, token);
            if (now == null)
            {
                EditorRowDrawers.Passive(row, "not set in " + EditorRowDrawers.NameOf(style));
                return;
            }
            string picked = EditorRowDrawers.Choice(row, SurfaceOf(now), row.Options);
            string marks = MarksOf(now);
            EditorGUILayout.LabelField(" ", marks == "" ? "lines: as the surface" : "lines: " + marks, EditorStyles.miniLabel);
            if (picked == null || picked == SurfaceOf(now)) return;
            Undo.RecordObject(asset, undoName + ": " + row.Name);
            if (!SetSurface(asset, style, mode, token, picked)) return;
            asset.ForgetResolvers();
            ButtonStates.Restyle();
            if (!AssetDatabase.Contains(asset)) return;
            EditorUtility.SetDirty(asset);
            if (_save) return;
            _save = true;
            EditorApplication.delayCall += () =>
            {
                _save = false;
                if (asset != null) AssetDatabase.SaveAssetIfDirty(asset);
            };
        }

        internal static (string Theme, string Mode, string Style) Scope(EditorPartContext ctx, EditorIndex.Row row, ThemeAsset asset)
        {
            var table = asset.ToTable();
            string theme = ctx.Scope.Theme != "" ? ctx.Scope.Theme : table.Themes.FirstOrDefault() ?? "";
            string mode = ctx.Scope.Mode != "" ? ctx.Scope.Mode : asset.DefaultMode;
            if (Event.current.type == EventType.Layout) LayoutCell[row.Id] = (theme, mode);
            else if (LayoutCell.TryGetValue(row.Id, out var cell)) (theme, mode) = cell;
            return (theme, mode, table.StyleOf(theme));
        }
    }
}
