using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // How high a card block's dock opens and whether the block goes
    // on the wall. Three layers, the first that says wins: (MD-191, 194, 399) the block's own (`dock_cm`, `on_wall`), the wall's change for its family (`card.json > dock.height_cm`, Editor 4.3), the framework's
    // (FrameworkCm). Pure: the numbers go to DockHeightRule; the family of a block comes from its kind (the caller).
    public static class CardDockRule
    {
        public static float FrameworkCm(string family) => family switch
        {
            BuiltInFamilies.About => 4.5f,
            BuiltInFamilies.Media => 3f,
            BuiltInFamilies.Stories => 3.5f,
            Animate => 5.5f,
            BuiltInFamilies.Play => 3f,
            _ => 3f,
        };

        public const string On = "on", Off = "off";

        public const string Animate = "animate";

        public static float FamilyChangeCm(CardSettings settings, string family)
        {
            var list = settings?.dock?.height_cm;
            if (list == null) return -1f;
            foreach (var entry in list)
                if (entry != null && entry.family == family) return entry.cm;
            return -1f;
        }

        public static float CmOf(CardSettings settings, BlockInstanceData block, string family) =>
            DockHeightRule.DefaultCm(block?.dock_cm ?? -1f, FamilyChangeCm(settings, family), FrameworkCm(family));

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
