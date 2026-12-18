// The Avatar button: the guide's face in a disc, its ring, its badge and the CTA gold light, in three sizes.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The App tab's Avatar button (1.2.4; DC-57, DC-64..66, DC-75, DC-76, DC-83; the dc3 board s01_board_av): the one guide button of every
    // place (the guide panel's head L, the card's bar M, floating on a Half card M, the Mini S). The face is the client's to dress (the
    // Guide's MascotProfile): this kit never names a picture. The CTA gold light (TsHalo) shows in every state but Normal (AT-91); Selected paints the accent
    // behind the face; the badge (AvatarBadgeRule) is what a tap does; the ring is the tour's time (talking, paused), a turning arc
    // (thinking) or accent ripples (listening); the voice widens the ring and grows the face; Reduce motion keeps all still. Out (DC-190):
    // Azu is in another place -- the face hides and the app's ✦ in ink at 45 % stands in the disc, ring, badge and light kept (the Guide's
    // MascotPresence says which button holds him; this kit never decides it).
    [UxmlElement]
    public partial class TsAvatarButton : Button
    {
        public const string Block = "ts-avbtn";
        // The ring's gap outside the disc and the badge's overhang past the disc's edge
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
        private bool _selected, _reduceMotion, _out, _mirror;
        private float _progress, _level, _turn;

        public TsAvatarButton() : this(AvatarBadgeRule.M) { }

        public TsAvatarButton(string size, Action clicked = null) : base(clicked)
        {
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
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
            // - the kit's disc volume over the face (V8 rim, drop; lit: the CTA's gold rim, AT-247), its glint with it
            Add(new TsVolume { name = "volume" });
            // - Playful's drawn circle round the disc (V11, AT-247: the Avatar wears the hand line every Playful disc wears); none in Premium
            Add(TsParts.Frame());
            _badge.Add(_icon);
            Add(_badge);
            _spin = schedule.Execute(() => { _turn = (_turn + FrameMs / 1000f / ThinkTurnS) % 1f; _ring.MarkDirtyRepaint(); }).Every(FrameMs);
            _spin.Pause();
            RegisterCallback<PointerDownEvent>(_ => { if (enabledInHierarchy) UiEffects.Play(_disc, EffectRoles.Press); }, TrickleDown.TrickleDown);
            clicked += () => UiEffects.Feedback(this, UiCueRule.Tap);
            RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Repaint; ThemeController.ModeChanged += Repaint; Show(); Repaint(); });
            RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= Repaint);
            Size = size;
            Show();
        }

        // The element the client dresses with the guide's face (its picture's class)
        public VisualElement Face { get; }
        public VisualElement Disc => _disc;
        public VisualElement Badge => _badge;
        public TsIcon BadgeIcon => _icon;
        // The ✦ of the empty slot (shown only while Out)
        public TsIcon Star => _star;
        public TsHalo Halo => _halo;

        [UxmlAttribute]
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

        public AvatarState State { get => _state; set { _state = value; Show(); } }
        // Its panel is open (DC-66): the accent behind the face, the CTA light kept
        public bool Selected { get => _selected; set { _selected = value; Show(); } }
        // Azu is in another place (DC-190): the face hides, the ✦ shows; the badge, ring and light stay
        public bool Out { get => _out; set { if (_out == value) return; _out = value; Show(); } }
        // The tour's share told (0..1): the ring while talking or paused
        public float Progress { get => _progress; set { _progress = Mathf.Clamp01(value); _ring.MarkDirtyRepaint(); } }
        // The voice's level now (0..1): heard only while talking
        public float Level { get => _level; set { _level = Mathf.Clamp01(value); Voice(); } }
        public bool ReduceMotion { get => _reduceMotion; set { _reduceMotion = value; Show(); } }
        // The face turned the other way (DC-157: the guide looks toward the thing it shows; the client's pictures face right)
        public bool Mirror { get => _mirror; set { if (_mirror == value) return; _mirror = value; Voice(); } }
        // Still now: Reduce motion asked of it, or Calm or Reduce Motion on a root above (the theme's motion classes)
        public bool Still => _reduceMotion || TsParts.LoopsStill(this);

        // The voice as drawn now (0 when still), the ring's width and the face's scale
        public float VoiceNow => AvatarBadgeRule.Voice(_state, _level, Still);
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
            Face.style.display = AvatarBadgeRule.ShowsFace(_out) ? DisplayStyle.Flex : DisplayStyle.None;
            _star.style.display = _out ? DisplayStyle.Flex : DisplayStyle.None;
            StarInk();
            EnableInClassList(Block + "--accent-badge", AvatarBadgeRule.BadgeOnAccent(_state));
            _icon.Key = AvatarBadgeRule.Icon(_state);
            tooltip = AppWords.Get(AvatarBadgeRule.Word(_state));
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

        // The ✦ in the theme's ink at 45 % (DC-190; more only where the disc needs it for 3:1): the slot reads as the guide's sign, never as a call to tap (the gold is the CTA's)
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
