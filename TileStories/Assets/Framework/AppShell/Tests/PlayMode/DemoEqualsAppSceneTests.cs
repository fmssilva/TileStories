// Demo = app (U-KIT-ONE-LOOK, acceptance 3): each kit part resolves the same style in its App tab demo row and in the real LivingRoom page, 4 looks.
// Key fields: size, colour, opacity, radius, the nav bar's indicator (Shown: Indicator, Fill, Depth) and the top bar band's gradient (TsVolume colour, max, hold).
// Demo side: the gallery scene loaded beside the wall (its camera off, its document on top), ComponentGalleryHarness.Show(page, look) per canonical demo.
// App side: each real state visited once, the 4 looks switched inside it. Out: TestEvidence/rounds/U-KIT-ONE-LOOK/demo_vs_app.json (+ crops, Explicit).
// Left out: the path list (no demo page opens one: DemoPathRouter lists no rows, so PathListView.Open shows nothing).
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
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;
using Page = TileStories.DevTools.ComponentGalleryHarness.Page;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class DemoEqualsAppSceneTests : SearchSceneFixture
    {
        private const string Round = "rounds/U-KIT-ONE-LOOK", Crops = Round + "/demo_vs_app", Painting = "painting";
        private const float Pt = 0.75f, Fine = 0.01f, Channel = 0.02f;
        private const int Pad = 12;

        public static readonly string[] Parts = { "main_bar", "card_bar", "top_page", "top_picture", "top_text", "dock_head", "search", "on_tap", "card_paper", "best_of" };

        // The canonical demo of each part (U-KIT-ONE-LOOK, ONE look per variant): its page and how to find it there
        private static readonly (string Part, Page Page, System.Func<VisualElement, VisualElement> Find)[] Demos =
        {
            ("main_bar", Page.DemoComponents, r => r.Q<TsNavBar>("main-closed")),
            ("top_page", Page.DemoTopBarsPage, r => r.Q<TsTopBar>("top-page")),
            ("top_picture", Page.DemoTopBarsMore, r => r.Q<TsTopBar>("top-card")),
            ("dock_head", Page.Sheet, r => r.Q<TsSheet>("sheet-media")), // the gallery's dock as the app shows it on the wall: its head line held, media in it (W4c)
            ("search", Page.DemoV12HomeBar, r => r.Q<TsField>("search-bar")),
            ("on_tap", Page.DemoV12OnTap, r => r.Q<TsPlaceFloat>("v12-place-float")),
            ("best_of", Page.Media, r => r.Q("cg-best-of-" + BuiltInBlocks.MediaPreviewBestOf)), // the card's Best of through its own MediaPreviewView
        };
        // card_bar, card_paper and top_text: the card gallery (CardGalleryHarness, its wall the glass source) showing the app's own painting POI, its bar
        // the card's own NavBarView (U-KIT-LAYERS W4, W4c)

        private sealed class Seen : Dictionary<string, Dictionary<string, object>> { }

        private readonly struct Shown
        {
            public readonly string Part;
            public readonly VisualElement Element;
            public readonly UIDocument World;

            public Shown(string part, VisualElement element, UIDocument world = null)
            {
                Part = part;
                Element = element;
                World = world;
            }

            public void Deconstruct(out string part, out VisualElement element, out UIDocument world)
            {
                part = Part;
                element = Element;
                world = World;
            }
        }

        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private PoiCardSheetView Sheet => Card.Sheet;
        private MediaService Media => MediaService.Of(Session);

        private ComponentGalleryHarness _gallery;
        private Scene _galleryScene;
        private CardGalleryHarness _cards;
        private Scene _cardScene;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            yield return CloseGallery();
            yield return CloseCards();
            if (Session != null && Media.IsOpen) Media.Close();
            if (Session != null) OnTap.Close(false);
            if (Card != null && Sheet.Takeover.IsOpen) Sheet.Takeover.Close();
            if (Router != null)
            {
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                Router.ClosePath();
                if (Router.View != RouterRule.Main) Router.Go(RouterRule.Main);
            }
            SelectionEventBus.Clear();
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            PickLook("premium", "light");
            yield return CardTestInput.Settle(0.3f);
        }

        [UnityTest]
        public IEnumerator EachPart_ResolvesTheSameStyle_InItsDemoRow_AndInTheRealApp_InTheFourLooks()
        {
            var demo = new Seen();
            var app = new Seen();
            yield return DemoSide(demo, false);
            yield return CardSide(demo, false);
            yield return AppSide(app, false);
            var red = Compare(demo, app);
            File.WriteAllText(TestEvidence.PathFor(Round, "demo_vs_app.json"), Json(demo, app, red));
            Assert.IsEmpty(red, "demo row = real page, per part and look:\n" + string.Join("\n", red));
        }

        [UnityTest, Explicit("prints: U-KIT-ONE-LOOK demo vs app")]
        public IEnumerator Prints_DemoVsApp()
        {
            var demo = new Seen();
            var app = new Seen();
            yield return DemoSide(demo, true);
            yield return CardSide(demo, true);
            yield return AppSide(app, true);
            File.WriteAllText(TestEvidence.PathFor(Round, "demo_vs_app.json"), Json(demo, app, Compare(demo, app)));
        }

        // A full page over the open card (U-KIT-LAYERS W4b, the developer's pick): A = the card not drawn under the page (TakeoverView.Cover),
        // B = the card under the page (before W4). Timeline and Story open in the card's full page; the Media gallery opens in its own page slot.
        [UnityTest, Explicit("prints: U-KIT-LAYERS full page A vs B"), Timeout(600000)]
        public IEnumerator Prints_FullPage_AVsB()
        {
            const string Into = "rounds/U-KIT-LAYERS/walk/fullpage";
            var cover = typeof(TakeoverView).GetMethod("Cover", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(cover, "TakeoverView.Cover");
            foreach (var (style, mode) in new[] { ("premium", "dark"), ("playful", "light") })
            {
                string look = PickLook(style, mode);
                yield return FlatWall();
                yield return OpenCard();
                Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                yield return CardTestInput.Settle(0.4f);
                yield return ScreenPrint.Save(Into, "card_" + look + ".png", 0.3f);
                var blocks = Sheet.Context.Poi.card.blocks;
                foreach (var (name, kind) in new[] { ("timeline", BuiltInBlocks.TimelineKind), ("story", BuiltInBlocks.StoryKind) })
                {
                    var block = blocks.FirstOrDefault(b => b.kind == kind);
                    if (block == null) { Debug.Log("[FullPage] no " + kind + " block on " + Painting); continue; }
                    Sheet.OpenFullView(block.key);
                    yield return CardTestInput.Settle(0.5f);
                    yield return CardTestInput.EffectsDone();
                    if (!Sheet.Takeover.IsOpen) { Debug.Log("[FullPage] " + kind + " did not open the full page"); continue; }
                    yield return ScreenPrint.Save(Into, name + "_" + look + "_A.png", 0.3f);
                    cover.Invoke(Sheet.Takeover, new object[] { false });
                    yield return Frames(4);
                    yield return ScreenPrint.Save(Into, name + "_" + look + "_B.png", 0.3f);
                    Sheet.Takeover.Close();
                    yield return CardTestInput.Settle(0.5f);
                    yield return CardTestInput.EffectsDone();
                    yield return ScreenPrint.Save(Into, name + "_" + look + "_closed.png", 0.3f);
                }
                Assert.IsTrue(Card.OpenMedia(Card.MediaSetOf(MediaSet.PlacePrefix + Painting), "", null, MediaOrigin.Kind.CardBar), "the bar's Media");
                yield return CardTestInput.Settle(0.8f);
                yield return CardTestInput.EffectsDone();
                yield return ScreenPrint.Save(Into, "media_" + look + "_today.png", 0.3f);
                Media.Close();
                Router.ClosePath();
                yield return CardTestInput.Settle(0.4f);
            }
        }

        // ---------- the demo side ----------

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

        private IEnumerator DemoSide(Seen into, bool print)
        {
            yield return OpenGallery();
            var root = _gallery.GetComponent<UIDocument>().rootVisualElement;
            for (int i = 0; i < ComponentGalleryHarness.Looks.Length; i++)
            {
                var (style, mode) = ComponentGalleryHarness.Looks[i];
                string look = PickLook(style, mode);
                foreach (var (part, page, find) in Demos)
                {
                    _gallery.Show(page, i);
                    yield return Frames(6);
                    yield return CardTestInput.Settle(page == Page.TplAr || page == Page.Sheet ? 0.6f : 0.25f);
                    var e = find(root);
                    into[Key(part, look)] = Read(e);
                    if (!print || e == null) continue;
                    IntoView(e);
                    yield return Frames(4);
                    yield return Snap(look, "demo", new Shown(part, e));
                }
            }
            yield return CloseGallery();
        }

        // the card demo: the card gallery beside the wall, the same POI and wall picture as the app, its card at Full, at rest and read
        private IEnumerator CardSide(Seen into, bool print)
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(FrameworkPaths.CardGalleryScene, new LoadSceneParameters(LoadSceneMode.Additive));
#else
            Assert.Ignore("Needs the Editor to load the gallery scene by path.");
#endif
            _cardScene = SceneManager.GetSceneByPath(FrameworkPaths.CardGalleryScene);
            Assert.IsTrue(_cardScene.IsValid() && _cardScene.isLoaded, "the card gallery scene loaded beside the wall");
            foreach (var root in _cardScene.GetRootGameObjects())
            {
                foreach (var cam in root.GetComponentsInChildren<Camera>(true)) cam.enabled = false;
                foreach (var ear in root.GetComponentsInChildren<AudioListener>(true)) ear.enabled = false;
                _cards ??= root.GetComponentInChildren<CardGalleryHarness>(true);
            }
            Assert.IsNotNull(_cards, "the card gallery scene holds CardGalleryHarness");
            _cards.GetComponent<UIDocument>().sortingOrder = 1000f;
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            AppScreensSettings screens = null;
            var read = Session.Documents.Read(AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            _cards.EnsureBuilt();
            _cards.ShowWall(AppLaunchHost.Picture(Session, screens));
            _cards.Media.Fallback = new ResourcesMediaSource(Session.Config.card_settings.media_resources_path); // the POI's own pictures
            _cards.PlaceMedia = MediaService.Of(Session).SetOf(MediaSet.PlacePrefix + Painting); // the place's media set, as PoiCardHost gives it (its Media tab, its pictures; W4c)
            var wall = JsonUtility.FromJson<WallConfigData>(JsonUtility.ToJson(Session.Config));
            var poi = wall.pois.First(p => p.id == Painting);
            wall.pois.Remove(poi);
            _cards.AsTheApp = true; // the app's own parts around the card (its guide panel, map / ⌄ keys, ✦)
            _cards.ShowPoi(poi, wall, null, SheetStopRule.Stop.Full);
            var sheet = _cards.Sheet;
            yield return CardTestInput.UntilSettled(sheet, 0.6f);
            foreach (var (style, mode) in ComponentGalleryHarness.Looks)
            {
                string look = PickLook(style, mode);
                sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                yield return Frames(6);
                yield return CardTestInput.Settle(0.4f);
                var paper = sheet.Root.Q(className: TsSheet.PaperClass);
                into[Key("card_paper", look)] = Read(paper);
                if (print && paper != null) yield return Snap(look, "demo", new Shown("card_paper", paper));
                var bar = sheet.Slots.Bar.Drawing;
                into[Key("card_bar", look)] = Read(bar);
                if (print) yield return Snap(look, "demo", new Shown("card_bar", bar));
                sheet.Stack.Scroll.scrollOffset = new Vector2(0f, sheet.Stack.HeaderView.HeroTitleBottom() + 120f);
                yield return Frames(6);
                yield return CardTestInput.Settle(0.4f);
                into[Key("top_text", look)] = Read(sheet.Head);
                if (print) yield return Snap(look, "demo", new Shown("top_text", sheet.Head));
            }
            yield return CloseCards();
        }

        private IEnumerator CloseCards()
        {
            _cards = null;
            if (_cardScene.IsValid() && _cardScene.isLoaded) yield return SceneManager.UnloadSceneAsync(_cardScene);
            _cardScene = default;
        }

        private static void IntoView(VisualElement e)
        {
            for (var p = e.parent; p != null; p = p.parent)
                if (p is ScrollView scroll) scroll.ScrollTo(e);
        }

        // ---------- the app side ----------

        private IEnumerator AppSide(Seen into, bool print)
        {
            yield return FlatWall();
            yield return EachLook(look => new Shown[] { new Shown("main_bar", Main.Bar), new Shown("search", Search) }, into, print);

            yield return FlatWall(2f);
            var at = Marker(Painting).transform.position;
            float d = Vector3.Dot(at - Cam.transform.position, Cam.transform.forward);
            Cam.transform.position += at - Cam.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, d));
            yield return Frames(4);
            foreach (var (style, mode) in ComponentGalleryHarness.Looks)
            {
                string look = PickLook(style, mode);
                yield return CardTestInput.Settle(0.4f);
                Assert.IsTrue(OnTapHost.Tap(Session, Painting), "On tap opened");
                yield return new WaitForSecondsRealtime(0.8f);
                var place = OnTap.View?.Float;
                into[Key("on_tap", look)] = Read(place);
                if (print && place != null) yield return Snap(look, "app", new Shown("on_tap", place, OnTap.Panel.Document));
                OnTap.Close(false);
                yield return Frames(4);
            }

            yield return FlatWall();
            yield return OpenCard();
            yield return EachLook(look =>
            {
                Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                return new Shown[] { new Shown("card_bar", Sheet.Slots.Bar.Drawing), new Shown("card_paper", Sheet.Root.Q(className: TsSheet.PaperClass)), new Shown("top_picture", Sheet.Head) };
            }, into, print);
            yield return EachLook(look =>
            {
                Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, Sheet.Stack.HeaderView.HeroTitleBottom() + 120f);
                return new Shown[] { new Shown("top_text", Sheet.Head) };
            }, into, print);
            yield return EachLook(look =>
            {
                Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                var best = Sheet.Root.Q(className: MediaPreviewView.Block + "--" + BuiltInBlocks.MediaPreviewBestOf);
                if (best != null) IntoView(best);
                return new Shown[] { new Shown("best_of", best) };
            }, into, print);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return Frames(4);

            string timeline = Sheet.Context.Poi.card.blocks.First(b => b.kind == BuiltInBlocks.TimelineKind).key;
            Sheet.OpenFullView(timeline);
            yield return CardTestInput.Settle(0.4f);
            yield return CardTestInput.EffectsDone();
            Assert.IsTrue(Sheet.Takeover.IsOpen, "precondition: the painting's timeline page is open");
            yield return EachLook(look => new Shown[] { new Shown("top_page", Sheet.Takeover.Bar) }, into, print);
            Sheet.Takeover.Close();
            yield return CardTestInput.Settle(0.4f);

            Assert.IsTrue(Card.OpenMedia(Card.MediaSetOf(MediaSet.PlacePrefix + Painting), "", null, MediaOrigin.Kind.CardBar), "the bar's Media");
            yield return CardTestInput.Settle(0.8f);
            Assert.IsTrue(Sheet.Flow.Shown, "precondition: the card's head with its disc");
            yield return CardTestInput.Tap(Sheet.Flow.Where.panel, Sheet.Flow.Where.worldBound.center);
            yield return CardTestInput.Settle(0.6f);
            yield return CardTestInput.EffectsDone();
            yield return EachLook(look => new Shown[] { new Shown("dock_head", MediaGalleryMount.Current?.Dock) }, into, print);
            Media.Close();
            Router.ClosePath();
            SelectionEventBus.Clear();
            yield return Frames(6);
        }

        private IEnumerator EachLook(System.Func<string, Shown[]> parts, Seen into, bool print)
        {
            foreach (var (style, mode) in ComponentGalleryHarness.Looks)
            {
                string look = PickLook(style, mode);
                yield return CardTestInput.Settle(0.4f);
                var shown = parts(look);
                yield return Frames(6);
                yield return CardTestInput.EffectsDone();
                foreach (var (part, e, _) in shown) into[Key(part, look)] = Read(e);
                if (print) yield return Snap(look, "app", shown.Where(s => s.Element != null).ToArray());
            }
        }

        private TsField Search => Main.Bar.panel?.visualTree.Q<TsField>("search-bar");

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

        private IEnumerator OpenCard()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
            yield return Frames(8);
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == Painting, "precondition: the painting's card is open at Full");
        }

        // ---------- the resolved style ----------

        private static string Key(string part, string look) => part + "|" + look;

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static Dictionary<string, object> Read(VisualElement e)
        {
            var f = new Dictionary<string, object>();
            if (e?.panel == null || e.resolvedStyle.display == DisplayStyle.None || !(e.worldBound.width > 0f))
            {
                f["shown"] = false;
                return f;
            }
            f["shown"] = true;
            f["opacity"] = SeenOpacity(e);
            switch (e)
            {
                case TsNavBar nav:
                    f["indicator"] = nav.Shown.Indicator;
                    f["fill"] = nav.Shown.Fill;
                    f["shape"] = nav.Shown.Shape;
                    f["depth"] = nav.Shown.Depth;
                    f["height"] = nav.BarHeight;
                    f["radius"] = nav.CornerRadius;
                    f["disc"] = nav.DiscSize;
                    Face(f, "", nav);
                    break;
                case TsTopBar bar:
                    Top(f, "", bar, true);
                    Under(f, bar);
                    break;
                case TsSheet dock:
                    Top(f, "head ", dock.Top, false);
                    Face(f, "dock ", dock.Surface, own: true);
                    f["dock radius"] = dock.Surface.resolvedStyle.borderTopLeftRadius;
                    f["dock width/screen"] = Share(dock.Surface);
                    break;
                case TsField field:
                    f["height"] = field.layout.height;
                    f["radius"] = field.resolvedStyle.borderTopLeftRadius;
                    f["background"] = field.resolvedStyle.backgroundColor;
                    Face(f, "", field);
                    break;
                case TsPlaceFloat place:
                    f["bunch"] = place.Bunch;
                    f["held shape"] = place.HeldShape;
                    // its width fits the words and the screen (layout, not look): not compared
                    f["held radius"] = place.HeldRadius;
                    Face(f, "", place);
                    break;
                default:
                    f["background"] = e.resolvedStyle.backgroundColor;
                    f["radius"] = e.resolvedStyle.borderTopLeftRadius;
                    var sheet = Up<TsSheet>(e);
                    if (sheet != null) f["sheet radius"] = sheet.Surface.resolvedStyle.borderTopLeftRadius;
                    break;
            }
            return f;
        }

        private static void Top(Dictionary<string, object> f, string p, TsTopBar bar, bool fullWidth)
        {
            if (bar == null) { f[p + "bar"] = "none"; return; }
            f[p + "form"] = bar.Form;
            f[p + "over media"] = bar.OverMedia;
            f[p + "row height"] = bar.Bar.layout.height;
            f[p + "background"] = bar.resolvedStyle.backgroundColor;
            if (fullWidth) f[p + "width/screen"] = Share(bar);
            var band = bar.TopBand?.Query<TsVolume>().ToList().FirstOrDefault();
            if (band == null) { f[p + "band"] = "none"; return; }
            f[p + "band"] = band.TopBand ? "top band" : "plain";
            f[p + "band colour"] = band.FaceColour;
            f[p + "band max"] = band.TopMax;
            // the hold is where the bar's own content ends (layout, not look): not compared
            f[p + "band glass"] = band.TopGlass;
            if (fullWidth) f[p + "band width/screen"] = Share(bar.TopBand);
        }

        // own: only the part's own face (a volume right under it), not the first face of a part seated in it
        private static void Face(Dictionary<string, object> f, string p, VisualElement within, bool own = false)
        {
            var v = within?.Query<TsVolume>().ToList().FirstOrDefault(x => x.Surface != null && x.parent != null && x.parent.worldBound.width > 0f && (!own || x.parent == within));
            if (v == null) { f[p + "face"] = "none"; return; }
            var s = v.Surface.Value;
            f[p + "face"] = s.Face + (s.Glass ? " glass" : "") + (s.Gradient ? " gradient" : "") + (s.Sunk ? " sunk" : "");
            f[p + "face colour"] = v.FaceColour;
            f[p + "face radius"] = v.parent.resolvedStyle.borderTopLeftRadius;
            // what the eye gets (U-KIT-LAYERS W4): the wall seen through the one glass, or a face stacked on a ground, at the seen alpha
            // a glass face reads as its token only over the wall: painted through the source, or laid (VolumeRule.Seen) over the wall's colour
            var source = typeof(TsVolume).GetField("_source", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(v) as TsGlassSource;
            bool overWall = v.PaintsGlass || source != null && (source.GroundAt(v.worldBound) != null || !source.HasWorld && source.GroundGuess != null);
            f[p + "seen"] = v.SeenFace.a <= 0f && !v.PaintsGlass ? "no face" : overWall ? "the glass over the wall" : "a face over the page ground";
            f[p + "seen alpha"] = Mathf.Round((overWall ? v.FaceColour.a : v.SeenFace.a) * 50f) / 50f;
            // painted through the source (the blurred wall, gamma-right) or laid as a flat colour over the wall's guess: the eye tells them apart in dark
            f[p + "glass drawn"] = v.PaintsGlass ? "painted" : source == null ? "no source" : source.GroundFor(SurfaceRule.GlassBlur) == null ? "laid (source has no picture)" : "laid (on " + GroundOf(v) + ")";
        }

        // the part a volume stacks on (as TsVolume.Ground): the first surfaced volume beside an ancestor
        private static string GroundOf(TsVolume v)
        {
            for (var e = v.parent?.parent; e != null; e = e.parent)
                foreach (var child in e.hierarchy.Children())
                    if (child is TsVolume g && g.Surface != null && g.Composite.a > 0f)
                        return Named(g.parent) + " seen " + g.SeenFace.a.ToString("0.##", CultureInfo.InvariantCulture) + (g.PaintsGlass ? " painted" : "") + " op " + SeenOpacity(g).ToString("0.##", CultureInfo.InvariantCulture)
                            + (Hidden(g) ? " hidden" : "") + " overlaps " + g.worldBound.Overlaps(v.worldBound) + " size " + g.worldBound.size;
            return "a ground";
        }

        private static bool Hidden(VisualElement e)
        {
            for (var x = e; x != null; x = x.parent) if (x.resolvedStyle.display == DisplayStyle.None || x.resolvedStyle.visibility == Visibility.Hidden) return true;
            return false;
        }

        private static string Named(VisualElement e) => e == null ? "?" : (string.IsNullOrEmpty(e.name) ? e.GetType().Name : e.name) + "." + string.Join(".", e.GetClasses().Take(2));

        // what a full page's ground is seen over (U-KIT-LAYERS W4): the wall, or a part painted under it
        private static void Under(Dictionary<string, object> f, VisualElement bar)
        {
            var page = Up<TsScreen>(bar);
            if (page == null) { f["page"] = "none"; return; }
            f["page ground"] = page.resolvedStyle.backgroundColor;
            f["page over"] = "the wall";
            for (VisualElement e = page; e.parent != null && e.parent != page.panel.visualTree; e = e.parent) // within its own document
            {
                int at = e.parent.hierarchy.IndexOf(e);
                for (int i = at - 1; i >= 0; i--)
                {
                    var under = e.parent.hierarchy[i];
                    if (under.resolvedStyle.display == DisplayStyle.None || under.resolvedStyle.visibility == Visibility.Hidden || SeenOpacity(under) <= 0f) continue;
                    if (!under.worldBound.Overlaps(page.worldBound)) continue;
                    bool painted = under.resolvedStyle.backgroundColor.a > 0.5f || under.Query<TsVolume>().ToList().Any(v => v.Surface != null && v.FaceColour.a > 0f && v.worldBound.Overlaps(page.worldBound));
                    if (painted && !(under is TsGlassSource) && !under.ClassListContains("ts-backdrop") && !(under is TsBackdrop)) { f["page over"] = "a painted part: " + Named(under); return; }
                }
            }
        }

        private static float SeenOpacity(VisualElement e)
        {
            float a = 1f;
            for (var x = e; x != null; x = x.parent) a *= x.resolvedStyle.opacity;
            return a;
        }

        private static float Share(VisualElement e)
        {
            float whole = e?.panel?.visualTree.worldBound.width ?? 0f;
            return whole > 0f ? e.worldBound.width / whole : float.NaN;
        }

        private static T Up<T>(VisualElement e) where T : VisualElement
        {
            for (var x = e; x != null; x = x.parent) if (x is T t) return t;
            return null;
        }

        private static List<string> Compare(Seen demo, Seen app)
        {
            var red = new List<string>();
            foreach (string part in Parts)
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    string key = Key(part, style + "_" + mode);
                    demo.TryGetValue(key, out var d);
                    app.TryGetValue(key, out var a);
                    if (d == null || a == null) { red.Add(key + ": not read (" + (d == null ? "demo" : "app") + ")"); continue; }
                    if (!(d["shown"] is true) || !(a["shown"] is true)) { red.Add(key + ": not on the screen (" + (d["shown"] is true ? "app" : "demo") + ")"); continue; }
                    foreach (string field in d.Keys.Union(a.Keys))
                    {
                        // the sheet a part sits in is its host's look: compared where both rows sit in one (a card block shown on a demo page has none)
                        if (field == "sheet radius" && d.ContainsKey(field) != a.ContainsKey(field)) continue;
                        string differs = Differ(field, d.TryGetValue(field, out var x) ? x : null, a.TryGetValue(field, out var y) ? y : null);
                        if (differs != null) red.Add(key + " " + field + ": demo " + differs);
                    }
                }
            return red;
        }

        private static string Differ(string field, object demo, object app)
        {
            if (demo == null || app == null) return demo == null ? "(none) vs " + Text(app) : Text(demo) + " vs (none)";
            if (demo is float a && app is float b)
            {
                if (float.IsNaN(a) && float.IsNaN(b)) return null;
                float tol = field.Contains("/screen") || field.Contains("opacity") || field.Contains("max") || field.Contains("hold") || field.Contains("depth") ? Fine : Pt;
                return Mathf.Abs(a - b) <= tol ? null : Text(a) + " vs " + Text(b);
            }
            if (demo is Color c && app is Color k)
                return Mathf.Abs(c.r - k.r) <= Channel && Mathf.Abs(c.g - k.g) <= Channel && Mathf.Abs(c.b - k.b) <= Channel && Mathf.Abs(c.a - k.a) <= Channel ? null : Text(c) + " vs " + Text(k);
            return Equals(demo, app) ? null : Text(demo) + " vs " + Text(app);
        }

        private static string Text(object v) => v switch
        {
            null => "null",
            float x => x.ToString("0.###", CultureInfo.InvariantCulture),
            Color c => "#" + ColorUtility.ToHtmlStringRGBA(c),
            bool b => b ? "true" : "false",
            _ => v.ToString(),
        };

        private static string Json(Seen demo, Seen app, List<string> red)
        {
            var sb = new StringBuilder("{\"at\":\"").Append(System.DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)).Append("\",\"parts\":[\n");
            bool first = true;
            foreach (string part in Parts)
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    string key = Key(part, style + "_" + mode);
                    if (!first) sb.Append(",\n");
                    first = false;
                    sb.Append("{\"part\":\"").Append(part).Append("\",\"look\":\"").Append(style).Append('_').Append(mode).Append("\",\"demo\":").Append(Fields(demo, key)).Append(",\"app\":").Append(Fields(app, key)).Append('}');
                }
            sb.Append("\n],\"red\":[");
            sb.Append(string.Join(",", red.Select(r => "\n\"" + r.Replace("\\", "\\\\").Replace("\"", "'") + "\"")));
            return sb.Append("\n]}\n").ToString();
        }

        private static string Fields(Seen side, string key)
        {
            if (!side.TryGetValue(key, out var f)) return "null";
            return "{" + string.Join(",", f.OrderBy(kv => kv.Key).Select(kv => "\"" + kv.Key + "\":" + (kv.Value is float x && !float.IsNaN(x) ? Text(x) : kv.Value is bool b ? Text(b) : "\"" + Text(kv.Value).Replace("\"", "'") + "\""))) + "}";
        }

        // ---------- the crops: the project print path, one frame per state and look ----------

        private IEnumerator Snap(string look, string side, params Shown[] parts)
        {
            yield return new WaitForSecondsRealtime(0.3f);
            yield return new WaitForEndOfFrame();
            var shot = ScreenPrint.Take();
            try
            {
                foreach (var (part, e, world) in parts)
                {
                    if (e?.panel == null) continue;
                    var r = Clamp(world != null ? WorldPixels(world, e) : Pixels(e, shot.height), shot.width, shot.height);
                    if (r.width <= 0 || r.height <= 0) continue;
                    var crop = new Texture2D(r.width, r.height, TextureFormat.RGBA32, false);
                    try
                    {
                        crop.SetPixels(shot.GetPixels(r.x, r.y, r.width, r.height));
                        crop.Apply();
                        string png = ScreenPrint.Write(crop, Crops, part + "_" + look + "_" + side + ".png");
                        File.WriteAllText(png.Substring(0, png.Length - 4) + ".json", string.Format(CultureInfo.InvariantCulture,
                            "{{\"part\":\"{0}\",\"look\":\"{1}\",\"side\":\"{2}\",\"x\":{3},\"y\":{4},\"w\":{5},\"h\":{6},\"shot_w\":{7},\"shot_h\":{8}}}\n",
                            part, look, side, r.x, shot.height - r.yMax, r.width, r.height, shot.width, shot.height));
                    }
                    finally { Object.Destroy(crop); }
                }
            }
            finally { Object.Destroy(shot); }
        }

        private static RectInt Pixels(VisualElement e, int shotH)
        {
            var origin = RuntimePanelUtils.ScreenToPanel(e.panel, Vector2.zero);
            float unit = RuntimePanelUtils.ScreenToPanel(e.panel, Vector2.right).x - origin.x;
            if (!(unit > 0f)) unit = 1f;
            var b = e.worldBound;
            int x0 = Mathf.FloorToInt((b.xMin - origin.x) / unit), x1 = Mathf.CeilToInt((b.xMax - origin.x) / unit);
            int top = Mathf.FloorToInt((b.yMin - origin.y) / unit), bottom = Mathf.CeilToInt((b.yMax - origin.y) / unit);
            return new RectInt(x0, shotH - bottom, x1 - x0, bottom - top);
        }

        private RectInt WorldPixels(UIDocument doc, VisualElement e)
        {
            var b = e.worldBound;
            var p = new[] { new Vector2(b.xMin, b.yMin), new Vector2(b.xMax, b.yMin), new Vector2(b.xMin, b.yMax), new Vector2(b.xMax, b.yMax) }
                .Select(c => (Vector2)Cam.WorldToScreenPoint(doc.transform.TransformPoint(new Vector3(c.x, c.y, 0f)))).ToList();
            int x0 = Mathf.FloorToInt(p.Min(v => v.x)), x1 = Mathf.CeilToInt(p.Max(v => v.x));
            int y0 = Mathf.FloorToInt(p.Min(v => v.y)), y1 = Mathf.CeilToInt(p.Max(v => v.y));
            return new RectInt(x0, y0, x1 - x0, y1 - y0);
        }

        private static RectInt Clamp(RectInt r, int w, int h)
        {
            int x0 = Mathf.Clamp(r.xMin - Pad, 0, w), x1 = Mathf.Clamp(r.xMax + Pad, 0, w);
            int y0 = Mathf.Clamp(r.yMin - Pad, 0, h), y1 = Mathf.Clamp(r.yMax + Pad, 0, h);
            return new RectInt(x0, y0, x1 - x0, y1 - y0);
        }
    }
}
