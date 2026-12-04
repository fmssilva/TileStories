using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // One axis of the wall's time: a line of stops (time.schema.json $defs/Axis; _4.11 section 3 Axis). Lab origin: one entry of
    // D.wall.time.axes in src/world/time-plan.js. A Day axis is an axis of kind "day" (there is no DayAxis type, _4.11 section 9 q5).
    [Serializable]
    public class TimeAxisDefinition
    {
        public string id = "";

        // TimeAxisKinds.Years or TimeAxisKinds.Day
        public string kind = TimeAxisKinds.Years;

        // The axis's name in every language (common.schema.json T: a list of language cells)
        [Scoped(ScopeKind.Ui)]
        public List<ScopeCell> name = new();

        // The id of the stop the wall rests at (the Years axis: c. 1700 "as painted"; the day: the morning)
        public string home = "";

        // The ruler's spacing ("sequential"); read by the time control's view, no rule reads it
        public string scale = "";

        // The stops in the axis's order (a Years axis: in time order, TimeValidator checks it)
        public List<TimeStop> stops = new();

        // The events or short periods drawn on the axis, each with its zoom ruler
        public List<TimeHighlight> highlights = new();

        // A circle (the day): past its last stop it blends on into its first (Lab cyclic, call 196 (3))
        public bool cyclic;

        // The Day axis: the visitor's real hour as an offer, "offer" or "off" (Lab realHour)
        public string real_hour = TimeAxisKinds.RealHourOffer;

        // The Day axis: the venue's opening hours (Lab hours {open, close}), read by SolarRule.VenueOpen
        public VenueHours hours = new();
    }

    // The venue's opening hours, "HH:MM" each; empty = not set
    [Serializable]
    public class VenueHours
    {
        public string open = "";
        public string close = "";
    }

    // The fixed words of an axis's fields
    public static class TimeAxisKinds
    {
        public const string Years = "years";
        public const string Day = "day";
        public const string RealHourOffer = "offer";
        public const string RealHourOff = "off";
    }

    // The sun's phases a Day stop may be (TimeStop.sun; SolarRule's SunPhaseKind by name)
    public static class TimeSunPhases
    {
        public const string Dawn = "dawn";
        public const string Day = "day";
        public const string Dusk = "dusk";
        public const string Night = "night";
    }
}
