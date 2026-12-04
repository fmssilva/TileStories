using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;
using TileStories.Services;

namespace TileStories.Editor
{
    // The wall's documents in the Editor: the config and one record per record family.
    // One set for the dirty check, undo and redo, Save, the validator and the live push: Texts gives every document's text by its key
    // (the config's files, the developer switches, each record's file), Restore puts a set of texts back. A family with no file on
    // the wall holds a fresh record. A folder of records (zones/<id>.json) is one List of its records, a text per item by its file key.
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

        // A folder of records' items (an empty list when the wall has none), in the folder's order
        public List<T> Items<T>(WallItemsFamily<T> family) where T : class, new()
        {
            if (!Records.TryGetValue(family.Id, out var items)) Records[family.Id] = items = new List<T>();
            return (List<T>)items;
        }

        // Read one file of a record family into the set: the family's record, or one more item of a folder of records
        public void Read(WallDocumentFamily family, string text)
        {
            var record = JsonUtility.FromJson(text, family.RecordType);
            if (record == null) return;
            if (!family.IsRecordItems) Records[family.Id] = record;
            else
            {
                if (!Records.TryGetValue(family.Id, out var items)) Records[family.Id] = items = Fresh(family);
                ((IList)items).Add(record);
            }
        }

        // Give every record family without a record a fresh one, so the set's documents are the same before and after any read
        // (a record born while drawing would look like an edit)
        public void FillMissing(WallDocumentFamilyRegistry families)
        {
            foreach (var family in families.Records)
                if (!Records.ContainsKey(family.Id)) Records[family.Id] = Fresh(family);
        }

        // A family's fresh document: its record, or an empty list of its items
        public static object Fresh(WallDocumentFamily family) => family.IsRecordItems
            ? Activator.CreateInstance(typeof(List<>).MakeGenericType(family.RecordType))
            : Activator.CreateInstance(family.RecordType);

        // The wall's languages (the framework's when the config is not there)
        public IReadOnlyList<string> Languages => WallLanguageRule.Codes(Config?.langs ?? new WallLanguages());

        // Each held record's compact text by its file key: what one undo step compares and restores
        public SortedDictionary<string, string> RecordTexts(WallDocumentFamilyRegistry families)
        {
            var texts = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var family in families.Records)
            {
                if (!Records.TryGetValue(family.Id, out var record)) continue;
                if (!family.IsRecordItems) texts[family.Path] = JsonUtility.ToJson(record);
                else foreach (var item in (IList)record) if (item != null) texts[family.ItemKey(family.IdOfItem(item))] = JsonUtility.ToJson(item);
            }
            return texts;
        }

        // Put record texts back (by file key); a key of no record family is left alone
        public void RestoreRecords(IReadOnlyDictionary<string, string> texts, WallDocumentFamilyRegistry families)
        {
            foreach (var family in families.Records)
            {
                if (!family.IsRecordItems)
                {
                    if (texts.TryGetValue(family.Path, out var text)) Records[family.Id] = JsonUtility.FromJson(text, family.RecordType);
                    continue;
                }
                // - a folder of records comes back whole: exactly the items the texts hold, in their keys' order
                var items = (IList)Fresh(family);
                foreach (var key in texts.Keys.Where(family.Owns).OrderBy(k => k, StringComparer.Ordinal))
                    items.Add(JsonUtility.FromJson(texts[key], family.RecordType));
                Records[family.Id] = items;
            }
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
