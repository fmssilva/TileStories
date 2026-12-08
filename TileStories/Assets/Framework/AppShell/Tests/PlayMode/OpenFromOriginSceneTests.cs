// U-FX3 (E5): open from the origin on the real screens, on the real LivingRoom scene.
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
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Each opening on its effects clock (UiEffects.Driver on a clock the test sets): the start frame sits on the origin, the end frame is
    // the page in its own place (the clip box gone); Reduce Motion moves nothing (a fade on the page's own rectangle) and Cuts is at once.
    // - the card's block preview -> its full page (BlockFullView, the page role)
    // - the guide strip's Up -> the guide's options sheet grows out of the strip at the foot (the panel-enter role), and back on close
    // - the card going down -> the Mini grows out of the screen's foot (the panel-enter role)
    // Prints: TestEvidence/Card/OpenFromOrigin_<opening>_<look>_<frame>.png (frames at 0, 20 % and the end of the 0.3 s open; the round stitches them into u_fx3/).
    [Category("AppShell")]
    public class OpenFromOriginSceneTests : SearchSceneFixture
    {
        private const string Lamp = "lamp";
        private const string TextBlock = "block_2";

        private UiEffectDriver _keep;
        private double _t;
        private GuideTourHost _tour;

        private static MainScreenHost Main => MainScreenHost.Current;

        [UnitySetUp]
        public IEnumerator OnTheTestsClock()
        {
            _keep = UiEffects.Driver;
            _t = 0;
            UiEffects.Driver = new UiEffectDriver(() => _t);
            yield break;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            UiEffects.Driver = _keep;
            ThemeController.SetMotion(MotionLevel.Follow, false);
            _tour?.Runner?.Stop();
            _tour = null;
            Card.Sheet.Takeover.Close();
            Main?.CloseOptions();
            OnTap.Close(false);
            SelectionEventBus.Clear();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return Frames(3);
        }

        private static IEnumerator Frames(int n = 2)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator At(double t)
        {
            _t = t;
            yield return Frames(2);
        }

        private static IEnumerator Until(System.Func<bool> ok, float seconds = 5f)
        {
            float until = Time.realtimeSinceStartup + seconds;
            while (!ok() && Time.realtimeSinceStartup < until) yield return null;
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Card", "OpenFromOrigin_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private static void Near(Rect want, Rect got, string why, float px = 1.5f)
        {
            Assert.AreEqual(want.x, got.x, px, why + ": left");
            Assert.AreEqual(want.y, got.y, px, why + ": top");
            Assert.AreEqual(want.width, got.width, px, why + ": width");
            Assert.AreEqual(want.height, got.height, px, why + ": height");
        }

        private static bool InClipBox(VisualElement page) => page.parent != null && page.parent.ClassListContains("ts-fx-clip");

        // The card at Full with the text block in view
        private IEnumerator CardWithTheBlockInView()
        {
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Card.Sheet);
            SelectionEventBus.Select(Lamp);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.3f);
            var slot = Card.Sheet.Stack.SlotOfBlock(TextBlock);
            Assert.IsNotNull(slot, "precondition: the lamp's text block on the card");
            Card.Sheet.Stack.Scroll.ScrollTo(slot);
            yield return Frames(6);
        }

        // The guide speaking, the card at Half with its strip (On tap > Guide -> Tablet + Mini; the Mini's Up -> Half)
        private IEnumerator GuideStripAtHalf()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            var place = TourPlanRule.FirstToured(Session.Config.pois);
            Assert.IsNotNull(place, "a toured place on the wall");
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            Assert.IsTrue(AppActions.Current.Run(GuideActions.Here, new ActionContext { Host = "ontap", Place = place.id }), "the guide here");
            yield return Until(() => Card.FlowPlace == CardFlowRule.Place.Tablet, 10f);
            Card.GoTo(CardFlowRule.Place.Half);
            yield return Until(() => Main.GuideStrip != null && Main.GuideStrip.panel != null && Card.Sheet.FootPieceShown, 5f);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.3f);
            Assert.IsNotNull(Main.GuideStrip?.panel, "precondition: the guide's strip at the card's foot");
        }

        [UnityTest]
        public IEnumerator CardPreview_OpensItsPage_OutOfTheBlock_AndReduceMotionMovesNothing()
        {
            foreach (var (style, mode) in new[] { ("premium", "light"), ("playful", "light") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                string look = style + "_" + mode;
                yield return CardWithTheBlockInView();
                var origin = Card.Sheet.Stack.SlotOfBlock(TextBlock).worldBound;
                _t = 0;
                Card.Sheet.OpenFullView(TextBlock);
                yield return Frames(3);
                var page = Card.Sheet.Takeover.Root;
                Assert.IsTrue(InClipBox(page), look + ": the page opens in its clip box");
                var box = page.parent;
                Assert.AreEqual(origin.x, box.worldBound.x, 1.5f, look + ": the start frame's left on the block's");
                Assert.AreEqual(origin.y, box.worldBound.y, 1.5f, look + ": the start frame's top on the block's");
                Assert.AreEqual(origin.width, box.worldBound.width, 1.5f, look + ": the start frame as wide as the block");
                yield return Print("card_" + look + "_0");
                yield return At(0.06);
                yield return Print("card_" + look + "_1");
                yield return At(10);
                Assert.IsFalse(InClipBox(page), look + ": at its end the page is back in its place");
                Near(page.parent.worldBound, page.worldBound, look + ": the end frame fills its layer");
                yield return Print("card_" + look + "_2");
                Card.Sheet.Takeover.Close();
                yield return Frames(3);
            }

            // - Reduce Motion: a fade on the page's own rectangle (no zoom); Cuts: at once
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            yield return CardWithTheBlockInView();
            _t = 20;
            Card.Sheet.OpenFullView(TextBlock);
            yield return Frames(3);
            var reduced = Card.Sheet.Takeover.Root;
            if (InClipBox(reduced)) Near(reduced.worldBound, reduced.parent.worldBound, "Reduce Motion: the page fades in its own place");
            Card.Sheet.Takeover.Close();
            ThemeController.SetMotion(MotionLevel.Reduced, true);
            yield return Frames(3);
            Card.Sheet.OpenFullView(TextBlock);
            yield return Frames(3);
            Assert.IsFalse(InClipBox(Card.Sheet.Takeover.Root), "Reduce Motion (cut): the page is there at once");
            Assert.AreEqual(1f, Card.Sheet.Takeover.Root.resolvedStyle.opacity, 0.01f, "Reduce Motion (cut): whole at once");
        }

        [UnityTest]
        public IEnumerator GuideOptions_GrowOutOfTheStrip_ShrinkBackIntoIt_AndReduceMotionIsAtOnce()
        {
            yield return GuideStripAtHalf();
            foreach (var (style, mode) in new[] { ("premium", "light"), ("playful", "light") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                yield return Until(() => Main.GuideStrip?.panel != null && Card.Sheet.FootPieceShown
                    && Main.GuideStrip.resolvedStyle.visibility == Visibility.Visible, 5f);
                yield return CardTestInput.UntilSettled(Card.Sheet, 0.3f);
                string look = style + "_" + mode;
                Assert.IsNotNull(Main.GuideStrip?.panel, look + ": precondition: the strip at the card's foot");
                _t = 0;
                Main.OpenOptions();
                yield return Frames(3);
                var options = Main.GuideOptions;
                var sheet = options.Surface;
                Assert.Less(sheet.resolvedStyle.scale.value.x, 0.95f, look + ": the start frame: the sheet small");
                float startFoot = sheet.worldBound.yMax;
                Assert.Less(sheet.resolvedStyle.opacity, 0.5f, look + ": and still faint");
                yield return Print("options_" + look + "_0");
                yield return At(0.06);
                yield return Print("options_" + look + "_1");
                yield return At(10);
                Assert.AreEqual(1f, sheet.resolvedStyle.scale.value.x, 0.001f, look + ": the end frame: whole");
                Assert.AreEqual(1f, sheet.resolvedStyle.opacity, 0.01f, look + ": and shown");
                Assert.AreEqual(sheet.worldBound.yMax, startFoot, 1.5f, look + ": grown about its foot (the bottom edge never moved)");
                Assert.IsTrue(sheet.worldBound.Contains(options.Down.worldBound.center), look + ": its buttons are where a finger sees them (inside the sheet)");
                var hit = options.Down.panel.Pick(options.Down.worldBound.center);
                Assert.IsTrue(hit == options.Down || hit?.GetFirstAncestorOfType<TsIconButton>() == options.Down, look + ": a finger on the chevron reaches it");
                yield return Print("options_" + look + "_2");

                // - closing: back down into the strip, then gone
                _t = 0;
                Main.CloseOptions();
                yield return Frames(2);
                Assert.IsNull(Main.GuideOptions, look + ": closed for the host at once");
                Assert.IsNotNull(options.panel, look + ": the sheet still shrinking into the strip");
                yield return At(10);
                Assert.IsNull(options.panel, look + ": and gone");
            }

            ThemeController.SetMotion(MotionLevel.Reduced, true);
            yield return Frames(3);
            Main.OpenOptions();
            yield return Frames(3);
            Assert.AreEqual(1f, Main.GuideOptions.Surface.resolvedStyle.scale.value.x, 0.001f, "Reduce Motion (cut): the sheet whole at once");
            Assert.AreEqual(1f, Main.GuideOptions.Surface.resolvedStyle.opacity, 0.01f, "Reduce Motion (cut): shown at once");
            Main.CloseOptions();
            yield return Frames(2);
            Assert.IsNull(Main.GuideOptions, "and gone at once");
        }

        [UnityTest]
        public IEnumerator Mini_GrowsOutOfTheFoot_AndReduceMotionMovesNothing()
        {
            yield return CardWithTheBlockInView();
            Card.GoTo(CardFlowRule.Place.Half);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.3f);
            _t = 0;
            Card.GoTo(CardFlowRule.Place.Mini);
            yield return Until(() => Card.Mini.Shown, 3f);
            yield return Frames(2);
            var mini = Card.Mini.Mini;
            Assert.Less(mini.resolvedStyle.scale.value.x, 0.95f, "the start frame: the Mini small at the foot");
            yield return At(10);
            Assert.AreEqual(1f, mini.resolvedStyle.scale.value.x, 0.001f, "the end frame: whole");
            Assert.AreEqual(1f, mini.resolvedStyle.opacity, 0.01f, "and shown");

            Card.GoTo(CardFlowRule.Place.Half);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.3f);
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            _t = 20;
            Card.GoTo(CardFlowRule.Place.Mini);
            yield return Until(() => Card.Mini.Shown, 3f);
            yield return Frames(2);
            Assert.AreEqual(1f, Card.Mini.Mini.resolvedStyle.scale.value.x, 0.001f, "Reduce Motion: the Mini never grows (a fade)");
        }
    }
}
