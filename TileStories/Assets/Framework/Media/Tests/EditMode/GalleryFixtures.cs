using System.Collections.Generic;
using TileStories.Data;
using TileStories.Media;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The gallery tests' shared set and time (U-MD4a): a Years axis (1700 · 1755 · 1900 · today) with the quake moment on 1755-1758 (two
    // zoom stops), and five records: m1 a photo at the 1755 stop; m2 a video over 1700-1760; m3 an animation with no `when`; m4 a picture
    // with a «now»; m5 a 3D model at the quake's 09:40 moment
    internal static class GalleryFixtures
    {
        public const string Years = "years", Quake = "h_quake", Z0940 = "z0940", Z1000 = "z1000";

        public static TimeRule Time()
        {
            var axis = new TimeAxisDefinition
            {
                id = Years, kind = TimeAxisKinds.Years, home = "today",
                stops = new List<TimeStop>
                {
                    new TimeStop { id = "s1700", date = "1700", imp = 3 }, new TimeStop { id = "s1755", date = "1755", imp = 1 },
                    new TimeStop { id = "s1900", date = "1900", imp = 2 }, new TimeStop { id = "today", date = "today", imp = 1 },
                },
                highlights = new List<TimeHighlight>
                {
                    new TimeHighlight
                    {
                        id = Quake, span = new List<string> { "1755", "1758" },
                        zoom = new TimeZoom { stops = new List<TimeZoomStop> { new TimeZoomStop { id = Z0940 }, new TimeZoomStop { id = Z1000 } } },
                    },
                },
            };
            return new TimeRule(new WallTimeDefinition { axes = new List<TimeAxisDefinition> { axis } }, 2026, Eras());
        }

        public const string Before = "er_before", After = "er_after";

        // Two eras that meet at the quake year: before 1755 (to exclusive) and from 1755
        public static List<TermEntry> Eras() => new List<TermEntry>
        {
            new TermEntry { key = Before, to = "1755" },
            new TermEntry { key = After, from = "1755" },
        };

        public static MediaSet Set() => new MediaSet("poi:p", new List<MediaRecord>
        {
            new MediaRecord { id = "m1", kind = MediaRecordKinds.Picture, when = { new TimeTag { stops = { "s1755" } } } },
            new MediaRecord { id = "m2", kind = MediaRecordKinds.Video, when = { new TimeTag { from = "1700", to = "1760" } } },
            new MediaRecord { id = "m3", kind = MediaRecordKinds.Animation },
            new MediaRecord { id = "m4", kind = MediaRecordKinds.Picture, then_now = { now = "wall" } },
            new MediaRecord { id = "m5", kind = MediaRecordKinds.Model, when = { new TimeTag { zoom = Quake, stops = { Z0940 } } } },
        });

        public static TimeTag Stop(string id) => PeriodBarRule.Stop(Years, id);
        public static TimeTag Moment(string zoomStop) => PeriodBarRule.Moment(Quake, zoomStop);
    }
}
