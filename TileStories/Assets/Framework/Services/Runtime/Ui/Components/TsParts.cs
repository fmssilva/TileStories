// The kit's shared parts: modifier classes, Playful's frame child, the focus ring (shown for keyboard focus only, AT-117).
using System.Runtime.CompilerServices;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class TsParts
    {
        public const string FrameClass = "ts-frame";
        public const string RingClass = "ts-ring";
        public const string PressedClass = "ts--pressed";
        public const string FocusClass = "ts--focus", KeyFocusClass = "ts--key-focus";

        public static readonly string[] ContractNames =
        {
            "--hand", "--vol", "--wave-rest", "--icon-stroke", "--fade-", "--masked-motif", "--stamp-tilt", "--type-caps",
            "--chevron-", "--itembar-", "--timeline-", "--demo-arc-", "--panelbar-", "--navbar-hi-grow", "--loader-beat",
        };

        public static bool IsContract(string property)
        {
            if (string.IsNullOrEmpty(property)) return false;
            foreach (string name in ContractNames)
                if (name.EndsWith("-") ? property.StartsWith(name, System.StringComparison.Ordinal)
                    : property == name || property.StartsWith(name + "-", System.StringComparison.Ordinal)) return true;
            return false;
        }
        private static readonly ConditionalWeakTable<VisualElement, object> Watched = new(), Heard = new();
        private static readonly ConditionalWeakTable<VisualElement, PillFit> Pills = new();
        private static bool _keys;

        public static void Pill(VisualElement el)
        {
            if (el == null || Pills.TryGetValue(el, out _)) return;
            var fit = new PillFit(el);
            Pills.Add(el, fit);
            el.RegisterCallback<GeometryChangedEvent>(_ => fit.Fit());
        }

        public static float PillRadius(float radius, float height) => height > 0f && radius > height / 2f ? height / 2f : radius;

        private sealed class PillFit
        {
            private readonly VisualElement _el;
            private float _sheet;
            private bool _clamped;
            private float _fitted;
            public PillFit(VisualElement el) => _el = el;

            public void Fit()
            {
                float h = _el.layout.height;
                if (float.IsNaN(h) || h <= 0f) return;
                if (!_clamped) _sheet = _el.resolvedStyle.borderTopLeftRadius;
                float r = PillRadius(_sheet, h);
                bool clamp = r < _sheet;
                if (clamp ? _clamped && r == _fitted : !_clamped) return;
                var radius = clamp ? new StyleLength(r) : new StyleLength(StyleKeyword.Null);
                _el.style.borderTopLeftRadius = radius;
                _el.style.borderTopRightRadius = radius;
                _el.style.borderBottomLeftRadius = radius;
                _el.style.borderBottomRightRadius = radius;
                _clamped = clamp;
                _fitted = r;
            }
        }

        public static void ResetStaticState() => _keys = false;

        public static void Modifier(VisualElement root, string block, string[] values, string value)
        {
            foreach (string v in values) root.RemoveFromClassList(block + "--" + v);
            if (!string.IsNullOrEmpty(value)) root.AddToClassList(block + "--" + value);
        }

        public static void Option(VisualElement root, string block, string option, string[] values, string value)
        {
            foreach (string v in values) root.EnableInClassList(block + "--" + option + "-" + v, v == value);
        }

        public static MotionResolved MotionOf(VisualElement el)
        {
            for (var e = el; e != null; e = e.parent)
            {
                if (e.ClassListContains("ts-motion-reduced")) return new MotionResolved(true, false, MotionReason.Wall);
                if (e.ClassListContains("ts-motion-calm")) return new MotionResolved(false, true, MotionReason.Wall);
                if (e.ClassListContains(ThemeController.AppClass)) return new MotionResolved(false, false, MotionReason.None);
            }
            return UiMotion.MotionNow();
        }

        public static bool LoopsStill(VisualElement el)
        {
            var m = MotionOf(el);
            return m.Reduce || m.Calm;
        }

        public static TsRoughFrame Frame()
        {
            var frame = new TsRoughFrame { name = "frame" };
            frame.AddToClassList(FrameClass);
            return frame;
        }

        public static TsVolume Volume(VisualElement root)
        {
            var volume = new TsVolume { name = "volume" };
            root.Insert(0, volume);
            return volume;
        }

        public static void AddFrameAndRing(VisualElement root)
        {
            root.Insert(0, Frame());
            root.Insert(0, new TsRing { name = "ring" });
        }

        public static void WatchKeyFocus(VisualElement root)
        {
            if (root == null || Watched.TryGetValue(root, out _)) return;
            Watched.Add(root, new object());
            root.RegisterCallback<FocusInEvent>(e => (e.target as VisualElement)?.EnableInClassList(KeyFocusClass, _keys), TrickleDown.TrickleDown);
            root.RegisterCallback<FocusOutEvent>(e => (e.target as VisualElement)?.RemoveFromClassList(KeyFocusClass), TrickleDown.TrickleDown);
            if (root.panel != null) Hear(root.panel.visualTree);
            root.RegisterCallback<AttachToPanelEvent>(e => Hear(e.destinationPanel.visualTree));
        }

        private static void Hear(VisualElement top)
        {
            if (top == null || Heard.TryGetValue(top, out _)) return;
            Heard.Add(top, new object());
            foreach (var phase in new[] { TrickleDown.TrickleDown, TrickleDown.NoTrickleDown })
            {
                top.RegisterCallback<PointerDownEvent>(_ => _keys = false, phase);
                top.RegisterCallback<KeyDownEvent>(_ => _keys = true, phase);
                top.RegisterCallback<NavigationMoveEvent>(_ => _keys = true, phase);
            }
        }
    }
}
