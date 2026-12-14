using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // How a Best of tile moves (MD-156, 676, m10_b_motion), pure. A video or an animation loops (1.2.12 Autoplay); a 3D or a 360 gets the
    // ring demo once (1.2.12 Hand demo): the ring drags across the tile in DemoHandRule.Drag's ease and the subject follows through its
    // own drag maths (TurntableRule at its sensitivity, PanoramaViewRule at the stage's). The subject's drag is longer than the ring's
    // path so the turn matches the mockup (MD-676): a drag of DemoSweepDegrees / sensitivity, spread over the ring's progress in the
    // same ease; the visitor's sensitivity never changes. Reduce Motion, the row Off, or an animation with no painter yet
    // (AnimationOverlay.Painter, U-MD9b) = Still: the cover, no ring, no «Playing» tag.
    // The gallery's tiles (InGallery, U-MD4b p1b step 5): a video or a painted animation loops, a 3D or 360 turns slowly and keeps
    // turning (Turn: TurnDegreesPerSecond through the same drag maths; Turning / Panning), Reduce Motion = Still; no kit rows.
    public static class MediaTileMotionRule
    {
        public enum Motion { Still, Loop, Ring, Turn }
        public const float TurnDegreesPerSecond = 12f;

        // The ring's path on the tile, as shares of its width and height: 3D left to right, 360 right to left, at 0.6 of the height
        public const float RingY = 0.6f;
        public static readonly Vector2 ModelFrom = new(0.25f, RingY), ModelTo = new(0.68f, RingY);
        public static readonly Vector2 PanoramaFrom = new(0.72f, RingY), PanoramaTo = new(0.33f, RingY);

        // The demo's whole sweep, measured on m10_b_motion (MD-676): the 3D from one flank through its entry view (1.5 s) to the other;
        // the 360's door from the right third to the middle, its entry view (0.21 of a 1.46 : 1 tile at the 70 degree field)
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

        // A gallery 3D turned `seconds` after it began, a 360 looked round as long (leftward, as the ring's pan)
        public static TurntableState Turning(TurntableState start, float seconds) =>
            TurntableRule.Drag(start, new Vector2(seconds * TurnDegreesPerSecond / TurntableRule.DegreesPerPoint, 0f), TurntableRule.DegreesPerPoint);

        public static PanoramaViewState Panning(PanoramaViewState start, float seconds, float shorterSide)
        {
            float perUnit = PanoramaViewRule.DegreesPerUnit(start.Fov, shorterSide);
            return PanoramaViewRule.Drag(start, new Vector2(seconds * TurnDegreesPerSecond / perUnit, 0f), perUnit);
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

        // How far along its path the ring has dragged, 0 at the start, 1 at its end (the eased share the subject follows)
        public static float Progress(string kind, Vector2 size, float seconds)
        {
            var (from, to) = PathOf(kind);
            float path = (to.x - from.x) * size.x;
            return Mathf.Abs(path) < 1e-4f ? 0f : (RingAt(kind, size, seconds).Position.x - from.x * size.x) / path;
        }

        // The 3D turned by the sweep's drag at the visitor's own sensitivity, centred on its entry view: half the sweep before it at 0,
        // half after it at 1
        public static TurntableState Turn(TurntableState start, float progress) =>
            TurntableRule.Drag(start, new Vector2((progress - 0.5f) * DemoSweepDegrees / TurntableRule.DegreesPerPoint, 0f), TurntableRule.DegreesPerPoint);

        // The 360 looked round by a leftward drag at the stage's own sensitivity (the scene follows it) that ends on its entry view at 1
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
