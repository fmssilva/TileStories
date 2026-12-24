// A marker's parts by its symbol's proportions; screen pixels to metres.
// MarkerLayoutProportions: ring, badge (direction (0.7, 0.7), outside-overlap top-right) and label gap (_2.2.1 label_gap_ratio) as multiples of the symbol, the Stage 2.3 prototype's ratios; MarkerLayout.Apply derives the rects from them (pure, Awake and OnValidate).
// ScreenPixelsToWorld: a screen offset in metres on the camera's view plane at a distance (2 tan(fov/2) d / pixelHeight; an orthographic camera (the flat wall): 2 orthographicSize / pixelHeight), for displacement and the tab under a piece.
using UnityEngine;

namespace TileStories.Wall
{
    [System.Serializable]
    public class MarkerLayoutProportions
    {
        [Range(1f, 1.35f)] public float ringSizeRatio = 1.18f;
        [Range(0.2f, 0.5f)] public float badgeSizeRatio = 0.36f;

        public Vector2 badgeDirection = new Vector2(0.7f, 0.7f);

        public float labelGapRatio = 0.075f;
    }

    public static class MarkerLayout
    {
        public static void Apply(
            RectTransform symbol,
            RectTransform ring,
            RectTransform badge,
            RectTransform label,
            MarkerLayoutProportions proportions)
        {
            if (symbol == null || proportions == null) return;

            Vector2 symbolSize = symbol.sizeDelta;
            float symbolRadius = symbolSize.x * 0.5f;

            if (ring != null)
            {
                ring.sizeDelta = symbolSize * proportions.ringSizeRatio;
                ring.anchoredPosition = symbol.anchoredPosition;
            }

            if (badge != null)
            {
                Vector2 badgeSize = symbolSize * proportions.badgeSizeRatio;
                badge.sizeDelta = badgeSize;
                badge.anchoredPosition = symbol.anchoredPosition
                    + Vector2.Scale(proportions.badgeDirection, new Vector2(symbolRadius, symbolRadius));
            }

            if (label != null)
            {
                Vector2 pos = label.anchoredPosition;
                pos.x = symbol.anchoredPosition.x;
                pos.y = symbol.anchoredPosition.y - symbolRadius - proportions.labelGapRatio * symbolSize.x;
                label.anchoredPosition = pos;
            }
        }

        public static Vector2 ScreenPixelsToWorld(Vector2 screenPxOffset, float distanceM, Camera cam)
        {
            if (cam == null || !cam.orthographic && distanceM <= 0f)
                return Vector2.zero;

            float worldHeightAtDistance = cam.orthographic ? 2f * cam.orthographicSize : 2f * Mathf.Tan(Mathf.Deg2Rad * cam.fieldOfView * 0.5f) * distanceM;
            float worldUnitsPerPixel = worldHeightAtDistance / cam.pixelHeight;
            return screenPxOffset * worldUnitsPerPixel;
        }
    }
}