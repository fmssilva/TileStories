using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // What changed between two stops (WhatChangedRule). Ports tests/test14t.js [changed] (its first two checks; the third is
    // WallTimeLoupeRuleTests').
    [Category("WallTime")]
    public class WallTimeWhatChangedRuleTests
    {
        // test14t's patch box over the palace's region, painted at the rebuilding and today
        private static readonly ChangeBox Region = new ChangeBox(300, 500, 520, 640);

        private TimeRule _time;
        private List<TimePatch> _patches;
        private List<ChangePlace> _places;

        [SetUp]
        public void Build()
        {
            _time = LabWallTimeFixture.Rule();
            _patches = new List<TimePatch> { new TimePatch("rebuild", "rebuild", Region, "arcades"), new TimePatch("today", "today", Region, "today") };
            // test14t's places: each a 44-unit box round its position
            _places = LabWallTimeFixture.Places.Select(p => new ChangePlace(p.Id, p.Id, new ChangeBox(p.X - 22, p.Y - 22, p.X + 22, p.Y + 22), p.Facts)).ToList();
        }

        // Lab test14t [changed] c. 1700 to today: the palace's patch first, then places gone by today, three at most, none under the
        // patch
        [Test]
        public void ToToday_ThePatchFirst_ThenPlacesGone_ThreeAtMost()
        {
            var changes = WhatChangedRule.Changes(_time, "c1700", "today", _patches, _places);
            Assert.AreEqual(TimeLoupeRule.Finds, changes.Count);
            Assert.AreEqual(("patch:today", ChangeKind.Patch), (changes[0].Id, changes[0].Kind));
            Assert.IsTrue(changes.Skip(1).All(c => c.Kind == ChangeKind.Gone));
            var underThePatch = _places.Where(p => p.Box.MidX >= Region.X0 && p.Box.MidX <= Region.X1 && p.Box.MidY >= Region.Y0 && p.Box.MidY <= Region.Y1)
                .Select(p => "place:" + p.Id);
            CollectionAssert.IsEmpty(changes.Select(c => c.Id).Intersect(underThePatch));
            CollectionAssert.IsOrdered(changes.Skip(1).Select(c => c.Box.MidX));
        }

        // Lab test14t [changed] Expert's "what stayed": three places standing at both stops, no patch
        [Test]
        public void Stayed_ThreePlacesStandingAtBoth_NoPatch()
        {
            var stayed = WhatChangedRule.Changes(_time, "c1700", "today", _patches, _places, WhatChangedKind.Stayed);
            Assert.AreEqual(3, stayed.Count);
            Assert.IsTrue(stayed.All(c => c.Kind == ChangeKind.Stayed && c.Id.StartsWith("place:")));
        }
    }
}
