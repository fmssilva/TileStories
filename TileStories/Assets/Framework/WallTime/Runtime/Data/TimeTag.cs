using System;
using System.Collections.Generic;

namespace TileStories.Data
{
    // A When on content (Lab src/world/time-plan.js whenFits's tag; _4.11 section 3 EffectUse.when: TimeTag). A field holding a
    // When is a List<TimeTag>: it fits when every tag fits (an empty list always fits). One tag is one of three shapes:
    //   {axis, stops}     the axis is at one of these stops;
    //   {axis, from, to}  the axis's year lies in the dates' span (either end may be empty);
    //   {zoom, stops}     the highlight's zoom is open at one of these zoom stops;
    //   {axis, era}       the axis's year lies in the wall's era with this key (eras.json terms[]).
    // An empty axis on a stops, dates or era tag reads as the wall's Years axis (TimeTagRule); an empty tag always fits.
    // Lives in Data (the TileStories.Data assembly), so the records of lower domains (an EffectUse) can hold it; the rule that
    // reads it is TimeTagRule.
    [Serializable]
    public class TimeTag
    {
        public string axis = "";
        public List<string> stops = new();
        public string from = "";
        public string to = "";

        // An era's key: the tag is that era's span of years (the Lab's term ids: "er_baroque")
        public string era = "";

        // A highlight's id: a zoom tag (its stops are the zoom's stop ids)
        public string zoom = "";
    }
}
