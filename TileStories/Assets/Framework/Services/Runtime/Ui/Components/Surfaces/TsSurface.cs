// TsSurface: the App tab's one surface kind set, worn by panels and cards.
using System;
using System.Linq;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The surface kind set: the face every panel and every card wears.
    // One vocabulary (U-CL K3b, KIT-24/25): glass, solid, ink (the inverse plate), raised (the well, AT-77/108), stage (the plate over the
    // wall, AT-123) and card (a compact card on a surface: a choice, a tile, a pop, a timeline lane). Size s | m | l = the face's radius
    // (m, l, xl; Playful's hand one step rounder). Open top: no top edge, square top corners (a panel hung from a bar). Wear gives the
    // element the hand frame Playful draws it with (Hand: off for a part that draws its own, the Bubble) and Premium's volume child; the
    // look is Surfaces.uss's alone. TsPanel is the container that wears it; TsMaterial dresses non-panels only (balloon, paper).
    public static class TsSurface
    {
        public const string Block = "ts-surface";
        public static readonly string[] Kinds = { "glass", "solid", "ink", "raised", "stage", "card" };
        public static readonly string[] Sizes = { "s", "m", "l" };
        public const string HandClass = Block + "--hand", OpenTopClass = Block + "--open-top";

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
