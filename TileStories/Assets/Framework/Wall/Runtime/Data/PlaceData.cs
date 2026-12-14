// A place's records: POIData, its position and its search keyword fields
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Data
{
    [Serializable]
    public class POIData : ISerializationCallbackReceiver
    {
        public string id;
        // The place's name: one cell per wall language (key "<lang>"), read through PlaceText (the visitor's language; the Editor's "en").
        // short_name: optional, the same cells, for a sentence only ("See the palace's 11", MD-605); never in the path (MD-518); empty = none
        [VisitorText, Scoped(ScopeKind.Ui)] public List<ScopeCell> name = new();
        [VisitorText, Scoped(ScopeKind.Ui)] public List<ScopeCell> short_name = new();
        public string category;
        // A developer test place: left out of the running wall unless the dev switch "Show dev test places" is on
        public bool dev_fixture;

        // Edit-scene yaw (degrees) around the marker's up/Y axis, authored via the Scene
        // view Rotate tool or the Specific Marker Facing Options slider. Which facing_mode
        // values actually read this at runtime (_2.1_Marker_Orientation.md section 4):
        // wall_fixed uses all three authored angles unchanged; yaw_only uses X/Z (the wall
        // tilt) but replaces this Y value with a live camera-facing yaw every frame;
        // always_facing_camera ignores all three and always faces the camera. Kept under
        // its original name for backward compatibility with existing config.json files.
        public float editor_rotation_deg;

        // Edit-scene pitch/roll (degrees) around the marker's X and Z axes, authored
        // alongside editor_rotation_deg (the Y/yaw axis). See that field's comment for
        // which facing_mode values read these at runtime.
        public float editor_rotation_x_deg;
        public float editor_rotation_z_deg;

        public PositionData position;
        public bool position_verified;
        // A short description (card subtitle, search): words, a language cell ("<lang>") or Language x Audience cells ("<lang>|<audience>")
        [VisitorText, Scoped(ScopeKind.Words)] public List<ScopeCell> summary = new();

        // Per-POI freeform search keywords (the "Others" bucket).
        // Indexed at keyword rank, no field-key context.
        // Pre-existing field: kept for backward compatibility and as the default
        // "Others" bucket when no custom search_fields are defined.
        public List<string> search_keywords = new();

        // Per-custom-field keyword lists, keyed to SearchFieldDefinition.key entries
        // on WallConfigData.search_fields. Indexed at keyword rank alongside
        // search_keywords above -- the field key is used only by the Editor for
        // display; the runtime index treats all keyword matches equally.
        public List<POISearchKeywordField> search_keyword_fields = new();

        // Destruction status, 0-100. Same has_* guard as position and for
        // the same reason: a POI legitimately at 0% ("fully intact") must never be
        // indistinguishable from a POI whose wall doesn't track status at all (e.g.
        // a mural has no "destroyed" axis). MarkerView must check has_status before
        // reading status_pct for anything.
        public float status_pct;
        public bool has_status;

        // A genuinely separate third state: this wall DOES track status, and this
        // specific POI's fate is a real historical unknown (not merely undocumented in
        // this dataset). Only meaningful when has_status is true. Rendered identically
        // in every outline mode as a neutral-grey "?" badge, overriding
        // the style-specific ring/fade/badge rendering for that one POI.
        public bool status_unknown;

        // Optional badge taxonomy key resolved from WallConfigData.badge_categories.
        // Used only when marker_use_badge is enabled.
        public string badge_category;

        // Optional discrete status level key selected in the editor.
        // Runtime still resolves with status_pct; this key is for authoring UX.
        public string status_level_key;

        // Hierarchy level key: selects size/label/effects/reveal-delay from
        // the wall's hierarchy_levels table (section 2.3). Empty/missing ->
        // MarkerView uses MarkerHierarchyResolver.Fallback.
        public string hierarchy_level_key;

        // Hero icon replacement (section 2.3): opts into overriding just this
        // POI's symbol icon via custom_symbol_key. Category fill colour, ring,
        // and badge are unaffected. Only meaningful when true.
        public bool has_custom_symbol;

        // Icon key from IconLibrary.asset used when has_custom_symbol is true.
        public string custom_symbol_key;

        // This POI's Detail Card blocks (_3.1 section 5.2). Card text is NOT searched: name and summary
        // stay the searchable fields.
        public POICardData card = new();

        // This POI's guide script (Editor node 3.3.7): its written tour's steps, or "card" (the tour made from the card)
        public GuideScript tour = new();

        // This place's media set (Editor 3.3.4; schema owner = Media, MediaSets.cs): its record ids in the author's order. Absent = the implicit
        // set, the media of the card's blocks in card order (MD-302); nothing is written for it
        public PlaceMediaSet media = new();

        // This place's Media here on the wall (3.3.5 places.a-poi.on-the-wall; the Lab's world.onWall): its Wall Life uses, each an
        // EffectUse as the wall's own in wall-life.json
        public List<EffectUse> on_wall = new();

        // Through time (3.3.1 Identity's Built, Lost in and Today; the Lab's p.built, p.lostIn, p.today.state; WallTime's presence
        // reads them through PlaceTimeFacts.Of): the years it was built (the first counts; empty = it stands at every year), the year it
        // was lost (0 = none: a place whose Today is Gone is proposed lost at the wall's event year) and how it stands today
        public List<int> built = new();
        public int lost_in;
        public PlaceToday today = new();

        // Coming soon (place.schema.json soon; On tap's "soon" tag): the place shows on the wall with no card yet
        public bool soon;

        // Its region shapes, in wall units (3.3.2 Region shapes and knots; place.schema.json regions): its outline and named parts
        public List<WallShape> regions = new();

        // The author's note: where the place was taken from, its checks, its print (place.schema.json note); never shown
        [AuthorOnly("an author's note on the place (sources, checks); no runtime code reads it")]
        public string note = "";

        public void OnBeforeSerialize()
        {
        }

        public void OnAfterDeserialize()
        {
            // Position needs no guard: JsonUtility synthesizes a zero-initialized
            // PositionData for an absent position, and null vs (0,0,0) is functionally
            // equivalent (both resolve to origin at runtime). No extra null-restoring
            // flag is needed -- simpler, and the distinction has no consumer.

            if (!has_status)
            {
                status_pct = 0f;
                status_unknown = false;
                status_level_key = null;
            }

            // JSON can serialize a nullable List<T> as null; guard against it so
            // downstream search-index code never NPEs on absent keyword lists.
            if (search_keywords == null)
                search_keywords = new();
            if (search_keyword_fields == null)
                search_keyword_fields = new();
            card ??= new POICardData();
            card.blocks ??= new List<BlockInstanceData>();
            tour ??= new GuideScript();
            tour.steps ??= new List<GuideStep>();
            media ??= new PlaceMediaSet();
            media.items ??= new List<string>();
            built ??= new List<int>();
            today ??= new PlaceToday();
            today.name ??= new List<ScopeCell>();
            regions ??= new List<WallShape>();
        }
    }

    // How a place stands today (3.3.1 > Today; the Lab's p.today). Its spot, source and name today are Geo's rows (M9), added then
    [Serializable]
    public class PlaceToday
    {
        // PlaceTodayStates: standing, altered (in part), gone; empty = not said
        public string state = "";

        // What it is called today, per language (place.schema.json today.name): "o Castelo de São Jorge"
        [VisitorText, Scoped(ScopeKind.Ui)]
        public List<ScopeCell> name = new();
    }

    // The words a place's Today state holds
    public static class PlaceTodayStates
    {
        public const string Standing = "standing";
        public const string Altered = "altered";
        public const string Gone = "gone";
    }

    [Serializable]
    public class PositionData
    {
        public float x;
        public float y;
        public float z;

        public Vector3 ToVector3() => new(x, y, z);
    }

    // Per-POI keyword list for one custom SearchFieldDefinition.
    // Stored in POIData.search_keyword_fields.
    // The runtime POISearchIndex indexes all keywords at RANK_KEYWORD regardless
    // of which field they came from; field_key is purely an authoring-time seam
    // that keeps the Editor organised.
    [Serializable]
    public class POISearchKeywordField
    {
        // Matches SearchFieldDefinition.key on the wall config.
        public string field_key;

        // The actual keyword strings for this field on this POI.
        public List<string> keywords = new();
    }
}
