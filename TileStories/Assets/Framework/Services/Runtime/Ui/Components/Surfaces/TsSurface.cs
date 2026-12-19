// TsSurface: the App tab's surfaces. Level 1 (AT-263/265): Wear(depth, tone, step), the step taken from the surface it sits in; its face,
// relief, shadow and glass from SurfaceRule. Level 2 (AT-274/275): the lines and light LineRule picks for it (a mark adds the chosen ring
// or the CTA, Bare keeps only those, Off none), drawn by its volume, its glint and, in Playful, its hand line. The old kinds (glass ... stack) stay for the clients until U6, reading the level-1 tokens.
using System;
using System.Linq;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class TsSurface
    {
        public const string Block = "ts-surface";
        public static readonly string[] Kinds = { "glass", "solid", "ink", "well", "stage", "card", "nested", "bar", "sheet", "stack" };
        public static readonly string[] Sizes = { "s", "m", "l" };
        public const string HandClass = Block + "--hand", OpenTopClass = Block + "--open-top", RimClass = Block + "--rim";
        public const string OverContentClass = "ts-over-content";
        public const string OverWorldClass = "ts-over-world";
        public const string StripClass = Block + "--strip", StripTopClass = Block + "--strip-top", RuleClass = Block + "__rule";

        public const string Level = "ts-surf";
        public static readonly string[] LevelSizes = { "s", "m", "l", "round" };
        private static readonly string[] DepthNames = { "raised", "flat", "sunk" };
        private static readonly string[] ToneNames = { "normal", "cta", "inverse", "chosen" };
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<VisualElement, SurfacePick> Picks = new();
        private static readonly string[] StepNames = { "auto", "n1", "n2", "n3", "light" };

        public static void Wear(VisualElement el, SurfaceDepth depth, SurfaceTone tone = SurfaceTone.Normal, SurfaceStep step = SurfaceStep.Auto, string size = "m",
            LineMark mark = LineMark.None)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            el.AddToClassList(Level);
            TsParts.Modifier(el, Level, DepthNames, DepthNames[(int)depth]);
            TsParts.Modifier(el, Level, ToneNames, tone == SurfaceTone.Normal ? "" : ToneNames[(int)tone]);
            TsParts.Option(el, Level, "size", LevelSizes, Array.IndexOf(LevelSizes, size) >= 0 ? size : "m");
            Picks.AddOrUpdate(el, new SurfacePick(depth, tone, step, size == "round", mark));
            if (!el.hierarchy.Children().OfType<TsVolume>().Any()) Behind(el, new TsVolume { name = "volume" });
            var hand = el.hierarchy.Children().OfType<TsRoughFrame>().FirstOrDefault();
            if ((mark & LineMark.Off) == 0 && hand == null) el.hierarchy.Insert(1, TsParts.Frame());
            else if ((mark & LineMark.Off) != 0) hand?.RemoveFromHierarchy();
            var lights = el.hierarchy.Children().OfType<TsLiveGround>().FirstOrDefault();
            if (tone == SurfaceTone.Cta && lights == null) el.hierarchy.Insert(1, new TsLiveGround { name = "lights" });
            else if (tone != SurfaceTone.Cta) lights?.RemoveFromHierarchy();
            el.UnregisterCallback<AttachToPanelEvent>(Settle);
            el.RegisterCallback<AttachToPanelEvent>(Settle);
            if (el.panel != null) Settle(el);
        }

        public const string TopClass = Level + "-top";

        public static void Top(VisualElement el)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            el.AddToClassList(TopClass);
            el.pickingMode = PickingMode.Ignore;
            var volume = el.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
            if (volume == null) Behind(el, volume = new TsVolume { name = "volume" });
            volume.TopBand = true;
        }

        public static SurfaceStep StepOf(VisualElement el) => el != null && Picks.TryGetValue(el, out var p) ? p.Settled : SurfaceStep.Auto;

        public static SurfaceLook? LookOf(VisualElement el) => el != null && Picks.TryGetValue(el, out var p) && p.Settled != SurfaceStep.Auto ? SurfaceRule.Of(p.Depth, p.Tone, p.Settled) : null;

        private static void Settle(AttachToPanelEvent e) => Settle((VisualElement)e.currentTarget);

        private static void Settle(VisualElement el)
        {
            if (!Picks.TryGetValue(el, out var pick)) return;
            pick.Settled = pick.Step != SurfaceStep.Auto ? pick.Step : StepIn(el);
            TsParts.Modifier(el, Level, StepNames, StepNames[(int)pick.Settled]);
            var look = SurfaceRule.Of(pick.Depth, pick.Tone, pick.Settled);
            var lines = (pick.Mark & LineMark.Off) != 0 ? (LineSource?)null : new LineSource(pick.Depth, pick.Tone, pick.Settled, pick.Round, pick.Mark);
            foreach (var v in el.hierarchy.Children().OfType<TsVolume>()) { v.Surface = look; v.Lines = lines; }
            foreach (var child in el.Query<VisualElement>(className: Level).ToList())
                if (child != el && Picks.TryGetValue(child, out var c) && c.Step == SurfaceStep.Auto) Settle(child);
        }

        private static SurfaceStep StepIn(VisualElement el)
        {
            for (var e = el.parent; e != null; e = e.parent)
                if (Picks.TryGetValue(e, out var p) && p.Settled != SurfaceStep.Auto) return SurfaceRule.StepOn(p.Depth, p.Settled);
            return SurfaceRule.StepOn(null, SurfaceStep.Auto);
        }

        private sealed class SurfacePick
        {
            public readonly SurfaceDepth Depth;
            public readonly SurfaceTone Tone;
            public readonly SurfaceStep Step;
            public readonly bool Round;
            public readonly LineMark Mark;
            public SurfaceStep Settled = SurfaceStep.Auto;

            public SurfacePick(SurfaceDepth depth, SurfaceTone tone, SurfaceStep step, bool round, LineMark mark)
            {
                Depth = depth; Tone = tone; Step = step; Round = round; Mark = mark;
            }
        }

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

        public static void Rim(VisualElement el, bool on) => el.EnableInClassList(RimClass, on);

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
