// U-DC22: the card's head, hero words and formats on LivingRoom.
// The card's head is the kit top bar, its gradient full width (U-CL-CARD-2); phone/tablet x portrait/landscape.
// Prints: TestEvidence/U-DC22/<state>_<format>_<style>_<mode>.png.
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
        private const string CardHeadPrints = "rounds/U-CL-CARD-SHEET/prints";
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

        private IEnumerator Full()
        {
            yield return Open();
            if (Card.FlowPlace != CardFlowRule.Place.Full)
            {
                Sheet.SetStop(SheetStopRule.Stop.Full);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                yield return Frames(8);
            }
        }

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
            Debug.Log("[U-DC22] " + tag + ": close " + Sheet.CloseButton.worldBound + " head " + Sheet.Flow.Root.worldBound + " down "
                + Sheet.Flow.Down.worldBound + " foot " + Sheet.ButtonsFoot() + " band " + Sheet.Head.TopBand.worldBound
                + " sheet " + Sheet.Root.worldBound + " scroll " + Sheet.Stack.Scroll.contentViewport.worldBound);
        }

        [UnityTest]
        public IEnumerator TheCardsHead_IsTheKitBar_ItsGradientFullWidth_FromTheTop_AtHalfAndFull()
        {
            void AssertHead(string where)
            {
                var head = Sheet.Head;
                Assert.AreSame(Sheet.Root, head.Host, where + ": the card is the bar's host");
                Assert.IsTrue(head.FadeShown, where + ": the bar's own gradient shows, over the hero too");
                var band = head.TopBand.worldBound;
                var card = Sheet.Root.worldBound;
                Assert.AreEqual(card.yMin, band.yMin, 0.6f, where + ": from the card's top edge");
                Assert.AreEqual(card.width, band.width, 0.6f, where + ": the card's full width");
                Assert.GreaterOrEqual(band.yMax + 0.5f, head.Bar.worldBound.yMax, where + ": under the whole row");
                foreach (var mark in new VisualElement[] { Sheet.CloseButton, Sheet.MenuButton }.Where(m => m.resolvedStyle.display == DisplayStyle.Flex))
                {
                    Assert.IsTrue(head.Bar.Contains(mark), where + ": " + mark.name + " is a part of the bar's row");
                    var picked = Sheet.Root.panel.Pick(mark.worldBound.center);
                    Assert.IsTrue(picked == mark || mark.Contains(picked), where + ": a tap on " + mark.name + " reaches it (picked " + picked?.name + ")");
                }
            }
            yield return Open();
            AssertHead("Half");
            Assert.AreEqual(DisplayStyle.None, Sheet.Head.Title.resolvedStyle.display, "precondition: Half shows no title over the hero");
            Assert.AreSame(Sheet.Head.Bar, Sheet.Head.HoldElement, "Half, no title: the hold point is the buttons' row");
            Assert.AreEqual(Sheet.Head.Bar.worldBound.center.y - Sheet.Head.TopBand.worldBound.yMin, Sheet.Head.HoldAt, 1f, "...at its middle");
            yield return Full();
            AssertHead("Full, over the hero");
            Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, Sheet.Stack.HeaderView.HeroBottom() + 300f);
            yield return Frames(4);
            yield return new WaitForSecondsRealtime(0.6f);
            Assert.IsFalse(Sheet.Root.ClassListContains(PoiCardSheetView.HeadOnPictureClass), "precondition: past the hero");
            AssertHead("Full, past the hero");
        }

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
                    Sheet.Head.TopBand.style.opacity = 0f;
                    yield return new WaitForSecondsRealtime(0.6f);
                    yield return Print("3b_full_scrolled_nocut_phone_" + look);
                    Sheet.Head.TopBand.style.opacity = StyleKeyword.Null;
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_CardHead()
        {
            IEnumerator Shot(string name)
            {
                yield return new WaitForSecondsRealtime(0.5f);
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                try { File.WriteAllBytes(TestEvidence.PathFor(CardHeadPrints, name + ".png"), tex.EncodeToPNG()); }
                finally { Object.Destroy(tex); }
            }
            var stops = new List<string>();
            foreach (var f in Formats)
                using (new CardTestInput.FixedGameViewSize(f.W, f.H))
                {
                    yield return null;
                    foreach (var stop in new[] { SheetStopRule.Stop.Peek, SheetStopRule.Stop.Half, SheetStopRule.Stop.Full })
                    {
                        yield return Open(stop);
                        yield return Frames(8);
                        stops.Add(f.Name + " " + Sheet.Box.Kind + " " + stop + ": stops " + Sheet.Stops.Peek.ToString("0.0") + " / " + Sheet.Stops.Half.ToString("0.0")
                            + " / " + Sheet.Stops.Full.ToString("0.0") + ", rests at " + Sheet.Stop + ", card " + Sheet.Root.layout.height.ToString("0.0")
                            + " x " + Sheet.Root.layout.width.ToString("0.0"));
                    }
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            File.WriteAllLines(TestEvidence.PathFor(CardHeadPrints, "stops.txt"), stops);
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                foreach (var (style, mode) in Looks)
                {
                    string look = Look(style, mode);
                    yield return Open(SheetStopRule.Stop.Peek);
                    yield return Shot("peek_" + look);
                    yield return Open();
                    Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                    yield return Frames(8);
                    yield return Shot("half_" + look);
                    Sheet.Head.TopBand.style.visibility = Visibility.Hidden;
                    yield return Shot("half_noband_" + look);
                    Sheet.Head.TopBand.style.visibility = StyleKeyword.Null;
                    yield return Full();
                    Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                    yield return Frames(8);
                    yield return Shot("full_" + look);
                    Sheet.Head.TopBand.style.visibility = Visibility.Hidden;
                    yield return Shot("full_noband_" + look);
                    Sheet.Head.TopBand.style.visibility = StyleKeyword.Null;
                    Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, Sheet.Stack.HeaderView.HeroBottom() + 300f);
                    yield return Frames(8);
                    yield return Shot("full_scrolled_" + look);
                    Sheet.Path.OpenOther("lamp");
                    SelectionEventBus.Select("lamp");
                    yield return CardTestInput.UntilSettled(Sheet);
                    Sheet.SetStop(SheetStopRule.Stop.Half);
                    yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                    yield return Shot("back_" + look);
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
                CardSettings Now() => JsonUtility.FromJson<CardSettings>(JsonUtility.ToJson(CardHost.Of(Session).CardSettings));
                var shipped = ConfigCopy();
                shipped.card_settings = Now();
                var drawer = ConfigCopy();
                drawer.card_settings = Now();
                drawer.card_settings.navigation.menu = BuiltInNavElements.DrawerTree;
                drawer.card_settings.navigation.bar.enabled = false;
                CardHost.Of(Session).ApplyCardSettings(drawer);
                try
                {
                    foreach (var (style, mode) in Looks)
                    {
                        string look = Look(style, mode);
                        yield return Full();
                        Assert.AreEqual(DisplayStyle.Flex, Sheet.MenuButton.resolvedStyle.display, "precondition: the drawer waits behind the menu button");
                        Sheet.Overlay.OpenMenu();
                        yield return Frames(8);
                        yield return Shot("menu_" + look);
                        Sheet.Overlay.Close();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.EffectsDone();
                    }
                }
                finally { CardHost.Of(Session).ApplyCardSettings(shipped); }
            }
        }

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
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                    Router.Open(GuideActions.Panel);
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(8);
                    Debug.Log("[U-DC22] main panel" + tag + ": " + Main.Panel.worldBound + " bar " + Main.Bar.worldBound);
                    yield return Print("4_main_panel" + tag);
                    Router.Close(GuideActions.Panel);
                    yield return CardTestInput.EffectsDone();
                    yield return Open();
                    yield return Print("5_card" + tag);
                    Router.Open(GuideActions.Panel);
                    yield return CardTestInput.EffectsDone();
                    var thread = _tour.Threads.For(Painting);
                    thread.Asked("When was the palace built?");
                    thread.Said("King Manuel I moved the court here around 1500. Shall I show you the palace in the old drawing?");
                    yield return Frames(8);
                    yield return Print("6_chat" + tag);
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
                    UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(2f);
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
