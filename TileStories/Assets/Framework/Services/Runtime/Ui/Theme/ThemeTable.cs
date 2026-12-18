// The kinds of a theme token, in the order every set lays and writes them (the Lab's THEME_KINDS).
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    public enum TokenKind
    {
        Colours,
        Lengths,
        Numbers,
        Durations,
        Easings,
        Tints,
        Shadows,
        Gradients,
    }

    public enum TokenState
    {
        Unity,
        Approved,
        Awaiting,
        DeveloperApproved,
    }

    public sealed class TokenDef
    {
        public readonly string Name;
        public readonly TokenKind Kind;
        public readonly string Value;
        public readonly TokenState State;
        public readonly bool LabOnly;

        public TokenDef(string name, TokenKind kind, string value, TokenState state = TokenState.Unity, bool labOnly = false)
        {
            Name = name ?? "";
            Kind = kind;
            Value = value ?? "";
            State = state;
            LabOnly = labOnly;
        }

        public bool IsRole => ThemeTableRule.RefOf(Value) != null;
    }

    public sealed class TokenSet
    {
        private readonly List<TokenDef> tokens = new List<TokenDef>();

        public IReadOnlyList<TokenDef> All => tokens;

        public void Add(TokenDef token) => tokens.Add(token);

        public IEnumerable<TokenDef> InOrder() =>
            Enum.GetValues(typeof(TokenKind)).Cast<TokenKind>().SelectMany(k => tokens.Where(t => t.Kind == k));

        public TokenDef Find(string name) => tokens.FirstOrDefault(t => t.Name == name);

        public bool Empty => tokens.Count == 0;
    }

    public sealed class ThemeModeSet
    {
        public readonly string Key;
        public readonly TokenSet Tokens = new TokenSet();

        public ThemeModeSet(string key) => Key = key ?? "";
    }

    public sealed class ThemeTypeDef
    {
        public readonly string DisplayFont;
        public readonly int DisplayWeight;
        public readonly string BodyFont;
        public readonly string BodyMediumFont;
        public readonly string BodyBoldFont;

        public ThemeTypeDef(string displayFont, int displayWeight = 0, string bodyFont = "", string bodyMediumFont = "", string bodyBoldFont = "")
        {
            DisplayFont = displayFont ?? "";
            DisplayWeight = displayWeight;
            BodyFont = bodyFont ?? "";
            BodyMediumFont = bodyMediumFont ?? "";
            BodyBoldFont = bodyBoldFont ?? "";
        }
    }

    public class KnobOptionDef
    {
        public readonly string Knob;
        public readonly string Option;
        public readonly string Style;
        public readonly TokenState State;
        public readonly TokenSet Shared = new TokenSet();
        public readonly List<ThemeModeSet> Modes = new List<ThemeModeSet>();
        public TokenSet Cut;
        public readonly Dictionary<string, string> Own = new Dictionary<string, string>();
        public ThemeTypeDef Type;

        public KnobOptionDef(string knob, string option, TokenState state = TokenState.Unity, string style = "")
        {
            Knob = knob ?? "";
            Option = option ?? "";
            Style = style ?? "";
            State = state;
        }

        public TokenSet ModeSet(string mode)
        {
            var m = Modes.FirstOrDefault(x => x.Key == mode);
            if (m == null) Modes.Add(m = new ThemeModeSet(mode));
            return m.Tokens;
        }

        public TokenSet ModeOrNull(string mode) => Modes.FirstOrDefault(x => x.Key == mode)?.Tokens;
    }

    public sealed class StyleDef : KnobOptionDef
    {
        public readonly string Name;
        public readonly string Base;
        public readonly string Material;
        public readonly TokenSet Palette = new TokenSet();

        public StyleDef(string key, string name, string baseStyle = "", string material = "", TokenState state = TokenState.Unity)
            : base("style", key, state)
        {
            Name = name ?? "";
            Base = baseStyle ?? "";
            Material = material ?? "";
        }
    }

    public sealed class MaterialDef
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string Class;
        public readonly bool Glass;
        public readonly List<MaterialOptionDef> Options = new List<MaterialOptionDef>();

        public MaterialDef(string key, string name, string cls = "", bool glass = false)
        {
            Key = key ?? "";
            Name = name ?? "";
            Class = cls ?? "";
            Glass = glass;
        }

        public string Opt(string key) => Options.FirstOrDefault(o => o.Key == key)?.Value ?? "";
    }

    public sealed class MaterialOptionDef
    {
        public readonly string Key;
        public readonly string Name;
        public readonly IReadOnlyList<string> Values;
        public readonly string Value;

        public MaterialOptionDef(string key, string name, IEnumerable<string> values, string value)
        {
            Key = key ?? "";
            Name = name ?? "";
            Values = (values ?? Enumerable.Empty<string>()).ToList();
            Value = value ?? "";
        }
    }

    public sealed class ThemeTable
    {
        public static readonly string[] KnobOrder =
            { "style", "accent", "roundness", "density", "motion", "edges", "shadows", "focus", "depth", "voice", "motif", "buttons", "wobble" };

        public static readonly string[] StateOrder = { "sun" };

        public readonly string Key;
        public readonly string DefaultMode;
        public readonly TokenSet Shared = new TokenSet();
        public readonly TokenSet Card = new TokenSet();
        public readonly List<ThemeModeSet> Modes = new List<ThemeModeSet>();
        public readonly List<KnobOptionDef> Knobs = new List<KnobOptionDef>();
        public readonly List<StyleDef> StyleDefs = new List<StyleDef>();
        public readonly List<KeyValuePair<string, string>> ThemeStyles = new List<KeyValuePair<string, string>>();
        public readonly List<MaterialDef> Materials = new List<MaterialDef>();
        public readonly List<ThemeHandLine> HandLines = new List<ThemeHandLine>();
        public ThemeTypeDef Type = new ThemeTypeDef("");
        public readonly List<ScreenFormat> Formats = new List<ScreenFormat>();
        public FormatRuleSettings FormatRule = new FormatRuleSettings();

        public ThemeTable(string key, string defaultMode)
        {
            Key = key ?? "";
            DefaultMode = defaultMode ?? "";
        }

        public TokenSet AddMode(string key)
        {
            var m = new ThemeModeSet(key);
            Modes.Add(m);
            return m.Tokens;
        }

        public KnobOptionDef AddOption(string knob, string option, string flags = "", string style = "")
        {
            var o = new KnobOptionDef(knob, option, (flags ?? "").Contains("a") ? TokenState.Approved : TokenState.Unity, style);
            Knobs.Add(o);
            return o;
        }

        public TokenSet ModeOrNull(string mode) => Modes.FirstOrDefault(m => m.Key == mode)?.Tokens;

        public IReadOnlyList<KnobOptionDef> Options(string knob) =>
            knob == "style" ? StyleDefs.Cast<KnobOptionDef>().ToList() : Knobs.Where(o => o.Knob == knob).ToList();

        public KnobOptionDef Option(string knob, string option) =>
            knob == "style" ? Style(option) : Knobs.FirstOrDefault(o => o.Knob == knob && o.Option == option && o.Style == "");

        public StyleDef Style(string key) => StyleDefs.FirstOrDefault(s => s.Option == key);

        public string StyleOf(string theme) => ThemeStyles.FirstOrDefault(kv => kv.Key == theme).Value ?? "";

        public StyleDef StyleOfTheme(string theme) => Style(StyleOf(theme));

        public void Wear(IEnumerable<KeyValuePair<string, string>> styles)
        {
            foreach (var kv in styles ?? Enumerable.Empty<KeyValuePair<string, string>>())
            {
                int at = ThemeStyles.FindIndex(t => t.Key == kv.Key);
                if (at >= 0 && !string.IsNullOrEmpty(kv.Value) && Style(kv.Value) != null)
                    ThemeStyles[at] = new KeyValuePair<string, string>(kv.Key, kv.Value);
            }
        }

        public MaterialDef Material(string key) => Materials.FirstOrDefault(m => m.Key == key);

        public MaterialDef MaterialOf(string style)
        {
            var s = Style(style);
            for (int hops = 0; s != null && hops < 8; hops++)
            {
                if (s.Material != "") return Material(s.Material);
                s = s.Base != "" ? Style(s.Base) : null;
            }
            return Material("glass");
        }

        public IReadOnlyList<string> Styles => StyleDefs.Select(o => o.Option).ToList();
        public IReadOnlyList<string> Themes => ThemeStyles.Select(kv => kv.Key).ToList();
        public IReadOnlyList<string> ModeKeys => Modes.Select(m => m.Key).ToList();
    }

    public sealed class KnobDef
    {
        public readonly string Key;
        public readonly string Path;
        public readonly string Name;
        public readonly IReadOnlyList<string> Options;
        public readonly IReadOnlyDictionary<string, string> OwnByStyle;

        public KnobDef(string key, string path, string name, IEnumerable<string> options, IReadOnlyDictionary<string, string> ownByStyle)
        {
            Key = key ?? "";
            Path = path ?? "";
            Name = name ?? "";
            Options = (options ?? Enumerable.Empty<string>()).ToList();
            OwnByStyle = ownByStyle ?? new Dictionary<string, string>();
        }

        public bool IsOption(string value) => !string.IsNullOrEmpty(value) && Options.Contains(value);
    }

    public enum CellSource
    {
        Wall,
        App,
        StyleOwn,
        None,
    }

    public readonly struct CellValue
    {
        public readonly string Value;
        public readonly CellSource Source;
        public readonly string Unknown;

        public CellValue(string value, CellSource source, string unknown = "")
        {
            Value = value ?? "";
            Source = source;
            Unknown = unknown ?? "";
        }

        public override string ToString() => Value + " (" + Source + (Unknown != "" ? ", unknown " + Unknown : "") + ")";
    }
}
