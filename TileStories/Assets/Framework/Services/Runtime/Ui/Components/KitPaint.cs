// The kit's C# ink and edge writes (G-K, U-CL A5): what USS cannot say -- a role ink per hue x state (ButtonStates), a nav item's
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class KitPaint
    {
        public static void Ink(VisualElement element, StyleColor colour) => element.style.color = colour;

        public static void Edge(VisualElement element, StyleColor colour)
        {
            element.style.borderTopColor = colour;
            element.style.borderRightColor = colour;
            element.style.borderBottomColor = colour;
            element.style.borderLeftColor = colour;
        }

        public static readonly StyleColor Sheet = new(StyleKeyword.Null);
    }
}
