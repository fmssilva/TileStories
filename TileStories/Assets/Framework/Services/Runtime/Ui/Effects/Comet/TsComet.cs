// The App tab effect «Comet»: a gold trail along a path.
// A sharp gold head and a tail that fades along a path's last points; Ribbon: the whole path as a soft gold ribbon with an arrowhead (U-WC2-2).
// FadeS: the trail's one fade time (DC-191); Settle(since) fades it on the caller's clock; Puff(foot, k): Playful take-off and landing marks.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public sealed partial class TsComet : VisualElement
    {
        public const string Block = "ts-comet";
        public const string ColourToken = "--ts-wall-mark", WidthToken = "--ts-live-comet-width", PuffInk = "--ts-ink";
        private static float GlowWidth => KitTheme.Number("--ts-comet-glow-width");
        private static float GlowAlpha => KitTheme.Number("--ts-comet-glow-alpha");
        public static float RibbonAlpha => KitTheme.Number("--ts-line-ribbon-alpha");

        private readonly List<Vector2> _path = new();
        private float _fade = 1f, _puff;
        private Vector2 _foot;

        public TsComet()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.left = style.top = style.right = style.bottom = 0f;
            generateVisualContent += Paint;
        }

        public float Length { get; set; } = 60f;

        [UxmlAttribute]
        public bool Ribbon { get => _ribbon; set { _ribbon = value; EnableInClassList(Block + "--ribbon", value); MarkDirtyRepaint(); } }
        private bool _ribbon;

        public void Draw(IReadOnlyList<Vector2> path)
        {
            _path.Clear();
            if (path != null) _path.AddRange(path);
            MarkDirtyRepaint();
        }

        public IReadOnlyList<Vector2> Path => _path;

        public float Fade { get => _fade; set { _fade = Mathf.Clamp01(value); MarkDirtyRepaint(); } }

        public void Add(Vector2 p)
        {
            if (_path.Count > 0 && (_path[_path.Count - 1] - p).sqrMagnitude < 0.25f) return;
            _path.Add(p);
            while (_path.Count > 2 && TailLength(1) > Length) _path.RemoveAt(0);
            MarkDirtyRepaint();
        }

        public const string FadeToken = "--ts-duration-trail-fade";
        public static float FadeS => KitTheme.Number(FadeToken);

        public bool Settle(float since)
        {
            float s = FadeS;
            if (since >= s || s <= 0f) { if (_path.Count > 0 || _fade < 1f) Clear(); return true; }
            Fade = 1f - Mathf.Clamp01(since / s);
            return false;
        }

        public float Puffing => _puff;

        public void Puff(Vector2 foot, float k)
        {
            _foot = foot;
            _puff = Mathf.Clamp01(k);
            MarkDirtyRepaint();
        }

        public void Clear()
        {
            _path.Clear();
            _fade = 1f;
            _puff = 0f;
            MarkDirtyRepaint();
        }

        public float Drawn => Mathf.Min(TailLength(0), Length);

        private float TailLength(int from)
        {
            float d = 0f;
            for (int i = _path.Count - 1; i > from; i--) d += Vector2.Distance(_path[i], _path[i - 1]);
            return d;
        }

        private void Paint(MeshGenerationContext mgc)
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            if (_puff > 0f && theme.TryColour(PuffInk, out var ink)) PaintPuff(mgc.painter2D, ink);
            if (_path.Count < 2 || _fade <= 0f || !theme.TryColour(ColourToken, out var gold)) return;
            if (!theme.TryPixels(WidthToken, out float head)) { theme.Missing(WidthToken); return; }
            var p = mgc.painter2D;
            p.lineCap = LineCap.Round;
            if (_ribbon)
            {
                PaintRibbon(p, gold, head);
                return;
            }
            float along = 0f, length = Mathf.Max(1f, Drawn);
            for (int i = _path.Count - 1; i > 0 && along < length; i--)
            {
                float seg = Vector2.Distance(_path[i], _path[i - 1]);
                float u = Mathf.Clamp01((along + seg * 0.5f) / length);
                var c = gold;
                c.a = CometRule.AlongTail(u) * _fade;
                if (c.a > 0.01f)
                {
                    float width = CometRule.WidthAt(u, head);
                    var glow = c;
                    glow.a *= GlowAlpha;
                    Segment(p, _path[i], _path[i - 1], width * GlowWidth, glow);
                    Segment(p, _path[i], _path[i - 1], width, c);
                }
                along += seg;
            }
        }

        private void PaintRibbon(Painter2D p, Color gold, float head)
        {
            var c = gold;
            c.a = RibbonAlpha * _fade;
            float width = head * GlowWidth;
            var glow = c;
            glow.a *= GlowAlpha;
            int n = _path.Count;
            for (int i = 1; i < n; i++)
            {
                float u = (float)i / (n - 1);
                Segment(p, _path[i - 1], _path[i], CometRule.WidthAt(1f - u, width) * (1f + GlowWidth), glow);
                Segment(p, _path[i - 1], _path[i], CometRule.WidthAt(1f - u, width), c);
            }
            var tip = _path[n - 1];
            var back = (tip - _path[Mathf.Max(0, n - 3)]).normalized;
            var side = new Vector2(-back.y, back.x);
            float barb = width * 2.2f;
            p.fillColor = c;
            p.BeginPath();
            p.MoveTo(tip + back * barb * 0.6f);
            p.LineTo(tip - back * barb + side * barb);
            p.LineTo(tip - back * barb - side * barb);
            p.ClosePath();
            p.Fill();
        }

        private void PaintPuff(Painter2D p, Color ink)
        {
            float line = KitTheme.Number("--ts-cmp-comet-puff-line"), gap = KitTheme.Number("--ts-cmp-comet-puff-gap"), stroke = KitTheme.Number("--ts-cmp-comet-puff-stroke");
            float dot = KitTheme.Number("--ts-cmp-comet-puff-dot"), spread = KitTheme.Number("--ts-cmp-comet-puff-spread") * (1.6f - _puff * 0.6f);
            var c = ink;
            c.a = KitTheme.Number("--ts-cmp-comet-puff-line-alpha") * _puff;
            p.lineCap = LineCap.Round;
            float top = _foot.y + stroke;
            for (int i = -1; i <= 1; i++)
            {
                float x = _foot.x + i * gap;
                Segment(p, new Vector2(x, top), new Vector2(x, top + line * (i == 0 ? 1f : 0.7f)), stroke, c);
            }
            c.a = KitTheme.Number("--ts-cmp-comet-puff-dust-alpha") * _puff;
            p.fillColor = c;
            for (int i = -1; i <= 1; i++)
            {
                p.BeginPath();
                p.Arc(new Vector2(_foot.x + i * spread, _foot.y + line + dot), dot * (i == 0 ? 1.3f : 1f), 0f, 360f);
                p.Fill();
            }
        }

        private static void Segment(Painter2D p, Vector2 a, Vector2 b, float width, Color colour)
        {
            p.lineWidth = width;
            p.strokeColor = colour;
            p.BeginPath();
            p.MoveTo(a);
            p.LineTo(b);
            p.Stroke();
        }
    }
}
