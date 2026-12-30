// The App tab's Full balloon: a balloon, its line and the tape tied round it, laid out in its parent's px. Level 4 (U4B, AT-250/251/269):
// the balloon keeps its category's colour (the main one) or its group's (a pin: the level-1 chosen face in the group hue, `Hue`); the big
// form carries the place's eyebrow and its name on a tape inside; every tape wears the tape pick (light in light, dark in dark); the line is
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class FullBalloonView : VisualElement
    {
        public const string Block = "ts-full-balloon";

        private readonly VisualElement _line = new() { name = "full-balloon-line", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _tape = new() { name = "full-balloon-tape", pickingMode = PickingMode.Ignore };
        private readonly TsText _words = new("", "caption-label") { UnityBox = true, name = "full-balloon-words", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _inside = new() { name = "full-balloon-inside", pickingMode = PickingMode.Ignore };
        private readonly TsText _eyebrow = new("", "label") { UnityBox = true, name = "full-balloon-eyebrow", pickingMode = PickingMode.Ignore };
        private readonly TsText _date = new("", "label") { UnityBox = true, name = "full-balloon-date", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _nameTape = new() { name = "full-balloon-name-tape", pickingMode = PickingMode.Ignore };
        private readonly TsText _name = new("", "title-label") { UnityBox = true, name = "full-balloon-name", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _eyebrowRow = new() { name = "full-balloon-eyebrow-row", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _eyebrowIcon = new("") { name = "full-balloon-eyebrow-icon", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _thumb = new() { name = "full-balloon-thumb", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _anchor = new() { name = "full-balloon-anchor", pickingMode = PickingMode.Ignore };
        private readonly TsRoughFrame _anchorFrame = TsParts.Frame();
        private readonly TsIcon _anchorIcon = new("") { name = "full-balloon-anchor-icon", pickingMode = PickingMode.Ignore };
        private string _hue;
        private readonly List<Vector2> _pts = new();
        private Vector2 _centre;
        private Vector2? _from;
        private bool _tied;
        private Color _core;

        public FullBalloonView() : this(null) { }

        public FullBalloonView(VisualElement balloon)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _line.AddToClassList(Block + "__line");
            _line.generateVisualContent += PaintLine;
            Add(_line);
            Balloon = balloon ?? Body();
            Balloon.AddToClassList(Block + "__balloon");
            if (Balloon is TsIconButton disc) disc.Face = "balloon";
            Balloon.style.position = Position.Absolute;
            Add(Balloon);
            _tape.AddToClassList(Block + "__tape");
            _tape.style.position = Position.Absolute;
            _tape.style.height = FullBalloonRule.TapeH;
            ComponentPicks.Wear(_tape, ComponentPicks.BalloonTape, "s");
            _words.AddToClassList(Block + "__words");
            _words.style.position = Position.Absolute;
            _tape.Add(_words);
            _tape.style.display = DisplayStyle.None;
            Add(_tape);
            _inside.AddToClassList(Block + "__inside");
            _eyebrow.AddToClassList(Block + "__eyebrow");
            _date.AddToClassList(Block + "__eyebrow");
            _nameTape.AddToClassList(Block + "__name-tape");
            _name.AddToClassList(Block + "__name");
            _nameTape.Add(_name);
            _nameTape.Add(TsParts.Frame());
            _eyebrowRow.AddToClassList(Block + "__eyebrow-row");
            _eyebrowIcon.AddToClassList(Block + "__eyebrow-icon");
            _eyebrowRow.Add(_eyebrowIcon);
            _eyebrowRow.Add(_eyebrow);
            _inside.Add(_eyebrowRow);
            _inside.Add(_date);
            _inside.Add(_nameTape);
            Face.Add(_inside);
            _anchor.AddToClassList(Block + "__anchor");
            _anchor.style.position = Position.Absolute;
            _anchor.style.display = DisplayStyle.None;
            _anchorIcon.AddToClassList(Block + "__anchor-icon");
            _anchor.Add(_anchorFrame);
            _anchor.Add(_anchorIcon);
            _anchor.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            Insert(1, _anchor);
            _thumb.AddToClassList(Block + "__thumb");
            _thumb.style.display = DisplayStyle.None;
            _thumb.Add(TsParts.Frame());
            Face.Add(_thumb);
            Big = false;
            Balloon.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            _words.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            RegisterCallback<CustomStyleResolvedEvent>(_ => Tones());
            ButtonStates.Hook(this, () => { Tones(); PaintFace(); Rotate tagTilt = new(TagTilt); _nameTape.style.rotate = tagTilt; schedule.Execute(Lay); });
        }

        public const string CtaHue = "cta", CtaFace = "--ts-line-cta-halo";
        public string Hue { get => _hue; set { _hue = value; PaintFace(); } }

        private string PickFace()
        {
            var pick = ComponentPicks.Of(this, ComponentPicks.BalloonBody);
            if (pick.Tone == SurfaceTone.Chosen && !string.IsNullOrEmpty(_hue)) return TsSurface.HueFace(_hue);
            return SurfaceRule.Of(pick.Depth, pick.Tone, pick.Step == SurfaceStep.Auto ? SurfaceStep.N2 : pick.Step).Face;
        }

        public Color? Category { get => _category; set { _category = value; PaintFace(); } }
        private Color? _category;

        private void PaintFace()
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            Color? face = _category;
            bool pin = face == null && !string.IsNullOrEmpty(_hue);
            Color? hue = null;
            if (pin && _hue == CtaHue && theme.TryColour(CtaFace, out var gold)) face = gold;
            else if (pin && theme.TryColour(TsSurface.HueFace(_hue), out var family))
            {
                hue = family;
                face = theme.TryPick(ComponentPicks.PinFace, out string words) ? FullBalloonRule.PinFace(family, words) : family;
            }
            else if (pin && SurfaceRule.TryFace(theme, PickFace(), out var worn)) face = worn;
            if (face.HasValue && Balloon is TsIconButton disc) disc.FaceHeld = true;
            var frame = Face.Q<TsRoughFrame>("frame");
            if (frame != null) frame.FaceOverride = face;
            StyleColor ink = KitPaint.Sheet;
            if (face is { } f && theme.TryColour("--ts-ink", out var a) && theme.TryColour("--ts-bg", out var b))
                ink = UIAccessibility.ContrastRatio(f, a) >= UIAccessibility.ContrastRatio(f, b) ? a : b;
            KitPaint.Ink(_eyebrow, ink);
            KitPaint.Ink(_date, ink);
            KitPaint.Ink(Face.Q<TsIcon>(), hue.HasValue ? hue.Value : ink);
            KitPaint.Ink(_eyebrowIcon, ink);
            _line.MarkDirtyRepaint();
            KitPaint.Ink(_anchorIcon, ink);
        }

        public bool Mid { get => ClassListContains(Block + "--mid"); set { EnableInClassList(Block + "--mid", value); schedule.Execute(Lay); } }

        public bool Big { get => ClassListContains(Block + "--big"); set { EnableInClassList(Block + "--big", value); _inside.style.display = value ? DisplayStyle.Flex : DisplayStyle.None; } }
        public string Eyebrow { get => _eyebrow.text; set => _eyebrow.text = value ?? ""; }
        public string EyebrowIcon { get => _eyebrowIcon.Key; set { _eyebrowIcon.Key = value ?? ""; _eyebrowIcon.style.display = string.IsNullOrEmpty(value) ? DisplayStyle.None : DisplayStyle.Flex; } }

        public Texture2D Picture
        {
            get => _thumb.style.backgroundImage.value.texture;
            set { _thumb.style.backgroundImage = value; _thumb.style.display = value != null ? DisplayStyle.Flex : DisplayStyle.None; }
        }

        public string Anchor
        {
            get => _anchorIcon.Key;
            set
            {
                _anchorIcon.Key = value ?? "";
                _anchor.style.display = string.IsNullOrEmpty(value) ? DisplayStyle.None : DisplayStyle.Flex;
                Lay();
            }
        }

        public string Date { get => _date.text; set => _date.text = value ?? ""; }
        public string Title { get => _name.text; set { _name.text = value ?? ""; Big = _name.text != ""; } }

        public static VisualElement Body()
        {
            var b = new VisualElement { name = "full-balloon-body" };
            b.AddToClassList(Block + "__body");
            b.Add(TsParts.Frame());
            return b;
        }

        public VisualElement Balloon { get; }
        public VisualElement TapePart => _tape;
        public VisualElement Face => Balloon.Q(className: TsIconButton.Block + "__disc") ?? Balloon;
        public Func<Vector2, Vector2, IReadOnlyList<Vector2>> Path { get; set; }
        public bool LineOn { get => _lineOn; set { _lineOn = value; Lay(); } }
        private bool _lineOn = true;
        public float LineWidth { get => _lineWidth; set { _lineWidth = Mathf.Max(0.5f, value); _line.MarkDirtyRepaint(); } }
        private float _lineWidth = 3.6f;
        public float CapDeg { get; set; } = FullBalloonRule.CapDeg;
        public Vector2? TurnToward { get; set; }
        public string Tape { get => _words.text; set { _words.text = value ?? ""; Lay(); } }
        public string TapeRole { get; set; }
        public bool TapeBeside { get => _beside; set { _beside = value; Lay(); } }
        private bool _beside;
        public static float TagGap => KitTheme.Number("--ts-balloon-tag-gap");
        public static float TagTilt => KitTheme.Number("--ts-balloon-tag-tilt");
        public static float TagDrop => KitTheme.Number("--ts-balloon-tag-drop");

        public Vector2 Centre => _centre;
        public float TurnDeg { get; private set; }
        public Vector2 Knot { get; private set; }
        public IReadOnlyList<Vector2> LinePoints => _pts;
        public Vector2 TapeAt { get; private set; }
        public float TapeTilt { get; private set; }
        public float TapeWidth { get; private set; }
        public bool TapeShown => _tape.style.display != DisplayStyle.None;
        public Color TapeFace { get; private set; }
        public Color TapeInk { get; private set; }

        public void Tie(Vector2 centre, Vector2? from)
        {
            _centre = centre;
            _from = from;
            _tied = true;
            Lay();
        }

        private void Tones()
        {
            _core = ThemeController.TryResolverFor(this, out var theme) && theme.TryColour(LineRule.HandInk, out var c) ? c : ThemeColour.None;
            if (theme != null && theme.TryPixels(LineRule.OutlineWidth, out float width)) _lineWidth = width;
            _line.MarkDirtyRepaint();
        }

        private void Lay()
        {
            if (!_tied) return;
            var face = Face;
            var fl = face.layout;
            if (float.IsNaN(fl.height) || fl.height < 1f) return;
            var fc = new Vector2(fl.width / 2f, fl.height / 2f);
            for (var e = face; e != null && e != Balloon; e = e.parent) fc += e.layout.position;
            Balloon.style.left = _centre.x - fc.x;
            Balloon.style.top = _centre.y - fc.y;
            Balloon.style.transformOrigin = new TransformOrigin(fc.x, fc.y);
            bool line = _lineOn && _from.HasValue;
            TurnDeg = Big ? 0f : line ? FullBalloonRule.Turn(_centre, TurnToward ?? _from.Value, CapDeg) : TurnToward.HasValue ? FullBalloonRule.Turn(_centre, TurnToward.Value, CapDeg) : 0f;
            var turn = new Rotate(TurnDeg);
            Balloon.style.rotate = turn;
            Knot = FullBalloonRule.Knot(_centre, fl.height, TurnDeg);
            _pts.Clear();
            if (line)
            {
                var shaped = Path?.Invoke(_from.Value, Knot);
                if (shaped != null && shaped.Count >= 2) _pts.AddRange(shaped);
                else _pts.AddRange(FullBalloonRule.Sway(_from.Value, Knot, Big ? FullBalloonRule.PlaceWaves : FullBalloonRule.PinWaves));
            }
            _line.MarkDirtyRepaint();
            if (_from.HasValue)
            {
                var al = _anchor.layout;
                if (!float.IsNaN(al.width)) { _anchor.style.left = _from.Value.x - al.width / 2f; _anchor.style.top = _from.Value.y - al.height / 2f; }
            }

            bool tape = line && !string.IsNullOrEmpty(_words.text);
            _tape.style.display = tape ? DisplayStyle.Flex : DisplayStyle.None;
            if (!tape) return;
            var wl = _words.layout;
            TapeWidth = FullBalloonRule.TapeWidth(float.IsNaN(wl.width) ? 0f : wl.width);
            TapeAt = _beside ? _centre + new Vector2(fl.width / 2f + TagGap + TapeWidth / 2f, TagDrop)
                : Mid ? FullBalloonRule.Along(_pts, FullBalloonRule.TapeAlong + FullBalloonRule.TapeH) - new Vector2(TapeWidth / 2f, 0f)
                : FullBalloonRule.Along(_pts, FullBalloonRule.TapeAlong);
            TapeTilt = _beside || Mid ? TagTilt : FullBalloonRule.TapeTilt(TurnDeg);
            _tape.style.width = TapeWidth;
            _tape.style.left = TapeAt.x - TapeWidth / 2f;
            _tape.style.top = TapeAt.y - FullBalloonRule.TapeH / 2f;
            _tape.style.transformOrigin = new TransformOrigin(TapeWidth / 2f, FullBalloonRule.TapeH / 2f);
            var tilt = new Rotate(TapeTilt);
            _tape.style.rotate = tilt;
            if (!float.IsNaN(wl.width))
            {
                _words.style.left = (TapeWidth - wl.width) / 2f;
                _words.style.top = (FullBalloonRule.TapeH - wl.height) / 2f;
            }
            Inks();
        }

        private void Inks()
        {
            if (ThemeController.TryResolverFor(this, out var theme) && TsSurface.LookOf(_tape) is { } look && (look.Glass ? SurfaceRule.TryGlass(theme, look.Face, out var face) : theme.TryColour(look.Face, out face))) TapeFace = face;
            TapeInk = _words.resolvedStyle.color;
        }

        private void PaintLine(MeshGenerationContext mgc)
        {
            if (_pts.Count < 2) return;
            var p = mgc.painter2D;
            p.lineJoin = LineJoin.Round;
            p.lineCap = LineCap.Round;
            void Stroke(Color c, float w)
            {
                p.strokeColor = c;
                p.lineWidth = w;
                p.BeginPath();
                p.MoveTo(_pts[0]);
                for (int i = 1; i < _pts.Count; i++) p.LineTo(_pts[i]);
                p.Stroke();
            }
            Stroke(_core, _lineWidth);
            if (_category is { } place && _from.HasValue && _anchor.resolvedStyle.display == DisplayStyle.Flex && !float.IsNaN(_anchor.layout.width))
            {
                p.fillColor = place;
                p.BeginPath();
                p.Arc(_from.Value, _anchor.layout.width / 2f, 0f, 360f);
                p.Fill();
            }
        }
    }
}
