// Expandable blocks and the full view on the real LivingRoomScene.
// Real taps and real card owners; only the sound and picture devices are stand-ins.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Find;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Card")]
    public class PoiCardExpandableSceneTests : SearchSceneFixture
    {
        protected override string ReloadsEachTest => "every test hands the card its own manual devices (audio, video, preview or AR output), which no reset gives back";

        private const string Lamp = "lamp";
        private const string LampMilitary = "lamp_military";

        private PoiCardSheetView Sheet => Card.Sheet;
        private BlockStackView Stack => Sheet.Stack;
        private CardSettings Live => CardHost.Of(Session).CardSettings;
        private ManualAudioOutput _audioOut;
        private CardAudioService _audio;
        private ManualVideoOutput _videoOut;
        private CardVideoService _video;
        private float _now;

        [UnitySetUp]
        public IEnumerator UseStandInSoundAndPictureDevices()
        {
            _now = 0f;
            _audioOut = new ManualAudioOutput();
            _audio = new CardAudioService(_audioOut, () => Card.Media, () => _now, () => CardOptions.QueuesAudio(Live.container.audio_when_another_starts));
            Card.UseAudioService(_audio);
            _videoOut = new ManualVideoOutput();
            _video = new CardVideoService(_videoOut, () => Card.Media);
            Card.UseVideoService(_video);
            Card.State = new CardLocalState(new MemoryCardStateStore(), FindHost.Of(Session).SearchConfig.wall_id);
            yield break;
        }

        [UnityTearDown]
        public IEnumerator LetTheStandInsGo()
        {
            Card.ArPlacement?.Remove();
            _video.CardClosed();
            _videoOut.Release();
            VisitorMotion.Restore();
            yield break;
        }


        private IEnumerator Expandable(params string[] keys)
        {
            var copy = ConfigCopy();
            foreach (var block in copy.pois.Single(p => p.id == Lamp).card.blocks)
                if (keys.Length == 0 || keys.Contains(block.key)) block.display = CardOptions.DisplayExpandable;
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.Settle(0.3f);
        }

        private IEnumerator Push(Action<WallConfigData> edit)
        {
            var copy = ConfigCopy();
            edit(copy);
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.Settle(0.3f);
        }

        private IEnumerator OpenFull(string poi)
        {
            if (SelectionEventBus.CurrentPoiId != poi)
            {
                SelectionEventBus.Select(poi);
                yield return CardTestInput.UntilSettled(Card.Sheet);
            }
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "precondition: the card rests at full");
        }

        private IEnumerator InViewAndStill(VisualElement target)
        {
            var scroll = Stack.Scroll;
            Rect last = default;
            int still = 0;
            for (int frame = 0; frame < 240 && still < 3; frame++)
            {
                var reach = CardTestInput.ReachableStack(Sheet);
                if (!reach.Contains(target.worldBound.center))
                    scroll.scrollOffset = new Vector2(0f, scroll.scrollOffset.y + target.worldBound.center.y - reach.center.y);
                yield return null;
                var now = target.worldBound;
                still = now == last && CardTestInput.ReachableStack(Sheet).Contains(now.center) ? still + 1 : 0;
                last = now;
            }
            Assert.IsTrue(CardTestInput.ReachableStack(Sheet).Contains(target.worldBound.center),
                "precondition: " + target.name + " is inside the reachable part of the card: " + target.worldBound + " in " + CardTestInput.ReachableStack(Sheet));
            Assert.AreEqual(3, still, "precondition: " + target.name + " holds still before the tap");
        }

        private IEnumerator TapInStack(VisualElement target)
        {
            yield return InViewAndStill(target);
            yield return CardTestInput.Tap(target.panel, target.worldBound.center);
            yield return null;
        }

        private IEnumerator TapRow(string key)
        {
            var row = Stack.CompactRowOf(key);
            Assert.IsNotNull(row, "precondition: " + key + " is drawn as a compact row");
            yield return TapInStack(row.Toggle);
        }

        private IEnumerator TapFullView(string key)
        {
            var row = Stack.CompactRowOf(key);
            Assert.IsTrue(row.IsExpanded, "precondition: " + key + "'s row is open (its button shows only then)");
            yield return TapInStack(row.FullView);
            yield return CardTestInput.EffectsDone();
            Assert.IsTrue(Sheet.FullView.IsOpen, "a real tap on the button opened the full view");
            Assert.AreEqual(key, Sheet.FullView.BlockKey);
        }

        private IEnumerator OpenFullViewThroughTheHost(string key)
        {
            Assert.AreEqual(DisplayStyle.None, Stack.CompactRowOf(key).FullView.resolvedStyle.display, "precondition: the row offers no button of its own");
            Sheet.OpenFullView(key);
            yield return CardTestInput.EffectsDone();
            Assert.IsTrue(Sheet.FullView.IsOpen, "the host opened the full view");
            Assert.AreEqual(key, Sheet.FullView.BlockKey);
        }

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsTrue(e.panel != null && e.worldBound.width > 0f, "precondition: " + e.name + " is laid out on the panel");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return null;
        }

        private IEnumerator TapBack()
        {
            yield return Tap(Sheet.Takeover.Back);
            yield return CardTestInput.EffectsDone();
            Assert.IsFalse(Sheet.FullView.IsOpen, "a real tap on Back closed the full view");
        }

        private void Advance(float seconds)
        {
            _now += seconds;
            _audioOut.Advance(seconds);
            _audio.Tick();
            _videoOut.Advance(seconds);
            _video.Tick();
        }

        private static IEnumerator WaitFor(Func<bool> condition, string what, int frames = 900)
        {
            for (int i = 0; i < frames && !condition(); i++) yield return null;
            Assert.IsTrue(condition(), "timed out waiting for " + what);
        }


        [Category("Core")]
        [Category("CardSmoke")]
        [UnityTest]
        public IEnumerator TheLamp_AllExpandable_HoldsNoMediaUntilARealTapOpensARow_AndARealTapClosesIt_GivingTheOwnerItsSlotBack()
        {
            yield return Expandable();
            yield return OpenFull(Lamp);
            var keys = LampKeys();
            var rows = keys.Where(k => Stack.CompactRowOf(k) != null).ToList();
            Assert.AreEqual(45, rows.Count, "every scrolling block of The Lamp is a row (47 less the header and the footer CTA)");
            Assert.IsFalse(NavBarRule.StickyActionShown(Live.navigation), "precondition: the default bar leaves the sticky call to action out");
            Assert.AreEqual(1, Stack.BoundViews.Count, "only the header binds a stack view (bound: " + string.Join(", ", Stack.BoundViews.Select(v => v.GetType().Name)) + ")");
            CollectionAssert.IsEmpty(Stack.HeroActionViews, "and the hero none (DC-02: no Listen)");
            foreach (string key in rows)
            {
                Assert.IsNull(Stack.ViewOfBlock(key), key + ": no view");
                Assert.AreEqual(0, Stack.HeldMediaOf(key), key + ": no file");
            }
            Assert.IsNotNull(Stack.CompactRowOf(BlockStackBuilder.MediaMainKey), "the auto Best of is a row like the others (MD-676)");
            Assert.IsNull(Stack.ViewOfBlock(BlockStackBuilder.MediaMainKey), "the Best of row: no view");
            Assert.AreEqual(0, Stack.HeldMediaOf(BlockStackBuilder.MediaMainKey), "the Best of row: no file");
            Assert.AreEqual(CardVideoState.Idle, _video.State, "no video");
            Assert.IsNull(_videoOut.Clip, "and no clip handed to the device");
            int files = Card.Media.LoadedCount;
            Assert.AreEqual(Stack.HeldMedia, files, "every file the card's media source holds belongs to the three whole blocks");

            yield return TapRow(BlockStackBuilder.MediaMainKey);
            Assert.IsTrue(Stack.IsExpanded(BlockStackBuilder.MediaMainKey), "the tap opened the Best of row");
            Assert.IsInstanceOf<MediaPreviewView>(Stack.ViewOfBlock(BlockStackBuilder.MediaMainKey), "the preview's own view, bound under the row");

            yield return TapRow(BlockStackBuilder.MediaMainKey);
            Assert.IsFalse(Stack.IsExpanded(BlockStackBuilder.MediaMainKey), "the second tap closed it");
            Assert.AreEqual(0, Stack.HeldMediaOf(BlockStackBuilder.MediaMainKey));
            Assert.AreEqual(files, Card.Media.LoadedCount, "the card holds exactly what it held before the row opened");
        }


        [UnityTest]
        public IEnumerator Audio_PlayedInTheFullView_IsWhatTheCardsPlayerShowsAfter_AndTheCardsPlayerStillControlsIt()
        {
            yield return Expandable("block_55");
            yield return OpenFull(Lamp);
            yield return TapRow("block_55");
            var cards = (AudioGuideBlockView)Stack.ViewOfBlock("block_55");
            yield return TapFullView("block_55");
            var full = (AudioGuideBlockView)Sheet.FullView.View;
            Assert.AreNotSame(cards, full, "a second view of the player");
            Assert.IsTrue(full.Track.SameAudio(cards.Track), "of the same audio");
            Assert.AreEqual(CardAudioState.Idle, _audio.State);

            yield return Tap(full.PlayButton);
            Assert.AreEqual(CardAudioState.Playing, _audio.State, "a real tap in the full view plays it");
            Assert.IsTrue(_audio.IsCurrent(cards.Track));
            Advance(3f);
            yield return TapBack();
            Assert.AreEqual(CardAudioState.Playing, _audio.State, "closing the full view does not stop the audio: the card's player shows it");
            Assert.GreaterOrEqual(_audio.Position, 3f, "where it was");
            Assert.AreSame(cards, Stack.ViewOfBlock("block_55"), "the card's player was bound all along");

            yield return TapInStack(cards.PlayButton);
            Assert.AreEqual(CardAudioState.Paused, _audio.State, "the card's own player answers: a real tap pauses it");
            yield return TapInStack(cards.PlayButton);
            Assert.AreEqual(CardAudioState.Playing, _audio.State, "and resumes it");
        }

        [UnityTest]
        public IEnumerator ArPlacement_PlacedFromTheFullView_LowersTheCardToTheRoom_AndTheCardsButtonRemovesIt()
        {
            Assert.IsTrue(Session.GetComponent<MockLocalizationProvider>().IsLocalised, "precondition: the mock has localised the wall");
            yield return Expandable("block_62");
            yield return OpenFull(Lamp);
            yield return TapRow("block_62");
            var cards = (PlaceInArBlockView)Stack.ViewOfBlock("block_62");
            yield return TapFullView("block_62");
            var full = (PlaceInArBlockView)Sheet.FullView.View;
            Assert.AreNotSame(cards, full);

            yield return Tap(full.Button);
            Assert.IsNotNull(Card.ArPlacementService.Placed, "a real tap in the full view placed the model in the room");
            Assert.IsFalse(Sheet.FullView.IsOpen, "the full view went with the card: the room is what to look at");
            Assert.AreEqual(SheetStopRule.Stop.Peek, Sheet.Stop, "the card lowered to its title");
            Assert.IsTrue(Card.ArPlacement.IsPlaced(Lamp, "block_62"));

            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle();
            Assert.AreSame(cards, Stack.ViewOfBlock("block_62"), "the card's own view was bound all along");
            Assert.AreEqual("Remove from room", cards.ButtonLabel.text, "it shows the one placed model");
            yield return TapInStack(cards.Button);
            Assert.IsNull(Card.ArPlacementService.Placed, "the card's button removes it: the owner answers the card again");
        }


        [UnityTest]
        public IEnumerator Renders_TheRows_OneOpen_AndTheFullView_InEnglishAndPortuguese()
        {
            yield return Expandable();
            foreach (string language in new[] { "en", "pt" })
            {
                if (language == "pt")
                {
                    yield return CardTestInput.SwitchToNextLanguage(Sheet);
                }
                yield return OpenFull(Lamp);
                Stack.Scroll.scrollOffset = Vector2.zero;
                yield return CardTestInput.Settle(0.2f);
                foreach (var row in LampKeys().Select(Stack.CompactRowOf).Where(r => r != null))
                {
                    if (!row.Root.worldBound.Overlaps(Stack.Scroll.contentViewport.worldBound)) continue;
                    Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(row.Toggle.worldBound.width, row.Toggle.worldBound.height), row.Words.text + ": a whole line to tap");
                    Assert.LessOrEqual(row.Words.worldBound.xMax, row.Chevron.worldBound.xMin + 0.5f, row.Words.text + ": the words end before the chevron");
                    Assert.GreaterOrEqual(CardTestInput.Contrast(row.Words.resolvedStyle.color, CardTestInput.EffectiveBackground(row.Words)),
                        UIAccessibility.MinRatioNormalText, row.Words.text + ": the words read");
                    Assert.GreaterOrEqual(CardTestInput.Contrast(row.Meta.resolvedStyle.color, CardTestInput.EffectiveBackground(row.Meta)),
                        UIAccessibility.MinRatioNormalText, row.Meta.text + ": the format reads");
                }
                yield return Capture("Expandable_Lamp_rows_" + language);

                yield return TapRow("block_2");
                var open = Stack.CompactRowOf("block_2");
                Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(open.FullView.worldBound.width, open.FullView.worldBound.height), "the full-view button is a whole target");
                Stack.Scroll.ScrollTo(Stack.SlotOfBlock("block_2"));
                yield return CardTestInput.Settle(0.2f);
                yield return Capture("Expandable_Lamp_open_" + language);

                yield return TapFullView("block_2");
                yield return CardTestInput.Settle(0.2f);
                yield return Capture("Expandable_Lamp_fullview_" + language);
                yield return TapBack();
                yield return TapRow("block_2");
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TheAutoBestOfRow_ClosedThenOpenedByATap()
        {
            yield return Expandable();
            yield return OpenFull(Lamp);
            var row = Stack.CompactRowOf(BlockStackBuilder.MediaMainKey);
            Assert.IsNotNull(row, "the auto Best of is a row");
            var slot = Stack.SlotOfBlock(BlockStackBuilder.MediaMainKey);
            Stack.Scroll.scrollOffset = new Vector2(0f, Mathf.Max(0f, slot.worldBound.yMin - Stack.Scroll.contentContainer.worldBound.yMin - Stack.Scroll.layout.height * 0.4f));
            yield return CardTestInput.Settle(0.3f);
            Debug.Log("[U-MD4b] Best of row closed: view " + (Stack.ViewOfBlock(BlockStackBuilder.MediaMainKey) != null) + ", files " + Stack.HeldMediaOf(BlockStackBuilder.MediaMainKey));
            yield return Capture("Expandable_Lamp_bestof_row_closed");
            yield return TapRow(BlockStackBuilder.MediaMainKey);
            yield return CardTestInput.Settle(0.6f);
            Debug.Log("[U-MD4b] Best of row after a tap: open " + Stack.IsExpanded(BlockStackBuilder.MediaMainKey) + ", view " + (Stack.ViewOfBlock(BlockStackBuilder.MediaMainKey) != null)
                + ", files " + Stack.HeldMediaOf(BlockStackBuilder.MediaMainKey));
            yield return Capture("Expandable_Lamp_bestof_row_open");
            yield return TapRow(BlockStackBuilder.MediaMainKey);
            Debug.Log("[U-MD4b] Best of row after a second tap: open " + Stack.IsExpanded(BlockStackBuilder.MediaMainKey) + ", files " + Stack.HeldMediaOf(BlockStackBuilder.MediaMainKey));
        }

        private List<string> LampKeys()
        {
            var keys = new List<string>();
            foreach (var block in ConfigCopy().pois.Single(p => p.id == Lamp).card?.blocks ?? new List<BlockInstanceData>())
                if (Stack.SlotOfBlock(block.key) != null) keys.Add(block.key);
            return keys;
        }
    }
}
