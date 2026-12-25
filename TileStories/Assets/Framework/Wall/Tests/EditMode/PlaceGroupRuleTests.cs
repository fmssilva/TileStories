// A place's 7 states, what each child shows; the budget's caps.
// A place's 7 states and what each child shows (§12, §20); the budget's caps. The table is the decision's (_world-container.md §12), with §20's newer lost wall: nothing fades, a snapped piece floats until found.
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
            (PlaceState.Lost, new[] { PlaceSeen.Kept, PlaceSeen.Kept, PlaceSeen.Kept, PlaceSeen.Dock, PlaceSeen.Float, PlaceSeen.None, PlaceSeen.Kept }, false),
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
    }
}
