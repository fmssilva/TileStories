// The top bar gradient: flat to the hold point, then fading.
// U-KIT-TOPBAR-D: max per look (--ts-surf-top-max); hold = the middle of the bar's lowest element, or a fixed share (--ts-surf-top-hold,
// 0 = auto); the foot always nothing; the picture switch.
using System.Collections.Generic;
using TileStories.LookKit;
using UnityEngine;

namespace TileStories.Services
{
    public static class TopBarRule
    {
        public const int Steps = 16;

        public static float HoldOf(float holdPx, float height)
        {
            float h = Mathf.Max(0f, float.IsNaN(height) ? 0f : height);
            return float.IsNaN(holdPx) ? 0f : Mathf.Clamp(holdPx, 0f, h);
        }

        public static float HoldPx(float share, float autoPx, float height) =>
            !float.IsNaN(share) && share > 0f ? Mathf.Min(share, 1f) * Mathf.Max(0f, height) : autoPx;

        public static float Fall(float y, float holdPx, float height)
        {
            float h = Mathf.Max(0f, float.IsNaN(height) ? 0f : height), hold = HoldOf(holdPx, h);
            if (float.IsNaN(y)) return 0f;
            if (h > 0f && y >= h) return 1f;
            if (y <= hold) return 0f;
            float t = Mathf.Clamp01((y - hold) / (h - hold));
            return t * t * (3f - 2f * t);
        }

        public static float Alpha(float max, float y, float holdPx, float height) => Mathf.Clamp01(float.IsNaN(max) ? 0f : max) * (1f - Fall(y, holdPx, height));

        public static List<FadeStop> Bar(Color ink, float max, float holdPx, float height)
        {
            float h = Mathf.Max(0f, float.IsNaN(height) ? 0f : height), hold = HoldOf(holdPx, h);
            var stops = new List<FadeStop>(Steps + 2);
            if (hold > 0f) stops.Add(new FadeStop(0f, With(ink, Alpha(max, 0f, hold, h))));
            for (int i = 0; i <= Steps; i++)
            {
                float y = hold + (h - hold) * i / Steps;
                stops.Add(new FadeStop(y, With(ink, Alpha(max, y, hold, h))));
            }
            return stops;
        }

        private static Color With(Color ink, float a)
        {
            ink.a = a;
            return ink;
        }

        public static float SolidTo(float buttonsFoot, float under) =>
            float.IsNaN(buttonsFoot) || buttonsFoot <= 0f ? 0f : buttonsFoot + Mathf.Max(0f, under);

        public static bool OverPicture(float pictureBottom, float barFoot) =>
            !float.IsNaN(pictureBottom) && !float.IsNaN(barFoot) && pictureBottom > barFoot;
    }
}
