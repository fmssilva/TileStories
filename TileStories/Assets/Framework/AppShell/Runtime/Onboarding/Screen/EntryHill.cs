using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // One Playful hill: an ellipse's top over a filled ground, outlined, drawn with Painter2D.
    // The Lab's .st-hill / .ent-hill (a border-radius ellipse). Its fill and outline colours come from the sheet as custom
    // properties (--entry-hill-fill, --entry-hill-line: the theme's tokens), with --entry-hill-rise-units (how many touch targets
    // tall the arc is); the outline's width and the touch target from the theme's resolver; USS rotates and shifts it.
    public sealed class EntryHill : VisualElement
    {
        public const string Block = "entry-hill";

        private static readonly CustomStyleProperty<Color> FillProperty = new CustomStyleProperty<Color>("--entry-hill-fill");
        private static readonly CustomStyleProperty<Color> LineProperty = new CustomStyleProperty<Color>("--entry-hill-line");
        // - a length token does not come through customStyle as a float: the theme's resolver gives its pixels
        public const string LineWidthToken = "--ts-outline-width", RiseToken = "--ts-touch-target";
        private static readonly CustomStyleProperty<float> RiseUnitsProperty = new CustomStyleProperty<float>("--entry-hill-rise-units");
        // A quarter ellipse as one cubic: the control points' share of the radius
        private const float Kappa = 0.5522848f;

        private Color _fill, _line;
        private float _lineWidth, _rise;

        public EntryHill(string modifier)
        {
            AddToClassList(Block);
            AddToClassList(Block + "--" + modifier);
            pickingMode = PickingMode.Ignore;
            RegisterCallback<CustomStyleResolvedEvent>(OnStyle);
            generateVisualContent += Draw;
        }

        private void OnStyle(CustomStyleResolvedEvent e)
        {
            e.customStyle.TryGetValue(FillProperty, out _fill);
            e.customStyle.TryGetValue(LineProperty, out _line);
            float rise = 0f;
            _lineWidth = 0f;
            if (ThemeController.TryResolverFor(this, out var theme))
            {
                theme.TryPixels(LineWidthToken, out _lineWidth);
                theme.TryPixels(RiseToken, out rise);
            }
            if (!e.customStyle.TryGetValue(RiseUnitsProperty, out float units)) units = 1f;
            _rise = rise * units;
            MarkDirtyRepaint();
        }

        // The hill: from the left edge up over the ellipse's top to the right edge, then the ground under it
        private void Draw(MeshGenerationContext ctx)
        {
            float w = contentRect.width, h = contentRect.height;
            if (w <= 0f || h <= 0f) return;
            float ry = Mathf.Min(_rise, h), rx = w / 2f;
            var p = ctx.painter2D;
            p.BeginPath();
            p.MoveTo(new Vector2(0f, ry));
            p.BezierCurveTo(new Vector2(0f, ry - ry * Kappa), new Vector2(rx - rx * Kappa, 0f), new Vector2(rx, 0f));
            p.BezierCurveTo(new Vector2(rx + rx * Kappa, 0f), new Vector2(w, ry - ry * Kappa), new Vector2(w, ry));
            p.LineTo(new Vector2(w, h));
            p.LineTo(new Vector2(0f, h));
            p.ClosePath();
            p.fillColor = _fill;
            p.Fill();
            if (_lineWidth <= 0f) return;
            // - the outline: up the left side, over the top, down the right side; never along the foot (the screen's edge)
            p.BeginPath();
            p.MoveTo(new Vector2(0f, h));
            p.LineTo(new Vector2(0f, ry));
            p.BezierCurveTo(new Vector2(0f, ry - ry * Kappa), new Vector2(rx - rx * Kappa, 0f), new Vector2(rx, 0f));
            p.BezierCurveTo(new Vector2(rx + rx * Kappa, 0f), new Vector2(w, ry - ry * Kappa), new Vector2(w, ry));
            p.LineTo(new Vector2(w, h));
            p.strokeColor = _line;
            p.lineWidth = _lineWidth;
            p.Stroke();
        }
    }
}
