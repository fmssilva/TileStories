using TileStories.LookKit;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // An animated UI icon: its frames played once on show, resting on the still glyph.
    // The frames are UiIcons.Frames <key>_0..5, timed by AnimatedIconRule (MD-137, 341, 626); a frame clock (KitTicker) plays them when
    // the icon reaches a panel and again on Play. Reduce Motion or Calm above it: the rest frame at once.
    [UxmlElement]
    public partial class TsAnimatedIcon : TsIcon
    {
        public new const string UssClass = "ts-animated-icon";

        private string _glyph = "";
        private AnimatedIcon _timing = AnimatedIconRule.Animate;
        private readonly KitTicker _ticker;

        public int Frame { get; private set; }

        [UxmlAttribute]
        public string Glyph
        {
            get => _glyph;
            set
            {
                _glyph = value ?? "";
                _timing = TimingOf(_glyph);
                Show(_timing.Rest);
            }
        }

        public System.Func<double> Clock
        {
            get => _ticker.Clock;
            set => _ticker.Clock = value;
        }

        public TsAnimatedIcon() : this("") { }

        public TsAnimatedIcon(string glyph) : base("")
        {
            AddToClassList(UssClass);
            _ticker = new KitTicker(this, Tick);
            Glyph = glyph;
            RegisterCallback<AttachToPanelEvent>(_ => Play());
            RegisterCallback<DetachFromPanelEvent>(_ => _ticker.Stop());
        }

        public static AnimatedIcon TimingOf(string glyph) => glyph switch
        {
            "onWall" => AnimatedIconRule.OnTheWall,
            "compose" => AnimatedIconRule.Compose,
            _ => AnimatedIconRule.Animate
        };

        public void Play()
        {
            _ticker.Stop();
            if (_glyph.Length == 0 || TsParts.LoopsStill(this))
            {
                Show(_timing.Rest);
                return;
            }
            _ticker.Start();
        }

        private void Tick(float t)
        {
            Show(AnimatedIconRule.FrameAt(t, _timing, TsParts.LoopsStill(this)));
            if (t >= AnimatedIconRule.Ends(_timing)) _ticker.Stop();
        }

        private void Show(int frame)
        {
            Frame = frame;
            Key = _glyph.Length == 0 ? "" : UiIcons.FrameKey(_glyph, frame);
        }
    }
}
