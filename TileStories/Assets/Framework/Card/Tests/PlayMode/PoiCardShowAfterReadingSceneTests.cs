// Show After Reading across the layouts, with real scrolls and taps.
// One rule for the three layouts; pages wait until every section was read to its end.
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Card")]
    public class PoiCardShowAfterReadingSceneTests : SearchSceneFixture
    {
        private const string Lamp = "lamp";
        private const string Question = "block_44";

        private PoiCardSheetView Sheet => Card.Sheet;
        private BlockStackView Stack => Sheet.Stack;
        private NavController Nav => Sheet.Nav;
        private ScrollView Scroll => Stack.Scroll;
        private float OnePixel => Sheet.Layer.panel.visualTree.layout.height / Screen.height;
        private float Range => NavScrollRule.Range(Scroll.contentContainer.layout.height, Scroll.contentViewport.layout.height);
        private bool QuestionShows => Stack.IsRevealed(Question);

        [UnitySetUp]
        public IEnumerator NothingWasReadBefore()
        {
            Card.State = new CardLocalState(new MemoryCardStateStore(), FindHost.Of(Session).SearchConfig.wall_id);
            yield break;
        }

        private IEnumerator UseLayout(string layout)
        {
            var copy = ConfigCopy();
            copy.card_settings.navigation.layout = layout;
            copy.card_settings.navigation.bar.enabled = true;
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.Settle(0.3f);
        }

        private IEnumerator OpenFull()
        {
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Card.Sheet);
            SelectionEventBus.Select(Lamp);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            float rest = 0f;
            for (int frame = 0; frame < 600; frame++)
            {
                rest = Sheet.Stops.HeightOf(Sheet.Stop);
                if (Sheet.Stop == SheetStopRule.Stop.Full && Mathf.Abs(Sheet.Root.layout.height - rest) <= OnePixel) break;
                yield return null;
            }
            Assert.AreEqual(rest, Sheet.Root.layout.height, OnePixel, "precondition: the sheet rests at its full height");
            Assert.IsFalse(QuestionShows, "precondition: the question waits (nothing read on this device)");
            Assert.IsTrue(Stack.TryGetEntryOfBlock(Question, out _), "precondition: The Lamp holds the waiting question");
        }

        private IEnumerator Rested()
        {
            for (int frame = 0; frame < 600 && (Nav.IsJumping || Sheet.Pager.Turning); frame++) yield return null;
            yield return CardTestInput.Settle(0.3f);
        }

        private IEnumerator ReadToTheEnd(string what)
        {
            for (int notch = 0; notch < 400 && Scroll.scrollOffset.y < Range - ContentSeenRule.EndTolerance; notch++)
                yield return CardTestInput.Wheel(Scroll, 12f);
            yield return CardTestInput.Settle(0.3f);
            Assert.GreaterOrEqual(Scroll.scrollOffset.y, Range - ContentSeenRule.EndTolerance - OnePixel, "precondition: " + what + " read to its end");
        }

        private IEnumerator TurnTo(int index)
        {
            var bar = Sheet.Slots.Bar;
            var section = Nav.Model.Sections[index];
            int entry = bar.Entries.ToList().FindIndex(e => section.Targets.Contains(e.FirstTarget));
            for (int guard = 0; guard < 4 && Sheet.Layout.ShownSection != index; guard++)
            {
                if (entry >= 0)
                {
                    var button = bar.Drawing.Items[entry + bar.Actions.Count].Button;
                    yield return CardTestInput.Tap(button.panel, button.worldBound.center);
                }
                else Nav.JumpToBlock(section.Targets[0], NavBarView.ElementKey, _ => 0f);
                yield return Rested();
            }
            Assert.AreEqual(index, Sheet.Layout.ShownSection, "precondition: the bar turned to page " + index);
        }

        private IEnumerator ReadSectionBySection(Func<int, IEnumerator> show)
        {
            var sections = Nav.Model.Sections;
            Assert.Greater(sections.Count, 1, "precondition: The Lamp has more than one section");
            int shortest = Enumerable.Range(0, sections.Count).OrderBy(i => sections[i].Count).First();
            yield return show(shortest);
            yield return ReadToTheEnd("the shortest section (" + sections[shortest].Key + "; DC-15: Listen joined Media)");
            Assert.IsFalse(QuestionShows, "the end of ONE short section is not the end of the card: the question still waits");
            Assert.IsFalse(Stack.ContentSeen, "the card is not read");

            var order = Enumerable.Range(0, sections.Count).Where(i => i != shortest).ToList();
            for (int n = 0; n < order.Count; n++)
            {
                yield return show(order[n]);
                Assert.IsFalse(QuestionShows, "section " + sections[order[n]].Key + " shown, " + (order.Count - n) + " of the card still unread: the question waits");
                yield return ReadToTheEnd("section " + sections[order[n]].Key);
            }
            yield return null;
            Assert.IsTrue(QuestionShows, "every section read to its end: the card is read and the question shows");
            Assert.IsTrue(Stack.ContentSeen);
            Assert.IsTrue(Nav.Model.Sections.SelectMany(s => s.Targets).Contains(Question), "and it is a target of the rebuilt map");
        }

        [Category("CardSmoke")]
        [UnityTest]
        public IEnumerator Scroll_HalfWayTheQuestionWaits_AndTheEndOfTheOneStackShowsIt()
        {
            yield return UseLayout(CardOptions.LayoutScroll);
            yield return OpenFull();
            Assert.Greater(Range, 1000f, "precondition: The Lamp's one stack is long");
            for (int notch = 0; notch < 30; notch++) yield return CardTestInput.Wheel(Scroll, 12f);
            yield return CardTestInput.Settle(0.3f);
            Assert.Less(Scroll.scrollOffset.y, Range - 100f, "precondition: half way down, not at the end");
            Assert.IsFalse(QuestionShows, "half way: the question waits");
            yield return ReadToTheEnd("the whole stack");
            yield return null;
            Assert.IsTrue(QuestionShows, "the end of the one stack is the end of the card: the question shows");
        }

        [UnityTest]
        public IEnumerator Pages_OneShortPageReadIsNotTheCard_EveryPageReadToItsEndIs()
        {
            yield return UseLayout(CardOptions.LayoutPages);
            yield return OpenFull();
            Assert.AreEqual(CardOptions.LayoutPages, Sheet.Layout.Effective, "precondition: The Lamp is drawn in pages");
            yield return ReadSectionBySection(TurnTo);
        }
    }
}
