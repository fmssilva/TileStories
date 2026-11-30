using UnityEngine;

namespace TileStories.Wall
{
    // Proportions, not pixels. Every offset is relative to the Symbol's own size,
    // so resizing the Symbol (Inspector, or later at runtime for LOD) re-derives
    // ring/badge/label correctly instead of drifting out of position. Defaults
    // match the Stage 2.3 HTML prototype ratios (ring 44 vs symbol 40 = 1.1x,
    // badge ~0.36x) so the browser prototype and shipped markers agree.
    [System.Serializable]
    public class MarkerLayoutProportions
    {
        [Range(1f, 1.35f)] public float ringSizeRatio = 1.18f;
        [Range(0.2f, 0.5f)] public float badgeSizeRatio = 0.36f;

        // Normalised direction from Symbol centre to Badge centre. (0.7, 0.7) =
        // outside-overlap, top-right -- the composition chosen after comparing all
        // four in the interactive prototype (see the HTML file's badge section).
        public Vector2 badgeDirection = new Vector2(0.7f, 0.7f);

        // Symbol bottom edge -> label top, as a multiple of the symbol diameter (_2.2.1
        // label_gap_ratio): scales with each hierarchy level's own size automatically, same
        // convention as ringSizeRatio/badgeSizeRatio above.
        public float labelGapRatio = 0.075f;
    }

    // Pure function of (symbol size, proportions) -> (ring/badge/label rects). No
    // MonoBehaviour state -- easy to unit test, safe to call from both Awake()
    // (runtime) and OnValidate() (live Editor preview without Play mode).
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

        // Convert a screen-space pixel offset into world metres along the camera's view
        // plane at the given distance. Used by label-only displacement to translate a
        // pixel ladder rung into a root-local label shift (§4 design): because MarkerView
        // is billboarded to face the camera, the root's local X/Y map to screen X/Y, so a
        // screen-Y delta becomes a local-Y label delta with no per-frame re-projection.
        // Formula: worldUnitsPerPixel = (2 * tan(fov/2) * distance) / pixelHeight.
        // Static + parameterised so Tier-0 tests exercise the math with zero Unity setup.
        public static Vector2 ScreenPixelsToWorld(Vector2 screenPxOffset, float distanceM, Camera cam)
        {
            if (cam == null || distanceM <= 0f)
                return Vector2.zero;

            float worldHeightAtDistance = 2f * Mathf.Tan(Mathf.Deg2Rad * cam.fieldOfView * 0.5f) * distanceM;
            float worldUnitsPerPixel = worldHeightAtDistance / cam.pixelHeight;
            return screenPxOffset * worldUnitsPerPixel;
        }
    }
}