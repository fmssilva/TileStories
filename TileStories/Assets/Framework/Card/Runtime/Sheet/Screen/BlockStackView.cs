using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    // The open card's blocks: the header slot, then the scrolling stack.
    public sealed class BlockStackView
    {
        public VisualElement HeaderSlot { get; }
        public ScrollView Scroll { get; }
        public VisualElement Footer { get; }
        public BlockViewPool Views { get; }

        private readonly BlockRegistry _registry;
        private readonly VisualElement _sheetRoot;
        public const string BarsOnHeroClass = "poi-card--bars-on-hero";

        public float TopInset { get; private set; }
        public float LandingInset { get; private set; }

        public void SetInsets(float top, float landing)
        {
            TopInset = Mathf.Max(0f, float.IsNaN(top) ? 0f : top);
            LandingInset = Mathf.Max(TopInset, float.IsNaN(landing) ? 0f : landing);
            Scroll.contentContainer.style.paddingTop = TopInset;
            if (HeaderView != null)
            {
                HeaderView.FadeTop = LandingInset;
                HeaderView.OnStackScrolled(Scroll.scrollOffset.y);
            }
        }
        public SectionSheets Sheets { get; }
        public TsLight Light { get; }
        public RimLightView RimLight { get; }
        private sealed class Slot
        {
            public VisualElement Root;
            public TsText Heading;
            public CompactRowView Row;
            public string Key;
        }

        private sealed class Bound
        {
            public string Kind;
            public string Key;
            public Slot Slot;
            public IBlockView View;
            public ScopedMediaSource Media;
            public BlockStackBuilder.Entry Entry;
            public bool Compact;
            public bool InScroll;
            public bool Waits;
            public bool Parked;
        }

        private readonly Stack<Slot> _slots = new();
        private readonly Stack<Slot> _compactSlots = new();
        private readonly List<Bound> _bound = new();
        private readonly List<(string Kind, IBlockView View, ScopedMediaSource Media)> _heroViews = new();
        private readonly HashSet<string> _revealedHere = new();
        private readonly List<string> _open = new();
        private string _expandedPoi;
        private string _poiId;
        private CardLocalState _state;
        private BlockBindContext _context;

        public bool ContentSeen { get; private set; }

        internal System.Func<IEnumerable<ContentSeenRule.Section>> Reading { get; set; }

        public System.Func<string, bool> IsRevealed { get; private set; } = _ => false;

        public event System.Action Revealed;

        public event System.Action<string> ExpandedChanged;

        public int CreatedViewCount => Views.CreatedCount;

        public const string CompactSlotClass = "card-block-slot--compact";
        public const string OwnTitleClass = "card-block-heading--own-title";
        public const string OpenSlotClass = "card-block-slot--open";
        public const string OpenStackClass = "poi-card__stack--open";

        public bool BarShowsTitle { get; private set; }
        public event System.Action BarTitleChanged;

        public IReadOnlyList<IBlockView> HeroActionViews
        {
            get
            {
                var views = new List<IBlockView>(_heroViews.Count);
                foreach (var h in _heroViews) views.Add(h.View);
                return views;
            }
        }

        public IReadOnlyList<IBlockView> BoundViews
        {
            get
            {
                var views = new List<IBlockView>(_bound.Count);
                foreach (var b in _bound)
                    if (b.View != null) views.Add(b.View);
                return views;
            }
        }

        public IReadOnlyList<string> BoundKinds
        {
            get
            {
                var kinds = new List<string>(_bound.Count);
                foreach (var b in _bound) kinds.Add(b.Kind);
                return kinds;
            }
        }

        public int HeldMedia
        {
            get
            {
                int held = 0;
                foreach (var b in _bound) held += b.Media?.HeldCount ?? 0;
                foreach (var h in _heroViews) held += h.Media?.HeldCount ?? 0;
                return held;
            }
        }

        public TsText HeadingOf(IBlockView view) => BoundOf(view)?.Slot.Heading;

        public string HeadingOfBlock(string blockKey) => BoundOf(blockKey)?.Slot.Heading.Words ?? "";

        public bool TryGetEntryOfBlock(string blockKey, out BlockStackBuilder.Entry entry)
        {
            var b = BoundOf(blockKey);
            entry = b?.Entry ?? default;
            return b != null;
        }

        public CompactRowRule.Row RowOfBlock(string blockKey, WordAt at, System.Func<string, string> words) =>
            CompactRowRule.Of(TryGetEntryOfBlock(blockKey, out var entry) ? entry : default, _registry, at, words);

        public VisualElement SlotOf(IBlockView view) => BoundOf(view)?.Slot.Root;

        public VisualElement SlotOfBlock(string blockKey) => BoundOf(blockKey)?.Slot.Root;

        public bool IsInScroll(VisualElement element)
        {
            for (var e = element?.parent; e != null; e = e.parent)
                if (e == Scroll.contentContainer) return true;
            return false;
        }

        public float TopInScroll(VisualElement element)
        {
            float top = 0f;
            for (var e = element; e != null; e = e.parent)
            {
                if (e == Scroll.contentContainer) return top;
                top += e.layout.y;
            }
            return float.NaN;
        }

        public bool LaidOut
        {
            get
            {
                if (_context?.Host != null && !SheetStopRule.RevealsBlocks(_context.Host.Stop)) return false;
                var hero = HeaderView;
                if (hero == null || !hero.HasHero || !hero.HasPicture) return true;
                return !float.IsNaN(hero.HeroHeight) && hero.HeroPart.layout.height >= hero.HeroHeight - 1f;
            }
        }

        public System.Func<float> FootInset { get; set; } = () => 0f;

        public float LandingTop(VisualElement slot) => TopInScroll(LandingElement(slot)) - LandingInset;

        public VisualElement LandingElement(VisualElement slot)
        {
            var sheet = Sheets.SheetOf(slot);
            return sheet != null && Sheets.IsFirstShown(slot) ? sheet.Root : slot;
        }

        public float LandingTopOf(string blockKey)
        {
            var slot = SlotOfBlock(blockKey);
            return slot != null && IsInScroll(slot) ? LandingTop(slot) : float.NaN;
        }

        public bool TryGetReadablePart(string blockKey, out bool shown, out float top, out float bottom)
        {
            var b = BoundOf(blockKey);
            shown = false;
            top = bottom = float.NaN;
            if (b == null) return false;
            float slotTop = IsInScroll(b.Slot.Root) ? TopInScroll(b.Slot.Root) : b.Slot.Root.layout.y;
            float slotBottom = slotTop + b.Slot.Root.layout.height;
            if (!b.Compact) { shown = true; top = slotTop; bottom = slotBottom; return true; }
            if (b.View == null) { top = slotTop; bottom = slotBottom; return true; }
            var view = b.View.Root.layout;
            shown = true;
            top = slotTop + view.y;
            bottom = slotTop + view.yMax;
            return true;
        }

        public IBlockView ViewOfBlock(string blockKey) => BoundOf(blockKey)?.View;

        public int HeldMediaOf(string blockKey) => BoundOf(blockKey)?.Media?.HeldCount ?? 0;

        public CompactRowView CompactRowOf(string blockKey)
        {
            var b = BoundOf(blockKey);
            return b != null && b.Compact ? b.Slot.Row : null;
        }

        public bool IsExpanded(string blockKey) => BoundOf(blockKey) is { Compact: true, View: not null };

        public IReadOnlyList<string> OpenRows => _open;

        public bool IsParked(string blockKey) => BoundOf(blockKey)?.Parked ?? false;

        public HeaderBlockView HeaderView => _bound.Count > 0 ? _bound[0].View as HeaderBlockView : null;

        public VisualElement PeekPart
        {
            get
            {
                if (_bound.Count == 0 || _bound[0].Kind != BuiltInBlocks.HeaderKind) return HeaderSlot;
                return _bound[0].View is HeaderBlockView header ? header.PeekPart : _bound[0].View.Root;
            }
        }

        public BlockStackView(VisualElement headerParent, VisualElement scrollParent, BlockRegistry registry)
        {
            _registry = registry;
            _sheetRoot = headerParent;
            Views = new BlockViewPool(registry);
            HeaderSlot = new VisualElement { name = "poi-card-header" };
            HeaderSlot.AddToClassList("poi-card__header");
            headerParent.Add(HeaderSlot);
            Scroll = new ScrollView(ScrollViewMode.Vertical)
            {
                name = "poi-card-stack",
                verticalScrollerVisibility = ScrollerVisibility.Hidden,
                horizontalScrollerVisibility = ScrollerVisibility.Hidden,
            };
            Scroll.AddToClassList("poi-card__stack");
            scrollParent.Add(Scroll);
            Light = TsLight.Of(Scroll);
            Sheets = new SectionSheets(Scroll.contentContainer, registry, Light);
            RimLight = new RimLightView(this, Light);
            Footer = new VisualElement { name = "poi-card-footer" };
            Footer.AddToClassList("poi-card__footer");
            scrollParent.Add(Footer);
            Scroll.verticalScroller.valueChanged += _ =>
            {
                if (HeaderView != null) HeaderView.FadeTop = LandingInset;
                HeaderView?.OnStackScrolled(Scroll.scrollOffset.y);
                UpdateBarTitle();
                UpdateContentSeen();
            };
            Scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                if (BarTitleMoved()) UpdateBarTitle();
                UpdateContentSeen();
            });
            Scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(_ => UpdateContentSeen());
        }

        private void UpdateContentSeen()
        {
            if (ContentSeen) return;
            float range = Scroll.contentContainer.layout.height - Scroll.contentViewport.layout.height;
            if (_context?.Host != null && !SheetStopRule.RevealsBlocks(_context.Host.Stop)) return;
            bool atItsEnd = ContentSeenRule.HasSeenAll(Scroll.scrollOffset.y, range, Scroll.contentViewport.layout.height);
            if (!ContentSeenRule.HasReadCard(atItsEnd, Reading?.Invoke())) return;
            ContentSeen = true;
            bool revealed = false;
            foreach (var b in _bound)
            {
                if (!b.Waits) continue;
                b.Waits = false;
                ApplyDisplay(b);
                _revealedHere.Add(b.Key);
                _state?.MarkSeen(_poiId, b.Key);
                revealed = true;
            }
            if (!revealed) return;
            Sheets.Refresh();
            Revealed?.Invoke();
        }

        internal void ReadAgain() => UpdateContentSeen();

        private bool BarTitleMoved()
        {
            var header = HeaderView;
            var stop = _context?.Host?.Stop ?? SheetStopRule.Stop.Peek;
            return header != null && HeroRule.BarShowsTitle(stop, Scroll.scrollOffset.y + TopInset, header.HeroTitleBottom()) != BarShowsTitle;
        }

        public void UpdateBarTitle()
        {
            var header = HeaderView;
            var stop = _context?.Host?.Stop ?? SheetStopRule.Stop.Peek;
            BarShowsTitle = header == null || HeroRule.BarShowsTitle(stop, Scroll.scrollOffset.y + TopInset, header.HeroTitleBottom());
            header?.SetBarTitleShown(BarShowsTitle);
            _sheetRoot.EnableInClassList(BarsOnHeroClass, header != null && header.HasPicture && !BarShowsTitle && stop != SheetStopRule.Stop.Full);
            BarTitleChanged?.Invoke();
        }

        public void Bind(IReadOnlyList<BlockStackBuilder.Entry> entries, BlockBindContext context, System.Func<string, bool> parked = null)
        {
            string poiId = context.Poi?.id;
            var reopen = poiId != null && poiId == _expandedPoi ? new List<string>(_open) : null;
            UnbindAll();
            _context = context;
            _expandedPoi = poiId;
            _poiId = poiId;
            _state = context.State;
            ContentSeen = false;
            var state = context.State;
            IsRevealed = key => _revealedHere.Contains(key) || (state?.Seen(poiId, key) ?? false);
            var navigation = context.Settings?.navigation;
            bool open = SectionStyleRule.IsOpen(context.Settings?.container);
            Scroll.EnableInClassList(OpenStackClass, open);
            var scrollSlots = new List<VisualElement>();
            var scrollEntries = new List<BlockStackBuilder.Entry>();
            bool sticky = NavBarRule.StickyActionShown(navigation);
            foreach (var entry in entries)
            {
                if (!sticky && entry.Definition.IsFooter(entry.Variant)) continue;
                bool header = _bound.Count == 0 && entry.Definition.Key == BuiltInBlocks.HeaderKind;
                bool inScroll = !header && !entry.Definition.IsFooter(entry.Variant);
                bool compact = inScroll && CardLayoutRule.ShowsCompact(navigation, entry, _registry);
                bool parks = inScroll && (parked?.Invoke(entry.Instance.key) ?? false);
                var b = compact ? BindCompact(entry, context) : parks ? BindParked(entry) : BindView(entry, context);
                if (b == null) continue;
                b.InScroll = inScroll;
                b.Parked = parks;
                b.Waits = NavOntologyRule.WaitsToBeRevealed(entry, IsRevealed);
                ApplyDisplay(b);
                b.Slot.Heading.Words = HeadingWords(entry, context);
                b.Slot.Heading.style.color = StyleKeyword.Null;
                b.Slot.Heading.EnableInClassList("card-block-heading--empty", b.Slot.Heading.Words.Length == 0);
                b.Slot.Heading.EnableInClassList(OwnTitleClass, BlockSurfaces.Composes(entry.Definition));
                var parent = header ? HeaderSlot
                    : entry.Definition.IsFooter(entry.Variant) ? Footer : Scroll.contentContainer;
                BlockFrame.Apply(b.Slot.Root, inScroll && !open, entry.Instance?.emphasis);
                b.Slot.Root.EnableInClassList(OpenSlotClass, inScroll && open);
                if (inScroll)
                {
                    scrollSlots.Add(b.Slot.Root);
                    scrollEntries.Add(entry);
                }
                else parent.Add(b.Slot.Root);
                if (header && b.View is HeaderBlockView h && h.HasHero) Scroll.contentContainer.Insert(0, h.HeroPart);
                _bound.Add(b);
            }
            Sheets.Build(scrollSlots, scrollEntries, context);
            BindHeroActions(entries, context);
            if (reopen != null)
                foreach (string key in reopen) Expand(key);
            Scroll.scrollOffset = UnityEngine.Vector2.zero;
            HeaderView?.OnStackScrolled(0f);
            UpdateBarTitle();
            RimLight.Update();
        }

        private void BindHeroActions(IReadOnlyList<BlockStackBuilder.Entry> entries, BlockBindContext context)
        {
            var header = HeaderView;
            if (header == null) return;
            int primary = NavBarRule.StickyActionShown(context.Settings?.navigation) ? HeroActionsRule.Primary(entries) : -1;
            if (primary >= 0) BindHeroView(header, entries[primary], entries[primary].Variant, HeroPrimaryClass, context);
            header.Actions.style.display = _heroViews.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public const string HeroPrimaryClass = "card-hero__primary";

        private void BindHeroView(HeaderBlockView header, BlockStackBuilder.Entry entry, string variant, string role, BlockBindContext context)
        {
            var view = Views.Take(entry.Definition.Key);
            if (view == null) return;
            var media = new ScopedMediaSource(context.Media);
            view.Bind(entry.Instance, context.ForBlock(media, variant));
            view.Root.AddToClassList(role);
            header.Actions.Add(view.Root);
            _heroViews.Add((entry.Definition.Key, view, media));
        }

        private static void ApplyDisplay(Bound b) =>
            b.Slot.Root.style.display = b.Waits || b.Parked ? DisplayStyle.None : DisplayStyle.Flex;

        private static string HeadingWords(BlockStackBuilder.Entry entry, BlockBindContext context)
        {
            string heading = new BlockFieldReader(entry.Instance, context.At).Text(BlockKindDefinition.HeadingField);
            if (heading.Length > 0 || entry.Definition.OwnLabel || entry.Definition.Key == BuiltInBlocks.GalleryKind && GalleryBlockView.IsMediaLook(entry.Variant) || context.Strings == null) return heading;
            string key = entry.Definition.DefaultHeadingKey ?? entry.Definition.LabelKey;
            return key != null ? context.Strings.Get(key) : "";
        }

        private Bound BindView(BlockStackBuilder.Entry entry, BlockBindContext context)
        {
            var b = BindParked(entry);
            if (AttachView(b, context)) return b;
            b.Slot.Key = null;
            _slots.Push(b.Slot);
            return null;
        }

        private Bound BindParked(BlockStackBuilder.Entry entry)
        {
            var slot = TakeSlot(compact: false);
            slot.Key = entry.Instance.key;
            return new Bound { Kind = entry.Definition.Key, Key = entry.Instance.key, Slot = slot, Entry = entry };
        }

        private bool AttachView(Bound b, BlockBindContext context)
        {
            var view = Views.Take(b.Kind);
            if (view == null) return false;
            b.Media = new ScopedMediaSource(context.Media);
            view.Bind(b.Entry.Instance, context.ForBlock(b.Media, b.Entry.Variant));
            b.Slot.Root.Add(view.Root);
            b.View = view;
            return true;
        }

        private Bound BindCompact(BlockStackBuilder.Entry entry, BlockBindContext context)
        {
            var slot = TakeSlot(compact: true);
            slot.Key = entry.Instance.key;
            slot.Row.SetExpanded(false);
            System.Func<string, string> words = context.Strings != null ? context.Strings.Get : null;
            slot.Row.Show(CompactRowRule.Of(entry, _registry, context.At, words), context.Strings,
                offersFullView: !entry.Definition.OffersOwnFullView);
            return new Bound { Kind = entry.Definition.Key, Key = entry.Instance.key, Slot = slot, Entry = entry, Compact = true };
        }

        public bool Expand(string blockKey)
        {
            var b = BoundOf(blockKey);
            if (b == null || !b.Compact || b.View != null || b.Parked || _context == null) return false;
            var view = Views.Take(b.Kind);
            if (view == null) return false;
            b.Media = new ScopedMediaSource(_context.Media);
            view.Bind(b.Entry.Instance, _context.ForBlock(b.Media, b.Entry.Variant));
            b.View = view;
            b.Slot.Root.Add(view.Root);
            b.Slot.Row.SetExpanded(true);
            _open.Add(blockKey);
            ExpandedChanged?.Invoke(blockKey);
            return true;
        }

        public bool Collapse(string blockKey) => CollapseRow(blockKey, OffsetAfter.OwnRow, null);

        public bool CollapseFor(string blockKey, string openedKey) => CollapseRow(blockKey, OffsetAfter.KeepOpened, openedKey);

        private enum OffsetAfter { OwnRow, KeepOpened, Unchanged }

        private bool CollapseRow(string blockKey, OffsetAfter offsetAfter, string openedKey)
        {
            var b = BoundOf(blockKey);
            if (b == null || !b.Compact || b.View == null) return false;
            float rowTop = TopInScroll(b.Slot.Root);
            float removed = b.View.Root.layout.height;
            (b.View as ICollapsibleBlockView)?.Collapsing();
            ReleaseView(b);
            b.Slot.Row.SetExpanded(false);
            _open.Remove(blockKey);
            float now = Scroll.scrollOffset.y;
            float offset = offsetAfter switch
            {
                OffsetAfter.OwnRow => AccordionRule.OffsetAfterCollapse(now, rowTop),
                OffsetAfter.KeepOpened => AccordionRule.OffsetAfterClosingFor(now, rowTop, removed, BoundOf(openedKey) is { } opened ? TopInScroll(opened.Slot.Root) : float.NaN),
                _ => now,
            };
            if (!offset.Equals(now)) Scroll.scrollOffset = new UnityEngine.Vector2(Scroll.scrollOffset.x, offset);
            ExpandedChanged?.Invoke(blockKey);
            return true;
        }

        public void SetParked(System.Func<string, bool> parked)
        {
            if (_context == null) return;
            foreach (var b in _bound)
            {
                if (!b.InScroll) continue;
                bool parks = parked?.Invoke(b.Key) ?? false;
                if (parks == b.Parked) continue;
                if (parks)
                {
                    if (b.Compact) CollapseRow(b.Key, OffsetAfter.Unchanged, null);
                    else if (b.View != null)
                    {
                        (b.View as ICollapsibleBlockView)?.Collapsing();
                        ReleaseView(b);
                    }
                }
                b.Parked = parks;
                if (!parks && !b.Compact) AttachView(b, _context);
                ApplyDisplay(b);
            }
            Sheets.Refresh();
        }

        public void UnbindAll()
        {
            foreach (var h in _heroViews)
            {
                h.View.Unbind();
                h.Media?.ReleaseAll();
                h.View.Root.RemoveFromClassList(HeroPrimaryClass);
                h.View.Root.RemoveFromHierarchy();
                Views.Return(h.Kind, h.View);
            }
            _heroViews.Clear();
            RimLight.Clear();
            foreach (var b in _bound)
            {
                if (b.View is HeaderBlockView h) h.HeroPart.RemoveFromHierarchy();
                ReleaseView(b);
                b.Slot.Root.RemoveFromHierarchy();
                b.Slot.Key = null;
                (b.Compact ? _compactSlots : _slots).Push(b.Slot);
            }
            _bound.Clear();
            Sheets.Release();
            _revealedHere.Clear();
            _open.Clear();
            _context = null;
        }

        private void ReleaseView(Bound b)
        {
            if (b.View == null) return;
            b.View.Unbind();
            b.Media?.ReleaseAll();
            b.View.Root.RemoveFromHierarchy();
            Views.Return(b.Kind, b.View);
            b.View = null;
            b.Media = null;
        }

        private Bound BoundOf(string blockKey)
        {
            foreach (var b in _bound)
                if (b.Key == blockKey) return b;
            return null;
        }

        private Bound BoundOf(IBlockView view)
        {
            if (view == null) return null;
            foreach (var b in _bound)
                if (b.View == view) return b;
            return null;
        }

        private Slot TakeSlot(bool compact)
        {
            var pool = compact ? _compactSlots : _slots;
            if (pool.Count > 0) return pool.Pop();
            var slot = new Slot { Root = new VisualElement(), Heading = new TsText("", "eyebrow") { Caps = true } };
            slot.Root.AddToClassList("card-block-slot");
            slot.Heading.AddToClassList("card-block-heading");
            BlockFrame.Build(slot.Root);
            slot.Root.Add(slot.Heading);
            if (compact)
            {
                slot.Root.AddToClassList(CompactSlotClass);
                slot.Row = new CompactRowView();
                slot.Root.Add(slot.Row.Root);
                slot.Row.Toggled += () =>
                {
                    if (slot.Key == null) return;
                    if (!Collapse(slot.Key)) Expand(slot.Key);
                };
                slot.Row.FullViewRequested += () =>
                {
                    if (slot.Key != null) _context?.Host?.OpenFullView(slot.Key);
                };
            }
            return slot;
        }
    }
}
