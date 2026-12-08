using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The app's own actions: Light or dark, the language, the text size, Explore, You, Settings, the guide's panel, the AR status, Save to My list.
    // The Lab's screen/choose.js actionDef("mode" | "language" | "text_size"): each one tap (the other mode, the next language, the next
    // text size), written as the visitor's pick (ProfileService.Set, the settings source: the effect shows at once); its words the state
    // now (Light or Dark, the language's code, the text size). The language is offered only with two or more languages.
    public static class AppShellActions
    {
        public const string Mode = "mode", Language = "language", TextSize = "text_size";
        // Save to My list (On tap's ♥, the Lab's you.js favToggle): the visitor's saved places under the Lab's key, in Routes' slice (v1
        // "routes", M10; AppShellRegistrations declares it until Routes' runtime lands and takes this action and its key)
        public const string Save = "save", MyListKey = "P.favourites";
        public const string Explore = "explore", You = "you", Settings = "settings", Menu = "menu", ArStatus = "arstatus";
        // The text sizes a tap steps through (the profile's text: the phone's own, then S to XL)
        public static readonly IReadOnlyList<string> Texts = new[] { VisitorProfile.Phone, "s", TextStepRule.Medium, "l", "xl" };

        public static void Register(ActionRegistry registry)
        {
            registry.Register(new ActionDef(Mode, "Light or dark (one tap: the other)", "sun", "settings_mode", _ => Run(ProfileService.Mode, NextMode()),
                label: _ => AppWords.Get(ModeNow() == "dark" ? "mode_dark" : "mode_light"), scopes: new[] { ActionScope.App }));
            registry.Register(new ActionDef(Language, "The language (one tap: the next)", "chat", "language_switch", _ => Run(ProfileService.Lang, NextLanguage()),
                offers: _ => Codes().Count > 1, label: _ => AppWords.Language.ToUpperInvariant(), scopes: new[] { ActionScope.App }));
            registry.Register(new ActionDef(TextSize, "The text size (one tap: the next)", "lines", "settings_text", _ => Run(ProfileService.Text, NextText()),
                label: _ => AppWords.Get("text_" + TextLabel(TextNow())), scopes: new[] { ActionScope.App }));
            registry.Register(new ActionDef(Explore, "Open Explore", "list", "explore_open", _ => Go(RouterRule.Explore), scopes: new[] { ActionScope.App }));
            registry.Register(new ActionDef(You, "Open You", "user", "main_bar_you", _ => Go(RouterRule.You), scopes: new[] { ActionScope.App }));
            registry.Register(new ActionDef(Settings, "Open Settings", "gear", "main_bar_settings", _ => Toggle(Settings), scopes: new[] { ActionScope.App }));
            registry.Register(new ActionDef(Menu, "The guide's panel (open or close)", "sparkles", "main_bar_guide", _ => Toggle(Menu), scopes: new[] { ActionScope.App }));
            registry.Register(new ActionDef(Save, "Save to My list", "heart", "tap_save", c => ToggleSaved(c.Place),
                label: c => IsSaved(c.Place) ? AppWords.Get("tap_saved") : "", stays: true, scopes: new[] { ActionScope.Place }));
            registry.Register(new ActionDef(ArStatus, "The AR status (its panel)", "ar", "ar_btn", _ => TapAr(), scopes: new[] { ActionScope.App }));
        }

        // The visitor's saved places (My list), in the order saved
        public static List<string> MyList() =>
            DeviceStateStore.Current.TryGet(MyListKey, out var v) && v != "" ? v.Split(',').Where(x => x != "").ToList() : new List<string>();

        public static bool IsSaved(string place) => !string.IsNullOrEmpty(place) && MyList().Contains(place);

        private static bool ToggleSaved(string place)
        {
            if (string.IsNullOrEmpty(place)) return false;
            var list = MyList();
            if (!list.Remove(place)) list.Add(place);
            DeviceStateStore.Current.Set(MyListKey, string.Join(",", list));
            return true;
        }

        private static bool Go(string screen)
        {
            if (AppScreens.Router == null) return false;
            AppScreens.Router.Go(screen);
            return true;
        }

        private static bool TapAr()
        {
            var main = MainScreenHost.Current;
            if (main == null) return false;
            main.ArPop.Tap();
            return true;
        }

        private static bool Toggle(string overlay)
        {
            var router = AppScreens.Router;
            if (router == null) return false;
            if (router.IsOpen(overlay)) router.Close(overlay);
            else router.Open(overlay);
            return true;
        }

        private static bool Run(string field, string value)
        {
            var service = AppProfileHost.Service;
            if (service == null || string.IsNullOrEmpty(value)) return false;
            service.Set(field, value, ProfileService.SettingsSource);
            return true;
        }

        private static string ModeNow() => AppProfileHost.Service?.Resolved.Options.Mode ?? "";
        public static string NextMode() => ModeNow() == "dark" ? "light" : "dark";

        private static List<string> Codes() => AppProfileHost.Languages().Languages.Select(l => l.Code).ToList();

        public static string NextLanguage()
        {
            var codes = Codes();
            if (codes.Count < 2) return "";
            return codes[(codes.IndexOf(AppWords.Language) + 1) % codes.Count];
        }

        private static string TextNow() => AppProfileHost.Service?.Profile.text ?? VisitorProfile.Phone;
        // The phone's own size reads as M (the Lab's label)
        public static string TextLabel(string text) => text == VisitorProfile.Phone ? TextStepRule.Medium : text;

        public static string NextText()
        {
            int i = -1;
            for (int k = 0; k < Texts.Count; k++) if (Texts[k] == TextNow()) i = k;
            return Texts[(i + 1) % Texts.Count];
        }
    }
}
