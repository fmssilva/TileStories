// The top bar's one gradient: 90 % at the top to nothing.
// His rule, 24 Dez: from the host's top edge to the bar's foot, one smooth curve over the whole height (Linear, Smooth, Hold: the
// option sheet; --ts-surf-top-fade's top alpha); the picture switch.
using System.Collections.Generic;
using TileStories.LookKit;
using UnityEngine;

namespace TileStories.Services
{
    public static class TopBarRule
    {
        public const string Linear = "linear", Smooth = "smooth", Hold = "hold";
        public static readonly string[] Curves = { Linear, Smooth, Hold };
        public const string Default = Smooth;
        public const int Steps = 16;

        public static float Share(float t, string curve)
        {
            t = Mathf.Clamp01(float.IsNaN(t) ? 0f : t);
            return curve switch
            {
                Linear => t,
                Hold => t * t,
                _ => t * t * (3f - 2f * t),
            };
        }

        public static float Alpha(float top, float t, string curve) => Mathf.Clamp01(top) * (1f - Share(t, curve));

        public static List<FadeStop> Bar(Color ink, float top, float height, string curve)
        {
            var stops = new List<FadeStop>(Steps + 1);
            float h = Mathf.Max(0f, height);
            for (int i = 0; i <= Steps; i++)
            {
                float t = i / (float)Steps;
                var c = ink;
                c.a = Alpha(top, t, curve);
                stops.Add(new FadeStop(t * h, c));
            }
            return stops;
        }

        public static float SolidTo(float buttonsFoot, float under) =>
            float.IsNaN(buttonsFoot) || buttonsFoot <= 0f ? 0f : buttonsFoot + Mathf.Max(0f, under);

        public static bool OverPicture(float pictureBottom, float barFoot) =>
            !float.IsNaN(pictureBottom) && !float.IsNaN(barFoot) && pictureBottom > barFoot;
    }
}
