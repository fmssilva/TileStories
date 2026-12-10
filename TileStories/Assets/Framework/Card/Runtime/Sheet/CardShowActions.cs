using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Card
{
    // The card's "show" shortcuts for the guide (DC-85, DC-86, DC-211): show_block and show_media in the app's one action registry.
    // Their arguments (ActionContext.Args; the guide's agent tools hand theirs, M15): block (the block's key), item (show_media: which
    // picture of the block, from 0), point ("x,y", 0-1 across that picture), says (the guide's words, handed on to whoever listens).
    // Each writes the target's path (poi:<place>/b:<block>[/m:<item>][/@x,y,w,h]: a point is a 0.06 area round it) and runs the guide's
    // one show action (ShowTarget.Action) through the registry: the card never names the guide. The place: the context's, else the card
    // shown. Offered only with a block to show, so no list offers them as a button. AppActions registers them.
    public static class CardShowActions
    {
        public const string ShowBlock = "show_block", ShowMedia = "show_media";
        public const string BlockArg = "block", ItemArg = "item", PointArg = "point", SaysArg = "says";
        // A point's area: this share of the picture, centred on it
        public const float PointArea = 0.06f;

        public static void Register(ActionRegistry registry)
        {
            registry.Register(new ActionDef(ShowBlock, "Show a block of the card (the guide)", "lines", "show_block", c => Run(registry, c, false),
                offers: HasBlock, scopes: new[] { ActionScope.Guide }));
            registry.Register(new ActionDef(ShowMedia, "Show a picture of the card (the guide)", "gallery", "show_media",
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

        // show_block's path: the block, or (with a point) the area round the point of its first picture
        public static string BlockPath(string place, string block, Vector2? point = null) =>
            point.HasValue ? MediaPath(place, block, 0, point) : ShowTarget.Child(ShowTarget.Child("", ShowTarget.Place, place), ShowTarget.Block, block);

        // show_media's path: picture `item` of the block, and the area round `point` on it
        public static string MediaPath(string place, string block, int item, Vector2? point)
        {
            string path = ShowTarget.Child(ShowTarget.Child(ShowTarget.Child("", ShowTarget.Place, place), ShowTarget.Block, block),
                ShowTarget.Media, item.ToString(CultureInfo.InvariantCulture));
            return point.HasValue ? ShowTarget.ChildArea(path, AreaRound(point.Value)) : path;
        }

        // The 0.06 area centred on a point, kept inside the picture
        public static Rect AreaRound(Vector2 p) =>
            new Rect(Mathf.Clamp(p.x - PointArea / 2f, 0f, 1f - PointArea), Mathf.Clamp(p.y - PointArea / 2f, 0f, 1f - PointArea), PointArea, PointArea);

        // "x,y" (invariant numbers, each 0-1), else none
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
