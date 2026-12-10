using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The App tab's moving light (DC-160; born as the card's light, _3.3 P4.4c2, R11, R8 S4): the ONE owner of the UI Shader Graph
    // materials that paint it -- the living glass (SectionGlass: soft lights drifting inside a surface) and the rim light (RimSweep: a
    // highlight that runs round a rounded edge; with _Tail > 0 a comet, CometRule). Each painted element gets its own copy of the base
    // material, because its size and colours are its own; the element is always a SIBLING layer behind the content (a material on a
    // parent paints its children).
    //   - Colours are the THEME's, read BY NAME (the client hands the token names) and painted again on a mode switch; the graphs type no
    //     colour. They go in linear, as UI Toolkit hands its own colours to a shader in a linear project.
    //   - Time is the light's Clock (a test sets it), pushed into every material's _Clock every 33 ms; Reduce Motion sets _Animate 0 on
    //     all, the still frame.
    // Plain C#: a client owns one per host (the card's BlockStackView) and asks it for the glass and the sweep.
    public sealed class TsLight
    {
        public const string GlassMaterialPath = "TileStories/Ui/Light/SectionGlass";
        public const string SweepMaterialPath = "TileStories/Ui/Light/RimSweep";
        // The rim light's width in degrees of its turn, per mode (the theme's number: narrower on dark metal)
        public const string SweepArcToken = "--ts-rim-sweep-arc";
        // The rim's band per mode (the theme's number: 3 on light metal, a hairline on dark), the band the sweep lights
        public const string RimBandToken = "--ts-rim-band";
        // One turn of the rim light, in seconds (the prototype's 5 s spin)
        public const float SweepPeriod = 5f;
        private const long TickMs = 33;

        public static readonly int SizeId = Shader.PropertyToID("_Size");
        public static readonly int HueId = Shader.PropertyToID("_Hue");
        public static readonly int Hue2Id = Shader.PropertyToID("_Hue2");
        // The glass's third light (alpha 0 = off: the third light is light 1 at 0.7, the card's look)
        public static readonly int Hue3Id = Shader.PropertyToID("_Hue3");
        public static readonly int SweepId = Shader.PropertyToID("_Sweep");
        public static readonly int ArcId = Shader.PropertyToID("_Arc");
        public static readonly int ClockId = Shader.PropertyToID("_Clock");
        public static readonly int AnimateId = Shader.PropertyToID("_Animate");
        public static readonly int SeedId = Shader.PropertyToID("_Seed");
        public static readonly int PeriodId = Shader.PropertyToID("_Period");
        // The comet (CometRule): heads round the turn (1|2), the head's stop as a share of the turn (-1 = turning) and the tail's share
        // (0 = no comet: the card's Arc profile)
        public static readonly int PeaksId = Shader.PropertyToID("_Peaks");
        public static readonly int StopAtId = Shader.PropertyToID("_StopAt");
        public static readonly int TailId = Shader.PropertyToID("_Tail");

        // One painted element: its material copy and the colour tokens it reads now (null = paints nothing)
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

        public TsLight(VisualElement host)
        {
            _glassBase = Resources.Load<Material>(GlassMaterialPath);
            _sweepBase = Resources.Load<Material>(SweepMaterialPath);
            Debug.Assert(_glassBase != null && _sweepBase != null, "[Ui] the light materials are missing from Resources/" + GlassMaterialPath);
            // - a colour painted from the theme does not follow a mode class: paint again when the mode changes (only while on a panel)
            host.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= PaintColours; ThemeController.ModeChanged += PaintColours; });
            host.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= PaintColours);
            host.schedule.Execute(Tick).Every(TickMs);
        }

        // The light's time in seconds; every material reads it as _Clock
        public Func<float> Clock { get; set; } = () => Time.unscaledTime;

        // Whether the light stands still (Reduce Motion): every material's _Animate 0
        public bool ReduceMotion { get; private set; }

        public void SetReduceMotion(bool on)
        {
            ReduceMotion = on;
            foreach (var layer in _layers) layer.Material.SetFloat(AnimateId, on ? 0f : 1f);
        }

        // Paint `element` as living glass in the colour tokens `lightToken` and `light2Token` (null = a glass with no light); `seed` sets
        // where its lights start their drift, so two glasses never move in step
        public Material Glass(VisualElement element, string lightToken, string light2Token, float seed)
        {
            var layer = LayerOf(element, sweep: false);
            layer.Token = lightToken;
            layer.Token2 = light2Token;
            layer.Material.SetFloat(SeedId, seed);
            PaintColours(layer);
            return layer.Material;
        }

        // Paint `element` as the rim light in the colour token `sweepToken`; `bandFallback` gives the band drawn on the element's parent
        // when the theme holds no --ts-rim-band (the client's own rim part)
        public Material Sweep(VisualElement element, string sweepToken, Func<VisualElement, float> bandFallback)
        {
            var layer = LayerOf(element, sweep: true);
            layer.Token = sweepToken;
            layer.BandFallback = bandFallback;
            PaintColours(layer);
            return layer.Material;
        }

        // Push the clock into every material now (the schedule does it every tick)
        public void Tick()
        {
            float now = Clock();
            foreach (var layer in _layers) layer.Material.SetFloat(ClockId, now);
        }

        // The element's layer, made once: its own material copy, sized by its layout
        private Layer LayerOf(VisualElement element, bool sweep)
        {
            foreach (var existing in _layers)
                if (existing.Element == element) return existing;
            var layer = new Layer { Element = element, Sweep = sweep, Material = new Material(sweep ? _sweepBase : _glassBase) };
            layer.Material.SetFloat(AnimateId, ReduceMotion ? 0f : 1f);
            layer.Material.SetFloat(ClockId, Clock());
            if (sweep) layer.Material.SetFloat(PeriodId, SweepPeriod);
            element.style.unityMaterial = new StyleMaterialDefinition(layer.Material);
            element.RegisterCallback<GeometryChangedEvent>(_ => Resize(layer));
            // - painted again once on a panel: before that the element sits under no themed root (the theme finds nothing)
            element.RegisterCallback<AttachToPanelEvent>(_ => PaintColours(layer));
            _layers.Add(layer);
            return layer;
        }

        // The material's size in points; the sweep's also its rounded edge (the parent's radius inside its outer line) and the band it
        // lights: the band just inside that line (the outer line is the measured edge and never lit) -- as wide as the band the theme
        // gives the mode shown (--ts-rim-band), never under two lines (_3.3 S4a)
        private static void Resize(Layer layer)
        {
            var rect = layer.Element.layout;
            // - not laid out yet (painted before its first layout pass): its geometry change sizes it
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

        // The rim's band in the mode shown NOW: the theme's number, never a resolved border -- that one is the last style pass's, so right
        // after a mode switch (and in a slot the light just moved into) it still holds the old mode's width
        private static float RimBand(Layer layer, VisualElement slot)
        {
            if (ThemeController.TryResolverFor(layer.Element, out var theme) && theme.TryPixels(RimBandToken, out float band)) return band;
            float drawn = layer.BandFallback?.Invoke(slot) ?? 0f;
            return float.IsNaN(drawn) ? 0f : drawn;
        }

        // The band the sweep on `element` lights now (points; 0 when it is no sweep layer): what the frame tests read
        public float SweepBand(VisualElement element)
        {
            foreach (var layer in _layers)
                if (layer.Element == element && layer.Sweep) return layer.Material.GetVector(SizeId).w;
            return 0f;
        }

        private void PaintColours()
        {
            foreach (var layer in _layers) PaintColours(layer);
        }

        // The layer's colours in the theme its element sits under now (nothing found = transparent: it paints nothing)
        private static void PaintColours(Layer layer)
        {
            var element = layer.Element;
            if (layer.Sweep)
            {
                layer.Material.SetVector(SweepId, Linear(element, layer.Token));
                layer.Material.SetFloat(ArcId, Arc(element));
                // - a mode switch changes the band too (wider on light metal), and a move into a slot of the same size raises no
                //   geometry change: the band is set here, from the theme, every time the sweep is painted
                Resize(layer);
                return;
            }
            layer.Material.SetVector(HueId, Linear(element, layer.Token));
            layer.Material.SetVector(Hue2Id, Linear(element, layer.Token2));
        }

        // The rim light's arc in the mode the element is shown in (0 = no light: the theme holds no arc)
        private static float Arc(VisualElement element) =>
            ThemeController.TryResolverFor(element, out var theme) && theme.TryNumber(SweepArcToken, out float arc) ? arc : 0f;

        // A theme colour as a shader reads it: linear rgb, its own alpha; transparent when the token is unknown here
        private static Vector4 Linear(VisualElement element, string token)
        {
            if (string.IsNullOrEmpty(token) || !ThemeController.TryResolverFor(element, out var theme) || !theme.TryColour(token, out Color colour))
                return Vector4.zero;
            var linear = colour.linear;
            return new Vector4(linear.r, linear.g, linear.b, colour.a);
        }
    }
}
