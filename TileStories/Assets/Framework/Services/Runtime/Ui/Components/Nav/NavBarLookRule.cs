namespace TileStories.Services
{
    // The Navigation bar's look rules, pure: what each item shows, the chosen disc, its colours and Playful's lift.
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
            : iconColour == IconGroup && !string.IsNullOrEmpty(groupColourToken) ? groupColourToken + "-text"
            : "--ts-ink-2";

        public static string InkOn(string colourToken) =>
            string.IsNullOrEmpty(colourToken) || colourToken == "--ts-accent" ? "--ts-on-accent" : colourToken + "-ink";

        public static float PlayfulLift(float depth, float discRadius) => discRadius * 0.5f * depth;
    }
}
