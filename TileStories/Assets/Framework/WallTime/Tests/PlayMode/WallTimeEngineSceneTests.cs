using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Tests
{
    // The wall's time engine on the REAL LivingRoom scene (one smoke test): time.json v2 read through the session (names one word with
    // Fun's cells), geo.json's site handed in by Geo at the scene's load, a visitor's move across 1755 told once as a crossed stop, and
    // the AR session's step out of a 31-minute background sending the wall home (the wall's Rules: 30 min); the wall's one sweep moving
    // the clock frame by frame with its places' beats, and What changed reading the same places; the flat wall going home after a pause.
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

        private IEnumerator Ready(WallTimeHost host)
        {
            for (int i = 0; i < 120 && !host.IsReady; i++) yield return null;
            Assert.IsTrue(host.IsReady, "the wall's time document was read");
        }

        [UnityTest]
        public IEnumerator TheSweep_MovesTheClockFrameByFrame_TellsItsPlacesBeats_AndWhatChangedReadsTheSamePlaces()
        {
            var host = WallTimeHost.Of(Session);
            yield return Ready(host);
            // - two of the wall's places given a life (in memory: the scene reloads for the next test)
            var pois = Session.Config.pois.Where(p => p != null).ToList();
            Assert.GreaterOrEqual(pois.Count, 2, "precondition: the wall has places");
            foreach (var other in pois.Skip(2)) { other.built = new List<int>(); other.lost_in = 0; other.today = new TileStories.Data.PlaceToday(); }
            var (late, lost) = (pois[0], pois[1]);
            late.built = new List<int> { 1720 };
            lost.built = new List<int> { 1147 };
            lost.lost_in = 1755;
            var years = host.State.Rule.YearsAxis;
            int home = TimeRule.Home(years), today = TimeRule.StopIndex(years, "today");

            var beats = new List<SweepEvent>();
            host.Sweeper.Beat += beats.Add;
            host.Sweeper.Run(years.id, today, TimeMover.Visitor);
            var sweep = host.Sweeper.Sweep;
            CollectionAssert.AreEqual(new[] { 1720.0, 1755 }, sweep.Events.Select(e => e.Year).ToArray(), "precondition: a beat for each place's year");
            for (int i = 0; i < 30 && host.State.ValueOf(years.id) <= home; i++) yield return null;
            double mid = host.State.ValueOf(years.id);
            Assert.IsTrue(host.Sweeper.Running && mid > home && mid < today, "the host's frames move the clock (" + mid + ")");
            float end = Time.realtimeSinceStartup + (float)TimeFixedRules.SweepMaxSeconds * 2f;
            while (host.Sweeper.Running && Time.realtimeSinceStartup < end) yield return null;
            Assert.AreEqual(today, host.State.ValueOf(years.id), 1e-9, "it arrives on the stop");
            CollectionAssert.AreEqual(new[] { new[] { late.id }, new[] { lost.id } }, beats.Select(b => b.PlaceIds.ToArray()).ToArray(), "each place on its beat");

            var changed = host.WhatChanged("c1700", "today");
            CollectionAssert.AreEqual(new[] { ("place:" + lost.id, ChangeKind.Gone), ("place:" + late.id, ChangeKind.Built) },
                changed.Select(c => (c.Id, c.Kind)).ToArray(), "c. 1700 to today: one gone, one built (gone first)");
            Assert.AreEqual(lost.position.x, changed[0].Box.MidX, 1e-6, "its box: the marker's point (the places carry no box)");
            Assert.AreEqual(-lost.position.y, changed[0].Box.MidY, 1e-6, "y down the wall");
        }

        [UnityTest]
        public IEnumerator OnTheFlatWall_TheStepOutOfTheBackground_IsTold_AndALongPauseSendsTheWallHome()
        {
            var host = WallTimeHost.Of(Session);
            yield return Ready(host);
            var ar = WallArSessionHost.Of(Session);
            ar.ShowFlat(true);
            var years = host.State.Rule.YearsAxis;
            host.State.SetTime(years.id, TimeRule.StopIndex(years, "quake"), TimeMover.Visitor);
            var told = new List<double>();
            ar.Session.Resumed += told.Add;

            // - the host's own frames: a short background (the Editor ignores the device's pause: SetForeground plants it)
            ar.SetForeground(false);
            yield return null;
            yield return null;
            ar.SetForeground(true);
            yield return null;
            Assert.AreEqual(1, told.Count, "the flat wall's host follows the background and tells the step back");
            Assert.IsTrue(host.State.Away(), "a short pause: the wall stays where the visitor left it");

            // - a 31-minute pause, stepped by hand as the AR session's test does
            ar.Session.StepAway(false, 0);
            ar.Session.StepAway(false, 31 * 60);
            ar.Session.StepAway(true, 0.01);
            Assert.IsFalse(host.State.Away(), "31 minutes away on the flat wall: the wall is home");
            Assert.AreEqual(TimeMover.Session, host.State.By);
            ar.ShowFlat(false);
            yield return null;
        }
    }
}
