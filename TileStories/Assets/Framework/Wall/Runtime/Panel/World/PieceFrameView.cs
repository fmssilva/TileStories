// A laid photo's or video's world frame: quads in its mesh.
// PieceFrameRule's bands and light round the picture on a rounded contour (the kit's piece radius), in the kit's piece inks (ShowFrameRule.Piece: the Premium light look in all 4 looks, §20i): the raised shadow, glass rim (chosen gold), under-line, kit outline (chosen CTA) with the frame's gold glow; the light white, chosen gold with a white head, its halo past the rim.
// PictureQuadContent appends it as its third sub-mesh each frame (WorldPiece.Dress asks) and rounds the picture on the same contour (RadiusM); sizes in points over the piece's points per metre; no garbage.
using System.Collections.Generic;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Wall
{
    public readonly struct PieceFrameAsk
    {
        public readonly bool On, Chosen, Still;
        public readonly float PtPerM, Phase;
        public readonly double Now;

        public PieceFrameAsk(bool on, bool chosen, float ptPerM, double now, float phase, bool still) =>
            (On, Chosen, PtPerM, Now, Phase, Still) = (on, chosen, ptPerM, now, phase, still);
    }

    internal static class PieceFrameView
    {
        public const int StepsPerSide = 24, StepsPerCorner = 6;

        private static readonly List<Vector2> Centres = new(), Normals = new();
        private static readonly List<float> Shares = new();
        private static readonly Vector2[] Sides = { Vector2.up, Vector2.right, Vector2.down, Vector2.left }, Signs = { new(1f, 1f), new(1f, -1f), new(-1f, -1f), new(-1f, 1f) };

        public static int Append(PieceFrameAsk ask, Vector2 sizeM, Vector2 metresPerUnit, float alpha, List<Vector3> v, List<Vector2> uv, List<Color> c, List<int> t, out float head)
        {
            head = -1f;
            if (!ask.On || alpha <= 0f || ask.PtPerM <= 0f) return 0;
            var ink = ShowFrameRule.Piece(ask.Chosen);
            float m(float pt) => pt / ask.PtPerM;
            int from = v.Count;
            float hx = sizeM.x / 2f, hy = sizeM.y / 2f;
            float rim = m(PieceFrameRule.RimPt), under = m(PieceFrameRule.UnderPt), line = m(ink.LinePt);
            float radius = RadiusM(ask, sizeM);
            Contour(hx, hy, radius);
            var box = new Box(hx, hy, radius, metresPerUnit, alpha, v, uv, c, t);
            var clear = ink.Shadow;
            clear.a = 0f;
            float drop = Mathf.Min(m(ink.ShadowY), rim);
            box.Band(rim, rim + m(ink.ShadowBlur), ink.Shadow, clear, drop);
            box.Band(rim, rim + under, ink.Under, ink.Under);
            box.Band(0f, rim, ink.Rim, ink.Rim);
            box.Band(rim - line, rim, ink.LineTop, ink.LineBottom);
            if (ask.Chosen)
            {
                var none = ink.Glow;
                none.a = 0f;
                box.Band(rim + under, rim + under + m(ShowFrameRule.GlowWidth), ink.Glow, none);
            }
            head = PieceFrameRule.Head(ask.Now, ask.Phase, PieceFrameRule.LapS(ask.Chosen), ask.Still);
            box.Light(rim + under, rim * PieceFrameRule.Halo, head, CometRule.TailShare, PieceFrameRule.RunAlpha(ask.Chosen), ink.Light, ink.Head);
            return v.Count - from;
        }

        public static float RadiusM(PieceFrameAsk ask, Vector2 sizeM) =>
            !ask.On || ask.PtPerM <= 0f ? 0f : Mathf.Min(ShowFrameRule.Piece(ask.Chosen).RadiusPt / ask.PtPerM, Mathf.Min(sizeM.x, sizeM.y) / 2f);

        private static void Contour(float hx, float hy, float r)
        {
            Centres.Clear();
            Normals.Clear();
            Shares.Clear();
            float ix = hx - r, iy = hy - r;
            var inset = new Vector2(ix, iy);
            float arc = Mathf.PI * r / 2f, perimeter = Mathf.Max(1e-6f, 4f * ix + 4f * iy + 4f * arc), at = 0f;
            for (int k = 0; k < 4; k++)
            {
                Vector2 start = Vector2.Scale(Signs[(k + 3) % 4], inset), end = Vector2.Scale(Signs[k], inset);
                float length = Vector2.Distance(start, end);
                for (int s = 0; s < StepsPerSide; s++)
                {
                    float f = (float)s / StepsPerSide;
                    Centres.Add(Vector2.Lerp(start, end, f));
                    Normals.Add(Sides[k]);
                    Shares.Add((at + length * f) / perimeter);
                }
                at += length;
                for (int s = 0; s < StepsPerCorner; s++)
                {
                    float f = (float)s / StepsPerCorner;
                    Centres.Add(end);
                    Normals.Add(Vector3.Slerp(Sides[k], Sides[(k + 1) % 4], f));
                    Shares.Add((at + arc * f) / perimeter);
                }
                at += arc;
            }
        }

        private static Color Faded(Color k, float a)
        {
            k.a *= a;
            return k;
        }

        private readonly struct Box
        {
            private readonly float _hx, _hy, _r, _alpha;
            private readonly Vector2 _mpu;
            private readonly List<Vector3> _v;
            private readonly List<Vector2> _uv;
            private readonly List<Color> _c;
            private readonly List<int> _t;

            public Box(float hx, float hy, float r, Vector2 mpu, float alpha, List<Vector3> v, List<Vector2> uv, List<Color> c, List<int> t) =>
                (_hx, _hy, _r, _mpu, _alpha, _v, _uv, _c, _t) = (hx, hy, r, new Vector2(Mathf.Max(1e-6f, mpu.x), Mathf.Max(1e-6f, mpu.y)), alpha, v, uv, c, t);

            private Vector2 At(int i, float d, float drop) => Centres[i] + Normals[i] * Mathf.Max(0f, _r + d) + Vector2.down * drop;

            private Color Height(Color top, Color bottom, Vector2 p) => Color.Lerp(bottom, top, Mathf.InverseLerp(-_hy, _hy, p.y));

            public void Band(float d0, float d1, Color inner, Color outer, float drop)
            {
                if (d1 <= d0 || (inner.a <= 0f && outer.a <= 0f)) return;
                int n = Centres.Count;
                for (int i = 0; i < n; i++)
                {
                    int j = (i + 1) % n;
                    Quad(At(i, d1, drop), At(j, d1, drop), At(j, d0, drop), At(i, d0, drop), outer, outer, inner, inner);
                }
            }

            public void Band(float d0, float d1, Color top, Color bottom)
            {
                if (d1 <= d0 || (top.a <= 0f && bottom.a <= 0f)) return;
                int n = Centres.Count;
                for (int i = 0; i < n; i++)
                {
                    int j = (i + 1) % n;
                    Vector2 a = At(i, d1, 0f), b = At(j, d1, 0f), cc = At(j, d0, 0f), d = At(i, d0, 0f);
                    Quad(a, b, cc, d, Height(top, bottom, a), Height(top, bottom, b), Height(top, bottom, cc), Height(top, bottom, d));
                }
            }

            public void Light(float rim, float halo, float head, float tail, float strength, Color body, Color tip)
            {
                if (strength <= 0f) return;
                int n = Centres.Count;
                for (int i = 0; i < n; i++)
                {
                    int j = (i + 1) % n;
                    float a0 = PieceFrameRule.Alpha(Shares[i], head, tail), a1 = PieceFrameRule.Alpha(j == 0 ? 1f : Shares[j], head, tail);
                    if (a0 <= 0f && a1 <= 0f) continue;
                    Color k0 = Faded(Color.Lerp(body, tip, a0 * a0), a0 * strength), k1 = Faded(Color.Lerp(body, tip, a1 * a1), a1 * strength);
                    Quad(At(i, rim, 0f), At(j, rim, 0f), At(j, 0f, 0f), At(i, 0f, 0f), k0, k1, k1, k0);
                    if (halo <= 0f) continue;
                    Quad(At(i, rim + halo, 0f), At(j, rim + halo, 0f), At(j, rim, 0f), At(i, rim, 0f), Faded(k0, 0f), Faded(k1, 0f), k1, k0);
                }
            }

            private void Quad(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Color k0, Color k1, Color k2, Color k3)
            {
                int at = _v.Count;
                Add(p0, k0);
                Add(p1, k1);
                Add(p2, k2);
                Add(p3, k3);
                _t.Add(at); _t.Add(at + 1); _t.Add(at + 2);
                _t.Add(at); _t.Add(at + 2); _t.Add(at + 3);
            }

            private void Add(Vector2 metres, Color k)
            {
                _v.Add(new Vector3(metres.x / _mpu.x, metres.y / _mpu.y, 0f));
                _uv.Add(Vector2.zero);
                k.a *= _alpha;
                _c.Add(k);
            }
        }
    }
}
