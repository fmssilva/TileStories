using System;

namespace TileStories.Data
{
    // Token coverage of a multi-word query: All = every word must match the POI (precise), Any = one is
    // enough (broad). Typed and voice queries share it (select_filter_search.search.match_mode).
    public enum SearchMatchMode
    {
        Any = 0,
        All = 1,
    }

    // Which indexed words a partial query word may complete: none, only POI names, or every source.
    public enum SearchPrefixScope
    {
        Off,
        NameOnly,
        AllFields,
    }

    // How one query runs (built from SearchSettings by SelectFilterSearchOptions.ToSearchOptions)
    public readonly struct SearchOptions
    {
        public readonly SearchMatchMode MatchMode;
        public readonly SearchPrefixScope Prefix;
        public readonly int MaxTypoEdits;

        public SearchOptions(SearchMatchMode matchMode, SearchPrefixScope prefix, int maxTypoEdits)
        {
            MatchMode = matchMode;
            Prefix = prefix;
            MaxTypoEdits = Math.Max(0, maxTypoEdits);
        }

        // The framework defaults: every word must match, partial words complete, one typo forgiven
        public static SearchOptions Default => new SearchOptions(SearchMatchMode.All, SearchPrefixScope.AllFields, 1);
    }
}
