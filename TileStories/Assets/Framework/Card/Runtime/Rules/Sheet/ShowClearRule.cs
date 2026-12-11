using UnityEngine;

namespace TileStories.Card
{
    // A block the guide shows and reads stays clear of what floats over the card's foot (the guide's Mini «Showing you»; phone landscape
    // above all, where the card is low), pure: the scroll that lifts the block's foot Gap above the obstacle's top -- never so far that the
    // block's top passes under the card's top row (a block taller than the room keeps its top in view: it is read from the top)
    public static class ShowClearRule
    {
        // The air between the block's last line and the Mini (pt)
        public const float Gap = 8f;

        // How far to scroll the stack down (positive: the content moves up) for the block [top, foot] to clear `obstacleTop`, the card's
        // top row ending at `bandFoot` (all in one space, y down); 0 when it is clear already or nothing floats
        public static float Lift(float top, float foot, float bandFoot, float obstacleTop)
        {
            if (float.IsNaN(top) || float.IsNaN(foot) || float.IsNaN(obstacleTop) || float.IsNaN(bandFoot)) return 0f;
            float over = foot + Gap - obstacleTop;
            if (over <= 0f) return 0f;
            return Mathf.Max(0f, Mathf.Min(over, top - bandFoot));
        }
    }
}
