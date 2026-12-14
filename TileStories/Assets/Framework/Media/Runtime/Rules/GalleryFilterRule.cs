using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.WallTime;

namespace TileStories.Media
{
    // The gallery's ONE filter (MD-05, 111, 128, 131, 149, 327, 348, 368, 447-449), pure: a set, a kind, a period and an order in; the
    // records out. The item page's list reads it too (CarouselRule.ListFor).
    //   - Kinds: the kinds the set has, in the kit's order (MediaKindsRule.Counts: the one source).
    //   - Kind: "" = All. Animations is only a kind like the others; a single item stays a tile (single_opens is the page's, U-MD4b).
    //   - Period: a record fits when its `when` (axis "" = Years, TimeTagRule) fits the period's reading (PeriodBarRule.Reading);
    //     an era period holds the records whose date (MediaWhenRule.Depicts) lies in that era; a record with no `when` shows only
    //     under all time.
    //   - Order: Story = the set's own; Oldest = WallTime's GalleryOrderRule.ByDate; Newest = the dated ones of that, reversed, then the
    //     undated in the author's order.
    //   - Summary: the Field-button's words (MD-637, MD-388): Lead = the kind's word (or All) and the filtered count; After = the period's
    //     words, else nothing on the screen and "all time" with the wall's count in the dock. The order never enters the words. The formats are words.
    //   - OnWall: the set's records with a place on the wall (CommonSlotsRule.HasWallPlace, the one reader).
    public static class GalleryFilterRule
    {
        public const string Story = "story", Oldest = "oldest", Newest = "newest";

        // A Timeline needs this many dated records (MD-05)
        public const int TimelineMin = 3;

        // A kind filter needs this many kinds (MD-05)
        public const int KindsMin = 2;

        public static List<(string Kind, int Count)> Kinds(MediaSet set, IReadOnlyList<string> kindsOrder) => MediaKindsRule.Counts(set, kindsOrder);

        public static bool ShowsKindFilter(MediaSet set) => MediaKindsRule.Counts(set, null).Count >= KindsMin;

        public static bool HasTimeline(MediaSet set, TimeRule time) =>
            (set?.Items ?? new List<MediaRecord>()).Count(r => r != null && MediaWhenRule.Date(r, time) != "") >= TimelineMin;

        // The set's records the filter lets through, in the filter's order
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

        // Does the record fit the period (null = all time: every record, dated or not)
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

        // The record is tagged with the era, or its own date (its `when`) lies in it
        private static bool InEra(MediaRecord record, string eraKey, TimeRule time)
        {
            var era = EraRule.Find(time.Eras, eraKey);
            if (era != null && (record?.when ?? new List<TimeTag>()).Any(t => t != null && t.era == eraKey)) return true;
            var date = ParseDate.Read(MediaWhenRule.Depicts(record, time), time.NowYear);
            return era != null && date != null && EraRule.SpanOf(era, time.NowYear).Holds(date.Value.Y);
        }

        // The Field-button's words. leadFormat {0} = the kind's word, {1} = the count; dockFormat {0} = the period's words or allTime,
        // {1} = the records on the wall
        public static (string Lead, string After) Summary(string leadFormat, string kindWord, int count, string periodWords, bool inDock,
            string dockFormat, string allTime, int onWall)
        {
            string lead = string.Format(leadFormat ?? "{0} {1}", kindWord ?? "", count);
            string period = periodWords ?? "";
            if (!inDock) return (lead, period);
            return (lead, string.Format(dockFormat ?? "{0} {1}", period.Length > 0 ? period : allTime ?? "", onWall));
        }

        public static int OnWall(MediaSet set) => (set?.Items ?? new List<MediaRecord>()).Count(CommonSlotsRule.HasWallPlace);

        // No kind and no period: the Field-button's «chosen» ring is off (U-MD4b)
        public static bool IsAll(GalleryFilter filter) => filter == null || (string.IsNullOrEmpty(filter.Kind) && filter.Period == null);

        private static bool Dated(MediaRecord r, TimeRule time, int nowYear) => DepictsRule.Of(MediaWhenRule.Source(r, time), nowYear)?.Span != null;
    }
}
