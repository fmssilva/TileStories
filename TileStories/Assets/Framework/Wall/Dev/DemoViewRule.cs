// Where the demo camera stands to see a handled piece's depth.
// 1.2.8 › Handling's View and Depth rows and the prints: in front, 45 degrees left or right, from the side, or between (a piece in front of the wall: the camera between its plane and the wall, BetweenBack of the depth behind it and as far beside, looking at its back at 45 degrees; else 60 degrees, nearer); the depths of U-WC2-8h (every view aims at the piece's seat); the mock tracker takes the pose (MockLocalizationProvider.Place). Dev only (TileStories.DevTools).
// Pure: the piece's foot on the wall, the wall's inward normal and up, the distance that fills Fill of the screen's width (Distance), the piece set Raise of the screen above its centre; Frame: the fill and raise that set a box at Share of the free area, on its centre; Within: the distance near enough that a printed wall fills the view's height (U-WC2-7b).
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Wall
{
    public enum DemoView { Front, Left45, Right45, Side, Between }

    public enum DemoDepth { Wall, Front, Behind, Through }

    public static class DemoViewRule
    {
        public const float DistanceM = 1.2f, BetweenShare = 0.75f, BetweenBack = 0.7f, Fill = 0.55f, Raise = 0.12f;

        public const float FrontM = 0.6f, BehindM = -0.3f;

        public static readonly IReadOnlyList<DemoView> Views = new[] { DemoView.Front, DemoView.Left45, DemoView.Right45, DemoView.Side, DemoView.Between };

        public static readonly IReadOnlyList<DemoDepth> Depths = new[] { DemoDepth.Wall, DemoDepth.Front, DemoDepth.Behind, DemoDepth.Through };

        public static string Name(DemoDepth d) => d switch
        {
            DemoDepth.Front => "In front, 60 cm",
            DemoDepth.Behind => "Behind, 30 cm",
            DemoDepth.Through => "Through the wall",
            _ => "On the wall",
        };

        public static float Metres(DemoDepth d) => d == DemoDepth.Front ? FrontM : d == DemoDepth.Behind ? BehindM : 0f;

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

        public static (float Fill, float Raise) Frame(Rect free, float share, float boxAspect, float screenAspect)
        {
            float byWidth = share * free.width, byHeight = share * free.height / Mathf.Max(1e-4f, boxAspect * screenAspect);
            return (Mathf.Max(1e-3f, Mathf.Min(byWidth, byHeight)), 0.5f - (free.y + free.height / 2f));
        }

        public static float Distance(float widthM, float hfovDeg, float fill = Fill) =>
            widthM / 2f / (fill * Mathf.Tan(Mathf.Clamp(hfovDeg, 1f, 179f) * Mathf.Deg2Rad / 2f));

        public static float Within(float distanceM, float raise, float topM, float bottomM, float vfovDeg)
        {
            float tan = Mathf.Tan(Mathf.Clamp(vfovDeg, 1f, 179f) * Mathf.Deg2Rad / 2f);
            float d = distanceM;
            if (1f - 2f * raise > 1e-3f) d = Mathf.Min(d, topM / ((1f - 2f * raise) * tan));
            if (1f + 2f * raise > 1e-3f) d = Mathf.Min(d, bottomM / ((1f + 2f * raise) * tan));
            return Mathf.Max(0.05f, d);
        }

        public static Pose Of(DemoView v, Vector3 centre, Vector3 intoWall, Vector3 up, float distanceM = DistanceM, float vfovDeg = 0f, float raise = 0f, float depthM = 0f)
        {
            if (v == DemoView.Between && depthM > 0f)
            {
                var seat = centre - intoWall.normalized * depthM;
                var side = Vector3.Cross(up, intoWall).normalized;
                var eye = seat + intoWall.normalized * (depthM * BetweenBack) + side * (depthM * BetweenBack);
                return new Pose(eye, Quaternion.LookRotation(seat - eye, up));
            }
            var dir = Quaternion.AngleAxis(Yaw(v), up) * -intoWall.normalized;
            float d = v == DemoView.Between ? distanceM * BetweenShare : distanceM;
            var target = centre - intoWall.normalized * depthM;
            var at = target + dir * d;
            var aim = target - up.normalized * (d * Mathf.Tan(vfovDeg * Mathf.Deg2Rad / 2f) * 2f * raise);
            return new Pose(at, Quaternion.LookRotation(aim - at, up));
        }
    }
}
