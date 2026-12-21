// Level 4 (KIT-U4A/U4B, AT-272): the bars', rows', messages' and Guide's parts each choose a level-1 surface (with its level-2 lines) by a theme pick per look;
// the elements inside them keep their own level-3 picks (KIT-FIX: the top bar's discs, the search field and its discs are level-4 picks, glass). Read through ButtonStateRule.Pick, worn through TsSurface.Wear.
using System.Linq;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class ComponentPicks
    {
        public const string Prefix = "--ts-cmp-";
        public const string NavBarBody = Prefix + "navbar-body", FiltersBody = Prefix + "filters-body", FiltersInner = Prefix + "filters-inner", PagePanel = Prefix + "page-panel";
        public const string SubRowBody = Prefix + "subrow-body", SubRowWell = Prefix + "subrow-well", SubRowDay = Prefix + "subrow-day";
        public const string CommandsBody = Prefix + "commands-body", CommandsItem = Prefix + "commands-item";
        public const string TopBarDisc = Prefix + "topbar-disc", Search = Prefix + "search", SearchDisc = Prefix + "search-disc";

        public const string NoticePlate = Prefix + "notice-plate", ToastPlate = Prefix + "toast-plate", GuideBody = Prefix + "guide-body", GuideChip = Prefix + "guide-chip";
        public const string BubbleMine = Prefix + "bubble-mine", BubbleGuide = Prefix + "bubble-guide", Choice = Prefix + "choice", ChoiceOn = Prefix + "choice-on";
        public const string MiniBody = Prefix + "mini-body", TransferPlate = Prefix + "transfer-plate", TransferAction = Prefix + "transfer-action", BalloonBody = Prefix + "balloon-body", BalloonTape = Prefix + "balloon-tape";
        public const string OpenRowPlate = Prefix + "openrow-plate", AnimateDisc = Prefix + "animate-disc";
        public const string PinFace = Prefix + "pin-face";

        public static readonly string[] BarTokens = { NavBarBody, FiltersBody, FiltersInner, PagePanel, SubRowBody, SubRowWell, SubRowDay, CommandsBody, CommandsItem, TopBarDisc, Search, SearchDisc };

        public static readonly string[] MessageTokens =
            { NoticePlate, ToastPlate, GuideBody, GuideChip, BubbleMine, BubbleGuide, Choice, ChoiceOn, MiniBody, TransferPlate, TransferAction, BalloonBody, BalloonTape, PinFace, OpenRowPlate, AnimateDisc };

        public static readonly string[] Tokens = BarTokens.Concat(MessageTokens).ToArray();

        public static readonly string[] Measures =
        {
            "--ts-navbar-height", "--ts-navbar-chosen", "--ts-navbar-icon", "--ts-navbar-guide", "--ts-navbar-bump-half", "--ts-navbar-hi-rise", "--ts-navbar-hi-size",
            "--ts-commands-well", "--ts-commands-disc", "--ts-commands-play", "--ts-commands-row2", "--ts-commands-cta", "--ts-commands-gap",
            "--ts-topbar-fade-tail",
        };

        public static ElementPick Of(VisualElement host, string token) =>
            ButtonStateRule.Pick(ThemeController.TryResolverFor(host, out var theme) ? theme : null, token);

        public static void Wear(VisualElement part, string token, string size = "l", System.Func<bool> worn = null, System.Func<string> hue = null)
        {
            void Apply() { if (worn == null || worn()) TsSurface.Wear(part, Of(part, token), size, hue?.Invoke()); else TsSurface.Bare(part); }
            ButtonStates.Hook(part, Apply);
            if (part.panel != null) Apply();
        }

        public static bool IsPick(string token) => Tokens.Contains(token);
    }
}
