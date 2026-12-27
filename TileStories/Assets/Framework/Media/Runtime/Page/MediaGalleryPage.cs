// Media's gallery page: the place's media as one filterable grid.
// MD-107, md-01, U-MD4b: one grid under the family's overline, Grid | Timeline in words when there is a timeline (MediaTimelineView),
// on the kit's TsScrollPage; in the dock over the wall its tiles print onto the wall by the skeleton (Skeleton.Print, a printed piece's tap opens its item, U-MD11).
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
    public sealed class MediaGalleryPage : IDisposable
    {
        public const string Block = "md-gallery";

        public TsScrollPage Skeleton { get; }
        public VisualElement Root { get; }
        public TsScroll Scroll { get; }
        public TsText Overline { get; }
        public VisualElement Top { get; }
        public TsFilterPanel Panel { get; }
        public GalleryBar Bar { get; private set; } = GalleryBar.Open;
        public TsTopBar Pinned { get; }
        public TsVeil Veil { get; }
        private float _lastY;
        public TwoFingerPinch Pinch { get; } = new TwoFingerPinch();
        public IReadOnlyList<MediaTileMotion> Motions => _motions;
        private readonly List<MediaTileMotion> _motions = new();
        private ICardPreview _preview;
        private ICardVideo _video;
        private VideoPreviewPool _previews;
        private bool _reduceMotion;
        private string _poiId = "";
        public TsDots Density { get; }
        public const long DensityShownMs = 1000;
        private int _pinchFrom;
        private IVisualElementScheduledItem _densityOff;
        public VisualElement Line { get; }
        public TsSegmented Views { get; }
        public TsField Field { get; }
        public GalleryFilterBar Filters { get; }
        public TsMediaGrid Grid { get; }
        public TsEmptyState Soon { get; }
        public MediaTimelineView Timeline { get; }
        public IReadOnlyList<MediaTileView> Tiles => _tiles;
        public int Columns { get; private set; } = 2;
        public TsSheet Dock { get; private set; }
        public bool InDock => Dock != null;
        public GridLayout Layout { get; private set; } = GridLayout.Grid;
        public TsListRow StripHead { get; }
        public TsIconButton StripFilter { get; }
        public TsScroll Strip { get; }
        public bool FiltersOpen { get; private set; }
        public bool TimelineShown => Views.Chosen == 1;

        private readonly MediaService _media;
        private readonly IMediaSource _files;
        private readonly Func<TimeRule> _time;
        private readonly Func<TimeState> _clock;
        private readonly List<MediaTileView> _tiles = new();
        private readonly List<MediaTileView> _pool = new();
        private readonly List<string> _loaded = new();
        private readonly Dictionary<MediaTileView, Texture2D> _pictures = new();

        public MediaGalleryPage(MediaService media, IMediaSource files, Func<TimeRule> time, Func<TimeState> clock, Func<TimeSweepRunner> sweeper = null,
            string owner = null)
        {
            _media = media;
            _files = files;
            _time = time;
            _clock = clock;
            Skeleton = new TsScrollPage(Block, AppWords.Get("family_media"), GridDensityRule.Max, owner);
            Root = Skeleton.Root;
            Root.AddToClassList(Block);
            Scroll = Skeleton.Scroll;
            Scroll.AddToClassList(Block + "__scroll");
            Overline = Skeleton.Overline;

            Top = new VisualElement { name = "top" };
            Line = new VisualElement { name = "line" };
            Line.AddToClassList(Block + "__line");
            Views = new TsSegmented(new[] { AppWords.Get("md_gal_grid"), AppWords.Get("md_gal_timeline") }, 0, "auto") { name = "views", Size = "compact" };
            Views.AddToClassList(Block + "__views");
            Views.Picked += _ => Refresh();
            Field = new TsField("button") { name = "field", Size = "compact" };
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
            Top.Add(Filters.Root);
            Scroll.Add(Top);
            Panel = new TsFilterPanel("", CloseFilters) { name = "panel", Titled = false };

            Grid = new TsMediaGrid { name = "grid" };
            Grid.AddToClassList(Block + "__grid");
            Scroll.Add(Grid);
            Soon = new TsEmptyState("", "", "azulejo") { name = "soon" };
            Soon.AddToClassList(Block + "__soon");
            Scroll.Add(Soon);
            Timeline = new MediaTimelineView(Scroll, PinnedRoom, time, clock, sweeper, DrawPeriods);
            Scroll.Add(Timeline.Timeline);
            Strip = new TsScroll(ScrollViewMode.Horizontal) { name = "strip" };
            Strip.AddToClassList(Block + "__strip");
            Strip.style.display = DisplayStyle.None;
            Strip.MaskFade(Strip.contentContainer, TsScroll.Mask.Edges);
            Scroll.Add(Strip);
            StripHead = new TsListRow { name = "strip-row", Bare = true, WallDot = true };
            StripFilter = new TsIconButton(TsIcons.Filter, "glass", "m", OpenFromStrip) { name = "strip-filter" };
            StripHead.Trailing = StripFilter;

            Veil = Skeleton.Veil;
            Veil.RegisterCallback<ClickEvent>(_ => Step(GalleryBarEvent.VeilTap));
            Pinned = Skeleton.Pinned;
            Scroll.verticalScroller.valueChanged += _ => Step(GalleryBarEvent.Scroll);
            Density = Skeleton.Dots;
            Density.name = "density";
            Skeleton.PrintTapped += Printed;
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
            Skeleton.PrintTapped -= Printed;
            Skeleton.StopPrint();
            Unhook();
            Skeleton.Pin(null);
            Timeline.Dispose();
            ClearTiles();
            Root.RemoveFromHierarchy();
        }

        public void Refresh()
        {
            if (_media == null || !_media.IsOpen || _media.Levels.LastOrDefault() != MediaDepthRule.Gallery) return;
            var set = _media.Set;
            var filter = _media.State.Filter ?? new GalleryFilter();
            var time = _time?.Invoke();
            Views.style.display = GalleryFilterRule.HasTimeline(set, time) ? DisplayStyle.Flex : DisplayStyle.None;
            var records = Records(set, filter);
            int onWall = GalleryFilterRule.OnWall(records);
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
                Print();
            }
            else
            {
                Timeline.Show(null, null, _reduceMotion);
                DrawGrid(records);
            }
            ShowView();
        }

        public void PlaceIn(TsSheet dock)
        {
            if (Dock == dock) return;
            Unhook();
            if (Bar != GalleryBar.Open) Place(GalleryBar.Open);
            FiltersOpen = false;
            Skeleton.Panel(null);
            Filters.Root.style.display = DisplayStyle.None;
            Dock = dock;
            Skeleton.PlaceIn(InDock ? PagePlace.World : PagePlace.Screen, dock);
            Root.EnableInClassList(Block + "--dock", InDock);
            Line.EnableInClassList(Block + "__line--dock", InDock);
            Overline.style.display = InDock ? DisplayStyle.None : DisplayStyle.Flex;
            Layout = GridLayout.Grid;
            Columns = ScreenColumns();
            if (InDock)
            {
                dock.HeightChanged += Scale;
                dock.RegisterCallback<GeometryChangedEvent>(Rescale);
                dock.Motion.Magnet = StripMagnet;
                Scale(dock.Motion.TargetHeight, false);
            }
            else
            {
                Skeleton.SetLine(null);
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
            int pinned = MediaSettings.PinnedColumns;
            return pinned > 0 ? pinned : kit != null && kit.columns > 0 ? kit.columns : 2;
        }

        private void Rescale(GeometryChangedEvent e)
        {
            if (_rescale) return;
            _rescale = true;
            Dock?.schedule.Execute(() => { _rescale = false; Scale(Dock?.Motion.TargetHeight ?? 0f); });
        }
        private bool _rescale;

        private (float Height, float Below) StripMagnet()
        {
            var surface = Dock?.Motion.Surface;
            var view = Scroll.contentViewport.worldBound;
            float tile = KitTheme.Number(StripTileToken);
            if (surface == null || tile <= 0f || float.IsNaN(view.height) || view.height <= 0f) return (0f, 0f);
            var content = Scroll.contentContainer.resolvedStyle;
            float row = view.yMin - surface.worldBound.yMin + content.paddingTop + tile + content.paddingBottom + surface.worldBound.yMax - view.yMax;
            float below = GridScaleRule.Breaks(_media?.Settings?.gallery?.world_breaks)[1];
            return row < below ? (row, below) : (0f, 0f);
        }

        public const string StripTileToken = "--ts-media-strip-tile";

        private void FadeGrid() => Scroll.MaskFade(Grid, InDock && !InStrip ? TsScroll.Mask.Cut : TsScroll.Mask.Off);

        private void Scale(float pt) => Scale(pt, true);

        private void Scale(float pt, bool draw)
        {
            if (!InDock || pt <= 0f) return;
            var kit = _media?.Settings?.gallery;
            int pinned = MediaSettings.PinnedColumns;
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

        private void ShowDockHead(MediaSet set, int count, int onWall)
        {
            var kit = _media.Settings?.gallery;
            Dock.Head = DockHeadRule.Of(GalleryFilterRule.Kinds(set, kit?.kinds_order).Count, set?.Items?.Count ?? 0, false);
            StripHead.Words = string.Format(AppWords.Get("md_gal_strip"), count, onWall);
        }

        private void OpenFromStrip()
        {
            if (!InDock) return;
            ShowFilters(true);
            Scale(Dock.Motion.TargetHeight);
        }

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
            Density.At = columns - 1;
            if (Grid.panel == null || float.IsNaN(Grid.worldBound.y)) return;
            float top = Mathf.Max(Grid.worldBound.y, Scroll.contentViewport.worldBound.y) - Root.worldBound.y;
            Density.style.top = top;
        }

        public void SetColumns(int columns)
        {
            ShowDensity(columns);
            _densityOff?.Pause();
            _densityOff = Density.schedule.Execute(() => Density.style.display = DisplayStyle.None).StartingIn(DensityShownMs);
            MediaSettings.PinnedColumns = columns;
            if (columns == Columns) return;
            Columns = columns;
            Grid.AddToClassList(Block + "__grid--swap");
            Refresh();
            Grid.schedule.Execute(() => Grid.RemoveFromClassList(Block + "__grid--swap"));
        }

        private bool ScrollToPeriodOn
        {
            get
            {
                string on = _media?.Settings?.gallery?.scroll_to_period ?? "";
                return (on == "" ? MediaKitDefaults.ScrollToPeriod : on) == MediaKitDefaults.On;
            }
        }

        private bool CollapseOn
        {
            get
            {
                string on = _media?.Settings?.gallery?.collapse ?? "";
                return (on == "" ? MediaKitDefaults.Collapse : on) == MediaKitDefaults.On;
            }
        }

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
            }
            else if (was == GalleryBar.Open)
            {
                Top.style.minHeight = Line.layout.height;
                Seat();
            }
            if (next == GalleryBar.Over) ShowFilters(true);
            Veil.style.display = next == GalleryBar.Over ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void CloseFilters()
        {
            if (Bar == GalleryBar.Over) Step(GalleryBarEvent.VeilTap);
            else ShowFilters(false);
        }

        private float PinnedRoom()
        {
            if (InDock || !CollapseOn) return 0f;
            float room = Skeleton.PinnedRoom;
            if (room > 0f) return room;
            return Line.layout.height + Pinned.resolvedStyle.paddingTop + Pinned.resolvedStyle.paddingBottom;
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

        private void Seat()
        {
            if (InDock)
            {
                (InStrip ? Line : StripHead).RemoveFromHierarchy();
                Skeleton.SetLine(InStrip ? StripHead : Line);
                if (FiltersOpen)
                {
                    Panel.SetHead();
                    Panel.SetBody(Filters.Root);
                }
                else Top.Add(Filters.Root);
                Skeleton.Panel(FiltersOpen ? Panel : null, CloseFilters, RowRoom);
                return;
            }
            StripHead.RemoveFromHierarchy();
            if (FiltersOpen)
            {
                Panel.SetHead(Line);
                Panel.SetBody(Filters.Root);
            }
            else
            {
                Panel.RemoveFromHierarchy();
                Top.Add(Filters.Root);
            }
            Skeleton.Panel(FiltersOpen ? Panel : null, CloseFilters);
            var held = FiltersOpen ? Panel : Line;
            if (Bar != GalleryBar.Open)
            {
                Skeleton.Pin(held);
                return;
            }
            Skeleton.Pin(null);
            Top.Insert(0, held);
        }

        private float RowRoom()
        {
            if (_tiles.Count == 0) return 0f;
            Rect top = Skeleton.Root.worldBound, tile = _tiles[0].Root.worldBound;
            return float.IsNaN(top.yMin) || float.IsNaN(tile.yMax) ? 0f : Mathf.Max(0f, tile.yMax + Scroll.scrollOffset.y - top.yMin);
        }

        private void DrawFilters(MediaSet set, GalleryFilter filter, TimeRule time, int shown)
        {
            var kit = _media.Settings.gallery;
            string cta = MediaKindsRule.KindOf(MediaHighlightsRule.Pick(set).FirstOrDefault());
            Filters.Show(set, filter, time, kit.kinds_order, cta, shown, (string.IsNullOrEmpty(kit.periods?.inner_open) ? MediaKitDefaults.PeriodsInnerOpen : kit.periods.inner_open) == "open",
                string.IsNullOrEmpty(kit.filter_bar_look) ? MediaKitDefaults.FilterBarLook : kit.filter_bar_look,
                string.IsNullOrEmpty(kit.periods?.look) ? MediaKitDefaults.PeriodsLook : kit.periods.look);
            Panel.SetFoot(Filters.Order, Filters.ShownWords);
        }

        private void Pick(GalleryFilter next)
        {
            var was = _media.State.Filter;
            var time = _time?.Invoke();
            if (TimelineShown && !InStrip && ScrollToPeriodOn && next?.Period != null && !SamePeriod(was?.Period, next.Period))
            {
                CloseFilters();
                Timeline.Choose(next.Period);
                MoveClock(next.Period, time);
                return;
            }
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
            Soon.Title.Words = AppWords.Get("md_gal_soon");
            Soon.Line.Words = string.Format(AppWords.Get("md_gal_soon_line"), _media?.State.List.Count ?? 0);
            FadeGrid();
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
                StartMotions();
                Print();
                return;
            }
            DrawRows(Grid, records, Columns, false);
            StartMotions();
            Print();
        }

        private void Print() => Skeleton.Print(Block, _poiId, _tiles.Select(t => new WorldSlot
        {
            ItemId = t.Record?.id ?? "", Picture = _pictures.TryGetValue(t, out var p) ? p : null, Slot = () => ScreenFrame.RectOf(t.Root),
        }).ToList(), InStrip ? Strip : null);

        private void Printed(string itemId)
        {
            var tile = _tiles.FirstOrDefault(t => t.Record?.id == itemId);
            if (tile != null) Open(tile, false);
        }

        private void DrawPeriods(IReadOnlyList<(TsMediaGrid Grid, List<MediaRecord> Items)> periods)
        {
            ClearTiles();
            foreach (var (grid, items) in periods) DrawRows(grid, items, Columns, true);
            if (_media != null && _media.IsOpen) StartMotions();
            Print();
        }

        private void DrawRows(TsMediaGrid grid, List<MediaRecord> records, int columns, bool periods)
        {
            var kinds = records.Select(MediaKindsRule.KindOf).ToList();
            var shapes = periods ? GalleryTileRule.Squares(kinds.Count) : GalleryTileRule.Shapes(kinds, columns, GridLayout.Grid, InDock);
            bool markOnly = GalleryTileRule.MarkOnly(columns, InDock);
            grid.Dense = GridDensityRule.MarkOnly(columns);
            grid.BigSpan = InDock;
            string dotSize = GridDensityRule.MarkOnly(columns) ? "s" : "m";
            foreach (var row in GalleryTileRule.Rows(shapes, columns))
            {
                var line = grid.AddRow();
                VisualElement into = line;
                for (int n = 0; n < row.Count; n++)
                {
                    int i = row[n];
                    if (n == 1 && (shapes[row[0]] == TileShape.Tall || shapes[row[0]] == TileShape.Big && columns == 3)) into = grid.AddColumn(line);
                    var tile = Tile(records[i], shapes[i], markOnly);
                    tile.WallDot.Size = dotSize;
                    grid.Place(into, tile.Root);
                }
                for (int pad = row.Count; shapes[row[0]] == TileShape.Square && pad < columns; pad++) grid.AddHole(line);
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
            _pictures[tile] = picture;
            bool audio = kind == MediaRecordKinds.Audio;
            tile.Shape(shape, markOnly, InDock && CommonSlotsRule.HasWallPlace(record), audio ? AudioLine(record) : "", audio ? MediaItemPage.Name(record) : "");
            if (!markOnly) tile.Chip.Icon = "";
            _tiles.Add(tile);
            return tile;
        }

        private void Size(MediaTileView tile)
        {
            if (tile.TileShape == TileShape.Tall || tile.TileShape == TileShape.Wide || tile.Root.ClassListContains(Block + "__strip-tile")
                || tile.TileShape == TileShape.Big && InDock && Columns == 3) return;
            float width = tile.Root.layout.width;
            if (float.IsNaN(width) || width <= 0f) return;
            float height = Mathf.Round(GalleryTileRule.Height(tile.TileShape, width, Columns, InDock));
            if (Mathf.Abs(tile.Root.resolvedStyle.height - height) > 0.5f) tile.Root.style.height = height;
        }

        private void Open(MediaTileView tile, bool full)
        {
            if (tile?.Record == null || _media == null || !_media.IsOpen) return;
            _media.Open(_media.Set, CarouselRule.KeyOf(tile.Record), new MediaOrigin(_media.Origin?.Path ?? "", tile.Root, "", MediaOrigin.Kind.GalleryTile), full);
        }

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
                TsMediaGrid.Release(tile.Root);
                tile.Root.RemoveFromClassList(Block + "__strip-tile");
                tile.Root.style.height = StyleKeyword.Null;
                tile.Unbind();
                _pool.Add(tile);
            }
            _tiles.Clear();
            _pictures.Clear();
            foreach (string path in _loaded) _files?.Release(path);
            _loaded.Clear();
        }
    }
}
