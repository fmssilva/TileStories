using NUnit.Framework;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    // ButtonStateRule and GlowRule: state hierarchy, strong tone, glow table.
    // AT-25 (CTA + Selected > Selected > CTA > Normal), AT-32 (Selected = the button's own hue, strong; no hue = the accent; hues off =
    // the accent), AT-43 (the decided glow tokens, design_review/ot5/src/inject8.js X.TOK).
    [Category("Services")]
    public class ButtonStateRuleTests
    {
        [Test]
        public void OnTheWall_IsTheCta_ByDefault_ToTheScreenIsNot_AnOwnersChoiceHoldsUntilTheGlyphChanges()
        {
            Assert.IsTrue(ButtonStateRule.LitByDefault(TsIcons.OnTheWall), "AT-124: On the wall lights its button");
            Assert.IsFalse(ButtonStateRule.LitByDefault(TsIcons.ToScreen), "AT-124: To the screen does not");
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
                Assert.GreaterOrEqual(ratio, 3f, $"{kv.Key}: its icon on the strong face ({ratio:0.0}:1)");
            }
        }

        private static ThemeResolver Look(string style, string mode) =>
            UnityEditor.AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath).ResolverFor(mode, new[] { "style-" + style });

        [Test]
        public void TheGlowTable_TheDecidedTokensPerLookAndMode_DarkFarLessLight()
        {
            var pl = GlowRule.Of(Look("glass", "light"));
            Assert.AreEqual((2f, 0f, 0.42f, 14f, 1f, 0.72f, 0.24f, 1f), (pl.RingW, pl.RingA, pl.HaloA, pl.HaloBlur, pl.HaloSpread, pl.EdgePeak, pl.EdgeMid, pl.Burst), "Premium light (AT-247)");
            var pd = GlowRule.Of(Look("glass", "dark"));
            Assert.AreEqual((1.5f, 0f, 0.30f, 14f, 0f, 0.40f, 0.12f, 0.55f), (pd.RingW, pd.RingA, pd.HaloA, pd.HaloBlur, pd.HaloSpread, pd.EdgePeak, pd.EdgeMid, pd.Burst), "Premium dark (AT-247)");
            var fl = GlowRule.Of(Look("balloons", "light"));
            Assert.AreEqual((true, 0f, 5f, 0f, 7f, 0.42f, 1f), (fl.Rim, fl.RimA, fl.Drop1, fl.Drop1A, fl.Drop2, fl.Drop2A, fl.Burst), "Playful light (AT-247): no white rim, one 7 px glow at 42 %");
            var fd = GlowRule.Of(Look("balloons", "dark"));
            Assert.AreEqual((true, 0f, 4f, 0f, 7f, 0.32f, 0.65f), (fd.Rim, fd.RimA, fd.Drop1, fd.Drop1A, fd.Drop2, fd.Drop2A, fd.Burst), "Playful dark (AT-247): no rim, one 7 px glow at 32 %");
            Assert.IsFalse(pl.Rim || pd.Rim, "Premium lights a ring, no rim");
            Assert.Less(pd.HaloA, pl.HaloA, "Premium dark: a softer halo (never a lighthouse)");
            Assert.Less(fd.Drop1A + fd.Drop2A, fl.Drop1A + fl.Drop2A, "Playful dark: softer drop glows (never a lighthouse)");
            foreach (var (light, dark) in new[] { (pl, pd), (fl, fd) })
            {
                Assert.Less(dark.EdgePeak, light.EdgePeak, "dark: a softer edge glow");
                Assert.Less(dark.Burst, light.Burst, "dark: a softer burst");
            }
        }

        [Test]
        public void TheDiscStates_WearTheirPicks_InTheFourLooks()
        {
            var want = new System.Collections.Generic.Dictionary<ButtonStateRule.DiscState, (SurfaceTone Tone, SurfaceStep Step, LineMark Mark)>
            {
                [ButtonStateRule.DiscState.Disabled] = (SurfaceTone.Normal, SurfaceStep.N2, LineMark.None),
                [ButtonStateRule.DiscState.Light] = (SurfaceTone.Normal, SurfaceStep.Light, LineMark.None),
                [ButtonStateRule.DiscState.Normal] = (SurfaceTone.Normal, SurfaceStep.N2, LineMark.None),
                [ButtonStateRule.DiscState.Coloured] = (SurfaceTone.Normal, SurfaceStep.N2, LineMark.None),
                [ButtonStateRule.DiscState.Chosen] = (SurfaceTone.Chosen, SurfaceStep.N2, LineMark.None),
                [ButtonStateRule.DiscState.Cta] = (SurfaceTone.Normal, SurfaceStep.N2, LineMark.Cta),
                [ButtonStateRule.DiscState.CtaChosen] = (SurfaceTone.Chosen, SurfaceStep.N2, LineMark.Cta),
                [ButtonStateRule.DiscState.DisabledChosen] = (SurfaceTone.Chosen, SurfaceStep.N2, LineMark.None),
            };
            foreach (var (style, mode) in new[] { ("glass", "light"), ("glass", "dark"), ("balloons", "light"), ("balloons", "dark") })
            {
                var look = Look(style, mode);
                foreach (var kv in want)
                {
                    var pick = ButtonStateRule.Pick(look, ButtonStateRule.DiscPick[kv.Key]);
                    Assert.AreEqual((SurfaceDepth.Raised, kv.Value.Tone, kv.Value.Step, kv.Value.Mark), (pick.Depth, pick.Tone, pick.Step, pick.Mark), $"{style} {mode} {kv.Key}");
                }
                var accent = ButtonStateRule.Pick(look, ButtonStateRule.ChevronPick(ButtonStateRule.ChevronLine.Accent));
                var gold = ButtonStateRule.Pick(look, ButtonStateRule.ChevronPick(ButtonStateRule.ChevronLine.Cta));
                Assert.AreEqual((SurfaceStep.Light, LineMark.None), (accent.Step, accent.Mark), $"{style} {mode}: the accent chevron is a light disc");
                Assert.AreEqual((SurfaceStep.Light, LineMark.Path), (gold.Step, gold.Mark & LineMark.Path), $"{style} {mode}: the gold chevron wears the path line");
                Assert.IsTrue(look.TryNumber(SurfaceRule.DisabledAlpha, out float faded) && faded > 0f && faded < 1f, $"{style} {mode}: disabled fades by the theme's alpha");
            }
            Assert.AreEqual(TsSurface.AccentInk, ButtonStateRule.ChevronInk(ButtonStateRule.ChevronLine.Accent), "an accent line: an accent icon");
            Assert.AreEqual(TsSurface.GoldInk, ButtonStateRule.ChevronInk(ButtonStateRule.ChevronLine.Cta), "a gold line: a gold icon");
        }

        [Test]
        public void TheDiscState_FollowsTheButton_DisabledOverCtaOverChosenOverLightOverGroup()
        {
            Assert.AreEqual(ButtonStateRule.DiscState.DisabledChosen, ButtonStateRule.DiscOf(false, true, "media", ButtonStateRule.State.CtaSelected), "disabled keeps its chosen face (U-ICONS-1)");
            Assert.AreEqual(ButtonStateRule.DiscState.Disabled, ButtonStateRule.DiscOf(false, true, "media", ButtonStateRule.State.Cta));
            Assert.AreEqual(ButtonStateRule.DiscState.CtaChosen, ButtonStateRule.DiscOf(true, true, "", ButtonStateRule.State.CtaSelected));
            Assert.AreEqual(ButtonStateRule.DiscState.Cta, ButtonStateRule.DiscOf(true, false, "", ButtonStateRule.State.Cta));
            Assert.AreEqual(ButtonStateRule.DiscState.Chosen, ButtonStateRule.DiscOf(true, true, "media", ButtonStateRule.State.Selected));
            Assert.AreEqual(ButtonStateRule.DiscState.Light, ButtonStateRule.DiscOf(true, true, "media", ButtonStateRule.State.Normal));
            Assert.AreEqual(ButtonStateRule.DiscState.Coloured, ButtonStateRule.DiscOf(true, false, "media", ButtonStateRule.State.Normal));
            Assert.AreEqual(ButtonStateRule.DiscState.Normal, ButtonStateRule.DiscOf(true, false, "", ButtonStateRule.State.Normal));
            Assert.Throws<System.FormatException>(() => ElementPick.Parse("raised n9"), "a pick of unknown words is refused, never guessed");
        }
    }
}
