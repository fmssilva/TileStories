// ST1-P: the prints of the Unity summary page (design_review/st1_resumo_final.html), one look per test case, phone portrait, whole screen.
// Prints only (no behaviour is judged here beyond reaching the screen): TestEvidence/St1/<screen>_<style>_<mode>.png. Run by hand when the
// summary's prints are refreshed; the other suites own the behaviour of each screen. The guide Mini test passes one look per run (the tour
// keeps state between cases): run it with one test-case name at a time. Settings has no view yet, so it has no print.
using System.Collections;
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
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class St1PrintsSceneTests : SearchSceneFixture
    {
        private ICameraPermission _before;
        private StandInCameraPermission _cam;
        private GuideTourHost _tour;

        private static AppScreensHost AppHost => Object.FindFirstObjectByType<AppScreensHost>();
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;

        [UnitySetUp]
        public IEnumerator ANewPhone()
        {
            _before = CameraAccess.Port;
            CameraAccess.Port = _cam = new StandInCameraPermission { State = CameraPermission.Ask };
            AppLaunchHost.ArSession.enabled = false;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            _tour?.Runner?.Stop();
            CameraAccess.Port = _before;
            AppLaunch.Preset = LaunchPreset.Wall;
            AppHost?.ClearEntry();
            OnTap.Close(false);
            SelectionEventBus.Clear();
            Host.SetQuery("");
            AppLaunchHost.UseWallPhoto(false);
            if (Main != null) Main.ArPop.Fold();
            if (Router != null)
            {
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                if (Router.View != RouterRule.Main) Router.Go(RouterRule.Main, RouterRule.Closed, true);
            }
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            AppLaunchHost.StartArWhenAllowed();
            Look("premium", "light");
            yield return Frames();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return Frames();
        }

        private static IEnumerator Print(string name, string look)
        {
            yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { string png = TestEvidence.PathFor("St1", name + look + ".png"); File.WriteAllBytes(png, tex.EncodeToPNG()); SurfaceCensus.Evidence(png); }
            finally { Object.Destroy(tex); }
        }

        private static string Look(string style, string mode)
        {
            // - the app's look follows the visitor's profile (the entry pages read it), the controller alone is not enough
            var service = AppProfileHost.Service;
            if (service != null)
            {
                service.Set(ProfileService.Theme, style, ProfileService.SettingsSource);
                service.Set(ProfileService.Mode, mode, ProfileService.SettingsSource);
            }
            ThemeController.SetTheme(style);
            ThemeController.SetMode(mode);
            return "_" + style + "_" + mode;
        }

        private IEnumerator FlatWall()
        {
            AppScreensSettings screens = null;
            var read = Session.Documents.Read(AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, AppLaunchHost.Picture(Session, screens));
            yield return null;
        }

        private static IEnumerator Folded()
        {
            float until = Time.realtimeSinceStartup + 12f;
            while (Main.ArPop.Open && Time.realtimeSinceStartup < until) yield return null;
        }

        [UnityTest]
        public IEnumerator TheEntryPages_Start_Consent_Choose_Hello_Camera_Scan(
            [Values("premium", "playful")] string style, [Values("light", "dark")] string mode)
        {
            string look = Look(style, mode);
            AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
            yield return Frames();
            yield return Print("start", look);
            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            yield return Frames();
            yield return Print("consent", look);
            yield return Tap(((ConsentView)AppHost.EntryPage).NoButton);
            yield return Print("choose", look);
            yield return Tap(((ChooseView)AppHost.EntryPage).GoButton);
            yield return Tap(((ChooseView)AppHost.EntryPage).GoButton);
            var hello = AppHost.EntryPage as HelloView;
            Assert.IsNotNull(hello, "Azu's welcome");
            yield return Print("hello", look);
            yield return Tap(hello.GuidedButton);
            var cam = AppHost.EntryPage as CameraPageView;
            Assert.IsNotNull(cam, "the camera's panel");
            yield return Print("camera", look);
            yield return Tap(cam.AllowButton);
            Assert.IsNotNull(AppLaunchHost.Finding, "the scan frame is looking for the wall");
            yield return Print("scan", look);
        }

        // LY-04, LY-17: the entry's two Choose pages (the look, «Make the visit yours») held sideways and on a tablet held up; prints
        // TestEvidence/St1/fmt_<page>_<format>_<style>_<mode>.png
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_ChooseInTheFormats([Values("premium_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            foreach (var (w, h, name) in new[] { (844, 390, "phoneland"), (1180, 820, "tabletland"), (820, 1180, "tablet") })
            {
                using (new CardTestInput.FixedGameViewSize(w, h))
                {
                    yield return Frames(4);
                    AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
                    yield return Frames();
                    AppLaunchHost.Hold();
                    AppLaunchHost.Ready();
                    // - the start page may still hold a few frames: on to the first Choose page
                    for (int i = 0; i < 60 && !(AppHost.EntryPage is ChooseView); i++)
                    {
                        if (AppHost.EntryPage is ConsentView consent && consent.NoButton.worldBound.width > 0f) yield return Tap(consent.NoButton);
                        else yield return Frames();
                    }
                    Assert.IsInstanceOf<ChooseView>(AppHost.EntryPage, "the look page");
                    yield return Print("fmt_choose_" + name, look);
                    yield return Tap(((ChooseView)AppHost.EntryPage).GoButton);
                    yield return Print("fmt_visit_" + name, look);
                    AppHost.ClearEntry();
                    yield return Frames();
                }
            }
        }

        [UnityTest]
        public IEnumerator TheMainScreenSheets_Search_ArPanel_GuidePanel_Settings(
            [Values("premium", "playful")] string style, [Values("light", "dark")] string mode)
        {
            yield return FlatWall();
            yield return Frames(6);
            string look = Look(style, mode);
            yield return Frames(3);
            yield return Folded();
            yield return Print("main", look);
            Host.SetQuery("pal");
            yield return Frames(10);
            yield return Print("search", look);
            Host.SetQuery("");
            yield return Frames(6);

            var pop = Main.ArPop;
            yield return Folded();
            var ar = Main.TopButtons.First(b => b.name == "main-top-arstatus");
            yield return Tap(ar);
            yield return Frames(30);
            yield return Print("arpanel", look);
            yield return Tap(pop.View.Panel.Q<TsIconButton>("ar-close"));
            yield return Folded();

            Router.Open(GuideActions.Panel);
            yield return Frames(20);
            yield return Print("guidepanel", look);
            Router.Close(GuideActions.Panel);
            yield return Frames(6);

            Router.Open(AppShellActions.Settings);
            yield return Frames(20);
            yield return Print("settings", look);
            Router.Close(AppShellActions.Settings);
            yield return Frames(6);
        }

        [UnityTest]
        public IEnumerator TheGuidesMini_CapsuleBackTenAndTheCaption(
            [Values("premium", "playful")] string style, [Values("dark", "light")] string mode)
        {
            yield return FlatWall();
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            var place = TourPlanRule.FirstToured(Session.Config.pois);
            Assert.IsNotNull(place, "a toured place on the wall");
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            string look = Look(style, mode);
            ARZoomState.SetZoom(2f, 1f, 12f);
            yield return Frames(30);
            ARZoomState.SetZoom(6f, 1f, 12f);
            yield return Frames(4);
            var at = Marker(place.id).transform.position;
            float d = Vector3.Dot(at - Cam.transform.position, Cam.transform.forward);
            Cam.transform.position += at - Cam.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, d));
            yield return Frames(4);
            Assert.IsTrue(OnTapHost.Tap(Session, place.id), "On tap opened");
            yield return new WaitForSecondsRealtime(0.8f);
            var guide = OnTap.View.Button(GuideActions.Here);
            Assert.IsNotNull(guide, "On tap offers the guide here");
            var startPlace = Card.FlowPlace;
            yield return FingerOn(OnTap.Panel.Document, guide);
            yield return Frames(20);
            at = Marker(place.id).transform.position;
            d = Vector3.Dot(at - Cam.transform.position, Cam.transform.forward);
            Cam.transform.position += at - Cam.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, d));
            float until = Time.realtimeSinceStartup + 10f;
            while (Card.FlowPlace != CardFlowRule.Place.Tablet && Time.realtimeSinceStartup < until) yield return null;
            yield return Frames(10);
            Assert.AreEqual(CardFlowRule.Place.Tablet, Card.FlowPlace, "the guide: Tablet + Mini (OnTap " + OnTap.OpenPoiId + ", tour " + _tour.Runner?.Playing + ", place at start " + startPlace + ")");
            yield return Print("guide_mini", look);
        }
    }
}
