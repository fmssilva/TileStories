using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // BlockStackBuilder, BlockLibraryRule and BlockRegistry (_3.1 section 3): which blocks a POI's card shows, in
    // which order and variant, and why any other is left out. Kinds are registered through the public
    // BlockRegistry API into a registry of the test's own (the extension point an app uses), so the shared
    // registry is never touched. The media blocks the card adds (AddMedia: MD-142, 156; MD-669 the Best of in About after Quick Facts).
    [Category("Card")]
    public class BlockStackBuilderTests
    {
        private sealed class PlainView : IBlockView
        {
            public VisualElement Root { get; } = new();
            public void Bind(BlockInstanceData instance, BlockBindContext context) { }
            public void Unbind() { }
        }

        private static BlockKindDefinition Kind(string key, string family = "about", bool requiredBody = false, BlockFieldDefinition[] fields = null) => new()
        {
            Key = key,
            Family = family,
            Format = CardOptions.FormatRead,
            IconKey = CardIconKeys.Info,
            DisplayName = key,
            Variants = new[] { "plain", "fancy" },
            DefaultVariant = "plain",
            DisplayModes = new[] { CardOptions.DisplayInline },
            Fields = fields ?? new[]
            {
                new BlockFieldDefinition { Key = "title", Type = BlockFieldType.LocalizedText, Required = key == BuiltInBlocks.HeaderKind },
                new BlockFieldDefinition { Key = "body", Type = BlockFieldType.LocalizedLongText, Required = requiredBody },
            },
        };

        private static BlockRegistry Registry()
        {
            var r = new BlockRegistry();
            // - the kinds below name built-in families, so those families must be registered first (_3.2 2.2)
            BuiltInFamilies.Register(r);
            r.Register(Kind(BuiltInBlocks.HeaderKind), () => new PlainView());
            r.Register(Kind("rich_text", requiredBody: true), () => new PlainView());
            r.Register(Kind("fun_fact"), () => new PlainView());
            return r;
        }

        private static BlockInstanceData Block(string key, string kind, string variant = "", string title = null, string body = null)
        {
            var b = new BlockInstanceData { key = key, kind = kind, variant = variant };
            if (title != null) b.fields.Add(new BlockFieldValue { key = "title", text = new List<ScopeCell> { new ScopeCell("en", title) } });
            if (body != null) b.fields.Add(new BlockFieldValue { key = "body", text = new List<ScopeCell> { new ScopeCell("pt", body) } });
            return b;
        }

        private static POIData Poi(params BlockInstanceData[] blocks)
        {
            var poi = new POIData { id = "p", name = PlaceText.Words("North Tower"), summary = PlaceText.Words("Built in 1640.") };
            poi.card.blocks.AddRange(blocks);
            return poi;
        }

        private static List<string> Keys(BlockStackBuilder.Result r) => r.Entries.Select(e => e.Instance.key).ToList();

        [Test]
        public void AnEmptyCard_ShowsOnlyAHeader_MadeFromTheNameAndSummary()
        {
            var r = BlockStackBuilder.Build(Poi(), new CardSettings(), Registry());
            Assert.AreEqual(1, r.Entries.Count);
            var header = r.Entries[0];
            Assert.IsTrue(header.Synthesized);
            Assert.AreEqual(BuiltInBlocks.HeaderKind, header.Definition.Key);
            Assert.AreEqual("plain", header.Variant, "the kind's default variant");
            var read = new BlockFieldReader(header.Instance, new WordAt("pt", "expert"));
            Assert.AreEqual("North Tower", read.Text(BlockStackBuilder.HeaderTitleField), "the name, written in the fallback language, read in any");
            Assert.AreEqual("Built in 1640.", read.Text(BlockStackBuilder.HeaderSubtitleField));
            CollectionAssert.IsEmpty(r.Skipped);
        }

        [Test]
        public void AuthoredBlocks_KeepTheirOrder_AfterTheOneHeader()
        {
            var r = BlockStackBuilder.Build(Poi(Block("block_1", "fun_fact", title: "Did you know"), Block("block_2", "rich_text", body: "Text"),
                Block("block_3", BuiltInBlocks.HeaderKind, title: "Castle")), new CardSettings(), Registry());
            CollectionAssert.AreEqual(new[] { "block_3", "block_1", "block_2" }, Keys(r), "the authored header moves to the top; the rest keep their order");
            Assert.IsFalse(r.Entries[0].Synthesized);
        }

        // What the visitor is shown (ShownRule over the tags): a block for another audience, or past their Depth, is left out and never
        // Skipped (no warning); the author's view (no options) keeps every block
        [Test]
        public void ABlockTheVisitorIsNotShown_IsLeftOut_NeverSkipped_AndTheAuthorSeesItAll()
        {
            var expertOnly = Block("block_1", "fun_fact", title: "For experts");
            expertOnly.tags = new ShownTags { aud = new List<string> { "expert" } };
            var deepOnly = Block("block_2", "fun_fact", title: "Deep");
            deepOnly.tags = new ShownTags { imp = 7 };
            var never = Block("block_3", "fun_fact", title: "Never");
            never.tags = new ShownTags { len = ShownRule.Never };
            var poi = Poi(expertOnly, deepOnly, never, Block("block_4", "fun_fact", title: "Everyone"));

            var fun = BlockStackBuilder.Build(poi, new CardSettings(), Registry(), visitor: new ScopeOptions(lang: "en", audience: "fun", length: "normal"));
            CollectionAssert.AreEqual(new[] { "header", "block_4" }, fun.Entries.Select(e => e.Synthesized ? "header" : e.Instance.key).ToList());
            CollectionAssert.IsEmpty(fun.Skipped, "a block left out for the visitor is no warning");
            var expertDeep = BlockStackBuilder.Build(poi, new CardSettings(), Registry(), visitor: new ScopeOptions(lang: "en", audience: "expert", length: "deep"));
            CollectionAssert.AreEqual(new[] { "block_1", "block_2", "block_4" }, expertDeep.Entries.Where(e => !e.Synthesized).Select(e => e.Instance.key).ToList());
            var author = BlockStackBuilder.Build(poi, new CardSettings(), Registry());
            Assert.AreEqual(4, author.Entries.Count(e => !e.Synthesized), "no options: the author's view, every block (Never too)");
        }

        // The test registry plus two `meta` kinds (Sources and a second one) and one kind of two further families,
        // so Block Order has something to move AND something to group (_3.2 2.3)
        private static BlockRegistry RegistryWithMeta()
        {
            var r = Registry();
            r.Register(Kind("sources", family: BuiltInFamilies.Meta), () => new PlainView());
            r.Register(Kind("credits", family: BuiltInFamilies.Meta), () => new PlainView());
            r.Register(Kind("gallery", family: BuiltInFamilies.Media), () => new PlainView());
            r.Register(Kind("audio_guide", family: BuiltInFamilies.Guides), () => new PlainView());
            return r;
        }

        // Four families interleaved on purpose, with a `meta` block in the MIDDLE: without that, `authored` and
        // `end_families_last` would give the same answer and neither test would prove anything.
        //   block_1 about | block_2 meta | block_3 media | block_4 about | block_5 meta | block_6 guides | block_7 header
        private static POIData PoiWithFamiliesInterleaved() => Poi(
            Block("block_1", "fun_fact"), Block("block_2", "sources"), Block("block_3", "gallery"),
            Block("block_4", "rich_text", body: "Text"), Block("block_5", "credits"), Block("block_6", "audio_guide"),
            Block("block_7", BuiltInBlocks.HeaderKind, title: "Castle"));

        // The settings of a wall that picked one Block Order and changed nothing else
        private static CardSettings With(string blockOrder)
        {
            var s = new CardSettings();
            s.navigation.block_order = blockOrder;
            return s;
        }

        // Where `key` sits in the built stack (for relative-order assertions: never a hard index, 40-testing 4.2.4b)
        private static int At(BlockStackBuilder.Result r, string key)
        {
            int i = Keys(r).ToList().IndexOf(key);
            Assert.GreaterOrEqual(i, 0, "precondition: '" + key + "' is in the stack at all");
            return i;
        }

        [Test]
        public void BlockOrder_ByFamilyIsTheDefault_EndFamiliesLast_MovesEveryAtTheEndFamilyLast_InItsAuthoredOrder()
        {
            Assert.AreEqual(CardOptions.BlockOrderByFamily, new CardSettings().navigation.block_order, "the default of a wall that never set it (DC-04)");
            CollectionAssert.AreEqual(Keys(BlockStackBuilder.Build(PoiWithFamiliesInterleaved(), With(CardOptions.BlockOrderByFamily), RegistryWithMeta())),
                Keys(BlockStackBuilder.Build(PoiWithFamiliesInterleaved(), null, RegistryWithMeta())), "no settings at all = the same default");
            var r = BlockStackBuilder.Build(PoiWithFamiliesInterleaved(), With(CardOptions.BlockOrderEndFamiliesLast), RegistryWithMeta());
            CollectionAssert.AreEqual(new[] { "block_7", "block_1", "block_3", "block_4", "block_6", "block_2", "block_5" }, Keys(r),
                "header first, the content in its authored order, then both meta blocks in the order they were written");
        }

        [Test]
        public void BlockOrder_Authored_ShowsTheBlocksExactlyWhereCardContentPutsThem_HeaderStillFirst()
        {
            var r = BlockStackBuilder.Build(PoiWithFamiliesInterleaved(), With(CardOptions.BlockOrderAuthored), RegistryWithMeta());
            CollectionAssert.AreEqual(new[] { "block_7", "block_1", "block_2", "block_3", "block_4", "block_5", "block_6" }, Keys(r),
                "the authored order, with only the header moved to the top");
        }

        [Test]
        public void BlockOrder_ByFamily_MakesEachFamilyOneContiguousRun_ByItsRegisteredOrder_AuthoredOrderInside()
        {
            var r = BlockStackBuilder.Build(PoiWithFamiliesInterleaved(), With(CardOptions.BlockOrderByFamily), RegistryWithMeta());
            CollectionAssert.AreEquivalent(new[] { "block_7", "block_1", "block_2", "block_3", "block_4", "block_5", "block_6" }, Keys(r),
                "only reordered: no block gained or lost");

            // - relative order only (40-testing 4.2.4b): about(10) < media(20) < guides(30) < meta(90)
            Assert.Less(At(r, "block_1"), At(r, "block_3"), "about before media");
            Assert.Less(At(r, "block_3"), At(r, "block_6"), "media before guides");
            Assert.Less(At(r, "block_6"), At(r, "block_2"), "guides before meta");
            Assert.Less(At(r, "block_1"), At(r, "block_4"), "inside about, the authored order is kept");
            Assert.Less(At(r, "block_2"), At(r, "block_5"), "inside meta, the authored order is kept");
            // - each family is ONE run: nothing of another family sits between a family's first and last block
            Assert.AreEqual(1, At(r, "block_4") - At(r, "block_1"), "the two about blocks are adjacent");
            Assert.AreEqual(1, At(r, "block_5") - At(r, "block_2"), "the two meta blocks are adjacent");
            Assert.AreEqual(At(r, "block_7"), 0, "the header still opens the card");
        }

        [Test]
        public void BlockOrder_AWallsFamiliesRow_PutsAtTheEndOnASecondFamily_AndEndFamiliesLastObeysIt()
        {
            var s = With(CardOptions.BlockOrderEndFamiliesLast);
            // - At The End is a FAMILY fact, not a Sources special case: media closes the card here too
            s.navigation.families.Add(new CardFamilySetting { family = BuiltInFamilies.Media, order = 20, at_end = true });
            var r = BlockStackBuilder.Build(PoiWithFamiliesInterleaved(), s, RegistryWithMeta());
            CollectionAssert.AreEqual(new[] { "block_7", "block_1", "block_4", "block_6", "block_2", "block_3", "block_5" }, Keys(r),
                "the kept blocks in authored order, then the At The End ones (meta and now media) in authored order");

            // - and a row can take At The End OFF a family that has it by default
            var keep = With(CardOptions.BlockOrderEndFamiliesLast);
            keep.navigation.families.Add(new CardFamilySetting { family = BuiltInFamilies.Meta, order = 90, at_end = false });
            CollectionAssert.AreEqual(new[] { "block_7", "block_1", "block_2", "block_3", "block_4", "block_5", "block_6" },
                Keys(BlockStackBuilder.Build(PoiWithFamiliesInterleaved(), keep, RegistryWithMeta())), "nothing is At The End any more");
        }

        // Audit chunk F3: the audit's section 5 called the Families table's At The End box of the `navigation` family meaningless, "a family that is
        // never a target". It is not: At The End orders EVERY block of the family, targets or not, so an authored nav block really moves to the
        // end of the card -- the box stays, and this pins why. On The Lamp's real Residential point (an icon grid, a contents list, rails)
        [Test]
        public void AtTheEndOnTheNavigationFamily_MovesTheAuthoredNavBlocksToTheEndOfTheCard_SoTheBoxIsARealOption()
        {
            var config = ShippedWall.WithFrameworkNavigation();
            var poi = config.pois.Single(p => p.id == "lamp_residential");
            config.card_settings.navigation.block_order = CardOptions.BlockOrderEndFamiliesLast;
            var contents = poi.card.blocks.Single(b => b.kind == BuiltInBlocks.NavContentsKind);
            poi.card.blocks.Remove(contents);
            poi.card.blocks.Insert(0, contents); // its Contents authored first, so blocks of other families follow it
            List<BlockStackBuilder.Entry> Entries() => BlockStackBuilder.Build(poi, config.card_settings, BlockRegistry.Shared, config.pois).Entries;
            bool IsNav(BlockStackBuilder.Entry e) => e.Definition.Family == BuiltInFamilies.Navigation;
            bool ClosesTheCard(BlockStackBuilder.Entry e) => BlockRegistry.Shared.TryGetFamily(e.Definition.Family, out var f) && f.AtEnd;

            var before = Entries();
            Assert.GreaterOrEqual(before.Count(IsNav), 1, "precondition: the point authors a nav block of its own (its Contents)");
            int firstNav = before.FindIndex(IsNav);
            Assert.IsTrue(before.Skip(firstNav).Any(e => !IsNav(e) && !ClosesTheCard(e)),
                "precondition: with the framework's default, blocks of other families follow the first nav block");

            config.card_settings.navigation.families = new List<CardFamilySetting> { new() { family = BuiltInFamilies.Navigation, at_end = true } };
            var after = Entries();
            int firstNavAfter = after.FindIndex(IsNav);
            Assert.AreEqual(before.Count, after.Count, "the same blocks");
            foreach (var e in after.Take(firstNavAfter))
                Assert.IsFalse(IsNav(e), "nothing of the navigation family comes before its first block");
            foreach (var e in after.Where(e => !IsNav(e) && !ClosesTheCard(e)))
                Assert.Less(after.IndexOf(e), firstNavAfter, e.Instance.key + ": every other block now comes before the nav blocks");
        }

        [Test]
        public void BlockOrder_ACardWithNoAtTheEndBlock_IsUntouched_AndASkippedMetaBlockStaysSkipped()
        {
            var plain = Poi(Block("block_1", "fun_fact"), Block("block_2", "rich_text", body: "Text"));
            CollectionAssert.AreEqual(new[] { "", "block_1", "block_2" }, Keys(BlockStackBuilder.Build(plain, new CardSettings(), RegistryWithMeta())));
            var off = With(CardOptions.BlockOrderEndFamiliesLast);
            off.kinds.Add(new BlockKindSetting { kind = "sources", enabled = false });
            var r = BlockStackBuilder.Build(PoiWithFamiliesInterleaved(), off, RegistryWithMeta());
            CollectionAssert.AreEqual(new[] { "block_7", "block_1", "block_3", "block_4", "block_6", "block_5" }, Keys(r),
                "the order runs on what SURVIVED the skip rules");
            Assert.AreEqual(BlockStackBuilder.SkipReason.KindDisabled, r.Skipped.Single().Reason);
        }

        [Test]
        public void ASecondHeader_IsSkipped_WithItsReason()
        {
            var r = BlockStackBuilder.Build(Poi(Block("block_1", BuiltInBlocks.HeaderKind, title: "One"), Block("block_2", BuiltInBlocks.HeaderKind, title: "Two")),
                new CardSettings(), Registry());
            CollectionAssert.AreEqual(new[] { "block_1" }, Keys(r));
            Assert.AreEqual(BlockStackBuilder.SkipReason.ExtraHeader, r.Skipped.Single().Reason);
        }

        [Test]
        public void AnUnknownKind_IsSkipped_AndTheCardStillShows()
        {
            var r = BlockStackBuilder.Build(Poi(Block("block_1", "hologram", title: "x"), Block("block_2", "fun_fact")), new CardSettings(), Registry());
            CollectionAssert.AreEqual(new[] { "", "block_2" }, Keys(r), "synthesized header + the known block");
            Assert.AreEqual("block_1", r.Skipped.Single().Instance.key);
            Assert.AreEqual(BlockStackBuilder.SkipReason.UnknownKind, r.Skipped.Single().Reason);
        }

        [Test]
        public void AKindSwitchedOffInTheBlockLibrary_IsSkipped_ButTheHeaderCannotBe()
        {
            var settings = new CardSettings();
            settings.kinds.Add(new BlockKindSetting { kind = "fun_fact", enabled = false });
            settings.kinds.Add(new BlockKindSetting { kind = BuiltInBlocks.HeaderKind, enabled = false });
            var r = BlockStackBuilder.Build(Poi(Block("block_1", "fun_fact"), Block("block_2", BuiltInBlocks.HeaderKind, title: "Castle")), settings, Registry());
            CollectionAssert.AreEqual(new[] { "block_2" }, Keys(r), "the header is the card's identity: always on");
            Assert.AreEqual(BlockStackBuilder.SkipReason.KindDisabled, r.Skipped.Single().Reason);
            Assert.IsFalse(BlockLibraryRule.IsEnabled(settings, "fun_fact"));
            Assert.IsTrue(BlockLibraryRule.IsEnabled(settings, "rich_text"), "a kind with no row is on");
        }

        [Test]
        public void AnEmptyRequiredField_HidesTheBlock_WithTheFieldNamed()
        {
            var r = BlockStackBuilder.Build(Poi(Block("block_1", "rich_text", body: "  "), Block("block_2", BuiltInBlocks.HeaderKind)),
                new CardSettings(), Registry());
            Assert.AreEqual(2, r.Skipped.Count, "a blank body and a header with no title");
            Assert.IsTrue(r.Skipped.All(s => s.Reason == BlockStackBuilder.SkipReason.MissingRequired));
            CollectionAssert.AreEquivalent(new[] { "body", "title" }, r.Skipped.Select(s => s.FieldKey));
            Assert.IsTrue(r.Entries.Single().Synthesized, "the unusable authored header falls back to name + summary");
        }

        [Test]
        public void AMissingOrUnknownVariant_UsesTheBlockLibraryDefault_ThenTheKindDefault()
        {
            var settings = new CardSettings();
            var r = BlockStackBuilder.Build(Poi(Block("block_1", "fun_fact", "fancy"), Block("block_2", "fun_fact", "neon"), Block("block_3", "fun_fact")), settings, Registry());
            CollectionAssert.AreEqual(new[] { "fancy", "plain", "plain" }, r.Entries.Skip(1).Select(e => e.Variant));

            settings.kinds.Add(new BlockKindSetting { kind = "fun_fact", default_variant = "fancy" });
            r = BlockStackBuilder.Build(Poi(Block("block_2", "fun_fact", "neon")), settings, Registry());
            Assert.AreEqual("fancy", r.Entries[1].Variant, "the Block Library's default");

            settings.kinds[0].default_variant = "gone";
            Assert.AreEqual("plain", BlockLibraryRule.DefaultVariant(settings, Kind("fun_fact")), "a library default the kind lacks falls back to the kind's own");
        }

        [Test]
        public void WithoutAHeaderKindRegistered_NothingIsInvented()
        {
            var r = BlockStackBuilder.Build(Poi(), new CardSettings(), new BlockRegistry());
            CollectionAssert.IsEmpty(r.Entries);
        }

        [Test]
        public void TheRegistry_RefusesABrokenOrDuplicateKind_WithTheReason()
        {
            var r = new BlockRegistry();
            BuiltInFamilies.Register(r);
            r.Register(Kind("fun_fact"), () => new PlainView());
            Assert.Throws<System.ArgumentException>(() => r.Register(Kind("fun_fact"), () => new PlainView()), "a duplicate key");

            var noDefault = Kind("a"); noDefault.DefaultVariant = "gone";
            StringAssert.Contains("default variant", BlockRegistry.Validate(noDefault));
            var dupField = Kind("b", fields: new[] { new BlockFieldDefinition { Key = "x" }, new BlockFieldDefinition { Key = "x" } });
            StringAssert.Contains("two fields", BlockRegistry.Validate(dupField));
            // - the common heading is every kind's: a kind declaring its own "heading" clashes with it (6C)
            var ownHeading = Kind("h", fields: new[] { new BlockFieldDefinition { Key = BlockKindDefinition.HeadingField } });
            StringAssert.Contains("two fields are keyed 'heading'", BlockRegistry.Validate(ownHeading));
            var choice = Kind("c", fields: new[] { new BlockFieldDefinition { Key = "x", Type = BlockFieldType.Choice } });
            StringAssert.Contains("no options", BlockRegistry.Validate(choice));
            var nested = Kind("d", fields: new[] { new BlockFieldDefinition { Key = "rows", Type = BlockFieldType.Items, ItemFields = new[] {
                new BlockFieldDefinition { Key = "inner", Type = BlockFieldType.Items, ItemFields = new[] { new BlockFieldDefinition { Key = "t" } } } } } });
            StringAssert.Contains("cannot nest", BlockRegistry.Validate(nested));
            Assert.IsNull(BlockRegistry.Validate(Kind("e")));

            Assert.IsInstanceOf<PlainView>(r.CreateView("fun_fact"));
            Assert.IsNull(r.CreateView("hologram"));
            CollectionAssert.AreEqual(new[] { "fun_fact" }, r.All.Select(k => k.Key));
        }

        [Test]
        public void AKindWithNothingToShowForThisPoi_IsSkipped_WithItsOwnReason_AndKeptOnceItHasSomething()
        {
            var r = Registry();
            var status = Kind("status");
            status.ShowsFor = (p, _, _, _) => p.has_status;
            status.NotShownForPoiNote = "this point has no status.";
            r.Register(status, () => new PlainView());
            var poi = Poi(Block("block_2", "status"));
            poi.has_status = false;

            var skipped = BlockStackBuilder.Build(poi, new CardSettings(), r).Skipped.Single();
            Assert.AreEqual(BlockStackBuilder.SkipReason.NotForThisPoint, skipped.Reason, "no empty ring for a POI without a status");
            Assert.AreEqual("Not shown: this point has no status.",
                POIEditorToolWindow.CardBlockSkipText(skipped.Reason, null, status.NotShownForPoiNote), "the Editor row says why, in the kind's words");

            poi.has_status = true;
            CollectionAssert.AreEqual(new[] { "", "block_2" }, Keys(BlockStackBuilder.Build(poi, new CardSettings(), r)), "with a status it is shown");
        }

        [Test]
        public void TheBuiltInStatusKind_ShowsOnlyForAPoiWithAStatus()
        {
            Assert.IsFalse(BuiltInBlocks.Status.ShowsFor(new POIData { has_status = false }, null, BuiltInBlocks.StatusRing, null));
            Assert.IsTrue(BuiltInBlocks.Status.ShowsFor(new POIData { has_status = true, status_unknown = true }, null, BuiltInBlocks.StatusRing, null), "unknown is still a status: the question mark");
            Assert.IsFalse(string.IsNullOrWhiteSpace(BuiltInBlocks.Status.NotShownForPoiNote));
        }

        // ---------------- compare_points: a kind that points at another POI ----------------

        [Test]
        public void ACompareBlock_ShowsOnlyWhenBothPointsHaveAStatus_AndTheOtherIsOnTheWall()
        {
            var here = new POIData { id = "north", name = PlaceText.Words("North Tower"), has_status = true };
            var other = new POIData { id = "gate", name = PlaceText.Words("South Gate"), has_status = true };
            var block = new BlockInstanceData { key = "block_2", kind = BuiltInBlocks.ComparePointsKind };
            block.fields.Add(new BlockFieldValue { key = BuiltInBlocks.ComparePointsOtherField, value = "gate" });
            here.card.blocks.Add(block);
            var wall = new List<POIData> { here, other };
            BlockStackBuilder.Result Build(IReadOnlyList<POIData> pois) => BlockStackBuilder.Build(here, new CardSettings(), BlockRegistry.Shared, pois);

            Assert.AreEqual(BuiltInBlocks.ComparePointsKind, Build(wall).Entries.Last().Definition.Key, "both have a status: shown");
            Assert.AreSame(other, BuiltInBlocks.OtherPoi(block, wall));

            other.has_status = false;
            Assert.AreEqual(BlockStackBuilder.SkipReason.NotForThisPoint, Build(wall).Skipped.Single().Reason, "the other point has no status: no half pair");
            other.has_status = true;
            here.has_status = false;
            Assert.AreEqual(BlockStackBuilder.SkipReason.NotForThisPoint, Build(wall).Skipped.Single().Reason, "this point has no status");
            here.has_status = true;
            Assert.AreEqual(BlockStackBuilder.SkipReason.NotForThisPoint, Build(new List<POIData> { here }).Skipped.Single().Reason, "the other point was deleted");
            Assert.AreEqual(BlockStackBuilder.SkipReason.NotForThisPoint, Build(null).Skipped.Single().Reason, "no wall at hand: nothing resolves");

            block.fields.Clear();
            var none = Build(wall).Skipped.Single();
            Assert.AreEqual(BlockStackBuilder.SkipReason.NotForThisPoint, none.Reason, "nothing picked: no other point either (ShowsFor runs first)");
            Assert.IsNull(BuiltInBlocks.OtherPoi(block, wall));
        }

        [Test]
        public void CardTitleOf_IsTheFirstAuthoredHeaderTitle_InTheLanguage_ElseTheName()
        {
            var poi = new POIData { id = "p", name = PlaceText.Words("Lamp - Military") };
            Assert.AreEqual("Lamp - Military", BlockStackBuilder.CardTitleOf(poi, new WordAt("en", "expert")), "no header: the name");
            var header = Block("block_1", BuiltInBlocks.HeaderKind, title: "Castle Keep");
            header.fields[0].text.Add(new ScopeCell("pt", "Torre de Menagem"));
            poi.card.blocks.Add(header);
            Assert.AreEqual("Torre de Menagem", BlockStackBuilder.CardTitleOf(poi, new WordAt("pt", "expert")));
            Assert.AreEqual("", BlockStackBuilder.CardTitleOf(poi, new WordAt("es", "expert")), "a language neither the title nor the name holds: nothing (no other language stands in)");
            poi.name.Add(new ScopeCell("es", "Lámpara"));
            Assert.AreEqual("Lámpara", BlockStackBuilder.CardTitleOf(poi, new WordAt("es", "expert")), "a language the title lacks: the point's name in it");
            Assert.AreEqual("", BlockStackBuilder.CardTitleOf(null, new WordAt("en", "expert")));
        }

        // ---------------- item rows: required sub-fields ----------------

        private static BlockKindDefinition StepsKind() => new()
        {
            Key = "steps",
            Family = "about",
            Format = CardOptions.FormatRead,
            IconKey = CardIconKeys.Info,
            DisplayName = "Steps",
            Variants = new[] { "plain" },
            DefaultVariant = "plain",
            DisplayModes = new[] { CardOptions.DisplayInline },
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = "rows", Type = BlockFieldType.Items, Required = true, ItemFields = new[]
                    {
                        new BlockFieldDefinition { Key = "title", Type = BlockFieldType.LocalizedText, Required = true },
                        new BlockFieldDefinition { Key = "colour", Type = BlockFieldType.Color },
                        new BlockFieldDefinition { Key = "note", Type = BlockFieldType.LocalizedText },
                    },
                },
            },
        };

        private static BlockItemData Row(string title, string colour = null, string note = null)
        {
            var item = new BlockItemData();
            if (title != null) item.fields.Add(new BlockItemFieldValue { key = "title", text = new List<ScopeCell> { new ScopeCell("pt", title) } });
            if (colour != null) item.fields.Add(new BlockItemFieldValue { key = "colour", value = colour });
            if (note != null) item.fields.Add(new BlockItemFieldValue { key = "note", text = new List<ScopeCell> { new ScopeCell("en", note) } });
            return item;
        }

        private static BlockStackBuilder.Result BuildSteps(BlockKindDefinition kind, params BlockItemData[] rows)
        {
            var r = Registry();
            r.Register(kind, () => new PlainView());
            var block = new BlockInstanceData { key = "block_2", kind = kind.Key };
            if (rows != null) block.fields.Add(new BlockFieldValue { key = "rows", items = new List<BlockItemData>(rows) });
            return BlockStackBuilder.Build(Poi(block), new CardSettings(), r);
        }

        [Test]
        public void ARequiredItemsField_WithNoRows_IsMissing_WithRowsButNoneComplete_HasNoCompleteRow_AndOneCompleteRowShowsIt()
        {
            var noField = BuildSteps(StepsKind(), null).Skipped.Single();
            Assert.AreEqual(BlockStackBuilder.SkipReason.MissingRequired, noField.Reason, "no rows at all");
            Assert.AreEqual(BlockStackBuilder.SkipReason.MissingRequired, BuildSteps(StepsKind()).Skipped.Single().Reason, "an empty list too");

            var incomplete = BuildSteps(StepsKind(), Row(null, note: "only a note"), Row("  ")).Skipped.Single();
            Assert.AreEqual(BlockStackBuilder.SkipReason.NoCompleteRow, incomplete.Reason, "rows, but every one lacks its required title");
            Assert.AreEqual("rows", incomplete.FieldKey);

            var shown = BuildSteps(StepsKind(), Row(null), Row("Dig the clay"));
            CollectionAssert.IsEmpty(shown.Skipped, "one complete row is enough: the view leaves out the other");
            Assert.AreEqual("steps", shown.Entries.Last().Definition.Key);

            Assert.IsFalse(BlockFieldReader.ItemIsComplete(Row(null, note: "x"), StepsKind().Field("rows").ItemFields), "the title is required");
            Assert.IsTrue(BlockFieldReader.ItemIsComplete(Row("Fire it"), StepsKind().Field("rows").ItemFields), "an empty optional colour and note are fine");
            Assert.IsTrue(BlockFieldReader.ItemIsComplete(new BlockItemData(), null), "a field with no sub-field definitions: every row counts");
        }

        [Test]
        public void ARequiredColour_ThatIsNotAColour_MakesItsRowIncomplete()
        {
            var kind = StepsKind();
            kind.Field("rows").ItemFields[1].Required = true;
            Assert.AreEqual(BlockStackBuilder.SkipReason.NoCompleteRow, BuildSteps(kind, Row("Cobalt", "#12"), Row("Tin", "white")).Skipped.Single().Reason,
                "'#12' and 'white' are not colours: no complete row");
            CollectionAssert.IsEmpty(BuildSteps(kind, Row("Cobalt", "#12"), Row("Tin", "#F2EEE3")).Skipped, "one real colour");
        }

        [Test]
        public void TryParseColor_AcceptsOnlyTheHexFormsTheEditorWrites()
        {
            Assert.IsTrue(BlockFieldReader.TryParseColor("#1F3F8F", out var c));
            Assert.AreEqual(0x1F / 255f, c.r, 1e-4f);
            Assert.AreEqual(0x3F / 255f, c.g, 1e-4f);
            Assert.AreEqual(0x8F / 255f, c.b, 1e-4f);
            Assert.AreEqual(1f, c.a, "opaque");
            Assert.IsTrue(BlockFieldReader.TryParseColor(" #abc ", out c), "short form, lower case, spaces around");
            Assert.AreEqual(0xAA / 255f, c.r, 1e-4f);
            foreach (string bad in new[] { null, "", "  ", "1F3F8F", "#1F3F8", "#1F3F8FF0", "#GG0000", "red", "#12" })
                Assert.IsFalse(BlockFieldReader.TryParseColor(bad, out _), "'" + bad + "' is not a colour here");
        }

        private static BlockRegistry MediaRegistry()
        {
            var r = Registry();
            r.Register(Kind(BuiltInBlocks.QuickFactsKind), () => new PlainView());
            r.Register(BuiltInBlocks.Gallery, () => new PlainView());
            return r;
        }

        private static TileStories.Media.MediaSet Set(params string[] kinds) => new("poi:p",
            kinds.Select((k, i) => new MediaRecord { id = "m_" + i, kind = k, file = "f" + i + ".png" }).ToList());

        private static POIData MediaPoi(bool facts, string blocks = "")
        {
            var poi = new POIData { id = "p" };
            poi.card.blocks.Add(Block("b_head", BuiltInBlocks.HeaderKind, title: "Ribeira"));
            poi.card.blocks.Add(Block("b_text", "rich_text", body: "words"));
            if (facts) poi.card.blocks.Add(Block("b_facts", BuiltInBlocks.QuickFactsKind));
            poi.card.blocks.Add(Block("b_fun", "fun_fact"));
            poi.media.blocks = blocks;
            return poi;
        }

        private static List<BlockStackBuilder.Entry> WithMedia(POIData poi, TileStories.Media.MediaSet set)
        {
            var registry = MediaRegistry();
            return BlockStackBuilder.AddMedia(BlockStackBuilder.Build(poi, null, registry), poi, set, null, registry).Entries;
        }

        [Test]
        public void TheBestOf_SitsInAbout_RightAfterQuickFacts()
        {
            var entries = WithMedia(MediaPoi(facts: true), Set("animation", "model", "panorama", "picture", "picture"));
            CollectionAssert.AreEqual(new[] { "b_head", "b_text", "b_facts", BlockStackBuilder.MediaMainKey, "b_fun" }, entries.Select(e => e.Instance.key).ToArray());
            var best = entries[3];
            Assert.AreEqual(BuiltInBlocks.GalleryBestOf, best.Variant);
            Assert.AreEqual(BuiltInFamilies.About, best.Family, "the Best of reads as About (MD-669)");
            Assert.IsTrue(best.Synthesized);
        }

        [Test]
        public void WithoutQuickFacts_TheBestOf_SitsRightAfterTheHeader()
        {
            var entries = WithMedia(MediaPoi(facts: false), Set("animation", "model", "panorama", "picture"));
            Assert.AreEqual(BlockStackBuilder.MediaMainKey, entries[1].Instance.key);
        }

        [Test]
        public void None_NoMedia_OrNoSet_AddNothing()
        {
            Assert.IsFalse(WithMedia(MediaPoi(true, TileStories.Media.MediaHighlightsRule.None), Set("animation", "model", "panorama", "picture")).Any(e => e.Synthesized && e.Instance.key != ""));
            Assert.IsFalse(WithMedia(MediaPoi(true), Set()).Any(e => e.Instance.key == BlockStackBuilder.MediaMainKey));
            Assert.IsFalse(WithMedia(MediaPoi(true), null).Any(e => e.Instance.key == BlockStackBuilder.MediaMainKey));
        }

        [Test]
        public void APoorPlace_GetsTheStrip()
        {
            var entries = WithMedia(MediaPoi(true), Set("picture", "picture", "picture"));
            Assert.AreEqual(BuiltInBlocks.GalleryStrip, entries.Single(e => e.Instance.key == BlockStackBuilder.MediaMainKey).Variant);
        }

        [Test]
        public void TwoOfAWowKind_AddTheWowBlock_InAbout_RightAfterTheBestOf()
        {
            var entries = WithMedia(MediaPoi(true), Set("animation", "animation", "model", "picture"));
            CollectionAssert.AreEqual(new[] { "b_head", "b_text", "b_facts", BlockStackBuilder.MediaMainKey, BlockStackBuilder.MediaWowKey + "_animation", "b_fun" },
                entries.Select(e => e.Instance.key).ToArray(), "the wow block follows the Best of (ly_best_c2)");
            var wow = entries[4];
            Assert.AreEqual(BuiltInBlocks.GalleryWow, wow.Variant);
            Assert.AreEqual(BuiltInFamilies.About, wow.Family, "About stays one run");
            Assert.IsTrue(wow.Synthesized);
            Assert.AreEqual("animation", BlockStackBuilder.WowKindOf(wow.Instance));
        }

        // MD-676: the auto Best of (and the wow block) follow the card's Expandable layout: Expandable rows when every authored block that
        // can be Expandable is, else the Gallery's own default (Inline)
        [Test]
        public void TheMediaBlocks_FollowTheCardsDisplay_ExpandableOnlyWhenEveryAuthoredBlockIs()
        {
            var registry = new BlockRegistry();
            BuiltInFamilies.Register(registry);
            registry.Register(Kind(BuiltInBlocks.HeaderKind), () => new PlainView());
            foreach (string kind in new[] { "rich_text", "fun_fact", BuiltInBlocks.QuickFactsKind })
            {
                var k = Kind(kind);
                k.DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable };
                registry.Register(k, () => new PlainView());
            }
            registry.Register(BuiltInBlocks.Gallery, () => new PlainView());
            string DisplayOfBestOf(bool allExpandable)
            {
                var poi = MediaPoi(facts: true);
                foreach (var b in poi.card.blocks)
                    if (b.kind != BuiltInBlocks.HeaderKind && (allExpandable || b.kind != "fun_fact")) b.display = CardOptions.DisplayExpandable;
                var entries = BlockStackBuilder.AddMedia(BlockStackBuilder.Build(poi, null, registry), poi,
                    Set("animation", "animation", "model", "picture"), null, registry).Entries;
                var best = entries.Single(e => e.Instance.key == BlockStackBuilder.MediaMainKey);
                var wow = entries.Single(e => e.Instance.key == BlockStackBuilder.MediaWowKey + "_animation");
                Assert.AreEqual(best.Instance.display, wow.Instance.display, "the wow block follows the Best of");
                return BlockDisplayRule.Resolve(best.Definition, best.Instance.display);
            }
            Assert.AreEqual(CardOptions.DisplayExpandable, DisplayOfBestOf(true), "every authored block Expandable: one more row like the others");
            Assert.AreEqual(CardOptions.DisplayInline, DisplayOfBestOf(false), "one authored block Inline: the Gallery's own default");
        }
    }
}
