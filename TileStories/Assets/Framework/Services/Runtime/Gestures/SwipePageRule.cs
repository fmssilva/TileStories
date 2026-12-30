// When a drag across a paged view turns the page.
// Pure: far enough (a share of the width) and clearly sideways; a finger moving left brings the next page; no wrap past the ends.
// While it drags the page follows the finger, towards no page only a fraction of it (EdgeResistance).
using UnityEngine;

namespace TileStories.Services
{
    public static class SwipePageRule
    {
        public const float MinTravelShare = GestureRule.PageMinTravelShare;
        public const float MinSideways = GestureRule.PageMinSideways;
        public const float EdgeResistance = GestureRule.PageEdgeResistance;

        public static int Direction(Vector2 travel, float pageWidth)
        {
            if (!(pageWidth > 0f)) return 0;
            float sideways = Mathf.Abs(travel.x);
            if (sideways < MinTravelShare * pageWidth || sideways < MinSideways * Mathf.Abs(travel.y)) return 0;
            return travel.x < 0f ? 1 : -1;
        }

        public static int Landing(int page, int count, int direction)
        {
            if (count <= 0) return -1;
            return Mathf.Clamp(page + System.Math.Sign(direction), 0, count - 1);
        }

        public static float DragOffset(float travelX, bool hasPrevious, bool hasNext)
        {
            bool towardsNone = travelX > 0f && !hasPrevious || travelX < 0f && !hasNext;
            return towardsNone ? travelX * EdgeResistance : travelX;
        }
    }
}
