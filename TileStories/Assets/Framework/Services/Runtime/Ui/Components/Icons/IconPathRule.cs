// One drawing step of an icon: move, line, curve, close.
// Every SVG form reduces to these four; a layer is a run of elements drawn alike (opacity, width as a share of the look's
// stroke, fill, the mood mark); dashes become short lines, a zero dash a dot (U-ICONS-1); ClosedShapes are the sub-paths a duotone fills.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace TileStories.Services
{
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

    public sealed class IconLayer
    {
        public readonly List<IconOp> Ops = new();
        public float Opacity = 1f, Width = 1f, FillOpacity = 1f;
        public bool Fill, Mood;

        public bool SameLook(IconLayer o) => Opacity == o.Opacity && Width == o.Width && Fill == o.Fill && FillOpacity == o.FillOpacity && Mood == o.Mood;
    }

    public static class IconPathRule
    {
        private static readonly Regex Element = new Regex("<(path|circle|ellipse|rect)\\s([^>]*)/?>");
        private static readonly Regex Attribute = new Regex("([a-z-]+)=\"([^\"]*)\"");
        private static readonly Regex Token = new Regex("[A-Za-z]|[-+]?(?:\\d+\\.?\\d*|\\.\\d+)(?:[eE][-+]?\\d+)?");
        private const float Kappa = 0.5522848f;
        public const string MoodMark = "mood";

        public static List<IconOp> ClosedShapes(List<IconLayer> layers)
        {
            var shapes = new List<IconOp>();
            foreach (var layer in layers)
            {
                if (layer.Fill || layer.Mood) continue;
                int from = -1;
                for (int i = 0; i <= layer.Ops.Count; i++)
                {
                    bool end = i == layer.Ops.Count || layer.Ops[i].Op == IconOp.Kind.Move;
                    if (!end) continue;
                    if (from >= 0 && layer.Ops[i - 1].Op == IconOp.Kind.Close) shapes.AddRange(layer.Ops.GetRange(from, i - from));
                    from = i;
                }
            }
            return shapes;
        }

        public static List<IconOp> Parse(string svg)
        {
            var ops = new List<IconOp>();
            foreach (var layer in Layers(svg)) ops.AddRange(layer.Ops);
            return ops;
        }

        public static List<IconLayer> Layers(string svg)
        {
            var layers = new List<IconLayer>();
            foreach (Match e in Element.Matches(svg ?? ""))
            {
                var a = new Dictionary<string, string>();
                foreach (Match m in Attribute.Matches(e.Groups[2].Value)) a[m.Groups[1].Value] = m.Groups[2].Value;
                float F(string k, float otherwise = 0f) => a.TryGetValue(k, out var v) ? float.Parse(v, CultureInfo.InvariantCulture) : otherwise;
                var ops = new List<IconOp>();
                switch (e.Groups[1].Value)
                {
                    case "path": Path(a.TryGetValue("d", out var d) ? d : "", ops); break;
                    case "circle": Ellipse(F("cx"), F("cy"), F("r"), F("r"), ops); break;
                    case "ellipse": Ellipse(F("cx"), F("cy"), F("rx"), F("ry"), ops); break;
                    case "rect": Rect(F("x"), F("y"), F("width"), F("height"), a.ContainsKey("rx") ? F("rx") : F("ry"), ops); break;
                }
                if (a.TryGetValue("stroke-dasharray", out var dash)) ops = Dashed(ops, Numbers(dash));
                var look = new IconLayer
                {
                    Opacity = F("opacity", 1f), Width = F("stroke-width", 2f) / 2f, FillOpacity = F("fill-opacity", 1f),
                    Fill = a.TryGetValue("fill", out var fill) && fill != "none",
                    Mood = a.TryGetValue("class", out var cls) && cls == MoodMark,
                };
                var last = layers.Count > 0 ? layers[layers.Count - 1] : null;
                if (last == null || !last.SameLook(look)) layers.Add(last = look);
                last.Ops.AddRange(ops);
            }
            return layers;
        }

        private static List<float> Numbers(string list)
        {
            var n = new List<float>();
            foreach (Match m in Token.Matches(list)) n.Add(float.Parse(m.Value, CultureInfo.InvariantCulture));
            return n;
        }

        public static List<IconOp> Dashed(List<IconOp> ops, List<float> pattern)
        {
            float total = 0f;
            foreach (float p in pattern) total += Math.Max(0f, p);
            if (pattern.Count == 0 || total <= 0f) return ops;
            if (pattern.Count % 2 == 1) pattern.AddRange(pattern.ToArray());
            var outOps = new List<IconOp>();
            foreach (var line in Polylines(ops))
            {
                int at = 0;
                float left = pattern[0], ox = line[0].x, oy = line[0].y;
                bool on = true;
                if (left <= 0f) { outOps.Add(new IconOp(IconOp.Kind.Move, ox, oy)); outOps.Add(new IconOp(IconOp.Kind.Line, ox + 0.01f, oy)); }
                else outOps.Add(new IconOp(IconOp.Kind.Move, ox, oy));
                for (int i = 1; i < line.Count; i++)
                {
                    float x0 = line[i - 1].x, y0 = line[i - 1].y, x1 = line[i].x, y1 = line[i].y;
                    float len = (float)Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)), done = 0f;
                    while (len - done > 1e-4f)
                    {
                        float step = Math.Min(left, len - done);
                        done += step;
                        left -= step;
                        float px = x0 + (x1 - x0) * done / len, py = y0 + (y1 - y0) * done / len;
                        outOps.Add(new IconOp(on ? IconOp.Kind.Line : IconOp.Kind.Move, px, py));
                        if (left > 1e-4f) continue;
                        at = (at + 1) % pattern.Count;
                        left = pattern[at];
                        on = at % 2 == 0;
                        if (on && left <= 1e-4f) { outOps.Add(new IconOp(IconOp.Kind.Move, px, py)); outOps.Add(new IconOp(IconOp.Kind.Line, px + 0.01f, py)); }
                    }
                }
            }
            return outOps;
        }

        private static List<List<(float x, float y)>> Polylines(List<IconOp> ops)
        {
            var lines = new List<List<(float x, float y)>>();
            List<(float x, float y)> cur = null;
            (float x, float y) start = (0, 0), pen = (0, 0);
            foreach (var op in ops)
            {
                switch (op.Op)
                {
                    case IconOp.Kind.Move: cur = new List<(float, float)> { (op.X, op.Y) }; lines.Add(cur); start = pen = (op.X, op.Y); break;
                    case IconOp.Kind.Line: cur?.Add((op.X, op.Y)); pen = (op.X, op.Y); break;
                    case IconOp.Kind.Cubic:
                        for (int s = 1; s <= 12; s++)
                        {
                            float t = s / 12f, u = 1 - t;
                            cur?.Add((u * u * u * pen.x + 3 * u * u * t * op.X1 + 3 * u * t * t * op.X2 + t * t * t * op.X,
                                      u * u * u * pen.y + 3 * u * u * t * op.Y1 + 3 * u * t * t * op.Y2 + t * t * t * op.Y));
                        }
                        pen = (op.X, op.Y);
                        break;
                    case IconOp.Kind.Close: cur?.Add(start); pen = start; break;
                }
            }
            lines.RemoveAll(l => l.Count < 2);
            return lines;
        }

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
                    case 'Q':
                    {
                        float qx = ox + N(), qy = oy + N();
                        float ex = ox + N(), ey = oy + N();
                        ops.Add(new IconOp(IconOp.Kind.Cubic, ex, ey, x + 2f / 3f * (qx - x), y + 2f / 3f * (qy - y), ex + 2f / 3f * (qx - ex), ey + 2f / 3f * (qy - ey)));
                        x = ex; y = ey; lastCubic = false;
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
