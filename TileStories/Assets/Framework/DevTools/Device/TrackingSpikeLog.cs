using System;
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.DevTools
{
    // The tracking spike's logger: one Tracking line per AR event it is fed.
    // The tracking spike's logger (T4 tablet session): fed the AR session's states, the tracker's successes and failures, the camera's
    // pose and the drift walk's taps; writes one `Tracking:` line per event (TrackingSpikeRule words them).
    //   - a state change: time, ARSession.state, the not-tracking reason, the successes and failures so far;
    //   - a success: the maps, the wall's correction from the last success; a success on other maps than the last, or the first after
    //     a loss or after "Next zone", logs the relocalisation time;
    //   - hold still: the camera's jitter over HoldStillSeconds;
    //   - the drift walk: each tap, then the summary.
    // Plain C#: times are the caller's (seconds since the logger started), so EditMode tests feed it a fake session.
    public sealed class TrackingSpikeLog
    {
        public const string TapLeft = "Left", TapRight = "Right", TapBack = "Back";

        private readonly Action<string> _write;
        private readonly List<Vector3> _holdPos = new List<Vector3>();
        private readonly List<Quaternion> _holdRot = new List<Quaternion>();
        private readonly List<DriftTap> _taps = new List<DriftTap>();
        private double _holdStart = -1, _lostAt = -1, _zoneAt = -1, _lastSuccessAt = -1;
        private Pose? _lastWallPose;
        private Vector3? _lastCamera;
        private string _lastMaps = "";

        public TrackingSpikeLog(Action<string> write) => _write = write ?? (_ => { });

        public string State { get; private set; } = "None";
        public string Reason { get; private set; } = "None";
        public int Successes { get; private set; }
        public int Failures { get; private set; }
        public string LastLine { get; private set; } = "";
        public bool HoldingStill => _holdStart >= 0;
        public double PathM { get; private set; }
        public IReadOnlyList<DriftTap> Taps => _taps;

        // The AR session's state changed (ARSession.state and its not-tracking reason); a state that is not tracking starts a loss
        public void OnState(double t, string state, string reason)
        {
            bool wasTracking = State == "SessionTracking";
            State = state ?? "None";
            Reason = reason ?? "None";
            if (wasTracking && State != "SessionTracking" && _lostAt < 0) _lostAt = t;
            if (!wasTracking && State == "SessionTracking" && _lostAt >= 0 && Successes == 0)
            {
                // - no localiser (the mock tracker): the session's own tracking coming back is the relocalisation
                Write(TrackingSpikeRule.RelocaliseLine(t - _lostAt, "-", "-", "session tracking back"));
                _lostAt = -1;
            }
            Write(TrackingSpikeRule.StateLine(t, State, Reason, Successes, Failures));
        }

        // The tracker localised on these maps; wallPose is the wall's frame after it
        public void OnSuccess(double t, int[] maps, Pose wallPose)
        {
            Successes++;
            string ids = maps == null || maps.Length == 0 ? "-" : string.Join("+", Array.ConvertAll(maps, m => m.ToString()));
            var delta = _lastWallPose.HasValue ? TrackingSpikeRule.Delta(_lastWallPose.Value, wallPose) : (double.NaN, double.NaN);
            Write(TrackingSpikeRule.SuccessLine(t, Successes, ids, delta.Item1, delta.Item2));
            string why = _zoneAt >= 0 ? "next zone" : _lostAt >= 0 ? "after a loss" : _lastMaps.Length > 0 && ids != _lastMaps ? "map change" : "";
            if (why.Length > 0)
            {
                double from = _zoneAt >= 0 ? _zoneAt : _lostAt >= 0 ? _lostAt : _lastSuccessAt;
                Write(TrackingSpikeRule.RelocaliseLine(t - from, _lastMaps.Length > 0 ? _lastMaps : "-", ids, why));
            }
            _zoneAt = -1; _lostAt = -1;
            _lastMaps = ids;
            _lastSuccessAt = t;
            _lastWallPose = wallPose;
        }

        // The wall tracker lost the wall (the mock's or the tracker's own loss): the next lock logs the relocalisation time
        public void OnTrackerLost(double t)
        {
            if (_lostAt < 0) _lostAt = t;
            Write("Tracking: t=" + SpikeStatsRule.Num(t) + " tracker lost ok=" + Successes + " fail=" + Failures);
        }

        // The tracker failed one localisation
        public void OnFailure(double t) => Failures++;

        // "Next zone": the visitor walks to the next zone; the next success logs the time it took
        public void MarkZone(double t)
        {
            _zoneAt = t;
            Write("Tracking: t=" + SpikeStatsRule.Num(t) + " next zone: walking");
        }

        // Start measuring the camera's jitter (the tablet held still)
        public void BeginHoldStill(double t)
        {
            _holdPos.Clear(); _holdRot.Clear();
            _holdStart = t;
        }

        // One frame's camera pose: the walk's path grows; while holding still, a sample, and the jitter line once the time is up
        public void OnCamera(double t, Pose camera)
        {
            if (_lastCamera.HasValue) PathM += (camera.position - _lastCamera.Value).magnitude;
            _lastCamera = camera.position;
            if (_holdStart < 0) return;
            _holdPos.Add(camera.position);
            _holdRot.Add(camera.rotation);
            if (t - _holdStart < TrackingSpikeRule.HoldStillSeconds) return;
            Write(TrackingSpikeRule.JitterLine(TrackingSpikeRule.Jitter(_holdPos, _holdRot), t - _holdStart));
            _holdStart = -1;
        }

        // A drift walk's tap: Left starts a new walk (the path counts from it), Right, then Back (the left mark again); from the second, the summary
        public void OnTap(DriftTap tap)
        {
            if (tap.Name == TapLeft) { _taps.Clear(); PathM = 0; }
            tap.PathM = PathM;
            _taps.Add(tap);
            Write(TrackingSpikeRule.TapLine(tap, TrackingSpikeRule.AimErrorCm(tap)));
            if (_taps.Count >= 2) Write(TrackingSpikeRule.DriftLine(_taps));
        }

        private void Write(string line)
        {
            LastLine = line;
            _write(line);
        }
    }
}
