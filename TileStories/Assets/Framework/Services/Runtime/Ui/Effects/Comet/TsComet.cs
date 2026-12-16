// The App tab effect «Comet» as a trail: a sharp gold head and a tail that fades along a path's last points.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The App tab effect «Comet» (1.2.5, DC-217) drawn behind a moving thing (Azu's jump, DC-191): Path is the head's way so far (the
    // newest point last); the comet keeps only its last `Length` points of path (≤ 60 pt), the light and width along it CometRule's (1 at
    // the head, a soft-out fade to 0, thinning to half), over a soft glow three times as wide. Fade (1 -> 0) dims the whole comet as it goes. In the CTA gold (--ts-wall-mark),
    // the head's width the theme's --ts-live-comet-width (2 Premium, 3 Playful; none drawn when the look names none, C2-3). Passive: its owner moves it.
    public sealed class TsComet : VisualElement
    {
        public const string Block = "ts-comet";
        public const string ColourToken = "--ts-wall-mark", WidthToken = "--ts-live-comet-width";
        // The soft glow under the line (the Live rim's light): its width as times the line's, and its share of the line's light
        private static float GlowWidth => KitTheme.Number("--ts-comet-glow-width");
        private static float GlowAlpha => KitTheme.Number("--ts-comet-glow-alpha");

        private readonly List<Vector2> _path = new();
        private float _fade = 1f;

        public TsComet()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.left = style.top = style.right = style.bottom = 0f;
            generateVisualContent += Paint;
        }

        // The comet's longest tail, in points along its path
        public float Length { get; set; } = 60f;

        // The head's way so far, in this element's space (the newest point last)
        public IReadOnlyList<Vector2> Path => _path;

        public float Fade { get => _fade; set { _fade = Mathf.Clamp01(value); MarkDirtyRepaint(); } }

        // The head moved to `p`: kept, the tail beyond Length dropped
        public void Add(Vector2 p)
        {
            if (_path.Count > 0 && (_path[_path.Count - 1] - p).sqrMagnitude < 0.25f) return;
            _path.Add(p);
            while (_path.Count > 2 && TailLength(1) > Length) _path.RemoveAt(0);
            MarkDirtyRepaint();
        }

        public void Clear()
        {
            _path.Clear();
            _fade = 1f;
            MarkDirtyRepaint();
        }

        // The tail's length drawn now (≤ Length)
        public float Drawn => Mathf.Min(TailLength(0), Length);

        private float TailLength(int from)
        {
            float d = 0f;
            for (int i = _path.Count - 1; i > from; i--) d += Vector2.Distance(_path[i], _path[i - 1]);
            return d;
        }

        private void Paint(MeshGenerationContext mgc)
        {
            if (_path.Count < 2 || _fade <= 0f || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour(ColourToken, out var gold)) return;
            if (!theme.TryPixels(WidthToken, out float head)) { theme.Missing(WidthToken); return; }
            var p = mgc.painter2D;
            p.lineCap = LineCap.Round;
            float along = 0f, length = Mathf.Max(1f, Drawn);
            // - from the head back: each segment in the light and width of its place along the tail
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
