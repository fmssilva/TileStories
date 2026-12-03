using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Marks a screen's root with the app's look: the root classes of the ONE generated sheet (GeneratedSheetSpec.RootClasses) -- ts-app,
    // ts-theme-<key>, ts-mode-<mode>, one ts-<knob>-<option> per knob, ts-sun-<state>, ts-text-<step>, ts-reduce-cut -- so every element
    // under the root inherits the look's tokens. Every UIDocument host calls Apply on its root as it builds (PoiCardHost, SearchUIHost,
    // ZoomControlView, the galleries); C# reads the theme an element sits under through TryResolverFor. A change (mode, style, a knob,
    // text size, motion, bright light) swaps classes on every marked root: no rebuild, every var() re-resolves on the next style pass;
    // what C# painted from the theme (NavTint) repaints on ModeChanged.
    public static class ThemeController
    {
        // The mode every marked screen shows ("" = the theme's own default, until a host picks one through SetMode)
        public static string Mode { get; private set; } = "";

        // The style every marked screen shows ("" = the theme's first style)
        public static string Style { get; private set; } = "";

        // The knob picks over the style's own (a wall's or the visitor's), the text step, the motion level, Cuts, bright light
        private static readonly Dictionary<string, string> Picks = new();
        // The app's knob cells (app/design.json: Style x Mode per knob; null = each style's own), under the picks above
        private static IReadOnlyDictionary<string, List<ScopeCell>> AppCells;
        public static string Text { get; private set; } = TextStepRule.Medium;
        public static MotionLevel Motion { get; private set; } = MotionLevel.Follow;
        public static bool ReduceCut { get; private set; }
        public static bool SunBright { get; private set; }
        // The screen's format now (AppFormatHost: the size in dp, the safe insets); null until a host sets one (no format class then)
        public static ScreenFormatNow Format { get; private set; }

        // Raised after the format changed (a rotation, another size or safe area): a host re-pads its root, a view re-lays what USS cannot
        public static event System.Action FormatChanged;

        // Raised after a change of look that moves colours (mode, style, a knob, bright light): C# that painted a theme colour repaints
        public static event System.Action ModeChanged;

        // The roots Apply marked: what a change re-marks (a root whose panel went away is dropped then)
        private static readonly List<VisualElement> Marked = new();
        public const string AppClass = "ts-app";
        public const string ThemeClassPrefix = "ts-theme-";
        public const string ModeClassPrefix = "ts-mode-";
        // The framework's theme until a wall picks one (R12.4: _3.3 P4.5)
        public const string DefaultThemeKey = "default";
        // Themes load from Resources/TileStories/Themes/Theme.<key>
        public const string ResourcesFolder = "TileStories/Themes/";

        private static readonly Dictionary<string, ThemeAsset> Loaded = new();
        private static readonly Dictionary<string, ThemeTable> Tables = new();

        // The theme asset `key` names, or null when Resources holds none
        public static ThemeAsset Load(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (Loaded.TryGetValue(key, out var theme) && theme != null) return theme;
            theme = Resources.Load<ThemeAsset>(ResourcesFolder + "Theme." + key);
            Loaded[key] = theme;
            return theme;
        }

        // The theme's table, built once per key (the look's classes and the resolvers read it)
        public static ThemeTable TableOf(ThemeAsset theme)
        {
            if (theme == null) return null;
            if (!Tables.TryGetValue(theme.Key, out var t) || t == null) Tables[theme.Key] = t = theme.ToTable();
            return t;
        }

        // Mark a screen's root with the default theme in the look shown now; it follows every later change
        public static void Apply(VisualElement root)
        {
            var theme = Load(DefaultThemeKey);
            Debug.Assert(theme != null, "[Theme] no Resources/" + ResourcesFolder + "Theme." + DefaultThemeKey + ": the screen gets no colours");
            if (theme == null) return;
            Mark(root, ClassesNow(theme));
            if (!Marked.Contains(root)) Marked.Add(root);
        }

        // Mark a root with one fixed look (a gallery's column, a print): its own style and mode, the style's own picks; it never follows
        // the app's changes
        public static void ApplyLook(VisualElement root, string style, string mode, string text = TextStepRule.Medium, bool sunBright = false)
        {
            var theme = Load(DefaultThemeKey);
            if (theme == null) return;
            Marked.Remove(root);
            Mark(root, Classes(theme, style, mode, OwnPicks(theme, style), MotionLevel.Follow, text, false, sunBright));
        }

        // Show every marked screen in `mode`, one of the default theme's modes ("" = the theme's default; an unknown mode changes nothing)
        public static void SetMode(string mode)
        {
            var theme = Load(DefaultThemeKey);
            if (theme == null || (mode.Length > 0 && theme.Mode(mode) == null)) return;
            string before = ShownMode(theme);
            Mode = mode;
            Remark(theme, ShownMode(theme) != before);
        }

        // Show every marked screen in `style` ("" = the theme's first); the knobs follow the style's own options under the set picks
        public static void SetStyle(string style)
        {
            var theme = Load(DefaultThemeKey);
            if (theme == null || (style.Length > 0 && TableOf(theme).Option("style", style) == null)) return;
            bool moved = ShownStyle(theme) != (style.Length > 0 ? style : FirstStyle(theme));
            Style = style;
            Remark(theme, moved);
        }

        // Pick one knob's option over the style's own ("" = back to the style's own)
        public static void SetKnob(string knob, string option)
        {
            var theme = Load(DefaultThemeKey);
            if (theme == null || knob == "style") return;
            if (string.IsNullOrEmpty(option)) Picks.Remove(knob);
            else if (TableOf(theme).Option(knob, option) != null) Picks[knob] = option;
            else return;
            Remark(theme, true);
        }

        // The app's knob cells (AppDesignHost, a live push): each knob's option for the shown style and mode, an empty cell the style's own
        public static void SetAppCells(IReadOnlyDictionary<string, List<ScopeCell>> cells)
        {
            AppCells = cells;
            Remark(Load(DefaultThemeKey), true);
        }

        // The text step (s, m, l, xl), the resolved motion level, Under Reduce Motion = Cuts, and bright light: one class each
        public static void SetText(string step) { Text = TextStepRule.TextOf(step); Remark(Load(DefaultThemeKey), false); }
        public static void SetMotion(MotionLevel level, bool reduceCut) { Motion = level; ReduceCut = reduceCut; Remark(Load(DefaultThemeKey), false); }
        public static void SetSun(bool bright)
        {
            bool moved = SunBright != bright;
            SunBright = bright;
            Remark(Load(DefaultThemeKey), moved);
        }

        // The screen's format: its classes swapped on every marked root (the look's other classes stay)
        public static void SetFormat(ScreenFormatNow now)
        {
            Format = now;
            Remark(Load(DefaultThemeKey), false);
            FormatChanged?.Invoke();
        }

        // The default theme's formats and rule (what a format host picks among); null without a theme
        public static IReadOnlyList<ScreenFormat> Formats => Load(DefaultThemeKey)?.Formats;
        public static FormatRuleSettings FormatRule => Load(DefaultThemeKey)?.FormatRule;

        // The mode every marked screen shows now: SetMode's choice, else the default theme's own ("" without a theme)
        public static string CurrentMode
        {
            get
            {
                var theme = Load(DefaultThemeKey);
                return theme != null ? ShownMode(theme) : "";
            }
        }

        // Back to a fresh domain: the theme's own look, no marked screen, no listener (StaticState.ResetAll, with no screen up)
        public static void ResetStaticState()
        {
            Mode = "";
            Style = "";
            Picks.Clear();
            AppCells = null;
            Text = TextStepRule.Medium;
            Motion = MotionLevel.Follow;
            ReduceCut = false;
            SunBright = false;
            Format = null;
            FormatChanged = null;
            ModeChanged = null;
            Marked.Clear();
            Tables.Clear();
        }

        // The classes a root carries for one look (GeneratedSheetSpec.RootClasses over the theme's table)
        public static List<string> Classes(ThemeAsset theme, string style, string mode, IReadOnlyDictionary<string, string> picks,
            MotionLevel motion, string text, bool reduceCut, bool sunBright)
        {
            var all = new Dictionary<string, string>(picks ?? new Dictionary<string, string>()) { ["style"] = style };
            return GeneratedSheetSpec.RootClasses(TableOf(theme), mode, all, motion, text, reduceCut, sunBright ? "bright" : "normal", Format?.Classes);
        }

        // A style's own option of every knob (what its look starts with)
        public static Dictionary<string, string> OwnPicks(ThemeAsset theme, string style)
        {
            var o = TableOf(theme)?.Option("style", style);
            return o != null ? new Dictionary<string, string>(o.Own) : new Dictionary<string, string>();
        }

        // The option a knob shows now on every marked screen (its pick, else the app's cell, else the style's own); "" without a theme
        public static string KnobShown(string knob)
        {
            var theme = Load(DefaultThemeKey);
            return theme != null && PicksNow(theme).TryGetValue(knob, out var v) ? v : "";
        }

        private static List<string> ClassesNow(ThemeAsset theme) =>
            Classes(theme, ShownStyle(theme), ShownMode(theme), PicksNow(theme), Motion, Text, ReduceCut, SunBright);

        // Every knob's option for the shown style and mode: the app's cells (or the style's own), the picks over them
        private static Dictionary<string, string> PicksNow(ThemeAsset theme)
        {
            string style = ShownStyle(theme), mode = ShownMode(theme);
            var picks = AppCells != null
                ? new Dictionary<string, string>(ThemeCellRule.KnobsAt(ThemeCellRule.KnobsOf(TableOf(theme)), AppCells, null)(style, mode))
                : OwnPicks(theme, style);
            foreach (var p in Picks) picks[p.Key] = p.Value;
            return picks;
        }

        private static void Remark(ThemeAsset theme, bool coloursMoved)
        {
            if (theme == null) return;
            var classes = ClassesNow(theme);
            Marked.RemoveAll(root => root.panel == null);
            foreach (var root in Marked) Mark(root, classes);
            if (coloursMoved) ModeChanged?.Invoke();
        }

        // One look on a root: the look classes it had go, the new ones come (one theme, one mode, one option per knob, never doubled)
        private static void Mark(VisualElement root, List<string> classes)
        {
            var prefixes = classes.Select(PrefixOf).Where(p => p != null).Distinct().ToList();
            foreach (string old in root.GetClasses().Where(c => c == GeneratedSheetSpec.ReduceCutClass || prefixes.Any(c.StartsWith)).ToList())
                root.RemoveFromClassList(old);
            foreach (string c in classes) root.AddToClassList(c);
        }

        // "ts-accent-cobalt" -> "ts-accent-": the class's family, what a new look replaces
        private static string PrefixOf(string c)
        {
            if (c == AppClass || c == GeneratedSheetSpec.ReduceCutClass) return null;
            int dash = c.IndexOf('-', 3);
            return dash > 0 ? c.Substring(0, dash + 1) : null;
        }

        private static string FirstStyle(ThemeAsset theme) => TableOf(theme)?.Styles.FirstOrDefault() ?? "";
        private static string ShownStyle(ThemeAsset theme) => Style.Length > 0 ? Style : FirstStyle(theme);
        // The mode marked roots carry: the one SetMode chose, else the theme's default
        private static string ShownMode(ThemeAsset theme) => Mode.Length > 0 ? Mode : theme.DefaultMode;

        // The resolver of the look `from` sits under: its nearest .ts-app ancestor's theme, mode and knob options. False outside a marked
        // root, or when that root names a theme or mode that does not exist
        public static bool TryResolverFor(VisualElement from, out ThemeResolver resolver)
        {
            resolver = null;
            for (var e = from; e != null; e = e.parent)
            {
                if (!e.ClassListContains(AppClass)) continue;
                string themeKey = null, mode = null;
                var options = new List<string>();
                foreach (string c in e.GetClasses())
                {
                    if (c.StartsWith(ThemeClassPrefix)) themeKey = c.Substring(ThemeClassPrefix.Length);
                    else if (c.StartsWith(ModeClassPrefix)) mode = c.Substring(ModeClassPrefix.Length);
                    else if (c.StartsWith("ts-")) options.Add(c.Substring(3));
                }
                var theme = Load(themeKey);
                resolver = theme != null && mode != null ? theme.ResolverFor(mode, options) : null;
                return resolver != null;
            }
            return false;
        }
    }
}
