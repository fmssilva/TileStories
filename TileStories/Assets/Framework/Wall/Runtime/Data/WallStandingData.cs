// Where the visitor stands: safe spots, Too close, the show's spot
// wall.json's standing (Editor 3.1.3 Standing; the Lab's D.wall.spots, tooCloseM, showSpot). Lengths in metres in the wall root's frame,
// the same as a place's position: x along the wall, back out from it. A spot's reach is the stretch of the wall seen well from it.
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    [Serializable]
    public class WallStanding
    {
        public const float TooCloseDefaultM = 1f;

        public List<WallStandingSpot> spots = new();
        public float too_close_m = TooCloseDefaultM;
        public WallShowSpot show_spot = new();

        public bool IsEmpty => (spots == null || spots.Count == 0) && Math.Abs(too_close_m - TooCloseDefaultM) < 1e-4f && (show_spot == null || !show_spot.has_spot);
    }

    [Serializable]
    public class WallStandingSpot
    {
        public string id = "";
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new();
        public float x_m;
        public float back_m = 2.6f;
        public float reach_from_m;
        public float reach_to_m;
    }

    [Serializable]
    public class WallShowSpot
    {
        public bool has_spot;
        public float x_m;
        public float back_m = 5.5f;
    }
}
