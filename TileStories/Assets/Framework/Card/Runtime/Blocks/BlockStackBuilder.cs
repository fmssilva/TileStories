using System.Collections.Generic;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;
using System.Linq;

namespace TileStories.Card
{
    // What a POI's card WILL show (_3.1 section 3), as one pure rule so "why is block X missing?" is a unit test,
    // not a debug session. In authored order, each instance is kept or skipped with its reason:
    //   - an unknown kind (not registered)            -> skipped (UnknownKind)
    //   - a kind switched off in the Block Library    -> skipped (KindDisabled)
    //   - a kind with nothing to show for this POI    -> skipped (NotForThisPoint, BlockKindDefinition.ShowsFor)
    //   - a required field with nothing in it         -> skipped (MissingRequired)
    //   - a required Items field with no complete row -> skipped (NoCompleteRow, BlockFieldReader.ItemIsComplete)
    //   - a required Elements Page with no complete row -> skipped (NoCompleteRow, ElementValidation.RowIsComplete)
    //   - a required Asset whose path MediaPathRule refuses (outside the media folder, wrong file type)
    //                                                 -> skipped (InvalidMedia)
    //   - a second header                             -> skipped (ExtraHeader)
    //   - a variant the kind does not have (or none)  -> kept, with the Block Library's default variant
    // The stack always starts with ONE header: the first authored header (moved to the top), else one made from
    // the POI's name and summary -- so a POI with no card still gets a card, with zero authoring. What follows is
    // ordered by the wall's Block Order (_3.2 section 2.3, Detail Card > Navigation), applied after the skip rules:
    // authored, end_families_last (the At The End families, Sources among them, close the card) or by_family (the default, DC-04:
    // each family one contiguous run, by its effective order -- Sources, last of them, still close the card).
    // Given the place's media set (AddMedia, after Build), the card adds what MediaHighlightsRule.Blocks says, as synthesized Gallery blocks (MD-142, 156):
    // the Best of (or the poor strip) in About right after Quick Facts, else right after the header (MD-669, the prints); the wow block
    // in About right after the Best of (ly_best_c2). Both are in no config and never Skipped; an Entry's Family is its kind's unless
    // the stack names another (both in About); a wow block's key names its kind (WowKindOf). They follow the card's display (MD-676):
    // when every authored block that can be Expandable is, they are Expandable rows too (MediaDisplayOf).
    public static class BlockStackBuilder
    {
        public enum SkipReason { UnknownKind, KindDisabled, NotForThisPoint, MissingRequired, NoCompleteRow, InvalidMedia, ExtraHeader }

        public readonly struct Entry
        {
            public readonly BlockInstanceData Instance;
            public readonly BlockKindDefinition Definition;
            public readonly string Variant;
            // True for a block that is in no config: the header made from name + summary, a block Auto Nav Block inserted, a media block
            public readonly bool Synthesized;
            public string Family => _family ?? Definition?.Family;
            private readonly string _family;

            public Entry(BlockInstanceData instance, BlockKindDefinition definition, string variant, bool synthesized, string family = null)
            {
                Instance = instance;
                Definition = definition;
                Variant = variant;
                Synthesized = synthesized;
                _family = family;
            }
        }

        public readonly struct Skipped
        {
            public readonly BlockInstanceData Instance;
            public readonly SkipReason Reason;
            // MissingRequired / NoCompleteRow / InvalidMedia: the field's key
            public readonly string FieldKey;

            public Skipped(BlockInstanceData instance, SkipReason reason, string fieldKey = null)
            {
                Instance = instance;
                Reason = reason;
                FieldKey = fieldKey;
            }
        }

        public sealed class Result
        {
            public readonly List<Entry> Entries = new();
            public readonly List<Skipped> Skipped = new();
        }

        // The field keys of the header made from the POI's name and summary
        public const string HeaderTitleField = "title";
        public const string HeaderSubtitleField = "subtitle";
        public const string MediaMainKey = "media_best_of", MediaWowKey = "media_wow";

        // `wallPois`: the wall's POIs, for kinds that point at another POI (compare_points); null = no other POI resolves.
        // `visitor`: the visitor's options (ShownRule); a block they are not shown is left out, never Skipped (no warning), and so is
        // a block whose required text has no words in their language and audience (no other language stands in). null = the author's
        // view: every block, a text written in any language counts
        public static Result Build(POIData poi, CardSettings settings, BlockRegistry registry, IReadOnlyList<POIData> wallPois = null,
            ScopeOptions visitor = null, WallLanguages languages = null)
        {
            var result = new Result();
            Entry? header = null;
            var body = new List<Entry>();

            var blocks = poi?.card?.blocks;
            if (blocks != null)
            {
                foreach (var instance in blocks)
                {
                    if (instance == null) continue;
                    if (visitor != null && !ShownRule.IsShown(instance.tags, visitor)) continue;
                    if (!registry.TryGet(instance.kind, out var definition))
                    {
                        result.Skipped.Add(new Skipped(instance, SkipReason.UnknownKind));
                        continue;
                    }
                    if (!BlockLibraryRule.IsEnabled(settings, definition.Key))
                    {
                        result.Skipped.Add(new Skipped(instance, SkipReason.KindDisabled));
                        continue;
                    }
                    string variant = definition.HasVariant(instance.variant) ? instance.variant : BlockLibraryRule.DefaultVariant(settings, definition);
                    if (definition.ShowsFor != null && !definition.ShowsFor(poi, instance, variant, wallPois))
                    {
                        result.Skipped.Add(new Skipped(instance, SkipReason.NotForThisPoint));
                        continue;
                    }
                    var (emptyField, emptyReason) = FirstEmptyRequiredField(poi, instance, definition, registry);
                    if (emptyField != null)
                    {
                        result.Skipped.Add(new Skipped(instance, emptyReason, emptyField));
                        continue;
                    }
                    if (visitor != null && !RequiredWordsAt(instance, definition, new WordAt(visitor.Lang, visitor.Audience))) continue;

                    var entry = new Entry(instance, definition, variant, synthesized: false);
                    if (definition.Key != BuiltInBlocks.HeaderKind) body.Add(entry);
                    else if (header == null) header = entry;
                    else result.Skipped.Add(new Skipped(instance, SkipReason.ExtraHeader));
                }
            }

            if (header == null && poi != null && registry.TryGet(BuiltInBlocks.HeaderKind, out var headerKind))
                header = new Entry(HeaderFromNameAndSummary(poi), headerKind, BlockLibraryRule.DefaultVariant(settings, headerKind), synthesized: true);

            // - the header is the card's identity: it stays first whatever Block Order says (_3.2 2.3)
            if (header.HasValue) result.Entries.Add(header.Value);
            result.Entries.AddRange(InBlockOrder(body, settings, registry));
            return result;
        }

        public static Result AddMedia(Result result, POIData poi, MediaSet media, CardSettings settings, BlockRegistry registry)
        {
            if (result != null && media != null) AddMediaBlocks(result.Entries, poi, media, settings, registry);
            return result;
        }

        private static void AddMediaBlocks(List<Entry> entries, POIData poi, MediaSet media, CardSettings settings, BlockRegistry registry)
        {
            var blocks = MediaHighlightsRule.Blocks(media, entries.Count, poi?.media?.blocks ?? "");
            if (blocks.Main == "" || registry == null || !registry.TryGet(BuiltInBlocks.GalleryKind, out var gallery)
                || !BlockLibraryRule.IsEnabled(settings, gallery.Key)) return;
            int at = entries.FindLastIndex(e => e.Definition.Key == BuiltInBlocks.QuickFactsKind) + 1;
            if (at == 0) at = entries.Count > 0 && entries[0].Definition.Key == BuiltInBlocks.HeaderKind ? 1 : 0;
            string display = MediaDisplayOf(entries, gallery);
            entries.Insert(at, new Entry(MediaBlock(MediaMainKey, display), gallery, blocks.Main, synthesized: true, family: BuiltInFamilies.About));
            if (blocks.Extra == "") return;
            // - the wow block follows the Best of in About (ly_best_c2, U-MD12c Q4)
            entries.Insert(at + 1, new Entry(MediaBlock(MediaWowKey + "_" + blocks.Extra, display), gallery,
                BuiltInBlocks.GalleryWow, synthesized: true, family: BuiltInFamilies.About));
        }

        private static BlockInstanceData MediaBlock(string key, string display) =>
            new() { key = key, kind = BuiltInBlocks.GalleryKind, display = display, fields = new List<BlockFieldValue>() };

        // The media blocks' display = the card's: Expandable when every authored block whose kind offers Expandable shows it (at least
        // one), else the Gallery kind's own default
        public static string MediaDisplayOf(IReadOnlyList<Entry> entries, BlockKindDefinition gallery)
        {
            var offering = entries.Where(e => !e.Synthesized && e.Definition?.DisplayModes != null
                && e.Definition.DisplayModes.Contains(CardOptions.DisplayExpandable) && !e.Definition.IsFooter(e.Variant)).ToList();
            bool all = offering.Count > 0 && offering.All(e => BlockDisplayRule.Resolve(e.Definition, e.Instance?.display) == CardOptions.DisplayExpandable);
            return all ? CardOptions.DisplayExpandable : BlockDisplayRule.Resolve(gallery, "");
        }

        public static string WowKindOf(BlockInstanceData instance) =>
            instance?.key != null && instance.key.StartsWith(MediaWowKey + "_") ? instance.key.Substring(MediaWowKey.Length + 1) : "";

        // The body in the wall's Block Order (_3.2 section 2.3), applied AFTER the skip rules so a skipped block
        // can never change the order of the ones that stayed:
        //   authored           -- exactly what Card Content says
        //   end_families_last  -- authored order, then the blocks of every At The End family
        //   by_family          -- by the family's effective Order, authored order inside a family (default, DC-04)
        // Every pass is a STABLE partition / insertion sort, so blocks of one family keep their authored order.
        private static List<Entry> InBlockOrder(List<Entry> body, CardSettings settings, BlockRegistry registry)
        {
            string order = settings?.navigation?.block_order ?? CardOptions.BlockOrderByFamily;
            if (order == CardOptions.BlockOrderAuthored) return body;

            if (order == CardOptions.BlockOrderByFamily)
            {
                var byFamily = new List<Entry>(body.Count);
                foreach (var entry in body)
                {
                    int at = byFamily.Count;
                    int mine = FamilyOrder(entry, settings, registry);
                    // - walk back only over families that sort AFTER mine: an equal order stops the walk, so
                    //   same-family blocks (and ties) keep the order Card Content gave them
                    while (at > 0 && FamilyOrder(byFamily[at - 1], settings, registry) > mine) at--;
                    byFamily.Insert(at, entry);
                }
                return byFamily;
            }

            // end_families_last: one stable partition on the family's At The End flag
            var last = new List<Entry>(body.Count);
            foreach (var entry in body)
                if (!FamilyIsAtEnd(entry, settings, registry)) last.Add(entry);
            foreach (var entry in body)
                if (FamilyIsAtEnd(entry, settings, registry)) last.Add(entry);
            return last;
        }

        // The family's effective order: the wall's Families row if it has one, else the registered default
        private static int FamilyOrder(Entry entry, CardSettings settings, BlockRegistry registry)
        {
            var row = FamilyRow(entry, settings);
            if (row != null) return row.order;
            return registry != null && registry.TryGetFamily(entry.Definition.Family, out var family) ? family.Order : 0;
        }

        // The family's effective At The End, the same way round
        private static bool FamilyIsAtEnd(Entry entry, CardSettings settings, BlockRegistry registry)
        {
            var row = FamilyRow(entry, settings);
            if (row != null) return row.at_end;
            return registry != null && registry.TryGetFamily(entry.Definition.Family, out var family) && family.AtEnd;
        }

        // This entry's family row in the wall's Families table, or null when the wall never changed that family
        private static CardFamilySetting FamilyRow(Entry entry, CardSettings settings) =>
            settings?.navigation?.families?.Find(f => f != null && f.family == entry.Definition.Family);

        // The header a POI without an authored one gets: its name's cells as the title, its summary's as the subtitle (copies)
        public static BlockInstanceData HeaderFromNameAndSummary(POIData poi)
        {
            return new BlockInstanceData
            {
                key = "",
                kind = BuiltInBlocks.HeaderKind,
                fields = new List<BlockFieldValue>
                {
                    new() { key = HeaderTitleField, text = WordCellRule.Copy(poi?.name) },
                    new() { key = HeaderSubtitleField, text = WordCellRule.Copy(poi?.summary) },
                },
            };
        }

        // Every required text of the block has words at the visitor's language and audience (an Items field: some complete row there)
        private static bool RequiredWordsAt(BlockInstanceData instance, BlockKindDefinition definition, WordAt at)
        {
            if (definition.Fields == null) return true;
            foreach (var field in definition.Fields)
            {
                if (!field.Required) continue;
                var value = instance.fields?.Find(v => v != null && v.key == field.Key);
                if (!BlockFieldReader.WordsAt(value, field.Type, at)) return false;
                if (field.Type == BlockFieldType.Items && field.ItemFields != null && field.ItemFields.Any(sub => sub.Required && BlockFieldReader.IsText(sub.Type))
                    && !value.items.Exists(item => BlockFieldReader.ItemIsComplete(item, field.ItemFields, at)))
                    return false;
            }
            return true;
        }

        // The first required field that leaves the block with nothing to show, and why (empty / no complete row; a required Elements Page
        // with no row the card can show -- ElementValidation.RowIsComplete, references resolved on this POI -- is NoCompleteRow too)
        private static (string Field, SkipReason Reason) FirstEmptyRequiredField(POIData poi, BlockInstanceData instance, BlockKindDefinition definition,
            BlockRegistry registry)
        {
            if (definition.Fields == null) return (null, default);
            foreach (var field in definition.Fields)
            {
                if (!field.Required) continue;
                var value = instance.fields?.Find(v => v != null && v.key == field.Key);
                if (!BlockFieldReader.HasContent(value, field.Type)) return (field.Key, SkipReason.MissingRequired);
                if (field.Type == BlockFieldType.Asset && !MediaPathRule.IsValid(value.asset, field.Media)) return (field.Key, SkipReason.InvalidMedia);
                // - a language's own file must be as valid as the shared one: else that language's card would lose the block silently
                if (field.Type == BlockFieldType.Asset && value.asset_by_language != null
                    && value.asset_by_language.Exists(e => e != null && !string.IsNullOrWhiteSpace(e.value) && !MediaPathRule.IsValid(e.value, field.Media)))
                    return (field.Key, SkipReason.InvalidMedia);
                if (field.Type == BlockFieldType.Items && !value.items.Exists(item => BlockFieldReader.ItemIsComplete(item, field.ItemFields)))
                    return (field.Key, SkipReason.NoCompleteRow);
                if (field.Type == BlockFieldType.Elements)
                {
                    var scope = ElementScope.Of(poi, instance, registry);
                    if (!value.items.Exists(row => ElementValidation.RowIsComplete(row, scope, ElementRegistry.Shared)))
                        return (field.Key, SkipReason.NoCompleteRow);
                }
            }
            return (null, default);
        }

        // The title a visitor reads at the top of a POI's card: its first authored header's title at the visitor's language and
        // audience, else its name. How another block names this POI (compare_points).
        public static string CardTitleOf(POIData poi, WordAt at)
        {
            if (poi == null) return "";
            var blocks = poi.card?.blocks;
            if (blocks != null)
                foreach (var block in blocks)
                {
                    if (block == null || block.kind != BuiltInBlocks.HeaderKind) continue;
                    string title = new BlockFieldReader(block, at).Text(HeaderTitleField);
                    if (title.Length > 0) return title;
                }
            return PlaceText.Name(poi, at);
        }
    }
}
