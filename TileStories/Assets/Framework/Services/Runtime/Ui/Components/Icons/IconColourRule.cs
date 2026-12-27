// Which colour fills an icon's closed shapes and inks its mood mark.
// U-ICONS-PLAYFUL-B: nothing while the Style's «Use icon colour» is off; else chosen veil > CTA gold > the function's family tint;
// a state icon (mood) never fills, only its marked part takes the mood colour; open drawings never fill (IconPathRule.ClosedShapes).
using System.Linq;

namespace TileStories.Services
{
    public enum IconFace { Plain, Strong, Cta }

    public static class IconColourRule
    {
        public const string ChosenTint = "--ts-icon-tint-chosen", CtaTint = "--ts-icon-tint-cta", Offset = "--ts-icon-fill-offset";
        public const string MoodPrefix = "--ts-icon-mood-", TintSuffix = "-tint", FamilyPrefix = "--ts-family-";

        public static readonly string[] TintFamilies = { "media", "about", "stories", "play", "visit", "navigation", "app" };
        public static readonly string[] Tokens = TintFamilies.Select(f => FamilyPrefix + f + TintSuffix).Concat(new[] { CtaTint, ChosenTint, Offset })
            .Concat(new[] { TsIcons.MoodWarn, TsIcons.MoodOffline, TsIcons.MoodError }.Select(m => MoodPrefix + m)).ToArray();

        public static string TintToken(IconFunction f, IconFace face, bool colourOn)
        {
            if (!colourOn || f == null || f.NoFill || f.Mood != "") return "";
            if (face == IconFace.Strong) return ChosenTint;
            if (face == IconFace.Cta) return CtaTint;
            return FamilyTint(f.Family);
        }

        public static string FamilyTint(string family) => family switch
        {
            TsIcons.MediaFamily or TsIcons.ArFamily or TsIcons.Guides => Tint("media"),
            TsIcons.AboutFamily => Tint("about"),
            TsIcons.Stories => Tint("stories"),
            TsIcons.PlayFamily or TsIcons.CommunityFamily => Tint("play"),
            TsIcons.VisitFamily => Tint("visit"),
            TsIcons.Nav => Tint("navigation"),
            TsIcons.App => Tint("app"),
            TsIcons.Cta => CtaTint,
            _ => "",
        };

        public static string MoodToken(IconFunction f, bool colourOn) => colourOn && f != null && f.Mood != "" ? MoodPrefix + f.Mood : "";

        public static IconFace FaceOf(ButtonStateRule.State shown) =>
            ButtonStateRule.Strong(shown) ? IconFace.Strong : shown == ButtonStateRule.State.Cta ? IconFace.Cta : IconFace.Plain;

        private static string Tint(string family) => FamilyPrefix + family + TintSuffix;
    }
}
