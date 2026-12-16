using System;
using TileStories.LookKit;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Countdown pill: an emptying ring, "Closes in N" and Keep open (MD-241).
    // The App tab's Countdown pill (1.2.4): a ring that empties over the seconds (TsProgress ring), the words "Closes in N" and a tonal
    // Keep open; it ends at zero (Timeout), on Keep open (KeepOpen), or on any tap in the panel it watches (PanelTap), then leaves.
    // Reduce Motion or Calm above it: the number only, no ring. A frame clock (KitTicker) counts; tests hand their own Clock.
    [UxmlElement]
    public partial class TsCountdownPill : VisualElement
    {
        public const string Block = "ts-countdown";
        public enum EndReason { Timeout, KeepOpen, PanelTap }

        private readonly TsProgress _ring = new("ring", 1f, "") { name = "ring" };
        private readonly TsText _words = new("", "caption") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private readonly TsButton _keep;
        private readonly KitTicker _ticker;
        private VisualElement _panel;
        private EventCallback<PointerDownEvent> _onPanel;
        private float _seconds;

        public event Action<EndReason> Ended;

        public TsCountdownPill() : this(0f) { }

        public TsCountdownPill(float seconds)
        {
            AddToClassList(Block);
            TsBadge.Wear(this, "round");
            _ring.AddToClassList(Block + "__ring");
            _words.AddToClassList(Block + "__words");
            _keep = new TsButton(AppWords.Get("pill_keep_open"), "tonal", "s", () => End(EndReason.KeepOpen)) { name = "keep-open" };
            _keep.AddToClassList(Block + "__keep");
            Add(_ring);
            Add(_words);
            Add(_keep);
            _ticker = new KitTicker(this, Tick);
            Seconds = seconds;
            RegisterCallback<DetachFromPanelEvent>(_ => Stop());
        }

        [UxmlAttribute] public float Seconds { get => _seconds; set { _seconds = Math.Max(0f, value); Show(_seconds); } }
        public float Left { get; private set; }
        public int Number => (int)Math.Ceiling(Left);
        public bool Running => _ticker.Running;
        public bool RingShown => !ClassListContains(Block + "--still");
        public TsProgress Ring => _ring;
        public Label Words => _words;
        public TsButton KeepOpen => _keep;

        public Func<double> Clock
        {
            get => _ticker.Clock;
            set => _ticker.Clock = value;
        }

        public void Start(VisualElement panel = null)
        {
            Stop();
            _panel = panel;
            if (_panel != null)
            {
                _onPanel = e => { if (!(e.target is VisualElement v && (v == this || Contains(v)))) End(EndReason.PanelTap); };
                _panel.RegisterCallback(_onPanel, TrickleDown.TrickleDown);
            }
            EnableInClassList(Block + "--still", TsParts.LoopsStill(this));
            Show(_seconds);
            _ticker.Start();
        }

        public void Tick(float t)
        {
            Show(Math.Max(0f, _seconds - t));
            if (t >= _seconds) End(EndReason.Timeout);
        }

        private void Show(float left)
        {
            Left = left;
            _ring.Value = _seconds > 0f ? left / _seconds : 0f;
            _words.text = RingShown ? string.Format(AppWords.Get("pill_closes_in"), Number) : Number.ToString();
        }

        private void End(EndReason why)
        {
            Stop();
            RemoveFromHierarchy();
            Ended?.Invoke(why);
        }

        private void Stop()
        {
            _ticker.Stop();
            if (_panel != null && _onPanel != null) _panel.UnregisterCallback(_onPanel, TrickleDown.TrickleDown);
            _panel = null;
            _onPanel = null;
        }
    }
}
