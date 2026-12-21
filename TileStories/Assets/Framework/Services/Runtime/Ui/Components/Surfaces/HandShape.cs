// KIT-FIX (19 Dec, AT-275): Playful's hand-drawn shape. The rounded box's outline is bent outward or inward by slow waves along it and by
// uneven corners, from the brush's seed. The ink (HandPenRule.BrushSides) walks it, and the face, glass, light and shadow (TsVolume, TsGlint)
// are moved onto it, so a button or a panel reads as drawn by hand and never as a perfect rounded rectangle.
using System;
using UnityEngine;

namespace TileStories.Services
{
    public sealed class HandShape
    {
        private const double Turn = 6.283185307179586, Main = 0.72, SmallSide = 110, Least = 0.5, CornerShare = 0.6, CornerCap = 1.5, Band = 12, BandShare = 0.4;

        public readonly double W, H, R, Perimeter, Amp, Reach;
        private readonly double _k1, _k2, _g1, _g2, _lt, _lr, _arc, _corner;
        private readonly double[] _jitter = new double[4], _mid = new double[4];

        private HandShape(double w, double h, double r, HandPen pen, int seed)
        {
            W = w; H = h; R = Math.Max(0, Math.Min(r, Math.Min(w, h) / 2));
            _lt = W - 2 * R; _lr = H - 2 * R; _arc = Math.PI / 2 * R;
            Perimeter = Math.Max(1e-6, 2 * _lt + 2 * _lr + 4 * _arc);
            var rnd = HandShapeRule.Rnd(seed * 31 + 7);
            _g1 = rnd() * Turn; _g2 = rnd() * Turn;
            for (int i = 0; i < 4; i++) _jitter[i] = rnd() * 2 - 1;
            _k1 = Math.Max(1, Math.Round(pen.ShapeWaves));
            _k2 = 2 * _k1 + 1;
            Amp = pen.ShapeWobble * Math.Max(Least, Math.Min(1, Math.Min(w, h) / SmallSide));
            _corner = Math.Min(pen.CornerJitter * R * CornerShare, Amp * CornerCap);
            _mid[0] = _lt + _arc / 2;
            _mid[1] = _lt + _arc + _lr + _arc / 2;
            _mid[2] = 2 * _lt + 2 * _arc + _lr + _arc / 2;
            _mid[3] = 2 * _lt + 3 * _arc + 2 * _lr + _arc / 2;
            Reach = Amp + _corner;
        }

        public static HandShape Of(HandSpec s) =>
            s?.Pen is { Brush: true } pen && pen.ShapeWobble > 0 && s.W >= 1 && s.H >= 1 ? new HandShape(s.W, s.H, s.Shape == HandShapeKind.Box ? s.R : Math.Min(s.W, s.H) / 2, pen, s.Seed) : null;

        public double Offset(double u)
        {
            u -= Math.Floor(u);
            double off = Amp * (Main * Math.Sin(Turn * _k1 * u + _g1) + (1 - Main) * Math.Sin(Turn * _k2 * u + _g2));
            if (_corner <= 0) return off;
            double s = u * Perimeter, reach = _arc + R * 0.5;
            for (int i = 0; i < 4; i++)
            {
                double d = Math.Abs(s - _mid[i]);
                d = Math.Min(d, Perimeter - d);
                if (d >= reach) continue;
                double c = Math.Cos(Math.PI / 2 * d / reach);
                off -= _jitter[i] * _corner * c * c;
            }
            return off;
        }

        public (double u, double nx, double ny, double depth) Nearest(double x, double y)
        {
            double r = R, cx = Math.Max(r, Math.Min(W - r, x)), cy = Math.Max(r, Math.Min(H - r, y)), dx = x - cx, dy = y - cy;
            double s, nx, ny, depth;
            if (dx == 0 && dy == 0)
            {
                double top = y, right = W - x, bottom = H - y, left = x, m = Math.Min(Math.Min(top, right), Math.Min(bottom, left));
                if (m == top) { s = x - r; nx = 0; ny = -1; }
                else if (m == right) { s = _lt + _arc + (y - r); nx = 1; ny = 0; }
                else if (m == bottom) { s = _lt + 2 * _arc + _lr + (W - r - x); nx = 0; ny = 1; }
                else { s = 2 * _lt + 3 * _arc + _lr + (H - r - y); nx = -1; ny = 0; }
                return (s / Perimeter, nx, ny, r + m);
            }
            double len = Math.Sqrt(dx * dx + dy * dy);
            nx = dx / len; ny = dy / len; depth = r - len;
            double a = Math.Atan2(dy, dx);
            if (dx != 0 && dy != 0)
            {
                if (dx > 0 && dy < 0) s = _lt + r * (a + Math.PI / 2);
                else if (dx > 0) s = _lt + _arc + _lr + r * a;
                else if (dy > 0) s = 2 * _lt + 2 * _arc + _lr + r * (a - Math.PI / 2);
                else s = 2 * _lt + 3 * _arc + 2 * _lr + r * (a + Math.PI);
            }
            else if (dy < 0) s = x - r;
            else if (dx > 0) s = _lt + _arc + (y - r);
            else if (dy > 0) s = _lt + 2 * _arc + _lr + (W - r - x);
            else s = 2 * _lt + 3 * _arc + _lr + (H - r - y);
            return (((s / Perimeter) % 1 + 1) % 1, nx, ny, depth);
        }

        public double Depth => Math.Min(Band, Math.Min(W, H) * BandShare);

        // how far in from a side the face still moves: its corner, or the band
        public double Inside => Math.Max(Depth, R);

        public Vector2 Shift(double x, double y)
        {
            var (u, nx, ny, depth) = Nearest(x, y);
            double band = Depth, weight = depth <= 0 ? 1 : Math.Max(0, 1 - depth / band);
            if (weight <= 0) return Vector2.zero;
            double off = Offset(u) * weight;
            return new Vector2((float)(nx * off), (float)(ny * off));
        }
    }
}
