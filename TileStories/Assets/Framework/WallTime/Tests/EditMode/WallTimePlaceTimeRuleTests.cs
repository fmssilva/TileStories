using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // A place through time (PlaceTimeRule). Ports tests/test14f.js [place] and tests/test14n.js [card] (the life line).
    [Category("WallTime")]
    public class WallTimePlaceTimeRuleTests
    {
        private TimeRule _time;

        [SetUp]
        public void Build() => _time = LabWallTimeFixture.Rule();

        private PlaceTimeState StateOf(string id, double year) => PlaceTimeRule.At(_time, LabWallTimeFixture.Place(id), year).State;

        // Lab test14f [place] before its first Built year a place waits (the Domed church, built 1700, at 1600); built, it stands
        [Test]
        public void BeforeItsFirstBuiltYear_ItWaits_ThenItStands()
        {
            Assert.AreEqual(PlaceTimeState.Before, StateOf("domed_church", 1600));
            Assert.AreEqual(PlaceTimeState.Standing, StateOf("domed_church", 1700));
            Assert.AreEqual(PlaceTimeState.Standing, StateOf("castle_hill", 1147));
            Assert.AreEqual(PlaceTimeState.Before, StateOf("ribeira_palace", 1147));
        }

        // Lab test14f [place] the palace (Today: Gone): struck at 1755 (its condition), gone after (its Lost year proposed: the
        // scene's, 1755); a place with no Built year stands in 1100
        [Test]
        public void GoneToday_StruckAtTheEventYear_GoneAfter_LostYearProposed()
        {
            double eventYear = _time.EventYear().Value;
            Assert.AreEqual(PlaceTimeState.Struck, StateOf("ribeira_palace", eventYear));
            Assert.AreEqual(PlaceTimeState.Gone, StateOf("ribeira_palace", 1758));
            var lost = PlaceTimeRule.Lost(_time, LabWallTimeFixture.Place("ribeira_palace")).Value;
            Assert.AreEqual((eventYear, true), (lost.Year, lost.Proposed));
            Assert.AreEqual(PlaceTimeState.Standing, StateOf("arcaded_house", 1100));
            Assert.AreEqual(PlaceTimeState.Standing, StateOf("hilltop_convent", 1758));
        }

        // Lab test14f [place] its own Lost year wins: Lost 1760 keeps the palace struck in 1758 and gone in 1761
        [Test]
        public void ItsOwnLostYear_WinsOverTheProposedOne()
        {
            var palace = LabWallTimeFixture.Place("ribeira_palace");
            var lost1760 = new PlaceTimeFacts(palace.Id, palace.BuiltYears, 1760, palace.TodayState, palace.ConditionStep, palace.ConditionSteps);
            Assert.AreEqual(PlaceTimeState.Struck, PlaceTimeRule.At(_time, lost1760, 1758).State);
            Assert.AreEqual(PlaceTimeState.Gone, PlaceTimeRule.At(_time, lost1760, 1761).State);
        }

        // Lab test14n [card] the palace's life line: built (its first Built year), lost 1755, today (its state)
        [Test]
        public void LifeLine_Built_Fall_Today()
        {
            var palace = LabWallTimeFixture.Place("ribeira_palace");
            var dots = PlaceTimeRule.LifeLine(_time, palace).Dots;
            CollectionAssert.AreEqual(new[] { LifeLineKind.Built, LifeLineKind.Fall, LifeLineKind.Today }, dots.Select(d => d.Kind));
            Assert.AreEqual(palace.BuiltYears.Min(), dots[0].Year);
            Assert.AreEqual(1755, dots[1].Year);
            Assert.AreEqual(LabWallTimeFixture.NowYear, dots[2].Year);
            Assert.AreEqual(palace.TodayState, dots[2].State);
            Assert.IsNotEmpty(dots[2].State);
        }
    }
}
