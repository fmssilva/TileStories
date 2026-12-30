// The glass as the phone shows it: seen opacity against its token.
// One print with the face, one without, same wall pixels: seen = (shown - wall) / (face - wall), the median over the face.
// Explicit walks: the real app in 4 looks, and the paper option sheet (painted by the test through VolumeRule.Seen; the theme asset untouched).
// Every surface part on the App tab's demo pages (U-KIT-ONE-LOOK, 29 Dec 15:50): each part's face against the one glass
// (--ts-surf-glass-tint at --ts-surf-glass-a) over what is under it, 4 looks; a sunk part on another surface only has to be not clear.
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.LookKit;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;
using GalleryPage = TileStories.DevTools.ComponentGalleryHarness.Page;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class GlassSeenSceneTests : SearchSceneFixture
    {
        private const string Round = "rounds/U-KIT-GLASS-SEEN", Raw = Round + "/raw", Painting = "painting";
        public const float Tolerance = 0.05f;

        private static readonly (string Style, string Mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private PoiCardSheetView Sheet => Card.Sheet;

        private readonly List<VisualElement> _hidden = new();
        private readonly List<VisualElement> _added = new();
        private readonly List<VisualElement> _inked = new();
        private TsVolume _band;
        private float _hold;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Restore();
            yield return CloseGallery();
            if (Session != null && MediaService.Of(Session).IsOpen) MediaService.Of(Session).Close();
            OnTap.Close(false);
            if (Router != null)
            {
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                Router.ClosePath();
                if (Router.View != RouterRule.Main) Router.Go(RouterRule.Main);
            }
            SelectionEventBus.Clear();
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            Look("premium", "light");
            yield return CardTestInput.Settle(0.3f);
        }

        private void Restore()
        {
            foreach (var e in _hidden)
            {
                e.style.visibility = StyleKeyword.Null;
                e.style.backgroundColor = StyleKeyword.Null;
            }
            _hidden.Clear();
            foreach (var e in _inked) e.style.color = StyleKeyword.Null;
            _inked.Clear();
            if (_band != null)
            {
                _band.TopMax = float.NaN;
                _band.TopHold = _hold;
                _band = null;
            }
            foreach (var e in _added) e.RemoveFromHierarchy();
            _added.Clear();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static string Look(string style, string mode)
        {
            var service = AppProfileHost.Service;
            if (service != null)
            {
                service.Set(ProfileService.Theme, style, ProfileService.SettingsSource);
                service.Set(ProfileService.Mode, mode, ProfileService.SettingsSource);
            }
            ThemeController.SetTheme(style);
            ThemeController.SetMode(mode);
            return style + "_" + mode;
        }

        private IEnumerator FlatWall(float zoom = 1f)
        {
            AppScreensSettings screens = null;
            var read = Session.Documents.Read(AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, AppLaunchHost.Picture(Session, screens));
            yield return Frames(6);
            Object.FindFirstObjectByType<FlatWallView>()?.ZoomTo(zoom);
            yield return Frames(6);
            float until = Time.realtimeSinceStartup + 12f;
            while (Main.ArPop.Open && Time.realtimeSinceStartup < until) yield return null;
            yield return CardTestInput.Settle(0.6f);
        }

        private IEnumerator OpenCard(SheetStopRule.Stop stop)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(stop);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
            yield return Frames(8);
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == Painting, "precondition: the painting's card is open");
        }

        private IEnumerator ToSection(string key)
        {
            var sections = Sheet.Nav.Model?.Sections;
            int at = sections == null ? -1 : sections.ToList().FindIndex(s => s.Key.Contains(key));
            Assert.GreaterOrEqual(at, 0, "precondition: the card has a " + key + " section");
            Sheet.Nav.JumpTo(at, null, true);
            yield return CardTestInput.Settle(0.6f);
        }

        private static VisualElement Paper(VisualElement within) => within?.Q(className: TsSheet.PaperClass);

        private static TsVolume GlassOf(VisualElement part) =>
            part?.Query<TsVolume>().ToList().FirstOrDefault(v => v.Surface is { Glass: true } && v.parent != null && v.parent.worldBound.width > 0f);

        private TsField Search => Main.Bar.panel.visualTree.Q<TsField>("search-bar");

        private static RectInt Pixels(VisualElement e, int shotH, float insetX, float insetY)
        {
            var r = e.worldBound;
            return Pixels(e.panel, Rect.MinMaxRect(r.xMin + insetX, r.yMin + insetY, r.xMax - insetX, r.yMax - insetY), shotH);
        }

        private static RectInt Pixels(IPanel panel, Rect r, int shotH)
        {
            var origin = RuntimePanelUtils.ScreenToPanel(panel, Vector2.zero);
            float unit = RuntimePanelUtils.ScreenToPanel(panel, Vector2.right).x - origin.x;
            float x0 = r.xMin, x1 = r.xMax, y0 = r.yMin, y1 = r.yMax;
            int px0 = Mathf.CeilToInt((x0 - origin.x) / unit), px1 = Mathf.FloorToInt((x1 - origin.x) / unit);
            int top = Mathf.CeilToInt((y0 - origin.y) / unit), bottom = Mathf.FloorToInt((y1 - origin.y) / unit);
            return new RectInt(px0, shotH - bottom, Mathf.Max(0, px1 - px0), Mathf.Max(0, bottom - top));
        }

        public static float SeenAlpha(Color32[] shown, Color32[] bare, int width, RectInt r, Color face)
        {
            var alphas = new List<float>();
            float fr = face.r * 255f, fg = face.g * 255f, fb = face.b * 255f;
            for (int y = r.yMin; y < r.yMax; y++)
                for (int x = r.xMin; x < r.xMax; x++)
                {
                    var s = shown[y * width + x];
                    var b = bare[y * width + x];
                    float dr = fr - b.r, dg = fg - b.g, db = fb - b.b, dd = dr * dr + dg * dg + db * db;
                    if (dd < 40f * 40f) continue;
                    alphas.Add(((s.r - b.r) * dr + (s.g - b.g) * dg + (s.b - b.b) * db) / dd);
                }
            if (alphas.Count == 0) return float.NaN;
            alphas.Sort();
            return alphas[alphas.Count / 2];
        }

        private static IEnumerator Shot(System.Action<Texture2D> use)
        {
            yield return new WaitForSecondsRealtime(0.3f);
            yield return new WaitForEndOfFrame();
            var shot = ScreenPrint.Take();
            try { use(shot); }
            finally { Object.Destroy(shot); }
        }

        private IEnumerator Measure(string look, string part, VisualElement face, Color colour, System.Action hide, List<string> lines, List<string> red, System.Action prepare = null)
        {
            Assert.IsNotNull(face, part + ": on the screen");
            prepare?.Invoke();
            yield return Frames(3);
            Color32[] shown = null, bare = null;
            int w = 0, h = 0;
            yield return Shot(t => { shown = t.GetPixels32(); w = t.width; h = t.height; });
            hide();
            yield return Frames(3);
            yield return Shot(t => bare = t.GetPixels32());
            Restore();
            yield return Frames(3);
            var r = Pixels(face, h, face.resolvedStyle.borderTopLeftRadius + 2f, face.worldBound.height * 0.3f);
            float seen = SeenAlpha(shown, bare, w, r, colour);
            lines.Add(string.Format(CultureInfo.InvariantCulture, "{{\"look\":\"{0}\",\"part\":\"{1}\",\"token\":{2:0.###},\"seen\":{3:0.###}}}", look, part, colour.a, seen));
            if (float.IsNaN(seen) || Mathf.Abs(seen - colour.a) > Tolerance) red.Add(look + " " + part + ": token " + colour.a.ToString("0.###", CultureInfo.InvariantCulture) + ", seen " + seen.ToString("0.###", CultureInfo.InvariantCulture));
        }

        private void Hide(VisualElement e)
        {
            e.style.visibility = Visibility.Hidden;
            _hidden.Add(e);
        }

        private void HideInside(VisualElement e)
        {
            foreach (var child in e.Children()) Hide(child);
        }

        private void FaceOnly(TsVolume volume)
        {
            foreach (var child in volume.parent.hierarchy.Children().ToList())
                if (child != volume) Hide(child);
        }

        private static string Json(IEnumerable<string> lines, string extra) =>
            "{\"at\":\"" + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) + "\"" + extra + ",\"faces\":[\n" + string.Join(",\n", lines) + "\n]}\n";

        public static string SeenFile => Path.Combine(TestEvidence.Root, "Harness", "glass_seen.json");

        [UnityTest]
        public IEnumerator TheGlass_IsSeenAtItsToken_OnTheRealApp_InTheFourLooks()
        {
            var lines = new List<string>();
            var red = new List<string>();
            yield return FlatWall();
            foreach (var (style, mode) in Looks)
            {
                string look = Look(style, mode);
                yield return CardTestInput.Settle(0.5f);
                var search = GlassOf(Search);
                yield return Measure(look, "search", search?.parent, search?.FaceColour ?? default, () => Hide(Search), lines, red, () => FaceOnly(search));
                var bar = GlassOf(Main.Bar);
                yield return Measure(look, "navbar", bar?.parent, bar?.FaceColour ?? default, () => Hide(Main.Bar), lines, red, () => FaceOnly(bar));
            }
            yield return OpenCard(SheetStopRule.Stop.Full);
            foreach (var (style, mode) in Looks)
            {
                string look = Look(style, mode);
                yield return CardTestInput.Settle(0.5f);
                var paper = Paper(Sheet.Root);
                Assert.IsNotNull(paper, "the card's paper");
                var glass = paper.Q<TsVolume>(TsSheet.PaperVolume); // the paper is drawn seen-true by its own volume (U-KIT-ONE-LOOK)
                Assert.IsNotNull(glass, "the paper's glass volume");
                yield return Measure(look, "paper", glass.parent, glass.FaceColour, () => Hide(paper), lines, red, () => FaceOnly(glass));
            }
            string json = Json(lines, "");
            Directory.CreateDirectory(Path.GetDirectoryName(SeenFile));
            File.WriteAllText(SeenFile, json);
            File.WriteAllText(TestEvidence.PathFor(Round, "glass_seen.json"), json);
            Assert.IsEmpty(red, "seen opacity within " + Tolerance + " of the token:\n" + string.Join("\n", red));
        }

        // ---------- every surface part on the App tab's demo pages (U-KIT-ONE-LOOK, 29 Dec 15:50) ----------
        // Per page and look, the parts in view, one nesting level at a time: a print with each part's face only (its children hidden),
        // a print with the part hidden (the ground under it), then per pixel of the face's middle: seen = the share of the glass tint
        // over that ground (median). Where the ground is already near the tint (a part stacked on the glass) the share can't be read:
        // the face's colour is checked against the tint at the token over that ground instead.

        private const string OneLook = "rounds/U-KIT-ONE-LOOK";
        private const float SunkFloor = 0.15f, MinGround = 24f, MinSide = 12f;

        public static readonly GalleryPage[] SurfacePages =
        {
            GalleryPage.DemoComponents, GalleryPage.DemoLevel4, GalleryPage.DemoTopBars, GalleryPage.DemoTopBarsMore, GalleryPage.DemoTopBarsPage,
            GalleryPage.DemoV12HomeBar, GalleryPage.DemoV12SubRow, GalleryPage.DemoV12Item, GalleryPage.DemoV12Controls, GalleryPage.DemoV12Parts,
            GalleryPage.DemoMessages, GalleryPage.DemoItem, GalleryPage.Helpers, GalleryPage.Celebrations, GalleryPage.TplAr, GalleryPage.DemoSurface,
        };

        // not surfaces: controls' tracks, marks, pictures and their furniture, grounds and light
        private static readonly string[] NotSurfaceBlocks =
        {
            "ts-switch", "ts-slider", "ts-progress", "ts-spinner", "ts-stars", "ts-dots", "ts-pointmarker", "ts-ring-mark", "ts-media", "ts-avbtn", "ts-grabber",
            "ts-halo", "ts-wash", "ts-backdrop", "ts-live-ground", "ts-hills", "ts-fade", "ts-show-frame", "ts-demo-ring",
            "ts-demo-arc", "ts-glass-source", "ts-screen", "ts-status-dot", "ts-divider", "ts-wave", "ts-mark", "ts-glint",
        };
        private static readonly string[] NotSurfaceWords = { "thumb", "disc", "dot", "marker", "picture", "photo", "avatar", "__fade" };
        private static readonly string[] OnPictures = { "ts-media-tile", "ts-media", "ts-show-frame", "ts-avbtn", "ts-pointmarker", "ts-itembar__thumb" };
        private static readonly string[] StateWords = { "chosen", "cta", "accent", "gold", "--on" };

        // a face without a volume of its own: these blocks with a background
        private static readonly string[] FaceBlocks =
        {
            TsSurface.Block, TsSurface.Level, TsChip.Block, TsChipRow.Block, TsItemBar.Block, TsNavBar.Block, TsTextPanel.Block, TsPanel.Block, "ts-panelbar",
            "ts-field", "ts-badge", "ts-btn", "ts-ibtn", "ts-subrow", "ts-subrow__paper", "ts-message", "ts-filters", "ts-helper-bar", "ts-item-panel",
            "ts-place-float", TsSheet.PaperClass,
        };

        private ComponentGalleryHarness _gallery;
        private Scene _galleryScene;

        private sealed class Part
        {
            public VisualElement Face;
            public TsVolume Volume;
            public string Name;
            public int Level;
            public bool Sunk, Band;
        }

        [UnityTest, Timeout(1200000)] // 15 pages × 4 looks × two prints per level
        public IEnumerator EverySurfacePart_IsSeenAtTheOneGlass_OnTheDemoPages_InTheFourLooks()
        {
            var lines = new List<string>();
            var red = new List<string>();
            var skipped = new SortedSet<string>();
            yield return OpenGallery();
            for (int i = 0; i < Looks.Length; i++)
            {
                string look = Look(Looks[i].Style, Looks[i].Mode);
                foreach (var page in SurfacePages)
                {
                    _gallery.Show(page, i);
                    yield return Frames(6);
                    yield return CardTestInput.Settle(0.4f);
                    yield return CardTestInput.EffectsDone();
                    yield return MeasurePage(page.ToString(), look, lines, red, skipped);
                }
            }
            yield return CloseGallery();
            string json = "{\"at\":\"" + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) + "\",\"tolerance\":" + Num(Tolerance)
                + ",\"pages\":[" + string.Join(",", SurfacePages.Select(p => "\"" + p + "\"")) + "],\"parts\":[\n" + string.Join(",\n", lines)
                + "\n],\"skipped\":[" + string.Join(",", skipped.Select(x => "\n\"" + Esc(x) + "\"")) + "\n],\"red\":[" + string.Join(",", red.Select(x => "\n\"" + Esc(x) + "\"")) + "\n]}\n";
            File.WriteAllText(TestEvidence.PathFor(OneLook, "glass_seen_parts.json"), json);
            Assert.IsEmpty(red, red.Count + " surface parts not seen at the one glass (within " + Tolerance + "), page|part|look (glass_seen_parts.json):\n" + string.Join("\n", red));
        }

        private IEnumerator OpenGallery()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(FrameworkPaths.ComponentGalleryScene, new LoadSceneParameters(LoadSceneMode.Additive));
#else
            Assert.Ignore("Needs the Editor to load the gallery scene by path.");
#endif
            _galleryScene = SceneManager.GetSceneByPath(FrameworkPaths.ComponentGalleryScene);
            Assert.IsTrue(_galleryScene.IsValid() && _galleryScene.isLoaded, "the gallery scene loaded beside the wall");
            foreach (var root in _galleryScene.GetRootGameObjects())
            {
                foreach (var cam in root.GetComponentsInChildren<Camera>(true)) cam.enabled = false;
                foreach (var ear in root.GetComponentsInChildren<AudioListener>(true)) ear.enabled = false;
                _gallery ??= root.GetComponentInChildren<ComponentGalleryHarness>(true);
            }
            Assert.IsNotNull(_gallery, "the gallery scene holds ComponentGalleryHarness");
            _gallery.GetComponent<UIDocument>().sortingOrder = 1000f;
            yield return null;
        }

        private IEnumerator CloseGallery()
        {
            _gallery = null;
            if (_galleryScene.IsValid() && _galleryScene.isLoaded) yield return SceneManager.UnloadSceneAsync(_galleryScene);
            _galleryScene = default;
        }

        private IEnumerator MeasurePage(string page, string look, List<string> lines, List<string> red, ISet<string> skipped)
        {
            var root = _gallery.GetComponent<UIDocument>().rootVisualElement;
            var done = new HashSet<VisualElement>();
            var scroll = root.Query<ScrollView>().ToList().FirstOrDefault(s => s.mode != ScrollViewMode.Horizontal && s.contentContainer.layout.height > s.contentViewport.layout.height + 1f);
            float reach = scroll == null ? 0f : scroll.contentContainer.layout.height - scroll.contentViewport.layout.height;
            float step = scroll == null ? 1f : Mathf.Max(100f, scroll.contentViewport.layout.height * 0.8f);
            int measured = 0;
            for (int window = 0; window < 8; window++)
            {
                if (scroll != null)
                {
                    scroll.scrollOffset = new Vector2(scroll.scrollOffset.x, Mathf.Min(window * step, reach));
                    yield return Frames(4);
                }
                var parts = FindParts(root, page, skipped).Where(p => !done.Contains(p.Face) && InView(p.Face, Inner(p))).ToList();
                foreach (var level in parts.GroupBy(p => p.Level).OrderBy(g => g.Key))
                {
                    var group = level.ToList();
                    HideFades(root);
                    foreach (var p in group) FaceOf(p);
                    yield return Frames(3);
                    Color32[] shown = null, bare = null;
                    int w = 0, h = 0;
                    yield return Grab(t => { shown = t.GetPixels32(); w = t.width; h = t.height; });
                    foreach (var p in group) HideOne(p.Face);
                    yield return Frames(3);
                    yield return Grab(t => bare = t.GetPixels32());
                    foreach (var p in group)
                    {
                        done.Add(p.Face);
                        measured++;
                        Judge(page, look, p, Read(shown, bare, w, h, Pixels(p.Face.panel, Inner(p), h), p, out var token), token, lines, red);
                    }
                    Restore();
                    yield return Frames(2);
                }
                if (scroll == null || window * step >= reach) break;
            }
            if (scroll != null) scroll.scrollOffset = Vector2.zero;
            if (measured == 0) red.Add(page + "|-|" + look + ": no surface part measured");
        }

        private static List<Part> FindParts(VisualElement root, string page, ISet<string> skipped)
        {
            var parts = new Dictionary<VisualElement, Part>();
            foreach (var v in root.Query<TsVolume>().ToList())
            {
                var face = v.parent;
                if (face == null || parts.ContainsKey(face) || !Showing(face)) continue;
                bool band = v.TopBand;
                if (v.Surface is { } s)
                {
                    if (s.Wash || s.Lit || s.Face == SurfaceRule.Accent || s.Face == SurfaceRule.Inverse) { skipped.Add(page + "|" + NameOf(face) + ": state tone (" + s.Face + ")"); continue; }
                }
                else if (!band && !(v.Kind != "" && face.resolvedStyle.backgroundColor.a > 0.01f)) continue;
                if (Skip(face, page, skipped)) continue;
                parts[face] = new Part { Face = face, Volume = v, Name = NameOf(face), Sunk = v.Surface is { Sunk: true }, Band = band };
            }
            foreach (var e in root.Query<VisualElement>().ToList())
            {
                if (parts.ContainsKey(e) || e is TsVolume || e.resolvedStyle.backgroundColor.a < 0.01f || !e.GetClasses().Any(c => FaceBlocks.Contains(c)) || !Showing(e)) continue;
                if (e.hierarchy.Children().Any(c => c is TsVolume)) continue;
                if (e.GetClasses().Any(c => StateWords.Any(c.Contains))) { skipped.Add(page + "|" + NameOf(e) + ": state tone"); continue; }
                if (Skip(e, page, skipped)) continue;
                parts[e] = new Part { Face = e, Name = NameOf(e) };
            }
            foreach (var p in parts.Values)
                for (var x = p.Face.parent; x != null; x = x.parent)
                    if (parts.ContainsKey(x)) p.Level++;
            return parts.Values.ToList();
        }

        private static bool Showing(VisualElement e)
        {
            if (e.panel == null || e.worldBound.width < MinSide || e.worldBound.height < MinSide) return false;
            for (var x = e; x != null; x = x.parent)
                if (x.resolvedStyle.display == DisplayStyle.None || x.resolvedStyle.visibility == Visibility.Hidden) return false;
            return true;
        }

        private static bool Skip(VisualElement face, string page, ISet<string> skipped)
        {
            string why = null;
            var classes = face.GetClasses().ToList();
            var image = face.resolvedStyle.backgroundImage;
            float opacity = 1f;
            for (var x = face; x != null; x = x.parent) opacity *= x.resolvedStyle.opacity;
            if (image.texture != null || image.sprite != null || image.renderTexture != null || image.vectorImage != null) why = "a picture";
            else if (face.Children().Any(c => c.resolvedStyle.position == Position.Absolute && c.resolvedStyle.backgroundImage.texture != null)) why = "a picture frame (its picture fills it)";
            else if (classes.Any(c => c.StartsWith("cg-"))) why = "the gallery's furniture";
            else if (classes.Any(c => NotSurfaceBlocks.Any(b => Block(c, b)) || NotSurfaceWords.Any(c.Contains))) why = "not a surface";
            else if (Above(face).Any(x => x.GetClasses().Any(c => OnPictures.Any(b => Block(c, b))))) why = "on a picture";
            else if (opacity < 0.99f) why = "faded (opacity " + Num(opacity) + ")";
            else if (page == "Celebrations" && !Above(face).Prepend(face).Any(x => x.ClassListContains("ts-celebrate"))) why = "under the celebration's veil (its page measures the celebration only)";
            if (why == null) return false;
            skipped.Add(page + "|" + NameOf(face) + ": " + why);
            return true;
        }

        private static bool Block(string c, string block) => c == block || c.StartsWith(block + "-") || c.StartsWith(block + "_");

        private static IEnumerable<VisualElement> Above(VisualElement e)
        {
            for (var x = e.parent; x != null; x = x.parent) yield return x;
        }

        private static string NameOf(VisualElement e)
        {
            string block = e.GetClasses().FirstOrDefault(c => c.StartsWith("ts-"));
            return e.GetType().Name + (string.IsNullOrEmpty(e.name) ? "" : "#" + e.name) + (block == null ? "" : " ." + block);
        }

        // the face's middle, away from its rim, corners, glint and sheen edge; a top band: its flat (held) top only
        private static Rect Inner(Part p)
        {
            var b = p.Face.worldBound;
            float ix = Mathf.Min(p.Face.resolvedStyle.borderTopLeftRadius + 2f, b.width * 0.3f);
            if (!p.Band) return Rect.MinMaxRect(b.xMin + ix, b.yMin + b.height * 0.3f, b.xMax - ix, b.yMax - b.height * 0.3f);
            float hold = p.Volume.TopHold, bottom = hold > 6f ? hold - 2f : Mathf.Max(4f, b.height * 0.08f);
            ix = Mathf.Max(ix, b.width * 0.1f);
            return Rect.MinMaxRect(b.xMin + ix, b.yMin + 2f, b.xMax - ix, b.yMin + Mathf.Min(bottom, b.height - 2f));
        }

        private static bool InView(VisualElement e, Rect inner)
        {
            if (inner.width < 2f || inner.height < 2f || !Inside(e.panel.visualTree.worldBound, inner)) return false;
            foreach (var x in Above(e))
                if (Clips(x) && !Inside(x.worldBound, inner)) return false;
            return true;
        }

        // no resolved overflow in UI Toolkit: a scroll viewport, or an inline overflow: hidden
        private static bool Clips(VisualElement e) =>
            e.ClassListContains(ScrollView.viewportUssClassName) || (e.style.overflow.keyword == StyleKeyword.Undefined && e.style.overflow.value == Overflow.Hidden);

        private static bool Inside(Rect outer, Rect inner) =>
            inner.xMin >= outer.xMin - 1f && inner.yMin >= outer.yMin - 1f && inner.xMax <= outer.xMax + 1f && inner.yMax <= outer.yMax + 1f;

        private void HideOne(VisualElement e)
        {
            if (e.resolvedStyle.visibility == Visibility.Hidden) return;
            Hide(e);
        }

        private void HideFades(VisualElement root)
        {
            foreach (var fade in root.Query(className: TsChipRow.Block + "__fade").ToList()) HideOne(fade);
        }

        // the part's face alone: every other child (words, icons, glint, nested parts) hidden, its own words clear
        private void FaceOf(Part p)
        {
            foreach (var child in p.Face.hierarchy.Children().ToList())
                if (child != p.Volume) HideOne(child);
            if (p.Face is TextElement)
            {
                p.Face.style.color = Color.clear;
                _inked.Add(p.Face);
            }
        }

        private static IEnumerator Grab(System.Action<Texture2D> use)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            yield return new WaitForEndOfFrame();
            var shot = ScreenPrint.Take();
            try { use(shot); }
            finally { Object.Destroy(shot); }
        }

        // (seen share of the tint over the ground, median colour error against tint-at-token over the ground), 0-1
        private static (float Seen, float Error) Read(Color32[] shown, Color32[] bare, int width, int height, RectInt r, Part p, out (Color Tint, float A)? token)
        {
            token = null;
            if (!ThemeController.TryResolverFor(p.Face, out var theme) || !theme.TryColour(SurfaceRule.GlassTint, out var tint) || !theme.TryNumber(SurfaceRule.GlassA, out float a))
                return (float.NaN, float.NaN);
            token = (tint, a);
            var alphas = new List<float>();
            var errors = new List<float>();
            float tr = tint.r * 255f, tg = tint.g * 255f, tb = tint.b * 255f;
            for (int y = Mathf.Max(0, r.yMin); y < Mathf.Min(height, r.yMax); y++)
                for (int x = Mathf.Max(0, r.xMin); x < Mathf.Min(width, r.xMax); x++)
                {
                    var s = shown[y * width + x];
                    var b = bare[y * width + x];
                    float dr = tr - b.r, dg = tg - b.g, db = tb - b.b, dd = dr * dr + dg * dg + db * db;
                    errors.Add(Mathf.Max(Mathf.Abs(s.r - b.r - a * dr), Mathf.Max(Mathf.Abs(s.g - b.g - a * dg), Mathf.Abs(s.b - b.b - a * db))) / 255f);
                    if (dd >= MinGround * MinGround) alphas.Add(((s.r - b.r) * dr + (s.g - b.g) * dg + (s.b - b.b) * db) / dd);
                }
            if (errors.Count == 0) return (float.NaN, float.NaN);
            errors.Sort();
            float error = errors[errors.Count / 2];
            if (alphas.Count < Mathf.Max(6, errors.Count / 3)) return (float.NaN, error);
            alphas.Sort();
            return (alphas[alphas.Count / 2], error);
        }

        private static void Judge(string page, string look, Part p, (float Seen, float Error) read, (Color Tint, float A)? token, List<string> lines, List<string> red)
        {
            var (seen, error) = read;
            float a = token?.A ?? float.NaN;
            bool stacked = p.Sunk && p.Level > 0;
            string verdict = token == null ? "no glass token"
                : float.IsNaN(error) ? "not read"
                : stacked ? (float.IsNaN(seen) || seen >= SunkFloor ? "ok (sunk on a surface: not clear)" : "clear")
                : !float.IsNaN(seen) ? (Mathf.Abs(seen - a) <= Tolerance ? "ok" : "off")
                : error <= Tolerance ? "ok (ground near the tint: colour)" : "off (colour)";
            lines.Add("{\"page\":\"" + page + "\",\"look\":\"" + look + "\",\"part\":\"" + Esc(p.Name) + "\",\"level\":" + p.Level + ",\"sunk\":" + (p.Sunk ? "true" : "false")
                + ",\"band\":" + (p.Band ? "true" : "false") + ",\"token\":" + Num(a) + ",\"seen\":" + Num(seen) + ",\"colour_error\":" + Num(error) + ",\"verdict\":\"" + verdict + "\"}");
            if (!verdict.StartsWith("ok"))
                red.Add(page + "|" + p.Name + "|" + look + ": seen " + Num(seen) + " vs token " + Num(a) + " (colour error " + Num(error) + (stacked ? ", sunk on a surface" : "") + ", " + verdict + ")");
        }

        private static string Num(float v) => float.IsNaN(v) ? "null" : v.ToString("0.###", CultureInfo.InvariantCulture);

        private static string Esc(string s) => s.Replace("\\", "\\\\").Replace("\"", "'");

        private IEnumerator Print(string phase, string name, string look)
        {
            yield return CardTestInput.EffectsDone();
            yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForEndOfFrame();
            var shot = ScreenPrint.Take();
            try
            {
                string png = ScreenPrint.Write(shot, Raw + "/" + phase, name + "_" + look + ".png");
                File.WriteAllText(png.Substring(0, png.Length - 4) + ".rects", Rects(shot.height));
            }
            finally { Object.Destroy(shot); }
        }

        private string Rects(int shotH)
        {
            var sb = new StringBuilder();
            var roots = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Where(d => d.rootVisualElement?.panel != null).Select(d => d.rootVisualElement);
            foreach (var root in roots)
            {
                foreach (var e in root.Query(className: TsWash.GroundClass).ToList()) Line(sb, "wash", e, shotH);
                foreach (var e in root.Query<TsMediaTile>().ToList()) Line(sb, "tile", e, shotH);
            }
            return sb.ToString();
        }

        private static void Line(StringBuilder sb, string kind, VisualElement e, int shotH)
        {
            if (e.panel == null || e.resolvedStyle.display == DisplayStyle.None || e.worldBound.width < 4f || e.worldBound.height < 4f) return;
            var r = Pixels(e, shotH, 0f, 0f);
            sb.Append(kind).Append(' ').Append(r.x).Append(' ').Append(shotH - r.yMax).Append(' ').Append(r.width).Append(' ').Append(r.height).Append('\n');
        }

        private static IEnumerator FrameTime(List<string> into, string look)
        {
            var times = new List<float>();
            for (int i = 0; i < 240; i++)
            {
                yield return null;
                times.Add(Time.unscaledDeltaTime * 1000f);
            }
            times.Sort();
            into.Add(string.Format(CultureInfo.InvariantCulture, "{0} median {1:0.00} ms p90 {2:0.00} ms", look, times[times.Count / 2], times[times.Count * 9 / 10]));
        }

        [UnityTest, Explicit("prints: U-KIT-GLASS-SEEN real app")]
        public IEnumerator Prints_TheRealApp_FourLooks([Values("before", "spike", "after")] string phase)
        {
            var frames = new List<string>();
            foreach (var (style, mode) in Looks)
            {
                yield return FlatWall(2f);
                string look = Look(style, mode);
                yield return CardTestInput.Settle(0.5f);
                yield return Print(phase, "home_markers", look);
                yield return FlatWall();
                yield return CardTestInput.Settle(0.4f);
                yield return Print(phase, "home_rest", look);
                yield return FrameTime(frames, look);

                yield return FlatWall(2f);
                var at = Marker(Painting).transform.position;
                float d = Vector3.Dot(at - Cam.transform.position, Cam.transform.forward);
                Cam.transform.position += at - Cam.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, d));
                yield return Frames(4);
                Assert.IsTrue(OnTapHost.Tap(Session, Painting), "On tap opened");
                yield return new WaitForSecondsRealtime(0.8f);
                yield return Print(phase, "ontap", look);
                OnTap.Close(false);
                yield return Frames(4);

                yield return OpenCard(SheetStopRule.Stop.Half);
                yield return Print(phase, "card_half_about", look);
                yield return OpenCard(SheetStopRule.Stop.Full);
                yield return ToSection("about");
                yield return Print(phase, "card_full_about", look);
                yield return ToSection("stories");
                yield return Print(phase, "card_full_stories", look);

                Assert.IsTrue(Card.OpenMedia(Card.MediaSetOf(MediaSet.PlacePrefix + Painting), "", null, MediaOrigin.Kind.CardBar), "the bar's Media");
                yield return CardTestInput.Settle(0.8f);
                yield return Print(phase, "media_gallery", look);
                MediaService.Of(Session).Close();
                Router.ClosePath();
                SelectionEventBus.Clear();
                yield return CardTestInput.Settle(0.5f);

                Router.Open(GuideActions.Panel);
                yield return CardTestInput.Settle(0.6f);
                yield return Print(phase, "dock", look);
                Router.Close(GuideActions.Panel);
                yield return Frames(6);
            }
            File.WriteAllText(TestEvidence.PathFor(Raw + "/" + phase, "frame_time.txt"), string.Join("\n", frames) + "\n");
        }

        public static readonly (string Id, string Name)[] PaperOptions =
        {
            ("A", "opaque (today)"), ("B", "flat 0.97"), ("C", "flat 0.90"), ("D", "dc-13"), ("E", "Veil, centred"), ("F", "Veil, to the edge"),
        };

        public const float Dc13 = 0.84f, VeilLow = 0.80f, VeilHigh = 0.97f;

        private static Color Seen(Color tint, float alpha, VisualElement over)
        {
            var c = ThemeColour.WithAlpha(tint, alpha);
            var ground = TsGlassSource.App?.GroundAt(over.worldBound);
            return ground is { } g ? VolumeRule.Seen(c, g) : c;
        }

        private FadeOptions Ramp(VisualElement over, Color tint, params (float At, float Alpha)[] stops)
        {
            float h = over.worldBound.height;
            return new FadeOptions(stops.Select(s => new FadeStop(s.At * h, Seen(tint, s.Alpha, over))).ToList());
        }

        private void Option(string id)
        {
            var paper = Paper(Sheet.Root);
            var top = Sheet.Head?.Query<TsVolume>().ToList().FirstOrDefault(v => v.TopBand);
            var nav = Sheet.Root.Q<TsNavBar>();
            var navGlass = GlassOf(nav);
            if (id == "A" || paper == null) return;
            if (top != null) { _band = top; _hold = top.TopHold; }
            var tint = paper.resolvedStyle.backgroundColor;
            tint.a = 1f;
            paper.style.backgroundColor = ThemeColour.WithAlpha(tint, 0f);
            _hidden.Add(paper);
            if (navGlass != null) Hide(navGlass);
            var viewport = Sheet.Stack.Scroll.contentViewport;
            var bar = navGlass?.parent ?? nav;
            if (id == "B" || id == "C" || id == "D")
            {
                float a = id == "B" ? 0.97f : id == "C" ? 0.90f : Dc13;
                Under(viewport, Ramp(viewport, tint, (0f, a)));
                Under(bar, Ramp(bar, tint, (0f, a)));
                if (top != null) top.TopMax = a;
                return;
            }
            if (id == "E")
            {
                Under(viewport, Ramp(viewport, tint, (0f, VeilLow), (0.5f, VeilHigh), (1f, VeilLow)));
                Under(bar, Ramp(bar, tint, (0f, VeilLow), (0.5f, VeilHigh), (1f, VeilLow)));
                if (top != null) { top.TopMax = VeilHigh; top.TopHold = 0.5f; }
                return;
            }
            Under(viewport, Ramp(viewport, tint, (0f, VeilLow), (0.35f, VeilHigh), (1f, VeilHigh)));
            Under(bar, Ramp(bar, tint, (0f, VeilLow), (0.5f, VeilHigh), (1f, VeilHigh)));
            if (top != null) top.TopMax = VeilHigh;
        }

        private void Under(VisualElement host, FadeOptions fade)
        {
            if (host == null) return;
            var layer = new VisualElement { name = "glass-seen-option", pickingMode = PickingMode.Ignore };
            layer.style.position = Position.Absolute;
            layer.style.left = layer.style.right = layer.style.top = layer.style.bottom = 0f;
            layer.AddManipulator(new FadePainter(fade));
            host.Insert(0, layer);
            _added.Add(layer);
        }

        [UnityTest, Explicit("prints: U-KIT-GLASS-SEEN paper options")]
        public IEnumerator Prints_PaperOptions_FourLooks()
        {
            yield return FlatWall();
            foreach (var (style, mode) in Looks)
            {
                string look = Look(style, mode);
                yield return OpenCard(SheetStopRule.Stop.Full);
                yield return ToSection("about");
                Sheet.Stack.Scroll.scrollOffset += new Vector2(0f, 120f);
                yield return CardTestInput.Settle(0.6f);
                foreach (var (id, _) in PaperOptions)
                {
                    Option(id);
                    yield return Frames(4);
                    yield return Print("options", "paper_" + id, look);
                    Restore();
                    yield return Frames(3);
                }
            }
        }
    }
}
