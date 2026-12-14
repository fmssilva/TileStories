using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // How a Best of tile moves (MD-156, m10_b_motion), pure. A video or an animation loops (1.2.12 Autoplay); a 3D or a 360 gets the
    // ring demo once (1.2.12 Hand demo): the ring drags across the tile in DemoHandRule.Drag's ease and the subject follows through its
    // own drag maths (TurntableRule at its sensitivity, PanoramaViewRule at the stage's). Reduce Motion, the row Off, or an animation
    // with no painter yet (AnimationOverlay.Painter, U-MD9b) = Still: the cover, no ring, no «Playing» tag.
    public static class MediaTileMotionRule
    {
        public enum Motion { Still, Loop, Ring }

        // The ring's path on the tile, as shares of its width and height: 3D left to right, 360 right to left, at 0.6 of the height
        public const float RingY = 0.6f;
        public static readonly Vector2 ModelFrom = new(0.25f, RingY), ModelTo = new(0.68f, RingY);
        public static readonly Vector2 PanoramaFrom = new(0.72f, RingY), PanoramaTo = new(0.33f, RingY);

        public static Motion Of(string kind, MediaKitSettings kit, bool reduceMotion, bool animationPainted)
        {
            if (reduceMotion) return Motion.Still;
            bool turned = kind == MediaRecordKinds.Model || kind == MediaRecordKinds.Panorama;
            if (turned) return Kit(kit?.gallery?.hand_demo, MediaKitDefaults.HandDemo) ? Motion.Ring : Motion.Still;
            bool timed = kind == MediaRecordKinds.Video || (kind == MediaRecordKinds.Animation && animationPainted);
            return timed && Kit(kit?.gallery?.autoplay, MediaKitDefaults.Autoplay) ? Motion.Loop : Motion.Still;
        }

        // The ring at `seconds` since it started, on a tile `size` points large: where it is, how opaque, and whether it is done
        public static (Vector2 Position, float Opacity, bool Done) RingAt(string kind, Vector2 size, float seconds)
        {
            var (from, to) = PathOf(kind);
            float u = seconds / DemoHandRule.DragS;
            var (share, opacity) = DemoHandRule.Drag(from, to, u);
            bool done = seconds >= DemoHandRule.DragS + DemoHandRule.LiftS;
            return (Vector2.Scale(share, size), done ? 0f : opacity, done);
        }

        // The ring's travel so far in points (the drag the subject follows)
        public static float Dragged(string kind, Vector2 size, float seconds)
        {
            var (from, _) = PathOf(kind);
            return (RingAt(kind, size, seconds).Position - Vector2.Scale(from, size)).x;
        }

        public static TurntableState Turn(TurntableState start, float dragged) =>
            TurntableRule.Drag(start, new Vector2(dragged, 0f), TurntableRule.DegreesPerPoint);

        public static PanoramaViewState Pan(PanoramaViewState start, float dragged, float shorterSide) =>
            PanoramaViewRule.Drag(start, new Vector2(dragged, 0f), PanoramaViewRule.DegreesPerUnit(start.Fov, shorterSide));

        public static (Vector2 From, Vector2 To) PathOf(string kind) =>
            kind == MediaRecordKinds.Panorama ? (PanoramaFrom, PanoramaTo) : (ModelFrom, ModelTo);

        private static bool Kit(string value, string framework) => (string.IsNullOrEmpty(value) ? framework : value) == MediaKitDefaults.On;
    }
}
