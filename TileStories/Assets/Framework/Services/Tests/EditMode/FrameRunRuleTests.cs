using System.Collections.Generic;
using NUnit.Framework;
using TileStories.DevTools;

namespace TileStories.Tests
{
    // The dev panel's frame-time run: percentiles, the summary, its FrameRun line.
    // The dev panel's frame-time run (T4 tablet session): nearest-rank percentiles, the run's summary (a phone without GPU timings
    // reads "na", never 0) and the one FrameRun line the session reads in logcat.
    [Category("Services")]
    public class FrameRunRuleTests
    {
        private static List<double> OneToHundred()
        {
            var v = new List<double>();
            for (int i = 100; i >= 1; i--) v.Add(i);   // unsorted on purpose
            return v;
        }

        [Test]
        public void Percentile_IsTheNearestRankValue_AndMaxTheLargest_NaNWhenEmpty()
        {
            var v = OneToHundred();
            Assert.AreEqual(50, SpikeStatsRule.Percentile(v, 50));
            Assert.AreEqual(95, SpikeStatsRule.Percentile(v, 95));
            Assert.AreEqual(1, SpikeStatsRule.Percentile(v, 0), "p0 is the smallest");
            Assert.AreEqual(5, SpikeStatsRule.Percentile(v, 5));
            Assert.AreEqual(100, SpikeStatsRule.Max(v));
            Assert.AreEqual(2, SpikeStatsRule.Percentile(new List<double> { 3, 1, 2 }, 50), "a real sample, never an interpolation");
            Assert.IsNaN(SpikeStatsRule.Percentile(new List<double>(), 50));
            Assert.IsNaN(SpikeStatsRule.Max(null));
        }

        [Test]
        public void Summarise_ReadsEachSeries_AndAPhoneWithoutGpuTimingsSaysNa()
        {
            var frames = OneToHundred();
            var cpu = new List<double> { 8, 9, 10, 30 };
            var mem = new List<double> { 400, 410, 432, 420 };
            var s = FrameRunRule.Summarise(FrameRunRule.Card, 30.04, frames, cpu, new List<double>(), mem);
            Assert.AreEqual(100, s.Frames);
            Assert.AreEqual(50, s.P50Ms);
            Assert.AreEqual(95, s.P95Ms);
            Assert.AreEqual(100, s.MaxMs);
            Assert.AreEqual(9, s.CpuP50Ms);
            Assert.AreEqual(30, s.CpuP95Ms);
            Assert.IsNaN(s.GpuP50Ms);
            Assert.AreEqual(400, s.MemStartMb, "the memory when the run began");
            Assert.AreEqual(432, s.MemMaxMb);
            Assert.AreEqual("FrameRun: scene=card-half secs=30.0 frames=100 p50=50.0 p95=95.0 max=100.0 cpu=9.0/30.0 gpu=na/na mem=400/432MB",
                FrameRunRule.LogLine(s));
        }

        [Test]
        public void Live_SaysTheSecondsLeft_ThenDone()
        {
            var s = FrameRunRule.Summarise(FrameRunRule.Wall, 12, new List<double> { 16.6, 16.8 }, null, null, null);
            StringAssert.StartsWith("wall  18 s left\np50 16.6  p95 16.8  max 16.8 ms\n", FrameRunRule.Live(s, 18));
            StringAssert.StartsWith("wall  done\n", FrameRunRule.Live(s, 0));
            StringAssert.Contains("mem na MB", FrameRunRule.Live(s, 0), "no memory reading: na");
        }
    }
}
