// Where the demo camera stands to see a handled piece's depth.
// 1.2.8 › Handling's View row and the prints: in front, 45 degrees left or right, from the side, or between (60 degrees, nearer: the gap behind a tilted piece); the mock tracker takes the pose (MockLocalizationProvider.Place). Dev only (TileStories.DevTools).
// Pure: the piece's centre, the wall's inward normal and up, the distance that fills Fill of the screen's width (Distance), the piece set Raise of the screen above its centre.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Wall
{
    public enum DemoView { Front, Left45, Right45, Side, Between }

    public static class DemoViewRule
    {
        public const float DistanceM = 1.2f, BetweenShare = 0.75f, Fill = 0.55f, Raise = 0.12f;

        public static readonly IReadOnlyList<DemoView> Views = new[] { DemoView.Front, DemoView.Left45, DemoView.Right45, DemoView.Side, DemoView.Between };

        public static string Name(DemoView v) => v switch
        {
            DemoView.Left45 => "45° left",
            DemoView.Right45 => "45° right",
            DemoView.Side => "Side",
            DemoView.Between => "Between piece and wall",
            _ => "Front",
        };

        public static float Yaw(DemoView v) => v switch
        {
            DemoView.Left45 => -45f,
            DemoView.Right45 => 45f,
            DemoView.Side => 75f,
            DemoView.Between => 60f,
            _ => 0f,
        };

        public static float Distance(float widthM, float hfovDeg, float fill = Fill) =>
            widthM / 2f / (fill * Mathf.Tan(Mathf.Clamp(hfovDeg, 1f, 179f) * Mathf.Deg2Rad / 2f));

        public static Pose Of(DemoView v, Vector3 centre, Vector3 intoWall, Vector3 up, float distanceM = DistanceM, float vfovDeg = 0f, float raise = 0f)
        {
            var dir = Quaternion.AngleAxis(Yaw(v), up) * -intoWall.normalized;
            float d = v == DemoView.Between ? distanceM * BetweenShare : distanceM;
            var at = centre + dir * d;
            var aim = centre - up.normalized * (d * Mathf.Tan(vfovDeg * Mathf.Deg2Rad / 2f) * 2f * raise);
            return new Pose(at, Quaternion.LookRotation(aim - at, up));
        }
    }
}
