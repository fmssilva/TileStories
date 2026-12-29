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
    public static class BlockStackBuilder
    {
        public enum SkipReason { UnknownKind, Retired, KindDisabled, NotForThisPoint, MissingRequired, NoCompleteRow, InvalidMedia, ExtraHeader }

        public readonly struct Entry
        {
            public readonly BlockInstanceData Instance;
            public readonly BlockKindDefinition Definition;
            public readonly string Variant;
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

        public const string HeaderTitleField = "title";
        public const string HeaderSubtitleField = "subtitle";
        public const string MediaMainKey = "media_best_of", MediaWowKey = "media_wow";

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
                    if (RetiredMediaBlocks.IsRetired(instance.kind) || registry.TryGet(instance.kind, out var made) && made.CardAdds)
                    {
                        result.Skipped.Add(new Skipped(instance, SkipReason.Retired));
                        continue;
                    }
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
            if (blocks.Main == "" || registry == null || !registry.TryGet(BuiltInBlocks.MediaPreviewKind, out var preview)) return;
            int at = entries.FindLastIndex(e => e.Definition.Key == BuiltInBlocks.QuickFactsKind) + 1;
            if (at == 0) at = entries.Count > 0 && entries[0].Definition.Key == BuiltInBlocks.HeaderKind ? 1 : 0;
            string display = MediaDisplayOf(entries, preview);
            entries.Insert(at, new Entry(MediaBlock(MediaMainKey, display), preview, blocks.Main, synthesized: true, family: BuiltInFamilies.About));
            if (blocks.Extra == "") return;
            entries.Insert(at + 1, new Entry(MediaBlock(MediaWowKey + "_" + blocks.Extra, display), preview,
                BuiltInBlocks.MediaPreviewWow, synthesized: true, family: BuiltInFamilies.About));
        }

        private static BlockInstanceData MediaBlock(string key, string display) =>
            new() { key = key, kind = BuiltInBlocks.MediaPreviewKind, display = display, fields = new List<BlockFieldValue>() };

        public static string MediaDisplayOf(IReadOnlyList<Entry> entries, BlockKindDefinition preview)
        {
            var offering = entries.Where(e => !e.Synthesized && e.Definition?.DisplayModes != null
                && e.Definition.DisplayModes.Contains(CardOptions.DisplayExpandable) && !e.Definition.IsFooter(e.Variant)).ToList();
            bool all = offering.Count > 0 && offering.All(e => BlockDisplayRule.Resolve(e.Definition, e.Instance?.display) == CardOptions.DisplayExpandable);
            return all ? CardOptions.DisplayExpandable : BlockDisplayRule.Resolve(preview, "");
        }

        public static string WowKindOf(BlockInstanceData instance) =>
            instance?.key != null && instance.key.StartsWith(MediaWowKey + "_") ? instance.key.Substring(MediaWowKey.Length + 1) : "";

        public static bool IsMediaKey(string key) => key == MediaMainKey || key != null && key.StartsWith(MediaWowKey + "_");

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
                    while (at > 0 && FamilyOrder(byFamily[at - 1], settings, registry) > mine) at--;
                    byFamily.Insert(at, entry);
                }
                return byFamily;
            }

            var last = new List<Entry>(body.Count);
            foreach (var entry in body)
                if (!FamilyIsAtEnd(entry, settings, registry)) last.Add(entry);
            foreach (var entry in body)
                if (FamilyIsAtEnd(entry, settings, registry)) last.Add(entry);
            return last;
        }

        private static int FamilyOrder(Entry entry, CardSettings settings, BlockRegistry registry)
        {
            var row = FamilyRow(entry, settings);
            if (row != null) return row.order;
            return registry != null && registry.TryGetFamily(entry.Definition.Family, out var family) ? family.Order : 0;
        }

        private static bool FamilyIsAtEnd(Entry entry, CardSettings settings, BlockRegistry registry)
        {
            var row = FamilyRow(entry, settings);
            if (row != null) return row.at_end;
            return registry != null && registry.TryGetFamily(entry.Definition.Family, out var family) && family.AtEnd;
        }

        private static CardFamilySetting FamilyRow(Entry entry, CardSettings settings) =>
            settings?.navigation?.families?.Find(f => f != null && f.family == entry.Definition.Family);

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
