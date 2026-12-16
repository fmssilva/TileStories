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
        private static readonly ConditionalWeakTable<VisualElement, object> Watched = new(), Heard = new();
        private static bool _keys;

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

        // Whether a loop under `el` stands still now: Calm or Reduce Motion on a root above it (ThemeController's motion classes)
        public static bool LoopsStill(VisualElement el)
        {
            for (var e = el; e != null; e = e.parent)
                if (e.ClassListContains("ts-motion-reduced") || e.ClassListContains("ts-motion-calm")) return true;
            return false;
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
