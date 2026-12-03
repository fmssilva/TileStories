using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // Composes the app's profile service and applies its result to the theme: style, mode, text step, motion.
    //   - The author's and the phone's side of the profile (ProfileContext) is filled here at each resolve: the audiences, the
    //     depths and the visitor's defaults from app/profiles.json, the styles and the modes from the theme, the wall's start
    //     style and start mode from app/design.json, light or dark and Reduce Motion from the device (AppProfile.Device).
    //   - The theme's knobs for a style and a mode are ThemeCellRule.KnobsAt over the design file's cells.
    //   - The visitor's language: the wall's languages (8.1, card_settings.langs: the running wall's, read at each resolve, or a
    //     record handed in) and the phone's (AppProfile.Device.Language), resolved by the service (ProfileService.Language).
    //   - It resolves again when the design is applied (a scene load, a live push), the profiles record arrives, the wall's
    //     languages are handed in, New visitor ran, or the researcher's Adaptive switch moved (AppStudy.Compose).
    public static class AppProfileHost
    {
        private static AppDesignSettings _design = new AppDesignSettings();
        private static ProfilesDefinition _profiles = new ProfilesDefinition();
        // The wall's languages, as they are now (null = the framework's two)
        private static System.Func<WallLanguages> _langs = NoWall;

        // The app's service, composed on first use (the boot and the Editor's load compose it too)
        public static ProfileService Service
        {
            get
            {
                if (AppProfile.Service == null) Compose();
                return AppProfile.Service;
            }
        }

        // Compose the service and the device's port, and listen to New visitor
        public static void Compose()
        {
            AppProfile.Device ??= Application.platform == RuntimePlatform.Android ? new AndroidDeviceAppearance() : (IDeviceAppearance)new StandInDeviceAppearance();
            AppProfile.Service = new ProfileService(() => DeviceStateStore.Current, Context, KnobsAt,
                () => AppMetrics.Session == null || AppMetrics.Session.Adaptation,
                what => AppMetrics.Log("profile", "change", what), Languages);
            AppProfile.Service.Changed += ApplyToTheTheme;
            // - the words' readers hear a language or an audience that moved (AppWords.Changed)
            AppProfile.Service.Changed += AppWords.ProfileMoved;
            VisitorReset.Done -= OnNewVisitor;
            VisitorReset.Done += OnNewVisitor;
        }

        // The wall's design picks (AppDesignHost.Apply: a scene load, a live push): resolve again and apply
        public static void UseDesign(AppDesignSettings design)
        {
            _design = design ?? new AppDesignSettings();
            Service.Refresh();
        }

        // The wall's profiles record (read at the scene's load; a live push): resolve again and apply
        public static void UseProfiles(ProfilesDefinition profiles)
        {
            _profiles = profiles ?? new ProfilesDefinition();
            Service.Refresh();
        }

        // The wall's languages, one record (an Editor's or a test's): resolve again and apply
        public static void UseLanguages(WallLanguages langs)
        {
            _langs = () => langs;
            Service.Refresh();
        }

        // The running wall's languages, read from its config at each resolve (a live push or a test's edit is seen on the next ask)
        public static void UseWall(WallSession session)
        {
            _langs = () => session != null ? session.Config?.card_settings?.langs : null;
            Service.Refresh();
        }

        // The wall's and the phone's side of the visitor's language, as they are now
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

        // A wall language's name as its speakers say it (the wall's record; else its code in capitals)
        public static string LanguageName(string code) => WallLanguageRule.NameOf(_langs() ?? new WallLanguages(), code);

        private static WallLanguages NoWall() => null;

        // Read the wall's app/profiles.json through the session (a wall without the file gets the framework's defaults)
        public static IEnumerator Read(WallSession session)
        {
            ProfilesDefinition record = null;
            var read = session.Documents.Read(AppShellRegistrations.Profiles, r => record = r);
            while (read.MoveNext()) yield return read.Current;
            UseProfiles(record);
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState()
        {
            _design = new AppDesignSettings();
            _profiles = new ProfilesDefinition();
            _langs = NoWall;
        }

        // The author's and the phone's side, as the data and the device are now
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
                Styles = table != null ? table.Styles : new string[0],
                Modes = theme != null ? theme.ModeKeys : new string[0],
                ThemeMode = theme != null ? theme.DefaultMode : "",
                WallStyle = !string.IsNullOrEmpty(_design.theme?.style) ? _design.theme.style : table?.Styles.FirstOrDefault() ?? "",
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

        // The resolved style, mode, text step (the phone's own under the pick Phone) and motion, on every marked screen
        private static void ApplyToTheTheme()
        {
            var service = AppProfile.Service;
            if (service == null) return;
            var resolved = service.Resolved;
            ThemeController.SetStyle(resolved.Options.Style);
            if (resolved.Options.Mode != "") ThemeController.SetMode(resolved.Options.Mode);
            ThemeController.SetText(service.Profile.text == VisitorProfile.Phone ? AppProfile.Device?.TextStep ?? TextStepRule.Medium : resolved.Options.Text);
            ThemeController.SetMotion(MotionRule.LevelOf(resolved.Motion), _design.motion_reduced == AppDesignHost.Cut);
        }

        // New visitor cleared the profile slice in the store: the defaults show again
        private static void OnNewVisitor() => AppProfile.Service?.Refresh();
    }
}
