// The helpers' one owner (kit L4): clients ask Show, never build parts.
// Show(kind, target, owner) builds the kind's part (edge run, show frame, comet, beacon) on target.Host; the handle moves it per frame and runs the
// light run's time through HelperLookRule and the motion gate (UiMotion.Of, Cue; Calm = one run); Live = the helpers on a panel (the census).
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
        public float Chevron, Glow, Plate;
        public bool Steady, Small;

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
        }

        public HelperKind Kind { get; }
        public object Owner { get; }
        public VisualElement View { get; }
        public HelperPace Pace { get; private set; }
        public double? Pinned { get; set; }
        public int? RunLength { get; set; }
        public string EdgeLight { get; set; }
        public bool Disposed { get; private set; }

        public T Part<T>() where T : VisualElement => View as T;

        public void Move(HelperTarget t)
        {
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
            double now = Time.unscaledTimeAsDouble;
            if (double.IsNaN(_since)) _since = now;
            double age = Pinned ?? now - _since;
            Pace = HelperLookRule.PaceOf(UiMotion.Of(edge, MotionRule.Cue), UiMotion.LevelAt(edge).Calm);
            var k = Helpers.Timing;
            int n = edge.RunLength;
            bool playful = !edge.Glass;
            for (int i = 0; i < n; i++)
                edge.Light(i, (float)HelperLookRule.Chevron(i, n, age, Pace, k), (float)HelperLookRule.Scale(i, n, age, Pace, k, playful));
            bool moving = HelperLookRule.Moving(Pace, age, k);
            edge.LightStreak(moving ? (float)HelperLookRule.Envelope(n, age, Pace, k) : 0f);
            float glow = t.Steady ? t.Glow : t.Glow * (float)HelperLookRule.Glow(n, age, Pace, k);
            if (Kind == HelperKind.Turn) edge.ShowAngle(t.Side, t.Deg, t.Point, t.Chevron, glow, t.Plate);
            else edge.Show(t.Side, t.Point, t.Chevron, glow, t.Small, t.Plate);
        }

        public void Hide()
        {
            if (View is EdgeIndicatorView) Move(default);
            else if (View is TsShowFrame frame) frame.Clear();
            else if (View is TsComet comet) comet.Clear();
            else if (View is HelperBeacon beacon) beacon.At(null);
        }

        public void Dispose()
        {
            if (Disposed) return;
            Disposed = true;
            Helpers.Seen(this, false);
            View.RemoveFromHierarchy();
        }
    }

    public static class Helpers
    {
        private static readonly List<HelperHandle> Shown = new();

        public static int RunLength { get; private set; } = HelperLookRule.RunDefault;
        public static string EdgeLight { get; private set; } = HelperLookRule.Ellipse;
        public static IReadOnlyList<HelperHandle> Live => Shown;

        public static HelperTiming Timing => new(KitTheme.Double("--ts-duration-pulse"), KitTheme.Double("--ts-duration-helper-step"),
            KitTheme.Double("--ts-cmp-helper-rest"), KitTheme.Double("--ts-cmp-helper-still"), KitTheme.Double("--ts-cmp-helper-glow-low"),
            KitTheme.Double("--ts-cmp-helper-pop"));

        public static void Use(int runLength, string edgeLight)
        {
            RunLength = HelperLookRule.Run(runLength);
            EdgeLight = HelperLookRule.EdgeLight(edgeLight);
        }

        public static HelperHandle Show(HelperKind kind, HelperTarget target, object owner)
        {
            VisualElement view = kind switch
            {
                HelperKind.Turn => new EdgeIndicatorView { Icon = TsIcons.TurnPhone, Angle = true },
                HelperKind.Walk => new EdgeIndicatorView { Icon = TsIcons.You, Pair = true },
                HelperKind.Toward => new EdgeIndicatorView(),
                HelperKind.Target => new TsShowFrame { Look = TsShowFrame.TargetLook },
                HelperKind.Highlight => new TsShowFrame { Look = TsShowFrame.ShowLook },
                HelperKind.CarryArrow => new TsComet { Ribbon = true },
                HelperKind.Trail => new TsComet(),
                _ => new HelperBeacon(),
            };
            if (!string.IsNullOrEmpty(target.Name)) view.name = target.Name;
            view.pickingMode = PickingMode.Ignore;
            var handle = new HelperHandle(kind, view, owner);
            target.Host?.Add(view);
            if (view is EdgeIndicatorView edge)
            {
                edge.RunLength = RunLength;
                edge.EdgeLight = EdgeLight;
            }
            return handle;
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
