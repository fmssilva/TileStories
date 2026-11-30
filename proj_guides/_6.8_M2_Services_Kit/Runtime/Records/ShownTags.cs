using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // What shows (the Lab's core/scope.js item.tags; common.schema.json ShownTags; EDITOR_INDEX section 1.4 "the tags"): never a cell.
    // One tag set on each block, story row, guide step, place, card section and guidance item. No tags (null), or no key, means every
    // Depth and every audience: a new item is for everyone. ShownRule is the one reader and the one writer.
    // SERVICES-OWNED: read by ShownRule, held by the Data records (blocks, steps, places).
    [Serializable]
    public class ShownTags
    {
        // Its importance, 1-10 (1 matters most): Quick tells 1-3, Normal 1-6, Deep all. 0 = none: for every Depth
        public int imp;
        // Its Tell me more's importance, 1-10. 0 = none
        public int more;
        // "none" = Never (on no visit). It is not an importance. "" = shown
        public string len = "";
        // The audiences it is for: never empty when present; every audience is never stored (null or empty = everyone)
        public List<string> aud;
        // The wall's interests it is about (Languages & Terms > 8.2, kind Interest)
        public List<string> interests;
    }
}
