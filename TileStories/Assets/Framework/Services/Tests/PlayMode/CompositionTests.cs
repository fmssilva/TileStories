// Composition proof on the demo pages and Media prints (U-CL-PROP-MEDIA).
// Top bars are TsTopBar, taps live in kit controls, kit buttons wear the glass.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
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
    public class CompositionTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        public static readonly string[] Controls = { "TsButton", "TsIconButton", "TsAvatarButton", "TsChip", "TsChipRow", "TsSegmented", "TsSlider", "TsSwitch", "TsField", "TsListRow", "TsOpenRow", "TsMediaTile", "TsPictureLink", "TsPressable", "TsChevron", "TsPointMarker" };
        public static readonly string[] Gestures = { "TsItemBar", "TsTimeline", "TsCompare", "TsSheet", "TsGrabber", "TsNavBar", "TsTopBar", "TsPanelBar", "TsFilterPanel", "TsTransport", "TsMini", "TsCommandRows", "TsVoiceRecorder", "TsMediaGrid", "TsScroll", "TsProgress", "EdgeIndicatorView", "TsMiniPlan", "TsChoice", "TsBubble", "TsNotice", "TsTextPanel", "TsMaskedImage", "TsDots", "TsPlaceFloat" };
        public static readonly string[] Buttons = { "TsButton", "TsIconButton", "TsAvatarButton", "TsChip", "TsSegmented" };
        private static readonly long[] Taps = { EventBase<ClickEvent>.TypeId(), EventBase<PointerDownEvent>.TypeId(), EventBase<PointerUpEvent>.TypeId() };
        private static readonly FieldInfo Registry = typeof(CallbackEventHandler).GetField("m_CallbackRegistry", BindingFlags.Instance | BindingFlags.NonPublic);
        private ComponentGalleryHarness _harness;

        public sealed class Finding
        {
            public string Page, Look, Rule, What;
        }

        public sealed class PageTree
        {
            public string Page;
            public List<string> Composites = new();
            public Dictionary<string, SortedSet<string>> Parts = new();
            public int TopBars;
        }

        public static readonly List<Finding> Clients = new();
        public static readonly Dictionary<string, string> Known = new()
        {
            ["(b) tap outside a kit control | VisualElement .ts-item-page__stage"] = "Kit: the item skeleton's stage touch shows full view's commands again (TsItemPage, U-KIT-ITEM)",
            ["(b) tap outside a kit control | VisualElement .ts-stage"] = "Media: the pieces' point taps, orbit and look-around on the kit stage slot; proposal: TsMediaFrame owns the gestures",
            ["(b) tap outside a kit control | TsPanel .ts-panel .ts-panel--glass .ts-surface in .ts-item-page__column"] = "Kit: the item panel drags and taps on its whole face (TsItemPanel's SheetMotion, U-KIT-ITEM)",
            ["(b) tap outside a kit control | VisualElement .ts-point-list__entry"] = "Kit: the point rows' open/close tap (TsPointList, U-KIT-ITEM)",
            ["(b) tap outside a kit control | TsText .unity-text-element .unity-label .ts-type in .ts-item-panel__section"] = "Media: transcript lines seek on tap; proposal: a kit read-along list (TsReadAlong lines)",
            ["(b) tap outside a kit control | TsText .unity-text-element .unity-label .ts-type in .guide-panel__head-words"] = "Guide domain: the head words open the panel; its round",
            ["(b) tap outside a kit control | TsPanel .ts-panel .ts-panel--glass .ts-surface in .ts-point-list"] = "Kit: the open point's card closes on tap (TsPointList, U-KIT-ITEM)",
            ["(b) tap outside a kit control | VisualElement .unity-scroll-view__content-container .unity-scroll-view__content-container--horizontal .card-"] = "Card domain: the card's picture tracks (a ScrollView of its own); proposal: TsScroll strip, in the Card round",
            ["(b) tap outside a kit control | UIDocumentRootElement"] = "AppShell: the app root's own tap (close what floats); not a control",
            ["(b) tap outside a kit control | VisualElement .poi-card"] = "Card domain: the card's handle and header drag/tap; proposal: TsSheet's grabber and head",
            ["(b) tap outside a kit control | VisualElement .ts-timeline__event .card-tap"] = "Card domain: a timeline event's open tap (card-tap on TsTimeline's event box); proposal: TsTimeline owns the event tap, in the Card round",
            ["(b) tap outside a kit control | VisualElement .card-"] = "Card domain: the card blocks' own taps (card-tap); proposal: TsListRow / TsPressable per block, in the Card round",
            ["(b) tap outside a kit control | Button .unity-text-element .unity-button .card-"] = "Card domain: Unity Buttons in story/quiz navs; proposal: TsButton, in the Card round",
        };

        private static string Sig(Finding f) => System.Text.RegularExpressions.Regex.Replace(f.Rule + " | " + f.What, @" #[^ ]+", "");

        private static bool IsKnown(Finding f) => Known.Keys.Any(k => Sig(f).StartsWith(k));
        public static readonly Dictionary<string, PageTree> ClientTrees = new();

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
                _harness = UnityEngine.Object.FindFirstObjectByType<ComponentGalleryHarness>();
                yield return null;
            }
            Assert.IsNotNull(_harness, "the gallery scene holds ComponentGalleryHarness");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterCompositionTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator EveryDemoPage_TopBarsAreTsTopBar_TapsAreKitControls_ButtonsWearTheGlass()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            var found = new List<Finding>();
            var trees = new Dictionary<string, PageTree>();
            var pages = Enum.GetValues(typeof(ComponentGalleryHarness.Page)).Cast<ComponentGalleryHarness.Page>().Where(p => p.ToString().StartsWith("Demo")).ToList();
            foreach (var page in pages)
                for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                {
                    _harness.Show(page, look);
                    for (int f = 0; f < 4; f++) yield return null;
                    string lookName = ComponentGalleryHarness.Looks[look].style + "_" + ComponentGalleryHarness.Looks[look].mode;
                    found.AddRange(Check(root, page.ToString(), lookName, look == 0 ? trees : null));
                }
            Write(found, trees, "composition_apptab.md", "the App tab's demo pages");
            found = found.Where(f => !IsKnown(f)).ToList();
            Assert.IsEmpty(found, found.Count + " composition findings (composition_apptab.md):\n" + string.Join("\n", found.Select(f => f.Page + " " + f.Rule + ": " + f.What).Distinct().Take(40)));
        }

        [Test]
        public void TheTapProbe_SeesAClickHandler()
        {
            var tapped = new VisualElement();
            tapped.RegisterCallback<ClickEvent>(_ => { });
            Assert.IsTrue(HasTap(tapped), "a click handler is seen");
            Assert.IsFalse(HasTap(new VisualElement()), "a bare element has none");
        }

        [Test]
        public void TheMediaPrints_HoldNoNewComposition()
        {
            string md = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-CL-PROP-MEDIA", "composition.md");
            Assume.That(File.Exists(md), "the Media prints wrote composition.md (run the Prints_PropMedia* fixtures first)");
            string sigs = Path.ChangeExtension(md, ".sigs.txt");
            Assume.That(File.Exists(sigs), "the Media prints wrote their finding list");
            var fresh = File.ReadAllLines(sigs).Where(l => l.Length > 0 && !Known.Keys.Any(l.StartsWith)).Distinct().ToList();
            Assert.IsEmpty(fresh, fresh.Count + " new composition findings on the Media pages (composition.md):\n" + string.Join("\n", fresh.Take(20)));
        }

        public static List<Finding> Client(VisualElement root, string page, string look)
        {
            Clients.RemoveAll(f => f.Page == page && f.Look == look);
            var found = Check(root, page, look, look == "premium_light" ? ClientTrees : null);
            Clients.AddRange(found);
            Write(Clients, ClientTrees, "composition.md", "the Media pages (prints)");
            return found;
        }

        public static List<Finding> Check(VisualElement root, string page, string look, Dictionary<string, PageTree> trees)
        {
            var found = new List<Finding>();
            var all = root.Query<VisualElement>().ToList().Where(Shown).ToList();
            foreach (var e in all)
            {
                string type = e.GetType().Name;
                if (type != "TsTopBar" && !Inside(e, "TsTopBar") && e.GetClasses().Any(c => c.Contains("topbar") || c.Contains("top-bar")) && !e.GetClasses().Any(c => c.StartsWith("ts-")))
                    found.Add(new Finding { Page = page, Look = look, Rule = "(a) top bar not TsTopBar", What = Name(e) });
                if (HasTap(e) && !Kit(e))
                    found.Add(new Finding { Page = page, Look = look, Rule = "(b) tap outside a kit control", What = Name(e) });
            }
            var faces = new List<OneGlassCensusTests.Face>();
            var asset = Resources.Load<ThemeAsset>("TileStories/Themes/Theme.default");
            if (asset != null)
            {
                var names = OneGlassCensusTests.ColourNames(asset);
                foreach (var b in all.Where(e => Buttons.Contains(e.GetType().Name)))
                    OneGlassCensusTests.Census(b, page, look, names, faces);
                foreach (var f in faces.Where(f => f.Verdict != "glass" && !f.Verdict.StartsWith("solid (approved") && !f.Verdict.StartsWith("signal")))
                    found.Add(new Finding { Page = page, Look = look, Rule = "(c) button face not the glass", What = f.Owner + " ." + f.Classes + " #" + ColorUtility.ToHtmlStringRGBA(f.Colour) + " [" + f.Tokens + "]" });
            }
            if (trees != null)
            {
                var tree = new PageTree { Page = page, TopBars = all.Count(e => e is TsTopBar) };
                foreach (var e in all.Where(e => IsKit(e) && !Ancestors(e).Any(IsKit) && e.GetType().Name != "TsText" && e.GetType().Name != "TsIcon"))
                {
                    string t = e.GetType().Name;
                    if (!tree.Parts.ContainsKey(t)) { tree.Composites.Add(t); tree.Parts[t] = new SortedSet<string>(); }
                    foreach (var p in e.Query<VisualElement>().ToList().Where(x => x != e && IsKit(x))) tree.Parts[t].Add(p.GetType().Name);
                }
                trees[page] = tree;
            }
            return found.GroupBy(f => f.Rule + f.What).Select(g => g.First()).ToList();
        }

        private static bool IsKit(VisualElement e) => (e.GetType().Namespace ?? "") == "TileStories.Services" && e.GetType().Name.StartsWith("Ts");

        private static IEnumerable<VisualElement> Ancestors(VisualElement e)
        {
            for (var p = e.parent; p != null; p = p.parent) yield return p;
        }

        private static bool Inside(VisualElement e, string type) => Ancestors(e).Any(p => p.GetType().Name == type);

        private static bool Kit(VisualElement e)
        {
            foreach (var p in new[] { e }.Concat(Ancestors(e)))
            {
                string t = p.GetType().Name;
                if (Controls.Contains(t) || Gestures.Contains(t)) return true;
                var ns = p.GetType().Namespace ?? "";
                if (ns.StartsWith("UnityEngine") && p.GetType() != typeof(VisualElement) && !(p is TextElement) && !(p is Image) && !(p is TemplateContainer)) return true;
                if (Client(p) && !IsKit(p)) return false;
                if (p == e && Client(p)) return false;
            }
            return true;
        }

        private static bool Client(VisualElement e) => e.GetClasses().Any(c => !c.StartsWith("ts-") && !c.StartsWith("unity-"));

        private static bool HasTap(VisualElement e)
        {
            var reg = Registry?.GetValue(e);
            if (reg == null) return false;
            foreach (string list in new[] { "m_TrickleDownCallbacks", "m_BubbleUpCallbacks" })
            {
                var dyn = reg.GetType().GetField(list, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(reg);
                var cbs = dyn?.GetType().GetField("m_Callbacks", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(dyn);
                if (cbs == null) continue;
                var arr = cbs.GetType().GetField("m_Array", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(cbs) as Array;
                int n = (int)(cbs.GetType().GetField("m_Count", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(cbs) ?? 0);
                for (int i = 0; arr != null && i < n && i < arr.Length; i++)
                {
                    var f = arr.GetValue(i);
                    var id = f?.GetType().GetField("eventTypeId", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                    if (id != null && Taps.Contains((long)id.GetValue(f))) return true;
                }
            }
            return false;
        }

        private static bool Shown(VisualElement e)
        {
            if (e.worldBound.width < 1f || e.worldBound.height < 1f || !e.visible) return false;
            for (var p = e; p != null; p = p.parent)
                if (p.resolvedStyle.display == DisplayStyle.None || p.resolvedStyle.opacity < 0.01f) return false;
            return true;
        }

        private static string Name(VisualElement e)
        {
            var host = Ancestors(e).FirstOrDefault(p => p.GetClasses().Any(c => !c.StartsWith("unity-")));
            return e.GetType().Name + (string.IsNullOrEmpty(e.name) ? "" : " #" + e.name) + " ." + string.Join(" .", e.GetClasses().Take(3)) + (host != null ? " in ." + host.GetClasses().First(c => !c.StartsWith("unity-")) : "");
        }

        private static void Write(List<Finding> found, Dictionary<string, PageTree> trees, string file, string where)
        {
            var sb = new StringBuilder("# Composition: " + where + "\n\nTree per page (premium light): page → its largest kit composites → their kit parts. Rules: (a) every top bar is TsTopBar, (b) every tap lives in a kit control or kit gesture owner, (c) every kit button face is the glass or an approved state solid.\n\n");
            sb.Append("## Findings: " + found.Count(f => !IsKnown(f)) + " new, " + found.Count(IsKnown) + " known (allowance with owner and proposal)\n\n| page | rule | element | looks | known: owner, proposal |\n|---|---|---|---|---|\n");
            foreach (var g in found.GroupBy(f => f.Page + "|" + f.Rule + "|" + f.What).OrderBy(g => g.Key))
                sb.Append("| " + g.First().Page + " | " + g.First().Rule + " | " + g.First().What + " | " + string.Join(" ", g.Select(f => f.Look).Distinct()) + " | " + (IsKnown(g.First()) ? Known.First(k => Sig(g.First()).StartsWith(k.Key)).Value : "**new**") + " |\n");
            sb.Append("\n## Trees\n\n| page | top bars | composite → kit parts |\n|---|---|---|\n");
            foreach (var t in trees.Values.OrderBy(t => t.Page))
                sb.Append("| " + t.Page + " | " + t.TopBars + " | " + string.Join("<br>", t.Composites.Select(c => c + (t.Parts[c].Count > 0 ? " → " + string.Join(", ", t.Parts[c].Where(p => p != "TsText" && p != "TsIcon" && p != "TsVolume" && p != "TsGlint" && p != "TsRoughFrame" && p != "TsHalo")) : ""))) + " |\n");
            string dir = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-CL-PROP-MEDIA");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, file), sb.ToString());
            File.WriteAllLines(Path.Combine(dir, Path.ChangeExtension(file, ".sigs.txt")), found.Select(Sig).Distinct());
        }
    }
}
