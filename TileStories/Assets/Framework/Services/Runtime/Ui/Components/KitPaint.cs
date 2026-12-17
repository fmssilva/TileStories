using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The kit's one C# colour write (G-K, U-CL A5): what USS cannot say -- a role face per hue x state x knob (ButtonStates), a nav item's
    // data colour (TsNavBar), a token times an alpha token (TsChevron's face and edge, TsBadge: no color-mix), an ink at 3:1 (TsAvatarButton),
    // an icon's run-time ink (TsIcon), a light's mesh base (TsLight); one owner for the guard; a null keyword gives the sheet's colour back.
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
