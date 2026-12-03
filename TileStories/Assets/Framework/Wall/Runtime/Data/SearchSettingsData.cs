// The wall's search records: its custom search field definitions
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Data
{
    // One developer-defined search axis (spec _2.6 section 3 / 15).
    // Stored in WallConfigData.search_fields. System axes (category, hierarchy,
    // badge, outline) are not in this list -- their keywords come from the
    // respective taxonomy tables. The reserved "others" axis is never in this
    // list either: it is always rendered last in the per-POI editor and maps to
    // the flat POIData.search_keywords field (the legacy / freeform bucket).
    [Serializable]
    public class SearchFieldDefinition
    {
        // Stable identifier used to link this definition to per-POI keyword lists
        // (POISearchKeywordField.field_key). Never change after authoring begins.
        public string key;

        // The field's name: the Specific Marker editor, and the visitor's filter tray (its group title)
        [VisitorText] public string label;

        // When true, a warning is shown (and validation fires) if a POI's keyword
        // list for this field is empty. The developer opts specific fields into
        // required status; most will be optional.
        public bool forced;

        // When true, the visitor's Filters panel gets a group for this field: one chip per keyword the POIs
        // hold in it (for example a "Period" field -> chips "Baroque", "Gothic"), filtered like a category.
        public bool filterable;

        // Free-text guidance note surfaced via the Details popup (same pattern
        // as CategoryStyleEntry.details and other taxonomy entries).
        [AuthorOnly("a row note for the author (the Details popup); no runtime code reads it")]
        public string details;
    }
}
