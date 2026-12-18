// The App tab's Full balloon: a balloon, its line and the tape tied round it, laid out in its parent's px.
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
        public static float HaloPx => KitTheme.Number("--ts-balloon-halo");
        private static float TailStroke => KitTheme.Number("--ts-balloon-tail-stroke");
        private static float BandStroke => KitTheme.Number("--ts-balloon-band-stroke");
        private static float TailDeep => KitTheme.Number("--ts-balloon-tail-deep");

        private static readonly CustomStyleProperty<Color> LineCore = new("--ts-full-balloon-line");
        private static readonly CustomStyleProperty<Color> LineHalo = new("--ts-full-balloon-halo");

        private readonly VisualElement _line = new() { name = "full-balloon-line", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _tape = new() { name = "full-balloon-tape", pickingMode = PickingMode.Ignore };
        private readonly TsText _words = new("", "caption") { UnityBox = true, name = "full-balloon-words", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private readonly List<Vector2> _pts = new();
        private Vector2 _centre;
        private Vector2? _from;
        private bool _tied;
        private Color _core, _halo;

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
            _tape.generateVisualContent += PaintTape;
            _words.AddToClassList(Block + "__words");
            _words.style.position = Position.Absolute;
            _tape.Add(_words);
            _tape.style.display = DisplayStyle.None;
            Add(_tape);
            Balloon.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            _words.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            RegisterCallback<CustomStyleResolvedEvent>(Tones);
            ButtonStates.Hook(this, () => schedule.Execute(Lay));
        }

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
        public Color TapeEdge { get; private set; }

        public void Tie(Vector2 centre, Vector2? from)
        {
            _centre = centre;
            _from = from;
            _tied = true;
            Lay();
        }

        private void Tones(CustomStyleResolvedEvent e)
        {
            if (e.customStyle.TryGetValue(LineCore, out var c)) _core = c;
            if (e.customStyle.TryGetValue(LineHalo, out var h)) _halo = h;
            _line.MarkDirtyRepaint();
            _tape.MarkDirtyRepaint();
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
            TurnDeg = line ? FullBalloonRule.Turn(_centre, TurnToward ?? _from.Value, CapDeg) : TurnToward.HasValue ? FullBalloonRule.Turn(_centre, TurnToward.Value, CapDeg) : 0f;
            var turn = new Rotate(TurnDeg);
            Balloon.style.rotate = turn;
            Knot = FullBalloonRule.Knot(_centre, fl.height, TurnDeg);
            _pts.Clear();
            if (line)
            {
                var shaped = Path?.Invoke(_from.Value, Knot);
                if (shaped != null && shaped.Count >= 2) _pts.AddRange(shaped);
                else { _pts.Add(_from.Value); _pts.Add(Knot); }
            }
            _line.MarkDirtyRepaint();

            bool tape = line && !string.IsNullOrEmpty(_words.text);
            _tape.style.display = tape ? DisplayStyle.Flex : DisplayStyle.None;
            if (!tape) return;
            var wl = _words.layout;
            TapeWidth = FullBalloonRule.TapeWidth(float.IsNaN(wl.width) ? 0f : wl.width);
            TapeAt = _beside ? _centre + new Vector2(fl.width / 2f + TagGap + TapeWidth / 2f, TagDrop) : FullBalloonRule.Along(_pts, FullBalloonRule.TapeAlong);
            TapeTilt = _beside ? TagTilt : FullBalloonRule.TapeTilt(TurnDeg);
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
            _tape.MarkDirtyRepaint();
        }

        private void Inks()
        {
            ThemeController.TryResolverFor(this, out var theme);
            var spec = Face.Q<TsRoughFrame>("frame")?.Spec;
            Color face = spec != null && spec.Face.a > 0.05f ? spec.Face : default;
            if (face.a <= 0.05f && theme != null) theme.TryColour("--ts-mat-balloon", out face);
            Color sheet = default;
            bool paper = ThemeController.IsPlayful(this) && theme != null && theme.TryColour(PaperToken, out sheet);
            if (paper) face = sheet;
            string role = paper ? "" : TapeRole ?? (Balloon as TsIconButton)?.Role ?? "";
            Color ink = _halo;
            if (theme != null && !(role != "" && theme.TryColour("--ts-role-" + role + "-ink", out ink))) theme.TryColour("--ts-ink", out ink);
            face.a = 1f;
            TapeEdge = theme != null && theme.TryColour("--ts-outline", out var edge) ? edge : _halo;
            TapeFace = face;
            TapeInk = ink;
            string wears = System.Array.IndexOf(InkRoles, role) >= 0 ? role : "";
            foreach (string r in InkRoles) _words.EnableInClassList(Block + "__words--role-" + r, r == wears);
            _words.EnableInClassList(Block + "__words--ink", wears == "");
        }

        public const string PaperToken = "--ts-sheet-open";

        private static readonly string[] InkRoles = { "story", "guide", "save", "media", "play", "saved", "destructive" };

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
            Stroke(_halo, _lineWidth + 2f * HaloPx);
            Stroke(_core, _lineWidth);
        }

        private void PaintTape(MeshGenerationContext mgc)
        {
            if (!TapeShown || TapeWidth <= 0f) return;
            var p = mgc.painter2D;
            var o = new Vector2(TapeWidth / 2f, FullBalloonRule.TapeH / 2f);
            p.lineJoin = LineJoin.Round;
            void Poly(IReadOnlyList<Vector2> pts, Color fill, float stroke)
            {
                p.BeginPath();
                p.MoveTo(pts[0] + o);
                for (int i = 1; i < pts.Count; i++) p.LineTo(pts[i] + o);
                p.ClosePath();
                p.fillColor = fill;
                p.Fill();
                p.strokeColor = TapeEdge;
                p.lineWidth = stroke;
                p.Stroke();
            }
            var deep = Color.Lerp(TapeFace, TapeEdge, TailDeep);
            deep.a = 1f;
            Poly(FullBalloonRule.Tail(TapeWidth, -1), deep, TailStroke);
            Poly(FullBalloonRule.Tail(TapeWidth, 1), deep, TailStroke);
            Poly(FullBalloonRule.Band(TapeWidth), TapeFace, BandStroke);
        }
    }
}
