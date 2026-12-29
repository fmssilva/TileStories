using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Tests;
using TileStories.Card;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // Which blocks the full view swipes between (_3.2 section 5.7, step 16), pure, on the SHIPPED LivingRoom wall through the real
    // BlockStackBuilder, registry and CardNavModel:
    //   - a block's siblings are its section's targets whose kind supports the full view, in the stack's order, itself among them: The Lamp's
    [Category("Card")]
    public class FullViewSiblingRuleTests
    {
        private const string Lamp = "lamp";

        private sealed class PlainView : IBlockView
        {
            public VisualElement Root { get; } = new VisualElement();
            public void Bind(BlockInstanceData instance, BlockBindContext context) { }
            public void Unbind() { }
        }

        private static WallConfigData Shipped() => TestWall.Load();

        private static List<BlockStackBuilder.Entry> Stack(WallConfigData config, BlockRegistry registry) =>
            BlockStackBuilder.Build(config.pois.Single(p => p.id == Lamp), config.card_settings, registry, config.pois).Entries;

        private static CardNavModel Model(WallConfigData config, BlockRegistry registry = null)
        {
            registry ??= BlockRegistry.Shared;
            return CardNavModel.Build(Stack(config, registry), registry, config.card_settings);
        }

        [Test]
        public void TheLampsStoriesBlock_HasItsSectionsTargets_InTheStacksOrder_ItselfAmongThem()
        {
            var config = Shipped();
            var model = Model(config);
            int stories = model.Sections.ToList().FindIndex(s => s.Key == BuiltInFamilies.Stories);
            Assert.GreaterOrEqual(stories, 0, "precondition: The Lamp has a Stories section");
            var targets = model.Sections[stories].Targets;
            Assert.AreEqual(7, targets.Count, "precondition: The Lamp's 7 Stories targets (2 timelines, 2 people, chapters, compare points, dialogue)");

            var siblings = FullViewSiblingRule.Siblings(model, BlockRegistry.Shared, "block_22");
            CollectionAssert.AreEqual(targets, siblings, "every Stories target, in the section's (the stack's) order");
            CollectionAssert.Contains(siblings, "block_22");
            CollectionAssert.Contains(siblings, "block_23");
            Assert.Less(siblings.ToList().IndexOf("block_22"), siblings.ToList().IndexOf("block_23"), "the two timelines in the card's order");
            Assert.AreEqual(stories, FullViewSiblingRule.SectionOf(model, "block_22"), "the breadcrumb names Stories");
            foreach (string key in targets)
                CollectionAssert.AreEqual(siblings, FullViewSiblingRule.Siblings(model, BlockRegistry.Shared, key), key + ": the same siblings from any of them");
            var order = Stack(config, BlockRegistry.Shared).Select(e => e.Instance.key).ToList();
            CollectionAssert.AreEqual(siblings.OrderBy(k => order.IndexOf(k)).ToList(), siblings, "the stack's order");
        }

        [Test]
        public void AFamilyOfOne_AndABlockThatIsNoTarget_HaveNoSiblings()
        {
            var config = ReferenceCard.WithListenApart(Shipped());
            var model = Model(config);
            var listen = model.Sections.Single(s => s.Key == BuiltInFamilies.Guides);
            Assert.AreEqual(1, listen.Targets.Count, "precondition: Listen holds the audio guide alone");
            CollectionAssert.IsEmpty(FullViewSiblingRule.Siblings(model, BlockRegistry.Shared, listen.Targets[0]), "a family of one: no chips");
            Assert.GreaterOrEqual(FullViewSiblingRule.SectionOf(model, listen.Targets[0]), 0, "but its breadcrumb still names Listen");

            var entries = Stack(config, BlockRegistry.Shared);
            string header = entries[0].Instance.key;
            var sources = entries.Where(e => e.Definition.Key == "sources").Select(e => e.Instance.key).ToList();
            Assert.AreEqual(2, sources.Count, "precondition: The Lamp's two sources");
            foreach (string key in sources.Append(header).Append("block_999").Append(null))
            {
                CollectionAssert.IsEmpty(FullViewSiblingRule.Siblings(model, BlockRegistry.Shared, key), key + ": no target, no siblings");
                Assert.AreEqual(-1, FullViewSiblingRule.SectionOf(model, key), key + ": no section to name");
            }
            CollectionAssert.IsEmpty(FullViewSiblingRule.Siblings(null, BlockRegistry.Shared, "block_22"), "no model: none");
        }

        [Test]
        public void AnAppKindThatDoesNotListExpandable_IsNoSibling_AndOpensAlone()
        {
            var registry = new BlockRegistry();
            BuiltInBlocks.Register(registry);
            registry.Register(new BlockKindDefinition
            {
                Key = "app_still", Family = BuiltInFamilies.Stories, Format = CardOptions.FormatLook, IconKey = CardIconKeys.Picture, DisplayName = "App still",
                Variants = new[] { "plain" }, DefaultVariant = "plain", DisplayModes = new[] { CardOptions.DisplayInline },
            }, () => new PlainView());
            var config = Shipped();
            config.pois.Single(p => p.id == Lamp).card.blocks.Add(new BlockInstanceData { key = "block_app", kind = "app_still" });
            var model = Model(config, registry);
            int media = FullViewSiblingRule.SectionOf(model, "block_app");
            Assert.AreEqual(BuiltInFamilies.Stories, model.Sections[media].Key, "precondition: the app block is a Stories target");
            Assert.IsFalse(FullViewSiblingRule.SupportsTheFullView("app_still", registry));
            Assert.IsTrue(FullViewSiblingRule.SupportsTheFullView(BuiltInBlocks.TimelineKind, registry));
            Assert.IsFalse(FullViewSiblingRule.SupportsTheFullView("header", registry), "the header lists no Expandable");

            var siblings = FullViewSiblingRule.Siblings(model, registry, "block_22");
            CollectionAssert.DoesNotContain(siblings, "block_app", "a kind that refuses the full view is not swiped to");
            Assert.AreEqual(model.Sections[media].Targets.Count - 1, siblings.Count, "every other Stories target is");
            CollectionAssert.IsEmpty(FullViewSiblingRule.Siblings(model, registry, "block_app"), "and it opens alone");
        }

        [Test]
        public void TheChipStrip_CentresTheCurrentChip_SoItsNeighboursStayATapAway_AndStopsAtBothEnds()
        {
            const float chip = 56f, strip = 358f;
            const float content = chip * 20;
            for (int current = 0; current < 20; current++)
            {
                float offset = NavStripRule.OffsetToCentre(current * chip, chip, strip, content, 0f);
                Assert.GreaterOrEqual(offset, 0f, current + ": never before the row's start");
                Assert.LessOrEqual(offset, content - strip + 0.01f, current + ": never past its end");
                bool InView(int i) => i * chip >= offset - 0.01f && (i + 1) * chip <= offset + strip + 0.01f;
                Assert.IsTrue(InView(current), current + ": the current chip whole in view");
                if (current < 19) Assert.IsTrue(InView(current + 1), current + ": the next chip whole in view");
                if (current > 0) Assert.IsTrue(InView(current - 1), current + ": the previous chip whole in view");
            }
            float least = NavStripRule.OffsetToShow(10 * chip, chip, strip, content, 0f);
            Assert.Less(least + strip, 12 * chip, "precondition: the least move leaves chip 11 cut at the edge");
            Assert.AreEqual(0f, NavStripRule.OffsetToCentre(0f, chip, strip, chip * 4, 0f), "a row that fits never moves");
            Assert.AreEqual(12f, NavStripRule.OffsetToCentre(float.NaN, chip, strip, content, 12f), "not laid out yet: stays");
        }

        [Test]
        public void GroupByFormat_TheSectionIsTheFormat_SoAnArBlocksSiblingsAreTheCardsModelBlocks()
        {
            var config = Shipped();
            config.card_settings.navigation.group_by = CardOptions.GroupByFormat;
            var model = Model(config);
            int section = FullViewSiblingRule.SectionOf(model, "block_51");
            Assert.AreEqual(CardOptions.FormatModel, model.Sections[section].Key, "precondition: the show-on-wall block's section is Model");
            CollectionAssert.AreEqual(new[] { "block_51", "block_52", "block_62" }, FullViewSiblingRule.Siblings(model, BlockRegistry.Shared, "block_51"),
                "the two show-on-wall blocks and the place-in-AR one: what the breadcrumb (Model) and its jump also name");
        }
    }
}
