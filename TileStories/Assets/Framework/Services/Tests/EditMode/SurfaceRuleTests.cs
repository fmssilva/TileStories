// U-CL KIT-U1 (AT-263/265): depth x tone x step -> the level-1 token names, all 48 cases, and the step a nested face takes.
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
                SurfaceTone.Cta => "--ts-surf-tone-cta-frost",
                SurfaceTone.Inverse => "--ts-surf-tone-inverse",
                SurfaceTone.Chosen => "--ts-accent",
                _ => depth switch
                {
                    SurfaceDepth.Sunk => "--ts-surf-sunk-face",
                    SurfaceDepth.Flat => "--ts-surf-flat-face",
                    _ => step switch
                    {
                        SurfaceStep.N1 => "--ts-surf-raised-n1-face",
                        SurfaceStep.N2 => "--ts-surf-raised-n2-face",
                        SurfaceStep.N3 => "--ts-surf-raised-n3-face",
                        _ => "--ts-surf-raised-light-face",
                    },
                },
            };
            Assert.AreEqual(face, look.Face, "the face");
            string shadow = depth != SurfaceDepth.Raised ? "" : step == SurfaceStep.N1 ? "--ts-surf-raised-n1-shadow"
                : step == SurfaceStep.N2 ? "--ts-surf-raised-n2-shadow" : "--ts-surf-raised-n3-shadow";
            Assert.AreEqual(shadow, look.Shadow, "the shadow belongs to the depth and the step (AT-265); a light disc wears n3's");
            bool lit = depth == SurfaceDepth.Raised && tone == SurfaceTone.Normal;
            Assert.AreEqual(lit ? "--ts-surf-raised-relief" : "", look.Relief, "the relief: only a raised face of the normal tone");
            Assert.AreEqual(lit, look.Gradient, "the white top: only a raised face of the normal tone");
            Assert.AreEqual(depth == SurfaceDepth.Sunk, look.Sunk, "the sunk edge, ring and lips: only the sunk depth");
            Assert.AreEqual(depth != SurfaceDepth.Sunk && (tone == SurfaceTone.Normal || tone == SurfaceTone.Cta) && step == SurfaceStep.N1, look.Glass,
                "the blur: a face on the wall (n1), raised or flat, normal or CTA (its frost over the blurred wall and the lights); never the solid inverse or chosen");
            Assert.AreEqual(tone == SurfaceTone.Cta, look.Lit, "only the CTA tone has the Guide's lights between the blurred wall and its frost");
            foreach (string token in new[] { look.Face, look.Shadow, look.Relief }.Where(t => t != "" && t != SurfaceRule.Accent))
                CollectionAssert.Contains(SurfaceRule.Tokens, token, "every name is a level-1 theme token");
        }

        [Test]
        public void TheCasesAre48()
        {
            Assert.AreEqual(48, Cases.Length, "3 depths x 4 tones x 4 steps");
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
    }
}
