using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The kit's shared parts: modifier classes, Playful's frame child, the focus ring.
    // The kit's shared parts (Services/Runtime/Ui/Components): a modifier class swapped in place (one per option, the Lab's
    // ts-<cls>--<value>), Playful's frame child (TsRoughFrame: the hand generator's drawing past the part, or a 9-slice sprite the
    // family USS picks per mode) and the focus ring child (outside the part by --ts-focus-gap). Every value is a token in the family's USS.
    public static class TsParts
    {
        public const string FrameClass = "ts-frame";
        public const string RingClass = "ts-ring";
        public const string PressedClass = "ts--pressed";
        public const string FocusClass = "ts--focus";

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
    }
}
