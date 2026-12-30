// Marks a screen's root with the app's look: the sheet's root classes.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class ThemeController
    {
        public static string Mode { get; private set; } = "";

        public static string Theme { get; private set; } = "";

        private static readonly Dictionary<string, string> Picks = new();
        private static IReadOnlyDictionary<string, List<ScopeCell>> AppCells;
        private static readonly Dictionary<string, string> ThemeStyles = new();
        public static string Text { get; private set; } = TextStepRule.Medium;
        public static MotionLevel Motion { get; private set; } = MotionLevel.Follow;
        public static bool ReduceCut { get; private set; }
        public static bool SunBright { get; private set; }
        public static ScreenFormatNow Format { get; private set; }

        public static event System.Action FormatChanged;

        public static event System.Action ModeChanged;

        private static readonly Dictionary<string, string> PartPicks = new();
        public const string PartOptionPrefix = "ts-opt-";

        public static event System.Action PartOptionsChanged;
        public static event System.Action IconColourChanged;
        private static readonly Dictionary<string, bool> IconColours = new();
        private static Dictionary<string, bool> _iconDefaults;
        public static event System.Action IconLabelsChanged;
        private static readonly Dictionary<string, string> IconLabels = new();
        public static bool IconLabelsOn { get; private set; }

        private static readonly List<VisualElement> Marked = new();
        public const string AppClass = "ts-app";
        public const string ThemeClassPrefix = "ts-theme-";
        public const string ModeClassPrefix = "ts-mode-";
        public const string DefaultThemeKey = "default";
        public const string ResourcesFolder = "TileStories/Themes/";

        private static readonly Dictionary<string, ThemeAsset> Loaded = new();
        private static readonly Dictionary<string, ThemeTable> Tables = new();

        public static ThemeAsset Load(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (Loaded.TryGetValue(key, out var theme) && theme != null) return theme;
            theme = Resources.Load<ThemeAsset>(ResourcesFolder + "Theme." + key);
            Loaded[key] = theme;
            return theme;
        }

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

        public static void Apply(VisualElement root)
        {
            var theme = Load(DefaultThemeKey);
            Debug.Assert(theme != null, "[Theme] no Resources/" + ResourcesFolder + "Theme." + DefaultThemeKey + ": the screen gets no colours");
            if (theme == null) return;
            Mark(root, ClassesNow(theme));
            if (!Marked.Contains(root)) Marked.Add(root);
        }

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

        public static void SetPartOptions(IEnumerable<KeyValuePair<string, string>> options)
        {
            var now = (options ?? Enumerable.Empty<KeyValuePair<string, string>>()).Where(kv => !string.IsNullOrEmpty(kv.Value)).ToList();
            if (now.Count == PartPicks.Count && now.All(kv => PartPicks.TryGetValue(kv.Key, out var v) && v == kv.Value)) return;
            PartPicks.Clear();
            foreach (var kv in now) PartPicks[kv.Key] = kv.Value;
            Remark(Load(DefaultThemeKey), false);
            PartOptionsChanged?.Invoke();
        }

        public static void SetPartOption(string name, string value)
        {
            var all = new Dictionary<string, string>(PartPicks) { [name] = value };
            SetPartOptions(all);
        }

        public static IReadOnlyDictionary<string, string> PartOptions => PartPicks;

        public static string PartOption(string name) => PartPicks.TryGetValue(name, out var v) ? v : "";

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

        public static bool IconColourOn(string style)
        {
            if (IconColours.TryGetValue(style ?? "", out bool on)) return on;
            _iconDefaults ??= IconColoursOf(IconColourDefault.On);
            return _iconDefaults.TryGetValue(style ?? "", out on) && on;
        }

        public static Dictionary<string, bool> IconColoursOf(System.Func<string, bool> onForTheme)
        {
            var table = TableOf(Load(DefaultThemeKey));
            var byStyle = new Dictionary<string, bool>();
            foreach (string theme in IconColourDefault.Themes)
            {
                string style = table?.StyleOf(theme) ?? "";
                if (style != "") byStyle[style] = onForTheme(theme);
            }
            return byStyle;
        }

        public static void SetIconColours(IEnumerable<KeyValuePair<string, bool>> byStyle)
        {
            var now = (byStyle ?? Enumerable.Empty<KeyValuePair<string, bool>>()).ToDictionary(kv => kv.Key, kv => kv.Value);
            if (now.Count == IconColours.Count && now.All(kv => IconColours.TryGetValue(kv.Key, out bool v) && v == kv.Value)) return;
            IconColours.Clear();
            foreach (var kv in now) IconColours[kv.Key] = kv.Value;
            IconColourChanged?.Invoke();
        }

        public const string IconWordPrefix = "ic_";

        public static string IconLabel(string function)
        {
            string id = TsIcons.FunctionOf(function);
            if (!IconLabelsOn || id == "") return "";
            if (IconLabels.TryGetValue(id, out string own)) return own;
            return AppWords.Table.Has(IconWordPrefix + id) ? AppWords.Get(IconWordPrefix + id) : "";
        }

        public static void SetIconLabels(bool on, IEnumerable<KeyValuePair<string, string>> byFunction)
        {
            var now = (byFunction ?? Enumerable.Empty<KeyValuePair<string, string>>()).Where(kv => !string.IsNullOrEmpty(kv.Value))
                .GroupBy(kv => TsIcons.FunctionOf(kv.Key)).Where(g => g.Key != "").ToDictionary(g => g.Key, g => g.Last().Value);
            if (on == IconLabelsOn && now.Count == IconLabels.Count && now.All(kv => IconLabels.TryGetValue(kv.Key, out string v) && v == kv.Value)) return;
            IconLabelsOn = on;
            IconLabels.Clear();
            foreach (var kv in now) IconLabels[kv.Key] = kv.Value;
            IconLabelsChanged?.Invoke();
        }

        public static void SetMode(string mode)
        {
            var theme = Load(DefaultThemeKey);
            if (theme == null || (mode.Length > 0 && theme.Mode(mode) == null)) return;
            string before = ShownMode(theme);
            Mode = mode;
            Remark(theme, ShownMode(theme) != before);
        }

        public static void SetTheme(string themeKey)
        {
            var theme = Load(DefaultThemeKey);
            if (theme == null || (themeKey.Length > 0 && TableOf(theme).StyleOfTheme(themeKey) == null)) return;
            bool moved = ShownTheme(theme) != (themeKey.Length > 0 ? themeKey : FirstTheme(theme));
            Theme = themeKey;
            Remark(theme, moved);
        }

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

        public static string StyleOf(VisualElement el)
        {
            for (var e = el; e != null; e = e.parent)
                foreach (string c in e.GetClasses())
                    if (c.StartsWith(StyleClassPrefix)) return c.Substring(StyleClassPrefix.Length);
            return "";
        }

        public static bool IsPlayful(VisualElement el) => StyleOf(el) == PlayfulStyle;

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

        public static bool IsDark(VisualElement el)
        {
            for (var e = el; e != null; e = e.parent)
                foreach (string c in e.GetClasses())
                    if (c.StartsWith(ModeClassPrefix)) return c.Substring(ModeClassPrefix.Length) == ThemeMode.DarkKey;
            return false;
        }

        public static bool IsPlayful() => StyleShown == PlayfulStyle;

        public static void SetKnob(string knob, string option)
        {
            var theme = Load(DefaultThemeKey);
            if (theme == null || knob == "style") return;
            if (string.IsNullOrEmpty(option)) Picks.Remove(knob);
            else if (TableOf(theme).Option(knob, option) != null) Picks[knob] = option;
            else return;
            Remark(theme, true);
        }

        public static void SetThemeStyles(IEnumerable<KeyValuePair<string, string>> styles)
        {
            var now = (styles ?? Enumerable.Empty<KeyValuePair<string, string>>()).Where(kv => !string.IsNullOrEmpty(kv.Value)).ToList();
            if (now.Count == ThemeStyles.Count && now.All(kv => ThemeStyles.TryGetValue(kv.Key, out var v) && v == kv.Value)) return;
            ThemeStyles.Clear();
            foreach (var kv in now) ThemeStyles[kv.Key] = kv.Value;
            Tables.Clear();
            Remark(Load(DefaultThemeKey), true);
        }

        public static void SetAppCells(IReadOnlyDictionary<string, List<ScopeCell>> cells)
        {
            AppCells = cells;
            Remark(Load(DefaultThemeKey), true);
        }

        public static void SetText(string step) { Text = TextStepRule.TextOf(step); Remark(Load(DefaultThemeKey), false); }
        public static event System.Action MotionChanged;

        public static void SetMotion(MotionLevel level, bool reduceCut)
        {
            bool moved = Motion != level || ReduceCut != reduceCut;
            Motion = level;
            ReduceCut = reduceCut;
            Remark(Load(DefaultThemeKey), false);
            if (moved) MotionChanged?.Invoke();
        }
        public static void SetSun(bool bright)
        {
            bool moved = SunBright != bright;
            SunBright = bright;
            Remark(Load(DefaultThemeKey), moved);
        }

        public static void SetFormat(ScreenFormatNow now)
        {
            Format = now;
            Remark(Load(DefaultThemeKey), false);
            FormatChanged?.Invoke();
        }

        public static IReadOnlyList<ScreenFormat> Formats => Load(DefaultThemeKey)?.Formats;
        public static FormatRuleSettings FormatRule => Load(DefaultThemeKey)?.FormatRule;

        public static string CurrentMode
        {
            get
            {
                var theme = Load(DefaultThemeKey);
                return theme != null ? ShownMode(theme) : "";
            }
        }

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
            IconColours.Clear();
            _iconDefaults = null;
            IconColourChanged = null;
            IconLabels.Clear();
            IconLabelsOn = false;
            IconLabelsChanged = null;
            FormatChanged = null;
            ModeChanged = null;
            MotionChanged = null;
            Marked.Clear();
            Tables.Clear();
        }

        public static List<string> Classes(ThemeAsset theme, string themeKey, string mode, IReadOnlyDictionary<string, string> picks,
            MotionLevel motion, string text, bool reduceCut, bool sunBright)
        {
            var all = new Dictionary<string, string>(picks ?? new Dictionary<string, string>()) { ["style"] = TableOf(theme).StyleOf(themeKey) };
            return GeneratedSheetSpec.RootClasses(TableOf(theme), mode, all, motion, text, reduceCut, sunBright ? "bright" : "normal", Format?.Classes);
        }

        public static Dictionary<string, string> OwnPicks(ThemeAsset theme, string themeKey)
        {
            var o = TableOf(theme)?.StyleOfTheme(themeKey);
            return o != null ? new Dictionary<string, string>(o.Own) : new Dictionary<string, string>();
        }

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
            if (!coloursMoved) return;
            foreach (var root in Marked) root.Query<TsVolume>().ForEach(v => v.Recolour());
            ModeChanged?.Invoke();
        }

        private static void Mark(VisualElement root, List<string> classes)
        {
            var prefixes = classes.Select(PrefixOf).Where(p => p != null).Concat(GeneratedSheetSpec.MaterialClassPrefixes).Append(PartOptionPrefix)
                .Distinct().ToList();
            foreach (string old in root.GetClasses().Where(c => c == GeneratedSheetSpec.ReduceCutClass || prefixes.Any(c.StartsWith)).ToList())
                root.RemoveFromClassList(old);
            foreach (string c in classes) root.AddToClassList(c);
            TsParts.WatchKeyFocus(root);
        }

        private static string PrefixOf(string c)
        {
            if (c == AppClass || c == GeneratedSheetSpec.ReduceCutClass) return null;
            int dash = c.IndexOf('-', 3);
            return dash > 0 ? c.Substring(0, dash + 1) : null;
        }

        private static string FirstTheme(ThemeAsset theme) => TableOf(theme)?.Themes.FirstOrDefault() ?? "";
        private static string ShownTheme(ThemeAsset theme) => Theme.Length > 0 ? Theme : FirstTheme(theme);
        private static string ShownMode(ThemeAsset theme) => Mode.Length > 0 ? Mode : theme.DefaultMode;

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
