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

        // AT-261 (U-CL KIT-AUDIT): no derived glass -- the tab and the over glass are the disc face (--ts-button-glass), in every look
        [Test]
        public void NoDerivedGlass_TheDiscFaceIsTheStylesOwn_InEveryMode_AndInBrightLight()
        {
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath);
            foreach (string mode in new[] { "light", "dark" })
                foreach (var picks in new[] { new[] { "style-glass" }, new[] { "style-glass", "sun-bright" }, new[] { "style-balloons" } })
                {
                    var r = asset.ResolverFor(mode, picks);
                    foreach (var name in ThemeTableImport.Retired)
                        Assert.IsFalse(r.TryColour(name, out _), mode + " " + string.Join("+", picks) + ": the retired " + name);
                    Assert.IsTrue(r.TryColour("--ts-button-glass", out _), mode + " " + string.Join("+", picks) + ": the disc face");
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
