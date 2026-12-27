// Where a navigation jump lands and which section is read, pure.
// Measured in the stack's own content; nav chrome sits outside the scroll, so no offset for it.
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;

namespace TileStories.Card
{
    public static class NavScrollRule
    {
        public const float SpyLineFraction = 1f / 3f;

        public const float EndTolerance = 1f;

        public const float LandingTolerance = 1f;

        public static float Range(float contentHeight, float viewportHeight)
        {
            float range = contentHeight - viewportHeight;
            return float.IsNaN(range) || range < 0f ? 0f : range;
        }

        public static float TargetOffset(float slotTop, float contentHeight, float viewportHeight) =>
            Mathf.Clamp(float.IsNaN(slotTop) ? 0f : slotTop, 0f, Range(contentHeight, viewportHeight));

        public static int CurrentSection(IReadOnlyList<float> sectionTops, float offset, float contentHeight, float viewportHeight)
        {
            if (sectionTops == null || sectionTops.Count == 0) return -1;
            if (IsAtEnd(offset, contentHeight, viewportHeight))
            {
                for (int i = sectionTops.Count - 1; i >= 0; i--)
                    if (!float.IsInfinity(sectionTops[i]) && !float.IsNaN(sectionTops[i])) return i;
                return 0;
            }
            float spyLine = SpyLine(offset, viewportHeight);
            int current = 0;
            int firstOnScreen = -1;
            for (int i = 0; i < sectionTops.Count; i++)
            {
                if (!(sectionTops[i] <= spyLine)) continue;
                current = i;
                if (firstOnScreen < 0 && sectionTops[i] >= offset - LandingTolerance) firstOnScreen = i;
            }
            return firstOnScreen >= 0 ? firstOnScreen : current;
        }

        public static int SectionAt(IReadOnlyList<float> runTops, IReadOnlyList<int> runSections, float offset, float contentHeight, float viewportHeight)
        {
            int run = CurrentSection(runTops, offset, contentHeight, viewportHeight);
            return run >= 0 && runSections != null && run < runSections.Count ? runSections[run] : -1;
        }

        public static bool HasViewed(bool contentShown, float contentTop, float contentBottom, float offset, float contentHeight, float viewportHeight)
        {
            if (!contentShown) return false;
            float blockTop = contentTop, blockBottom = contentBottom;
            if (float.IsNaN(blockTop) || float.IsNaN(blockBottom) || float.IsNaN(contentHeight) || float.IsNaN(viewportHeight) || viewportHeight <= 0f)
                return false;
            bool onScreen = blockBottom > offset && blockTop < offset + viewportHeight;
            if (!onScreen) return false;
            bool lineCannotReach = IsAtEnd(offset, contentHeight, viewportHeight) || Range(contentHeight, viewportHeight) <= 0f;
            return lineCannotReach || blockTop <= SpyLine(offset, viewportHeight);
        }

        public static bool Reached(float top, float offset, float contentHeight, float viewportHeight) =>
            !float.IsNaN(top) && !float.IsInfinity(top) && (IsAtEnd(offset, contentHeight, viewportHeight) || top <= SpyLine(offset, viewportHeight));

        private static float SpyLine(float offset, float viewportHeight) => offset + viewportHeight * SpyLineFraction;

        private static bool IsAtEnd(float offset, float contentHeight, float viewportHeight)
        {
            float range = Range(contentHeight, viewportHeight);
            return range > 0f && offset >= range - EndTolerance;
        }

        public static int Spy(bool followScroll, int jumpSection, int measured, int current) =>
            jumpSection >= 0 ? jumpSection : followScroll ? measured : current;

        public static bool RaisesToFull(CardNavigationSettings settings) => settings?.jump_raises_to != CardOptions.JumpRaisesKeep;

        public static bool IsInstant(CardNavigationSettings settings) => settings?.jump_motion == CardOptions.JumpMotionInstant;

        public static bool FollowsScroll(CardNavigationSettings settings) => settings?.follow_scroll ?? true;
    }
}
