// C2-3 (U-CL K9b): a kit part reads a theme token with no fallback of its own -- without it the part draws nothing and the look logs it
// once (ThemeResolver.Missing). So every token a part reads must be in every look the app can show: each style x mode of the shipped theme.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class ThemeReadTests
    {
        // The tokens kit parts read with no fallback (each round that drops a fallback adds its reads here)
        public static readonly string[] PartReads = GlowRule.Tokens
            .Concat(new[] { ChosenBlurRule.Alpha, ChosenBlurRule.Size, ChosenBlurRule.Down })
            .Concat(new[] { TsComet.WidthToken, "--ts-focus-gap", "--ts-focus-width", "--ts-radius-xl", SubRowArc.WidthToken, SubRowArc.FadeToken })
            // the kit's own look numbers KitTheme reads (Part 2: the shared set, so in every look)
            .Concat(ThemeTableImport.K9bTokens)
            // Media's page sizes and colours (U-CL A5: were MediaPageTokens.uss' --md-*)
            .Concat(ThemeTableImport.A5Tokens)
            .ToArray();

        private static bool Holds(ThemeResolver r, string token) =>
            r.TryNumber(token, out _) || r.TryPixels(token, out _) || r.TryColour(token, out _) || r.TryEasing(token, out _) || r.TryShadow(token, out _) || r.TryStops(token, out _);

        [Test, Category("Core")]
        public void EveryTokenAPartReads_IsInEveryStyleAndMode()
        {
            var theme = AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath);
            Assert.GreaterOrEqual(theme.Styles.Count, 2, "precondition: Premium and Playful");
            var missing = new List<string>();
            foreach (var style in theme.Styles)
                foreach (var mode in theme.Modes)
                {
                    var r = theme.ResolverFor(mode.key, new[] { "style-" + style.key });
                    Assert.IsNotNull(r, style.key + "/" + mode.key);
                    missing.AddRange(PartReads.Where(t => !Holds(r, t)).Select(t => style.key + "/" + mode.key + " " + t));
                }
            Assert.IsEmpty(missing, "a look lacks a token a part reads (the part would draw nothing):\n" + string.Join("\n", missing));
        }

        // C2-1 / AT-43 parity: the glows the theme gives equal the C# table they replaced (HEAD 8b592a4 GlowRule: one look per style
        // family x mode, no knob changed them), under every knob option laid on its own and the bright sun
        private static readonly Dictionary<string, float[]> OldGlowTable = new Dictionary<string, float[]>
        {
            // RingW, RingA, HaloA, HaloBlur, HaloSpread, EdgePeak, EdgeMid, Burst, Rim (1/0), RimA, Drop1, Drop1A, Drop2, Drop2A
            ["glass/light"] = new[] { 2f, 1f, 0.42f, 12f, 2f, 0.72f, 0.24f, 1f, 0f, 0f, 0f, 0f, 0f, 0f },
            ["glass/dark"] = new[] { 1.5f, 0.78f, 0.22f, 10f, 0f, 0.40f, 0.12f, 0.55f, 0f, 0f, 0f, 0f, 0f, 0f },
            ["balloons/light"] = new[] { 2f, 1f, 0.40f, 11f, 1f, 0.66f, 0.22f, 1f, 1f, 1f, 5f, 0.70f, 11f, 0.38f },
            ["balloons/dark"] = new[] { 1.5f, 0.75f, 0.20f, 9f, 0f, 0.38f, 0.10f, 0.65f, 1f, 0.45f, 4f, 0.46f, 9f, 0.20f },
        };

        [Test]
        public void TheGlows_EqualTheTableTheyReplaced_UnderEveryKnobOption()
        {
            var theme = AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath);
            var diffs = new List<string>();
            int looks = 0;
            foreach (var style in theme.Styles)
                foreach (var mode in theme.Modes)
                {
                    var old = OldGlowTable[style.key + "/" + mode.key];
                    var picks = new List<string[]> { new[] { "style-" + style.key }, new[] { "style-" + style.key, "sun-bright" } };
                    picks.AddRange(theme.Knobs.Select(o => new[] { "style-" + style.key, o.knob + "-" + o.option }));
                    foreach (var pick in picks)
                    {
                        var g = GlowRule.Of(theme.ResolverFor(mode.key, pick));
                        var now = new[] { g.RingW, g.RingA, g.HaloA, g.HaloBlur, g.HaloSpread, g.EdgePeak, g.EdgeMid, g.Burst, g.Rim ? 1f : 0f, g.RimA, g.Drop1, g.Drop1A, g.Drop2, g.Drop2A };
                        looks++;
                        for (int i = 0; i < now.Length; i++)
                            if (System.Math.Abs(now[i] - old[i]) > 1e-5f) diffs.Add(string.Join("+", pick) + "/" + mode.key + " " + GlowRule.Tokens[i] + " = " + now[i] + " (was " + old[i] + ")");
                    }
                }
            Assert.Greater(looks, 8, "precondition: the knob options were laid");
            Assert.IsEmpty(diffs, string.Join("\n", diffs));
        }

        // KitTheme reads the framework theme's shared set alone: every K9b kit token is there, in px, a number or a duration
        [Test, Category("Core")]
        public void EveryKitThemeToken_IsInTheSharedSet()
        {
            var theme = AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath);
            var shared = new ThemeResolver(theme.Shared);
            var kit = ThemeTableImport.K9bTokens.Where(t => !t.StartsWith("--ts-glow-") && !t.StartsWith("--ts-chosen-blur-")).ToList();
            Assert.Greater(kit.Count, 150, "precondition: the kit's tokens are listed");
            Assert.IsEmpty(kit.Where(t => !shared.TryNumber(t, out _) && !shared.TryPixels(t, out _)).ToList(), "a kit token KitTheme cannot read");
        }

        [Test]
        public void APlantedRead_TheThemeLacks_IsCaught()
        {
            var theme = AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath);
            var r = theme.ResolverFor("light", new[] { "style-glass" });
            Assert.IsFalse(Holds(r, "--ts-no-such-token"), "a planted read is missing");
            Assert.IsTrue(Holds(r, GlowRule.RingW), "a real read is held");
        }
    }
}
