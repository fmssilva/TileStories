using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Find
{
    // Device-local, recency-ordered history of recent search queries, persisted
    // in the device's store (DeviceStateStore: PlayerPrefs in the app) as a small JSON blob (spec _2.6 section 13). Plain C# class
    // -- no MonoBehaviour, no scene, so it is directly unit-testable.
    public sealed class RecentSearchesManager
    {
        // The device store's key for the persisted recent-searches blob.
        public const string PREFS_KEY = "TileStories.recent_searches";

        // Cap on stored queries (select_filter_search.results.recent_count); 0 = remember nothing
        private readonly int _maxCount;

        // Recency-ordered: index 0 is the most recent query.
        private readonly List<string> _entries = new List<string>();

        public RecentSearchesManager(int maxCount = 5)
        {
            _maxCount = Math.Max(0, maxCount);
            Load();
        }

        public IReadOnlyList<string> Entries => _entries;

        // Add a query to the top of the list, deduping any prior occurrence and
        // trimming to _maxCount. No-ops on null/empty/whitespace queries.
        public void Add(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || _maxCount == 0)
                return;

            _entries.RemoveAll(q => q == query);
            _entries.Insert(0, query.Trim());

            TrimToMax();
            Save();
        }

        // Drop all recent searches.
        public void Clear()
        {
            _entries.Clear();
            Save();
        }

        // Re-read persisted entries from the device's store. Called once at construction.
        private void Load()
        {
            _entries.Clear();
            DeviceStateStore.Current.TryGet(PREFS_KEY, out string json);
            if (string.IsNullOrEmpty(json))
                return;

            try
            {
                var payload = JsonUtility.FromJson<Payload>(json);
                if (payload?.items != null)
                {
                    foreach (string item in payload.items)
                    {
                        if (!string.IsNullOrWhiteSpace(item) && !_entries.Contains(item))
                            _entries.Add(item);
                    }
                }
            }
            catch (Exception e)
            {
                // Corrupted blob: don't crash the app, start clean.
                Debug.LogWarning($"[Search] failed to parse recent searches JSON: {e.Message}");
                _entries.Clear();
            }

            TrimToMax();
        }

        // Persist entries to the device's store as a JSON array wrapper.
        private void Save()
        {
            var payload = new Payload { items = _entries.ToArray() };
            DeviceStateStore.Current.Set(PREFS_KEY, JsonUtility.ToJson(payload));
        }

        // Enforce the recency-count cap from the newest end.
        private void TrimToMax()
        {
            while (_entries.Count > _maxCount)
                _entries.RemoveAt(_entries.Count - 1);
        }

        // JsonUtility can't serialize a bare string list, so wrap it.
        [Serializable]
        private class Payload
        {
            public string[] items;
        }
    }
}
