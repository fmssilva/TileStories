using System;
using NUnit.Framework;
using UnityEngine;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The host's own rules on a clock of the Lab wall (no session: the seams into Wall stay unset): home after a pause, the site and its
    // sun, the events it forwards.
    [Category("WallTime")]
    public class WallTimeHostTests
    {
        private GameObject _go;
        private WallTimeHost _host;
        private DateTime _utc;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject("WallTimeHostTests");
            _host = _go.AddComponent<WallTimeHost>();
            _utc = LabWallTimeFixture.Clock();
            _host.Use(LabWallTimeFixture.Definition(), LabWallTimeFixture.NowYear, () => _utc);
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_go);

        private void Away() => _host.State.SetTime(_host.State.Rule.YearsId, 6, TimeMover.Visitor);

        // The wall's Rules (Home after a pause, 30 min by default): a pause of 30 min sends the wall home, 29 does not; Never (0) keeps it
        [Test]
        public void APauseAsLongAsTheRule_SendsTheWallHome_BySession()
        {
            Away();
            _host.OnResumed(29 * 60);
            Assert.IsTrue(_host.State.Away(), "29 minutes: it stays");
            _host.OnResumed(30 * 60);
            Assert.IsFalse(_host.State.Away(), "30 minutes: home");
            Assert.AreEqual(TimeMover.Session, _host.State.By);

            var never = LabWallTimeFixture.Definition();
            never.rules.home_min = 0;
            _host.Use(never, LabWallTimeFixture.NowYear, () => _utc);
            Away();
            _host.OnResumed(24 * 3600);
            Assert.IsTrue(_host.State.Away(), "Never: the wall stays where the visitor left it");
        }

        // The wall's eras (eras.json, handed in with the definition) reach the clock's rule; a re-Use without them leaves none
        [Test]
        public void TheErasHandedIn_ReachTheClocksRule_AndAReUseReplacesThem()
        {
            Assert.IsEmpty(_host.State.Rule.Eras, "the SetUp's Use handed none");
            _host.Use(LabWallTimeFixture.Definition(), LabWallTimeFixture.NowYear, () => _utc, LabWallTimeFixture.Eras());
            Assert.AreEqual(5, _host.State.Rule.Eras.Count);
            Assert.AreEqual("er_baroque", EraRule.Of(_host.State.Rule.Eras, 1700, LabWallTimeFixture.NowYear).key);
            _host.Use(LabWallTimeFixture.Definition(), LabWallTimeFixture.NowYear, () => _utc);
            Assert.IsEmpty(_host.State.Rule.Eras);
        }

        // No site: no sun; a site handed in (Geo's, from geo.json): the sun there, its Day stop by the stops' phase (Lisbon, 28 Nov 17:10
        // UTC: dusk)
        [Test]
        public void TheSite_FromGeoJson_GivesTheSunAndItsDayStop_NoSiteNoSun()
        {
            Assert.IsNull(_host.SunNow());
            Assert.AreEqual("", _host.SunDayStop());
            _host.UseSite(new SolarSite(LabWallTimeFixture.SiteLatitude, LabWallTimeFixture.SiteLongitude, 0));
            _utc = new DateTime(2026, 11, 28, 17, 10, 0, DateTimeKind.Utc);
            Assert.AreEqual(SunPhaseKind.Dusk, _host.SunNow().Value.Phase);
            Assert.AreEqual("dusk", _host.SunDayStop());
            _utc = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
            Assert.AreEqual("morning", _host.SunDayStop(), "noon is day: the morning stop");
            Assert.AreEqual(1, _host.Site.Value.LocalOffsetAt(new DateTime(2026, 6, 21, 12, 0, 0, DateTimeKind.Utc)), "Lisbon in summer: UTC + 1");
        }

        // The host forwards its clock's crossings, and the live flag follows the control and the time away from home
        [Test]
        public void TheHost_ForwardsTheCrossings_AndIsLive_WhenTheControlIsOpenOrTheTimeAway()
        {
            int told = 0;
            _host.StopCrossed += c => told++;
            Assert.IsFalse(_host.Live, "at home, the control closed");
            _host.ControlOpen = true;
            Assert.IsTrue(_host.Live);
            _host.ControlOpen = false;
            var years = _host.State.Rule.YearsAxis;
            _host.State.SetTime(years.id, TimeRule.StopIndex(years, "quake"), TimeMover.Visitor);
            Assert.AreEqual(1, told);
            Assert.IsTrue(_host.Live, "away from home");
        }
    }
}
