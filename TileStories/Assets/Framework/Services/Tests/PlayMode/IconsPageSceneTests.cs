// The Icons page: every function, bold only on chosen, its prints.
// U-ICONS-PRINTS: the page in four looks and a Premium stroke option sheet (test-only IconStrokeOptions.uss), Explicit.
// U-ICONS-CARD: the card's new functions beside their family and every card word's icon, four looks, Explicit.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.DevTools;
using TileStories.Services;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Services")]
    public class IconsPageSceneTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private const string Round = "U-ICONS-PRINTS";
        private const string StrokeSheet = "Assets/Framework/Services/Tests/PlayMode/IconStrokeOptions.uss";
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
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterIconsPageSceneTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator TheIconsPage_ShowsEveryFunction_NormalAndBold_ItsPairAndItsLoop()
        {
            _harness.Show(ComponentGalleryHarness.Page.Icons, 0);
            for (int i = 0; i < 5; i++) yield return null;
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            foreach (var fn in TsIcons.All)
            {
                var row = root.Q(name: "fn-" + fn.Id);
                Assert.IsNotNull(row, fn.Id + ": a row");
                var icons = row.Query<TsIcon>().ToList();
                Assert.AreEqual((false, true), (icons[0].Bold, icons[1].Bold), fn.Id + ": normal, then bold");
                Assert.AreEqual(icons[0].Drawn, icons[1].Drawn, fn.Id + ": one drawing for both weights");
                Assert.Greater(icons[1].Stroke, icons[0].Stroke, fn.Id + ": the bold line is thicker");
                if (fn.Pair != IconPair.None) Assert.AreEqual(fn.PairDrawing, icons[2].Drawn, fn.Id + ": its pair");
                if (fn.Frames.HasValue) Assert.IsInstanceOf<TsAnimatedIcon>(icons[3], fn.Id + ": its loop");
                Assert.Greater(icons[0].worldBound.width, 0f, fn.Id + ": laid out");
            }
            foreach (string id in CardFunctions)
                Assert.IsNotNull(root.Q(name: "fn-" + id), id + ": the card's function has its row");
            var wall = root.Q(name: "fn-" + TsIcons.OnTheWall).Q<TsAnimatedIcon>();
            var seen = new System.Collections.Generic.HashSet<int>();
            for (float end = Time.realtimeSinceStartup + AnimatedIconRule.OnTheWall.Cycle * 2f; Time.realtimeSinceStartup < end && seen.Count < 2;)
            {
                seen.Add(wall.Frame);
                yield return null;
            }
            Assert.GreaterOrEqual(seen.Count, 2, "the loop moves");
            var disabledChosen = root.Q<TsIconButton>("disc-disabled-and-chosen");
            Assert.IsNotNull(disabledChosen, "the disc states hold disabled + chosen");
            Assert.IsFalse(disabledChosen.enabledSelf);
            Assert.IsTrue(root.Q<TsIconButton>("disc-chosen").Glyph.Bold && !root.Q<TsIconButton>("disc-normal").Glyph.Bold, "bold only on chosen");
            Assert.AreEqual(TsIcons.Symbols.Count, root.Q("symbols").Query<TsIcon>().ToList().Count, "every line symbol");
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_Icons_FourLooks()
        {
            string from = System.IO.Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", Round, "raw");
            System.IO.Directory.CreateDirectory(to);
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Icons }, null, null, new[] { "phone" });
            foreach (var (style, mode) in ComponentGalleryHarness.Looks)
            {
                string stem = "icons_" + style + "_" + mode + "_phone.png";
                System.IO.File.Copy(System.IO.Path.Combine(from, stem), System.IO.Path.Combine(to, stem), true);
            }
        }

        private static readonly string[] CardFunctions =
        {
            TsIcons.Time, TsIcons.Accessibility, TsIcons.Tickets, TsIcons.Light, TsIcons.JumpTo, TsIcons.Grid, TsIcons.Timeline, TsIcons.Chat, TsIcons.Chart,
        };

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_CardIcons_FourLooks()
        {
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-ICONS-CARD", "raw");
            System.IO.Directory.CreateDirectory(to);
            try
            {
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    yield return Shoot(_harness, () => NewBesideFamily(style, mode), 390, 560, 2f, System.IO.Path.Combine(to, "icons_new_" + style + "_" + mode + ".png"));
                    foreach (string id in CardFunctions)
                        Assert.Greater(_harness.GetComponent<UIDocument>().rootVisualElement.Q("new-" + id).Q<TsIcon>().worldBound.width, 0f, id + ": drawn");
                    yield return Shoot(_harness, () => CardWords(style, mode), 390, 560, 2f, System.IO.Path.Combine(to, "card_icons_" + style + "_" + mode + ".png"));
                    foreach (string word in CardIconKeys.All)
                    {
                        var glyph = CardIconKeys.GlyphOf(_harness.GetComponent<UIDocument>().rootVisualElement.Q("word-" + word));
                        Assert.IsTrue(TsIcons.IsFunction(glyph.Function) && glyph.Drawn.Length > 0, word + ": a function, drawn");
                    }
                }
            }
            finally
            {
                _harness.Show(ComponentGalleryHarness.Page.Icons, -1);
            }
        }

        private static VisualElement Column(string style, string mode, string title)
        {
            var col = new VisualElement();
            col.AddToClassList("cg-col");
            col.AddToClassList("cg-col--full");
            ThemeController.ApplyLook(col, style, mode);
            col.style.paddingLeft = 12f;
            col.style.paddingTop = 8f;
            col.Add(new TsText(style + " " + mode + ": " + title, "caption"));
            return col;
        }

        private static TsIcon At20(string id, bool bold = false)
        {
            var icon = new TsIcon(id) { Bold = bold };
            icon.style.width = 20f;
            icon.style.height = 20f;
            icon.style.marginRight = 10f;
            return icon;
        }

        private static VisualElement NewBesideFamily(string style, string mode)
        {
            var col = Column(style, mode, "two family neighbours | NEW normal, bold (20 pt)");
            foreach (string id in CardFunctions)
            {
                var fn = TsIcons.Of(id);
                var row = new VisualElement { name = "new-" + id };
                row.style.flexDirection = FlexDirection.Row;
                row.style.alignItems = Align.Center;
                row.style.height = 52f;
                foreach (var near in TsIcons.All.Where(f => f.Family == fn.Family && !CardFunctions.Contains(f.Id)).Take(2)) row.Add(At20(near.Id));
                var bar = new TsText("|", "caption");
                bar.style.marginRight = 12f;
                row.Add(bar);
                row.Add(At20(id));
                row.Add(At20(id, true));
                row.Add(new TsText("NEW " + id + " · " + fn.Family, "caption"));
                col.Add(row);
            }
            return col;
        }

        private static VisualElement CardWords(string style, string mode)
        {
            var col = Column(style, mode, "every card word -> its kit function (20 pt)");
            VisualElement line = null;
            for (int i = 0; i < CardIconKeys.All.Count; i++)
            {
                if (i % 3 == 0)
                {
                    line = new VisualElement();
                    line.style.flexDirection = FlexDirection.Row;
                    line.style.height = 52f;
                    col.Add(line);
                }
                string word = CardIconKeys.All[i];
                var cell = new VisualElement { name = "word-" + word };
                cell.style.width = 122f;
                cell.style.flexDirection = FlexDirection.Row;
                cell.style.alignItems = Align.Center;
                var slot = CardIconKeys.Slot();
                CardIconKeys.Set(slot, word);
                var glyph = CardIconKeys.GlyphOf(slot);
                glyph.style.width = 20f;
                glyph.style.height = 20f;
                slot.style.marginRight = 6f;
                cell.Add(slot);
                var words = new VisualElement();
                words.Add(new TsText(word.Replace("_", " "), "caption"));
                words.Add(new TsText(glyph.Function, "small"));
                cell.Add(words);
                line.Add(cell);
            }
            return col;
        }

        private static readonly (string cls, float stroke, string words)[] StrokeOptions =
            { ("", 2f, "A  2 px (today)"), ("so-150", 1.5f, "B  1.5 px"), ("so-125", 1.25f, "C  1.25 px"), ("so-100", 1f, "D  1 px") };

        private static readonly string[] KeyIcons =
        {
            TsIcons.Search, TsIcons.Close, TsIcons.Back, TsIcons.Play, TsIcons.About, TsIcons.Media,
            TsIcons.Story, TsIcons.Map, TsIcons.Share, TsIcons.Settings, TsIcons.Ar, TsIcons.Language,
        };

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_PremiumStrokeOptions()
        {
#if UNITY_EDITOR
            var options = AssetDatabase.LoadAssetAtPath<StyleSheet>(StrokeSheet);
#else
            StyleSheet options = null;
#endif
            Assert.IsNotNull(options, "the test-only stroke sheet loads");
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", Round, "raw");
            System.IO.Directory.CreateDirectory(to);
            try
            {
                foreach (string mode in new[] { "light", "dark" })
                {
                    yield return Shoot(_harness, () => StrokeColumn(mode, options, true), 390, 1400, 2f, System.IO.Path.Combine(to, "stroke_premium_" + mode + ".png"));
                    var col = _harness.GetComponent<UIDocument>().rootVisualElement.Q("stroke-column");
                    for (int i = 0; i < StrokeOptions.Length; i++)
                    {
                        var block = col.Q("option-" + i);
                        var icon = block.Q<TsIconButton>().Glyph;
                        Debug.Log("[U-ICONS-PRINTS] " + mode + " " + StrokeOptions[i].words + ": icon " + icon.worldBound.size + " stroke " + icon.Stroke
                            + " disc " + block.Q<TsIconButton>().worldBound.size + " bar icon stroke " + block.Q<TsNavBar>().Query<TsIcon>().First().Stroke);
                        Assert.AreEqual(StrokeOptions[i].stroke, icon.Stroke, 0.01f, StrokeOptions[i].words + ": the key icons draw at the option's line");
                        Assert.AreEqual(24f, block.Q("asked").Q<TsIconButton>().Glyph.worldBound.width, 0.5f, "row 3 is the asked 24 pt");
                        if (i > 0) Assert.AreEqual(StrokeOptions[i].stroke, block.Q<TsNavBar>().Query<TsIcon>().First().Stroke, 0.01f, StrokeOptions[i].words + ": the bar too");
                    }
                    yield return Shoot(_harness, () => StrokeColumn(mode, options, false), 390, 460, 1f, System.IO.Path.Combine(to, "navbar_1x_premium_" + mode + ".png"));
                }
            }
            finally
            {
                _harness.Show(ComponentGalleryHarness.Page.Icons, -1);
            }
        }

        private static VisualElement StrokeColumn(string mode, StyleSheet options, bool keys)
        {
            var col = new VisualElement { name = "stroke-column" };
            col.AddToClassList("cg-col");
            col.AddToClassList("cg-col--full");
            ThemeController.ApplyLook(col, "premium", mode);
            col.styleSheets.Add(options);
            if (keys) col.Add(new TsText("Premium " + mode + ": rows 1-2 = kit button m (18 pt icon in 48 pt), row 3 = 24 pt icon in 44 pt, then the card bar", "caption"));
            for (int i = 0; i < StrokeOptions.Length; i++)
            {
                var block = new VisualElement { name = "option-" + i };
                if (StrokeOptions[i].cls.Length > 0) block.AddToClassList(StrokeOptions[i].cls);
                block.style.paddingTop = 8f;
                block.Add(new TsText(StrokeOptions[i].words, "label"));
                if (keys)
                    for (int row = 0; row < 2; row++)
                    {
                        var line = new VisualElement();
                        line.style.flexDirection = FlexDirection.Row;
                        line.style.justifyContent = Justify.SpaceAround;
                        for (int k = 0; k < 6; k++) line.Add(new TsIconButton(KeyIcons[row * 6 + k]));
                        block.Add(line);
                    }
                if (keys)
                {
                    var asked = new VisualElement { name = "asked" };
                    asked.style.flexDirection = FlexDirection.Row;
                    asked.style.justifyContent = Justify.SpaceAround;
                    for (int k = 0; k < 6; k++)
                    {
                        var b = new TsIconButton(KeyIcons[k]);
                        var disc = b.Q(className: "ts-ibtn__disc");
                        disc.style.width = 44f;
                        disc.style.height = 44f;
                        b.Glyph.style.width = 24f;
                        b.Glyph.style.height = 24f;
                        asked.Add(b);
                    }
                    block.Add(asked);
                }
                var room = new VisualElement();
                room.style.height = 76f;
                room.Add(ComponentGalleryLevel4.CardBar(10f, 4f, 370f, 2));
                block.Add(room);
                col.Add(block);
            }
            return col;
        }

        internal static IEnumerator Shoot(ComponentGalleryHarness harness, System.Func<VisualElement> build, int w, int h, float scale, string file)
        {
            var doc = harness.GetComponent<UIDocument>();
            var shared = doc.panelSettings;
            var settings = Object.Instantiate(shared);
            settings.scaleMode = PanelScaleMode.ConstantPixelSize;
            settings.scale = scale;
            var rt = new RenderTexture(Mathf.RoundToInt(w * scale), Mathf.RoundToInt(h * scale), 24, RenderTextureFormat.ARGB32);
            settings.targetTexture = rt;
            settings.clearColor = true;
            try
            {
                doc.panelSettings = settings;
                harness.Show(ComponentGalleryHarness.Page.Icons, 0);
                doc.rootVisualElement.Clear();
                doc.rootVisualElement.Add(build());
                for (int f = 0; f < 8; f++) yield return null;
                var before = RenderTexture.active;
                RenderTexture.active = rt;
                var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                tex.Apply();
                RenderTexture.active = before;
                System.IO.File.WriteAllBytes(file, tex.EncodeToPNG());
                Object.Destroy(tex);
            }
            finally
            {
                doc.panelSettings = shared;
                rt.Release();
                Object.Destroy(rt);
                Object.Destroy(settings);
            }
        }
    }
}
