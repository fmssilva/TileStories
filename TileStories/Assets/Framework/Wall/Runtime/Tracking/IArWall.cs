// The wall an AR placement stands on
using System;
using UnityEngine;
using TileStories.Data;

namespace TileStories.Wall
{
    // The wall an AR placement stands on (the card's place-in-AR, _3.1 step 10B.1): whether it is localised, its frame (the POI positions'
    // frame), where the viewer stands in it and a POI marker's size. The wall scene's is WallArSurface (WallSession + IWallTracker); the
    // gallery and tests hand a ManualArWall. IsLocalised is the AR session's WallSteady (WallArSessionHost): what LookAwayRule reads
    // as Tracking for Guide and Routes.
    public interface IArWall
    {
        bool IsLocalised { get; }
        event Action LocalisationChanged;
        Transform Root { get; }
        bool TryGetViewer(out Vector3 wallPosition);
        // The diameter of this POI's marker in the wall frame (its hierarchy level's size)
        float MarkerDiameterOf(POIData poi);
    }
}
