// The top bar's surfaces as fade stops: Gradient (held to near half its height, U-AT5 study), Page and Over a picture.
using System.Collections.Generic;
using TileStories.LookKit;
using UnityEngine;

namespace TileStories.Services
{
    public static class TopBarRule
    {
        public static float RampKnee => KitTheme.Number("--ts-topbar-fade-knee");
        public static float KneeAlpha => KitTheme.Number("--ts-topbar-fade-knee-alpha");
        public static float GradientHold => KitTheme.Number("--ts-topbar-fade-hold");

        public static List<FadeStop> Gradient(Color from, float height) => Page(from, from.a, height * GradientHold, height * (1f - GradientHold));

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
