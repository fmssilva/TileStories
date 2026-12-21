using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.WallTime;

namespace TileStories.Media
{
    // The gallery's ONE filter (MD-05, 111, 128, 131, 149, 327, 348, 368, 447-449), pure: a set, a kind, a period and an order in; the
    // records out. The item page's list reads it too (CarouselRule.ListFor).
    //   - Kinds: the kinds the set has, in the kit's order (MediaKindsRule.Counts: the one source).
    public static class GalleryFilterRule
    {
        public const string Story = "story", Oldest = "oldest", Newest = "newest";

        public const int TimelineMin = 3;

        public const int KindsMin = 2;

        public static List<(string Kind, int Count)> Kinds(MediaSet set, IReadOnlyList<string> kindsOrder) => MediaKindsRule.Counts(set, kindsOrder);

        public static bool ShowsKindFilter(MediaSet set) => MediaKindsRule.Counts(set, null).Count >= KindsMin;

        public static bool HasTimeline(MediaSet set, TimeRule time) =>
            (set?.Items ?? new List<MediaRecord>()).Count(r => r != null && MediaWhenRule.Date(r, time) != "") >= TimelineMin;

        public static List<MediaRecord> Apply(MediaSet set, GalleryFilter filter, TimeRule time, int nowYear)
        {
            filter ??= new GalleryFilter();
            var records = (set?.Items ?? new List<MediaRecord>())
                .Where(r => r != null && (string.IsNullOrEmpty(filter.Kind) || MediaKindsRule.KindOf(r) == filter.Kind) && Fits(r, filter.Period, time))
                .ToList();
            if (filter.Order != Oldest && filter.Order != Newest) return records;
            var oldest = GalleryOrderRule.ByDate(records, r => MediaWhenRule.Source(r, time), nowYear);
            if (filter.Order == Oldest) return oldest;
            var dated = oldest.Where(r => Dated(r, time, nowYear)).Reverse();
            return dated.Concat(oldest.Where(r => !Dated(r, time, nowYear))).ToList();
        }

        public static bool Fits(MediaRecord record, TimeTag period, TimeRule time)
        {
            if (period == null) return true;
            if (time == null) return false;
            if (!string.IsNullOrEmpty(period.era)) return InEra(record, period.era, time);
            var tags = (record?.when ?? new List<TimeTag>()).Where(t => t != null).ToList();
            var reading = PeriodBarRule.Reading(period, time);
            if (tags.Count == 0 || reading == null) return false;
            return TimeTagRule.Fits(time, tags, reading);
        }

        private static bool InEra(MediaRecord record, string eraKey, TimeRule time)
        {
            var era = EraRule.Find(time.Eras, eraKey);
            if (era != null && (record?.when ?? new List<TimeTag>()).Any(t => t != null && t.era == eraKey)) return true;
            var date = ParseDate.Read(MediaWhenRule.Depicts(record, time), time.NowYear);
            return era != null && date != null && EraRule.SpanOf(era, time.NowYear).Holds(date.Value.Y);
        }

        public static (string Lead, string After) Summary(string leadFormat, string kindWord, int count, string periodWords) =>
            (string.Format(leadFormat ?? "{0} {1}", kindWord ?? "", count), periodWords ?? "");

        public static int OnWall(IEnumerable<MediaRecord> records) => (records ?? new List<MediaRecord>()).Count(CommonSlotsRule.HasWallPlace);

        public static bool IsAll(GalleryFilter filter) => filter == null || (string.IsNullOrEmpty(filter.Kind) && filter.Period == null);

        private static bool Dated(MediaRecord r, TimeRule time, int nowYear) => DepictsRule.Of(MediaWhenRule.Source(r, time), nowYear)?.Span != null;
    }
}
