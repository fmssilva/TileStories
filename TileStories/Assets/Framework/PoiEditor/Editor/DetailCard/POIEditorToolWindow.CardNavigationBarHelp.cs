// POIEditorToolWindow.CardNavigationBarHelp.cs
//
// Partial: the (i) texts of Detail Card > Navigation > Navigation Bar (POIEditorToolWindow.CardNavigationBar.cs). App-agnostic: they name no
// wall, point or family of a particular app.

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        private const string CardNavBarHelp =
            "Navigation Bar: the visitor's main way round the card -- one bar of the card's groups at its foot, drawn as the app's own bar "
            + "(its look is the App tab's). Set here when it shows and, in Bar Groups, each group it holds. It shows on a card with navigation "
            + "(Show Navigation From) and with blocks of two groups at least.";

        private const string CardNavBarEnabledHelp =
            "On (the default): every card with navigation shows the Navigation Bar. Off: no Navigation Bar; under Layout = Tabs "
            + "or Pages the card names the section being read between two arrows at its top, the way between its sections.";

        private const string CardNavBarShowHelp =
            "Always (the default): the bar shows from the start, over the hero's picture. After The Hero: it comes once the visitor scrolls "
            + "the hero's picture away, so the opening picture stays clean.";

        private const string CardNavBarHideHelp =
            "On: the bar slides away while the visitor scrolls down to read, and comes back on a move up or at the top or end of the card. "
            + "Off (the default): it stays. (It also replaces the section's own Hide While Scrolling for the card's sticky button.)";

        private const string CardNavBarActionsHelp =
            "The bar's first items, before its groups: each runs one of the app's actions. By default one item, the guide, drawn as the " +
            "guide's face and lit; a tap opens the guide's panel. At most two. Turn an item off to hide it, or remove it.";

        private const string CardNavBarStickyHelp =
            "The card's sticky action: an Actions block in its Sticky look, drawn on the picture and pinned at the card's foot. Automatic (the " +
            "default): left out, where the bar stands. " +
            "Shown: always drawn. Hidden: never drawn.";

        private const string CardNavBarGroupsHelp =
            "Bar Groups: each group of the bar, in its order (^ / v move one). A group leads to the blocks of its Families -- a tap lands on "
            + "the first of them on the card -- and a card shows only the groups it has blocks of. Open a group to name it in every "
            + "language, pick its icon, the icon it wears while chosen, and its colour. Shown off keeps the row but leaves the group out of "
            + "the bar. + Add group makes a new group (pick its Families); the trash removes one; Reset To The Families goes back to the "
            + "framework's six groups. Until the first edit, the table shows those six.";

        private const string CardNavBarGroupNameHelp =
            "The group's word in each language. Empty: its first family's own word (the same the rest of the card uses).";

        private const string CardNavBarGroupIconHelp =
            "The group's icon, from the card's icon set. Its Family's Icon: the first family's own.";

        private const string CardNavBarGroupChosenIconHelp =
            "The icon the group wears while chosen (for example a fuller version of its icon). Same As Icon: no change, only the bar's "
            + "chosen disc and the colour mark it.";

        private const string CardNavBarGroupColourHelp =
            "The group's colour, one of the theme's: its icon on the bar and the chosen group's disc. Its Family's Colour: the first "
            + "family's own.";

        private const string CardNavBarGroupFamiliesHelp =
            "The families whose blocks this group leads to. Pick several to merge them into one group. A family in two groups belongs to "
            + "the first; a family in none cannot be reached from the bar.";
    }
}
