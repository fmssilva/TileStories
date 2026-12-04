using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // The study's two automatic events, on the app's own object: `frame perf` once a minute and `app error`.
    //   - frame perf: ms = the p95 of the minute's frame times (StudyEventRule.FrameP95: the frame's work time, AppDevice.LastFrameMs,
    //     where the phone gives it, else the frame's interval); what = the thermal state (AppDevice.Thermal through
    //     DeviceTierRule.Warning: none | imminent | throttling; none while no port runs). The frames are kept only while a session is open.
    //   - app error: an error or an exception of Unity's log, its first 40 characters; at most MaxErrors a session; an error raised
    //     while one is being written is not logged (never re-entrant).
    public sealed class StudySampler : MonoBehaviour
    {
        public const int MaxErrors = 20;

        // The minute, in seconds (a test shortens it)
        public float MinuteS = StudyEventRule.FrameMinuteMs / 1000f;

        private readonly List<double> _frameMs = new List<double>();
        private float _sinceFlush;
        private int _errors;
        private string _errorsSession = "";
        private bool _writing;

        private void OnEnable() => Application.logMessageReceived += OnLog;
        private void OnDisable() => Application.logMessageReceived -= OnLog;

        private void Update()
        {
            var session = AppMetrics.Session;
            if (session == null || session.SessionId == "")
            {
                _frameMs.Clear();
                _sinceFlush = 0f;
                return;
            }
            Sample(AppDevice.LastFrameMs ?? Time.unscaledDeltaTime * 1000.0, Time.unscaledDeltaTime);
        }

        // One frame's time kept (a test plants its own); the minute's end writes it
        public void Sample(double frameMs, float dtS)
        {
            _frameMs.Add(frameMs);
            _sinceFlush += dtS;
            if (_sinceFlush >= MinuteS) Flush();
        }

        // Write the minute's p95 now and start the next minute; false when no frame was kept
        public bool Flush()
        {
            double? p95 = StudyEventRule.FrameP95(_frameMs);
            _frameMs.Clear();
            _sinceFlush = 0f;
            if (!p95.HasValue) return false;
            AppMetrics.Log("frame", "perf", ThermalWhat(DeviceTierRule.Warning(AppDevice.Thermal)), p95);
            return true;
        }

        // The thermal state's word in frame perf's what
        public static string ThermalWhat(ThermalWarning warning) => warning.ToString().ToLowerInvariant();

        private void OnLog(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception) Error(condition);
        }

        // Write one `app error` (Unity's log calls it for every error and exception); false when none was written
        public bool Error(string condition)
        {
            var session = AppMetrics.Session;
            if (_writing || session == null || session.SessionId == "") return false;
            if (_errorsSession != session.SessionId)
            {
                _errorsSession = session.SessionId;
                _errors = 0;
            }
            if (_errors >= MaxErrors) return false;
            _errors++;
            _writing = true;
            try { return session.Log("app", "error", condition); }
            finally { _writing = false; }
        }
    }
}
