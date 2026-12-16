using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Media
{
    // The gallery's Timeline view (md-11): TsTimeline lanes from the set, tiles, the wall's clock.
    // The gallery's Timeline view (MD-06, 07, 21, 600; md-11), MediaGalleryPage's client of the App tab's TsTimeline:
    //   - lanes = TimelineLanesRule.Lanes over the gallery's filtered list, each "<date> <name . N>"; the now lane (the one open) shows its
    //     records as the gallery's own tiles (drawTiles: MediaGalleryPage's rows, MediaTileView);
    //   - the clock (TimelineClockRule, U-MD5a): a visitor's scroll that changes the lane under the line stops a running sweep
    //     (TimeSweepRunner.Stop) and then, when OnScroll says so, writes TimeState.SetTime(years, the lane's stop, Visitor) with wroteIt set
    //     around it; a move by anyone else (the time control, a sweep, a period pick) -> OnClock -> ScrollToLane (a glide; Reduce Motion
    //     jumps), never written back.
    public sealed class MediaTimelineView : IDisposable
    {
        public TsTimeline Timeline { get; }
        public IReadOnlyList<TimelineLane> Lanes => _lanes;
        // The lanes' Years stop indexes, in the axis's order
        public IReadOnlyList<int> LaneStops => _stops;
        // A write of the view's own in flight (the planted-break seam is this flag: a SetTime without it echoes)
        public bool WroteIt { get; private set; }
        public int Writes { get; private set; }
        // The clock's moves the view followed (another's: never its own write)
        public int Followed { get; private set; }

        private readonly Func<TimeRule> _time;
        private readonly Func<TimeState> _clock;
        private readonly Func<TimeSweepRunner> _sweeper;
        private readonly Action<VisualElement, List<MediaRecord>> _drawTiles;
        private readonly List<TimelineLane> _lanes = new();
        private readonly List<int> _stops = new();
        private TimeState _heard;

        public MediaTimelineView(ScrollView scroll, VisualElement lineHost, Func<TimeRule> time, Func<TimeState> clock, Func<TimeSweepRunner> sweeper,
            Action<VisualElement, List<MediaRecord>> drawTiles)
        {
            _time = time;
            _clock = clock;
            _sweeper = sweeper;
            _drawTiles = drawTiles;
            Timeline = new TsTimeline(TsTimeline.Lanes) { name = "timeline" };
            Timeline.AddToClassList(MediaGalleryPage.Block + "__timeline");
            Timeline.NowLine.AddToClassList(MediaGalleryPage.Block + "__now-line");
            lineHost.Add(Timeline.NowLine);
            Timeline.Use(scroll);
            Timeline.NowPicked += Picked;
        }

        public void Dispose()
        {
            Listen(null);
            Timeline.NowPicked -= Picked;
            Timeline.Use(null);
            Timeline.NowLine.RemoveFromHierarchy();
            Timeline.RemoveFromHierarchy();
        }

        public bool Shown
        {
            get => Timeline.resolvedStyle.display != DisplayStyle.None && Timeline.style.display != DisplayStyle.None;
            set
            {
                Timeline.style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
                Timeline.NowLine.style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        // The lanes of the gallery's filtered records; the now lane = the wall's lane (the clock), brought under the line without a glide
        public void Show(MediaSet set, IReadOnlyList<MediaRecord> records, bool reduceMotion)
        {
            var time = _time?.Invoke();
            Listen(_clock?.Invoke());
            Timeline.ReduceMotion = reduceMotion;
            Timeline.ClearLanes();
            _lanes.Clear();
            _stops.Clear();
            if (time?.YearsAxis == null || set == null) return;
            var filtered = new MediaSet(set.Subject, records?.ToList() ?? new List<MediaRecord>(), set.Stages, set.Axis);
            _lanes.AddRange(TimelineLanesRule.Lanes(filtered, time, AppWords.Audience, Length(), DateTime.Now.Year, AppWords.Language));
            var stops = time.YearsAxis.stops ?? new List<TimeStop>();
            foreach (var lane in _lanes)
            {
                _stops.Add(stops.FindIndex(s => s.id == lane.StopId));
                Timeline.AddLane(lane.Label, string.Format(AppWords.Get("md_count"), lane.Name, lane.Items.Count));
            }
            if (DevLog.IsOn(LogDomain.Card))
                DevLog.Detail(LogDomain.Card, "[Media] timeline lanes: " + string.Join(" | ", _lanes.Select(l => l.StopId + " " + l.Label + " \u00b7 " + l.Items.Count
                    + " (" + string.Join(", ", l.Items.Select(r => r.id)) + ")")));
            if (_lanes.Count == 0) return;
            var clock = _clock?.Invoke();
            int now = clock == null ? 0 : Math.Max(0, TimelineClockRule.LaneAt(clock.ValueOf(time.YearsId), _stops));
            Open(now, false);
        }

        // Bring lane `lane` under the line (the clock's lane), its tiles drawn
        private void Open(int lane, bool animate)
        {
            Timeline.ScrollToLane(lane, animate);
            Draw(lane);
        }

        private void Draw(int lane)
        {
            foreach (var l in Timeline.LaneList) l.Content.Clear();
            if (lane < 0 || lane >= _lanes.Count) return;
            Timeline.NowTag.Words = string.Format(AppWords.Get("md_tl_now"), _lanes[lane].Label);
            _drawTiles?.Invoke(Timeline.LaneList[lane].Content, _lanes[lane].Items);
        }

        // A visitor's scroll (or tap) put a new lane under the line: the sweep stops first, then one write when the lane is not the wall's
        private void Picked(int lane)
        {
            Draw(lane);
            var time = _time?.Invoke();
            var clock = _clock?.Invoke();
            if (time == null || clock == null || lane < 0 || lane >= _stops.Count) return;
            var sweeper = _sweeper?.Invoke();
            if (sweeper != null && sweeper.Running) sweeper.Stop();
            double wall = TimelineClockRule.LaneStopAt(clock.ValueOf(time.YearsId), _stops);
            if (!TimelineClockRule.OnScroll(_stops[lane], wall, sweeper != null && sweeper.Running)) return;
            WroteIt = true;
            bool moved;
            try { moved = clock.SetTime(time.YearsId, _stops[lane], TimeMover.Visitor); }
            finally { WroteIt = false; }
            if (moved) Writes++;
            if (DevLog.IsOn(LogDomain.Card))
                DevLog.Detail(LogDomain.Card, "[Media] timeline: scrolled to " + _lanes[lane].StopId + ", the wall's clock " + (moved ? "moved" : "stays") + " (years " + clock.ValueOf(time.YearsId) + ")");
        }

        private void Listen(TimeState clock)
        {
            if (_heard == clock) return;
            if (_heard != null) _heard.Changed -= Moved;
            _heard = clock;
            if (_heard != null) _heard.Changed += Moved;
        }

        private void Moved(TimeMoved moved)
        {
            var time = _time?.Invoke();
            if (time == null || _lanes.Count == 0) return;
            int lane = TimelineClockRule.OnClock(moved, _stops, WroteIt, time.YearsId);
            if (lane < 0) return;
            Followed++;
            if (lane == Timeline.Now) return;
            if (DevLog.IsOn(LogDomain.Card))
                DevLog.Detail(LogDomain.Card, "[Media] timeline: the clock moved (years " + moved.V + ", " + moved.By + ") -> lane " + _lanes[lane].StopId);
            Open(lane, true);
        }

        private static string Length() => AppProfile.Service != null ? AppProfile.Service.Resolved.Options.Length ?? "" : "";
    }
}
