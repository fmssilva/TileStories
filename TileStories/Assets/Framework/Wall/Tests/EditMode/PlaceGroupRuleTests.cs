// A place's 7 states, what each child shows; the budget's caps.
// A place's 7 states and what each child shows (§12, §20); the budget's caps. The table is the decision's (_world-container.md §12), with §20's newer lost wall: nothing fades, a snapped piece floats until found. The budget by WorldKeepRule: 1 snapped besides the pinned one, the least important float first (U-WC2-SELECT-1).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class PlaceGroupRuleTests
    {
        private static readonly (PlaceState state, PlaceSeen[] row, bool inert)[] Table =
        {
            (PlaceState.Rest, new[] { PlaceSeen.Shown, PlaceSeen.None, PlaceSeen.None, PlaceSeen.None, PlaceSeen.None, PlaceSeen.Home, PlaceSeen.Shown }, false),
            (PlaceState.OnTap, new[] { PlaceSeen.Chosen, PlaceSeen.Shown, PlaceSeen.Shown, PlaceSeen.None, PlaceSeen.None, PlaceSeen.Beside, PlaceSeen.GiveWay }, false),
            (PlaceState.Inside, new[] { PlaceSeen.Chosen, PlaceSeen.Shown, PlaceSeen.Leaves, PlaceSeen.Shown, PlaceSeen.Item, PlaceSeen.BesidePiece, PlaceSeen.Dimmed }, false),
            (PlaceState.Placing, new[] { PlaceSeen.Shown, PlaceSeen.Outline, PlaceSeen.None, PlaceSeen.Dock, PlaceSeen.Arriving, PlaceSeen.LooksAtSpot, PlaceSeen.Inert }, true),
            (PlaceState.WallAnimating, new[] { PlaceSeen.Hidden, PlaceSeen.None, PlaceSeen.None, PlaceSeen.Dock, PlaceSeen.Overlay, PlaceSeen.None, PlaceSeen.Hidden }, false),
            (PlaceState.Lost, new[] { PlaceSeen.Kept, PlaceSeen.None, PlaceSeen.Frozen, PlaceSeen.Frozen, PlaceSeen.Frozen, PlaceSeen.None, PlaceSeen.Kept }, false),
            (PlaceState.Handling, new[] { PlaceSeen.Inert, PlaceSeen.Kept, PlaceSeen.Kept, PlaceSeen.Kept, PlaceSeen.Kept, PlaceSeen.Kept, PlaceSeen.Inert }, true),
        };

        [Test]
        public void EveryState_ShowsItsRow_ForTheSevenChildren()
        {
            Assert.AreEqual(7, PlaceGroupRule.States.Count, "seven states");
            Assert.AreEqual(7, PlaceGroupRule.Children.Count, "seven children columns");
            foreach (var (state, row, inert) in Table)
            {
                var v = PlaceGroupRule.Of(state);
                CollectionAssert.AreEqual(row, PlaceGroupRule.Row(v).ToArray(), PlaceGroupRule.Name(state));
                Assert.AreEqual(inert, v.Inert, PlaceGroupRule.Name(state) + ": inert wall");
            }
            CollectionAssert.AreEquivalent(PlaceGroupRule.States, Table.Select(t => t.state), "every state has its row");
        }

        [Test]
        public void ALostWall_FadesNothing_AndOnlyOnTapAndInsideHoldAPanel()
        {
            var lost = PlaceGroupRule.Row(PlaceGroupRule.Of(PlaceState.Lost));
            Assert.IsFalse(lost.Contains(PlaceSeen.Hidden), "§20: a lost wall fades nothing");
            var holds = PlaceGroupRule.States.Where(PlaceGroupRule.HoldsAPanel).ToArray();
            CollectionAssert.AreEquivalent(new[] { PlaceState.OnTap, PlaceState.Inside }, holds, "D8: the one open panel");
        }

        [Test]
        public void TheAzu_IsAChildOfThePlace_EachStateGivesHisRole_HiddenHoldsHimFirst()
        {
            AzuRole Of(PlaceState s, AzuRole before = AzuRole.Home) => PlaceGroupRule.AzuOf(PlaceGroupRule.Of(s).Azu, before);
            Assert.AreEqual(AzuRole.Home, Of(PlaceState.Rest));
            Assert.AreEqual(AzuRole.Beside, Of(PlaceState.OnTap), "§12: beside the On tap");
            Assert.AreEqual(AzuRole.BesidePiece, Of(PlaceState.Inside), "§12: beside the page's piece");
            Assert.AreEqual(AzuRole.Look, Of(PlaceState.Placing), "§12: looks at the spot");
            Assert.AreEqual(AzuRole.Hidden, Of(PlaceState.WallAnimating));
            Assert.AreEqual(AzuRole.Hidden, Of(PlaceState.Lost));
            Assert.AreEqual(AzuRole.BesidePiece, Of(PlaceState.Handling, AzuRole.BesidePiece), "handling keeps him where he was");
            Assert.Greater(PlaceGroupRule.AzuRank(AzuRole.Hidden), PlaceGroupRule.AzuRank(AzuRole.Shown), "a hiding place wins, then a show");
            Assert.Greater(PlaceGroupRule.AzuRank(AzuRole.Shown), PlaceGroupRule.AzuRank(AzuRole.BesidePiece));
            Assert.Greater(PlaceGroupRule.AzuRank(AzuRole.BesidePiece), PlaceGroupRule.AzuRank(AzuRole.Beside));
            Assert.Greater(PlaceGroupRule.AzuRank(AzuRole.Beside), PlaceGroupRule.AzuRank(AzuRole.Look));
        }

        [Test]
        public void TheBudget_SnapOverlayPassOne_FloatTen_TheOldestOfItsKindGoesBack()
        {
            Assert.AreEqual(new[] { 1, 1, ArrangeShares.AtMostCap, 1 }, WorldBudgetRule.Verbs.Select(WorldBudgetRule.Cap).ToArray(), "MD-196, Float = the gallery's cap (U-WC2-8f2)");
            var laid = new List<WorldVerb> { WorldVerb.Snap };
            laid.AddRange(Enumerable.Repeat(WorldVerb.Float, ArrangeShares.AtMostCap));
            CollectionAssert.AreEqual(new[] { 1 }, WorldBudgetRule.Over(laid, WorldVerb.Float), "an 11th float: the oldest float goes back");
            CollectionAssert.AreEqual(new[] { 0 }, WorldBudgetRule.Over(laid, WorldVerb.Snap), "a 2nd snap: the snapped one goes back");
            CollectionAssert.IsEmpty(WorldBudgetRule.Over(laid, WorldVerb.Pass), "the first pass: room");
            CollectionAssert.IsEmpty(WorldBudgetRule.Over(Enumerable.Repeat(WorldVerb.Float, ArrangeShares.AtMostCap - 1).ToList(), WorldVerb.Float), "a 10th float: room");
        }

        [Test]
        public void TheSnapCap_OneBesidesThePinned_ASecondReplacesTheFirst_TheBudgetByTheKeepRule()
        {
            var snaps = new List<WorldVerb> { WorldVerb.Snap, WorldVerb.Snap };
            var facts = new List<KeepFacts> { new(1, pinned: true), new(2) };
            CollectionAssert.AreEqual(new[] { 1 }, WorldBudgetRule.Over(snaps, WorldVerb.Snap, facts), "a 2nd unpinned snap replaces the 1st, never the pinned one");
            CollectionAssert.IsEmpty(WorldBudgetRule.Over(snaps.Take(1).ToList(), WorldVerb.Snap, facts.Take(1).ToList()), "the pinned one does not count: one more snaps beside it");
            CollectionAssert.IsEmpty(WorldBudgetRule.Over(new List<WorldVerb> { WorldVerb.Snap }, WorldVerb.Snap, new List<KeepFacts> { new(1) }, pinnedAdding: true), "a pinned newcomer sends no snapped piece back");
            var floats = Enumerable.Repeat(WorldVerb.Float, ArrangeShares.AtMostCap).ToList();
            var ff = Enumerable.Range(0, ArrangeShares.AtMostCap).Select(i => new KeepFacts(i, i == 3 ? 9 : 1)).ToList();
            CollectionAssert.AreEqual(new[] { 3 }, WorldBudgetRule.Over(floats, WorldVerb.Float, ff), "an 11th float: the least important goes, not the oldest");
            ff[0] = new KeepFacts(0, 10);
            CollectionAssert.AreEqual(new[] { 3 }, WorldBudgetRule.Over(floats, WorldVerb.Float, ff), "the hero (first laid) is never demoted by its importance");
        }
    }
}
