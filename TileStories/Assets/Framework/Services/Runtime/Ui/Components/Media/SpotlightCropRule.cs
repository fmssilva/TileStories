// The spotlight crop: a picture enlarged round a focus, covering its frame.
// Place gives the picture's size and top-left in the frame and where the focus lands; TsMediaFrame.Crop and the header spotlight use it.
using UnityEngine;

namespace TileStories.Services
{
    public static class SpotlightCropRule
    {
        public readonly struct Placement
        {
            public readonly Vector2 Size;
            public readonly Vector2 Offset;
            public readonly Vector2 Focus;

            public Placement(Vector2 size, Vector2 offset, Vector2 focus)
            {
                Size = size;
                Offset = offset;
                Focus = focus;
            }
        }

        public static Vector2 CoverSize(Vector2 frame, float aspect)
        {
            if (frame.x <= 0f || frame.y <= 0f || aspect <= 0f) return Vector2.zero;
            return frame.x / frame.y > aspect ? new Vector2(frame.x, frame.x / aspect) : new Vector2(frame.y * aspect, frame.y);
        }

        public static Placement Place(Vector2 frame, float aspect, Vector2 focus, float zoom)
        {
            var size = CoverSize(frame, aspect) * Mathf.Max(1f, zoom);
            var f = new Vector2(Mathf.Clamp01(focus.x), Mathf.Clamp01(focus.y));
            var offset = frame / 2f - Vector2.Scale(f, size);
            offset = new Vector2(Mathf.Clamp(offset.x, frame.x - size.x, 0f), Mathf.Clamp(offset.y, frame.y - size.y, 0f));
            return new Placement(size, offset, offset + Vector2.Scale(f, size));
        }
    }
}
