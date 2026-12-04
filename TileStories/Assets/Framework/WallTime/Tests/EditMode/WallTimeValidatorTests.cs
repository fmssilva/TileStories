using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The build's check of the wall's time (TimeValidator) and the Depicts label check. Ports tests/test14f.js [problems] (its act
    // clauses are Stories', PORT_MAP.md), tests/test14f.js [depicts] (the label check) and the pure clause of the browser check
    // tests/test14z.js [looks] (a second Day axis).
    [Category("WallTime")]
    public class WallTimeValidatorTests
    {
        private TimeRule _time;

        [SetUp]
        public void Build() => _time = LabWallTimeFixture.Rule();

        private List<string> Problems() =>
            TimeValidator.Problems(_time, LabWallTimeFixture.Languages, LabWallTimeFixture.TodayLabels(), LabWallTimeFixture.Media());

        // Lab test14f [problems] the real wall's time is clean (its axes, every Today label; the scene's acts are Stories')
        [Test]
        public void TheLabWall_IsClean()
        {
            CollectionAssert.IsEmpty(Problems());
        }

        // Lab test14f [problems] a stop out of time order is a problem (the act clauses of this check go to Stories)
        [Test]
        public void StopOutOfTimeOrder_IsAProblem()
        {
            _time.Axis(LabWallTimeFixture.YearsId).stops[0].date = "1800";
            var problems = Problems();
            Assert.AreEqual(1, problems.Count(p => p.Contains("out of time order")), string.Join("\n", problems));
        }

        // Lab test14f [depicts] the label check: an After labelled Today that depicts 1757 is a problem; today's photo is none
        [Test]
        public void TodayLabel_OnAPictureOf1757_IsAProblem_TodaysPhotoIsNone()
        {
            var ruins = new List<BeforeAfterLabel> { new BeforeAfterLabel("the card", "b_ba", "media:paco_gallery_2", LabWallTimeFixture.T("Today", "Hoje")) };
            var bad = TimeValidator.LabelProblems(_time, ruins, LabWallTimeFixture.Media());
            Assert.AreEqual(1, bad.Count);
            StringAssert.Contains("1757", bad[0]);
            CollectionAssert.IsEmpty(TimeValidator.LabelProblems(_time, LabWallTimeFixture.TodayLabels(), LabWallTimeFixture.Media()));
        }

        // Lab test14z [looks] (its pure clause): a second Day axis is a build problem (one dial a wall)
        [Test]
        public void SecondDayAxis_IsAProblem()
        {
            var day = _time.Axis(LabWallTimeFixture.DayId);
            _time.Definition.axes.Add(new TimeAxisDefinition { id = "day2", kind = TimeAxisKinds.Day, name = day.name, home = day.home, cyclic = true, stops = day.stops });
            Assert.AreEqual(1, Problems().Count(p => p.Contains("one day, one dial")));
        }

        // The quick acts: each a Years stop, once; an empty list (every act) and the shipped wall's three are fine
        [Test]
        public void QuickActs_EachAYearsStop_Once()
        {
            CollectionAssert.IsEmpty(Problems().Where(p => p.Contains("Quick acts")), "none listed: every act");
            _time.Definition.quick_acts.AddRange(new[] { "c1700", "quake", "rebuild" });
            CollectionAssert.IsEmpty(Problems().Where(p => p.Contains("Quick acts")), "the LivingRoom wall's three");
            _time.Definition.quick_acts.AddRange(new[] { "quake", "dusk", "nowhere" });
            CollectionAssert.AreEquivalent(new[]
            {
                "The wall's time > Quick acts > quake: listed twice",
                "The wall's time > Quick acts > dusk: no stop of the Years axis",
                "The wall's time > Quick acts > nowhere: no stop of the Years axis",
            }, Problems().Where(p => p.Contains("Quick acts")).ToList(), "a Day stop is no act");
        }
    }
}
