using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // The guide's options: the sheet the card's guide strip's Up opens (WP-125, WP7 screen 14).
    // On TsSheet, stacked over the card (the App tab's --ts-glass-stack, ST-88), low, no grabber, no head: the minimise chevron tucked in its top-right corner, the step's
    // words from its top (the sentence being said), the time bar of the line (TsProgress), the controls -- speed (TsChip, 0.5x-2x: GV-04),
    // previous, -10 s, pause (the same as the capsule), +10 s, next, Stop ("Stop the visit?") -- the questions to ask (TsChip suggestions,
    // when the place offers any) and the Ask field with its mic (AR-12: until the Ask lands, asking opens the guide's panel). No "Azu ·
    // stop n of m", no Aa, no resize, no drawing of Azu. While the visitor types, the phone's keyboard lifts the sheet so the field stays in
    // view (WP-133: TouchScreenKeyboard.area, in the panel's points). Passive: Tick reads the tour host; no tour state here.
    public sealed class GuideOptionsSheet : TsSheet
    {
        public new const string Block = "guide-options";
        public const string DownName = "guide-options-down", WordsName = "guide-options-words", SpeedName = "guide-options-speed";
        public const string PrevName = "guide-options-prev", BackName = "guide-options-back10", PauseName = "guide-options-pause";
        public const string FwdName = "guide-options-fwd10", NextName = "guide-options-next", StopName = "guide-options-stop";
        public const string QuestionsName = "guide-options-questions", AskName = "guide-options-ask", MicName = "guide-options-mic";

        private readonly Func<GuideTourHost> _host;
        private readonly Func<TourSettings> _settings;
        private readonly Label _elapsed = new() { name = "guide-options-elapsed", pickingMode = PickingMode.Ignore };
        private readonly Label _length = new() { name = "guide-options-length", pickingMode = PickingMode.Ignore };
        private readonly ScrollView _questions = new(ScrollViewMode.Horizontal) { name = QuestionsName };
        private string _asked = "";

        public GuideOptionsSheet(Func<GuideTourHost> host, Func<TourSettings> settings) : base("", "", "half")
        {
            _host = host;
            _settings = settings;
            name = Block;
            AddToClassList(Block);
            GrabberOff = true;
            Stacked = true;
            Surface.AddToClassList(Block + "__surface");
            // - WP-125: no head (title, line, its close): the chevron in the corner minimises
            var head = Surface.Q("head");
            if (head != null) head.style.display = DisplayStyle.None;
            Down = new TsIconButton("down", "glass", "s", () => Minimised?.Invoke()) { name = DownName, tooltip = AppWords.Get("dock_small") };
            Down.AddToClassList(Block + "__down");
            Surface.Add(Down);

            Words = new TsText("", "heading") { name = WordsName };
            Words.AddToClassList(Block + "__words");
            Add(Words);

            var time = new VisualElement { name = "guide-options-time", pickingMode = PickingMode.Ignore };
            time.AddToClassList(Block + "__time");
            _elapsed.AddToClassList(Block + "__clock");
            _length.AddToClassList(Block + "__clock");
            TimeBar = new TsProgress("bar", 0f) { name = "guide-options-bar" };
            TimeBar.AddToClassList(Block + "__bar");
            time.Add(_elapsed);
            time.Add(TimeBar);
            time.Add(_length);
            Add(time);

            var controls = new VisualElement { name = "guide-options-controls" };
            controls.AddToClassList(Block + "__controls");
            Speed = new TsChip("1x", "filter", false, NextSpeed) { name = SpeedName };
            PrevButton = new TsIconButton("prev", "glass", "s", () => Runner?.Previous()) { name = PrevName, tooltip = AppWords.Get("dock_seek") };
            BackButton = new TsIconButton("back10", "glass", "s", () => Runner?.SeekBy(-TourRunner.SeekS)) { name = BackName, tooltip = AppWords.Get("dock_back10") };
            PauseButton = new TsIconButton("pause", "main", "l", TogglePause) { name = PauseName };
            FwdButton = new TsIconButton("fwd10", "glass", "s", () => Runner?.SeekBy(TourRunner.SeekS)) { name = FwdName, tooltip = AppWords.Get("dock_fwd10") };
            NextButton = new TsIconButton("next", "glass", "s", () => Runner?.Next()) { name = NextName, tooltip = AppWords.Get("dock_seek") };
            StopButton = new TsIconButton("stop", "glass", "s", () => StopTapped?.Invoke(MiniRule.CloseAsks(true, _settings()?.stop_undo))) { name = StopName, tooltip = AppWords.Get("guide_stop_ask") };
            foreach (var c in new VisualElement[] { Speed, PrevButton, BackButton, PauseButton, FwdButton, NextButton, StopButton }) controls.Add(c);
            Add(controls);

            _questions.AddToClassList(Block + "__questions");
            _questions.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            Add(_questions);

            var ask = new VisualElement { name = "guide-options-ask-row" };
            ask.AddToClassList(Block + "__ask");
            Ask = new TsField("text", AppWords.Get("dock_ask_ph").Replace("{name}", AppWords.Get("mascot_called"))) { name = AskName };
            Ask.AddToClassList(Block + "__field");
            Ask.Input.RegisterCallback<KeyDownEvent>(e =>
            {
                if (e.keyCode != KeyCode.Return && e.keyCode != KeyCode.KeypadEnter) return;
                Send(Ask.Value);
            });
            Mic = new TsIconButton("mic", "glass", "m", () => Send(Ask.Value)) { name = MicName, tooltip = AppWords.Get("dock_voice") };
            ask.Add(Ask);
            ask.Add(Mic);
            Add(ask);
        }

        // The phone's keyboard height in the panel's points while it is open (0: closed); a test sets its own
        public static Func<VisualElement, float> KeyboardHeight { get; set; } = DeviceKeyboardHeight;

        // Back to the device's own keyboard reading (StaticState.ResetAll)
        public static void ResetStaticState() => KeyboardHeight = DeviceKeyboardHeight;

        // The questions this place offers to ask (none: the row hides)
        public Func<IReadOnlyList<string>> Questions { get; set; } = () => Array.Empty<string>();

        // The chevron: back to the strip
        public event Action Minimised;

        // Stop: true = ask first ("Stop the visit?"), false = stop at once
        public event Action<bool> StopTapped;

        // A question asked (a chip, the field's Enter, the mic): the words
        public event Action<string> Asked;

        public TsIconButton Down { get; }
        public TsText Words { get; }
        public TsProgress TimeBar { get; }
        public TsChip Speed { get; }
        public TsIconButton PrevButton { get; }
        public TsIconButton BackButton { get; }
        public TsIconButton PauseButton { get; }
        public TsIconButton FwdButton { get; }
        public TsIconButton NextButton { get; }
        public TsIconButton StopButton { get; }
        public ScrollView QuestionsRow => _questions;
        public TsField Ask { get; }
        public TsIconButton Mic { get; }
        // How far the keyboard lifts the sheet now (panel points)
        public float Lift { get; private set; }

        private TourRunner Runner => _host()?.Runner;
        private GuideVoicePlayer Player => _host()?.Voice?.Player;

        // Follow the tour: the words, the time, the speed, paused or not, the questions, the keyboard
        public void Tick()
        {
            var runner = Runner;
            if (runner == null) return;
            var words = _host().Caption?.WordLabels.Select(l => l.text).ToList();
            Words.Words = GuideMiniRule.Sentence(words, Math.Max(0, runner.Word));
            bool paused = runner.Phase == TourPhase.Paused;
            PauseButton.Icon = paused ? "play" : "pause";
            PauseButton.tooltip = AppWords.Get(paused ? "gcap_resume" : "gcap_pause");
            var player = Player;
            double length = player?.Length ?? 0, elapsed = player?.Elapsed ?? 0;
            TimeBar.Value = length > 0 ? (float)(elapsed / length) : 0f;
            _elapsed.text = Clock(elapsed);
            _length.text = Clock(length);
            float speed = player?.Speed ?? AudioSpeedRule.Normal;
            Speed.Words = SpeedWords(speed);
            Speed.tooltip = AppWords.Get("dock_speed").Replace("{0}", speed.ToString("0.##"));
            DrawQuestions();
            bool typing = Ask.Input.focusController?.focusedElement is VisualElement f && (f == Ask.Input || Ask.Input.Contains(f));
            Lift = typing ? Mathf.Max(0f, KeyboardHeight(this)) : 0f;
            Surface.style.bottom = Lift;
        }

        // "1x", "1.5x" (the chip's words)
        public static string SpeedWords(float speed) => speed.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "x";

        // m:ss
        public static string Clock(double seconds)
        {
            int s = Mathf.Max(0, Mathf.RoundToInt((float)seconds));
            return (s / 60) + ":" + (s % 60).ToString("00");
        }

        private void NextSpeed()
        {
            var player = Player;
            if (player == null) return;
            var options = _host()?.Voice?.Plan?.Speeds ?? AudioSpeedRule.OptionsOf(AudioSpeedRule.Wide);
            player.SetSpeed(AudioSpeedRule.Next(options, player.Speed));
        }

        private void TogglePause()
        {
            var runner = Runner;
            if (runner == null) return;
            if (runner.Phase == TourPhase.Paused) runner.Resume();
            else runner.Pause();
        }

        private void Send(string words)
        {
            words = (words ?? "").Trim();
            if (words == "") return;
            Ask.Value = "";
            Asked?.Invoke(words);
        }

        private void DrawQuestions()
        {
            var list = Questions?.Invoke() ?? Array.Empty<string>();
            string sig = string.Join("\n", list);
            if (sig == _asked) return;
            _asked = sig;
            _questions.Clear();
            foreach (string q in list)
            {
                string words = q;
                _questions.Add(new TsChip(words, "suggestion", false, () => Send(words)) { name = "guide-options-question" });
            }
            _questions.style.display = list.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // The device's keyboard (TouchScreenKeyboard.area, screen pixels from the top) in the panel's points
        private static float DeviceKeyboardHeight(VisualElement e)
        {
            if (!TouchScreenKeyboard.visible || e?.panel == null) return 0f;
            float px = TouchScreenKeyboard.area.height;
            if (px <= 0f) return 0f;
            var top = RuntimePanelUtils.ScreenToPanel(e.panel, new Vector2(0f, Screen.height - px));
            var bottom = RuntimePanelUtils.ScreenToPanel(e.panel, new Vector2(0f, Screen.height));
            return Mathf.Abs(bottom.y - top.y);
        }
    }
}
