using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The author's and the phone's side of the profile (the Lab's D.app, wallThemeAt(null) and profileEnv): each dimension's options
    // from its owner, the visitor's defaults, the wall's theme picks and what the phone says. The host fills it from the records
    // (app/profiles.json, the theme, the wall's theme) and the device.
    public sealed class ProfileContext
    {
        // App > 1.1: the audiences (expert, fun) and the depths (quick, normal, deep), in order
        public IReadOnlyList<string> Audiences = new string[0];
        public IReadOnlyList<string> Lengths = new string[0];
        // App > 1.1 The visitor's defaults
        public string DefaultAudience = "";
        public string DefaultLength = "";
        // Each audience's age band (App > 1.1 The audiences: Expert 12+, Fun 7-11)
        public IReadOnlyDictionary<string, string> AgeBands = new Dictionary<string, string>();
        // The theme's Themes (each wears a style) and modes, and its own default mode
        public IReadOnlyList<string> Themes = new string[0];
        public IReadOnlyList<string> Modes = new string[0];
        public string ThemeMode = "";
        // The wall's theme picks (the app's default, the wall's override): its Theme and its Default Mode ("follow" = the phone's)
        public string WallTheme = "";
        public string WallMode = "";
        // The phone: its light or dark, and its Reduce Motion
        public string PhoneMode = "";
        public bool PhoneReduce;
    }

    // The wall's side of the visitor's language (Languages > 8.1) and the phone's: what LanguageRule.Resolve reads. The host fills it
    // from the wall's record (WallLanguageRule) and the device (IDeviceAppearance.Language).
    public sealed class LanguageContext
    {
        public IReadOnlyList<LanguageOption> Languages = new LanguageOption[0];
        // The wall's fallback code (its first when it names none)
        public string Fallback = "";
        public OpensIn OpensIn = OpensIn.Phone;
        public NearRegion Near = NearRegion.Use;
        // The phone's language, a BCP-47 tag ("" = none known)
        public string Phone = "";

        // What a resolve depends on, as one text (a change re-resolves)
        public string Key() => string.Join(",", Languages.Select(l => l.Code + ":" + l.Locale)) + "|" + Fallback + "|" + OpensIn + "|" + Near + "|" + Phone;
    }

    // The visitor's options resolved: the dimensions only, never a value of a field (the Lab's profileOptions)
    public sealed class ProfileOptions
    {
        public string Audience = "";
        public string AgeBand = "";
        public string Length = "";
        public string Theme = "";
        public string Mode = "";
        public string Text = TextStepRule.Medium;
        public double Step = 1;

        // The scope options for the cells, with the language resolved by LanguageRule
        public ScopeOptions ToScope(string lang) => new ScopeOptions(Theme, Mode, lang, Audience, Length);
    }

    // The whole profile resolved: the options, the theme's knobs for the visitor's style and mode, and the motion
    public sealed class ResolvedProfile
    {
        public ProfileOptions Options;
        public Dictionary<string, string> Picks = new Dictionary<string, string>();
        public MotionResolved Motion;
    }

    // The profile model (the Lab's core/profile.js). The dimensions are independent (call 36 c): each one resolves from the visitor's
    // pick, else its own visitor default; an audience never sets the style nor the Depth, nothing is locked. An audience changes only
    // content (call 37 a): Style and Mode are design, Audience and Depth are content, never mixed. Pure: every input is an argument.
    public static class ProfileRule
    {
        // A new visitor's profile (the Lab's profileDefaults; Forget puts it back): each dimension's default option, plain values.
        // The Theme and the mode are the wall's theme picks (a "follow" mode is the phone's), the language Opens in (the fallback's
        // code, or the phone's), the audience and the Depth App > 1.1's defaults
        public static VisitorProfile Defaults(ProfileContext context, OpensIn opensIn, string fallbackLang)
        {
            return new VisitorProfile
            {
                theme = context.WallTheme ?? "",
                mode = context.WallMode == "follow" ? VisitorProfile.Phone : context.WallMode ?? "",
                lang = opensIn == OpensIn.Fallback ? fallbackLang ?? "" : LanguageRule.FollowPhone,
                audience = context.DefaultAudience ?? "",
                length = context.DefaultLength ?? "",
                text = VisitorProfile.Phone,
                motion = VisitorProfile.Phone,
                asked = false,
                interests = new List<string>(),
            };
        }

        // One dimension's option: the pick when it is one of the options, else the default when it is, else the first
        public static string One(IReadOnlyList<string> options, string pick, string fallback)
        {
            if (options == null || options.Count == 0) return "";
            if (!string.IsNullOrEmpty(pick) && options.Contains(pick)) return pick;
            if (!string.IsNullOrEmpty(fallback) && options.Contains(fallback)) return fallback;
            return options[0];
        }

        // The mode (replaces ThemeModeRule.Shown): the visitor's (Phone = the phone's own), else the wall's Default Mode (follow = the
        // phone's), else the theme's, each only when the theme has it; else the theme's first mode
        public static string Mode(IReadOnlyList<string> modes, string visitorPick, string wallMode, string themeMode, string phoneMode)
        {
            if (modes == null || modes.Count == 0) return "";
            var picks = new[]
            {
                visitorPick == VisitorProfile.Phone ? phoneMode : visitorPick,
                wallMode == "follow" ? phoneMode : wallMode,
                themeMode,
            };
            foreach (var p in picks)
                if (!string.IsNullOrEmpty(p) && modes.Contains(p)) return p;
            return modes[0];
        }

        public static ProfileOptions Options(VisitorProfile profile, ProfileContext context)
        {
            var o = new ProfileOptions();
            o.Audience = One(context.Audiences, profile.audience, context.DefaultAudience);
            o.AgeBand = context.AgeBands != null && context.AgeBands.TryGetValue(o.Audience, out var band) ? band : "";
            o.Length = One(context.Lengths, profile.length, context.DefaultLength);
            o.Theme = One(context.Themes, profile.theme, context.WallTheme);
            o.Mode = Mode(context.Modes, profile.mode, context.WallMode, context.ThemeMode, context.PhoneMode);
            o.Text = TextStepRule.TextOf(profile.text);
            o.Step = TextStepRule.Step(o.Text);
            return o;
        }

        // The whole profile, in Unity's order: base -> Theme -> mode -> knobs -> text step. knobsAt(theme, mode) is the theme's picks
        // for those options (each knob the cell of the Theme and mode: ProfileValues.Get over the theme's fields); nothing goes over a
        // cell (call 33 h), and the audience changes no design value (call 37 a)
        public static ResolvedProfile Resolve(VisitorProfile profile, ProfileContext context,
            Func<string, string, IReadOnlyDictionary<string, string>> knobsAt)
        {
            var r = new ResolvedProfile { Options = Options(profile, context) };
            var knobs = knobsAt?.Invoke(r.Options.Theme, r.Options.Mode) ?? new Dictionary<string, string>();
            foreach (var k in ScopeDeclarations.KnobSlots)
                r.Picks[k] = knobs.TryGetValue(k, out var v) ? v ?? "" : "";
            r.Picks["theme"] = r.Options.Theme;
            r.Motion = MotionRule.For(MotionRule.ParsePick(profile.motion), MotionRule.ParseLevel(r.Picks["motion"]), context.PhoneReduce);
            return r;
        }
    }
}
