using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Media
{
    // Dev-only study (U-MD4c M19, deleted after the pick): the gallery's whole filtered set grouped by the wall's periods
    // (TimelineLanesRule.Lanes), like a phone's photos by month, from the page's own tiles. A: a section title per period, the title of
    // the period under the bar pinned there while its tiles scroll, the chosen period's date lit. B: A plus a period scrubber on the right
    // edge. C: one chip per period under the bar (chosen = on) and plain inline section titles. Never shipped (DevTools).
    public sealed class MediaPeriodGridStudy
    {
        public enum Option { A, B, C }

        private const string Block = MediaGalleryPage.Block;
        private readonly MediaGalleryPage _page;
        private readonly VisualElement _sections = new() { name = "study-sections" };
        private readonly List<(VisualElement Head, TimelineLane Lane)> _heads = new();
        private VisualElement _pinned, _scrubber;

        public MediaPeriodGridStudy(MediaGalleryPage page) => _page = page;

        // The page's tiles regrouped under `lanes` in `columns`, `chosen` the stop picked (lit), shown as `option`
        public void Show(IReadOnlyList<TimelineLane> lanes, int columns, string chosen, Option option)
        {
            var placed = new HashSet<MediaTileView>();
            _page.Grid.style.display = DisplayStyle.None;
            _page.Scroll.Add(_sections);
            if (option == Option.C)
            {
                var chips = new TsChipRow { name = "study-chips" };
                foreach (var lane in lanes) chips.Add(new TsChip(lane.Label, "filter", lane.StopId == chosen));
                _sections.Add(chips);
            }
            foreach (var lane in lanes)
            {
                var tiles = _page.Tiles.Where(t => !placed.Contains(t) && lane.Items.Any(r => r?.id == t.Record?.id)).ToList();
                if (tiles.Count == 0) continue;
                var head = Head(lane, option == Option.C ? null : chosen, option == Option.C);
                _sections.Add(head);
                _heads.Add((head, lane));
                for (int i = 0; i < tiles.Count; i += columns)
                {
                    var row = new VisualElement { pickingMode = PickingMode.Ignore };
                    row.AddToClassList(Block + "__row");
                    for (int n = 0; n < columns; n++)
                    {
                        if (i + n < tiles.Count)
                        {
                            var tile = tiles[i + n];
                            placed.Add(tile);
                            tile.Root.EnableInClassList(Block + "__tile--next", n > 0);
                            row.Add(tile.Root);
                        }
                        else
                        {
                            var hole = new VisualElement { pickingMode = PickingMode.Ignore };
                            hole.AddToClassList(Block + "__hole");
                            row.Add(hole);
                        }
                    }
                    _sections.Add(row);
                }
            }
            // - room after the last section so any period can reach the top (as the Timeline's lanes, TsTimeline.Lead)
            var room = new VisualElement { name = "study-room", pickingMode = PickingMode.Ignore };
            room.style.height = _page.Scroll.contentViewport.layout.height;
            _sections.Add(room);
            if (option == Option.C) return;
            _pinned = new TsPanel("glass") { name = "study-pinned", pickingMode = PickingMode.Ignore };
            _pinned.style.position = Position.Absolute;
            _pinned.style.left = 0f;
            _pinned.style.right = 0f;
            _pinned.style.display = DisplayStyle.None;
            _page.Root.Add(_pinned);
            if (option == Option.B)
            {
                _scrubber = new VisualElement { name = "study-scrubber", pickingMode = PickingMode.Ignore };
                _scrubber.style.position = Position.Absolute;
                _scrubber.style.right = 0f;
                foreach (var (_, lane) in _heads) _scrubber.Add(lane.StopId == chosen ? new TsChip(lane.Label, "filter", true) : new TsText(lane.Label, "caption"));
                _page.Root.Add(_scrubber);
            }
            _page.Scroll.verticalScroller.valueChanged += _ => Pin(chosen);
            _page.Scroll.RegisterCallback<GeometryChangedEvent>(_ => Pin(chosen));
            _page.Pinned.RegisterCallback<GeometryChangedEvent>(_ => Pin(chosen));
        }

        // Scroll so `stopId`'s section starts under the bar (a pick in the filter panel, a tap on a title)
        public void ScrollTo(string stopId)
        {
            var head = _heads.FirstOrDefault(h => h.Lane.StopId == stopId).Head;
            if (head == null) return;
            _page.Scroll.scrollOffset = new Vector2(0f, head.layout.y + _sections.layout.y);
        }

        private static VisualElement Head(TimelineLane lane, string chosen, bool inline)
        {
            var head = new VisualElement { name = "study-head-" + lane.StopId, pickingMode = PickingMode.Ignore };
            head.style.flexDirection = FlexDirection.Row;
            head.style.alignItems = Align.Center;
            if (lane.StopId == chosen) head.Add(new TsChip(lane.Label, "filter", true));
            else head.Add(new TsText(lane.Label, inline ? "label" : "eyebrow"));
            head.Add(new TsText("\u2002" + lane.Name + " \u00b7 " + lane.Items.Count, inline ? "label" : "heading"));
            return head;
        }

        // The title of the section under the bar, pinned at the scroll's top (none while the first title is still in view)
        private void Pin(string chosen)
        {
            if (_pinned == null) return;
            var view = _page.Scroll.contentViewport.worldBound;
            var top = _page.Root.worldBound;
            // - under the page's pinned bar when it shows (GalleryCollapseRule), else at the scroll's top
            float line = _page.Pinned.resolvedStyle.display == DisplayStyle.Flex && _page.Pinned.worldBound.height > 0f ? _page.Pinned.worldBound.yMax : view.yMin;
            (VisualElement Head, TimelineLane Lane) under = default;
            foreach (var h in _heads)
                if (h.Head.worldBound.yMin <= line + 1f) under = h;
            _pinned.style.top = line - top.yMin;
            if (_scrubber != null) _scrubber.style.top = line - top.yMin + view.height * 0.4f;
            if (under.Head == null) { _pinned.style.display = DisplayStyle.None; return; }
            _pinned.Clear();
            _pinned.Add(Head(under.Lane, chosen, false));
            _pinned.style.display = DisplayStyle.Flex;
        }
    }
}
