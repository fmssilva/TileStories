using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Wall;
using TileStories.Services;

namespace TileStories.Tests
{
    // The card's chrome (_3.2 step 5b, CardChromeRule + CardChromeView) on the REAL LivingRoomScene, The Lamp's real card, the wall's
    // DEFAULT navigation settings and real input: nothing of the bottom area shows at peek (read past the hero at Full first, then
    // lowered), and Reduce Motion leaves no slide on it.
    [Category("Card")]
    public class PoiCardChromeSceneTests : SearchSceneFixture
    {
        protected const string Lamp = "lamp";

        protected PoiCardSheetView Sheet => Card.Sheet;

        protected ScrollView Scroll => Sheet.Stack.Scroll;

        protected VisualElement Strip => Sheet.Slots.Top;

        protected VisualElement Footer => Sheet.Stack.Footer;

        // The part that slides and gives way: the bottom area the footer sits in (step 7a), with the bottom bar when there is one
        protected VisualElement Bottom => Sheet.BottomArea;

        protected CardChromeView Chrome => Sheet.Chrome;

        // One screen pixel in panel units: the run's pinned frame decides it, so it is measured, not assumed
        protected float OnePixel => Sheet.Layer.panel.visualTree.layout.height / Screen.height;

        // A part of the chrome takes its place in the card: in the flow, visible
        protected static bool InTheCard(VisualElement e) =>
            e.resolvedStyle.display == DisplayStyle.Flex && e.resolvedStyle.visibility == Visibility.Visible && e.resolvedStyle.position == Position.Relative;

        // What the chrome decided from, for a precondition's message
        protected string ChromeState() =>
            Sheet.Stop + ": offset " + Scroll.scrollOffset.y.ToString("F0") + ", hero bottom " + Sheet.Stack.HeaderView.HeroBottom().ToString("F0")
            + ", top " + Chrome.TopShown + ", bottom " + Chrome.BottomShown + ", footer " + Chrome.FooterShown + ", travel "
            + Chrome.Scroll.Travel.ToString("F0") + ", hidden by the scroll " + Chrome.Scroll.BottomHidden + "; " + Parts();

        // The footer slid below the card's clipped bottom edge, out of reach and out of sight
        protected bool FooterBelowTheCard => Footer.worldBound.yMin >= Sheet.Root.worldBound.yMax - OnePixel;

        protected IEnumerator Open(string poiId, SheetStopRule.Stop stop)
        {
            SelectionEventBus.Select(poiId);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Sheet.SetStop(stop);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Assert.AreEqual(stop, Sheet.Stop, "precondition: the card rests at " + stop);
            yield return Rested();
        }

        // The sheet's height animates over --ts-duration (real time): a slow frame rate (Unity in the background) can end a frame-count
        // settle mid-rise. Every measure waits for the sheet to rest at its stop's height, and says so with numbers when it does not
        protected IEnumerator Rested()
        {
            float rest = Sheet.Stops.HeightOf(Sheet.Stop);
            for (int frame = 0; frame < 600 && Mathf.Abs(Sheet.Root.layout.height - rest) > OnePixel; frame++) yield return null;
            Assert.AreEqual(rest, Sheet.Root.layout.height, OnePixel, "precondition: the sheet rests at its " + Sheet.Stop + " height");
            yield return null;
        }

        // Where every part of the sheet sits, for a failure message
        protected string Parts() =>
            "root " + Sheet.Root.layout + ", handle " + Sheet.Handle.layout + ", header " + Sheet.Stack.HeaderSlot.layout + ", strip "
            + Strip.layout + " (" + Strip.resolvedStyle.position + "), stack " + Scroll.layout + ", viewport " + Scroll.contentViewport.layout
            + ", footer " + Footer.layout + " (" + Footer.resolvedStyle.position + ")";

        // Push an edit the way the Editor's live applier does: a private copy of the running config, through the wall's own seam
        protected IEnumerator Push(System.Action<WallConfigData> edit)
        {
            var copy = ConfigCopy();
            edit(copy);
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.Settle(0.3f);
        }

        // A real finger drags the stack by `dy` panel units (negative = up the screen = further down the card), then lets it settle
        protected IEnumerator DragStack(float dy)
        {
            // - the part a finger reaches: under the floating header and strip (_3.3 S4a), above the bottom area
            var viewport = CardTestInput.ReachableStack(Sheet);
            // - 20 px in from the edge the finger moves away from, or the middle of a viewport shorter than that (Half with its footer)
            float inset = Mathf.Min(20f, viewport.height * 0.5f);
            float startY = dy < 0f ? viewport.yMax - inset : viewport.yMin + inset;
            yield return CardTestInput.TouchDrag(Scroll.panel, new Vector2(viewport.center.x, startY), new Vector2(0f, dy));
            yield return CardTestInput.Settle(0.6f);
        }

        // The shared reading past the hero (CardTestInput.ReadPastTheHero), then the sheet at rest
        protected IEnumerator ReadPastTheHero()
        {
            yield return CardTestInput.ReadPastTheHero(Sheet, DragStack);
            yield return Rested();
        }

        // ---------------- peek ----------------

        // (the bottom area holds the footer and the floating Navigation Bar since _3.3 S4 third round; the old strip is the bar's now)
        [Category("Core")]
        [UnityTest]
        public IEnumerator NothingShowsAtPeek()
        {
            yield return Open(Lamp, SheetStopRule.Stop.Full);
            yield return ReadPastTheHero();
            Assert.IsTrue(Chrome.BottomShown, "precondition: the bottom area shows at Full once the hero is read: " + ChromeState());
            Sheet.SetStop(SheetStopRule.Stop.Peek);
            yield return CardTestInput.Settle();
            yield return Rested();
            Assert.IsFalse(Chrome.BottomShown, "no bar and no footer at peek");
            Assert.IsFalse(InTheCard(Bottom));
            Assert.IsTrue(FooterBelowTheCard, "the footer is below the card's edge");
        }

        // Reduce motion: the bottom area (the bar, a sticky footer) jumps instead of sliding (no transition left on it)
        [UnityTest]
        public IEnumerator ReduceMotion_MakesTheBottomAreaJump()
        {
            yield return Push(c => c.card_settings.container.reduce_motion = true);
            yield return Open(Lamp, SheetStopRule.Stop.Full);
            Assert.IsTrue(Sheet.Root.ClassListContains(CardChromeView.InstantClass), "the card says instant");
            foreach (var duration in Bottom.resolvedStyle.transitionDuration)
                Assert.AreEqual(0f, duration.value, "no slide on the bottom area");
        }
    }
}
