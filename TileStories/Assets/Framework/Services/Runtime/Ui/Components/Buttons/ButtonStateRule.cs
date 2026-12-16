using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // The button states' rules, pure: the hierarchy, the role hue and its strong Selected tone; the on-the-wall glyph lit by default (AT-124).
    // The App tab's button states (AT-25, AT-32; the OT5 board, design_review/ot5/src/inject4.js, inject6.js): CTA + Selected > Selected >
    // CTA > Normal.
    //   - Selected = the button painted strong: its own role hue at saturation 90 %, lightness 52 % (light pink -> deep pink), so a group
    //     keeps its colour family; a button with no hue (or the look's hues off: the Button colours knob on Accent) takes the accent.
    //   - CTA = the normal face lit by the wall's gold (TsHalo, GlowRule), a touch bigger and raised; CTA + Selected = both.
    //   - The hue: the theme's role lip (Playful's --ts-role-<r>-lip); a look whose role tokens carry no hue (Glass) takes RoleHue.
    public static class ButtonStateRule
    {
        public static float StrongSaturation => KitTheme.Number("--ts-state-strong-saturation");
        public static float StrongLightness => KitTheme.Number("--ts-state-strong-lightness");
        public static float LightSaturation => KitTheme.Number("--ts-state-light-saturation");
        public static float LightLightness => KitTheme.Number("--ts-state-light-lightness");
        // Above this relative luminance the strong face takes the dark ink, else white words (the Lab's onStrong)
        public static float InkOnStrongAbove => KitTheme.Number("--ts-state-ink-on-strong-above");

        // The action roles, written once (U-CL K6, C1-1): the theme's --ts-role-<role> tokens, TsPressable.Role, the pointer's kinds and the
        // celebration's colours name these (the ActionRole enum is their action side). Saved is the saved place's role (no action carries it).
        public const string Story = "story", Guide = "guide", Save = "save", Media = "media", Play = "play", Saved = "saved";
        public static readonly string[] Roles = { Story, Guide, Save, Media, Play, Saved };

        // The App tab's role hues (degrees) for a look whose role tokens carry none: Guide sun, About sky, Media pink, Save mint, Play grape
        // (the theme's --ts-role-hue-<role>, U-CL K9b)
        public static readonly IReadOnlyDictionary<string, string> RoleHueToken = new Dictionary<string, string>
        {
            { Guide, "--ts-role-hue-guide" }, { Story, "--ts-role-hue-story" }, { Media, "--ts-role-hue-media" }, { Save, "--ts-role-hue-save" },
            { Play, "--ts-role-hue-play" }, { Saved, "--ts-role-hue-saved" },
        };

        // A role's App tab hue (degrees), or null for no role
        public static float? RoleHue(string role) => role != null && RoleHueToken.TryGetValue(role, out string token) ? KitTheme.Number(token) : (float?)null;

        public enum State { Normal = 0, Cta = 1, Selected = 2, CtaSelected = 3 }

        public const string FormStrong = "strong";
        public const string FormChecked = "checked";

        // The state a button shows (the hierarchy is the enum's order)
        public static State Of(bool cta, bool selected) => selected ? (cta ? State.CtaSelected : State.Selected) : (cta ? State.Cta : State.Normal);

        public const string WallGlyph = "onWall";
        public static bool LitByDefault(string icon) => icon == WallGlyph;

        public static bool Lit(State s) => s == State.Cta || s == State.CtaSelected;
        public static bool Strong(State s) => s == State.Selected || s == State.CtaSelected;

        // The hue (degrees) of a role: the theme's lip when it carries one (alpha > 0), else the App tab's; null = no hue
        public static float? HueOf(string role, Color? themeLip)
        {
            if (string.IsNullOrEmpty(role)) return null;
            if (Carries(themeLip)) return Hue(themeLip.Value);
            return RoleHue(role);
        }

        // The theme's role tone carries a hue (Playful's lips do; Glass's are clear)
        public static bool Carries(Color? themeLip) => themeLip.HasValue && themeLip.Value.a > 0.01f && Saturation(themeLip.Value) > 0.05f;

        // The face a role button shows when its hues are on: Selected the strong tone, Normal the light one (a look whose role tokens
        // carry no hue: the theme's own role face otherwise); null = leave the USS face (no hue, hues off, or a Normal the theme draws)
        public static Color? Face(State state, float? hue, bool huesOn, bool themeHasHue)
        {
            if (!huesOn || !hue.HasValue) return null;
            if (Strong(state)) return StrongOf(hue.Value);
            return themeHasHue ? (Color?)null : LightOf(hue.Value);
        }

        public static Color StrongOf(float hueDeg) => Hsl(hueDeg, StrongSaturation, StrongLightness);
        public static Color LightOf(float hueDeg) => Hsl(hueDeg, LightSaturation, LightLightness);

        // The words and icon colour on a strong face: the dark ink on a light face, else the light one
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

        public static float Luminance(Color c)
        {
            static float L(float v) => v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
            return 0.2126f * L(c.r) + 0.7152f * L(c.g) + 0.0722f * L(c.b);
        }

        // An HSL colour (hue in degrees), through HSV (Unity's own conversion)
        public static Color Hsl(float hDeg, float s, float l)
        {
            float v = l + s * Mathf.Min(l, 1f - l);
            float sv = v <= 0f ? 0f : 2f * (1f - l / v);
            return Color.HSVToRGB(Mathf.Repeat(hDeg, 360f) / 360f, sv, v);
        }
    }
}
