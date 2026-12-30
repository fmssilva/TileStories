// The ComponentGallery harness: a kit page in four looks, printed.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    [ExecuteAlways]
    [RequireComponent(typeof(UIDocument))]
    public sealed class ComponentGalleryHarness : MonoBehaviour
    {
        public enum Page { Kit, Start, Hello, Choose, Consent, Controls, Lists, Talk, Overlays, Media, Downloads, Guardian, Assent, Camera, CameraOff, Effects, Nav, Fields, States, Avatar, Recorder, Read, PageBars, PageMarks, MediaControls, Sheet, Timeline, Explore, TplSheet, TplFull, TplList, TplForm, TplAr, Marks, DemoV11Card, DemoV11Chat, DemoV11Cta,
            DemoV12Item, DemoV12Alerts, DemoV12Controls, DemoV12Cards, DemoV12CardBar, DemoV12HomeBar, DemoV12SubRow, DemoV12Media1, DemoV12Media2, DemoV12OnTap, DemoV12Parts, DemoSub1, DemoSub1b, DemoLevel1, DemoLevel1Dark, DemoLevel2, DemoLevel2Dark, DemoLevel3, DemoLevel3Dark, DemoDiscStates,
            DemoLevel4, DemoLevel4Dark, DemoComponents, DemoMessages, DemoTopBars, DemoSeparators, DemoSeparatorsDark, TapLooks, Icons,
            DemoTopBarsMore, DemoTopBarsPage, DemoTopBarsShapes, Helpers, HelpersDark, Celebrations, CelebrationsDark, DemoItem, Gestures, CardMarks, SituationContent, SituationWall, DemoSurface }

        public static readonly (string style, string mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        public static readonly (string name, int w, int h)[] Formats =
            { ("phone", 390, 844), ("phone_land", 844, 390), ("tablet", 820, 1180), ("tablet_land", 1180, 820), ("pilot_tablet", 800, 1280) };

        public const float PrintScale = 2f;
        public const string FixedClass = "cg-fixed";

        [SerializeField] private Page page = Page.Kit;
        [Tooltip("-1: the four looks side by side; 0-3: one look (Premium light, Premium dark, Playful light, Playful dark) full screen")]
        [SerializeField] private int look = -1;
        [SerializeField] private StyleSheet galleryStyle;
        [SerializeField] private Texture2D backdrop;

        public Page Shown => page;

        public readonly ComponentGalleryStudy.State Study = new();

        private List<string> _formatClasses = new List<string>();

        private void OnEnable() => Build();
        private void OnValidate() { if (isActiveAndEnabled) Build(); }

        public void Show(Page p, int lookIndex)
        {
            page = p;
            look = lookIndex;
            Build();
        }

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

        private VisualElement Column(string style, string mode, bool full)
        {
            var col = new VisualElement();
            col.AddToClassList("cg-col");
            col.EnableInClassList("cg-col--full", full);
            Study.UseOptions(style);
            ThemeController.ApplyLook(col, style, mode, partOptions: Study.PartOptions());
            foreach (string c in _formatClasses) col.AddToClassList(c);
            var built = ComponentGallerySituations.Shows(page) ? ComponentGallerySituations.Build(page, ComponentGalleryV12Page.Wall() ?? backdrop)
                : ComponentGalleryItemPage.Shows(page) ? ComponentGalleryItemPage.Build(page, ComponentGalleryV12Page.Wall() ?? backdrop)
                : ComponentGalleryHelpers.Shows(page) ? ComponentGalleryHelpers.Build(page, ComponentGalleryV12Page.Wall() ?? backdrop)
                : ComponentGalleryCelebrations.Shows(page) ? ComponentGalleryCelebrations.Build(page, ComponentGalleryV12Page.Wall() ?? backdrop)
                : ComponentGalleryLevels.Shows(page) ? ComponentGalleryLevels.Build(page, ComponentGalleryV12Page.Wall() ?? backdrop)
                : ComponentGalleryV11Page.Shows(page) ? ComponentGalleryV11Page.Build(page, backdrop)
                : ComponentGalleryV12Page.Shows(page) ? ComponentGalleryV12Page.Build(page, backdrop, Array.IndexOf(Looks, (style, mode)))
                : ComponentGalleryPages.Build(page, backdrop);
            col.Add(built);
            return col;
        }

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
                        float settle = Mathf.Max(Settle, SettleFor(doc.rootVisualElement));
                        if (settle > 0f) yield return new WaitForSecondsRealtime(settle);
                        if (Enters(page)) yield return EffectsDone();
                        if (AfterBuild != null) { AfterBuild(doc.rootVisualElement); for (int f = 0; f < 2; f++) yield return null; }
                        string file = Path.Combine(folder, page.ToString().ToLowerInvariant() + "_" + Looks[i].style + "_" + Looks[i].mode + "_" + fname + ".png");
                        float whole = WholeHeight(doc.rootVisualElement);
                        if (OneScreen || whole <= doc.rootVisualElement.layout.height + 1f) Save(rt, file);
                        else
                        {
                            float scale = rt.width / doc.rootVisualElement.layout.width;
                            // a page taller than one texture is printed in parts (<file>, <file>_p2, ...), each scrolled to its own band (U-KIT-LAYERS W4c)
                            int needed = Mathf.CeilToInt(whole * scale), parts = Mathf.CeilToInt(needed / (float)SystemInfo.maxTextureSize);
                            int partPx = Mathf.CeilToInt(needed / (float)parts);
                            var tall = new RenderTexture(rt.width, partPx, 24, RenderTextureFormat.ARGB32);
                            var mode = settings.scaleMode;
                            float was = settings.scale;
                            settings.scaleMode = PanelScaleMode.ConstantPixelSize;
                            settings.scale = scale;
                            settings.targetTexture = tall;
                            Build();
                            for (int f = 0; f < 4; f++) yield return null;
                            if (settle > 0f) yield return new WaitForSecondsRealtime(settle);
                            if (Enters(page)) yield return EffectsDone();
                            if (AfterBuild != null) { AfterBuild(doc.rootVisualElement); for (int f = 0; f < 2; f++) yield return null; }
                            for (int part = 0; part < parts; part++)
                            {
                                if (part > 0)
                                {
                                    var scroll = doc.rootVisualElement.Q<ScrollView>();
                                    if (scroll != null) scroll.scrollOffset = new Vector2(0f, part * partPx / scale);
                                    for (int f = 0; f < 3; f++) yield return null;
                                }
                                Save(tall, part == 0 ? file : Path.ChangeExtension(file, null) + "_p" + (part + 1) + ".png");
                            }
                            settings.scaleMode = mode;
                            settings.scale = was;
                            settings.targetTexture = rt;
                            tall.Release();
                            Destroy(tall);
                        }
                        if (WriteRects) File.WriteAllText(Path.ChangeExtension(file, ".json"), Rects(doc.rootVisualElement, (float)rt.width / Mathf.Max(1f, doc.rootVisualElement.layout.width)));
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

        public bool WriteRects;

        // a page with a sheet prints after its entrance has run (U-KIT-LAYERS W4c: TplSheet was printed mid-motion)
        public const float SheetSettle = 1.2f;

        private static float SettleFor(VisualElement root) => root.Q<TsSheet>() != null ? SheetSettle : 0f;

        // a page's entrance (a sheet page opening, a panel rising: UiEffects) has run before its print (tplsheet was printed mid-entrance)
        public const float EffectsCap = 3f;

        private static bool Enters(Page p) => p == Page.TplSheet || p == Page.Sheet;

        private static IEnumerator EffectsDone()
        {
            yield return null;
            yield return null;
            float end = Time.realtimeSinceStartup + EffectsCap;
            while (UiEffects.Driver.Playing > 0 && Time.realtimeSinceStartup < end) yield return null;
            yield return new WaitForSecondsRealtime(SheetSettle); // a USS transition is not a UiEffects play
        }

        public float Settle;

        public bool OneScreen;

        public Action<VisualElement> AfterBuild;

        public static string Rects(VisualElement root, float scale)
        {
            var sb = new System.Text.StringBuilder("[");
            bool first = true;
            var origin = root.worldBound.position;
            root.Query<VisualElement>().ForEach(e =>
            {
                if (e.resolvedStyle.display == DisplayStyle.None || e.worldBound.width < 2f || e.worldBound.height < 2f) return;
                if (!Seen(e)) return;
                string type = e.GetType().Name;
                string classes = string.Join(" ", e.GetClasses());
                if (!type.StartsWith("Ts") && classes.IndexOf("ts-", StringComparison.Ordinal) < 0) return;
                var r = e.worldBound;
                if (!first) sb.Append(',');
                first = false;
                sb.Append("{\"type\":\"").Append(type).Append("\",\"classes\":\"").Append(classes.Replace("\"", "")).Append("\",\"name\":\"").Append((e.name ?? "").Replace("\"", ""))
                    .Append("\",\"x\":").Append(((r.x - origin.x) * scale).ToString("F0", System.Globalization.CultureInfo.InvariantCulture))
                    .Append(",\"y\":").Append(((r.y - origin.y) * scale).ToString("F0", System.Globalization.CultureInfo.InvariantCulture))
                    .Append(",\"w\":").Append((r.width * scale).ToString("F0", System.Globalization.CultureInfo.InvariantCulture))
                    .Append(",\"h\":").Append((r.height * scale).ToString("F0", System.Globalization.CultureInfo.InvariantCulture)).Append('}');
            });
            return sb.Append(']').ToString();
        }

        private static bool Seen(VisualElement e)
        {
            for (var x = e; x != null; x = x.parent)
                if (x.resolvedStyle.opacity < 0.01f || x.resolvedStyle.visibility == Visibility.Hidden) return false;
            return true;
        }

        private static float WholeHeight(VisualElement root)
        {
            var scroll = root.Q<ScrollView>();
            if (scroll == null || root.Q(className: FixedClass) != null) return root.layout.height;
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
