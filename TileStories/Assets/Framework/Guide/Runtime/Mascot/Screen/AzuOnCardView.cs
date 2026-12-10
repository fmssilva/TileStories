// Azu on the card (DC-157, DC-172, DC-193..195): Playful, he walks out of his button to the picture the guide shows; a long press picks
// him up and a drop by his button sends him home. Premium (and Reduce Motion): he stays and his button's face looks toward the thing.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // What the card shows now, as the app's root reads it (the Guide never names the card): its place, the picture whose part the
    // corners mark and the corners (null: no part of a picture shown), the stack's content (a dropped Azu stays on it and scrolls with
    // it), the free band under the card's top row and above its foot, the words in view, the pieces he never stands on, and the card's
    // scroll by a finger's travel (a drag on him without the long press scrolls the card, as anywhere else)
    public struct AzuCardScene
    {
        public string Place;
        public VisualElement Picture;
        public TsShowFrame Corners;
        public VisualElement Content;
        public float Top, Bottom;
        public Func<IReadOnlyList<Rect>> Words;
        public IReadOnlyList<Rect> Obstacles;
        public Action<float> Scroll;
    }

    // One layer over the screens (as MascotJumpView), owned by the app's root, ticked each frame before the presence:
    //   - Out: Playful walk (the 7.1.4 On the card cell), a part of a picture shown, AzuPlacement finds a spot: MascotPresence gives him
    //     the Out place (no button wears him; the jump flies him there from his button); the figure stands at the spot once he landed,
    //     following the picture as the card scrolls, faded out of the free band. The show ends (or the place changes): he jumps home.
    //   - Look: Premium, Reduce Motion, or no spot: the button that holds him wears the look pose turned toward the thing (DC-157);
    //     LookShare is the thing's side for the Live comet (LiveStateRule.For showAt).
    //   - Taps (DC-193): a tap on him = his button's tap; a long press (0.35 s) picks him up (1.08x, a shadow; the card stops scrolling),
    //     the 2 cm zone round his button shows and lights inside; a drop inside sends him home (the arc), elsewhere he stays (over words or
    //     the corners: the nearest free spot) until the place ends. A drag before the long press scrolls the card. Premium or Long press
    //     Off: no pick up. The first time he walks out per install the demo hand shows the gesture once with «Drag me home».
    public sealed class AzuOnCardView : VisualElement
    {
        public const string Block = "azu-on-card", FigureName = "azu-on-card-figure";
        public const string HintKey = GuideRegistrations.GuidePrefix + "drag_home_shown", HintWord = "drag_me_home";
        public const float CarriedScale = 1.08f, Slop = 8f;
        // The hint: press on him, hold, drag to his button, lift (s); Reduce Motion: the ring and the words only
        public const float HintPressS = 0.5f, HintDragS = 0.9f, HintWordsS = 2.2f;
        private const long FrameMs = 16;
        private const string GoldToken = "--ts-wall-mark", ShadowToken = "--ts-glass-shadow";

        private readonly MascotPresenceHost _presence;
        private readonly MascotFigureView _figure = new() { name = FigureName };
        private readonly VisualElement _marks = new() { name = "azu-on-card-marks", pickingMode = PickingMode.Ignore };
        private readonly IVisualElementScheduledItem _tick;

        // The spot: its anchor (the picture, or the content when dropped) and the box's offset from it
        private VisualElement _anchor;
        private Vector2 _offset;
        private string _place = "";
        private TsShowFrame _shown;
        // The corners relative to the picture when he was placed (laid out late, or moved: place again before he lands)
        private Rect _placedFor;
        private bool _sentHome, _seen;
        private Vector2? _lastCentre;
        private AzuCardScene _scene;
        private TsAvatarButton _home, _looking;
        private int _pointer = -1;
        private float _downAt, _hintAt = -1f;
        private Vector2 _down, _last, _grab;
        private bool _scrolling;
        private Rect _carry;
        private VisualElement _hintRoot;

        public AzuOnCardView(MascotPresenceHost presence)
        {
            _presence = presence;
            name = Block;
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.left = style.top = style.right = style.bottom = 0f;
            _marks.StretchToParentSize();
            _marks.generateVisualContent += PaintMarks;
            _figure.style.position = Position.Absolute;
            _figure.style.width = AzuPlacement.Width;
            _figure.style.height = AzuPlacement.Height;
            _figure.style.display = DisplayStyle.None;
            _figure.pickingMode = PickingMode.Position;
            _figure.RegisterCallback<PointerDownEvent>(OnDown);
            _figure.RegisterCallback<PointerMoveEvent>(OnMove);
            _figure.RegisterCallback<PointerUpEvent>(OnUp);
            _figure.RegisterCallback<PointerCancelEvent>(_ => End(_last));
            _figure.RegisterCallback<PointerCaptureOutEvent>(_ => { if (_pointer >= 0) End(_last); });
            Add(_marks);
            Add(_figure);
            _tick = schedule.Execute(Follow).Every(FrameMs);
            if (presence != null) presence.OutAt = () => _lastCentre;
        }

        // The app's guide settings (guide.json: mascot.on_card, mascot.pick_up, mascot.catalog), the Style shown, Reduce Motion, the clock
        public Func<MascotSettings> Settings { get; set; } = () => null;
        public Func<string> Style { get; set; } = () => ThemeController.Theme;
        public Func<bool> Reduced { get; set; } = () => ThemeController.Motion == MotionLevel.Reduced;
        public Func<float> Clock { get; set; } = () => Time.realtimeSinceStartup;
        // The screen's dpi (Screen.dpi; 0 on some devices and the Editor: DropHomeRule's fallback)
        public Func<float> Dpi { get; set; } = () => Screen.dpi;

        // He is out on the card (the presence's OnCard fact), where, and how
        public bool Out { get; private set; }
        public AzuSpot Spot { get; private set; } = AzuSpot.Stay;
        public bool Dropped { get; private set; }
        public bool Carried { get; private set; }
        public bool InZone { get; private set; }
        // The figure drawn on the card now (landed, in the free band)
        public bool Seen => _seen;
        public MascotFigureView Figure => _figure;
        // His box on the screen now (panel space)
        public Rect Box => Carried ? _carry : _anchor != null ? new Rect(_anchor.worldBound.position + _offset, Spot.Box.size) : Rect.zero;
        // Premium: the button that looks, and the thing's side as a share of the turn (null: not looking)
        public TsAvatarButton Looking => _looking;
        public float? LookShare { get; private set; }
        // The drop zone's centre and radius (panel space) while carried
        public Vector2 ZoneCentre => _home != null ? _home.worldBound.center : Vector2.zero;
        public float ZoneRadius => DropHomeRule.ZoneRadius(Dpi()) / PixelsPerPoint();
        // The hint is on the screen now
        public bool Hinting => _hintAt >= 0f;
        public bool Walks => AzuPlacement.Walks(AzuPlacement.OnCard(Settings()?.on_card, Style()), Reduced());
        public bool PicksUp => Settings()?.pick_up ?? true;

        // Each frame, before the presence: decide Out from the scene; the presence then moves him (`facts`: the app's, for his home button)
        public void Tick(AzuCardScene scene, AvatarSlots slots, PresenceInput facts)
        {
            _scene = scene;
            if (scene.Place != _place)
            {
                _place = scene.Place ?? "";
                Dropped = false;
                _sentHome = false;
                if (Carried) Release();
            }
            if (scene.Corners != _shown)
            {
                _shown = scene.Corners;
                _sentHome = false;
                if (_shown != null && !Dropped && !Carried) PlaceAtTheShow();
            }
            // - the frame laid out after it appeared: place again until he landed
            else if (_shown != null && !Dropped && !Carried && !Landed() && PlaceKey() != _placedFor)
                PlaceAtTheShow();
            // - the corners win over his place (DC-199): the zoom grew them under him
            else if (_shown != null && !Dropped && !Carried && Spot.Out && _anchor == scene.Picture && Box.Overlaps(Corners()))
                PlaceAtTheShow();
            bool walks = Walks && !string.IsNullOrEmpty(_place);
            Out = walks && !_sentHome && (Carried || Dropped || (_shown != null && Spot.Out && _anchor != null && _anchor.panel != null));
            _home = MascotPresenceHost.Home(slots, facts);
            Look(!Out && _shown != null ? _presence?.Holder : null);
            Follow();
        }

        // ---- the spot ----

        private void PlaceAtTheShow()
        {
            var picture = _scene.Picture;
            Spot = AzuSpot.Stay;
            _anchor = null;
            _placedFor = PlaceKey();
            if (picture == null || picture.panel == null || !Walks) return;
            var spot = AzuPlacement.Place(Scene(), HasSitOn());
            Spot = spot;
            if (!spot.Out) return;
            _anchor = picture;
            _offset = spot.Box.position - picture.worldBound.position;
            Dress(spot);
        }

        private bool Landed() => Out && _presence != null && _presence.Place == MascotPlace.Out && !_presence.Jump.Flying;

        private Rect PlaceKey()
        {
            var p = _scene.Picture?.worldBound ?? Rect.zero;
            var c = Corners();
            var k = new Rect(c.position - p.position, c.size + p.size);
            return float.IsNaN(k.x + k.y + k.width + k.height) ? Rect.zero : k;
        }

        private AzuScene Scene()
        {
            var root = panel?.visualTree?.worldBound ?? worldBound;
            return new AzuScene
            {
                Picture = _scene.Picture?.worldBound ?? Rect.zero, Corners = Corners(), Words = _scene.Words?.Invoke(), Obstacles = _scene.Obstacles,
                Top = _scene.Top, Bottom = _scene.Bottom, Left = root.xMin, Right = root.xMax,
            };
        }

        // The corners' box on the screen (panel space), else the picture's
        private Rect Corners()
        {
            var c = _scene.Corners;
            if (c?.parent == null || !c.Target.HasValue) return _scene.Picture?.worldBound ?? Rect.zero;
            var t = c.Target.Value;
            var a = c.LocalToWorld(t.position);
            var b = c.LocalToWorld(t.max);
            return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
        }

        private bool HasSitOn() => MascotProfile.Sources(null, Entry()).Has(MascotContract.SitOn);

        private MascotPoses Entry() => MascotProfile.Entry(Settings());

        private void Dress(AzuSpot spot)
        {
            _figure.Entry = Entry();
            _figure.Pose = spot.Pose;
            _figure.Still.style.scale = new Scale(new Vector3(spot.Mirror ? -1f : 1f, 1f, 1f));
        }

        // ---- Premium: the button's face looks toward the thing ----

        private void Look(TsAvatarButton button)
        {
            if (_looking != null && _looking != button)
            {
                MascotProfile.Dress(_looking.Face);
                _looking.Mirror = false;
            }
            _looking = button;
            LookShare = null;
            if (button == null) return;
            var thing = Corners().center;
            MascotProfile.Dress(button.Face, MascotContract.Look, null, Entry());
            button.Mirror = AzuPlacement.LooksLeft(button.worldBound, thing);
            LookShare = AzuPlacement.ShowAt(button.worldBound, thing);
        }

        // ---- the figure each frame: at its anchor, faded out of the band, drawn only once he landed out ----

        private void Follow()
        {
            bool landed = Landed();
            var box = Box;
            _lastCentre = Out && box.width > 0f ? box.center : (_presence != null && _presence.Place == MascotPlace.Out ? _lastCentre : null);
            // - the Lab's: within 8 pt of the band's ends he fades; past them he is gone (not touchable either)
            var body = AzuPlacement.Body(box);
            float fade = Carried ? 1f : Mathf.Clamp01(Mathf.Min(body.yMin - (_scene.Top - 8f), _scene.Bottom + 8f - body.yMax) / 8f);
            _seen = landed && box.width > 0f && fade > 0f;
            _figure.style.display = _seen ? DisplayStyle.Flex : DisplayStyle.None;
            if (_seen)
            {
                var at = this.WorldToLocal(box.position);
                _figure.style.left = at.x;
                _figure.style.top = at.y;
                float k = Carried ? CarriedScale : 1f;
                _figure.style.scale = new Scale(new Vector3(k, k, 1f));
                _figure.style.opacity = fade;
                if (!HintDone && !Carried) StartHint();
            }
            if (_pointer >= 0 && !Carried && !_scrolling && Clock() - _downAt >= DropHomeRule.LongPressS) PickUp();
            TickHint();
            _marks.MarkDirtyRepaint();
        }

        // ---- the finger (DC-193) ----

        private void OnDown(PointerDownEvent e)
        {
            if (!_seen || _pointer >= 0) return;
            StopHint();
            _pointer = e.pointerId;
            _downAt = Clock();
            _down = _last = e.position;
            _scrolling = false;
            _figure.CapturePointer(e.pointerId);
            e.StopPropagation();
        }

        private void OnMove(PointerMoveEvent e)
        {
            if (e.pointerId != _pointer) return;
            Vector2 p = e.position;
            if (Carried)
            {
                _carry.position = p - _grab;
                InZone = _home != null && DropHomeRule.Home(Px(_carry.center), Px(ZoneCentre), Dpi());
            }
            else
            {
                if (!_scrolling && Vector2.Distance(p, _down) > Slop) _scrolling = true;
                // - a drag before the long press: the card scrolls under the finger, as anywhere else
                if (_scrolling) _scene.Scroll?.Invoke(p.y - _last.y);
            }
            _last = p;
            e.StopPropagation();
        }

        private void OnUp(PointerUpEvent e)
        {
            if (e.pointerId != _pointer) return;
            End(e.position);
            e.StopPropagation();
        }

        private void End(Vector2 at)
        {
            if (_pointer < 0) return;
            int pointer = _pointer;
            _pointer = -1;
            if (_figure.HasPointerCapture(pointer)) _figure.ReleasePointer(pointer);
            if (Carried) Drop(at);
            // - a tap: his button's tap (DC-65, the same event a finger fires there)
            else if (!_scrolling && _home != null) TsDemoHand.Press(_home);
            _scrolling = false;
        }

        private void PickUp()
        {
            if (!PicksUp || !DropHomeRule.Drags(Walks)) { _scrolling = true; return; }
            _carry = Box;
            Carried = true;
            _grab = _last - _carry.position;
            StopHint();
        }

        private void Drop(Vector2 at)
        {
            Carried = false;
            bool home = _home != null && DropHomeRule.Home(Px(_carry.center), Px(ZoneCentre), Dpi());
            InZone = false;
            if (home)
            {
                // - inside the zone: he jumps back into his button (the presence's arc from where he was dropped)
                _anchor = null;
                _lastCentre = _carry.center;
                Dropped = false;
                _sentHome = true;
                Spot = AzuSpot.Stay;
                return;
            }
            // - elsewhere he stays until the place ends; over words or the corners he slides to the nearest free spot
            var free = AzuPlacement.Free(_carry, Scene());
            var box = free.Out ? free.Box : _carry;
            Spot = new AzuSpot(AzuSpotKind.Stand, box, free.Out ? free.Mirror : Spot.Mirror, MascotContract.Idle);
            _anchor = _scene.Content ?? _scene.Picture;
            if (_anchor != null) _offset = box.position - _anchor.worldBound.position;
            Dropped = true;
            Dress(Spot);
        }

        private void Release()
        {
            Carried = false;
            InZone = false;
            if (_pointer >= 0 && _figure.HasPointerCapture(_pointer)) _figure.ReleasePointer(_pointer);
            _pointer = -1;
        }

        // Panel points -> screen pixels (DropHomeRule measures in pixels at the screen's dpi)
        private Vector2 Px(Vector2 p) => p * PixelsPerPoint();

        private float PixelsPerPoint()
        {
            var root = panel?.visualTree?.worldBound;
            return root.HasValue && root.Value.width > 1f ? Screen.width / root.Value.width : 1f;
        }

        // ---- «Drag me home» (once per install, DeviceStateStore) ----

        private bool HintDone => !DropHomeRule.Drags(Walks) || !PicksUp || Hinting
            || (DeviceStateStore.App != null && DeviceStateStore.Current.TryGet(HintKey, out var v) && v == "1");

        private void StartHint()
        {
            if (DeviceStateStore.App == null || _home == null) return;
            DeviceStateStore.Current.Set(HintKey, "1");
            _hintAt = Clock();
            _hintRoot = panel?.visualTree;
            _hintRoot?.RegisterCallback<PointerDownEvent>(OnAnyPress, TrickleDown.TrickleDown);
        }

        private void OnAnyPress(PointerDownEvent _) => StopHint();

        private void StopHint()
        {
            if (_hintAt < 0f) return;
            _hintAt = -1f;
            _hintRoot?.UnregisterCallback<PointerDownEvent>(OnAnyPress, TrickleDown.TrickleDown);
            _hintRoot = null;
            TsDemoHand.On(this)?.Off();
        }

        private void TickHint()
        {
            if (_hintAt < 0f) return;
            var hand = TsDemoHand.On(this);
            if (hand == null || _home == null || !_seen) { StopHint(); return; }
            float t = Clock() - _hintAt;
            var from = hand.Here(Box.center);
            var to = hand.Here(ZoneCentre);
            string words = AppWords.Get(HintWord);
            hand.Tick(Clock());
            if (Reduced())
            {
                // - Reduce Motion: the ring on him and the words, no glide
                if (!hand.RippleShown && t < DemoHandRule.RippleS) hand.Ripple(from, Clock());
                hand.Fade(words, t < HintWordsS ? 1f : 0f, false);
                if (t >= HintWordsS) StopHint();
                return;
            }
            float press = DemoHandRule.GlideS, hold = press + HintPressS, drag = hold + HintDragS, lift = drag + DemoHandRule.LiftS;
            if (t < press)
            {
                float u = t / press;
                var start = DemoHandRule.Approach(from, hand.contentRect);
                hand.PutHand(DemoHandRule.Glide(start.From, from, u), start.Turn, 1f, DemoHandRule.GlideOpacity(u));
            }
            else if (t < hold) hand.PutHand(from, 0f, DemoHandRule.PressScale, DemoHandRule.MaxOpacity);
            else if (t < drag)
            {
                float u = DemoHandRule.InOutCubic((t - hold) / HintDragS);
                var at = Vector2.Lerp(from, to, u);
                hand.PutHand(at, 0f, DemoHandRule.PressScale, DemoHandRule.MaxOpacity);
                hand.Trail(Vector2.Lerp(from, to, Mathf.Max(0f, u - 0.15f)), at);
            }
            else if (t < lift)
            {
                float u = (t - drag) / DemoHandRule.LiftS;
                hand.PutHand(DemoHandRule.Lift(from, to, u), 0f, DemoHandRule.PressScale + (1f - DemoHandRule.PressScale) * u, DemoHandRule.LiftOpacity(u));
            }
            else { hand.HideHand(); }
            hand.Fade(words, t < press ? t / press : t < lift ? 1f : Mathf.Clamp01(1f - (t - lift) / 0.3f), false);
            if (t >= lift + 0.3f) StopHint();
        }

        // ---- the shadow under him while carried, the 2 cm zone round his button ----

        private static Color WithAlpha(Color c, float a) { c.a = a; return c; }

        private void PaintMarks(MeshGenerationContext mgc)
        {
            if (!Carried || !ThemeController.TryResolverFor(this, out var theme)) return;
            var p = mgc.painter2D;
            if (theme.TryColour(ShadowToken, out var shadow))
            {
                var box = this.WorldToLocal(_carry.position);
                var feet = new Vector2(box.x + _carry.width * 0.5f, box.y + _carry.height * AzuPlacement.FeetAt + 8f);
                p.fillColor = WithAlpha(shadow, Mathf.Max(shadow.a, 0.25f));
                Ellipse(p, feet, _carry.width * 0.36f, 5f);
            }
            if (_home != null && theme.TryColour(GoldToken, out var gold))
            {
                var c = this.WorldToLocal(ZoneCentre);
                float r = ZoneRadius;
                p.fillColor = WithAlpha(gold, InZone ? 0.22f : 0.1f);
                p.BeginPath();
                p.Arc(c, r, 0f, 360f);
                p.Fill();
                p.strokeColor = WithAlpha(gold, InZone ? 1f : 0.35f);
                p.lineWidth = InZone ? 3f : 1.5f;
                p.BeginPath();
                p.Arc(c, r, 0f, 360f);
                p.Stroke();
            }
        }

        private static void Ellipse(Painter2D p, Vector2 c, float rx, float ry)
        {
            p.BeginPath();
            for (int i = 0; i <= 24; i++)
            {
                float a = i / 24f * 2f * Mathf.PI;
                var q = c + new Vector2(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry);
                if (i == 0) p.MoveTo(q); else p.LineTo(q);
            }
            p.ClosePath();
            p.Fill();
        }
    }
}
