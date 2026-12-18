// TsSurface: the App tab's one surface kind set (glass, solid, ink, raised, stage, plate, card), worn by panels and cards; Size is the radius;
// Wear adds Playful's hand frame and Premium's volume child; Strip is a flat ruled strip; Off paints nothing (a host of a part's own face).
// OverContentClass: a page over its own content, Playful's glass firm (AT-213); OverWorldClass: a host of the bars over the world (AT-216/217).
using System;
using System.Linq;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class TsSurface
    {
        public const string Block = "ts-surface";
        public static readonly string[] Kinds = { "glass", "solid", "ink", "raised", "stage", "plate", "card", "nested" };
        public static readonly string[] Sizes = { "s", "m", "l" };
        public const string HandClass = Block + "--hand", OpenTopClass = Block + "--open-top";
        public const string OverContentClass = "ts-over-content";
        public const string OverWorldClass = "ts-over-world";
        public const string StripClass = Block + "--strip", StripTopClass = Block + "--strip-top", RuleClass = Block + "__rule";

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

        public static void Strip(VisualElement el, bool lineTop)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            el.AddToClassList(Block);
            TsParts.Modifier(el, Block, Kinds, "card");
            el.AddToClassList(StripClass);
            el.EnableInClassList(StripTopClass, lineTop);
            if (el.hierarchy.Children().Any(c => c.ClassListContains(RuleClass))) return;
            var rule = new TsRoughFrame { name = "rule", pickingMode = PickingMode.Ignore };
            rule.AddToClassList(RuleClass);
            Behind(el, rule);
        }

        public static void Off(VisualElement el, bool off)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            el.EnableInClassList(Block + "--off", off);
        }
    }
}
