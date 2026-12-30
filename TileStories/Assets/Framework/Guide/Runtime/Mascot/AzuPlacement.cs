// Where Azu stops on the card when the guide shows a part of a picture (DC-194, DC-195, LY2-06): sitting on the picture's top edge, else
// standing at the screen edge on the thing's side, else staying in his button.
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    public enum AzuSpotKind { Stay, Sit, Stand }

    public struct AzuScene
    {
        public Rect Picture, Corners;
        public IReadOnlyList<Rect> Words, Obstacles;
        public float Top, Bottom, Left, Right;
    }

    public readonly struct AzuSpot
    {
        public readonly AzuSpotKind Kind;
        public readonly Rect Box;
        public readonly bool Mirror;
        public readonly string Pose;

        public AzuSpot(AzuSpotKind kind, Rect box, bool mirror, string pose)
        {
            Kind = kind;
            Box = box;
            Mirror = mirror;
            Pose = pose;
        }

        public static readonly AzuSpot Stay = new AzuSpot(AzuSpotKind.Stay, Rect.zero, false, MascotContract.Idle);
        public bool Out => Kind != AzuSpotKind.Stay;
    }

    public static class AzuPlacement
    {
        public const string Walk = "walk", Look = "look";
        public static float Width => KitTheme.Number("--ts-cmp-azu-width");
        public static float Height => KitTheme.Number("--ts-cmp-azu-height");
        public const float HeadAt = 0.12f, FeetAt = 0.84f;
        public const float LegsPt = 22f, LegsWide = 20f;
        public static float Gap => KitTheme.Number("--ts-cmp-azu-gap");
        public static float Step => KitTheme.Number("--ts-cmp-azu-step");
        public static float Margin => KitTheme.Number("--ts-cmp-azu-margin");
        public static float Inset => KitTheme.Number("--ts-cmp-azu-inset");
        public const float StandOut = 0.3f;

        public static bool Walks(string onCard, bool reduceMotion) => onCard == Walk && !reduceMotion;

        public static string OnCard(IReadOnlyList<ScopeCell> cells, string style)
        {
            var at = new ScopeOptions(theme: style ?? "");
            string v = ProfileValues.Get(cells, OnCardField, at);
            if (v == Walk || v == Look) return v;
            v = ProfileValues.Get(new MascotSettings().on_card, OnCardField, at);
            return v == Walk ? Walk : Look;
        }

        public static readonly ScopeField OnCardField = new ScopeField("guide.mascot.on_card", ScopeDimension.Theme);

        public static bool OnWall(IReadOnlyList<ScopeCell> cells, string style)
        {
            var at = new ScopeOptions(theme: style ?? "");
            string v = ProfileValues.Get(cells, OnWallField, at);
            if (v == Walk || v == Look) return v == Walk;
            return ProfileValues.Get(new AzuWorldCell().walks, OnWallField, at) == Walk;
        }

        public static readonly ScopeField OnWallField = new ScopeField("guide.azu.world.walks", ScopeDimension.Theme);

        public static AzuSpot Place(AzuScene s, bool hasSitOn)
        {
            if (hasSitOn)
            {
                var sit = Sit(s);
                if (sit.Out) return sit;
            }
            return Stand(s);
        }

        public static AzuSpot Sit(AzuScene s)
        {
            var p = s.Picture;
            float top = p.yMin + LegsPt - FeetAt * Height;
            if (top + HeadAt * Height < s.Top || p.yMin + LegsPt > s.Bottom || p.width < Width + 2f * Inset) return AzuSpot.Stay;
            float lo = Mathf.Max(p.xMin + Inset, s.Left + Margin), hi = Mathf.Min(p.xMax - Inset - Width, s.Right - Margin - Width);
            if (hi < lo) return AzuSpot.Stay;
            float want = Mathf.Clamp(s.Corners.center.x - Width * 0.5f, lo, hi);
            foreach (float x in Nearest(want, lo, hi))
            {
                var box = new Rect(x, top, Width, Height);
                if (Hits(box, s)) continue;
                return new AzuSpot(AzuSpotKind.Sit, box, Faces(box, s), MascotContract.SitOn);
            }
            return AzuSpot.Stay;
        }

        public static AzuSpot Stand(AzuScene s)
        {
            bool right = s.Corners.center.x >= (s.Left + s.Right) * 0.5f;
            float x = right ? s.Right - Width * (1f - StandOut) : s.Left - Width * StandOut;
            float lo = s.Top - HeadAt * Height, hi = s.Bottom - FeetAt * Height;
            if (hi < lo) return AzuSpot.Stay;
            float want = Mathf.Clamp(s.Corners.center.y - Height * 0.5f, lo, hi);
            foreach (float y in Nearest(want, lo, hi))
            {
                var box = new Rect(x, y, Width, Height);
                if (Hits(box, s)) continue;
                return new AzuSpot(AzuSpotKind.Stand, box, right, MascotContract.Point);
            }
            return AzuSpot.Stay;
        }

        public static AzuSpot Free(Rect drop, AzuScene s, float reach = 160f)
        {
            if (!Hits(drop, s) && InBand(drop, s)) return new AzuSpot(AzuSpotKind.Stand, drop, Faces(drop, s), MascotContract.Idle);
            for (float r = Step; r <= reach; r += Step)
            {
                Rect? best = null;
                float bestD = float.MaxValue;
                for (float t = -r; t <= r; t += Step)
                    foreach (var o in new[] { new Vector2(t, -r), new Vector2(t, r), new Vector2(-r, t), new Vector2(r, t) })
                    {
                        var box = new Rect(drop.position + o, drop.size);
                        if (Hits(box, s) || !InBand(box, s)) continue;
                        float d = o.sqrMagnitude;
                        if (d < bestD) { bestD = d; best = box; }
                    }
                if (best.HasValue) return new AzuSpot(AzuSpotKind.Stand, best.Value, Faces(best.Value, s), MascotContract.Idle);
            }
            return AzuSpot.Stay;
        }

        public static float OverPicture(AzuSpot spot, Rect picture)
        {
            if (spot.Kind != AzuSpotKind.Sit) return 0f;
            float feet = spot.Box.yMin + FeetAt * spot.Box.height;
            return Mathf.Max(0f, feet - picture.yMin) * LegsWide;
        }

        public static bool LooksLeft(Rect button, Vector2 thing) => thing.x < button.center.x;

        public static float ShowAt(Rect button, Vector2 thing)
        {
            var d = thing - button.center;
            if (d.sqrMagnitude < 1e-4f) return 0f;
            float a = Mathf.Atan2(d.x, -d.y) / (2f * Mathf.PI);
            return a < 0f ? a + 1f : a;
        }


        private static bool Faces(Rect box, AzuScene s)
        {
            var p = s.Picture;
            if (box.xMin - p.xMin < Width * 0.5f) return false;
            if (p.xMax - box.xMax < Width * 0.5f) return true;
            return s.Corners.center.x < box.center.x;
        }

        public static Rect Body(Rect box) => new Rect(box.x, box.y + HeadAt * box.height, box.width, (FeetAt - HeadAt) * box.height);

        private static bool Hits(Rect box, AzuScene s)
        {
            box = Body(box);
            if (s.Corners.width > 0f && box.Overlaps(Grow(s.Corners, Gap))) return true;
            if (s.Words != null)
                foreach (var w in s.Words)
                    if (box.Overlaps(Grow(w, Gap))) return true;
            if (s.Obstacles != null)
                foreach (var o in s.Obstacles)
                    if (box.Overlaps(o)) return true;
            return false;
        }

        private static bool InBand(Rect box, AzuScene s) =>
            Body(box).yMin >= s.Top && Body(box).yMax <= s.Bottom && box.xMin >= s.Left - Width * StandOut && box.xMax <= s.Right + Width * StandOut;

        private static IEnumerable<float> Nearest(float want, float lo, float hi)
        {
            yield return want;
            for (float d = Step; want - d >= lo || want + d <= hi; d += Step)
            {
                if (want - d >= lo) yield return want - d;
                if (want + d <= hi) yield return want + d;
            }
        }

        private static Rect Grow(Rect r, float by) => new Rect(r.x - by, r.y - by, r.width + 2f * by, r.height + 2f * by);
    }
}
