// Icon colour: Premium, box off, draws as before; the colour prints.
// A synthetic column of every icon is compared pixel by pixel with the base prints in ref/ (missing = red); the print walk
// shoots the Icons page's colour states in the 4 looks with each Style's box on and off, and the Premium tint options.
using System.Collections;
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
    public class IconColourPixelTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private const string Round = "U-ICONS-PLAYFUL-B";
        private const int Width = 390, Height = 760, Tolerance = 2;
        private static readonly string[] Discs = { TsIcons.Media, TsIcons.Story, TsIcons.Search, TsIcons.Close, TsIcons.Save, TsIcons.Settings };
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
            _harness.Show(ComponentGalleryHarness.Page.Icons, -1);
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterIconColourPixelTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator Premium_ColourOff_DrawsTheIconsAsTheBase()
        {
            string folder = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", Round);
            string refs = System.IO.Path.Combine(folder, "ref"), now = System.IO.Path.Combine(folder, "pixel");
            System.IO.Directory.CreateDirectory(now);
            foreach (string mode in new[] { "light", "dark" })
            {
                string stem = "premium_" + mode + ".png", reference = System.IO.Path.Combine(refs, stem), shot = System.IO.Path.Combine(now, stem);
                Assert.IsTrue(System.IO.File.Exists(reference), "the base reference print " + reference + " is missing");
                yield return IconsPageSceneTests.Shoot(_harness, () => Column(mode), Width, Height, 1f, shot);
                int differ = Differ(reference, shot, out int count);
                Debug.Log("[" + Round + "] Premium " + mode + ": " + differ + " of " + count + " pixels differ by more than " + Tolerance + "/255");
                Assert.AreEqual(0, differ, "Premium " + mode + " with colour off: every pixel as the base");
            }
        }

        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_Colour_FourLooks_BoxOnAndOff_AndThePremiumTintOptions()
        {
            string to = System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", Round, "raw");
            System.IO.Directory.CreateDirectory(to);
            try
            {
                foreach (var (name, premium, playful) in new[] { ("defaults", false, true), ("flipped", true, false) })
                {
                    ThemeController.SetIconColours(new System.Collections.Generic.Dictionary<string, bool> { ["glass"] = premium, ["balloons"] = playful });
                    yield return IconsPageSceneTests.Shoot(_harness, () => Row(Looks), 4 * Width, 860, 1.5f, System.IO.Path.Combine(to, "colour_" + name + ".png"));
                    var shown = _harness.GetComponent<UIDocument>().rootVisualElement;
                    foreach (var col in shown.Query(className: "colour-look").ToList())
                    {
                        bool on = col.ClassListContains("colour-look--playful") ? playful : premium;
                        var media = col.Q<TsIconButton>("colour-" + TsIcons.Media + "-normal").Glyph;
                        var back = col.Q<TsIconButton>("colour-" + TsIcons.Close + "-normal").Glyph;
                        Assert.AreEqual((on, false), (media.Tinted, back.Tinted), name + " " + col.name + ": Media fills with the box, Close never");
                        if (on) Assert.IsTrue(col.Q<TsIconButton>("colour-" + TsIcons.Media + "-chosen").Glyph.Face == IconFace.Strong, "the chosen disc's icon wears the strong face");
                    }
                }
                ThemeController.SetIconColours(new System.Collections.Generic.Dictionary<string, bool> { ["glass"] = true, ["balloons"] = true });
                var asset = ThemeController.Load(ThemeController.DefaultThemeKey);
                var premiumStyle = asset.Styles.First(st => st.key == "glass");
                var kept = premiumStyle.modes.ToDictionary(m => m.key, m => m.tokens.colours.ToList());
                try
                {
                    foreach (var (option, alpha) in new[] { ("A_55", -1f), ("B_30", 0.30f), ("C_full", 1f) })
                    {
                        foreach (var m in premiumStyle.modes)
                            for (int i = 0; i < m.tokens.colours.Count; i++)
                            {
                                var t = m.tokens.colours[i];
                                if (alpha < 0f || !t.name.EndsWith(IconColourRule.TintSuffix) || !t.name.StartsWith(IconColourRule.FamilyPrefix)) continue;
                                var c = t.value;
                                c.a = alpha;
                                t.value = c;
                                m.tokens.colours[i] = t;
                            }
                        asset.ForgetResolvers();
                        yield return IconsPageSceneTests.Shoot(_harness, () => Row(Looks.Take(2).ToArray()), 2 * Width, 860, 1.5f, System.IO.Path.Combine(to, "premium_tint_" + option + ".png"));
                    }
                }
                finally
                {
                    foreach (var m in premiumStyle.modes) m.tokens.colours = kept[m.key].ToList();
                    asset.ForgetResolvers();
                }
            }
            finally
            {
                ThemeController.SetIconColours(null);
            }
        }

        private static VisualElement Row((string theme, string mode)[] looks)
        {
            var row = new VisualElement { name = "colour-row" };
            row.style.flexDirection = FlexDirection.Row;
            foreach (var (theme, mode) in looks)
            {
                var col = new VisualElement { name = theme + "-" + mode };
                col.AddToClassList("cg-col");
                col.AddToClassList("colour-look");
                col.AddToClassList("colour-look--" + theme);
                col.style.width = Width;
                ThemeController.ApplyLook(col, theme, mode);
                col.Add(new TsText(theme + " " + mode, "label"));
                col.Add(ComponentGalleryIcons.Colour());
                row.Add(col);
            }
            return row;
        }

        private static int Differ(string a, string b, out int count)
        {
            var ta = new Texture2D(2, 2);
            var tb = new Texture2D(2, 2);
            try
            {
                ta.LoadImage(System.IO.File.ReadAllBytes(a));
                tb.LoadImage(System.IO.File.ReadAllBytes(b));
                Assert.AreEqual((ta.width, ta.height), (tb.width, tb.height), "same size as the reference");
                var pa = ta.GetPixels32();
                var pb = tb.GetPixels32();
                count = pa.Length;
                int differ = 0;
                for (int i = 0; i < pa.Length; i++)
                    if (Mathf.Abs(pa[i].r - pb[i].r) > Tolerance || Mathf.Abs(pa[i].g - pb[i].g) > Tolerance || Mathf.Abs(pa[i].b - pb[i].b) > Tolerance || Mathf.Abs(pa[i].a - pb[i].a) > Tolerance) differ++;
                return differ;
            }
            finally
            {
                Object.Destroy(ta);
                Object.Destroy(tb);
            }
        }

        private static VisualElement Column(string mode)
        {
            var col = new VisualElement { name = "pixel-column" };
            col.AddToClassList("cg-col");
            col.AddToClassList("cg-col--full");
            ThemeController.ApplyLook(col, "premium", mode);
            var grid = new VisualElement();
            grid.style.flexDirection = FlexDirection.Row;
            grid.style.flexWrap = Wrap.Wrap;
            foreach (var fn in TsIcons.All.Where(f => f.Frames == null))
            {
                grid.Add(Sized(new TsIcon(fn.Id)));
                grid.Add(Sized(new TsIcon(fn.Id) { Bold = true }));
            }
            col.Add(grid);
            foreach (bool strong in new[] { false, true })
            {
                var row = new VisualElement();
                row.style.flexDirection = FlexDirection.Row;
                foreach (var fn in Discs) row.Add(new TsIconButton(fn) { Strong = strong });
                col.Add(row);
            }
            return col;
        }

        private static TsIcon Sized(TsIcon icon)
        {
            icon.style.width = 22f;
            icon.style.height = 22f;
            icon.style.marginRight = 2f;
            icon.style.marginBottom = 2f;
            return icon;
        }
    }
}
