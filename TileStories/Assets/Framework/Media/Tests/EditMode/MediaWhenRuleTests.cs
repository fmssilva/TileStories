using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // MediaWhenRule (MD-348, 281): a record's date is read from its `when` through the Time domain (stop, year or span, moment), else
    // proposed by WallTime's DepictsRule from the caption, name, credit; the head's date part joins date · now · length.
    [Category("Media")]
    public class MediaWhenRuleTests
    {
        private static TimeRule Time(List<TermEntry> eras = null)
        {
            var years = new TimeAxisDefinition
            {
                id = "years", kind = TimeAxisKinds.Years, home = "today",
                stops = new List<TimeStop> { new TimeStop { id = "s1755", date = "1755" }, new TimeStop { id = "today", date = "today" } },
                highlights = new List<TimeHighlight> { new TimeHighlight { id = "hl_quake", span = new List<string> { "1755", "1758" } } },
            };
            return new TimeRule(new WallTimeDefinition { axes = new List<TimeAxisDefinition> { years } }, 2026, eras);
        }

        private static MediaRecord With(TimeTag tag, string kind = MediaRecordKinds.Picture) =>
            new MediaRecord { id = "m_a_1", kind = kind, when = tag == null ? new List<TimeTag>() : new List<TimeTag> { tag } };

        [Test]
        public void ASpan_ParsesAsASpan_AndWritesFromTo()
        {
            var d = DepictsRule.Of(new DepictsSource("m_a_1", "picture", "", "", "", "1580-1600"), 2026);
            Assert.IsNotNull(d?.Span, "ParseDate reads «1580-1600»");
            Assert.AreEqual((1580d, 1600d), (d.Value.Span.Value.Lo, d.Value.Span.Value.Hi), "as a span");
            Assert.AreEqual("1580-1600", MediaWhenRule.Date(With(new TimeTag { axis = "years", from = "1580", to = "1600" }), Time()));
        }

        [Test]
        public void AYear_AStop_AndAMoment_EachReadThroughTime()
        {
            var time = Time();
            Assert.AreEqual("1662", MediaWhenRule.Depicts(With(new TimeTag { axis = "years", from = "1662", to = "1662" }), time), "from = to: one year");
            Assert.AreEqual("1755", MediaWhenRule.Depicts(With(new TimeTag { stops = { "s1755" } }), time), "axis \"\" = the Years axis");
            Assert.AreEqual("1755-1758", MediaWhenRule.Depicts(With(new TimeTag { zoom = "hl_quake", stops = { "z0940" } }), time), "a moment = its highlight's span");
            Assert.AreEqual("", MediaWhenRule.Depicts(With(new TimeTag { zoom = "hl_gone" }), time), "an unknown moment: none");
            Assert.AreEqual("", MediaWhenRule.Depicts(With(null), time));
        }

        [Test]
        public void NoWhen_IsProposedFromTheCaption_ThenTheName_ThenTheCredit()
        {
            var r = With(null);
            r.caption = new List<ScopeCell> { new ScopeCell("en", "The square c. 1750, before the quake") };
            r.name = "Square 1900";
            var src = MediaWhenRule.Source(r, Time());
            Assert.AreEqual(("", "The square c. 1750, before the quake"), (src.Depicts, src.Caption));
            Assert.AreEqual("c. 1750", MediaWhenRule.Date(r, Time()));
            r.caption.Clear();
            Assert.AreEqual("1900", MediaWhenRule.Date(r, Time()), "the name next");
        }

        [Test]
        public void TheHeadDate_JoinsDate_Now_AndLength()
        {
            var time = Time();
            var video = With(new TimeTag { stops = { "today" } }, MediaRecordKinds.Video);
            video.length = 55;
            Assert.AreEqual("today · 0:55", MediaWhenRule.HeadDate(video, time));
            var then = With(new TimeTag { axis = "years", from = "1750", to = "1750" });
            then.then_now.now = "wall";
            Assert.AreEqual("1750 · today", MediaWhenRule.HeadDate(then, time));
            var now = new MediaRecord { id = "m_now_1", when = { new TimeTag { from = "1900" } } };
            then.then_now.now = "m_now_1";
            Assert.AreEqual("1750 · 1900", MediaWhenRule.HeadDate(then, time, new[] { then, now }), "another record's date");
            Assert.AreEqual("", MediaWhenRule.HeadDate(With(null), time));
        }

        [Test]
        public void AnEraTag_ReadsAsItsSpan_AnOpenEndIsTheOtherEnd_OrThisYear()
        {
            var time = Time(new List<TermEntry>
            {
                new TermEntry { key = "er_mid", from = "1495", to = "1580" },
                new TermEntry { key = "er_early", to = "1495" },
                new TermEntry { key = "er_late", from = "1755" },
            });
            Assert.AreEqual("1495-1580", MediaWhenRule.Date(With(new TimeTag { era = "er_mid" }), time));
            Assert.AreEqual("1495", MediaWhenRule.Date(With(new TimeTag { era = "er_early" }), time), "no start: its end alone");
            Assert.AreEqual("1755-2026", MediaWhenRule.Date(With(new TimeTag { era = "er_late" }), time), "no end: the era runs on to this year");
            Assert.AreEqual("", MediaWhenRule.Depicts(With(new TimeTag { era = "er_gone" }), time), "an era the wall lacks: none");
            Assert.AreEqual("", MediaWhenRule.Depicts(With(new TimeTag { era = "er_mid" }), null), "no time: none");
        }

        [Test]
        public void AStopOrSpanWithNoAxis_IsReadOnTheYearsAxis_ByTimeTagRule_NoCopyIsMade()
        {
            var time = Time();
            var r = With(new TimeTag { stops = { "s1755" } });
            Assert.AreEqual("1755", MediaWhenRule.Depicts(r, time));
            Assert.AreEqual("", r.when[0].axis, "the record is never written");
            Assert.AreEqual("", MediaWhenRule.Depicts(r, null), "no Time: nothing to read it as");
        }
    }
}
