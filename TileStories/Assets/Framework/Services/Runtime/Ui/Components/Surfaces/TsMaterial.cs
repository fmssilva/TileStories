using System;
using System.Linq;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Dresses a non-panel element in one of the theme's wear materials (balloon, frame: the paper card pinned with tape).
    // A material the theme names (App > Materials, the Lab's .ts-mat-*; U-CL K3b): Wear swaps the element's one material class and gives
    // it the hand frame child Playful draws it with (Materials.uss: Premium on the tokens, Playful the hand generator). Null takes it
    // off. A panel's or a card's face is a surface kind (TsSurface), never a material.
    public static class TsMaterial
    {
        public static readonly string[] Kinds = { "balloon", "frame" };
        public const string Prefix = "ts-mat-";
        private const string FrameName = "mat-frame";
        // The frame's strip of tape on its corner (Balloon's fun touch: shown only under the theme's ts-touch-tape; the Lab's
        // .ts-touch-tape .cw-tab::before). A content drawn into the frame after it calls BringToFront on it to keep it on top.
        public const string TapeClass = "ts-mat-tape";

        public static string ClassOf(string kind) => Prefix + kind;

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
            if (kind == "frame" && el.Q(className: TapeClass) == null)
            {
                var tape = new VisualElement { pickingMode = PickingMode.Ignore };
                tape.AddToClassList(TapeClass);
                el.Add(tape);
            }
        }

        public static string Worn(VisualElement el)
        {
            foreach (string k in Kinds) if (el.ClassListContains(ClassOf(k))) return k;
            return "";
        }
    }
}
