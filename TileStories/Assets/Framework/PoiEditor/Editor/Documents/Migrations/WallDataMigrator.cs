using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The wall data files' version steps (`_6.3_M1_Data_Kit/undo_and_io.md` section 4), Editor only: a file older than its family's
    // current version runs each step in order, vN -> vN+1, over its tree. The runtime never migrates (the bake refuses an old file).
    // The steps work on JsonTree, the same tree the split and the canonical writer use, so no JSON library is added (the kit's
    // Newtonsoft dependency is not needed). M1 ships every family at version 1: the v1 -> v2 step is built and tested from its frozen
    // fixtures, and M2 turns it on with ProfileValues (Q1 (a)).
    public static class WallDataMigrator
    {
        // A file of the family from its version up to the family's; a record family has no step yet (its owner's rules bring the first)
        public static JsonObject Migrate(JsonObject tree, WallDocumentFamily family, int from)
        {
            if (!family.IsConfig) throw new InvalidOperationException("no migration step from version " + from + " for " + family.Id);
            return Migrate(tree, family.Id, from, family.Version);
        }

        // Run the steps from -> to over one file of the family; throws InvalidOperationException when a step is missing
        public static JsonObject Migrate(JsonObject tree, string family, int from, int to, IReadOnlyList<string> languages = null,
            IReadOnlyList<string> audiences = null)
        {
            var doc = tree;
            for (int v = from; v < to; v++)
            {
                if (v != 1) throw new InvalidOperationException("no migration step from version " + v + " for " + family);
                doc = LocalizedListsToCells.Apply(doc, family, languages ?? new CardSettings().languages, audiences ?? LocalizedListsToCells.DefaultAudiences);
            }
            return doc;
        }
    }

    // v1 -> v2: every localized list [{lang, value}] becomes cells (Lab src/core/scope.js): content words one cell per Language x
    // Audience ("en|fun"), each audience given the value it showed; Language-only lists one cell per language ("en"). The cells follow
    // the wall's languages, then any other language in the list (sorted); an empty value writes no cell. Plain-string names and
    // summaries stay plain; the design cells (Style x Mode) are a later step.
    public static class LocalizedListsToCells
    {
        // 1.1 Profiles' audiences (the Lab's D.app.audiences); M2 gives the real list from app/profiles.json
        public static readonly IReadOnlyList<string> DefaultAudiences = new[] { "expert", "fun" };

        // (record type, field) -> true for content words (Language x Audience), false for Language-only lists
        private static readonly Dictionary<(Type, string), bool> CellFields = new Dictionary<(Type, string), bool>
        {
            [(typeof(BlockFieldValue), "text")] = true,
            [(typeof(BlockItemFieldValue), "text")] = true,
            [(typeof(GlossaryEntry), "definition")] = true,
            [(typeof(CardNavBarItem), "label")] = true,
            [(typeof(BlockFieldValue), "asset_by_language")] = false,
            [(typeof(BlockItemFieldValue), "asset_by_language")] = false,
            [(typeof(CategoryStyleEntry), "label_by_language")] = false,
            [(typeof(CardStringEntry), "text")] = false,
        };

        // One file of the family at v1 -> the same file at v2
        public static JsonObject Apply(JsonObject doc, string family, IReadOnlyList<string> languages, IReadOnlyList<string> audiences)
        {
            var row = WallDataFileMap.NodeFiles.FirstOrDefault(f => f.Family == family);
            var output = new JsonObject();
            foreach (var member in doc.Members)
            {
                Type type = null;
                if (family == WallDataFileMap.PlaceFamily) type = CanonicalJsonWriter.SerializedField(typeof(POIData), member.Key)?.FieldType;
                else if (row != null)
                {
                    var key = row.Keys.FirstOrDefault(k => k.FileKey == member.Key);
                    if (key.FileKey != null) type = CanonicalJsonWriter.PathType(typeof(WallConfigData), key.ModelPath);
                }
                output.Set(member.Key, type == null ? member.Value : Walk(member.Value, type, languages, audiences));
            }
            output.Set("version", new JsonNumber("2"));
            return output;
        }

        // A value of the given model type, its localized lists turned into cells at any depth
        private static JsonNode Walk(JsonNode value, Type type, IReadOnlyList<string> languages, IReadOnlyList<string> audiences)
        {
            var element = CanonicalJsonWriter.ElementType(type);
            if (value is JsonArray list && element != null)
            {
                var walked = new JsonArray();
                walked.Items.AddRange(list.Items.Select(x => Walk(x, element, languages, audiences)));
                return walked;
            }
            if (!(value is JsonObject o)) return value;
            var output = new JsonObject();
            foreach (var member in o.Members)
            {
                var field = CanonicalJsonWriter.SerializedField(type, member.Key);
                if (field == null) { output.Set(member.Key, member.Value); continue; }
                if (CellFields.TryGetValue((type, member.Key), out bool words) && member.Value is JsonArray entries)
                    output.Set(member.Key, Cells(entries, words, languages, audiences));
                else output.Set(member.Key, Walk(member.Value, field.FieldType, languages, audiences));
            }
            return output;
        }

        // One localized list -> its cells
        private static JsonArray Cells(JsonArray entries, bool words, IReadOnlyList<string> languages, IReadOnlyList<string> audiences)
        {
            string LangOf(JsonNode e) => ((e as JsonObject)?.Get("lang") as JsonString)?.Value ?? "";
            string ValueOf(JsonNode e) => ((e as JsonObject)?.Get("value") as JsonString)?.Value ?? "";
            var order = languages.Concat(entries.Items.Select(LangOf).Distinct().Where(l => !languages.Contains(l))
                .OrderBy(l => l, StringComparer.Ordinal)).ToList();
            var cells = new JsonArray();
            foreach (string lang in order)
                foreach (var entry in entries.Items.Where(e => LangOf(e) == lang && ValueOf(e).Length > 0))
                {
                    if (!words) { cells.Items.Add(Cell(lang, ValueOf(entry))); continue; }
                    foreach (string audience in audiences) cells.Items.Add(Cell(lang + "|" + audience, ValueOf(entry)));
                }
            return cells;
        }

        private static JsonObject Cell(string key, string value)
        {
            var cell = new JsonObject();
            cell.Set("key", new JsonString(key));
            cell.Set("value", new JsonString(value));
            return cell;
        }
    }
}
