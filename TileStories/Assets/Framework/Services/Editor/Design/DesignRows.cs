// App > 1.2 read-only rows: fonts, icons by function, comet, steps.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class DesignRows
    {

        private static ThemeTable Table => ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey));

        [InitializeOnLoadMethod]
        private static void DeclareTheKnobs()
        {
            ScopeBar.FieldSources.Add(KnobFields);
            ScopedFields.OwnProvider(typeof(KnobCells));
        }

        public static IEnumerable<ScopeFieldValue> KnobFields(EditorPartContext ctx)
        {
            var table = Table;
            var design = ctx.Record(AppShellRegistrations.Design);
            if (table == null || design?.theme?.knobs == null) yield break;
            foreach (var knob in ThemeCellRule.KnobsOf(table))
            {
                var entry = design.theme.knobs.FirstOrDefault(k => k.knob == knob.Key);
                if (entry?.cells != null && entry.cells.Any(c => !string.IsNullOrEmpty(c.value)))
                    yield return new ScopeFieldValue(knob.Path, ThemeCellRule.Field(knob), entry.cells);
            }
        }

        private static string Name(string key) => EditorRowDrawers.NameOf(key);

        public static KnobDef KnobOf(EditorIndex.Row row)
        {
            var table = Table;
            return table == null ? null : ThemeCellRule.KnobsOf(table).FirstOrDefault(k => "D." + k.Path == row.Data);
        }

        public static string KnobRowName(string knob)
        {
            string data = "D.app.theme." + knob;
            foreach (var node in EditorIndex.Shared.AllNodes())
                foreach (var row in node.Rows)
                    if (row.Data == data && row.HasCell) return row.Name;
            return Name(knob);
        }

        [EditorRowOptions("ThemeTable.Styles")]
        private static IReadOnlyList<EditorIndex.Option> Styles(EditorPartContext ctx, EditorIndex.Row row)
        {
            var table = Table;
            if (table == null) return new List<EditorIndex.Option>();
            string themeKey = (row?.Field ?? "").Split('.').Last();
            var asset = ThemeController.Load(ThemeController.DefaultThemeKey);
            string own = asset != null ? asset.Themes.FirstOrDefault(t => t.theme == themeKey).style ?? "" : "";
            var options = new List<EditorIndex.Option>();
            if (own != "") options.Add(new EditorIndex.Option("", (table.Style(own)?.Name ?? Name(own)) + " (the theme's own)"));
            options.AddRange(table.Styles.Select(s => new EditorIndex.Option(s, table.Style(s)?.Name ?? Name(s))));
            return options;
        }

        [EditorRowOptions("ThemeTable.Themes")]
        private static IReadOnlyList<EditorIndex.Option> Themes(EditorPartContext ctx, EditorIndex.Row row) =>
            (Table?.Themes ?? new List<string>()).Select(s => new EditorIndex.Option(s, Name(s))).ToList();

        [EditorRowOptions("ThemeTable.Modes")]
        private static IReadOnlyList<EditorIndex.Option> Modes(EditorPartContext ctx, EditorIndex.Row row) =>
            (Table?.ModeKeys ?? new List<string>()).Select(m => new EditorIndex.Option(m, Name(m)))
                .Append(new EditorIndex.Option(AppThemePicks.ModeFollow, "Follow the phone")).ToList();

        [EditorRowOptions("ThemeTable.Knob")]
        private static IReadOnlyList<EditorIndex.Option> KnobOptions(EditorPartContext ctx, EditorIndex.Row row) =>
            (KnobOf(row)?.Options ?? new List<string>()).Select(o => new EditorIndex.Option(o, Name(o))).ToList();

        [EditorRow("app.design-system.looks.styles")]
        private static void DrawStyles(EditorPartContext ctx, EditorIndex.Row row)
        {
            var table = Table;
            if (table == null)
            {
                EditorGUILayout.HelpBox("No theme asset: the looks cannot be shown.", MessageType.Info);
                return;
            }
            var styles = table.StyleDefs;
            if (!ctx.Foldout(row.Id, row.Name + " (" + styles.Count + ")")) return;
            using (new EditorGUI.IndentLevelScope())
                foreach (var s in styles)
                {
                    var worn = table.Themes.Where(th => table.StyleOf(th) == s.Option).Select(Name).ToList();
                    string head = s.Name + (worn.Count > 0 ? " (" + string.Join(", ", worn) + ")" : " (no Theme wears it)");
                    var parts = new List<string> { "Material " + (table.MaterialOf(s.Option)?.Name ?? "-") };
                    parts.AddRange(ThemeTable.KnobOrder.Where(k => s.Own.ContainsKey(k)).Select(k => KnobRowName(k) + " " + Name(s.Own[k])));
                    EditorGUILayout.LabelField(head, string.Join(" \u00b7 ", parts), EditorStyles.wordWrappedMiniLabel);
                }
        }

        [EditorRow("app.design-system.looks.formats-the-tablet-layout")]
        private static void DrawFormats(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, FormatsLine(Table));

        public static string FormatsLine(ThemeTable table)
        {
            if (table == null || table.Formats.Count == 0) return "";
            return string.Join(" \u00b7 ", table.Formats.Select(f => f.name + " (column " + ScreenFormatRule.Token(f, ScreenFormats.Column)
                + ", type " + ScreenFormatRule.TypeScale(f).ToString("0.##", CultureInfo.InvariantCulture) + ")"));
        }

        [EditorRow("app.design-system.looks.accent")]
        [EditorRow("app.design-system.looks.roundness")]
        [EditorRow("app.design-system.looks.density")]
        [EditorRow("app.design-system.looks.control-edges")]
        [EditorRow("app.design-system.looks.focus-ring")]
        [EditorRow("app.design-system.looks.shadows")]
        [EditorRow("app.design-system.looks.world-depth")]
        [EditorRow("app.design-system.looks.voice")]
        [EditorRow("app.design-system.looks.motif")]
        [EditorRow("app.design-system.looks.buttons")]
        [EditorRow("app.design-system.looks.wobble")]
        [EditorRow("app.design-system.looks.motion-level")]
        private static void DrawKnob(EditorPartContext ctx, EditorIndex.Row row)
        {
            var knob = KnobOf(row);
            var design = ctx.Record(AppShellRegistrations.Design);
            if (knob == null || design == null)
            {
                EditorRowDrawers.Passive(row, "no theme asset or no wall loaded");
                return;
            }
            var entry = design.theme.knobs.FirstOrDefault(k => k.knob == knob.Key);
            EditorRowDrawers.Cell(ctx, row, entry?.cells, cells =>
            {
                if (entry == null) design.theme.knobs.Add(entry = new KnobCells { knob = knob.Key });
                entry.cells = cells;
            }, ThemeCellRule.Field(knob), EditorRowDrawers.OptionsOf(ctx, row));
        }


        [EditorRow("app.design-system.fonts")]
        private static void DrawFonts(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, FontsLine());

        public static string FontsLine()
        {
            var type = Table?.Type;
            if (type == null) return "";
            string display = "Display " + type.DisplayFont + (type.DisplayWeight > 0 ? " (" + type.DisplayWeight + ")" : "");
            string body = "Body " + string.Join(" . ", new[] { type.BodyFont, type.BodyMediumFont, type.BodyBoldFont }.Where(f => !string.IsNullOrEmpty(f)));
            var perStyle = Table.Options("style").Where(o => o.Type != null && !string.IsNullOrEmpty(o.Type.DisplayFont))
                .Select(o => Name(o.Option) + " display " + o.Type.DisplayFont);
            return string.Join("; ", new[] { display, body }.Concat(perStyle));
        }

        [EditorRow("app.design-system.ui-icons")]
        private static void DrawUiIcons(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, IconsLine());

        public static string IconsLine() => TsIcons.All.Count + " icons by function: " + string.Join(" . ", TsIcons.All.Select(f => f.Id + " (" + f.Drawing + ")"));

        [EditorRow("app.design-system.effects.comet")]
        private static void DrawComet(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, CometLine());

        public static string CometLine() =>
            "Live edge (guide panels, the offer) . Azu's trail . read-along tail  --  tail " + UnityEngine.Mathf.RoundToInt(CometRule.TailShare * 100f)
            + " % of a turn, head 2 pt Premium . 3 pt Playful";

        [EditorRow("app.design-system.primitives.text-steps")]
        private static void DrawTextSteps(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, TextStepsLine());

        public static string TextStepsLine() =>
            string.Join(" . ", TextStepRule.Steps.Select(s => s.Key.ToUpperInvariant() + " x" + s.Value.ToString("0.##", CultureInfo.InvariantCulture)))
            + "  (never under " + TextStepRule.Floor + " pt)";

        [EditorRow("app.design-system.primitives.type-roles")]
        private static void DrawTypeRoles(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, string.Join(" . ", TsText.Roles.Select(Name)));

        [EditorRow("app.design-system.primitives.shapes")]
        private static void DrawShapes(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, ShapesLine());

        public static string ShapesLine() =>
            "The content motif: " + string.Join(" . ", Table?.Options("motif").Select(o => Name(o.Option)) ?? Enumerable.Empty<string>())
            + "; Playful's drawn frame: its wobble";

        [EditorRow("app.design-system.primitives.playful-frames")]
        private static void DrawPlayfulFrames(EditorPartContext ctx, EditorIndex.Row row)
        {
            var frames = FrameNames();
            EditorRowDrawers.Passive(row, frames.Count + " pictures: " + string.Join(" . ", frames));
        }

        public static List<string> FrameNames() =>
            AssetDatabase.FindAssets("t:Texture2D", new[] { FrameworkPaths.UiFrames })
                .Select(g => System.IO.Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(g))).OrderBy(n => n).ToList();

        [EditorRow("app.design-system.ui-components.avatar-button")]
        private static void DrawAvatarButton(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, AvatarLine());

        public static string AvatarLine() =>
            string.Join(" . ", AvatarBadgeRule.Sizes.Select(s => s.ToUpperInvariant() + " " + AvatarBadgeRule.Px(s)))
            + " pt (target >= " + AvatarBadgeRule.TargetFloor + "); states "
            + string.Join(" . ", System.Enum.GetNames(typeof(AvatarState))) + " + Selected; ring "
            + AvatarBadgeRule.RingWidth(0f) + "-" + AvatarBadgeRule.RingWidth(1f) + " pt, face up to "
            + UnityEngine.Mathf.RoundToInt(AvatarBadgeRule.FaceVoice * 100f) + " % with the voice";

        [EditorRow("app.design-system.ui-components.voice-recorder")]
        private static void DrawVoiceRecorder(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, VoiceRecorderLine());

        public static string VoiceRecorderLine() =>
            "Tap: records, pause, delete, send; Hold (" + VoiceRecorderRule.HoldS + " s): lift sends, slide left cancels, slide up locks; cues "
            + VoiceRecorderRule.StartCue + " . " + VoiceRecorderRule.CancelCue + " . " + VoiceRecorderRule.SendCue + "; recording = CTA gold, red only to delete";

        [EditorRow("app.design-system.ui-components.show-frame")]
        private static void DrawShowFrame(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, ShowFrameLine());

        public static string ShowFrameLine() =>
            "corners " + UnityEngine.Mathf.RoundToInt(ShowFrameRule.CornerShare * 100f) + " % of the shorter side (" + ShowFrameRule.CornerMin + "-"
            + ShowFrameRule.CornerMax + " pt), " + ShowFrameRule.Stroke + " pt gold + dark line over a gold glow at " + ShowFrameRule.Glow + "; flies in from "
            + ShowFrameRule.FlyFrom + "x in " + ShowFrameRule.FlyS + " s, one light round it in " + ShowFrameRule.RunS + " s, then breathes every "
            + ShowFrameRule.BreathS + " s; Reduce motion still; a point " + ShowFrameRule.PointSize + " pt; small (< 1/3 or < "
            + ShowFrameRule.SmallMin + " pt) zooms by one factor up to " + ShowFrameRule.MaxZoom + "x in " + ShowFrameRule.ZoomS + " s; close at "
            + ShowFrameRule.CloseAfterS + " s; a block's bar " + ShowFrameRule.BarWidth + " pt, " + ShowFrameRule.BarGap + " pt from it";

        [EditorRow("app.design-system.ui-components.demo-hand")]
        private static void DrawDemoHand(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, DemoHandLine());

        public static string DemoHandLine() =>
            DemoHandRule.Width + " x " + DemoHandRule.Height + " pt, white at most " + UnityEngine.Mathf.RoundToInt(DemoHandRule.MaxOpacity * 100f)
            + " %; glides " + DemoHandRule.GlideS + " s from " + DemoHandRule.From + " pt (below right first, never over the words read), presses "
            + DemoHandRule.PressS + " s, a " + DemoHandRule.RippleSize + " pt ring, the real tap " + DemoHandRule.UpS + " s later; a scroll "
            + DemoHandRule.ScrollMinMs / 1000f + "-" + DemoHandRule.ScrollMaxMs / 1000f + " s by its distance with a pill; " + DemoHandRule.BetweenS
            + " s between steps; Reduce Motion: the ring and the tap";

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> TemplateOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["sheet"] = ComponentGalleryHarness.Page.TplSheet,
            ["full"] = ComponentGalleryHarness.Page.TplFull,
            ["list"] = ComponentGalleryHarness.Page.TplList,
            ["form"] = ComponentGalleryHarness.Page.TplForm,
            ["ar"] = ComponentGalleryHarness.Page.TplAr,
        };

        public const string TemplatesDemoRow = "app.design-system.templates.demo-screen";
        internal static System.Action<ComponentGalleryHarness.Page> OpenForTest;
        private static string _template = "";

        [EditorRow(TemplatesDemoRow)]
        private static void DrawTemplates(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _template, TemplateOf, OpenForTest);
    }
}
