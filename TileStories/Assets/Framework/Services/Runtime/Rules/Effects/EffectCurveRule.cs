using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The effects' curves: easings, springs, cubic-beziers, and a motion preset's pose over time.
    // Ease reads UI Toolkit's EasingMode names in any spelling ("EaseOutBack", "ease-out-back", the Lab's "out-back") and the motions
    // catalogue's words (out, inout, overshoot: MotionRule.EaseName); the formulas are the standard ones UI Toolkit's own easings
    // follow (sine, quad, cubic, circ, back, bounce, elastic). Also: "cubic-bezier(x1, y1, x2, y2)"; Material 3's "standard",
    // "emphasized-decelerate" (entering) and "emphasized-accelerate" (leaving); and "spring(bounce)", a damped spring (damping ratio
    // 1 - bounce, SwiftUI's bounce) whose stiffness is set so it settles by the end of its play (0 = critically damped, no overshoot;
    // 0.3 = a gentle overshoot of about 5 %). CSS's plain ease / ease-in / ease-out / ease-in-out are taken as the cubic ones (the theme
    // never names them); an unknown name is out-cubic (UiMotion.EasingOf's fallback). Sample plays the keyframes
    // on one eased progress (the Lab's WAAPI keyframes with one easing; an overshoot past 1 runs on along the last segment). Forms
    // (MotionRule's): Play the keyframes; Fade and Hold a crossfade with zero travel; Cut, Still and Off its end at once. Pure.
    public static class EffectCurveRule
    {
        private const double BackC1 = 1.70158;
        private const double BounceN = 7.5625;
        private const double BounceD = 2.75;

        // The easing `name` at progress t (0..1; Back and Elastic leave 0..1 on their way)
        public static double Ease(string name, double t)
        {
            if (t <= 0) return 0;
            if (t >= 1) return 1;
            string n = Normal(name);
            // - the numbers from the name as written (a minus sign is no separator there)
            if (n.StartsWith("spring(")) return Spring(Arg(name, 0), t);
            if (n.StartsWith("cubicbezier(")) return CubicBezier(Arg(name, 0), Arg(name, 1), Arg(name, 2), Arg(name, 3), t);
            switch (n)
            {
                case "standard": return CubicBezier(0.2, 0, 0, 1, t);
                case "emphasizeddecelerate": return CubicBezier(0.05, 0.7, 0.1, 1, t);
                case "emphasizedaccelerate": return CubicBezier(0.3, 0, 0.8, 0.15, t);
                case "linear": return t;
                case "insine": return 1 - Math.Cos(t * Math.PI / 2);
                case "outsine": return Math.Sin(t * Math.PI / 2);
                case "inoutsine": return -(Math.Cos(Math.PI * t) - 1) / 2;
                case "inquad": return t * t;
                case "outquad": return 1 - (1 - t) * (1 - t);
                case "inoutquad": return t < 0.5 ? 2 * t * t : 1 - Math.Pow(-2 * t + 2, 2) / 2;
                case "in":
                case "incubic": return t * t * t;
                case "inout":
                case "inoutcubic": return t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2;
                case "incirc": return 1 - Math.Sqrt(1 - t * t);
                case "outcirc": return Math.Sqrt(1 - (t - 1) * (t - 1));
                case "inoutcirc": return t < 0.5 ? (1 - Math.Sqrt(1 - 4 * t * t)) / 2 : (Math.Sqrt(1 - Math.Pow(-2 * t + 2, 2)) + 1) / 2;
                case "inback": return (BackC1 + 1) * t * t * t - BackC1 * t * t;
                case "overshoot":
                case "spring":
                case "outback": return 1 + (BackC1 + 1) * Math.Pow(t - 1, 3) + BackC1 * Math.Pow(t - 1, 2);
                case "inoutback":
                {
                    double c2 = BackC1 * 1.525;
                    return t < 0.5
                        ? Math.Pow(2 * t, 2) * ((c2 + 1) * 2 * t - c2) / 2
                        : (Math.Pow(2 * t - 2, 2) * ((c2 + 1) * (t * 2 - 2) + c2) + 2) / 2;
                }
                case "inbounce": return 1 - OutBounce(1 - t);
                case "outbounce": return OutBounce(t);
                case "inoutbounce": return t < 0.5 ? (1 - OutBounce(1 - 2 * t)) / 2 : (1 + OutBounce(2 * t - 1)) / 2;
                case "inelastic": return -Math.Pow(2, 10 * t - 10) * Math.Sin((t * 10 - 10.75) * (2 * Math.PI / 3));
                case "outelastic": return Math.Pow(2, -10 * t) * Math.Sin((t * 10 - 0.75) * (2 * Math.PI / 3)) + 1;
                default: return 1 - Math.Pow(1 - t, 3);
            }
        }

        // A spring's progress at t (0..1 of its play) for a bounce in 0..0.9: its damping ratio 1 - bounce, its stiffness chosen so the
        // envelope falls under SettleTo by t = 1 (the play's end snaps the last 0.1 %)
        public static double Spring(double bounce, double t)
        {
            if (t <= 0) return 0;
            if (t >= 1) return 1;
            double zeta = 1 - Math.Max(0, Math.Min(0.9, bounce));
            if (zeta >= 1)
            {
                // - critically damped: 1 - e^(-wt)(1 + wt), settled by t = 1
                double w = CriticalOmega;
                return 1 - Math.Exp(-w * t) * (1 + w * t);
            }
            double omega = -Math.Log(SettleTo) / zeta;
            double wd = omega * Math.Sqrt(1 - zeta * zeta);
            return 1 - Math.Exp(-zeta * omega * t) * (Math.Cos(wd * t) + zeta * omega / wd * Math.Sin(wd * t));
        }

        // A CSS cubic-bezier(x1, y1, x2, y2) at progress t (x monotone: the parameter whose x is t, by bisection, then its y)
        public static double CubicBezier(double x1, double y1, double x2, double y2, double t)
        {
            if (t <= 0) return 0;
            if (t >= 1) return 1;
            double lo = 0, hi = 1, u = t;
            for (int i = 0; i < 40; i++)
            {
                u = (lo + hi) / 2;
                if (Bezier(x1, x2, u) < t) lo = u;
                else hi = u;
            }
            return Bezier(y1, y2, u);
        }

        // The pose of `preset` at time t (0..1 of its duration) in `form`. distancePx: its distance token's px; width / height: the
        // element's own size (MoveUnit.Element); tiltDeg: its tilt token's degrees; index: its place in a row (Alternates mirrors odd ones)
        public static EffectPose Sample(MotionPreset preset, MotionForm form, double t, string ease, double distancePx = 0, double width = 0,
            double height = 0, double tiltDeg = 1, int index = 0)
        {
            if (preset == null) throw new ArgumentNullException(nameof(preset));
            var k = preset.Keyframes;
            if (k.Count == 0) return EffectPose.Rest;
            t = Math.Max(0, Math.Min(1, t));
            double first = k[0].Opacity, last = k[k.Count - 1].Opacity;
            switch (form)
            {
                case MotionForm.Play:
                    break;
                case MotionForm.Fade:
                case MotionForm.Hold:
                    return new EffectPose(first + (last - first) * t, 0, 0, 1, 1, 0);
                default:
                    return new EffectPose(last, 0, 0, 1, 1, 0);
            }
            double p = Ease(ease, t);
            var (a, b) = Segment(k, p);
            double u = b.At > a.At ? (p - a.At) / (b.At - a.At) : 1;
            double ux = preset.Unit == MoveUnit.Element ? width : distancePx;
            double uy = preset.Unit == MoveUnit.Element ? height : distancePx;
            double mirror = preset.Alternates && index % 2 == 1 ? -1 : 1;
            double tilt = preset.TiltToken != "" ? tiltDeg : 1;
            return new EffectPose(
                Lerp(a.Opacity, b.Opacity, u),
                mirror * Lerp(a.X, b.X, u) * ux,
                Lerp(a.Y, b.Y, u) * uy,
                Lerp(a.ScaleX, b.ScaleX, u),
                Lerp(a.ScaleY, b.ScaleY, u),
                mirror * Lerp(a.RotateDeg, b.RotateDeg, u) * tilt);
        }

        // A value along keyframed (at, value) pairs at eased progress p, linear between them, running on past the ends
        public static double Track(IReadOnlyList<(double at, double value)> keys, double p)
        {
            if (keys == null || keys.Count == 0) throw new ArgumentException("effects: a track needs keys");
            if (keys.Count == 1) return keys[0].value;
            int i = 0;
            while (i < keys.Count - 2 && p > keys[i + 1].at) i++;
            var (a, va) = keys[i];
            var (b, vb) = keys[i + 1];
            return b > a ? Lerp(va, vb, (p - a) / (b - a)) : vb;
        }

        public static double Lerp(double a, double b, double u) => a + (b - a) * u;

        private static (MotionKeyframe, MotionKeyframe) Segment(IReadOnlyList<MotionKeyframe> k, double p)
        {
            if (k.Count == 1) return (k[0], k[0]);
            int i = 0;
            while (i < k.Count - 2 && p > k[i + 1].At) i++;
            return (k[i], k[i + 1]);
        }

        private const double SettleTo = 0.001;
        // the critically damped spring's rate that leaves 0.1 % at t = 1 (1 - e^-w (1 + w) = 0.999)
        private const double CriticalOmega = 9.2335;

        private static double Bezier(double p1, double p2, double u)
        {
            double v = 1 - u;
            return 3 * v * v * u * p1 + 3 * v * u * u * p2 + u * u * u;
        }

        // The n-th number inside a "name(a,b,...)" spelling; 0 when missing
        private static double Arg(string n, int index)
        {
            int open = n.IndexOf('('), close = n.LastIndexOf(')');
            if (open < 0 || close <= open) return 0;
            var parts = n.Substring(open + 1, close - open - 1).Split(',');
            return index < parts.Length && double.TryParse(parts[index], System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out double v) ? v : 0;
        }

        private static double OutBounce(double t)
        {
            if (t < 1 / BounceD) return BounceN * t * t;
            if (t < 2 / BounceD) return BounceN * (t -= 1.5 / BounceD) * t + 0.75;
            if (t < 2.5 / BounceD) return BounceN * (t -= 2.25 / BounceD) * t + 0.9375;
            return BounceN * (t -= 2.625 / BounceD) * t + 0.984375;
        }

        // "EaseOutBack", "ease-out-back", "out-back" -> "outback"; "ease" alone -> "out" (taken as out-cubic)
        private static string Normal(string name)
        {
            string n = (name ?? "").ToLowerInvariant().Replace("-", "").Replace("_", "").Replace(" ", "");
            if (n.StartsWith("ease")) n = n.Substring(4);
            return n == "" ? "out" : n;
        }
    }
}
