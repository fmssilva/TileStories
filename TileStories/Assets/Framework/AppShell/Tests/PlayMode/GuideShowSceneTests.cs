// The guide shows (U-DC9; DC-77, DC-85) on the real LivingRoom scene: panel -> the guide's Mini -> the block lit -> Up back to the chat.
// The prints test is the round's visual walk (TestEvidence/Guide/udc9_<what>_<format>_<look>.png).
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
    // - a show action (CardShowActions) runs over the open panel: the panel folds into the guide's Mini at the card's foot ("Showing
    //   you" + the words said + Up), the card scrolls to the block and marks it (a point: the camera corners' 44 pt frame on it; a
    //   block: the gold bar at its left, U-DC15, DC-221 -- no ring, no rim)
    // - the end of the words leaves the Mini; Up opens the conversation again with "Showed you: ..." in it
    // - Stay leaves the panel open; from the Mini the card rises (the reading jump raises it as the nav says); an unknown block shows nothing
    [Category("AppShell")]
    public class GuideShowSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting", Poor = "lamp_military";
        private const string Gallery = "block_5", ThenNow = "block_12", Text = "block_21";
        private const string Says = "Here, on the left: the King's Tower over the river.";
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private GuidePanelHost Panels => Main.GuidePanels;
        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            _tour?.Runner?.Stop();
            _tour?.Voice?.Stop();
            _tour?.Threads.Clear();
            if (Session?.Config?.guide != null) Session.Config.guide.ask = new AskSettings();
            if (Router != null)
            {
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                if (Router.View != RouterRule.Main) Router.Go(RouterRule.Main, RouterRule.Closed, true);
            }
            SelectionEventBus.Clear();
            Look("premium", "light");
            yield return Frames(3);
            yield return CardTestInput.EffectsDone();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Open(string place, SheetStopRule.Stop stop)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            if (!Sheet.IsOpen || Card.ShownPoiId != place) SelectionEventBus.Select(place);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(stop);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.UntilStill(Sheet);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.IsTrue(Sheet.IsOpen && Sheet.Stop == stop && Card.ShownPoiId == place, "precondition: " + place + "'s card at " + stop);
        }

        private IEnumerator OpenThePanel()
        {
            Router.Open(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.IsNotNull(Panels.Floating, "precondition: the panel floats over the card");
            Assert.IsFalse(Panels.Floating.Collapsed, "precondition: open, not folded");
        }

        private static bool Run(string key, string place, string block, string item = "", string point = "", string says = "")
        {
            var args = new Dictionary<string, string> { [CardShowActions.BlockArg] = block };
            if (item != "") args[CardShowActions.ItemArg] = item;
            if (point != "") args[CardShowActions.PointArg] = point;
            if (says != "") args[CardShowActions.SaysArg] = says;
            return AppActions.Current.Run(key, new ActionContext { Host = "main", From = "the guide", Place = place, Args = args });
        }

        // The show's light is on and the card stands still on it
        private IEnumerator UntilShown()
        {
            for (int i = 0; i < 240 && Card.ShowMark.On == null; i++) yield return null;
            Assert.IsNotNull(Card.ShowMark.On, "the block is lit");
            yield return CardTestInput.UntilStill(Sheet);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
        }

        private bool InView(string block)
        {
            var slot = Sheet.Stack.SlotOfBlock(block);
            var view = Sheet.Stack.Scroll.contentViewport.worldBound;
            return slot != null && slot.worldBound.yMin < view.yMax && slot.worldBound.yMax > view.yMin;
        }

        [UnityTest]
        public IEnumerator AShow_FoldsThePanelIntoTheMini_LightsThePoint_TheEndKeepsIt_UpBringsTheChatBack()
        {
            yield return Open(Painting, SheetStopRule.Stop.Half);
            yield return OpenThePanel();
            Assert.IsTrue(Run(CardShowActions.ShowMedia, Painting, Gallery, "0", "0.3,0.35", Says), "show_media runs");
            yield return UntilShown();

            var mini = Panels.Floating;
            Assert.IsTrue(Panels.ShowsMini && mini != null && mini.Collapsed, "DC-85: the panel folds into the guide's Mini");
            Assert.IsFalse(Router.IsOpen(GuideActions.Panel), "the overlay closed: the Mini is the panel's head alone");
            Assert.AreEqual((DisplayStyle.Flex, DisplayStyle.None, DisplayStyle.None, DisplayStyle.None),
                (mini.Up.resolvedStyle.display, mini.Close.resolvedStyle.display, mini.AskBar.resolvedStyle.display, mini.Thread.resolvedStyle.display),
                "the Mini: Up, no Down, no field, no conversation");
            Assert.AreEqual(AppWords.Get("ask_showing").ToUpperInvariant(), mini.Showing.text.ToUpperInvariant(), "the eyebrow 'Showing you' (an eyebrow is caps)");
            StringAssert.Contains("King's", mini.Line.text, "the words said");
            Assert.Less(mini.worldBound.height, 140f, "the Mini is the head's height: " + mini.worldBound.height);

            Assert.IsTrue(InView(Gallery), "the card scrolled to the block");
            var corners = Card.ShowMark.Frame;
            Assert.IsNotNull(corners, "a point: the camera corners");
            Assert.IsNull(Card.ShowMark.Bar, "no bar on a point");
            Assert.IsTrue(Sheet.Stack.SlotOfBlock(Gallery).Contains(corners), "the corners stand on the gallery's picture");
            var frame = Sheet.Stack.SlotOfBlock(Gallery).Q(className: "card-image").worldBound;
            var at = corners.Target.Value;
            var seen = new Rect(corners.worldBound.position + at.position, at.size);
            Assert.AreEqual((ShowFrameRule.PointSize, ShowFrameRule.PointSize), (at.width, at.height), "DC-173: a 44 pt frame on a point");
            Assert.AreEqual(frame.xMin + 0.3f * frame.width, seen.center.x, 2f, "at x 0.3 of the picture");
            Assert.AreEqual(frame.yMin + 0.35f * frame.height, seen.center.y, 2f, "at y 0.35 of the picture");
            Assert.LessOrEqual(seen.yMax, mini.worldBound.yMin, "the shown point is seen, above the guide's Mini");
            Assert.GreaterOrEqual(seen.yMin, Sheet.Stack.Scroll.contentViewport.worldBound.yMin, "...and in the card's view");

            var thread = _tour.Threads.For(Painting);
            CollectionAssert.AreEqual(new[] { GuideThread.Kind.Showed, GuideThread.Kind.Guide }, thread.Lines.Select(l => l.Kind), "the conversation keeps what was shown");

            _tour.Voice.Stop();
            yield return Frames(6);
            Assert.IsTrue(Panels.ShowsMini && Panels.Floating.Collapsed, "DC-85: the end of the words leaves the Mini");

            yield return CardTestInput.Tap(mini.Up.panel, mini.Up.worldBound.center);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.IsTrue(Router.IsOpen(GuideActions.Panel) && !Panels.ShowsMini, "Up opens the conversation");
            Assert.IsFalse(Panels.Floating.Collapsed);
            Assert.IsNull(Card.ShowMark.On, "the light goes with the Mini");
            var notes = Panels.Floating.Thread.Query<TsBubble>().ToList();
            Assert.IsTrue(notes.Any(b => b.Note && b.Words == AppWords.Get("ask_showed").Replace("{what}", thread.Lines[0].Words)),
                "'Showed you: ...' stays in the chat: " + string.Join(" | ", notes.Select(b => b.Words)));
            Assert.IsTrue(notes.Any(b => !b.Note && !b.Mine && b.Words == Says), "and the guide's words");
        }

        [UnityTest]
        public IEnumerator Stay_LeavesThePanelOpen_ABlockGetsTheGoldBar_NoRingNoRim()
        {
            yield return Open(Painting, SheetStopRule.Stop.Half);
            Session.Config.guide.ask.show_while_talking = AskOptions.ShowStay;
            yield return OpenThePanel();
            Assert.IsTrue(Run(CardShowActions.ShowBlock, Painting, Text));
            yield return UntilShown();
            Assert.IsTrue(Router.IsOpen(GuideActions.Panel) && !Panels.ShowsMini && !Panels.Floating.Collapsed, "7.1 Show while talking: Stay");
            var slot = Sheet.Stack.SlotOfBlock(Text);
            Assert.AreSame(slot, Card.ShowMark.On);
            Assert.IsTrue(InView(Text));
            var bar = Card.ShowMark.Bar;
            Assert.IsNotNull(bar, "DC-221: a block = the gold bar at its left");
            Assert.IsNull(Card.ShowMark.Halo, "no rim round the block (the U-DC9 light left)");
            Assert.IsNull(Card.ShowMark.Frame, "no corners on a block");
            Assert.AreEqual(DisplayStyle.Flex, bar.resolvedStyle.display);
            Assert.AreEqual(ShowFrameRule.BarWidth, bar.worldBound.width, 0.5f, "4 pt wide");
            Assert.AreEqual(slot.worldBound.xMin - ShowFrameRule.BarGap, bar.worldBound.xMax, 0.5f, "LY2-21: 10 pt from the block's box");
            Assert.GreaterOrEqual(bar.worldBound.xMin, 0f, "on the screen");
            var gold = Color.clear;
            Assert.IsTrue(ThemeController.TryResolverFor(bar, out var theme) && theme.TryColour("--ts-wall-mark", out gold), "precondition: the CTA gold");
            Assert.AreEqual(gold, bar.resolvedStyle.backgroundColor, "in the CTA gold");
            Assert.LessOrEqual(bar.worldBound.yMax, Sheet.Stack.Scroll.worldBound.yMax, "clipped to the card's scroller");
        }

        [UnityTest]
        public IEnumerator FromTheMini_TheCardRises_AndTheGuidesMiniStandsAtItsFoot()
        {
            yield return Open(Painting, SheetStopRule.Stop.Peek);
            Assert.IsTrue(Run(CardShowActions.ShowBlock, Painting, ThenNow, "", "0.5,0.5"));
            yield return UntilShown();
            Assert.That(Card.FlowPlace, Is.EqualTo(CardFlowRule.Place.Half).Or.EqualTo(CardFlowRule.Place.Full), "the card rises from the Mini to show it");
            Assert.IsTrue(Panels.ShowsMini && Panels.Floating != null && Panels.Floating.Collapsed, "the guide's Mini at the card's foot");
            Assert.IsTrue(InView(ThenNow));
        }

        [UnityTest]
        public IEnumerator AnUnknownBlock_ShowsNothing_AndNoBlockIsNotOffered()
        {
            yield return Open(Painting, SheetStopRule.Stop.Half);
            Assert.IsFalse(Run(CardShowActions.ShowBlock, Painting, "no_such_block"));
            Assert.IsFalse(AppActions.Current.Offered(CardShowActions.ShowBlock, new ActionContext { Host = "main" }), "no block: not offered (never a list's button)");
            yield return Frames(10);
            Assert.IsNull(Card.ShowMark.On);
            Assert.IsFalse(Panels.ShowsMini);
        }

        // U-DC10 cleanup: the bar slides out after a show, and its lit Guide item (raised above the bar) goes with it -- never an arc left
        // over the guide's Mini
        [UnityTest]
        public IEnumerator AfterAShow_TheBarsLitGuideItem_GoesWithTheBar_OnPhoneAndTablet([Values(390, 820)] int width)
        {
            using (new CardTestInput.FixedGameViewSize(width, width == 390 ? 844 : 1180))
            {
                yield return Frames(4);
                yield return Open(Painting, SheetStopRule.Stop.Full);
                yield return OpenThePanel();
                Assert.IsTrue(Run(CardShowActions.ShowMedia, Painting, Gallery, "0", "0.3,0.35", Says));
                yield return UntilShown();
                string tag = (width == 390 ? "phone" : "tablet");
                yield return Print("bar_after_show_" + tag);
                var bar = Sheet.Slots.Bar.Root;
                Assert.IsTrue(Panels.ShowsMini, "precondition: the guide's Mini shows");
                Assert.AreNotEqual(Visibility.Hidden, bar.resolvedStyle.visibility, "LY2-09: the bar stays under the Mini");
                Assert.LessOrEqual(Panels.Floating.worldBound.yMax, bar.worldBound.yMin + 1f, "the Mini stands on top of the bar, never over it");
                Assert.IsFalse(Sheet.Guide.IsShown && Sheet.Guide.Button.worldBound.Overlaps(Panels.Floating.worldBound), "nor the floating Guide button");
                // - Up brings the chat back, and the bar with its lit item
                yield return Tap(Panels.Floating.Up);
                yield return CardTestInput.EffectsDone();
                Assert.AreNotEqual(Visibility.Hidden, Sheet.Slots.Bar.Root.resolvedStyle.visibility, "the bar is back when the Mini goes");
                SelectionEventBus.Clear();
            }
        }

        // ---- the visual walk (prints only; behaviour is the tests above) ----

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
            yield return new WaitForSecondsRealtime(0.4f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Guide", "udc9_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest]
        public IEnumerator Prints_PanelMiniLitChat_APoorPlace_PhoneAndTablet(
            [Values("premium", "playful")] string style, [Values("light", "dark")] string mode)
        {
            string look = Look(style, mode);
            foreach (var f in new (int w, int h, string name)[] { (390, 844, "phone"), (820, 1180, "tablet") })
            {
                using (new CardTestInput.FixedGameViewSize(f.w, f.h))
                {
                    yield return Frames(4);
                    string tag = "_" + f.name + "_" + look;
                    yield return Open(Painting, SheetStopRule.Stop.Half);
                    _tour.Threads.Clear();
                    _tour.Threads.For(Painting).Asked("What is the tower on the left?");
                    yield return OpenThePanel();
                    yield return Print("panel" + tag);
                    Run(CardShowActions.ShowMedia, Painting, Gallery, "0", "0.3,0.35", Says);
                    yield return UntilShown();
                    yield return Print("mini_lit" + tag);
                    Run(CardShowActions.ShowMedia, Painting, ThenNow, "0", "0.75,0.55", "And this is the same corner today, after 1755.");
                    yield return UntilShown();
                    yield return Print("mini_lit2" + tag);
                    _tour.Voice.Stop();
                    yield return Tap(Panels.Floating.Up);
                    yield return CardTestInput.EffectsDone();
                    yield return Print("chat_back" + tag);
                    foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                    yield return CardTestInput.EffectsDone();

                    yield return Open(Poor, SheetStopRule.Stop.Half);
                    Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                    yield return Frames(4);
                    yield return Print("poor_half" + tag);
                    yield return OpenThePanel();
                    yield return Print("poor_floating" + tag);
                    foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                    SelectionEventBus.Clear();
                    yield return Frames(4);
                }
            }
        }

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return Frames();
        }
    }
}
