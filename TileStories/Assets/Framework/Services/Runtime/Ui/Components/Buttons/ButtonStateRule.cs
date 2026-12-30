// The button states' rules, pure: hierarchy, role hue, Selected tone, lit glyph.
// Level 3 (U-CL KIT-U3, AT-272/266/277/269, AT-124): each element state's pick -- the level-1 surface and level-2 marks it wears, read as
// words from the theme (`--ts-el-*`, valores.md) -- the disc's seven states, the chevron's line, a role's group colour (`--ts-family-*`).
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.LookKit;

namespace TileStories.Services
{
    public static class ButtonStateRule
    {
        public static float StrongSaturation => KitTheme.Number("--ts-state-strong-saturation");
        public static float StrongLightness => KitTheme.Number("--ts-state-strong-lightness");
        public static float LightSaturation => KitTheme.Number("--ts-state-light-saturation");
        public static float LightLightness => KitTheme.Number("--ts-state-light-lightness");
        public static float InkOnStrongAbove => KitTheme.Number("--ts-state-ink-on-strong-above");

        public const string PickPrefix = "--ts-el-", FamilyPrefix = "--ts-family-";
        public const string NoFace = "no-face";

        public const string Story = "story", Guide = "guide", Save = "save", Media = "media", Play = "play", Saved = "saved";
        public static readonly string[] Roles = { Story, Guide, Save, Media, Play, Saved };

        public static readonly IReadOnlyDictionary<string, string> RoleHueToken = new Dictionary<string, string>
        {
            { Guide, "--ts-el-role-hue-guide" }, { Story, "--ts-el-role-hue-story" }, { Media, "--ts-el-role-hue-media" }, { Save, "--ts-el-role-hue-save" },
            { Play, "--ts-el-role-hue-play" }, { Saved, "--ts-el-role-hue-saved" },
        };

        public static float? RoleHue(string role) => role != null && RoleHueToken.TryGetValue(role, out string token) ? KitTheme.Number(token) : (float?)null;

        public enum State { Normal = 0, Cta = 1, Selected = 2, CtaSelected = 3 }

        public enum DiscState { Disabled, Light, Normal, Coloured, Chosen, Cta, CtaChosen, DisabledChosen }

        public enum ChevronLine { Accent, Cta }

        public static readonly IReadOnlyDictionary<DiscState, string> DiscPick = new Dictionary<DiscState, string>
        {
            { DiscState.Disabled, PickPrefix + "disc-normal" }, { DiscState.Light, PickPrefix + "disc-light" }, { DiscState.Normal, PickPrefix + "disc-normal" },
            { DiscState.Coloured, PickPrefix + "disc-coloured" }, { DiscState.Chosen, PickPrefix + "disc-chosen" }, { DiscState.Cta, PickPrefix + "disc-cta" },
            { DiscState.CtaChosen, PickPrefix + "disc-cta-chosen" }, { DiscState.DisabledChosen, PickPrefix + "disc-chosen" },
        };

        public static readonly string[] PickNames =
        {
            "disc-normal", "disc-light", "disc-coloured", "disc-chosen", "disc-cta", "disc-cta-chosen", "disc-path", "chevron-accent", "chevron-cta",
            "button-main", "button-glass", "button-tonal", "button-positive", "chip", "chip-on", "field-button", "field-content",
            "segmented-well", "segmented-key", "switch-track", "switch-on", "switch-knob", "slider-track", "slider-fill", "slider-knob",
            "azu", "dot", "status-disc", "period-key", "period-key-on", "badge", "progress-track", "progress-fill",
        };

        public static readonly string[] Tokens = PickNames.Select(n => PickPrefix + n)
            .Concat(new[] { "about", "stories", "media", "play", "visit" }.Select(g => FamilyPrefix + g))
            .Concat(new[] { "--ts-disc-s", "--ts-disc-m", "--ts-disc-l", "--ts-disc-label-gap", "--ts-disc-point" }).ToArray();

        public static string ButtonPick(string kind) =>
            kind == "text" ? null : PickPrefix + "button-" + (System.Array.IndexOf(OwnPickKinds, kind) >= 0 ? kind : "glass");

        private static readonly string[] OwnPickKinds = { "main", "tonal", "positive" };

        public static string ChevronPick(ChevronLine line) => PickPrefix + (line == ChevronLine.Cta ? "chevron-cta" : "chevron-accent");

        public static string ChevronInk(ChevronLine line) => line == ChevronLine.Cta ? TsSurface.GoldInk : TsSurface.AccentInk;

        public static DiscState DiscOf(bool enabled, bool light, string group, State state)
        {
            if (!enabled) return Strong(state) ? DiscState.DisabledChosen : DiscState.Disabled;
            if (state == State.CtaSelected) return DiscState.CtaChosen;
            if (state == State.Cta) return DiscState.Cta;
            if (state == State.Selected) return DiscState.Chosen;
            if (light) return DiscState.Light;
            return string.IsNullOrEmpty(group) ? DiscState.Normal : DiscState.Coloured;
        }

        public static readonly IReadOnlyDictionary<string, string> GroupOfRole = new Dictionary<string, string>
        {
            { Story, "stories" }, { Media, "media" }, { Play, "play" }, { Save, "visit" }, { Saved, "visit" }, { Guide, "about" },
        };

        public static readonly string[] Groups = { "about", "stories", "media", "play", "visit", "guides", "community", "animate" };

        public static string GroupOf(string role) => role != null && GroupOfRole.TryGetValue(role, out string g) ? g : "";

        public static string FamilyToken(string group) => string.IsNullOrEmpty(group) ? "" : FamilyPrefix + group;

        public static ElementPick Pick(ThemeResolver theme, string token)
        {
            if (theme != null && theme.TryPick(token, out string words)) return ElementPick.Parse(words);
            theme?.Missing(token);
            return ElementPick.Parse("raised auto");
        }

        public const string FormStrong = "strong";
        public const string FormChecked = "checked";

        public static State Of(bool cta, bool selected) => selected ? (cta ? State.CtaSelected : State.Selected) : (cta ? State.Cta : State.Normal);

        public const string WallGlyph = TsIcons.OnTheWall;
        public static bool LitByDefault(string icon) => TsIcons.IsLitByDefault(icon);

        public static bool Bold(State shown, bool on) => Strong(shown) || on;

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

namespace TileStories.Services
{
    public readonly struct ElementPick
    {
        public readonly SurfaceDepth Depth;
        public readonly SurfaceStep Step;
        public readonly SurfaceTone Tone;
        public readonly LineMark Mark;

        public ElementPick(SurfaceDepth depth, SurfaceStep step, SurfaceTone tone, LineMark mark)
        {
            Depth = depth; Step = step; Tone = tone; Mark = mark;
        }

        public static ElementPick Parse(string words)
        {
            var depth = SurfaceDepth.Raised;
            var step = SurfaceStep.Auto;
            var tone = SurfaceTone.Normal;
            var mark = LineMark.None;
            foreach (string w in (words ?? "").Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                switch (w)
                {
                    case "raised": depth = SurfaceDepth.Raised; break;
                    case "flat": depth = SurfaceDepth.Flat; break;
                    case "sunk": depth = SurfaceDepth.Sunk; break;
                    case "auto": step = SurfaceStep.Auto; break;
                    case "n1": step = SurfaceStep.N1; break;
                    case "n2": step = SurfaceStep.N2; break;
                    case "n3": step = SurfaceStep.N3; break;
                    case "light": step = SurfaceStep.Light; break;
                    case "normal": tone = SurfaceTone.Normal; break;
                    case "chosen": tone = SurfaceTone.Chosen; break;
                    case "cta": tone = SurfaceTone.Cta; break;
                    case "inverse": tone = SurfaceTone.Inverse; break;
                    case "wash": tone = SurfaceTone.Wash; break;
                    case "+cta": mark |= LineMark.Cta; break;
                    case "+chosen": mark |= LineMark.Chosen; break;
                    case "+bare": mark |= LineMark.Bare; break;
                    case "+path": mark |= LineMark.Path; break;
                    case "+off": mark |= LineMark.Off; break;
                    case "+brushless": mark |= LineMark.Brushless; break;
                    default: throw new System.FormatException("an element pick has no word '" + w + "' (in '" + words + "')");
                }
            }
            return new ElementPick(depth, step, tone, mark);
        }

        public ElementPick With(LineMark more) => new(Depth, Step, Tone, Mark | more);

        public ElementPick Chosen() => new(Depth, Step, SurfaceTone.Chosen, Mark);

        public override string ToString()
        {
            var words = new List<string> { Depth.ToString().ToLowerInvariant(), Step.ToString().ToLowerInvariant() };
            if (Tone != SurfaceTone.Normal) words.Add(Tone.ToString().ToLowerInvariant());
            foreach (LineMark m in new[] { LineMark.Cta, LineMark.Chosen, LineMark.Bare, LineMark.Path, LineMark.Off, LineMark.Brushless })
                if ((Mark & m) != 0) words.Add("+" + m.ToString().ToLowerInvariant());
            return string.Join(" ", words);
        }
    }
}
