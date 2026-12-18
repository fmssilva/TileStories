// U-CL GUIDE (AT-247): the V11 demo frames (ComponentGalleryV11Page) build from the kit in the four looks -- the Guide panel Live on its
// ground (three lights, Playful dark the five-lobe cloud) under the frost, its «live» volume and glow; the CTAs on the «cta» volume --
// and print for the mockup | Unity sheets (card, chat, CTA at t = 3 s; the motion strip at 0/6/12/18; think; Reduce Motion).
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.DevTools;
using TileStories.Services;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Services")]
    public class GuideV11GalleryTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private ComponentGalleryHarness _harness;
        private System.Func<bool> _reduced;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Needs the Editor to load the gallery scene by path.");
#endif
            _reduced = TsLight.Reduced;
            TsLight.Reduced = () => false;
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
            TsLight.Reduced = _reduced;
            ComponentGalleryV11Page.Seconds = 3f;
            ComponentGalleryV11Page.CardMood = GuideMood.Rest;
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterGuideV11GalleryTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator V11Frames_BuildFromTheKit_InEveryLook()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                bool cloud = ComponentGalleryHarness.Looks[look].style == "playful" && ComponentGalleryHarness.Looks[look].mode == "dark";
                foreach (var (page, panel) in new[] { (ComponentGalleryHarness.Page.DemoV11Card, "v11-guide"), (ComponentGalleryHarness.Page.DemoV11Chat, "v11-chat-guide") })
                {
                    _harness.Show(page, look);
                    for (int f = 0; f < 8; f++) yield return null;
                    var p = root.Q(panel);
                    Assert.IsNotNull(p, panel);
                    Assert.IsTrue(p.ClassListContains(TsLight.LiveClass), panel + " is Live");
                    var ground = p.hierarchy.Children().OfType<TsLiveGround>().FirstOrDefault();
                    Assert.IsNotNull(ground, panel + ": its ground");
                    Assert.AreEqual(cloud ? LiveGroundRule.Cloud : LiveGroundRule.Lights, ground.Form, panel + ": lights, Playful dark the cloud");
                    Assert.AreEqual(cloud ? 5 : 3, ground.Blobs.Count, panel + ": the blobs");
                    Assert.Greater(ground.Q(className: TsLiveGround.FrostClass).resolvedStyle.backgroundColor.a, 0.3f, panel + ": the frost");
                    var volume = p.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
                    Assert.AreEqual("live", volume?.Kind, panel + ": the «live» volume");
                    Assert.Less(p.hierarchy.IndexOf(ground), p.hierarchy.IndexOf(volume), panel + ": the ground under the decor (its rim over it)");
                    Assert.Greater(volume.LayerCount, 0, panel + ": its rim and drop layers");
                    // - the fold (AT-247, V11): no message drawn half under the context; the newest stays
                    var thread = p.Q("guide-panel-thread"); // GuidePanelView.ThreadName (the Guide assembly is not this one's)
                    var bubbles = thread?.Children().ToList() ?? new List<VisualElement>();
                    foreach (var b in bubbles)
                        if (b.resolvedStyle.visibility == Visibility.Visible)
                            Assert.GreaterOrEqual(b.layout.yMin, -0.5f, panel + ": a message cut by the fold is drawn (" + b.layout + ")");
                    if (bubbles.Count > 0) Assert.AreEqual(Visibility.Visible, bubbles[bubbles.Count - 1].resolvedStyle.visibility, panel + ": the newest message shown");
                    if (page == ComponentGalleryHarness.Page.DemoV11Card)
                    {
                        // - the plate holds its three lines inside its inset (V11: 84 pt; it grows where the look's type steps run taller than the mock's)
                        var plate = root.Q("v11-plate");
                        var last = plate.Children().OfType<TsText>().Last();
                        Assert.LessOrEqual(last.worldBound.yMax, plate.worldBound.yMax - plate.resolvedStyle.paddingBottom + 0.5f, "the plate's last line inside its inset (" + last.worldBound + " in " + plate.worldBound + ")");
                    }
                }
                _harness.Show(ComponentGalleryHarness.Page.DemoV11Cta, look);
                for (int f = 0; f < 20; f++) yield return null;
                var button = root.Q<TsButton>("v11-cta-button");
                var cta = button.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
                Assert.AreEqual("cta", cta?.Kind, "the lit text button's «cta» volume");
                bool playful = ComponentGalleryHarness.Looks[look].style == "playful";
                Assert.AreEqual(playful, cta.LayerCount <= 2, "Premium: the gold graded rim; Playful: its drop alone");
            }
        }

        // AT-254: the glints' option prints (today, A recommended, B) on the V11 card and chat pages in every look, laid in memory and
        // restored (ComponentGalleryStudy.Run): TestEvidence/U-CL/guide/glint/<family><key>_<page>_<look>_camera.png
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_GlintOptions()
        {
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "guide", "glint");
            var plan = ComponentGalleryGlintStudy.Plan();
            Assert.AreEqual(3 * 2, plan.Count, "precondition: today, A, B on the card and chat pages");
            var write = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("TileStories.Editor.ThemeUssGenerator")).FirstOrDefault(t => t != null)
                ?.GetMethod("Write", new[] { typeof(ThemeAsset) });
            Assert.IsNotNull(write, "precondition: the theme sheet's writer");
            yield return ComponentGalleryStudy.Run(_harness, ThemeController.Load(ThemeController.DefaultThemeKey), plan, a => (string)write.Invoke(null, new object[] { a }), to);
            for (int f = 0; f < 3; f++) yield return null;
            Debug.Log("[U-CL GUIDE] glint options: " + _harness.Study.Done);
            Assert.AreEqual(plan.Count * 4, _harness.Study.Done.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length, "every option printed in its 4 looks");
        }

        // The frames for the sheets: TestEvidence/U-CL/guide/v11/<run>/ (+ bounds.txt: each named part's box in the frame)
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_V11([Values("before", "after")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "guide", "v11", run);
            System.IO.Directory.CreateDirectory(to);
            Assert.IsNotNull(ComponentGalleryV8Page.Wall(), "precondition: the V8 page's wall photo");
            var pages = new[] { ComponentGalleryHarness.Page.DemoV11Card, ComponentGalleryHarness.Page.DemoV11Chat, ComponentGalleryHarness.Page.DemoV11Cta };
            string written = "";
            yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" });
            Copy(from, to, written, "");
            foreach (float t in new[] { 0f, 6f, 12f, 18f })
            {
                ComponentGalleryV11Page.Seconds = t;
                yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.DemoV11Card }, w => written = w, null, new[] { "phone" });
                Copy(from, to, written, "_t" + t);
            }
            ComponentGalleryV11Page.Seconds = 3f;
            ComponentGalleryV11Page.CardMood = GuideMood.Think;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.DemoV11Card }, w => written = w, null, new[] { "phone" });
            Copy(from, to, written, "_think");
            ComponentGalleryV11Page.CardMood = GuideMood.Rest;
            TsLight.Reduced = () => true;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.DemoV11Card }, w => written = w, null, new[] { "phone" });
            Copy(from, to, written, "_reduce");
            TsLight.Reduced = () => false;

            var lines = new System.Text.StringBuilder();
            var named = new[]
            {
                (ComponentGalleryHarness.Page.DemoV11Card, "v11-card", new[] { "v11-plate", "v11-guide", "guide-panel-avatar", "guide-panel-line", "guide-panel-try", "guide-panel-chips", "guide-panel-ask", "v11-see-as", "v11-chips", "v11-cardbar" }),
                (ComponentGalleryHarness.Page.DemoV11Chat, "v11-chat", new[] { "v11-search-row", "v11-chat-guide", "guide-panel-avatar", "guide-panel-line", "guide-panel-context", "guide-panel-thread", "guide-panel-chips", "guide-panel-ask", "v11-mainbar" }),
                (ComponentGalleryHarness.Page.DemoV11Cta, "v11-cta", new[] { "v11-avatar", "v11-cta-button", "v11-cta-cardbar", "v11-cta-mainbar" }),
            };
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                    foreach (var (page, phone, names) in named)
                    {
                        _harness.Show(page, look);
                        for (int f = 0; f < 10; f++) yield return null;
                        var o = root.Q(phone).worldBound;
                        foreach (string n in names)
                        {
                            var e = root.Q(phone).Q(n);
                            if (e == null) { lines.AppendLine(look + " " + phone + " " + n + " missing"); continue; }
                            var bar = e as TsNavBar ?? e.Q<TsNavBar>();
                            // - a bar's body: its raised disc's room (28 pt) above it; the world bar draws no Body of its own
                            var b = bar == null ? e.worldBound : bar.Body.worldBound.width > 0f ? bar.Body.worldBound
                                : new Rect(bar.worldBound.x, bar.worldBound.y + 28f, bar.worldBound.width, bar.worldBound.height - 28f);
                            var volume = e.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
                            lines.AppendLine(look + " " + phone + " " + n + " " + (b.x - o.x) + " " + (b.y - o.y) + " " + b.width + " " + b.height
                                + " kind " + (volume?.Kind ?? "-") + " layers " + (volume?.LayerCount ?? 0) + " shown " + (e.resolvedStyle.display == DisplayStyle.Flex));
                        }
                        // - every part that wears a volume (AT-257's edge proof): its first kit class, its box, its volume kind
                        foreach (var v in root.Q(phone).Query<VisualElement>().Where(x => x is TsVolume || x is TsRoughFrame).ToList())
                        {
                            var host = v.parent;
                            if (v is TsRoughFrame && v.resolvedStyle.display == DisplayStyle.None) continue;
                            if (host == null || host.resolvedStyle.display == DisplayStyle.None || host.worldBound.width < 1f) continue;
                            string cls = host.GetClasses().FirstOrDefault(c => c.StartsWith("ts-") && c.Contains("--")) ?? host.GetClasses().FirstOrDefault() ?? host.name;
                            var hb = host.worldBound;
                            lines.AppendLine(look + " " + phone + " part " + cls + " " + (hb.x - o.x) + " " + (hb.y - o.y) + " " + hb.width + " " + hb.height + " kind " + (v is TsVolume tv ? tv.Kind : "hand"));
                        }
                        var live = root.Q(phone).Query<VisualElement>(className: TsLight.LiveClass).ToList();
                        foreach (var l in live)
                            lines.AppendLine(look + " " + phone + " live " + l.name + " head " + (TsLight.Of(l).LiveLayers.FirstOrDefault(x => x.Lights?.parent == l)?.Head ?? -1f));
                    }
            }
            System.IO.File.WriteAllText(System.IO.Path.Combine(to, "bounds.txt"), lines.ToString());
        }

        private static void Copy(string from, string to, string written, string suffix)
        {
            foreach (string f in written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                System.IO.File.Copy(System.IO.Path.Combine(from, f), System.IO.Path.Combine(to, System.IO.Path.GetFileNameWithoutExtension(f) + suffix + ".png"), true);
        }
    }
}
