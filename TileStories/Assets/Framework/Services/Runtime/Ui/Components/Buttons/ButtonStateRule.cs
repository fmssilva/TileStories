using System.Collections.Generic;
using UnityEngine;
using TileStories.LookKit;

namespace TileStories.Services
{
    // The button states' rules, pure: the hierarchy, the role hue and its strong Selected tone; the on-the-wall glyph lit by default (AT-124).
    // The App tab's button states (AT-25, AT-32; the OT5 board, design_review/ot5/src/inject4.js, inject6.js): CTA + Selected > Selected >
    // CTA > Normal. The strong tone is the look's --ts-state-strong-* (a dark look dimmer, AT-221), read on the element by ButtonStates.
    public static class ButtonStateRule
    {
        public static float StrongSaturation => KitTheme.Number("--ts-state-strong-saturation");
        public static float StrongLightness => KitTheme.Number("--ts-state-strong-lightness");
        public static float LightSaturation => KitTheme.Number("--ts-state-light-saturation");
        public static float LightLightness => KitTheme.Number("--ts-state-light-lightness");
        public static float InkOnStrongAbove => KitTheme.Number("--ts-state-ink-on-strong-above");

        public const string Story = "story", Guide = "guide", Save = "save", Media = "media", Play = "play", Saved = "saved";
        public static readonly string[] Roles = { Story, Guide, Save, Media, Play, Saved };

        public static readonly IReadOnlyDictionary<string, string> RoleHueToken = new Dictionary<string, string>
        {
            { Guide, "--ts-role-hue-guide" }, { Story, "--ts-role-hue-story" }, { Media, "--ts-role-hue-media" }, { Save, "--ts-role-hue-save" },
            { Play, "--ts-role-hue-play" }, { Saved, "--ts-role-hue-saved" },
        };

        public static float? RoleHue(string role) => role != null && RoleHueToken.TryGetValue(role, out string token) ? KitTheme.Number(token) : (float?)null;

        public enum State { Normal = 0, Cta = 1, Selected = 2, CtaSelected = 3 }

        public const string FormStrong = "strong";
        public const string FormChecked = "checked";

        public static State Of(bool cta, bool selected) => selected ? (cta ? State.CtaSelected : State.Selected) : (cta ? State.Cta : State.Normal);

        public const string WallGlyph = "onWall";
        public static bool LitByDefault(string icon) => icon == WallGlyph;

        public static bool Lit(State s) => s == State.Cta || s == State.CtaSelected;
        public static bool Strong(State s) => s == State.Selected || s == State.CtaSelected;

        public static float? HueOf(string role, Color? themeLip)
        {
            if (string.IsNullOrEmpty(role)) return null;
            if (Carries(themeLip)) return Hue(themeLip.Value);
            return RoleHue(role);
        }

        public static bool Carries(Color? themeLip) => themeLip.HasValue && themeLip.Value.a > 0.01f && Saturation(themeLip.Value) > 0.05f;

        public static Color? Face(State state, float? hue, bool huesOn, bool themeHasHue, Vector2? strongTone = null)
        {
            if (!huesOn || !hue.HasValue) return null;
            if (Strong(state)) return strongTone.HasValue ? Hsl(hue.Value, strongTone.Value.x, strongTone.Value.y) : StrongOf(hue.Value);
            return themeHasHue ? (Color?)null : LightOf(hue.Value);
        }

        public static Color StrongOf(float hueDeg) => Hsl(hueDeg, StrongSaturation, StrongLightness);
        public static Color LightOf(float hueDeg) => Hsl(hueDeg, LightSaturation, LightLightness);

        public static Color OnStrong(Color face, Color darkInk, Color lightInk) => Luminance(face) > InkOnStrongAbove ? darkInk : lightInk;

        public static float Hue(Color c)
        {
            Color.RGBToHSV(c, out float h, out _, out _);
            return h * 360f;
        }

        private static float Saturation(Color c)
        {
            Color.RGBToHSV(c, out _, out float s, out _);
            return s;
        }

        public static float Luminance(Color c) => ToneRule.Luminance(c);

        public static Color Hsl(float hDeg, float s, float l)
        {
            float v = l + s * Mathf.Min(l, 1f - l);
            float sv = v <= 0f ? 0f : 2f * (1f - l / v);
            return Color.HSVToRGB(Mathf.Repeat(hDeg, 360f) / 360f, sv, v);
        }
    }
}
