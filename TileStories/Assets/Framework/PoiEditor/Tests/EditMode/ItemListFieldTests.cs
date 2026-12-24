// The item-list row's edits: pick, move, remove and add.
// ItemListEdits (what the Editor's ItemListField buttons call) on the Lab's actions; a pick takes the action's words, its icon stays the action's own;
// add takes the first unused action, past the cap it still adds and the list warns, never locks.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("PoiEditor")]
    public class ItemListFieldTests
    {
        private static readonly ItemListSpec Buttons = new ItemListSpec("On tap > Buttons", ActionScope.Place, 5, "button");

        [Test]
        public void Pick_TakesTheActionsWords_ItsIconStaysTheActionsOwn()
        {
            var registry = LabActionsFixture.Registry();
            var item = new ItemRef("card", "lines", "tap_story");
            ItemListEdits.Pick(item, registry.Find("save"));
            Assert.AreEqual(("save", "", "tap_save"), (item.action, item.icon, item.word), "U-ICONS-2: \"\" = the action's own function");
        }

        [Test]
        public void Move_SwapsWithItsNeighbour_NothingPastTheEnds()
        {
            var items = LabActionsFixture.Buttons();
            Assert.IsTrue(ItemListEdits.Move(items, 1, -1), "guide moves earlier");
            CollectionAssert.AreEqual(new[] { "guide", "card", "save", "media" }, items.Select(i => i.action));
            Assert.IsTrue(ItemListEdits.Move(items, 1, 1), "card moves later");
            CollectionAssert.AreEqual(new[] { "guide", "save", "card", "media" }, items.Select(i => i.action));
            Assert.IsFalse(ItemListEdits.Move(items, 0, -1), "the first cannot move earlier");
            Assert.IsFalse(ItemListEdits.Move(items, 3, 1), "the last cannot move later");
        }

        [Test]
        public void Remove_TakesOneItemOut()
        {
            var items = LabActionsFixture.Buttons();
            Assert.IsTrue(ItemListEdits.Remove(items, 0));
            CollectionAssert.AreEqual(new[] { "guide", "save", "media" }, items.Select(i => i.action));
            Assert.IsFalse(ItemListEdits.Remove(items, 7), "an index past the end removes nothing");
        }

        [Test]
        public void Add_TakesTheFirstUnusedAction_AndPastTheCapWarnsNeverLocks()
        {
            var registry = LabActionsFixture.Registry();
            var items = LabActionsFixture.Buttons();
            Assert.IsTrue(ItemListEdits.Add(items, registry, Buttons));
            Assert.AreEqual("tour", items.Last().action, "the first action not in the list yet");
            CollectionAssert.IsEmpty(ItemListRule.Problems(items, registry, Buttons), "5 of 5: no warning");
            Assert.IsTrue(ItemListEdits.Add(items, registry, Buttons), "a 6th is still added");
            var problems = ItemListRule.Problems(items, registry, Buttons);
            Assert.AreEqual(1, problems.Count);
            Assert.AreEqual(ItemProblemKind.OverCap, problems[0].Kind, "...and the list warns");
            StringAssert.Contains("On tap > Buttons", problems[0].Line, "naming the list, never an id");
            items.Add(new ItemRef("nonsense"));
            Assert.IsTrue(ItemListRule.Problems(items, registry, Buttons).Any(p => p.Kind == ItemProblemKind.Unknown), "an unknown action warns");
            Assert.IsFalse(ItemListEdits.Add(new List<ItemRef>(), new ActionRegistry(), Buttons), "no action fits: nothing added");
        }
    }
}
