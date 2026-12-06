using System;

namespace TileStories.Services
{
    // One cell of a value that varies by the visitor's options (the Lab's core/scope.js; common.schema.json WordCell, LangCell and
    // DesignCell are all this shape): its key and its value. The key names only the options of the dimensions the field varies by, in
    // the fixed order (ScopeDimension):
    //   - a design field: "theme:premium|mode:light";
    //   - any other declared field: "audience:fun", "theme:playful|audience:fun";
    //   - a word (kind Words or Ui): its options alone, "en|fun" or "en".
    // An empty cell ("" or absent) is empty; ProfileValues decides what an empty cell shows, in one place.
    // SERVICES-OWNED: the scope's own value type. It lives in TileStories.Services so the scope rules can read it; the Data documents
    // hold lists of it (Data references Services). It replaces the WallTime kit's LangCell (README question 1).
    [Serializable]
    public class ScopeCell
    {
        public string key = "";
        public string value = "";

        public ScopeCell() { }

        public ScopeCell(string key, string value)
        {
            this.key = key ?? "";
            this.value = value ?? "";
        }
    }
}
