using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // What the card's own options say about its sheet (Detail Card > Card Container): where it opens, how high Full rises, how high Half
    // goes. The stops themselves are the App tab's (SheetStopRule, Services), shared with the dock; the card keeps only these reads.
    public static class CardSheetOptions
    {
        public static SheetStopRule.Stop OpenStop(string openStop) => openStop == CardOptions.StopHalf ? SheetStopRule.Stop.Half : SheetStopRule.Stop.Peek;

        public static float FullTopGap(string fullHeight, float cameraStripGap) =>
            fullHeight == CardOptions.FullHeightCameraStrip ? Mathf.Max(0f, cameraStripGap) : 0f;

        public static float HalfRatio(float ratio) =>
            Mathf.Clamp(ratio, CardContainerSettings.HalfMaxRatioMin, CardContainerSettings.HalfMaxRatioMax);

        public static float HalfRatio(CardContainerSettings container) =>
            container == null ? CardContainerSettings.HalfMaxRatioMax : HalfRatio(container.half_max_ratio);
    }
}
