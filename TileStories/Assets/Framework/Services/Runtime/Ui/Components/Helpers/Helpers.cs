// The helpers' one owner (kit L4): clients ask Show or Celebrate.
// Show(kind, target, owner) builds the kind's part on target.Host (edge run, show frame or its Form: bar, ring on target.Follow; comet, beacon) or in the world under target.World, seated by target.Seat
// (pointer arrow, visitor figure, move arrows; a Highlight with World = the frame's line mesh on the wall), moved per frame on the motion gate; a Highlight with Zoom carries the guide's zoom (Zoom); Celebrate plays app/helpers.json's form; Live = the census.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public struct HelperTarget
    {
        public VisualElement Host;
        public string Name;
        public EdgeSide Side;
        public float Deg;
        public Vector2 Point;
        public Rect? Anchor, Area;
        public IReadOnlyList<Rect> Avoid;
        public Func<Vector3, Vector2> ToPt;
        public float Chevron, Glow, Plate;
        public bool Steady, Small;
        public Transform World;
        public int? Layer;
        public Action<Renderer, bool> Seat;
        public Vector3 At, Way, Eye, Right, Up, Out;
        public Vector2 Half;
        public float PtPerM, Lift, Alpha;
        public float? Arrived;
        public bool Depth;
        public string Size;
        public IReadOnlyList<Vector3> Corners;
        public Action<float> Settle;
        public int Stars;
        public Action Next;
        public string NextWords, Form;
        public VisualElement Follow, Zoom;
        public Func<(float Top, float Bottom, float Band)> Clip;

        public static HelperTarget On(VisualElement host, string name = null) => new() { Host = host, Name = name, Plate = -1f };
    }

    public sealed class HelperHandle : IDisposable
    {
        private double _since = double.NaN;

        internal HelperHandle(HelperKind kind, VisualElement view, object owner)
        {
            Kind = kind;
            View = view;
            Owner = owner;
            view.RegisterCallback<AttachToPanelEvent>(_ => Helpers.Seen(this, true));
            view.RegisterCallback<DetachFromPanelEvent>(_ => Helpers.Seen(this, false));
            if (view.panel != null) Helpers.Seen(this, true);
        }

        internal HelperHandle(HelperKind kind, HelperBody body, object owner)
        {
            Kind = kind;
            Body = body;
            Owner = owner;
            Helpers.Seen(this, true);
        }

        public HelperKind Kind { get; }
        public object Owner { get; }
        public HelperZoom Zoom { get; internal set; }
        public VisualElement View { get; }
        public HelperBody Body { get; }
        public CelebrateEffect.Layer Celebration => View as CelebrateEffect.Layer;
        public bool InWorld => Body != null;
        public HelperPace Pace { get; private set; }
        private double? _pinned;

        public double? Pinned
        {
            get => _pinned;
            set
            {
                _pinned = value;
                if (value.HasValue) Celebration?.Pin((float)value.Value);
                if (View is TsShowFrame frame) frame.Pinned = value;
            }
        }
        public int? RunLength { get; set; }
        public string EdgeLight { get; set; }
        public bool Disposed { get; private set; }

        public T Part<T>() where T : VisualElement => View as T;

        public T Body3D<T>() where T : HelperBody => Body as T;

        private double Age()
        {
            double now = Time.unscaledTimeAsDouble;
            if (double.IsNaN(_since)) _since = now;
            return Pinned ?? now - _since;
        }

        public void Move(HelperTarget t)
        {
            if (Body != null)
            {
                if (Disposed) return;
                if (t.Host != null) Body.Look = t.Host;
                Body.Move(t, Age());
                if (!Body.Drawn) _since = double.NaN;
                return;
            }
            if (View is not EdgeIndicatorView edge) return;
            edge.Area = t.Area;
            edge.Avoid = t.Avoid;
            if (t.Anchor.HasValue || Kind != HelperKind.Toward) edge.Anchor = t.Anchor;
            edge.RunLength = RunLength ?? Helpers.RunLength;
            edge.EdgeLight = EdgeLight ?? Helpers.EdgeLight;
            if (t.Side == EdgeSide.None || t.Chevron <= 0f && t.Glow <= 0f && t.Plate <= 0f)
            {
                _since = double.NaN;
                edge.Show(EdgeSide.None, Vector2.zero, 0, 0, false);
                return;
            }
            double age = Age();
            Pace = HelperLookRule.PaceOf(UiMotion.Of(edge, MotionRule.Cue), UiMotion.LevelAt(edge).Calm);
            var k = Helpers.Timing;
            int n = edge.RunLength;
            bool playful = !edge.Glass;
            bool toward = Kind == HelperKind.Toward;
            for (int i = 0; i < n; i++)
            {
                double lit = HelperLookRule.Chevron(i, n, age, Pace, k);
                if (toward) lit = System.Math.Max(lit, Helpers.TowardLow);
                edge.Light(i, (float)lit, (float)HelperLookRule.Scale(i, n, age, Pace, k, playful));
            }
            bool moving = HelperLookRule.Moving(Pace, age, k);
            edge.LightStreak(moving ? (float)HelperLookRule.Envelope(n, age, Pace, k) : 0f);
            float glow = t.Steady || toward ? t.Glow : t.Glow * (float)HelperLookRule.Glow(n, age, Pace, k);
            if (Kind == HelperKind.Turn) edge.ShowAngle(t.Side, t.Deg, t.Point, t.Chevron, glow, t.Plate);
            else edge.Show(t.Side, t.Point, t.Chevron, glow, t.Small, t.Plate);
        }

        public void Hide()
        {
            if (Body != null) { Body.Hide(); _since = double.NaN; }
            else if (View is EdgeIndicatorView) Move(default);
            else if (View is TsShowFrame frame) frame.Clear();
            else if (View is TsComet comet) comet.Clear();
            else if (View is HelperBeacon beacon) beacon.At(null);
            else if (View is CelebrateEffect.Layer layer) layer.Leave();
        }

        public void Dispose()
        {
            if (Disposed) return;
            Disposed = true;
            Helpers.Seen(this, false);
            Zoom?.Dispose();
            Celebration?.Leave();
            View?.RemoveFromHierarchy();
            Body?.Dispose();
        }
    }

    public static class Helpers
    {
        private static readonly List<HelperHandle> Shown = new();

        public static int RunLength { get; private set; } = HelperLookRule.RunDefault;
        public static string EdgeLight { get; private set; } = HelperLookRule.Ellipse;
        public static string FigureSize { get; private set; } = HelperArrowRule.Medium;
        public static string SnapForm { get; private set; } = CelebrateRule.Rim;
        public static string GoalForm { get; private set; } = CelebrateRule.Stars;
        public static IReadOnlyList<HelperHandle> Live => Shown;
        public const string Corners = "corners", Bar = "bar", Ring = "ring";

        public static double TowardLow => KitTheme.Double("--ts-cmp-helper-toward-low");

        public static HelperTiming Timing => new(KitTheme.Double("--ts-duration-pulse"), KitTheme.Double("--ts-duration-helper-step"),
            KitTheme.Double("--ts-cmp-helper-rest"), KitTheme.Double("--ts-cmp-helper-still"), KitTheme.Double("--ts-cmp-helper-glow-low"),
            KitTheme.Double("--ts-cmp-helper-pop"));

        public static void Use(int runLength, string edgeLight, string figureSize = HelperArrowRule.Medium, string snap = CelebrateRule.Rim, string goal = CelebrateRule.Stars)
        {
            RunLength = HelperLookRule.Run(runLength);
            EdgeLight = HelperLookRule.EdgeLight(edgeLight);
            FigureSize = HelperArrowRule.Size(figureSize);
            SnapForm = CelebrateRule.SnapForm(snap);
            GoalForm = CelebrateRule.GoalForm(goal);
        }

        public static bool Back()
        {
            for (int i = Shown.Count - 1; i >= 0; i--)
                if (Shown[i].Celebration is { Snap: false, Closed: false } goal)
                {
                    goal.Close();
                    return true;
                }
            return false;
        }

        public static HelperHandle Celebrate(CelebrateKind kind, HelperTarget target, object owner)
        {
            if (target.Host == null) throw new ArgumentException("a celebration needs its host", nameof(target));
            string form = CelebrateRule.FormOf(kind, target.Form ?? SnapForm, target.Form ?? GoalForm);
            if (kind == CelebrateKind.Snap) UiEffects.Feedback(target.Host, UiCueRule.Snapped);
            else if (kind == CelebrateKind.Resnap) UiCueService.Haptic(UiCueRule.Snapped, HapticKind.Light);
            else UiEffects.Feedback(target.Host, UiCueRule.Reward);
            if (CelebrateRule.Seconds(kind, form) <= 0f) return null;
            bool still = UiMotion.Of(target.Host, MotionRule.Feedback) != MotionForm.Play;
            var layer = CelebrateEffect.Play(kind, form, target, still);
            return new HelperHandle(HelperKind.Celebrate, layer, owner);
        }

        public static HelperHandle Show(HelperKind kind, HelperTarget target, object owner)
        {
            if (kind == HelperKind.Celebrate) throw new ArgumentException("a celebration is asked of Helpers.Celebrate", nameof(kind));
            if (InTheWorld(kind) || OnTheWall(kind, target))
            {
                HelperBody body = kind switch
                {
                    HelperKind.Pointer => new TsHelperArrow(target),
                    HelperKind.Walk => new TsHelperFigure(target),
                    HelperKind.Highlight => new WallHighlightView(target),
                    _ => new TsMoveArrows(target),
                };
                return new HelperHandle(kind, body, owner);
            }
            VisualElement view = kind switch
            {
                HelperKind.Turn => new EdgeIndicatorView { Icon = TsIcons.TurnPhone, Angle = true },
                HelperKind.Toward => new EdgeIndicatorView(),
                HelperKind.Target => new TsShowFrame { Look = TsShowFrame.TargetLook },
                HelperKind.Highlight when target.Form == Bar => new HelperBar(target.Follow, target.Clip),
                HelperKind.Highlight when target.Form == Ring => HelperRing.Make(target.Follow, target.Area),
                HelperKind.Highlight => new TsShowFrame { Look = TsShowFrame.ShowLook },
                HelperKind.CarryArrow => new TsComet { Ribbon = true },
                HelperKind.Trail => new TsComet(),
                _ => new HelperBeacon(),
            };
            if (!string.IsNullOrEmpty(target.Name)) view.name = target.Name;
            view.pickingMode = PickingMode.Ignore;
            var handle = new HelperHandle(kind, view, owner);
            target.Host?.Add(view);
            if (kind == HelperKind.Highlight && target.Zoom != null && target.Host != null) handle.Zoom = new HelperZoom(target.Host, target.Zoom, view);
            if (view is EdgeIndicatorView edge)
            {
                edge.RunLength = RunLength;
                edge.EdgeLight = EdgeLight;
            }
            return handle;
        }

        public static bool InTheWorld(HelperKind kind) => kind is HelperKind.Pointer or HelperKind.Walk or HelperKind.Move;

        public static bool OnTheWall(HelperKind kind, HelperTarget target) => kind == HelperKind.Highlight && target.World != null;

        public static HelperHandle Owning(Renderer r)
        {
            if (r == null) return null;
            foreach (var h in Shown)
                if (h.Body != null && (h.Body.Seen == r || h.Body is TsHelperArrow a && a.Shadow == r)) return h;
            return null;
        }

        public static IEnumerable<HelperHandle> Of(object owner)
        {
            foreach (var h in Shown)
                if (ReferenceEquals(h.Owner, owner)) yield return h;
        }

        internal static void Seen(HelperHandle handle, bool on)
        {
            Shown.Remove(handle);
            if (on && !handle.Disposed) Shown.Add(handle);
        }

        public static void ResetStaticState()
        {
            Shown.Clear();
            Use(HelperLookRule.RunDefault, HelperLookRule.Ellipse);
        }
    }
}
