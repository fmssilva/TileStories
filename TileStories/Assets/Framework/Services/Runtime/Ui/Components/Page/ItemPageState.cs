// One item's page state on the item skeleton (U-KIT-ITEM).
// The panel's mode and height, its scroll, full view, See through (U-WC2-6b): session memory the client keeps per item.
// The skeleton (TsItemPage) reads and writes it; Mode "" = never shown (it follows the item before it: hidden stays hidden, full stays full).
namespace TileStories.Services
{
    public sealed class ItemPageState
    {
        public string Mode = "";
        public float PanelCm = -1f;
        public float LastCm = -1f;
        public string LastMode = ItemSplitRule.Rest;
        public float Scroll;
        public bool Full;
        public ItemPageState BeforeFull;
        public ItemSeeThroughRule.State SeeThrough = ItemSeeThroughRule.Off;

        public bool Fresh => Mode == "";

        public ItemPageState Copy()
        {
            var copy = (ItemPageState)MemberwiseClone();
            copy.BeforeFull = BeforeFull?.Copy();
            return copy;
        }
    }
}
