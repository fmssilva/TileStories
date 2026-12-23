// The scroll page: a page body that scrolls inside its host.
// Level 5 (U-KIT-SCAN C5): the eyebrow over the content, the scroller, the veil an Over panel closes on, the pinned top bar a page's top line
// rides when it scrolls away (Pin: into the host's Head as its filter row, else the own pinned bar), a pinch's dots, and its PathPage.
using UnityEngine;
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
            Veil = new TsVeil() { name = "veil" };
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

        private TsTopBar _head;
        private VisualElement _pinned;

        public TsTopBar Head
        {
            get => _head;
            set
            {
                if (_head == value) return;
                var row = _pinned;
                Pin(null);
                _head = value;
                Pin(row);
            }
        }

        public VisualElement PinnedRow => _pinned;

        public void Pin(VisualElement row)
        {
            var was = _pinned;
            _pinned = row;
            Root.EnableInClassList(PinnedClass, row != null && _head != null);
            if (_head != null)
            {
                Pinned.Hold(null);
                Pinned.PinnedIn = false;
                Pinned.style.display = DisplayStyle.None;
                _head.Filters(row);
                return;
            }
            Pinned.Hold(row);
            if (row == null)
            {
                Pinned.PinnedIn = false;
                Pinned.style.display = DisplayStyle.None;
                return;
            }
            Pinned.style.display = DisplayStyle.Flex;
            if (was == null) Pinned.schedule.Execute(() => Pinned.PinnedIn = _pinned != null);
        }

        public float PinnedRoom
        {
            get
            {
                if (_pinned == null) return 0f;
                if (_head != null) return float.IsNaN(_head.FiltersFoot) || float.IsNaN(Root.worldBound.yMin) ? float.NaN : Mathf.Max(0f, _head.FiltersFoot - Root.worldBound.yMin);
                return Pinned.layout.height > 0f ? Pinned.layout.height : float.NaN;
            }
        }

        public void Open(string address, string kind, VisualElement origin = null, string baseAddress = "") => Path.Enter(address, kind, origin, baseAddress);

        public void Close() => Path.Close();
    }
}
