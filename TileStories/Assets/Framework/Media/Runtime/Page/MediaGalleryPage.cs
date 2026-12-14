using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Media
{
    // Media's gallery page (MD-107: one page, two places; md-01 on the screen, U-MD4b part 1): the place's media as one grid under the
    // family's overline ("MEDIA", MD-567: no path line at the gallery level) and the top line (MD-168/184/480): the Segmented
    // Grid | Timeline in words (shown only when GalleryFilterRule.HasTimeline; Timeline = U-MD5b's view, until then Coming soon, MD-489)
    // and the Field-button at the right, the size of its words (GalleryFilterRule.Summary: "All" and the count, a kind's word and count, the
    // period's words; chosen = !IsAll; open = the panel shows). The Field opens the one filter panel (GalleryFilterBar, MD-481): the
    // top line becomes its head, the panel's glass round both. A pick filters through MediaService.Filter (the list the item page keeps,
    // MD-111) and a period moves the wall's clock (TimeState.SetTime / SetZoom, TimeMover.Visitor, MD-51/75).
    // The grid (MD-131/282): MediaTileView tiles shaped by GalleryTileRule (the big tile first: the highlights' first while the filter is
    // All in story order, MediaHighlightsRule.Pick; md-01's tall tile with two beside it; audio one wide row), each tile's height from
    // its width; a tap opens the item with the filtered list (GalleryTile); the big tile's corner disc opens it in Full (Q8).
    // Plain C#: AppShell mounts Root (MD-571: the card never builds it) and Disposes it; the page follows MediaService.Changed.
    public sealed class MediaGalleryPage : IDisposable
    {
        public const string Block = "md-gallery";

        public VisualElement Root { get; }
        public ScrollView Scroll { get; }
        public VisualElement Overline { get; }
        // The top line and, while open, the panel under it (one panel, MD-481)
        public VisualElement Top { get; }
        public VisualElement Line { get; }
        public TsSegmented Views { get; }
        public TsField Field { get; }
        public GalleryFilterBar Filters { get; }
        public VisualElement Grid { get; }
        public VisualElement Soon { get; }
        public IReadOnlyList<MediaTileView> Tiles => _tiles;
        public int Columns { get; private set; } = 2;
        public bool FiltersOpen { get; private set; }
        public bool TimelineShown => Views.Chosen == 1;

        private readonly MediaService _media;
        private readonly IMediaSource _files;
        private readonly Func<TimeRule> _time;
        private readonly Func<TimeState> _clock;
        private readonly List<MediaTileView> _tiles = new();
        private readonly List<MediaTileView> _pool = new();
        private readonly List<string> _loaded = new();
        private readonly TsText _soonTitle, _soonLine;

        public MediaGalleryPage(MediaService media, IMediaSource files, Func<TimeRule> time, Func<TimeState> clock)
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
            var words = new TsText(AppWords.Get("family_media"), "eyebrow") { pickingMode = PickingMode.Ignore };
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
            Views.Picked += _ => ShowView();
            Field = new TsField("button") { Size = "compact", name = "field" };
            Field.AddToClassList(Block + "__field");
            Field.Clicked += () => ShowFilters(!FiltersOpen);
            Line.Add(Views);
            Line.Add(Field);
            Top.Add(Line);
            Filters = new GalleryFilterBar();
            Filters.Root.style.display = DisplayStyle.None;
            Filters.Picked += Pick;
            Filters.Closed += () => ShowFilters(false);
            Top.Add(Filters.Root);
            Scroll.Add(Top);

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

            var kit = media?.Settings?.gallery;
            Columns = media != null && media.State.Columns > 0 ? media.State.Columns : kit != null && kit.columns > 0 ? kit.columns : 2;
            if (_media != null) _media.Changed += Refresh;
            Refresh();
        }

        public void Dispose()
        {
            if (_media != null) _media.Changed -= Refresh;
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
            var (lead, after) = GalleryFilterRule.Summary(AppWords.Get("md_gal_lead"),
                string.IsNullOrEmpty(filter.Kind) ? AppWords.Get("md_gal_all") : AppWords.Get("md_rail_" + filter.Kind), records.Count, PeriodWords(filter.Period, time),
                false, AppWords.Get("md_gal_dock"), AppWords.Get("md_gal_all_time"), GalleryFilterRule.OnWall(set));
            Field.Lead = lead;
            Field.Rest = after.Length > 0 ? " \u00b7 " + after : "";
            Field.Chosen = !GalleryFilterRule.IsAll(filter);
            Field.Open = FiltersOpen;
            if (FiltersOpen) DrawFilters(set, filter, time, records.Count);
            DrawGrid(records);
            ShowView();
        }

        public void ShowFilters(bool open)
        {
            FiltersOpen = open;
            Top.EnableInClassList(Block + "__top--open", open);
            Filters.Root.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            Field.Open = open;
            if (open && _media != null && _media.IsOpen)
                DrawFilters(_media.Set, _media.State.Filter ?? new GalleryFilter(), _time?.Invoke(), _media.State.List.Count);
        }

        private void DrawFilters(MediaSet set, GalleryFilter filter, TimeRule time, int shown)
        {
            var kit = _media.Settings.gallery;
            string cta = MediaKindsRule.KindOf(MediaHighlightsRule.Pick(set).FirstOrDefault());
            Filters.Show(set, filter, time, kit.kinds_order, cta, shown, (kit.periods?.inner_open ?? MediaKitDefaults.PeriodsInnerOpen) != MediaKitDefaults.PeriodsInnerOpen);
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
            Debug.Log("[U-MD4b] period " + (period.stops?.FirstOrDefault() ?? period.era) + ": the wall's clock " + (moved ? "moved" : "stays") + " (years "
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

        // The filtered list's records; the highlights' first leads while the filter is All in story order (one reader: MediaHighlightsRule)
        private List<MediaRecord> Records(MediaSet set, GalleryFilter filter)
        {
            var items = set?.Items ?? new List<MediaRecord>();
            var records = _media.State.List.Select(k => items.FirstOrDefault(r => CarouselRule.KeyOf(r) == k)).Where(r => r != null).ToList();
            if (GalleryFilterRule.IsAll(filter) && filter.Order == GalleryFilterRule.Story && MediaHighlightsRule.Pick(set).FirstOrDefault() is { } first
                && records.Remove(first)) records.Insert(0, first);
            return records;
        }

        private void ShowView()
        {
            bool soon = TimelineShown;
            Grid.style.display = soon ? DisplayStyle.None : DisplayStyle.Flex;
            Soon.style.display = soon ? DisplayStyle.Flex : DisplayStyle.None;
            _soonTitle.text = AppWords.Get("md_gal_soon");
            _soonLine.text = string.Format(AppWords.Get("md_gal_soon_line"), _media?.State.List.Count ?? 0);
        }

        private void DrawGrid(List<MediaRecord> records)
        {
            ClearTiles();
            Grid.Clear();
            var shapes = records.Select((r, i) => GalleryTileRule.Shape(MediaKindsRule.KindOf(r), i, Columns, GridLayout.Grid)).ToList();
            bool markOnly = GridDensityRule.MarkOnly(Columns);
            foreach (var row in GalleryTileRule.Rows(shapes, Columns))
            {
                var line = new VisualElement { pickingMode = PickingMode.Ignore };
                line.AddToClassList(Block + "__row");
                Grid.Add(line);
                VisualElement into = line;
                for (int n = 0; n < row.Count; n++)
                {
                    int i = row[n];
                    if (n == 1 && shapes[row[0]] == TileShape.Tall)
                    {
                        into = new VisualElement { pickingMode = PickingMode.Ignore };
                        into.AddToClassList(Block + "__column");
                        line.Add(into);
                    }
                    var tile = Tile(records[i], shapes[i], markOnly);
                    if (into.childCount > 0) tile.Root.AddToClassList(Block + "__tile--next");
                    into.Add(tile.Root);
                }
                for (int pad = row.Count; shapes[row[0]] == TileShape.Square && pad < Columns; pad++)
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
            tile.Shape(shape, markOnly, false, audio ? AudioLine(record) : "", audio ? MediaItemPage.Name(record) : "");
            if (!markOnly) tile.Chip.Icon = "";
            _tiles.Add(tile);
            return tile;
        }

        // A tile's height from its width (GalleryTileRule.Height); a tall tile and a wide row take theirs from the row
        private void Size(MediaTileView tile)
        {
            if (tile.TileShape == TileShape.Tall || tile.TileShape == TileShape.Wide) return;
            float width = tile.Root.layout.width;
            if (float.IsNaN(width) || width <= 0f) return;
            float height = Mathf.Round(GalleryTileRule.Height(tile.TileShape, width, Columns));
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

        private static string AudioLine(MediaRecord record)
        {
            string length = AudioTimeRule.Format(record.length);
            int chapters = record.chapters?.Count ?? 0;
            return chapters > 0 ? string.Format(AppWords.Get("md_audio_line"), length, chapters) : string.Format(AppWords.Get("md_audio_line_short"), length);
        }

        private void ClearTiles()
        {
            foreach (var tile in _tiles)
            {
                tile.Root.RemoveFromClassList(Block + "__tile--next");
                tile.Root.style.height = StyleKeyword.Null;
                tile.Unbind();
                _pool.Add(tile);
            }
            _tiles.Clear();
            foreach (string path in _loaded) _files?.Release(path);
            _loaded.Clear();
        }
    }
}
