// The card's show shortcuts for the guide: show_block and show_media.
// Arguments block, item, point ("x,y"), says; each writes the target's path (poi:/b:/m:/@area) and runs the guide's show;
// offered when the place's card holds the block; icons by function.
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Card
{
    public static class CardShowActions
    {
        public const string ShowBlock = "show_block", ShowMedia = "show_media";
        public const string BlockArg = "block", ItemArg = "item", PointArg = "point", SaysArg = "says";
        public const float PointArea = 0.06f;

        public static void Register(ActionRegistry registry)
        {
            registry.Register(new ActionDef(ShowBlock, "Show a block of the card (the guide)", TsIcons.Read, "show_block", c => Run(registry, c, false),
                offers: HasBlock, scopes: new[] { ActionScope.Guide }));
            registry.Register(new ActionDef(ShowMedia, "Show a picture of the card (the guide)", TsIcons.Gallery, "show_media",
                c => Run(registry, c, true), offers: HasBlock, scopes: new[] { ActionScope.Guide }));
        }

        private static bool HasBlock(ActionContext c) => c.Arg(BlockArg) != "";

        private static bool Run(ActionRegistry registry, ActionContext c, bool media)
        {
            string place = !string.IsNullOrEmpty(c.Place) ? c.Place : Object.FindFirstObjectByType<PoiCardHost>()?.ShownPoiId;
            if (string.IsNullOrEmpty(place)) return false;
            string path = media ? MediaPath(place, c.Arg(BlockArg), Item(c.Arg(ItemArg)), Point(c.Arg(PointArg)))
                : BlockPath(place, c.Arg(BlockArg), Point(c.Arg(PointArg)));
            return registry.Run(ShowTarget.Action, new ActionContext
            {
                Place = place, Host = c.Host, From = c.From, Why = c.Why,
                Args = new Dictionary<string, string> { [ShowTarget.TargetArg] = path, [ShowTarget.SaysArg] = c.Arg(SaysArg) },
            });
        }

        public static string BlockPath(string place, string block, Vector2? point = null) =>
            point.HasValue ? MediaPath(place, block, 0, point) : ShowTarget.Child(ShowTarget.Child("", ShowTarget.Place, place), ShowTarget.Block, block);

        public static string MediaPath(string place, string block, int item, Vector2? point)
        {
            string path = ShowTarget.Child(ShowTarget.Child(ShowTarget.Child("", ShowTarget.Place, place), ShowTarget.Block, block),
                ShowTarget.Media, item.ToString(CultureInfo.InvariantCulture));
            return point.HasValue ? ShowTarget.ChildArea(path, AreaRound(point.Value)) : path;
        }

        public static Rect AreaRound(Vector2 p) =>
            new Rect(Mathf.Clamp(p.x - PointArea / 2f, 0f, 1f - PointArea), Mathf.Clamp(p.y - PointArea / 2f, 0f, 1f - PointArea), PointArea, PointArea);

        public static Vector2? Point(string words)
        {
            var parts = (words ?? "").Split(',');
            if (parts.Length != 2) return null;
            if (!float.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float x)) return null;
            if (!float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float y)) return null;
            return new Vector2(Mathf.Clamp01(x), Mathf.Clamp01(y));
        }

        private static int Item(string words) => int.TryParse(words, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) && n > 0 ? n : 0;
    }
}
