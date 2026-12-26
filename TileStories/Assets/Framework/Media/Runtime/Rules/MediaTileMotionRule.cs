// How a Best of tile moves: loop, ring demo, slow turn.
// MD-156, 676, m10_b_motion: a video or an animation loops (1.2.9 Autoplay); a 3D or a 360 gets the ring demo once (1.2.9 Hand demo): the ring drags across the tile in DemoHandRule.Drag's ease and the subject follows through its own drag maths (TurntableRule, PanoramaViewRule); the subject's drag is longer than the ring's.
// In the gallery a 3D or a 360 turns slowly, one lap in --ts-duration-model-lap (the same token as a floating model in the world, U-MD-3D-WORLD). Pure.
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Media
{
    public static class MediaTileMotionRule
    {
        public enum Motion { Still, Loop, Ring, Turn }
        public static float TurnDegreesPerSecond => 360f / Mathf.Max(1f, KitTheme.Number(Object3DRule.LapToken));

        public const float RingY = 0.6f;
        public static readonly Vector2 ModelFrom = new(0.25f, RingY), ModelTo = new(0.68f, RingY);
        public static readonly Vector2 PanoramaFrom = new(0.72f, RingY), PanoramaTo = new(0.33f, RingY);

        public const float DemoSweepDegrees = 45f, DemoPanDegrees = 22f;

        public static Motion Of(string kind, MediaKitSettings kit, bool reduceMotion, bool animationPainted)
        {
            if (reduceMotion) return Motion.Still;
            bool turned = kind == MediaRecordKinds.Model || kind == MediaRecordKinds.Panorama;
            if (turned) return Kit(kit?.gallery?.hand_demo, MediaKitDefaults.HandDemo) ? Motion.Ring : Motion.Still;
            bool timed = kind == MediaRecordKinds.Video || (kind == MediaRecordKinds.Animation && animationPainted);
            return timed && Kit(kit?.gallery?.autoplay, MediaKitDefaults.Autoplay) ? Motion.Loop : Motion.Still;
        }

        public static Motion InGallery(string kind, bool reduceMotion, bool animationPainted)
        {
            if (reduceMotion) return Motion.Still;
            if (kind == MediaRecordKinds.Model || kind == MediaRecordKinds.Panorama) return Motion.Turn;
            return kind == MediaRecordKinds.Video || (kind == MediaRecordKinds.Animation && animationPainted) ? Motion.Loop : Motion.Still;
        }

        public static TurntableState Turning(TurntableState start, float seconds) =>
            TurntableRule.Drag(start, new Vector2(seconds * TurnDegreesPerSecond / TurntableRule.DegreesPerPoint, 0f), TurntableRule.DegreesPerPoint);

        public static PanoramaViewState Panning(PanoramaViewState start, float seconds, float shorterSide)
        {
            float perUnit = PanoramaViewRule.DegreesPerUnit(start.Fov, shorterSide);
            return PanoramaViewRule.Drag(start, new Vector2(seconds * TurnDegreesPerSecond / perUnit, 0f), perUnit);
        }

        public static (Vector2 Position, float Opacity, bool Done) RingAt(string kind, Vector2 size, float seconds)
        {
            var (from, to) = PathOf(kind);
            float u = seconds / DemoHandRule.DragS;
            var (share, opacity) = DemoHandRule.Drag(from, to, u);
            bool done = seconds >= DemoHandRule.DragS + DemoHandRule.LiftS;
            return (Vector2.Scale(share, size), done ? 0f : opacity, done);
        }

        public static float Progress(string kind, Vector2 size, float seconds)
        {
            var (from, to) = PathOf(kind);
            float path = (to.x - from.x) * size.x;
            return Mathf.Abs(path) < 1e-4f ? 0f : (RingAt(kind, size, seconds).Position.x - from.x * size.x) / path;
        }

        public static TurntableState Turn(TurntableState start, float progress) =>
            TurntableRule.Drag(start, new Vector2((progress - 0.5f) * DemoSweepDegrees / TurntableRule.DegreesPerPoint, 0f), TurntableRule.DegreesPerPoint);

        public static PanoramaViewState Pan(PanoramaViewState start, float progress, float shorterSide)
        {
            float perUnit = PanoramaViewRule.DegreesPerUnit(start.Fov, shorterSide);
            return PanoramaViewRule.Drag(start, new Vector2((1f - progress) * DemoPanDegrees / perUnit, 0f), perUnit);
        }

        public static (Vector2 From, Vector2 To) PathOf(string kind) =>
            kind == MediaRecordKinds.Panorama ? (PanoramaFrom, PanoramaTo) : (ModelFrom, ModelTo);

        private static bool Kit(string value, string framework) => (string.IsNullOrEmpty(value) ? framework : value) == MediaKitDefaults.On;
    }
}
