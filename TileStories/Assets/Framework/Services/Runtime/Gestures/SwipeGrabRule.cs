// Which axis a finger's move belongs to; when a part keeps it.
// Pure: past a slop and clearly sideways (ClaimsPointer) or up/down (ClaimsVertical); LeavesToPart for an area holding parts that drag.
using UnityEngine;

namespace TileStories.Services
{
    public static class SwipeGrabRule
    {
        public const float Slop = GestureRule.SwipeSlop;

        public static bool ClaimsPointer(Vector2 travel) => Mathf.Abs(travel.x) > Slop && Mathf.Abs(travel.x) > Mathf.Abs(travel.y);

        public static bool ClaimsVertical(Vector2 travel) => Mathf.Abs(travel.y) > Slop && Mathf.Abs(travel.y) > Mathf.Abs(travel.x);

        public static bool LeavesToPart(bool startsInSidewaysScroll, bool startsInAnotherSwipeArea, bool takenAtTouchDownByANonButton) =>
            startsInSidewaysScroll || startsInAnotherSwipeArea || takenAtTouchDownByANonButton;
    }
}
