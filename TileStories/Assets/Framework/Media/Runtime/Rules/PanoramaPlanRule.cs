using UnityEngine;

namespace TileStories.Media
{
    // The view cone on a 360's mini-plan (MD-14, 472), pure: the two bearings, in degrees from the wall's north, 0-360, between which the
    // viewer sees. north = the bearing of the picture's centre; yaw = where the viewer looks from there; fov = the field of view.
    public static class PanoramaPlanRule
    {
        public static (float From, float To) Cone(float northDeg, float yawDeg, float fovDeg)
        {
            float centre = northDeg + yawDeg, half = Mathf.Max(0f, fovDeg) * 0.5f;
            return (Mathf.Repeat(centre - half, 360f), Mathf.Repeat(centre + half, 360f));
        }
    }
}
