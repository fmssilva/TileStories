// Level 4 (KIT-U4A, AT-272): the bars' and rows' parts each choose a level-1 surface (with its level-2 lines) by a theme pick per look;
// the elements inside them keep their own level-3 picks. Read through ButtonStateRule.Pick, worn through TsSurface.Wear.
using System.Linq;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class ComponentPicks
    {
        public const string Prefix = "--ts-cmp-";
        public const string NavBarBody = Prefix + "navbar-body", FiltersBody = Prefix + "filters-body", FiltersInner = Prefix + "filters-inner";
        public const string SubRowBody = Prefix + "subrow-body", SubRowWell = Prefix + "subrow-well", SubRowDay = Prefix + "subrow-day";
        public const string CommandsBody = Prefix + "commands-body", CommandsItem = Prefix + "commands-item";

        public static readonly string[] Tokens = { NavBarBody, FiltersBody, FiltersInner, SubRowBody, SubRowWell, SubRowDay, CommandsBody, CommandsItem };

        public static readonly string[] Measures =
        {
            "--ts-navbar-height", "--ts-navbar-chosen", "--ts-navbar-icon", "--ts-navbar-guide", "--ts-navbar-bump-half", "--ts-navbar-hi-rise", "--ts-navbar-hi-size",
            "--ts-commands-well", "--ts-commands-disc", "--ts-commands-play", "--ts-commands-row2", "--ts-commands-cta", "--ts-commands-gap",
        };

        public static ElementPick Of(VisualElement host, string token) =>
            ButtonStateRule.Pick(ThemeController.TryResolverFor(host, out var theme) ? theme : null, token);

        // Wear a part's pick now and again whenever the look changes or the Editor restyles a pick (the pick is per look)
        // `worn`: when it says no, the part stands bare (a sub-row held in a panel's head wears no body of its own)
        public static void Wear(VisualElement part, string token, string size = "l", System.Func<bool> worn = null)
        {
            void Apply() { if (worn == null || worn()) TsSurface.Wear(part, Of(part, token), size); else TsSurface.Bare(part); }
            ButtonStates.Hook(part, Apply);
            if (part.panel != null) Apply();
        }

        public static bool IsPick(string token) => Tokens.Contains(token);
    }
}
