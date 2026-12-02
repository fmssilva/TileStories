using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The time loupe (TimeLoupeRule). Ports tests/test14t.js [loupe] (three checks) and [changed]'s third check (the find in the
    // glass and its hold).
    [Category("WallTime")]
    public class WallTimeLoupeRuleTests
    {
        private TimeRule _time;

        [SetUp]
        public void Build() => _time = LabWallTimeFixture.Rule();

        // Lab test14t [loupe] at home the rim offers the quake, the rebuilding and today (never c. 1700, the wall's own); at today the
        // home comes back and today leaves
        [Test]
        public void Rim_OffersHomeAndPatchedStops_NeverTheWallsOwn()
        {
            CollectionAssert.AreEqual(new[] { "quake", "rebuild", "today" }, TimeLoupeRule.Stops(_time, LabWallTimeFixture.PatchedStops, "c1700"));
            CollectionAssert.AreEqual(new[] { "c1700", "quake", "rebuild" }, TimeLoupeRule.Stops(_time, LabWallTimeFixture.PatchedStops, "today"));
        }

        // Lab test14t [loupe] it opens on the author's stop (today), else the latest the rim offers (y1580 is not patched: today; at
        // today: the rebuilding); the chip goes round
        [Test]
        public void OpensOnTheAuthorsStop_ElseTheLatest_TheChipGoesRound()
        {
            var atHome = TimeLoupeRule.Stops(_time, LabWallTimeFixture.PatchedStops, "c1700");
            var atToday = TimeLoupeRule.Stops(_time, LabWallTimeFixture.PatchedStops, "today");
            Assert.AreEqual("today", TimeLoupeRule.StopPick(atHome, "today"));
            Assert.AreEqual("today", TimeLoupeRule.StopPick(atHome, "y1580"));
            Assert.AreEqual("rebuild", TimeLoupeRule.StopPick(atToday, "today"));
            Assert.AreEqual("quake", TimeLoupeRule.Next(atHome, "today", 1));
            Assert.AreEqual("today", TimeLoupeRule.Next(atHome, "quake", -1));
        }

        // Lab test14t [loupe] the circle: 32 % of the width (Fun 40 %), kept 10 px inside the screen
        [Test]
        public void Circle_AShareOfTheWidth_KeptInsideTheScreen()
        {
            // 0.05 px: the circle is rounded to tenths of a pixel (62.4, 72.4, 771.6 in the Lab's check)
            const double Tenth = 0.05;
            var expert = TimeLoupeRule.Circle(5, 900, 390, 844, TimeFixedRules.AudienceExpert);
            Assert.AreEqual(390 * TimeLoupeRule.Diameter / 2, expert.R, Tenth);
            Assert.AreEqual(expert.R + TimeLoupeRule.EdgePx, expert.X, Tenth);
            Assert.AreEqual(844 - expert.R - TimeLoupeRule.EdgePx, expert.Y, Tenth);
            var fun = TimeLoupeRule.Circle(200, 400, 390, 844, TimeFixedRules.AudienceFun);
            Assert.AreEqual(390 * TimeLoupeRule.DiameterFun / 2, fun.R, Tenth);
        }

        // Lab test15b [loupe] (the pure kernel of its first and third checks): the edge arrow points at the nearest change left
        // while none is inside the glass (its box's middle, its distance from the rim), and goes once the glass is on a change
        [Test]
        public void EdgeArrow_PointsAtTheNearestChange_GoesWhenTheGlassIsOnOne()
        {
            var near = new TimeChange("place:a", ChangeKind.Gone, new ChangeBox(100, 100, 120, 120), "a");
            var far = new TimeChange("place:b", ChangeKind.Gone, new ChangeBox(500, 100, 520, 120), "b");
            var finds = new List<TimeChange> { far, near };
            var arrow = TimeLoupeRule.Arrow(finds, new LoupeCircle(200, 110, 30)).Value;
            Assert.AreEqual(("place:a", 110.0, 110.0), (arrow.Id, arrow.MidX, arrow.MidY));
            // the glass's middle is 80 units from the near box's right edge: 50 from its rim
            Assert.AreEqual(50, arrow.D);
            Assert.IsNull(TimeLoupeRule.Arrow(finds, new LoupeCircle(130, 110, 30)));
            Assert.IsNull(TimeLoupeRule.Arrow(new List<TimeChange>(), new LoupeCircle(200, 110, 30)));
        }

        // Lab test15b [loupe] (the pure kernel of its second check): Expert's list is the section under the glass and its changes,
        // left to right; the last section holds the wall's right end; off the sections, none
        [Test]
        public void SectionList_TheSectionUnderTheGlass_ItsChangesLeftToRight()
        {
            var sections = new List<WallSectionSpan> { new WallSectionSpan("s1", 0, 300, "By the river"), new WallSectionSpan("s2", 300, 600, "The hill") };
            var finds = new List<TimeChange>
            {
                new TimeChange("place:c", ChangeKind.Gone, new ChangeBox(200, 0, 220, 20), "c"),
                new TimeChange("place:d", ChangeKind.Gone, new ChangeBox(400, 0, 420, 20), "d"),
                new TimeChange("place:e", ChangeKind.Gone, new ChangeBox(50, 0, 70, 20), "e"),
            };
            var river = TimeLoupeRule.ChangesOfSection(finds, sections, 120);
            Assert.AreEqual(("s1", "By the river"), (river.SectionId, river.Name));
            CollectionAssert.AreEqual(new[] { "place:e", "place:c" }, river.Changes.Select(c => c.Id));
            Assert.AreEqual("s2", TimeLoupeRule.ChangesOfSection(finds, sections, 600).SectionId);
            Assert.IsNull(TimeLoupeRule.ChangesOfSection(finds, sections, -1));
        }

        // Lab test14t [changed] the find in the glass (its middle on the palace) and not far away; held 1.1 s it is found (0.5 s not
        // yet), a gap starts again
        [Test]
        public void FindInTheGlass_AndItsHold()
        {
            var patch = new TimeChange("patch:today", ChangeKind.Patch, new ChangeBox(300, 500, 520, 640), "today");
            var finds = new List<TimeChange> { patch };
            var over = TimeLoupeRule.Over(finds, new LoupeCircle(410, 570, 30));
            Assert.AreSame(patch, over);
            Assert.IsNull(TimeLoupeRule.Over(finds, new LoupeCircle(700, 100, 30)));
            var h1 = TimeLoupeRule.Hold(null, over, 0.5);
            Assert.AreEqual(("", 0.5), (h1.Found, h1.Seconds));
            var h2 = TimeLoupeRule.Hold(h1, over, 0.6);
            Assert.AreEqual("patch:today", h2.Found);
            Assert.AreEqual(0, TimeLoupeRule.Hold(h2, null, 0.1).Seconds);
        }
    }
}
