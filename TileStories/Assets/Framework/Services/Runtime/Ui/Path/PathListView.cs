// «Path history»: the path's pages in a glass panel under a page head.
// Current page (Chosen, not a target), previous pages newest first (a row returns to its page), Cancel at the foot;
// a router overlay (PathList.Overlay): Back, Cancel and the veil close it (MD-540/541, NB-70, U-NAV-LIST).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class PathListView : VisualElement
    {
        public const string Block = "ts-path-list";
        public static float BottomRoom => KitTheme.Number("--ts-path-bottom-room");

        public TsVeil Veil { get; }
        public VisualElement Panel { get; }
        public TsText Title { get; }
        public TsText Current { get; }
        public TsListRow Here { get; }
        public TsText Section { get; }
        public TsScroll Scroll { get; }
        public TsList Rows { get; }
        public TsButton Cancel { get; }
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
            TsSurface.Wear(Panel, "glass");
            TsSurface.OpenTop(Panel, true);
            Title = new TsText("", "heading") { name = "title" };
            Title.AddToClassList(Block + "__title");
            Current = new TsText("", "eyebrow") { name = "current" };
            Current.AddToClassList(Block + "__section");
            Here = new TsListRow("") { name = "here", Chosen = true, ChosenPlain = true, IconWell = true };
            Here.AddToClassList(Block + "__here");
            Here.focusable = false;
            Here.pickingMode = PickingMode.Ignore;
            Section = new TsText("", "eyebrow") { name = "previous" };
            Section.AddToClassList(Block + "__section");
            Scroll = new TsScroll { name = "rows-scroll" };
            Scroll.AddToClassList(Block + "__scroll");
            Rows = new TsList { name = "rows" };
            Rows.AddToClassList(Block + "__rows");
            TsSurface.Wear(Rows, "card", "m", false);
            Scroll.Add(Rows);
            Scroll.MaskFade(Rows, TsScroll.Mask.Edges);
            var foot = new VisualElement { name = "foot" };
            foot.AddToClassList(Block + "__foot");
            Cancel = new TsButton("", "tonal", "m", Close) { name = "cancel" };
            foot.Add(Cancel);
            foreach (var e in new VisualElement[] { Title, Current, Here, Section, Scroll, foot }) Panel.Add(e);
            Add(Veil);
            Add(Panel);
            style.display = DisplayStyle.None;
        }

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

        private static VisualElement ThemedRoot(VisualElement head)
        {
            for (var e = head; e != null; e = e.parent)
                if (e.ClassListContains(ThemeController.AppClass)) return e;
            return head.panel.visualTree;
        }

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
            catch (ArgumentException) { }
            _router.PathChanged += OnPathChanged;
            Fill(rows);
            _head = head;
            Place(head, ground);
            _follow ??= schedule.Execute(Follow).Every(16);
            _follow.Resume();
            style.display = DisplayStyle.Flex;
            UiEffects.Play(Panel, EffectRoles.EnterPanel);
        }

        public void Close() => Hide(true);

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

        private void OnPathChanged()
        {
            if (_router != null && !_router.IsOpen(PathList.Overlay)) Hide(false);
        }

        private void Fill(IReadOnlyList<PathRow> rows)
        {
            Title.Words = AppWords.Get("path_list_title");
            Current.Words = AppWords.Get("path_current");
            Section.Words = AppWords.Get("path_previous");
            Cancel.Words = AppWords.Get("path_cancel");
            var here = rows[0];
            Here.Words = here.Name;
            Here.Line = LineOf(here);
            Dress(Here, here);
            foreach (var old in _rows) old.RemoveFromHierarchy();
            _rows.Clear();
            _addresses.Clear();
            for (int i = 1; i < rows.Count; i++)
            {
                var r = rows[i];
                int index = _rows.Count;
                var row = new TsListRow(r.Name, LineOf(r)) { name = "page-" + index, IconWell = true };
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
            TsScroll.Drag(Scroll, Scroll.scrollOffset.y);
        }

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

        private void Dress(TsListRow row, PathRow page)
        {
            Texture2D picture = null;
            if (_pictures != null && !string.IsNullOrEmpty(page.Picture))
            {
                picture = _pictures.Load<Texture2D>(page.Picture);
                if (picture != null) _loaded.Add(page.Picture);
            }
            row.Picture = picture;
            row.Icon = picture == null ? (string.IsNullOrEmpty(page.Icon) ? DefaultIcon : page.Icon) : "";
        }

        public const string DefaultIcon = "list";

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
