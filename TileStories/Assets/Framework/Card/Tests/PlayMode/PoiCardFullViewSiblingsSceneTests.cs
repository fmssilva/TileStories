// Full view breadcrumb and sibling swipe on the real LivingRoomScene.
// Real touches and Escape; asked of each owner (video, preview).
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
        private CardVideoService _video;
        private BackgroundSafeInput _backgroundInput;
        private Keyboard _keyboard;
        private List<string> _shippedLanguages;

        [UnitySetUp]
        public IEnumerator UseStandInDevicesAndRecordTheEvents()
        {
            _videoOut = new ManualVideoOutput();
            _video = new CardVideoService(_videoOut, () => Card.Media);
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
            for (int frame = 0; frame < 60 && !Takeover.ChipStrip.worldBound.Contains(chip.worldBound.center); frame++)
            {
                int step = page > Takeover.PageIndex ? 1 : -1;
                var visible = Takeover.Chips.Children().Where(c => Takeover.ChipStrip.worldBound.Contains(c.worldBound.center)).ToList();
                var towards = step > 0 ? visible.Last() : visible.First();
                yield return CardTestInput.Tap(towards.panel, towards.worldBound.center);
                yield return CardTestInput.Settle(0.2f);
            }
            Assert.IsTrue(Takeover.ChipStrip.worldBound.Contains(chip.worldBound.center), "precondition: chip " + page + " is in the strip's view");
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

        [Ignore("redesign: a contact sheet of the card's icons, no behaviour asserted; the card onto the global tokens G1-G43, M2b")]
        [UnityTest]
        public IEnumerator TheCardsIcons_RenderAsOneSheet_OnAnUnreadChipAndOnTheChipBeingRead()
        {
            var sheet = new VisualElement { name = "icon-contact-sheet" };
            sheet.AddToClassList("ts-card");
            sheet.AddToClassList("ts-theme-default");
            sheet.AddToClassList("card-takeover");
            sheet.style.position = Position.Absolute;
            sheet.style.left = sheet.style.top = sheet.style.right = sheet.style.bottom = 0f;
            sheet.style.flexDirection = FlexDirection.Row;
            sheet.style.flexWrap = Wrap.Wrap;
            sheet.style.alignContent = Align.FlexStart;
            sheet.style.paddingTop = 40f;
            Sheet.Layer.Add(sheet);
            try
            {
                foreach (bool current in new[] { false, true })
                    foreach (string key in CardIconKeys.All)
                    {
                        var cell = new VisualElement();
                        cell.style.width = 54f;
                        cell.style.alignItems = Align.Center;
                        cell.style.marginBottom = 8f;
                        var chip = new VisualElement();
                        chip.AddToClassList("card-takeover__chip");
                        chip.AddToClassList(TakeoverView.IconChipClass);
                        if (current) chip.AddToClassList(TakeoverView.CurrentChipClass);
                        chip.style.width = chip.style.height = 46f;
                        var icon = CardIconKeys.Slot();
                        CardIconKeys.Set(icon, key);
                        icon.style.scale = new Scale(new Vector3(1.6f, 1.6f, 1f));
                        chip.Add(icon);
                        var label = new Label(key) { pickingMode = PickingMode.Ignore };
                        label.style.fontSize = 9f;
                        label.style.color = Color.white;
                        cell.Add(chip);
                        cell.Add(label);
                        sheet.Add(cell);
                    }
                yield return CardTestInput.Settle(0.3f);
                yield return CardGalleryChecks.Render("Card_icons_sheet_390");
            }
            finally
            {
                sheet.RemoveFromHierarchy();
            }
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
                var strip = Takeover.ChipStrip.worldBound;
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
                    Assert.AreEqual(kind.IconKey, CardIconKeys.KeyOf(Takeover.ChipIcon(i)), language + ": chip " + i + " wears its kind's icon");
                    Assert.AreEqual(Nav.RowOf(siblingKeys[i]).Words, chip.tooltip, language + ": chip " + i + " is named by its block's words");
                    Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(chip.worldBound.width, chip.worldBound.height + 2f * ((TsChip)chip).Slop),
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
            CardHost.Of(Session).ApplyCardSettings(ReferenceCard.WithListenApart(ConfigCopy()));
            yield return CardTestInput.Settle(0.3f);
            yield return OpenFull(Lamp);
            var listen = Nav.Model.Sections.Single(s => s.Key == BuiltInFamilies.Guides);
            Assert.AreEqual(1, listen.Count, "precondition: Listen holds one block");
            yield return OpenFullViewOf(listen.Targets[0]);
            Assert.AreEqual(1, Takeover.PageCount, "one page");
            Assert.AreEqual(DisplayStyle.None, Takeover.ChipStrip.resolvedStyle.display, "no chips for a family of one");
            yield return SwipeThePage(+1, atHeight: 0.9f);
            Assert.IsTrue(Takeover.IsOpen, "a swipe there turns nothing and closes nothing");
            Assert.AreEqual(listen.Targets[0], Sheet.FullView.BlockKey);
            yield return CardGalleryChecks.Render("FullView_Lamp_listen_en_390");
        }
    }
}
