using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor
{
    // The design system's own Editor rows and lists (App > 1.2.1, 1.2.3, 1.2.4, 1.2.5, 1.2.7).
    // The parts ap:look, ap:motion, ap:type, ap:frames, ap:fonts, ap:icons and ap:comp are drawn from the index; these are
    // the rows whose storage is no plain field (a knob's cells, keyed by knob in app/design.json's theme.knobs), the read-only views
    // (the styles, the presets, the kit's component families) and the passive lines' values, plus the lists the theme owns (its
    // styles, modes and each knob's options), never copied into the index. A knob row finds its knob by the row's data path
    // (D.app.theme.<knob> = the knob's declared path).
    public static class DesignRows
    {

        private static ThemeTable Table => ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey));

        // The theme's knobs that hold a cell are declared fields that are set: the scope bar counts their empty cells (this
        // provider alone: the generic one skips KnobCells)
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

        // The knob a row edits: the one whose declared path is the row's data path
        public static KnobDef KnobOf(EditorIndex.Row row)
        {
            var table = Table;
            return table == null ? null : ThemeCellRule.KnobsOf(table).FirstOrDefault(k => "D." + k.Path == row.Data);
        }

        // A knob's row name in the index ("roundness" -> "Roundness"); its key when the index has no row for it
        public static string KnobRowName(string knob)
        {
            string data = "D.app.theme." + knob;
            foreach (var node in EditorIndex.Shared.AllNodes())
                foreach (var row in node.Rows)
                    if (row.Data == data && row.HasCell) return row.Name;
            return Name(knob);
        }

        // The style catalogue (1.1 Themes: the style each Theme wears, the row's field naming the Theme: app.design:themes.<theme>),
        // first the theme asset's own for that Theme ("", what an empty pick wears: "Glass (the theme's own)")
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

        // The Themes a visitor picks (the Theme a visitor starts on)
        [EditorRowOptions("ThemeTable.Themes")]
        private static IReadOnlyList<EditorIndex.Option> Themes(EditorPartContext ctx, EditorIndex.Row row) =>
            (Table?.Themes ?? new List<string>()).Select(s => new EditorIndex.Option(s, Name(s))).ToList();

        // The mode a visitor starts on: the theme's modes, then the phone's own
        [EditorRowOptions("ThemeTable.Modes")]
        private static IReadOnlyList<EditorIndex.Option> Modes(EditorPartContext ctx, EditorIndex.Row row) =>
            (Table?.ModeKeys ?? new List<string>()).Select(m => new EditorIndex.Option(m, Name(m)))
                .Append(new EditorIndex.Option(AppThemePicks.ModeFollow, "Follow the phone")).ToList();

        [EditorRowOptions("ThemeTable.Knob")]
        private static IReadOnlyList<EditorIndex.Option> KnobOptions(EditorPartContext ctx, EditorIndex.Row row) =>
            (KnobOf(row)?.Options ?? new List<string>()).Select(o => new EditorIndex.Option(o, Name(o))).ToList();

        // ---- 1.2.1 Tokens ----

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
            // - each style: its name, the Themes wearing it, its material, then its own option of every knob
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

        // "Phone portrait (column 100%, type 1) . Tablet portrait (column 640px, type 1.4) ...": the theme's formats, each with its
        // reading column and its type factor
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
                // - the knob's entry is born with its first pick: drawing never writes
                if (entry == null) design.theme.knobs.Add(entry = new KnobCells { knob = knob.Key });
                entry.cells = cells;
            }, ThemeCellRule.Field(knob), EditorRowDrawers.OptionsOf(ctx, row));
        }

        [EditorRow("app.design-system.looks.gold-ink")]
        private static void DrawGoldInk(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, TokenPerLookLine(ThemeController.Load(ThemeController.DefaultThemeKey), GoldInk));

        public const string GoldInk = "--ts-gold-ink";

        // "Glass Light #9E772F . Glass Dark #D8B26A . ...": a colour token's value in each style x mode
        public static string TokenPerLookLine(ThemeAsset theme, string token)
        {
            if (theme == null) return "";
            var cells = new List<string>();
            foreach (var style in theme.Styles)
                foreach (string mode in theme.ModeKeys)
                    if (theme.ResolverFor(mode, new[] { "style-" + style.key }) is ThemeResolver r && r.TryColour(token, out var c))
                        cells.Add(Name(style.key) + " " + Name(mode) + " #" + UnityEngine.ColorUtility.ToHtmlStringRGB(c));
            return string.Join(" . ", cells);
        }

        // ---- 1.2.3 Primitives ----

        [EditorRow("app.design-system.fonts")]
        private static void DrawFonts(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, FontsLine());

        // "Display fraunces_semibold (600); Body a . b . c; Playful display fredoka_semibold": the theme's faces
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

        public static string IconsLine() => UiIcons.All.Count + " line icons: " + string.Join(" . ", UiIcons.All.Keys);

        [EditorRow("app.design-system.effects.comet")]
        private static void DrawComet(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, CometLine());

        // The comet's users and its shape (CometRule): the head's width per look, the tail's share of a Live turn
        public static string CometLine() =>
            "Live edge (guide panels, the offer) . Azu's trail . read-along tail  --  tail " + UnityEngine.Mathf.RoundToInt(CometRule.TailShare * 100f)
            + " % of a turn, head 2 pt Premium . 3 pt Playful";

        [EditorRow("app.design-system.primitives.surfaces")]
        private static void DrawSurfaces(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, string.Join(" . ", TsPanel.Kinds.Select(Name)));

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

        // The frames folder's pictures, by name
        public static List<string> FrameNames() =>
            AssetDatabase.FindAssets("t:Texture2D", new[] { FrameworkPaths.UiFrames })
                .Select(g => System.IO.Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(g))).OrderBy(n => n).ToList();

        // ---- 1.2.4 Components ----

        // The kit's families and the variants each declares, one line each: (family, its variants)
        public static List<(string Family, string Variants)> ComponentLines() => new List<(string, string)>
        {
            ("Button", string.Join(" . ", TsButton.Kinds.Select(Name)) + "; sizes " + string.Join(" . ", TsButton.Sizes).ToUpperInvariant()
                + "; roles " + string.Join(" . ", TsButton.Roles.Select(Name))),
            ("Icon button", string.Join(" . ", TsIconButton.Kinds.Select(Name))),
            ("Chip", string.Join(" . ", TsChip.Kinds.Select(Name))),
            ("Notice", string.Join(" . ", TsNotice.Kinds.Select(Name)) + "; " + string.Join(" . ", TsNotice.Statuses.Select(Name))),
            ("Panel", string.Join(" . ", TsPanel.Kinds.Select(Name))),
            ("Choice", string.Join(" . ", TsChoice.Layouts.Select(Name))),
            ("Progress", string.Join(" . ", TsProgress.Shapes.Select(Name)) + "; thin . listening . clocks"),
            ("Dots", string.Join(" . ", TsDots.Shapes.Select(Name)) + "; pill . up to . on a picture"),
            ("Status dot", string.Join(" . ", TsStatusDot.Kinds.Select(Name)) + "; " + string.Join(" . ", TsStatusDot.Statuses.Select(Name)) + "; sizes " + string.Join(" . ", TsStatusDot.Sizes).ToUpperInvariant()),
            ("Badge", string.Join(" . ", TsBadge.Forms.Select(Name)) + "; pill " + string.Join(" . ", TsBadge.PillShapes.Select(Name)) + " (tight)"),
            ("Also", "Switch . List row . Text . Tiles loader . Icon: each in the component gallery in the four looks; the marks on its Marks page"),
        };

        [EditorRow("app.design-system.ui-components.avatar-button")]
        private static void DrawAvatarButton(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, AvatarLine());

        // "S 44 . M 52 . L 64 pt (target >= 44); states CTA . Talk ...; ring 3-6 pt, face up to 6 % with the voice"
        public static string AvatarLine() =>
            string.Join(" . ", AvatarBadgeRule.Sizes.Select(s => s.ToUpperInvariant() + " " + AvatarBadgeRule.Px(s)))
            + " pt (target >= " + AvatarBadgeRule.TargetFloor + "); states "
            + string.Join(" . ", System.Enum.GetNames(typeof(AvatarState))) + " + Selected; ring "
            + AvatarBadgeRule.RingWidth(0f) + "-" + AvatarBadgeRule.RingWidth(1f) + " pt, face up to "
            + UnityEngine.Mathf.RoundToInt(AvatarBadgeRule.FaceVoice * 100f) + " % with the voice";

        [EditorRow("app.design-system.ui-components.buttons-selected-form")]
        private static void DrawSelectedForm(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, SelectedFormLine());

        public static string SelectedFormLine() =>
            "Strong (default): the face painted . Checked: the accent ring + its check badge, or a check before the words . Thumb: the Segmented's thumb; Selected stays one of "
            + System.Enum.GetNames(typeof(ButtonStateRule.State)).Length + " states";

        [EditorRow("app.design-system.ui-components.voice-recorder")]
        private static void DrawVoiceRecorder(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, VoiceRecorderLine());

        // "Tap: records . pause . delete . send; Hold (0.25 s): lift sends, slide left cancels, up locks; cues open . wrong . page"
        public static string VoiceRecorderLine() =>
            "Tap: records, pause, delete, send; Hold (" + VoiceRecorderRule.HoldS + " s): lift sends, slide left cancels, slide up locks; cues "
            + VoiceRecorderRule.StartCue + " . " + VoiceRecorderRule.CancelCue + " . " + VoiceRecorderRule.SendCue + "; recording = CTA gold, red only to delete";

        [EditorRow("app.design-system.ui-components.field-lines")]
        private static void DrawFieldLines(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, FieldLinesLine());

        // "1 . up to 3; Enter = new line; Send sends (Ctrl/Cmd + Enter); short words when the long do not fit"
        public static string FieldLinesLine() =>
            FieldLinesRule.One + " . up to " + FieldLinesRule.UpTo + "; Enter = new line; Send sends (Ctrl/Cmd + Enter); short words when the long do not fit";

        [EditorRow("app.design-system.ui-components.show-frame")]
        private static void DrawShowFrame(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, ShowFrameLine());

        // "corners 28 % (12-26 pt), 3 pt; point 44 pt; small < 1/3 or < 60 pt -> zoom x min(0.8W/w, 0.8H/h, 4) in 0.6 s; close at 1.2 s"
        public static string ShowFrameLine() =>
            "corners " + UnityEngine.Mathf.RoundToInt(ShowFrameRule.CornerShare * 100f) + " % of the shorter side (" + ShowFrameRule.CornerMin + "-"
            + ShowFrameRule.CornerMax + " pt), " + ShowFrameRule.Stroke + " pt gold + dark line; a point " + ShowFrameRule.PointSize + " pt; small (< 1/3 or < "
            + ShowFrameRule.SmallMin + " pt) zooms by one factor up to " + ShowFrameRule.MaxZoom + "x in " + ShowFrameRule.ZoomS + " s; close at "
            + ShowFrameRule.CloseAfterS + " s; a block's bar " + ShowFrameRule.BarWidth + " pt, " + ShowFrameRule.BarGap + " pt from it";

        [EditorRow("app.design-system.ui-components.demo-hand")]
        private static void DrawDemoHand(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, DemoHandLine());

        // "30 x 39 pt, white at most 72 %; glides 0.62 s from 88 pt, presses 0.12 s, ring 44 pt, taps 0.14 s later; scroll 0.5-1.2 s; ..."
        public static string DemoHandLine() =>
            DemoHandRule.Width + " x " + DemoHandRule.Height + " pt, white at most " + UnityEngine.Mathf.RoundToInt(DemoHandRule.MaxOpacity * 100f)
            + " %; glides " + DemoHandRule.GlideS + " s from " + DemoHandRule.From + " pt (below right first, never over the words read), presses "
            + DemoHandRule.PressS + " s, a " + DemoHandRule.RippleSize + " pt ring, the real tap " + DemoHandRule.UpS + " s later; a scroll "
            + DemoHandRule.ScrollMinMs / 1000f + "-" + DemoHandRule.ScrollMaxMs / 1000f + " s by its distance with a pill; " + DemoHandRule.BetweenS
            + " s between steps; Reduce Motion: the ring and the tap";

        [EditorRow("app.design-system.ui-components.timeline")]
        private static void DrawTimeline(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, TimelineLine());

        // "Looks lanes . events; vertical . horizontal; only the lane under the now line opens; lanes = the wall's Years stops (3.1.4)"
        public static string TimelineLine() =>
            "Looks " + string.Join(" . ", TsTimeline.Looks) + "; " + string.Join(" . ", TsTimeline.Directions)
            + "; only the lane under the dashed now line opens (its ring filled); lanes = the wall's Years stops (3.1.4); clients: Media, the Stories block (By date later)";

        // ---- 1.2.7 Panels ----

        [EditorRow("app.design-system.panels.cta")]
        private static void DrawPanelStates(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, "Normal . CTA (the gold light; owners: " + string.Join(", ", CtaOverlays()) + ")");

        // The overlays whose owner declares the CTA light, by name
        public static List<string> CtaOverlays() => AppScreens.Build().Overlays.All.Where(o => o.Cta).Select(o => o.Name).ToList();

        [EditorRow("app.design-system.panels.top-row-inset")]
        private static void DrawTopRowInset(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, TopRowLine());

        public static string TopRowLine()
        {
            var theme = ThemeController.Load(ThemeController.DefaultThemeKey);
            var r = theme?.ResolverFor(theme.ModeKeys.FirstOrDefault());
            string Px(string token) => r != null && r.TryPixels(token, out float v) ? v + " pt" : token;
            return "Targets " + Px("--ts-touch-target") + " from the top, " + Px("--ts-space-2") + " from the sides";
        }

        // The list: the kit's family lines, then its own nested rows (each live once bound, else dimmed); under its part's own title
        // they stand directly, else inside its foldout
        [EditorRow("app.design-system.components")]
        private static void DrawComponents(EditorPartContext ctx, EditorIndex.Row row)
        {
            var lines = ComponentLines();
            bool flat = EditorRowDrawers.IsFlat(row);
            if (!flat && !ctx.Foldout(row.Id, row.Name + " (" + lines.Count + ")")) return;
            using (new EditorGUI.IndentLevelScope(flat ? 0 : 1))
            {
                foreach (var (family, variants) in lines)
                    EditorGUILayout.LabelField(family, variants, EditorStyles.wordWrappedMiniLabel);
                var node = EditorIndex.Shared.AllNodes().First(n => EditorIndex.AllRows(n.Rows).Contains(row));
                foreach (var inner in row.Rows) EditorRowDispatch.DrawOne(ctx, EditorIndex.Shared, node, inner);
            }
        }
    }
}
