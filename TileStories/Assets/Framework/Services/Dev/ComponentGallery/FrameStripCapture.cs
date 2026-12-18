// Prints the Effects page's frame strips in every look (TestEvidence/DesignSystem).
using System;
using System.Collections;

namespace TileStories.DevTools
{
    public static class FrameStripCapture
    {
        public static readonly int[] Looks = { 0, 1, 2, 3 };
        public static readonly string[] Formats = { "phone", "tablet_land" };

        public static IEnumerator Run(ComponentGalleryHarness harness, Action<string> done)
        {
            if (harness == null) throw new ArgumentNullException(nameof(harness));
            return harness.Capture(new[] { ComponentGalleryHarness.Page.Effects }, done, Looks, Formats);
        }
    }
}
