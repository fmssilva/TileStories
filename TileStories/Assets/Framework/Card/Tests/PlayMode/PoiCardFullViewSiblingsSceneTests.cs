// The full view on the real scene: chips, swipe, ‹, phone back.
// Real touches and Escape; the card comes back as it was left (stop and scroll).
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Find;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Card")]
    public class PoiCardFullViewSiblingsSceneTests : SearchSceneFixture
    {
        protected override string ReloadsEachTest => "every test hands the card its own manual devices (audio, video, preview or AR output), which no reset gives back";

        private const string Lamp = "lamp";
        private const string Residential = "lamp_residential";

        private PoiCardSheetView Sheet => Card.Sheet;
        private BlockStackView Stack => Sheet.Stack;
        private NavController Nav => Sheet.Nav;
        private ScrollView Scroll => Stack.Scroll;
        private TakeoverView Takeover => Sheet.Takeover;
        private float OnePixel => Sheet.Layer.panel.visualTree.layout.height / Screen.height;

        private sealed class RecordingCardEvents : ICardEvents
        {
            public readonly List<CardEvent> Raised = new();
            public void Raise(CardEvent cardEvent) => Raised.Add(cardEvent);
        }

        private RecordingCardEvents _events;
        private ManualVideoOutput _videoOut;
        private MediaVideoService _video;
        private BackgroundSafeInput _backgroundInput;
        private Keyboard _keyboard;
        private List<string> _shippedLanguages;

        [UnitySetUp]
        public IEnumerator UseStandInDevicesAndRecordTheEvents()
        {
            _videoOut = new ManualVideoOutput();
            _video = new MediaVideoService(_videoOut, () => Card.Media);
            Card.UseVideoService(_video);
            Card.State = new CardLocalState(new MemoryCardStateStore(), FindHost.Of(Session).SearchConfig.wall_id);
            _events = new RecordingCardEvents();
            Card.Events = _events;
            yield break;
        }

        [UnityTearDown]
        public IEnumerator LetTheStandInsGo()
        {
            _video.CardClosed();
            _videoOut.Release();
            if (_keyboard != null) InputSystem.RemoveDevice(_keyboard);
            _keyboard = null;
            _backgroundInput?.Dispose();
            _backgroundInput = null;
            yield break;
        }

        private IEnumerator UseLanguage(string language)
        {
            var copy = ConfigCopy();
            _shippedLanguages ??= new List<string>(WallLanguageRule.Codes(ConfigCopy().langs));
            copy.langs = language == "en" ? WallLanguageRule.Of(_shippedLanguages) : WallLanguageRule.Of(language, "en");
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.Settle(0.3f);
        }

        private IEnumerator OpenFull(string poi)
        {
            if (SelectionEventBus.CurrentPoiId != poi)
            {
                SelectionEventBus.Clear();
                yield return CardTestInput.UntilSettled(Card.Sheet);
                SelectionEventBus.Select(poi);
                yield return CardTestInput.UntilSettled(Card.Sheet);
            }
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "precondition: the card rests at full");
            float rest = Sheet.Stops.HeightOf(Sheet.Stop);
            for (int frame = 0; frame < 600 && Mathf.Abs(Sheet.Root.layout.height - rest) > OnePixel; frame++) yield return null;
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.2f);
        }

        private IEnumerator InViewAndStill(VisualElement target)
        {
            Rect last = default;
            int still = 0;
            for (int frame = 0; frame < 240 && still < 3; frame++)
            {
                if (!Scroll.contentViewport.worldBound.Contains(target.worldBound.center)) Scroll.ScrollTo(target);
                yield return null;
                var now = target.worldBound;
                still = now == last && Scroll.contentViewport.worldBound.Contains(now.center) ? still + 1 : 0;
                last = now;
            }
            Assert.AreEqual(3, still, "precondition: " + target.name + " is in view and still");
        }

        private IEnumerator OpenFullViewOf(string key)
        {
            Sheet.OpenFullView(key);
            yield return CardTestInput.Settle(0.3f);
            Assert.IsTrue(Sheet.FullView.IsOpen, "precondition: " + key + " is open in the full view");
            Assert.AreEqual(key, Sheet.FullView.BlockKey);
        }

        private IEnumerator SwipeThePage(int direction, float atHeight = 0.5f)
        {
            var page = Sheet.FullView.Scroll.contentViewport.worldBound;
            float from = direction > 0 ? 0.75f : 0.25f;
            var start = new Vector2(page.xMin + page.width * from, page.yMin + page.height * atHeight);
            yield return CardTestInput.TouchDrag(Sheet.Layer.panel, start, new Vector2(-direction * page.width * 0.6f, 0f), frames: 12);
            yield return CardTestInput.Settle(0.3f);
        }

        private IEnumerator TapChip(int page)
        {
            var chip = Takeover.Chips[page];
            for (int frame = 0; frame < 60 && !Takeover.ChipRow.worldBound.Contains(chip.worldBound.center); frame++)
            {
                int step = page > Takeover.PageIndex ? 1 : -1;
                var visible = Takeover.Chips.Where(c => Takeover.ChipRow.worldBound.Contains(c.worldBound.center)).ToList();
                var towards = step > 0 ? visible.Last() : visible.First();
                yield return CardTestInput.Tap(towards.panel, towards.worldBound.center);
                yield return CardTestInput.Settle(0.2f);
            }
            Assert.IsTrue(Takeover.ChipRow.worldBound.Contains(chip.worldBound.center), "precondition: chip " + page + " is in the row's view");
            yield return CardTestInput.Tap(chip.panel, chip.worldBound.center);
            yield return CardTestInput.Settle(0.3f);
        }

        private IEnumerator PressEscape()
        {
            if (_keyboard == null)
            {
                _backgroundInput = new BackgroundSafeInput();
                _keyboard = BackgroundSafeInput.AddEnabled<Keyboard>();
            }
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.Escape));
            yield return null;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return CardTestInput.Settle(0.3f);
        }

        private List<string> Siblings(string key) => FullViewSiblingRule.Siblings(Nav.Model, BlockRegistry.Shared, key).ToList();

        [UnityTest]
        public IEnumerator AChipAndASwipe_TurnToASibling_Back_TheCardAsYouLeftIt_AndThePhonesBack_ThenTheCardsStops()
        {
            yield return UseLanguage("en");
            yield return OpenFull(Lamp);
            yield return InViewAndStill(Stack.SlotOfBlock("block_22"));
            float scroll = Scroll.scrollOffset.y;
            var stop = Sheet.Stop;
            Assert.Greater(scroll, 10f, "precondition: the card scrolled down to the block");
            yield return OpenFullViewOf("block_22");
            var siblings = Siblings("block_22");
            int at = Takeover.PageIndex, to = at + 1 < Takeover.PageCount ? at + 1 : at - 1;
            Assert.AreSame(Takeover.ChipRow, Takeover.Bar.FiltersRow, "the siblings' chips in the head's filter row");
            yield return TapChip(to);
            Assert.AreEqual(siblings[to], Sheet.FullView.BlockKey, "a chip turns to its sibling");
            Assert.IsTrue(Takeover.Chips[to].On && !Takeover.Chips[at].On, "and is the one on");
            yield return SwipeThePage(to > at ? -1 : +1);
            Assert.AreEqual(siblings[at], Sheet.FullView.BlockKey, "a real sideways swipe turns back to it");
            Assert.AreEqual(at, Takeover.PageIndex);
            Assert.IsTrue(Takeover.Back.worldBound.width > 0f, "precondition: ‹ is drawn");
            yield return CardTestInput.Tap(Takeover.Back.panel, Takeover.Back.worldBound.center);
            yield return CardTestInput.Settle(0.6f);
            Assert.IsFalse(Takeover.IsOpen, "‹ closes the full view");
            Assert.AreEqual(stop, Sheet.Stop, "the card at the stop it was left at");
            Assert.AreEqual(scroll, Scroll.scrollOffset.y, 2f, "and at its scroll");

            yield return OpenFullViewOf("block_22");
            yield return PressEscape();
            Assert.IsFalse(Takeover.IsOpen, "the phone's back closes the full view first");
            Assert.IsTrue(Sheet.IsOpen, "the card stays open");
            Assert.AreEqual(stop, Sheet.Stop, "at its stop");
            Assert.AreEqual(scroll, Scroll.scrollOffset.y, 2f, "and its scroll");
            yield return PressEscape();
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Assert.AreNotEqual(stop, Sheet.Stop, "the next back is the card's own (its stops through PathPage.BackLast)");
        }

        [UnityTest]
        public IEnumerator AFamilyOfOne_DrawsNoChips_AndARealSwipeThereTurnsNothing_AndAFullViewWithSiblingsRendersInBothLanguages()
        {
            foreach (string language in new[] { "en", "pt" })
            {
                yield return UseLanguage(language);
                yield return OpenFull(Lamp);
                yield return OpenFullViewOf("block_22");
                Assert.Greater(Takeover.PageCount, 1, "precondition: the timeline has siblings");
                var strip = Takeover.ChipRow.worldBound;
                int at = Takeover.PageIndex;
                foreach (int i in new[] { at - 1, at, at + 1 }.Where(i => i >= 0 && i < Takeover.PageCount))
                    Assert.IsTrue(strip.Contains(Takeover.Chips[i].worldBound.center), language + ": chip " + i + " in view around the current " + at
                        + " (" + Takeover.Chips[i].worldBound + " in " + strip + ")");
                var siblingKeys = Siblings("block_22");
                for (int i = 0; i < Takeover.PageCount; i++)
                {
                    var chip = Takeover.Chips[i];
                    Assert.IsTrue(Sheet.Stack.TryGetEntryOfBlock(siblingKeys[i], out var entry), "precondition: the sibling is on the card");
                    BlockRegistry.Shared.TryGet(entry.Instance.kind, out var kind);
                    Assert.AreEqual(kind.IconKey, Takeover.ChipIconKey(i), language + ": chip " + i + " wears its kind's icon");
                    Assert.AreEqual(Nav.RowOf(siblingKeys[i]).Words, chip.tooltip, language + ": chip " + i + " is named by its block's words");
                    Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(chip.worldBound.width + 2f * chip.SlopX, chip.worldBound.height + 2f * chip.Slop),
                        language + ": chip " + i + " is a whole touch target (" + chip.worldBound.size + ")");
                }
                var words = Takeover.ChipWords(at);
                Assert.AreEqual(DisplayStyle.Flex, words.resolvedStyle.display, language + ": the chip being read shows its words");
                Assert.AreEqual(Nav.RowOf(siblingKeys[at]).Words, words.text);
                float natural = words.MeasureTextSize(words.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x;
                Assert.LessOrEqual(natural, words.layout.width + 1f, language + ": the current chip's words are whole, cut by no ellipsis (" + natural
                    + " px of text in a " + words.layout.width + " px label)");
                Assert.IsTrue(strip.Contains(Takeover.Chips[at].worldBound.min) && strip.Contains(Takeover.Chips[at].worldBound.max),
                    language + ": the whole current chip is inside the strip at 390 px (" + Takeover.Chips[at].worldBound + " in " + strip + ")");
                yield return CardGalleryChecks.Render("FullView_Lamp_stories_" + language + "_390");
                Assert.IsTrue(Sheet.Sheet.Back(true));
                yield return CardTestInput.Settle(0.2f);
            }

            yield return UseLanguage("en");
            CardHost.Of(Session).ApplyCardSettings(ReferenceCard.WithArAlone(ConfigCopy()));
            yield return CardTestInput.Settle(0.3f);
            yield return OpenFull(Lamp);
            var alone = Nav.Model.Sections.Single(s => s.Key == BuiltInFamilies.Ar);
            Assert.AreEqual(1, alone.Count, "precondition: AR holds one block");
            yield return OpenFullViewOf(alone.Targets[0]);
            Assert.AreEqual(1, Takeover.PageCount, "one page");
            Assert.IsNull(Takeover.Bar.FiltersRow, "no chips for a family of one");
            yield return SwipeThePage(+1, atHeight: 0.9f);
            Assert.IsTrue(Takeover.IsOpen, "a swipe there turns nothing and closes nothing");
            Assert.AreEqual(alone.Targets[0], Sheet.FullView.BlockKey);
            yield return CardGalleryChecks.Render("FullView_Lamp_ar_alone_en_390");
        }
    }
}
