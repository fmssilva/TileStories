// Where Azu stops on the card when the guide shows a part of a picture (DC-194, DC-195, LY2-06): sitting on the picture's top edge, else
// standing at the screen edge on the thing's side, else staying in his button.
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    public enum AzuSpotKind { Stay, Sit, Stand }

    // What the card shows round Azu (panel space): the picture, the corners on its part, the words in view and the pieces he never stands
    // on (the card's top row, its bar, the Mini, the floating Guide, the corners' ✕), the free band between the top row and the foot, the
    // screen's sides
    public struct AzuScene
    {
        public Rect Picture, Corners;
        public IReadOnlyList<Rect> Words, Obstacles;
        public float Top, Bottom, Left, Right;
    }

    // Where he stands: the figure's box (panel space), mirrored (the stills face right), the contract pose played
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

    // DC-194, DC-195, DC-157, DC-172, LY2-06 (pure; the Lab's mascot/placement.js azSitSpot, guide/dock.js besideWords):
    //   - Sit (the mascot has sit_on): the hips on the picture's top edge, only the legs over the picture (LegsPt), at the edge's point
    //     nearest the detail; never over the detail's corners or any words (grown 6 pt), the card's top row or its foot; near the picture's
    //     corner he turns inward, else toward the thing.
    //   - Stand (no sit_on, or no free point on the edge): beside the picture, a share of him past the screen edge on the thing's side,
    //     at the thing's height, looking and pointing at it (point, else look, else idle).
    //   - Stay: no free spot; he stays in his button and looks from there (as Premium, DC-157).
    // On the card he walks out only where the Style's cell says walk and Reduce Motion is off (DC-172); else the button's face looks.
    public static class AzuPlacement
    {
        public const string Walk = "walk", Look = "look";
        // The figure's box on the card (pt): the stills (280 x 320) contained, ~64 pt tall seen (the Lab's figure)
        public static float Width => KitTheme.Number("--ts-cmp-azu-width");
        public static float Height => KitTheme.Number("--ts-cmp-azu-height");
        // The shares of the box's height where the still's hat starts and its feet end (its transparent top and foot)
        public const float HeadAt = 0.12f, FeetAt = 0.84f;
        // DC-194: only the legs over the picture (22 pt high, ~20 pt wide: ~440 pt²)
        public const float LegsPt = 22f, LegsWide = 20f;
        // The Lab's: words grown 6 pt, the scan's step 4 pt, 12 pt from the screen's sides, 4 pt inside the picture's ends
        public static float Gap => KitTheme.Number("--ts-cmp-azu-gap");
        public static float Step => KitTheme.Number("--ts-cmp-azu-step");
        public static float Margin => KitTheme.Number("--ts-cmp-azu-margin");
        public static float Inset => KitTheme.Number("--ts-cmp-azu-inset");
        // DC-195: the share of the figure past the screen edge while standing
        public const float StandOut = 0.3f;

        // Whether he walks out on the card: the Style's cell (walk | look) and Reduce Motion
        public static bool Walks(string onCard, bool reduceMotion) => onCard == Walk && !reduceMotion;

        // The 7.1.4 On the card cell for a Style (guide.json mascot.on_card); an empty or unknown cell: the declared default cell's
        // (MascotSettings.on_card, in Data), else look
        public static string OnCard(IReadOnlyList<ScopeCell> cells, string style)
        {
            var at = new ScopeOptions(theme: style ?? "");
            string v = ProfileValues.Get(cells, OnCardField, at);
            if (v == Walk || v == Look) return v;
            v = ProfileValues.Get(new MascotSettings().on_card, OnCardField, at);
            return v == Walk ? Walk : Look;
        }

        public static readonly ScopeField OnCardField = new ScopeField("guide.mascot.on_card", ScopeDimension.Theme);

        // DC-197: on the wall, the 7.1 In the world > Walks to what it shows cell for a Style (guide.json azu.world.walks): walk (to beside
        // the thing) or look (home in the corner); an empty or unknown cell: the declared default's, else look. Reduce Motion never keeps
        // him home on the wall: he appears there (AzuWorldView)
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

        // On the picture's top edge, the free point nearest the detail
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

        // At the screen edge on the thing's side, at its height or the nearest free height in the band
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
                // - the stills face right: on the right he turns back toward the thing
                return new AzuSpot(AzuSpotKind.Stand, box, right, MascotContract.Point);
            }
            return AzuSpot.Stay;
        }

        // A drop where he may not stay (over words, the corners, the foot): the nearest free box, searched outward in rings; the drop's
        // own box when free; Stay when nothing is free within `reach`
        public static AzuSpot Free(Rect drop, AzuScene s, float reach = 160f)
        {
            if (!Hits(drop, s) && InBand(drop, s)) return new AzuSpot(AzuSpotKind.Stand, drop, Faces(drop, s), MascotContract.Idle);
            for (float r = Step; r <= reach; r += Step)
            {
                Rect? best = null;
                float bestD = float.MaxValue;
                // - the ring's points, every Step along its square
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

        // The legs' area over the picture (pt²): the figure's part under the edge, as wide as his legs
        public static float OverPicture(AzuSpot spot, Rect picture)
        {
            if (spot.Kind != AzuSpotKind.Sit) return 0f;
            float feet = spot.Box.yMin + FeetAt * spot.Box.height;
            return Mathf.Max(0f, feet - picture.yMin) * LegsWide;
        }

        // Premium (and Reduce Motion): the button's face turns toward the thing (the stills face right)
        public static bool LooksLeft(Rect button, Vector2 thing) => thing.x < button.center.x;

        // The thing's side as a share of the turn from the top, clockwise (LiveStateRule.For's showAt: the Live comet stops there)
        public static float ShowAt(Rect button, Vector2 thing)
        {
            var d = thing - button.center;
            if (d.sqrMagnitude < 1e-4f) return 0f;
            // - panel space: y grows down; 0 at the top, 0.25 at the right
            float a = Mathf.Atan2(d.x, -d.y) / (2f * Mathf.PI);
            return a < 0f ? a + 1f : a;
        }

        // ---- the parts ----

        // Near the picture's corner he turns inward; else toward the thing
        private static bool Faces(Rect box, AzuScene s)
        {
            var p = s.Picture;
            if (box.xMin - p.xMin < Width * 0.5f) return false;
            if (p.xMax - box.xMax < Width * 0.5f) return true;
            return s.Corners.center.x < box.center.x;
        }

        // The figure seen inside its box (the still's transparent top and foot cut): what may not cover words, corners or the band's ends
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

        // The points from `want` outward (nearest first), every Step, inside [lo, hi]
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
