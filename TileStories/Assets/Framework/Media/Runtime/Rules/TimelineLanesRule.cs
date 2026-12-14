using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.WallTime;

namespace TileStories.Media
{
    // One lane of the Timeline: a Years stop and the records that fit it
    public sealed class TimelineLane
    {
        public string StopId = "";

        // The stop's date words (the name for «today»)
        public string Label = "";

        // The stop's name, in the visitor's words
        public string Name = "";
        public List<MediaRecord> Items = new List<MediaRecord>();
    }

    // The Timeline's lanes (MD-06, 327, 333, 348, 600), pure. The lanes are the Years axis's visible stops that at least one record of the
    // set fits (PeriodBarRule.Points: the one stop list). A lane's items are the records that fit the stop (GalleryFilterRule.Fits over
    // the record's `when`), in GalleryOrderRule's order; a record that fits two stops (a span) sits in both. The «· N» count is the skin's.
    // Lanes are stops, never eras (md-11).
    public static class TimelineLanesRule
    {
        public static List<TimelineLane> Lanes(MediaSet set, TimeRule time, string audience, string length, int nowYear, string language)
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
            return lanes;
        }
    }
}
