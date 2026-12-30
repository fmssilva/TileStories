// The Navigation bar's pure look rules: what items show, their colours.
// What each item shows, the chosen disc and its colours: an item's icon, chosen and disc ink from its section colour, or the main bar's.
namespace TileStories.Services
{
    public static class NavBarLookRule
    {
        public const string LabelsIconAndText = "icon_and_text";
        public const string LabelsIcon = "icon";
        public const string LabelsText = "text";
        public const string LabelsSelectedOnly = "selected_only";
        public static readonly string[] Labels = { LabelsIconAndText, LabelsIcon, LabelsText, LabelsSelectedOnly };

        public const string IconGroup = "group";
        public const string IconAccent = "accent";
        public const string IconNeutral = "neutral";

        public static bool ChosenDisc(bool raised, bool chosenFilled, string labels) => raised || chosenFilled && labels != LabelsText;

        public static bool ShowsIcon(string labels, bool hasIcon) => hasIcon && labels != LabelsText;

        public static bool ShowsWords(string labels, bool hasIcon, bool chosen) =>
            !hasIcon || labels == LabelsIconAndText || labels == LabelsText || labels == LabelsSelectedOnly && chosen;

        public static string IconToken(string iconColour, string groupColourToken) =>
            iconColour == IconAccent ? "--ts-accent-text"
            : iconColour == IconGroup && !string.IsNullOrEmpty(groupColourToken) ? groupColourToken
            : "--ts-ink-2";

        public const string GuideLabel = "--ts-guide-label";

        public const string MainChosen = "--ts-navbar-main-chosen";

        public const string ChosenAccent = "accent";
        public const string ChosenInk = "ink";
        public const string ChosenGroup = "group";

        public static string ChosenToken(string chosen, string groupColourToken) =>
            chosen == ChosenInk ? "--ts-ink"
            : chosen == ChosenGroup && !string.IsNullOrEmpty(groupColourToken) ? groupColourToken
            : "--ts-accent";

        public static string ItemIcon(string colour) => IconToken(string.IsNullOrEmpty(colour) ? IconNeutral : IconGroup, colour);

        public static string ItemChosen(string colour) => string.IsNullOrEmpty(colour) ? MainChosen : ChosenToken(ChosenGroup, colour);

        public static string DiscInk(string chosen, string chosenToken) => chosen == ChosenInk ? TsTones.InverseInk : InkOn(chosenToken);

        public static string LabelToken(bool chosen, bool lit, string iconToken, string chosenToken, string chosenWordsToken) =>
            chosen ? chosenWordsToken ?? chosenToken ?? "--ts-accent"
            : lit ? GuideLabel
            : iconToken ?? "--ts-ink-2";

        public static bool LabelBold(bool chosen, bool lit) => chosen || lit;

        public static bool Neutral(string iconToken) => string.IsNullOrEmpty(iconToken) || iconToken == "--ts-ink-2";

        public static string InkOn(string colourToken) =>
            string.IsNullOrEmpty(colourToken) || colourToken == "--ts-accent" ? "--ts-on-accent" : colourToken + "-ink";
    }
}
