// The scroll page: a page body that scrolls inside its host.
// The scroll page (Level 5 skeleton; U-KIT-SCAN C5): a page body that scrolls inside its host (the card's page slot, a dock) -- the eyebrow over the content, the scroller, the veil an Over panel closes on, the pinned top bar a page's top line rides when it scrolls
// away, and the dots a pinch shows. The page fills Scroll and picks which parts it shows; every look is the parts' and Page.uss's.
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsScrollPage
    {
        public const string Block = "ts-scroll-page";

        public VisualElement Root { get; }
        public TsScroll Scroll { get; }
        public TsText Overline { get; }
        public TsVeil Veil { get; }
        public TsTopBar Pinned { get; }
        public TsDots Dots { get; }

        public TsScrollPage(string name, string overline, int dots)
        {
            Root = new VisualElement { name = name };
            Root.AddToClassList(Block);
            Root.AddToClassList(TsSurface.OverContentClass);
            Scroll = new TsScroll { name = "scroll" };
            Scroll.AddToClassList(Block + "__scroll");
            Root.Add(Scroll);
            Overline = new TsText(overline ?? "", "eyebrow") { name = "overline", pickingMode = PickingMode.Ignore, Caps = true, LeadRule = true };
            Overline.AddToClassList(Block + "__overline");
            Overline.style.display = string.IsNullOrEmpty(overline) ? DisplayStyle.None : DisplayStyle.Flex;
            Scroll.Add(Overline);
            Veil = new TsVeil { name = "veil" };
            Veil.AddToClassList(Block + "__veil");
            Veil.style.display = DisplayStyle.None;
            Root.Add(Veil);
            Pinned = new TsTopBar(null, null, null) { name = "pinned", Form = TsTopBar.Pinned };
            Pinned.style.display = DisplayStyle.None;
            Root.Add(Pinned);
            Dots = new TsDots(dots, -1, "round") { name = "dots", Pill = true, Upto = true };
            Dots.AddToClassList(Block + "__dots");
            Dots.style.display = DisplayStyle.None;
            Root.Add(Dots);
        }
    }
}
