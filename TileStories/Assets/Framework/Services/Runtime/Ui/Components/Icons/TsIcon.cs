// One UI line icon, drawn with Painter2D at the look's icon stroke.
// Asked by function (TsIcons, U-ICONS-1); Bold draws the same drawing at --ts-icon-stroke-bold (chosen or on), On shows a pair's
// second drawing; each layer keeps its opacity, width share and fill. Key is the resolved drawing.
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
        private readonly float _baseStroke = 2f;
        private float _stroke;
        private string _ink;
        private Sprite _sprite;
        private bool _filled, _bold, _on, _playful;

        public float Stroke => _stroke;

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
            RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= ReadLook; ThemeController.ModeChanged += ReadLook; ReadLook(); });
            RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= ReadLook);
        }

        protected void ShowDrawing(string drawing)
        {
            _key = drawing ?? "";
            _layers = IconPathRule.Layers(TsIcons.Svg(_key));
            MarkDirtyRepaint();
        }

        protected virtual void Resolve() => ShowDrawing(TsIcons.Drawing(_name, _playful, _on));

        private void ReadLook()
        {
            bool playful = panel != null && ThemeController.IsPlayful(this);
            if (playful != _playful) { _playful = playful; Resolve(); }
            ReadStroke();
            ReadInk();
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
            foreach (var layer in _layers)
            {
                var c = colour;
                c.a *= layer.Opacity;
                p.lineWidth = _stroke * k * layer.Width;
                p.strokeColor = c;
                p.BeginPath();
                foreach (var op in layer.Ops)
                {
                    switch (op.Op)
                    {
                        case IconOp.Kind.Move: p.MoveTo(P(op.X, op.Y)); break;
                        case IconOp.Kind.Line: p.LineTo(P(op.X, op.Y)); break;
                        case IconOp.Kind.Cubic: p.BezierCurveTo(P(op.X1, op.Y1), P(op.X2, op.Y2), P(op.X, op.Y)); break;
                        case IconOp.Kind.Close: p.ClosePath(); break;
                    }
                }
                var fill = c;
                fill.a *= layer.Fill ? layer.FillOpacity : 1f;
                p.fillColor = fill;
                if (solid) p.Fill();
                else if (_filled || layer.Fill) p.Fill(FillRule.OddEven);
                if (!solid) p.Stroke();
            }
        }
    }
}
