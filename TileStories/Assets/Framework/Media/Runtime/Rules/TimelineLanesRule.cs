// The Timeline's lanes: Years stops with their records, Undated last.
// The Timeline's lanes (MD-06, 327, 333, 348, 600), pure: the Years stops a record fits (PeriodBarRule.Points, never eras), each with the records that fit it (GalleryFilterRule.Fits; a span sits in each) in GalleryOrderRule's order; Label = the stop's date words (the name for «today»), Name = its name.
// Records with no date (MediaWhenRule.Date empty) close the list in a last lane, Undated (StopId empty, M1, MD-449), only beside a dated lane.
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.WallTime;

namespace TileStories.Media
{
    public sealed class TimelineLane
    {
        public string StopId = "";

        public string Label = "";

        public string Name = "";
        public List<MediaRecord> Items = new List<MediaRecord>();
    }

    public static class TimelineLanesRule
    {
        public const string UndatedId = "";

        public static List<TimelineLane> Lanes(MediaSet set, TimeRule time, string audience, string length, int nowYear, string language, string undatedWord = "")
        {
            var lanes = new List<TimelineLane>();
            var axis = time?.YearsAxis;
            if (axis == null) return lanes;
            foreach (var stop in PeriodBarRule.Points(set, time, audience, length))
            {
                var tag = PeriodBarRule.Stop(axis.id, stop.id);
                var fits = set.Items.Where(r => r != null && GalleryFilterRule.Fits(r, tag, time)).ToList();
                lanes.Add(new TimelineLane
                {
                    StopId = stop.id,
                    Label = TimeControlRule.TickWord(time, stop, language, audience),
                    Name = TimeWords.Name(stop.name, language, audience),
                    Items = GalleryOrderRule.ByDate(fits, r => MediaWhenRule.Source(r, time), nowYear),
                });
            }
            if (lanes.Count == 0) return lanes;
            var undated = set.Items.Where(r => r != null && MediaWhenRule.Date(r, time) == "").ToList();
            if (undated.Count > 0)
                lanes.Add(new TimelineLane { StopId = UndatedId, Label = undatedWord ?? "", Name = "", Items = undated });
            return lanes;
        }
    }
}
