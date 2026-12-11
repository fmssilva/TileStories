using System;
using System.Linq;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // The guide's strip at the card's foot while the guide speaks and the card is on the screen (Half, Full).
    // WP-123 (WP6 option A): a soft glass panel (TsPanel glass: the App tab's --ts-glass-panel) with one caption line -- the sentence being
    // said, the word being said lit by the App tab's read-along (the host's reading target) -- over the Mini's controls in the Mini's order: -10 s · the capsule (ring = the visit's
    // progress; a tap pauses, WP-124) · the voice wave · pause (the same as the capsule) · Up, always there (WP-131: the guide's options).
    // The Mini's "Controls while the guide talks" (guide.json > tour.mini_ctl) drives it too: Stop joins before Up with "pausestop"; "line"
    // keeps the caption, the wave and Up, and a tap on the line pauses. Passive: the host's Tick reads the tour host; no tour state here.
    public sealed class GuideCardStrip : TsPanel
    {
        public new const string Block = "guide-strip";
        public const string CaptionName = "guide-strip-caption", BackName = "guide-strip-back10", CapsuleName = "guide-strip-capsule";
        public const string WaveName = "guide-strip-wave", PauseName = "guide-strip-pause", StopName = "guide-strip-stop", UpName = "guide-strip-up";

        private readonly Func<GuideTourHost> _host;
        private readonly Func<TourSettings> _settings;
        private readonly Label _caption = new() { name = CaptionName };
        private readonly VisualElement _row = new() { name = "guide-strip-row" };
        private readonly Clickable _lineTap;
        private string _controls;

        public GuideCardStrip(Func<GuideTourHost> host, Func<TourSettings> settings) : base("glass")
        {
            _host = host;
            _settings = settings;
            name = Block;
            AddToClassList(Block);
            _caption.AddToClassList(Block + "__caption");
            _lineTap = new Clickable(TogglePause);
            Add(_caption);
            _row.AddToClassList(Block + "__row");
            Add(_row);
            Wave = new TsVoiceWave { name = WaveName };
            Wave.AddToClassList(Block + "__wave");
            Up = new TsIconButton("up", "glass", "s", () => UpTapped?.Invoke()) { name = UpName };
            Up.AddToClassList(Block + "__up");
        }

        // The visitor's Captions (Settings > The guide); on until the Settings page has the switch
        public Func<bool> CaptionsOn { get; set; } = () => true;

        // Up: open the guide's options (GuideOptionsSheet, WP-125)
        public event Action UpTapped;

        // Stop (the "pausestop" controls): true = ask first ("Stop the visit?"), false = stop at once
        public event Action<bool> StopTapped;

        public Label Caption => _caption;
        public VisualElement Row => _row;
        public TsIconButton Back { get; private set; }
        public GuideCapsule Capsule { get; private set; }
        public TsVoiceWave Wave { get; }
        public TsIconButton Pause { get; private set; }
        public TsIconButton Stop { get; private set; }
        public TsIconButton Up { get; }

        // Follow the tour: the controls the setting asks for, the sentence with its word, the ring, paused or speaking
        public void Tick()
        {
            var runner = _host()?.Runner;
            if (runner == null) return;
            string controls = _settings()?.mini_ctl ?? MiniRule.ControlsPause;
            if (controls != _controls) Rebuild(controls);
            bool paused = runner.Phase == TourPhase.Paused;
            var words = _host().Caption?.Words.ToList();
            // - the sentence in plain words; the word being said lights through the App tab's read-along (TsReadAlong), never a tag
            string line = CaptionsOn() ? GuideMiniRule.Sentence(words, runner.Word >= 0 ? runner.Word : 0) : "";
            _caption.text = line;
            _caption.style.display = string.IsNullOrEmpty(line) ? DisplayStyle.None : DisplayStyle.Flex;
            Wave.Speaking = runner.Phase == TourPhase.Speaking;
            if (Capsule != null)
            {
                Capsule.Progress = GuideMiniRule.Progress(runner.Index, runner.Steps.Count);
                Capsule.Paused = paused;
                Capsule.tooltip = AppWords.Get(paused ? "gcap_resume" : "gcap_pause");
            }
            if (Pause != null)
            {
                Pause.Icon = paused ? "play" : "pause";
                Pause.tooltip = AppWords.Get(paused ? "gcap_resume" : "gcap_pause");
            }
            Up.tooltip = AppWords.Get("dock_open");
        }

        private void Rebuild(string controls)
        {
            _controls = controls;
            _row.Clear();
            Back = null;
            Capsule = null;
            Pause = Stop = null;
            bool line = controls == MiniRule.ControlsLine;
            // - Tap on the line: the caption is the pause (no buttons but Up)
            _caption.RemoveManipulator(_lineTap);
            _caption.pickingMode = line ? PickingMode.Position : PickingMode.Ignore;
            if (line) _caption.AddManipulator(_lineTap);
            if (!line)
            {
                Back = new TsIconButton("back10", "glass", "s", () => _host()?.Runner?.SeekBy(-TourRunner.SeekS)) { name = BackName, tooltip = AppWords.Get("dock_back10") };
                _row.Add(Back);
                Capsule = new GuideCapsule(AvatarBadgeRule.M) { name = CapsuleName, Voice = () => _host()?.Voice?.Player?.Level ?? 0f };
                Capsule.clicked += TogglePause;
                _row.Add(Capsule);
            }
            _row.Add(Wave);
            if (!line)
            {
                // - WP-124: the pause and a tap on the capsule are the same
                Pause = new TsIconButton("pause", "main", "l", TogglePause) { name = PauseName };
                Pause.AddToClassList(Block + "__pause");
                _row.Add(Pause);
            }
            if (MiniRule.StopButtonShown(controls, true))
            {
                Stop = new TsIconButton("stop", "glass", "s", () => StopTapped?.Invoke(MiniRule.CloseAsks(true, _settings()?.stop_undo))) { name = StopName, tooltip = AppWords.Get("guide_stop_ask") };
                _row.Add(Stop);
            }
            _row.Add(Up);
        }

        private void TogglePause()
        {
            var runner = _host()?.Runner;
            if (runner == null) return;
            if (runner.Phase == TourPhase.Paused) runner.Resume();
            else runner.Pause();
        }
    }
}
