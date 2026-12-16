using System.Runtime.CompilerServices;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The kit's shared parts: modifier classes, Playful's frame child, the focus ring (shown for keyboard focus only, AT-117).
    // The kit's shared parts (Services/Runtime/Ui/Components): a modifier class swapped in place (one per option, the Lab's
    // ts-<cls>--<value>), Playful's frame child (TsRoughFrame: the hand generator's drawing past the part, or a 9-slice sprite the
    // family USS picks per mode) and the focus ring child (outside the part by --ts-focus-gap). Every value is a token in the family's USS.
    public static class TsParts
    {
        public const string FrameClass = "ts-frame";
        public const string RingClass = "ts-ring";
        public const string PressedClass = "ts--pressed";
        public const string FocusClass = "ts--focus", KeyFocusClass = "ts--key-focus";

        // The kit parts' contract names (U-CL K9a, KIT-C2-22): the custom properties a part's C# reads on the part itself -- a form switch
        // (--masked-motif, --type-caps, --stamp-tilt), the hand line's and the volume's settings, the fade's stops, or a theme token
        // re-pointed onto its part (.ts-chevron { --chevron-face: var(--ts-chevron-face) }: an element's custom style holds its own
        // properties, never its root's). Never a --ts-* name: a look value is the theme's. A prefix ending in '-' names a family;
        // ThemeTokenGuardTests reads this list (a sheet's literal is allowed only on a contract name)
        public static readonly string[] ContractNames =
        {
            "--hand", "--vol", "--wave-rest", "--icon-stroke", "--fade-", "--masked-motif", "--stamp-tilt", "--type-caps",
            "--chevron-", "--itembar-", "--timeline-", "--demo-arc-", "--panelbar-", "--navbar-hi-grow", "--loader-beat",
        };

        // Whether `property` ("--chevron-face") is a kit part's contract name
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

        // A pill's ends stay round at any height (U-CL K6, AT-169): UI Toolkit draws a corner radius above half the height as an
        // ellipse per axis (the S0 probe: the 40 pt button's 24 pt radius drew 48 px wide, 40 px high), so a radius over half of `el`'s
        // height is drawn at half of it; a radius under half (a box, a tag) is left as its sheet gives it. Re-fitted on every size change.
        public static void Pill(VisualElement el)
        {
            if (el == null || Pills.TryGetValue(el, out _)) return;
            var fit = new PillFit(el);
            Pills.Add(el, fit);
            el.RegisterCallback<GeometryChangedEvent>(_ => fit.Fit());
        }

        // The radius a pill of `height` draws, given its sheet's `radius`: never past half its height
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
                // - the sheet's radius, read while no fitted radius stands over it (a sheet change under a fitted pill shows at its next size)
                if (!_clamped) _sheet = _el.resolvedStyle.borderTopLeftRadius;
                float r = PillRadius(_sheet, h);
                bool clamp = r < _sheet;
                // - unchanged: no style write, so a size change never re-resolves the pill mid-transition (a focus ring, a glide)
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

        // A fresh visit starts on the pointer: no focus ring until a key moves the focus (StaticState)
        public static void ResetStaticState() => _keys = false;

        // Set `root`'s one modifier of `option` to `value` (block--value), removing the option's other values it had
        public static void Modifier(VisualElement root, string block, string[] values, string value)
        {
            foreach (string v in values) root.RemoveFromClassList(block + "--" + v);
            if (!string.IsNullOrEmpty(value)) root.AddToClassList(block + "--" + value);
        }

        // Set `root`'s one class of a named option (block--option-value, the Lab's compCls for an option: ts-seg--selected-fill)
        public static void Option(VisualElement root, string block, string option, string[] values, string value)
        {
            foreach (string v in values) root.EnableInClassList(block + "--" + option + "-" + v, v == value);
        }

        // The motion `el` moves under (U-CL K10, C2-13: the one read inside a part): its root's motion class (ThemeController's
        // ts-motion-reduced / -calm), else, outside a marked root, the app's (UiMotion.MotionNow)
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

        // Whether a loop under `el` stands still now: Calm or Reduce Motion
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

        // Playful's frame and the focus ring: two non-picking children behind the part's content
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
