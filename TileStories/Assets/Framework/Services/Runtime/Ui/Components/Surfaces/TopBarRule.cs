// The top bar's surfaces as fade stops: Gradient (the page's colour solid under the whole row, then the ramp: AT-204/214), Page and // Over a picture; Line, the foot line across the bar (AT-214 B: clear at the sides, full ink over the middle share).
using System.Collections.Generic;
using TileStories.LookKit;
using UnityEngine;

namespace TileStories.Services
{
    public static class TopBarRule
    {
        public static float RampKnee => KitTheme.Number("--ts-topbar-fade-knee");
        public static float KneeAlpha => KitTheme.Number("--ts-topbar-fade-knee-alpha");
        public static List<FadeStop> Gradient(Color from, float height, float rowFoot)
        {
            float solid = float.IsNaN(rowFoot) ? 0f : Mathf.Clamp(rowFoot, 0f, height);
            return Page(from, from.a, solid, height - solid);
        }

        public const float LineIn = 0.3f;

        public static List<FadeStop> Line(Color ink, float width)
        {
            var clear = ink;
            clear.a = 0f;
            float w = Mathf.Max(0f, width);
            return new List<FadeStop> { new(0f, clear), new(w * LineIn, ink), new(w * (1f - LineIn), ink), new(w, clear) };
        }

        public static float SolidTo(float buttonsFoot, float under) =>
            float.IsNaN(buttonsFoot) || buttonsFoot <= 0f ? 0f : buttonsFoot + Mathf.Max(0f, under);

        public static List<FadeStop> Page(Color sheet, float alpha, float solidTo, float fade)
        {
            var top = sheet;
            top.a = Mathf.Clamp01(alpha);
            var knee = top;
            knee.a = top.a * KneeAlpha;
            var clear = top;
            clear.a = 0f;
            solidTo = Mathf.Max(0f, solidTo);
            fade = Mathf.Max(0f, fade);
            return new List<FadeStop> { new(0f, top), new(solidTo, top), new(solidTo + fade * RampKnee, knee), new(solidTo + fade, clear) };
        }

        public static List<FadeStop> Veil(Color dark, float alpha, float height)
        {
            if (height <= 0f) return null;
            var top = dark;
            top.a = Mathf.Clamp01(alpha);
            var clear = dark;
            clear.a = 0f;
            return new List<FadeStop> { new(0f, top), new(height, clear) };
        }

        public static bool OverPicture(float pictureBottom, float barFoot) =>
            !float.IsNaN(pictureBottom) && !float.IsNaN(barFoot) && pictureBottom > barFoot;
    }
}
