// Tests for WallArSession, FlatWallRule and the main hint's form
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // WallArSession over ArSessionRule (M3c): a planted sequence raises each typed event once (state, content, steady, resumed,
    // walked off), every state change is one study line `ar state <state>` and the first lock's carries the time to it; FlatWallRule
    // frames the flat wall; MainHintView.Due picks the mark, the hint or none.
    [Category("Wall")]
    public class WallArSessionTests
    {
        private string _root;
        private StudySession _saved;
        private readonly List<string> _lines = new List<string>();
        private readonly List<int?> _ms = new List<int?>();

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "ts_arsession_" + Guid.NewGuid().ToString("N"));
            _saved = AppMetrics.Session;
            var store = new MemoryCardStateStore();
            AppMetrics.Session = new StudySession(() => store, () => _root, AppMetricEvents.Build(), "1.0.0", 1);
            AppMetrics.Session.Answer(true);
            _lines.Clear();
            _ms.Clear();
            AppMetrics.Session.Written += e =>
            {
                if (e.Feature != WallArSession.MetricFeature) return;
                _lines.Add(e.Feature + " " + e.Ev + " " + e.What);
                _ms.Add(e.Ms);
            };
        }

        [TearDown]
        public void TearDown()
        {
            AppMetrics.Session = _saved;
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        private static void Run(WallArSession s, double seconds, DeviceTracking device = DeviceTracking.Tracking, bool localised = false, bool front = true)
        {
            // - ten frames a second, the lock (if any) on the first
            for (int i = 0; i < Math.Round(seconds * 10); i++)
                s.Step(new ArSessionInput { Dt = 0.1, Device = device, Localised = localised && i == 0, Foreground = front });
        }

        [Test]
        public void APlantedSequence_RaisesEachEventOnce_AndOneStudyLinePerState()
        {
            var s = new WallArSession();
            var states = new List<string>();
            var content = new List<bool>();
            var steady = new List<bool>();
            var resumed = new List<double>();
            int walkedOff = 0;
            s.StateChanged += (a, b) => states.Add(a + ">" + b);
            s.ContentChanged += v => content.Add(v);
            s.SteadyChanged += v => steady.Add(v);
            s.Resumed += v => resumed.Add(v);
            s.WalkedOff += () => walkedOff++;

            s.Started();
            Run(s, 2.0, DeviceTracking.None);                    // finding: nothing yet
            Run(s, 0.5, localised: true);                        // the first lock
            Run(s, 1.5, DeviceTracking.None);                    // lost: the content fades after 1 s
            Run(s, 1.0);                                         // the device tracks again: relocalising
            Run(s, 0.5, localised: true);                        // the next lock
            Run(s, 130, front: false);                           // the phone locked 130 s
            Run(s, 0.5, localised: true);                        // back, found at once

            CollectionAssert.AreEqual(new[]
            {
                "Localising>Localising", "Localising>Tracking", "Tracking>Lost", "Lost>Relocalising", "Relocalising>Tracking",
                "Tracking>Background", "Background>Tracking",
            }, states, "each state change once, the first step names the start");
            CollectionAssert.AreEqual(new[] { false, true, false, true, false, true }, content,
                "finding hides, the lock shows, 1 s lost hides, relocalising shows (ghost), the background hides, back shows");
            CollectionAssert.AreEqual(new[] { true, false, true, false, true }, steady, "steady only while tracking");
            Assert.AreEqual(1, resumed.Count, "one resume");
            Assert.AreEqual(130.0, resumed[0], 0.15, "the time away");
            Assert.AreEqual(1, walkedOff, "one walk-off at 120 s gone");

            CollectionAssert.AreEqual(new[]
            {
                "ar state localising", "ar state tracking", "ar state lost", "ar state relocalising", "ar state tracking",
                "ar state background", "ar state tracking",
            }, _lines, "one study line per state");
            Assert.IsNotNull(_ms[1], "the first lock carries its time");
            Assert.AreEqual(2100, _ms[1].Value, 1, "2 s finding + the lock's frame, from Started");
            Assert.IsTrue(_ms.Where((m, i) => i != 1).All(m => m == null), "no other line carries a time");
            Assert.AreEqual(2.1, s.LocaliseS.Value, 1e-6);
        }

        [Test]
        public void AShortLoss_UnderTheFade_NeverHidesTheContent()
        {
            var s = new WallArSession();
            var content = new List<bool>();
            Run(s, 0.1, localised: true);
            s.ContentChanged += v => content.Add(v);
            Run(s, 0.9, DeviceTracking.None);
            Assert.AreEqual(ArSessionState.Lost, s.Status.State);
            Run(s, 0.1, localised: true);
            Assert.AreEqual(ArSessionState.Tracking, s.Status.State);
            CollectionAssert.IsEmpty(content, "0.9 s lost: the markers never faded");
        }

        // ---- FlatWallRule ----

        [Test]
        public void TheFlatWall_FitsTheWholeExtent_ZoomsByTheAppsZoom_AndKeepsTheViewOnIt()
        {
            var extent = FlatWallRule.Extent(new[] { new Vector2(-1, 0), new Vector2(1, 0.5f), new Vector2(0, -0.2f) });
            Assert.AreEqual(2 + 2 * FlatWallRule.Pad, extent.width, 1e-5);
            Assert.AreEqual(0.7f + 2 * FlatWallRule.Pad, extent.height, 1e-5);
            float aspect = 390f / 844f;
            float fit = FlatWallRule.Fit(extent, aspect);
            Assert.AreEqual(extent.width / (2 * aspect), fit, 1e-5, "portrait: the width decides");
            Assert.AreEqual(extent.height / 2, FlatWallRule.Fit(extent, 100f), 1e-5, "a very wide screen: the height decides");
            Assert.AreEqual(fit, FlatWallRule.SizeAt(fit, 0.5f), 1e-5, "never farther than the fit");
            Assert.AreEqual(fit / 2, FlatWallRule.SizeAt(fit, 2f), 1e-5, "zoom 2x: twice as near");
            float size = fit / 4;
            var far = FlatWallRule.Clamp(new Vector2(50, 50), size, aspect, extent);
            Assert.AreEqual(extent.xMax - size * aspect, far.x, 1e-5, "the view's right edge on the extent's");
            Assert.AreEqual(extent.center.y, far.y, 1e-5, "the view taller than the extent: centred");
            Assert.AreEqual(FlatWallRule.MinSideM, FlatWallRule.Extent(new[] { Vector2.zero }).width, 1e-5, "one place: the smallest side");
        }

        // ---- the main hint's form ----

        [Test]
        public void AWallWithNoArSession_TellsOnlyItsStepBackFromTheBackground()
        {
            var s = new WallArSession();
            var resumed = new List<double>();
            int states = 0;
            s.Resumed += resumed.Add;
            s.StateChanged += (a, b) => states++;
            s.StepAway(true, 0.02);
            s.StepAway(false, 0.02);
            s.StepAway(false, 31 * 60);
            CollectionAssert.IsEmpty(resumed, "nothing while it is away");
            s.StepAway(true, 0.5);
            CollectionAssert.AreEqual(new[] { 31 * 60 + 0.5 }, resumed, "the step back: the time away (with this step's), as the AR session's");
            s.StepAway(true, 0.02);
            Assert.AreEqual(1, resumed.Count, "once");
            Assert.AreEqual(0, states, "no AR state changes: the flat wall has none");
            Assert.AreEqual(((double?)null, (double?)null), ArSessionRule.Away(null, true, 1), "in front and never away: nothing");
        }

        [Test]
        public void TheMainHint_TheMarkFirst_ThenTheHintWhenOn_ElseNone()
        {
            Assert.AreEqual("mark", MainHintView.Due(true, TrackingHint.PointAtTheWall, true), "the camera not on: the mark");
            Assert.AreEqual("hint", MainHintView.Due(false, TrackingHint.PointAtTheWall, true));
            Assert.AreEqual("hint", MainHintView.Due(false, TrackingHint.MoveSlowly, true), "limited: the same hint");
            Assert.AreEqual("", MainHintView.Due(false, TrackingHint.PointAtTheWall, false), "the row off: none");
            Assert.AreEqual("", MainHintView.Due(false, TrackingHint.None, true), "tracking: none");
        }
    }
}
