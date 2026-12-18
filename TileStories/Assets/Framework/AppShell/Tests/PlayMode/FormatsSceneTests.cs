// Formats (LY-01..19) on the real LivingRoom scene and its flat wall: the card's box per format (a centred column on a tablet held up, a
// side sheet with one stop held sideways), the top row and the bar per format (a rail on a phone held sideways, beside the card on a
// tablet held sideways), the Mini per format, the guide's strip and options inside the card's box. Prints:
// TestEvidence/Formats/<n>_<state>_<format>_<style>_<mode>.png.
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
    public class FormatsSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting";
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;

        private static readonly (int W, int H, string Name)[] Formats =
            { (390, 844, "phone"), (844, 390, "phoneland"), (820, 1180, "tablet"), (1180, 820, "tabletland"), (800, 360, "phoneland360") };

        [UnityTearDown]
        public IEnumerator Leave()
        {
            _tour?.Runner?.Stop();
            Main?.CloseOptions();
            OnTap.Close(false);
            if (Router != null)
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
            SelectionEventBus.Clear();
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            Look("premium", "light");
            yield return Frames(3);
            yield return CardTestInput.EffectsDone();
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

        private static IEnumerator Print(string name)
        {
            for (int i = 0; i < 120 && Main?.Presence?.Jump != null && Main.Presence.Jump.Playing; i++) yield return null;
            yield return new WaitForSecondsRealtime(0.4f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { string png = TestEvidence.PathFor("Formats", name + ".png"); File.WriteAllBytes(png, tex.EncodeToPNG()); SurfaceCensus.Evidence(png); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator FlatWall()
        {
            AppScreensSettings screens = null;
            var read = Session.Documents.Read(AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, AppLaunchHost.Picture(Session, screens));
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            ARZoomState.SetZoom(2f, 1f, 12f);
            yield return Frames(6);
        }

        // The place's marker at the screen's lower middle (On tap and the tablet open above it)
        private IEnumerator Frame(string poiId, float zoom = 2f, float vx = 0.5f, float vy = 0.3f)
        {
            ARZoomState.SetZoom(zoom, 1f, 12f);
            yield return Frames(4);
            var m = Marker(poiId);
            var at = m.transform.position;
            float d = Vector3.Dot(at - Cam.transform.position, Cam.transform.forward);
            Cam.transform.position += at - Cam.ViewportToWorldPoint(new Vector3(vx, vy, d));
            yield return Frames(4);
        }

        // The format's frame, its classes on the roots and the layout settled
        private static IEnumerator Format(int w, int h)
        {
            yield return Frames(4);
            yield return CardTestInput.EffectsDone();
            Assert.AreEqual(ScreenFormatRule.IdOf(w, h), ThemeController.Format?.Format?.format, "precondition: the format follows the frame");
        }

        private IEnumerator Open(SheetStopRule.Stop stop = SheetStopRule.Stop.Half)
        {
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(stop);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
            yield return Frames(6);
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == Painting, "precondition: the painting's card is open");
        }

        private static Rect Screen => Main.Layer.panel.visualTree.worldBound;

        // ---- behaviour ----

        // LY-09, LY-10, LY-C1, LY2-43: held sideways the card is a side sheet on the right at full height (360 / 440), with one stop -- Half
        // is Full, Down goes to the Mini; its hero is at most 55 % of the height (phone) or 300 pt (tablet), the phone's with no overline
        [UnityTest]
        public IEnumerator Landscape_TheCard_IsASideSheet_AtFullHeight_WithOneStop([Values(0, 1)] int tablet)
        {
            var (w, h, side, heroMax) = tablet == 1 ? (1180, 820, 440f, 300f) : (844, 390, 360f, 390f * 0.55f);
            using (new CardTestInput.FixedGameViewSize(w, h))
            {
                yield return Format(w, h);
                yield return FlatWall();
                yield return Open(SheetStopRule.Stop.Half);
                Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "one stop: Half is Full");
                var sheet = Sheet.Root.worldBound;
                Assert.AreEqual(Screen.xMax, sheet.xMax, 1f, "at the right edge");
                Assert.AreEqual(side, sheet.width, 1f, "--ts-fmt-side-sheet wide");
                Assert.AreEqual(Screen.yMin, sheet.yMin, 1f, "from the top...");
                Assert.AreEqual(Screen.yMax, sheet.yMax, 1f, "...to the foot");
                var hero = Sheet.Stack.HeaderView.HeroPart.worldBound;
                Assert.LessOrEqual(hero.height, heroMax + 1f, "the hero within the format's most");
                Assert.AreEqual(tablet == 0, Sheet.Root.ClassListContains(PoiCardSheetView.CompactClass), "the phone's compact hero");
                if (tablet == 0) Assert.AreEqual(DisplayStyle.None, Sheet.Stack.HeaderView.Eyebrow.resolvedStyle.display, "no overline");
                Card.Go(CardFlowRule.Move.Down);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                yield return Frames(4);
                Assert.AreEqual(CardFlowRule.Place.Mini, Card.FlowPlace, "Down goes to the Mini");
                Card.Go(CardFlowRule.Move.Up);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                Assert.AreEqual(CardFlowRule.Place.Full, Card.FlowPlace, "Up comes back to the one stop");
            }
        }

        // LY-10, LY-25, LY2-17: a phone held sideways (390 and 360 high): at rest the hero, the guide's panel and the section bar never overlap;
        // the panel gives way first (the suggestions, the context line, then the ask row; its invitation stays), the hero then follows, its
        // title still under the top row
        [UnityTest]
        public IEnumerator PhoneLandscape_TheHero_TheGuidesPanel_AndTheBar_NeverOverlap([Values(390, 360)] int h)
        {
            int w = h == 390 ? 844 : 800;
            using (new CardTestInput.FixedGameViewSize(w, h))
            {
                yield return Format(w, h);
                yield return FlatWall();
                yield return Open(SheetStopRule.Stop.Full);
                yield return Frames(8);
                var panel = Main.GuidePanels.OnCard;
                Assert.AreSame(panel, Sheet.HeroPiece, "precondition: the guide's panel after the hero");
                Rect p = panel.worldBound, hero = Sheet.Stack.HeaderView.HeroPart.worldBound, title = Sheet.Stack.HeaderView.HeroTitle.worldBound;
                float barTop = BarTop(Sheet.Slots.Bar.Drawing);
                float rowFoot = Sheet.Root.worldBound.yMin + Sheet.ButtonsFoot();
                TestContext.WriteLine($"h={h} hero={hero.yMax:F1} panel={p.yMin:F1}..{p.yMax:F1} step={panel.LowStep} barTop={barTop:F1} title={title.yMin:F1} rowFoot={rowFoot:F1} pieceRoom={Sheet.HeroPieceRoom:F1}");
                Assert.AreEqual(DisplayStyle.Flex, panel.Head.resolvedStyle.display, "the invitation stays (LY-10)");
                Assert.LessOrEqual(p.yMax, barTop + 0.5f, "the panel ends above the section bar, its raised discs too");
                Assert.GreaterOrEqual(p.yMin, hero.yMax - 16.5f, "the panel rises only the section's overlap over the hero (LY-25)");
                Assert.GreaterOrEqual(title.yMin, rowFoot - 0.5f, "the hero's title under the top row");
                // - and it gives way only as needed: at the format's most (55 %), or the panel right over the bar
                Assert.IsTrue(Mathf.Abs(hero.height - h * 0.55f) < 1f || Mathf.Abs(p.yMax - (barTop - PoiCardSheetView.PieceBarGap)) < 1f,
                    $"the hero gives way only as needed (hero {hero.height:F1}, panel to {p.yMax:F1}, bar at {barTop:F1})");
            }
        }

        // LY-28: while the guide's strip stands over the card's foot, the card's own panel is hidden (nothing through the strip's glass),
        // and the strip keeps at least 8 pt above the bar's raised discs
        [UnityTest]
        public IEnumerator TheGuidesStrip_HidesTheCardsPanel_AndClearsTheBarDiscs([Values(844, 390)] int w)
        {
            int h = w == 844 ? 390 : 844;
            using (new CardTestInput.FixedGameViewSize(w, h))
            {
                yield return Format(w, h);
                yield return StartTheGuide();
                Card.GoTo(CardFlowRule.Place.Half);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                yield return Frames(30);
                var strip = Main.GuideStrip;
                Assert.Greater(strip.worldBound.height, 0f, "precondition: the strip shows");
                var panel = Main.GuidePanels.OnCard;
                Assert.IsTrue(Sheet.HeroPieceAway, "the card's panel is away while the strip shows");
                Assert.AreEqual(DisplayStyle.None, panel.resolvedStyle.display, "nothing of the panel shows through the strip");
                // - in the panel's place right under the hero, or, where that place is below the sheet's foot (Half held up), whole at the foot
                Assert.LessOrEqual(strip.worldBound.yMax, Sheet.Root.worldBound.yMax + 0.5f, "the strip is whole inside the card");
                if (Sheet.FootPieceInSlot)
                    Assert.That(strip.worldBound.yMin - Sheet.Stack.HeaderView.HeroPart.worldBound.yMax, Is.InRange(-100f, 16.5f), "right under the hero, no empty block between");
                // - the bar is there at the stops that show it (not at Half on a portrait phone)
                bool bar = BarShown();
                TestContext.WriteLine($"w={w} bar={bar} strip={strip.worldBound.yMax:F1} barTop={BarTop(Sheet.Slots.Bar.Drawing):F1}");
                if (bar) Assert.LessOrEqual(strip.worldBound.yMax, BarTop(Sheet.Slots.Bar.Drawing) - 8f + 0.5f, "the strip clears the bar's raised discs by 8 pt");
                Card.GoTo(CardFlowRule.Place.Full);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                yield return Frames(20);
                Assert.IsTrue(BarShown(), "precondition: the bar at Full");
                Assert.Greater(strip.worldBound.height, 0f, "the strip still shows at Full");
                Assert.LessOrEqual(strip.worldBound.yMax, BarTop(Sheet.Slots.Bar.Drawing) - 8f + 0.5f, "at Full too");
            }
        }

        private bool BarShown() => Sheet.Slots.Bar.Root.resolvedStyle.display != DisplayStyle.None && !Sheet.BottomArea.ClassListContains(CardChromeView.BottomHiddenClass);

        // The bar's drawn top: its row, or its raised discs over it
        private static float BarTop(TsNavBar bar) => bar.Row.worldBound.yMin + Mathf.Min(0f, bar.BumpHeight);

        // LY-08, LY-18: a tablet held up shows the card in a centred column of 640 with Half and Full; the hero never past 40 % of the screen;
        // at Full the top row stays in view above it
        [UnityTest]
        public IEnumerator TabletPortrait_TheCard_IsACentredColumn_HalfAndFull_TheTopRowStays()
        {
            using (new CardTestInput.FixedGameViewSize(820, 1180))
            {
                yield return Format(820, 1180);
                yield return FlatWall();
                yield return Open(SheetStopRule.Stop.Half);
                Assert.AreEqual(SheetStopRule.Stop.Half, Sheet.Stop, "Half as on the phone");
                var sheet = Sheet.Root.worldBound;
                Assert.AreEqual(640f, sheet.width, 1f, "the reading column");
                Assert.AreEqual(Screen.center.x, sheet.center.x, 1f, "centred");
                Assert.LessOrEqual(Sheet.Stack.HeaderView.HeroPart.worldBound.height, 1180f * 0.4f + 1f, "the hero at most 40 % of the screen");
                yield return Open(SheetStopRule.Stop.Full);
                yield return Frames(6);
                Assert.IsTrue(Host.TopShown, "the top row stays at Full");
                var top = Main.TopButtons.First().worldBound;
                Assert.GreaterOrEqual(Sheet.Root.worldBound.yMin, top.yMax, "the card's Full under the top row");
            }
        }

        // LY-18, LY-19: a tablet held sideways keeps the top row and the bar beside the open card (the card on the right)
        [UnityTest]
        public IEnumerator TabletLandscape_TheTopRowAndTheBar_StayBesideTheCard()
        {
            using (new CardTestInput.FixedGameViewSize(1180, 820))
            {
                yield return Format(1180, 820);
                yield return FlatWall();
                yield return Open();
                yield return Frames(6);
                float edge = Sheet.Root.worldBound.xMin;
                Assert.IsTrue(Host.TopShown, "the top row in view");
                Assert.LessOrEqual(Main.TopButtons.Last().worldBound.xMax, edge, "the top row beside the card");
                Assert.IsTrue(Main.BarShown, "the bar in view");
                Assert.LessOrEqual(Main.Bar.worldBound.xMax, edge + 0.5f, "the bar beside the card");
                Assert.AreEqual(edge / 2f, Main.Bar.worldBound.center.x, 2f, "centred in the room beside it");
            }
        }

        // LY-05, LY-13, LY-11: a phone held sideways: the bar a rail at the right (its first item at the top), the top row clear of it; the
        // Mini at the foot's left at the search's width; a tablet's Mini centred at 480
        [UnityTest]
        public IEnumerator PhoneLandscape_TheBarIsARailAtTheRight_TheMiniAtTheFootsLeft_ATabletsMiniCentred()
        {
            using (new CardTestInput.FixedGameViewSize(844, 390))
            {
                yield return Format(844, 390);
                yield return FlatWall();
                Assert.IsTrue(Main.Rail, "A phone held sideways = Rail (the default)");
                var bar = Main.Bar.worldBound;
                Assert.Greater(bar.height, bar.width, "a column");
                Assert.Greater(bar.xMin, Screen.width * 0.8f, "at the right");
                var items = Main.Bar.Items;
                Assert.Less(items[0].Button.worldBound.center.y, items[items.Count - 1].Button.worldBound.center.y, "the first item at the top");
                Assert.LessOrEqual(Main.TopButtons.Last().worldBound.xMax, bar.xMin, "the top row clear of the rail");
                // - the zoom's pill (when shown) docks at the foot beside the rail, never above the screen
                var zoom = Object.FindFirstObjectByType<ZoomControlView>();
                if (zoom != null && zoom.Pill.resolvedStyle.display == DisplayStyle.Flex)
                {
                    var pill = zoom.Pill.worldBound;
                    Assert.GreaterOrEqual(pill.yMin, 0f, "the zoom pill on the screen");
                    Assert.LessOrEqual(pill.xMax, bar.xMin, "...beside the rail");
                }
                yield return Open();
                Card.GoTo(CardFlowRule.Place.Mini);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                yield return Frames(6);
                var mini = Card.Mini.Mini.worldBound;
                Assert.Less(mini.center.x, Screen.width / 2f, "the Mini at the left");
                Assert.AreEqual(360f, Card.Mini.Mini.layout.width, 1f, "at the search's width (its layout: its enter scale aside)");
            }
            using (new CardTestInput.FixedGameViewSize(1180, 820))
            {
                yield return Format(1180, 820);
                yield return Frames(6);
                var mini = Card.Mini.Mini.worldBound;
                Assert.AreEqual(480f, Card.Mini.Mini.layout.width, 1f, "a tablet's Mini at the search's width");
                Assert.AreEqual(Screen.center.x, mini.center.x, 1f, "centred");
            }
        }

        // LY-12: the guide's strip and its options stay inside the card's box (the side sheet), never across the wall
        [UnityTest]
        public IEnumerator TheGuidesStripAndOptions_StayInsideTheCardsBox()
        {
            using (new CardTestInput.FixedGameViewSize(1180, 820))
            {
                yield return Format(1180, 820);
                yield return StartTheGuide();
                Card.GoTo(CardFlowRule.Place.Half);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                yield return Frames(10);
                var box = Sheet.Root.worldBound;
                var strip = Main.GuideStrip.worldBound;
                Assert.Greater(strip.height, 0f, "precondition: the strip");
                Assert.GreaterOrEqual(strip.xMin, box.xMin - 0.5f, "the strip inside the box");
                Assert.LessOrEqual(strip.xMax, box.xMax + 0.5f);
                Main.OpenOptions();
                yield return CardTestInput.EffectsDone();
                yield return Frames(6);
                var options = Main.GuideOptions.Surface.worldBound;
                Assert.GreaterOrEqual(options.xMin, box.xMin - 0.5f, "the options inside the box");
                Assert.LessOrEqual(options.xMax, box.xMax + 0.5f);
            }
        }

        private IEnumerator StartTheGuide()
        {
            yield return FlatWall();
            var place = TourPlanRule.FirstToured(Session.Config.pois);
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            yield return Frame(place.id);
            Assert.IsTrue(AppActions.Current.Run(GuideActions.Here, new ActionContext { Host = "ontap", Place = place.id }), "the guide here");
            float until = Time.realtimeSinceStartup + 10f;
            while (Card.FlowPlace != CardFlowRule.Place.Tablet && Time.realtimeSinceStartup < until) yield return null;
            Assert.AreEqual(CardFlowRule.Place.Tablet, Card.FlowPlace, "precondition: the guide on the wall");
            yield return Frames(10);
        }

        // ---- the visual walk (prints only) ----

        // Each format x Premium light / Playful dark: the main screen with the guide's panel, On tap, the card at its first stop and at Full,
        // the guide on the wall (tablet + Mini), the guide's strip and options on the card, the Mini alone
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Formats([Values("premium_light", "playful_dark")] string pair, [Values(0, 1, 2, 3, 4)] int which)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            var f = Formats[which];
            using (new CardTestInput.FixedGameViewSize(f.W, f.H))
            {
                yield return Format(f.W, f.H);
                string tag = "_" + f.Name + "_" + look;
                yield return FlatWall();
                yield return Frame(Painting);
                yield return Print("1_main" + tag);
                Router.Open(GuideActions.Panel);
                yield return CardTestInput.EffectsDone();
                yield return Frames(8);
                yield return Print("2_guide_panel" + tag);
                Router.Close(GuideActions.Panel);
                yield return CardTestInput.EffectsDone();
                Assert.IsTrue(OnTapHost.Tap(Session, Painting), "On tap opened");
                yield return new WaitForSecondsRealtime(0.8f);
                yield return Print("3_ontap" + tag);
                OnTap.Close(false);
                yield return Frames(4);
                yield return Open(SheetStopRule.Stop.Half);
                yield return Print("4_card" + tag);
                yield return Open(SheetStopRule.Stop.Full);
                yield return Print("5_card_full" + tag);
                SelectionEventBus.Clear();
                yield return CardTestInput.EffectsDone();
                yield return StartTheGuide();
                yield return Frame(Painting, 6f);
                yield return Frames(10);
                yield return Print("6_wall_mini" + tag);
                Card.GoTo(CardFlowRule.Place.Half);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                yield return Frames(10);
                yield return Print("7_card_strip" + tag);
                Main.OpenOptions();
                yield return CardTestInput.EffectsDone();
                yield return Frames(6);
                yield return Print("8_card_options" + tag);
                Main.CloseOptions();
                yield return CardTestInput.EffectsDone();
                Card.GoTo(CardFlowRule.Place.Mini);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                yield return Frames(10);
                yield return Print("9_mini" + tag);
            }
        }
    }
}
