using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The one date parser (ParseDate.Read). Ports tests/test14f.js [parse] (the Lab's check also owns test13i's [sort] date clause,
    // which repeats it: dropped there, PORT_MAP.md).
    [Category("WallTime")]
    public class WallTimeParseDateTests
    {
        private const int Now = LabWallTimeFixture.NowYear;

        // Lab test14f [parse] "c. 1500" 1475-1525 (approx), "1580s" 1580-1589, "1755" itself, "1495-1505" a span
        [Test]
        public void About_ReadsTheFixedApproxYearsEitherSide()
        {
            var d = ParseDate.Read("c. 1500", Now).Value;
            Assert.AreEqual(1500 - TimeFixedRules.ApproxYears, d.Lo);
            Assert.AreEqual(1500 + TimeFixedRules.ApproxYears, d.Hi);
            Assert.AreEqual(1500, d.Y);
            Assert.IsTrue(d.Approx);
        }

        // Lab test14f [parse] (same check): a decade, a single year, a span
        [Test]
        public void Decade_SingleYear_AndSpan_ReadTheirYears()
        {
            var decade = ParseDate.Read("1580s", Now).Value;
            Assert.AreEqual((1580.0, 1589.0, 1584.5), (decade.Lo, decade.Hi, decade.Y));
            var single = ParseDate.Read("1755", Now).Value;
            Assert.AreEqual((1755.0, 1755.0, false), (single.Lo, single.Hi, single.Approx));
            var span = ParseDate.Read("1495-1505", Now).Value;
            Assert.AreEqual((1495.0, 1505.0, 1500.0, true), (span.Lo, span.Hi, span.Y, span.Approx));
        }

        // Lab test14f [parse] "today" (and Hoje) is this year and now; no year, null
        [Test]
        public void Today_IsNowInEveryLanguage_AndNoYearIsNull()
        {
            var today = ParseDate.Read("today", Now).Value;
            Assert.IsTrue(today.Now);
            Assert.AreEqual(Now, today.Y);
            Assert.IsTrue(ParseDate.Read("Hoje", Now).Value.Now);
            Assert.IsNull(ParseDate.Read("soon", Now));
        }
    }
}
