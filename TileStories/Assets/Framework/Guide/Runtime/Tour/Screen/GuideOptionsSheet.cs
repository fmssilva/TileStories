// The guide's options: the sheet the strip's Up opens (WP-125).
// A low TsSheet stacked over the card: minimise, the step's words, the time bar, speed chips, prev, -10 s, pause, +10 s, next, Stop,
// the questions and the Ask field with its mic; the keyboard lifts it (WP-133). Passive: Tick reads the tour host.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    public sealed class GuideOptionsSheet : TsSheet
    {
        public new const string Block = "guide-options";
        public const string DownName = "guide-options-down", WordsName = "guide-options-words", SpeedName = "guide-options-speed";
        public const string PrevName = "guide-options-prev", BackName = "guide-options-back10", PauseName = "guide-options-pause";
        public const string FwdName = "guide-options-fwd10", NextName = "guide-options-next", StopName = "guide-options-stop";
        public const string QuestionsName = "guide-options-questions", AskName = "guide-options-ask", MicName = "guide-options-mic";

        private readonly Func<GuideTourHost> _host;
        private readonly Func<TourSettings> _settings;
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
            HeadOff = true;
            Down = new TsIconButton(TsIcons.Minimise, "glass", "s", () => Minimised?.Invoke()) { name = DownName, tooltip = AppWords.Get("dock_small") };
            Down.AddToClassList(Block + "__down");
            Surface.Add(Down);

            Words = new TsText("", "heading") { name = WordsName };
            Words.AddToClassList(Block + "__words");
            Add(Words);

            TimeBar = new TsProgress("bar", 0f) { name = "guide-options-bar" };
            TimeBar.AddToClassList(Block + "__time");
            TimeBar.Clocks("", "");
            Add(TimeBar);

            var controls = TsTransport.Row("guide-options-controls");
            Speed = new TsChip("1x", "filter", false, NextSpeed) { name = SpeedName };
            PrevButton = TsTransport.Key(TsIcons.Prev, () => Runner?.Previous(), name: PrevName, tooltip: AppWords.Get("dock_seek"));
            BackButton = TsTransport.Key(TsIcons.Back10, () => Runner?.SeekBy(-TourRunner.SeekS), name: BackName, tooltip: AppWords.Get("dock_back10"));
            PauseButton = TsTransport.Key(TsIcons.Pause, () => Runner?.TogglePause(), name: PauseName);
            FwdButton = TsTransport.Key(TsIcons.Fwd10, () => Runner?.SeekBy(TourRunner.SeekS), name: FwdName, tooltip: AppWords.Get("dock_fwd10"));
            NextButton = TsTransport.Key(TsIcons.Next, () => Runner?.Next(), name: NextName, tooltip: AppWords.Get("dock_seek"));
            StopButton = TsTransport.Key(TsIcons.Stop, () => StopTapped?.Invoke(MiniRule.CloseAsks(true, _settings()?.stop_undo)), name: StopName, tooltip: AppWords.Get("guide_stop_ask"));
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
            Mic = new TsIconButton(TsIcons.Mic, "glass", "m", () => Send(Ask.Value)) { name = MicName, tooltip = AppWords.Get("dock_voice") };
            ask.Add(Ask);
            ask.Add(Mic);
            Add(ask);
        }

        public static Func<VisualElement, float> KeyboardHeight { get; set; } = DeviceKeyboardHeight;

        public static void ResetStaticState() => KeyboardHeight = DeviceKeyboardHeight;

        public Func<IReadOnlyList<string>> Questions { get; set; } = () => Array.Empty<string>();

        public event Action Minimised;

        public event Action<bool> StopTapped;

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
        public float Lift { get; private set; }

        private TourRunner Runner => _host()?.Runner;
        private GuideVoicePlayer Player => _host()?.Voice?.Player;

        public void Tick()
        {
            var runner = Runner;
            if (runner == null) return;
            var words = _host().Caption?.Words.ToList();
            Words.Words = GuideMiniRule.Sentence(words, Math.Max(0, runner.Word));
            bool paused = runner.Phase == TourPhase.Paused;
            PauseButton.Icon = paused ? TsIcons.Play : TsIcons.Pause;
            PauseButton.tooltip = AppWords.Get(paused ? "gcap_resume" : "gcap_pause");
            var player = Player;
            double length = player?.Length ?? 0, elapsed = player?.Elapsed ?? 0;
            TimeBar.Value = length > 0 ? (float)(elapsed / length) : 0f;
            TimeBar.Clocks(Clock(elapsed), Clock(length));
            float speed = player?.Speed ?? AudioSpeedRule.Normal;
            Speed.Words = SpeedWords(speed);
            Speed.tooltip = AppWords.Get("dock_speed").Replace("{0}", speed.ToString("0.##"));
            DrawQuestions();
            bool typing = Ask.Input.focusController?.focusedElement is VisualElement f && (f == Ask.Input || Ask.Input.Contains(f));
            Lift = typing ? Mathf.Max(0f, KeyboardHeight(this)) : 0f;
            Surface.style.bottom = Lift;
        }

        public static string SpeedWords(float speed) => speed.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "x";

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
