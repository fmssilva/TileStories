using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Playful's hand-drawn frame drawn in code along the whole edge (the RoughFrame spike, Wobble knob).
    // Painter2D in generateVisualContent: the element's rounded box walked in short steps, each point pushed across the edge by a seeded
    // noise of the wobble's amplitude, with an optional tail on any side in the same outline (its tip never wobbles, so the line meets
    // there). Rebuilt on every resize (GeometryChangedEvent), so a long frame never stretches a 9-slice. Drawn as the Lab's .ts-drawn: a
    // hard shadow in the same wobble (--ts-rough-shadow), the face (--ts-rough-face), the ink line (the element's text colour at its
    // border width); with no face set only the line. --ts-rough-wobble, when set, is the amplitude (the look's --ts-wobble). Spike:
    // LastBuildMs is the path's build time (the Editor's frame cost); the device check is antialiasing and frame time.
    [UxmlElement]
    public partial class TsRoughFrame : VisualElement
    {
        public const string Block = "ts-rough-frame";
        public static readonly string[] Sides = { "bottom", "top", "left", "right" };
        // One step along the edge (panel px) and the corner's steps
        private const float StepPx = 6f;
        private const int CornerSteps = 6;
        // The tail's half width as a share of its depth (a speech bubble's)
        private const float TailHalfShare = 0.8f;
        // The hard shadow's offset in line widths, right and down (the Lab's 3 x 4 px at its 2 px line)
        private const float ShadowRightLines = 1.5f, ShadowDownLines = 2f;

        private static readonly CustomStyleProperty<Color> FaceProperty = new("--ts-rough-face");
        private static readonly CustomStyleProperty<Color> ShadowProperty = new("--ts-rough-shadow");
        private static readonly CustomStyleProperty<float> WobbleProperty = new("--ts-rough-wobble");

        private int _seed = 1;
        private float _wobble = 1.5f;
        private float _tailAt = -1f;
        private float _tail = 12f;
        private string _tailSide = "bottom";
        private Color _face, _shadow;

        // The path's last build time in milliseconds (the spike's measure)
        public float LastBuildMs { get; private set; }
        // The points of the last outline (the spike's test reads its count)
        public int LastPointCount { get; private set; }
        // The tail's tip of the last outline, in the frame's own space (NaN when it has no tail)
        public Vector2 LastTailTip { get; private set; } = new(float.NaN, float.NaN);

        public TsRoughFrame()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<GeometryChangedEvent>(_ => MarkDirtyRepaint());
            RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                _face = e.customStyle.TryGetValue(FaceProperty, out var face) ? face : default;
                _shadow = e.customStyle.TryGetValue(ShadowProperty, out var shadow) ? shadow : default;
                if (e.customStyle.TryGetValue(WobbleProperty, out float wobble)) _wobble = Mathf.Max(0f, wobble);
                MarkDirtyRepaint();
            });
        }

        // The seed (Neat, Sketchy, Doodle are three seeds of one drawing)
        [UxmlAttribute] public int Seed { get => _seed; set { _seed = value; MarkDirtyRepaint(); } }
        // How far the line wanders across the edge (panel px; the --ts-wobble token's value); 0 = a clean line
        [UxmlAttribute] public float Wobble { get => _wobble; set { _wobble = Mathf.Max(0f, value); MarkDirtyRepaint(); } }
        // Where the tail sits along its side (0..1 of the side's length, from the left or the top); below 0 = no tail
        [UxmlAttribute] public float TailAt { get => _tailAt; set { _tailAt = value; MarkDirtyRepaint(); } }
        // The tail's depth out of the box (panel px; the --ts-bubble-tail token's value), kept inside the element
        [UxmlAttribute] public float Tail { get => _tail; set { _tail = Mathf.Max(0f, value); MarkDirtyRepaint(); } }
        // The side the tail points from: bottom, top, left or right
        [UxmlAttribute] public string TailSide { get => _tailSide; set { _tailSide = System.Array.IndexOf(Sides, value) >= 0 ? value : "bottom"; MarkDirtyRepaint(); } }

        // The box the outline is drawn round inside the element: in by the line, the wobble, the tail on its side and the shadow
        public Rect BodyRect()
        {
            var r = contentRect;
            float line = Mathf.Max(1f, resolvedStyle.borderTopWidth);
            float inset = line * 0.5f + _wobble;
            bool tail = _tailAt >= 0f;
            float right = _shadow.a > 0f ? line * ShadowRightLines : 0f, down = _shadow.a > 0f ? line * ShadowDownLines : 0f;
            float l = inset + (tail && _tailSide == "left" ? _tail : 0f), t = inset + (tail && _tailSide == "top" ? _tail : 0f);
            float rr = inset + right + (tail && _tailSide == "right" ? _tail : 0f), b = inset + down + (tail && _tailSide == "bottom" ? _tail : 0f);
            return new Rect(r.x + l, r.y + t, r.width - l - rr, r.height - t - b);
        }

        private void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (r.width < 1f || r.height < 1f) return;
            var watch = Stopwatch.StartNew();
            float line = Mathf.Max(1f, resolvedStyle.borderTopWidth);
            var box = BodyRect();
            if (box.width < 1f || box.height < 1f) return;
            float radius = Mathf.Min(resolvedStyle.borderTopLeftRadius, Mathf.Min(box.width, box.height) * 0.5f);
            // - a tail needs a straight run under its base: a side shorter than the corners leave gets smaller corners
            if (_tailAt >= 0f)
            {
                float side = _tailSide == "left" || _tailSide == "right" ? box.height : box.width;
                radius = Mathf.Min(radius, Mathf.Max(0f, (side - 2f * _tail * TailHalfShare) * 0.5f));
            }
            var points = new List<Vector2>();
            int n = 0;
            LastTailTip = new Vector2(float.NaN, float.NaN);
            foreach (var pt in Outline(box, radius))
            {
                if (pt.normal == Vector2.zero) LastTailTip = pt.point;
                points.Add(pt.point + pt.normal * (_wobble * Noise(_seed, n)));
                n++;
            }
            var p = mgc.painter2D;
            p.lineJoin = LineJoin.Round;
            p.lineCap = LineCap.Round;
            if (_shadow.a > 0f)
            {
                var offset = new Vector2(line * ShadowRightLines, line * ShadowDownLines);
                Path(p, points, offset);
                p.fillColor = _shadow;
                p.Fill();
            }
            Path(p, points, Vector2.zero);
            if (_face.a > 0f)
            {
                p.fillColor = _face;
                p.Fill();
            }
            p.strokeColor = resolvedStyle.color;
            p.lineWidth = line;
            p.Stroke();
            LastPointCount = n;
            LastBuildMs = (float)watch.Elapsed.TotalMilliseconds;
        }

        private static void Path(Painter2D p, List<Vector2> points, Vector2 offset)
        {
            p.BeginPath();
            for (int i = 0; i < points.Count; i++)
                if (i == 0) p.MoveTo(points[i] + offset); else p.LineTo(points[i] + offset);
            p.ClosePath();
        }

        // The rounded box walked clockwise from the top-left corner's end, a point every StepPx with its outward normal; the tail on its
        // side (its tip with a zero normal: never moved)
        private IEnumerable<(Vector2 point, Vector2 normal)> Outline(Rect b, float radius)
        {
            Vector2 tl = new Vector2(b.xMin + radius, b.yMin + radius), tr = new Vector2(b.xMax - radius, b.yMin + radius);
            Vector2 br = new Vector2(b.xMax - radius, b.yMax - radius), bl = new Vector2(b.xMin + radius, b.yMax - radius);
            foreach (var e in Side("top", new Vector2(tl.x, b.yMin), new Vector2(tr.x, b.yMin), Vector2.down, b)) yield return e;
            foreach (var c in Corner(tr, radius, -90f)) yield return c;
            foreach (var e in Side("right", new Vector2(b.xMax, tr.y), new Vector2(b.xMax, br.y), Vector2.right, b)) yield return e;
            foreach (var c in Corner(br, radius, 0f)) yield return c;
            foreach (var e in Side("bottom", new Vector2(br.x, b.yMax), new Vector2(bl.x, b.yMax), Vector2.up, b)) yield return e;
            foreach (var c in Corner(bl, radius, 90f)) yield return c;
            foreach (var e in Side("left", new Vector2(b.xMin, bl.y), new Vector2(b.xMin, tl.y), Vector2.left, b)) yield return e;
            foreach (var c in Corner(tl, radius, 180f)) yield return c;
        }

        // One straight side from `from` to `to`; with the tail on it: along to its base, out to its tip, back in, then on
        private IEnumerable<(Vector2, Vector2)> Side(string side, Vector2 from, Vector2 to, Vector2 normal, Rect b)
        {
            if (_tailAt < 0f || _tailSide != side)
            {
                foreach (var e in Edge(from, to, normal)) yield return e;
                yield break;
            }
            bool across = side == "top" || side == "bottom";
            float half = _tail * TailHalfShare;
            float lo = Mathf.Min(across ? from.x : from.y, across ? to.x : to.y) + half, hi = Mathf.Max(across ? from.x : from.y, across ? to.x : to.y) - half;
            float at = Mathf.Clamp(across ? b.xMin + _tailAt * b.width : b.yMin + _tailAt * b.height, lo, Mathf.Max(lo, hi));
            var dir = (to - from).normalized;
            var mid = across ? new Vector2(at, from.y) : new Vector2(from.x, at);
            var baseIn = mid - dir * half;
            var baseOut = mid + dir * half;
            foreach (var e in Edge(from, baseIn, normal)) yield return e;
            yield return (baseIn, normal);
            yield return (mid + normal * _tail, Vector2.zero);
            foreach (var e in Edge(baseOut, to, normal)) yield return e;
        }

        private static IEnumerable<(Vector2, Vector2)> Edge(Vector2 from, Vector2 to, Vector2 normal)
        {
            int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(from, to) / StepPx));
            for (int i = 0; i < steps; i++) yield return (Vector2.Lerp(from, to, (float)i / steps), normal);
        }

        // A quarter circle from `startDeg` (screen degrees, y down) clockwise
        private static IEnumerable<(Vector2, Vector2)> Corner(Vector2 centre, float radius, float startDeg)
        {
            for (int i = 0; i < CornerSteps; i++)
            {
                float a = (startDeg + 90f * i / CornerSteps) * Mathf.Deg2Rad;
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                yield return (centre + dir * radius, dir);
            }
        }

        // A smooth seeded noise in -1..1 along the outline (two summed sines with seeded phases): the same seed draws the same line
        public static float Noise(int seed, int i)
        {
            float a = Hash(seed) * 6.2831f, b = Hash(seed * 7 + 3) * 6.2831f;
            return 0.6f * Mathf.Sin(i * 0.37f + a) + 0.4f * Mathf.Sin(i * 0.11f + b);
        }

        private static float Hash(int x)
        {
            unchecked
            {
                uint h = (uint)x * 2654435761u;
                h ^= h >> 13;
                h *= 1274126177u;
                return (h & 0xFFFF) / 65535f;
            }
        }
    }
}
