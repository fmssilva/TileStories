// U-DC22 on the real LivingRoom scene: the card's top strip (LY2-38: one strip, the card's colour 100 % at the top -> 0 % 12 pt under the
// buttons, Half and Full), the hero's words (LY2-14, LY2-30) and the domain's formats (phone/tablet x portrait/landscape: the main
// guide panel clear of the bar and the card, the guide's Mini clear of the block it reads, the chosen place at Half). Prints:
// TestEvidence/U-DC22/<state>_<format>_<style>_<mode>.png.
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
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class CardTopFormatsSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting", Text = "block_21";
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;

        private static readonly (string Style, string Mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private static readonly (int W, int H, string Name)[] Formats =
            { (390, 844, "phone"), (844, 390, "phoneland"), (820, 1180, "tablet"), (1180, 820, "tabletland") };

        [UnityTearDown]
        public IEnumerator Restore()
        {
            _tour?.Voice?.Stop();
            _tour?.Threads.Clear();
            Card?.ShowMark.Clear();
            if (Router != null)
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
            SelectionEventBus.Clear();
            if (Main?.GuidePanels != null) Main.GuidePanels.Pinned = null;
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

        // Azu's jump (DC-191/192: its comet, Playful's motion lines and dust) is a 0.6 s move; a print waits for him to land
        private static IEnumerator Print(string name)
        {
            for (int i = 0; i < 120 && Main?.Presence?.Jump != null && Main.Presence.Jump.Playing; i++) yield return null;
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("U-DC22", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator Open(SheetStopRule.Stop stop = SheetStopRule.Stop.Half)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(stop);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == Painting, "precondition: the painting's card is open");
        }

        // The Full card from the header's Screen (the flow's own way there)
        private IEnumerator Full()
        {
            yield return Open();
            if (Card.FlowPlace != CardFlowRule.Place.Full)
            {
                var screen = Sheet.Flow.Toggle.Items[CardFlowRule.ScreenSegment];
                yield return CardTestInput.Tap(screen.panel, screen.worldBound.center);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                yield return Frames(8);
            }
        }

        // The lowest point of the top row's buttons (X · Screen | Wall · Down), in the sheet's space
        private float ButtonsFoot()
        {
            float foot = Sheet.CloseButton.layout.yMax;
            foreach (var e in new VisualElement[] { Sheet.Flow.Toggle, Sheet.Flow.Down })
                if (e != null && e.resolvedStyle.display == DisplayStyle.Flex && e.panel != null)
                    foot = Mathf.Max(foot, Sheet.Root.WorldToLocal(e.worldBound.max).y);
            return foot;
        }

        // A page button of the stack (a card action below the hero) brought under the top row's middle
        private IEnumerator PageButtonUnderTheRow()
        {
            float rowMid = Sheet.CloseButton.worldBound.center.y;
            var hero = Sheet.Stack.HeaderView?.HeroPart;
            float heroFoot = hero != null && hero.panel != null ? hero.worldBound.yMax : rowMid;
            if (Sheet.HeroPiece != null && Sheet.HeroPiece.panel != null) heroFoot = Mathf.Max(heroFoot, Sheet.HeroPiece.worldBound.yMax);
            var button = Sheet.Stack.Scroll.contentContainer.Query<VisualElement>().ToList()
                .Where(b => (b is Button || b.ClassListContains("card-action") || b.ClassListContains("ts-button")) && b.Q<Label>() != null)
                .FirstOrDefault(b => b.resolvedStyle.display == DisplayStyle.Flex && b.worldBound.yMin > heroFoot && b.worldBound.height > 20f);
            Assert.IsNotNull(button, "precondition: a page button below the hero");
            Sheet.Stack.Scroll.scrollOffset += new Vector2(0f, button.worldBound.center.y - rowMid);
            yield return Frames(10);
            Debug.Log("[U-DC22] page button '" + button.Q<Label>()?.text + "' at " + button.worldBound + "; row mid " + rowMid);
        }

        private void LogTop(string tag)
        {
            Debug.Log("[U-DC22] " + tag + ": close " + Sheet.CloseButton.worldBound + " toggle " + Sheet.Flow.Toggle.worldBound + " down "
                + Sheet.Flow.Down.worldBound + " foot " + ButtonsFoot() + " strip " + Sheet.TopShade.worldBound + " band " + Sheet.ChromeBand.worldBound
                + " sheet " + Sheet.Root.worldBound + " scroll " + Sheet.Stack.Scroll.contentViewport.worldBound);
        }

        // ---- behaviour ----

        // LY2-38: one strip at Half and Full, 12 pt under the buttons' lowest point, the card's colour (its own alpha) at the top -> nothing,
        // linear; Full past the hero the page is cut under it (LY2-32), the card's colour, never denser than the card
        [UnityTest]
        public IEnumerator TheTopStrip_IsOneLinearStrip_12PtUnderTheButtons_AtHalfAndFull()
        {
            yield return Open();
            Assert.IsTrue(CardTokenColours.TryResolve(Sheet.TopShade, PoiCardSheetView.CardColourToken, out Color card), "precondition: the card's colour");
            void AssertStrip(string where)
            {
                float foot = Sheet.ButtonsFoot();
                Assert.AreEqual(foot + TopStripRule.Margin, Sheet.TopShade.layout.height, 0.5f, where + ": 12 pt under the buttons' lowest point");
                Assert.AreEqual(1f, Sheet.TopShade.resolvedStyle.opacity, 0.01f, where + ": shown");
                var stops = Sheet.TopStrip.Options.Stops;
                Assert.AreEqual(card.a, LookKit.FadeRule.ColourAt(stops, 0f).a, 0.01f, where + ": the card's colour at the top, never denser");
                Assert.AreEqual(card.a * 0.5f, LookKit.FadeRule.ColourAt(stops, Sheet.TopShade.layout.height / 2f).a, 0.01f, where + ": linear");
                Assert.Less(LookKit.FadeRule.ColourAt(stops, Sheet.TopShade.layout.height, below: false).a, 0.01f, where + ": nothing at its foot");
            }
            AssertStrip("Half");
            yield return Full();
            AssertStrip("Full, over the hero");
            Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, Sheet.Stack.HeaderView.HeroBottom() + 300f);
            yield return Frames(4);
            // - the band eases in with the class (a USS transition)
            yield return new WaitForSecondsRealtime(0.6f);
            Assert.IsFalse(Sheet.Root.ClassListContains(BlockStackView.BarsOnHeroClass), "precondition: past the hero");
            AssertStrip("Full, past the hero");
            var cut = Sheet.TopFade.Options.Stops;
            float strip = Sheet.TopShade.layout.height;
            Assert.AreEqual(card.a, LookKit.FadeRule.ColourAt(cut, strip - 1f).a, 0.01f, "the page cut solid under the row, the card's own alpha");
            Assert.Less(LookKit.FadeRule.ColourAt(cut, strip + TopStripRule.CutRamp, below: false).a, 0.01f, "then 22 pt to nothing");
            Assert.AreEqual(1f, Sheet.ChromeBand.resolvedStyle.opacity, 0.01f, "the cut shows past the hero");
        }

        // LY2-14: the hero's title has no outline and no back label (its text-shadow left Media.uss; resolvedStyle does not carry it)
        [UnityTest]
        public IEnumerator TheHerosTitle_IsBare()
        {
            yield return Open();
            var header = Sheet.Stack.HeaderView;
            var title = header.HeroTitle;
            Assert.AreEqual(0f, title.resolvedStyle.unityTextOutlineWidth, 0.001f, "no outline");
            Assert.IsFalse(header.Words.HaloLabels.Any(l => l.text == title.text), "no back label under the title");
            Assert.IsNotEmpty(header.Words.HaloLabels, "the other words keep theirs");
        }

        // DC-291: the chat's head says the context once -- in «You're reading», never again in the head's lines
        [UnityTest]
        public IEnumerator TheChatHead_SaysTheContextOnce_InYoureReading()
        {
            yield return Open();
            Router.Open(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
            var thread = _tour.Threads.For(Painting);
            thread.Asked("When was the palace built?");
            thread.Said("King Manuel I moved the court here around 1500.");
            Main.GuidePanels.Pinned = GuideMood.Speak;
            yield return Frames(6);
            var chat = Main.GuidePanels.Floating;
            Assert.IsNotNull(chat, "precondition: the chat");
            string context = chat.ContextWords.text;
            Assert.IsNotEmpty(context, "«You're reading» says what is read");
            Assert.AreEqual(DisplayStyle.Flex, chat.Context.resolvedStyle.display);
            foreach (var line in new[] { chat.Line.text, chat.Sub.text })
                StringAssert.DoesNotContain(context, line, "the head never repeats the context");
            Main.GuidePanels.Pinned = null;
        }

        // DC-199: the Live rim's comet stands still while Azu flies, and runs on from there after
        [UnityTest]
        public IEnumerator TheLiveRim_StandsStillWhileAzuFlies()
        {
            SelectionEventBus.Clear();
            yield return CardTestInput.EffectsDone();
            Router.Open(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
            var live = Main.Panel.LiveLayer;
            Assert.IsNotNull(live, "precondition: the main guide panel is Live");
            var flying = Main.GuidePanels.AzuFlying;
            try
            {
                Main.GuidePanels.Pinned = GuideMood.Speak;
                yield return new WaitForSecondsRealtime(0.2f);
                Main.GuidePanels.AzuFlying = () => true;
                yield return Frames(4);
                float held = live.Head;
                Assert.GreaterOrEqual(held, 0f, "precondition: a comet");
                yield return new WaitForSecondsRealtime(0.4f);
                Assert.AreEqual(held, live.Head, 1e-4f, "flying: the comet stands still");
                Main.GuidePanels.AzuFlying = () => false;
                yield return Frames(2);
                float from = live.Head;
                Assert.AreEqual(held, from, 0.02f, "landed: it runs on from where it stood (no jump)");
                yield return new WaitForSecondsRealtime(0.3f);
                Assert.AreNotEqual(from, live.Head, "...and runs again");
            }
            finally { Main.GuidePanels.AzuFlying = flying; Main.GuidePanels.Pinned = null; }
        }

        // DC-174/196: the zoom's soft close is a 32 pt disc in a 44+ pt target, in every density
        [UnityTest]
        public IEnumerator TheZoomsClose_IsA32PtDisc()
        {
            yield return Open();
            Assert.IsTrue(Card.ShowBlock(Painting, "block_10", CardShowMark.Mark.Detail(0, new Rect(0.46f, 0.4f, 0.08f, 0.14f))));
            yield return CardTestInput.UntilStill(Sheet);
            yield return new WaitForSecondsRealtime(ShowFrameRule.CloseAfterS + 0.4f);
            var frame = Card.ShowMark.Frame;
            Assert.IsTrue(frame.CloseShown, "precondition: the soft close");
            Assert.AreEqual(ShowFrameRule.CloseDrawn, frame.CloseDisc.worldBound.width, 0.5f, "32 pt wide");
            Assert.AreEqual(ShowFrameRule.CloseDrawn, frame.CloseDisc.worldBound.height, 0.5f, "32 pt tall");
            Assert.GreaterOrEqual(frame.CloseButton.worldBound.width, ShowFrameRule.CloseTarget, "a whole target");
        }

        // Phone landscape: the main guide panel stands above the bar and under the top row, its ask bar whole (LY-06, LY2-17)
        [UnityTest]
        public IEnumerator PhoneLandscape_TheMainPanel_FitsBetweenTheTopRowAndTheBar_ItsAskBarWhole()
        {
            using (new CardTestInput.FixedGameViewSize(844, 390))
            {
                yield return null;
                SelectionEventBus.Clear();
                yield return CardTestInput.EffectsDone();
                Router.Open(GuideActions.Panel);
                yield return CardTestInput.EffectsDone();
                yield return Frames(8);
                var panel = Main.Panel.worldBound;
                var bar = Main.Bar.worldBound;
                // - the bar a rail at the right (LY-05, the default): the panel's column beside it, on the screen
                if (Main.Rail) Assert.LessOrEqual(panel.xMax, bar.xMin + 0.5f, "beside the rail");
                else Assert.LessOrEqual(panel.yMax, bar.yMin + 0.5f, "above the bar");
                Assert.LessOrEqual(panel.yMax, Main.Panel.panel.visualTree.worldBound.yMax + 0.5f, "on the screen");
                Assert.LessOrEqual(panel.width, 360f + 0.5f, "a column as wide as the search (LY-06)");
                var ask = Main.Panel.AskBar.worldBound;
                Assert.GreaterOrEqual(ask.yMin, panel.yMin - 0.5f, "the ask bar inside the panel");
                Assert.LessOrEqual(ask.yMax, panel.yMax + 0.5f, "...whole, never cut");
                Router.Close(GuideActions.Panel);
                yield return CardTestInput.EffectsDone();
            }
        }

        // Phone landscape: the block the guide reads is lifted clear of its Mini at the foot
        [UnityTest]
        public IEnumerator PhoneLandscape_TheBlockBeingRead_ClearsTheGuidesMini()
        {
            using (new CardTestInput.FixedGameViewSize(844, 390))
            {
                yield return null;
                yield return Open();
                Router.Open(GuideActions.Panel);
                yield return CardTestInput.EffectsDone();
                Assert.IsTrue(Card.ShowBlock(Painting, Text, CardShowMark.Mark.Block(), "For about 250 years the kings of Portugal lived by the river."));
                yield return CardTestInput.UntilStill(Sheet);
                yield return new WaitForSecondsRealtime(1f);
                yield return CardTestInput.UntilStill(Sheet);
                var mini = Main.GuidePanels.Floating;
                Assert.IsTrue(mini != null && mini.Collapsed, "precondition: the guide's Mini");
                var block = Card.ShowMark.On.worldBound;
                float band = Card.ShowView().bandBottom;
                if (block.height + ShowClearRule.Gap <= mini.worldBound.yMin - band)
                    Assert.LessOrEqual(block.yMax + ShowClearRule.Gap, mini.worldBound.yMin + 0.5f, "the block's last line clear of the Mini");
                else Assert.AreEqual(band, block.yMin, 1f, "taller than the room: its top at the top row");
            }
        }

        // ---- the visual walk (prints only) ----

        // The top strip at Half (over the hero) and Full (at the top and a page button under the row), phone portrait, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TopStrip()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                foreach (var (style, mode) in Looks)
                {
                    string look = Look(style, mode);
                    yield return Open();
                    Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                    yield return Frames(8);
                    LogTop("half " + look);
                    yield return Print("1_half_top_phone_" + look);
                    yield return Full();
                    Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                    yield return Frames(8);
                    LogTop("full " + look);
                    yield return Print("2_full_top_phone_" + look);
                    yield return PageButtonUnderTheRow();
                    LogTop("full scrolled " + look);
                    yield return Print("3_full_scrolled_phone_" + look);
                    // - the option set aside: the strip alone, no cut (the page under the row)
                    Sheet.ChromeBand.style.opacity = 0f;
                    yield return new WaitForSecondsRealtime(0.6f);
                    yield return Print("3b_full_scrolled_nocut_phone_" + look);
                    Sheet.ChromeBand.style.opacity = StyleKeyword.Null;
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
        }

        // The formats: the main guide panel (no card; the card at Peek), the chat over the card, the guide's Mini reading a block, the
        // zoom's close; Premium light and Playful dark (the LY2 formats pair), each format
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Formats([Values("premium_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            foreach (var f in Formats)
            {
                using (new CardTestInput.FixedGameViewSize(f.W, f.H))
                {
                    yield return null;
                    string tag = "_" + f.Name + "_" + look;
                    // - the main screen's guide panel, no card
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                    Router.Open(GuideActions.Panel);
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(8);
                    Debug.Log("[U-DC22] main panel" + tag + ": " + Main.Panel.worldBound + " bar " + Main.Bar.worldBound);
                    yield return Print("4_main_panel" + tag);
                    Router.Close(GuideActions.Panel);
                    yield return CardTestInput.EffectsDone();
                    // - the card open (its first stop in this format), then the chat over it
                    yield return Open();
                    yield return Print("5_card" + tag);
                    Router.Open(GuideActions.Panel);
                    yield return CardTestInput.EffectsDone();
                    var thread = _tour.Threads.For(Painting);
                    thread.Asked("When was the palace built?");
                    thread.Said("King Manuel I moved the court here around 1500. Shall I show you the palace in the old drawing?");
                    yield return Frames(8);
                    yield return Print("6_chat" + tag);
                    // - the guide reads a block: its Mini («Showing you») and the block's last line
                    Assert.IsTrue(Card.ShowBlock(Painting, Text, CardShowMark.Mark.Block(), "For about 250 years the kings of Portugal lived by the river."));
                    yield return CardTestInput.UntilStill(Sheet);
                    yield return new WaitForSecondsRealtime(1.2f);
                    var block = Card.ShowMark.On;
                    Debug.Log("[U-DC22] reading" + tag + ": block " + block?.worldBound + " mini " + Main.GuidePanels.Floating?.worldBound
                        + " viewport " + Sheet.Stack.Scroll.contentViewport.worldBound);
                    yield return Print("7_reading" + tag);
                    Card.ShowMark.Clear();
                    _tour.Voice.Stop();
                    _tour.Threads.Clear();
                    foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
        }

        // U-DC11 in the other formats: the chosen place at the card's first stop, in view (the corners) and off the right (the edge guide)
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_ChosenPlace([Values("premium_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            foreach (var f in Formats.Where(x => x.Name != "phone"))
            {
                using (new CardTestInput.FixedGameViewSize(f.W, f.H))
                {
                    yield return null;
                    AppScreensSettings screens = null;
                    var read = Session.Documents.Read(AppShellRegistrations.Screens, r => screens = r);
                    while (read.MoveNext()) yield return read.Current;
                    WallArSessionHost.Of(Session).ShowFlat(true, AppLaunchHost.Picture(Session, screens));
                    ARZoomState.SetZoom(2f, 1f, 12f);
                    yield return Frames(4);
                    var marker = Marker(Painting);
                    yield return Put(marker, 0.5f, 0.3f);
                    Assert.IsTrue(OnTapHost.Tap(Session, Painting), "On tap opened");
                    yield return new WaitForSecondsRealtime(0.8f);
                    yield return FingerOn(OnTap.Panel.Document, OnTap.View.Button(CardActions.Card));
                    yield return Frames(8);
                    var guide = WorldLayer.Of(Session).Chosen;
                    float cardTop = Sheet.Root.worldBound.yMin;
                    float vy = 1f - cardTop * 0.5f / Sheet.Root.panel.visualTree.worldBound.height;
                    yield return Put(marker, 0.5f, vy);
                    Debug.Log("[U-DC22] chosen " + f.Name + ": place " + Card.FlowPlace + " guiding " + guide.Guiding + " in view " + guide.InView
                        + " frame " + guide.FrameView.Target + " card top " + cardTop);
                    yield return new WaitForSecondsRealtime(0.4f);
                    yield return Print("9_chosen_in_view_" + f.Name + "_" + look);
                    yield return Put(marker, 1.5f, vy);
                    Debug.Log("[U-DC22] chosen off " + f.Name + ": side " + guide.Indicator.Side + " chevron " + guide.Indicator.ChevronAt);
                    yield return new WaitForSecondsRealtime(0.4f);
                    yield return Print("9_chosen_off_" + f.Name + "_" + look);
                    guide.Clear();
                    foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                    OnTap.Close(false);
                    SelectionEventBus.Clear();
                    WallArSessionHost.Of(Session).ShowFlat(false);
                    yield return CardTestInput.EffectsDone();
                }
            }
        }

        private IEnumerator Put(MarkerView m, float vx, float vy)
        {
            for (int i = 0; i < 3; i++)
            {
                var at = m.transform.position;
                float d = Vector3.Dot(at - Cam.transform.position, Cam.transform.forward);
                Cam.transform.position += at - Cam.ViewportToWorldPoint(new Vector3(vx, vy, d));
                yield return Frames(2);
            }
            yield return Frames(3);
        }

        // The guide's zoom on a small detail: its soft close's disc (32 pt)
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_ZoomClose()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return Open();
                Assert.IsTrue(Card.ShowBlock(Painting, "block_10", CardShowMark.Mark.Detail(0, new Rect(0.46f, 0.4f, 0.08f, 0.14f))));
                yield return CardTestInput.UntilStill(Sheet);
                yield return new WaitForSecondsRealtime(2f);
                var disc = Card.ShowMark.Frame.CloseButton.Q(className: "ts-show-frame__close-disc");
                Debug.Log("[U-DC22] zoom close: target " + Card.ShowMark.Frame.CloseButton.worldBound + " disc " + disc.worldBound
                    + " layout " + disc.layout + " scale " + Card.ShowMark.Frame.worldTransform.lossyScale);
                yield return Print("8_zoom_phone_premium_light");
            }
        }
    }
}
