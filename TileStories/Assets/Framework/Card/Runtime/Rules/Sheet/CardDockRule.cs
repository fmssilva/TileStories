using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // How high a card block's dock opens and whether the block goes on the wall (MD-191, 194, 399). Three layers, the first that says wins:
    // the block's own (`dock_cm`, `on_wall`), the wall's change for its family (`card.json > dock.height_cm`, Editor 4.3), the framework's
    // (FrameworkCm). Pure: the numbers go to DockHeightRule; the family of a block comes from its kind (the caller).
    public static class CardDockRule
    {
        // What a framework family opens at, in cm (MD-399): about 4.5, media 3, stories 3.5, animate 5.5 (the family when it exists), games
        // 3, guide 2; any other family 3
        public static float FrameworkCm(string family) => family switch
        {
            BuiltInFamilies.About => 4.5f,
            BuiltInFamilies.Media => 3f,
            BuiltInFamilies.Stories => 3.5f,
            Animate => 5.5f,
            BuiltInFamilies.Play => 3f,
            BuiltInFamilies.Guides => 2f,
            _ => 3f,
        };

        // A block's own On the wall choice: "" (the family's), "on" or "off"
        public const string On = "on", Off = "off";

        // The key of the Animate family (MD-358): not a registered family yet, its default waits here
        public const string Animate = "animate";

        // The wall's change for a family, or -1 when it changes none (a null or empty settings too)
        public static float FamilyChangeCm(CardSettings settings, string family)
        {
            var list = settings?.dock?.height_cm;
            if (list == null) return -1f;
            foreach (var entry in list)
                if (entry != null && entry.family == family) return entry.cm;
            return -1f;
        }

        // A block's dock height in cm: its own, else the wall's for its family, else the framework's
        public static float CmOf(CardSettings settings, BlockInstanceData block, string family) =>
            DockHeightRule.DefaultCm(block?.dock_cm ?? -1f, FamilyChangeCm(settings, family), FrameworkCm(family));

        // Whether the block goes on the wall: Visit never (screen only); else its own "on" / "off", else on
        public static bool OnWall(BlockInstanceData block, string family)
        {
            if (family == BuiltInFamilies.Visit) return false;
            return block?.on_wall switch
            {
                On => true,
                Off => false,
                _ => true,
            };
        }
    }
}
