using System;

namespace TileStories
{
    // One cell of a Language-only value (common.schema.json $defs/LangCell; the Lab's scope.js SCOPE_KINDS.ui): key "en", its
    // value. A new data family is born with cells (common.schema.json Version), so time.json's T fields are lists of these.
    // SHARED: it belongs with the other common data records (Wall/Runtime/Data, the TileStories.Data assembly). If the M1 data
    // split already added a LangCell, use that one and do not add this file (README section 1).
    [Serializable]
    public class LangCell
    {
        public string key = "";
        public string value = "";
    }
}
