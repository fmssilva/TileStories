using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Marks a screen's root with the app's look: the root classes of the ONE generated sheet (GeneratedSheetSpec.RootClasses) -- ts-app,
    // ts-theme-<key>, ts-mode-<mode>, ts-style-<the style the shown Theme wears>, one ts-<knob>-<option> per knob, ts-sun-<state>,
    // ts-text-<step>, the material's classes (ts-glass-*, ts-touch-*, ts-frames-gen), ts-reduce-cut -- so every element
    // under the root inherits the look's tokens. Every UIDocument host calls Apply on its root as it builds (PoiCardHost, SearchUIHost,
    // ZoomControlView, the galleries); C# reads the theme an element sits under through TryResolverFor. A change (mode, style, a knob,
    // text size, motion, bright light) swaps classes on every marked root: no rebuild, every var() re-resolves on the next style pass;
    // what C# painted from the theme (NavTint) repaints on ModeChanged.
    public static class ThemeController
    {
        // The mode every marked screen shows ("" = the theme's own default, until a host picks one through SetMode)
        public static string Mode { get; private set; } = "";

        // The Theme every marked screen shows (Premium, Playful; "" = the theme's first Theme): it wears one style of the catalogue
        public static string Theme { get; private set; } = "";

        // The knob picks over the style's own (a wall's or the visitor's), the text step, the motion level, Cuts, bright light
        private static readonly Dictionary<string, string> Picks = new();
        // The app's knob cells (app/design.json: Theme x Mode per knob; null = each style's own), under the picks above
        private static IReadOnlyDictionary<string, List<ScopeCell>> AppCells;
        // The wall's own Theme -> style map (app/design.json themes; empty = the theme asset's): laid over every table TableOf builds
        private static readonly Dictionary<string, string> ThemeStyles = new();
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

        // The app's part options (U-CL K10, KIT-32/C1-10: the one mechanism for a kit part's look option, app/design.json components): name
        // -> value, carried by every marked root as ts-opt-<name>-<value>; a part reads its own through PartOption(el, name) (KitOptions)
        private static readonly Dictionary<string, string> PartPicks = new();
        public const string PartOptionPrefix = "ts-opt-";

        // Raised after the app's part options changed: a host whose drawing keys on one redraws
        public static event System.Action PartOptionsChanged;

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
            if (!Tables.TryGetValue(theme.Key, out var t) || t == null)
            {
                Tables[theme.Key] = t = theme.ToTable();
                t.Wear(ThemeStyles);
            }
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

        // Mark a root with one fixed look (a gallery's column, a print): a Theme and mode, its style's own picks; it never follows the
        // app's changes
        // (its part options: `partOptions`, else the app's)
        public static void ApplyLook(VisualElement root, string themeKey, string mode, string text = TextStepRule.Medium, bool sunBright = false,
            IReadOnlyDictionary<string, string> partOptions = null)
        {
            var theme = Load(DefaultThemeKey);
            if (theme == null) return;
            Marked.Remove(root);
            var classes = Classes(theme, themeKey, mode, OwnPicks(theme, themeKey), MotionLevel.Follow, text, false, sunBright);
            classes.AddRange(PartClasses(partOptions ?? PartPicks));
            Mark(root, classes);
        }

        // The app's part options (AppDesignHost, a live push; a gallery): every name -> value at once (null or "" values = the part's
        // default); every marked root re-marked
        public static void SetPartOptions(IEnumerable<KeyValuePair<string, string>> options)
        {
            var now = (options ?? Enumerable.Empty<KeyValuePair<string, string>>()).Where(kv => !string.IsNullOrEmpty(kv.Value)).ToList();
            if (now.Count == PartPicks.Count && now.All(kv => PartPicks.TryGetValue(kv.Key, out var v) && v == kv.Value)) return;
            PartPicks.Clear();
            foreach (var kv in now) PartPicks[kv.Key] = kv.Value;
            Remark(Load(DefaultThemeKey), false);
            PartOptionsChanged?.Invoke();
        }

        // One part option of the app's, the others kept ("" = the part's default)
        public static void SetPartOption(string name, string value)
        {
            var all = new Dictionary<string, string>(PartPicks) { [name] = value };
            SetPartOptions(all);
        }

        // The app's part options now (name -> value; a gallery column starts from them)
        public static IReadOnlyDictionary<string, string> PartOptions => PartPicks;

        // The app's value of the part option `name` ("" = the part's default)
        public static string PartOption(string name) => PartPicks.TryGetValue(name, out var v) ? v : "";

        // The value of the part option `name` that `el` sits under: its nearest .ts-app root's ts-opt-<name>-* class (a gallery column may
        // differ from the app); the app's outside a marked root ("" = the part's default)
        public static string PartOption(VisualElement el, string name)
        {
            string prefix = PartOptionPrefix + name + "-";
            for (var e = el; e != null; e = e.parent)
            {
                if (!e.ClassListContains(AppClass)) continue;
                foreach (string c in e.GetClasses())
                    if (c.StartsWith(prefix)) return c.Substring(prefix.Length);
                return "";
            }
            return PartOption(name);
        }

        private static IEnumerable<string> PartClasses(IEnumerable<KeyValuePair<string, string>> options) =>
            options.Where(kv => !string.IsNullOrEmpty(kv.Value)).OrderBy(kv => kv.Key, System.StringComparer.Ordinal)
                .Select(kv => PartOptionPrefix + kv.Key + "-" + kv.Value);

        // Show every marked screen in `mode`, one of the default theme's modes ("" = the theme's default; an unknown mode changes nothing)
        public static void SetMode(string mode)
        {
            var theme = Load(DefaultThemeKey);
            if (theme == null || (mode.Length > 0 && theme.Mode(mode) == null)) return;
            string before = ShownMode(theme);
            Mode = mode;
            Remark(theme, ShownMode(theme) != before);
        }

        // Show every marked screen in the Theme `themeKey` ("" = the theme's first); the knobs follow its style's own options under the set picks
        public static void SetTheme(string themeKey)
        {
            var theme = Load(DefaultThemeKey);
            if (theme == null || (themeKey.Length > 0 && TableOf(theme).StyleOfTheme(themeKey) == null)) return;
            bool moved = ShownTheme(theme) != (themeKey.Length > 0 ? themeKey : FirstTheme(theme));
            Theme = themeKey;
            Remark(theme, moved);
        }

        // The style the shown Theme wears (glass, balloons; "" without a theme): what a style's defaults are read by (the effects' roles)
        public static string StyleShown
        {
            get
            {
                var theme = Load(DefaultThemeKey);
                return theme != null ? TableOf(theme).StyleOf(ShownTheme(theme)) : "";
            }
        }

        public const string StyleClassPrefix = "ts-style-";
        public const string PlayfulStyle = "balloons";

        // The style `el` sits under: its nearest ts-style-* class ("" outside a marked root)
        public static string StyleOf(VisualElement el)
        {
            for (var e = el; e != null; e = e.parent)
                foreach (string c in e.GetClasses())
                    if (c.StartsWith(StyleClassPrefix)) return c.Substring(StyleClassPrefix.Length);
            return "";
        }

        // Whether `el` sits under Playful (U-CL K10, C2-6/G9: the one style query)
        public static bool IsPlayful(VisualElement el) => StyleOf(el) == PlayfulStyle;

        // The theme asset `el` sits under (its nearest .ts-app root's ts-theme-* key), else the app's (C2-14: read the element's own theme)
        public static ThemeAsset AssetFor(VisualElement el)
        {
            for (var e = el; e != null; e = e.parent)
            {
                if (!e.ClassListContains(AppClass)) continue;
                foreach (string c in e.GetClasses())
                    if (c.StartsWith(ThemeClassPrefix)) return Load(c.Substring(ThemeClassPrefix.Length)) ?? Load(DefaultThemeKey);
                break;
            }
            return Load(DefaultThemeKey);
        }

        // Whether `el` sits under the dark mode (its nearest ts-mode-* class; C2-5: the one dark flag)
        public static bool IsDark(VisualElement el)
        {
            for (var e = el; e != null; e = e.parent)
                foreach (string c in e.GetClasses())
                    if (c.StartsWith(ModeClassPrefix)) return c.Substring(ModeClassPrefix.Length) == ThemeMode.DarkKey;
            return false;
        }

        // Whether the shown Theme wears Playful (no element: the app's look)
        public static bool IsPlayful() => StyleShown == PlayfulStyle;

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

        // The style each Theme wears on this wall (AppDesignHost, a live push: app/design.json themes; null or an empty pick = the theme
        // asset's): the tables are rebuilt with it, every marked root re-marked
        public static void SetThemeStyles(IEnumerable<KeyValuePair<string, string>> styles)
        {
            var now = (styles ?? Enumerable.Empty<KeyValuePair<string, string>>()).Where(kv => !string.IsNullOrEmpty(kv.Value)).ToList();
            if (now.Count == ThemeStyles.Count && now.All(kv => ThemeStyles.TryGetValue(kv.Key, out var v) && v == kv.Value)) return;
            ThemeStyles.Clear();
            foreach (var kv in now) ThemeStyles[kv.Key] = kv.Value;
            Tables.Clear();
            Remark(Load(DefaultThemeKey), true);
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
            Theme = "";
            Picks.Clear();
            AppCells = null;
            ThemeStyles.Clear();
            Text = TextStepRule.Medium;
            Motion = MotionLevel.Follow;
            ReduceCut = false;
            SunBright = false;
            Format = null;
            PartPicks.Clear();
            PartOptionsChanged = null;
            FormatChanged = null;
            ModeChanged = null;
            Marked.Clear();
            Tables.Clear();
        }

        // The classes a root carries for one look (GeneratedSheetSpec.RootClasses over the theme's table): the Theme's style as ts-style-*
        public static List<string> Classes(ThemeAsset theme, string themeKey, string mode, IReadOnlyDictionary<string, string> picks,
            MotionLevel motion, string text, bool reduceCut, bool sunBright)
        {
            var all = new Dictionary<string, string>(picks ?? new Dictionary<string, string>()) { ["style"] = TableOf(theme).StyleOf(themeKey) };
            return GeneratedSheetSpec.RootClasses(TableOf(theme), mode, all, motion, text, reduceCut, sunBright ? "bright" : "normal", Format?.Classes);
        }

        // A Theme's own option of every knob (its style's: what its look starts with)
        public static Dictionary<string, string> OwnPicks(ThemeAsset theme, string themeKey)
        {
            var o = TableOf(theme)?.StyleOfTheme(themeKey);
            return o != null ? new Dictionary<string, string>(o.Own) : new Dictionary<string, string>();
        }

        // The option a knob shows now on every marked screen (its pick, else the app's cell, else the style's own); "" without a theme
        public static string KnobShown(string knob)
        {
            var theme = Load(DefaultThemeKey);
            return theme != null && PicksNow(theme).TryGetValue(knob, out var v) ? v : "";
        }

        private static List<string> ClassesNow(ThemeAsset theme)
        {
            var classes = Classes(theme, ShownTheme(theme), ShownMode(theme), PicksNow(theme), Motion, Text, ReduceCut, SunBright);
            classes.AddRange(PartClasses(PartPicks));
            return classes;
        }

        // Every knob's option for the shown Theme and mode: the app's cells (or its style's own), the picks over them
        private static Dictionary<string, string> PicksNow(ThemeAsset theme)
        {
            string shown = ShownTheme(theme), mode = ShownMode(theme);
            var picks = AppCells != null
                ? new Dictionary<string, string>(ThemeCellRule.KnobsAt(ThemeCellRule.KnobsOf(TableOf(theme)), AppCells, null)(shown, mode))
                : OwnPicks(theme, shown);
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
            var prefixes = classes.Select(PrefixOf).Where(p => p != null).Concat(GeneratedSheetSpec.MaterialClassPrefixes).Append(PartOptionPrefix)
                .Distinct().ToList();
            foreach (string old in root.GetClasses().Where(c => c == GeneratedSheetSpec.ReduceCutClass || prefixes.Any(c.StartsWith)).ToList())
                root.RemoveFromClassList(old);
            foreach (string c in classes) root.AddToClassList(c);
            TsParts.WatchKeyFocus(root);
        }

        // "ts-accent-cobalt" -> "ts-accent-": the class's family, what a new look replaces
        private static string PrefixOf(string c)
        {
            if (c == AppClass || c == GeneratedSheetSpec.ReduceCutClass) return null;
            int dash = c.IndexOf('-', 3);
            return dash > 0 ? c.Substring(0, dash + 1) : null;
        }

        private static string FirstTheme(ThemeAsset theme) => TableOf(theme)?.Themes.FirstOrDefault() ?? "";
        private static string ShownTheme(ThemeAsset theme) => Theme.Length > 0 ? Theme : FirstTheme(theme);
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
