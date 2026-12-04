using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The day's looks (DayLookRule): the blend by the Day axis, a painting pixel under a look, a glide's pace. Ports
    // tests/test14n.js [day] and the pure clause of the browser check tests/test14z.js [looks] (Dusk reads warm).
    [Category("WallTime")]
    public class WallTimeDayLookRuleTests
    {
        private TimeRule _time;

        [SetUp]
        public void Build() => _time = LabWallTimeFixture.Rule();

        // Lab test14n [day] the Day axis: dawn (its look), morning (as painted, home), dusk, night; half way from dusk to night both
        // looks at 0.5; at the morning none at any strength
        [Test]
        public void Blend_HalfWayFromDuskToNight_BothAtHalf_MorningAsPainted()
        {
            var day = _time.Axis(LabWallTimeFixture.DayId);
            CollectionAssert.AreEqual(new[] { "dawn:tod_dawn", "morning:", "dusk:tod_dusk", "night:tod_night" }, day.stops.Select(s => s.id + ":" + s.look));
            Assert.AreEqual("morning", day.home);
            var half = DayLookRule.Blend(_time, 2.5);
            Assert.AreEqual(("tod_dusk", "tod_night", 0.5, 0.5), (half.LookA, half.LookB, half.StrengthA, half.StrengthB));
            var morning = DayLookRule.Blend(_time, 1);
            Assert.AreEqual("", morning.LookA);
            Assert.IsTrue(morning.LookB == "" || morning.StrengthB == 0);
        }

        // Lab test14n [day] Night's floor: no pixel below the painting's darkest blue (or below itself where it was darker), the
        // cobalt sits on the floor, the tin white a night blue; Dawn and Dusk never darker
        [Test]
        public void NightFloor_NeverBelowTheDarkestBlue_DawnAndDuskNeverDarker()
        {
            var night = LabWallTimeFixture.Night;
            var floor = night.Floor;
            var below = new List<string>();
            // the Lab's grid: every channel in steps of 17 (16 values each)
            for (int r = 0; r <= 255; r += 17)
                for (int g = 0; g <= 255; g += 17)
                    for (int b = 0; b <= 255; b += 17)
                    {
                        var q = DayLookRule.Pixel(new double[] { r, g, b }, night, 1);
                        if (q[0] < System.Math.Min(r, floor[0]) || q[1] < System.Math.Min(g, floor[1]) || q[2] < System.Math.Min(b, floor[2]))
                            below.Add(r + "," + g + "," + b);
                    }
            CollectionAssert.IsEmpty(below);
            CollectionAssert.AreEqual(floor, DayLookRule.Pixel(new double[] { 30, 55, 130 }, night, 1));
            var white = DayLookRule.Pixel(new double[] { 255, 255, 255 }, night, 1);
            Assert.Greater(white[2], white[0]);
            Assert.Less(white[0], 140);
            foreach (var look in new[] { LabWallTimeFixture.Dawn, LabWallTimeFixture.Dusk })
                for (int v = 0; v <= 255; v += 15)
                {
                    var q = DayLookRule.Pixel(new double[] { v, v, v }, look, 1);
                    Assert.IsTrue(q.All(c => c >= v), look.Blend + " darkened grey " + v);
                }
        }

        // Lab test14n [day] a glide on the dial: under 3 light changes a second at every distance; Calm slower; Reduce Motion a cut
        // (one change, no glide)
        [Test]
        public void Glide_UnderThreeChangesASecond_CalmSlower_ReduceMotionACut()
        {
            double fastest = 0;
            for (int a = 0; a <= 3; a++)
                for (int b = 0; b <= 3; b++)
                    if (a != b) fastest = System.Math.Max(fastest, DayLookRule.GlidePlan(a, b).Hz);
            Assert.Less(fastest, DayLookRule.MaxChangesPerSecond);
            Assert.Greater(DayLookRule.GlidePlan(0, 3, calm: true).DurationSeconds, DayLookRule.GlidePlan(0, 3).DurationSeconds);
            var cut = DayLookRule.GlidePlan(0, 3, reduce: true);
            Assert.AreEqual((0.0, 1), (cut.DurationSeconds, cut.Changes));
        }

        // Lab test14z [looks] (its pure clause): Dusk reads warm (a mid grey pixel: its red over its blue by 40+); its "never darker"
        // clause repeats test14n [day], owned by NightFloor_NeverBelowTheDarkestBlue_DawnAndDuskNeverDarker
        [Test]
        public void Dusk_ReadsWarm()
        {
            var q = DayLookRule.Pixel(new double[] { 160, 160, 160 }, LabWallTimeFixture.Dusk, 1);
            Assert.GreaterOrEqual(q[0] - q[2], 40);
        }
    }
}
