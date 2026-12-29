using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Tests;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // CardNavModel (_3.2 step 2, section 4.1) on the SHIPPED LivingRoom wall, through the REAL BlockStackBuilder and the shared
    // registry (framework + the app's kind): The Lamp reproduces section 4.4's worked example exactly, the short fixtures get no
    // navigation, an app family takes its own section where its Order says, a Show After Reading block joins once revealed (the
    [Category("Card")]
    public class CardNavModelTests
    {
        private sealed class PlainView : IBlockView
        {
            public VisualElement Root { get; } = new();
            public void Bind(BlockInstanceData instance, BlockBindContext context) { }
            public void Unbind() { }
        }

        private const string Lamp = "lamp";
        private const string LampMilitary = "lamp_military";
        private const string LampReligious = "lamp_religious";

        private static WallConfigData Shipped() =>
            TestWall.Load();

        private static WallConfigData ShippedByFamily()
        {
            var config = Shipped();
            config.card_settings.navigation.block_order = CardOptions.BlockOrderByFamily;
            return config;
        }

        private static List<BlockStackBuilder.Entry> Stack(WallConfigData config, string poiId, BlockRegistry registry = null) =>
            BlockStackBuilder.Build(config.pois.Single(p => p.id == poiId), config.card_settings, registry ?? BlockRegistry.Shared, config.pois).Entries;

        private static CardNavModel Model(WallConfigData config, string poiId, Func<string, bool> isRevealed = null) =>
            CardNavModel.Build(Stack(config, poiId), BlockRegistry.Shared, config.card_settings, isRevealed);

        private static IEnumerable<string> Keys(IEnumerable<CardNavModel.Section> sections) => sections.Select(s => s.Key);

        private static IEnumerable<string> AllTargets(CardNavModel model) => model.Sections.SelectMany(s => s.Targets);

        [OneTimeSetUp]
        public void TheAppsKindIsRegistered()
        {
            Assert.IsTrue(BlockRegistry.Shared.TryGet("size_comparison", out _),
                "precondition: the LivingRoom app registers size_comparison in Edit Mode, so The Lamp's blocks all build");
        }

        [Test]
        public void TheLamp_GroupedByFamily_ReproducesTheWorkedExampleExactly()
        {
            var config = ShippedByFamily();
            var entries = Stack(config, Lamp);
            Assert.AreEqual(47, entries.Count, "precondition: The Lamp's 61 authored blocks less its 14 retired media blocks survive the builder");

            var model = CardNavModel.Build(entries, BlockRegistry.Shared, config.card_settings);
            Assert.AreEqual(CardOptions.GroupByFamily, model.GroupBy, "family is the default grouping");
            Assert.AreEqual(42, model.TargetCount);
            CollectionAssert.AreEqual(new[]
            {
                BuiltInFamilies.About, BuiltInFamilies.Stories, BuiltInFamilies.Media, BuiltInFamilies.Play, BuiltInFamilies.Visit,
            }, Keys(model.Sections), "5 sections in the families' order (by_family: the stack's order IS the family order)");
            CollectionAssert.AreEqual(new[] { 18, 7, 1, 6, 10 }, model.Sections.Select(s => s.Count), "Media = the guide alone; Games = play 4 + community 2; Visit = visit 7 + AR 3");
            Assert.AreEqual(42, model.Sections.Sum(s => s.Count), "the counts add up to the targets");
            Assert.IsTrue(model.ShowsNavigation, "42 targets >= Show Navigation From");

            var excluded = entries.Select(e => e.Instance.key).Except(AllTargets(model)).ToList();
            CollectionAssert.AreEquivalent(new[]
            {
                "block_1",
                "block_19",
                "block_15", "block_16",
                "block_44",
            }, excluded);
            Assert.AreEqual(42, AllTargets(model).Distinct().Count(), "no block is a target twice");
            CollectionAssert.DoesNotContain(Keys(model.Sections), BuiltInFamilies.Meta, "meta is no section at all");

            CollectionAssert.DoesNotContain(Keys(model.Sections), BuiltInFamilies.Guides, "the guide is part of Media");
            Assert.AreEqual("block_55", model.Sections.Single(s => s.Key == BuiltInFamilies.Media).DirectTarget, "Media's one target: straight to the guide");
            Assert.IsTrue(model.Sections.Where(s => s.Key != BuiltInFamilies.Media).All(s => s.DirectTarget == null), "a section of several targets offers a choice");

            foreach (var section in model.Sections)
            {
                Assert.IsTrue(BlockRegistry.Shared.TryGetFamily(section.Key, out var family));
                Assert.AreEqual(family.LabelKey, section.LabelKey, section.Key + "'s label is its family's");
            }
        }

        [Test]
        public void TheLamp_EachSectionsKindsHoldItsTargets_AndAOneBlockKindSkipsTheThirdLevel()
        {
            var model = Model(ShippedByFamily(), Lamp);
            foreach (var section in model.Sections)
            {
                CollectionAssert.AreEquivalent(section.Targets, section.Kinds.SelectMany(k => k.Targets), section.Key + ": its kinds hold exactly its targets");
                Assert.AreEqual(section.Kinds.Count, section.Kinds.Select(k => k.Key).Distinct().Count(), section.Key + ": a kind appears once");
                foreach (var kind in section.Kinds)
                    Assert.AreEqual(kind.Targets.Count == 1 ? kind.Targets[0] : null, kind.DirectTarget, section.Key + "/" + kind.Key);
            }

            var about = model.Sections.Single(s => s.Key == BuiltInFamilies.About);
            var rich = about.Kinds.Single(k => k.Key == BuiltInBlocks.RichTextKind);
            Assert.AreEqual(4, rich.Targets.Count, "precondition: The Lamp has four rich_text blocks");
            Assert.IsNull(rich.DirectTarget, "four blocks: the kind opens its list (L3)");
            Assert.AreEqual("block_20", about.Kinds.Single(k => k.Key == BuiltInBlocks.ProcessStepsKind).DirectTarget, "one block: straight to it");

            var appKind = about.Kinds.Single(k => k.Key == "size_comparison");
            CollectionAssert.AreEqual(new[] { "block_53" }, appKind.Targets);
        }

        [Test]
        public void TheLampInTheDefaultBlockOrder_HasTheSameTargets_AndItsSectionsFollowWhatTheVisitorScrolls()
        {
            var config = ShippedEndFamiliesLast();
            var entries = Stack(config, Lamp);
            var model = CardNavModel.Build(entries, BlockRegistry.Shared, config.card_settings);
            var byFamily = Model(ShippedByFamily(), Lamp);

            CollectionAssert.AreEquivalent(AllTargets(byFamily), AllTargets(model), "Block Order moves blocks, it never adds or drops a target");
            CollectionAssert.AreNotEqual(Keys(byFamily.Sections), Keys(model.Sections),
                "precondition (not vacuous): in the authored order the families interleave, so the section order really differs");

            var at = entries.Select((e, i) => (e.Instance.key, i)).ToDictionary(p => p.key, p => p.i);
            for (int s = 1; s < model.Sections.Count; s++)
                Assert.Less(at[model.Sections[s - 1].Targets[0]], at[model.Sections[s].Targets[0]],
                    "section " + s + " (" + model.Sections[s].Key + ") starts further down the stack than the one before it");
            foreach (var section in model.Sections)
                for (int t = 1; t < section.Targets.Count; t++)
                    Assert.Less(at[section.Targets[t - 1]], at[section.Targets[t]], section.Key + ": targets in the stack's order");
        }

        [Test]
        public void GroupByFormat_RegroupsTheSameTargets_NoneLost_EachUnderItsKindsFormat()
        {
            var config = ShippedByFamily();
            var byFamily = Model(config, Lamp);
            config.card_settings.navigation.group_by = CardOptions.GroupByFormat;
            var entries = Stack(config, Lamp);
            var byFormat = CardNavModel.Build(entries, BlockRegistry.Shared, config.card_settings);

            Assert.AreEqual(CardOptions.GroupByFormat, byFormat.GroupBy);
            CollectionAssert.AreEquivalent(AllTargets(byFamily), AllTargets(byFormat), "the identical multiset of 42 targets");
            Assert.AreEqual(byFamily.TargetCount, byFormat.TargetCount);
            Assert.AreEqual(byFamily.ShowsNavigation, byFormat.ShowsNavigation, "the pivot never changes whether the card has navigation");
            Assert.AreEqual(5, byFormat.Sections.Count, "precondition (not vacuous): The Lamp has a block of five of the six formats (no Watch: its videos are retired)");

            var kindOf = entries.ToDictionary(e => e.Instance.key, e => e.Definition);
            foreach (var section in byFormat.Sections)
            {
                CollectionAssert.Contains(CardOptions.Formats, section.Key);
                Assert.Greater(section.Count, 0, "no empty section");
                foreach (string target in section.Targets)
                    Assert.AreEqual(section.Key, kindOf[target].Format, target + " sits under its kind's format");
                CollectionAssert.Contains(CardStrings.Keys.All, section.LabelKey, section.Key + ": labelled by a CardStrings key");
            }
            Assert.AreEqual(byFormat.Sections.Count, byFormat.Sections.Select(s => s.LabelKey).Distinct().Count(), "one label per format");
            CollectionAssert.DoesNotContain(Keys(byFormat.Sections), CardOptions.FormatWatch, "no Watch section: no block of that format is left");
            Assert.AreEqual(CardStrings.Keys.FormatListen, byFormat.Sections.Single(s => s.Key == CardOptions.FormatListen).LabelKey);
            CollectionAssert.AreEqual(new[] { "block_55" }, byFormat.Sections.Single(s => s.Key == CardOptions.FormatListen).Targets, "The Lamp's audio guide");

            config.card_settings.navigation.group_by = "Format";
            Assert.AreEqual(CardOptions.GroupByFamily, CardNavModel.Build(entries, BlockRegistry.Shared, config.card_settings).GroupBy,
                "a value that is not exactly 'format' falls back to the family default");
        }

        [Test]
        public void AShowAfterReadingBlock_IsNoTargetUntilRevealed_AndTheModelRebuiltAfterTheRevealGainsIt()
        {
            var config = ShippedByFamily();
            var state = new CardLocalState(new MemoryCardStateStore(), config.wall_id);
            Func<string, bool> seen = key => state.Seen(Lamp, key);
            var gated = Stack(config, Lamp).Single(e => e.Instance.key == "block_44");
            Assert.IsTrue(new BlockFieldReader(gated.Instance, WordAt.Author).Flag(BuiltInBlocks.KnowledgeCheckShowAfterViewedField),
                "precondition: block_44 has Show After Reading on");

            var before = Model(config, Lamp, seen);
            Assert.AreEqual(42, before.TargetCount);
            Assert.AreEqual(6, before.Sections.Single(s => s.Key == BuiltInFamilies.Play).Count, "Games: play 4 + community 2 (DC-16)");

            state.MarkSeen(LampMilitary, "block_44");
            Assert.AreEqual(42, Model(config, Lamp, seen).TargetCount, "a reveal on ANOTHER point is not this card's");

            state.MarkSeen(Lamp, "block_44");
            var after = Model(config, Lamp, seen);
            Assert.AreEqual(43, after.TargetCount);
            CollectionAssert.AreEqual(new[] { "block_44" }, AllTargets(after).Except(AllTargets(before)), "the revealed block, and only it, joined");
            var play = after.Sections.Single(s => s.Key == BuiltInFamilies.Play);
            CollectionAssert.AreEqual(new[] { "block_43", "block_44", "block_45", "block_48", "block_49", "block_46", "block_47" }, play.Targets,
                "Games has 7 targets, the revealed one in its place in the stack, Community's after Play's");
            CollectionAssert.AreEqual(new[] { "block_43", "block_44", "block_45" },
                play.Kinds.Single(k => k.Key == BuiltInBlocks.KnowledgeCheckKind).Targets);
        }

        [Test]
        public void LampMilitary_HasThreeTargets_BelowShowNavigationFrom_SoNoNavigation_ItsGuideInMedia()
        {
            var config = Shipped();
            var entries = Stack(config, LampMilitary);
            Assert.AreEqual(4, entries.Count, "precondition: its four blocks build (its gallery and zoom picture are retired)");

            var model = CardNavModel.Build(entries, BlockRegistry.Shared, config.card_settings);
            CollectionAssert.AreEquivalent(new[] { "block_2", "block_3", "block_5" }, AllTargets(model));
            Assert.AreEqual(3, model.TargetCount);
            Assert.IsFalse(model.ShowsNavigation, "3 targets, under Show Navigation From: the card scrolls, no navigation element");
            CollectionAssert.AreEqual(new[] { BuiltInFamilies.About, BuiltInFamilies.Media }, Keys(model.Sections));
            CollectionAssert.AreEqual(new[] { 2, 1 }, model.Sections.Select(s => s.Count), "the guide joins Media (DC-16)");
        }

        [Test]
        public void LampReligious_OnlyItsHeader_HasNoTargetNoSectionAndNoNavigation()
        {
            var config = Shipped();
            var entries = Stack(config, LampReligious);
            Assert.AreEqual(1, entries.Count, "precondition: the header alone");
            var model = CardNavModel.Build(entries, BlockRegistry.Shared, config.card_settings);
            Assert.AreEqual(0, model.TargetCount);
            CollectionAssert.IsEmpty(model.Sections);
            CollectionAssert.IsEmpty(model.BarSections);
            CollectionAssert.IsEmpty(model.MoreSections);
            Assert.IsFalse(model.ShowsNavigation);
            Assert.IsFalse(CardNavModel.Build(null, BlockRegistry.Shared, null).ShowsNavigation, "no stack at all: an empty model, never a throw");
        }

        private static BlockRegistry PlainCopyOfTheSharedRegistry()
        {
            var plain = new BlockRegistry();
            foreach (var kind in BlockRegistry.Shared.Ordered)
            {
                if (!plain.TryGetFamily(kind.Family, out _) && BlockRegistry.Shared.TryGetFamily(kind.Family, out var family)) plain.RegisterFamily(family);
                plain.Register(kind, () => new PlainView());
            }
            return plain;
        }

        [Test]
        public void TheStackAndTheModel_AnswerAWaitingBlockWithOneCall_BeforeAndAfterItsReveal()
        {
            var config = ShippedByFamily();
            var registry = PlainCopyOfTheSharedRegistry();
            var lamp = config.pois.Single(p => p.id == Lamp);
            var entries = BlockStackBuilder.Build(lamp, config.card_settings, registry, config.pois).Entries;
            var gated = entries.Single(e => e.Instance.key == "block_44");
            var state = new CardLocalState(new MemoryCardStateStore(), config.wall_id);
            var stack = new BlockStackView(new VisualElement(), new VisualElement(), registry);

            foreach (bool revealed in new[] { false, true })
            {
                if (revealed) state.MarkSeen(Lamp, "block_44");
                stack.Bind(entries, new BlockBindContext { Poi = lamp, Settings = config.card_settings, State = state, Language = "en" });
                var model = CardNavModel.Build(entries, registry, config.card_settings, stack.IsRevealed);
                string when = revealed ? "after its reveal" : "before its reveal";

                bool waits = NavOntologyRule.WaitsToBeRevealed(gated, stack.IsRevealed);
                Assert.AreEqual(!revealed, waits, "precondition, " + when + ": block_44 (Show After Reading) waits exactly until it is revealed");
                Assert.AreEqual(waits, stack.SlotOfBlock("block_44").style.display.value == DisplayStyle.None, when + ": the stack hides it on that answer");
                Assert.AreEqual(!waits, AllTargets(model).Contains("block_44"), when + ": the model leaves it out on that same answer");
                bool sticky = NavBarRule.StickyActionShown(config.card_settings.navigation);
                foreach (var entry in entries.Where(e => (sticky || !e.Definition.IsFooter(e.Variant))))
                    Assert.AreEqual(NavOntologyRule.WaitsToBeRevealed(entry, stack.IsRevealed),
                        stack.SlotOfBlock(entry.Instance.key).style.display.value == DisplayStyle.None, when + ": every slot, " + entry.Instance.key);
            }
        }

        [Test]
        public void AnAppFamilyAndItsKind_GetTheirOwnSection_WhereTheFamilysOrderPutsIt_LabelledByTheAppsKey()
        {
            var registry = new BlockRegistry();
            BuiltInBlocks.Register(registry);
            registry.RegisterFamily(new FamilyDefinition { Key = "workshop", Order = 45, LabelKey = "app_family_workshop" });
            registry.Register(new BlockKindDefinition
            {
                Key = "workshop_note", Family = "workshop", Format = CardOptions.FormatRead, IconKey = CardIconKeys.Book, DisplayName = "Workshop note",
                Variants = new[] { "plain" }, DefaultVariant = "plain", DisplayModes = new[] { CardOptions.DisplayInline },
            }, () => new PlainView());

            var config = ShippedByFamily();
            var lamp = config.pois.Single(p => p.id == Lamp);
            lamp.card.blocks.Insert(3, new BlockInstanceData { key = "block_app_1", kind = "workshop_note" });
            lamp.card.blocks.Insert(8, new BlockInstanceData { key = "block_app_2", kind = "workshop_note" });

            var model = CardNavModel.Build(Stack(config, Lamp, registry), registry, config.card_settings);
            var keys = Keys(model.Sections).ToList();
            var workshop = model.Sections.Single(s => s.Key == "workshop");
            CollectionAssert.AreEqual(new[] { "block_app_1", "block_app_2" }, workshop.Targets);
            CollectionAssert.AreEqual(new[] { "workshop_note" }, workshop.Kinds.Select(k => k.Key));
            Assert.AreEqual("app_family_workshop", workshop.LabelKey, "the app's own label key");
            Assert.AreEqual(keys.IndexOf(BuiltInFamilies.Media) + 1, keys.IndexOf("workshop"), "right after Media (30, with the guide 40 in it)");
            Assert.AreEqual(keys.IndexOf("workshop") + 1, keys.IndexOf(BuiltInFamilies.Play), "right before Play (60)");
        }

        [TestCase(LampMilitary, 3, true), TestCase(LampMilitary, 4, false), TestCase(LampMilitary, 8, false)]
        [TestCase(Lamp, 30, true), TestCase(Lamp, 57, true), TestCase(Lamp, 100, true)]
        [TestCase(LampReligious, 0, false), TestCase(LampReligious, 2, false)]
        public void ShowNavigationFrom_TurnsTheNavigationOnExactlyAtItsCount(string poiId, int minBlocks, bool shows)
        {
            var config = Shipped();
            config.card_settings.navigation.min_blocks = minBlocks;
            Assert.AreEqual(shows, Model(config, poiId).ShowsNavigation, poiId + " with Show Navigation From " + minBlocks);
        }

        [TestCase(4, 3), TestCase(3, 2), TestCase(0, 2)]
        public void BarSlots_TurnTheLastSlotIntoMore_ListingExactlyTheOverflowSections(int maxSlots, int inBar)
        {
            var config = ShippedByFamily();
            config.card_settings.navigation.max_slots = maxSlots;
            var model = Model(config, Lamp);
            Assert.AreEqual(5, model.Sections.Count, "precondition: more sections than these bars hold");

            CollectionAssert.AreEqual(Keys(model.Sections.Take(inBar)), Keys(model.BarSections), "the first sections fill the bar");
            CollectionAssert.AreEqual(Keys(model.Sections.Skip(inBar)), Keys(model.MoreSections), "More lists exactly the others, in order");
            if (maxSlots == 4)
                CollectionAssert.AreEqual(new[] { BuiltInFamilies.Play, BuiltInFamilies.Visit },
                    Keys(model.MoreSections), "4 slots: About, Stories, Media + More");
        }

        [Test]
        public void BarSlots_WithEverySectionFitting_ShowAllAndNoMore()
        {
            var config = ShippedByFamily();
            foreach (string kind in new[] { BuiltInBlocks.ShowOnWallKind, BuiltInBlocks.PlaceInArKind, BuiltInBlocks.KnowledgeCheckKind,
                         BuiltInBlocks.PollKind, BuiltInBlocks.CollectKind, BuiltInBlocks.FeedbackKind })
                config.card_settings.kinds.Add(new BlockKindSetting { kind = kind, enabled = false });
            var whole = Model(ShippedByFamily(), Lamp);
            Assert.AreEqual(5, whole.Sections.Count, "precondition: About, Stories, Media, Games, Visit");
            CollectionAssert.AreEqual(Keys(whole.Sections), Keys(whole.BarSections), "5 sections in the default 5 slots");
            CollectionAssert.IsEmpty(whole.MoreSections, "no More");
            var model = Model(config, Lamp);
            Assert.AreEqual(4, model.Sections.Count, "precondition: About, Stories, Media (the guide in it), Visit");
            CollectionAssert.AreEqual(Keys(model.Sections), Keys(model.BarSections), "4 sections in 5 slots");
            CollectionAssert.IsEmpty(model.MoreSections, "nothing overflows, so no More slot");

            var military = Model(config, LampMilitary);
            CollectionAssert.AreEqual(Keys(military.Sections), Keys(military.BarSections), "2 sections always fit");
            CollectionAssert.IsEmpty(military.MoreSections);
        }

        private static WallConfigData ShippedEndFamiliesLast()
        {
            var config = Shipped();
            config.card_settings.navigation.block_order = CardOptions.BlockOrderEndFamiliesLast;
            return config;
        }

        private static List<(int Section, string First)> RunsByHand(CardNavModel model)
        {
            var runs = new List<(int, string)>();
            int previous = -1;
            foreach (string target in model.Targets)
            {
                int section = model.SectionOf(target);
                if (section != previous) runs.Add((section, target));
                previous = section;
            }
            return runs;
        }

        private static List<string> RunKeys(CardNavModel model) => model.Runs.Select(r => model.Sections[r.Section].Key).ToList();

        [Test]
        public void TheLamp_AtTheAuthoredOrder_IsCutIntoRuns_AFamilyThatComesBackHasARunPerStretch()
        {
            var model = Model(ShippedEndFamiliesLast(), Lamp);
            CollectionAssert.AreEqual(RunsByHand(model), model.Runs.Select(r => (r.Section, r.FirstTarget)).ToList(), "the runs are the targets cut where the section changes");
            for (int i = 1; i < model.Runs.Count; i++)
                Assert.AreNotEqual(model.Runs[i - 1].Section, model.Runs[i].Section, "runs " + (i - 1) + " and " + i + ": two neighbours are two sections");
            var keys = RunKeys(model);
            Assert.Greater(model.Runs.Count, model.Sections.Count, "precondition: interleaved -- more runs than sections");
            CollectionAssert.AreEqual(new[] { "about", "stories", "visit", "play", "stories", "visit", "about", "media", "about", "visit" }, keys,
                "the authored order, section by section");
            CollectionAssert.AreEqual(new[] { "block_28", "block_51", "block_62" }, model.Runs.Where((r, i) => keys[i] == "visit").Select(r => r.FirstTarget),
                "Visit's runs start at its practical info, its show-on-wall blocks (AR reads as Visit) and its place in AR");
            CollectionAssert.AreEqual(new[] { "block_55" }, model.Runs.Where((r, i) => keys[i] == "media").Select(r => r.FirstTarget), "Media: the audio player alone");
            CollectionAssert.AreEqual(new[] { "block_13", "block_53", "block_17" }, model.Runs.Where((r, i) => keys[i] == "about").Select(r => r.FirstTarget),
                "About's at its status, its size comparison and its actions, the guide between the last two");
            for (int s = 0; s < model.Sections.Count; s++)
                Assert.AreEqual(model.Sections[s].Targets[0], model.Runs.First(r => r.Section == s).FirstTarget, model.Sections[s].Key + ": its first target opens its first run");
        }

        [Test]
        public void AtTheAuthoredOrder_OneAboutBlockAuthoredAfterMedia_OpensAboutAgain()
        {
            var config = ShippedEndFamiliesLast();
            var golden = config.pois.Single(p => p.id == ReferenceCard.Golden);
            var fun = golden.card.blocks.Single(b => b.key == ReferenceCard.BlockOf(BuiltInBlocks.FunFactKind));
            golden.card.blocks.Remove(fun);
            golden.card.blocks.Insert(golden.card.blocks.FindIndex(b => b.key == ReferenceCard.BlockOf(BuiltInBlocks.AudioGuideKind)) + 1, fun);
            var model = Model(config, ReferenceCard.Golden);
            var keys = RunKeys(model);
            Assert.AreEqual(2, keys.Count(k => k == "about"), "About: its facts and story, then the fun fact after the audio guide");
            Assert.AreEqual(fun.key, model.Runs.Where((r, i) => keys[i] == "about").Last().FirstTarget, "the second About run is the fun fact");
            Assert.AreEqual("media", keys[keys.LastIndexOf("about") - 1], "right after Media");
        }

        [Test]
        public void ByFamily_EverySectionIsOneRun_RunIIsSectionIAtItsFirstTarget([Values("lamp", "painting")] string poi)
        {
            var model = Model(ShippedByFamily(), poi);
            Assert.Greater(model.Sections.Count, 3, "precondition: " + poi + " has several sections");
            Assert.AreEqual(model.Sections.Count, model.Runs.Count, poi + ": one run per section");
            for (int i = 0; i < model.Runs.Count; i++)
            {
                Assert.AreEqual(i, model.Runs[i].Section, poi + " run " + i + ": section " + i);
                Assert.AreEqual(model.Sections[i].Targets[0], model.Runs[i].FirstTarget, poi + " run " + i + ": at its section's first target");
            }
        }

        [Test]
        public void TheBarsActions_AreTheGuideByDefault_ResolvedInTheCardsScope()
        {
            var config = ShippedByFamily();
            var entries = Stack(config, Lamp);
            var registry = new ActionRegistry();
            int runs = 0;
            registry.Register(new ActionDef(CardNavBarSettings.GuideAction, "Guide", "guide", "main_bar_guide", c => { runs++; return true; },
                scopes: new[] { ActionScope.App, ActionScope.Card }));
            registry.Register(new ActionDef("save", "Save", "heart", "tap_save", c => true, scopes: new[] { ActionScope.App }));
            var ctx = new ActionContext { Place = Lamp, Host = "card" };

            var model = CardNavModel.Build(entries, BlockRegistry.Shared, config.card_settings, null, registry, ctx);
            CollectionAssert.AreEqual(new[] { CardNavBarSettings.GuideAction }, model.Actions.Select(a => a.Action), "the Guide item, first");
            Assert.AreEqual(5, model.Sections.Count, "the groups follow it");

            config.card_settings.navigation.bar.actions.Add(new ItemRef("save"));
            model = CardNavModel.Build(entries, BlockRegistry.Shared, config.card_settings, null, registry, ctx);
            CollectionAssert.AreEqual(new[] { CardNavBarSettings.GuideAction }, model.Actions.Select(a => a.Action), "Save is not a card action: dropped");

            CollectionAssert.IsEmpty(CardNavModel.Build(entries, BlockRegistry.Shared, config.card_settings).Actions, "no registry: no actions");
            Assert.IsTrue(registry.Run(model.Actions[0].Action, ctx));
            Assert.AreEqual(1, runs, "the item runs its action");
        }
    }
}
