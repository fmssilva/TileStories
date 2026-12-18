// U-CL V12 (AT-255): the V12d demo frames (ComponentGalleryV12Page) build from the kit in the four looks -- each part its kit view and
// its volume kind (the deep well, the stack levels, the notice plate, the bar body = the panel), nothing clipped -- and print for the
// mockup | Unity sheets (plans/U-CL-V12/v12_sheets.py).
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
    public class KitV12GalleryTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private ComponentGalleryHarness _harness;

        private static readonly ComponentGalleryHarness.Page[] Frames = ComponentGalleryV12Page.Heights.Keys.ToArray();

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
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterKitV12GalleryTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        // Each frame in each look: the kit's views wear the V12d volume kinds (the segmented track in the deep well, the switch in the
        // shallow well, the slider on the track floor, the knobs and the choice discs glass controls, the item's row 1 in the well, a
        // choice card the nested surface), and every word sits inside its phone and its own box (nothing clipped)
        [UnityTest]
        public IEnumerator EveryFrame_WearsTheV12dKinds_AndNothingIsClipped()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            var kinds = new Dictionary<string, string>
            {
                ["ts-seg__track-volume"] = "well", ["ts-switch__track-volume"] = "track", ["ts-slider__track-volume"] = "track-floor",
            };
            var seen = new HashSet<string>();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                    foreach (var page in Frames)
                    {
                        _harness.Show(page, look);
                        for (int f = 0; f < 10; f++) yield return null;
                        var phone = root.Q(className: "cg-col").Children().First();
                        var o = phone.worldBound;
                        foreach (var v in phone.Query<TsVolume>().ToList())
                        {
                            foreach (var kv in kinds)
                                if (v.ClassListContains(kv.Key) && v.resolvedStyle.display == DisplayStyle.Flex)
                                {
                                    Assert.AreEqual(kv.Value, v.Kind, look + " " + page + ": " + kv.Key);
                                    Assert.Greater(v.LayerCount, 0, look + " " + page + ": " + kv.Key + " draws its layers");
                                    seen.Add(kv.Key);
                                }
                            var host = v.parent;
                            if (host != null && (host.ClassListContains("ts-switch__knob") || host.ClassListContains("ts-slider__knob") || host.ClassListContains("ts-choice__icon")))
                            {
                                Assert.AreEqual("control", v.Kind, look + " " + page + ": a knob or choice disc is a glass control");
                                seen.Add("control");
                            }
                            if (host != null && host.ClassListContains("ts-commands__floor--item")) { Assert.AreEqual("well", v.Kind, look + " " + page + ": row 1's well"); seen.Add("well-row"); }
                        }
                        foreach (var opt in phone.Query(className: "ts-choice__opt").ToList())
                        {
                            Assert.IsTrue(opt.ClassListContains("ts-surface--nested"), look + " " + page + ": a choice card is the nested surface");
                            seen.Add("nested");
                        }
                        foreach (var t in phone.Query<TextElement>().ToList())
                        {
                            if (string.IsNullOrEmpty(t.text) || t.resolvedStyle.display == DisplayStyle.None || t.resolvedStyle.visibility == Visibility.Hidden || t.worldBound.width < 1f) continue;
                            bool hidden = false;
                            for (var e = t.parent; e != null && e != phone; e = e.parent) if (e.resolvedStyle.display == DisplayStyle.None) hidden = true;
                            if (hidden) continue;
                            var b = t.worldBound;
                            string where = look + " " + page + " '" + t.text + "'";
                            Assert.IsTrue(b.xMin >= o.xMin - 0.5f && b.xMax <= o.xMax + 0.5f && b.yMin >= o.yMin - 0.5f && b.yMax <= o.yMax + 0.5f, where + " lies inside its phone");
                            if (t.resolvedStyle.whiteSpace == WhiteSpace.NoWrap && t.resolvedStyle.textOverflow != TextOverflow.Ellipsis)
                            {
                                float need = t.MeasureTextSize(t.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x;
                                Assert.LessOrEqual(need, t.contentRect.width + 1f, where + " fits its own box on one line");
                            }
                        }
                    }
            }
            foreach (string k in new[] { "ts-seg__track-volume", "ts-switch__track-volume", "ts-slider__track-volume", "control", "well-row", "nested" })
                Assert.IsTrue(seen.Contains(k), "precondition: the frames show " + k);
        }

        // The frames for the sheets: TestEvidence/U-CL/v12/<run>/ (+ bounds.txt: each named part's box and every volume part's kind)
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_V12([Values("before", "after")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "v12", run);
            System.IO.Directory.CreateDirectory(to);
            Assert.IsNotNull(ComponentGalleryV8Page.Wall(), "precondition: the V8 page's wall photo");
            string written = "";
            yield return _harness.Capture(Frames, w => written = w, null, new[] { "phone" });
            foreach (string f in written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                System.IO.File.Copy(System.IO.Path.Combine(from, f), System.IO.Path.Combine(to, f), true);
            var lines = new System.Text.StringBuilder();
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                    foreach (var page in Frames)
                    {
                        _harness.Show(page, look);
                        for (int f = 0; f < 10; f++) yield return null;
                        var phone = root.Q(className: "cg-col").Children().First();
                        var o = phone.worldBound;
                        foreach (var e in phone.Query<VisualElement>().Where(x => x.name != null && x.name.StartsWith("v12-")).ToList())
                        {
                            if (e == phone || e.resolvedStyle.display == DisplayStyle.None) continue;
                            var b = e.worldBound;
                            var volume = e.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
                            lines.AppendLine(look + " " + page + " " + e.name + " " + (b.x - o.x) + " " + (b.y - o.y) + " " + b.width + " " + b.height
                                + " kind " + (volume?.Kind ?? "-") + " layers " + (volume?.LayerCount ?? 0));
                        }
                        foreach (var v in phone.Query<VisualElement>().Where(x => x is TsVolume || x is TsRoughFrame).ToList())
                        {
                            var host = v.parent;
                            if (v is TsRoughFrame && v.resolvedStyle.display == DisplayStyle.None) continue;
                            if (host == null || host.resolvedStyle.display == DisplayStyle.None || host.worldBound.width < 1f) continue;
                            string cls = host.GetClasses().FirstOrDefault(c => c.StartsWith("ts-") && c.Contains("--")) ?? host.GetClasses().FirstOrDefault() ?? host.name;
                            var hb = host.worldBound;
                            lines.AppendLine(look + " " + page + " part " + cls + " " + (hb.x - o.x) + " " + (hb.y - o.y) + " " + hb.width + " " + hb.height + " kind " + (v is TsVolume tv ? tv.Kind : "hand"));
                        }
                    }
            }
            System.IO.File.WriteAllText(System.IO.Path.Combine(to, "bounds.txt"), lines.ToString());
        }
    }
}
