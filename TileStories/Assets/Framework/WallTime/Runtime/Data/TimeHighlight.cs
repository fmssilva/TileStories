using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // An event or a short period on an axis, drawn in the accent on the ruler, with its zoom ruler (time.schema.json Axis.highlights;
    // Lab origin: an axis's highlights in src/world/time-plan.js D.wall.time, call 184 c).
    [Serializable]
    public class TimeHighlight
    {
        public string id = "";

        // Its name: one word with a cell per language and audience (Fun's words in the Fun cells; time.json v2)
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new();

        // Its span as two dates read by ParseDate, [from, to] (time.schema.json: an array of two strings); an empty "to" reads as
        // "from". The Lab keeps {from, to}
        public List<string> span = new();

        // The wall scene it opens (an id of wall-life's scenes)
        public string scene = "";

        public TimeZoom zoom = new();
    }

    // A highlight's zoom ruler: the span it opens, its unit and its stops (Lab highlight.zoom {from, to, unit, stops})
    [Serializable]
    public class TimeZoom
    {
        // The span it opens, as the author writes it ("1 Nov 1755, 09:00", "2 Nov 1755"); shown, not parsed
        public string from = "";
        public string to = "";

        // "hours" or "days"
        public string unit = "";

        public List<TimeZoomStop> stops = new();
    }

    // One stop of a zoom ruler (Lab highlight.zoom.stops[i])
    [Serializable]
    public class TimeZoomStop
    {
        public string id = "";

        // The clock's words ("09:40", "Noon") and the day's ("1 November 1755")
        [Scoped(ScopeKind.Ui)]
        public List<ScopeCell> at = new();
        [Scoped(ScopeKind.Ui)]
        public List<ScopeCell> day = new();
        // Its name: one word with a cell per language and audience (Fun's words in the Fun cells; time.json v2)
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new();

        // The scene's still it shows (the earthquake's Calm stills: before, cracks, river, ash) and the act it belongs to
        public string still = "";
        public string act = "";

        // Hours from the zoom's first midnight (33 = 09:00 the next day); has_h false = no hour (TimeRule.ZoomHour reads none)
        // (double, not float: 9.667 stays 9.667 through a save, as the Lab's number does)
        public double h;
        public bool has_h;

        // "on": the city goes on (the wall's uses play); empty: quiet, only a use whose When names this stop plays
        public string life = "";

        // Its own picture (a media ref, "media:<id>")
        public string pic = "";
    }
}
