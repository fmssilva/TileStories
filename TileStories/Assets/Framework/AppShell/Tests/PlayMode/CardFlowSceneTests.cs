// The card's five states (WP-110) on the real LivingRoom scene, through real taps.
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
    // On tap > About -> Half (X · Screen|Wall with none chosen · Down); Screen -> Full (Screen chosen); Down -> Half; Wall -> Tablet + Mini
    // (the card's blocks in a wall panel, the Mini: X · name · Up); Up -> Half; Down -> Mini only; Up -> Half; X -> closed. On tap > Guide ->
    // Tablet + Mini with the guide's face (-10 s left of its capsule, WP-108). Each control is tapped for real, on the flat wall, phone portrait.
    // Prints: TestEvidence/Card/CardFlow_<state>_<style>_<mode>.png (the design review copies them to u_dc1/).
    [Category("AppShell")]
    public class CardFlowSceneTests : SearchSceneFixture
    {
        private GuideTourHost _tour;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            _tour?.Runner?.Stop();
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

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e?.panel, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return Frames(4);
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { File.WriteAllBytes(TestEvidence.PathFor("Card", "CardFlow_" + name + ".png"), tex.EncodeToPNG()); }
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

        // The place's marker brought to the screen's lower middle (On tap and the tablet open above it). Zoom-on-select may zoom and
        // re-frame the flat wall when a crowded place's card opens: a step that needs the place in view brings it back first (Reframe)
        private MarkerView Anchor(string poiId)
        {
            var m = Marker(poiId);
            var at = m.transform.position;
            float d = Vector3.Dot(at - Cam.transform.position, Cam.transform.forward);
            Cam.transform.position += at - Cam.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, d));
            return m;
        }

        // The flat wall at `zoom` (its seen width is the visitor's distance: WallPanelFrame), the place back at the lower middle
        private IEnumerator Reframe(string poiId, float zoom = 2f)
        {
            ARZoomState.SetZoom(zoom, 1f, 12f);
            yield return Frames(4);
            Anchor(poiId);
            yield return Frames(4);
        }

        // The tablet is the real 60 cm (class "panel", 20-60 % of the screen): at the rig's 2x the flat wall reads as ~3.6 m away and it rests
        // at its 20 % floor; its prints stand at about the reading distance (WP-40, ~1.1 m): 6x
        private const float TabletZoom = 6f;

        private TsMini Mini => Card.Mini.Mini;
        private CardFlowHeader Header => Card.Sheet.Flow;

        private void AssertAt(CardFlowRule.Place place, string why)
        {
            Assert.AreEqual(place, Card.FlowPlace, why);
            bool header = place == CardFlowRule.Place.Half || place == CardFlowRule.Place.Full;
            Assert.AreEqual(header, Header.Shown, why + ": the header's toggle and Down " + (header ? "shown" : "hidden"));
            if (header) Assert.AreEqual(CardFlowRule.ToggleChosen(place), Header.Toggle.Chosen, why + ": the toggle's pick (none at Half, NB-02)");
            bool mini = place == CardFlowRule.Place.Tablet || place == CardFlowRule.Place.Mini;
            Assert.AreEqual(mini, Card.Mini.Shown, why + ": the Mini " + (mini ? "shown" : "hidden"));
            if (mini) Assert.AreEqual(DisplayStyle.Flex, Mini.EndButton.resolvedStyle.display, why + ": Up on the Mini");
            Assert.AreEqual(place == CardFlowRule.Place.Tablet, Card.OnWall.Shown, why + ": the card on the wall");
        }

        [UnityTest]
        public IEnumerator TheFiveStates_ByRealTaps_InTheFourLooks()
        {
            yield return FlatWall();
            ARZoomState.SetZoom(2f, 1f, 12f);
            yield return Frames(4);
            var anchor = Anchor("painting");
            yield return Frames(3);
            Assert.IsTrue(Card.FlowOn, "the main screen runs the card's flow");
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                yield return Frames(2);
                string look = "_" + style + "_" + mode;
                yield return Reframe(anchor.PoiId);
                Assert.IsTrue(OnTapHost.Tap(Session, anchor.PoiId), "On tap opened");
                yield return new WaitForSecondsRealtime(0.8f);
                yield return Print("ontap" + look);
                Debug.Log("[CardFlow] ontap cam " + Cam.transform.position + " zoom " + ARZoomState.ZoomFactor + " marker px " + Cam.WorldToScreenPoint(anchor.transform.position) + " ontap seen " + OnTap.Panel.AnchorSeen + " dist " + OnTap.Panel.DistanceM.ToString("F2") + " scale " + OnTap.Panel.Scale.ToString("F2"));
                yield return FingerOn(OnTap.Panel.Document, OnTap.View.Button(CardActions.Card));
                yield return Frames(6);
                AssertAt(CardFlowRule.Place.Half, "On tap > About -> Half");
                yield return Frames(6);
                if (Card.Sheet.Slots.Bar?.Drawing != null) Assert.AreEqual(-1, Card.Sheet.Slots.Bar.Drawing.ChosenIndex, "NB-02: no section chosen at Half");
                Assert.AreEqual(DisplayStyle.None, Card.Sheet.Slots.Bar.Root.resolvedStyle.display, "WP-114: no section bar at Half");
                Assert.IsNull(Card.Sheet.Root.Q("poi-card-grabber"), "WP-112: no drag handle bar");
                Assert.IsNull(Card.Sheet.Root.Q("poi-card-settings"), "WP-113: no settings button on the card");
                Assert.Less(Header.Root.worldBound.yMin - Card.Sheet.Root.worldBound.yMin, 8f, "WP-112: the header row close to the sheet's top");
                Debug.Log("[CardFlow] zoom at Half " + ARZoomState.ZoomFactor + " cam " + Cam.transform.position + " marker px " + Cam.WorldToScreenPoint(anchor.transform.position));
                yield return Print("half" + look);
                yield return Tap(Header.Toggle.Items[CardFlowRule.ScreenSegment]);
                yield return Frames(10);
                AssertAt(CardFlowRule.Place.Full, "Screen -> Full");
                if (Card.Sheet.Slots.Bar?.Drawing != null) Assert.AreEqual(DisplayStyle.Flex, Card.Sheet.Slots.Bar.Root.resolvedStyle.display, "WP-114: the section bar at Full");
                yield return Print("full" + look);
                yield return Tap(Header.Down);
                AssertAt(CardFlowRule.Place.Half, "Full: Down -> Half");
                Debug.Log("[CardFlow] zoom before Wall " + ARZoomState.ZoomFactor);
                yield return Reframe(anchor.PoiId, TabletZoom);
                yield return Tap(Header.Toggle.Items[CardFlowRule.WallSegment]);
                yield return Frames(10);
                Debug.Log("[CardFlow] tablet " + look + ": stage " + Card.OnWall.Panel?.Guide?.Stage + " box " + Card.OnWall.Panel?.Box + " scale " + Card.OnWall.Panel?.Scale.ToString("F2") + " zoom " + ARZoomState.ZoomFactor + " anchor " + Card.OnWall.Panel?.AnchorId + " seen " + Card.OnWall.Panel?.AnchorSeen + " marker px " + Cam.WorldToScreenPoint(anchor.transform.position) + " screen " + Screen.width + "x" + Screen.height + " cam " + Cam.transform.position + " dist " + Card.OnWall.Panel?.DistanceM.ToString("F2"));
                AssertAt(CardFlowRule.Place.Tablet, "Wall -> Tablet + Mini");
                Assert.IsNotNull(Card.OnWall.Panel, "a wall panel holds the card");
                Assert.Greater(Card.OnWall.Stack.Scroll.contentContainer.childCount, 0, "the card's blocks on the wall");
                Assert.AreEqual(CardOnWallView.LineKind, Card.OnWall.Panel.LineKind, "the container's soft S line (WP-106)");
                Assert.AreEqual(EdgeStage.InView, Card.OnWall.Panel.Guide?.Stage ?? EdgeStage.InView, "beside its place in view, no edge guide");
                Assert.IsTrue(Card.OnWall.Panel.Placed, "placed by the solver beside its place");
                yield return Print("tablet" + look);
                yield return Tap(Mini.EndButton);
                AssertAt(CardFlowRule.Place.Half, "the Mini's Up -> Half (the tablet goes)");
                yield return Tap(Header.Down);
                AssertAt(CardFlowRule.Place.Mini, "Half: Down -> Mini only");
                yield return Print("mini" + look);
                // - the guide shows media in Mini only (WP-110 M): a small panel above the Mini at the right, ~56 % of its width, the Azu side clear
                var photo = Card.Media?.Load<Texture2D>(BlockMediaRule.PlacePhoto(Card.Place(anchor.PoiId)));
                Mini.Pop(photo, "The guide shows", "The Ribeira Palace, c. 1660");
                yield return Frames(4);
                Assert.IsTrue(Mini.PopAsMedia, "Mini only: the media panel look");
                Rect pop = Mini.PopButton.worldBound, shell = Mini.worldBound;
                Assert.IsTrue(pop.center.x > shell.center.x && shell.xMax - pop.xMax <= 24f, "at the Mini's right: " + pop + " in " + shell);
                Assert.AreEqual(0.56f, pop.width / shell.width, 0.03f, "about 56 % of the Mini's width");
                Assert.Less(pop.yMax, shell.yMin, "above the Mini");
                yield return Print("mini_media" + look);
                Mini.Pop(null, "", "");
                yield return Tap(Mini.OpenButton);
                AssertAt(CardFlowRule.Place.Half, "a tap on the Mini -> Half");
                yield return Tap(Card.Sheet.CloseButton);
                yield return Frames(6);
                Assert.AreEqual(CardFlowRule.Place.Closed, Card.FlowPlace, "X closes everything");
                Assert.IsFalse(Card.OnWall.Shown, "nothing left on the wall");
            }
        }

        [UnityTest]
        public IEnumerator OnTapGuide_OpensTheTabletAndTheGuidesMini_BackTenLeftOfTheCapsule()
        {
            yield return FlatWall();
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            var place = TourPlanRule.FirstToured(Session.Config.pois);
            Assert.IsNotNull(place, "a toured place on the wall");
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            ARZoomState.SetZoom(2f, 1f, 12f);
            yield return Frames(30);
            yield return Reframe(place.id, TabletZoom);
            Assert.IsTrue(OnTapHost.Tap(Session, place.id), "On tap opened");
            yield return new WaitForSecondsRealtime(0.8f);
            var guide = OnTap.View.Button(GuideActions.Here);
            Assume.That(guide, Is.Not.Null, "On tap offers the guide here");
            yield return FingerOn(OnTap.Panel.Document, guide);
            yield return Frames(20);
            // - zoom-on-select may have re-framed the flat wall as the place was selected: the place back in view (the camera the visitor holds)
            yield return Reframe(place.id, TabletZoom);
            yield return Frames(10);
            Assert.AreEqual(CardFlowRule.Place.Tablet, Card.FlowPlace, "On tap > Guide -> Tablet + Mini");
            Assert.IsTrue(Card.OnWall.Shown, "the card on the wall");
            Assert.AreEqual(MiniFace.Guide, Card.Mini.Current?.Kind, "the guide's face on the Mini");
            var back = Mini.Controls.Q(GuideMiniFace.BackName);
            var capsule = Mini.Controls.Q(GuideMiniFace.CapsuleName);
            Assert.IsNotNull(back);
            Assert.IsNotNull(capsule);
            Assert.Less(Mini.Controls.IndexOf(back), Mini.Controls.IndexOf(capsule), "-10 s at the left of the capsule (WP-108)");
            yield return Print("tablet_guide_premium_light");
            yield return Tap(Mini.EndButton);
            Assert.AreEqual(CardFlowRule.Place.Half, Card.FlowPlace, "the guide's Mini Up -> Half");
        }
    }
}
