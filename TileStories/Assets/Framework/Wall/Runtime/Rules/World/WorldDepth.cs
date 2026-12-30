// How far each world thing stands in front of the wall.
// The wall's forward points into the wall, so «in front» is against it; Cm is the view-independent sort key WorldStackRule.Depth reads (U-WC2-DEPTH, §20g A).
// MarkerCm: a wall-plane place's marker, the default of 1.2.8 Classes › Marker › In front of the wall (WorldClassResolver.MarkerCmOf); SkinCm: where a snapped piece sorts; FrontCm: the first floating layer (FrontOf: an item's own world.depth instead, -1 = this); LiftCm: a piece's body off the wall; PanelCm: the wall panel, the default of Classes › Wall panel › In front of the wall (WorldClassResolver.PanelCmOf).
using UnityEngine;

namespace TileStories.Wall
{
    public static class WorldDepth
    {
        public const float MarkerCm = 5f, SkinCm = 5.5f, FrontCm = 10f, LiftCm = 1f, PanelCm = 10f, MaxCm = 200f;

        public const string LifeLiftToken = "--ts-mat-life-lift-cm";

        public static float LifeLiftCm => TileStories.Services.KitTheme.Number(LifeLiftToken);

        public static float Cm(Vector3 point, Vector3 wallAt, Vector3 wallForward) =>
            -Vector3.Dot(point - wallAt, wallForward.normalized) * 100f;

        public static Vector3 Off(Vector3 wallForward, float cm) => -wallForward.normalized * (cm / 100f);

        public static Vector3 OnWall(Vector3 point, Vector3 wallAt, Vector3 wallForward) => point + Off(wallForward, -Cm(point, wallAt, wallForward));

        public static float FrontOf(float dataCm) => dataCm >= 0f ? Mathf.Clamp(dataCm, LiftCm, MaxCm) : FrontCm;

        public static float FloatM(double arrangeCm, float frontCm = FrontCm) => (float)((frontCm + arrangeCm - LiftCm) / 100.0);

        public static bool Lifts(bool wallHasPlane, Vector3 dataPosition) => wallHasPlane && Mathf.Abs(dataPosition.z) < 1e-5f;

        public static Vector3 Lifted(Vector3 localPosition, bool wallHasPlane, float cm = MarkerCm) =>
            Lifts(wallHasPlane, localPosition) ? localPosition + Off(Vector3.forward, cm) : localPosition;
    }
}
