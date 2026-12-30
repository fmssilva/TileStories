// The Avatar button: the guide's face, ring, badge and gold light.
// Initials: a person's letters on the disc instead of a face (no ring, badge or light).
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsAvatarButton : TsPressable
    {
        public const string Block = "ts-avbtn";
        private static float RingGap => KitTheme.Number("--ts-avatar-ring-gap");
        private static float BadgeOut => KitTheme.Number("--ts-avatar-badge-out");
        private static float RippleIn => KitTheme.Number("--ts-avatar-ripple-in");
        private static float RippleOut => KitTheme.Number("--ts-avatar-ripple-out");
        private static float VoiceHalo => KitTheme.Number("--ts-avatar-voice-halo");
        private static float TrackAlpha => KitTheme.Number("--ts-avatar-track-alpha");
        private static float RippleNearA => KitTheme.Number("--ts-avatar-ripple-near-alpha");
        private static float RippleFarA => KitTheme.Number("--ts-avatar-ripple-far-alpha");
        private static float PausedFace => KitTheme.Number("--ts-avatar-paused-face");
        private static float ThinkTurnS => KitTheme.Number("--ts-duration-avatar-think-turn");
        private const long FrameMs = 33;

        private readonly VisualElement _disc = new() { name = "disc", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _ring = new() { name = "ring", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _badge = new() { name = "badge", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _icon = new() { name = "badge-icon", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _star = new() { name = "out-star", pickingMode = PickingMode.Ignore, Key = AvatarBadgeRule.OutIcon, Filled = true };
        private readonly TsHalo _halo = new();
        private readonly IVisualElementScheduledItem _spin;
        private string _size = AvatarBadgeRule.M;
        private AvatarState _state = AvatarState.Cta;
        private bool _selected, _out, _mirror;
        private float _progress, _level, _turn;

        public TsAvatarButton() : this(AvatarBadgeRule.M) { }

        public TsAvatarButton(Action clicked) : this(AvatarBadgeRule.M, clicked) { }

        // the kit's tap base (TsPressable: still click, its Answer), like every kit button
        public TsAvatarButton(string size, Action clicked = null) : base(Block, clicked)
        {
            Face = new VisualElement { name = "face", pickingMode = PickingMode.Ignore };
            Face.AddToClassList(Block + "__face");
            _disc.AddToClassList(Block + "__disc");
            _ring.AddToClassList(Block + "__ring");
            _badge.AddToClassList(Block + "__badge");
            _icon.AddToClassList(Block + "__icon");
            _icon.Filled = true;
            _star.AddToClassList(Block + "__star");
            _ring.generateVisualContent += PaintRing;
            Add(_halo);
            Add(_ring);
            _disc.Add(Face);
            _disc.Add(_star);
            Add(_disc);
            Add(new TsVolume { name = "volume" });
            Add(TsParts.Frame());
            _badge.Add(_icon);
            Add(_badge);
            _spin = schedule.Execute(() => { _turn = (_turn + FrameMs / 1000f / ThinkTurnS) % 1f; _ring.MarkDirtyRepaint(); }).Every(FrameMs);
            _spin.Pause();
            Presses(_disc);
            RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Repaint; ThemeController.ModeChanged += Repaint; Show(); Repaint(); });
            RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= Repaint);
            Size = size;
            DressFace?.Invoke(Face);
            Show();
        }

        public VisualElement Face { get; }

        public static Action<VisualElement> DressFace;
        public VisualElement Disc => _disc;
        public VisualElement Badge => _badge;
        public bool BadgeShown { get => !ClassListContains(Block + "--no-badge"); set => EnableInClassList(Block + "--no-badge", !value); }
        public TsIcon BadgeIcon => _icon;
        public TsIcon Star => _star;
        public TsHalo Halo => _halo;

        public const string InitialsClass = Block + "--initials";
        private TsText _initials;
        public TsText InitialsText => _initials;

        [UxmlAttribute]
        public string Initials
        {
            get => _initials?.Words ?? "";
            set
            {
                bool on = !string.IsNullOrEmpty(value);
                EnableInClassList(InitialsClass, on);
                if (on && _initials == null)
                {
                    _initials = new TsText("", "heading") { UnityBox = true, name = "initials", pickingMode = PickingMode.Ignore };
                    _initials.AddToClassList(Block + "__initials");
                    _disc.Add(_initials);
                }
                if (_initials != null) _initials.Words = value ?? "";
                if (on) State = AvatarState.Normal;
                else Show();
            }
        }

        [UxmlAttribute]
        // Its roles (THE look rule): Minor = a face in a bar, a row, the Mini or a choice (the small face); Lead = Azu speaking or listening
        // (the card's guide panel, the voice recorder: the large face); the kit owns each size.
        public bool Minor { get => _size == AvatarBadgeRule.S; set { if (value) Size = AvatarBadgeRule.S; else if (Minor) Size = AvatarBadgeRule.M; } }
        public bool Lead { get => _size == AvatarBadgeRule.L; set { if (value) Size = AvatarBadgeRule.L; else if (Lead) Size = AvatarBadgeRule.M; } }

        public string Size
        {
            get => _size;
            set
            {
                _size = Array.IndexOf(AvatarBadgeRule.Sizes, value) >= 0 ? value : AvatarBadgeRule.M;
                TsParts.Modifier(this, Block, AvatarBadgeRule.Sizes, _size);
                Lay();
            }
        }

        public new AvatarState State { get => _state; set { _state = value; Show(); } }
        public bool Selected { get => _selected; set { _selected = value; Show(); } }
        public bool Out { get => _out; set { if (_out == value) return; _out = value; Show(); } }
        public float Progress { get => _progress; set { _progress = Mathf.Clamp01(value); _ring.MarkDirtyRepaint(); } }
        public float Level { get => _level; set { _level = Mathf.Clamp01(value); Voice(); } }
        public bool Mirror { get => _mirror; set { if (_mirror == value) return; _mirror = value; Voice(); } }
        public bool Still => !UiMotion.Plays(this, MotionRule.AmbientLoop);

        public float VoiceNow => AvatarBadgeRule.Voice(_state, _level, !UiMotion.Plays(this, MotionRule.Mascot));
        public float RingWidthNow => AvatarBadgeRule.RingWidth(VoiceNow);
        public float FaceScaleNow => AvatarBadgeRule.FaceScale(VoiceNow);
        public float Turn => _turn;

        private void Lay()
        {
            float px = AvatarBadgeRule.Px(_size), badge = AvatarBadgeRule.Badge(_size);
            style.width = px;
            style.height = px;
            style.minWidth = px;
            style.minHeight = px;
            _ring.style.left = _ring.style.top = _ring.style.right = _ring.style.bottom = -(RingGap + RippleOut + VoiceHalo);
            _badge.style.width = badge;
            _badge.style.height = badge;
            _badge.style.right = -BadgeOut;
            _badge.style.bottom = -BadgeOut;
            float star = AvatarBadgeRule.OutStar(_size);
            _star.style.position = Position.Absolute;
            _star.style.width = _star.style.height = star;
            _star.style.left = _star.style.top = (px - star) * 0.5f;
            _ring.MarkDirtyRepaint();
        }

        private void Show()
        {
            foreach (AvatarState s in Enum.GetValues(typeof(AvatarState))) EnableInClassList(Block + "--" + s.ToString().ToLowerInvariant(), s == _state);
            bool lit = AvatarBadgeRule.Lit(_state);
            EnableInClassList(Block + "--cta", lit);
            _halo.style.display = lit ? DisplayStyle.Flex : DisplayStyle.None;
            EnableInClassList(Block + "--selected", _selected);
            EnableInClassList(Block + "--out", _out);
            bool initials = ClassListContains(InitialsClass);
            Face.style.display = AvatarBadgeRule.ShowsFace(_out) && !initials ? DisplayStyle.Flex : DisplayStyle.None;
            _star.style.display = _out ? DisplayStyle.Flex : DisplayStyle.None;
            StarInk();
            EnableInClassList(Block + "--accent-badge", AvatarBadgeRule.BadgeOnAccent(_state));
            TsSurface.Glass(_badge, _state == AvatarState.Normal);
            TsSurface.Glass(_disc, !_selected);
            _icon.Key = AvatarBadgeRule.Icon(_state);
            tooltip = initials ? "" : AppWords.Get(AvatarBadgeRule.Word(_state));
            Face.style.opacity = _state == AvatarState.Pause ? PausedFace : 1f;
            bool spins = _state == AvatarState.Think && !Still;
            if (spins) _spin.Resume(); else _spin.Pause();
            Voice();
        }

        private void Voice()
        {
            float k = FaceScaleNow;
            Face.style.scale = new Scale(new Vector3(_mirror ? -k : k, k, 1f));
            _ring.MarkDirtyRepaint();
        }

        private void Repaint()
        {
            StarInk();
            _ring.MarkDirtyRepaint();
            _halo.MarkDirtyRepaint();
        }

        private void StarInk()
        {
            if (!_out || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour("--ts-ink", out var ink)) return;
            float alpha = theme.TryColour("--ts-tonal", out var disc) ? AvatarBadgeRule.OutInkAlpha(ink, disc) : AvatarBadgeRule.OutInk;
            KitPaint.Ink(_star, WithAlpha(ink, alpha));
        }

        private void PaintRing(MeshGenerationContext mgc)
        {
            var r = _ring.contentRect;
            if (r.width <= 1f || !ThemeController.TryResolverFor(this, out var theme)) return;
            theme.TryColour("--ts-accent", out var accent);
            theme.TryColour("--ts-ink", out var ink);
            var p = mgc.painter2D;
            var c = r.center;
            float disc = AvatarBadgeRule.Px(_size) * 0.5f, voice = VoiceNow, w = AvatarBadgeRule.RingWidth(voice), radius = disc + RingGap - AvatarBadgeRule.RingRest * 0.5f;
            if (voice > 0f) Band(p, c, disc + RingGap, disc + RingGap + VoiceHalo * voice, WithAlpha(accent, RippleNearA));
            if (_state == AvatarState.Listen)
            {
                Band(p, c, disc, disc + RippleIn, WithAlpha(accent, RippleNearA));
                Band(p, c, disc + RippleIn, disc + RippleOut, WithAlpha(accent, RippleFarA));
                return;
            }
            p.lineCap = LineCap.Round;
            if (AvatarBadgeRule.ShowsProgress(_state))
            {
                TsProgress.StrokeArc(p, c, radius, AvatarBadgeRule.RingRest, WithAlpha(ink, TrackAlpha), 0f, 360f);
                if (_progress > 0f) TsProgress.StrokeArc(p, c, radius + (w - AvatarBadgeRule.RingRest) * 0.5f, w, accent, -90f, -90f + 360f * _progress);
            }
            else if (_state == AvatarState.Think)
            {
                float from = 130f + 360f * _turn;
                TsProgress.StrokeArc(p, c, radius, AvatarBadgeRule.RingRest, accent, from, from + 360f * AvatarBadgeRule.ThinkArc);
            }
        }

        private static void Band(Painter2D p, Vector2 c, float inner, float outer, Color colour)
        {
            p.BeginPath();
            p.Arc(c, outer, 0f, 360f);
            p.ClosePath();
            p.Arc(c, inner, 0f, 360f);
            p.ClosePath();
            p.fillColor = colour;
            p.Fill(FillRule.OddEven);
        }

        private static Color WithAlpha(Color c, float a)
        {
            c.a = a;
            return c;
        }
    }
}
