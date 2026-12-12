using System;
using System.Collections.Generic;

namespace TileStories.Data
{
    // A place's media set (places/<id>.json > media; Editor 3.3.4). Layer P.
    //   - items: record ids (m_...) in the author's order. Absent = the implicit set: the media of the place's card blocks in card
    //     order, each matched to its record by file (MD-302); nothing is written for it.
    //   - blocks: the wow blocks the card adds for the set (MD-142): "" = auto, best_of, none.
    // A route or a zone reads the sets of its places and never copies them (MD-32, 38); their own sets are planned.
    [Serializable]
    public class PlaceMediaSet
    {
        public List<string> items = new List<string>();
        public string blocks = "";
    }

    // The whole wall's media set (media-kit.json > set; Editor 3.1.8): record ids in the author's order
    [Serializable]
    public class WallMediaSet
    {
        public List<string> items = new List<string>();
    }
}
