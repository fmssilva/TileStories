// The App tab's level 1 (AT-263/265): a surface's tokens and nesting.
// Depth x tone x step -> the tokens a surface paints with and a nested face's step; 8 category colours (21 Dec, --ts-surf-category-N,
// 9 wraps to 1), white words and rim; a 3D part softened by --ts-surf-category-tint; the top band's page and media inks.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    public enum SurfaceDepth { Raised, Flat, Sunk }

    public enum SurfaceTone { Normal, Cta, Inverse, Chosen, Wash }

    public enum SurfaceStep { Auto, N1, N2, N3, Light }

    public readonly struct SurfaceLook
    {
        public readonly string Face, Shadow, Relief;
        public readonly bool Sunk, Gradient, Glass, Lit, Wash;

        public SurfaceLook(string face, string shadow, string relief, bool sunk, bool gradient, bool glass, bool lit, bool wash = false)
        {
            Face = face; Shadow = shadow; Relief = relief; Sunk = sunk; Gradient = gradient; Glass = glass; Lit = lit; Wash = wash;
        }
    }

    public static class SurfaceRule
    {
        public const string Prefix = "--ts-surf-";
        public const string N1Face = Prefix + "raised-n1-face", N2Face = Prefix + "raised-n2-face", N3Face = Prefix + "raised-n3-face";
        public const string LightFace = Prefix + "raised-light-face", FlatFace = Prefix + "flat-face", SunkFace = Prefix + "sunk-face";
        public const string Gradient = Prefix + "gradient", GradientReach = Prefix + "gradient-reach";
        public const string Saturate = Prefix + "saturate";
        public const string GlassTint = "--ts-surf-glass-tint", GlassA = "--ts-surf-glass-a", GlassBlur = "--ts-surf-glass-blur", GlassSolid = "--ts-surf-glass-solid", PhotoPlate = "--ts-surf-photo-plate";
        public const string Relief = Prefix + "raised-relief";
        public const string N1Shadow = Prefix + "raised-n1-shadow", N2Shadow = Prefix + "raised-n2-shadow", N3Shadow = Prefix + "raised-n3-shadow";
        public const string SunkShadowY = Prefix + "sunk-shadow-y", SunkShadowBlur = Prefix + "sunk-shadow-blur", SunkShadowSpread = Prefix + "sunk-shadow-spread";
        public const string SunkShadow = Prefix + "sunk-shadow", SunkEdge = Prefix + "sunk-edge", SunkRing = Prefix + "sunk-ring";
        public const string SunkLip = Prefix + "sunk-lip", SunkLipOut = Prefix + "sunk-lip-out";
        public const string SunkEdgeWidth = Prefix + "sunk-edge-width", SunkRingWidth = Prefix + "sunk-ring-width";
        public const string SunkLipWidth = Prefix + "sunk-lip-width", SunkLipOutWidth = Prefix + "sunk-lip-out-width";
        public const string Inverse = Prefix + "tone-inverse", CtaFrost = Prefix + "tone-cta-frost";
        public const string PageTop = "--ts-top-fade", TopOverMedia = "--ts-topbar-over-media", Accent = "--ts-accent";
        public const string TopMax = Prefix + "top-max", TopHold = Prefix + "top-hold", TopLineGap = Prefix + "top-line-gap", TopFadeHeight = Prefix + "top-fade-height", TopBlurMask = Prefix + "top-blur-mask";
        public const string DisabledAlpha = Prefix + "disabled-alpha";

        public static readonly string[] CategoryTokens =
        {
            Prefix + "category-1", Prefix + "category-2", Prefix + "category-3", Prefix + "category-4",
            Prefix + "category-5", Prefix + "category-6", Prefix + "category-7", Prefix + "category-8",
        };
        public const string CategoryInk = Prefix + "category-ink", CategoryTint = Prefix + "category-tint", CategoryChosen = Prefix + "category-chosen";
        public const string CategoryGlow = Prefix + "category-glow", CategoryGlowAlpha = CategoryGlow + "-alpha", CategoryGlowSize = CategoryGlow + "-size", CategoryGlowDown = CategoryGlow + "-down";
        public static string Category(int number) => CategoryTokens[(Math.Max(number, 1) - 1) % CategoryTokens.Length];

        public static readonly string[] Tokens = new[]
        {
            GlassTint, GlassA, GlassBlur, GlassSolid, PhotoPlate, N1Face, N2Face, N3Face, LightFace, FlatFace, Gradient, GradientReach, Saturate, Relief, N1Shadow, N2Shadow, N3Shadow,
            SunkFace, SunkShadowY, SunkShadowBlur, SunkShadowSpread, SunkShadow, SunkEdge, SunkRing, SunkLip, SunkLipOut,
            SunkEdgeWidth, SunkRingWidth, SunkLipWidth, SunkLipOutWidth, Inverse, CtaFrost, TopMax, TopHold, TopLineGap, TopFadeHeight, TopBlurMask, DisabledAlpha,
        }.Concat(CategoryTokens).Append(CategoryInk).Append(CategoryChosen).Append(CategoryGlowAlpha).Append(CategoryGlowSize).Append(CategoryGlowDown).Append(CategoryTint).ToArray();

        public static readonly string[] GlassFaces = { N1Face, N2Face, N3Face, LightFace, FlatFace, SunkFace, CtaFrost };

        public static readonly IReadOnlyList<SurfaceDepth> Depths = (SurfaceDepth[])Enum.GetValues(typeof(SurfaceDepth));
        public static readonly IReadOnlyList<SurfaceTone> Tones = (SurfaceTone[])Enum.GetValues(typeof(SurfaceTone));
        public static readonly IReadOnlyList<SurfaceStep> Steps = new[] { SurfaceStep.N1, SurfaceStep.N2, SurfaceStep.N3, SurfaceStep.Light };

        public static SurfaceStep StepOn(SurfaceDepth? parentDepth, SurfaceStep parentStep)
        {
            if (parentDepth == null) return SurfaceStep.N1;
            if (parentDepth == SurfaceDepth.Sunk) return SurfaceStep.N3;
            return parentStep == SurfaceStep.N1 ? SurfaceStep.N2 : SurfaceStep.N3;
        }

        public static SurfaceLook Of(SurfaceDepth depth, SurfaceTone tone, SurfaceStep step)
        {
            if (step == SurfaceStep.Auto) throw new ArgumentException("resolve the step first (StepOn)", nameof(step));
            bool raised = depth == SurfaceDepth.Raised, sunk = depth == SurfaceDepth.Sunk;
            string face = tone switch { SurfaceTone.Cta => CtaFrost, SurfaceTone.Inverse => Inverse, SurfaceTone.Chosen or SurfaceTone.Wash => Accent, _ => FaceOf(depth, step) };
            string shadow = raised ? ShadowOf(step) : "";
            string relief = raised && tone == SurfaceTone.Normal ? Relief : "";
            bool gradient = raised && tone == SurfaceTone.Normal;
            bool glass = !sunk && (tone == SurfaceTone.Normal || tone == SurfaceTone.Cta) && step == SurfaceStep.N1;
            return new SurfaceLook(face, shadow, relief, sunk, gradient, glass, tone == SurfaceTone.Cta, tone == SurfaceTone.Wash);
        }

        private static string FaceOf(SurfaceDepth depth, SurfaceStep step) => depth switch
        {
            SurfaceDepth.Sunk => SunkFace,
            SurfaceDepth.Flat => FlatFace,
            _ => step switch { SurfaceStep.N1 => N1Face, SurfaceStep.N2 => N2Face, SurfaceStep.N3 => N3Face, _ => LightFace },
        };

        private static string ShadowOf(SurfaceStep step) => step switch
        {
            SurfaceStep.N1 => N1Shadow,
            SurfaceStep.N2 => N2Shadow,
            _ => N3Shadow,
        };
    }
}
