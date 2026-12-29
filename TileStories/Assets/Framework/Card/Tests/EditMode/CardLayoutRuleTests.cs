using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Tests;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The card's layouts as pure rules, on the shipped LivingRoom wall.
    // Which layout a card is drawn in (tabs and pages need the bar and sections), what a jump does first,
    // what the spy names, Open One At A Time, and the contents block's Rows rule.
    [Category("Card")]
    public class CardLayoutRuleTests
    {
        protected const string Lamp = "lamp";

        protected const string LampMilitary = "lamp_military";

        protected const string LampReligious = "lamp_religious";

        protected static WallConfigData Shipped() => ShippedWall.WithFrameworkNavigation();

        protected static List<BlockStackBuilder.Entry> Stack(WallConfigData config, string poiId) =>
            BlockStackBuilder.Build(config.pois.Single(p => p.id == poiId), config.card_settings, BlockRegistry.Shared, config.pois).Entries;

        protected static CardNavModel Model(WallConfigData config, string poiId) =>
            CardNavModel.Build(Stack(config, poiId), BlockRegistry.Shared, config.card_settings);

        protected static CardNavigationSettings Nav(string layout, bool oneOpen = false) =>
            new CardNavigationSettings { layout = layout, accordion_one_open = oneOpen };

        [Test]
        public void TheLayout_IsScrollByDefault_AndForAnythingUnknown()
        {
            Assert.AreEqual(CardOptions.LayoutScroll, new CardNavigationSettings().layout, "the shipped default");
            Assert.AreEqual(CardOptions.LayoutScroll, CardLayoutRule.Layout(null));
            Assert.AreEqual(CardOptions.LayoutScroll, CardLayoutRule.Layout(Nav("mosaic")), "a layout the framework does not have reads as scroll");
            Assert.AreEqual(CardOptions.LayoutScroll, CardLayoutRule.Layout(Nav("")));
            Assert.AreEqual(CardOptions.LayoutAccordion, CardLayoutRule.Layout(Nav(CardOptions.LayoutAccordion)));
            Assert.AreEqual(CardOptions.LayoutTabs, CardLayoutRule.Layout(Nav(CardOptions.LayoutTabs)));
            Assert.AreEqual(CardOptions.LayoutPages, CardLayoutRule.Layout(Nav(CardOptions.LayoutPages)));
            Assert.AreEqual(CardOptions.LayoutScroll, CardLayoutRule.Layout(Nav("bento")), "a retired layout reads as scroll");
            Assert.AreNotEqual(CardOptions.LayoutPages, new CardNavigationSettings().layout);
            CollectionAssert.AreEqual(new[] { "scroll", "accordion", "tabs", "pages" }, CardOptions.Layouts, "the Editor's order: Scroll first");
            Assert.AreEqual("Pages", CardOptions.LayoutLabels[System.Array.IndexOf(CardOptions.Layouts, CardOptions.LayoutPages)]);
        }

        [Test]
        public void Pages_LikeTabs_NeedSectionsToSwitchBetween_ParkTheOthers_AndTheBar()
        {
            var config = Shipped();
            config.card_settings.navigation.layout = CardOptions.LayoutPages;
            var nav = config.card_settings.navigation;
            Assert.AreEqual(CardOptions.LayoutPages, CardLayoutRule.Effective(nav, Model(config, Lamp)), "The Lamp: 8 sections");
            Assert.AreEqual(CardOptions.LayoutScroll, CardLayoutRule.Effective(nav, Model(config, LampMilitary)), "Military: under Show Navigation From");
            Assert.AreEqual(CardOptions.LayoutScroll, CardLayoutRule.Effective(nav, Model(config, LampReligious)), "Religious: the header alone");

            Assert.IsTrue(CardLayoutRule.ParksSections(CardOptions.LayoutPages));
            Assert.IsTrue(CardLayoutRule.ParksSections(CardOptions.LayoutTabs));
            Assert.IsFalse(CardLayoutRule.ParksSections(CardOptions.LayoutScroll));
            Assert.IsFalse(CardLayoutRule.ParksSections(CardOptions.LayoutAccordion));
            Assert.IsTrue(CardLayoutRule.TurnsPages(CardOptions.LayoutPages));
            Assert.IsFalse(CardLayoutRule.TurnsPages(CardOptions.LayoutTabs), "tabs park sections but never turn sideways");
            Assert.IsTrue(CardLayoutRule.ShowsSectionBeforeJump(CardOptions.LayoutPages), "a jump turns to its block's page first");
            Assert.AreEqual(2, CardLayoutRule.SpySection(CardOptions.LayoutPages, 2, 6), "the page shown, whatever the scroll measured");

            config.card_settings.navigation.bar.enabled = false;
            Assert.AreEqual(CardOptions.LayoutScroll, CardLayoutRule.Effective(nav, Model(config, Lamp)), "no bar, no way between pages: scroll");
        }

        [Test]
        public void Tabs_IsUsedOnlyWhereTheCardHasSectionsToSwitchBetween_AndTheAccordionEverywhere()
        {
            var config = Shipped();
            config.card_settings.navigation.layout = CardOptions.LayoutTabs;
            var lamp = Model(config, Lamp);
            Assert.IsTrue(lamp.ShowsNavigation && lamp.Sections.Count >= 2, "precondition: The Lamp shows navigation over several sections");
            Assert.AreEqual(CardOptions.LayoutTabs, CardLayoutRule.Effective(config.card_settings.navigation, lamp));
            var military = Model(config, LampMilitary);
            Assert.IsFalse(military.ShowsNavigation, "precondition: Lamp - Military is under Show Navigation From");
            Assert.AreEqual(CardOptions.LayoutScroll, CardLayoutRule.Effective(config.card_settings.navigation, military));
            Assert.AreEqual(CardOptions.LayoutScroll, CardLayoutRule.Effective(config.card_settings.navigation, Model(config, LampReligious)));
            config.card_settings.navigation.min_blocks = 2;
            var lowered = Model(config, LampMilitary);
            Assert.AreEqual(lowered.Sections.Count >= 2 ? CardOptions.LayoutTabs : CardOptions.LayoutScroll,
                CardLayoutRule.Effective(config.card_settings.navigation, lowered), "rule 2.5.7 decides from its sections (" + lowered.Sections.Count + ")");

            config.card_settings.navigation.layout = CardOptions.LayoutAccordion;
            foreach (string poi in new[] { Lamp, LampMilitary, LampReligious })
                Assert.AreEqual(CardOptions.LayoutAccordion, CardLayoutRule.Effective(config.card_settings.navigation, Model(config, poi)), poi + ": rows need no bar");
        }

        [Test]
        public void TheAccordion_DrawsEveryTargetAsARow_TheWaitingQuestionToo_AndNothingElse()
        {
            var config = Shipped();
            var entries = Stack(config, Lamp);
            Assert.AreEqual(46, entries.Count, "precondition: The Lamp's 46 blocks");
            var scroll = Nav(CardOptions.LayoutScroll);
            Assert.IsFalse(entries.Any(e => CardLayoutRule.ShowsCompact(scroll, e, BlockRegistry.Shared)), "scroll: the shipped blocks are all inline");

            var accordion = Nav(CardOptions.LayoutAccordion);
            var rows = entries.Where(e => CardLayoutRule.ShowsCompact(accordion, e, BlockRegistry.Shared)).Select(e => e.Instance.key).ToList();
            var targets = CardNavModel.Build(entries, BlockRegistry.Shared, config.card_settings, _ => true).Targets;
            Assert.AreEqual(42, targets.Count, "precondition: 41 targets, 42 once the question is revealed");
            CollectionAssert.AreEquivalent(targets, rows, "a row for exactly the targets, the waiting question included");
            CollectionAssert.IsSubsetOf(new[] { "block_44" }, rows, "the true / false question that waits for the reading");
            foreach (string whole in new[] { "block_1", "block_19", "block_15", "block_16" })
                CollectionAssert.DoesNotContain(rows, whole, whole + " stays drawn whole (header, sticky CTA, sources)");

            var expandable = entries.First(e => e.Instance.key == "block_2");
            expandable.Instance.display = CardOptions.DisplayExpandable;
            Assert.IsTrue(CardLayoutRule.ShowsCompact(scroll, expandable, BlockRegistry.Shared));
        }

        [Test]
        public void AJump_ShowsTheSectionFirstInTabs_AndOpensAClosedRowInAnyLayout()
        {
            Assert.IsTrue(CardLayoutRule.ShowsSectionBeforeJump(CardOptions.LayoutTabs));
            Assert.IsFalse(CardLayoutRule.ShowsSectionBeforeJump(CardOptions.LayoutScroll));
            Assert.IsFalse(CardLayoutRule.ShowsSectionBeforeJump(CardOptions.LayoutAccordion));
            Assert.IsTrue(CardLayoutRule.OpensRowBeforeJump(true), "a closed row opens: the visitor jumped there to see the block");
            Assert.IsFalse(CardLayoutRule.OpensRowBeforeJump(false), "a block drawn whole, or a row already open: just the scroll");
        }

        [Test]
        public void TheSpy_NamesTheShownSectionInTabs_AndWhatWasMeasuredElsewhere()
        {
            Assert.AreEqual(3, CardLayoutRule.SpySection(CardOptions.LayoutTabs, 3, 0), "tabs: the section shown, whatever the scroll measured");
            Assert.AreEqual(0, CardLayoutRule.SpySection(CardOptions.LayoutTabs, -1, 0), "tabs with nothing shown yet: the measure");
            Assert.AreEqual(5, CardLayoutRule.SpySection(CardOptions.LayoutScroll, 3, 5));
            Assert.AreEqual(5, CardLayoutRule.SpySection(CardOptions.LayoutAccordion, 3, 5));
            Assert.IsTrue(CardLayoutRule.ShowsWith(-1, 4), "a block of no section (sources, a nav block) shows with every section");
            Assert.IsTrue(CardLayoutRule.ShowsWith(4, 4));
            Assert.IsFalse(CardLayoutRule.ShowsWith(2, 4));
        }

        [Test]
        public void TheBlockSpy_InTabsAndPages_NeverNamesABlockOfASectionSetAside_ButTheShownSectionsFirst()
        {
            foreach (string layout in new[] { CardOptions.LayoutTabs, CardOptions.LayoutPages })
            {
                Assert.AreEqual("block_28", CardLayoutRule.SpyBlock(layout, "block_13", false, "block_28"), layout + ": the measure fell back to the card's first");
                Assert.AreEqual("block_28", CardLayoutRule.SpyBlock(layout, null, false, "block_28"), layout + ": nothing measured");
                Assert.AreEqual("block_37", CardLayoutRule.SpyBlock(layout, "block_37", true, "block_28"), layout + ": a block of the page shown is kept");
                Assert.AreEqual("block_13", CardLayoutRule.SpyBlock(layout, "block_13", false, null), layout + ": with no page shown (none yet) what was measured");
            }
        }

        [Test]
        public void OpenOneAtATime_ClosesTheOthers_OnlyInTheAccordion_AndBackClosesTheLastOpened()
        {
            Assert.IsTrue(CardLayoutRule.OneOpenAtATime(Nav(CardOptions.LayoutAccordion, oneOpen: true)));
            Assert.IsFalse(CardLayoutRule.OneOpenAtATime(Nav(CardOptions.LayoutAccordion, oneOpen: false)), "the default: rows open independently");
            Assert.IsFalse(CardLayoutRule.OneOpenAtATime(Nav(CardOptions.LayoutScroll, oneOpen: true)), "an accordion option: no effect elsewhere");
            Assert.IsFalse(CardLayoutRule.OneOpenAtATime(Nav(CardOptions.LayoutTabs, oneOpen: true)));

            var open = new List<string> { "block_2", "block_9", "block_22" };
            CollectionAssert.AreEqual(new[] { "block_2", "block_9" }, AccordionRule.ClosedByOpening(open, "block_22", oneAtATime: true),
                "every other open row, in the order they were opened");
            CollectionAssert.IsEmpty(AccordionRule.ClosedByOpening(open, "block_22", oneAtATime: false));
            CollectionAssert.IsEmpty(AccordionRule.ClosedByOpening(null, "block_22", oneAtATime: true));
            Assert.AreEqual("block_22", AccordionRule.ClosedByBack(open), "Back closes the row opened last");
            Assert.IsNull(AccordionRule.ClosedByBack(new List<string>()));
        }

        [Test]
        public void AfterARowCloses_ItsHeaderComesBackIfItScrolledOff_AndARowOpenedForItKeepsItsPlace()
        {
            Assert.AreEqual(400f, AccordionRule.OffsetAfterCollapse(400f, 900f), "the header below the top: the stack stays");
            Assert.AreEqual(400f, AccordionRule.OffsetAfterCollapse(400f, 400f), "exactly at the top: stays");
            Assert.AreEqual(250f, AccordionRule.OffsetAfterCollapse(400f, 250f), "scrolled off above: the header back at the top");
            Assert.AreEqual(400f, AccordionRule.OffsetAfterCollapse(400f, float.NaN), "not laid out: nothing moves");

            Assert.AreEqual(100f, AccordionRule.OffsetAfterClosingFor(400f, 200f, 300f, 900f), "300 px removed above the opened row: taken off");
            Assert.AreEqual(0f, AccordionRule.OffsetAfterClosingFor(100f, 50f, 300f, 900f), "never above the stack's top");
            Assert.AreEqual(400f, AccordionRule.OffsetAfterClosingFor(400f, 1200f, 300f, 900f), "a row closed below the opened one moves nothing");
            Assert.AreEqual(400f, AccordionRule.OffsetAfterClosingFor(400f, 200f, 300f, float.NaN), "no opened row measured: nothing moves");
        }

        [Ignore("redesign: the Contents rows' rule (nav_contents); the kept navigation elements' rebuild after the pilot, M12a")]
        [Test]
        public void TheContentsRows_SectionsFirstByDefault_AlwaysForTheCardsOwnBlock_AndEveryBlockWhereAsked()
        {
            var config = Shipped();
            var kind = BuiltInBlocks.NavContents;
            var field = kind.Field(BuiltInBlocks.NavContentsRowsField);
            Assert.IsNotNull(field, "precondition: nav_contents has its Rows field");
            Assert.AreEqual(BlockFieldType.Choice, field.Type);
            Assert.IsTrue(field.LibraryDefault, "a wall default through the Block Library");
            Assert.AreEqual(BuiltInBlocks.NavContentsSectionsFirst, field.ChoiceDefault);

            var authored = new BlockStackBuilder.Entry(new BlockInstanceData { key = "block_90", kind = kind.Key }, kind, BuiltInBlocks.NavContentsList, false);
            Assert.IsTrue(NavContentsRule.SectionsFirst(authored, config.card_settings), "an authored block storing nothing: the default");

            config.card_settings.kinds.Add(new BlockKindSetting
            {
                kind = kind.Key,
                field_defaults = new List<BlockFieldDefault> { new() { key = field.Key, value = BuiltInBlocks.NavContentsEveryBlock } },
            });
            Assert.IsFalse(NavContentsRule.SectionsFirst(authored, config.card_settings), "the wall's Block Library default: Every Block");

            authored.Instance.fields.Add(new BlockFieldValue { key = field.Key, value = BuiltInBlocks.NavContentsSectionsFirst });
            Assert.IsTrue(NavContentsRule.SectionsFirst(authored, config.card_settings), "the block's own Rows wins over the wall's");

            Assert.AreEqual(2, NavContentsRule.ReadCount(new[] { "a", "b", "c" }, k => k != "b"));
            Assert.AreEqual(0, NavContentsRule.ReadCount(null, _ => true));
        }

        [Test]
        public void AtTheEnd_TheSpyNamesTheLastLaidOutSection_NeverAHiddenOne()
        {
            float inf = float.PositiveInfinity;
            var tops = new List<float> { inf, inf, 120f, inf, inf };
            Assert.AreEqual(2, NavScrollRule.CurrentSection(tops, 900f, 1500f, 600f), "at the end of a tabs card showing section 2");
            Assert.AreEqual(4, NavScrollRule.CurrentSection(new List<float> { 0f, 100f, 200f, 300f, 400f }, 900f, 1500f, 600f),
                "every section laid out (scroll): the last, as before");
            Assert.AreEqual(0, NavScrollRule.CurrentSection(new List<float> { 0f, float.NaN }, 900f, 1500f, 600f), "a NaN top counts as not laid out");
        }

        [Ignore("redesign: the Cards openers' words per layout; the kept navigation elements' rebuild after the pilot, M12a")]
        [Test]
        public void TheOpenersWords_PerLayout_TabsDropTheOpenersWords()
        {
            foreach (string layout in CardOptions.Layouts)
            {
                bool tabs = layout == CardOptions.LayoutTabs;
                Assert.AreEqual(!tabs, CardLayoutRule.OpenerShowsWords(layout), layout + ": the opener says its words unless the strip names the section");
            }
            var fallback = CardLayoutRule.Effective(new CardNavigationSettings { layout = CardOptions.LayoutTabs }, null);
            Assert.AreEqual(CardOptions.LayoutScroll, fallback, "precondition: no model, no choice between sections -> scroll");
            Assert.IsTrue(CardLayoutRule.OpenerShowsWords(fallback));
        }
    }
}
