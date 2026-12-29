// A card token read BY NAME from the app theme the element sits under (colours and plain numbers).
// ThemeController.TryResolverFor: the nearest .ts-app root's theme and mode, the data its stylesheet is generated from; never a stylesheet read.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public static class CardTokenColours
    {
        public static bool TryResolve(VisualElement from, string token, out Color colour)
        {
            colour = default;
            if (string.IsNullOrEmpty(token)) return false;
            return ThemeController.TryResolverFor(from, out var theme) && theme.TryColour(token, out colour);
        }

        public static bool TryNumber(VisualElement from, string token, out float number)
        {
            number = 0f;
            if (string.IsNullOrEmpty(token) || !ThemeController.TryResolverFor(from, out var theme)) return false;
            return theme.TryNumber(token, out number) || theme.TryPixels(token, out number);
        }

        public static float Number(VisualElement from, string token) => TryNumber(from, token, out float n) ? n : 0f;
    }
}
