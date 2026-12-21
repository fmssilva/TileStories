// The theme's colour reading and arithmetic (U-KIT-CLEAN): CSS colour text to a Color, a colour at another alpha, opaque, none. The one
// place a Color is built from text or numbers, so the kit's components hold no colour literal (UiKitGuardTests); every colour they paint
// comes from a token and only passes through here.
using System.Globalization;
using UnityEngine;

namespace TileStories.Services
{
    public static class ThemeColour
    {
        // no colour: nothing painted, or a value not read yet
        public static readonly Color None = Color.clear;

        // the identity tint: a texture drawn as it is (the blurred wall under the glass, the white of a face's top gradient)
        public static readonly Color Untinted = Color.white;

        public static Color WithAlpha(Color c, float alpha)
        {
            c.a = alpha;
            return c;
        }

        public static Color Opaque(Color c) => WithAlpha(c, 1f);

        // channels already in 0..1, fully opaque (a mean of sampled pixels)
        public static Color Rgb(float r, float g, float b) => new Color(r, g, b, 1f);

        // `#rgb[a]`, `#rrggbb[aa]`, `rgb(...)`, `rgba(...)` (channels 0..255, alpha 0..1) or `transparent`
        public static bool TryParse(string text, out Color c)
        {
            c = None;
            if (text == "transparent") return true;
            if (text.StartsWith("#")) return ColorUtility.TryParseHtmlString(text, out c);
            int open = text.IndexOf('('), close = text.LastIndexOf(')');
            if (open < 0 || close < open) return false;
            var p = text.Substring(open + 1, close - open - 1).Split(',');
            if (p.Length < 3) return false;
            var n = new float[4] { 0, 0, 0, 1 };
            for (int i = 0; i < p.Length && i < 4; i++)
                if (!float.TryParse(p[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out n[i])) return false;
            c = new Color(n[0] / 255f, n[1] / 255f, n[2] / 255f, n[3]);
            return true;
        }
    }
}
