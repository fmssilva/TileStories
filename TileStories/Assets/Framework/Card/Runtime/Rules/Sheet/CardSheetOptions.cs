using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // What the card's own options say about its sheet (Detail Card > Card Container): where it opens, how high Full rises, how high Half
    // goes. The stops themselves are the App tab's (SheetStopRule, Services), shared with the dock; the card keeps only these reads.
    public static class CardSheetOptions
    {
        // Where the card opens for a new selection: "half" opens at half, anything else at peek (never full)
        public static SheetStopRule.Stop OpenStop(string openStop) => openStop == CardOptions.StopHalf ? SheetStopRule.Stop.Half : SheetStopRule.Stop.Peek;

        // The gap the Full stop leaves above the sheet for the wall's Full Height (_3.3 S4a): none for To The Top -- the sheet reaches the top
        // of the safe area the layer already keeps --, `cameraStripGap` (the card's --ts-sheet-top-gap) for Leave A Camera Strip. An unknown
        // or empty choice is the default, To The Top
        public static float FullTopGap(string fullHeight, float cameraStripGap) =>
            fullHeight == CardOptions.FullHeightCameraStrip ? Mathf.Max(0f, cameraStripGap) : 0f;

        // Half's share of the available height: the option, kept in the allowed range (Half Height Max)
        public static float HalfRatio(float ratio) =>
            Mathf.Clamp(ratio, CardContainerSettings.HalfMaxRatioMin, CardContainerSettings.HalfMaxRatioMax);

        // The same from the card container's settings; none = the allowed maximum
        public static float HalfRatio(CardContainerSettings container) =>
            container == null ? CardContainerSettings.HalfMaxRatioMax : HalfRatio(container.half_max_ratio);
    }
}
