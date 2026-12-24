// One UI line icon, drawn with Painter2D at the look's icon stroke.
// Asked by function (TsIcons); Bold = the same drawing at --ts-icon-stroke-bold, On = a pair's second drawing; Key = the resolved drawing.
// Colour (U-ICONS-PLAYFUL-B): with the Style's box on, a first pass fills the closed shapes with IconColourRule's tint, offset; the mood mark takes its colour.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsIcon : VisualElement
    {
        public const string UssClass = "ts-icon";
        public const string SpriteClass = "ts-icon--sprite";
        public const string StrokeToken = "--ts-icon-stroke";
        public const string BoldToken = "--ts-icon-stroke-bold";
        public static readonly CustomStyleProperty<float> LocalStroke = new("--icon-stroke");

        private string _name = "", _key = "";
        private List<IconLayer> _layers = new();
        private List<IconOp> _closed = new();
        private Color _tint, _mood;
        private bool _tinted, _moody;
        private float _offset;
        private IconFace _face;
        private readonly float _baseStroke = 2f;
        private float _stroke;
        private string _ink;
        private Sprite _sprite;
        private bool _filled, _bold, _on, _playful;

        public float Stroke => _stroke;

        public bool Tinted => _tinted && _closed.Count > 0;

        public Color Tint => _tint;

        public IconFace Face
        {
            get => _face;
            set { if (_face == value) return; _face = value; ReadColour(); }
        }

        [UxmlAttribute]
        public string Function
        {
            get => _name;
            set { _name = value ?? ""; Resolve(); }
        }

        public string Key
        {
            get => _key;
            set => Function = value;
        }

        public string Drawn => _key;

        [UxmlAttribute]
        public bool Bold
        {
            get => _bold;
            set { if (_bold == value) return; _bold = value; ReadStroke(); }
        }

        public bool On
        {
            get => _on;
            set { if (_on == value) return; _on = value; Resolve(); }
        }

        [UxmlAttribute]
        public bool Filled
        {
            get => _filled;
            set { if (_filled == value) return; _filled = value; MarkDirtyRepaint(); }
        }

        public string Ink
        {
            get => _ink;
            set { _ink = string.IsNullOrEmpty(value) ? null : value; ReadInk(); }
        }

        public Sprite Sprite
        {
            get => _sprite;
            set
            {
                _sprite = value;
                style.backgroundImage = value != null ? new StyleBackground(value) : new StyleBackground(StyleKeyword.Null);
                EnableInClassList(SpriteClass, value != null);
                EnableInClassList(UssClass, value == null);
                MarkDirtyRepaint();
            }
        }

        public TsIcon() : this("") { }

        public TsIcon(string function)
        {
            AddToClassList(UssClass);
            pickingMode = PickingMode.Ignore;
            _stroke = _baseStroke;
            Function = function;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(_ => ReadStroke());
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                ThemeController.ModeChanged -= ReadLook;
                ThemeController.ModeChanged += ReadLook;
                ThemeController.IconColourChanged -= ReadColour;
                ThemeController.IconColourChanged += ReadColour;
                ReadLook();
            });
            RegisterCallback<DetachFromPanelEvent>(_ => { ThemeController.ModeChanged -= ReadLook; ThemeController.IconColourChanged -= ReadColour; });
        }

        protected void ShowDrawing(string drawing)
        {
            _key = drawing ?? "";
            _layers = IconPathRule.Layers(TsIcons.Svg(_key));
            _closed = UiIcons.IsSolid(_key) ? new List<IconOp>() : IconPathRule.ClosedShapes(_layers);
            ReadColour();
        }

        protected virtual void Resolve() => ShowDrawing(TsIcons.Drawing(_name, _playful, _on));

        private void ReadLook()
        {
            bool playful = panel != null && ThemeController.IsPlayful(this);
            if (playful != _playful) { _playful = playful; Resolve(); }
            ReadStroke();
            ReadInk();
            ReadColour();
        }

        private void ReadColour()
        {
            _tinted = _moody = false;
            _offset = 0f;
            if (panel != null && ThemeController.TryResolverFor(this, out var theme))
            {
                var f = TsIcons.Of(_name);
                bool on = ThemeController.IconColourOn(ThemeController.StyleOf(this));
                string tint = IconColourRule.TintToken(f, _face, on), mood = IconColourRule.MoodToken(f, on);
                _tinted = tint != "" && theme.TryColour(tint, out _tint);
                _moody = mood != "" && theme.TryColour(mood, out _mood);
                if (_tinted && theme.TryNumber(IconColourRule.Offset, out float offset)) _offset = offset;
            }
            MarkDirtyRepaint();
        }

        private void ReadStroke()
        {
            bool themed = ThemeController.TryResolverFor(this, out var theme);
            if (_bold && themed && (theme.TryNumber(BoldToken, out float bold) || theme.TryPixels(BoldToken, out bold))) _stroke = bold;
            else if (customStyle.TryGetValue(LocalStroke, out float local) && local > 0f) _stroke = local;
            else if (themed && theme.TryPixels(StrokeToken, out float s)) _stroke = s;
            else _stroke = _baseStroke;
            MarkDirtyRepaint();
        }

        private void ReadInk()
        {
            KitPaint.Ink(this, _ink != null && ThemeController.TryResolverFor(this, out var theme) && theme.TryColour(_ink, out Color colour) ? colour : KitPaint.Sheet);
        }

        private void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (_sprite != null || _layers.Count == 0 || r.width <= 0f || r.height <= 0f) return;
            float k = Mathf.Min(r.width, r.height) / 24f;
            var o = new Vector2(r.x + (r.width - 24f * k) / 2f, r.y + (r.height - 24f * k) / 2f);
            Vector2 P(float x, float y) => o + new Vector2(x, y) * k;
            var p = mgc.painter2D;
            p.lineCap = LineCap.Round;
            p.lineJoin = LineJoin.Round;
            var colour = resolvedStyle.color;
            bool solid = UiIcons.IsSolid(_key);
            if (_tinted && !_filled && _closed.Count > 0)
            {
                var tint = _tint;
                tint.a *= colour.a;
                p.fillColor = tint;
                p.BeginPath();
                Trace(p, _closed, (x, y) => P(x + _offset, y + _offset));
                p.Fill(FillRule.OddEven);
            }
            foreach (var layer in _layers)
            {
                var c = colour;
                if (layer.Mood && _moody) { c = _mood; c.a *= colour.a; }
                c.a *= layer.Opacity;
                p.lineWidth = _stroke * k * layer.Width;
                p.strokeColor = c;
                p.BeginPath();
                Trace(p, layer.Ops, P);
                var fill = c;
                fill.a *= layer.Fill ? layer.FillOpacity : 1f;
                p.fillColor = fill;
                if (solid) p.Fill();
                else if (_filled || layer.Fill) p.Fill(FillRule.OddEven);
                if (!solid) p.Stroke();
            }
        }

        private static void Trace(Painter2D p, List<IconOp> ops, System.Func<float, float, Vector2> at)
        {
            foreach (var op in ops)
            {
                switch (op.Op)
                {
                    case IconOp.Kind.Move: p.MoveTo(at(op.X, op.Y)); break;
                    case IconOp.Kind.Line: p.LineTo(at(op.X, op.Y)); break;
                    case IconOp.Kind.Cubic: p.BezierCurveTo(at(op.X1, op.Y1), at(op.X2, op.Y2), at(op.X, op.Y)); break;
                    case IconOp.Kind.Close: p.ClosePath(); break;
                }
            }
        }
    }
}
