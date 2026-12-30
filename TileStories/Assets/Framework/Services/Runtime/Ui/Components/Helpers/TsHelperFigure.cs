// The visitor figure (H4-D) and its green chevrons lying on the floor.
// The Playful figure on a floor ring, the H1 run the way to go. One shape in both looks (Playful outlined in ink, Premium a shine rim); its size held on screen (S, M, L of --ts-cmp-standing-size); the run lights 1-2-3 on H1's timing and run length; leading away, each chevron is drawn longer along the view's depth by the run's share of it (FloorRead over the drop: a road marking, so every way reads the same size) and starts past the head as seen from the eye (HeadClear, BodyClear) or, on a diagonal, beside the body (ring, half a chevron, a notch), and is built behind the figure (transparent order).
// Arrival: the figure turns gold, a gold check rises, all goes. Asked of Helpers.Show(Walk) with the feet, the way and the eye.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public sealed class TsHelperFigure : HelperBody
    {
        public const string SizeToken = "--ts-cmp-standing-size", SmallToken = "--ts-cmp-standing-size-s", LargeToken = "--ts-cmp-standing-size-l",
            AlphaToken = "--ts-cmp-standing-alpha", GreenToken = "--ts-positive", GoldToken = "--ts-wall-mark", InkToken = "--ts-line-ink",
            ShineToken = "--ts-shine", RiseToken = "--ts-cmp-standing-check-rise", StandingRimToken = "--ts-cmp-standing-rim";
        public const float Ring = 0.58f;
        public const float RingWidth = 0.08f;
        public const float RingHeight = 0.035f;
        public const float RunFrom = 0.92f;
        public const float RunStep = 0.46f;
        public const float ChevronLong = 0.42f;
        public const float ChevronWide = 0.7f;
        public const float Notch = 0.1f;
        public const float ChevronDepth = 0.05f;
        public const float CheckSize = 0.42f;
        public const float CheckFrom = 1.08f;
        public const float HeadClear = 1.1f;
        public const float BodyClear = 0.8f;
        public const float LeastDrop = 0.2f;
        public const float DropStep = 0.05f;
        public const float FloorRead = 0.75f;

        private readonly List<int> _run = new();
        private readonly List<Vector3[]> _outlines = new();
        private readonly List<Vector3> _checkRest = new();
        private int _figure, _ring, _check;
        private (Vector3, int, float, Color, Color, Color, float) _built = (default, -1, -1f, default, default, default, -1f);

        public float HeightPt { get; private set; }
        public Vector3 Way { get; private set; }
        public bool Arriving { get; private set; }
        public float CheckLift { get; private set; }
        public float[] Lit { get; private set; } = System.Array.Empty<float>();
        public int Run => _run.Count;
        public float Scale { get; private set; }

        internal TsHelperFigure(HelperTarget t) : base(string.IsNullOrEmpty(t.Name) ? "Visitor figure" : t.Name, t, false) { }

        public static float SizePt(string size) =>
            HelperArrowRule.SizePt(size, Number(SmallToken), Number(SizeToken), Number(LargeToken));

        public override void Move(HelperTarget t, double age)
        {
            var k = Helpers.Timing;
            bool arriving = t.Arrived.HasValue && t.Arrived.Value >= 0f && t.Arrived.Value < k.Pulse;
            if (t.PtPerM <= 0f || !arriving && t.Way.sqrMagnitude < 1e-8f)
            {
                Arriving = false;
                Hide();
                return;
            }
            Arriving = arriving;
            var up = t.Up.sqrMagnitude > 0f ? t.Up.normalized : Vector3.up;
            var ahead = HelperArrowRule.Floor(t.At - t.Eye, up, Vector3.forward);
            HeightPt = SizePt(t.Size);
            float h = HeightPt / t.PtPerM;
            var rotation = Quaternion.LookRotation(ahead, up);
            if (!arriving) Way = HelperArrowRule.Floor(t.Way, up, ahead);
            var local = HelperArrowRule.Stepped(Quaternion.Inverse(rotation) * Way, Vector3.up, Vector3.forward);
            int n = Helpers.RunLength;
            var green = Colour(GreenToken, default);
            var gold = Colour(GoldToken, green);
            var ink = Colour(InkToken, green);
            float drop = Mathf.Max(LeastDrop, Mathf.Round(Vector3.Dot((t.At - t.Eye).normalized, -up) / DropStep) * DropStep);
            var key = (local, n, drop, green, gold, ink, Outline);
            if (!key.Equals(_built)) Build(local, n, green, gold, key);
            Place(t.At, rotation, h);
            Scale = h;
            Wear(Colour(StandingRimToken, green), gold, Number(AlphaToken));
            Paint(age, arriving ? t.Arrived.Value : -1f, green, gold, k);
            Show(true);
        }

        private void Build(Vector3 way, int n, Color green, Color gold, (Vector3, int, float, Color, Color, Color, float) key)
        {
            _built = key;
            Changed = "way " + way + " run " + n;
            Shapes.Begin();
            Shapes.Outline = key.Item7;
            _run.Clear();
            _outlines.Clear();
            bool behind = way.z > 0f;
            float drop = key.Item3, stretch = behind ? 1f + (Mathf.Max(1f, FloorRead / drop) - 1f) * way.z : 1f;
            float side = Ring + ChevronWide / 2f + Notch, from = Mathf.Abs(way.x) > 1e-3f && Mathf.Abs(way.z) > 1e-3f ? Mathf.Max(RunFrom, side / Mathf.Abs(way.x)) : RunFrom;
            if (behind)
            {
                float head = (HeadClear * Mathf.Sqrt(1f - drop * drop) / drop + BodyClear) / (stretch * way.z);
                from = Mathf.Max(RunFrom, Mathf.Abs(way.x) > 1e-3f ? Mathf.Min(head, side / Mathf.Abs(way.x)) : head);
            }
            if (behind) BuildRun(way, n, from, stretch, green);
            float outline = Shapes.Outline;
            Shapes.Outline = 0f;
            _ring = Shapes.Group(green);
            Shapes.Ring(Vector3.zero, Vector3.up, Vector3.forward, Ring, RingWidth, RingHeight, green);
            _figure = Shapes.Group(green);
            Shapes.Figure(Vector3.zero, Vector3.up, Vector3.forward, 1f, green);
            Shapes.Outline = outline;
            if (!behind) BuildRun(way, n, from, stretch, green);
            _check = Shapes.Group(gold);
            Shapes.Check(Vector3.up * CheckFrom, Vector3.right, Vector3.up, Vector3.back, CheckSize, CheckSize * 0.22f, CheckSize * 0.16f, gold);
            Shapes.Apply();
            Shapes.Keep(_check, _checkRest);
            Lit = new float[n];
        }

        private void BuildRun(Vector3 way, int n, float from, float stretch, Color green)
        {
            Vector3 Long(Vector3 v) => new(v.x, v.y, v.z * stretch);
            Vector3 side = Long(Vector3.Cross(Vector3.up, way).normalized), u = Long(way);
            for (int i = 0; i < n; i++)
            {
                _run.Add(Shapes.Group(green));
                var at = Long(way * (from + RunStep * i)) + Vector3.up * ChevronDepth;
                Shapes.Chevron(at, u, side, Vector3.up, ChevronLong, ChevronWide, Notch, ChevronDepth, green);
                _outlines.Add(new[] { at + u * ChevronLong, at + side * (ChevronWide / 2f), at + u * Notch, at - side * (ChevronWide / 2f) });
            }
        }

        public IEnumerable<Vector3> RunOutline(int i)
        {
            foreach (var p in _outlines[i]) yield return Go.transform.TransformPoint(p);
        }

        public Vector2 RunSpan(int i, Vector3 axis)
        {
            var span = Shapes.Span(_run[i], (Quaternion.Inverse(Go.transform.rotation) * axis).normalized);
            return span * Scale;
        }

        public Vector3 RunAt(int i)
        {
            var c = Shapes.Centre(_run[i]);
            return Go.transform.TransformPoint(c);
        }

        public IEnumerable<Vector3> RunCorners(int i) => Corners(_run[i]);
        public IEnumerable<Vector3> FigureCorners => Corners(_figure);

        private IEnumerable<Vector3> Corners(int group)
        {
            Vector2 x = Shapes.Span(group, Vector3.right), y = Shapes.Span(group, Vector3.up), z = Shapes.Span(group, Vector3.forward);
            for (int i = 0; i < 8; i++)
                yield return Go.transform.TransformPoint(new Vector3((i & 1) == 0 ? x.x : x.y, (i & 2) == 0 ? y.x : y.y, (i & 4) == 0 ? z.x : z.y));
        }

        private void Paint(double age, float arrived, Color green, Color gold, HelperTiming k)
        {
            var pace = Pace;
            bool arriving = arrived >= 0f;
            var body = arriving ? gold : green;
            Shapes.Tint(_figure, body, 1f);
            Shapes.Tint(_ring, body, 1f);
            for (int i = 0; i < _run.Count; i++)
            {
                Lit[i] = arriving ? 0f : (float)HelperLookRule.Chevron(i, _run.Count, age, pace, k);
                Shapes.Tint(_run[i], green, Lit[i]);
            }
            float fade = 1f;
            CheckLift = 0f;
            if (arriving)
            {
                float t = Mathf.Clamp01(arrived / (float)k.Pulse);
                bool moves = pace != HelperPace.Still;
                float rise = Number(RiseToken);
                CheckLift = moves ? rise * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t * 2f)) : rise / 2f;
                fade = moves ? 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.7f) / 0.3f)) : 1f;
                Shapes.Move(_check, Vector3.up * CheckLift, _checkRest);
                Shapes.PushVertices();
                Shapes.Tint(_figure, body, fade);
                Shapes.Tint(_ring, body, fade);
            }
            Shapes.Tint(_check, gold, arriving ? fade : 0f);
            Shapes.PushColours();
        }
    }
}
