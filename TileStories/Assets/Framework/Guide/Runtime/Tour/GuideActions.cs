using System.Linq;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Guide
{
    // The guide's actions in the app's action registry: Start the tour, the guide on this place, the guide's panel.
    // Start the tour (scope Guide); the guide on this place (On tap's Guide, the Lab's actionDef("guide"): its tour, continued where it
    // stopped; a place with no tour: the guide's panel, the Lab's Ask until Ask lands); the guide's panel (the bar's ✦: opens or closes
    // the Guide's overlay through the router port, DC-74).
    public static class GuideActions
    {
        public const string Tour = "tour", Here = "guide";
        // The guide's panel: its action and its overlay (GuideRegistrations), the place with no tour's answer
        public const string Panel = "menu";
        // The card's action that puts a place's card on the wall (Card registers it: CardActions.OnTheWall)
        public const string CardOnTheWall = "card_wall";

        public static void Register(ActionRegistry registry)
        {
            registry.Register(new ActionDef(Tour, "Start the tour", "play", "guide_start", _ => StartTour(), scopes: new[] { ActionScope.Guide }));
            registry.Register(new ActionDef(Here, "The guide on this place (its tour, else the guide's panel)", "spark", "tap_guide",
                c => GuideHere(c, registry), scopes: new[] { ActionScope.Place }));
            registry.Register(new ActionDef(Panel, "The guide's panel (open or close)", "sparkles", "main_bar_guide", _ => TogglePanel(),
                scopes: new[] { ActionScope.App, ActionScope.Card }, opens: Panel));
        }

        private static bool TogglePanel()
        {
            var router = ScreenRouter.Current;
            if (router == null) return false;
            if (router.IsOpen(Panel)) router.Close(Panel);
            else router.Open(Panel);
            return true;
        }

        private static bool GuideHere(ActionContext c, ActionRegistry registry)
        {
            var session = Object.FindFirstObjectByType<WallSession>();
            var host = GuideTourHost.Of(session);
            var place = session != null ? session.Config?.pois?.FirstOrDefault(p => p != null && p.id == c.Place) : null;
            if (host != null && place?.tour?.steps != null && place.tour.steps.Count > 0)
            {
                host.Continue(place);
                // - WP-110: the guide starts with the card on the wall (Tablet + Mini: the guide explains the tablet)
                registry.Run(CardOnTheWall, c);
                return true;
            }
            return registry.Run(Panel, c);
        }

        private static bool StartTour()
        {
            var host = GuideTourHost.Of(Object.FindFirstObjectByType<WallSession>());
            if (host == null) return false;
            host.StartTour();
            return true;
        }
    }
}
