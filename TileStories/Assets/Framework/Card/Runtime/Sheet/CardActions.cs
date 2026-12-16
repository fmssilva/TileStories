using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    // The card's actions in the app's one action registry (the Lab's screen/router.js ACTION "card"): Open the card; and its media as
    // On tap's kinds (the Lab's media/*.js actionDef: Then & now, Gallery, 3D viewer, 360 view): offered when the place's card holds that
    // block (or its host says so: the context's fact), run as the card opened at that block (PoiCardHost.ShowAt; OT-17).
    // Any list may offer it (On tap, the action bar, What next?); running it selects the place, and the card opens on the selection
    // as a marker tap does (PoiCardHost follows SelectionEventBus). AppActions registers it at boot.
    public static class CardActions
    {
        public const string Card = "card";
        // The card on the wall (WP-110 Tablet + Mini): the guide on a place opens it there (GuideActions runs it by this key)
        public const string OnTheWall = "card_wall";
        public const string ThenNow = "then_now", Gallery = "gallery", Model = "model_screen", Pano = "pano";

        // Each medium: its key, Editor name, icon, words, the context fact a host may give, the block kind it opens
        private static readonly (string Key, string Name, string Icon, string Word, string Fact, string Kind)[] Media =
        {
            (ThenNow, "Then & now", "compare", "tap_then_now", "then_now", BuiltInBlocks.BeforeAfterKind),
            (Gallery, "Gallery", "gallery", "tap_gallery", "gallery", BuiltInBlocks.GalleryKind),
            (Model, "3D viewer", "ar", "tap_3d", "model", BuiltInBlocks.Model3DKind),
            (Pano, "360 view", "compass", "tap_360", "pano", BuiltInBlocks.Panorama360Kind),
        };

        // Register the card's actions
        public static void Register(ActionRegistry registry)
        {
            registry.Register(new ActionDef(Card, "Open the card", "lines", "tap_story", OpenCard, role: ActionRole.Story));
            registry.Register(new ActionDef(OnTheWall, "Open the card on the wall", "tablet", "card_where_wall", c => PutOnTheWall(c.Place)));
            foreach (var m in Media)
            {
                var (kind, fact) = (m.Kind, m.Fact);
                registry.Register(new ActionDef(m.Key, m.Name, m.Icon, m.Word, c => OpenAt(c.Place, kind),
                    offers: c => c.Has(fact) || BlockOf(c.Place, kind) != null, scopes: new[] { ActionScope.Place }, role: ActionRole.Media));
            }
        }

        // Open the card of the context's place; false without a place
        private static bool OpenCard(ActionContext ctx)
        {
            if (string.IsNullOrEmpty(ctx.Place)) return false;
            // - the card's flow (the app's main screen) opens it at Half (WP-110); elsewhere at the wall's Opens at
            var host = Host();
            if (host != null && host.FlowOn) host.ShowAtHalf(ctx.Place);
            else SelectionEventBus.Select(ctx.Place);
            return true;
        }

        // The card of `place` on the wall beside it, the Mini at the foot
        private static bool PutOnTheWall(string place)
        {
            var host = Host();
            if (host == null || string.IsNullOrEmpty(place)) return false;
            host.ShowOnTheWall(place);
            return true;
        }

        private static PoiCardHost Host() => Object.FindFirstObjectByType<PoiCardHost>();

        // The place's first shown block of `kind` (its instance key), else null
        private static string BlockOf(string place, string kind)
        {
            if (string.IsNullOrEmpty(place)) return null;
            var poi = Host()?.Place(place);
            return poi?.card?.blocks?.FirstOrDefault(b => b != null && b.kind == kind)?.key;
        }

        // The card of `place` opened at its block of `kind`
        private static bool OpenAt(string place, string kind)
        {
            var host = Host();
            if (host == null || string.IsNullOrEmpty(place)) return false;
            host.ShowAt(place, BlockOf(place, kind));
            return true;
        }
    }
}
