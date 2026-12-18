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
            var fails = new List<string>();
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
                            bool choiceDisc = host != null && (host.ClassListContains("ts-choice__icon") && !(host is TsAvatarButton) || host.ClassListContains("ts-ibtn__disc") && host.parent != null && host.parent.ClassListContains("ts-choice__icon"));
                            if (host != null && (host.ClassListContains("ts-switch__knob") || host.ClassListContains("ts-slider__knob") || choiceDisc))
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
                        var discs = phone.Query(className: "ts-ibtn__disc").ToList().Concat(phone.Query(className: "ts-btn").ToList())
                            .Where(d => Shown(d, phone) && d.worldBound.width >= 1f).ToList();
                        foreach (var t in phone.Query<TextElement>().ToList())
                        {
                            if (string.IsNullOrEmpty(t.text.Trim()) || !Shown(t, phone)) continue;
                            var b = t.worldBound;
                            string where = look + " " + page + " '" + t.text + "'";
                            // - a shown word squeezed to no width is a collapsed control (its letters drawn stacked over its neighbours: D1)
                            if (b.width < 1f) { fails.Add(where + " is squeezed to no width (a collapsed control)"); continue; }
                            if (!(b.xMin >= o.xMin - 0.5f && b.xMax <= o.xMax + 0.5f && b.yMin >= o.yMin - 0.5f && b.yMax <= o.yMax + 0.5f)) fails.Add(where + " lies outside its phone");
                            if (t.resolvedStyle.whiteSpace == WhiteSpace.NoWrap && t.resolvedStyle.textOverflow != TextOverflow.Ellipsis)
                            {
                                float need = t.MeasureTextSize(t.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x;
                                if (need > t.contentRect.width + 1f) fails.Add(where + " does not fit its own box on one line");
                            }
                            // - G-A §1 (cycle 3): a control never collapses below its words -- every word fits its box on one line (a
                            //   segmented squeezed in a row stacks its letters: D1, D2)
                            foreach (string word in t.text.Split(' ', '\n'))
                            {
                                if (word.Length == 0 || t.resolvedStyle.textOverflow == TextOverflow.Ellipsis) continue;
                                float w = t.MeasureTextSize(word, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x;
                                if (w > t.contentRect.width + 1f) { fails.Add(where + ": the word '" + word + "' does not fit its box (a collapsed control)"); break; }
                            }
                            // - G-A §1 (cycle 3): the drawn words never run under a disc or a button that is not their own (D24: the title under
                            //   the chevron), nor past a box that clips them (a cut word)
                            var ink = Drawn(t);
                            foreach (var d in discs)
                            {
                                if (d == t || Contains(d, t) || Contains(t, d) || SameControl(d, t)) continue;
                                var r = d.worldBound;
                                float ox = Mathf.Min(ink.xMax, r.xMax) - Mathf.Max(ink.xMin, r.xMin), oy = Mathf.Min(ink.yMax, r.yMax) - Mathf.Max(ink.yMin, r.yMin);
                                if (ox > 2f && oy > 2f) fails.Add(where + " runs under " + Name(d) + " (" + ox.ToString("0.0") + " x " + oy.ToString("0.0") + " pt)");
                            }
                            for (var e = t.parent; e != null && e != phone; e = e.parent)
                                if ((e.style.overflow == Overflow.Hidden || e.ClassListContains(ScrollView.viewportUssClassName)) && e.worldBound.width >= 1f)
                                {
                                    var c = e.worldBound;
                                    if (!(ink.xMin >= c.xMin - 1f && ink.xMax <= c.xMax + 1f && ink.yMin >= c.yMin - 1f && ink.yMax <= c.yMax + 1f))
                                        fails.Add(where + " is cut by " + Name(e));
                                }
                        }
                    }
            }
            Assert.IsEmpty(fails, "nothing clipped, collapsed or under another control:\n" + string.Join("\n", fails.Distinct()));
            foreach (string k in new[] { "ts-seg__track-volume", "ts-switch__track-volume", "ts-slider__track-volume", "control", "well-row", "nested" })
                Assert.IsTrue(seen.Contains(k), "precondition: the frames show " + k);
        }

        private static string Name(VisualElement e)
        {
            for (var x = e; x != null; x = x.parent) if (!string.IsNullOrEmpty(x.name)) return x.name + (x == e ? "" : " (" + e.GetClasses().FirstOrDefault() + ")");
            return e.GetType().Name;
        }

        private static bool Shown(VisualElement e, VisualElement phone)
        {
            for (var x = e; x != null && x != phone; x = x.parent)
                if (x.resolvedStyle.display == DisplayStyle.None || x.resolvedStyle.visibility == Visibility.Hidden || x.resolvedStyle.opacity < 0.05f) return false;
            return true;
        }

        private static bool Contains(VisualElement outer, VisualElement inner)
        {
            for (var x = inner.parent; x != null; x = x.parent) if (x == outer) return true;
            return false;
        }

        // the disc and the words of one control (an icon button's label under its disc, a button's words on its face)
        private static bool SameControl(VisualElement disc, VisualElement words)
        {
            var control = disc.ClassListContains("ts-ibtn__disc") ? disc.parent : disc;
            return control != null && Contains(control, words);
        }

        // where a text element's words are drawn: its measured width (at most its content box) at its alignment, its content box's height
        private static Rect Drawn(TextElement t)
        {
            var w = t.worldBound;
            var r = t.resolvedStyle;
            var b = new Rect(w.xMin + r.paddingLeft + r.borderLeftWidth, w.yMin + r.paddingTop + r.borderTopWidth, t.contentRect.width, t.contentRect.height);
            float need = Mathf.Min(b.width, t.MeasureTextSize(t.text, b.width, VisualElement.MeasureMode.AtMost, 0, VisualElement.MeasureMode.Undefined).x);
            var align = t.resolvedStyle.unityTextAlign;
            float x = align == TextAnchor.UpperCenter || align == TextAnchor.MiddleCenter || align == TextAnchor.LowerCenter ? b.center.x - need * 0.5f
                : align == TextAnchor.UpperRight || align == TextAnchor.MiddleRight || align == TextAnchor.LowerRight ? b.xMax - need : b.xMin;
            return new Rect(x, b.yMin, need, b.height);
        }

        // The frames for the sheets: TestEvidence/U-CL/v12/<run>/ (+ bounds.txt: each named part's box and every volume part's kind)
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_V12([Values("before", "after")] string run)
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "U-CL", "v12", run);
            System.IO.Directory.CreateDirectory(to);
            Assert.IsNotNull(ComponentGalleryV12Page.Wall(), "precondition: the V8 mock's wall photo");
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
                        // - a bar its surface paints with no body of its own (the card bar: the cradle shape on TsNavBar.Surface): that box for the
                        //   edge sheet (G-A D70)
                        foreach (var bar in phone.Query<TsNavBar>().ToList())
                        {
                            if (bar.resolvedStyle.display == DisplayStyle.None || bar.Body.worldBound.height >= 1f || bar.PaintedPath.Count == 0) continue;
                            // (the painted path's ends: its top the bar's top beside the cradle, which dips below it)
                            var ends = bar.PaintedPath.Where(c => c.Op != NavBarShapeRule.Op.Close)
                                .Select(c => c.Op == NavBarShapeRule.Op.Quad ? c.P2 : c.Op == NavBarShapeRule.Op.Cubic ? c.P3 : c.P1).ToList();
                            var s0 = bar.Surface.worldBound.position;
                            float x0 = ends.Min(v => v.x), y0 = ends.Min(v => v.y), x1 = ends.Max(v => v.x), y1 = ends.Max(v => v.y);
                            lines.AppendLine(look + " " + page + " part ts-navbar__body " + (s0.x + x0 - o.x) + " " + (s0.y + y0 - o.y) + " " + (x1 - x0) + " " + (y1 - y0) + " kind surface");
                        }
                    }
            }
            System.IO.File.WriteAllText(System.IO.Path.Combine(to, "bounds.txt"), lines.ToString());
        }
    }
}
