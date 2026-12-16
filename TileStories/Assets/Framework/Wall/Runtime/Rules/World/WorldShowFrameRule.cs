// The Show frame on the wall: a target's 4 corners seen in perspective, at least 44 pt, kept in the screen band
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    // One frame's answer: the quad to draw (top-left, top-right, bottom-right, bottom-left; the screen UI's points) and its centre, or
    // off the band (the client shows the edge guide instead, DC-214)
    public sealed class WorldFrame
    {
        public Vector2[] Quad;
        public ScreenPoint Centre;
        // Where the edge guide points when off: the centre, or (the target crossing the band's edge) just past the edge it crosses
        public ScreenPoint Toward;
        public bool OnBand;
    }

    // The Show frame on a wall target (DC-197, DC-214; dc3 DC7 §2 c; the App tab's 1.2.4 look is TsShowFrame's): the target's 4 world
    // corners projected each frame (a perspective quad), grown about its centre until each side is at least ShowFrameRule.PointSize
    // (44 pt: a marker or a point gets the 44 pt frame), moved inside the screen band (never shrunk: the band is the camera's area);
    // its centre off the band (or a corner behind the camera) = off: the edge guide first. The target crossing the band's edge (a marker
    // half under a panel, DC-289) = off too, the edge guide toward that edge: the frame is never moved off what it frames. Pure.
    public static class WorldShowFrameRule
    {
        // A world point on the screen through a view-projection matrix (the camera's projection * worldToCamera): the screen UI's points
        // from the top-left of a pxW x pxH camera at ptPerPx, and whether it is behind the camera
        public static ScreenPoint Project(Vector3 world, Matrix4x4 viewProjection, double pxW, double pxH, double ptPerPx)
        {
            var c = viewProjection * new Vector4(world.x, world.y, world.z, 1f);
            bool behind = c.w <= 1e-6f;
            float w = Mathf.Abs(c.w) < 1e-6f ? 1e-6f : Mathf.Abs(c.w);
            double x = (c.x / w + 1) * 0.5 * pxW, y = (c.y / w + 1) * 0.5 * pxH;
            if (behind) { x = pxW - x; y = pxH - y; }
            return new ScreenPoint(x * ptPerPx, (pxH - y) * ptPerPx, behind);
        }

        // The 4 seen corners → the frame: grown to `min` pt a side about the centre, moved into the band; off when a corner is behind the
        // camera or the centre is outside the band
        public static WorldFrame Of(IReadOnlyList<ScreenPoint> seen, ScreenRect band, double? minSide = null)
        {
            if (seen == null || seen.Count != 4) return new WorldFrame { OnBand = false };
            double min = minSide ?? ShowFrameRule.PointSize;
            double cx = 0, cy = 0;
            bool behind = false;
            foreach (var p in seen) { cx += p.X / 4; cy += p.Y / 4; behind |= p.Behind; }
            var centre = new ScreenPoint(cx, cy, behind);
            bool on = !behind && cx >= band.L && cx <= band.Right && cy >= band.T && cy <= band.Bottom;
            if (!on) return new WorldFrame { Centre = centre, Toward = centre, OnBand = false };

            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            foreach (var p in seen) { x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y); }
            // - crossing the band's edge (DC-289): off, toward the edge it crosses most
            double l = band.L - x0, r = x1 - band.Right, t = band.T - y0, b = y1 - band.Bottom, most = Math.Max(Math.Max(l, r), Math.Max(t, b));
            if (most > 0)
            {
                var toward = most == b ? new ScreenPoint(cx, band.Bottom + 1) : most == t ? new ScreenPoint(cx, band.T - 1)
                    : most == r ? new ScreenPoint(band.Right + 1, cy) : new ScreenPoint(band.L - 1, cy);
                return new WorldFrame { Centre = centre, Toward = toward, OnBand = false };
            }
            var quad = new Vector2[4];
            // - a point (no area seen): the min square round it
            if (x1 - x0 < 1 || y1 - y0 < 1)
            {
                (x0, y0, x1, y1) = (cx - min / 2, cy - min / 2, cx + min / 2, cy + min / 2);
                seen = new[] { new ScreenPoint(x0, y0), new ScreenPoint(x1, y0), new ScreenPoint(x1, y1), new ScreenPoint(x0, y1) };
            }
            double kx = Grow(x1 - x0, min), ky = Grow(y1 - y0, min);
            for (int i = 0; i < 4; i++) quad[i] = new Vector2((float)(cx + (seen[i].X - cx) * kx), (float)(cy + (seen[i].Y - cy) * ky));

            // - inside the band: moved in (a frame wider than the band keeps its centre)
            double qx0 = cx + (x0 - cx) * kx, qx1 = cx + (x1 - cx) * kx, qy0 = cy + (y0 - cy) * ky, qy1 = cy + (y1 - cy) * ky;
            double dx = Shift(qx0, qx1, band.L, band.Right), dy = Shift(qy0, qy1, band.T, band.Bottom);
            for (int i = 0; i < 4; i++) quad[i] += new Vector2((float)dx, (float)dy);
            var at = new ScreenPoint(cx + dx, cy + dy);
            return new WorldFrame { Quad = quad, Centre = at, Toward = at, OnBand = true };
        }

        // The 4 world corners of a square `sizeM` wide round `centre` on the wall's plane (right, up: the wall's axes): a marker's box
        public static Vector3[] Square(Vector3 centre, Vector3 right, Vector3 up, float sizeM)
        {
            Vector3 r = right.normalized * (sizeM / 2f), u = up.normalized * (sizeM / 2f);
            return new[] { centre - r + u, centre + r + u, centre + r - u, centre - r - u };
        }

        // A side's growth to at least `min` (1 when it is already)
        private static double Grow(double side, double min) => side >= min ? 1 : min / side;

        // How far a span [a, b] moves to sit inside [lo, hi] (wider than it: none)
        private static double Shift(double a, double b, double lo, double hi) =>
            b - a > hi - lo ? 0 : a < lo ? lo - a : b > hi ? hi - b : 0;
    }
}
