using NUnit.Framework;
using TileStories.Card;
using TileStories.Services;
using P = TileStories.Card.CardFlowRule.Place;
using M = TileStories.Card.CardFlowRule.Move;

namespace TileStories.Editor.Tests
{
    // The card's five states (WP-110): every move from every state, the header and the Mini per state, the entries.
    [Category("Card")]
    public class CardFlowRuleTests
    {
        [TestCase(P.Half, M.Screen, P.Full)]
        [TestCase(P.Half, M.Wall, P.Tablet)]
        [TestCase(P.Half, M.Down, P.Mini)]
        [TestCase(P.Half, M.Up, P.Half)]
        [TestCase(P.Full, M.Down, P.Half)]
        [TestCase(P.Full, M.Wall, P.Tablet)]
        [TestCase(P.Full, M.Screen, P.Full)]
        [TestCase(P.Full, M.Up, P.Full)]
        [TestCase(P.Tablet, M.Up, P.Half)]
        [TestCase(P.Tablet, M.Down, P.Tablet)]
        [TestCase(P.Tablet, M.Screen, P.Tablet)]
        [TestCase(P.Mini, M.Up, P.Half)]
        [TestCase(P.Mini, M.Wall, P.Mini)]
        [TestCase(P.Half, M.Close, P.Closed)]
        [TestCase(P.Full, M.Close, P.Closed)]
        [TestCase(P.Tablet, M.Close, P.Closed)]
        [TestCase(P.Mini, M.Close, P.Closed)]
        [TestCase(P.Closed, M.Up, P.Closed)]
        public void Next_GoesWhereTheMapSays(P now, M move, P next) => Assert.AreEqual(next, CardFlowRule.Next(now, move));

        // LY-09: the side sheet held sideways has one stop: Down from Full goes to the Mini; the rest of the map is the same
        [TestCase(P.Full, M.Down, P.Mini)]
        [TestCase(P.Full, M.Wall, P.Tablet)]
        [TestCase(P.Mini, M.Up, P.Half)]
        [TestCase(P.Full, M.Close, P.Closed)]
        public void Next_OneStop_DownFromFullIsTheMini(P now, M move, P next) => Assert.AreEqual(next, CardFlowRule.Next(now, move, oneStop: true));

        [Test]
        public void TheHeader_ToggleNoneAtHalf_ScreenAtFull_DownOnBoth_UpOnlyOnTheMini()
        {
            Assert.AreEqual(CardFlowRule.NoSegment, CardFlowRule.ToggleChosen(P.Half), "NB-02: none chosen at Half");
            Assert.AreEqual(CardFlowRule.ScreenSegment, CardFlowRule.ToggleChosen(P.Full));
            foreach (var p in new[] { P.Half, P.Full }) Assert.IsTrue(CardFlowRule.ToggleShown(p) && CardFlowRule.DownShown(p) && !CardFlowRule.UpShown(p), p.ToString());
            foreach (var p in new[] { P.Tablet, P.Mini }) Assert.IsTrue(!CardFlowRule.ToggleShown(p) && !CardFlowRule.DownShown(p) && CardFlowRule.UpShown(p), p.ToString());
        }

        // AP1b (NB-89): off the path's root ‹ stands where ⌄ stood; the root keeps ⌄; the Mini shows neither
        [Test]
        public void BackReplacesDown_OffTheRoot_AtHalfAndFull_NeitherOnTheMini()
        {
            foreach (var p in new[] { P.Half, P.Full })
            {
                Assert.IsTrue(CardFlowRule.DownShown(p, isRoot: true) && !CardFlowRule.BackShown(p, isRoot: true), p + ": the root keeps ⌄");
                Assert.IsTrue(!CardFlowRule.DownShown(p, isRoot: false) && CardFlowRule.BackShown(p, isRoot: false), p + ": ‹ off the root");
            }
            foreach (var p in new[] { P.Tablet, P.Mini, P.Closed })
                foreach (bool root in new[] { true, false })
                    Assert.IsFalse(CardFlowRule.DownShown(p, root) || CardFlowRule.BackShown(p, root), p + ": neither");
        }

        [Test]
        public void TheSectionBar_OnlyAtFull()
        {
            Assert.IsTrue(CardFlowRule.SectionBarShown(P.Full), "WP-114: at Full");
            foreach (var p in new[] { P.Half, P.Tablet, P.Mini, P.Closed }) Assert.IsFalse(CardFlowRule.SectionBarShown(p), p.ToString());
        }

        [Test]
        public void TheStateOfTheSheet_PeekIsTheMini_WithOrWithoutTheWall()
        {
            Assert.AreEqual(P.Tablet, CardFlowRule.Of(SheetStopRule.Stop.Peek, true));
            Assert.AreEqual(P.Mini, CardFlowRule.Of(SheetStopRule.Stop.Peek, false));
            Assert.AreEqual(P.Half, CardFlowRule.Of(SheetStopRule.Stop.Half, false));
            Assert.AreEqual(P.Closed, CardFlowRule.Of(SheetStopRule.Stop.Dismissed, true));
            foreach (var p in new[] { P.Half, P.Full, P.Tablet, P.Mini })
                Assert.AreEqual(p, CardFlowRule.Of(CardFlowRule.StopOf(p), CardFlowRule.OnWall(p)), "round trip " + p);
        }

        [Test]
        public void Entries_AboutAtHalf_GuideOnTheWall()
        {
            Assert.AreEqual(P.Half, CardFlowRule.Entry(CardFlowRule.EntryAbout));
            Assert.AreEqual(P.Tablet, CardFlowRule.Entry(CardFlowRule.EntryGuide));
        }

        // The floating Guide button (U-DC7, Q1): at Half always; at Full only while no bar holds the Guide item (a poor card); never at Peek
        [TestCase(SheetStopRule.Stop.Half, false, true)]
        [TestCase(SheetStopRule.Stop.Half, true, true)]
        [TestCase(SheetStopRule.Stop.Full, false, true)]
        [TestCase(SheetStopRule.Stop.Full, true, false)]
        [TestCase(SheetStopRule.Stop.Peek, false, false)]
        [TestCase(SheetStopRule.Stop.Dismissed, false, false)]
        public void GuideFloats_AtHalf_AndAtFullWithNoBar(SheetStopRule.Stop stop, bool barShown, bool floats) =>
            Assert.AreEqual(floats, CardFlowRule.GuideFloats(stop, barShown));
    }
}
