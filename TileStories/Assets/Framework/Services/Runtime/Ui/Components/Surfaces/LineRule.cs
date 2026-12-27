// Level 2 (AT-272/274/275): which lines and light a level-1 surface wears.
// Outline (Premium), Playful's brush (every face but a filled flat one or a Brushless pick; a toggle on, the chosen ring, draws the bold CTA weight, 23 Dec; a CTA's own brush is Gold, the CTA gradient, U-ICONS-PLAYFUL-B), the light line or disc arc, the chosen ring,
// the CTA, path and state halos, the path ring (a hollow gold-ink disc, AT-217) -- as theme token names; no value lives here.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TileStories.Services
{
    [Flags]
    public enum LineMark { None = 0, Chosen = 1, Cta = 2, Bare = 4, Off = 8, Path = 16, Brushless = 32 }

    public enum LineOutline { None, Normal, Fine, Cta }

    public enum LineRing { None, Chosen, Point, Path }

    public enum HandWeight { None, Normal, Fine, Cta, Gold }

    public enum HaloKind { None, Cta, Point, State }

    public readonly struct LineSource
    {
        public readonly SurfaceDepth Depth;
        public readonly SurfaceTone Tone;
        public readonly SurfaceStep Step;
        public readonly bool Round;
        public readonly LineMark Mark;

        public LineSource(SurfaceDepth depth, SurfaceTone tone, SurfaceStep step, bool round, LineMark mark)
        {
            Depth = depth; Tone = tone; Step = step; Round = round; Mark = mark;
        }
    }

    public readonly struct LinePick
    {
        public readonly LineOutline Outline;
        public readonly LineRing Ring;
        public readonly HandWeight Hand;
        public readonly GlintForm Glint;
        public readonly HaloKind Halo;

        public LinePick(LineOutline outline, LineRing ring, HandWeight hand, GlintForm glint, HaloKind halo)
        {
            Outline = outline; Ring = ring; Hand = hand; Glint = glint; Halo = halo;
        }

        public override string ToString() => $"{Outline}/{Ring}/{Hand}/{Glint}/{Halo}";
    }

    public static class LineRule
    {
        public const string Top = "-top", Mid = "-mid", MidAt = "-mid-at", Bottom = "-bottom";
        public const string Outline = "--ts-line-outline", OutlineFine = "--ts-line-outline-fine", OutlineCta = "--ts-line-outline-cta";
        public const string OutlineWidth = Outline + "-width", OutlineFineWidth = OutlineFine + "-width", OutlineCtaWidth = OutlineCta + "-width";
        public const string ChosenWidth = "--ts-line-outline-chosen-width", ChosenGap = "--ts-line-outline-chosen-gap";
        public const string PathWidth = "--ts-line-outline-path-width", PathInk = "--ts-gold-ink";
        public const string GlintLine = "--ts-glint-line", GlintWidth = "--ts-glint-line-width", GlintY = "--ts-glint-line-y", GlintInset = "--ts-glint-line-inset";
        public const string GlintFade = "--ts-glint-fade";
        public const string ArcWidth = "--ts-glint-arc-width", ArcX = "--ts-glint-arc-x", ArcY = "--ts-glint-arc-y", ArcW = "--ts-glint-arc-w", ArcH = "--ts-glint-arc-h";
        public const string ArcTurn = "--ts-glint-arc-turn", ArcAlpha = "--ts-glint-arc-alpha";
        public const string HaloCta = "--ts-halo-cta", HaloPoint = "--ts-halo-point", HaloState = "--ts-halo-state";
        public const string StateLine = HaloState + "-line", StateInset = HaloState + "-inset", StateGlow = HaloState + "-glow";
        public const string StatePool = HaloState + "-pool", StatePoolDrop = HaloState + "-pool-drop", StatePoolInset = HaloState + "-pool-inset", StatePoolAlpha = HaloState + "-pool-alpha";
        public const string Divider = "--ts-divider", DividerWidth = "--ts-divider-width";
        public const string Dash = "--ts-line-dash";
        public const string HandInk = "--ts-hand-ink", HandInkFine = "--ts-hand-ink-fine";
        public const string HandNormal = "--ts-hand-normal", HandSmall = "--ts-hand-small", HandFine = "--ts-hand-fine", HandCta = "--ts-hand-cta";
        public const string HandWobble = "--ts-hand-wobble", HandWidthSlow = "--ts-hand-width-slow", HandWidthFast = "--ts-hand-width-fast";
        public const string HandTaper = "--ts-hand-taper", HandTaperFloor = "--ts-hand-taper-floor", HandStep = "--ts-hand-step";
        public const string HandOvershoot = "--ts-hand-overshoot", HandOvershootDrift = "--ts-hand-overshoot-drift", HandSoft = "--ts-hand-soft";
        public const string HandShapeWobble = "--ts-hand-shape-wobble", HandShapeWaves = "--ts-hand-shape-waves", HandCornerJitter = "--ts-hand-corner-jitter";
        public const string Accent = "--ts-accent";
        public const string AxisX = "--ts-danger", AxisY = "--ts-positive", AxisZ = "--ts-line-axis-z", Shadow = "--ts-glass-shadow";
        public const string GradientHead = "linear-gradient(";

        public static readonly string[] Tokens =
        {
            Outline + Top, Outline + Mid, Outline + MidAt, Outline + Bottom, OutlineFine + Top, OutlineFine + Bottom,
            OutlineCta + Top, OutlineCta + Mid, OutlineCta + MidAt, OutlineCta + Bottom, OutlineWidth, OutlineFineWidth, OutlineCtaWidth, ChosenWidth, ChosenGap, PathWidth,
            GlintLine, GlintWidth, GlintY, GlintInset, GlintFade, ArcWidth, ArcX, ArcY, ArcW, ArcH, ArcTurn, ArcAlpha,
            HaloCta, HaloPoint, HaloState, StateLine, StateInset, StateGlow, StatePool, StatePoolDrop, StatePoolInset, StatePoolAlpha, Divider, DividerWidth, Dash,
            HandInk, HandInkFine, HandNormal, HandSmall, HandFine, HandCta, HandWobble, HandWidthSlow, HandWidthFast, HandTaper, HandTaperFloor, HandStep,
            HandOvershoot, HandOvershootDrift, HandSoft, HandShapeWobble, HandShapeWaves, HandCornerJitter, AxisZ,
        };

        public static LinePick Of(bool brush, SurfaceDepth depth, SurfaceTone tone, SurfaceStep step, bool disc, LineMark mark = LineMark.None)
        {
            if (step == SurfaceStep.Auto) throw new ArgumentException("resolve the step first (SurfaceRule.StepOn)", nameof(step));
            bool bare = (mark & LineMark.Bare) != 0, chosen = (mark & LineMark.Chosen) != 0;
            if ((mark & LineMark.Path) != 0) return new LinePick(LineOutline.None, LineRing.Path, HandWeight.None, GlintForm.None, HaloKind.None);
            bool cta = tone == SurfaceTone.Cta || (mark & LineMark.Cta) != 0;
            bool raised = depth == SurfaceDepth.Raised, light = step == SurfaceStep.Light, filled = tone == SurfaceTone.Chosen;
            var ring = !chosen ? LineRing.None : filled ? LineRing.Point : LineRing.Chosen;
            if (bare) return new LinePick(LineOutline.None, ring, HandWeight.None, GlintForm.None, cta ? HaloKind.Point : HaloKind.None);

            var outline = LineOutline.None;
            if (!brush && raised && !light && !filled)
                outline = cta ? LineOutline.Cta : step == SurfaceStep.N1 ? LineOutline.Normal : LineOutline.Fine;

            var hand = HandWeight.None;
            if (brush && !(depth == SurfaceDepth.Flat && filled) && (mark & LineMark.Brushless) == 0)
                hand = cta ? HandWeight.Gold : ring == LineRing.Chosen ? HandWeight.Cta : step == SurfaceStep.N3 || light || depth != SurfaceDepth.Raised ? HandWeight.Fine : HandWeight.Normal;

            var glint = GlintForm.None;
            if (tone == SurfaceTone.Inverse || (raised && !disc)) glint = GlintForm.Panel;
            else if (raised && !light && !filled && !cta) glint = GlintForm.Disc;

            var halo = cta ? HaloKind.Cta : tone == SurfaceTone.Inverse ? HaloKind.State : HaloKind.None;
            return new LinePick(outline, ring, hand, glint, halo);
        }

        public static string OutlineToken(LineOutline o) => o switch { LineOutline.Normal => Outline, LineOutline.Fine => OutlineFine, LineOutline.Cta => OutlineCta, _ => "" };

        public static string WidthToken(LineOutline o) => o switch { LineOutline.Normal => OutlineWidth, LineOutline.Fine => OutlineFineWidth, LineOutline.Cta => OutlineCtaWidth, _ => "" };

        public static string HandWidthToken(HandWeight w, float across) => w switch
        {
            HandWeight.Fine => HandFine,
            HandWeight.Cta or HandWeight.Gold => HandCta,
            HandWeight.Normal => across < SmallFace ? HandSmall : HandNormal,
            _ => "",
        };

        public static string HandInkToken(HandWeight w) => w == HandWeight.Fine ? HandInkFine : HandInk;

        public const float SmallFace = 60f;

        public static List<(string colour, float? at)> GradientStops(string text)
        {
            var stops = new List<(string, float?)>();
            if (text == null || !text.StartsWith(GradientHead) || !text.EndsWith(")")) return stops;
            string inner = text.Substring(GradientHead.Length, text.Length - GradientHead.Length - 1);
            int depth = 0, from = 0;
            var parts = new List<string>();
            for (int i = 0; i <= inner.Length; i++)
            {
                char c = i < inner.Length ? inner[i] : ',';
                if (c == '(') depth++;
                else if (c == ')') depth--;
                else if (c == ',' && depth == 0) { parts.Add(inner.Substring(from, i - from).Trim()); from = i + 1; }
            }
            foreach (string p in parts)
            {
                if (p.EndsWith("deg")) continue;
                int space = p.LastIndexOf(' ');
                if (space > 0 && p.EndsWith("%") && p.IndexOf(')') < space &&
                    float.TryParse(p.Substring(space + 1, p.Length - space - 2), NumberStyles.Float, CultureInfo.InvariantCulture, out float pct))
                    stops.Add((p.Substring(0, space).Trim(), pct / 100f));
                else stops.Add((p, null));
            }
            return stops;
        }
    }
}
