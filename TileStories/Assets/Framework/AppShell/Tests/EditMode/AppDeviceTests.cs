using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The phone's tier on planted frames, and frame perf's thermal state.
    // The phone's tier for the app (AppDevice, fed by AppDeviceHost) on planted frames: the warm-up's measure wins over the hint, too few
    // frames keep the hint; frame perf writes the thermal state (none with no port, throttling with a planted one); the Editor's own
    // frames (no timings) leave the hint deciding. Every static is put back.
    [Category("AppShell")]
    public class AppDeviceTests
    {
        private sealed class Hot : IThermalState
        {
            public ThermalWarning Warning => ThermalWarning.Throttling;
        }

        private string _root;
        private StudySession _saved;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "ts_device_" + Guid.NewGuid().ToString("N"));
            _saved = AppMetrics.Session;
            AppDevice.ResetStaticState();
        }

        [TearDown]
        public void TearDown()
        {
            AppMetrics.Session = _saved;
            AppDevice.ResetStaticState();
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        // A warm-up of `frames` frames at `ms`, then the rest of the warm-up's seconds without timings
        private static void Warmup(int frames, double ms)
        {
            for (int i = 0; i < frames; i++) AppDevice.Frame(ms, 0.01);
            AppDevice.Frame(null, new DeviceTierPolicy().warmup_s);
        }

        [Test]
        public void TheWarmup_30FramesAt30ms_Low_At8ms_High_10Frames_TheHint()
        {
            var fourGb = new DeviceHint(4096);
            AppDevice.Begin(fourGb);
            Assert.AreEqual((DeviceTier.Mid, false, true), (AppDevice.Tier, AppDevice.State.Measured, AppDevice.Warming), "4 GB: Mid from the hint while it warms up");
            int told = 0;
            AppDevice.Changed += () => told++;
            Warmup(30, 30);
            Assert.AreEqual((DeviceTier.Low, true, false), (AppDevice.Tier, AppDevice.State.Measured, AppDevice.Warming), "30 frames at 30 ms: Low, measured");
            Assert.AreEqual((30, 30.0), (AppDevice.WarmupFrames, AppDevice.WarmupMedianMs));
            Assert.AreEqual(1, told, "one change told");

            AppDevice.Begin(fourGb);
            Warmup(30, 8);
            Assert.AreEqual((DeviceTier.High, true), (AppDevice.Tier, AppDevice.State.Measured), "at 8 ms: High");

            AppDevice.Begin(fourGb);
            Warmup(10, 8);
            Assert.AreEqual((DeviceTier.Mid, false, 10), (AppDevice.Tier, AppDevice.State.Measured, AppDevice.WarmupFrames), "10 frames: too few, the hint (4 GB: Mid)");
        }

        [Test]
        public void TheEditorsFrames_GiveNoTimings_TheHintDecides()
        {
            AppDevice.Begin(new DeviceHint(SystemInfo.systemMemorySize));
            var buffer = new FrameTiming[1];
            for (int i = 0; i < 400; i++) AppDevice.Frame(AppDeviceHost.FrameMs(buffer), 0.01);
            Assert.IsFalse(AppDevice.Warming, "precondition: the warm-up's seconds passed");
            Assert.AreEqual(DeviceTierRule.FromHint(AppDevice.Hint, null), AppDevice.Tier, "no frames in Edit Mode: the phone's memory decides");
            Assert.IsFalse(AppDevice.State.Measured);
        }

        [Test]
        public void FramePerf_WritesTheThermalState_NoneWithNoPort_ThrottlingWithAPlantedOne()
        {
            var store = new MemoryCardStateStore();
            var session = new StudySession(() => store, () => _root, AppMetricEvents.Build(), "1.0.0", 1);
            session.Answer(true);
            AppMetrics.Session = session;
            var go = new GameObject("sampler");
            try
            {
                var sampler = go.AddComponent<StudySampler>();
                sampler.Sample(16, 0.016f);
                Assert.IsTrue(sampler.Flush());
                AppDevice.Thermal = new Hot();
                sampler.Sample(40, 0.04f);
                Assert.IsTrue(sampler.Flush());
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
            var perf = SessionLineRule.Events(File.ReadAllText(session.Sink.PathOf(session.SessionId)), out int broken)
                .Select(e => e.ToDictionary(p => p.Key, p => p.Value)).Where(e => (string)e["feature"] == "frame").Select(e => (string)e["what"]).ToList();
            Assert.AreEqual(0, broken);
            CollectionAssert.AreEqual(new[] { "none", "throttling" }, perf, "frame perf's what: the thermal state");
        }
    }
}
