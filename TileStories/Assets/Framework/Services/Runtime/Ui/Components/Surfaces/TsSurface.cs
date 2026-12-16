// TsSurface: the App tab's one surface kind set, worn by panels and cards (glass, solid, ink, raised, stage, card).
// Size is the face's radius; Wear adds Playful's hand frame and Premium's volume child; TsPanel is the container that wears it.
// OverContentClass marks a page over its own content (card, gallery, nav bar): Playful's glass faces turn firm there (AT-213).
using System;
using System.Linq;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class TsSurface
    {
        public const string Block = "ts-surface";
        public static readonly string[] Kinds = { "glass", "solid", "ink", "raised", "stage", "card" };
        public static readonly string[] Sizes = { "s", "m", "l" };
        public const string HandClass = Block + "--hand", OpenTopClass = Block + "--open-top";
        public const string OverContentClass = "ts-over-content";

        public static void Wear(VisualElement el, string kind, string size = "m", bool hand = true)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            if (Array.IndexOf(Kinds, kind) < 0) throw new ArgumentException("Unknown surface: " + kind, nameof(kind));
            el.AddToClassList(Block);
            TsParts.Modifier(el, Block, Kinds, kind);
            TsParts.Option(el, Block, "size", Sizes, Array.IndexOf(Sizes, size) >= 0 ? size : "m");
            el.EnableInClassList(HandClass, hand);
            if (hand && !el.hierarchy.Children().OfType<TsRoughFrame>().Any()) Behind(el, TsParts.Frame());
            if (!el.hierarchy.Children().OfType<TsVolume>().Any()) Behind(el, new TsVolume { name = "volume" });
        }

        private static void Behind(VisualElement el, VisualElement part)
        {
            part.AddToClassList(TsRoughFrame.SeedSkip);
            el.hierarchy.Insert(0, part);
        }

        public static string KindOf(VisualElement el)
        {
            foreach (string k in Kinds) if (el.ClassListContains(Block + "--" + k)) return k;
            return "";
        }

        public static void OpenTop(VisualElement el, bool on) => el.EnableInClassList(OpenTopClass, on);
    }
}
