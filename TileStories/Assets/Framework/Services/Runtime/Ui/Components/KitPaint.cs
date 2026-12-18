// The kit's one C# colour write (G-K, U-CL A5): what USS cannot say -- a role face per hue x state x knob (ButtonStates), a nav item's
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class KitPaint
    {
        public static void Face(VisualElement element, StyleColor colour) => element.style.backgroundColor = colour;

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
