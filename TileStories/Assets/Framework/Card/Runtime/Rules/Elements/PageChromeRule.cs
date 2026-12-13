using TileStories.Data;

namespace TileStories.Card
{
    // What a block page's Page Chrome shows (_3.3 R17.5): the wall's default (Detail Card > Card Components) unless the block's own Component
    // Overrides row for the Page Chrome is switched on -- then that row's value. The head (title, path, ✕, ‹) is always whole (NB-81): the
    // Previous / Next row is the one part a wall or a block chooses. Pure: no scene, no panel.
    public readonly struct PageChromeChoice
    {
        // The Previous / Next row at the page's foot
        public readonly bool PrevNext;

        public PageChromeChoice(bool prevNext) => PrevNext = prevNext;

        // Shown: what a wall with no settings, and a page no block owns (a picture viewer), shows
        public static PageChromeChoice Both => new(true);
    }

    public static class PageChromeRule
    {
        // The wall's default alone (no block asks): a wall without the settings shows the row
        public static PageChromeChoice Wall(CardComponentSettings wall) =>
            wall == null ? PageChromeChoice.Both : new PageChromeChoice(wall.page_chrome_prev_next);

        // The chrome of `block`'s page: its override when on, else the wall's
        public static PageChromeChoice Of(CardComponentSettings wall, BlockInstanceData block)
        {
            var overriding = BlockSurfaces.OverrideOf(block, ElementOptions.ComponentPageChrome);
            return overriding.IsOn ? new PageChromeChoice(overriding.PrevNextShown) : Wall(wall);
        }
    }
}
