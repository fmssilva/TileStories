// U-CL SWEEP prints: every real page in the four looks with its surface census.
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
            try { File.WriteAllBytes(TestEvidence.PathFor(_folder, page + _suffix + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
            var boxes = SurfaceCensus.Take(SurfaceCensus.Documents(), new Rect(0, 0, 390, 844));
            Assert.Greater(boxes.Count, 0, page + ": the census saw the page");
            SurfaceCensus.Write(TestEvidence.PathFor(_folder, page + _suffix + ".tsv"), page, _suffix.TrimStart('_'), boxes);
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
            ARZoomState.SetZoom(2f, 1f, 12f);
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
                MediaGalleryMount.Current?.ForgetLast();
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
