using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The kit's one C# colour write (G-K, U-CL A5 design pass): a look is a modifier class and a var() in the part's sheet; what stays
    // in C# is a colour the kit computes at run time and USS cannot say -- a role face per hue x state x knob (ButtonStates), a nav item's
    // colour from its own data token (TsNavBar), a token times an alpha token (TsChevron, TsBadge: USS has no color-mix), an ink at the
    // alpha its disc needs for 3:1 (TsAvatarButton, DC-190), an icon's ink by a token its owner names at run time (TsIcon) and the mesh
    // base a light's material needs (TsLight, U-DC12). Every such write goes through here, so the guard holds one owner; a null keyword
    // gives the element its sheet's colour back.
    public static class KitPaint
    {
        // The element's face (background)
        public static void Face(VisualElement element, StyleColor colour) => element.style.backgroundColor = colour;

        // The element's ink (its words' or icon's colour)
        public static void Ink(VisualElement element, StyleColor colour) => element.style.color = colour;

        // The sheet's own colour back
        public static readonly StyleColor Sheet = new(StyleKeyword.Null);
    }
}
