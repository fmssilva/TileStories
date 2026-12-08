using System;

namespace TileStories.Services
{
    // Open from its origin, close back into it: the page's pose over time.
    // Open: the page zooms out of the origin's rectangle to the whole screen -- its top left on the origin's, one scale from the
    // origin's width to the screen's, clipped to the origin's height and corners, fading in over its first quarter -- on the page-open
    // duration (AT-C1: ~0.3 s) and out-cubic; an origin narrower than MinOriginPx opens by a fade. Close: the page shrinks into the target rectangle,
    // fading out over its last 40 %, on the page-close duration and in-out-cubic; a target off the screen (or too narrow): the page shrinks a
    // little about (50 %, 40 %) and fades. Reduce Motion (MotionRule's "transition"): Fade = a crossfade on the fade duration
    // (out-cubic); Cut = at once. Pop page's overshoot swells past the screen at 70 % and settles. The pose is in the page's own space:
    // a translate from its full place, a scale about its top left, the clip box's bottom inset and corner radius (local px), opacity.
    public static class OriginZoomRule
    {
        // An origin or target narrower than this opens or closes by the fallback (the Lab's 40 px)
        public const double MinOriginPx = 40;
        public const string OpenDuration = "--ts-duration-page-open";
        public const string CloseDuration = "--ts-duration-page-close";
        public const string FadeDuration = "--ts-duration-fade";
        public const string OpenEase = "out-cubic";
        public const string CloseEase = "in-out-cubic";
        public const string FadeEase = "out-cubic";
        // the open's quarter at which it is fully shown and 70 % of the way, the close's share it stays shown, the overshoot's place
        private const double OpenShown = 0.25;
        private const double OpenWay = 0.3;
        private const double CloseShown = 0.6;
        private const double OvershootAt = 0.7;
        // the closing fallback: the scale it shrinks to and the point it shrinks about (shares of the page)
        private const double FallbackScale = 0.92;
        private const double FallbackPivotX = 0.5;
        private const double FallbackPivotY = 0.4;

        // The open from `origin` to `full` (same space); originRadius = the origin's corner radius as seen; overshoot = Pop page's
        public static OriginZoomPlan Open(EffectRect origin, EffectRect full, double originRadius, MotionForm form, double overshoot = 0)
        {
            var plan = Base(true, full, form);
            if (plan.Kind != OriginZoomKind.Zoom) return plan;
            if (origin.W < MinOriginPx) return Fade(plan);
            plan.Scale = origin.W / full.W;
            plan.X = origin.L - full.L;
            plan.Y = origin.T - full.T;
            plan.ClipBottom = Math.Max(0, full.H - origin.H / plan.Scale);
            plan.Radius = originRadius / plan.Scale;
            plan.Overshoot = overshoot;
            return plan;
        }

        // The close from `full` into `target`; seen = the target is on the screen
        public static OriginZoomPlan Close(EffectRect target, bool seen, EffectRect full, double targetRadius, MotionForm form)
        {
            var plan = Base(false, full, form);
            if (plan.Kind != OriginZoomKind.Zoom) return plan;
            if (!seen || target.W <= MinOriginPx)
            {
                plan.Kind = OriginZoomKind.Shrink;
                plan.Scale = FallbackScale;
                return plan;
            }
            plan.Scale = target.W / full.W;
            plan.X = target.L - full.L;
            plan.Y = target.T - full.T;
            plan.ClipBottom = Math.Max(0, full.H - target.H / plan.Scale);
            plan.Radius = targetRadius / plan.Scale;
            return plan;
        }

        // The pose at time t (0..1 of the plan's duration)
        public static OriginZoomPose At(OriginZoomPlan plan, double t)
        {
            if (plan == null) throw new ArgumentNullException(nameof(plan));
            t = Math.Max(0, Math.Min(1, t));
            double p = EffectCurveRule.Ease(plan.Ease, t);
            switch (plan.Kind)
            {
                case OriginZoomKind.Cut:
                    return new OriginZoomPose(0, 0, 1, 0, 0, plan.Opening ? 1 : 0);
                case OriginZoomKind.Fade:
                    return new OriginZoomPose(0, 0, 1, 0, 0, plan.Opening ? p : 1 - p);
                case OriginZoomKind.Shrink:
                {
                    double s = EffectCurveRule.Lerp(1, plan.Scale, p);
                    return new OriginZoomPose((1 - s) * FallbackPivotX * plan.Full.W, (1 - s) * FallbackPivotY * plan.Full.H, s, 0, 0, 1 - p);
                }
            }
            if (!plan.Opening)
                return new OriginZoomPose(EffectCurveRule.Lerp(0, plan.X, p), EffectCurveRule.Lerp(0, plan.Y, p), EffectCurveRule.Lerp(1, plan.Scale, p),
                    EffectCurveRule.Lerp(0, plan.ClipBottom, p), EffectCurveRule.Lerp(0, plan.Radius, p),
                    EffectCurveRule.Track(new[] { (0d, 1d), (CloseShown, 1d), (1d, 0d) }, p));
            double way = 1 - OpenWay;
            double s0 = plan.Scale, sq = s0 + (1 - s0) * OpenWay;
            var xs = plan.Overshoot > 0
                ? new[] { (0d, plan.X), (OpenShown, plan.X * way), (OvershootAt, -plan.Overshoot * plan.Full.W / 2), (1d, 0d) }
                : new[] { (0d, plan.X), (OpenShown, plan.X * way), (1d, 0d) };
            var ys = plan.Overshoot > 0
                ? new[] { (0d, plan.Y), (OpenShown, plan.Y * way), (OvershootAt, -plan.Overshoot * plan.Full.H / 2), (1d, 0d) }
                : new[] { (0d, plan.Y), (OpenShown, plan.Y * way), (1d, 0d) };
            var ss = plan.Overshoot > 0
                ? new[] { (0d, s0), (OpenShown, sq), (OvershootAt, 1 + plan.Overshoot), (1d, 1d) }
                : new[] { (0d, s0), (OpenShown, sq), (1d, 1d) };
            return new OriginZoomPose(EffectCurveRule.Track(xs, p), EffectCurveRule.Track(ys, p), EffectCurveRule.Track(ss, p),
                EffectCurveRule.Lerp(plan.ClipBottom, 0, p), EffectCurveRule.Lerp(plan.Radius, 0, p),
                EffectCurveRule.Track(new[] { (0d, 0d), (OpenShown, 1d), (1d, 1d) }, p));
        }

        // The rectangle the page shows at a pose (its clip box as seen), in the plan's space
        public static EffectRect Visible(OriginZoomPlan plan, OriginZoomPose pose) =>
            new EffectRect(plan.Full.L + pose.X, plan.Full.T + pose.Y, pose.Scale * plan.Full.W, pose.Scale * Math.Max(0, plan.Full.H - pose.ClipBottom));

        private static OriginZoomPlan Base(bool opening, EffectRect full, MotionForm form)
        {
            var plan = new OriginZoomPlan { Opening = opening, Full = full, Scale = 1 };
            switch (form)
            {
                case MotionForm.Play:
                    plan.Kind = OriginZoomKind.Zoom;
                    plan.DurationToken = opening ? OpenDuration : CloseDuration;
                    plan.Ease = opening ? OpenEase : CloseEase;
                    break;
                case MotionForm.Fade:
                case MotionForm.Hold:
                    Fade(plan);
                    break;
                default:
                    plan.Kind = OriginZoomKind.Cut;
                    plan.DurationToken = "";
                    break;
            }
            return plan;
        }

        private static OriginZoomPlan Fade(OriginZoomPlan plan)
        {
            plan.Kind = OriginZoomKind.Fade;
            plan.DurationToken = FadeDuration;
            plan.Ease = FadeEase;
            plan.Scale = 1;
            return plan;
        }
    }

    // How a page opens or closes: the zoom, the fallback fade (an origin too narrow, Reduce Motion's Fade), the closing shrink (a
    // target off the screen), or at once
    public enum OriginZoomKind
    {
        Zoom,
        Fade,
        Shrink,
        Cut,
    }

    // A plan: its kind, the full rectangle, the start (open) or end (close) translate, scale, clip inset and radius, its timing
    public sealed class OriginZoomPlan
    {
        public bool Opening;
        public OriginZoomKind Kind;
        public EffectRect Full;
        public double X;
        public double Y;
        public double Scale = 1;
        public double ClipBottom;
        public double Radius;
        public double Overshoot;
        public string DurationToken = "";
        public string Ease = "";
    }

    // The page's pose: translate from its full place, scale about its top left, the clip box's bottom inset and radius, opacity
    public readonly struct OriginZoomPose
    {
        public readonly double X;
        public readonly double Y;
        public readonly double Scale;
        public readonly double ClipBottom;
        public readonly double Radius;
        public readonly double Opacity;

        public OriginZoomPose(double x, double y, double scale, double clipBottom, double radius, double opacity)
        {
            X = x;
            Y = y;
            Scale = scale;
            ClipBottom = clipBottom;
            Radius = radius;
            Opacity = opacity;
        }
    }

    // A rectangle: left, top, width, height
    public readonly struct EffectRect
    {
        public readonly double L;
        public readonly double T;
        public readonly double W;
        public readonly double H;

        public EffectRect(double l, double t, double w, double h)
        {
            L = l;
            T = t;
            W = w;
            H = h;
        }

        public override string ToString() => "(" + L.ToString("0.#") + ", " + T.ToString("0.#") + ", " + W.ToString("0.#") + " x " + H.ToString("0.#") + ")";
    }
}
