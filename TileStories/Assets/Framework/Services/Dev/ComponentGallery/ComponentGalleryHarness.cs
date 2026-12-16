using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The ComponentGallery's harness: a kit page or entry screen in four looks, printed.
    // The ComponentGallery's harness (Phase A, no AR): one page of the component kit or one entry screen, in the four looks side by
    // side (Premium / Playful x light / dark) or in one look full screen. Prints: Capture renders the panel into a texture of each
    // format (no Game view, no focus) and writes the PNGs under TestEvidence/DesignSystem; a page that scrolls is printed whole (the
    // texture grows to its content at the format's scale), so a landscape phone shows every part. Dev only (DevTools), never a build.
    [ExecuteAlways]
    [RequireComponent(typeof(UIDocument))]
    public sealed class ComponentGalleryHarness : MonoBehaviour
    {
        public enum Page { Kit, Start, Hello, Choose, Consent, Controls, Lists, Talk, Overlays, Media, Downloads, Guardian, Assent, Camera, CameraOff, Effects, EffectsDense, Nav, Fields, States, Avatar, Recorder, Read, HelloRead, PageBars, PageMarks, MediaControls, Sheet, Globals, Timeline, DemoGallery, DemoItem, DemoGuide, DemoSettings, Explore, TplSheet, TplFull, TplList, TplForm, TplAr, Marks }

        public static readonly (string style, string mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        // The four formats of every print (dp), the Lab's devices: phone portrait / landscape, tablet portrait / landscape; then the
        // pilot tablet's own portrait as a fifth
        public static readonly (string name, int w, int h)[] Formats =
            { ("phone", 390, 844), ("phone_land", 844, 390), ("tablet", 820, 1180), ("tablet_land", 1180, 820), ("pilot_tablet", 800, 1280) };

        // A print's pixels per point: every gallery print is x2
        public const float PrintScale = 2f;

        [SerializeField] private Page page = Page.Kit;
        [Tooltip("-1: the four looks side by side; 0-3: one look (Premium light, Premium dark, Playful light, Playful dark) full screen")]
        [SerializeField] private int look = -1;
        [SerializeField] private StyleSheet galleryStyle;
        [SerializeField] private Texture2D backdrop;

        public Page Shown => page;

        // The look study's state for this harness (ComponentGalleryStudy: the variant, its ground)
        public readonly ComponentGalleryStudy.State Study = new();

        // The format classes of the print being made (the root's ts-fmt-* as AppFormatHost gives them; none outside a capture)
        private List<string> _formatClasses = new List<string>();

        private void OnEnable() => Build();
        private void OnValidate() { if (isActiveAndEnabled) Build(); }

        // Show `p` in `lookIndex` (-1 = the four looks)
        public void Show(Page p, int lookIndex)
        {
            page = p;
            look = lookIndex;
            Build();
        }

        // Build the page on the document's root
        public void Build()
        {
            var doc = GetComponent<UIDocument>();
            var root = doc != null ? doc.rootVisualElement : null;
            if (root == null) return;
            root.Clear();
            if (galleryStyle != null && !root.styleSheets.Contains(galleryStyle)) root.styleSheets.Add(galleryStyle);
            root.AddToClassList("cg-root");
            if (look >= 0 && look < Looks.Length)
            {
                root.Add(Column(Looks[look].style, Looks[look].mode, true));
                return;
            }
            var row = new VisualElement();
            row.AddToClassList("cg-row");
            foreach (var (style, mode) in Looks) row.Add(Column(style, mode, false));
            root.Add(row);
        }

        // One look's column: its own app root (ThemeController.ApplyLook), the page inside
        private VisualElement Column(string style, string mode, bool full)
        {
            var col = new VisualElement();
            col.AddToClassList("cg-col");
            col.EnableInClassList("cg-col--full", full);
            // - the look study's part options are the column's own (its root classes: KitOptions)
            Study.UseOptions(style);
            ThemeController.ApplyLook(col, style, mode, partOptions: Study.PartOptions());
            foreach (string c in _formatClasses) col.AddToClassList(c);
            col.Add(ComponentGalleryPages.Build(page, backdrop, Study));
            return col;
        }

        // Render every look of each page in every format into TestEvidence/DesignSystem/<page>_<look>_<format>.png (Play Mode: the
        // panel draws into its texture on the next frames); looks / formats (indexes, names) narrow it
        public IEnumerator Capture(Page[] pages, Action<string> done, int[] looks = null, string[] formats = null)
        {
            var doc = GetComponent<UIDocument>();
            var shared = doc.panelSettings;
            string folder = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            Directory.CreateDirectory(folder);
            var written = new System.Text.StringBuilder();
            try
            {
                foreach (var (fname, w, h) in Formats)
                {
                    if (formats != null && Array.IndexOf(formats, fname) < 0) continue;
                    _formatClasses = ScreenFormatRule.Classes(ScreenFormatRule.Of(w, h, ScreenFormats.Defaults()));
                    var settings = Instantiate(shared);
                    // - x2 (U-MD3b): the format's points on twice the pixels, as a phone draws them (390 pt on 780 px)
                    settings.scaleMode = PanelScaleMode.ConstantPixelSize;
                    settings.scale = PrintScale;
                    var rt = new RenderTexture(Mathf.RoundToInt(w * PrintScale), Mathf.RoundToInt(h * PrintScale), 24, RenderTextureFormat.ARGB32);
                    settings.targetTexture = rt;
                    settings.clearColor = true;
                    doc.panelSettings = settings;
                    foreach (var p in pages)
                    for (int i = 0; i < Looks.Length; i++)
                    {
                        if (looks != null && Array.IndexOf(looks, i) < 0) continue;
                        page = p;
                        look = i;
                        Build();
                        for (int f = 0; f < 4; f++) yield return null;
                        string file = Path.Combine(folder, page.ToString().ToLowerInvariant() + "_" + Looks[i].style + "_" + Looks[i].mode + "_" + fname + ".png");
                        float whole = WholeHeight(doc.rootVisualElement);
                        if (whole <= doc.rootVisualElement.layout.height + 1f) Save(rt, file);
                        else
                        {
                            // - the page scrolls: print it whole, at the scale the format drew it
                            float scale = rt.width / doc.rootVisualElement.layout.width;
                            var tall = new RenderTexture(rt.width, Mathf.CeilToInt(whole * scale), 24, RenderTextureFormat.ARGB32);
                            var mode = settings.scaleMode;
                            float was = settings.scale;
                            settings.scaleMode = PanelScaleMode.ConstantPixelSize;
                            settings.scale = scale;
                            settings.targetTexture = tall;
                            Build();
                            for (int f = 0; f < 4; f++) yield return null;
                            Save(tall, file);
                            settings.scaleMode = mode;
                            settings.scale = was;
                            settings.targetTexture = rt;
                            tall.Release();
                            Destroy(tall);
                        }
                        written.Append(Path.GetFileName(file)).Append(' ');
                    }
                    doc.panelSettings = shared;
                    rt.Release();
                    Destroy(rt);
                    Destroy(settings);
                }
            }
            finally
            {
                doc.panelSettings = shared;
                _formatClasses = new List<string>();
                look = -1;
                Build();
            }
            done?.Invoke(written.ToString());
        }

        // The height the page needs to show whole: the panel's, grown by what its scroll view hides
        private static float WholeHeight(VisualElement root)
        {
            var scroll = root.Q<ScrollView>();
            if (scroll == null) return root.layout.height;
            float hidden = scroll.contentContainer.layout.height - scroll.contentViewport.layout.height;
            return root.layout.height + Mathf.Max(0f, hidden);
        }

        private static void Save(RenderTexture rt, string file)
        {
            var before = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = before;
            File.WriteAllBytes(file, tex.EncodeToPNG());
            DestroyImmediate(tex);
        }
    }
}
