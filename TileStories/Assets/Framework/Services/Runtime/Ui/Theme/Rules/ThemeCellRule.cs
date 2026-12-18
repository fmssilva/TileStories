// A design cell's value for one style x mode (the Lab's core/theme.js wallThemeAt + core/scope.js pv for a design field): the
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    public static class ThemeCellRule
    {
        public static ScopeField Field(KnobDef knob) =>
            new ScopeField(knob.Path, ScopeKind.Design, ScopeField.OwnByStyle(knob.OwnByStyle));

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

        public static ScopeOptions StartLook(ThemeTable table, string theme, string mode) =>
            new ScopeOptions(string.IsNullOrEmpty(theme) ? table.Themes.FirstOrDefault() ?? "" : theme,
                string.IsNullOrEmpty(mode) ? table.DefaultMode : mode);

        public static List<KnobDef> KnobsOf(ThemeTable table)
        {
            return ThemeTable.KnobOrder.Where(k => k != "style").Select(k => new KnobDef(k, "app.theme." + k, k,
                table.Options(k).Select(o => o.Option),
                table.Themes.ToDictionary(th => th, th => OwnOf(table, th, k)))).ToList();
        }

        public static string OwnOf(ThemeTable table, string theme, string knob)
        {
            var style = table.StyleOfTheme(theme);
            return style != null && style.Own.TryGetValue(knob, out var v) ? v : "";
        }

        public static Func<string, string, IReadOnlyDictionary<string, string>> KnobsAt(IReadOnlyList<KnobDef> knobs,
            IReadOnlyDictionary<string, List<ScopeCell>> app, IReadOnlyDictionary<string, List<ScopeCell>> wall)
        {
            return (style, mode) => knobs.ToDictionary(k => k.Key, k => Resolve(k,
                app != null && app.TryGetValue(k.Key, out var a) ? a : null,
                wall != null && wall.TryGetValue(k.Key, out var w) ? w : null, style, mode).Value);
        }

        public static List<ScopeCell> Full(KnobDef knob, ScopeDimensions dimensions) =>
            ProfileValues.Full(Field(knob), dimensions, o => knob.OwnByStyle.TryGetValue(o.Theme, out var v) ? v : "");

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
