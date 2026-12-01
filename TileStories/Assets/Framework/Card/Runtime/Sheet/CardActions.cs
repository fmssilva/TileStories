using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    // The card's actions in the app's one action registry: Open the card.
    // The card's actions in the app's one action registry (the Lab's screen/router.js ACTION "card"): Open the card.
    // Any list may offer it (On tap, the action bar, What next?); running it selects the place, and the card opens on the selection
    // as a marker tap does (PoiCardHost follows SelectionEventBus). AppActions registers it at boot.
    public static class CardActions
    {
        public const string Card = "card";

        // Register the card's actions
        public static void Register(ActionRegistry registry)
        {
            registry.Register(new ActionDef(Card, "Open the card", "lines", "tap_story", OpenCard));
        }

        // Open the card of the context's place; false without a place
        private static bool OpenCard(ActionContext ctx)
        {
            if (string.IsNullOrEmpty(ctx.Place)) return false;
            SelectionEventBus.Select(ctx.Place);
            return true;
        }
    }
}
