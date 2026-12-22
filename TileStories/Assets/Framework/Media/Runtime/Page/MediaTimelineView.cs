// The gallery's Timeline view: the grid by the wall's periods.
// The gallery's Timeline view (AT-209, M19; MD-07, 600): the filtered set as one gallery grid by the wall's periods (TimelineLanesRule), on TsTimeline's periods look; the chosen period lit (CTA). A visitor's scroll to another period writes the wall's clock (TimelineClockRule,
// a sweep stops first); a move of the clock by anyone else, or a period chosen in the filter panel (Choose), glides its header to the top.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Media
{
    public sealed class MediaTimelineView : IDisposable
    {
        public TsTimeline Timeline { get; }
        public IReadOnlyList<TimelineLane> Lanes => _lanes;
        public IReadOnlyList<int> LaneStops => _stops;
        public bool WroteIt { get; private set; }
        public int Writes { get; private set; }
        public int Followed { get; private set; }

        private readonly Func<TimeRule> _time;
        private readonly Func<TimeState> _clock;
        private readonly Func<TimeSweepRunner> _sweeper;
        private readonly Action<IReadOnlyList<(TsMediaGrid Grid, List<MediaRecord> Items)>> _drawTiles;
        private readonly List<TimelineLane> _lanes = new();
        private readonly List<int> _stops = new();
        private TimeState _heard;

        public MediaTimelineView(ScrollView scroll, Func<float> topRoom, Func<TimeRule> time, Func<TimeState> clock, Func<TimeSweepRunner> sweeper,
            Action<IReadOnlyList<(TsMediaGrid Grid, List<MediaRecord> Items)>> drawTiles)
        {
            _time = time;
            _clock = clock;
            _sweeper = sweeper;
            _drawTiles = drawTiles;
            Timeline = new TsTimeline(TsTimeline.Periods) { name = "timeline", TopRoom = topRoom };
            Timeline.AddToClassList(MediaGalleryPage.Block + "__timeline");
            Timeline.Use(scroll);
            Timeline.NowPicked += Picked;
        }

        public void Dispose()
        {
            Listen(null);
            Timeline.NowPicked -= Picked;
            Timeline.Use(null);
            Timeline.RemoveFromHierarchy();
        }

        public bool Shown
        {
            get => Timeline.resolvedStyle.display != DisplayStyle.None && Timeline.style.display != DisplayStyle.None;
            set => Timeline.style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Show(MediaSet set, IReadOnlyList<MediaRecord> records, bool reduceMotion)
        {
            var time = _time?.Invoke();
            Listen(_clock?.Invoke());
            Timeline.EnableInClassList(UiMotion.ReducedClass, reduceMotion);
            Timeline.ClearLanes();
            _lanes.Clear();
            _stops.Clear();
            if (time?.YearsAxis == null || set == null) return;
            var filtered = new MediaSet(set.Subject, records?.ToList() ?? new List<MediaRecord>(), set.Stages, set.Axis);
            _lanes.AddRange(TimelineLanesRule.Lanes(filtered, time, AppWords.Audience, Length(), DateTime.Now.Year, AppWords.Language, AppWords.Get("md_tl_undated")));
            var stops = time.YearsAxis.stops ?? new List<TimeStop>();
            var sections = new List<(TsMediaGrid, List<MediaRecord>)>();
            foreach (var lane in _lanes)
            {
                _stops.Add(stops.FindIndex(s => s.id == lane.StopId));
                var period = Timeline.AddPeriod(lane.Label, lane.Name, string.Format(AppWords.Get("md_tl_count"), lane.Items.Count));
                period.Box.name = lane.StopId == TimelineLanesRule.UndatedId ? "period-undated" : "period-" + lane.StopId;
                sections.Add((period.Grid, lane.Items));
            }
            if (DevLog.IsOn(LogDomain.Card))
                DevLog.Detail(LogDomain.Card, "[Media] timeline periods: " + string.Join(" | ", _lanes.Select(l => l.StopId + " " + l.Label + " \u00b7 " + l.Items.Count)));
            _drawTiles?.Invoke(sections);
            if (_lanes.Count == 0) return;
            var clock = _clock?.Invoke();
            int now = clock == null ? 0 : Math.Max(0, TimelineClockRule.LaneAt(clock.ValueOf(time.YearsId), _stops));
            Timeline.ScrollToLane(now, false);
        }

        public int Choose(TimeTag period)
        {
            var time = _time?.Invoke();
            var reading = time == null || period == null ? null : PeriodBarRule.Reading(period, time);
            int lane = reading == null ? -1 : TimelineClockRule.LaneAt(reading.ValueOf(time.YearsId), _stops);
            if (lane >= 0) Timeline.ScrollToLane(lane, true);
            return lane;
        }

        private void Picked(int lane)
        {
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
                DevLog.Detail(LogDomain.Card, "[Media] timeline: the clock moved (years " + moved.V + ", " + moved.By + ") -> period " + _lanes[lane].StopId);
            Timeline.ScrollToLane(lane, true);
        }

        private static string Length() => AppProfile.Service != null ? AppProfile.Service.Resolved.Options.Length ?? "" : "";
    }
}
