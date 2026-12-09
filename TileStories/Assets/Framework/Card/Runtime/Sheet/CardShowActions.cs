using System.Globalization;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Card
{
    // The card's "show" actions for the guide (DC-85, DC-86): show_block and show_media in the app's one action registry.
    // Their arguments (ActionContext.Args; the guide's agent tools hand theirs, M15): block (the block's key), item (show_media: which
    // picture of the block, from 0), point ("x,y", 0-1 across that picture), says (the guide's words, handed on to whoever listens).
    // Run: the card of the context's place (else the one shown) at Half if it is not up, scrolled to the block, the block lit
    // (PoiCardHost.ShowBlock, CardShowMark). Offered only with a block to show, so no list offers them as a button. AppActions registers
    // them; whoever listens to PoiCardHost.Showed (the app's root) hears what was shown.
    public static class CardShowActions
    {
        public const string ShowBlock = "show_block", ShowMedia = "show_media";
        public const string BlockArg = "block", ItemArg = "item", PointArg = "point", SaysArg = "says";

        public static void Register(ActionRegistry registry)
        {
            registry.Register(new ActionDef(ShowBlock, "Show a block of the card (the guide)", "lines", "show_block", c => Show(c, 0),
                offers: HasBlock, scopes: new[] { ActionScope.Guide }));
            registry.Register(new ActionDef(ShowMedia, "Show a picture of the card (the guide)", "gallery", "show_media",
                c => Show(c, Item(c.Arg(ItemArg))), offers: HasBlock, scopes: new[] { ActionScope.Guide }));
        }

        private static bool HasBlock(ActionContext c) => c.Arg(BlockArg) != "";

        private static bool Show(ActionContext c, int item)
        {
            var host = Object.FindFirstObjectByType<PoiCardHost>();
            if (host == null) return false;
            string place = !string.IsNullOrEmpty(c.Place) ? c.Place : host.ShownPoiId;
            return !string.IsNullOrEmpty(place) && host.ShowBlock(place, c.Arg(BlockArg), item, Point(c.Arg(PointArg)), c.Arg(SaysArg));
        }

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
