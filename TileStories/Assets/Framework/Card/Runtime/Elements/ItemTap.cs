// A story picture's tap: the Média item page of its record.
// On the page only, when the row's Tap opens the item; a file without a record opens nothing. The page underneath stays as left.
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    public static class ItemTap
    {
        public static string KeyOf(ElementRow row, ElementBindContext context, string file)
        {
            var block = context.Block;
            if (context.Surface != ElementSurface.Page || block?.OpenMedia == null) return "";
            if (ElementRules.TapOf(row, context.Element) != ElementOptions.TapOpenItem) return "";
            return CarouselRule.KeyOf(RegionLookupRule.RecordOf(block.MediaRecords, file));
        }

        public static TsTap Hook(VisualElement on, ElementBindContext context, string key)
        {
            on.EnableInClassList("card-tap", key.Length > 0);
            if (key.Length == 0) return null;
            return TsTap.Hook(on, () => context.Block?.OpenMedia?.Invoke(key, on), look: TsTap.Looks.None);
        }

        public static void Unhook(VisualElement on, ref TsTap tap)
        {
            tap?.Unhook();
            tap = null;
            on.RemoveFromClassList("card-tap");
        }
    }
}
