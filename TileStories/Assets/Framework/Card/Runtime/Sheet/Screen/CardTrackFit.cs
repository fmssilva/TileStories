// The one fit of the card's swipe tracks: each cell CardTrackRule's width.
// From the cell's own USS (min-width, margin-right) and, while Peek Next Card is on, the theme's --ts-cmp-card-track-peek slice.
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace TileStories.Card
{
    public static class CardTrackFit
    {
        public const string PeekToken = "--ts-cmp-card-track-peek";

        public static void Apply(ScrollView track, IReadOnlyList<VisualElement> cells, bool peekNext) => Apply(track.contentViewport, track.contentContainer, cells, peekNext);

        public static float Apply(VisualElement viewport, IReadOnlyList<VisualElement> cells, bool peekNext) => Apply(viewport, null, cells, peekNext);

        private static float Apply(VisualElement viewport, VisualElement content, IReadOnlyList<VisualElement> cells, bool peekNext)
        {
            if (cells.Count == 0) return 0f;
            float strip = viewport.contentRect.width;
            var style = cells[0].resolvedStyle;
            float narrowest = style.minWidth.value, gap = style.marginRight;
            if (float.IsNaN(strip) || strip <= 0f || float.IsNaN(narrowest) || narrowest <= 0f) return 0f;
            float start = content == null || float.IsNaN(content.resolvedStyle.paddingLeft) ? 0f : content.resolvedStyle.paddingLeft;
            float end = content == null || float.IsNaN(content.resolvedStyle.paddingRight) ? 0f : content.resolvedStyle.paddingRight;
            float width = CardTrackRule.CellWidthInset(strip, start, end, narrowest, gap, PeekOf(viewport, peekNext), cells.Count);
            foreach (var cell in cells) cell.style.width = width;
            return width;
        }

        public static float PeekOf(VisualElement track, bool peekNext) => peekNext ? CardTokenColours.Number(track, PeekToken) : 0f;
    }
}
