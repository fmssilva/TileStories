// One UI line icon, drawn with Painter2D at the look's icon stroke (times the look's --ts-icon-stroke-scale: Playful dark 0.8, AT-122).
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
        public const string StrokeScaleToken = "--ts-icon-stroke-scale";
        public static readonly CustomStyleProperty<float> LocalStroke = new("--icon-stroke");

        private string _key = "";
        private List<IconOp> _ops = new();
        private float _stroke = 2f;
        private string _ink;
        private Sprite _sprite;

        public float Stroke => _stroke;
        private bool _filled;

        [UxmlAttribute]
        public string Key
        {
            get => _key;
            set
            {
                _key = value ?? "";
                _ops = IconPathRule.Parse(UiIcons.Of(_key));
                MarkDirtyRepaint();
            }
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

        public TsIcon(string key)
        {
            AddToClassList(UssClass);
            pickingMode = PickingMode.Ignore;
            Key = key;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(_ => ReadStroke());
            RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= ReadLook; ThemeController.ModeChanged += ReadLook; ReadLook(); });
            RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= ReadLook);
        }

        private void ReadLook()
        {
            ReadStroke();
            ReadInk();
        }

        private void ReadStroke()
        {
            if (customStyle.TryGetValue(LocalStroke, out float local) && local > 0f) _stroke = local;
            else if (ThemeController.TryResolverFor(this, out var theme) && theme.TryPixels(StrokeToken, out float s)) { _stroke = s; if (theme.TryNumber(StrokeScaleToken, out float k) && k > 0f) _stroke *= k; }
            MarkDirtyRepaint();
        }

        private void ReadInk()
        {
            KitPaint.Ink(this, _ink != null && ThemeController.TryResolverFor(this, out var theme) && theme.TryColour(_ink, out Color colour) ? colour : KitPaint.Sheet);
        }

        private void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (_sprite != null || _ops.Count == 0 || r.width <= 0f || r.height <= 0f) return;
            float k = Mathf.Min(r.width, r.height) / 24f;
            var o = new Vector2(r.x + (r.width - 24f * k) / 2f, r.y + (r.height - 24f * k) / 2f);
            Vector2 P(float x, float y) => o + new Vector2(x, y) * k;
            var p = mgc.painter2D;
            p.lineWidth = _stroke * k;
            p.lineCap = LineCap.Round;
            p.lineJoin = LineJoin.Round;
            p.strokeColor = resolvedStyle.color;
            p.fillColor = resolvedStyle.color;
            p.BeginPath();
            foreach (var op in _ops)
            {
                switch (op.Op)
                {
                    case IconOp.Kind.Move: p.MoveTo(P(op.X, op.Y)); break;
                    case IconOp.Kind.Line: p.LineTo(P(op.X, op.Y)); break;
                    case IconOp.Kind.Cubic: p.BezierCurveTo(P(op.X1, op.Y1), P(op.X2, op.Y2), P(op.X, op.Y)); break;
                    case IconOp.Kind.Close: p.ClosePath(); break;
                }
            }
            bool solid = UiIcons.IsSolid(_key);
            if (solid) p.Fill();
            else if (_filled) p.Fill(FillRule.OddEven);
            if (!solid) p.Stroke();
        }
    }
}
