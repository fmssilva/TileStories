// Dresses a non-panel element in one of the theme's wear materials (balloon, frame: the paper card pinned with tape).
using System;
using System.Linq;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class TsMaterial
    {
        public static readonly string[] Kinds = { "balloon", "frame" };
        public const string Prefix = "ts-mat-";
        private const string FrameName = "mat-frame";
        public const string TapeClass = "ts-mat-tape";

        public static string ClassOf(string kind) => Prefix + kind;

        public static void Wear(VisualElement el, string kind)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            foreach (string k in Kinds) el.RemoveFromClassList(ClassOf(k));
            if (string.IsNullOrEmpty(kind)) { TsSurface.Glass(el, false); el.Q(className: TapeClass)?.RemoveFromHierarchy(); return; }
            if (Array.IndexOf(Kinds, kind) < 0) throw new ArgumentException("Unknown material: " + kind, nameof(kind));
            el.AddToClassList(ClassOf(kind));
            if (!el.Children().OfType<TsRoughFrame>().Any())
            {
                var frame = TsParts.Frame();
                frame.name = FrameName;
                el.Insert(0, frame);
                TsParts.Volume(el);
            }
            TsSurface.Glass(el, true);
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
