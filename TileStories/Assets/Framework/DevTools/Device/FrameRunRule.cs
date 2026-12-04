using System.Collections.Generic;

namespace TileStories.DevTools
{
    // A dev panel frame-time run's scenes, summary and log line, pure.
    // One frame-time run of the dev panel (T4 tablet session): its scenes, its summary and the one log line it writes.
    // A run settles, then samples every frame for RunSeconds: the frame time (unscaled delta), the CPU and GPU work from
    // FrameTimingManager (NaN when the phone gives none) and the memory in use. Pure: the section hands the samples.
    public sealed class FrameRunSummary
    {
        public string Scene = "";
        public double Seconds;
        public int Frames;
        public double P50Ms = double.NaN, P95Ms = double.NaN, MaxMs = double.NaN;
        public double CpuP50Ms = double.NaN, CpuP95Ms = double.NaN;
        public double GpuP50Ms = double.NaN, GpuP95Ms = double.NaN;
        public double MemStartMb = double.NaN, MemMaxMb = double.NaN;
    }

    public static class FrameRunRule
    {
        // The four scenes of the session (On tap: one run per recipe the build has; none before M3d)
        public const string Wall = "wall", Card = "card-half", OnTap = "ontap", Tour = "tour-step";
        public const float RunSeconds = 30f;
        public const float SettleSeconds = 2f;

        // Summarise one run's samples (frame ms each frame; cpu / gpu ms where the phone gave them; memory MB each frame)
        public static FrameRunSummary Summarise(string scene, double seconds, IReadOnlyList<double> frameMs, IReadOnlyList<double> cpuMs,
            IReadOnlyList<double> gpuMs, IReadOnlyList<double> memMb)
        {
            return new FrameRunSummary
            {
                Scene = scene ?? "",
                Seconds = seconds,
                Frames = frameMs != null ? frameMs.Count : 0,
                P50Ms = SpikeStatsRule.Percentile(frameMs, 50),
                P95Ms = SpikeStatsRule.Percentile(frameMs, 95),
                MaxMs = SpikeStatsRule.Max(frameMs),
                CpuP50Ms = SpikeStatsRule.Percentile(cpuMs, 50),
                CpuP95Ms = SpikeStatsRule.Percentile(cpuMs, 95),
                GpuP50Ms = SpikeStatsRule.Percentile(gpuMs, 50),
                GpuP95Ms = SpikeStatsRule.Percentile(gpuMs, 95),
                MemStartMb = memMb != null && memMb.Count > 0 ? memMb[0] : double.NaN,
                MemMaxMb = SpikeStatsRule.Max(memMb),
            };
        }

        // The run's one log line: "FrameRun: scene=wall secs=30.0 frames=1795 p50=16.6 p95=18.1 max=41.0 cpu=9.1/12.0 gpu=7.2/8.0 mem=410/432MB"
        public static string LogLine(FrameRunSummary s) =>
            "FrameRun: scene=" + s.Scene + " secs=" + SpikeStatsRule.Num(s.Seconds) + " frames=" + s.Frames
            + " p50=" + SpikeStatsRule.Num(s.P50Ms) + " p95=" + SpikeStatsRule.Num(s.P95Ms) + " max=" + SpikeStatsRule.Num(s.MaxMs)
            + " cpu=" + SpikeStatsRule.Num(s.CpuP50Ms) + "/" + SpikeStatsRule.Num(s.CpuP95Ms)
            + " gpu=" + SpikeStatsRule.Num(s.GpuP50Ms) + "/" + SpikeStatsRule.Num(s.GpuP95Ms)
            + " mem=" + SpikeStatsRule.Num(s.MemStartMb, "0") + "/" + SpikeStatsRule.Num(s.MemMaxMb, "0") + "MB";

        // The overlay's words for a run in progress (or done when left is 0)
        public static string Live(FrameRunSummary s, double left) =>
            s.Scene + (left > 0 ? "  " + SpikeStatsRule.Num(left, "0") + " s left" : "  done") + "\n"
            + "p50 " + SpikeStatsRule.Num(s.P50Ms) + "  p95 " + SpikeStatsRule.Num(s.P95Ms) + "  max " + SpikeStatsRule.Num(s.MaxMs) + " ms\n"
            + "CPU " + SpikeStatsRule.Num(s.CpuP50Ms) + "  GPU " + SpikeStatsRule.Num(s.GpuP50Ms) + " ms  mem " + SpikeStatsRule.Num(s.MemMaxMb, "0") + " MB";
    }
}
