using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The app's own actions: Light or dark, the language, the text size (Choose's quick icons; the action bar's later).
    // The Lab's screen/choose.js actionDef("mode" | "language" | "text_size"): each one tap (the other mode, the next language, the next
    // text size), written as the visitor's pick (ProfileService.Set, the settings source: the effect shows at once); its words the state
    // now (Light or Dark, the language's code, the text size). The language is offered only with two or more languages.
    public static class AppShellActions
    {
        public const string Mode = "mode", Language = "language", TextSize = "text_size";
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
