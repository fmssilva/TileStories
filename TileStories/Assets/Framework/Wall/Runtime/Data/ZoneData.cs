// A zone record (zones/<id>.json): its sections and their places
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // One zone: Apps/<Wall>/Data/zones/<id>.json (_6.3 files.md "zones/<id>.json", zone.schema.json; Editor node 3.2, places.a-zone).
    // A zone is a shape on the wall with no card (EDITOR_INDEX 3.2):
    //   - kind "section": a band of the wall. Its band is its shape's x range (a rect from the panel's top to its foot: the
    //     Panorama's three print zones). Sections may leave gaps (the dev wall prints three stretches of a 23.9 m panel);
    //   - kind "find": a detail (a ship, a bell, a cross): its box, and its find tag. The zones sharing a tag are one find, found
    //     at any of them (WallZoneRule.Finds).
    // Areas (parishes, neighbourhoods, hills, the river strip) are zones too (_6.0 "Lisboa em Azulejo"), never places: a later kind.
    // Lab origin: D.wall.zones (src/world/zones.js): {id, kind, name, x1, spot, story, sound} and {id, kind, find, box, riddle, found,
    // pattern, reader, motif}. The hunt's words (riddle, found) are the Games domain's (6.2, M9+); the sound walk's sound is the
    // Stories domain's: neither is here.
    [Serializable]
    public class ZoneData
    {
        public string format = "zone";
        public int version = 1;
        public string id = "";
        public string kind = ZoneKinds.Section;
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new();

        // The screen reader's words, and a find's "For the grown-up" line (Language x Audience cells)
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> reader = new();

        public WallShape shape = new WallShape { type = "rect" };

        // A section: its standing spot (a pick of 3.1.3's safe spots, places.the-wall.standing) and the set's story (Language x
        // Audience cells; the album reads it). A recut keeps both by the section's id (WallSectionRule.Recut)
        public string spot = "";
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> story = new();

        // A find: its tag (the zones sharing it are one find), its Motif term (8.2) and whether it sits on a repeated pattern tile
        // (then never a crop: the hunt's rule, M9+)
        public string find = "";
        public string motif = "";
        public bool pattern;
    }

    public static class ZoneKinds
    {
        public const string Section = "section";
        public const string Find = "find";

        public static bool IsKnown(string kind) => kind == Section || kind == Find;
    }
}
