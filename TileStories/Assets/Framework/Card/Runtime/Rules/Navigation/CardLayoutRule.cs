using TileStories.Data;

namespace TileStories.Card
{
    // The card's layout, pure: how the stack's slots are arranged.
    // Scroll (the default), accordion, tabs and pages; tabs and pages need the bar and two sections, else scroll.
    // CardLayoutView applies it; NavController asks it where a jump goes and what the spy names.
    public static class CardLayoutRule
    {
        public static string Layout(CardNavigationSettings settings)
        {
            string layout = settings?.layout;
            return layout == CardOptions.LayoutAccordion || layout == CardOptions.LayoutTabs || layout == CardOptions.LayoutPages
                ? layout : CardOptions.LayoutScroll;
        }

        public static string Effective(CardNavigationSettings settings, CardNavModel model)
        {
            string layout = Layout(settings);
            if (!ParksSections(layout)) return layout;
            return NavBarRule.Enabled(settings) && model != null && model.ShowsNavigation && NavOntologyRule.OffersASectionChoice(model.Sections.Count)
                ? layout : CardOptions.LayoutScroll;
        }

        public static bool ParksSections(string layout) => layout == CardOptions.LayoutTabs || layout == CardOptions.LayoutPages;

        public static bool TurnsPages(string effectiveLayout) => effectiveLayout == CardOptions.LayoutPages;

        public static bool OpenerShowsWords(string effectiveLayout) => effectiveLayout != CardOptions.LayoutTabs;

        public static bool ShowsCompact(CardNavigationSettings settings, BlockStackBuilder.Entry entry, BlockRegistry registry)
        {
            if (BlockDisplayRule.ShowsCompact(entry)) return true;
            return Layout(settings) == CardOptions.LayoutAccordion && NavOntologyRule.IsTarget(entry, registry, _ => true);
        }

        public static bool OneOpenAtATime(CardNavigationSettings settings) =>
            Layout(settings) == CardOptions.LayoutAccordion && (settings?.accordion_one_open ?? false);

        public static bool ShowsWith(int blockSection, int shownSection) => blockSection < 0 || blockSection == shownSection;

        public static bool ShowsSectionBeforeJump(string effectiveLayout) => ParksSections(effectiveLayout);

        public static bool OpensRowBeforeJump(bool targetIsClosedRow) => targetIsClosedRow;

        public static int SpySection(string effectiveLayout, int shownSection, int measured) =>
            ParksSections(effectiveLayout) && shownSection >= 0 ? shownSection : measured;

        public static string SpyBlock(string effectiveLayout, string measured, bool measuredIsOnShownSection, string firstOnShownSection) =>
            ParksSections(effectiveLayout) && firstOnShownSection != null && !measuredIsOnShownSection ? firstOnShownSection : measured;
    }
}
