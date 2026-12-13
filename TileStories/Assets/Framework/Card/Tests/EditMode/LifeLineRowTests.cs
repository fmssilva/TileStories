using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Services;
using TileStories.Data;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // Quick Facts' «Its life» row (DC-307, LifeLineRowRule) on the Lab wall's time: the dots and their words from the place's
    // years, hidden when the block hides it, on a wall without years and for a place with no life to draw; a dot's tap lands on its
    // year's spot of the years axis.
    [Category("Card")]
    public class LifeLineRowTests
    {
        private TimeRule _time;

        [SetUp]
        public void Build() => _time = LabWallTimeFixture.Rule();

        // The card's words, as a word table would give them in English
        private static string Word(string key) =>
            key == CardStrings.Keys.TimeLifeBuilt ? "built {0}" : key == CardStrings.Keys.TimeLifeFall ? "lost {0}" : key == CardStrings.Keys.TimeLifeToday ? "today" : key;

        [Test]
        public void ThePalace_BuiltLostToday_InOrder_WithTheirWords()
        {
            var place = new PlaceTimeFacts("ribeira_palace", new[] { 1580, 1500 }, 1755, "gone", 4, 5);
            var dots = LifeLineRowRule.Dots(true, _time, place, Word);
            CollectionAssert.AreEqual(new[] { LifeLineKind.Built, LifeLineKind.Fall, LifeLineKind.Today }, dots.Select(d => d.Kind));
            CollectionAssert.AreEqual(new[] { "built 1500", "lost 1755", "today" }, dots.Select(d => d.Words), "the first Built year, its own Lost year");
            Assert.AreEqual(LabWallTimeFixture.NowYear, dots[2].Year, "today is this year");
        }

        [Test]
        public void GoneToday_WithNoLostYear_TheWallsEventYearIsProposed()
        {
            var dots = LifeLineRowRule.Dots(true, _time, LabWallTimeFixture.Place("arched_gate"), Word);
            CollectionAssert.AreEqual(new[] { "built 1520", "lost 1755", "today" }, dots.Select(d => d.Words));
        }

        [Test]
        public void Hidden_WhenTheBlockHidesIt_WithNoYearsAxis_OrWithNoLifeToDraw()
        {
            var palace = LabWallTimeFixture.Place("ribeira_palace");
            Assert.IsEmpty(LifeLineRowRule.Dots(false, _time, palace, Word), "Its Life Line: Hidden");
            Assert.IsEmpty(LifeLineRowRule.Dots(true, null, palace, Word), "a wall without time");
            Assert.IsEmpty(LifeLineRowRule.Dots(true, new TimeRule(new WallTimeDefinition(), LabWallTimeFixture.NowYear), palace, Word), "a wall with no years axis");
            Assert.IsEmpty(LifeLineRowRule.Dots(true, _time, LabWallTimeFixture.Place("arcaded_house"), Word), "no Built, no Lost: today alone is no line");
        }

        [Test]
        public void ADotsTap_LandsOnItsYearsSpotOfTheYearsAxis()
        {
            var dots = LifeLineRowRule.Dots(true, _time, new PlaceTimeFacts("p", new[] { 1500 }, 1755, "gone", -1, 0), Word);
            var years = _time.YearsAxis;
            Assert.AreEqual(TimeRule.StopIndex(years, "y1500"), LifeLineRowRule.TargetOf(_time, dots[0]), 1e-6, "built 1500: the c. 1500 stop");
            Assert.AreEqual(TimeRule.StopIndex(years, "quake"), LifeLineRowRule.TargetOf(_time, dots[1]), 1e-6, "lost 1755: the quake");
            Assert.AreEqual(TimeRule.StopIndex(years, "today"), LifeLineRowRule.TargetOf(_time, dots[2]), 1e-6, "today: the last stop");
        }

        // One tap, one move: a dot's tap is one SetTime by the card and Changed is told once; the card's chip follows the clock and
        // never writes it back (no re-fire, a rebind included); its x is one move home
        [Test]
        public void ADotsTap_IsOneMove_TheChipFollows_NeverWritesTheClock()
        {
            var state = new TimeState(_time, LabWallTimeFixture.Clock);
            var moves = new List<TimeMoved>();
            state.Changed += moves.Add;
            var chip = new CardTimeChip();
            var stack = new BlockStackView(new VisualElement(), new VisualElement(), BlockRegistry.Shared);
            var strings = new CardStrings(null, "en");
            chip.Bind(stack, state, strings);
            Assert.IsEmpty(moves, "binding the chip reads the clock, never moves it");

            var built = LifeLineRowRule.Dots(true, _time, new PlaceTimeFacts("p", new[] { 1500 }, 1755, "gone", -1, 0), Word)[0];
            Assert.IsTrue(state.SetTime(_time.YearsId, LifeLineRowRule.TargetOf(_time, built), TimeMover.Card));
            Assert.AreEqual(1, moves.Count, "one tap, one Changed");
            Assert.IsTrue(chip.IsShown, "the chip follows: the wall is away");
            chip.Bind(stack, state, strings);
            Assert.AreEqual(1, moves.Count, "a rebind of the card moves nothing");

            chip.GoHome();
            Assert.AreEqual(2, moves.Count, "its x: one move home");
            Assert.IsFalse(chip.IsShown);
        }
    }
}
