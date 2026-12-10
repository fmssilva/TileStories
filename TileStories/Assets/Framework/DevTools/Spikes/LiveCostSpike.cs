using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Services;

namespace TileStories.DevTools
{
    // U-DC12 spike: the frame cost of each living guide panel effect (deletable, never built).
    // Builds 1-4 glass CTA panels (today's TsPanel) over a backdrop and adds one effect per row: the RimSweep comet, a Painter2D comet,
    // the SectionGlass lights, a 6 px USS blur under a veil (live, or rendered once into a texture and frozen), the 3D mascot through
    // one camera + a 256 px RenderTexture, or all at once. Each row warms up, then samples 120 frames of the profiler's counters
    // (PlayerLoop, Main Thread, render thread, GPU) and writes median + p95 to TestEvidence/U-DC12/live_cost.csv, per pass; one print per row.
    // Clock: the effect's time moves every 33 ms (as CardLight pushes _Clock) or every frame. Play the scene LiveCostSpike.unity.
    [RequireComponent(typeof(UIDocument))]
    public sealed class LiveCostSpike : MonoBehaviour
    {
        public enum Technique { Idle, RimSweep, Painter2D, SectionGlass, BlurLive, BlurFrozen, Figure3D, Everything, EverythingFrozen }

        [Serializable]
        public struct Row
        {
            public Technique Technique;
            public int Panels;
            public bool Clock30;
            public bool Print;
            public Row(Technique t, int panels, bool clock30, bool print = false) { Technique = t; Panels = panels; Clock30 = clock30; Print = print; }
            public string Label => Technique + "_" + Panels + "p_" + (Clock30 ? "30fps" : "everyframe");
        }

        // The decided numbers (DC4): rest = one turn every 9 s, the lights cycle 24 s, blur 6 px
        private const float RestPeriod = 9f;
        private const float BlurPx = 6f;
        private const long TickMs = 33;
        private const int FigureLayer = 31;
        private const int FigureRtSize = 256;

        [SerializeField] private bool autoRun = true;
        [Tooltip("Shown when autoRun is off")]
        [SerializeField] private Technique technique = Technique.Everything;
        [SerializeField, Range(1, 4)] private int panels = 1;
        [SerializeField] private bool clock30 = true;
        [SerializeField] private int warmupFrames = 60;
        [SerializeField] private int sampleFrames = 120;
        [Tooltip("The whole row list runs this many times (the Editor's noise shows as the spread between passes)")]
        [SerializeField] private int passes = 3;
        [SerializeField] private Texture2D backdrop;
        [Tooltip("The rigged mascot, repo-relative; a capsule stands in when it does not load")]
        [SerializeField] private string modelPath = "proj_guides/mascote/3d/azu.glb";

        private static readonly Color Gold = new Color(0.93f, 0.69f, 0.24f, 1f);
        private static readonly Color Ink = new Color(0.11f, 0.11f, 0.13f, 1f);

        private UIDocument _doc;
        private Row _row;
        private readonly List<VisualElement> _panels = new();
        private readonly List<Material> _materials = new();
        private readonly List<VisualElement> _painters = new();
        private VisualElement _veilGlow;
        private IVisualElementScheduledItem _tick;
        private float _clock;
        private GameObject _figure, _freezeSide;
        private Camera _figureCamera;
        private RenderTexture _figureRt, _frozenRt;
        private bool _figureReal;
        private string _figureNote = "not loaded";

        public string FigureNote => _figureNote;

        public static readonly Row[] Rows =
        {
            new(Technique.Idle, 1, true, true), new(Technique.Idle, 4, true),
            new(Technique.RimSweep, 1, true, true), new(Technique.RimSweep, 1, false), new(Technique.RimSweep, 4, true), new(Technique.RimSweep, 4, false),
            new(Technique.Painter2D, 1, true, true), new(Technique.Painter2D, 1, false), new(Technique.Painter2D, 4, true), new(Technique.Painter2D, 4, false),
            new(Technique.SectionGlass, 1, true, true), new(Technique.SectionGlass, 1, false), new(Technique.SectionGlass, 4, true), new(Technique.SectionGlass, 4, false),
            new(Technique.BlurLive, 1, true, true), new(Technique.BlurLive, 1, false), new(Technique.BlurFrozen, 1, true, true),
            new(Technique.Figure3D, 1, true, true), new(Technique.Figure3D, 1, false),
            new(Technique.Everything, 4, true, true), new(Technique.Everything, 4, false), new(Technique.EverythingFrozen, 4, true, true),
        };

        // The counters each frame reads (name as the profiler lists it); CPU = PlayerLoop (the game's main-thread work, no Editor loop)
        private static readonly string[] Counters = { "PlayerLoop", "Main Thread", "CPU Render Thread Frame Time", "GPU Frame Time" };

        private IEnumerator Start()
        {
            _doc = GetComponent<UIDocument>();
            var main = Camera.main;
            if (main != null) main.cullingMask &= ~(1 << FigureLayer);
            yield return LoadFigure();
            if (!autoRun)
            {
                Show(new Row(technique, panels, clock30));
                yield break;
            }
            var recorders = StartRecorders();
            var csv = new StringBuilder("pass,row,technique,panels,clock,frames");
            foreach (string c in Counters) csv.Append(',').Append(Slug(c)).Append("_p50,").Append(Slug(c)).Append("_p95");
            csv.Append(",timing_gpu_p50,timing_gpu_p95\n");
            string folder = Path.Combine(Application.dataPath, "..", "TestEvidence", "U-DC12");
            Directory.CreateDirectory(folder);
            for (int pass = 1; pass <= passes; pass++)
            foreach (var row in Rows)
            {
                Show(row);
                for (int i = 0; i < warmupFrames; i++) yield return null;
                var samples = new List<double>[Counters.Length];
                for (int k = 0; k < samples.Length; k++) samples[k] = new List<double>();
                var timingGpu = new List<double>();
                var timing = new FrameTiming[1];
                for (int i = 0; i < sampleFrames; i++)
                {
                    yield return null;
                    for (int k = 0; k < Counters.Length; k++)
                        if (recorders[k].Valid && recorders[k].LastValue > 0) samples[k].Add(recorders[k].LastValue * 1e-6);
                    FrameTimingManager.CaptureFrameTimings();
                    if (FrameTimingManager.GetLatestTimings(1, timing) > 0 && timing[0].gpuFrameTime > 0) timingGpu.Add(timing[0].gpuFrameTime);
                }
                var line = new StringBuilder().Append(pass).Append(',').Append(row.Label).Append(',').Append(row.Technique).Append(',').Append(row.Panels).Append(',')
                    .Append(row.Clock30 ? "30fps" : "everyframe").Append(',').Append(sampleFrames);
                foreach (var s in samples) line.Append(',').Append(Num(SpikeStatsRule.Percentile(s, 50))).Append(',').Append(Num(SpikeStatsRule.Percentile(s, 95)));
                line.Append(',').Append(Num(SpikeStatsRule.Percentile(timingGpu, 50))).Append(',').Append(Num(SpikeStatsRule.Percentile(timingGpu, 95)));
                csv.Append(line).Append('\n');
                Debug.Log("LiveCost: " + line);
                if (row.Print && pass == 1) yield return Print(Path.Combine(folder, row.Label + ".png"));
            }
            foreach (var r in recorders) r.Dispose();
            File.WriteAllText(Path.Combine(folder, "live_cost.csv"), csv.ToString());
            Debug.Log("LiveCost: done (figure: " + _figureNote + ")");
        }

        private void OnDestroy()
        {
            ClearEffects();
            if (_figureRt != null) _figureRt.Release();
        }

        // -------- the rows --------

        // Build the row's panels and switch its one technique on
        public void Show(Row row)
        {
            _row = row;
            ClearEffects();
            var root = _doc.rootVisualElement;
            root.Clear();
            var app = new VisualElement { style = { flexGrow = 1, justifyContent = Justify.FlexEnd, paddingLeft = 16, paddingRight = 16, paddingBottom = 24 } };
            ThemeController.ApplyLook(app, "premium", "light");
            if (backdrop != null)
            {
                app.style.backgroundImage = backdrop;
                app.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            }
            root.Add(app);
            bool all = row.Technique == Technique.Everything || row.Technique == Technique.EverythingFrozen;
            for (int i = 0; i < row.Panels; i++)
            {
                var panel = new TsPanel("glass") { Cta = true };
                panel.style.marginTop = 12;
                panel.style.flexShrink = 0;
                var body = Body(i == 0 && (row.Technique == Technique.Figure3D || all));
                if (row.Technique == Technique.SectionGlass || all) panel.Add(Layer(Glass(i)));
                if (row.Technique == Technique.RimSweep || all) panel.Add(Layer(Sweep()));
                if (row.Technique == Technique.Painter2D) panel.Add(PainterComet());
                panel.Add(body);
                if (i == 0 && (row.Technique == Technique.BlurLive || row.Technique == Technique.Everything)) Veil(panel, body, frozen: false);
                if (i == 0 && (row.Technique == Technique.BlurFrozen || row.Technique == Technique.EverythingFrozen)) Veil(panel, body, frozen: true);
                _panels.Add(panel);
                app.Add(panel);
            }
            bool figure = row.Technique == Technique.Figure3D || all;
            if (_figure != null) _figure.SetActive(figure);
            if (_figureCamera != null) _figureCamera.enabled = figure && !row.Clock30;
            _tick = row.Clock30 ? root.schedule.Execute(() => Tick(figure)).Every(TickMs) : null;
        }

        private void Update()
        {
            if (_row.Panels == 0 || _row.Clock30) return;
            Tick(figure: false);
        }

        // The effect's time moves: every material's _Clock, the painter comets, the veil's glow, the figure's camera (30 fps rows)
        private void Tick(bool figure)
        {
            _clock = Time.unscaledTime;
            foreach (var m in _materials) m.SetFloat(CardLight.ClockId, _clock);
            foreach (var p in _painters) p.MarkDirtyRepaint();
            if (_veilGlow != null)
            {
                float s = 0.85f + 0.15f * Mathf.Sin(_clock * 6f);
                _veilGlow.style.scale = new Scale(new Vector3(s, s, 1f));
            }
            if (figure && _figureCamera != null && _row.Clock30) _figureCamera.Render();
        }

        private void ClearEffects()
        {
            _tick?.Pause();
            _tick = null;
            foreach (var m in _materials) Destroy(m);
            _materials.Clear();
            _painters.Clear();
            _panels.Clear();
            _veilGlow = null;
            if (_freezeSide != null) Destroy(_freezeSide);
            _freezeSide = null;
            if (_frozenRt != null) { _frozenRt.Release(); Destroy(_frozenRt); _frozenRt = null; }
        }

        // -------- the panel's content (a stand-in of the guide panel: avatar, line, chips, field) --------

        private VisualElement Body(bool figureAvatar)
        {
            var body = new VisualElement { name = "spike-body", style = { paddingLeft = 16, paddingRight = 16, paddingTop = 14, paddingBottom = 14 } };
            var head = new VisualElement { style = { flexDirection = FlexDirection.Row, alignItems = Align.Center } };
            var avatar = Circle(64, new Color(0.98f, 0.93f, 0.82f));
            avatar.style.borderTopWidth = avatar.style.borderBottomWidth = avatar.style.borderLeftWidth = avatar.style.borderRightWidth = 3;
            avatar.style.borderTopColor = avatar.style.borderBottomColor = avatar.style.borderLeftColor = avatar.style.borderRightColor = Gold;
            avatar.style.overflow = Overflow.Hidden;
            if (figureAvatar && _figureRt != null)
                avatar.Add(new Image { image = _figureRt, scaleMode = ScaleMode.ScaleAndCrop, style = { flexGrow = 1 } });
            head.Add(avatar);
            var words = new VisualElement { style = { marginLeft = 12, flexShrink = 1 } };
            words.Add(Text("Tap and I'll show you The Ribeira Palace", 18, FontStyle.Bold));
            words.Add(Text("3 min · Azu, your guide", 13, FontStyle.Normal));
            head.Add(words);
            body.Add(head);
            var ask = Text("TRY ASKING", 12, FontStyle.Bold);
            ask.style.marginTop = 10;
            body.Add(ask);
            var chips = new VisualElement { style = { flexDirection = FlexDirection.Row, marginTop = 6 } };
            chips.Add(Chip("What happened in 1755?"));
            chips.Add(Chip("Who lived here?"));
            body.Add(chips);
            var field = Chip("...or ask me anything and we'll chat");
            field.style.marginTop = 8;
            field.style.height = 44;
            body.Add(field);
            return body;
        }

        private static Label Text(string words, int size, FontStyle weight) =>
            new Label(words) { style = { fontSize = size, unityFontStyleAndWeight = weight, color = Ink, whiteSpace = WhiteSpace.Normal, marginLeft = 0, marginRight = 0 } };

        private static VisualElement Chip(string words)
        {
            var chip = new VisualElement { style = { justifyContent = Justify.Center, paddingLeft = 12, paddingRight = 12, height = 36, marginRight = 8, flexShrink = 0, backgroundColor = new Color(1, 1, 1, 0.85f) } };
            Round(chip, 18);
            chip.style.borderTopWidth = chip.style.borderBottomWidth = chip.style.borderLeftWidth = chip.style.borderRightWidth = 1;
            chip.style.borderTopColor = chip.style.borderBottomColor = chip.style.borderLeftColor = chip.style.borderRightColor = new Color(0.3f, 0.3f, 0.3f, 0.6f);
            var label = Text(words, 14, FontStyle.Normal);
            label.style.whiteSpace = WhiteSpace.NoWrap;
            chip.Add(label);
            return chip;
        }

        private static VisualElement Circle(float size, Color fill)
        {
            var c = new VisualElement { style = { width = size, height = size, backgroundColor = fill, flexShrink = 0 } };
            Round(c, size / 2f);
            return c;
        }

        private static void Round(VisualElement e, float r) =>
            e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = r;

        // -------- the techniques --------

        // A sibling layer behind the content, filling the panel (as CardLight paints)
        private static VisualElement Layer(VisualElement layer)
        {
            layer.pickingMode = PickingMode.Ignore;
            layer.style.position = Position.Absolute;
            layer.style.left = layer.style.top = layer.style.right = layer.style.bottom = 0;
            // - a material paints the element's own geometry: an element with no background draws nothing (CardLight's layers have one)
            layer.style.backgroundColor = Color.white;
            return layer;
        }

        // (b) the RimSweep material: one turn per 9 s, a quarter of the rim lit, gold
        private VisualElement Sweep()
        {
            var layer = new VisualElement { name = "spike-rim" };
            var m = new Material(Resources.Load<Material>(CardLight.SweepMaterialPath));
            m.SetFloat(CardLight.AnimateId, 1f);
            m.SetFloat(CardLight.PeriodId, RestPeriod);
            m.SetFloat(CardLight.ArcId, 90f);
            m.SetVector(CardLight.SweepId, Linear(Gold));
            m.SetFloat(CardLight.ClockId, Time.unscaledTime);
            layer.style.unityMaterial = new StyleMaterialDefinition(m);
            layer.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                var panel = layer.parent;
                float radius = panel != null ? panel.resolvedStyle.borderTopLeftRadius : 16f;
                m.SetVector(CardLight.SizeId, new Vector4(layer.layout.width, layer.layout.height, radius, 3f));
            });
            _materials.Add(m);
            return layer;
        }

        // (d) the SectionGlass lights: gold and warm lights drifting, each panel its own seed
        private VisualElement Glass(int index)
        {
            var layer = new VisualElement { name = "spike-glass" };
            var m = new Material(Resources.Load<Material>(CardLight.GlassMaterialPath));
            m.SetFloat(CardLight.AnimateId, 1f);
            m.SetFloat(CardLight.SeedId, 0.37f * (index + 1));
            m.SetVector(CardLight.HueId, Linear(new Color(0.96f, 0.76f, 0.35f, 0.55f)));
            m.SetVector(CardLight.Hue2Id, Linear(new Color(0.98f, 0.86f, 0.6f, 0.45f)));
            m.SetFloat(CardLight.ClockId, Time.unscaledTime);
            layer.style.unityMaterial = new StyleMaterialDefinition(m);
            layer.RegisterCallback<GeometryChangedEvent>(_ => m.SetVector(CardLight.SizeId, new Vector4(layer.layout.width, layer.layout.height, 0f, 0f)));
            _materials.Add(m);
            return layer;
        }

        // (c) a Painter2D comet: a quarter of the rounded rim, the head bright, the tail fading to nothing, repainted when the clock moves
        private VisualElement PainterComet()
        {
            var layer = Layer(new VisualElement { name = "spike-painter" });
            layer.style.backgroundColor = Color.clear;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Gold, 0f), new GradientColorKey(Gold, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 1f) });
            var points = new List<Vector2>();
            layer.generateVisualContent += ctx =>
            {
                var rect = layer.contentRect;
                if (rect.width < 4f || rect.height < 4f) return;
                float radius = layer.parent != null ? layer.parent.resolvedStyle.borderTopLeftRadius : 16f;
                RimPath(rect, radius, 1.5f, points, out float[] lengths);
                float total = lengths[lengths.Length - 1];
                float head = Mathf.Repeat(_clock / RestPeriod, 1f) * total;
                var p = ctx.painter2D;
                p.lineWidth = 3f;
                p.lineCap = LineCap.Round;
                p.lineJoin = LineJoin.Round;
                p.strokeGradient = gradient;
                p.BeginPath();
                const int steps = 48;
                for (int s = 0; s <= steps; s++)
                {
                    float at = Mathf.Repeat(head - total * 0.25f + total * 0.25f * s / steps, total);
                    var pt = PointAt(points, lengths, at);
                    if (s == 0) p.MoveTo(pt); else p.LineTo(pt);
                }
                p.Stroke();
            };
            _painters.Add(layer);
            return layer;
        }

        // The rounded rim as a closed polyline (inset by `inset`) and its running lengths
        private static void RimPath(Rect r, float radius, float inset, List<Vector2> points, out float[] lengths)
        {
            points.Clear();
            float x0 = r.xMin + inset, y0 = r.yMin + inset, x1 = r.xMax - inset, y1 = r.yMax - inset;
            float rad = Mathf.Min(Mathf.Max(0f, radius - inset), (x1 - x0) / 2f, (y1 - y0) / 2f);
            var centres = new[] { new Vector2(x1 - rad, y0 + rad), new Vector2(x1 - rad, y1 - rad), new Vector2(x0 + rad, y1 - rad), new Vector2(x0 + rad, y0 + rad) };
            for (int c = 0; c < 4; c++)
                for (int k = 0; k <= 8; k++)
                {
                    float a = (-90f + 90f * c + 90f * k / 8f) * Mathf.Deg2Rad;
                    points.Add(centres[c] + rad * new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
                }
            points.Add(points[0]);
            lengths = new float[points.Count];
            for (int i = 1; i < points.Count; i++) lengths[i] = lengths[i - 1] + Vector2.Distance(points[i - 1], points[i]);
        }

        private static Vector2 PointAt(List<Vector2> points, float[] lengths, float at)
        {
            for (int i = 1; i < lengths.Length; i++)
                if (lengths[i] >= at)
                {
                    float seg = lengths[i] - lengths[i - 1];
                    return Vector2.Lerp(points[i - 1], points[i], seg > 0f ? (at - lengths[i - 1]) / seg : 0f);
                }
            return points[points.Count - 1];
        }

        // (e) the veil: the panel body blurred 6 px (UITK blurs the element itself, so the body, never what is behind -- DC-180), the
        // veil a sibling on top (the mode's glass colour, Azu's light breathing, "Listening..."). Frozen: the blurred body is drawn
        // once into a texture by a side panel, which then stops; the panel shows that texture
        private void Veil(VisualElement panel, VisualElement body, bool frozen)
        {
            var veil = Layer(new VisualElement { name = "spike-veil" });
            veil.style.backgroundColor = new Color(0.99f, 0.97f, 0.93f, 0.55f);
            veil.style.alignItems = Align.Center;
            veil.style.justifyContent = Justify.Center;
            var azu = new VisualElement { style = { width = 120, height = 120, alignItems = Align.Center, justifyContent = Justify.Center } };
            _veilGlow = Circle(120, new Color(0.96f, 0.78f, 0.4f, 0.35f));
            _veilGlow.style.position = Position.Absolute;
            azu.Add(_veilGlow);
            azu.Add(Circle(72, new Color(0.98f, 0.93f, 0.82f)));
            veil.Add(azu);
            veil.Add(Text("Listening...", 20, FontStyle.Bold));
            if (!frozen)
            {
                body.style.filter = Blur();
            }
            else StartCoroutine(Freeze(body));
            panel.Add(veil);
        }

        private static StyleList<FilterFunction> Blur()
        {
            var blur = new FilterFunction(FilterFunctionType.Blur);
            blur.AddParameter(new FilterParameter(BlurPx));
            return new StyleList<FilterFunction>(new List<FilterFunction> { blur });
        }

        private IEnumerator Freeze(VisualElement body)
        {
            yield return null;
            yield return null;
            var size = body.layout.size;
            float ppp = body.panel != null ? body.panel.scaledPixelsPerPoint : 1f;
            if (float.IsNaN(size.x) || size.x < 1f) yield break;
            _frozenRt = new RenderTexture(Mathf.CeilToInt(size.x * ppp), Mathf.CeilToInt(size.y * ppp), 24, RenderTextureFormat.ARGB32);
            var settings = Instantiate(_doc.panelSettings);
            settings.targetTexture = _frozenRt;
            settings.clearColor = true;
            settings.colorClearValue = Color.clear;
            settings.scaleMode = PanelScaleMode.ConstantPixelSize;
            settings.scale = ppp;
            _freezeSide = new GameObject("LiveCostSpike.Freeze");
            var side = _freezeSide.AddComponent<UIDocument>();
            side.panelSettings = settings;
            var holder = new VisualElement { style = { width = size.x, height = size.y } };
            ThemeController.ApplyLook(holder, "premium", "light");
            var copy = Body(false);
            copy.style.filter = Blur();
            holder.Add(copy);
            side.rootVisualElement.Add(holder);
            yield return null;
            yield return null;
            yield return null;
            // - drawn: the side panel stops (the texture keeps the picture); the panel shows it in place of the live body
            side.enabled = false;
            body.style.visibility = Visibility.Hidden;
            var still = new Image { image = _frozenRt, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore };
            still.style.position = Position.Absolute;
            still.style.left = body.layout.x;
            still.style.top = body.layout.y;
            still.style.width = size.x;
            still.style.height = size.y;
            body.parent.Insert(body.parent.IndexOf(body) + 1, still);
        }

        // (f) the 3D mascot: its own layer, one camera into a 256 px texture shown in the panel's avatar
        private IEnumerator LoadFigure()
        {
            _figureRt = new RenderTexture(FigureRtSize, FigureRtSize, 24, RenderTextureFormat.ARGB32) { name = "LiveCostSpike.Figure" };
            _figure = new GameObject("LiveCostSpike.Figure");
            _figure.transform.position = new Vector3(0f, -1000f, 0f);
            var model = new GameObject("model");
            model.transform.SetParent(_figure.transform, false);
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", modelPath));
            var load = LoadGlb(path, model.transform);
            while (!load.IsCompleted) yield return null;
            _figureReal = load.Status == TaskStatus.RanToCompletion && load.Result;
            if (!_figureReal)
            {
                _figureNote = "stand-in capsule (" + (load.Exception?.GetBaseException().Message ?? "glb did not load") + ")";
                var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                Destroy(capsule.GetComponent<Collider>());
                capsule.transform.SetParent(model.transform, false);
                capsule.AddComponent<Animator>();
            }
            foreach (var t in _figure.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = FigureLayer;
            var anim = _figure.GetComponentInChildren<Animation>();
            if (anim != null)
            {
                string pick = null;
                foreach (AnimationState s in anim) { if (pick == null || s.name.Contains("talk")) pick = s.name; }
                if (pick != null) { anim[pick].wrapMode = WrapMode.Loop; anim.Play(pick); }
                if (_figureReal) _figureNote = "azu.glb, rigged (glTFast runtime load), legacy Animation playing '" + pick + "'";
            }
            else if (_figureReal) _figureNote = "azu.glb, no Animation component";
            // - frame the head and shoulders: the camera looks at the top of the model's bounds
            var bounds = new Bounds(_figure.transform.position, Vector3.one);
            bool first = true;
            foreach (var r in _figure.GetComponentsInChildren<Renderer>(true)) { if (first) { bounds = r.bounds; first = false; } else bounds.Encapsulate(r.bounds); }
            var camGo = new GameObject("camera");
            camGo.transform.SetParent(_figure.transform, false);
            _figureCamera = camGo.AddComponent<Camera>();
            _figureCamera.cullingMask = 1 << FigureLayer;
            _figureCamera.clearFlags = CameraClearFlags.SolidColor;
            _figureCamera.backgroundColor = new Color(0.98f, 0.93f, 0.82f, 1f);
            _figureCamera.targetTexture = _figureRt;
            _figureCamera.fieldOfView = 30f;
            var aim = bounds.center + Vector3.up * bounds.extents.y * 0.3f;
            float dist = bounds.extents.y * 0.75f / Mathf.Tan(15f * Mathf.Deg2Rad) + bounds.extents.z;
            camGo.transform.position = aim + new Vector3(0f, 0f, dist);
            camGo.transform.LookAt(aim);
            _figureCamera.nearClipPlane = Mathf.Max(0.01f, dist * 0.1f);
            _figureCamera.farClipPlane = dist * 4f;
            _figureCamera.enabled = false;
            _figure.SetActive(false);
            Debug.Log("LiveCost: figure = " + _figureNote);
        }

        // glTFast by reflection (the DevTools assembly does not reference it; the spike adds no assembly): load + instantiate
        private static async Task<bool> LoadGlb(string path, Transform parent)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("no model at " + path);
            var type = Type.GetType("GLTFast.GltfImport, glTFast") ?? throw new InvalidOperationException("glTFast not loaded");
            var settingsType = Type.GetType("GLTFast.ImportSettings, glTFast");
            object settings = Activator.CreateInstance(settingsType);
            var methodProp = settingsType.GetProperty("AnimationMethod");
            if (methodProp != null) methodProp.SetValue(settings, Enum.Parse(methodProp.PropertyType, "Legacy"));
            object import = Activator.CreateInstance(type, new object[] { null, null, null, null });
            var load = type.GetMethod("Load", new[] { typeof(string), settingsType, typeof(CancellationToken) });
            bool ok = await (Task<bool>)load.Invoke(import, new object[] { path, settings, CancellationToken.None });
            if (!ok) return false;
            var inst = type.GetMethod("InstantiateMainSceneAsync", new[] { typeof(Transform), typeof(CancellationToken) });
            return await (Task<bool>)inst.Invoke(import, new object[] { parent, CancellationToken.None });
        }

        // -------- measure and print --------

        private static ProfilerRecorder[] StartRecorders()
        {
            var handles = new List<ProfilerRecorderHandle>();
            ProfilerRecorderHandle.GetAvailable(handles);
            var recorders = new ProfilerRecorder[Counters.Length];
            for (int k = 0; k < Counters.Length; k++)
                foreach (var h in handles)
                    if (ProfilerRecorderHandle.GetDescription(h).Name == Counters[k])
                    {
                        recorders[k] = new ProfilerRecorder(h, 1, ProfilerRecorderOptions.Default);
                        recorders[k].Start();
                        break;
                    }
            for (int k = 0; k < Counters.Length; k++)
                if (!recorders[k].Valid) Debug.LogWarning("LiveCost: no counter '" + Counters[k] + "' here");
            return recorders;
        }

        private static IEnumerator Print(string file)
        {
            yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(file, shot.EncodeToPNG());
            Destroy(shot);
        }

        private static Vector4 Linear(Color c)
        {
            var l = c.linear;
            return new Vector4(l.r, l.g, l.b, c.a);
        }

        private static string Slug(string name) => name.Replace(' ', '_').ToLowerInvariant();

        private static string Num(double v) => double.IsNaN(v) ? "" : v.ToString("0.000", CultureInfo.InvariantCulture);
    }
}
