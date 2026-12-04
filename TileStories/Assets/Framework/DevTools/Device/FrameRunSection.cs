using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;
using static TileStories.DevTools.DevPanelParts;

namespace TileStories.DevTools
{
    // The dev panel's "Frame time" section (T4 tablet session; developer English).
    // One button per scene: the wall at rest, a card open at Half, the tour's first step (On tap: one per recipe the build has; none
    // before M3d), and Run all. A press closes the panel, sets the scene up, settles SettleSeconds, then samples every frame for
    // RunSeconds: the frame time, the CPU and GPU work from FrameTimingManager and the memory in use (ProfilerRecorder "System Used
    // Memory"). A small plate over the camera shows the numbers live; at the end one `FrameRun:` line goes to the log
    // (adb logcat -s TileStories) and the plate keeps the summary (a tap hides it).
    public sealed class FrameRunSection : VisualElement
    {
        private readonly Func<VisualElement> _devRoot;
        private readonly Func<VisualElement> _panel;
        private readonly Queue<string> _queue = new Queue<string>();
        private readonly List<double> _frame = new List<double>(), _cpu = new List<double>(), _gpu = new List<double>(), _mem = new List<double>();
        private readonly FrameTiming[] _timing = new FrameTiming[1];
        private ProfilerRecorder _memory;
        private DevTicker _ticker;
        private string _scene;
        private double _elapsed;
        private bool _measuring;

        // A run's lengths (the session's 30 s; tests shorten them)
        public float RunSeconds { get; set; } = FrameRunRule.RunSeconds;
        public float SettleSeconds { get; set; } = FrameRunRule.SettleSeconds;

        public Button WallButton { get; }
        public Button CardButton { get; }
        public Button TourButton { get; }
        public Button RunAllButton { get; }
        public Button StopButton { get; }
        public Label Readout { get; }
        // The plate over the camera (null until the first run)
        public VisualElement Plate { get; private set; }
        public Label PlateText { get; private set; }
        public bool Running => _scene != null;
        public FrameRunSummary Last { get; private set; }

        // devRoot: where the plate goes (the dev document's root); panel: the settings panel a run closes
        public FrameRunSection(Func<VisualElement> devRoot = null, Func<VisualElement> panel = null)
        {
            _devRoot = devRoot;
            _panel = panel;
            name = "frame-run";
            Add(Text("Each run closes this panel, settles " + FrameRunRule.SettleSeconds + " s, measures " + FrameRunRule.RunSeconds
                + " s and logs one `FrameRun:` line (adb logcat -s TileStories). Tap the plate to stop; tap the frame-time line to come back.", 12, Dim));
            WallButton = Action("Wall at rest", "frame-run-wall", () => Start(FrameRunRule.Wall));
            CardButton = Action("Card open (half)", "frame-run-card", () => Start(FrameRunRule.Card));
            TourButton = Action("Tour step", "frame-run-tour", () => Start(FrameRunRule.Tour));
            RunAllButton = Action("Run all", "frame-run-all", () => Start(FrameRunRule.Wall, FrameRunRule.Card, FrameRunRule.Tour));
            StopButton = Action("Stop", "frame-run-stop", Stop);
            Add(Buttons(8, 100, WallButton, CardButton));
            Add(Buttons(2, 100, TourButton, RunAllButton));
            Add(Buttons(2, 100, StopButton));
            Add(Text("On tap: no recipe in this build yet (its runs come with M3d).", 12, Dim));
            Readout = Text("No run yet.", 13, Color.white, "frame-run-readout");
            Readout.style.marginTop = 8;
            Add(Readout);
        }

        // Run these scenes one after another
        public void Start(params string[] scenes)
        {
            Stop();
            foreach (var s in scenes) _queue.Enqueue(s);
            if (_ticker == null) { _ticker = DevTicker.Make("DevFrameRun"); _ticker.Tick += Tick; }
            if (!_memory.Valid) _memory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory");
            var panel = _panel?.Invoke();
            if (panel != null) panel.style.display = DisplayStyle.None;
            EnsurePlate();
            Next();
        }

        // Stop the run (nothing is logged for an unfinished scene) and put every scene back at rest
        public void Stop()
        {
            _queue.Clear();
            if (_scene != null) TearDown(_scene);
            _scene = null;
            _measuring = false;
            if (_ticker != null) { _ticker.Dispose(); _ticker = null; }
            if (_memory.Valid) _memory.Dispose();
        }

        private void Next()
        {
            if (_scene != null) TearDown(_scene);
            _scene = _queue.Count > 0 ? _queue.Dequeue() : null;
            if (_scene == null) { Stop(); return; }
            _frame.Clear(); _cpu.Clear(); _gpu.Clear(); _mem.Clear();
            _elapsed = 0; _measuring = false;
            string missing = SetUp(_scene);
            if (missing == null) { PlateText.text = _scene + "  settling\n(tap to stop)"; return; }
            Readout.text = _scene + ": " + missing;
            TsLog.Info("FrameRun: scene=" + _scene + " skipped (" + missing + ")");
            Next();
        }

        private void Tick()
        {
            if (_scene == null) return;
            double dt = Time.unscaledDeltaTime;
            _elapsed += dt;
            if (_scene == FrameRunRule.Card) HoldTheCardAtHalf();
            if (!_measuring)
            {
                if (_elapsed < SettleSeconds) return;
                _measuring = true; _elapsed = 0;
                return;
            }
            _frame.Add(dt * 1000.0);
            FrameTimingManager.CaptureFrameTimings();
            if (FrameTimingManager.GetLatestTimings(1, _timing) > 0)
            {
                if (_timing[0].cpuFrameTime > 0) _cpu.Add(_timing[0].cpuFrameTime);
                if (_timing[0].gpuFrameTime > 0) _gpu.Add(_timing[0].gpuFrameTime);
            }
            if (_memory.Valid) _mem.Add(_memory.LastValue / (1024.0 * 1024.0));
            var summary = FrameRunRule.Summarise(_scene, _elapsed, _frame, _cpu, _gpu, _mem);
            if (_elapsed < RunSeconds)
            {
                if (_frame.Count % 15 == 1) PlateText.text = FrameRunRule.Live(summary, RunSeconds - _elapsed) + "\n(tap to stop)";
                return;
            }
            Last = summary;
            string line = FrameRunRule.LogLine(summary);
            TsLog.Info(line);
            PlateText.text = FrameRunRule.Live(summary, 0);
            Readout.text = (Readout.text.StartsWith("No run") ? "" : Readout.text + "\n") + line.Substring("FrameRun: ".Length);
            Next();
        }

        // ---- the scenes ----

        // Set the scene up; null when it runs, else what it misses
        private static string SetUp(string scene)
        {
            if (scene == FrameRunRule.Wall) SelectionEventBus.Clear();
            else if (scene == FrameRunRule.Card)
            {
                string poi = FirstPlace();
                if (poi.Length == 0) return "no place on this wall";
                if (SelectionEventBus.CurrentPoiId != poi) SelectionEventBus.Select(poi);
            }
            else if (scene == FrameRunRule.Tour)
            {
                var voice = UnityEngine.Object.FindAnyObjectByType<TourStepVoice>();
                if (voice == null) return "this scene has no tour step";
                voice.PlayFirstStep();
            }
            return null;
        }

        private static void TearDown(string scene)
        {
            if (scene == FrameRunRule.Card) SelectionEventBus.Clear();
        }

        // The card opens at its own first stop; the run measures it at Half
        private static void HoldTheCardAtHalf()
        {
            var host = UnityEngine.Object.FindAnyObjectByType<PoiCardHost>();
            var sheet = host != null ? host.Sheet : null;
            if (sheet != null && sheet.IsOpen && sheet.Stop != SheetStopRule.Stop.Half) sheet.SetStop(SheetStopRule.Stop.Half);
        }

        private static string FirstPlace()
        {
            var session = UnityEngine.Object.FindAnyObjectByType<WallSession>();
            if (session == null) return "";
            foreach (var m in session.SpawnedMarkers)
                if (m != null && !string.IsNullOrEmpty(m.PoiId)) return m.PoiId;
            return "";
        }

        // ---- the plate over the camera ----

        private void EnsurePlate()
        {
            var host = _devRoot?.Invoke() ?? this;
            if (Plate == null)
            {
                Plate = DevPanelParts.Plate("frame-run-plate");
                Plate.style.left = 8;
                PlateText = Text("", 12, Color.white, "frame-run-plate-text");
                Plate.Add(PlateText);
                // - a tap stops a run, or puts the last summary away
                Plate.RegisterCallback<ClickEvent>(_ => { if (Running) { Stop(); PlateText.text = "stopped"; } else Plate.style.display = DisplayStyle.None; });
            }
            if (Plate.parent != host) host.Add(Plate);
            // - under the app's top row (its search and buttons stay readable), the frame-time line's corner kept free
            Plate.style.top = 72 + TopInset(host);
            Plate.style.display = DisplayStyle.Flex;
            Plate.BringToFront();
        }
    }
}
