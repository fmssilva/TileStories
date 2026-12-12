using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // GlassRule against the Lab's own glass (theme.json): per style x mode, the floor, the cell.
    // The Lab's themeGlassAt (V7c / V7d2): Glass light 82 %, dark 92 %, bright light 96 % at least; Balloons draws no glass.
    [Category("Services")]
    public class GlassRuleTests
    {
        private static LabThemeJson Lab => LabThemeJson.Load();

        [Test]
        public void EveryStyleAndMode_TheLabsGlass()
        {
            var lab = Lab;
            Assert.AreEqual(GlassRule.BrightFloor, lab.GlassBright, "the Lab's THEME_GLASS_BRIGHT");
            int compared = 0;
            foreach (string style in lab.Table.Styles)
                foreach (string mode in lab.Table.ModeKeys)
                {
                    var g = GlassRule.At(lab.Table, style, mode);
                    bool labHas = lab.Glass.TryGetValue(style, out var modes) && modes.ContainsKey(mode);
                    Assert.AreEqual(labHas, g != null, style + " " + mode + ": draws glass as the Lab does");
                    if (!labHas) continue;
                    var want = modes[mode];
                    Assert.AreEqual((want.op, want.css, want.bright), (g.Opacity, g.Css, g.Bright), style + " " + mode);
                    compared++;
                }
            Assert.AreEqual(2, compared, "precondition: Glass light and dark were compared");
        }

        // MD-312: the button tab's glass is the over glass, derived beside it, in every mode and under Bright light
        [Test]
        public void TheTabGlass_IsTheOverGlass_InEveryMode_AndInBrightLight()
        {
            Assert.AreEqual("--ts-glass-tab", GlassRule.Tab);
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath);
            var table = asset.ToTable();
            foreach (string mode in new[] { "light", "dark" })
            {
                var r = ThemeTableRule.Resolve(table, mode, new System.Collections.Generic.Dictionary<string, string> { ["style"] = "glass" });
                Assert.AreEqual(r[GlassRule.Over], r[GlassRule.Tab], "Premium " + mode + " (the table)");
                var g = GlassRule.At(table, "glass", mode);
                Assert.IsTrue(asset.ResolverFor(mode, new[] { "style-glass" }).TryColour(GlassRule.Tab, out var plain));
                Assert.IsTrue(asset.ResolverFor(mode, new[] { "style-glass", "sun-bright" }).TryColour(GlassRule.Tab, out var bright));
                Assert.AreEqual(ThemeAsset.ColourOf(g.Css), plain, "Premium " + mode);
                Assert.AreEqual(ThemeAsset.ColourOf(g.Bright), bright, "Premium " + mode + " under Bright light");
            }
        }

        [Test]
        public void Glass_82Light_92Dark_BrightLightFloorsAt96_BalloonsNone()
        {
            var t = Lab.Table;
            Assert.AreEqual((0.82, 0.92), (GlassRule.Own(t, "glass", "light").Value, GlassRule.Own(t, "glass", "dark").Value), "V7d2: 82 % light, 92 % dark");
            Assert.IsNull(GlassRule.At(t, "balloons", "light"), "Balloons keeps its own opaque sticker");
            Assert.AreEqual(GlassRule.Css("#FBFAF7", 0.96), GlassRule.At(t, "glass", "light").Bright, "bright light raises 82 % to the floor");
            Assert.AreEqual(GlassRule.Css("#FBFAF7", 0.98), GlassRule.At(t, "glass", "light", 0.98).Bright, "a denser cell than the floor stays");
        }

        [Test]
        public void TheThemesCell_ReplacesTheStylesOwn_OutOfRangeIgnored()
        {
            var t = Lab.Table;
            Assert.AreEqual(0.9, GlassRule.At(t, "glass", "light", 0.9).Opacity, "the Theme's Glass opacity cell");
            Assert.AreEqual(0.82, GlassRule.At(t, "glass", "light", 0.9).Own, "the style's own stays known");
            Assert.AreEqual(0.82, GlassRule.At(t, "glass", "light", 1.4).Opacity, "out of range: the style's own");
        }

        [Test]
        public void TheSheetsColour_TheSamePixelOverTheInksWorstGround()
        {
            Assert.AreEqual("#FBFAF7@0.916", GlassRule.Css("#FBFAF7", 0.82), "light glass over black: sRGB alpha 0.916 gives linear 82 %");
            Assert.AreEqual("#1A1B1E@0.746", GlassRule.Css("#1A1B1E", 0.92), "dark glass over white");
            Assert.AreEqual("#FBFAF7@1", GlassRule.Css("#FBFAF7", 1), "opaque stays opaque");
        }
    }
}
