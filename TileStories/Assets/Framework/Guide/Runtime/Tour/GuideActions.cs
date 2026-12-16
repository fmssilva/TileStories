using System.Linq;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Guide
{
    // The guide's actions in the app's action registry: Start the tour, the guide on this place, the guide's panel.
    // Start the tour (scope Guide); the guide on this place (On tap's Guide, the Lab's actionDef("guide"): its tour, continued where it
    // stopped; a place with no tour: the guide's panel, the Lab's Ask until Ask lands); the guide's panel (the bar's ✦: opens or closes
    // the Guide's overlay through the router port, DC-74); Show (DC-211, DC-213): any show target by its path (args target, says): resolved
    // in the app's show-target registry, the visitor's way to it played by the guide's host (GuideShowDirector: the demo hand, DC-179), then the leaf shown; a wrong
    // path = false and Targets().LastError names what exists. The card's show_block / show_media are its shortcuts.
    public static class GuideActions
    {
        public const string Tour = "tour", Here = "guide";
        // The guide's panel: its action and its overlay (GuideRegistrations), the place with no tour's answer
        public const string Panel = "menu";
        // The card's action that puts a place's card on the wall (Card registers it: CardActions.OnTheWall)
        public const string CardOnTheWall = "card_wall";
        // Show a target (the agent's tool `show`, M15; a tour step's cue, U-DC16) and its arguments
        public const string Show = Services.ShowTarget.Action, TargetArg = Services.ShowTarget.TargetArg, SaysArg = Services.ShowTarget.SaysArg;

        // The app's show-target registry and the path of what the card shows now (AppShowTargets.Boot sets them: the guide never names the card)
        public static System.Func<ShowTargetRegistry> Targets { get; set; }
        public static System.Func<string> ShownPath { get; set; }

        public static void Register(ActionRegistry registry)
        {
            registry.Register(new ActionDef(Tour, "Start the tour", "play", "guide_start", _ => StartTour(), scopes: new[] { ActionScope.Guide }, role: ActionRole.Guide));
            registry.Register(new ActionDef(Here, "The guide on this place (its tour, else the guide's panel)", "sparkles", "tap_guide",
                c => GuideHere(c, registry), scopes: new[] { ActionScope.Place }, role: ActionRole.Guide));
            registry.Register(new ActionDef(Panel, "The guide's panel (open or close)", "sparkles", "main_bar_guide", _ => TogglePanel(),
                scopes: new[] { ActionScope.App, ActionScope.Card }, opens: Panel));
            registry.Register(new ActionDef(Show, "Show something to the visitor (the guide)", "sparkles", "show_target", RunShow,
                offers: c => c.Arg(TargetArg) != "", scopes: new[] { ActionScope.Guide }));
        }

        // Resolve the path (relative to what is in view), do each node's reach in order (one not possible now is left to the leaf's own
        // show, which waits for the card), then show the leaf with the guide's words
        private static bool RunShow(ActionContext c) => ShowPath(c.Arg(TargetArg), c.Arg(SaysArg), out _);

        // Show one target by its path with the guide's words (the show action; a tour step's cue): false with the reason when the path
        // does not resolve (or no registry is booted)
        public static bool ShowPath(string target, string says, out string error)
        {
            var targets = Targets?.Invoke();
            if (targets == null) { error = "no show targets: the app has not booted its registry"; return false; }
            string here = ShownPath?.Invoke() ?? "";
            var nodes = targets.Resolve(target, here, out error);
            if (nodes == null || nodes.Count == 0) return false;
            // - DC-179: the hand takes the visitor's steps (the guide's host plays them); no host (no wall running): each reach at once
            var director = GuideTourHost.Of(Object.FindFirstObjectByType<WallSession>())?.Shows;
            if (director != null)
            {
                var from = here != "" ? targets.Resolve(here, "", out _) : null;
                return director.Play(from, targets.Expand(nodes), says);
            }
            // - one landing line on the app's path for what the reaches open (NB-67)
            var router = ScreenRouter.Current;
            router?.BeginGuide();
            try
            {
                for (int i = 0; i < nodes.Count - 1; i++) nodes[i].Reach.Go();
                return nodes[nodes.Count - 1].Show(says);
            }
            finally { router?.EndGuide(); }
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
