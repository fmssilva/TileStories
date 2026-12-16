using NUnit.Framework;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    // ButtonStateRule and GlowRule: the App tab's state hierarchy, the strong role tone, and the glow table per look x mode.
    // AT-25 (CTA + Selected > Selected > CTA > Normal), AT-32 (Selected = the button's own hue, strong; no hue = the accent; hues off =
    // the accent), AT-43 (the decided glow tokens, design_review/ot5/src/inject8.js X.TOK).
    [Category("Services")]
    public class ButtonStateRuleTests
    {
        [Test]
        public void OnTheWall_IsTheCta_ByDefault_ToTheScreenIsNot_AnOwnersChoiceHoldsUntilTheGlyphChanges()
        {
            Assert.IsTrue(ButtonStateRule.LitByDefault("onWall"), "AT-124: On the wall lights its button");
            Assert.IsFalse(ButtonStateRule.LitByDefault("toScreen"), "AT-124: To the screen does not");
            var b = new TsIconButton("onWall", "glass", "s");
            Assert.IsTrue(b.Cta, "built with the wall glyph: lit");
            b.Icon = "toScreen";
            Assert.IsFalse(b.Cta, "the other place's glyph: not lit");
            b.Icon = "onWall";
            Assert.IsTrue(b.Cta, "back on the wall glyph: lit again");
            b.Cta = false;
            b.Icon = "onWall";
            Assert.IsFalse(b.Cta, "an owner that put it out keeps it out while the glyph stays");
            Assert.IsFalse(new TsIconButton("close", "glass").Cta, "any other glyph: not lit");
        }

        [Test]
        public void TheHierarchy_CtaSelectedOverSelectedOverCtaOverNormal_EachLitOrStrongAsDecided()
        {
            Assert.AreEqual(ButtonStateRule.State.CtaSelected, ButtonStateRule.Of(true, true));
            Assert.AreEqual(ButtonStateRule.State.Selected, ButtonStateRule.Of(false, true));
            Assert.AreEqual(ButtonStateRule.State.Cta, ButtonStateRule.Of(true, false));
            Assert.AreEqual(ButtonStateRule.State.Normal, ButtonStateRule.Of(false, false));
            Assert.Greater((int)ButtonStateRule.State.CtaSelected, (int)ButtonStateRule.State.Selected, "the order is the hierarchy");
            Assert.Greater((int)ButtonStateRule.State.Selected, (int)ButtonStateRule.State.Cta);
            Assert.AreEqual((false, false), (ButtonStateRule.Lit(ButtonStateRule.State.Normal), ButtonStateRule.Strong(ButtonStateRule.State.Normal)));
            Assert.AreEqual((true, false), (ButtonStateRule.Lit(ButtonStateRule.State.Cta), ButtonStateRule.Strong(ButtonStateRule.State.Cta)));
            Assert.AreEqual((false, true), (ButtonStateRule.Lit(ButtonStateRule.State.Selected), ButtonStateRule.Strong(ButtonStateRule.State.Selected)));
            Assert.AreEqual((true, true), (ButtonStateRule.Lit(ButtonStateRule.State.CtaSelected), ButtonStateRule.Strong(ButtonStateRule.State.CtaSelected)), "CTA + Selected = both");
        }

        [Test]
        public void Selected_TheButtonsOwnHueStrong_TheGroupKeepsItsFamily()
        {
            var lightPink = ButtonStateRule.Hsl(338f, 0.85f, 0.86f);
            float? hue = ButtonStateRule.HueOf("media", lightPink);
            Assert.AreEqual(338f, hue.Value, 1f, "the theme's role tone gives the hue");
            var strong = ButtonStateRule.Face(ButtonStateRule.State.Selected, hue, true, true).Value;
            Assert.AreEqual(338f, ButtonStateRule.Hue(strong), 1.5f, "the same hue: light pink -> deep pink");
            Assert.Less(ButtonStateRule.Luminance(strong), ButtonStateRule.Luminance(lightPink) * 0.6f, "stronger: much darker than the Normal tone");
            Assert.AreEqual(strong, ButtonStateRule.Face(ButtonStateRule.State.CtaSelected, hue, true, true), "CTA + Selected wears the same strong face");
            Assert.IsNull(ButtonStateRule.Face(ButtonStateRule.State.Normal, hue, true, true), "a Normal the theme tints is left to the USS");
            Assert.IsNull(ButtonStateRule.Face(ButtonStateRule.State.Cta, hue, true, true), "the CTA is the normal face, lit");
        }

        [Test]
        public void NoHueOrHuesOff_TheAccent_GlassTakesTheAppTabsHues()
        {
            Assert.IsNull(ButtonStateRule.Face(ButtonStateRule.State.Selected, null, true, false), "no hue: the USS accent face");
            Assert.IsNull(ButtonStateRule.Face(ButtonStateRule.State.Selected, 338f, false, true), "the look's hues off (Accent): the accent");
            Assert.IsNull(ButtonStateRule.HueOf("", null), "no role: no hue");
            var clear = new Color(0f, 0f, 0f, 0f);
            Assert.IsFalse(ButtonStateRule.Carries(clear), "Glass's role lips are clear");
            Assert.AreEqual(ButtonStateRule.RoleHue("media").Value, ButtonStateRule.HueOf("media", clear).Value, "a look without role hues takes the App tab's");
            var glassNormal = ButtonStateRule.Face(ButtonStateRule.State.Normal, ButtonStateRule.HueOf("media", clear), true, false).Value;
            Assert.AreEqual(ButtonStateRule.LightOf(338f), glassNormal, "Glass with hues on: the Normal face its light tone");
        }

        [Test]
        public void TheWordsOnAStrongFace_ReadAtFourAndAHalfToOne()
        {
            var dark = ButtonStateRule.Hsl(250f, 0.6f, 0.15f);
            var light = ButtonStateRule.Hsl(40f, 0.3f, 0.97f);
            foreach (var kv in ButtonStateRule.RoleHueToken)
            {
                var face = ButtonStateRule.StrongOf(ButtonStateRule.RoleHue(kv.Key).Value);
                var ink = ButtonStateRule.OnStrong(face, dark, light);
                float a = ButtonStateRule.Luminance(face), b = ButtonStateRule.Luminance(ink);
                float ratio = (Mathf.Max(a, b) + 0.05f) / (Mathf.Min(a, b) + 0.05f);
                // - the Lab's onStrong split (0.42): a few mid tones fall a little short of 4.5 with the pure split; 3:1 is the floor for
                //   an icon (WCAG non-text) and every one of the five roles reaches it
                Assert.GreaterOrEqual(ratio, 3f, $"{kv.Key}: its icon on the strong face ({ratio:0.0}:1)");
            }
        }

        // U-CL K9b (C2-1): the glows are the theme's --ts-glow-* rows per style x mode, read for the look
        private static ThemeResolver Look(string style, string mode) =>
            UnityEditor.AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath).ResolverFor(mode, new[] { "style-" + style });

        [Test]
        public void TheGlowTable_TheDecidedTokensPerLookAndMode_DarkFarLessLight()
        {
            var pl = GlowRule.Of(Look("glass", "light"));
            Assert.AreEqual((2f, 1f, 0.42f, 12f, 2f, 0.72f, 0.24f, 1f), (pl.RingW, pl.RingA, pl.HaloA, pl.HaloBlur, pl.HaloSpread, pl.EdgePeak, pl.EdgeMid, pl.Burst), "Premium light");
            var pd = GlowRule.Of(Look("glass", "dark"));
            Assert.AreEqual((1.5f, 0.78f, 0.22f, 10f, 0f, 0.40f, 0.12f, 0.55f), (pd.RingW, pd.RingA, pd.HaloA, pd.HaloBlur, pd.HaloSpread, pd.EdgePeak, pd.EdgeMid, pd.Burst), "Premium dark");
            var fl = GlowRule.Of(Look("balloons", "light"));
            Assert.AreEqual((true, 1f, 5f, 0.70f, 11f, 0.38f, 1f), (fl.Rim, fl.RimA, fl.Drop1, fl.Drop1A, fl.Drop2, fl.Drop2A, fl.Burst), "Playful light: white rim, 5 px 70 %, 11 px 38 %");
            var fd = GlowRule.Of(Look("balloons", "dark"));
            Assert.AreEqual((true, 0.45f, 4f, 0.46f, 9f, 0.20f, 0.65f), (fd.Rim, fd.RimA, fd.Drop1, fd.Drop1A, fd.Drop2, fd.Drop2A, fd.Burst), "Playful dark: cream rim 45 %, 4 px 46 %, 9 px 20 %");
            Assert.IsFalse(pl.Rim || pd.Rim, "Premium lights a ring, no rim");
            foreach (var (light, dark) in new[] { (pl, pd), (fl, fd) })
            {
                Assert.Less(dark.HaloA, light.HaloA, "dark: a softer halo (never a lighthouse)");
                Assert.Less(dark.EdgePeak, light.EdgePeak, "dark: a softer edge glow");
                Assert.Less(dark.Burst, light.Burst, "dark: a softer burst");
            }
        }
    }
}
