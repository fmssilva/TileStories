using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The one When picker (TimeTagPicker, MD-348): a stop, a year or span and a moment each give their TimeTag on the Lab wall's Years
    // axis (LabWallTimeFixture), and the picker shows names and dates, never ids
    [Category("WallTime")]
    public class TimeTagPickerTests
    {
        private static TimeRule Time() => new TimeRule(LabWallTimeFixture.Definition(), LabWallTimeFixture.NowYear);

        [Test]
        public void AStop_AYearOrSpan_AndAMoment_EachGiveTheirTag()
        {
            var time = Time();
            var stop = TimeTagPicker.ForStop(time, "quake");
            Assert.AreEqual(("years", "quake"), (stop.axis, stop.stops.Single()));
            Assert.AreEqual(TimeTagPicker.Stop, TimeTagPicker.ModeOf(stop));

            var span = TimeTagPicker.ForYears(time, " 1755 ", "1758");
            Assert.AreEqual(("years", "1755", "1758"), (span.axis, span.from, span.to), "trimmed, on the Years axis");
            Assert.AreEqual(TimeTagPicker.Years, TimeTagPicker.ModeOf(span));

            var moment = TimeTagPicker.ForMoment(time.Highlight("hl_quake"));
            Assert.AreEqual("hl_quake", moment.zoom);
            Assert.AreEqual(TimeTagPicker.Moment, TimeTagPicker.ModeOf(moment));
            Assert.AreEqual(TimeTagPicker.NotSaid, TimeTagPicker.ModeOf(new TimeTag()), "an empty tag is not said");
        }

        [Test]
        public void AnEra_GivesItsTag_ShownByItsName_InTheWalls_Eras()
        {
            var time = LabWallTimeFixture.Rule();
            var era = TimeTagPicker.ForEra(time, "er_baroque");
            Assert.AreEqual(("years", "er_baroque"), (era.axis, era.era));
            Assert.AreEqual(TimeTagPicker.Era, TimeTagPicker.ModeOf(era));
            var (keys, names) = TimeTagPicker.Eras(time, "pt");
            CollectionAssert.AreEqual(new[] { "er_medieval", "er_manueline", "er_philippine", "er_baroque", "er_pombaline" }, keys);
            Assert.AreEqual("Barroco", names[keys.IndexOf("er_baroque")], "the language's name, never the key");
            Assert.AreEqual("Baroque", TimeTagPicker.Words(time, new List<TimeTag> { era }, "en", "expert"));
            CollectionAssert.Contains(TimeTagPicker.Modes, TimeTagPicker.Era);
            Assert.AreEqual(TimeTagPicker.Modes.Length, TimeTagPicker.ModeWords.Length, "a word for each mode");
            Assert.IsEmpty(TimeTagPicker.Eras(null, "en").Keys, "no wall time: none");
        }

        [Test]
        public void ThePicker_ShowsNamesAndDates_NeverIds()
        {
            var time = Time();
            var (keys, names) = TimeTagPicker.Stops(time, "en", "expert");
            Assert.AreEqual(7, keys.Count, "every stop of the Years axis");
            Assert.AreEqual("1755  The earthquake", names[keys.IndexOf("quake")]);
            var (moments, momentNames) = TimeTagPicker.Moments(time, "en", "expert");
            Assert.AreEqual("The earthquake", momentNames[moments.IndexOf("hl_quake")]);

            var tags = new List<TimeTag> { TimeTagPicker.ForStop(time, "quake") };
            Assert.AreEqual("1755", TimeTagPicker.Words(time, tags, "en", "expert"));
            Assert.AreEqual("1500 to 1755", TimeTagPicker.Words(time, new List<TimeTag> { TimeTagPicker.ForYears(time, "1500", "1755") }, "en", "expert"));
            Assert.AreEqual("The earthquake (1755)", TimeTagPicker.Words(time, new List<TimeTag> { TimeTagPicker.ForMoment(time.Highlight("hl_quake")) }, "en", "expert"));
            foreach (string id in new[] { "quake", "hl_quake", "y1147" })
                Assert.IsFalse(names.Concat(momentNames).Any(n => n.Split(' ').Contains(id)), "never an id: " + id);
        }

        [Test]
        public void ANewYear_StartsAtTheHomeStopsDate()
        {
            Assert.AreEqual("c. 1700", TimeTagPicker.StartYear(Time()), "the Lab wall rests at As painted, c. 1700");
            Assert.AreEqual("2026", TimeTagPicker.StartYear(new TimeRule(new WallTimeDefinition(), 2026)), "no axis: this year");
        }
    }
}
