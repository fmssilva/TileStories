using System;
using System.Collections.Generic;

namespace TileStories.Data
{
    // The wall's time: Apps/<Wall>/Data/time.json (_6.3 files.md row time.json; Editor node 3.1.4, Places > The wall > Time).
    // Lab origin: D.wall.time (src/world/time-plan.js, the data block at the top of the file; the loupe from
    // src/world/time-play-plan.js D.wall.time.loupe). Inert: read and written by JsonUtility, so fields, not properties, and
    // lists, not dictionaries. TimeState (runtime) is never stored here.
    [Serializable]
    public class WallTimeDefinition
    {
        // The document header (common.schema.json Header): every Data file carries it
        public string format = "time";
        public int version = 2;

        // The wall's axes in the Editor's order: a Years axis and one Day axis (TimeValidator refuses a second Day axis)
        public List<TimeAxisDefinition> axes = new();

        // The time loupe (3.1 > Time > The time loupe; Unity name TimeLoupeSettings, _4.11 section 2.2)
        public TimeLoupeSettings loupe = new();

        // The ids of the Automatic proposals the author hid (TimeProposalRule: p<year>); _4.11 section 3 "hidden proposals"
        public List<string> hidden = new();

        // The rules a wall may change (Places > The wall's time > Rules; Lab D.wall.time.rules, read by timeRules)
        public WallTimeRules rules = new();

        // The dates the wall marks (Lab TIME_OFFERS.dates, a code literal in the Lab: here data, because a date names this
        // wall's own history and Framework never names a wall). Read by TimeOfferRule.DateOfferOf
        public List<TimeDateOffer> date_offers = new();

        // The wall's quick acts, in order: ids of the Years axis's stops (empty = every act). Read by Stories (M6), checked by
        // TimeValidator (Lab ACT_RULES.quick_acts)
        public List<string> quick_acts = new();
    }

    // The wall's own time rules (Lab timeRules(): its defaults are these initializers)
    [Serializable]
    public class WallTimeRules
    {
        // A visit paused this many minutes comes back to the wall at home; 0 = never (TimeRule.PauseHome)
        public int home_min = 30;

        // One control on screen: the time control and Today's city bar are never open together (Lab oneControl)
        public bool one_control = true;
    }

    // The time loupe's author settings (Lab D.wall.time.loupe {on, stop, look, calm}; time.schema.json "loupe")
    [Serializable]
    public class TimeLoupeSettings
    {
        public bool on = true;

        // The stop the glass opens on (TimeLoupeRule.StopPick falls back to the latest the rim offers)
        public string stop = "";

        // "clear" (the wall's own scale) or "magnify" (TimeLoupeRule.Looks)
        public string look = "clear";

        // Offered at Calm too (off by default: a held drag over the wall is tiring)
        public bool calm;
    }

    // A date the wall marks (Lab TIME_OFFERS.dates[i] {md, stop, aud, solemn, line})
    [Serializable]
    public class TimeDateOffer
    {
        // Month and day, "MM-DD" ("11-01")
        public string md = "";

        // The Years stop it offers (an id of the Years axis's stops)
        public string stop = "";

        // The audiences it is offered to ("expert"); never offered to the others
        public List<string> aud = new();

        // Sober and once (the Solemn frame)
        public bool solemn;

        // The guide's line key (the word table)
        public string line = "";
    }
}
