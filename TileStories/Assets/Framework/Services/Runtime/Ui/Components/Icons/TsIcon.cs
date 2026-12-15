using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // One UI line icon, drawn with Painter2D at the look's icon stroke (times the look's --ts-icon-stroke-scale: Playful dark 0.8, AT-122).
    // One UI icon: the Lab's line icon drawn with Painter2D on the 24-unit grid, in the element's colour at --ts-icon-stroke (Playful's
    // heavier line comes with its tokens), crisp at any size. Components.uss sizes it; the stroke is the part's own --icon-stroke when a
    // sheet gives the icon one (a plain number: the bar's 1.8, U-AT3a4), else the look's --ts-icon-stroke read from the look it sits under
    // (ThemeController.TryResolverFor: a px token cannot be read from customStyle as a number).
    [UxmlElement]
    public partial class TsIcon : VisualElement
    {
        public const string UssClass = "ts-icon";
        public const string StrokeToken = "--ts-icon-stroke";
        public const string StrokeScaleToken = "--ts-icon-stroke-scale";
        // A part's own stroke for its icons (a plain number, set on the icon by its owner's sheet: the nav bar's --ts-navbar-stroke)
        public static readonly CustomStyleProperty<float> LocalStroke = new("--icon-stroke");

        private string _key = "";
        private List<IconOp> _ops = new();
        private float _stroke = 2f;

        // The stroke it draws with now (the part's own or the look's)
        public float Stroke => _stroke;
        private bool _filled;

        // Which drawing (a UiIcons key); "" draws nothing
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

        // Filled in its colour as well as stroked (the main icon button's glyph)
        [UxmlAttribute]
        public bool Filled
        {
            get => _filled;
            set { _filled = value; MarkDirtyRepaint(); }
        }

        public TsIcon() : this("") { }

        public TsIcon(string key)
        {
            AddToClassList(UssClass);
            pickingMode = PickingMode.Ignore;
            Key = key;
            generateVisualContent += Draw;
            // - the look's classes changed (a style, a mode), or it joined a look: read the stroke again (a plain icon has no custom style of
            //   its own, so the attach and the mode's change read it too)
            RegisterCallback<CustomStyleResolvedEvent>(_ => ReadStroke());
            RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= ReadStroke; ThemeController.ModeChanged += ReadStroke; ReadStroke(); });
            RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= ReadStroke);
        }

        private void ReadStroke()
        {
            if (customStyle.TryGetValue(LocalStroke, out float local) && local > 0f) _stroke = local;
            else if (ThemeController.TryResolverFor(this, out var theme) && theme.TryPixels(StrokeToken, out float s)) _stroke = s * (theme.TryNumber(StrokeScaleToken, out float k) && k > 0f ? k : 1f);
            MarkDirtyRepaint();
        }

        // Stroke (and fill) the drawing, scaled from its 24-unit box into the content box, centred
        private void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (_ops.Count == 0 || r.width <= 0f || r.height <= 0f) return;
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
            if (_filled || solid) p.Fill();
            if (!solid) p.Stroke();
        }
    }
}
