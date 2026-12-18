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
    // One light per tree (U-CL K3b): a client asks TsLight.Of(element) -- the nearest light up the tree, else a new one kept by a hidden
    // holder on that element (the card's stack, a panel on its own) -- and asks it for the glass, the sweep and the live light, so every
    // part under one owner moves in one time and one Reduce Motion, and the light goes with the tree that holds it.
    public sealed class TsLight
    {
        public const string GlassMaterialPath = "TileStories/Ui/Light/SectionGlass";
        public const string SweepMaterialPath = "TileStories/Ui/Light/RimSweep";
        // The rim light's width in degrees of its turn, per mode (the theme's number: narrower on dark metal)
        public const string SweepArcToken = "--ts-rim-sweep-arc";
        // The rim's band per mode (the theme's number: 3 on light metal, a hairline on dark), the band the sweep lights
        public const string RimBandToken = "--ts-rim-band";
        // One turn of the rim light, in seconds (the prototype's 5 s spin)
        public static float SweepPeriod => KitTheme.Number("--ts-duration-light-sweep");
        private const long TickMs = 33;

        public static readonly int SizeId = Shader.PropertyToID("_Size");
        public static readonly int HueId = Shader.PropertyToID("_Hue");
        public static readonly int Hue2Id = Shader.PropertyToID("_Hue2");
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

        // The light of the tree `element` sits in: the nearest one up from it, else a new one kept on `element`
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

        // The hidden child that keeps a tree's light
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
            // - a colour painted from the theme does not follow a mode class: paint again when the mode changes (only while on a panel)
            host.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= PaintColours; ThemeController.ModeChanged += PaintColours; });
            host.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= PaintColours);
            if (host.panel != null) ThemeController.ModeChanged += PaintColours;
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
            foreach (var live in _live) Step(live);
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
            foreach (var live in _live) (live.Lights as TsLiveGround)?.Paint();
        }

        // The layer's colours in the theme its element sits under now (nothing found = transparent: it paints nothing)
        private static void PaintColours(Layer layer)
        {
            var element = layer.Element;
            if (layer.Sweep)
            {
                layer.Material.SetVector(SweepId, Linear(element, layer.Token));
                layer.Material.SetFloat(ArcId, Arc(element));
                // - the Live comet: its layer stands --ts-live-comet-reach outside the surface, the shader's Arc carries that reach
                //   (RimSweep: the comet reads no arc), so the head's glow fades out past the edge instead of stopping at it (G-A)
                if (element.ClassListContains(RimClass))
                {
                    float reach = Reach(element);
                    layer.Material.SetFloat(ArcId, reach);
                    element.style.left = element.style.top = element.style.right = element.style.bottom = -reach;
                }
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

        // ---- Live (DC-150..155): the guide's panels declare it; one layer pair per surface ----

        // The Live lights' three colours per mode (DC-152; V9 A / V11: gold, a touch of blue, warm), the ground's «lights» form (LiveGroundRule)
        public const string LiveLight1 = "--ts-live-light-1", LiveLight2 = "--ts-live-light-2", LiveLight3 = "--ts-live-light-3";
        // The comet: the wall's gold, its head as wide as the look says (Premium 2, Playful 3)
        public const string CometToken = "--ts-wall-mark", CometWidthToken = "--ts-live-comet-width", CometReachToken = "--ts-live-comet-reach";
        public const string LiveClass = "ts-live", LightsClass = "ts-live__lights", RimClass = "ts-live__rim", StarClass = "ts-live__star";
        // The comet is born at the Avatar button, top left of every guide panel (DC4 strip), as a share of the turn from the top
        public static float BirthShare => KitTheme.Number("--ts-light-birth-share");
        private static float StarSize => KitTheme.Number("--ts-light-star");
        public const string StarInkToken = "--ts-live-star";

        // Saving (Calm or a Low phone, DC-154) and Reduce Motion as the app holds them now; a test may pin them
        public static Func<bool> Reduced { get; set; } = ReducedNow;
        public static Func<bool> Saving { get; set; } = SavingNow;

        private static bool ReducedNow() => UiMotion.MotionNow().Reduce;
        private static bool SavingNow() => LiveStateRule.Saving(UiMotion.MotionNow(), AppDevice.Tier);

        // Back to a fresh domain (StaticState.ResetAll): the app's own readings of Saving and Reduce Motion
        public static void ResetStaticState()
        {
            Reduced = ReducedNow;
            Saving = SavingNow;
        }

        // A surface's Live layers: the lights (SectionGlass, behind the words) and the comet (RimSweep, on the rim); the owner sets the
        // guide's mood, the voice level and the shown thing's side; every tick reads LiveStateRule and moves them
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
            // DC-199: the rim stands still while Azu flies (the comet's head holds where it is; the turn goes on from there after)
            public bool Paused { get; set; }
            internal float PausedAt = -1f;
            // What it shows now and where the head stands (share of the turn; -1 none): the tests read them
            public LiveLook Look { get; internal set; }
            public float Head { get; internal set; } = -1f;
            public void Remove() => Owner?.RemoveLive(this);
        }

        private readonly List<LiveLayer> _live = new();
        public IReadOnlyList<LiveLayer> LiveLayers => _live;

        // Declare `surface` Live: its layers go in behind its content, after its own frame, ring, volume and halo (a material on a parent
        // would paint the children); `shape` = "box" (the surface's rounded box)
        public LiveLayer Live(VisualElement surface, string shape = "box")
        {
            foreach (var existing in _live)
                if (existing.Surface == surface) return existing;
            var live = new LiveLayer { Owner = this, Surface = surface, Shape = shape, Born = Clock() };
            surface.AddToClassList(LiveClass);
            // - the ground (AT-247, V11): LiveGroundRule's soft blobs under the frost, its own layer (the card's section glass keeps SectionGlass)
            live.Lights = new TsLiveGround { name = "live-ground" };
            live.Lights.AddToClassList(LightsClass);
            live.Rim = LayerElement(RimClass);
            // - the V11 mock's comet head: one filled gold 4-point star (G-A 7)
            live.Star = new TsIcon("spark") { name = "live-star", pickingMode = PickingMode.Ignore, Filled = true, Ink = StarInkToken };
            live.Star.AddToClassList(StarClass);
            live.Star.style.position = Position.Absolute;
            live.Star.style.width = live.Star.style.height = StarSize;
            // the ground carries the face and goes first: the surface's own decor (Playful's hand line, Premium's rim) draws over it, as the mockup
            surface.hierarchy.Insert(0, live.Lights);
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

        // The index after the surface's own decor (Playful's frame, the ring, the volume, the halo): the Live layers go there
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

        // A material paints the element's own mesh; the mesh needs a background (any opaque one: the material sets the look)
        private static readonly Color MeshBase = Color.white;

        private static VisualElement LayerElement(string cls)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(cls);
            e.style.position = Position.Absolute;
            e.style.left = e.style.top = e.style.right = e.style.bottom = 0f;
            // - a material paints the element's own mesh: no background, no mesh (U-DC12)
            KitPaint.Face(e, MeshBase);
            return e;
        }

        private Layer Find(VisualElement element)
        {
            foreach (var l in _layers)
                if (l.Element == element) return l;
            return null;
        }

        // The lights' corners follow the surface's (they never spill past its rounded box)
        private static void FitLive(LiveLayer live)
        {
            float r = Radius(live.Surface);
            var s = live.Lights.style;
            s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = r;
        }

        // The surface's corner: its own, else the theme's panel radius (Playful's panels draw their corner in the frame)
        private static float Radius(VisualElement surface)
        {
            float r = surface.resolvedStyle.borderTopLeftRadius;
            if (r > 0f && !float.IsNaN(r)) return r;
            if (!ThemeController.TryResolverFor(surface, out var theme)) return 0f;
            if (theme.TryPixels("--ts-radius-xl", out float xl)) return xl;
            theme.Missing("--ts-radius-xl");
            return 0f;
        }

        // One tick of a Live surface: LiveStateRule's look for its mood → lights shown and drifting or still, comets and their head, the
        // CTA ring thin or whole, the glow's strength, Playful's ✦ at the head
        private void Step(LiveLayer live)
        {
            if (live.Mood != live.Shown)
            {
                // - a new mood starts its turn again (the offer's one turn counts from here)
                live.Shown = live.Mood;
                live.Born = Clock();
            }
            bool reduce = Reduced();
            var look = LiveStateRule.For(live.Mood, live.Level, reduce, Saving(), KitOptions.LiveLight.Of(live.Surface), live.ShowAt);
            live.Look = look;
            // - the app's «Live light» pick (1.2.10) and «Aurora» (the lights; off = the comet only): the part options
            bool lights = look.Lights && KitOptions.Aurora.Of(live.Surface) == "on";
            live.Lights.style.display = lights ? DisplayStyle.Flex : DisplayStyle.None;
            // - the ground drifts in the light's one time; still (Reduce Motion, Still) = the cycle's first frame
            if (lights && live.Lights is TsLiveGround ground) ground.Pose(look.LightsMove ? Clock() : 0f);
            var rim = Find(live.Rim);
            bool comet = look.Comets > 0 && rim != null;
            live.Rim.style.display = comet ? DisplayStyle.Flex : DisplayStyle.None;
            live.Head = -1f;
            // - paused (DC-199): the clock that turns the comet stops; on the way out the turn's start moves on by the pause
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

        // Playful's ✦ on the head: on the rounded box's rim at the head's angle (the shader's: from the centre, clockwise from the top)
        private static void PlaceStar(LiveLayer live)
        {
            var r = live.Surface.layout;
            if (float.IsNaN(r.width) || r.width <= 0f) return;
            float a = live.Head * 2f * Mathf.PI;
            var d = new Vector2(Mathf.Sin(a), -Mathf.Cos(a));
            float hw = r.width * 0.5f, hh = r.height * 0.5f;
            float k = Mathf.Min(Mathf.Abs(d.x) > 1e-4f ? hw / Mathf.Abs(d.x) : float.MaxValue, Mathf.Abs(d.y) > 1e-4f ? hh / Mathf.Abs(d.y) : float.MaxValue);
            var p = new Vector2(hw, hh) + d * k;
            // - pulled in off a corner by its radius (the rim curves there), and onto the band's middle
            float rad = Radius(live.Surface), band = CometWidth(live.Surface);
            p.x = Mathf.Clamp(p.x, band, r.width - band);
            p.y = Mathf.Clamp(p.y, band, r.height - band);
            var c = new Vector2(Mathf.Clamp(p.x, rad, r.width - rad), Mathf.Clamp(p.y, rad, r.height - rad));
            if (c != p) p = c + (p - c).normalized * Mathf.Max(0f, rad - band * 0.5f);
            live.Star.style.left = p.x - StarSize * 0.5f;
            live.Star.style.top = p.y - StarSize * 0.5f;
        }

        // The comet's head width, the look's (one owner, C2-3: TsComet reads the same token; none drawn without it)
        private static float CometWidth(VisualElement e)
        {
            if (!ThemeController.TryResolverFor(e, out var theme)) return 0f;
            if (theme.TryPixels(CometWidthToken, out float w)) return w;
            theme.Missing(CometWidthToken);
            return 0f;
        }

        // How far the comet's glow reaches past the surface's edge (0 when the theme holds none)
        private static float Reach(VisualElement e) =>
            ThemeController.TryResolverFor(e, out var theme) && theme.TryPixels(CometReachToken, out float r) ? Mathf.Max(0f, r) : 0f;

        private static float Wrap(float share) => share - Mathf.Floor(share);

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
