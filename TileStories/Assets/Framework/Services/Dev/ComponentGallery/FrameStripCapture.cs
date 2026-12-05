using System;
using System.Collections;

namespace TileStories.DevTools
{
    // Prints the Effects page's frame strips in every look (TestEvidence/DesignSystem).
    // Through the harness's own Capture (render texture, no Game view, no focus) into TestEvidence/DesignSystem/effects_<look>_<format>.png
    // (and effectsdense_*: four roles at eleven frames):
    // the four looks (Premium / Playful x light / dark), on a phone and a landscape tablet (a strip reads widest there). Play Mode, dev only.
    public static class FrameStripCapture
    {
        public static readonly int[] Looks = { 0, 1, 2, 3 };
        public static readonly string[] Formats = { "phone", "tablet_land" };

        // Print the strips (and the dense strip: open from origin, press, enter, exit at eleven frames); done gets the files written
        public static IEnumerator Run(ComponentGalleryHarness harness, Action<string> done)
        {
            if (harness == null) throw new ArgumentNullException(nameof(harness));
            return harness.Capture(new[] { ComponentGalleryHarness.Page.Effects, ComponentGalleryHarness.Page.EffectsDense }, done, Looks, Formats);
        }
    }
}
