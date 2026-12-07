using System;
using System.Linq;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Dresses any element in one of the theme's surface materials (glass, balloon, solid lip, solid lip small, frame).
    // A material the theme names (App > Materials, the Lab's .ts-mat-*): Wear swaps the element's one material class and gives it the
    // hand frame child Playful draws it with (Materials.uss: Premium on the tokens, Playful the hand generator). Null takes it off.
    public static class TsMaterial
    {
        public static readonly string[] Kinds = { "glass", "balloon", "solid-lip", "solid-lip-s", "frame" };
        public const string Prefix = "ts-mat-";
        private const string FrameName = "mat-frame";

        public static string ClassOf(string kind) => Prefix + kind.Replace("-lip", "--lip");

        public static void Wear(VisualElement el, string kind)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            foreach (string k in Kinds) el.RemoveFromClassList(ClassOf(k));
            if (string.IsNullOrEmpty(kind)) return;
            if (Array.IndexOf(Kinds, kind) < 0) throw new ArgumentException("Unknown material: " + kind, nameof(kind));
            el.AddToClassList(ClassOf(kind));
            if (!el.Children().OfType<TsRoughFrame>().Any())
            {
                var frame = TsParts.Frame();
                frame.name = FrameName;
                el.Insert(0, frame);
                TsParts.Volume(el);
            }
        }

        public static string Worn(VisualElement el)
        {
            foreach (string k in Kinds) if (el.ClassListContains(ClassOf(k))) return k;
            return "";
        }
    }
}
