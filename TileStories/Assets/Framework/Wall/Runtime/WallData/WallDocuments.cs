using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Wall
{
    // A running wall's record documents, read once each through the wall's data source (WallSession.Documents).
    // A host reads its family's record with Read: in the Editor the authored Apps/<Wall>/Data/<file> (no frame passes), on a device
    // the baked StreamingAssets/<Wall>/<file>. A wall without the file gets a fresh record. Every reader of a family gets the same
    // record object.
    public sealed class WallDocuments
    {
        private readonly string _wall;
        private readonly IWallDataSource _source;
        private readonly Dictionary<string, object> _records = new Dictionary<string, object>();

        public WallDocuments(string wall, IWallDataSource source)
        {
            _wall = wall;
            _source = source;
        }

        // Read the family's record (from the file the first time), then hand it to onRead
        public IEnumerator Read<T>(WallDocumentFamily<T> family, Action<T> onRead) where T : class, new()
        {
            if (!_records.ContainsKey(family.Id))
            {
                string text = null;
                var load = _source.LoadText(_wall, family.Path, loaded => text = loaded);
                while (load.MoveNext()) yield return load.Current;
                // - a second reader that finished first keeps its record: one object per family
                if (!_records.ContainsKey(family.Id))
                    _records[family.Id] = (string.IsNullOrEmpty(text) ? null : JsonUtility.FromJson<T>(text)) ?? new T();
            }
            onRead?.Invoke((T)_records[family.Id]);
        }

        // Read a folder of records (one file per item: media/<id>.json), in its files' order, then hand the list to onRead; a wall
        // without the folder gets an empty list. Which items exist: the folder itself in the Editor, the bake's list on a device
        // (WallDataSources.ItemsListOf)
        public IEnumerator ReadItems<T>(WallItemsFamily<T> family, Action<List<T>> onRead) where T : class, new()
        {
            if (!_records.ContainsKey(family.Id))
            {
                List<string> ids = null;
                var list = _source.LoadItemIds(_wall, family.Path, loaded => ids = loaded);
                while (list.MoveNext()) yield return list.Current;
                var items = new List<T>();
                foreach (string id in ids ?? new List<string>())
                {
                    string text = null;
                    var load = _source.LoadText(_wall, family.ItemKey(id), loaded => text = loaded);
                    while (load.MoveNext()) yield return load.Current;
                    var item = string.IsNullOrEmpty(text) ? null : JsonUtility.FromJson<T>(text);
                    if (item != null) items.Add(item);
                }
                if (!_records.ContainsKey(family.Id)) _records[family.Id] = items;
            }
            onRead?.Invoke((List<T>)_records[family.Id]);
        }
    }
}
