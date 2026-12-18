// The AR screen's pieces on the real LivingRoom scene in the four looks: the bar's lit ✦ (CTA), On tap open, the edge's small panel, the
// AR button; WP-71 by a real tap. (The main bar only ever chooses Explore: its CTA + Selected is printed on the States page.)
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Per look: On tap open on a place with the bar's ✦ lit (CTA) -> print; the camera turned away until the place is 4 m or more off the
    // screen (Burst: the small panel at the edge, the chevron blinking) -> print; a real tap on the
    // small panel opens the place's card at Half and On tap closes (WP-71). Prints: TestEvidence/ArScreen/<state>_<style>_<mode>.png.
    [Category("AppShell")]
    public class ArScreenSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";

        [UnityTearDown]
        public IEnumerator Leave()
        {
            OnTap.Close(false);
            SelectionEventBus.Clear();
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return Frames();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { string png = TestEvidence.PathFor("ArScreen", name + ".png"); File.WriteAllBytes(png, tex.EncodeToPNG()); SurfaceCensus.Evidence(png); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator FlatWall()
        {
            AppScreensSettings screens = null;
            var read = Session.Documents.Read(AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, AppLaunchHost.Picture(Session, screens));
            yield return null;
        }

        // The place's marker at the screen's lower middle, the flat wall at 2x
        private IEnumerator Frame()
        {
            ARZoomState.SetZoom(2f, 1f, 12f);
            yield return Frames(4);
            var at = Marker(Place).transform.position;
            float d = Vector3.Dot(at - Cam.transform.position, Cam.transform.forward);
            Cam.transform.position += at - Cam.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, d));
            yield return Frames(4);
        }

        [UnityTest]
        public IEnumerator TheBarOnTapAndTheEdgesSmallPanel_InTheFourLooks_ATapOnTheSmallPanelOpensTheCardAtHalf()
        {
            yield return FlatWall();
            var bar = MainScreenHost.Current != null ? MainScreenHost.Current.Bar : null;
            Assert.IsNotNull(bar, "the main screen's bar");
            Assert.IsTrue(Card.FlowOn, "the main screen runs the card's flow");
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                yield return Frames(2);
                string look = "_" + style + "_" + mode;
                yield return Frame();
                Assert.IsTrue(OnTapHost.Tap(Session, Place), "On tap opened");
                yield return new WaitForSecondsRealtime(0.8f);
                Assert.IsTrue(bar.HighlightShown && !bar.HighlightChosen, "the ✦ lit, not chosen (CTA)");
                yield return Print("ontap" + look);
                // - the place far off the screen: the small panel at the edge (Burst)
                var panel = OnTap.Panel;
                for (int i = 0; i < 80 && !panel.Burst; i++)
                {
                    Cam.transform.position += Cam.transform.right * 0.25f;
                    yield return Frames(2);
                }
                Assert.IsTrue(panel.Burst, "4 m or more off the screen: the small panel (stage " + panel.Guide?.Stage + ")");
                yield return Frames(6);
                yield return Print("edge" + look);
                var small = panel.Indicator.SmallPanel;
                Assert.IsNotEmpty(small.Q<TsText>("edge-name").Words, "the small panel names the place");
                yield return CardTestInput.Tap(small.panel, small.worldBound.center);
                yield return Frames(8);
                Assert.AreEqual(CardFlowRule.Place.Half, Card.FlowPlace, "WP-71: the small panel opens the place's card at Half");
                Assert.IsNull(OnTap.OpenPoiId, "and On tap closes");
                yield return CardTestInput.Tap(Card.Sheet.CloseButton.panel, Card.Sheet.CloseButton.worldBound.center);
                yield return Frames(6);
                Assert.AreEqual(CardFlowRule.Place.Closed, Card.FlowPlace, "X closes the card");
            }
        }
    }
}
