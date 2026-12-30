// U-CL SWEEP prints: every real page in four looks with census
// AT-240/241: each piece seen on the V8 glass or named. Out: TestEvidence/U-CL/sweep/<run>/<page>_<style>_<mode>.png|.tsv;
// the sheets come from plans/U-CL-SWEEP/sweep_sheets.py.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class V8SweepPrintsTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private static AppScreensHost AppHost => Object.FindFirstObjectByType<AppScreensHost>();
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private MediaService Media => MediaService.Of(Session);
        private string _folder = "", _suffix = "";

        [UnityTearDown]
        public IEnumerator BackHome()
        {
            if (Media != null && Media.IsOpen) Media.Close();
            OnTap.Close(false);
            AppHost?.ClearEntry();
            if (Main != null) { Main.GuidePanels.Pinned = null; Main.ArPop.Fold(); }
            if (Router != null)
            {
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                Router.ClosePath();
                if (Router.View != RouterRule.Main) Router.Go(RouterRule.Main, RouterRule.Closed, true);
            }
            SelectionEventBus.Clear();
            CardHost.Of(Session)?.UseMedia(null);
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            Look("premium", "light");
            yield return Frames(4);
            yield return CardTestInput.EffectsDone();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private void Begin(string run, string pair)
        {
            var parts = pair.Split('_');
            _folder = "U-CL/sweep/" + run;
            _suffix = "_" + Look(parts[0], parts[1]);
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

        private IEnumerator Shot(string page)
        {
            yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            string png = TestEvidence.PathFor(_folder, page + _suffix + ".png");
            try { File.WriteAllBytes(png, tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
            Assert.Greater(SurfaceCensus.Take(SurfaceCensus.Documents(), new Rect(0, 0, 390, 844)).Count, 0, page + ": the census saw the page");
            SurfaceCensus.Evidence(png);
        }

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return Frames();
        }

        private IEnumerator FlatWall()
        {
            AppScreensSettings screens = null;
            var read = Session.Documents.Read(AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, AppLaunchHost.Picture(Session, screens));
            UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(2f);
            yield return Frames(4);
            var at = Marker(Place).transform.position;
            float d = Vector3.Dot(at - Cam.transform.position, Cam.transform.forward);
            Cam.transform.position += at - Cam.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, d));
            yield return Frames(4);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Sweep_Entry([Values("before", "after")] string run,
            [Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            var before = CameraAccess.Port;
            CameraAccess.Port = new StandInCameraPermission { State = CameraPermission.Ask };
            AppLaunchHost.ArSession.enabled = false;
            try
            {
                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    Begin(run, pair);
                    AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
                    yield return Frames();
                    yield return Shot("entry_start");
                    AppLaunchHost.Hold();
                    AppLaunchHost.Ready();
                    yield return Frames();
                    yield return Shot("entry_consent");
                    yield return Tap(((ConsentView)AppHost.EntryPage).NoButton);
                    yield return Shot("entry_choose");
                    yield return Tap(((ChooseView)AppHost.EntryPage).GoButton);
                    yield return Tap(((ChooseView)AppHost.EntryPage).GoButton);
                    var hello = AppHost.EntryPage as HelloView;
                    Assert.IsNotNull(hello, "Azu's welcome");
                    yield return Shot("entry_hello");
                    yield return Tap(hello.GuidedButton);
                    Assert.IsNotNull(AppHost.EntryPage as CameraPageView, "the camera's panel");
                    yield return Shot("entry_camera");
                    AppHost.ClearEntry();
                    yield return Frames();
                }
            }
            finally
            {
                CameraAccess.Port = before;
                AppLaunch.Preset = LaunchPreset.Wall;
                AppLaunchHost.StartArWhenAllowed();
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Sweep_World([Values("before", "after")] string run,
            [Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                Begin(run, pair);
                yield return FlatWall();
                yield return Shot("world_home");
                yield return Tap(Main.TopButtons.First(b => b.name == "main-top-arstatus"));
                yield return Frames(30);
                Assert.IsNotNull(Main.ArPop.View.Panel, "the AR status panel");
                yield return Shot("world_arstatus");
                Main.ArPop.Fold();
                for (int i = 0; i < 600 && Main.ArPop.Open; i++) yield return null;
                Assert.IsTrue(OnTapHost.Tap(Session, Place), "On tap opened");
                yield return new WaitForSecondsRealtime(0.8f);
                yield return Shot("world_ontap");
                OnTap.Close(false);
                yield return Frames(4);
                Router.Go(RouterRule.Explore, RouterRule.Closed, true);
                yield return Frames(8);
                yield return Shot("world_explore");
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Sweep_Card([Values("before", "after")] string run,
            [Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                Begin(run, pair);
                for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
                SelectionEventBus.Select(Place);
                yield return CardTestInput.UntilSettled(Card.Sheet);
                Card.Sheet.SetStop(SheetStopRule.Stop.Half);
                yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
                yield return CardTestInput.EffectsDone();
                yield return Frames(8);
                Assert.IsTrue(Card.Sheet.IsOpen && Card.ShownPoiId == Place, "precondition: the card is open");
                yield return Shot("card_half");
                Router.Open(GuideActions.Panel);
                yield return CardTestInput.EffectsDone();
                yield return Frames(8);
                yield return Shot("guide_panel");
                Main.GuidePanels.Pinned = null;
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                yield return Frames(6);
                Card.Sheet.SetStop(SheetStopRule.Stop.Full);
                yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
                yield return CardTestInput.EffectsDone();
                yield return Frames(8);
                yield return Shot("card_full");
            }
        }

        // U-KIT-LAYERS W4c decision sheet «chrome over content» (print-time variants, nothing kept): (a) the one glass as today;
        // (b) the default glass +Default seen alpha everywhere; (c) the default unchanged + one step for chrome over content (+Step on the chrome's
        // glass and band); (d) (c) + a smooth fade of the chrome's face toward the content, the top-bar way. No blur (developer, 29 Dec: too costly).
        public const float Default = 0.10f, Step = 0.25f, FadeHeight = 32f;
        private static readonly System.Reflection.FieldInfo FaceField = typeof(TsVolume).GetField("_face", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        private static readonly System.Reflection.FieldInfo TopMaxField = typeof(TsVolume).GetField("_topMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        [UnityTest, Explicit("prints: U-KIT-LAYERS W4c chrome over content"), Timeout(900000)]
        public IEnumerator Prints_ChromeOverContent([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            Assert.IsNotNull(FaceField, "TsVolume._face");
            Assert.IsNotNull(TopMaxField, "TsVolume._topMax");
            var before = CameraAccess.Port;
            try
            {
                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    Begin("cco", pair);
                    // 1 the camera card over the world label (entry)
                    CameraAccess.Port = new StandInCameraPermission { State = CameraPermission.Ask };
                    AppLaunchHost.ArSession.enabled = false;
                    AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
                    yield return Frames();
                    AppLaunchHost.Hold();
                    AppLaunchHost.Ready();
                    yield return Frames();
                    yield return Tap(((ConsentView)AppHost.EntryPage).NoButton);
                    yield return Tap(((ChooseView)AppHost.EntryPage).GoButton);
                    yield return Tap(((ChooseView)AppHost.EntryPage).GoButton);
                    yield return Tap(((HelloView)AppHost.EntryPage).GuidedButton);
                    var camera = AppHost.EntryPage as CameraPageView;
                    Assert.IsNotNull(camera, "the camera's panel");
                    yield return Variants("camera_card", camera, false);
                    AppHost.ClearEntry();
                    CameraAccess.Port = before;
                    AppLaunch.Preset = LaunchPreset.Wall;
                    AppLaunchHost.StartArWhenAllowed();
                    yield return Frames(6);

                    // 2 the Guide panel over the hero title (card at Half, the panel open)
                    for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
                    SelectionEventBus.Select(Place);
                    yield return CardTestInput.UntilSettled(Card.Sheet);
                    Card.Sheet.SetStop(SheetStopRule.Stop.Half);
                    yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
                    yield return CardTestInput.EffectsDone();
                    Router.Open(GuideActions.Panel);
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(8);
                    var guide = new[] { Main.GuidePanels.Floating, Main.GuidePanels.OnCard, Main.GuidePanels.Main }
                        .FirstOrDefault(v => v != null && v.panel != null && v.resolvedStyle.display == DisplayStyle.Flex && v.worldBound.height > 0f);
                    Assert.IsNotNull(guide, "the Guide panel on the screen");
                    yield return Variants("guide_panel", guide, false);
                    Main.GuidePanels.Pinned = null;
                    foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                    yield return Frames(6);

                    // 3 the card bar over Quick facts (card at Full, at rest)
                    Card.Sheet.SetStop(SheetStopRule.Stop.Full);
                    yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(8);
                    yield return Variants("card_bar", Card.Sheet.Slots.Bar.Drawing, false);

                    // 4 the top bar over readable text: the first long line past the guide row (Quick facts) scrolled half under the bar
                    var scroll = Card.Sheet.Stack.Scroll;
                    scroll.scrollOffset = new Vector2(0f, Card.Sheet.Stack.HeaderView.HeroTitleBottom() + 120f);
                    yield return Frames(8);
                    var line = scroll.contentContainer.Query<Label>().ToList()
                        .FirstOrDefault(l => l.text != null && l.text.Length >= 24 && l.resolvedStyle.visibility == Visibility.Visible && l.worldBound.height > 0f
                            && l.worldBound.yMin > Card.Sheet.Head.worldBound.yMax + 140f);
                    Assert.IsNotNull(line, "a text line below the top bar");
                    scroll.scrollOffset += new Vector2(0f, line.worldBound.yMin - (Card.Sheet.Head.worldBound.yMax - line.worldBound.height * 0.6f));
                    yield return Frames(8);
                    yield return CardTestInput.EffectsDone();
                    yield return Variants("top_bar", Card.Sheet.Head, true);
                    Card.Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                }
            }
            finally
            {
                CameraAccess.Port = before;
                AppLaunch.Preset = LaunchPreset.Wall;
                AppLaunchHost.StartArWhenAllowed();
            }
        }

        // a, b, c of one chrome part; below: its fade goes down from its bottom edge (a top bar), else up from its top edge
        private IEnumerator Variants(string chrome, VisualElement part, bool below)
        {
            Assert.IsNotNull(part?.panel, chrome + ": on a panel");
            yield return CardTestInput.EffectsDone();
            yield return new WaitForSecondsRealtime(1f); // its entrance done: (a) at rest like the others
            yield return Frames(4);
            yield return VariantShot(chrome + "_a");
            var volumes = part.Query<TsVolume>().ToList().Where(v => v.FaceColour.a > 0f && v.parent != null && v.parent.worldBound.width > 0f).ToList();
            if (part.parent != null) volumes.AddRange(part.parent.hierarchy.Children().OfType<TsVolume>().Where(v => v.FaceColour.a > 0f && !volumes.Contains(v)));
            var bands = part.Query<TsVolume>().ToList().Where(v => v.TopBand).ToList();
            var was = volumes.ToDictionary(v => v, v => v.FaceColour);
            var bandWas = bands.ToDictionary(v => v, v => (float)TopMaxField.GetValue(v));
            void Stepped()
            {
                foreach (var v in volumes) { var c = was[v]; c.a = Mathf.Min(1f, c.a + Step); FaceField.SetValue(v, c); v.MarkDirtyRepaint(); }
                foreach (var v in bands) { TopMaxField.SetValue(v, Mathf.Min(1f, bandWas[v] + Step)); v.MarkDirtyRepaint(); }
            }
            var all = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Where(d => d.rootVisualElement?.panel != null)
                .SelectMany(d => d.rootVisualElement.Query<TsVolume>().ToList()).Where(v => v.FaceColour.a > 0f && !v.TopBand).Distinct().ToList();
            var grounds = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Where(d => d.rootVisualElement?.panel != null)
                .SelectMany(d => d.rootVisualElement.Query(className: TsSurface.GlassGroundClass).ToList()).Distinct().ToList();
            var allWas = all.ToDictionary(v => v, v => v.FaceColour);
            var groundWas = grounds.ToDictionary(g => g, g => g.resolvedStyle.backgroundColor);
            void Everywhere()
            {
                foreach (var v in all) { var c = allWas[v]; c.a = Mathf.Min(1f, c.a + Default); FaceField.SetValue(v, c); v.MarkDirtyRepaint(); }
                foreach (var g in grounds) { var c = groundWas[g]; if (c.a > 0f) { c.a = Mathf.Min(1f, c.a + Default); g.style.backgroundColor = c; } }
            }
            yield return VariantShot(chrome + "_b", Everywhere);
            foreach (var v in all) { FaceField.SetValue(v, allWas[v]); v.MarkDirtyRepaint(); }
            foreach (var g in grounds) g.style.backgroundColor = groundWas[g];
            yield return Frames(2);
            Stepped();
            yield return VariantShot(chrome + "_c", Stepped);
            var main = volumes.OrderByDescending(v => v.worldBound.width * v.worldBound.height).FirstOrDefault();
            var edge = main != null ? main.parent.worldBound : part.worldBound;
            var face = main != null ? FaceField.GetValue(main) is Color c0 ? c0 : Color.clear : Color.clear;
            if (face.a <= 0f && bands.Count > 0) face = bands[0].FaceColour.a > 0f ? bands[0].FaceColour : ThemeColour.Opaque(was.Values.FirstOrDefault());
            var fade = Fade(face, below);
            var strip = new VisualElement { name = "cco-fade", pickingMode = PickingMode.Ignore };
            strip.style.position = Position.Absolute;
            strip.style.left = edge.xMin;
            strip.style.width = edge.width;
            strip.style.top = below ? edge.yMax : edge.yMin - FadeHeight;
            strip.style.height = FadeHeight;
            strip.style.backgroundImage = fade;
            part.panel.visualTree.Add(strip);
            try { yield return VariantShot(chrome + "_d", Stepped); }
            finally
            {
                strip.RemoveFromHierarchy();
                Object.Destroy(fade);
                foreach (var v in volumes) { FaceField.SetValue(v, was[v]); v.MarkDirtyRepaint(); }
                foreach (var v in bands) { TopMaxField.SetValue(v, bandWas[v]); v.MarkDirtyRepaint(); }
            }
        }

        private static Texture2D Fade(Color face, bool below)
        {
            const int n = 32;
            var t = new Texture2D(1, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
            {
                // texture rows go up: below the bar the face is at the top row (y = n-1), above a panel at the bottom row (y = 0)
                float k = below ? y / (n - 1f) : 1f - y / (n - 1f);
                var c = face;
                c.a = face.a * k * k;
                t.SetPixel(0, y, c);
            }
            t.Apply();
            return t;
        }

        private IEnumerator VariantShot(string name, System.Action again = null)
        {
            again?.Invoke();
            yield return null;
            again?.Invoke();
            yield return new WaitForEndOfFrame();
            var tex = ScreenPrint.Take();
            try { ScreenPrint.Write(tex, _folder, name + _suffix + ".png"); }
            finally { Object.Destroy(tex); }
        }

        private static List<MediaRecord> Records()
        {
            MediaRecord Picture(string id, string file, string name, string year, string kind = MediaRecordKinds.Picture) => new()
            {
                id = id, kind = kind, file = file, name = name,
                when = new List<TimeTag> { new TimeTag { from = year, to = year } },
                caption = new List<ScopeCell> { new ScopeCell("en", "The painter stood where the square opens today: the procession crosses it on its way to the chapel.") },
                credit = new List<ScopeCell> { new ScopeCell("en", "Dirk Stoop, about 1662") },
            };
            var procession = Picture("m_procession", "images/paco_hotspots.jpg", "The royal procession", "1662");
            procession.world = new MediaWorld { verb = MediaWorldVerbs.Fit };
            var video = Picture("m_square", "images/paco_gallery_2.jpg", "The square at dusk", "1700", MediaRecordKinds.Video);
            video.length = 55;
            return new List<MediaRecord> { procession, video, Picture("m_palace_then", "images/paco_before_1755.jpg", "The palace and the square", "1750"), Picture("m_tower", "images/castle_photo_1.jpg", "The castle's tower", "1900") };
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Sweep_Media([Values("before", "after")] string run,
            [Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                Begin(run, pair);
                for (int i = 0; i < 120 && (Session.Config == null || AppHost == null); i++) yield return null;
                SelectionEventBus.Select(Place);
                yield return CardTestInput.UntilSettled(Card.Sheet);
                Card.Sheet.SetStop(SheetStopRule.Stop.Full);
                yield return CardTestInput.UntilSettled(Card.Sheet);
                var bar = Card.Sheet.Slots.Bar;
                int index = bar.Entries.ToList().FindIndex(e => e.Item.Families != null && e.Item.Families.Count > 0 && e.Item.Families[0] == BuiltInFamilies.Media);
                Assert.GreaterOrEqual(index, 0, "the painting's bar has Media");
                var button = bar.Drawing.Items[index + bar.Actions.Count].Button;
                yield return CardTestInput.Tap(button.panel, button.worldBound.center);
                yield return CardTestInput.Settle(0.5f);
                yield return CardTestInput.EffectsDone();
                Assert.IsNotNull(MediaGalleryMount.Current?.Page, "the gallery page in the card");
                yield return Frames(8);
                yield return Shot("media_gallery");
                MediaSettings.PlaceChoice = PagePlaceRule.Default;
                SelectionEventBus.Clear();
                yield return CardTestInput.UntilSettled(Card.Sheet);
                var records = Records();
                Media.UseRecords(records);
                var set = new MediaSet(MediaSet.PlacePrefix + Place, records);
                Media.Open(set, "m_procession", new MediaOrigin("poi:" + Place));
                yield return Frames(10);
                Assert.IsNotNull(AppHost.PagesLayer.Q("md-item"), "the item page");
                yield return Shot("media_item");
            }
        }
    }
}
