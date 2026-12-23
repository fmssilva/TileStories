// The scroll page: a page body that scrolls inside its host.
// Level 5 (U-KIT-SCAN C5): the eyebrow over the content, the scroller, the veil an Over panel closes on, the pinned top bar a page's top line
// rides when it scrolls away (pinned in, it covers the eyebrow), a pinch's dots on the eyebrow's row, and its PathPage (the path, its scroll as left).
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsScrollPage
    {
        public const string Block = "ts-scroll-page", PinnedClass = Block + "--pinned";

        public VisualElement Root { get; }
        public TsScroll Scroll { get; }
        public TsText Overline { get; }
        public TsVeil Veil { get; }
        public TsTopBar Pinned { get; }
        public TsDots Dots { get; }
        public PathPage Path { get; }

        public TsScrollPage(string name, string overline, int dots, string owner = null)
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
            Veil = new TsVeil("panel") { name = "veil" };
            Veil.AddToClassList(Block + "__veil");
            Veil.style.display = DisplayStyle.None;
            Root.Add(Veil);
            Pinned = new TsTopBar(null, null, null) { name = "pinned", Form = TsTopBar.Pinned };
            Pinned.style.display = DisplayStyle.None;
            Root.Add(Pinned);
            Pinned.PinnedInChanged += on => Root.EnableInClassList(PinnedClass, on);
            Dots = new TsDots(dots, -1, "round") { name = "dots", Pill = true, Upto = true };
            Dots.AddToClassList(Block + "__dots");
            Dots.style.display = DisplayStyle.None;
            Root.Add(Dots);
            Path = new PathPage(owner ?? name, Root);
            Path.Hide = Path.Leave;
            Path.Add(new ScrollPart(Scroll));
        }

        public void Open(string address, string kind, VisualElement origin = null, string baseAddress = "") => Path.Enter(address, kind, origin, baseAddress);

        public void Close() => Path.Close();
    }
}
