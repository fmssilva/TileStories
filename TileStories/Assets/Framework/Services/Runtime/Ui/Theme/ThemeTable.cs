using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The kinds of a theme token, in the order every set lays and writes them (the Lab's THEME_KINDS). Colours, lengths, numbers,
    // durations and easings go into the ThemeAsset and the sheet; tints are numbers C# reads (FamilyTint); shadows and the gradient
    // are recipes Unity builds as tinted sprites (their Lab geometry is Lab-only).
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

    // Where a token stands against Unity's ThemeAsset (the Lab's flags): Unity's own; an approved addition (proposed: true); an
    // addition awaiting the developer (awaiting: true, the 20 the M2.0 gate approves); a value the developer approved over Unity's
    // (proposed: "developer ..., call n")
    public enum TokenState
    {
        Unity,
        Approved,
        Awaiting,
        DeveloperApproved,
    }

    // One token: its name (--ts-...), its kind, its value as the Lab writes it ("#RRGGBB" or "#RRGGBB@alpha", "16px", "0.22s",
    // "ease-out-cubic", a number, or a role: another token's name), where it stands, and whether it is Lab-only (a shadow's
    // geometry, the layers: never in the ThemeAsset or the sheet)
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

        // A role: its value names another token ("--ts-line"), resolved like the browser's var()
        public bool IsRole => ThemeTableRule.RefOf(Value) != null;
    }

    // One set of tokens (the shared values, a mode's, an option's), kept in the order they were added
    public sealed class TokenSet
    {
        private readonly List<TokenDef> tokens = new List<TokenDef>();

        public IReadOnlyList<TokenDef> All => tokens;

        public void Add(TokenDef token) => tokens.Add(token);

        // The set laid in the Lab's order: kind by kind, each kind in the order it was added (themeRule, themeResolve's lay)
        public IEnumerable<TokenDef> InOrder() =>
            Enum.GetValues(typeof(TokenKind)).Cast<TokenKind>().SelectMany(k => tokens.Where(t => t.Kind == k));

        public TokenDef Find(string name) => tokens.FirstOrDefault(t => t.Name == name);

        public bool Empty => tokens.Count == 0;
    }

    // A mode's tokens (light, dark)
    public sealed class ThemeModeSet
    {
        public readonly string Key;
        public readonly TokenSet Tokens = new TokenSet();

        public ThemeModeSet(string key) => Key = key ?? "";
    }

    // The type's font keys (Unity's ThemeType; the Lab's D.theme.type): a style option may lay its own display face (Playful's Fredoka)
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

    // One option of a knob (Unity's ThemeKnobOption): the values it lays over the theme's, shared and per mode; the motion knob's
    // Reduced option also holds its cut set (Under Reduce Motion = Cuts); a style option holds its own option of every other knob
    // (what a new cell of that style starts with and an empty one shows) and may lay its own display face
    public sealed class KnobOptionDef
    {
        public readonly string Knob;
        public readonly string Option;
        // a style's own set of an option ("" for the option's own): the Lab's sun "bright" for Playful; the sheet writes it under .ts-style-<s>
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

        // A mode's set of this option, made when absent
        public TokenSet ModeSet(string mode)
        {
            var m = Modes.FirstOrDefault(x => x.Key == mode);
            if (m == null) Modes.Add(m = new ThemeModeSet(mode));
            return m.Tokens;
        }

        public TokenSet ModeOrNull(string mode) => Modes.FirstOrDefault(x => x.Key == mode)?.Tokens;
    }

    // The theme as data (the Lab's D.theme, the ThemeAsset's shape plus the kinds it lacks): the shared values, the card-level
    // metrics (CardTokens.uss), one set per mode, the knobs' options and the type. What the generator (GeneratedSheetSpec), the
    // parity test (ThemeTableRule) and the cells (ThemeCellRule) read.
    public sealed class ThemeTable
    {
        // The knobs, in the order their options are laid (base -> look -> the others): the Lab's THEME_KNOBS
        public static readonly string[] KnobOrder =
            { "style", "accent", "roundness", "density", "glass", "motion", "edges", "cards", "shadows", "focus", "depth", "voice", "motif", "buttons", "wobble" };

        // The light states: not knobs (no cell, no scope slot), set on the root from what the camera sees (round L1c: "sun", class
        // ts-sun-normal or ts-sun-bright, from BrightLightRule); laid after the knobs: the Lab's THEME_STATES
        public static readonly string[] StateOrder = { "sun" };

        public readonly string Key;
        public readonly string DefaultMode;
        public readonly TokenSet Shared = new TokenSet();
        public readonly TokenSet Card = new TokenSet();
        public readonly List<ThemeModeSet> Modes = new List<ThemeModeSet>();
        public readonly List<KnobOptionDef> Knobs = new List<KnobOptionDef>();
        public ThemeTypeDef Type = new ThemeTypeDef("");
        // The screen's formats and their rule (ScreenFormatRule); none on a table that is not a ThemeAsset's (the Lab's own)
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

        // One knob's options, in the table's order
        public IReadOnlyList<KnobOptionDef> Options(string knob) => Knobs.Where(o => o.Knob == knob).ToList();

        public KnobOptionDef Option(string knob, string option) => Knobs.FirstOrDefault(o => o.Knob == knob && o.Option == option && o.Style == "");

        // The style options (the scope's Style dimension) and the modes (its Mode dimension), each read from here, never copied
        public IReadOnlyList<string> Styles => Options("style").Select(o => o.Option).ToList();
        public IReadOnlyList<string> ModeKeys => Modes.Select(m => m.Key).ToList();
    }

    // A design cell's declaration (a theme knob, a component option, a screen's design field such as On tap's Line): its path, its
    // name in the Editor, its closed options, and each style's own option (what that style's new cell starts with and its empty cell
    // shows: Premium Straight, Playful Spring). A design field varies by Style x Mode only (call 37 a).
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

    // Where a resolved cell's value came from
    public enum CellSource
    {
        // the wall's cell (the wall declares the slot)
        Wall,
        // the app's cell
        App,
        // the style's own option (the cell is empty, or holds no option of the knob)
        StyleOwn,
        // nothing: the style declares none and the cell is empty
        None,
    }

    // One knob's value for one style x mode, resolved: the value, where it came from, and the cell's value when it named no option
    // (the Editor's warning names it)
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
