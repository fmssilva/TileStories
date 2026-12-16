// The gallery's Globals page (U-AT3a): the top bar and the Playful hand line, printed per look.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TileStories.DevTools;
using TileStories.Services;
using UnityEngine.UIElements;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Services")]
    public class GlobalsGalleryTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private ComponentGalleryHarness _harness;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Needs the Editor to load the gallery scene by path.");
#endif
            for (int i = 0; i < 60 && _harness == null; i++)
            {
                _harness = Object.FindFirstObjectByType<ComponentGalleryHarness>();
                yield return null;
            }
            Assert.IsNotNull(_harness, "the gallery scene holds ComponentGalleryHarness");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterGlobalsGalleryTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_GlobalsPage()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Globals, ComponentGalleryHarness.Page.Nav, ComponentGalleryHarness.Page.PageMarks,
                ComponentGalleryHarness.Page.States, ComponentGalleryHarness.Page.Lists, ComponentGalleryHarness.Page.MediaControls, ComponentGalleryHarness.Page.Avatar,
                ComponentGalleryHarness.Page.Hello, ComponentGalleryHarness.Page.Choose, ComponentGalleryHarness.Page.Consent, ComponentGalleryHarness.Page.Assent }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-AT3a] " + written);
        }

        // U-AT3b: the part-2 globals in their gallery pages (segmented, chips, veils, show and scan frames, icons), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Part2Pages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Globals, ComponentGalleryHarness.Page.Hello, ComponentGalleryHarness.Page.Controls,
                ComponentGalleryHarness.Page.Kit, ComponentGalleryHarness.Page.Talk, ComponentGalleryHarness.Page.Recorder, ComponentGalleryHarness.Page.Overlays,
                ComponentGalleryHarness.Page.Camera, ComponentGalleryHarness.Page.States, ComponentGalleryHarness.Page.Fields }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-AT3b] " + written);
        }

        // U-AT4: the pages that show the worst kit diffs (hand line, segmented, fields, glass, volume, top bar, contrast, type), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_KitDiffPages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Globals, ComponentGalleryHarness.Page.Kit, ComponentGalleryHarness.Page.Lists,
                ComponentGalleryHarness.Page.Fields, ComponentGalleryHarness.Page.Controls, ComponentGalleryHarness.Page.PageBars, ComponentGalleryHarness.Page.MediaControls,
                ComponentGalleryHarness.Page.DemoSettings, ComponentGalleryHarness.Page.Start, ComponentGalleryHarness.Page.PageMarks }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-AT4] " + written);
        }

        // U-CL K2: every page that shows a head (bars, globals, sheet, the four demo pages), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_HeadPages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.PageBars, ComponentGalleryHarness.Page.Globals, ComponentGalleryHarness.Page.Sheet,
                ComponentGalleryHarness.Page.Overlays, ComponentGalleryHarness.Page.DemoGallery, ComponentGalleryHarness.Page.DemoItem,
                ComponentGalleryHarness.Page.DemoGuide, ComponentGalleryHarness.Page.DemoSettings, ComponentGalleryHarness.Page.Avatar }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-CL K2] " + written);
        }

        // U-CL K3a: every gallery page (the kit's text parts live on all of them), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_EveryPage()
        {
            string written = null;
            var pages = (ComponentGalleryHarness.Page[])System.Enum.GetValues(typeof(ComponentGalleryHarness.Page));
            yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-CL K3a] " + written);
        }

        // U-CL K4: the pages on the screen frame (TsScreen, TsBackdrop, TsScroll, TsButtonStack), 4 looks x 4 formats; their neighbours on phone
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_FramePages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Start, ComponentGalleryHarness.Page.Hello, ComponentGalleryHarness.Page.Consent,
                ComponentGalleryHarness.Page.Guardian, ComponentGalleryHarness.Page.Choose, ComponentGalleryHarness.Page.Camera,
                ComponentGalleryHarness.Page.CameraOff, ComponentGalleryHarness.Page.Explore }, w => written = w, null,
                new[] { "phone", "phone_land", "tablet", "tablet_land" });
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Sheet, ComponentGalleryHarness.Page.PageBars,
                ComponentGalleryHarness.Page.DemoItem, ComponentGalleryHarness.Page.DemoGallery }, w => written += w, null, new[] { "phone" });
            Debug.Log("[U-CL K4] " + written);
        }

        // U-CL K4f: the Type options demo (Kit: no underline mark, AT-161) and the timeline lanes' date face (md-11, AT-162), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K4fPages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Kit, ComponentGalleryHarness.Page.Timeline }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-CL K4f] " + written);
        }

        // U-CL K4: the App tab's Pages templates (Sheet, Full, List, Form, AR) on the page frame, 4 looks, phone and tablet
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PageTemplates()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.TplSheet, ComponentGalleryHarness.Page.TplFull, ComponentGalleryHarness.Page.TplList,
                ComponentGalleryHarness.Page.TplForm, ComponentGalleryHarness.Page.TplAr }, w => written = w, null, new[] { "phone", "tablet" });
            Debug.Log("[U-CL K4 templates] " + written);
        }

        // U-CL K5: every page that shows a progress line, dots, a status dot or a word pill, phone, 4 looks (before / after sheets)
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K5Pages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Marks, ComponentGalleryHarness.Page.Kit, ComponentGalleryHarness.Page.Lists,
                ComponentGalleryHarness.Page.Media, ComponentGalleryHarness.Page.Nav, ComponentGalleryHarness.Page.MediaControls, ComponentGalleryHarness.Page.Timeline,
                ComponentGalleryHarness.Page.Avatar, ComponentGalleryHarness.Page.Fields }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-CL K5] " + written);
        }

        // U-CL K7: every page that shows a media part (tile, compare, frame, thumbs, transport, time bar, stops, empty state), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K7Pages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Media, ComponentGalleryHarness.Page.MediaControls, ComponentGalleryHarness.Page.Marks,
                ComponentGalleryHarness.Page.Timeline, ComponentGalleryHarness.Page.Controls, ComponentGalleryHarness.Page.States, ComponentGalleryHarness.Page.Lists,
                ComponentGalleryHarness.Page.Nav, ComponentGalleryHarness.Page.Kit, ComponentGalleryHarness.Page.Talk, ComponentGalleryHarness.Page.PageMarks,
                ComponentGalleryHarness.Page.CameraOff, ComponentGalleryHarness.Page.Globals, ComponentGalleryHarness.Page.DemoGallery,
                ComponentGalleryHarness.Page.DemoItem, ComponentGalleryHarness.Page.DemoGuide }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-CL K7] " + written);
        }

        // U-CL K8: every page that shows an icon, the time bar or an illustration (icons, marks, bars, talk, lists, camera off, Explore), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K8Pages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Kit, ComponentGalleryHarness.Page.MediaControls, ComponentGalleryHarness.Page.Marks,
                ComponentGalleryHarness.Page.Nav, ComponentGalleryHarness.Page.Talk, ComponentGalleryHarness.Page.Lists, ComponentGalleryHarness.Page.CameraOff,
                ComponentGalleryHarness.Page.Explore, ComponentGalleryHarness.Page.PageMarks, ComponentGalleryHarness.Page.States, ComponentGalleryHarness.Page.Controls,
                ComponentGalleryHarness.Page.Hello, ComponentGalleryHarness.Page.Choose, ComponentGalleryHarness.Page.DemoGuide }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-CL K8] " + written);
        }

        // U-CL K9a: the kit's tokens and look values, resolved on probes of each part, in the 4 looks, compact density and the tablet
        // format, written as JSON (TestEvidence/U-CL/K9a/<tag>.json): the before / after proof that moving them into the theme kept
        // every value (the token boards)
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K9aTokenValues()
        {
            var doc = _harness.GetComponent<UIDocument>();
            var root = doc.rootVisualElement;
            root.Clear();
            string[] tokens = K9aTokens.Names;
            var contexts = new List<(string name, string style, string mode, string[] extra)>();
            foreach (var (style, mode) in ComponentGalleryHarness.Looks) contexts.Add((style + "_" + mode, style, mode, new string[0]));
            contexts.Add(("premium_light_compact", "premium", "light", new[] { "ts-density-compact" }));
            contexts.Add(("playful_dark_compact", "playful", "dark", new[] { "ts-density-compact" }));
            contexts.Add(("premium_light_tablet", "premium", "light", ScreenFormatRule.Classes(ScreenFormatRule.Of(820, 1180, ScreenFormats.Defaults())).ToArray()));
            var probes = new List<(string ctx, string probe, VisualElement el)>();
            foreach (var c in contexts)
            {
                var col = new VisualElement();
                ThemeController.ApplyLook(col, c.style, c.mode);
                foreach (string x in c.extra) col.AddToClassList(x);
                root.Add(col);
                // - the root itself: the theme's and the kit's tokens on .ts-app (an element's customStyle holds its own, not its root's)
                probes.Add((c.name, "(root)", col));
                foreach (string probe in K9aTokens.Probes)
                {
                    VisualElement parent = col, el = null;
                    // - "a b > c": nested probes, outermost first ("|" separates the levels; "." joins classes)
                    foreach (string level in probe.Split('|'))
                    {
                        el = new VisualElement();
                        foreach (string cls in level.Split(new[] { '.' }, System.StringSplitOptions.RemoveEmptyEntries)) el.AddToClassList(cls);
                        parent.Add(el);
                        parent = el;
                    }
                    // - a fixed box: a share (translate -6 %) reads as points
                    el.style.position = Position.Absolute;
                    el.style.width = 100f;
                    el.style.height = 50f;
                    probes.Add((c.name, probe, el));
                }
            }
            for (int f = 0; f < 6; f++) yield return null;
            var sb = new System.Text.StringBuilder("{\n");
            for (int i = 0; i < probes.Count; i++)
            {
                var (ctx, probe, el) = probes[i];
                var s = el.resolvedStyle;
                sb.Append("  \"").Append(ctx).Append(" @ ").Append(probe).Append("\": {");
                sb.Append("\"scale\": \"").Append(s.scale.value).Append("\", \"rotate\": \"").Append(s.rotate.angle.value).Append(s.rotate.angle.unit)
                    .Append("\", \"translate\": \"").Append(s.translate.x).Append(' ').Append(s.translate.y).Append("\", \"opacity\": \"").Append(s.opacity)
                    .Append("\", \"margin-top\": \"").Append(s.marginTop).Append("\", \"outline-width\": \"").Append(s.unityTextOutlineWidth)
                    .Append("\", \"filter\": \"").Append(string.Join(" ", s.filter.Select(fi => fi.ToString()))).Append('"');
                foreach (string t in tokens)
                {
                    string v = el.customStyle.TryGetValue(new CustomStyleProperty<float>(t), out float n) ? n.ToString("R", System.Globalization.CultureInfo.InvariantCulture)
                        : el.customStyle.TryGetValue(new CustomStyleProperty<Color>(t), out Color col) ? col.ToString("F4")
                        : el.customStyle.TryGetValue(new CustomStyleProperty<string>(t), out string str) ? str : null;
                    if (v != null) sb.Append(", \"").Append(t).Append("\": \"").Append(v.Replace("\"", "'")).Append('"');
                }
                sb.Append(i < probes.Count - 1 ? "},\n" : "}\n");
            }
            sb.Append("}\n");
            string folder = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "K9a");
            System.IO.Directory.CreateDirectory(folder);
            string tag = System.IO.File.Exists(System.IO.Path.Combine(folder, "before.json")) ? "after" : "before";
            System.IO.File.WriteAllText(System.IO.Path.Combine(folder, tag + ".json"), sb.ToString());
            Debug.Log("[U-CL K9a] token values -> " + tag + ".json (" + probes.Count + " probes)");
            root.Clear();
        }

        // U-CL K9a (AT-190): the nav bar words' halo, per look, two bands (over a picture | off it), each light | dark, three prints:
        // halo_<look>_<before|after>.png a bar without the halo option (outside the card: no halo, after = before),
        // halo_<look>_card.png the card's bar (Halo on), halo_<look>_cardref.png the HEAD card halo set inline on a bar without the option
        // (0 1px 8px, outline 0.5px, --ts-text-halo): card = cardref -> TestEvidence/U-CL/K9a/
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K9aHalo()
        {
            var doc = _harness.GetComponent<UIDocument>();
            var shared = doc.panelSettings;
            var root = doc.rootVisualElement;
            string folder = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "K9a");
            System.IO.Directory.CreateDirectory(folder);
            string tag = System.IO.File.Exists(System.IO.Path.Combine(folder, "halo_premium_light_before.png")) ? "after" : "before";
            var settings = Object.Instantiate(shared);
            settings.scaleMode = PanelScaleMode.ConstantPixelSize;
            settings.scale = ComponentGalleryHarness.PrintScale;
            var rt = new RenderTexture(780, 520, 24, RenderTextureFormat.ARGB32);
            settings.targetTexture = rt;
            settings.clearColor = true;
            doc.panelSettings = settings;
            try
            {
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    Color halo = Color.clear;
                    foreach (string print in new[] { tag, "card", "cardref" })
                    {
                        root.Clear();
                        var col = new VisualElement();
                        col.style.flexGrow = 1f;
                        ThemeController.ApplyLook(col, style, mode);
                        root.Add(col);
                        var bars = new List<TsNavBar>();
                        foreach (bool overHero in new[] { true, false })
                        {
                            var band = new VisualElement();
                            band.style.height = 130f;
                            band.style.flexDirection = FlexDirection.Row;
                            var light = new VisualElement();
                            light.style.flexGrow = 1f;
                            light.style.backgroundColor = new Color(0.85f, 0.79f, 0.69f);
                            var dark = new VisualElement();
                            dark.style.flexGrow = 1f;
                            dark.style.backgroundColor = new Color(0.23f, 0.22f, 0.24f);
                            band.Add(light);
                            band.Add(dark);
                            var bar = new TsNavBar { Halo = print == "card" };
                            bars.Add(bar);
                            bar.style.position = Position.Absolute;
                            bar.style.left = 0f;
                            bar.style.right = 0f;
                            bar.style.bottom = 0f;
                            var items = new List<TsNavBar.ItemLook>();
                            foreach (var (words, icon, family) in new[] { ("About", "info", "about"), ("Stories", "bookOpen", "stories"), ("Media", "image", "media"), ("Listen", "music", "guides"), ("Play", "question", "play") })
                            {
                                string token = "--ts-family-" + family;
                                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = NavBarLookRule.IconToken(NavBarLookRule.IconGroup, token),
                                    ChosenToken = token, DiscInkToken = NavBarLookRule.InkOn(token) });
                            }
                            bar.Show(new TsNavBar.Look { Fill = TsNavBar.FillClear }, items);
                            bar.SetOverHero(overHero);
                            band.Add(bar);
                            col.Add(band);
                        }
                        for (int f = 0; f < 8; f++) yield return null;
                        var labels = bars[0].Query<Label>(className: "ts-navbar__label").ToList();
                        Assert.Greater(labels.Count, 0, "precondition: the bar shows its words");
                        if (print == "card")
                        {
                            halo = labels[0].resolvedStyle.unityTextOutlineColor;
                            Assert.AreEqual(0.5f, labels[0].resolvedStyle.unityTextOutlineWidth, 0.001f, "the card's bar draws the halo's close shade over a picture");
                        }
                        else Assert.AreEqual(0f, labels[0].resolvedStyle.unityTextOutlineWidth, 0.001f, "a bar without the halo option draws no halo");
                        if (print == "cardref")
                        {
                            foreach (var label in labels)
                            {
                                label.style.textShadow = new TextShadow { offset = new Vector2(0f, 1f), blurRadius = 8f, color = halo };
                                label.style.unityTextOutlineWidth = 0.5f;
                                label.style.unityTextOutlineColor = halo;
                            }
                            for (int f = 0; f < 8; f++) yield return null;
                        }
                        var before = RenderTexture.active;
                        RenderTexture.active = rt;
                        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
                        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                        tex.Apply();
                        RenderTexture.active = before;
                        System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder, "halo_" + style + "_" + mode + "_" + print + ".png"), tex.EncodeToPNG());
                        Object.Destroy(tex);
                    }
                }
            }
            finally
            {
                doc.panelSettings = shared;
                rt.Release();
                Object.Destroy(rt);
                Object.Destroy(settings);
                root.Clear();
                _harness.Build();
            }
        }
    }

    // U-CL K9a: the kit's tokens (old and new names) and the probes they are read on ("a.b|c" = c inside a.b)
    public static class K9aTokens
    {
        public static readonly string[] Names =
        {
            "--ts-chevron-breath", "--ts-chevron-face", "--ts-chevron-light-alpha", "--ts-chevron-light-face", "--ts-chevron-secondary-alpha", "--ts-chevron-stroke-bold",
            "--ts-compare-line", "--ts-demo-arc-dash", "--ts-demo-arc-gap", "--ts-demo-arc-line", "--ts-dock-grab-zone", "--ts-dock-grabber-height",
            "--ts-dock-head-gap", "--ts-dock-progress", "--ts-illustration-disc", "--ts-illustration-gap", "--ts-illustration-grid", "--ts-illustration-hole-at",
            "--ts-illustration-ring-1", "--ts-illustration-ring-1-line", "--ts-illustration-ring-2", "--ts-illustration-ring-3", "--ts-illustration-ring-line", "--ts-illustration-tile",
            "--ts-itembar-gap", "--ts-itembar-ring", "--ts-itembar-ring-gap", "--ts-itembar-swipe", "--ts-itembar-thumb", "--ts-itembar-thumb-radius",
            "--ts-itembar-thumb-step", "--ts-media-tile-wide-cover", "--ts-media-tile-wide-row", "--ts-navbar-bump-half", "--ts-navbar-cradle-gap", "--ts-navbar-disc-filled",
            "--ts-navbar-disc-icon-filled", "--ts-navbar-disc-icon-raised", "--ts-navbar-disc-stroke", "--ts-navbar-float-gap", "--ts-navbar-glass", "--ts-navbar-height-compact",
            "--ts-navbar-icon", "--ts-navbar-inset", "--ts-navbar-pad", "--ts-navbar-raised-radius", "--ts-navbar-room", "--ts-navbar-stroke",
            "--ts-navbar-stroke-bold", "--ts-point-marker", "--ts-point-marker-badge", "--ts-point-marker-badge-icon", "--ts-point-marker-badge-radius", "--ts-point-marker-badge-shift",
            "--ts-point-marker-radius", "--ts-point-marker-ring", "--ts-scroll-close-lift", "--ts-scrub-band", "--ts-scrub-clear", "--ts-segbar-knob",
            "--ts-segbar-mark", "--ts-segbar-names", "--ts-subrow-close-alpha", "--ts-subrow-close-lift", "--ts-subrow-head-halo-pull", "--ts-subrow-head-halo-room",
            "--ts-subrow-kind-gap", "--ts-subrow-kind-side", "--ts-timeline-cell", "--ts-timeline-dash-gap-step", "--ts-timeline-dash-step", "--ts-timeline-dash-width",
            "--ts-timeline-glide-ms", "--ts-timeline-marker", "--ts-timeline-now", "--ts-timeline-now-at", "--ts-timeline-rail", "--ts-timeline-rail-left",
            "--ts-timeline-ring-top", "--ts-timeline-tag", "--ts-progress-time-names", "--ts-progress-time-knob", "--ts-progress-time-mark", "--ts-stamp-tilt",
            "--stamp-tilt", "--ts-masked-motif", "--masked-motif", "--ts-type-caps", "--type-caps", "--ts-eyebrow-caps",
            "--ts-navbar-hi-grow", "--ts-panelbar-fade-from", "--ts-chevron-tab-alpha", "--ts-itembar-inset", "--ts-itembar-float-gap", "--ts-text-halo-blur",
            "--ts-text-halo-close-width", "--ts-text-halo-drop", "--ts-loader-beat", "--loader-beat", "--ts-avatar-icon-ink", "--ts-press-scale", "--ts-press-scale-avatar",
            "--ts-press-scale-soft", "--ts-press-scale-tile", "--ts-cta-scale", "--ts-cta-scale-disc", "--ts-cta-lift", "--ts-dot-beat-scale",
            "--ts-backdrop-far-scale", "--ts-tilt-celebrate", "--ts-tilt-frame", "--ts-tilt-tape", "--ts-tape-stretch", "--ts-tilt-hill",
            "--ts-tilt-tile-odd", "--ts-tilt-tile-even", "--ts-illustration-fly-x", "--ts-illustration-fly-y", "--ts-illustration-fly-turn", "--ts-illustration-ring-1-alpha",
            "--ts-illustration-ring-2-alpha", "--ts-illustration-ring-3-alpha", "--ts-media-fill-blur",
            "--chevron-face", "--chevron-secondary-alpha", "--chevron-breath", "--itembar-thumb-step", "--itembar-swipe", "--timeline-glide-ms",
            "--timeline-dash-step", "--timeline-dash-gap-step", "--timeline-dash-width", "--demo-arc-line", "--demo-arc-dash", "--demo-arc-gap",
            "--panelbar-fade-from", "--navbar-hi-grow",
        };

        public static readonly string[] Probes =
        {
            "ts-probe", "ts-navbar", "ts-style-balloons|ts-navbar", "ts-itembar",
            "ts-chevron", "ts-chevron.ts-chevron--on-tab", "ts-chevron.ts-chevron--look-bold-light", "ts-style-balloons|ts-chevron",
            "ts-timeline", "ts-timeline__now-dash", "ts-demo-arc", "ts-stamp",
            "ts-stamp.ts-stamp--got", "ts-masked", "ts-motif-arch|ts-masked", "ts-motif-cartouche|ts-masked",
            "ts-type.ts-type--eyebrow", "ts-type.ts-type--caps", "ts-panelbar", "ts-tiles",
            "ts-spinner", "ts-skeleton", "ts-avbtn__icon", "ts-btn.ts--pressed",
            "ts-btn.ts-btn--cta", "ts-ibtn.ts--pressed|ts-ibtn__disc", "ts-ibtn.ts-ibtn--cta|ts-ibtn__disc", "ts-ibtn.ts-ibtn--face-round.ts-ibtn--cta|ts-ibtn__disc",
            "ts-avbtn.ts--pressed|ts-avbtn__disc", "ts-chip.ts-chip--suggestion.ts--pressed", "ts-field.ts-field--button.ts--pressed", "ts-tile.ts--pressed",
            "ts-recon.ts--pressed", "ts-pointer.ts--pressed", "ts-celebrate__stamp", "ts-status-dot.ts-status-dot--ok.ts-status-dot--beat",
            "ts-status-dot.ts-status-dot--look.ts-status-dot--beat", "ts-mat-frame", "ts-mat-tape", "ts-hill.ts-hill--back",
            "ts-backdrop__pic.ts-backdrop__pic--far", "ts-tiles__tile.ts-tiles__tile--odd", "ts-tiles__tile.ts-tiles__tile--even", "ts-illustration__ring.ts-illustration__ring--1",
            "ts-illustration__ring.ts-illustration__ring--2", "ts-illustration__ring.ts-illustration__ring--3", "ts-illustration__flying", "ts-ibtn--face-tab|ts-ibtn__label",
            "ts-navbar.ts-navbar--over-hero.ts-navbar--fill-clear|ts-navbar__label", "ts-media__fill",
        };
    }
}
