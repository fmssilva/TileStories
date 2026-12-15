using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.LookKit;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Media
{
    // Media's gallery page (MD-107: one page, two places; md-01 on the screen, U-MD4b part 1): the place's media as one grid under the
    // family's overline ("MEDIA", MD-567: no path line at the gallery level) and the top line (MD-168/184/480): the Segmented
    // Grid | Timeline in words (shown only when GalleryFilterRule.HasTimeline; Timeline = MediaTimelineView, U-MD5b; Coming soon with no lanes)
    // and the Field-button at the right, the size of its words (GalleryFilterRule.Summary: "All items (N)", a kind's word and count, the
    // period's words; chosen = !IsAll; open = the panel shows). The Field opens the one filter panel (GalleryFilterBar, MD-481): the
    // top line becomes its head, the App tab's solid panel round both (MD-686). A pick filters through MediaService.Filter (the list the item page keeps,
    // MD-111) and a period moves the wall's clock (TimeState.SetTime / SetZoom, TimeMover.Visitor, MD-51/75).
    // The grid (MD-131/282): MediaTileView tiles shaped by GalleryTileRule (the big tile first: the gallery's lead while the filter is
    // All in story order, MediaHighlightsRule.Lead, MD-681; md-01's tall video with two beside it, MD-678; audio one wide row), each
    // tile's height from its width; a tap opens the item with the filtered list (GalleryTile); the big tile's corner disc opens it in Full (Q8).
    // The World place (PlaceIn, md-02 / md-10 / md-28, U-MD4b part 2): the same page in a dock over the wall (TsSheet). The line rides the
    // dock's head row (DockHeadRule), its Field's words as on the screen (MD-699); no overline, no collapse (MD-677 is the screen's); the
    // grid scales with the dock (GridScaleRule on every HeightChanged; the pinch wins, MD-280), marks only, the big tile 2 x 2 at 3 columns,
    // a row cut by the dock's foot fading out (FadeEdgeRule, Mask); low or sideways = layout C (md-28): "12 media, dot 6 on the wall" and
    // one filter button (the dock rises with the panel open) over one row of tiles scrolling sideways (moving as the grid's, faded at its
    // ends); a slow release under the second break rests where that one row fits, no glass under it (the dock's magnet, MD-700); tiles of
    // records with a place on the wall carry the gold dot (MD-640).
    // Plain C#: AppShell mounts Root (MD-571: the card never builds it) and Disposes it; the page follows MediaService.Changed.
    public sealed class MediaGalleryPage : IDisposable
    {
        public const string Block = "md-gallery";

        public VisualElement Root { get; }
        public ScrollView Scroll { get; }
        public VisualElement Overline { get; }
        // The top line's place in the page and, while open, the one panel round the line and the filters (MD-481, MD-686: the App
        // tab's solid panel, its face, volume and shadow; the When block raised inside it is the Sub-row's well)
        public VisualElement Top { get; }
        public TsPanel Panel { get; }
        // The bar on scroll (MD-130/323/450, GalleryCollapseRule): Collapsed pins the top line flush at the page's top (it rises in over
        // --ts-duration-fade; Reduce Motion cuts), Over opens the panel there over the page with the veil; the top again = Open in flow
        public GalleryBar Bar { get; private set; } = GalleryBar.Open;
        public VisualElement Pinned { get; }
        public TsVeil Veil { get; }
        private float _lastY;
        // The pinch as columns (MD-133/323/338/451, GridDensityRule): two fingers on the grid; while they move the density dots show the
        // columns they would give (lit = the count), held DensityShownMs after the lift; the lift sets the columns (pinned for the session,
        // MediaState.ColumnsPinned) and the grid fades in at its new density over --ts-duration-fade
        public TwoFingerPinch Pinch { get; } = new TwoFingerPinch();
        // The tiles' previews (UseMotion; MediaTileMotion in gallery mode): a video loops, a 3D or 360 turns; Reduce Motion = still; off
        // screen = paused. Each video tile in view leases a muted preview owner from the pool (VideoPreviewPool, MD-698: at most 3 move);
        // with no pool the card's ONE video player plays the first video tile only (the others show their cover)
        public IReadOnlyList<MediaTileMotion> Motions => _motions;
        private readonly List<MediaTileMotion> _motions = new();
        private ICardPreview _preview;
        private ICardVideo _video;
        private VideoPreviewPool _previews;
        private bool _reduceMotion;
        private string _poiId = "";
        public VisualElement Density { get; }
        public const long DensityShownMs = 1000;
        private int _pinchFrom;
        private IVisualElementScheduledItem _densityOff;
        public VisualElement Line { get; }
        public TsSegmented Views { get; }
        public TsField Field { get; }
        public GalleryFilterBar Filters { get; }
        public VisualElement Grid { get; }
        public VisualElement Soon { get; }
        // The Timeline view (md-11): its lanes in the page's one scroll, its now line over it; the now lane's tiles are the grid's (3 a row)
        public MediaTimelineView Timeline { get; }
        public const int LaneColumns = 3;
        public IReadOnlyList<MediaTileView> Tiles => _tiles;
        public int Columns { get; private set; } = 2;
        public TsSheet Dock { get; private set; }
        public bool InDock => Dock != null;
        public GridLayout Layout { get; private set; } = GridLayout.Grid;
        public VisualElement StripHead { get; }
        public TsText StripLead { get; }
        public TsText StripRest { get; }
        public VisualElement StripDot { get; }
        public TsIconButton StripFilter { get; }
        public ScrollView Strip { get; }
        public bool FiltersOpen { get; private set; }
        public bool TimelineShown => Views.Chosen == 1;

        private readonly MediaService _media;
        private readonly IMediaSource _files;
        private readonly Func<TimeRule> _time;
        private readonly Func<TimeState> _clock;
        private readonly HashSet<MediaTileView> _laneTiles = new();
        private readonly List<MediaTileView> _tiles = new();
        private readonly List<MediaTileView> _pool = new();
        private readonly List<string> _loaded = new();
        private readonly TsText _soonTitle, _soonLine;

        public MediaGalleryPage(MediaService media, IMediaSource files, Func<TimeRule> time, Func<TimeState> clock, Func<TimeSweepRunner> sweeper = null)
        {
            _media = media;
            _files = files;
            _time = time;
            _clock = clock;
            Root = new VisualElement { name = Block };
            Root.AddToClassList(Block);
            Scroll = new ScrollView(ScrollViewMode.Vertical) { name = "scroll", verticalScrollerVisibility = ScrollerVisibility.Hidden,
                horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            Scroll.AddToClassList(Block + "__scroll");
            Root.Add(Scroll);

            Overline = new VisualElement { name = "overline", pickingMode = PickingMode.Ignore };
            Overline.AddToClassList(MediaTileView.Overline);
            var rule = new VisualElement { pickingMode = PickingMode.Ignore };
            rule.AddToClassList(MediaTileView.Overline + "__rule");
            Overline.Add(rule);
            var words = new TsText(AppWords.Get("family_media"), "eyebrow") { pickingMode = PickingMode.Ignore, Caps = true };
            words.AddToClassList(MediaTileView.Overline + "__words");
            Overline.Add(words);
            Overline.AddToClassList(Block + "__overline");
            Scroll.Add(Overline);

            Top = new VisualElement { name = "top" };
            Top.AddToClassList(Block + "__top");
            Line = new VisualElement { name = "line" };
            Line.AddToClassList(Block + "__line");
            Views = new TsSegmented(new[] { AppWords.Get("md_gal_grid"), AppWords.Get("md_gal_timeline") }, 0, "auto") { Size = "compact", name = "views" };
            Views.AddToClassList(Block + "__views");
            Views.Picked += _ => Refresh();
            Field = new TsField("button") { Size = "compact", name = "field" };
            Field.AddToClassList(Block + "__field");
            Field.Clicked += () =>
            {
                if (Bar == GalleryBar.Open) ShowFilters(!FiltersOpen);
                else Step(Bar == GalleryBar.Over ? GalleryBarEvent.VeilTap : GalleryBarEvent.FieldTap);
            };
            Line.Add(Views);
            Line.Add(Field);
            Top.Add(Line);
            Filters = new GalleryFilterBar();
            Filters.Root.style.display = DisplayStyle.None;
            Filters.Picked += Pick;
            Filters.Closed += () => { if (Bar == GalleryBar.Over) Step(GalleryBarEvent.VeilTap); else ShowFilters(false); };
            Top.Add(Filters.Root);
            Scroll.Add(Top);
            Panel = new TsPanel("solid") { name = "panel" };
            Panel.AddToClassList(Block + "__panel");

            Grid = new VisualElement { name = "grid" };
            Grid.AddToClassList(Block + "__grid");
            Scroll.Add(Grid);
            Soon = new VisualElement { name = "soon" };
            Soon.AddToClassList(Block + "__soon");
            var piece = new ComingSoonPiece();
            Soon.Add(piece.Root);
            _soonTitle = new TsText("", "title") { name = "soon-title" };
            _soonLine = new TsText("", "body") { name = "soon-line" };
            Soon.Add(_soonTitle);
            Soon.Add(_soonLine);
            Scroll.Add(Soon);
            Timeline = new MediaTimelineView(Scroll, Root, time, clock, sweeper, DrawLane);
            Scroll.Add(Timeline.Timeline);
            Strip = new ScrollView(ScrollViewMode.Horizontal) { name = "strip", verticalScrollerVisibility = ScrollerVisibility.Hidden,
                horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            Strip.AddToClassList(Block + "__strip");
            Strip.style.display = DisplayStyle.None;
            Strip.horizontalScroller.valueChanged += _ => FadeStrip();
            Strip.RegisterCallback<GeometryChangedEvent>(_ => FadeStrip());
            Scroll.Add(Strip);
            StripHead = new VisualElement { name = "strip-head" };
            StripHead.AddToClassList(Block + "__strip-head");
            StripLead = new TsText("", "label") { name = "strip-lead", pickingMode = PickingMode.Ignore };
            StripDot = new VisualElement { name = "strip-dot", pickingMode = PickingMode.Ignore };
            StripDot.AddToClassList(Block + "__strip-dot");
            StripRest = new TsText("", "label") { name = "strip-rest", pickingMode = PickingMode.Ignore };
            StripFilter = new TsIconButton("sliders", "glass", "m", OpenFromStrip) { name = "strip-filter" };
            StripFilter.AddToClassList(Block + "__strip-filter");
            foreach (var part in new VisualElement[] { StripLead, StripDot, StripRest, StripFilter }) StripHead.Add(part);

            Veil = new TsVeil { name = "veil" };
            Veil.AddToClassList(Block + "__veil");
            Veil.style.display = DisplayStyle.None;
            Veil.RegisterCallback<ClickEvent>(_ => Step(GalleryBarEvent.VeilTap));
            Root.Add(Veil);
            Pinned = new VisualElement { name = "pinned" };
            Pinned.AddToClassList(Block + "__pinned");
            Pinned.style.display = DisplayStyle.None;
            Root.Add(Pinned);
            Scroll.verticalScroller.valueChanged += _ => { Step(GalleryBarEvent.Scroll); FadeGrid(); };
            Scroll.RegisterCallback<GeometryChangedEvent>(_ => FadeGrid());
            Grid.RegisterCallback<GeometryChangedEvent>(_ => FadeGrid());
            Density = new VisualElement { name = "density", pickingMode = PickingMode.Ignore };
            Density.AddToClassList(Block + "__density");
            for (int i = 0; i < GridDensityRule.Max; i++)
            {
                var dot = new VisualElement { pickingMode = PickingMode.Ignore };
                dot.AddToClassList(Block + "__density-dot");
                Density.Add(dot);
            }
            Density.style.display = DisplayStyle.None;
            Root.Add(Density);
            Grid.AddManipulator(Pinch);
            Pinch.Began += () => { _pinchFrom = Columns; _densityOff?.Pause(); ShowDensity(Columns); };
            Pinch.Changed += scale => ShowDensity(GridDensityRule.Columns(_pinchFrom, scale));
            Pinch.Ended += scale => SetColumns(GridDensityRule.Columns(_pinchFrom, scale));

            Columns = ScreenColumns();
            if (_media != null) _media.Changed += Refresh;
            Refresh();
        }

        public void Dispose()
        {
            if (_media != null) _media.Changed -= Refresh;
            Unhook();
            Timeline.Dispose();
            ClearTiles();
            Root.RemoveFromHierarchy();
        }

        // Draw the page from Media's state (the gallery level's set, list and filter)
        public void Refresh()
        {
            if (_media == null || !_media.IsOpen || _media.Levels.LastOrDefault() != MediaDepthRule.Gallery) return;
            var set = _media.Set;
            var filter = _media.State.Filter ?? new GalleryFilter();
            var time = _time?.Invoke();
            Views.style.display = GalleryFilterRule.HasTimeline(set, time) ? DisplayStyle.Flex : DisplayStyle.None;
            var records = Records(set, filter);
            int onWall = GalleryFilterRule.OnWall(set);
            var (lead, after) = GalleryFilterRule.Summary(AppWords.Get("md_gal_lead"),
                string.IsNullOrEmpty(filter.Kind) ? AppWords.Get("md_gal_all_items") : AppWords.Get("md_rail_" + filter.Kind), records.Count, PeriodWords(filter.Period, time));
            Field.Lead = lead;
            Field.Rest = after.Length > 0 ? " \u00b7 " + after : "";
            Field.Chosen = !GalleryFilterRule.IsAll(filter);
            Field.Open = FiltersOpen;
            if (InDock) ShowDockHead(set, records.Count, onWall);
            if (FiltersOpen) DrawFilters(set, filter, time, records.Count);
            Seat();
            if (TimelineShown && !InStrip)
            {
                ClearTiles();
                Grid.Clear();
                Timeline.Show(set, records, _reduceMotion);
            }
            else
            {
                Timeline.Show(null, null, _reduceMotion);
                DrawGrid(records);
            }
            ShowView();
        }

        // The page's place (MD-226, PagePlaceRule): `dock` = the World place, the page in that dock over the wall; null = the screen
        public void PlaceIn(TsSheet dock)
        {
            if (Dock == dock) return;
            Unhook();
            if (Bar != GalleryBar.Open) Place(GalleryBar.Open);
            FiltersOpen = false;
            Filters.Root.style.display = DisplayStyle.None;
            Dock = dock;
            Root.EnableInClassList(Block + "--dock", InDock);
            Line.EnableInClassList(Block + "__line--dock", InDock);
            Overline.style.display = InDock ? DisplayStyle.None : DisplayStyle.Flex;
            Layout = GridLayout.Grid;
            Columns = ScreenColumns();
            if (InDock)
            {
                dock.Add(Root);
                dock.HeightChanged += Scale;
                dock.RegisterCallback<GeometryChangedEvent>(Rescale);
                dock.Motion.Magnet = StripMagnet;
                Scale(dock.Motion.TargetHeight, false);
            }
            else
            {
                Line.RemoveFromHierarchy();
                StripHead.RemoveFromHierarchy();
            }
            Refresh();
        }

        private void Unhook()
        {
            if (Dock == null) return;
            Dock.HeightChanged -= Scale;
            Dock.UnregisterCallback<GeometryChangedEvent>(Rescale);
            if (Dock.Motion.Magnet == StripMagnet) Dock.Motion.Magnet = null;
        }

        private bool InStrip => InDock && Layout == GridLayout.Strip;
        private bool Landscape => Root.panel?.visualTree is { } tree && tree.layout.width > tree.layout.height;

        private int ScreenColumns()
        {
            var kit = _media?.Settings?.gallery;
            return _media != null && _media.State.Columns > 0 ? _media.State.Columns : kit != null && kit.columns > 0 ? kit.columns : 2;
        }

        // A new size (a turn sideways): the redraw waits for the next frame, never inside the layout pass that sent it (a grid swapped
        // there lays out again in the same update: "Layout update is struggling")
        private void Rescale(GeometryChangedEvent e)
        {
            if (_rescale) return;
            _rescale = true;
            Dock?.schedule.Execute(() => { _rescale = false; Scale(Dock?.Motion.TargetHeight ?? 0f); });
        }
        private bool _rescale;

        // Layout C's one row as the dock's magnet (MD-700): the dock's head and the scroll's top, one --md-strip-tile row, the content's
        // foot and what lies under the scroll; drawn under the second break (none when that row is no lower)
        private (float Height, float Below) StripMagnet()
        {
            var surface = Dock?.Motion.Surface;
            var view = Scroll.contentViewport.worldBound;
            float tile = StripTile();
            if (surface == null || tile <= 0f || float.IsNaN(view.height) || view.height <= 0f) return (0f, 0f);
            var content = Scroll.contentContainer.resolvedStyle;
            float row = view.yMin - surface.worldBound.yMin + content.paddingTop + tile + content.paddingBottom + surface.worldBound.yMax - view.yMax;
            float below = GridScaleRule.Breaks(_media?.Settings?.gallery?.world_breaks)[1];
            return row < below ? (row, below) : (0f, 0f);
        }

        // Layout C's tile as laid out (--md-strip-tile, a length USS hands no custom-property float for): measured while the strip
        // shows, kept for the next time
        private float StripTile()
        {
            if (InStrip && Strip.contentContainer.childCount > 0)
            {
                float height = Strip.contentContainer[0].resolvedStyle.height;
                if (!float.IsNaN(height) && height > 0f) _stripTile = height;
            }
            return _stripTile;
        }
        private float _stripTile;

        // The dock's grid: a row cut by the dock's foot fades out over its own height (Mask: over the wall); on the screen every row whole
        private void FadeGrid()
        {
            var view = Scroll.contentViewport.worldBound;
            bool fade = InDock && !InStrip && !float.IsNaN(view.height) && view.height > 0f;
            foreach (var row in Grid.Children())
            {
                var at = row.worldBound;
                row.style.opacity = fade && at.height > 0f
                    ? new StyleFloat(FadeEdgeRule.AlphaAt(at.yMin - view.yMin, view.height, FadeEdges.End, at.height))
                    : new StyleFloat(StyleKeyword.Null);
            }
        }

        private void Scale(float pt) => Scale(pt, true);

        // The dock's height as the grid's layout and columns (GridScaleRule): a change redraws the grid and fades it in
        private void Scale(float pt, bool draw)
        {
            if (!InDock || pt <= 0f) return;
            var kit = _media?.Settings?.gallery;
            int pinned = _media != null && _media.State.ColumnsPinned ? _media.State.Columns : 0;
            var (layout, columns) = GridScaleRule.Of(true, pt, Landscape, kit != null && kit.columns > 0 ? kit.columns : 2, pinned, kit?.world_breaks);
            if (layout == Layout && (layout == GridLayout.Strip || columns == Columns)) return;
            Layout = layout;
            if (layout == GridLayout.Grid) Columns = columns;
            if (DevLog.IsOn(LogDomain.Card)) DevLog.Detail(LogDomain.Card, "[Media] the dock at " + Mathf.Round(pt) + " pt: " + layout + (layout == GridLayout.Grid ? " " + columns : ""));
            if (!draw) return;
            Grid.AddToClassList(Block + "__grid--swap");
            Refresh();
            Grid.schedule.Execute(() => Grid.RemoveFromClassList(Block + "__grid--swap"));
        }

        // The dock's head (DockHeadRule: the line with 2+ kinds or more than 6 items, else the grip alone) and layout C's words
        private void ShowDockHead(MediaSet set, int count, int onWall)
        {
            var kit = _media.Settings?.gallery;
            Dock.Head = DockHeadRule.Of(GalleryFilterRule.Kinds(set, kit?.kinds_order).Count, set?.Items?.Count ?? 0, false);
            string words = string.Format(AppWords.Get("md_gal_strip"), count, onWall);
            int dot = words.IndexOf('\u25cf');
            StripLead.Words = dot < 0 ? words : words.Substring(0, dot);
            StripRest.Words = dot < 0 ? "" : words.Substring(dot + 1).TrimStart();
            StripDot.style.display = dot < 0 ? DisplayStyle.None : DisplayStyle.Flex;
        }

        // Layout C's button: the dock rises to its half with the panel open
        private void OpenFromStrip()
        {
            if (!InDock) return;
            Dock.SetStop("half");
            Scale(Dock.Motion.TargetHeight);
            ShowFilters(true);
        }

        // The card's preview and video owners for the tiles' motion (AppShell, MD-571: the card never builds the page); the grid redrawn
        public void UseMotion(ICardPreview preview, ICardVideo video, bool reduceMotion, string poiId, VideoPreviewPool previews = null)
        {
            (_preview, _video, _reduceMotion, _poiId, _previews) = (preview, video, reduceMotion, poiId ?? "", previews);
            Refresh();
        }

        private void StartMotions()
        {
            if (_preview == null && _video == null && _previews == null) return;
            bool videoGiven = false;
            foreach (var tile in _tiles)
            {
                bool video = tile.Kind == MediaRecordKinds.Video && !videoGiven && _previews == null;
                videoGiven |= video;
                _motions.Add(new MediaTileMotion(tile, "gal:" + tile.Record?.id, _poiId, _preview, video ? _video : null, _media?.Settings,
                    _reduceMotion, "", () => Root.panel != null && Root.resolvedStyle.display != DisplayStyle.None, true, _previews));
            }
        }

        private void ShowDensity(int columns)
        {
            Density.style.display = DisplayStyle.Flex;
            for (int i = 0; i < Density.childCount; i++) Density[i].EnableInClassList(Block + "__density-dot--on", i < columns);
        }

        // The pinch's columns: pinned for the session, the grid drawn again and faded in; the dots go DensityShownMs later
        public void SetColumns(int columns)
        {
            ShowDensity(columns);
            _densityOff?.Pause();
            _densityOff = Density.schedule.Execute(() => Density.style.display = DisplayStyle.None).StartingIn(DensityShownMs);
            if (_media != null)
            {
                _media.State.Columns = columns;
                _media.State.ColumnsPinned = true;
            }
            if (columns == Columns) return;
            Columns = columns;
            Grid.AddToClassList(Block + "__grid--swap");
            Refresh();
            Grid.schedule.Execute(() => Grid.RemoveFromClassList(Block + "__grid--swap"));
        }

        private bool CollapseOn
        {
            get
            {
                string on = _media?.Settings?.gallery?.collapse ?? "";
                return (on == "" ? MediaKitDefaults.Collapse : on) == MediaKitDefaults.On;
            }
        }

        // One scroll moment or tap through GalleryCollapseRule
        public void Step(GalleryBarEvent e)
        {
            if (InDock) return;
            float y = Scroll.scrollOffset.y;
            var next = GalleryCollapseRule.Next(Bar, CollapseOn, y, _lastY, e);
            _lastY = y;
            if (next != Bar) Place(next);
        }

        private void Place(GalleryBar next)
        {
            var was = Bar;
            Bar = next;
            if (FiltersOpen && (was == GalleryBar.Open || next != GalleryBar.Over)) ShowFilters(false);
            if (next == GalleryBar.Open)
            {
                Seat();
                Top.style.minHeight = StyleKeyword.Null;
                Pinned.RemoveFromClassList(Block + "__pinned--in");
                Pinned.style.display = DisplayStyle.None;
            }
            else if (was == GalleryBar.Open)
            {
                Top.style.minHeight = Line.layout.height;
                Seat();
                Pinned.style.display = DisplayStyle.Flex;
                Pinned.schedule.Execute(() => Pinned.EnableInClassList(Block + "__pinned--in", Bar != GalleryBar.Open));
            }
            if (next == GalleryBar.Over) ShowFilters(true);
            Veil.style.display = next == GalleryBar.Over ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void ShowFilters(bool open)
        {
            FiltersOpen = open;
            Seat();
            Filters.Root.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            Field.Open = open;
            if (open && _media != null && _media.IsOpen)
                DrawFilters(_media.Set, _media.State.Filter ?? new GalleryFilter(), _time?.Invoke(), _media.State.List.Count);
        }

        // The line and the filters where the bar is (the page's top, or pinned): inside the panel while open, else the line bare on the
        // grid and on the Timeline alike (md-01; MD-701: one minimal bar, never a plate of its own on the Timeline)
        private void Seat()
        {
            if (InDock)
            {
                var head = InStrip ? StripHead : Line;
                (InStrip ? Line : StripHead).RemoveFromHierarchy();
                if (head.parent != Dock.FilterRow) Dock.FilterRow.Add(head);
                if (FiltersOpen)
                {
                    Panel.Add(Filters.Root);
                    Top.Insert(0, Panel);
                    return;
                }
                Panel.RemoveFromHierarchy();
                Top.Add(Filters.Root);
                return;
            }
            StripHead.RemoveFromHierarchy();
            var host = Bar == GalleryBar.Open ? Top : Pinned;
            if (FiltersOpen)
            {
                Panel.Add(Line);
                Panel.Add(Filters.Root);
                host.Insert(0, Panel);
                return;
            }
            Panel.RemoveFromHierarchy();
            host.Insert(0, Line);
            host.Add(Filters.Root);
        }

        private void DrawFilters(MediaSet set, GalleryFilter filter, TimeRule time, int shown)
        {
            var kit = _media.Settings.gallery;
            string cta = MediaKindsRule.KindOf(MediaHighlightsRule.Pick(set).FirstOrDefault());
            Filters.Show(set, filter, time, kit.kinds_order, cta, shown, (string.IsNullOrEmpty(kit.periods?.inner_open) ? MediaKitDefaults.PeriodsInnerOpen : kit.periods.inner_open) == "open",
                string.IsNullOrEmpty(kit.filter_bar_look) ? MediaKitDefaults.FilterBarLook : kit.filter_bar_look,
                string.IsNullOrEmpty(kit.periods?.look) ? MediaKitDefaults.PeriodsLook : kit.periods.look);
        }

        // A pick in the panel: the gallery filters; a new period moves the wall's clock there
        private void Pick(GalleryFilter next)
        {
            var was = _media.State.Filter;
            var time = _time?.Invoke();
            _media.Filter(next, time, DateTime.Now.Year);
            if (next?.Period != null && !SamePeriod(was?.Period, next.Period)) MoveClock(next.Period, time);
        }

        private void MoveClock(TimeTag period, TimeRule time)
        {
            var clock = _clock?.Invoke();
            var reading = PeriodBarRule.Reading(period, time);
            if (clock == null || reading == null) return;
            bool moved = reading.Zoom is { } zoom ? clock.SetZoom(zoom.HighlightId, zoom.V, TimeMover.Visitor)
                : clock.SetTime(string.IsNullOrEmpty(period.axis) ? time.YearsId : period.axis, reading.ValueOf(string.IsNullOrEmpty(period.axis) ? time.YearsId : period.axis), TimeMover.Visitor);
            if (DevLog.IsOn(LogDomain.Card))
                DevLog.Detail(LogDomain.Card, "[Media] period " + (period.stops?.FirstOrDefault() ?? period.era) + ": the wall's clock " + (moved ? "moved" : "stays") + " (years "
                    + clock.ValueOf(time.YearsId) + (clock.Zoom is { } z ? ", zoom " + z.HighlightId + " " + z.V : "") + ")");
        }

        private static bool SamePeriod(TimeTag a, TimeTag b) => a != null && b != null && a.axis == b.axis && a.zoom == b.zoom && a.era == b.era
            && (a.stops?.FirstOrDefault() ?? "") == (b.stops?.FirstOrDefault() ?? "");

        // The Field's words for a period: an era's short name, a stop's date (its name for today), a moment's time
        private static string PeriodWords(TimeTag period, TimeRule time)
        {
            if (period == null || time == null) return "";
            string lang = AppWords.Language;
            if (!string.IsNullOrEmpty(period.era)) return EraRule.ShortName(EraRule.Find(time.Eras, period.era), lang);
            string id = period.stops?.FirstOrDefault() ?? "";
            if (!string.IsNullOrEmpty(period.zoom))
                return TimeWords.Ui(time.Highlight(period.zoom)?.zoom?.stops?.FirstOrDefault(s => s.id == id)?.at, lang);
            return TimeControlRule.TickWord(time, time.YearsAxis?.stops?.FirstOrDefault(s => s.id == id), lang, AppWords.Audience);
        }

        // The filtered list's records; the gallery's lead (MD-681) leads while the filter is All in story order (one reader: MediaHighlightsRule)
        private List<MediaRecord> Records(MediaSet set, GalleryFilter filter)
        {
            var items = set?.Items ?? new List<MediaRecord>();
            var records = _media.State.List.Select(k => items.FirstOrDefault(r => CarouselRule.KeyOf(r) == k)).Where(r => r != null).ToList();
            if (GalleryFilterRule.IsAll(filter) && filter.Order == GalleryFilterRule.Story && MediaHighlightsRule.Lead(set) is { } first
                && records.Remove(first)) records.Insert(0, first);
            return records;
        }

        private void ShowView()
        {
            bool timeline = TimelineShown && !InStrip, soon = timeline && Timeline.Lanes.Count == 0;
            Grid.style.display = timeline || InStrip ? DisplayStyle.None : DisplayStyle.Flex;
            Strip.style.display = InStrip ? DisplayStyle.Flex : DisplayStyle.None;
            Timeline.Shown = timeline && !soon;
            Soon.style.display = soon ? DisplayStyle.Flex : DisplayStyle.None;
            _soonTitle.text = AppWords.Get("md_gal_soon");
            _soonLine.text = string.Format(AppWords.Get("md_gal_soon_line"), _media?.State.List.Count ?? 0);
        }

        private void DrawGrid(List<MediaRecord> records)
        {
            ClearTiles();
            Grid.Clear();
            Strip.Clear();
            if (InStrip)
            {
                for (int i = 0; i < records.Count; i++)
                {
                    var tile = Tile(records[i], TileShape.Square, true);
                    tile.Root.AddToClassList(Block + "__strip-tile");
                    Strip.Add(tile.Root);
                }
                FadeStrip();
                StartMotions();
                return;
            }
            Grid.EnableInClassList(Block + "__grid--dense", GridDensityRule.MarkOnly(Columns));
            DrawRows(Grid, records, Columns, false);
            StartMotions();
        }

        // Layout C's ends (FadeEdgeRule, Mask over the dock's glass): each tile's alpha at its middle
        private void FadeStrip()
        {
            float view = Strip.contentViewport.layout.width, content = Strip.contentContainer.layout.width, x = Strip.scrollOffset.x;
            if (float.IsNaN(view) || view <= 0f) return;
            var edges = FadeEdgeRule.Edges(x, view, content);
            foreach (var child in Strip.contentContainer.Children())
                child.style.opacity = FadeEdgeRule.AlphaAt(child.layout.xMin - x, view, edges, FadeEdgeRule.StripWidth);
        }

        // The now lane's tiles (MediaTimelineView): the grid's rows at LaneColumns, the lane's tiles only
        private void DrawLane(VisualElement into, List<MediaRecord> records)
        {
            ClearTiles();
            DrawRows(into, records, LaneColumns, true);
            foreach (var tile in _tiles) _laneTiles.Add(tile);
            if (into.childCount > 0) into[into.childCount - 1].AddToClassList(Block + "__row--last");
            if (_media != null && _media.IsOpen) StartMotions();
        }

        private void DrawRows(VisualElement host, List<MediaRecord> records, int columns, bool lane)
        {
            var shapes = GalleryTileRule.Shapes(records.Select(MediaKindsRule.KindOf).ToList(), columns, GridLayout.Grid, InDock && !lane);
            bool markOnly = GalleryTileRule.MarkOnly(columns, InDock);
            foreach (var row in GalleryTileRule.Rows(shapes, columns))
            {
                var line = new VisualElement { pickingMode = PickingMode.Ignore };
                line.AddToClassList(Block + "__row");
                host.Add(line);
                VisualElement into = line;
                for (int n = 0; n < row.Count; n++)
                {
                    int i = row[n];
                    if (n == 1 && (shapes[row[0]] == TileShape.Tall || shapes[row[0]] == TileShape.Big && columns == 3))
                    {
                        into = new VisualElement { pickingMode = PickingMode.Ignore };
                        into.AddToClassList(Block + "__column");
                        line.Add(into);
                    }
                    var tile = Tile(records[i], shapes[i], markOnly);
                    if (into.childCount > 0) tile.Root.AddToClassList(Block + "__tile--next");
                    into.Add(tile.Root);
                }
                for (int pad = row.Count; shapes[row[0]] == TileShape.Square && pad < columns; pad++)
                {
                    var hole = new VisualElement { pickingMode = PickingMode.Ignore };
                    hole.AddToClassList(Block + "__hole");
                    line.Add(hole);
                }
            }
        }

        private MediaTileView Tile(MediaRecord record, TileShape shape, bool markOnly)
        {
            MediaTileView tile;
            if (_pool.Count > 0)
            {
                tile = _pool[_pool.Count - 1];
                _pool.RemoveAt(_pool.Count - 1);
            }
            else
            {
                tile = new MediaTileView();
                tile.Root.AddToClassList(Block + "__tile");
                tile.Tapped += t => Open(t, false);
                tile.FullTapped += t => Open(t, true);
                tile.Root.RegisterCallback<GeometryChangedEvent>(_ => Size(tile));
            }
            string path = MediaTileView.PictureOf(record);
            if (path.Length == 0 && !string.IsNullOrEmpty(record.audio_picture)) path = record.audio_picture;
            Texture2D picture = null;
            if (path.Length > 0 && _files != null)
            {
                picture = _files.Load<Texture2D>(path);
                _loaded.Add(path);
            }
            string kind = MediaKindsRule.KindOf(record);
            tile.Bind(record, picture, ChipOf(record, kind));
            bool audio = kind == MediaRecordKinds.Audio;
            tile.Shape(shape, markOnly, InDock && CommonSlotsRule.HasWallPlace(record), audio ? AudioLine(record) : "", audio ? MediaItemPage.Name(record) : "");
            if (!markOnly) tile.Chip.Icon = "";
            _tiles.Add(tile);
            return tile;
        }

        // A tile's height from its width (GalleryTileRule.Height, a lane tile LaneHeight); a tall tile, a wide row and the dock's 2 x 2 take theirs from the row
        private void Size(MediaTileView tile)
        {
            if (tile.TileShape == TileShape.Tall || tile.TileShape == TileShape.Wide || tile.Root.ClassListContains(Block + "__strip-tile")
                || tile.TileShape == TileShape.Big && InDock && Columns == 3) return;
            float width = tile.Root.layout.width;
            if (float.IsNaN(width) || width <= 0f) return;
            float height = Mathf.Round(_laneTiles.Contains(tile) ? GalleryTileRule.LaneHeight(width) : GalleryTileRule.Height(tile.TileShape, width, Columns, InDock));
            if (Mathf.Abs(tile.Root.resolvedStyle.height - height) > 0.5f) tile.Root.style.height = height;
        }

        private void Open(MediaTileView tile, bool full)
        {
            if (tile?.Record == null || _media == null || !_media.IsOpen) return;
            _media.Open(_media.Set, CarouselRule.KeyOf(tile.Record), new MediaOrigin(_media.Origin?.Path ?? "", tile.Root, "", MediaOrigin.Kind.GalleryTile), full);
        }

        // The chip's words at 1-3 columns (md-01): the kind, its length for the time kinds; none on a picture or an audio
        private static string ChipOf(MediaRecord record, string kind)
        {
            switch (kind)
            {
                case MediaRecordKinds.Video:
                case MediaRecordKinds.Animation:
                    string word = AppWords.Get("md_kind_" + kind);
                    return record.length > 0f ? string.Format(AppWords.Get("md_tile_timed"), word, AudioTimeRule.Format(record.length)) : word;
                case MediaRecordKinds.Model: return AppWords.Get("md_tile_model");
                case MediaRecordKinds.Panorama: return AppWords.Get("md_tile_panorama");
                case MediaKindsRule.ThenNow: return AppWords.Get("md_kind_then_now");
                default: return "";
            }
        }

        // The audio row's kind line (MD-282): its length and chapters; a record with no length yet says only its kind
        private static string AudioLine(MediaRecord record)
        {
            if (record.length <= 0f) return AppWords.Get("md_rail_" + MediaRecordKinds.Audio);
            string length = AudioTimeRule.Format(record.length);
            int chapters = record.chapters?.Count ?? 0;
            return chapters > 0 ? string.Format(AppWords.Get("md_audio_line"), length, chapters) : string.Format(AppWords.Get("md_audio_line_short"), length);
        }

        private void ClearTiles()
        {
            foreach (var motion in _motions) motion.Stop();
            _motions.Clear();
            foreach (var tile in _tiles)
            {
                tile.Root.RemoveFromClassList(Block + "__tile--next");
                tile.Root.RemoveFromClassList(Block + "__strip-tile");
                tile.Root.style.opacity = StyleKeyword.Null;
                tile.Root.style.height = StyleKeyword.Null;
                tile.Unbind();
                _pool.Add(tile);
            }
            _tiles.Clear();
            _laneTiles.Clear();
            foreach (string path in _loaded) _files?.Release(path);
            _loaded.Clear();
        }
    }
}
