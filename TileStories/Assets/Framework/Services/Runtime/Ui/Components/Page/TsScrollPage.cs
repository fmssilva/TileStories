// The scroll page: a page body that scrolls inside its host.
// Level 5 (U-KIT-SCAN C5): its one glass ground when nothing glass is under it, eyebrow, scroller, the veil an Over panel closes on, the pinned top bar (into the host's Head as its filter row, else its own), a pinch's dots, its PathPage (‹ closes an open Panel first); Over: a full page over a layer on a kit PageView (its head is the Head, its path the page's, Body what a page draws), Turns: a sideways swipe turns to a neighbour page.
// PagePlace.World (U-MD11): seated in a kit dock (TsSheet.Seat) over the wall, its slots printed past the scroller's edge by the world door (WorldStage.Print), a printed piece's tap is PrintTapped.
using System;
using System.Collections.Generic;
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
        public PageView View { get; }
        public VisualElement Body { get; }

        public TsScrollPage(string name, string overline, int dots, string owner = null) : this(name, overline, dots, owner, null) { }

        public static TsScrollPage Over(VisualElement layer, string name, string overline = "", int dots = 0, string owner = null) =>
            new(name, overline, dots, owner, new PageView(layer, name + "-screen", name + "-page", owner: owner ?? name));

        private TsScrollPage(string name, string overline, int dots, string owner, PageView view)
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
            if (view == null)
            {
                Path = new PathPage(owner ?? name, Root);
                Path.Hide = Path.Leave;
                Root.RegisterCallback<GeometryChangedEvent>(_ => Ground());
            }
            else
            {
                View = view;
                Path = view.Path;
                view.Root.ScreenForm = TsScreen.PaperForm;
                view.Page.AddToClassList(Block + "__over");
                view.Page.Add(Root);
                Body = new VisualElement { name = "body" };
                Body.AddToClassList(Block + "__body");
                Scroll.Add(Body);
                view.Content = Body;
                Head = view.Bar;
                Root.RegisterCallback<GeometryChangedEvent>(Room);
            }
            Path.Add(new ScrollPart(Scroll));
            Path.BackInside = ClosePanel;
        }

        // The page's one glass ground when nothing glass lies under it (a dock, a panel, a page's ground carries it there): its words never sit
        // on the bare wall, and never on a second glass (U-KIT-LAYERS W4c, one glass seen).
        private void Ground() => TsSurface.GlassGround(Root, !TsVolume.InsideGlass(Root));

        private SwipeGrab _turn;

        public void Turns(Func<int, bool> can, Action<int> turn)
        {
            if (_turn != null || can == null || turn == null) return;
            _turn = Gesture.Swipe(Scroll.contentViewport, travel => (can(-1) || can(1)) && SwipeGrabRule.ClaimsPointer(travel), leavesToParts: true);
            _turn.Moved += travel => Scroll.style.translate = new Translate(SwipePageRule.DragOffset(travel.x, can(-1), can(1)), 0f);
            _turn.Released += travel =>
            {
                Scroll.style.translate = StyleKeyword.Null;
                int direction = SwipePageRule.Direction(travel, Scroll.contentViewport.layout.width);
                if (direction != 0 && can(direction)) turn(direction);
            };
            _turn.Cancelled += () => Scroll.style.translate = StyleKeyword.Null;
        }

        private TsSheet _sheet;
        private VisualElement _line, _panel;
        private Action _closePanel;
        private Func<float> _room;

        public VisualElement Line => _line;
        public VisualElement OpenPanel => _panel;

        public void SetLine(VisualElement row)
        {
            _line = row;
            _sheet?.SetLine(DockHead.FilterRow, row);
        }

        public void Panel(VisualElement panel, Action close = null, Func<float> room = null)
        {
            _panel = panel;
            _closePanel = panel == null ? null : close;
            _room = room;
            _sheet?.Panel(panel, room);
        }

        private bool ClosePanel()
        {
            if (_panel == null || _closePanel == null) return false;
            _closePanel();
            return true;
        }

        public void PlaceIn(PagePlace place, TsSheet sheet)
        {
            if (_sheet != sheet && _sheet != null)
            {
                _sheet.Panel(null);
                _sheet.SetLine(DockHead.FilterRow, null);
            }
            _sheet = sheet;
            _sheet?.Seat(Root, _line);
            _sheet?.Panel(_panel, _room);
            PlaceAt(place, sheet?.Surface);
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
                if (Body == null) return;
                was?.UnregisterCallback<GeometryChangedEvent>(Room);
                row?.RegisterCallback<GeometryChangedEvent>(Room);
                Room(null);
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

        private void Room(GeometryChangedEvent _)
        {
            float room = _pinned != null && _head != null ? PinnedRoom : 0f;
            if (float.IsNaN(room) || room <= 0f) Body.style.paddingTop = StyleKeyword.Null;
            else Body.style.paddingTop = room;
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

        public PagePlace Place { get; private set; } = PagePlace.Screen;
        public bool Printing => _print != null;
        public event Action<string> PrintTapped;

        private VisualElement _dock;
        private IWorldPrint _print;
        private IReadOnlyList<WorldSlot> _slots = Array.Empty<WorldSlot>();
        private string _printOwner = "", _printPlace = "";
        private ScrollView _along;

        private void PlaceAt(PagePlace place, VisualElement dock)
        {
            var to = place == PagePlace.World && dock != null && WorldStage.Current != null ? PagePlace.World : PagePlace.Screen;
            var into = to == PagePlace.World ? dock : null;
            if (to == Place && into == _dock && (to == PagePlace.Screen || _print != null)) return;
            (Place, _dock) = (to, into);
            Reprint();
        }

        public void Print(string owner, string placeId, IReadOnlyList<WorldSlot> slots, ScrollView along = null)
        {
            bool again = _print != null && (owner ?? "") == _printOwner && (placeId ?? "") == _printPlace && along == _along;
            (_printOwner, _printPlace, _along, _slots) = (owner ?? "", placeId ?? "", along, slots ?? Array.Empty<WorldSlot>());
            if (again) _print.Use(_slots);
            else Reprint();
        }

        private void Reprint()
        {
            StopPrint();
            if (Place != PagePlace.World || _slots.Count == 0 || WorldStage.Current == null) return;
            _print = WorldStage.Current.Print(new WorldPrintAsk
            {
                Owner = _printOwner, PlaceId = _printPlace, Across = Across, Lead = 1, Line = PrintLine, Dock = () => ScreenFrame.RectOf(_dock),
            });
            if (_print == null) return;
            _print.Tapped += OnPrintTapped;
            _print.Use(_slots);
        }

        private bool Across => _along != null && _along.mode == ScrollViewMode.Horizontal;

        private double? PrintLine()
        {
            var along = _along ?? Scroll;
            if (along.panel == null) return null;
            return ScreenFrame.RectOf(along.contentViewport) is ScreenRect r ? Across ? r.L : r.T : null;
        }

        private void OnPrintTapped(string itemId) => PrintTapped?.Invoke(itemId);

        public void StopPrint()
        {
            if (_print == null) return;
            _print.Tapped -= OnPrintTapped;
            _print.Dispose();
            _print = null;
        }

        public void Open(string address, string kind, VisualElement origin = null, string baseAddress = "") => Path.Enter(address, kind, origin, baseAddress);

        public void Open(IMediaSource hostMedia, string address, string kind, VisualElement origin = null, string baseAddress = "")
        {
            if (View == null) Open(address, kind, origin, baseAddress);
            else View.Open(hostMedia, address, kind, origin, "", baseAddress);
        }

        public void Close()
        {
            StopPrint();
            Path.Close();
        }
    }
}
