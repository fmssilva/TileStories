using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TileStories.DevTools;

namespace TileStories.Tests
{
    // The dev panel's tracking spike on a fake feed: states, locks, jitter, drift.
    // The dev panel's tracking spike (T4 tablet session) on a fake feed: no AR session, no Immersal; the logger is handed the states,
    // the locks, the camera's poses and the drift walk's taps a tablet would give, and the Tracking lines it writes are read back.
    [Category("Services")]
    public class TrackingSpikeTests
    {
        private readonly List<string> _lines = new List<string>();

        private TrackingSpikeLog NewLog()
        {
            _lines.Clear();
            return new TrackingSpikeLog(_lines.Add);
        }

        private static Pose At(float x, float y = 0f, float z = 0f, float yawDeg = 0f) => new Pose(new Vector3(x, y, z), Quaternion.Euler(0f, yawDeg, 0f));

        [Test]
        public void Jitter_IsTheSpreadAroundTheMean_InMmAndDegrees()
        {
            // - two positions 2 mm apart: each 1 mm from the mean; two yaws 0.2 deg apart: each 0.1 deg from the mean rotation
            var j = TrackingSpikeRule.Jitter(new[] { new Vector3(0f, 0f, 0f), new Vector3(0.002f, 0f, 0f) },
                new[] { Quaternion.Euler(0f, 0f, 0f), Quaternion.Euler(0f, 0.2f, 0f) });
            Assert.AreEqual(2, j.Samples);
            Assert.AreEqual(1.0, j.PosRmsMm, 1e-3);
            Assert.AreEqual(1.0, j.PosMaxMm, 1e-3);
            Assert.AreEqual(0.1, j.RotRmsDeg, 0.01);
            Assert.AreEqual(0.1, j.RotMaxDeg, 0.01);
            Assert.AreEqual(0, TrackingSpikeRule.Jitter(new Vector3[0], null).Samples, "nothing sampled: nothing measured");
        }

        [Test]
        public void States_AreLoggedEachChange_AndTrackingBackAfterALossIsTheRelocalisation()
        {
            var log = NewLog();
            log.OnState(0.0, "SessionInitializing", "Initializing");
            log.OnState(1.5, "SessionTracking", "None");
            log.OnState(4.0, "SessionInitializing", "ExcessiveMotion");
            log.OnFailure(4.5);
            log.OnState(6.5, "SessionTracking", "None");
            Assert.AreEqual("Tracking: t=0.0 state=SessionInitializing reason=Initializing ok=0 fail=0", _lines[0]);
            Assert.AreEqual("Tracking: t=4.0 state=SessionInitializing reason=ExcessiveMotion ok=0 fail=0", _lines[2]);
            Assert.AreEqual("Tracking: relocalised secs=2.50 maps=-->- (session tracking back)", _lines[3], "lost at 4.0, back at 6.5");
            Assert.AreEqual("Tracking: t=6.5 state=SessionTracking reason=None ok=0 fail=1", _lines[4]);
            Assert.AreEqual(5, _lines.Count);
        }

        [Test]
        public void Locks_LogTheCorrection_AndAMapChange_ALoss_OrNextZone_LogsTheTimeToRelocalise()
        {
            var log = NewLog();
            log.OnSuccess(2.0, new[] { 7 }, At(0f));
            Assert.AreEqual("Tracking: t=2.0 localised ok=1 maps=7 correction=na", _lines[0], "the first lock has nothing to correct");
            log.OnSuccess(4.0, new[] { 7 }, At(0.003f, 0f, 0f, 0.5f));
            Assert.AreEqual("Tracking: t=4.0 localised ok=2 maps=7 correction=3.0mm/0.50deg", _lines[1]);
            Assert.AreEqual(2, _lines.Count, "the same map again: no relocalisation line");

            log.OnSuccess(9.5, new[] { 8 }, At(0.003f, 0f, 0f, 0.5f));
            Assert.AreEqual("Tracking: relocalised secs=5.50 maps=7->8 (map change)", _lines[3], "from the last lock on map 7");

            log.OnTrackerLost(10.0);
            log.OnSuccess(13.0, new[] { 8 }, At(0.003f));
            Assert.AreEqual("Tracking: relocalised secs=3.00 maps=8->8 (after a loss)", _lines[_lines.Count - 1]);

            log.MarkZone(20.0);
            log.OnSuccess(27.5, new[] { 9 }, At(0.003f));
            Assert.AreEqual("Tracking: relocalised secs=7.50 maps=8->9 (next zone)", _lines[_lines.Count - 1], "timed from the Next zone press");
            Assert.AreEqual(5, log.Successes);
        }

        [Test]
        public void HoldStill_SamplesTheCameraForFiveSeconds_ThenLogsItsJitterOnce()
        {
            var log = NewLog();
            log.BeginHoldStill(10.0);
            for (int i = 0; i <= 50; i++) log.OnCamera(10.0 + i * 0.1, At(i % 2 == 0 ? 0f : 0.002f));
            Assert.IsFalse(log.HoldingStill);
            Assert.AreEqual(1, _lines.Count, "one line, when the five seconds are up");
            StringAssert.StartsWith("Tracking: hold-still secs=5.0 n=51 pos rms=1.0mm max=1.0mm", _lines[0]);
        }

        [Test]
        public void DriftWalk_LogsEachTap_ThenTheSpanAgainst360cm_TheLoop_AndTheAnchorShift()
        {
            var log = NewLog();
            log.OnCamera(0.0, At(0f));
            log.OnTap(Tap(TrackingSpikeLog.TapLeft, new Vector3(-1.8f, 0f, 0f), lampAt: new Vector3(0f, 1f, 2f)));
            Assert.AreEqual(1, _lines.Count, "one tap: no summary yet");
            StringAssert.StartsWith("Tracking: drift tap=Left t=0.0 surface=ar-plane hitWall=(-180,0,0)cm nearest=lamp aim=5.0cm path=0.00m", _lines[0]);

            log.OnCamera(1.0, At(3.6f));
            log.OnTap(Tap(TrackingSpikeLog.TapRight, new Vector3(1.82f, 0f, 0f), lampAt: new Vector3(0.01f, 1f, 2f)));
            Assert.AreEqual("Tracking: drift span=3.620m known=3.60m spanError=2.0cm anchorShift mean=1.0cm max=1.0cm markers=1 path=3.60m", _lines[2]);

            log.OnCamera(2.0, At(0f));
            log.OnTap(Tap(TrackingSpikeLog.TapBack, new Vector3(-1.79f, 0f, 0f), lampAt: new Vector3(0.02f, 1f, 2f)));
            StringAssert.Contains(" loop=1.0cm ", _lines[4], "the left mark aimed twice, 1 cm apart");
            StringAssert.Contains(" anchorShift mean=2.0cm ", _lines[4], "from the first tap to the last");
            StringAssert.EndsWith(" path=7.20m", _lines[4]);

            log.OnTap(Tap(TrackingSpikeLog.TapLeft, Vector3.zero, lampAt: Vector3.zero));
            Assert.AreEqual(1, log.Taps.Count, "Left starts a new walk");
            Assert.AreEqual(0, log.PathM, 1e-6);
        }

        // A tap on an AR plane at `hit` (world = wall frame here), the lamp marker 5 cm left of the left mark in the wall frame
        private static DriftTap Tap(string name, Vector3 hit, Vector3 lampAt)
        {
            var tap = new DriftTap { Name = name, OnRealSurface = true, HitWorld = hit, HitWall = hit };
            var nearest = TrackingSpikeRule.Nearest(hit, new List<(string, Vector3)> { ("lamp", new Vector3(-1.85f, 0f, 0f)), ("far", new Vector3(5f, 5f, 0f)) });
            tap.NearestMarker = nearest.Id;
            tap.NearestMarkerWall = nearest.Wall;
            tap.MarkersWorld["lamp"] = lampAt;
            return tap;
        }
    }
}
