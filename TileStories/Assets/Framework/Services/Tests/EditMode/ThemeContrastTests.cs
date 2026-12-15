using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Tests
{
    // The measured palettes (_3.3 R12.6, D1): every pair of the theme asset that holds text or meaning, in every mode and under every accent
    // option, by arithmetic -- text >= 7:1 (WCAG AAA) on every surface it sits on, icons / borders / focus >= 4.5:1, body text APCA Lc >= 75.
    // The render half (glass, rim, scrim over a photo) is ThemeFrameSceneTests / PoiCardHeroSceneTests.
    internal static class ThemeContrastAudit
    {
        // The grounds text is drawn on: a block, a button / chip, the app ground, the chrome bar
        public static readonly string[] Surfaces = { "--ts-surface", "--ts-surface-2", "--ts-bg", "--ts-bar" };
        // Every colour a text is written in (the card's sheets: color: var(...)); accent is used as a text colour too, and the Open Row's
        // shine is the brightest colour its words take
        public static readonly string[] TextRoles = { "--ts-ink", "--ts-ink-2", "--ts-ink-3", "--ts-accent-text", "--ts-accent", "--ts-accent-shine", "--ts-correct", "--ts-wrong" };
        // The body text roles APCA judges
        public static readonly string[] BodyRoles = { "--ts-ink", "--ts-ink-2" };
        // Marks that carry meaning without words: a meaningful border, an accent outline, the status fallback rings
        public static readonly string[] MarkRoles =
            { "--ts-line", "--ts-accent", "--ts-status-0", "--ts-status-1", "--ts-status-2", "--ts-status-3", "--ts-status-4" };
        public static readonly string[] Families = { "meta", "about", "media", "guides", "stories", "ar", "play", "visit", "community", "navigation" };

        // One measured pair: what, its value, the bar it must clear
        public readonly struct Pair
        {
            public readonly string Name; public readonly float Value; public readonly float Bar;
            public Pair(string name, float value, float bar) { Name = name; Value = value; Bar = bar; }
            public bool Passes => Value >= Bar;
            public override string ToString() => $"{Name} {Value:0.00} (needs {Bar:0.#})";
        }

        // Every pair of `mode` (with `accent`'s values laid over it, or none), named "<mode>[/<accent>]: <fg> on <bg> <kind>". Read through
        // the theme's resolver, as the app reads it: a colour that is a role (a palette colour, --ts-pal-*) counts with its target's value
        public static List<Pair> Measure(ThemeAsset theme, string mode, ThemeKnobOption accent = null, bool accentFillOnly = false)
        {
            var look = theme.ResolverFor(mode, accent != null ? new[] { accent.knob + "-" + accent.option } : null);
            string tag = mode + (accent != null ? "/" + accent.option : "") + ": ";
            Assert.IsNotNull(look, tag + "the theme has the mode");
            Color C(string name) { Assert.IsTrue(look.TryColour(name, out var c), tag + "the theme defines " + name); return c; }

            var pairs = new List<Pair>();
            foreach (string ink in TextRoles.Where(r => !accentFillOnly || r != "--ts-accent"))
                foreach (string ground in Surfaces)
                    pairs.Add(new Pair(tag + ink + " on " + ground, UIAccessibility.ContrastRatio(C(ink), C(ground)),
                        accentFillOnly && ink == "--ts-accent-text" ? UIAccessibility.MinRatioNormalText : UIAccessibility.MinRatioEnhancedText));
            // - a poll's results bar tints a block: the words over it read on the blend (the project blends in LINEAR light)
            foreach (string ground in new[] { "--ts-surface", "--ts-surface-2" })
                pairs.Add(new Pair(tag + "--ts-ink on --ts-result-fill over " + ground,
                    UIAccessibility.ContrastRatio(C("--ts-ink"), LinearOver(C("--ts-result-fill"), C(ground))), UIAccessibility.MinRatioEnhancedText));
            pairs.Add(new Pair(tag + "--ts-on-accent on --ts-accent", UIAccessibility.ContrastRatio(C("--ts-on-accent"), C("--ts-accent")), UIAccessibility.MinRatioEnhancedText));
            // - the hero's words over its scrim over the WORST pixel any picture can have, pure white (P4.4b part 2: a guarantee for every
            //   picture, not a measure of today's; the render half is PoiCardHeroSceneTests' worst-pixel scan)
            foreach (string words in new[] { "--ts-on-scrim", "--ts-on-scrim-2" })
                pairs.Add(new Pair(tag + words + " on --ts-scrim-hero over white", UIAccessibility.ContrastRatio(C(words), LinearOver(C("--ts-scrim-hero"), Color.white)),
                    UIAccessibility.MinRatioEnhancedText));
            foreach (string body in BodyRoles)
                foreach (string ground in new[] { "--ts-surface", "--ts-surface-2" })
                    pairs.Add(new Pair(tag + body + " on " + ground + " APCA Lc", UIAccessibility.ApcaLc(C(body), C(ground)), 75f));
            foreach (string mark in MarkRoles.Where(r => !accentFillOnly || r != "--ts-accent"))
                foreach (string ground in new[] { "--ts-surface", "--ts-surface-2" })
                    pairs.Add(new Pair(tag + mark + " on " + ground, UIAccessibility.ContrastRatio(C(mark), C(ground)), 4.5f));
            foreach (string family in Families)
            {
                string fill = "--ts-family-" + family;
                foreach (string ground in new[] { "--ts-surface", "--ts-surface-2" })
                    pairs.Add(new Pair(tag + fill + " on " + ground, UIAccessibility.ContrastRatio(C(fill), C(ground)), 4.5f));
                pairs.Add(new Pair(tag + fill + "-ink on " + fill, UIAccessibility.ContrastRatio(C(fill + "-ink"), C(fill)), UIAccessibility.MinRatioEnhancedText));
            }
            return pairs;
        }

        // `top` (with its alpha) laid over an opaque `under`, blended in linear light as the project renders
        public static Color LinearOver(Color top, Color under) =>
            Color.Lerp(under.linear, new Color(top.r, top.g, top.b, 1f).linear, top.a).gamma;

        public static readonly string[] AccentGlyphs = { "glyph", "mark", "star", "add-mark", "ring", "rough" };

        public static List<(string File, string Selector, string Body)> UssRules()
        {
            var rules = new List<(string, string, string)>();
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.uss", SearchOption.AllDirectories).Where(f => !f.Replace('\\', '/').Contains("/Generated/")))
                {
                    string text = Regex.Replace(File.ReadAllText(f), @"/\*.*?\*/", "", RegexOptions.Singleline);
                    foreach (Match m in Regex.Matches(text, @"([^{}]+)\{([^{}]*)\}"))
                        rules.Add((f, string.Join(" ", m.Groups[1].Value.Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries)), m.Groups[2].Value));
                }
            return rules;
        }

        public static bool ColoursWithAccent(string body) => Regex.IsMatch(body, @"(?<![-\w])color\s*:\s*var\(--ts-accent\)");

        public static bool SetsColour(string body) => Regex.IsMatch(body, @"(?<![-\w])color\s*:");

        public static string ElementOf(string selector)
        {
            string last = selector.Split(' ', '>').Last(p => p.Length > 0).Split('.').Last(p => p.Length > 0).Split(':')[0];
            int at = last.LastIndexOf("__", System.StringComparison.Ordinal);
            return at >= 0 ? last.Substring(at + 2) : last.StartsWith("ts-") ? last.Substring(3) : last;
        }

        // The theme's accent options (knob "accent")
        public static List<ThemeKnobOption> Accents(ThemeAsset theme) => theme.Knobs.Where(k => k.knob == "accent").ToList();
    }

    [Category("Services")]
    public class ThemeContrastTests
    {
        private const string AssetPath = FrameworkPaths.ThemeDefaultAsset;

        private static ThemeAsset Theme()
        {
            var theme = AssetDatabase.LoadAssetAtPath<ThemeAsset>(AssetPath);
            Assert.IsNotNull(theme, "the default theme lives at " + AssetPath);
            return theme;
        }

        private static string Failures(IEnumerable<ThemeContrastAudit.Pair> pairs) =>
            string.Join("\n", pairs.Where(p => !p.Passes).Select(p => p.ToString()));

        // Every mode: every text >= 7:1 on every ground, body APCA >= 75, marks and family fills >= 4.5:1, ink on a fill >= 7:1. The measured
        // table is written to TestEvidence/Theme/contrast_<mode>.txt (the guide's Build log quotes it)
        [Test]
        public void EveryMode_EveryPairThatHoldsTextOrMeaning_ClearsItsBar()
        {
            var theme = Theme();
            CollectionAssert.AreEquivalent(CardOptions.Modes, theme.ModeKeys, "precondition: the theme has the light and dark modes");
            foreach (string mode in theme.ModeKeys)
            {
                var pairs = ThemeContrastAudit.Measure(theme, mode);
                Assert.Greater(pairs.Count, 80, "precondition: the audit measured the whole palette of " + mode);
                File.WriteAllLines(TestEvidence.PathFor("Theme", "contrast_" + mode + ".txt"), pairs.Select(p => p.ToString()));
                string failed = Failures(pairs);
                Assert.IsEmpty(failed, mode + " fails:\n" + failed);
            }
        }

        // Every accent option of the curated list (R12.4: a wall picks one, never a free colour), in every mode
        [Test]
        public void EveryAccentOption_InEveryMode_ClearsEveryBar()
        {
            var theme = Theme();
            var accents = ThemeContrastAudit.Accents(theme);
            Assert.GreaterOrEqual(accents.Count, 3, "the curated accent list holds at least 3 options (R12.4)");
            string balloons = theme.ToTable().Style("balloons")?.Own.TryGetValue("accent", out var own) == true ? own : null;
            Assert.IsNotNull(balloons, "precondition: Balloons declares its own accent");
            foreach (var accent in accents)
            {
                CollectionAssert.AreEquivalent(theme.ModeKeys, accent.modes.Select(m => m.key), accent.option + ": a value for every mode");
                foreach (string mode in theme.ModeKeys)
                {
                    string failed = Failures(ThemeContrastAudit.Measure(theme, mode, accent, accent.option == balloons));
                    Assert.IsEmpty(failed, accent.option + " in " + mode + " fails:\n" + failed);
                }
            }
            foreach (string mode in theme.ModeKeys)
            {
                Assert.IsTrue(theme.ResolverFor(mode, null).TryColour("--ts-accent", out var themeOwn), "precondition: " + mode + " resolves its accent");
                Assert.IsTrue(theme.ResolverFor(mode, new[] { accents[0].knob + "-" + accents[0].option }).TryColour("--ts-accent", out var first));
                Assert.AreEqual(themeOwn, first, mode + ": the theme's own accent is the first option's (heritage): the modes and the list cannot drift apart");
            }
        }

        [Test]
        public void Balloons_NeverColoursWordsWithTheAccent()
        {
            var rules = ThemeContrastAudit.UssRules();
            var accentRules = rules.Where(r => ThemeContrastAudit.ColoursWithAccent(r.Body)).ToList();
            Assert.Greater(accentRules.Count, 3, "precondition: the sheets were read");
            var words = new List<string>();
            foreach (var rule in accentRules.Where(r => !ThemeContrastAudit.AccentGlyphs.Contains(ThemeContrastAudit.ElementOf(r.Selector))))
            {
                if (rule.Selector.StartsWith(".ts-style-glass ")) continue;
                bool overridden = rules.Any(o => o.Selector == ".ts-style-balloons " + rule.Selector && ThemeContrastAudit.SetsColour(o.Body)
                    && !ThemeContrastAudit.ColoursWithAccent(o.Body));
                if (rule.Selector.StartsWith(".ts-style-balloons ") || !overridden) words.Add(rule.File + ": " + rule.Selector);
            }
            Assert.IsEmpty(words, "words in --ts-accent under Balloons (its accent is a fill): use --ts-accent-text there:\n" + string.Join("\n", words));
            Assert.AreEqual(("label", "ring"), (ThemeContrastAudit.ElementOf(".nav-facets__clear .nav-chip__label"), ThemeContrastAudit.ElementOf(".ts-ring")),
                "the element a selector styles");
        }

        // Mutation proof: a failing value turns the audit red, naming the pair -- for a mode's text, a mark, a family ink and an accent option
        [Test]
        public void AFailingValue_IsCaught_NamingThePair()
        {
            var copy = Object.Instantiate(Theme());
            try
            {
                Set(copy.Mode(CardOptions.ModeLight).tokens.colours, "--ts-ink-2", new Color(0.6f, 0.6f, 0.6f));
                Set(copy.Mode(CardOptions.ModeDark).tokens.colours, "--ts-line", new Color(0.2f, 0.2f, 0.2f));
                Set(copy.Mode(CardOptions.ModeDark).tokens.colours, "--ts-family-media-ink", new Color(0.6f, 0.7f, 0.9f));
                var terracotta = ThemeContrastAudit.Accents(copy).Find(a => a.option == "terracotta");
                Assert.IsNotNull(terracotta, "precondition: the list holds terracotta");
                Set(terracotta.modes.Find(m => m.key == CardOptions.ModeLight).tokens.colours, "--ts-on-accent", new Color(0.8f, 0.5f, 0.4f));

                string light = Failures(ThemeContrastAudit.Measure(copy, CardOptions.ModeLight));
                StringAssert.Contains("light: --ts-ink-2 on --ts-surface ", light, "a grey secondary text is named with its ground");
                StringAssert.Contains("--ts-ink-2 on --ts-surface APCA Lc", light, "and fails APCA as body text");
                string dark = Failures(ThemeContrastAudit.Measure(copy, CardOptions.ModeDark));
                StringAssert.Contains("dark: --ts-line on --ts-surface ", dark, "a faint border is named");
                StringAssert.Contains("dark: --ts-family-media-ink on --ts-family-media ", dark, "a family ink lost on its fill is named");
                string accent = Failures(ThemeContrastAudit.Measure(copy, CardOptions.ModeLight, terracotta));
                StringAssert.Contains("light/terracotta: --ts-on-accent on --ts-accent", accent, "an accent option's button words are named");
            }
            finally { Object.DestroyImmediate(copy); }
        }

        private static List<ThemeContrastAudit.Pair> KitPieces(ThemeAsset theme, string style, string mode)
        {
            var table = theme.ToTable();
            var picks = new List<string> { "style-" + style };
            picks.AddRange(table.Style(style).Own.Select(kv => kv.Key + "-" + kv.Value));
            var look = theme.ResolverFor(mode, picks);
            string tag = style + " " + mode + ": ";
            Color C(string name) { Assert.IsTrue(look.TryColour(name, out var c), tag + "the theme defines " + name); return c; }
            var pairs = new List<ThemeContrastAudit.Pair>
            {
                new(tag + "In place: --ts-on-wall-mark on --ts-wall-mark", UIAccessibility.ContrastRatio(C("--ts-on-wall-mark"), C("--ts-wall-mark")), UIAccessibility.MinRatioEnhancedText),
            };
            string ring = style == "glass" ? "--ts-line" : "--ts-outline";
            foreach (string ground in new[] { "--ts-bg", "--ts-surface-2" })
                pairs.Add(new(tag + "slider knob: " + ring + " on " + ground, UIAccessibility.ContrastRatio(C(ring), C(ground)), 3f));
            foreach (string ground in new[] { "--ts-surface", "--ts-bg" })
            {
                pairs.Add(new(tag + "row chevron: --ts-ink-3 on " + ground, UIAccessibility.ContrastRatio(C("--ts-ink-3"), C(ground)), 3f));
                pairs.Add(new(tag + "bare icon (Screen ‖ Wall): --ts-ink on " + ground, UIAccessibility.ContrastRatio(C("--ts-ink"), C(ground)), 3f));
            }
            return pairs;
        }

        [Test]
        public void KitPieces_InEveryLook_ClearNB99()
        {
            var theme = Theme();
            var table = new List<string>();
            foreach (string style in new[] { "glass", "balloons" })
                foreach (string mode in theme.ModeKeys)
                {
                    var pairs = KitPieces(theme, style, mode);
                    table.AddRange(pairs.Select(p => p.ToString()));
                    string failed = Failures(pairs);
                    Assert.IsEmpty(failed, style + " " + mode + " fails:\n" + failed);
                }
            File.WriteAllLines(TestEvidence.PathFor("Theme", "contrast_kit_pieces.txt"), table);
        }

        // The APCA function against the algorithm's known values (APCA-W3 0.0.98G-4g)
        [Test]
        public void ApcaLc_MatchesTheReferenceValues()
        {
            Assert.AreEqual(106.04f, UIAccessibility.ApcaLc(Color.black, Color.white), 0.05f, "black text on white");
            Assert.AreEqual(107.88f, UIAccessibility.ApcaLc(Color.white, Color.black), 0.05f, "white text on black (reverse polarity)");
            Assert.AreEqual(0f, UIAccessibility.ApcaLc(Color.grey, Color.grey), "a colour on itself has no contrast");
            float mid = UIAccessibility.ApcaLc(new Color32(0x88, 0x88, 0x88, 255), Color.white);
            Assert.AreEqual(63.06f, mid, 0.1f, "#888 on white");
        }

        private static void Set(List<ThemeToken<Color>> colours, string name, Color value)
        {
            int at = colours.FindIndex(t => t.name == name);
            Assert.GreaterOrEqual(at, 0, "precondition: the set holds " + name);
            var token = colours[at];
            token.value = value;
            token.role = null;
            colours[at] = token;
        }
    }
}
