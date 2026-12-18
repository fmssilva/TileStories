using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // The Guide panel's Live ground (AT-242/245/247, V11 `design_review/at1/v11/v11_mock.html`), pure: the soft shapes that drift under
    // its frost, one 24 s cycle (--ts-duration-live-lights). Two forms, chosen per look by the theme number --ts-live-ground:
    //   - Lights (0, V9 A): three soft round lights (gold, a touch of blue, warm) drifting on their own paths;
    //   - Cloud (1, Playful dark, AT-245): five irregular soft lobes, navy -> warm gold, turning and stretching slowly; no lines, no flare.
    // Each blob: its box in the ground (lights: pt from the ground's top-left, the ground 30 pt past the panel; cloud: shares of a ground 40
    // pt past it), its corner radii (CSS border-radius shares, x then y), its radial stops (share of the radius -> one of its colour tokens,
    // the last stop clear), its blur (pt) and its keyframes (share of the cycle -> translate, rotate, scale), eased in-out per segment as CSS.
    public static class LiveGroundRule
    {
        public const string GroundToken = "--ts-live-ground", FrostToken = "--ts-live-frost";
        // The blobs' alpha curve for Unity's linear blend (the mockup blends in sRGB): k per look; 1 or none = as baked
        public const string SeenToken = "--ts-live-seen";
        public const int Lights = 0, Cloud = 1;

        public readonly struct Key
        {
            public readonly float At, X, Y, Rotate, ScaleX, ScaleY;
            public Key(float at, float x, float y, float rotate = 0f, float scaleX = 1f, float scaleY = float.NaN)
            {
                At = at; X = x; Y = y; Rotate = rotate; ScaleX = scaleX; ScaleY = float.IsNaN(scaleY) ? scaleX : scaleY;
            }
        }

        public readonly struct Stop
        {
            public readonly float At;
            public readonly string Token;
            public Stop(float at, string token) { At = at; Token = token; }
        }

        public sealed class Blob
        {
            public float Left, Top, Width, Height;
            public bool Shares;
            public float[] Radii = { .5f, .5f, .5f, .5f, .5f, .5f, .5f, .5f };
            public Stop[] Stops;
            public float Blur;
            public Key[] Keys;
        }

        public readonly struct Pose
        {
            public readonly float X, Y, Rotate, ScaleX, ScaleY;
            public Pose(float x, float y, float rotate, float scaleX, float scaleY) { X = x; Y = y; Rotate = rotate; ScaleX = scaleX; ScaleY = scaleY; }
        }

        // How far the ground reaches past the panel on every side (pt)
        public static float Outset(int form) => form == Cloud ? 40f : 30f;

        private static readonly float[] Round = { .5f, .5f, .5f, .5f, .5f, .5f, .5f, .5f };

        public static readonly IReadOnlyList<Blob> LightBlobs = new[]
        {
            new Blob { Left = 0f, Top = 60f, Width = 290f, Height = 220f, Radii = Round, Blur = 22f, Stops = new[] { new Stop(0f, TsLight.LiveLight1) },
                Keys = new[] { new Key(0f, 0f, 0f), new Key(1f / 3f, 120f, 70f, 0f, 1.15f), new Key(2f / 3f, 40f, 140f, 0f, .9f), new Key(1f, 0f, 0f) } },
            new Blob { Left = 190f, Top = 130f, Width = 260f, Height = 210f, Radii = Round, Blur = 22f, Stops = new[] { new Stop(0f, TsLight.LiveLight2) },
                Keys = new[] { new Key(0f, 0f, 0f), new Key(1f / 3f, -150f, -60f, 0f, .9f), new Key(2f / 3f, -60f, -120f, 0f, 1.2f), new Key(1f, 0f, 0f) } },
            new Blob { Left = 120f, Top = -10f, Width = 220f, Height = 150f, Radii = Round, Blur = 22f, Stops = new[] { new Stop(0f, TsLight.LiveLight3) },
                Keys = new[] { new Key(0f, 0f, 0f), new Key(.5f, -90f, 150f, 0f, 1.1f), new Key(1f, 0f, 0f) } },
        };

        public const string Cloud1a = "--ts-live-cloud-1a", Cloud1b = "--ts-live-cloud-1b", Cloud1c = "--ts-live-cloud-1c", Cloud2a = "--ts-live-cloud-2a",
            Cloud2b = "--ts-live-cloud-2b", Cloud3a = "--ts-live-cloud-3a", Cloud3b = "--ts-live-cloud-3b", Cloud4 = "--ts-live-cloud-4", Cloud5 = "--ts-live-cloud-5";

        public static readonly string[] CloudTokens = { Cloud1a, Cloud1b, Cloud1c, Cloud2a, Cloud2b, Cloud3a, Cloud3b, Cloud4, Cloud5 };

        public static readonly IReadOnlyList<Blob> CloudBlobs = new[]
        {
            new Blob { Left = .48f, Top = .52f, Width = 320f, Height = 210f, Shares = true, Radii = new[] { .62f, .38f, .55f, .45f, .48f, .60f, .40f, .52f }, Blur = 26f,
                Stops = new[] { new Stop(0f, Cloud1a), new Stop(.45f, Cloud1b), new Stop(.75f, Cloud1c) },
                Keys = new[] { new Key(0f, 0f, 0f), new Key(1f / 3f, -50f, 12f, 18f, 1.12f, .9f), new Key(2f / 3f, -20f, -22f, -12f, .92f, 1.1f), new Key(1f, 0f, 0f) } },
            new Blob { Left = -.06f, Top = .70f, Width = 260f, Height = 160f, Shares = true, Radii = new[] { .40f, .60f, .38f, .62f, .58f, .42f, .58f, .42f }, Blur = 26f,
                Stops = new[] { new Stop(0f, Cloud2a), new Stop(.6f, Cloud2b) },
                Keys = new[] { new Key(0f, 0f, 0f), new Key(1f / 3f, 60f, -10f, -20f, .9f, 1.15f), new Key(2f / 3f, 30f, 10f, 14f, 1.15f, .95f), new Key(1f, 0f, 0f) } },
            new Blob { Left = -.08f, Top = -.14f, Width = 340f, Height = 210f, Shares = true, Radii = new[] { .55f, .45f, .62f, .38f, .40f, .55f, .45f, .60f }, Blur = 26f,
                Stops = new[] { new Stop(0f, Cloud3a), new Stop(.6f, Cloud3b) },
                Keys = new[] { new Key(0f, 0f, 0f), new Key(.5f, 30f, 14f, 20f, 1.1f, .95f), new Key(1f, 0f, 0f) } },
            new Blob { Left = .46f, Top = -.12f, Width = 260f, Height = 170f, Shares = true, Radii = new[] { .48f, .52f, .40f, .60f, .62f, .38f, .62f, .38f }, Blur = 26f,
                Stops = new[] { new Stop(0f, Cloud4) },
                Keys = new[] { new Key(0f, 0f, 0f), new Key(.4f, -50f, 10f, -18f, 1.1f), new Key(.75f, -20f, 20f, 12f, .9f, 1.1f), new Key(1f, 0f, 0f) } },
            new Blob { Left = .72f, Top = .26f, Width = 170f, Height = 130f, Shares = true, Radii = new[] { .60f, .40f, .50f, .50f, .45f, .55f, .45f, .55f }, Blur = 26f,
                Stops = new[] { new Stop(0f, Cloud5) },
                Keys = new[] { new Key(0f, 0f, 0f), new Key(.5f, -40f, 40f, 25f, 1.15f), new Key(1f, 0f, 0f) } },
        };

        public static IReadOnlyList<Blob> BlobsOf(int form) => form == Cloud ? CloudBlobs : LightBlobs;

        // The blob's box in a ground `groundW` x `groundH` (pt, the panel plus the outset on every side)
        public static Rect Box(Blob b, float groundW, float groundH) =>
            b.Shares ? new Rect(b.Left * groundW, b.Top * groundH, b.Width, b.Height) : new Rect(b.Left, b.Top, b.Width, b.Height);

        // The blob's pose `seconds` into the cycle (the CSS animation with a negative delay: `seconds` into it), eased in-out per segment
        public static Pose At(Blob b, float seconds, float cycle)
        {
            float share = cycle > 0f ? seconds / cycle : 0f;
            share -= Mathf.Floor(share);
            var keys = b.Keys;
            for (int i = 0; i < keys.Length - 1; i++)
            {
                if (share > keys[i + 1].At) continue;
                Key a = keys[i], c = keys[i + 1];
                float u = c.At > a.At ? (share - a.At) / (c.At - a.At) : 0f;
                float e = EaseInOut(u);
                return new Pose(Mathf.Lerp(a.X, c.X, e), Mathf.Lerp(a.Y, c.Y, e), Mathf.Lerp(a.Rotate, c.Rotate, e), Mathf.Lerp(a.ScaleX, c.ScaleX, e), Mathf.Lerp(a.ScaleY, c.ScaleY, e));
            }
            var last = keys[keys.Length - 1];
            return new Pose(last.X, last.Y, last.Rotate, last.ScaleX, last.ScaleY);
        }

        // CSS «ease-in-out» = cubic-bezier(.42, 0, .58, 1): progress at time share `x`
        // A blob pixel's alpha that looks, blended in linear light over the face, like `a` blended in sRGB (the mockup's CSS): over a light
        // face the soft edge must stand stronger (1 - (1 - a)^k), over a dark one weaker (a^k); fitted per look (plans/U-CL-GUIDE)
        public static float Seen(float a, float k, bool lightFace)
        {
            a = Mathf.Clamp01(a);
            if (k <= 0f || Mathf.Approximately(k, 1f)) return a;
            return lightFace ? 1f - Mathf.Pow(1f - a, k) : Mathf.Pow(a, k);
        }

        public static float EaseInOut(float x)
        {
            x = Mathf.Clamp01(x);
            float lo = 0f, hi = 1f, t = x;
            for (int i = 0; i < 24; i++)
            {
                t = (lo + hi) * 0.5f;
                if (Bezier(t, .42f, .58f) < x) lo = t; else hi = t;
            }
            return Bezier(t, 0f, 1f);
        }

        private static float Bezier(float t, float p1, float p2)
        {
            float m = 1f - t;
            return 3f * m * m * t * p1 + 3f * m * t * t * p2 + t * t * t;
        }

        // Whether (x, y) (pt from the blob box's top-left) lies inside its rounded box (CSS elliptical corner radii, shares of the box)
        public static bool Inside(Blob b, float x, float y)
        {
            float w = b.Width, h = b.Height;
            if (x < 0f || y < 0f || x > w || y > h) return false;
            var r = b.Radii;
            // top-left, top-right, bottom-right, bottom-left: (rx, ry)
            float tlx = r[0] * w, trx = r[1] * w, brx = r[2] * w, blx = r[3] * w, tly = r[4] * h, try_ = r[5] * h, bry = r[6] * h, bly = r[7] * h;
            if (x < tlx && y < tly) return Ellipse(x - tlx, y - tly, tlx, tly);
            if (x > w - trx && y < try_) return Ellipse(x - (w - trx), y - try_, trx, try_);
            if (x > w - brx && y > h - bry) return Ellipse(x - (w - brx), y - (h - bry), brx, bry);
            if (x < blx && y > h - bly) return Ellipse(x - blx, y - (h - bly), blx, bly);
            return true;
        }

        private static bool Ellipse(float dx, float dy, float rx, float ry) => rx <= 0f || ry <= 0f || (dx * dx) / (rx * rx) + (dy * dy) / (ry * ry) <= 1f;

        // The radial stop share at (x, y): CSS radial-gradient(closest-side) of an ellipse box = the ellipse through the box's sides
        public static float Radius(Blob b, float x, float y)
        {
            float dx = (x - b.Width * 0.5f) / (b.Width * 0.5f), dy = (y - b.Height * 0.5f) / (b.Height * 0.5f);
            return Mathf.Sqrt(dx * dx + dy * dy);
        }
    }
}
