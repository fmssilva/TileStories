// The card's chrome on the real LivingRoomScene with real input.
// Nothing of the bottom area shows at peek; Reduce Motion leaves no slide on it.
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
    [Category("Card")]
    public class PoiCardChromeSceneTests : SearchSceneFixture
    {
        protected const string Lamp = "lamp";

        protected PoiCardSheetView Sheet => Card.Sheet;

        protected ScrollView Scroll => Sheet.Stack.Scroll;

        protected VisualElement Strip => Sheet.Slots.Top;

        protected VisualElement Footer => Sheet.Stack.Footer;

        protected VisualElement Bottom => Sheet.BottomArea;

        protected CardChromeView Chrome => Sheet.Chrome;

        protected float OnePixel => Sheet.Layer.panel.visualTree.layout.height / Screen.height;

        protected static bool InTheCard(VisualElement e) =>
            e.resolvedStyle.display == DisplayStyle.Flex && e.resolvedStyle.visibility == Visibility.Visible && e.resolvedStyle.position == Position.Relative;

        protected string ChromeState() =>
            Sheet.Stop + ": offset " + Scroll.scrollOffset.y.ToString("F0") + ", hero bottom " + Sheet.Stack.HeaderView.HeroBottom().ToString("F0")
            + ", top " + Chrome.TopShown + ", bottom " + Chrome.BottomShown + ", footer " + Chrome.FooterShown + ", travel "
            + Chrome.Scroll.Travel.ToString("F0") + ", hidden by the scroll " + Chrome.Scroll.BottomHidden + "; " + Parts();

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

        protected IEnumerator Rested()
        {
            float rest = Sheet.Stops.HeightOf(Sheet.Stop);
            for (int frame = 0; frame < 600 && Mathf.Abs(Sheet.Root.layout.height - rest) > OnePixel; frame++) yield return null;
            Assert.AreEqual(rest, Sheet.Root.layout.height, OnePixel, "precondition: the sheet rests at its " + Sheet.Stop + " height");
            yield return null;
        }

        protected string Parts() =>
            "root " + Sheet.Root.layout + ", handle " + Sheet.Handle.layout + ", header " + Sheet.Stack.HeaderSlot.layout + ", strip "
            + Strip.layout + " (" + Strip.resolvedStyle.position + "), stack " + Scroll.layout + ", viewport " + Scroll.contentViewport.layout
            + ", footer " + Footer.layout + " (" + Footer.resolvedStyle.position + ")";

        [UnityTearDown]
        public IEnumerator RestoreVisitorMotion()
        {
            VisitorMotion.Restore();
            yield return null;
        }

        protected IEnumerator DragStack(float dy)
        {
            var viewport = CardTestInput.ReachableStack(Sheet);
            float inset = Mathf.Min(20f, viewport.height * 0.5f);
            float startY = dy < 0f ? viewport.yMax - inset : viewport.yMin + inset;
            yield return CardTestInput.TouchDrag(Scroll.panel, new Vector2(viewport.center.x, startY), new Vector2(0f, dy));
            yield return CardTestInput.Settle(0.6f);
        }

        protected IEnumerator ReadPastTheHero()
        {
            yield return CardTestInput.ReadPastTheHero(Sheet, DragStack);
            yield return Rested();
        }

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

        [UnityTest]
        public IEnumerator ReduceMotion_MakesTheBottomAreaJump()
        {
            VisitorMotion.Reduced();
            yield return CardTestInput.Settle(0.3f);
            yield return Open(Lamp, SheetStopRule.Stop.Full);
            Assert.IsTrue(Sheet.Root.ClassListContains(CardChromeView.InstantClass), "the card says instant");
            foreach (var duration in Bottom.resolvedStyle.transitionDuration)
                Assert.AreEqual(0f, duration.value, "no slide on the bottom area");
        }
    }
}
