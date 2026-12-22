// Composes the app's profile service and applies its result to the theme.
// The author's and the phone's side (ProfileContext) is filled here at each resolve, from app/profiles.json, the theme, app/design.json and the device;
// it resolves again when the design, the profiles, the wall's languages, New visitor or the researcher's Adaptive switch move.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    public static class AppProfileHost
    {
        private static AppDesignSettings _design = new AppDesignSettings();
        private static ProfilesDefinition _profiles = new ProfilesDefinition();
        private static System.Func<WallLanguages> _langs = NoWall;

        public static ProfileService Service
        {
            get
            {
                if (AppProfile.Service == null) Compose();
                return AppProfile.Service;
            }
        }

        public static void Compose()
        {
            AppProfile.Device ??= Application.platform == RuntimePlatform.Android ? new AndroidDeviceAppearance() : (IDeviceAppearance)new StandInDeviceAppearance();
            AppProfile.Service?.Detach();
            AppProfile.Service = new ProfileService(AppSettings.Service, Context, KnobsAt,
                () => AppMetrics.Session == null || AppMetrics.Session.Adaptation,
                what => AppMetrics.Log("profile", "change", what), Languages);
            AppProfile.Service.Changed += ApplyToTheTheme;
            AppProfile.Service.Changed += AppWords.ProfileMoved;
            VisitorReset.Done -= OnNewVisitor;
            VisitorReset.Done += OnNewVisitor;
        }

        public static void UseDesign(AppDesignSettings design)
        {
            _design = design ?? new AppDesignSettings();
            Service.Refresh();
        }

        public static void UseProfiles(ProfilesDefinition profiles)
        {
            _profiles = profiles ?? new ProfilesDefinition();
            Service.Refresh();
        }

        public static void UseLanguages(WallLanguages langs)
        {
            _langs = () => langs;
            Service.Refresh();
        }

        public static void UseWall(WallSession session)
        {
            _langs = () => session != null ? session.Config?.langs : null;
            Service.Refresh();
        }

        public static LanguageContext Languages()
        {
            var langs = _langs() ?? new WallLanguages();
            return new LanguageContext
            {
                Languages = WallLanguageRule.Options(langs),
                Fallback = WallLanguageRule.Fallback(langs),
                OpensIn = WallLanguageRule.OpensIn(langs),
                Near = WallLanguageRule.Near(langs),
                Phone = AppProfile.Device?.Language ?? "",
            };
        }

        public static string LanguageName(string code) => WallLanguageRule.NameOf(_langs() ?? new WallLanguages(), code);

        private static WallLanguages NoWall() => null;

        public static IEnumerator Read(WallSession session)
        {
            ProfilesDefinition record = null;
            var read = session.Documents.Read(AppShellRegistrations.Profiles, r => record = r);
            while (read.MoveNext()) yield return read.Current;
            UseProfiles(record);
        }

        public static void ResetStaticState()
        {
            _design = new AppDesignSettings();
            _profiles = new ProfilesDefinition();
            _langs = NoWall;
        }

        public static ProfileContext Context()
        {
            var theme = ThemeController.Load(ThemeController.DefaultThemeKey);
            var table = ThemeController.TableOf(theme);
            var device = AppProfile.Device;
            var audiences = _profiles.audiences ?? new List<AudienceDefinition>();
            return new ProfileContext
            {
                Audiences = audiences.Select(a => a.id).ToList(),
                Lengths = (_profiles.depths ?? new List<DepthDefinition>()).Select(d => d.id).ToList(),
                DefaultAudience = _profiles.default_audience ?? "",
                DefaultLength = _profiles.default_length ?? "",
                AgeBands = audiences.Where(a => !string.IsNullOrEmpty(a.id)).GroupBy(a => a.id).ToDictionary(g => g.Key, g => g.First().age_band ?? ""),
                Themes = table != null ? table.Themes : new string[0],
                Modes = theme != null ? theme.ModeKeys : new string[0],
                ThemeMode = theme != null ? theme.DefaultMode : "",
                WallTheme = !string.IsNullOrEmpty(_design.theme?.theme) ? _design.theme.theme : table?.Themes.FirstOrDefault() ?? "",
                WallMode = _design.theme?.mode ?? "",
                PhoneMode = device?.Mode ?? "",
                PhoneReduce = device?.ReduceMotion ?? false,
            };
        }

        private static IReadOnlyDictionary<string, string> KnobsAt(string style, string mode)
        {
            var table = ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey));
            if (table == null) return new Dictionary<string, string>();
            return ThemeCellRule.KnobsAt(ThemeCellRule.KnobsOf(table), AppDesignHost.CellsOf(_design.theme), null)(style, mode);
        }

        private static void ApplyToTheTheme()
        {
            var service = AppProfile.Service;
            if (service == null) return;
            var resolved = service.Resolved;
            ThemeController.SetTheme(resolved.Options.Theme);
            if (resolved.Options.Mode != "") ThemeController.SetMode(resolved.Options.Mode);
            ThemeController.SetText(service.Profile.text == VisitorProfile.Phone ? AppProfile.Device?.TextStep ?? TextStepRule.Medium : resolved.Options.Text);
            ThemeController.SetMotion(MotionRule.LevelOf(resolved.Motion), _design.motion_reduced == AppDesignHost.Cut);
        }

        private static void OnNewVisitor() => AppProfile.Service?.Refresh();
    }
}
