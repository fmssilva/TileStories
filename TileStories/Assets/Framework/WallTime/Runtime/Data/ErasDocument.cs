using System;
using System.Collections.Generic;

namespace TileStories.Data
{
    // The wall's eras: Apps/<Wall>/Data/eras.json (Editor node 8.2 Terms > Eras; Lab D.wall.terms of kind era, src/card/terms.js).
    // One record read by WallTimeHost into TimeRule.Eras. Inert: fields and lists. A missing file = no eras.
    [Serializable]
    public class ErasDocument
    {
        // The document header (common.schema.json Header)
        public string format = "eras";
        public int version = 1;

        // The eras, in the author's order (TermEntry of kind era)
        public List<TermEntry> terms = new();
    }
}
