// The tracking seam: locks, the device's tracking, AR support
using System;
using UnityEngine;

namespace TileStories.Wall
{
    // What a wall tracker reports; WallArSessionHost decides from it (ArSessionRule), the tracker never calls the wall lost.
    //   - OnWallLocalised: every successful localisation, the first included (the session spawns on the first; the host reads each one
    //     as the input's Localised);
    //   - IsLocalised: the wall's pose is known (the first lock happened), CurrentPose the latest;
    //   - Device: the device's own tracking now (AR Foundation's on a phone; the mock's test-settable one in the Editor);
    //   - ArSupported: the phone runs AR (false: a phone without AR, the flat wall).
    // ImmersalWallTracker on a phone, MockLocalizationProvider in the Editor: either drops in with no change to the host.
    public interface IWallTracker
    {
        bool IsLocalised { get; }
        Pose CurrentPose { get; }
        DeviceTracking Device { get; }
        bool ArSupported { get; }

        event Action<Pose> OnWallLocalised;
    }
}
