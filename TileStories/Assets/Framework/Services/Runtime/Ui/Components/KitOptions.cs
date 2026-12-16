using System.Collections.Generic;
using System.Globalization;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // One look option of a kit part (U-CL K10, KIT-32/C1-10): its name, its values (the first the default; null = a number), read
    // through the one theme-option mechanism -- the app's pick a root class (ThemeController.PartOption), never a part's own static
    public sealed class KitOption
    {
        public readonly string Name;
        public readonly IReadOnlyList<string> Values;
        public readonly string Default;

        public KitOption(string name, IReadOnlyList<string> values, string fallback = null)
        {
            Name = name;
            Values = values;
            Default = fallback ?? values[0];
        }

        // `value` if it is one of the option's values (or a number, for a number option), else the default
        public string Valid(string value)
        {
            if (string.IsNullOrEmpty(value)) return Default;
            if (Values == null) return float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _) ? value : Default;
            foreach (string v in Values) if (v == value) return value;
            return Default;
        }

        // The value `el` sits under (its root's; the app's outside a marked root)
        public string Of(VisualElement el) => Valid(ThemeController.PartOption(el, Name));

        // The app's value (what a host keys its drawing on, a part not yet built)
        public string App => Valid(ThemeController.PartOption(Name));

        // A number option's value as a number
        public static float Number(string value) => float.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
        public static string Text(float value) => value.ToString("R", CultureInfo.InvariantCulture);
    }

    // The kit parts' look options, one table (AppDesignHost: app/design.json components -> ThemeController.SetPartOptions)
    public static class KitOptions
    {
        public static readonly KitOption Notice = new("notice", TsNotice.Looks);
        public static readonly KitOption SubRowLines = new("subrow-lines", SubRowView.LinesValues);
        public static readonly KitOption SubRowWell = new("subrow-well", SubRowView.WellLooks);
        public static readonly KitOption SubRowPeriod = new("subrow-period", SubRowView.PeriodLooks);
        public static readonly KitOption SubRowEdge = new("subrow-edge", SubRowView.EdgeLooks);
        public static readonly KitOption NavHighlight = new("nav-highlight", TsNavBar.HighlightValues);
        public static readonly KitOption NavHiLook = new("nav-hilook", TsNavBar.HiLooks);
        public static readonly KitOption NavDepth = new("nav-depth", null, KitOption.Text(TsNavBar.DepthDefault));
        public static readonly KitOption Chevron = new("chevron", TsChevron.Looks);
        public static readonly KitOption TitleWeight = new("title-weight", TsTopBar.TitleWeights);
        public static readonly KitOption LiveLight = new("live-light", LiveStateRule.Lights);
        public static readonly KitOption Aurora = new("aurora", new[] { "on", "off" });

        public static readonly IReadOnlyList<KitOption> All =
            new[] { Notice, SubRowLines, SubRowWell, SubRowPeriod, SubRowEdge, NavHighlight, NavHiLook, NavDepth, Chevron, TitleWeight, LiveLight, Aurora };

        // Only the valid values, by name (what the roots carry: an unknown value drops to the part's default)
        public static Dictionary<string, string> Valid(IEnumerable<KeyValuePair<string, string>> options)
        {
            var o = new Dictionary<string, string>();
            foreach (var kv in options)
                foreach (var k in All)
                    if (k.Name == kv.Key && !string.IsNullOrEmpty(kv.Value) && k.Valid(kv.Value) == kv.Value) o[kv.Key] = kv.Value;
            return o;
        }
    }
}
