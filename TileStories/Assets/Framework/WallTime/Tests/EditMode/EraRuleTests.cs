using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // EraRule (U-TI-ERA; Lab src/card/terms.js termEraOf): the era a year falls in (from inclusive, to exclusive, "" open), the eras over
    // a set of years, an era's span and names, and the problems the build reports, on the Lab's five eras.
    [Category("WallTime")]
    public class EraRuleTests
    {
        private const int Now = LabWallTimeFixture.NowYear;
        private static readonly List<TermEntry> Lab = LabWallTimeFixture.Eras();

        [TestCase(1000, "er_medieval", TestName = "AnOpenStart_HoldsEveryEarlierYear")]
        [TestCase(1494, "er_medieval", TestName = "OneYearBeforeAnEraStarts_IsTheEarlier")]
        [TestCase(1495, "er_manueline", TestName = "TheStartYear_IsInsideTheEra_FromInclusive")]
        [TestCase(1579, "er_manueline", TestName = "OneYearBeforeTheEnd_IsStillInside")]
        [TestCase(1580, "er_philippine", TestName = "TheEndYear_IsOutsideTheEra_ToExclusive")]
        [TestCase(1754, "er_baroque", TestName = "TheYearBeforeTheQuake_IsBaroque")]
        [TestCase(1755, "er_pombaline", TestName = "TheQuakeYear_IsPombaline")]
        [TestCase(2026, "er_pombaline", TestName = "AnOpenEnd_HoldsEveryLaterYear")]
        public void Of_ReadsFromInclusive_ToExclusive_AndOpenEnds(double year, string key) =>
            Assert.AreEqual(key, EraRule.Of(Lab, year, Now)?.key);

        [Test]
        public void Of_NoEras_ANaNYear_OrAGap_IsNull()
        {
            Assert.IsNull(EraRule.Of(null, 1600, Now));
            Assert.IsNull(EraRule.Of(Lab, double.NaN, Now));
            var gap = new List<TermEntry> { LabWallTimeFixture.Era("a", "A", "A", "", "1500", "1600"), LabWallTimeFixture.Era("b", "B", "B", "", "1700", "1800") };
            Assert.IsNull(EraRule.Of(gap, 1650, Now), "a gap between two eras is no era");
        }

        [Test]
        public void OfYears_GivesEachEraOnce_InTheErasOrder()
        {
            var found = EraRule.OfYears(Lab, new double[] { 1700, 1600, 1520, 1700, 1521 }, Now);
            CollectionAssert.AreEqual(new[] { "er_manueline", "er_philippine", "er_baroque" }, found.Select(e => e.key).ToArray());
            Assert.IsEmpty(EraRule.OfYears(Lab, new double[0], Now));
            Assert.IsEmpty(EraRule.OfYears(null, new double[] { 1600 }, Now));
            Assert.IsEmpty(EraRule.OfYears(Lab, null, Now));
        }

        [Test]
        public void ATermThatIsNoEra_OrHasNoKey_IsLeftOut()
        {
            var terms = new List<TermEntry> { new TermEntry { key = "x", kind = "person" }, new TermEntry { key = "", kind = TermKinds.Era }, null };
            terms.AddRange(Lab);
            Assert.AreEqual(5, EraRule.Eras(terms).Count);
            Assert.IsNull(EraRule.Find(terms, "x"));
            Assert.IsNull(EraRule.Find(terms, ""));
        }

        [Test]
        public void TheSpan_ReadsEachEnd_AnUnreadableOneIsOpen()
        {
            var open = EraRule.SpanOf(Lab[4], Now);
            Assert.AreEqual(((double?)1755d, (double?)null), (open.From, open.To));
            var odd = EraRule.SpanOf(LabWallTimeFixture.Era("c", "C", "C", "", "soon", "1900"), Now);
            Assert.AreEqual(((double?)null, (double?)1900d), (odd.From, odd.To));
            var today = EraRule.SpanOf(LabWallTimeFixture.Era("t", "T", "T", "", "1900", "today"), Now);
            Assert.AreEqual(Now, today.To, "today reads as this year");
        }

        [Test]
        public void TheNames_AreTheLanguages_AndTheShortFallsBackToTheName()
        {
            Assert.AreEqual(("Manueline", "Manuelino"), (EraRule.Name(Lab[1], "en"), EraRule.Name(Lab[1], "pt")));
            Assert.AreEqual("Manu.", EraRule.ShortName(Lab[1], "en"));
            Assert.AreEqual("Baroque", EraRule.ShortName(Lab[3], "en"), "no short: the name is used");
            Assert.AreEqual("", EraRule.Name(Lab[3], "fr"), "no fallback across languages");
        }

        [Test]
        public void TheLabsFiveEras_HaveNoProblem()
        {
            Assert.AreEqual(5, Lab.Count);
            CollectionAssert.IsEmpty(EraRule.Problems(Lab, LabWallTimeFixture.Languages, Now));
        }

        [Test]
        public void Problems_NameADuplicateKey_ABadBound_AnEndBeforeItsStart_AMissingName_AndAnOverlap()
        {
            var terms = new List<TermEntry>
            {
                LabWallTimeFixture.Era("a", "A", "A", "", "1500", "1600"),
                LabWallTimeFixture.Era("a", "A2", "A2", "", "1700", "1800"),
                LabWallTimeFixture.Era("b", "B", "", "", "soon", "1900"),
                LabWallTimeFixture.Era("c", "C", "C", "", "1900", "1850"),
                LabWallTimeFixture.Era("d", "D", "D", "", "1550", "1650"),
            };
            var p = EraRule.Problems(terms, LabWallTimeFixture.Languages, Now);
            Assert.IsTrue(p.Any(l => l.Contains("the key a is used twice")), string.Join("|", p));
            Assert.IsTrue(p.Any(l => l.Contains("no name in pt")));
            Assert.IsTrue(p.Any(l => l.Contains("From does not read as a date (soon)")));
            Assert.IsTrue(p.Any(l => l.Contains("To is not after From")));
            Assert.IsTrue(p.Any(l => l.Contains("A and D: the two share years")), "1500-1600 and 1550-1650 overlap, named by their names");
        }

        [Test]
        public void TwoErasThatMeet_AtAYear_DoNotOverlap()
        {
            var terms = new List<TermEntry> { LabWallTimeFixture.Era("a", "A", "A", "", "1500", "1600"), LabWallTimeFixture.Era("b", "B", "B", "", "1600", "1700") };
            CollectionAssert.IsEmpty(EraRule.Problems(terms, LabWallTimeFixture.Languages, Now), "to is exclusive");
        }

        [Test]
        public void TheWallsTimeRule_Problems_IncludeTheErasProblems()
        {
            var time = new TimeRule(LabWallTimeFixture.Definition(), Now, new List<TermEntry> { LabWallTimeFixture.Era("a", "A", "A", "", "1600", "1500") });
            Assert.IsTrue(TimeValidator.Problems(time, LabWallTimeFixture.Languages).Any(l => l.Contains("To is not after From")));
            Assert.IsFalse(TimeValidator.Problems(LabWallTimeFixture.Rule(), LabWallTimeFixture.Languages).Any(l => l.StartsWith("Eras")), "the Lab's eras are clean");
        }
    }
}
