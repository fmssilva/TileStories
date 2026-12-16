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
            // - a sheet opening out of its button (U-FX3) plays to its end before the next tap
            yield return CardTestInput.EffectsDone();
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
            Assert.AreEqual(header, Header.Shown, why + ": the head's disc and Down " + (header ? "shown" : "hidden"));
            if (header) Assert.AreEqual(DisplayStyle.Flex, Header.Where.resolvedStyle.display, why + ": the other place's disc (MD-284)");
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
                if (style == "premium" && mode == "light") yield return Print("u_dc3_01_ar" + look);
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
                // - Half -> Full by the sheet's own rise (MD-284: the head's one disc goes to the wall)
                Card.Sheet.SetStop(SheetStopRule.Stop.Full);
                yield return Frames(10);
                AssertAt(CardFlowRule.Place.Full, "Half -> Full");
                // - no ghost zoom pill through the Full card (U-WC4): the pill hides under it (shown only while zoomed)
                var zoomView = Object.FindFirstObjectByType<ZoomControlView>();
                Debug.Log("[CardFlow] full: zoom " + ARZoomState.ZoomFactor + " pill " + zoomView?.Pill?.resolvedStyle.display + " " + zoomView?.Pill?.resolvedStyle.visibility);
                if (zoomView != null && zoomView.Pill.resolvedStyle.display == DisplayStyle.Flex)
                    Assert.IsNull(ScreenFrame.RectOf(zoomView.Pill), "no zoom pill through the Full card");
                if (Card.Sheet.Slots.Bar?.Drawing != null) Assert.AreEqual(DisplayStyle.Flex, Card.Sheet.Slots.Bar.Root.resolvedStyle.display, "WP-114: the section bar at Full");
                yield return Print("full" + look);
                if (style == "premium" && mode == "light")
                {
                    // - WP-126: scrolled, the card stays over the search bar (no search under its header)
                    Card.Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, 700f);
                    yield return Frames(10);
                    var search = Object.FindFirstObjectByType<TileStories.Find.SearchUIHost>();
                    Assert.IsFalse(search != null && search.TopShown, "WP-126: no search bar at Full, scrolled");
                    yield return Print("u_dc3_05_fullscroll" + look);
                    Card.Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                    yield return Frames(6);
                }
                yield return Tap(Header.Down);
                AssertAt(CardFlowRule.Place.Half, "Full: Down -> Half");
                Debug.Log("[CardFlow] zoom before Wall " + ARZoomState.ZoomFactor);
                yield return Reframe(anchor.PoiId, TabletZoom);
                yield return Tap(Header.Where);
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
            // - On tap read at the tablet's 6x: the neighbours' symbols under its panel give way, the real finger reaches Guide (U-WC4)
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
    
        private static MainScreenHost Main => MainScreenHost.Current;

        private IEnumerator Until(System.Func<bool> ok, float seconds = 5f)
        {
            float until = Time.realtimeSinceStartup + seconds;
            while (!ok() && Time.realtimeSinceStartup < until) yield return null;
        }

        // The guide on the card (WP-123..125, WP-131..133, U-DC3): On tap > Guide -> Tablet + Mini; Up -> Half with the guide's strip (one
        // caption line over -10 s · capsule · wave · pause · Up); each strip button tapped for real; Screen -> Full, the strip above the
        // section bar, also scrolled; Up -> the guide's options, each of its buttons tapped for real, the keyboard lifting the sheet; Stop ->
        // "Stop the visit?" -> Continue; the chevron minimises; Down, Down -> Mini only. Prints in the four looks: TestEvidence/Card/CardFlow_u_dc3_*.
        [UnityTest]
        public IEnumerator TheGuideOnTheCard_StripAndOptions_ByRealTaps_InTheFourLooks()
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
            yield return Reframe(place.id);
            Assert.IsTrue(OnTapHost.Tap(Session, place.id), "On tap opened");
            yield return new WaitForSecondsRealtime(0.8f);
            var guide = OnTap.View.Button(GuideActions.Here);
            Assume.That(guide, Is.Not.Null, "On tap offers the guide here");
            Assert.IsTrue(guide.Cta, "OT-123: On tap's Guide is the CTA");
            // - the On tap's own Guide tap is OnTapGuide_...'s (a neighbour's symbol stands over it at this framing since U-WC3): here the
            //   same action starts the guide, and every control of the card's guide is tapped for real
            Assert.IsTrue(AppActions.Current.Run(GuideActions.Here, new ActionContext { Host = "ontap", Place = place.id }), "the guide here");
            yield return Until(() => Card.FlowPlace == CardFlowRule.Place.Tablet, 10f);
            Assert.AreEqual(CardFlowRule.Place.Tablet, Card.FlowPlace, "On tap > Guide -> Tablet + Mini");
            Assert.IsTrue(_tour.Runner.Playing, "the guide speaks");
            var keyboard = GuideOptionsSheet.KeyboardHeight;
            try
            {
                foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
                {
                    ThemeController.SetTheme(style);
                    ThemeController.SetMode(mode);
                    string look = "_" + style + "_" + mode;
                    bool pl = style == "premium" && mode == "light";
                    yield return Reframe(place.id, TabletZoom);
                    yield return Frames(10);
                    yield return Print("u_dc3_08_gwall" + look);
                    if (pl)
                    {
                        yield return Tap(Mini.Controls.Q(GuideMiniFace.CapsuleName));
                        Assert.AreEqual(TourPhase.Paused, _tour.Runner.Phase, "the Mini's capsule pauses");
                        yield return Print("u_dc3_10_gpaused" + look);
                        yield return Tap(Mini.Controls.Q(GuideMiniFace.CapsuleName));
                        Assert.AreNotEqual(TourPhase.Paused, _tour.Runner.Phase, "and resumes");
                    }

                    // - Half with the strip
                    yield return Tap(Mini.EndButton);
                    yield return Frames(6);
                    Assert.AreEqual(CardFlowRule.Place.Half, Card.FlowPlace, "the guide's Mini Up -> Half");
                    var strip = Main.GuideStrip;
                    Assert.IsNotNull(strip, "the guide's strip");
                    Assert.AreSame(strip, Card.Sheet.FootPiece, "WP-123: the strip at the card's foot at Half");
                    Assert.IsTrue(Card.Sheet.FootPieceShown, "shown");
                    var row = strip.Row;
                    Assert.Less(row.IndexOf(strip.Back), row.IndexOf(strip.Capsule), "-10 s left of the capsule");
                    Assert.Less(row.IndexOf(strip.Capsule), row.IndexOf(strip.Wave), "the wave after the capsule");
                    Assert.Less(row.IndexOf(strip.Wave), row.IndexOf(strip.Pause), "pause after the wave");
                    Assert.AreEqual(row.childCount - 1, row.IndexOf(strip.Up), "WP-131: Up last, always there");
                    Assert.Less(strip.worldBound.yMax, Card.Sheet.Root.worldBound.yMax + 0.5f, "inside the card");
                    Assert.Greater(strip.worldBound.yMax, Card.Sheet.Root.worldBound.yMax - 40f, "at its foot");
                    if (strip.Caption.resolvedStyle.display == DisplayStyle.Flex) Assert.Less(strip.Caption.layout.height, 30f, "one caption line");
                    yield return Print("u_dc3_11_ghalf" + look);
                    if (pl)
                    {
                        // - DC-176/DC-263: the caption is plain words, never a tag; the word being said lights through the read-along
                        //   (TsReadAlong on the strip's caption or the block in view, DC-199)
                        Assert.IsFalse(strip.Caption.text.Contains("<u>"), "no underline tag in the caption: " + strip.Caption.text);
                        if (_tour.Runner.Word >= 0) Assert.IsNotNull(_tour.Reading.On, "the word being said lights through the read-along: " + _tour.Runner.Word);
                        yield return Tap(strip.Back);
                        Assert.IsTrue(_tour.Runner.Playing, "-10 s keeps the guide on");
                        yield return Tap(strip.Capsule);
                        Assert.AreEqual(TourPhase.Paused, _tour.Runner.Phase, "WP-124: a tap on Azu pauses");
                        Assert.AreEqual("play", strip.Pause.Icon, "the pause shows play while paused");
                        yield return Tap(strip.Pause);
                        Assert.AreNotEqual(TourPhase.Paused, _tour.Runner.Phase, "WP-124: the pause resumes (the same control)");
                        yield return Tap(strip.Pause);
                        Assert.AreEqual(TourPhase.Paused, _tour.Runner.Phase, "the pause pauses");
                        yield return Tap(strip.Capsule);
                        Assert.AreNotEqual(TourPhase.Paused, _tour.Runner.Phase, "Azu resumes");
                    }

                    // - Full: the strip above the section bar while it shows
                    Card.Sheet.SetStop(SheetStopRule.Stop.Full);
                    yield return Frames(12);
                    Assert.AreEqual(CardFlowRule.Place.Full, Card.FlowPlace, "Half -> Full");
                    Assert.IsTrue(Card.Sheet.FootPieceShown, "WP-123: the strip at Full (parent " + Card.Sheet.FootPiece?.parent?.name + ", display "
                        + Card.Sheet.FootPiece?.resolvedStyle.display + ", piece " + (Card.Sheet.FootPiece == strip) + ", open " + Card.Sheet.IsOpen
                        + ", look " + look + ", guide " + _tour.Runner.Phase + " playing " + _tour.Runner.Playing + ", flow " + Card.FlowOn + ")");
                    var bar = Card.Sheet.Slots.Bar;
                    bool barShown = bar?.Drawing != null && bar.Root.resolvedStyle.display == DisplayStyle.Flex;
                    if (barShown) Assert.LessOrEqual(strip.worldBound.yMax, bar.Drawing.Row.worldBound.yMin + 1f, "above the section bar");
                    yield return Print("u_dc3_12_gfull" + look);
                    if (pl)
                    {
                        float before = strip.worldBound.yMax;
                        Card.Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, 700f);
                        yield return Frames(12);
                        barShown = bar?.Drawing != null && bar.Root.resolvedStyle.display == DisplayStyle.Flex;
                        if (barShown) Assert.LessOrEqual(strip.worldBound.yMax, bar.Drawing.Row.worldBound.yMin + 1f, "scrolled: above the section bar");
                        Assert.Greater(Card.Sheet.Stack.Scroll.contentContainer.resolvedStyle.paddingBottom, strip.layout.height, "the stack keeps room under its last block");
                        Debug.Log("[U-DC3] strip foot " + before + " -> " + strip.worldBound.yMax + " bar " + barShown);
                        yield return Print("u_dc3_13_gfullscroll" + look);
                        Card.Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                        yield return Frames(6);
                    }

                    // - the guide's options
                    yield return Tap(strip.Up);
                    var options = Main.GuideOptions;
                    Assert.IsNotNull(options, "WP-131: Up opens the guide's options");
                    yield return Frames(6);
                    Assert.AreEqual(DisplayStyle.None, options.Surface.Q("head").resolvedStyle.display, "WP-125: no head");
                    Assert.AreEqual(DisplayStyle.None, options.Surface.Q("grabber").resolvedStyle.display, "WP-125: no drag bar");
                    Rect sheet = options.Surface.worldBound, down = options.Down.worldBound;
                    Assert.Less(sheet.xMax - down.xMax, 12f, "the chevron in the top-right corner");
                    Assert.Less(down.yMin - sheet.yMin, 12f, "at its top");
                    Assert.Greater(sheet.yMin, options.panel.visualTree.worldBound.height * 0.3f, "WP-125: low, the wall above it");
                    Assert.GreaterOrEqual(options.Speed.worldBound.height + 2f * options.Speed.Slop, TsChip.TouchFloor - 0.5f, "the speed chip's finger target >= 44 pt");
                    yield return Print("u_dc3_14_gopen" + look);
                    if (pl)
                    {
                        float speed = _tour.Voice.Player.Speed;
                        yield return Tap(options.Speed);
                        Assert.AreNotEqual(speed, _tour.Voice.Player.Speed, "GV-04: the speed chip moves the speed");
                        yield return Tap(options.Speed);
                        // - the chip's strip: a finger just under the 32 pt pill still counts
                        var sb = options.Speed.worldBound;
                        yield return CardTestInput.Tap(options.Speed.panel, new Vector2(sb.center.x, sb.yMax + options.Speed.Slop - 1f));
                        yield return Frames(3);
                        foreach (var b in new[] { options.PrevButton, options.BackButton, options.FwdButton })
                        {
                            yield return Tap(b);
                            Assert.IsTrue(_tour.Runner.Playing, b.name + ": the guide goes on");
                        }
                        // - Next: the next step (on the tour's last step it ends the tour, which would end this walk: that case is the runner's)
                        int at = _tour.Runner.Index;
                        if (at < _tour.Runner.Steps.Count - 1)
                        {
                            yield return Tap(options.NextButton);
                            Assert.AreEqual(at + 1, _tour.Runner.Index, "Next: the next step");
                            yield return Tap(options.PrevButton);
                        }
                        else Debug.Log("[U-DC3] Next not tapped: the tour's last step (" + (at + 1) + " of " + _tour.Runner.Steps.Count + ")");
                        yield return Tap(options.PauseButton);
                        Assert.AreEqual(TourPhase.Paused, _tour.Runner.Phase, "the options' pause pauses");
                        yield return Tap(options.PauseButton);
                        Assert.AreNotEqual(TourPhase.Paused, _tour.Runner.Phase, "and resumes");
                        // - WP-133: typing with the phone's keyboard open lifts the sheet over it
                        GuideOptionsSheet.KeyboardHeight = _ => 300f;
                        options.Ask.Input.Focus();
                        yield return Frames(6);
                        Assert.AreEqual(300f, options.Lift, 0.5f, "the keyboard's height lifts the sheet");
                        Assert.LessOrEqual(options.Ask.worldBound.yMax, options.panel.visualTree.worldBound.yMax - 300f + 0.5f, "the field above the keyboard");
                        yield return Print("u_dc3_14b_gkeyboard" + look);
                        options.Ask.Input.Blur();
                        GuideOptionsSheet.KeyboardHeight = keyboard;
                        yield return Frames(4);
                        Assert.AreEqual(0f, options.Lift, 0.5f, "down again when the field lets go");
                        // - Down minimises; Up again; Stop asks
                        yield return Tap(options.Down);
                        Assert.IsNull(Main.GuideOptions, "the chevron minimises");
                        yield return Tap(strip.Up);
                        options = Main.GuideOptions;
                        yield return Tap(options.StopButton);
                        Assert.IsNotNull(Main.StopSheet, "WP-24: Stop -> Stop the visit?");
                        Assert.IsNull(Main.GuideOptions, "the options give way to the question");
                        Assert.AreEqual(TourPhase.Paused, _tour.Runner.Phase, "the guide waits for the answer");
                        yield return Print("u_dc3_15_gstop" + look);
                        yield return Tap(Main.StopSheet.Q<TsButton>("main-stop-continue"));
                        Assert.IsNull(Main.StopSheet, "Continue the visit");
                        Assert.AreNotEqual(TourPhase.Paused, _tour.Runner.Phase, "the guide goes on");
                        Assert.IsNull(Main.GuideOptions, "one sheet at a time: back to the strip");
                        Assert.AreEqual(Visibility.Visible, strip.resolvedStyle.visibility, "the strip back in view");
                        yield return Tap(strip.Up);
                    }
                    Assert.AreEqual(Visibility.Hidden, strip.resolvedStyle.visibility, "the strip out from under the options' glass");
                    yield return Tap(Main.GuideOptions.Down);
                    Assert.IsNull(Main.GuideOptions, "minimised");

                    // - Down -> Half, Down -> Mini only (the guide's media over it), then back to the tablet for the next look
                    yield return Tap(Header.Down);
                    yield return Frames(6);
                    Assert.AreEqual(CardFlowRule.Place.Half, Card.FlowPlace, "Full: Down -> Half");
                    yield return Tap(Header.Down);
                    yield return Frames(10);
                    Assert.AreEqual(CardFlowRule.Place.Mini, Card.FlowPlace, "Half: Down -> Mini only, the guide on");
                    Assert.IsFalse(Card.Sheet.FootPieceShown, "no strip with the Mini");
                    yield return Print("u_dc3_09_gmini_media" + look);
                    yield return Tap(Mini.EndButton);
                    yield return Frames(6);
                    yield return Reframe(place.id, TabletZoom);
                    yield return Tap(Header.Where);
                    yield return Frames(10);
                    Assert.AreEqual(CardFlowRule.Place.Tablet, Card.FlowPlace, "Wall -> Tablet + Mini");
                }
            }
            finally { GuideOptionsSheet.KeyboardHeight = keyboard; }
        }
}
}
