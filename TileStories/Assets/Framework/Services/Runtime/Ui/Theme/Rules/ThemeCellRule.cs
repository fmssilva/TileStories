using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // A design cell's value for one style x mode (the Lab's core/theme.js wallThemeAt + core/scope.js pv for a design field): the
    // theme's fourteen knobs, and any other design field that declares each style's own option (On tap's Line: Premium Straight, Playful
    // Spring; a component option). It never decides what an empty cell shows itself: ProfileValues.Get does (a design cell shows the
    // style's own, call 37 b), over the KnobDef's ScopeField.
    //   - The wall's slot wins over the app's, slot by slot: a wall that declares the slot reads its own cells, and an empty one shows
    //     the style's own, never the app's (the Lab's wallThemeAt);
    //   - a cell holding no option of the knob shows the style's own, and the answer names the value (the Editor's warning); the
    //     Lab laid nothing for it.
    // Pure: every input is an argument. ProfileRule.Resolve's knobsAt is KnobsAt(...).
    public static class ThemeCellRule
    {
        // The design field of a knob: Style x Mode, the style's own from its declaration
        public static ScopeField Field(KnobDef knob) =>
            new ScopeField(knob.Path, ScopeKind.Design, ScopeField.OwnByStyle(knob.OwnByStyle));

        // The value for a style and a mode: appCells are the app's cells (App > 1.2 or the field's own row); wallCells the wall's
        // override (Places > 3.1 > Theme), null when the wall does not declare the slot
        public static CellValue Resolve(KnobDef knob, IReadOnlyList<ScopeCell> appCells, IReadOnlyList<ScopeCell> wallCells, string style, string mode)
        {
            if (knob == null) throw new ArgumentNullException(nameof(knob));
            var field = Field(knob);
            var at = new ScopeOptions(style, mode);
            var cells = wallCells ?? appCells;
            string raw = ProfileValues.Cell(cells, field, at);
            string own = field.Own(at);
            if (raw != "" && knob.IsOption(raw)) return new CellValue(raw, wallCells != null ? CellSource.Wall : CellSource.App);
            return new CellValue(own, own != "" ? CellSource.StyleOwn : CellSource.None, raw);
        }

        // The look a visitor starts on: the author's start Theme and mode, an empty one the theme's first Theme / default mode
        public static ScopeOptions StartLook(ThemeTable table, string theme, string mode) =>
            new ScopeOptions(string.IsNullOrEmpty(theme) ? table.Themes.FirstOrDefault() ?? "" : theme,
                string.IsNullOrEmpty(mode) ? table.DefaultMode : mode);

        // The theme's knobs as design fields, read from the table (never copied): each knob's options in the table's order, each
        // Theme's own option from the style it wears (the Lab's themeOwn); path: app.theme.<knob>
        public static List<KnobDef> KnobsOf(ThemeTable table)
        {
            return ThemeTable.KnobOrder.Where(k => k != "style").Select(k => new KnobDef(k, "app.theme." + k, k,
                table.Options(k).Select(o => o.Option),
                table.Themes.ToDictionary(th => th, th => OwnOf(table, th, k)))).ToList();
        }

        // A Theme's own option of a knob: the one its style declares ("" when none)
        public static string OwnOf(ThemeTable table, string theme, string knob)
        {
            var style = table.StyleOfTheme(theme);
            return style != null && style.Own.TryGetValue(knob, out var v) ? v : "";
        }

        // The theme's picks for a style and a mode (ProfileRule.Resolve's knobsAt): each knob's cell, the wall's slot over the app's
        public static Func<string, string, IReadOnlyDictionary<string, string>> KnobsAt(IReadOnlyList<KnobDef> knobs,
            IReadOnlyDictionary<string, List<ScopeCell>> app, IReadOnlyDictionary<string, List<ScopeCell>> wall)
        {
            return (style, mode) => knobs.ToDictionary(k => k.Key, k => Resolve(k,
                app != null && app.TryGetValue(k.Key, out var a) ? a : null,
                wall != null && wall.TryGetValue(k.Key, out var w) ? w : null, style, mode).Value);
        }

        // A new field's cells (a style added, a new app): each style's own in every mode (the Lab's scopeFull with themeStyleOwn)
        public static List<ScopeCell> Full(KnobDef knob, ScopeDimensions dimensions) =>
            ProfileValues.Full(Field(knob), dimensions, o => knob.OwnByStyle.TryGetValue(o.Theme, out var v) ? v : "");

        // The Editor's warnings for one field's cells: a cell that names no option of the knob, named by the field and the look
        public static List<string> Problems(KnobDef knob, IReadOnlyList<ScopeCell> cells, ScopeDimensions dimensions)
        {
            var result = new List<string>();
            foreach (var c in ProfileValues.AllCells(cells, Field(knob), dimensions))
                if (!c.Empty && !knob.IsOption(c.Value))
                    result.Add(knob.Name + " (" + c.Options.Theme + ", " + c.Options.Mode + "): \"" + c.Value +
                        "\" is not one of its options (" + string.Join(", ", knob.Options) + "); it shows the style's own");
            return result;
        }
    }
}
