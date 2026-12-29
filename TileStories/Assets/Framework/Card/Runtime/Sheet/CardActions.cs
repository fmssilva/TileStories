// The card's actions in the app's one action registry.
// The media are offered when the place's set holds that kind (or the context says so) and open Média: the gallery, or that item;
// any list may offer them (On tap, the action bar, What next?); icons by function.
using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    public static class CardActions
    {
        public const string Card = "card";
        public const string OnTheWall = "card_wall";
        public const string ThenNow = "then_now", Gallery = "gallery", Model = "model_screen", Pano = "pano";

        private static readonly (string Key, string Name, string Icon, string Word, string Fact, string Kind)[] Media =
        {
            (ThenNow, "Then & now", "compare", "tap_then_now", "then_now", MediaKindsRule.ThenNow),
            (Gallery, "Gallery", "gallery", "tap_gallery", "gallery", ""),
            (Model, "3D viewer", "ar", "tap_3d", "model", MediaRecordKinds.Model),
            (Pano, "360 view", "compass", "tap_360", "pano", MediaRecordKinds.Panorama),
        };

        public static void Register(ActionRegistry registry)
        {
            registry.Register(new ActionDef(Card, "Open the card", TsIcons.Read, "tap_story", OpenCard, role: ActionRole.Story));
            registry.Register(new ActionDef(OnTheWall, "Open the card on the wall", TsIcons.OnTheWall, "card_where_wall", c => PutOnTheWall(c.Place)));
            foreach (var m in Media)
            {
                var (kind, fact) = (m.Kind, m.Fact);
                registry.Register(new ActionDef(m.Key, m.Name, m.Icon, m.Word, c => OpenAt(c.Place, kind),
                    offers: c => c.Has(fact) || RecordOf(c.Place, kind) != null, scopes: new[] { ActionScope.Place }, role: ActionRole.Media));
            }
        }

        private static bool OpenCard(ActionContext ctx)
        {
            if (string.IsNullOrEmpty(ctx.Place)) return false;
            var host = Host();
            if (host != null && host.FlowOn) host.ShowAtHalf(ctx.Place);
            else SelectionEventBus.Select(ctx.Place);
            return true;
        }

        private static bool PutOnTheWall(string place)
        {
            var host = Host();
            if (host == null || string.IsNullOrEmpty(place)) return false;
            host.ShowOnTheWall(place);
            return true;
        }

        private static PoiCardHost Host() => Object.FindFirstObjectByType<PoiCardHost>();

        private static MediaRecord RecordOf(string place, string kind)
        {
            if (string.IsNullOrEmpty(place)) return null;
            var items = Host()?.MediaSetOf(MediaSet.PlacePrefix + place)?.Items;
            return items?.FirstOrDefault(r => r != null && (kind == "" || MediaKindsRule.KindOf(r) == kind));
        }

        private static bool OpenAt(string place, string kind)
        {
            var host = Host();
            var record = RecordOf(place, kind);
            if (host == null || record == null) return false;
            return kind == "" ? host.OpenMedia(host.MediaSetOf(MediaSet.PlacePrefix + place), "", null, MediaOrigin.Kind.OnTap)
                : host.OpenMedia(host.MediaSetOf(MediaSet.PlacePrefix + place), CarouselRule.KeyOf(record), null, MediaOrigin.Kind.Link);
        }
    }
}
