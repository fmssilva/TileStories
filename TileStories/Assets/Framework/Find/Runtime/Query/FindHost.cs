using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Find
{
    // Find's host on a wall: one per WallSession, on the session's object. It keeps the searchable set and the search index over the markers
    // the wall runs, rebuilt whenever the session announces a new or changed marker set (WallSession.MarkersChanged), and applies the live
    // Select, Filter & Search edits. FindHost.Of(session) reaches it, attaching it on first use and building it at once when the session
    // already announced its markers, so the search UI, the card and the tests all read the same index.
    [DisallowMultipleComponent]
    public sealed class FindHost : MonoBehaviour
    {
        private WallSession _session;
        private readonly List<POIData> _searchPois = new();

        // The searchable set: exactly the POIs whose markers run (the wall's own, or a demo's while one
        // is on), so every search result has a marker to show. Rebuilt with the index.
        public IReadOnlyList<POIData> SearchPois => _searchPois;

        // The search index over SearchPois (null until the wall has announced its markers)
        public POISearchIndex SearchIndex { get; private set; }

        // The config the index was built from: the wall's taxonomy and vocabulary with SearchPois as its
        // POIs (plus the demo synonym group while the search demo runs). The search UI reads facets here.
        public WallConfigData SearchConfig { get; private set; }

        // Raised whenever what can be searched changed (spawn, a demo on/off, a live search or marker
        // edit): the search UI rebuilds its facets, minimap and results
        public event Action SearchDataChanged;

        // Asked on every rebuild for extra vocabulary (fields, synonym groups): the developer-only search demo adds its own while it runs
        public event Action<List<SearchFieldDefinition>, List<SynonymGroup>> AddingVocabulary;

        // The session's Find host, attached on first use
        public static FindHost Of(WallSession session)
        {
            if (session == null) return null;
            var host = session.GetComponent<FindHost>();
            if (host == null) host = session.gameObject.AddComponent<FindHost>();
            host.Bind(session);
            return host;
        }

        private void Bind(WallSession session)
        {
            if (_session == session) return;
            _session = session;
            session.MarkersChanged += Rebuild;
            if (session.HasMarkerSet) Rebuild();
        }

        private void OnDestroy()
        {
            if (_session != null) _session.MarkersChanged -= Rebuild;
        }

        // Swap in new Select, Filter & Search settings and keyword vocabulary on a running wall: the index
        // is rebuilt (each running POI takes its searchable fields -- summary, keywords -- from `source`)
        // and the search UI rebuilds. `source` is the caller's own copy, never the authoring object.
        public void ApplySearchSettings(WallConfigData source)
        {
            var config = _session.Config;
            if (config == null || source == null) return;

            config.search_fields = source.search_fields;
            config.synonym_groups = source.synonym_groups;
            foreach (var poi in config.pois)
            {
                var from = source.pois?.Find(p => p != null && p.id == poi.id);
                if (from == null) continue;
                poi.summary = WordCellRule.Copy(from.summary);
                poi.search_keywords = from.search_keywords;
                poi.search_keyword_fields = from.search_keyword_fields;
            }

            // - the selection side (master switch, responders, highlight) is the wall's; it announces the set, which re-indexes here
            _session.ApplySelectFilterSearch(source.select_filter_search);
        }

        // Rebuild the search index over the running markers' POIs, with the wall's taxonomy and keyword
        // vocabulary, then tell the search UI and the highlight
        private void Rebuild()
        {
            var config = _session.Config;
            if (config == null) return;

            _searchPois.Clear();
            foreach (var marker in _session.SpawnedMarkers)
            {
                var poi = marker != null ? marker.GetComponentInParent<POIAnchor>()?.Data : null;
                if (poi != null) _searchPois.Add(poi);
            }

            var fields = new List<SearchFieldDefinition>(config.search_fields ?? new List<SearchFieldDefinition>());
            var synonyms = new List<SynonymGroup>(config.synonym_groups ?? new List<SynonymGroup>());
            AddingVocabulary?.Invoke(fields, synonyms);

            SearchConfig = new WallConfigData
            {
                wall_id = config.wall_id,
                category_styles = config.category_styles,
                badge_categories = config.badge_categories,
                outline_levels = config.outline_levels,
                hierarchy_levels = config.hierarchy_levels,
                search_fields = fields,
                synonym_groups = synonyms,
                select_filter_search = config.select_filter_search,
                pois = new List<POIData>(_searchPois),
            };
            SearchIndex ??= new POISearchIndex();
            SearchIndex.Build(SearchConfig);

            _session.SelectionHighlight?.SetResultSet(null);
            SearchDataChanged?.Invoke();
        }
    }
}
