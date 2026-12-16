using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // «Your path history» (MD-540/541, NB-70): the head that opened it stays where it is and turns Opaque; the panel grows down from its
    // foot as one surface with it: the title with the count, «You are here: <title>» (the row Chosen, not a target), «Previous pages»,
    // the earlier pages newest first (picture, the name in 2 lines, the kind · where it started · «Azu showed you»), Cancel fixed at the
    // foot; a veil over the rest (a tap = Cancel); with many pages only the rows scroll; the panel stops BottomRoom above the screen's foot.
    // A router overlay (PathList.Overlay, NB-62): Back closes it first; a row returns to its page (ReturnTo). The CardMenuOverlay pattern
    // (veil + panel) on the kit's parts (TsText, TsListRow, TsList, TsButton): no component of its own. One per panel, found by its name
    // (no static instance); every page head opens it the same way (Open).
    public sealed class PathListView : VisualElement
    {
        public const string Block = "ts-path-list";
        // MD-540: the panel stops this far above the screen's foot, so the veil shows under it
        public static float BottomRoom => KitTheme.Number("--ts-path-bottom-room");
        public const string OpenGroundClass = "ts-path-open";

        public TsVeil Veil { get; }
        public VisualElement Panel { get; }
        public TsText Title { get; }
        public TsListRow Here { get; }
        public TsText Section { get; }
        public ScrollView Scroll { get; }
        public TsList Rows { get; }
        public TsButton Cancel { get; }
        // The earlier pages' rows, newest first, and the address each returns to
        public IReadOnlyList<TsListRow> PageRows => _rows;
        public IReadOnlyList<string> PageAddresses => _addresses;
        public bool IsOpen => style.display == DisplayStyle.Flex;

        private readonly List<TsListRow> _rows = new List<TsListRow>();
        private readonly List<string> _addresses = new List<string>();
        private readonly List<string> _loaded = new List<string>();
        private IScreenRouter _router;
        private IMediaSource _pictures;
        private VisualElement _ground, _head;
        private IVisualElementScheduledItem _follow;

        private PathListView()
        {
            name = Block;
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Veil = new TsVeil { name = Block + "-veil" };
            Veil.AddToClassList(Block + "__veil");
            Veil.AddManipulator(new Clickable(Close));
            Panel = new VisualElement { name = Block + "-panel" };
            Panel.AddToClassList(Block + "__panel");
            TsSurface.Wear(Panel, "solid", "m", false);
            TsSurface.OpenTop(Panel, true);
            Title = new TsText("", "eyebrow") { name = "title" };
            Title.AddToClassList(Block + "__title");
            Here = new TsListRow("") { name = "here", Chosen = true, ChosenPlain = true };
            Here.AddToClassList(Block + "__here");
            Here.focusable = false;
            Here.pickingMode = PickingMode.Ignore;
            Section = new TsText("", "eyebrow") { name = "previous" };
            Section.AddToClassList(Block + "__section");
            Scroll = new ScrollView(ScrollViewMode.Vertical) { name = "rows-scroll" };
            Scroll.AddToClassList(Block + "__scroll");
            // - a finger scrolls the rows; no arrow buttons on a phone's list
            Scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            Rows = new TsList { name = "rows" };
            Rows.AddToClassList(Block + "__rows");
            TsSurface.Wear(Rows, "card", "m", false);
            Scroll.Add(Rows);
            var foot = new VisualElement { name = "foot" };
            foot.AddToClassList(Block + "__foot");
            Cancel = new TsButton("", "tonal", "m", Close) { name = "cancel" };
            foot.Add(Cancel);
            foreach (var e in new VisualElement[] { Title, Here, Section, Scroll, foot }) Panel.Add(e);
            Add(Veil);
            Add(Panel);
            style.display = DisplayStyle.None;
        }

        // Open the list under `head` (its foot is where the panel starts; `ground` = the head's surface that turns Opaque with it, its
        // width the panel's): the router's pages, pictures through `pictures` (given back on close; null: the kinds' icons). Null when
        // there is no page before this one (NB-70: ≥ 2 pages)
        public static PathListView Open(VisualElement head, VisualElement ground, IScreenRouter router, IMediaSource pictures)
        {
            if (head?.panel == null || router == null) return null;
            var rows = router.List();
            if (rows == null || rows.Count < 2) return null;
            var root = ThemedRoot(head);
            var view = head.panel.visualTree.Q<PathListView>(Block) ?? new PathListView();
            if (view.parent != root) root.Add(view);
            view.BringToFront();
            view.Show(head, ground ?? head, router, pictures, rows);
            return view;
        }

        // Where the list lives: the nearest root that wears the app's look (ts-app: its tokens resolve there), else the panel's root
        private static VisualElement ThemedRoot(VisualElement head)
        {
            for (var e = head; e != null; e = e.parent)
                if (e.ClassListContains("ts-app")) return e;
            return head.panel.visualTree;
        }

        // The open list on `element`'s panel (null: none open)
        public static PathListView OpenOn(VisualElement element)
        {
            var view = element?.panel?.visualTree.Q<PathListView>(Block);
            return view != null && view.IsOpen ? view : null;
        }

        private void Show(VisualElement head, VisualElement ground, IScreenRouter router, IMediaSource pictures, IReadOnlyList<PathRow> rows)
        {
            Hide(false);
            _router = router;
            _pictures = pictures;
            _ground = ground;
            try { _router.Open(PathList.Overlay); }
            catch (ArgumentException) { /* a router without the app's overlays (a harness): the list still opens, Back does not close it */ }
            _router.PathChanged += OnPathChanged;
            Fill(rows);
            _head = head;
            Place(head, ground);
            // - the head may still move (the card rising to Full to make room; a move of its sheet is no geometry change of its own): the
            //   panel follows its foot while open
            _follow ??= schedule.Execute(Follow).Every(16);
            _follow.Resume();
            _ground.AddToClassList(OpenGroundClass);
            style.display = DisplayStyle.Flex;
            UiEffects.Play(Panel, EffectRoles.EnterPanel);
        }

        // Cancel, a tap on the veil, a row: the list closes (the router's overlay with it)
        public void Close() => Hide(true);

        // A row: the list closes, the path returns to that page (its owner shows it as it was)
        public void Pick(int row)
        {
            if (row < 0 || row >= _addresses.Count) return;
            var router = _router;
            string address = _addresses[row];
            Close();
            router?.ReturnTo(address);
        }

        private void Hide(bool closeOverlay)
        {
            if (_router != null)
            {
                _router.PathChanged -= OnPathChanged;
                if (closeOverlay && _router.IsOpen(PathList.Overlay)) _router.Close(PathList.Overlay);
            }
            _router = null;
            _follow?.Pause();
            _head = null;
            _ground?.RemoveFromClassList(OpenGroundClass);
            _ground = null;
            if (_pictures != null) foreach (string p in _loaded) _pictures.Release(p);
            _loaded.Clear();
            _pictures = null;
            style.display = DisplayStyle.None;
        }

        private void Follow()
        {
            if (_head != null && _ground != null) Place(_head, _ground);
        }

        // Back closed the router's overlay (or the path moved under it): the list goes
        private void OnPathChanged()
        {
            if (_router != null && !_router.IsOpen(PathList.Overlay)) Hide(false);
        }

        private void Fill(IReadOnlyList<PathRow> rows)
        {
            int pages = rows.Count;
            Title.Words = string.Format(AppWords.Get("path_list_title"), pages);
            Section.Words = AppWords.Get("path_previous");
            Cancel.Words = AppWords.Get("path_cancel");
            var here = rows[0];
            Here.Words = string.Format(AppWords.Get("path_here"), here.Name);
            Here.Line = LineOf(here);
            Dress(Here, here);
            // - only the rows go: the list keeps its own frame child (Playful's hand card)
            foreach (var old in _rows) old.RemoveFromHierarchy();
            _rows.Clear();
            _addresses.Clear();
            for (int i = 1; i < rows.Count; i++)
            {
                var r = rows[i];
                int index = _rows.Count;
                var row = new TsListRow(r.Name, LineOf(r)) { name = "page-" + index };
                Dress(row, r);
                var chev = TsChevron.Glyph(TsChevron.Right);
                chev.pickingMode = PickingMode.Ignore;
                chev.AddToClassList(Block + "__chev");
                row.Trailing = chev;
                row.Tapped += () => Pick(index);
                Rows.Add(row);
                _rows.Add(row);
                _addresses.Add(r.Address);
            }
            Scroll.scrollOffset = Vector2.zero;
        }

        // A row's line (Q6): «Where you started» on the root, the page's kind, «Azu showed you» on the guide's landing
        public static string LineOf(PathRow row)
        {
            var parts = new List<string>();
            if (row.Start) parts.Add(AppWords.Get("path_started"));
            string kind = Kind(row.Kind);
            if (kind != "") parts.Add(kind);
            if (row.Jump == PathJump.Guide) parts.Add(AppWords.Get("path_guide"));
            return string.Join(" · ", parts);
        }

        private static string Kind(string kind)
        {
            if (string.IsNullOrEmpty(kind)) return "";
            string key = "path_kind_" + kind, word = AppWords.Get(key);
            return word == key ? "" : word;
        }

        // The row's picture, else its kind's icon
        private void Dress(TsListRow row, PathRow page)
        {
            Texture2D picture = null;
            if (_pictures != null && !string.IsNullOrEmpty(page.Picture))
            {
                picture = _pictures.Load<Texture2D>(page.Picture);
                if (picture != null) _loaded.Add(page.Picture);
            }
            row.Picture = picture;
            row.Icon = picture == null ? IconOf(page.Kind) : "";
        }

        private static string IconOf(string kind) => kind switch
        {
            "card" => "pin",
            "gallery" => "gallery",
            "item" or "viewer" => "image",
            "story" => "tour",
            "game" => "star",
            _ => "list",
        };

        // Under the head: the panel at the ground's width from the head's foot to BottomRoom above the screen's foot; the veil below
        private void Place(VisualElement head, VisualElement ground)
        {
            var root = parent;
            Vector2 foot = root.WorldToLocal(new Vector2(head.worldBound.xMin, head.worldBound.yMax));
            Rect g = ground.worldBound;
            Vector2 gTop = root.WorldToLocal(g.position);
            float height = root.layout.height;
            float top = foot.y;
            Veil.style.top = top;
            Panel.style.top = top;
            Panel.style.left = gTop.x;
            Panel.style.width = g.width;
            Panel.style.maxHeight = Mathf.Max(0f, height - top - BottomRoom);
        }
    }
}
