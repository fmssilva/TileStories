using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The App tab's Full balloon: a balloon, its line and the tape tied round it, laid out in its parent's px.
    // The Full balloon (1.2.4, AT-23/26/33; OT-60/61/62/74; the OT2-OT5 boards): one model for every instance, Playful On tap's main
    // balloon and its button balloons (and later the tour's balloon):
    //   - the balloon: the hand-drawn pear with its knot (HandShapeRule's Balloon, volume and shine): a button's disc wears it (an icon
    //     button: its role paper, ButtonStates, its tap), or a body holds words (Body: the main balloon, no tape, OT-61);
    //   - the line: from a point (where it is tied: the main line's split knot, OT-74) to the balloon's knot; the balloon turns so its foot
    //     meets it (at most 45 deg); the line's shape is its client's (Path: the world's WorldLineRule, a soft S; straight by default),
    //     drawn in the balloon's line skin (its face over a fine outline edge, Balloon.uss), behind the balloon;
    //   - the tape: a cloth band with folded tails tied round the line just under the knot (16 px along it), tilted with the balloon, the
    //     balloon's paper, its words in that paper's ink (the role's -ink token, else --ts-ink), edged like the balloon (--ts-outline).
    // Each part optional (LineOn, Tape ""). Fills its parent; never takes a tap but the balloon's.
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
        // the line's tones until its look resolves them (LineCore / LineHalo): none drawn
        private Color _core, _halo;

        public FullBalloonView() : this(null) { }

        // `balloon`: an icon button whose disc wears the balloon, or a body (Body()); null = an empty body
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
            // - the balloon's face (its role paper, its state) settles once it joins a panel or the mode changes: the tape follows it
            ButtonStates.Hook(this, () => schedule.Execute(Lay));
        }

        // A body balloon: the pear round what it holds (the main balloon's words)
        public static VisualElement Body()
        {
            var b = new VisualElement { name = "full-balloon-body" };
            b.AddToClassList(Block + "__body");
            b.Add(TsParts.Frame());
            return b;
        }

        public VisualElement Balloon { get; }
        // The tape (laid out in this view's parent's px): a client may lift it into a sibling layer over other balloons (the Lab's ribbons)
        public VisualElement TapePart => _tape;
        // The pear itself: the icon button's disc, else the body
        public VisualElement Face => Balloon.Q(className: TsIconButton.Block + "__disc") ?? Balloon;
        // The line's shape from its tied end to the knot (the client's: the world's soft S); null = straight
        public Func<Vector2, Vector2, IReadOnlyList<Vector2>> Path { get; set; }
        public bool LineOn { get => _lineOn; set { _lineOn = value; Lay(); } }
        private bool _lineOn = true;
        // The line's core width (px; its halo HaloPx each side)
        public float LineWidth { get => _lineWidth; set { _lineWidth = Mathf.Max(0.5f, value); _line.MarkDirtyRepaint(); } }
        private float _lineWidth = 3.6f;
        public float CapDeg { get; set; } = FullBalloonRule.CapDeg;
        // The point its foot turns toward (null: the line's tied end); a curved line's last stretch (the bunch's ties arrive from below).
        // Set with no line of its own, the balloon still turns: its foot onto a line drawn by someone else (OT-121)
        public Vector2? TurnToward { get; set; }
        // The tape's words ("" for no tape) and the role whose ink they take (an icon button's own role by default)
        public string Tape { get => _words.text; set { _words.text = value ?? ""; Lay(); } }
        public string TapeRole { get; set; }
        // V12d (AT-255, G-A D65): an action balloon's tag beside it (the mock's paper tag right of the balloon, slightly tilted), not on
        // its line: the words never cross the balloons of a bunch
        public bool TapeBeside { get => _beside; set { _beside = value; Lay(); } }
        private bool _beside;
        public static float TagGap => KitTheme.Number("--ts-balloon-tag-gap");
        public static float TagTilt => KitTheme.Number("--ts-balloon-tag-tilt");
        public static float TagDrop => KitTheme.Number("--ts-balloon-tag-drop");

        // This layout: the balloon's centre, its turn, its knot, the line's points, the tape's centre, tilt and width (parent px)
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

        // Put the balloon's centre at `centre`, its line tied at `from` (null: no line), both in this view's parent's px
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
            // - the face's centre inside the balloon element (layout only: a CTA's scale and lift never move the knot)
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

            // - the tape on the line under the knot (none without a line or words)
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

        // The tape's paper (the balloon's drawn face) and its words' ink (the role's ink token)
        private void Inks()
        {
            ThemeController.TryResolverFor(this, out var theme);
            var spec = Face.Q<TsRoughFrame>("frame")?.Spec;
            Color face = spec != null && spec.Face.a > 0.05f ? spec.Face : default;
            if (face.a <= 0.05f && theme != null) theme.TryColour("--ts-mat-balloon", out face);
            string role = TapeRole ?? (Balloon as TsIconButton)?.Role ?? "";
            Color ink = _halo;
            if (theme != null && !(role != "" && theme.TryColour("--ts-role-" + role + "-ink", out ink))) theme.TryColour("--ts-ink", out ink);
            face.a = 1f;
            TapeEdge = theme != null && theme.TryColour("--ts-outline", out var edge) ? edge : _halo;
            TapeFace = face;
            TapeInk = ink;
            // - the words wear the role's ink by a modifier class (KIT-20: the sheet's look, never a C# colour)
            string wears = System.Array.IndexOf(InkRoles, role) >= 0 ? role : "";
            foreach (string r in InkRoles) _words.EnableInClassList(Block + "__words--role-" + r, r == wears);
            _words.EnableInClassList(Block + "__words--ink", wears == "");
        }

        // The roles whose ink the theme writes (--ts-role-<role>-ink): Balloon.uss names each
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
