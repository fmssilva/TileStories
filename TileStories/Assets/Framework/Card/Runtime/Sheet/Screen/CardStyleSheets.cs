// The card's stylesheets in the order they apply: the container, then the blocks' sheets.
// CardParts.uss, one per family, an app's own last; the wall's PoiCardHost and the gallery's CardGalleryHarness share the list.
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace TileStories.Card
{
    public static class CardStyleSheets
    {
        public static IEnumerable<StyleSheet> InOrder(StyleSheet container, IEnumerable<StyleSheet> blockStyles)
        {
            yield return container;
            if (blockStyles == null) yield break;
            foreach (var sheet in blockStyles) yield return sheet;
        }
    }
}
