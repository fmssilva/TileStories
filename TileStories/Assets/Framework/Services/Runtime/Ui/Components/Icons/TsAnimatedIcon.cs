// An animated UI icon: its function's frames in a smooth endless loop.
// Frames and timing are the function's (TsIcons, U-ICONS-1); bold reaches every frame; a pair's on drawing shows still; Glyph and Function are one value.
// It rests while detached, under Reduce Motion (UiMotion, AmbientLoop) or not shown (display none up the tree, laid out empty: the ticker stops, the next layout that shows it restarts it); hidden, it skips frames.
using TileStories.LookKit;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsAnimatedIcon : TsIcon
    {
        public new const string UssClass = "ts-animated-icon";

        private string _glyph = "", _drawing = "";
        private AnimatedIcon _timing = AnimatedIconRule.Animate;
        private readonly KitTicker _ticker;

        public int Frame { get; private set; }

        public bool Looping => _ticker.Running;

        [UxmlAttribute]
        public string Glyph
        {
            get => _glyph;
            set
            {
                _glyph = value ?? "";
                _drawing = TsIcons.Drawing(_glyph);
                _timing = TimingOf(_glyph);
                Frame = _timing.Rest;
                Function = _glyph;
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
            RegisterCallback<GeometryChangedEvent>(_ => { if (!Shown) _ticker.Stop(); else if (!_ticker.Running) Play(); });
            UiMotion.Follow(this, Play);
        }

        public static AnimatedIcon TimingOf(string glyph) => TsIcons.FramesOf(glyph) ?? AnimatedIconRule.Animate;

        public bool Shown
        {
            get
            {
                if (panel == null) return false;
                if (layout.width <= 0f || layout.height <= 0f) return false;
                for (VisualElement e = this; e != null; e = e.parent)
                    if (e.resolvedStyle.display == DisplayStyle.None) return false;
                return true;
            }
        }

        public void Play()
        {
            _ticker.Stop();
            if (_glyph.Length == 0 || !UiMotion.Plays(this, MotionRule.AmbientLoop))
            {
                Show(_timing.Rest);
                return;
            }
            _ticker.Start();
        }

        private void Tick(float t)
        {
            if (!Shown) { _ticker.Stop(); return; }
            if (!visible || resolvedStyle.visibility == Visibility.Hidden) return;
            int frame = AnimatedIconRule.FrameAt(t, _timing, !UiMotion.Plays(this, MotionRule.AmbientLoop));
            if (frame != Frame) Show(frame);
        }

        protected override void Resolve()
        {
            if (Function != _glyph) Glyph = Function;
            else Show(Frame);
        }

        private void Show(int frame)
        {
            Frame = frame;
            string on = On ? TsIcons.Drawing(_glyph, false, true) : _drawing;
            if (on != _drawing || _drawing.Length == 0) { ShowDrawing(on); return; }
            string key = UiIcons.FrameKey(_drawing, frame);
            ShowDrawing(UiIcons.Has(key) ? key : _drawing);
        }
    }
}
