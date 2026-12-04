using System;

namespace TileStories.Data
{
    // How the markers follow the wall's time: one mode per wall (2.4 Markers > Through time; the Lab's D.wall.timeMarkers in
    // world/time-wall.js). WallTime's PlacePresenceRule reads it with a place's state at the wall's year.
    [Serializable]
    public class TimeMarkersSettings
    {
        // Before it was built: TimeMarkerModes.Hide, Ghost or Always (shown)
        public string mode = TimeMarkerModes.Hide;

        // Once it is gone: TimeMarkerModes.Hollow or Faded
        public string after = TimeMarkerModes.Hollow;

        // Its year by the name once it is gone: TimeMarkerModes.Short ("-1755"), Full ("until 1755") or OnFocus
        public string tag = TimeMarkerModes.Short;
    }

    // The words TimeMarkersSettings' fields hold
    public static class TimeMarkerModes
    {
        public const string Hide = "hide";
        public const string Ghost = "ghost";
        public const string Always = "always";
        public const string Hollow = "hollow";
        public const string Faded = "faded";
        public const string Short = "short";
        public const string Full = "full";
        public const string OnFocus = "focus";
    }
}
