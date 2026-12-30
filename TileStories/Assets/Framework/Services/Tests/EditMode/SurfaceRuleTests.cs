// U-CL KIT-U1 (AT-263/265): depth x tone x step -> the level-1 token names (every glass face the one glass token, U-KIT-ONE-LOOK), all 60 cases (5 tones since the Wash, U-CL-CARD-3-D), and the step a nested face takes.
using System;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Tests
{
    [Category("Services")]
    public class SurfaceRuleTests
    {
        private static readonly object[] Cases =
            (from d in SurfaceRule.Depths from t in SurfaceRule.Tones from s in SurfaceRule.Steps select new object[] { d, t, s }).ToArray();

        [TestCaseSource(nameof(Cases))]
        public void EachCase_NamesItsFaceShadowReliefAndGlass(SurfaceDepth depth, SurfaceTone tone, SurfaceStep step)
        {
            var look = SurfaceRule.Of(depth, tone, step);
            string face = tone switch
            {
                SurfaceTone.Inverse => "--ts-surf-tone-inverse",
                SurfaceTone.Chosen or SurfaceTone.Wash => "--ts-accent",
                _ => "--ts-surf-glass-tint",
            };
            Assert.AreEqual(face, look.Face, "the face: the one glass (any depth, step, the CTA frost), the inverse tint, or the accent (U-KIT-ONE-LOOK)");
            string shadow = depth == SurfaceDepth.Raised ? SurfaceRule.RaisedShadow : "";
            Assert.AreEqual(shadow, look.Shadow, "ONE raised effect (his model, 29 Dec): every raised face wears the one shadow, whatever its step");
            bool lit = depth == SurfaceDepth.Raised && tone == SurfaceTone.Normal;
            Assert.AreEqual(lit ? "--ts-surf-raised-relief" : "", look.Relief, "the relief: only a raised face of the normal tone");
            Assert.AreEqual(lit, look.Gradient, "the white top: only a raised face of the normal tone");
            Assert.AreEqual(depth == SurfaceDepth.Sunk, look.Sunk, "the sunk edge, ring and lips: only the sunk depth");
            Assert.AreEqual(tone != SurfaceTone.Chosen && tone != SurfaceTone.Wash, look.Glass,
                "the one glass (his model, 29 Dec): every face but the accent, at any depth and step (frosted over the wall, stacked on a surface)");
            Assert.AreEqual(tone == SurfaceTone.Cta, look.Lit, "only the CTA tone has the Guide's lights between the blurred wall and its frost");
            foreach (string token in new[] { look.Face, look.Shadow, look.Relief }.Where(t => t != "" && t != SurfaceRule.Accent))
                CollectionAssert.Contains(SurfaceRule.Tokens, token, "every name is a level-1 theme token");
        }

        [Test]
        public void TheCasesAre60()
        {
            Assert.AreEqual(60, Cases.Length, "3 depths x 5 tones x 4 steps");
        }

        [TestCase(null, SurfaceStep.Auto, SurfaceStep.N1)]
        [TestCase(SurfaceDepth.Raised, SurfaceStep.N1, SurfaceStep.N2)]
        [TestCase(SurfaceDepth.Flat, SurfaceStep.N1, SurfaceStep.N2)]
        [TestCase(SurfaceDepth.Raised, SurfaceStep.N2, SurfaceStep.N3)]
        [TestCase(SurfaceDepth.Raised, SurfaceStep.N3, SurfaceStep.N3)]
        [TestCase(SurfaceDepth.Sunk, SurfaceStep.N1, SurfaceStep.N3)]
        [TestCase(SurfaceDepth.Sunk, SurfaceStep.N2, SurfaceStep.N3)]
        public void ANestedFace_RisesAStep(SurfaceDepth? parent, SurfaceStep parentStep, SurfaceStep expected)
        {
            Assert.AreEqual(expected, SurfaceRule.StepOn(parent, parentStep), "n1 on the wall, n2 on n1, n3 inside a sunk well or on n2");
        }

        [Test]
        public void AnUnresolvedStep_IsRefused()
        {
            Assert.Throws<ArgumentException>(() => SurfaceRule.Of(SurfaceDepth.Raised, SurfaceTone.Normal, SurfaceStep.Auto));
        }

        [TestCase(22f, 2f, 4, 2.75f)]
        [TestCase(14f, 2f, 4, 1.75f)]
        [TestCase(1f, 2f, 0, 2f)]
        [TestCase(22f, 3f, 5, 2.0625f)]
        public void TheBlurPlan_HalvesToAFewTexels(float sigma, float ppp, int halvings, float left)
        {
            var plan = GlassBlurRule.Plan(sigma, ppp);
            Assert.AreEqual(halvings, plan.Halvings, "halvings");
            Assert.AreEqual(left, plan.Sigma, 0.001f, "the sigma left in texels");
            Assert.AreEqual(halvings + 2, plan.Passes, "the halvings plus the two Gaussian directions");
        }

        [Test]
        public void TheGlass_IsItsTintAtTheOneOpacity_AndTheInverseTintAtTheSame()
        {
            var set = new ThemeTokenSet();
            set.colours.Add(new ThemeToken<UnityEngine.Color> { name = SurfaceRule.GlassTint, value = new UnityEngine.Color(0.9f, 0.8f, 0.7f, 1f) });
            set.colours.Add(new ThemeToken<UnityEngine.Color> { name = SurfaceRule.Inverse, value = new UnityEngine.Color(0.1f, 0.2f, 0.3f, 1f) });
            set.colours.Add(new ThemeToken<UnityEngine.Color> { name = SurfaceRule.Accent, value = new UnityEngine.Color(1f, 0f, 0f, 1f) });
            set.numbers.Add(new ThemeToken<float> { name = SurfaceRule.GlassA, value = 0.42f });
            var theme = new ThemeResolver(set);
            Assert.IsTrue(SurfaceRule.TryGlass(theme, SurfaceRule.GlassTint, out var glass), "the glass tint is a glass face");
            Assert.AreEqual(new UnityEngine.Color(0.9f, 0.8f, 0.7f, 0.42f), glass, "the glass: its tint at --ts-surf-glass-a, the only place the opacity is written");
            Assert.IsTrue(SurfaceRule.TryGlass(theme, SurfaceRule.Inverse, out var inverse), "the inverse tone is a glass face");
            Assert.AreEqual(new UnityEngine.Color(0.1f, 0.2f, 0.3f, 0.42f), inverse, "the inverse: its own tint at the same one opacity");
            Assert.IsFalse(SurfaceRule.TryGlass(theme, SurfaceRule.Accent, out _), "the accent is no glass face");
            Assert.IsTrue(SurfaceRule.TryFace(theme, SurfaceRule.Accent, out var accent) && accent == new UnityEngine.Color(1f, 0f, 0f, 1f), "a non-glass face reads its own token");
            Assert.IsFalse(SurfaceRule.TryGlass(new ThemeResolver(), SurfaceRule.GlassTint, out _), "no glass without its tokens");
        }
    }
}
