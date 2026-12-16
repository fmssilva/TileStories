using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The app's look as DATA (_3.3 R12.1, M2.0): the ONE source of every token a screen draws with -- the shared values, the card-level
    // metrics, each mode's colours, the style catalogue (Glass, Balloons: own picks, face, palette, material), the Themes a visitor picks
    // (Premium -> Glass), the materials and their options, every knob's options (the accents, the Reduced cut set, the sun state). Readers: the Editor generates the ONE theme USS from it (ThemeUssGenerator over ThemeAssetTable.ToTable ->
    // Generated/Theme.<key>.uss, reached by every UI Toolkit panel through TileStoriesTheme.tss), and C# reads it through ThemeResolver
    // (never from a stylesheet: a custom property is only in the customStyle of the element that declares it, R8 S1). Loaded at runtime
    // by key from Resources/TileStories/Themes/Theme.<key> (ThemeController.Load). Values come from the Lab's theme.json (ThemeTableImport).
    [CreateAssetMenu(fileName = "Theme.default", menuName = "TileStories/Theme")]
    public sealed class ThemeAsset : ScriptableObject
    {
        [Tooltip("The theme's key: its root class (ts-theme-<key>) and its generated stylesheet (Generated/Theme.<key>.uss)")]
        [SerializeField] private string key = "default";

        [Tooltip("The mode a screen opens in (ts-mode-<mode>) until a wall or a visitor picks another")]
        [SerializeField] private string defaultMode = "light";

        [Tooltip("The values every mode shares: the type, space and radius scales, motion")]
        [SerializeField] private ThemeTokenSet shared = new();

        [Tooltip("The card-level metrics every component shares (radii, heights, the system edge): on the app root, beside the shared values")]
        [SerializeField] private ThemeTokenSet card = new();

        [Tooltip("One entry per mode (dark, light): that mode's colours")]
        [SerializeField] private List<ThemeMode> modes = new();

        [Tooltip("Every knob's options (accent, roundness, ... wobble) and the light states (sun): each a set of values laid over the theme's under its root class ts-<knob>-<option>")]
        [SerializeField] private List<ThemeKnobOption> knobs = new();

        [Tooltip("The style catalogue (Glass, Balloons): each laid under ts-style-<key>, with its own picks, face, palette and material")]
        [SerializeField] private List<ThemeStyle> styles = new();

        [Tooltip("The Themes a visitor picks (Premium, Playful) and the style each wears")]
        [SerializeField] private List<ThemeOfStyle> themes = new();

        [Tooltip("The named surfaces (Glass, Solid, Ink, Balloon, Paper, Wood, Brass, Photo scrim) and their options' values")]
        [SerializeField] private List<ThemeMaterial> materials = new();

        [Tooltip("The hand generator's line kinds (theme.json > hand): hand, brush, gen; each its thin and thick share of the line and its breaks")]
        [SerializeField] private List<ThemeHandLine> handLines = new();

        [Tooltip("The two type roles (display, body): font keys of the font library and the selectors that speak in the display face")]
        [SerializeField] private ThemeType type = new();

        [Tooltip("The four screen formats (phone and tablet, portrait and landscape): each one's root classes and layout tokens (ts-fmt-<id>)")]
        [SerializeField] private List<ScreenFormat> formats = ScreenFormats.Defaults();

        [Tooltip("The format rule's number: a shortest side of this many dp or more is a tablet")]
        [SerializeField] private FormatRuleSettings formatRule = new();

        public string Key => key;
        public string DefaultMode => defaultMode;
        public ThemeType Type => type;
        public IReadOnlyList<ScreenFormat> Formats => formats;
        public FormatRuleSettings FormatRule => formatRule;
        public ThemeTokenSet Shared => shared;
        public ThemeTokenSet Card => card;
        public IReadOnlyList<ThemeMode> Modes => modes;
        public IReadOnlyList<ThemeKnobOption> Knobs => knobs;
        public IReadOnlyList<ThemeStyle> Styles => styles;
        public IReadOnlyList<ThemeOfStyle> Themes => themes;
        public IReadOnlyList<ThemeMaterial> Materials => materials;
        public IReadOnlyList<ThemeHandLine> HandLines => handLines;
        // The keys of the theme's modes, in the asset's order (what ProfileRule.Mode chooses among)
        public IReadOnlyList<string> ModeKeys => modes.ConvertAll(m => m.key);

        // Built once per look on first use; an edit in the Inspector drops them (OnValidate)
        [NonSerialized] private Dictionary<string, ThemeResolver> _resolvers;
        [NonSerialized] private ThemeResolver _sharedResolver;

        // The shared set alone (U-CL K9b): what a pure kit rule reads -- a value the same in every style, mode and knob (KitTheme)
        public ThemeResolver SharedResolver => _sharedResolver ??= new ThemeResolver(shared);

        // The mode named `modeKey`, or null when the theme has none
        public ThemeMode Mode(string modeKey) => modes.Find(m => m.key == modeKey);

        // The resolver of `modeKey` (a mode this theme has) with no knob laid, or null
        public ThemeResolver ResolverFor(string modeKey) => ResolverFor(modeKey, null);

        // The resolver of `modeKey` with the options `picked` names ("style-glass", "accent-cobalt", "sun-bright": a root's classes less
        // "ts-") laid over it in the Lab's order -- every palette, the shared values, the card, the mode, the style, the knobs, the light
        // states, the style's derived glass (GlassRule) -- or null when the theme has no such mode
        public ThemeResolver ResolverFor(string modeKey, IEnumerable<string> picked)
        {
            if (string.IsNullOrEmpty(modeKey)) return null;
            var mode = Mode(modeKey);
            if (mode == null) return null;
            var on = new HashSet<string>(picked ?? Enumerable.Empty<string>());
            var style = styles.Find(s => on.Contains("style-" + s.key));
            var laid = ThemeTable.KnobOrder.Concat(ThemeTable.StateOrder)
                .SelectMany(k => knobs.Where(o => o.knob == k && on.Contains(k + "-" + o.option) && (string.IsNullOrEmpty(o.style) || on.Contains("style-" + o.style))))
                .ToList();
            string cacheKey = modeKey + "|" + style?.key + "|" + string.Join(",", laid.Select(o => o.knob + "-" + o.option + "." + o.style));
            _resolvers ??= new Dictionary<string, ThemeResolver>();
            if (_resolvers.TryGetValue(cacheKey, out var resolver)) return resolver;
            var sets = styles.Select(s => s.palette).ToList();
            sets.AddRange(new[] { shared, card, mode.tokens });
            if (style != null)
            {
                sets.Add(style.shared);
                sets.Add(style.modes.Find(m => m.key == modeKey)?.tokens);
            }
            foreach (var o in laid)
            {
                sets.Add(o.shared);
                sets.Add(o.modes.Find(m => m.key == modeKey)?.tokens);
            }
            var glass = style != null ? GlassRule.At(this.ToTable(), style.key, modeKey) : null;
            if (glass != null) sets.Add(GlassSet(on.Contains("sun-bright") ? glass.Bright : glass.Css));
            resolver = new ThemeResolver(sets.ToArray());
            _resolvers[cacheKey] = resolver;
            return resolver;
        }

#if UNITY_EDITOR
        // Replace every value at once (ThemeTableImport: the Lab's theme); the key, default mode and type stay
        public void ReplaceValues(ThemeTokenSet newShared, ThemeTokenSet newCard, List<ThemeMode> newModes, List<ThemeKnobOption> newKnobs,
            List<ThemeStyle> newStyles, List<ThemeOfStyle> newThemes, List<ThemeMaterial> newMaterials, List<ThemeHandLine> newHandLines)
        {
            shared = newShared;
            card = newCard;
            modes = newModes;
            knobs = newKnobs;
            styles = newStyles;
            themes = newThemes;
            materials = newMaterials;
            handLines = newHandLines;
            _resolvers = null;
            _sharedResolver = null;
        }
#endif

        // The derived glass as a set (--ts-glass-over, --ts-glass-read and --ts-glass-tab: the one density), from the Lab's "#RRGGBB@a"
        private static ThemeTokenSet GlassSet(string css)
        {
            var colour = ColourOf(css);
            var set = new ThemeTokenSet();
            set.colours.Add(new ThemeToken<Color> { name = GlassRule.Over, value = colour });
            set.colours.Add(new ThemeToken<Color> { name = GlassRule.Read, value = colour });
            set.colours.Add(new ThemeToken<Color> { name = GlassRule.Tab, value = colour });
            return set;
        }

        public static Color ColourOf(string css)
        {
            var c = ThemeTableRule.Rgba(css) ?? throw new System.ArgumentException("'" + css + "' is not a colour");
            return new Color((float)(c[0] / 255.0), (float)(c[1] / 255.0), (float)(c[2] / 255.0), (float)c[3]);
        }

        private void OnValidate() => ForgetResolvers();

        // Forget the cached resolvers: a client that changed the asset's tokens in memory (the App tab's look study) reads them again
        public void ForgetResolvers() { _resolvers = null; _sharedResolver = null; }

        // The Inspector's Reset: the formats the framework ships
        private void Reset()
        {
            formats = ScreenFormats.Defaults();
            formatRule = new FormatRuleSettings();
        }
    }

    // One set of values, by kind: each kind is written to USS its own way (ThemeUssGenerator) and read in C# as its own type
    [Serializable]
    public sealed class ThemeTokenSet
    {
        public List<ThemeToken<Color>> colours = new();
        public List<ThemeToken<ThemeLength>> lengths = new();
        public List<ThemeToken<float>> numbers = new();
        [Tooltip("In seconds")]
        public List<ThemeToken<float>> durations = new();
        // - a closed list (UI Toolkit's own curves): a cubic-bezier() written in USS throws on every style update (_3.3 R8 S6)
        public List<ThemeToken<EasingMode>> easings = new();
        public List<ThemeToken<FontStyle>> fontStyles = new();
        [Tooltip("Shares (0-1) C# and USS read: a family's faint wash, the ring, the focus halo")]
        public List<ThemeToken<float>> tints = new();
        [Tooltip("A shadow list, typed (U-CL K9b, D-26): its layers (inset, offset, blur, spread, colour); Unity draws it as mesh bands (TsVolume), never in USS")]
        public List<ThemeToken<ThemeShadow>> shadows = new();
        [Tooltip("A fade's stops (U-CL K9b): (share of the height, alpha) pairs a drawn veil or ramp lays (TsFade), never in USS")]
        public List<ThemeToken<ThemeFadeStops>> fadeStops = new();
        [Tooltip("A gradient's colour pair as the Lab writes it: Unity draws it as a tinted sprite, never in USS")]
        public List<ThemeToken<string>> gradients = new();

        // How many tokens the set holds, of every kind
        public int Count => colours.Count + lengths.Count + numbers.Count + durations.Count + easings.Count + fontStyles.Count + tints.Count +
            shadows.Count + fadeStops.Count + gradients.Count;
    }

    // One token: its USS name (--ts-...), its value -- or a role, the name of the token it reads (written var(--x)) -- its standing
    // against the approved theme, and an optional note the generated stylesheet carries above it
    [Serializable]
    public struct ThemeToken<T>
    {
        public string name;
        public T value;
        [Tooltip("A role: the token this one reads (--ts-line); empty for a plain value")]
        public string role;
        public TokenState state;
        public string note;
    }

    // A shadow list, typed (U-CL K9b, D-26; was the Lab's text, parsed on every refresh): no layer = "none". ThemeShadowText reads and
    // writes the Lab's text, byte for byte
    [Serializable]
    public struct ThemeShadow
    {
        public List<ThemeShadowLayer> layers;
    }

    // One layer: inset or drop, its offset, blur and spread (px; `lengths` = how many the Lab wrote, 2-4), the spread a role when the Lab
    // reads a token there (var(--ts-chosen-border)); its colour -- the value of a literal, the role of a var(), and the Lab's own spelling
    [Serializable]
    public struct ThemeShadowLayer
    {
        public bool inset;
        public float x, y, blur, spread;
        public int lengths;
        public string spreadRole;
        public Color colour;
        public string colourRole;
        public string colourText;
    }

    // A fade's stops (U-CL K9b): each (x = share of the element's height, y = alpha), top to bottom
    [Serializable]
    public struct ThemeFadeStops
    {
        public List<Vector2> stops;
    }

    // A size: px, a share of the element's own size (a radius of 50% = round), or em (letter spacing: the Lab's tracking)
    [Serializable]
    public struct ThemeLength
    {
        public float value;
        public ThemeLengthUnit unit;
    }

    // Deg (U-CL K9a, AT-186): an angle, a kit part's tilt (rotate: var(--ts-tilt-...)); appended, so the asset's stored units keep their meaning
    public enum ThemeLengthUnit { Px, Percent, Em, Deg }

    // A mode (ts-mode-<key>): the values that change with it
    [Serializable]
    public sealed class ThemeMode
    {
        public string key;
        public ThemeTokenSet tokens = new();

        public const string DarkKey = "dark";
        // Whether this mode is the dark one (U-CL K10, C2-5: the one dark/light flag, from the theme, not from a colour's luminance)
        public bool IsDark => key == DarkKey;
    }

    // The theme's two faces (_3.3 R12.3): each role is a KEY of a font library, whose entry holds the TextCore asset UI Toolkit draws with.
    // Body is every panel's text (the app root inherits it); display is the text of the listed selectors (titles, headings, openers). The
    // weights: USS knows only normal / bold, so a role's other weights are reached through its UI asset's weight table, which
    // FontAtlasBuilder writes from these keys -- body: 400 regular, 500 medium, 700 bold; display: its one cut at its own weight AND at 700,
    // so a bold display title draws the real face instead of a synthesized bold on top of it
    [Serializable]
    public sealed class ThemeType
    {
        [Tooltip("The library the keys below are read from (the framework's FontLibrary)")]
        public FontKeyLibrary fontLibrary;
        [Tooltip("The display face: titles, headings, section openers")]
        public string displayFont = "fraunces_semibold";
        [Tooltip("The display face's weight (100-900): a bold display title draws this cut, never a synthesized bold")]
        public int displayWeight = 600;
        [Tooltip("The body face (400): every other text of every panel")]
        public string bodyFont = "atkinson_next_regular";
        [Tooltip("The body face at 500 (rich text font-weight=500)")]
        public string bodyMediumFont = "atkinson_next_medium";
        [Tooltip("The body face at 700: what -unity-font-style: bold draws on body text")]
        public string bodyBoldFont = "atkinson_next_bold";
        [Tooltip("The elements that speak in the display face: USS selectors under the app root (one class each)")]
        public List<string> displaySelectors = new();
    }

    // One option of a knob (knob "roundness", option "round"; knob "style", option "playful"; the state "sun", option "bright"): the
    // values it lays over the theme's, shared and per mode. A style option also names its own option of every other knob and may lay its
    // own display face; the motion knob's Reduced option holds the cut set (Under Reduce Motion = Cuts); an option of one style only
    // (the sun's bright for Playful) names that style
    [Serializable]
    public sealed class ThemeKnobOption
    {
        public string knob;
        public string option;
        [Tooltip("Laid only under this style (ts-style-<style>); empty for every style")]
        public string style = "";
        public TokenState state;
        public ThemeTokenSet shared = new();
        public List<ThemeMode> modes = new();
        [Tooltip("The motion knob's Reduced option: every duration at 0 s, under .ts-motion-reduced.ts-reduce-cut")]
        public ThemeTokenSet cut = new();
        [Tooltip("A style option: its own option of every other knob (what its look starts with, and an empty cell shows)")]
        public List<ThemeKnobOwn> own = new();
        [Tooltip("A style option's display face (a font key), laid as --ts-font-display under its class; empty: the theme's")]
        public string displayFont = "";
    }

    // One of a style's own picks: a knob and the option the style starts it on
    [Serializable]
    public struct ThemeKnobOwn
    {
        public string knob;
        public string option;
    }

    // One style of the catalogue (Glass, Balloons): its values laid under ts-style-<key>, its own picks, face, palette and material
    [Serializable]
    public sealed class ThemeStyle
    {
        public string key;
        public string name;
        [Tooltip("The style this one copies (its values under its own); empty for a root style")]
        public string @base = "";
        [Tooltip("The material its pieces wear (1.2.10); empty: its base's, else Glass")]
        public string material = "";
        public TokenState state;
        [Tooltip("Its own option of every knob (what a Theme wearing it starts with, and an empty cell shows), and data other domains declare on it")]
        public List<ThemeKnobOwn> own = new();
        [Tooltip("Its display face (a font key), laid as --ts-font-display under its class; empty: the theme's")]
        public string displayFont = "";
        [Tooltip("Its reference palette (--ts-pal-<style>-<colour>): on every root, whatever the style shown")]
        public ThemeTokenSet palette = new();
        public ThemeTokenSet shared = new();
        public List<ThemeMode> modes = new();
        [Tooltip("Its effect per role (App > 1.2.9): the library preset each of the 14 roles plays; a role missing here takes the Framework's default (EffectLibraryDefaults)")]
        public List<ThemeEffectRole> effects = new();
    }

    // One effect role of a style and the library preset it plays (EffectRoles, EffectLibrary)
    [Serializable]
    public struct ThemeEffectRole
    {
        public string role;
        public string preset;
    }

    // One Theme a visitor picks (Premium) and the style it wears (glass)
    [Serializable]
    public struct ThemeOfStyle
    {
        public string theme;
        public string style;
    }

    // One named surface and its options (App > 1.2.10 Materials)
    [Serializable]
    public sealed class ThemeMaterial
    {
        public string key;
        public string name;
        [Tooltip("Its USS class (ts-surface--glass, ts-mat-balloon); empty: drawn by its domain's own parts")]
        public string cls = "";
        [Tooltip("Glass or a copy of it: what a style may wear over the camera")]
        public bool glass;
        public List<ThemeMaterialOption> options = new();
    }

    // One option of a material: its closed values (none for a number) and its value
    [Serializable]
    public sealed class ThemeMaterialOption
    {
        public string key;
        public string name;
        public List<string> values = new();
        public string value = "";
    }

    [Serializable]
    public sealed class ThemeHandLine
    {
        public string key;
        public float lo = 1, hi = 1, breaks;
    }
}
