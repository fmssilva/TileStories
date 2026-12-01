using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace TileStories.Services
{
    // One drawing step of an icon in its 24-unit box: move, line, cubic curve or close (every SVG form reduced to these four)
    public readonly struct IconOp
    {
        public enum Kind { Move, Line, Cubic, Close }

        public readonly Kind Op;
        public readonly float X1, Y1, X2, Y2, X, Y;

        public IconOp(Kind op, float x = 0, float y = 0, float x1 = 0, float y1 = 0, float x2 = 0, float y2 = 0)
        {
            Op = op; X = x; Y = y; X1 = x1; Y1 = y1; X2 = x2; Y2 = y2;
        }
    }

    // The UI icons' SVG drawing read into moves, lines and cubic curves, pure.
    // The UI icons' drawing, pure (the Lab's components/registry.js UI_ICONS and uiIconPath): an icon's SVG elements (path, circle,
    // rect) read into absolute moves, lines and cubic curves, so a view strokes them with Painter2D at the --ts-icon-stroke width and
    // its colour -- crisp at any size, one set for every look. Arcs and circles become cubic curves (one per quarter turn at most).
    public static class IconPathRule
    {
        private static readonly Regex Element = new Regex("<(path|circle|rect)\\s([^>]*)/?>");
        private static readonly Regex Attribute = new Regex("([a-z]+)=\"([^\"]*)\"");
        private static readonly Regex Token = new Regex("[A-Za-z]|[-+]?(?:\\d+\\.?\\d*|\\.\\d+)(?:[eE][-+]?\\d+)?");
        private const float Kappa = 0.5522848f;

        // Every step of an icon's markup ("<circle cx=... /><path d=... />")
        public static List<IconOp> Parse(string svg)
        {
            var ops = new List<IconOp>();
            foreach (Match e in Element.Matches(svg ?? ""))
            {
                var a = new Dictionary<string, string>();
                foreach (Match m in Attribute.Matches(e.Groups[2].Value)) a[m.Groups[1].Value] = m.Groups[2].Value;
                float F(string k) => a.TryGetValue(k, out var v) ? float.Parse(v, CultureInfo.InvariantCulture) : 0f;
                switch (e.Groups[1].Value)
                {
                    case "path": Path(a.TryGetValue("d", out var d) ? d : "", ops); break;
                    case "circle": Ellipse(F("cx"), F("cy"), F("r"), F("r"), ops); break;
                    case "rect": Rect(F("x"), F("y"), F("width"), F("height"), a.ContainsKey("rx") ? F("rx") : F("ry"), ops); break;
                }
            }
            return ops;
        }

        // One SVG path's data
        public static void Path(string d, List<IconOp> ops)
        {
            var t = new List<string>();
            foreach (Match m in Token.Matches(d)) t.Add(m.Value);
            int i = 0;
            char cmd = 'M';
            float x = 0, y = 0, sx = 0, sy = 0, cx = 0, cy = 0;
            bool lastCubic = false;
            float N() => float.Parse(t[i++], CultureInfo.InvariantCulture);
            bool Num() => i < t.Count && !char.IsLetter(t[i][0]);
            // - an arc's flags may run into the next number ("a2 2 0 012 2": flags 0 and 1, then 2): one digit each
            float Flag()
            {
                string s = t[i];
                if (s.Length > 1 && (s[0] == '0' || s[0] == '1')) { t[i] = s.Substring(1); return s[0] - '0'; }
                i++;
                return float.Parse(s, CultureInfo.InvariantCulture);
            }
            while (i < t.Count)
            {
                if (char.IsLetter(t[i][0])) cmd = t[i++][0];
                bool rel = char.IsLower(cmd);
                float ox = rel ? x : 0, oy = rel ? y : 0;
                switch (char.ToUpperInvariant(cmd))
                {
                    case 'M':
                        x = ox + N(); y = oy + N(); sx = x; sy = y;
                        ops.Add(new IconOp(IconOp.Kind.Move, x, y));
                        cmd = rel ? 'l' : 'L';
                        lastCubic = false;
                        break;
                    case 'L': x = ox + N(); y = oy + N(); ops.Add(new IconOp(IconOp.Kind.Line, x, y)); lastCubic = false; break;
                    case 'H': x = ox + N(); ops.Add(new IconOp(IconOp.Kind.Line, x, y)); lastCubic = false; break;
                    case 'V': y = oy + N(); ops.Add(new IconOp(IconOp.Kind.Line, x, y)); lastCubic = false; break;
                    case 'C':
                    {
                        float x1 = ox + N(), y1 = oy + N(), x2 = ox + N(), y2 = oy + N();
                        x = ox + N(); y = oy + N();
                        ops.Add(new IconOp(IconOp.Kind.Cubic, x, y, x1, y1, x2, y2));
                        cx = x2; cy = y2; lastCubic = true;
                        break;
                    }
                    case 'S':
                    {
                        float x1 = lastCubic ? 2 * x - cx : x, y1 = lastCubic ? 2 * y - cy : y;
                        float x2 = ox + N(), y2 = oy + N();
                        x = ox + N(); y = oy + N();
                        ops.Add(new IconOp(IconOp.Kind.Cubic, x, y, x1, y1, x2, y2));
                        cx = x2; cy = y2; lastCubic = true;
                        break;
                    }
                    case 'A':
                    {
                        float rx = N(), ry = N(), rot = N(), large = Flag(), sweep = Flag();
                        float ex = ox + N(), ey = oy + N();
                        Arc(x, y, rx, ry, rot, large != 0, sweep != 0, ex, ey, ops);
                        x = ex; y = ey; lastCubic = false;
                        break;
                    }
                    case 'Z':
                        ops.Add(new IconOp(IconOp.Kind.Close));
                        x = sx; y = sy; lastCubic = false;
                        if (Num()) throw new FormatException("icon path: a number after Z");
                        break;
                    default: throw new FormatException("icon path: unknown command " + cmd);
                }
            }
        }

        // An ellipse as four quarter curves, starting at its right
        public static void Ellipse(float cx, float cy, float rx, float ry, List<IconOp> ops)
        {
            float kx = rx * Kappa, ky = ry * Kappa;
            ops.Add(new IconOp(IconOp.Kind.Move, cx + rx, cy));
            ops.Add(new IconOp(IconOp.Kind.Cubic, cx, cy + ry, cx + rx, cy + ky, cx + kx, cy + ry));
            ops.Add(new IconOp(IconOp.Kind.Cubic, cx - rx, cy, cx - kx, cy + ry, cx - rx, cy + ky));
            ops.Add(new IconOp(IconOp.Kind.Cubic, cx, cy - ry, cx - rx, cy - ky, cx - kx, cy - ry));
            ops.Add(new IconOp(IconOp.Kind.Cubic, cx + rx, cy, cx + kx, cy - ry, cx + rx, cy - ky));
            ops.Add(new IconOp(IconOp.Kind.Close));
        }

        // A rectangle, its corners rounded by r
        public static void Rect(float x, float y, float w, float h, float r, List<IconOp> ops)
        {
            r = Math.Min(r, Math.Min(w, h) / 2);
            float k = r * (1 - Kappa);
            ops.Add(new IconOp(IconOp.Kind.Move, x + r, y));
            ops.Add(new IconOp(IconOp.Kind.Line, x + w - r, y));
            if (r > 0) ops.Add(new IconOp(IconOp.Kind.Cubic, x + w, y + r, x + w - k, y, x + w, y + k));
            ops.Add(new IconOp(IconOp.Kind.Line, x + w, y + h - r));
            if (r > 0) ops.Add(new IconOp(IconOp.Kind.Cubic, x + w - r, y + h, x + w, y + h - k, x + w - k, y + h));
            ops.Add(new IconOp(IconOp.Kind.Line, x + r, y + h));
            if (r > 0) ops.Add(new IconOp(IconOp.Kind.Cubic, x, y + h - r, x + k, y + h, x, y + h - k));
            ops.Add(new IconOp(IconOp.Kind.Line, x, y + r));
            if (r > 0) ops.Add(new IconOp(IconOp.Kind.Cubic, x + r, y, x, y + k, x + k, y));
            ops.Add(new IconOp(IconOp.Kind.Close));
        }

        // SVG's endpoint arc as cubic curves (the W3C's centre conversion, then at most a quarter turn per curve)
        public static void Arc(float x0, float y0, float rx, float ry, float rotDeg, bool large, bool sweep, float x, float y, List<IconOp> ops)
        {
            if (rx == 0 || ry == 0 || (x0 == x && y0 == y)) { ops.Add(new IconOp(IconOp.Kind.Line, x, y)); return; }
            double phi = rotDeg * Math.PI / 180, cos = Math.Cos(phi), sin = Math.Sin(phi);
            double dx = (x0 - x) / 2.0, dy = (y0 - y) / 2.0;
            double x1p = cos * dx + sin * dy, y1p = -sin * dx + cos * dy;
            double arx = Math.Abs(rx), ary = Math.Abs(ry);
            double lambda = x1p * x1p / (arx * arx) + y1p * y1p / (ary * ary);
            if (lambda > 1) { arx *= Math.Sqrt(lambda); ary *= Math.Sqrt(lambda); }
            double num = arx * arx * ary * ary - arx * arx * y1p * y1p - ary * ary * x1p * x1p;
            double den = arx * arx * y1p * y1p + ary * ary * x1p * x1p;
            double co = Math.Sqrt(Math.Max(0, num / den)) * (large == sweep ? -1 : 1);
            double cxp = co * arx * y1p / ary, cyp = -co * ary * x1p / arx;
            double cx = cos * cxp - sin * cyp + (x0 + x) / 2.0, cy = sin * cxp + cos * cyp + (y0 + y) / 2.0;
            double Angle(double ux, double uy, double vx, double vy)
            {
                double a = Math.Atan2(ux * vy - uy * vx, ux * vx + uy * vy);
                return a;
            }
            double t1 = Angle(1, 0, (x1p - cxp) / arx, (y1p - cyp) / ary);
            double dt = Angle((x1p - cxp) / arx, (y1p - cyp) / ary, (-x1p - cxp) / arx, (-y1p - cyp) / ary);
            if (!sweep && dt > 0) dt -= 2 * Math.PI;
            else if (sweep && dt < 0) dt += 2 * Math.PI;
            int segs = (int)Math.Ceiling(Math.Abs(dt) / (Math.PI / 2) - 1e-6);
            double step = dt / Math.Max(1, segs), k = 4.0 / 3.0 * Math.Tan(step / 4);
            for (int s = 0; s < segs; s++)
            {
                double a1 = t1 + s * step, a2 = a1 + step;
                double c1 = Math.Cos(a1), s1 = Math.Sin(a1), c2 = Math.Cos(a2), s2 = Math.Sin(a2);
                (double, double) P(double px, double py) => (cos * arx * px - sin * ary * py + cx, sin * arx * px + cos * ary * py + cy);
                var p1 = P(c1 - k * s1, s1 + k * c1);
                var p2 = P(c2 + k * s2, s2 - k * c2);
                var p = P(c2, s2);
                ops.Add(new IconOp(IconOp.Kind.Cubic, (float)p.Item1, (float)p.Item2, (float)p1.Item1, (float)p1.Item2, (float)p2.Item1, (float)p2.Item2));
            }
        }
    }
}
