// Hotspot spots that open a block, on the real LivingRoomScene.
// A spot whose Opens Block the card can reach moves the card there (one nav_jump) and opens no text; every other spot opens its text.
// The Lamp's block_35 (numbered) and block_36 (loupes) are read, never re-typed; a pick that leads nowhere draws no jump.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Wall;
using TileStories.Services;

namespace TileStories.Tests
{
    [Category("Card")]
    public partial class PoiCardNavSceneTests
    {
        private const string NumberedHotspots = "block_35";
        private const string LoupesHotspots = "block_36";

        private HotspotImageBlockView HotspotOf(string block) =>
            Sheet.Stack.BoundViews.OfType<HotspotImageBlockView>().Single(v => Sheet.Stack.SlotOf(v) == Slot(block));

        private List<string> OpensBlockOf(string block)
        {
            var lamp = ConfigCopy().pois.Single(p => p.id == Lamp);
            var instance = lamp.card.blocks.Single(b => b.key == block);
            var read = new BlockFieldReader(instance, new WordAt("en", "expert"));
            return read.Items(BuiltInBlocks.HotspotItemsField).Select(row => read.ItemValue(row, BuiltInBlocks.HotspotOpensBlockField)).ToList();
        }

        private static void SetOpensBlock(WallConfigData config, string block, int spot, string target)
        {
            var row = config.pois.Single(p => p.id == Lamp).card.blocks.Single(b => b.key == block)
                .fields.Single(f => f.key == BuiltInBlocks.HotspotItemsField).items[spot];
            var field = row.fields.Find(f => f.key == BuiltInBlocks.HotspotOpensBlockField);
            if (field == null) row.fields.Add(field = new BlockItemFieldValue { key = BuiltInBlocks.HotspotOpensBlockField });
            field.value = target;
        }

        private IEnumerator ShowHotspots(string block)
        {
            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
            yield return Open(Lamp, SheetStopRule.Stop.Full);
            Scroll.ScrollTo(HotspotOf(block).Root);
            yield return CardTestInput.Settle(0.3f);
        }

        private static VisualElement TargetOf(HotspotImageBlockView view, int spot, bool loupes) => loupes ? view.Spots[spot].Loupe : view.Spots[spot].Pin;

        [UnityTest]
        public IEnumerator ARealTapOnANumberedPinWithOpensBlock_JumpsToItsBlock_AndOpensNoText_APinWithoutOneStillOpensItsPopup()
        {
            var opens = OpensBlockOf(NumberedHotspots);
            Assert.AreEqual(5, opens.Count, "precondition: the five authored spots");
            int jumper = opens.FindIndex(o => o.Length > 0);
            int plain = opens.FindIndex(o => o.Length == 0);
            Assert.GreaterOrEqual(jumper, 0, "precondition: the wall's numbered block has a spot that opens a block");
            Assert.GreaterOrEqual(plain, 0, "precondition: and spots that do not");
            string target = opens[jumper];

            yield return ShowHotspots(NumberedHotspots);
            var view = HotspotOf(NumberedHotspots);
            Assert.AreEqual(opens.Count, view.Spots.Count, "every spot is drawn");
            for (int i = 0; i < opens.Count; i++)
            {
                var pin = view.Spots[i].Pin;
                var badge = pin.Q(className: "card-hotspot__jump");
                Assert.AreEqual(opens[i].Length > 0, pin.ClassListContains(HotspotImageBlockView.PinJumpsClass), "spot " + i + ": marked as a jump only when it opens a block");
                Assert.AreEqual(opens[i].Length > 0 ? DisplayStyle.Flex : DisplayStyle.None, badge.resolvedStyle.display, "spot " + i + ": the arrow badge shows only on a jump");
                Assert.AreEqual(opens[i], view.Spots[i].Jump, "spot " + i + ": the view's target is the wall's");
            }
            var shownBadge = view.Spots[jumper].Pin.Q(className: "card-hotspot__jump");
            Assert.IsTrue(view.Spots[jumper].Pin.worldBound.Contains(shownBadge.worldBound.min + shownBadge.worldBound.size * 0.5f), "the arrow sits inside the pin's own tap area");
            yield return Capture("Hotspot_OpensBlock_numbered_Lamp_390");

            int jumps = NavJumps.Count;
            yield return CardTestInput.TapInReach(Sheet, view.Spots[jumper].Pin);
            yield return Landed();
            Assert.AreEqual(jumps + 1, NavJumps.Count, "a tap on the pin: one jump");
            var jump = NavJumps.Last();
            Assert.AreEqual(target, jump.BlockKey, "nav_jump: the block landed on");
            Assert.AreEqual(BuiltInBlocks.HotspotImageKind, jump.Variant, "nav_jump: the asking block's kind");
            float top = TopInViewport(target);
            if (Sheet.Stack.LandingTop(Slot(target)) <= Range - OnePixel) Assert.AreEqual(0f, top, OnePixel, target + "'s slot top meets the viewport's top (offset " + Scroll.scrollOffset.y + ")");
            else Assert.AreEqual(Range, Scroll.scrollOffset.y, OnePixel, target + ": a late block clamps at the end of the range");
            Assert.AreEqual(-1, view.OpenIndex, "the pin moved the card and opened no text of its own");
            Assert.IsFalse(view.Detail.ClassListContains("card-hotspot__detail--open"), "the detail stays closed");

            yield return CardTestInput.TapInReach(Sheet, view.Spots[plain].Pin);
            Assert.AreEqual(plain, view.OpenIndex, "a pin without Opens Block opens its title and text");
            Assert.AreEqual(view.Spots[plain].Title, view.DetailTitle.text, "the spot's own title");
            Assert.AreEqual(jumps + 1, NavJumps.Count, "and no second jump");
        }

        [UnityTest]
        public IEnumerator ARealTapOnALoupeWithOpensBlock_JumpsToItsBlock_AndALoupeWithoutOneOpensItsText()
        {
            var opens = OpensBlockOf(LoupesHotspots);
            int jumper = opens.FindIndex(o => o.Length > 0);
            int plain = opens.FindIndex(o => o.Length == 0);
            Assert.GreaterOrEqual(jumper, 0, "precondition: the wall's loupes block has a spot that opens a block");
            string target = opens[jumper];
            Assert.AreNotEqual(OpensBlockOf(NumberedHotspots).Find(o => o.Length > 0), target, "precondition: a different block than the numbered one's, so each look proves itself");

            yield return ShowHotspots(LoupesHotspots);
            var view = HotspotOf(LoupesHotspots);
            for (int i = 0; i < opens.Count; i++)
                Assert.AreEqual(opens[i].Length > 0, view.Spots[i].Loupe.ClassListContains(HotspotImageBlockView.LoupeJumpsClass), "loupe " + i + ": the arrow only on a jump");
            Assert.AreEqual(PickingMode.Ignore, view.Spots[jumper].Pin.pickingMode, "precondition: on the picture the ring is only a mark; the close-up is the target");
            yield return Capture("Hotspot_OpensBlock_loupes_Lamp_390");

            int jumps = NavJumps.Count;
            yield return CardTestInput.TapInReach(Sheet, view.Spots[jumper].Loupe);
            yield return Landed();
            Assert.AreEqual(jumps + 1, NavJumps.Count, "a tap on the close-up: one jump");
            Assert.AreEqual(target, NavJumps.Last().BlockKey, "to the block the wall names");
            Assert.AreEqual(BuiltInBlocks.HotspotImageKind, NavJumps.Last().Variant);
            Assert.AreEqual(-1, view.OpenIndex, "no text opened");

            yield return CardTestInput.TapInReach(Sheet, view.Spots[plain].Loupe);
            Assert.AreEqual(plain, view.OpenIndex, "a loupe without Opens Block opens its text");
            Assert.AreEqual(jumps + 1, NavJumps.Count, "and jumps nowhere");
        }

        [UnityTest]
        public IEnumerator AnOpensBlockThatLeadsNowhere_DrawsNoJump_TheSpotKeepsItsPopup_AndAGoodPickJumpsAgain()
        {
            var opens = OpensBlockOf(NumberedHotspots);
            int spot = opens.FindIndex(o => o.Length > 0);
            string good = opens[spot];
            var lamp = ConfigCopy().pois.Single(p => p.id == Lamp);
            string header = lamp.card.blocks.First(b => b.kind == BuiltInBlocks.HeaderKind).key;
            string footer = lamp.card.blocks.First(b => b.kind == BuiltInBlocks.ActionsKind && b.variant == BuiltInBlocks.ActionsStickyCta).key;
            string waits = lamp.card.blocks.First(b => b.kind == BuiltInBlocks.KnowledgeCheckKind
                && new BlockFieldReader(b, new WordAt("en", "expert")).Flag(BuiltInBlocks.KnowledgeCheckShowAfterViewedField)).key;

            foreach (var (bad, why) in new[] { (header, "the title block"), (footer, "a look pinned to the bottom"), ("block_999", "a deleted block"), (waits, "a block waiting for Show After Reading") })
            {
                yield return Push(c => SetOpensBlock(c, NumberedHotspots, spot, bad));
                yield return ShowHotspots(NumberedHotspots);
                var view = HotspotOf(NumberedHotspots);
                Assert.AreEqual("", view.Spots[spot].Jump, why + ": no jump target");
                Assert.IsFalse(view.Spots[spot].Pin.ClassListContains(HotspotImageBlockView.PinJumpsClass), why + ": no arrow");
                int jumps = NavJumps.Count;
                yield return CardTestInput.TapInReach(Sheet, view.Spots[spot].Pin);
                Assert.AreEqual(spot, view.OpenIndex, why + ": the spot opens its own text");
                Assert.AreEqual(jumps, NavJumps.Count, why + ": and nothing jumps");
            }

            yield return Push(c => SetOpensBlock(c, NumberedHotspots, spot, good));
            yield return ShowHotspots(NumberedHotspots);
            var again = HotspotOf(NumberedHotspots);
            Assert.AreEqual(good, again.Spots[spot].Jump, "a good pick jumps again, live");
            int before = NavJumps.Count;
            yield return CardTestInput.TapInReach(Sheet, again.Spots[spot].Pin);
            yield return Landed();
            Assert.AreEqual(before + 1, NavJumps.Count, "one jump");
            Assert.AreEqual(good, NavJumps.Last().BlockKey);
        }
    }
}
