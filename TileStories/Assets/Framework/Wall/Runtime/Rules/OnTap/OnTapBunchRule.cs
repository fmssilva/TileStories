// On tap's balloon bunch: slots, the bloom and the ties
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Wall
{
    // The balloon bunch (the Lab's on-tap-compose.js tcpBunchFit, tcpTiesDraw, tcpTieAt, rounds L3b, L3c, L3e; Compose › Buttons place On
    // strings, Picture piece, Sub-buttons Float up; TAP_DECL.bunch). Px of the float, y down; angles in degrees, 0 = right, 90 = down.
    //   - A balloon body: the bunch is held like a bunch: every small balloon's string meets the main string at the hand (HandPt under the
    //     balloon's tie, TieH under the core); they fan up from it StepDeg apart (never wider than SpreadDeg either side), the inner ones
    //     LenPt[0] from it and the outer LenPt[1]; the picture balloon behind its shoulder (PicAt of the core).
    //   - A landscape band (L3e): held beside the balloon, a staggered pair of columns from its shoulder down (every other one 2.3 radii
    //     out), the picture balloon at the other shoulder; the hand LandK nearer.
    //   - A panel: its small balloons in a row hanging under it, every other one a gap lower; the picture balloon over its top corner.
    //   - Media open (bloom): its kinds on an arc of KindsRPt round the Media balloon (the hub; else the last item, else the hand) on its
    //     outer side, from KindsFromDeg to KindsToDeg, the first lowest; on a landscape band LandRK farther, LandFrom..LandTo; at text L / XL
    //     BigFrom..BigTo, and on a portrait balloon the kinds take the other small balloons' places first (those give way).
    //   - The bunch's box grows round every item, so the spot solver sees the whole bunch.
    public static class OnTapBunchRule
    {
        private const double Rad = Math.PI / 180;

        // The bunch laid out: the core (the body, W x H), the buttons in their order, the picture balloon (null none), Media's kinds (empty: closed)
        public static TapBunchLayout Layout(double coreW, double coreH, bool balloon, bool land, bool bigText, IReadOnlyList<TapBunchItem> buttons,
            TapBunchItem picture = null, IReadOnlyList<TapBunchItem> kinds = null, TapBunchDecl decl = null)
        {
            var B = decl ?? OnTapDecl.Bunch;
            buttons = buttons ?? new TapBunchItem[0];
            kinds = kinds ?? new TapBunchItem[0];
            int n = buttons.Count;
            double gap = B.GapPt, tx = coreW / 2, ty = coreH + B.TieH;
            double step = n > 1 ? Math.Min(B.StepDeg, 2 * B.SpreadDeg / (n - 1)) : 0;
            bool held = balloon && land;
            double y0c = coreH * 0.08, hMax = Math.Max(0, n > 0 ? buttons.Max(b => b.H) : 0);
            double stc = n > 1 ? Math.Max((coreH + B.TieH - y0c) / (n - 1) * 0.7, hMax * 0.62) : 0;
            var items = new List<TapBunchItem>();
            var cen = new List<SpotPoint>();
            for (int i = 0; i < n; i++)
            {
                var e = buttons[i];
                double u = n > 1 ? (i - (n - 1) / 2.0) / ((n - 1) / 2.0) : 0;
                if (held)
                {
                    double rb = Math.Max(e.BallW, e.BallH) / 2;
                    cen.Add(new SpotPoint(coreW + gap + rb + (i % 2 == 1 ? rb * 2.3 : 0), y0c + i * stc));
                }
                else if (balloon)
                {
                    double th = (i - (n - 1) / 2.0) * step * Rad, bk = land ? B.LandK : 1, len = (B.LenPt[0] + (B.LenPt[1] - B.LenPt[0]) * Math.Abs(u)) * bk;
                    cen.Add(new SpotPoint(tx + len * Math.Sin(th), ty + B.HandPt * bk - len * Math.Cos(th)));
                }
                else
                {
                    double r = Math.Max(e.BallW, e.BallH) / 2 + gap;
                    cen.Add(new SpotPoint(coreW * (i + 0.5) / n, coreH + r + (i % 2 == 1 ? gap : 0)));
                }
                items.Add(e);
            }
            if (picture != null)
            {
                cen.Add(held ? new SpotPoint(coreW * (1 - B.PicAt[0]), coreH * B.PicAt[1])
                    : balloon ? new SpotPoint(coreW * B.PicAt[0], coreH * B.PicAt[1])
                    : new SpotPoint(coreW - picture.BallW / 2, -picture.BallH / 2 + gap));
                items.Add(picture);
            }
            int hub = -1;
            var gone = new List<int>();
            if (kinds.Count > 0)
            {
                hub = -1;
                for (int i = 0; i < n; i++)
                    if (buttons[i].Media) { hub = i; break; }
                if (hub < 0) hub = cen.Count - 1;
                var h = hub >= 0 ? cen[hub] : new SpotPoint(tx, ty);
                double side = h.X >= tx ? 1 : -1, kr = B.KindsRPt * (land ? B.LandRK : 1);
                double k0 = land ? B.LandFromDeg : bigText ? B.BigFromDeg : B.KindsFromDeg, k1 = land ? B.LandToDeg : bigText ? B.BigToDeg : B.KindsToDeg;
                var spots = new List<int>();
                if (bigText && !land && balloon)
                    for (int i = 0; i < n; i++)
                        if (i != hub) spots.Add(i);
                int m = kinds.Count, rest = Math.Max(0, m - spots.Count);
                gone.AddRange(spots.Take(m));
                for (int j = 0; j < m; j++)
                {
                    if (j < spots.Count) cen.Add(cen[spots[j]]);
                    else
                    {
                        int jj = j - spots.Count, mm = spots.Count > 0 ? rest : m;
                        double a = (mm > 1 ? k1 + (k0 - k1) * jj / (mm - 1) : (k0 + k1) / 2) * Rad;
                        cen.Add(new SpotPoint(h.X + side * kr * Math.Cos(a), h.Y + kr * Math.Sin(a)));
                    }
                    items.Add(kinds[j]);
                }
            }
            // each item's corner from its ball's centre; the box round them all and the core
            var at = new List<SpotPoint>();
            double x0 = 0, y0 = 0, x1 = coreW, y1 = coreH;
            for (int i = 0; i < cen.Count; i++)
            {
                var it = items[i];
                var p = new SpotPoint(cen[i].X - it.BallX - it.BallW / 2, cen[i].Y - it.BallY - it.BallH / 2);
                at.Add(p);
                x0 = Math.Min(x0, p.X);
                y0 = Math.Min(y0, p.Y);
                x1 = Math.Max(x1, p.X + it.W);
                y1 = Math.Max(y1, p.Y + it.H);
            }
            var moved = at.Select(p => new SpotPoint(p.X - x0, p.Y - y0)).ToList();
            int np = picture != null ? 1 : 0;
            return new TapBunchLayout(x1 - x0, Math.Max(y1, coreH + (balloon ? 10 : 0)) - y0, new SpotPoint(-x0, -y0), moved.Take(n).ToList(),
                picture != null ? moved[n] : (SpotPoint?)null, moved.Skip(n + np).ToList(), hub, gone);
        }

        // Where the core's tie is, from which the main string leaves for the marker (the balloon's foot plus its tie; px of the core)
        public static SpotPoint Tie(double coreW, double coreH, TapBunchDecl decl = null) => new SpotPoint(coreW / 2, coreH + (decl ?? OnTapDecl.Bunch).TieH);

        // How far along the main string (from its end at the body) the i-th small balloon's tie meets it: a balloon's at the hand, a
        // panel's at its seeded point (tcpTiesDraw); s the float's scale
        public static double TieDistance(int i, bool balloon, bool land, double s, TapBunchDecl decl = null)
        {
            var B = decl ?? OnTapDecl.Bunch;
            return (balloon ? B.HandPt * (land ? B.LandK : 1) : B.TiePt[i % B.TiePt.Length]) * s;
        }

        // A point d px along the main string from its end at the body (points from the marker to the body) (tcpTieAt); past its start, the start
        public static SpotPoint TieAt(IReadOnlyList<SpotPoint> points, double d)
        {
            double acc = 0;
            for (int i = points.Count - 1; i > 0; i--)
            {
                var a = points[i];
                var b = points[i - 1];
                double l = Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
                if (acc + l >= d)
                {
                    double t = (d - acc) / (l == 0 ? 1 : l);
                    return new SpotPoint(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
                }
                acc += l;
            }
            return points[0];
        }
    }
}
