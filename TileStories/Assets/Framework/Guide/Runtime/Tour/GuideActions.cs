// The guide's actions in the app's one action registry.
// Start the tour; the guide on this place (its tour where it stopped, else the guide's panel); the panel (the bar's ✦, DC-74);
// Show (DC-211/213): a show target by path, the way played by GuideShowDirector, a wrong path = false and LastError names what exists.
using System.Linq;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Guide
{
    public static class GuideActions
    {
        public const string Tour = "tour", Here = "guide";
        public const string Panel = "menu";
        public const string CardOnTheWall = "card_wall";
        public const string Show = Services.ShowTarget.Action, TargetArg = Services.ShowTarget.TargetArg, SaysArg = Services.ShowTarget.SaysArg;

        public static System.Func<ShowTargetRegistry> Targets { get; set; }
        public static System.Func<string> ShownPath { get; set; }

        public static void Register(ActionRegistry registry)
        {
            registry.Register(new ActionDef(Tour, "Start the tour", TsIcons.GuidedTour, "guide_start", _ => StartTour(), scopes: new[] { ActionScope.Guide }, role: ActionRole.Guide));
            registry.Register(new ActionDef(Here, "The guide on this place (its tour, else the guide's panel)", TsIcons.Guide, "tap_guide",
                c => GuideHere(c, registry), scopes: new[] { ActionScope.Place }, role: ActionRole.Guide));
            registry.Register(new ActionDef(Panel, "The guide's panel (open or close)", TsIcons.Guide, "main_bar_guide", _ => TogglePanel(),
                scopes: new[] { ActionScope.App, ActionScope.Card }, opens: Panel));
            registry.Register(new ActionDef(Show, "Show something to the visitor (the guide)", TsIcons.Guide, "show_target", RunShow,
                offers: c => c.Arg(TargetArg) != "", scopes: new[] { ActionScope.Guide }));
        }

        private static bool RunShow(ActionContext c) => ShowPath(c.Arg(TargetArg), c.Arg(SaysArg), out _);

        public static bool ShowPath(string target, string says, out string error)
        {
            var targets = Targets?.Invoke();
            if (targets == null) { error = "no show targets: the app has not booted its registry"; return false; }
            string here = ShownPath?.Invoke() ?? "";
            var nodes = targets.Resolve(target, here, out error);
            if (nodes == null || nodes.Count == 0) return false;
            var director = GuideTourHost.Of(Object.FindFirstObjectByType<WallSession>())?.Shows;
            if (director != null)
            {
                var from = here != "" ? targets.Resolve(here, "", out _) : null;
                return director.Play(from, targets.Expand(nodes), says);
            }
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
