// TsSurface: the App tab's surfaces. Level 1 (AT-263/265): Wear(depth, tone, step), the step taken from the surface it sits in; its face,
// relief, shadow and glass from SurfaceRule. Level 2 (AT-274/275): the lines and light LineRule picks for it (a mark adds the chosen ring
// or the CTA, Bare keeps only those, Off none), drawn by its volume, its glint and, in Playful, its hand line. Level 3 (KIT-U3): an element's pick.
// Every kind wears the one glass (SurfaceRule.OneGlass) drawn by its volume, seen at its token; no kind has a USS face (U-KIT-ONE-LOOK).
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
        // a bar or panel over content: its glass takes the one chrome step (SurfaceRule.ChromeAlpha); the kit's bars carry it, never a page
        public const string ChromeClass = "ts-chrome";
        public const string StripClass = Block + "--strip", StripTopClass = Block + "--strip-top", RuleClass = Block + "__rule";

        public const string Level = "ts-surf";
        public static readonly string[] LevelSizes = { "s", "m", "l", "round" };
        private static readonly string[] DepthNames = { "raised", "flat", "sunk" };
        private static readonly string[] ToneNames = { "normal", "cta", "inverse", "chosen", "wash" };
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

        public const string ElementClass = "ts-inked", HuePrefix = Level + "--hue-", InkPrefix = "ts-ink--";
        public const string AccentInk = "accent", GoldInk = "gold", OkHue = "ok", InfoHue = "info", WarnHue = "warn", PathHue = "path", PositiveHue = "positive";
        public static readonly string[] Hues = { "about", "stories", "media", "play", "visit", "guides", "community", "animate", OkHue, InfoHue, WarnHue, PathHue, PositiveHue };
        public static void RoleFace(VisualElement face, UnityEngine.Color? colour) => face.style.backgroundColor = colour.HasValue ? new StyleColor(colour.Value) : new StyleColor(StyleKeyword.Null);

        public static string HueFace(string hue) => hue is OkHue or InfoHue or WarnHue ? "--ts-system-" + hue : hue == PathHue ? "--ts-wall-mark" : hue == PositiveHue ? "--ts-positive" : "--ts-family-" + hue;
        public const string SavedInk = "saved";
        public static readonly string[] Inks = { AccentInk, GoldInk, SavedInk, "about", "stories", "media", "play", "visit", "guides", "community", "animate" };

        public static void Wear(VisualElement el, ElementPick pick, string size = "round", string hue = null)
        {
            Wear(el, pick.Depth, pick.Tone, pick.Step, size, pick.Mark);
            foreach (string h in Hues) el.EnableInClassList(HuePrefix + h, h == hue && pick.Tone is SurfaceTone.Chosen or SurfaceTone.Inverse);
            foreach (var glint in el.Query<TsGlint>().ToList()) glint.Refresh();
        }

        public static void Ink(VisualElement root, string ink)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));
            root.AddToClassList(ElementClass);
            foreach (string i in Inks) root.EnableInClassList(InkPrefix + i, i == ink);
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

        public static void Bare(VisualElement el)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            Picks.Remove(el);
            foreach (string c in el.GetClasses().Where(c => c == Level || c.StartsWith(Level + "--", StringComparison.Ordinal)).ToList()) el.RemoveFromClassList(c);
            foreach (var v in el.hierarchy.Children().OfType<TsVolume>()) { v.Surface = null; v.Lines = null; v.Solid = false; }
        }

        public const string SolidClass = Level + "--solid";

        // The decided opaque glass (--ts-surf-glass-solid; _app-tab.md «Vidro opaco», 21 Dec: the segmented's chosen key, «escolhido = cor
        // cheia»): a worn glass face drawn whole even inside another glass, never its effect only. A coloured face (Playful's chosen) ignores it.
        public static void Solid(VisualElement el, bool on)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            el.EnableInClassList(SolidClass, on);
            foreach (var v in el.hierarchy.Children().OfType<TsVolume>()) v.Solid = on;
        }

        public static bool Worn(VisualElement el) => el != null && Picks.TryGetValue(el, out _);

        public static LineMark MarkOf(VisualElement el) => el != null && Picks.TryGetValue(el, out var p) ? p.Mark : LineMark.None;

        public static SurfaceTone ToneOf(VisualElement el) => el != null && Picks.TryGetValue(el, out var p) ? p.Tone : SurfaceTone.Normal;

        public static SurfaceDepth? DepthOf(VisualElement el) => el != null && Picks.TryGetValue(el, out var p) ? p.Depth : null;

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

        // A client's own container wearing the kit's surface: the one glass, no look argument (THE look rule, U-KIT-ONE-LOOK).
        public static void Wear(VisualElement el) => Wear(el, "glass");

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
            var volume = el.hierarchy.Children().OfType<TsVolume>().First();
            if (!Worn(el)) volume.Surface = KindLook(kind);
        }

        // A kind wears the one glass plus its role's one effect: the well sunk, the nested panel raised, the rest flat (U-KIT-ONE-LOOK).
        public static SurfaceLook KindLook(string kind) => kind switch
        {
            "well" => SurfaceRule.Of(SurfaceDepth.Sunk, SurfaceTone.Normal, SurfaceStep.N1),
            "nested" => SurfaceRule.Of(SurfaceDepth.Raised, SurfaceTone.Normal, SurfaceStep.N1),
            _ => SurfaceRule.OneGlass,
        };

        public const string GlassClass = "ts-glass-face";

        // A kit part's own face as the one glass (a tag, a plate, a page row): its volume draws SurfaceRule.OneGlass, seen at its token; no USS face.
        internal static void Glass(VisualElement el, bool on)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            el.EnableInClassList(GlassClass, on);
            var volume = el.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
            if (!on) { if (volume != null && !Worn(el)) volume.Surface = null; return; }
            if (volume == null) Behind(el, volume = new TsVolume { name = "volume" });
            if (!Worn(el) && !Equals(volume.Surface, SurfaceRule.OneGlass)) volume.Surface = SurfaceRule.OneGlass;
        }

        public const string GlassGroundClass = "ts-glass-ground";

        // A kit part's plain ground as the one glass (the page, a path capsule, a chip's icon disc, an eyebrow on a picture): its background is
        // SurfaceRule.TryGlass in its look, under its children; no USS face (U-KIT-ONE-LOOK).
        internal static void GlassGround(VisualElement el, bool on)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            if (el.ClassListContains(GlassGroundClass) == on) return;
            el.EnableInClassList(GlassGroundClass, on);
            el.UnregisterCallback<CustomStyleResolvedEvent>(GroundStyled);
            el.UnregisterCallback<AttachToPanelEvent>(GroundAttached);
            el.UnregisterCallback<GeometryChangedEvent>(GroundMoved);
            if (on)
            {
                el.RegisterCallback<CustomStyleResolvedEvent>(GroundStyled);
                el.RegisterCallback<AttachToPanelEvent>(GroundAttached);
                el.RegisterCallback<GeometryChangedEvent>(GroundMoved);
            }
            Ground(el);
        }

        private static void GroundStyled(CustomStyleResolvedEvent e) => Ground(e.currentTarget as VisualElement);
        private static void GroundAttached(AttachToPanelEvent e) => Ground(e.currentTarget as VisualElement);
        private static void GroundMoved(GeometryChangedEvent e) => Ground(e.currentTarget as VisualElement);

        private static void Ground(VisualElement el)
        {
            if (el == null) return;
            if (el.ClassListContains(GlassGroundClass) && ThemeController.TryResolverFor(el, out var theme) && SurfaceRule.TryGlass(theme, SurfaceRule.GlassTint, out var glass)) RoleFace(el, SeenOverWall(el, glass));
            else RoleFace(el, null);
        }

        // The glass ground seen at its token over the wall under it, as every glass volume is (VolumeRule.Seen: Unity blends in linear, so a dark
        // glass over light tiles read nearly clear; U-KIT-LAYERS W4c). No wall known (no glass source, not laid out): the token as it is.
        private static UnityEngine.Color SeenOverWall(VisualElement el, UnityEngine.Color glass)
        {
            if (UnityEngine.QualitySettings.activeColorSpace != UnityEngine.ColorSpace.Linear || !(el.worldBound.width >= 1f && el.worldBound.height >= 1f)) return glass;
            var source = TsGlassSource.Under(el);
            var wall = source == null ? null : source.GroundAt(el.worldBound) ?? source.GroundGuess;
            return wall is { } under ? VolumeRule.Seen(glass, under) : glass;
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
