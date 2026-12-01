using System.Diagnostics;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Playful's hand-drawn frame drawn in code along the whole edge (the RoughFrame spike, Wobble knob).
    // Painter2D in generateVisualContent: the element's rounded box walked in short steps, each point pushed across the edge by a seeded
    // noise of the wobble's amplitude, with an optional bubble tail on the bottom edge in the same outline. Rebuilt on every resize
    // (GeometryChangedEvent), so a long frame never stretches a 9-slice. Stroke: the element's resolved text colour; width: its border
    // width. Spike: LastBuildMs is the path's build time (the Editor's frame cost); the device check is antialiasing and frame time.
    [UxmlElement]
    public partial class TsRoughFrame : VisualElement
    {
        public const string Block = "ts-rough-frame";
        // One step along the edge (panel px) and the corner's steps
        private const float StepPx = 6f;
        private const int CornerSteps = 6;
        // The tail's half width as a share of its depth (a speech bubble's)
        private const float TailHalfShare = 0.8f;

        private int _seed = 1;
        private float _wobble = 1.5f;
        private float _tailAt = -1f;
        private float _tail = 12f;

        // The path's last build time in milliseconds (the spike's measure)
        public float LastBuildMs { get; private set; }
        // The points of the last outline (the spike's test reads its count)
        public int LastPointCount { get; private set; }

        public TsRoughFrame()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<GeometryChangedEvent>(_ => MarkDirtyRepaint());
        }

        // The seed (Neat, Sketchy, Doodle are three seeds of one drawing)
        [UxmlAttribute] public int Seed { get => _seed; set { _seed = value; MarkDirtyRepaint(); } }
        // How far the line wanders across the edge (panel px; the --ts-wobble token's value); 0 = a clean line
        [UxmlAttribute] public float Wobble { get => _wobble; set { _wobble = Mathf.Max(0f, value); MarkDirtyRepaint(); } }
        // Where the bubble's tail sits on the bottom edge (0..1 of its width); below 0 = no tail
        [UxmlAttribute] public float TailAt { get => _tailAt; set { _tailAt = value; MarkDirtyRepaint(); } }
        // The tail's depth below the box (panel px; the --ts-bubble-tail token's value), kept inside the element
        [UxmlAttribute] public float Tail { get => _tail; set { _tail = Mathf.Max(0f, value); MarkDirtyRepaint(); } }

        private void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (r.width < 1f || r.height < 1f) return;
            var watch = Stopwatch.StartNew();
            float line = Mathf.Max(1f, resolvedStyle.borderTopWidth);
            float inset = line * 0.5f + _wobble;
            float below = _tailAt >= 0f ? _tail : 0f;
            var box = new Rect(r.x + inset, r.y + inset, r.width - 2 * inset, r.height - 2 * inset - below);
            float radius = Mathf.Min(resolvedStyle.borderTopLeftRadius, Mathf.Min(box.width, box.height) * 0.5f);
            var p = mgc.painter2D;
            p.strokeColor = resolvedStyle.color;
            p.lineWidth = line;
            p.lineJoin = LineJoin.Round;
            p.lineCap = LineCap.Round;
            p.BeginPath();
            int n = 0;
            foreach (var pt in Outline(box, radius))
            {
                var at = pt.point + pt.normal * (_wobble * Noise(_seed, n));
                if (n == 0) p.MoveTo(at); else p.LineTo(at);
                n++;
            }
            p.ClosePath();
            p.Stroke();
            LastPointCount = n;
            LastBuildMs = (float)watch.Elapsed.TotalMilliseconds;
        }

        // The rounded box walked clockwise from the top-left corner's end, a point every StepPx with its outward normal; the tail on the
        // bottom edge when set
        private System.Collections.Generic.IEnumerable<(Vector2 point, Vector2 normal)> Outline(Rect b, float radius)
        {
            Vector2 tl = new Vector2(b.xMin + radius, b.yMin + radius), tr = new Vector2(b.xMax - radius, b.yMin + radius);
            Vector2 br = new Vector2(b.xMax - radius, b.yMax - radius), bl = new Vector2(b.xMin + radius, b.yMax - radius);
            foreach (var e in Edge(new Vector2(tl.x, b.yMin), new Vector2(tr.x, b.yMin), Vector2.down)) yield return e;
            foreach (var c in Corner(tr, radius, -90f)) yield return c;
            foreach (var e in Edge(new Vector2(b.xMax, tr.y), new Vector2(b.xMax, br.y), Vector2.right)) yield return e;
            foreach (var c in Corner(br, radius, 0f)) yield return c;
            if (_tailAt >= 0f)
            {
                // - the tail: along the bottom edge to its base, down to its tip, back up, then on
                float depth = _tail, half = _tail * TailHalfShare;
                float x = Mathf.Clamp(b.xMin + _tailAt * b.width, bl.x + half, br.x - half);
                foreach (var e in Edge(new Vector2(br.x, b.yMax), new Vector2(x + half, b.yMax), Vector2.up)) yield return e;
                yield return (new Vector2(x, b.yMax + depth), Vector2.up);
                foreach (var e in Edge(new Vector2(x - half, b.yMax), new Vector2(bl.x, b.yMax), Vector2.up)) yield return e;
            }
            else
                foreach (var e in Edge(new Vector2(br.x, b.yMax), new Vector2(bl.x, b.yMax), Vector2.up)) yield return e;
            foreach (var c in Corner(bl, radius, 90f)) yield return c;
            foreach (var e in Edge(new Vector2(b.xMin, bl.y), new Vector2(b.xMin, tl.y), Vector2.left)) yield return e;
            foreach (var c in Corner(tl, radius, 180f)) yield return c;
        }

        private static System.Collections.Generic.IEnumerable<(Vector2, Vector2)> Edge(Vector2 from, Vector2 to, Vector2 normal)
        {
            int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(from, to) / StepPx));
            for (int i = 0; i < steps; i++) yield return (Vector2.Lerp(from, to, (float)i / steps), normal);
        }

        // A quarter circle from `startDeg` (screen degrees, y down) clockwise
        private static System.Collections.Generic.IEnumerable<(Vector2, Vector2)> Corner(Vector2 centre, float radius, float startDeg)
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
