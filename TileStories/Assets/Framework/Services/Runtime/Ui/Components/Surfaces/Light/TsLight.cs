// The App tab's moving light: the one owner of the light shader.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsLight
    {
        public const string GlassMaterialPath = "TileStories/Ui/Light/SectionGlass";
        public const string SweepMaterialPath = "TileStories/Ui/Light/RimSweep";
        public const string SweepArcToken = "--ts-rim-sweep-arc";
        public const string RimBandToken = "--ts-rim-band";
        public static float SweepPeriod => KitTheme.Number("--ts-duration-light-sweep");

        public static readonly int SizeId = Shader.PropertyToID("_Size");
        public static readonly int HueId = Shader.PropertyToID("_Hue");
        public static readonly int Hue2Id = Shader.PropertyToID("_Hue2");
        public static readonly int SweepId = Shader.PropertyToID("_Sweep");
        public static readonly int ArcId = Shader.PropertyToID("_Arc");
        public static readonly int ClockId = Shader.PropertyToID("_Clock");
        public static readonly int AnimateId = Shader.PropertyToID("_Animate");
        public static readonly int SeedId = Shader.PropertyToID("_Seed");
        public static readonly int PeriodId = Shader.PropertyToID("_Period");
        public static readonly int PeaksId = Shader.PropertyToID("_Peaks");
        public static readonly int StopAtId = Shader.PropertyToID("_StopAt");
        public static readonly int TailId = Shader.PropertyToID("_Tail");

        private sealed class Layer
        {
            public VisualElement Element;
            public Material Material;
            public string Token;
            public string Token2;
            public bool Sweep;
            public Func<VisualElement, float> BandFallback;
        }

        private readonly Material _glassBase;
        private readonly Material _sweepBase;
        private readonly List<Layer> _layers = new();

        public static TsLight Of(VisualElement element)
        {
            if (element == null) throw new ArgumentNullException(nameof(element));
            for (var e = element; e != null; e = e.hierarchy.parent)
                foreach (var child in e.hierarchy.Children())
                    if (child is Holder held) return held.Light;
            var holder = new Holder(new TsLight(element));
            element.hierarchy.Add(holder);
            return holder.Light;
        }

        private sealed class Holder : VisualElement
        {
            public readonly TsLight Light;

            public Holder(TsLight light)
            {
                Light = light;
                name = "light";
                pickingMode = PickingMode.Ignore;
                AddToClassList(TsRoughFrame.SeedSkip);
                style.display = DisplayStyle.None;
            }
        }

        private TsLight(VisualElement host)
        {
            _glassBase = Resources.Load<Material>(GlassMaterialPath);
            _sweepBase = Resources.Load<Material>(SweepMaterialPath);
            Debug.Assert(_glassBase != null && _sweepBase != null, "[Ui] the light materials are missing from Resources/" + GlassMaterialPath);
            host.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= PaintColours; ThemeController.ModeChanged += PaintColours; });
            host.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= PaintColours);
            if (host.panel != null) ThemeController.ModeChanged += PaintColours;
            host.schedule.Execute(Tick).Every(UiMotion.PaintMs);
        }

        public Func<float> Clock { get; set; } = () => Time.unscaledTime;

        public Material Glass(VisualElement element, string lightToken, string light2Token, float seed)
        {
            var layer = LayerOf(element, sweep: false);
            layer.Token = lightToken;
            layer.Token2 = light2Token;
            layer.Material.SetFloat(SeedId, seed);
            PaintColours(layer);
            return layer.Material;
        }

        public Material Sweep(VisualElement element, string sweepToken, Func<VisualElement, float> bandFallback)
        {
            var layer = LayerOf(element, sweep: true);
            layer.Token = sweepToken;
            layer.BandFallback = bandFallback;
            PaintColours(layer);
            return layer.Material;
        }

        public void Tick()
        {
            float now = Clock();
            foreach (var layer in _layers)
            {
                layer.Material.SetFloat(ClockId, now);
                layer.Material.SetFloat(AnimateId, Animates(layer.Element) ? 1f : 0f);
            }
            foreach (var live in _live) Step(live);
        }

        public static bool Animates(VisualElement element) => UiMotion.Plays(element, MotionRule.AmbientLoop);

        private Layer LayerOf(VisualElement element, bool sweep)
        {
            foreach (var existing in _layers)
                if (existing.Element == element) return existing;
            var layer = new Layer { Element = element, Sweep = sweep, Material = new Material(sweep ? _sweepBase : _glassBase) };
            layer.Material.SetFloat(AnimateId, Animates(element) ? 1f : 0f);
            layer.Material.SetFloat(ClockId, Clock());
            if (sweep) layer.Material.SetFloat(PeriodId, SweepPeriod);
            element.style.unityMaterial = new StyleMaterialDefinition(layer.Material);
            element.RegisterCallback<GeometryChangedEvent>(_ => Resize(layer));
            element.RegisterCallback<AttachToPanelEvent>(_ => PaintColours(layer));
            _layers.Add(layer);
            return layer;
        }

        private static void Resize(Layer layer)
        {
            var rect = layer.Element.layout;
            if (float.IsNaN(rect.width) || float.IsNaN(rect.height)) return;
            if (!layer.Sweep)
            {
                layer.Material.SetVector(SizeId, new Vector4(rect.width, rect.height, 0f, 0f));
                return;
            }
            var slot = layer.Element.parent;
            var block = slot?.resolvedStyle;
            float line = block?.borderTopWidth ?? 1f;
            float radius = Mathf.Max(0f, (block?.borderTopLeftRadius ?? 0f) - line);
            float band = Mathf.Max(2f * line, RimBand(layer, slot));
            layer.Material.SetVector(SizeId, new Vector4(rect.width, rect.height, radius, band));
        }

        private static float RimBand(Layer layer, VisualElement slot)
        {
            if (ThemeController.TryResolverFor(layer.Element, out var theme) && theme.TryPixels(RimBandToken, out float band)) return band;
            float drawn = layer.BandFallback?.Invoke(slot) ?? 0f;
            return float.IsNaN(drawn) ? 0f : drawn;
        }

        public float SweepBand(VisualElement element)
        {
            foreach (var layer in _layers)
                if (layer.Element == element && layer.Sweep) return layer.Material.GetVector(SizeId).w;
            return 0f;
        }

        private void PaintColours()
        {
            foreach (var layer in _layers) PaintColours(layer);
            foreach (var live in _live) (live.Lights as TsLiveGround)?.Paint();
        }

        private static void PaintColours(Layer layer)
        {
            var element = layer.Element;
            if (layer.Sweep)
            {
                layer.Material.SetVector(SweepId, Linear(element, layer.Token));
                layer.Material.SetFloat(ArcId, Arc(element));
                if (element.ClassListContains(RimClass))
                {
                    float reach = Reach(element);
                    layer.Material.SetFloat(ArcId, reach);
                    element.style.left = element.style.top = element.style.right = element.style.bottom = -reach;
                }
                Resize(layer);
                return;
            }
            layer.Material.SetVector(HueId, Linear(element, layer.Token));
            layer.Material.SetVector(Hue2Id, Linear(element, layer.Token2));
        }

        private static float Arc(VisualElement element) =>
            ThemeController.TryResolverFor(element, out var theme) && theme.TryNumber(SweepArcToken, out float arc) ? arc : 0f;

        public const string WorldMaterialPath = "TileStories/Ui/Light/LifeLight", WindowMaterialPath = "TileStories/Ui/Light/LifeWindowLight";

        public enum WorldShape { Halo = 0, Pool = 1, Sweep = 2, Mote = 3 }

        public static readonly int WorldColourId = Shader.PropertyToID("_Colour");
        public static readonly int WorldPeakId = Shader.PropertyToID("_Peak");
        public static readonly int WorldShapeId = Shader.PropertyToID("_Shape");
        public static readonly int WorldPhaseId = Shader.PropertyToID("_Phase");

        public static Material WorldMaterial => Resources.Load<Material>(WorldMaterialPath);

        public static Material WindowMaterial => Resources.Load<Material>(WindowMaterialPath);

        public static MeshRenderer World(Transform parent, WorldShape shape, string name)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            var collider = go.GetComponent<Collider>();
            if (Application.isPlaying) UnityEngine.Object.Destroy(collider);
            else UnityEngine.Object.DestroyImmediate(collider);
            go.transform.SetParent(parent, false);
            go.layer = parent != null ? parent.gameObject.layer : go.layer;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = shape == WorldShape.Halo ? WindowMaterial : WorldMaterial;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            WorldPaint(r, shape, default, 0f);
            return r;
        }

        public static void WorldPaint(Renderer r, WorldShape shape, float peak) => WorldPaint(r, shape, default, peak);

        public static void WorldPaint(Renderer r, WorldShape shape, Color colour, float peak, float phase = 0f)
        {
            if (r == null) return;
            var block = new MaterialPropertyBlock();
            r.GetPropertyBlock(block);
            block.SetColor(WorldColourId, colour);
            block.SetFloat(WorldPeakId, peak);
            block.SetFloat(WorldShapeId, (float)shape);
            block.SetFloat(WorldPhaseId, phase);
            r.SetPropertyBlock(block);
        }

        public const string LiveLight1 = "--ts-live-light-1", LiveLight2 = "--ts-live-light-2", LiveLight3 = "--ts-live-light-3";
        public const string CometToken = "--ts-wall-mark", CometWidthToken = "--ts-live-comet-width", CometReachToken = "--ts-live-comet-reach";
        public const string LiveClass = "ts-live", LightsClass = "ts-live__lights", RimClass = "ts-live__rim", StarClass = "ts-live__star";
        public static float BirthShare => KitTheme.Number("--ts-light-birth-share");
        private static float StarSize => KitTheme.Number("--ts-light-star");
        public const string StarInkToken = "--ts-live-star";

        public static Func<bool> Reduced { get; set; } = ReducedNow;
        public static Func<bool> Saving { get; set; } = SavingNow;

        private static bool ReducedNow() => UiMotion.MotionNow().Reduce;
        private static bool SavingNow() => LiveStateRule.Saving(UiMotion.MotionNow(), AppDevice.Tier);

        public static void ResetStaticState()
        {
            Reduced = ReducedNow;
            Saving = SavingNow;
        }

        public sealed class LiveLayer
        {
            internal TsLight Owner;
            internal VisualElement Surface;
            internal string Shape;
            internal float Born;
            internal GuideMood Shown;
            public VisualElement Lights { get; internal set; }
            public VisualElement Rim { get; internal set; }
            public TsIcon Star { get; internal set; }
            public GuideMood Mood { get; set; } = GuideMood.Rest;
            public float Level { get; set; }
            public float? ShowAt { get; set; }
            public bool Paused { get; set; }
            internal float PausedAt = -1f;
            public LiveLook Look { get; internal set; }
            public float Head { get; internal set; } = -1f;
            public void Remove() => Owner?.RemoveLive(this);
        }

        private readonly List<LiveLayer> _live = new();
        public IReadOnlyList<LiveLayer> LiveLayers => _live;

        public LiveLayer Live(VisualElement surface, string shape = "box")
        {
            foreach (var existing in _live)
                if (existing.Surface == surface) return existing;
            var live = new LiveLayer { Owner = this, Surface = surface, Shape = shape, Born = Clock() };
            surface.AddToClassList(LiveClass);
            live.Lights = new TsLiveGround { name = "live-ground" };
            live.Lights.AddToClassList(LightsClass);
            live.Rim = LayerElement(RimClass);
            live.Star = new TsIcon(TsIcons.Spark) { name = "live-star", pickingMode = PickingMode.Ignore, Filled = true, Ink = StarInkToken };
            live.Star.AddToClassList(StarClass);
            live.Star.style.position = Position.Absolute;
            live.Star.style.width = live.Star.style.height = StarSize;
            surface.hierarchy.Insert(VolumeEnd(surface), live.Lights);
            int at = DecorEnd(surface);
            surface.hierarchy.Insert(at, live.Rim);
            surface.hierarchy.Insert(at + 1, live.Star);
            Sweep(live.Rim, CometToken, null);
            var rim = Find(live.Rim);
            rim.Material.SetFloat(TailId, CometRule.TailShare);
            surface.RegisterCallback<GeometryChangedEvent>(_ => FitLive(live));
            _live.Add(live);
            FitLive(live);
            Step(live);
            return live;
        }

        private void RemoveLive(LiveLayer live)
        {
            if (!_live.Remove(live)) return;
            live.Surface.RemoveFromClassList(LiveClass);
            foreach (var e in new VisualElement[] { live.Lights, live.Rim, live.Star })
            {
                _layers.RemoveAll(l => l.Element == e);
                e.RemoveFromHierarchy();
            }
        }

        private static int VolumeEnd(VisualElement surface)
        {
            int end = 0;
            for (int i = 0; i < surface.hierarchy.childCount; i++)
                if (surface.hierarchy[i] is TsVolume) end = i + 1;
            return end;
        }

        private static int DecorEnd(VisualElement surface)
        {
            int end = 0;
            for (int i = 0; i < surface.hierarchy.childCount; i++)
            {
                var c = surface.hierarchy[i];
                if (c is TsRoughFrame || c.ClassListContains("ts-frame") || c.ClassListContains("ts-ring") || c.ClassListContains(TsVolume.Block) || c.ClassListContains(TsHalo.Block)) end = i + 1;
            }
            return end;
        }

        private static Background MeshBase => Background.FromTexture2D(Texture2D.whiteTexture);

        private static VisualElement LayerElement(string cls)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(cls);
            e.StretchToParentSize();
            e.style.backgroundImage = new StyleBackground(MeshBase);
            return e;
        }

        private Layer Find(VisualElement element)
        {
            foreach (var l in _layers)
                if (l.Element == element) return l;
            return null;
        }

        private static void FitLive(LiveLayer live)
        {
            float r = Radius(live.Surface);
            var s = live.Lights.style;
            s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = r;
        }

        private static float Radius(VisualElement surface)
        {
            float r = surface.resolvedStyle.borderTopLeftRadius;
            if (r > 0f && !float.IsNaN(r)) return r;
            if (!ThemeController.TryResolverFor(surface, out var theme)) return 0f;
            if (theme.TryPixels("--ts-radius-xl", out float xl)) return xl;
            theme.Missing("--ts-radius-xl");
            return 0f;
        }

        private void Step(LiveLayer live)
        {
            if (live.Mood != live.Shown)
            {
                live.Shown = live.Mood;
                live.Born = Clock();
            }
            bool reduce = Reduced();
            var look = LiveStateRule.For(live.Mood, live.Level, reduce, Saving(), KitOptions.LiveLight.Of(live.Surface), live.ShowAt);
            live.Look = look;
            bool lights = look.Lights && KitOptions.Aurora.Of(live.Surface) == "on";
            live.Lights.style.display = lights ? DisplayStyle.Flex : DisplayStyle.None;
            if (lights && live.Lights is TsLiveGround ground) ground.Pose(look.LightsMove ? Clock() : 0f);
            var rim = Find(live.Rim);
            bool comet = look.Comets > 0 && rim != null;
            live.Rim.style.display = comet ? DisplayStyle.Flex : DisplayStyle.None;
            live.Head = -1f;
            float now = Clock();
            if (live.Paused && live.PausedAt < 0f) live.PausedAt = now;
            else if (!live.Paused && live.PausedAt >= 0f)
            {
                live.Born += now - live.PausedAt;
                live.PausedAt = -1f;
            }
            if (comet)
            {
                float t = (live.PausedAt >= 0f ? live.PausedAt : now) - live.Born;
                float head;
                if (look.StopAngle.HasValue) head = look.StopAngle.Value;
                else if (look.OneTurn) head = t >= look.PeriodS ? 0f : Wrap(t / look.PeriodS);
                else head = Wrap(BirthShare + t / Mathf.Max(0.01f, look.PeriodS));
                live.Head = head;
                rim.Material.SetFloat(PeaksId, look.Comets);
                rim.Material.SetFloat(StopAtId, head);
                rim.Material.SetFloat(AnimateId, 1f);
                var size = rim.Material.GetVector(SizeId);
                size.z = Radius(live.Surface);
                size.w = CometWidth(live.Surface) * look.WidthScale;
                rim.Material.SetVector(SizeId, size);
            }
            var halo = live.Surface.Q<TsHalo>(className: TsHalo.Block);
            if (halo != null && halo.parent == live.Surface)
            {
                halo.Thin = look.CtaRingThin;
                halo.Strength = look.GlowScale;
            }
            bool star = comet && CometRule.StarAtHead(ThemeController.IsPlayful(live.Surface), reduce);
            live.Star.style.display = star ? DisplayStyle.Flex : DisplayStyle.None;
            if (star) PlaceStar(live);
        }

        private static void PlaceStar(LiveLayer live)
        {
            var r = live.Surface.layout;
            if (float.IsNaN(r.width) || r.width <= 0f) return;
            float a = live.Head * 2f * Mathf.PI;
            var d = new Vector2(Mathf.Sin(a), -Mathf.Cos(a));
            float hw = r.width * 0.5f, hh = r.height * 0.5f;
            float k = Mathf.Min(Mathf.Abs(d.x) > 1e-4f ? hw / Mathf.Abs(d.x) : float.MaxValue, Mathf.Abs(d.y) > 1e-4f ? hh / Mathf.Abs(d.y) : float.MaxValue);
            var p = new Vector2(hw, hh) + d * k;
            float rad = Radius(live.Surface), band = CometWidth(live.Surface);
            p.x = Mathf.Clamp(p.x, band, r.width - band);
            p.y = Mathf.Clamp(p.y, band, r.height - band);
            var c = new Vector2(Mathf.Clamp(p.x, rad, r.width - rad), Mathf.Clamp(p.y, rad, r.height - rad));
            if (c != p) p = c + (p - c).normalized * Mathf.Max(0f, rad - band * 0.5f);
            live.Star.style.left = p.x - StarSize * 0.5f;
            live.Star.style.top = p.y - StarSize * 0.5f;
        }

        private static float CometWidth(VisualElement e)
        {
            if (!ThemeController.TryResolverFor(e, out var theme)) return 0f;
            if (theme.TryPixels(CometWidthToken, out float w)) return w;
            theme.Missing(CometWidthToken);
            return 0f;
        }

        private static float Reach(VisualElement e) =>
            ThemeController.TryResolverFor(e, out var theme) && theme.TryPixels(CometReachToken, out float r) ? Mathf.Max(0f, r) : 0f;

        private static float Wrap(float share) => share - Mathf.Floor(share);

        private static Vector4 Linear(VisualElement element, string token)
        {
            if (string.IsNullOrEmpty(token) || !ThemeController.TryResolverFor(element, out var theme) || !theme.TryColour(token, out Color colour))
                return Vector4.zero;
            var linear = colour.linear;
            return new Vector4(linear.r, linear.g, linear.b, colour.a);
        }
    }
}
