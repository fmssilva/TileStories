using UnityEngine;

namespace TileStories.Services
{
    // Where a point's number stands on its picture (TsPointLayer), pure.
    // Not chosen: its box's middle. Chosen: beside its gold frame (right at its top corner, else left, else above, else below), never over it (U-MD-B1-FIX, 21 Dec).
    // Always inside the picture, and InView inside its shown part (Full's cover); nothing fits outside: the middle. Units: pixels; Half = the marker's drawn half (InView: its touch target's), Gap = room from the frame.
    public static class PointMarkerPlaceRule
    {
        public static Vector2 Middle(Rect box, Vector2 picture, float half) => Inside(box.center, picture, half);

        public static Vector2 Beside(Rect box, Vector2 picture, float half, float gap)
        {
            float reach = half + gap;
            float top = box.yMin + half;
            var candidates = new[]
            {
                new Vector2(box.xMax + reach, top),
                new Vector2(box.xMin - reach, top),
                new Vector2(box.xMax - half, box.yMin - reach),
                new Vector2(box.xMax - half, box.yMax + reach),
            };
            foreach (var at in candidates)
            {
                bool sideways = at.x > box.xMax || at.x < box.xMin;
                bool fits = sideways ? at.x - half >= 0f && at.x + half <= picture.x : at.y - half >= 0f && at.y + half <= picture.y;
                if (fits) return Inside(at, picture, half);
            }
            return Middle(box, picture, half);
        }

        public static Vector2 InView(Vector2 at, Rect view, float half) =>
            view.width > 0f && view.height > 0f ? view.position + Inside(at - view.position, view.size, half) : at;

        private static Vector2 Inside(Vector2 at, Vector2 picture, float half) => new(
            picture.x >= 2f * half ? Mathf.Clamp(at.x, half, picture.x - half) : picture.x / 2f,
            picture.y >= 2f * half ? Mathf.Clamp(at.y, half, picture.y - half) : picture.y / 2f);
    }
}
