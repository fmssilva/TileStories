// The app's look as DATA (_3.3 R12.1, M2.0): the ONE source of every token a screen draws with -- the shared values, the card-level
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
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
        public IReadOnlyList<string> ModeKeys => modes.ConvertAll(m => m.key);

        [NonSerialized] private Dictionary<string, ThemeResolver> _resolvers;
        [NonSerialized] private ThemeResolver _sharedResolver;

        public ThemeResolver SharedResolver => _sharedResolver ??= new ThemeResolver(shared);

        public ThemeMode Mode(string modeKey) => modes.Find(m => m.key == modeKey);

        public ThemeResolver ResolverFor(string modeKey) => ResolverFor(modeKey, null);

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
            resolver = new ThemeResolver(sets.ToArray());
            _resolvers[cacheKey] = resolver;
            return resolver;
        }

#if UNITY_EDITOR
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

        public static Color ColourOf(string css)
        {
            var c = ThemeTableRule.Rgba(css) ?? throw new System.ArgumentException("'" + css + "' is not a colour");
            return new Color((float)(c[0] / 255.0), (float)(c[1] / 255.0), (float)(c[2] / 255.0), (float)c[3]);
        }

        private void OnValidate() => ForgetResolvers();

        public void ForgetResolvers() { _resolvers = null; _sharedResolver = null; }

        private void Reset()
        {
            formats = ScreenFormats.Defaults();
            formatRule = new FormatRuleSettings();
        }
    }

    [Serializable]
    public sealed class ThemeTokenSet
    {
        public List<ThemeToken<Color>> colours = new();
        public List<ThemeToken<ThemeLength>> lengths = new();
        public List<ThemeToken<float>> numbers = new();
        [Tooltip("In seconds")]
        public List<ThemeToken<float>> durations = new();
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
        [Tooltip("An element's pick (U-CL KIT-U3, AT-272): the level-1 surface and level-2 marks it wears, as words (\"raised n2 chosen +cta\"); never a value, never in USS")]
        public List<ThemeToken<string>> picks = new();

        public int Count => colours.Count + lengths.Count + numbers.Count + durations.Count + easings.Count + fontStyles.Count + tints.Count +
            shadows.Count + fadeStops.Count + gradients.Count + picks.Count;
    }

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

    [Serializable]
    public struct ThemeShadow
    {
        public List<ThemeShadowLayer> layers;
    }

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

    [Serializable]
    public struct ThemeFadeStops
    {
        public List<Vector2> stops;
    }

    [Serializable]
    public struct ThemeLength
    {
        public float value;
        public ThemeLengthUnit unit;
    }

    public enum ThemeLengthUnit { Px, Percent, Em, Deg }

    [Serializable]
    public sealed class ThemeMode
    {
        public string key;
        public ThemeTokenSet tokens = new();

        public const string DarkKey = "dark";
        public bool IsDark => key == DarkKey;
    }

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

    [Serializable]
    public struct ThemeKnobOwn
    {
        public string knob;
        public string option;
    }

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

    [Serializable]
    public struct ThemeEffectRole
    {
        public string role;
        public string preset;
    }

    [Serializable]
    public struct ThemeOfStyle
    {
        public string theme;
        public string style;
    }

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
