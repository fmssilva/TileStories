using System.Collections.Generic;

namespace TileStories.Media
{
    // How deep the Media pages stack (MD-114, refined by MD-226), pure: at most 4 levels (Gallery › Item › … › Compose); Animate never
    // stacks (it is the item page's own state); Compose is the last (nothing opens over it; only Share leaves it); the world is a place
    // of the same page (Screen ‖ Wall), never a level, so "world" is refused as a kind.
    public static class MediaDepthRule
    {
        public const int Max = 4;
        public const string Gallery = "gallery", Item = "item", Compose = "compose", Animate = "animate", World = "world";

        // May a level of `kind` open over `stack` (the kinds open now, bottom first)?
        public static bool CanPush(IReadOnlyList<string> stack, string kind)
        {
            if (string.IsNullOrEmpty(kind) || kind == Animate || kind == World) return false;
            int n = stack?.Count ?? 0;
            if (n >= Max) return false;
            return n == 0 || stack[n - 1] != Compose;
        }
    }
}
