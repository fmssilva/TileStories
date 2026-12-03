using System.Collections.Generic;
using TileStories.Data;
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
    // authored, end_families_last (the default: the At The End families, Sources among them, close the card) or
    // by_family (each family one contiguous run, by its effective order).
    public static class BlockStackBuilder
    {
        public enum SkipReason { UnknownKind, KindDisabled, NotForThisPoint, MissingRequired, NoCompleteRow, InvalidMedia, ExtraHeader }

        public readonly struct Entry
        {
            public readonly BlockInstanceData Instance;
            public readonly BlockKindDefinition Definition;
            public readonly string Variant;
            // True for a block that is in no config: the header made from name + summary, a block Auto Nav Block inserted
            public readonly bool Synthesized;

            public Entry(BlockInstanceData instance, BlockKindDefinition definition, string variant, bool synthesized)
            {
                Instance = instance;
                Definition = definition;
                Variant = variant;
                Synthesized = synthesized;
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
                header = new Entry(HeaderFromNameAndSummary(poi, languages ?? new WallLanguages()), headerKind, BlockLibraryRule.DefaultVariant(settings, headerKind), synthesized: true);

            // - the header is the card's identity: it stays first whatever Block Order says (_3.2 2.3)
            if (header.HasValue) result.Entries.Add(header.Value);
            result.Entries.AddRange(InBlockOrder(body, settings, registry));
            return result;
        }

        // The body in the wall's Block Order (_3.2 section 2.3), applied AFTER the skip rules so a skipped block
        // can never change the order of the ones that stayed:
        //   authored           -- exactly what Card Content says
        //   end_families_last  -- authored order, then the blocks of every At The End family (default)
        //   by_family          -- by the family's effective Order, authored order inside a family
        // Every pass is a STABLE partition / insertion sort, so blocks of one family keep their authored order.
        private static List<Entry> InBlockOrder(List<Entry> body, CardSettings settings, BlockRegistry registry)
        {
            string order = settings?.navigation?.block_order ?? CardOptions.BlockOrderEndFamiliesLast;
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

        // The header a POI without an authored one gets: its name as the title, its summary as the subtitle. The name and the summary
        // are one plain text each (cells at M3): a language cell ("<lang>", read by every audience) for every wall language
        public static BlockInstanceData HeaderFromNameAndSummary(POIData poi, WallLanguages wallLanguages)
        {
            var languages = WallLanguageRule.Codes(wallLanguages);
            List<ScopeCell> InEvery(string text) => languages.Select(lang => new ScopeCell(lang, text ?? "")).ToList();
            return new BlockInstanceData
            {
                key = "",
                kind = BuiltInBlocks.HeaderKind,
                fields = new List<BlockFieldValue>
                {
                    new() { key = HeaderTitleField, text = InEvery(PlaceText.Name(poi)) },
                    new() { key = HeaderSubtitleField, text = InEvery(PlaceText.Summary(poi)) },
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
            return PlaceText.Name(poi);
        }
    }
}
