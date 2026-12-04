using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine.TestTools;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Tests
{
    // The wall's time engine on the REAL LivingRoom scene (one smoke test): time.json v2 read through the session (names one word with
    // Fun's cells), geo.json's site handed in by Geo at the scene's load, a visitor's move across 1755 told once as a crossed stop, and
    // the AR session's step out of a 31-minute background sending the wall home (the wall's Rules: 30 min).
    [Category("WallTime")]
    public class WallTimeEngineSceneTests : SearchSceneFixture
    {
        // The test moves the wall's time and steps the AR session by hand
        protected override string ReloadsEachTest => "the test moves the wall's time and steps the AR session by hand";

        [UnityTest]
        public IEnumerator TheWallsTime_ReadsV2AndItsSite_TellsACrossingOnce_AndGoesHomeAfterAPause()
        {
            var host = WallTimeHost.Of(Session);
            for (int i = 0; i < 120 && (!host.IsReady || host.Site == null); i++) yield return null;
            Assert.IsTrue(host.IsReady, "the wall's time document was read");
            Assert.AreEqual(2, host.State.Rule.Definition.version, "time.json v2 on disk");
            var years = host.State.Rule.YearsAxis;
            var quake = TimeRule.Stop(years, "quake");
            Assert.AreEqual(("The earthquake", "The big shake"), (TimeWords.Name(quake.name, "en", "expert"), TimeWords.Name(quake.name, "en", "fun")));
            Assert.IsNotNull(host.Site, "geo.json's site reached the wall's time (GeoSiteHost at the scene's load)");
            Assert.AreEqual(38.7249, host.Site.Value.Latitude, 1e-9);
            Assert.IsNotNull(host.SunNow(), "with a site: the sun now");

            var told = new List<StopCrossing>();
            host.StopCrossed += told.Add;
            host.State.SetTime(years.id, TimeRule.StopIndex(years, "quake"), TimeMover.Visitor);
            Assert.AreEqual(1, told.Count, "one stop crossed");
            Assert.AreEqual(("quake", 1, TimeMover.Visitor, true), (told[0].Stop, told[0].Direction, told[0].By, told[0].First));
            Assert.IsTrue(host.State.Away());

            // - the step out of the background: the session's own rule measures the pause and tells it (WallArSession.Resumed)
            var ar = WallArSessionHost.Of(Session).Session;
            ar.Step(new ArSessionInput { Foreground = false, Dt = 0 });
            ar.Step(new ArSessionInput { Foreground = false, Dt = 31 * 60 });
            ar.Step(new ArSessionInput { Foreground = true, Dt = 0.01 });
            Assert.IsFalse(host.State.Away(), "31 minutes away: the wall is home");
            Assert.AreEqual(TimeMover.Session, host.State.By);
            yield return null;
        }
    }
}
