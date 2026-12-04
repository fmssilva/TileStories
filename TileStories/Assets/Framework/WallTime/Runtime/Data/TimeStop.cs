using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // One stop of an axis (time.schema.json $defs/Stop; _4.11 section 3 Stop). Lab origin: one entry of an axis's stops in
    // src/world/time-plan.js D.wall.time, plus the fields later rounds added there (pic, look, moment, bell) and the one
    // timeAccept writes (from).
    [Serializable]
    public class TimeStop
    {
        public string id = "";

        // One text read by ParseDate: "1147", "c. 1500", "1580s", "today"; a Day axis's stops have none ("")
        public string date = "";

        // Its name: one word with a cell per language and audience ("en|expert", "en|fun": Fun's own words in its cells; time.json
        // v2 folded v1's separate `fun` list into them). An empty cell shows nothing (read through TimeWords.Name)
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new();

        // Importance 1-3: a visit sees the stops up to its rank (TimeRule.Visible). 0 (absent) reads as 1 there and is a
        // TimeValidator problem, as in the Lab
        public int imp;

        // The wall scene it calls (an id of wall-life's scenes): the Years stop with a scene is the wall's event year
        public string scene = "";

        // Fun's ruler shows this UI icon on its tick (words and a picture before numbers)
        public string pic = "";

        // The Day axis: its time-of-day look (an id of the effects' Looks by kind "time of day"); empty = as painted
        public string look = "";

        // The Day axis: the moment it is (an id of the wall's moments: Dusk is the Dusk moment)
        public string moment = "";

        // The Day axis: the sun's phase this stop is (TimeSunPhases: dawn, day, dusk, night; empty = none); the sun at the wall's site
        // finds its Day stop by it (TimeRule.DayStopOfSun), never by the stop's id
        public string sun = "";

        // The Day axis: the hour the churches rang (Expert's top bar, "Vespers - Dusk")
        [Scoped(ScopeKind.Ui)]
        public List<ScopeCell> bell = new();

        // Where an accepted proposal came from, "<from>:<src>" ("built:hilltop_convent"); empty for an authored stop
        public string from = "";
    }
}
