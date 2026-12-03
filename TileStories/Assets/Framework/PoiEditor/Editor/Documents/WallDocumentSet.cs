using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;
using TileStories.Services;

namespace TileStories.Editor
{
    // The wall's documents in the Editor: the config and one record per record family.
    // One set for the dirty check, undo and redo, Save, the validator and the live push: Texts gives every document's text by its key
    // (the config's files, the developer switches, each record's file), Restore puts a set of texts back. A family with no file on
    // the wall holds a fresh record.
    public sealed class WallDocumentSet
    {
        public WallConfigData Config;
        // Each record family's record, by family id (absent until read or asked for)
        public readonly Dictionary<string, object> Records = new Dictionary<string, object>(StringComparer.Ordinal);

        // The family's record (a fresh one when the wall has no file for it)
        public T Record<T>(WallDocumentFamily<T> family) where T : class, new()
        {
            if (!Records.TryGetValue(family.Id, out var record)) Records[family.Id] = record = new T();
            return (T)record;
        }

        // Give every record family without a record a fresh one, so the set's documents are the same before and after any read
        // (a record born while drawing would look like an edit)
        public void FillMissing(WallDocumentFamilyRegistry families)
        {
            foreach (var family in families.Records)
                if (!Records.ContainsKey(family.Id)) Records[family.Id] = Activator.CreateInstance(family.RecordType);
        }

        // The wall's languages (the framework's when the config is not there)
        public IReadOnlyList<string> Languages => WallLanguageRule.Codes(Config?.card_settings?.langs ?? new WallLanguages());

        // Each held record's compact text by its file key: what one undo step compares and restores
        public SortedDictionary<string, string> RecordTexts(WallDocumentFamilyRegistry families)
        {
            var texts = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var family in families.Records)
                if (Records.TryGetValue(family.Id, out var record)) texts[family.Path] = JsonUtility.ToJson(record);
            return texts;
        }

        // Put record texts back (by file key); a key of no record family is left alone
        public void RestoreRecords(IReadOnlyDictionary<string, string> texts, WallDocumentFamilyRegistry families)
        {
            foreach (var family in families.Records)
                if (texts.TryGetValue(family.Path, out var text)) Records[family.Id] = JsonUtility.FromJson(text, family.RecordType);
        }

        // Every document's text by key: the config's documents (WallDataFiles.DocumentTexts) and the records'. Null when the config
        // cannot split.
        public SortedDictionary<string, string> Texts(WallDocumentFamilyRegistry families)
        {
            var texts = WallDataFiles.DocumentTexts(JsonUtility.ToJson(Config));
            if (texts == null) return null;
            foreach (var record in RecordTexts(families)) texts[record.Key] = record.Value;
            return texts;
        }

        // Put a whole set of texts back: the records, then the config assembled from the rest
        public void Restore(IReadOnlyDictionary<string, string> texts, WallDocumentFamilyRegistry families)
        {
            RestoreRecords(texts, families);
            var config = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var text in texts)
                if (families.FamilyOf(text.Key)?.IsConfig != false) config[text.Key] = text.Value;
            Config = WallDataFiles.AssembleTexts(config);
        }
    }
}
