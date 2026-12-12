using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The card's own reads for its sheet (CardSheetOptions): where it opens, how high Full rises, how high Half goes. The stops are the
    // App tab's (SheetStopRuleTests)
    [Category("Card")]
    public class CardSheetOptionsTests
    {
        [Test]
        public void OpenStop_IsPeekOrHalf_NeverFull()
        {
            Assert.AreEqual(SheetStopRule.Stop.Peek, CardSheetOptions.OpenStop(CardOptions.StopPeek));
            Assert.AreEqual(SheetStopRule.Stop.Half, CardSheetOptions.OpenStop(CardOptions.StopHalf));
            Assert.AreEqual(SheetStopRule.Stop.Peek, CardSheetOptions.OpenStop(CardOptions.StopFull), "never auto-expanded");
            Assert.AreEqual(SheetStopRule.Stop.Peek, CardSheetOptions.OpenStop("garbage"));
        }

        // _3.3 S4a: the wall's Full Height -- To The Top leaves no gap (the sheet reaches the safe area's top), Leave A Camera Strip the card's
        // top gap; anything else (an old or hand-edited value) is the default; only Full moves
        [Test]
        public void FullTopGap_ToTheTopIsNone_ACameraStripIsTheGap_AnUnknownChoiceIsTheDefault_AndOnlyFullMoves()
        {
            Assert.AreEqual(0f, CardSheetOptions.FullTopGap(CardOptions.FullHeightTop, 48f), "To The Top");
            Assert.AreEqual(48f, CardSheetOptions.FullTopGap(CardOptions.FullHeightCameraStrip, 48f), "Leave A Camera Strip");
            foreach (string other in new[] { null, "", "full", "TOP" })
                Assert.AreEqual(0f, CardSheetOptions.FullTopGap(other, 48f), "'" + other + "' reads as the default");
            Assert.AreEqual(0f, CardSheetOptions.FullTopGap(CardOptions.FullHeightCameraStrip, -5f), "a negative gap is none");
            CollectionAssert.AreEqual(new[] { "To The Top", "Leave A Camera Strip" }, CardOptions.FullHeightLabels, "a label per option, in order");
            Assert.AreEqual(CardOptions.FullHeights.Length, CardOptions.FullHeightLabels.Length);

            var top = SheetStopRule.Compute(844f, 57f, 0.40f, CardSheetOptions.FullTopGap(CardOptions.FullHeightTop, 48f));
            var strip = SheetStopRule.Compute(844f, 57f, 0.40f, CardSheetOptions.FullTopGap(CardOptions.FullHeightCameraStrip, 48f));
            Assert.AreEqual(844f, top.Full, 1e-4f, "To The Top: the whole available height");
            Assert.AreEqual(796f, strip.Full, 1e-4f, "a camera strip of 48");
            Assert.AreEqual(top.Peek, strip.Peek);
            Assert.AreEqual(top.Half, strip.Half);
        }

        [Test]
        public void HalfRatio_IsKeptInTheAllowedRange_AndNoContainerIsTheMaximum()
        {
            Assert.AreEqual(0.40f, CardSheetOptions.HalfRatio(0.40f));
            Assert.AreEqual(CardContainerSettings.HalfMaxRatioMax, CardSheetOptions.HalfRatio(0.9f), "a ratio above the allowed max is capped: never above 40%");
            Assert.AreEqual(CardContainerSettings.HalfMaxRatioMin, CardSheetOptions.HalfRatio(0.1f), "and never below the min");
            Assert.AreEqual(CardContainerSettings.HalfMaxRatioMax, CardSheetOptions.HalfRatio((CardContainerSettings)null));
            Assert.AreEqual(0.30f, CardSheetOptions.HalfRatio(new CardContainerSettings { half_max_ratio = 0.30f }));
            Assert.AreEqual(800f * CardContainerSettings.HalfMaxRatioMax,
                SheetStopRule.Compute(800f, 120f, CardSheetOptions.HalfRatio(0.9f), 48f).Half, 1e-3, "the card's Half is capped through its option, then the rule");
        }
    }
}
