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
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Phase B of the audio guide (_3.1 step 9A): the REAL LivingRoomScene, its shipped config and the fixture's real clips loaded through the
    // card's own media source. The Lamp carries a hero chip and a player on the castle's Portuguese narration (with placeholder captions),
    // Lamp - Military a chip on a 20 s generated tone, Lamp - Economic a player on the long English promotion. Every action is a real
    // tap or drag on the panel. Only the sound DEVICE is a stand-in (a silent ManualAudioOutput) and the fade's clock a number, so the
    // 200 s narration never costs 200 s of waiting; PoiCardRealAudioTests puts the real AudioSource under the same card.
    [Category("Card")]
    public class PoiCardAudioSceneTests : SearchSceneFixture
    {
        // These checks are about the audio reader of a card at its own stops (the app's Peek as the Mini: MiniSceneTests): the card's own
        // Peek stop, the app's bar aside (SearchSceneFixture.TheCardsOwnPeek)
        protected override bool TheCardsOwnPeek => true;

        // A fresh wall before every test: every test hands the card its own manual devices (audio, video, preview or AR output), which no reset gives back
        protected override string ReloadsEachTest => "every test hands the card its own manual devices (audio, video, preview or AR output), which no reset gives back";

        private const string GuidePath = "audio/guide_castle_en.mp3";
        private const string EnglishPath = "audio/guide_paco_en.mp3";

        private PoiCardSheetView Sheet => Card.Sheet;
        private HeaderBlockView Header => (HeaderBlockView)Sheet.Stack.BoundViews[0];
        private CardSettings Live => CardHost.Of(Session).CardSettings;
        private ManualAudioOutput _out;
        private CardAudioService _audio;
        private float _now;

        [UnitySetUp]
        public IEnumerator UseASilentAudioDevice()
        {
            _now = 0f;
            _out = new ManualAudioOutput();
            _audio = new CardAudioService(_out, () => Card.Media, () => _now, () => Live.container.audio_when_another_starts);
            Card.UseAudioService(_audio);
            // - the card remembers in memory: a run never touches the developer's saved answers
            Card.State = new CardLocalState(new MemoryCardStateStore(), FindHost.Of(Session).SearchConfig.wall_id);
            yield break;
        }

        // - the stack's audio blocks and the hero's Listen (a hero_chip look is drawn only there since _3.3 P4.4a)
        private List<AudioGuideBlockView> Views => Sheet.Stack.BoundViews.Concat(Sheet.Stack.HeroActionViews).OfType<AudioGuideBlockView>().ToList();
        private AudioGuideBlockView Chip => Views.Single(v => v.Variant == BuiltInBlocks.AudioGuideHeroChip);
        private AudioGuideBlockView Player => Views.Single(v => v.Variant == BuiltInBlocks.AudioGuidePlayer);
        private MiniProbe Mini => MiniProbe.Of(Card);

        // Audio time passes in half-second frames (the device's clip, the fade's clock, the service's step)
        private void Advance(float seconds)
        {
            for (float t = 0f; t < seconds - 0.001f; t += 0.5f)
            {
                float step = Mathf.Min(0.5f, seconds - t);
                _now += step;
                _out.Advance(step);
                _audio.Tick();
            }
        }

        private IEnumerator Select(string poiId)
        {
            SelectionEventBus.Select(poiId);
            yield return CardTestInput.Settle();
        }

        // The card at Full: the whole hero is the screen there, its Listen at its foot (_3.3 S4a review: the words block sits fixed at the
        // hero's foot, below Half's edge; at Peek the hero is below the sheet's edge)
        private IEnumerator SelectAtFull(string poiId)
        {
            yield return Select(poiId);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle();
            // - a tap during the rise lands where the button was: wait for the sheet to rest at Full
            for (int frame = 0; frame < 600 && Mathf.Abs(Sheet.Root.layout.height - Sheet.Stops.Full) > 0.5f; frame++) yield return null;
            Assert.IsTrue(Sheet.Root.worldBound.Contains(Chip.PlayButton.worldBound.center), "precondition: the hero's Listen is on the card at Full: "
                + Chip.PlayButton.worldBound + " in " + Sheet.Root.worldBound);
        }

        private IEnumerator OpenFull(string poiId)
        {
            // - selecting the point that is already selected would clear it (a second tap on a marker deselects)
            if (SelectionEventBus.CurrentPoiId != poiId) yield return Select(poiId);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            // - a tap during the rise lands where the button was (_3.3 P4.4b: the hero's Listen missed, and the later "live edit" read Idle)
            for (int frame = 0; frame < 600 && Mathf.Abs(Sheet.Root.layout.height - Sheet.Stops.Full) > 0.5f; frame++) yield return null;
        }

        // A real tap on the hero's Listen that must start the narration: a missed tap names the setup, not the feature tested after it
        private IEnumerator TapListenAndPlay()
        {
            yield return Tap(Chip.PlayButton);
            Assert.AreEqual(CardAudioState.Playing, _audio.State, "precondition: the real tap on the hero's Listen at " + Chip.PlayButton.worldBound
                + " started the narration (sheet " + Sheet.Root.layout.height + " of Full " + Sheet.Stops.Full + ")");
        }

        private static IEnumerator Tap(VisualElement e)
        {
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
        }

        private const string CaptionOf2 = "You are standing on the highest hill of the old city, and from here you can see the whole river.";

        // ---------------- what the wall's cards hold ----------------

        [Category("CardSmoke")]
        [UnityTest]
        public IEnumerator TheLamp_HoldsAHeroChipAsItsHerosListen_AndAPlayerInItsStack_OnTheCastlesRealClip()
        {
            // - the framework's Open At, whatever stop the shipped wall opens at (its own choice must not leak in, 40-testing)
            Live.container.open_stop = CardOptions.StopPeek;
            yield return Select("lamp");
            Assert.AreEqual(SheetStopRule.Stop.Peek, Sheet.Stop, "the card opens at peek (the framework default)");
            Assert.AreEqual(2, Views.Count, "the chip and the player");
            var chip = Chip;
            // - _3.3 P4.4a: the hero_chip block is the hero's Listen, at the foot of the hero (the hero is below the peeking card)
            Assert.AreSame(Header.Actions, chip.Root.parent, "the chip is the hero's Listen");
            Assert.IsNull(Sheet.Stack.SlotOf(chip), "with no slot of its own");
            Assert.AreSame(Header.PeekPart, Sheet.Stack.PeekPart, "the peek stop is the bar");
            Assert.AreEqual("2:44", chip.Title.text, "the compact pill: the real length (164.52 s)");
            Assert.AreEqual("Listen, 2:44", chip.PlayButton.tooltip, "its name: Listen and the length");
            Assert.IsTrue(chip.ClipAvailable, "the real narration loaded through the wall's Media Folder");
            Assert.AreEqual("0:00 / 2:44", chip.TimeText.text, "its real length: 164.52 s");
            Assert.AreEqual(CardAudioState.Idle, _audio.State, "opening a card plays nothing by itself");
            Assert.IsFalse(Mini.IsShown, "no mini-player while a card is open");

            yield return OpenFull("lamp");
            var player = Player;
            Assert.AreEqual("Listen", Sheet.Stack.HeadingOf(player).text, "the authored heading");
            Assert.AreEqual(26, player.Cues.Count, "the captions file loaded and parsed (the English guide's 26 cues)");
            Assert.AreEqual(DisplayStyle.Flex, player.CaptionsButton.style.display.value);
            Assert.AreEqual(DisplayStyle.Flex, player.SpeedChip.style.display.value);
            Assert.AreEqual("1x", player.SpeedChip.text);
            Assert.IsFalse(player.CaptionsShown, "captions are off until the visitor switches them on");
            Assert.AreEqual(chip.Track.ClipPath, player.Track.ClipPath, "one clip: one audio");
            Assert.AreEqual(GuidePath, player.Track.ClipPath);
        }

        [UnityTest]
        public IEnumerator TheOtherCards_HoldTheirOwn_TheToneChipOnMilitary_TheLongEnglishPlayerOnEconomic()
        {
            yield return Select("lamp_military");
            var chip = Views.Single();
            Assert.AreEqual(BuiltInBlocks.AudioGuideHeroChip, chip.Variant);
            Assert.AreEqual("0:00 / 0:20", chip.TimeText.text, "the 20 s generated tone");
            Assert.AreEqual(4, chip.Cues.Count, "with its four generated captions");

            yield return OpenFull("lamp_economic");
            // - _3.3 P4.4a: the hero's Listen draws the card's guide too (same clip, one audio)
            var player = Player;
            Assert.AreEqual(player.Track.ClipPath, Views.Single(v => v.Variant == BuiltInBlocks.AudioGuideHeroChip).Track.ClipPath, "the hero's Listen is the same guide");
            Assert.AreEqual(BuiltInBlocks.AudioGuidePlayer, player.Variant);
            Assert.AreEqual("0:00 / 3:11", player.TimeText.text, "the other English guide's real length: 191.40 s");
            Assert.AreEqual(0, player.Cues.Count);
            Assert.AreEqual(DisplayStyle.None, player.CaptionsButton.style.display.value, "no captions file: no switch");
            foreach (string speed in new[] { "1.25x", "1.5x", "2x", "0.5x", "0.75x", "1x" })
            {
                yield return CardTestInput.TapInReach(Sheet, player.SpeedChip);
                Assert.AreEqual(speed, player.SpeedChip.text, "the Wide list: half speed to double");
            }
            Assert.AreEqual("Portugal, promotional audio", player.Title.text);
        }

        // ---------------- playing ----------------

        [Category("Core")]
        [UnityTest]
        public IEnumerator ARealTapOnTheHerosListenAtFull_Plays_TheCaptionsFollowTheClipTime_AndARealScrubMovesThemWithIt()
        {
            yield return SelectAtFull("lamp");
            yield return Tap(Chip.PlayButton);
            Assert.AreEqual(CardAudioState.Playing, _audio.State, "a real tap on the chip started the narration");
            Assert.AreEqual("lamp", _audio.Current.PoiId);
            Assert.AreEqual(GuidePath, _audio.Current.ClipPath);
            Assert.IsTrue(_out.IsPlaying);
            Assert.AreEqual("guide_castle_en", _out.Clip.name, "the real clip is what the device plays");
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "the card stayed at Full (_3.3 S4a: Listen sits at the hero's foot, in view at Full)");
            Advance(6f);
            Assert.AreEqual("0:06 / 2:44", Chip.TimeText.text);
            yield return Capture("Lamp_Audio_Half_Playing");

            yield return OpenFull("lamp");
            var player = Player;
            Assert.AreEqual(CardIcons.Shape.Pause, player.PlayGlyph.Kind, "the player shows what the chip started");
            Assert.AreEqual("0:06 / 2:44", player.TimeText.text);
            yield return CardTestInput.TapInReach(Sheet, player.CaptionsButton);
            Assert.IsTrue(player.CaptionsShown, "a real tap switched the captions on");
            Advance(6f);
            Assert.AreEqual(CaptionOf2, player.CaptionLine.text, "at 0:12 the second caption (7.17 s to 14.12 s), the cue of that moment");
            yield return Capture("Lamp_Audio_Player_Captions");

            yield return CardTestInput.IntoReach(Sheet, player.Scrubber.Root);
            Rect bar = player.Scrubber.Root.worldBound;
            yield return CardTestInput.Tap(player.Root.panel, new Vector2(bar.x + bar.width * 0.5f, bar.center.y));
            Assert.AreEqual(82.26f, _audio.Position, 1.5f, "a real press in the middle of the bar: half of the 164.52 s");
            Assert.AreEqual("It served as a barracks, and even as a prison.", player.CaptionLine.text, "the caption line moved with the audio (cue 81.19 s to 85.69 s)");
            Assert.AreEqual(CardAudioState.Playing, _audio.State);
        }

        [Category("Core")]
        [UnityTest]
        public IEnumerator ClosingTheCard_WithKeepAudioPlayingOn_ShowsTheMiniPlayer_ATapOnItReopensTheLampsCard_TheAudioNeverStopped()
        {
            Assert.IsTrue(Live.container.keep_audio_on_close, "precondition: the shipped setting");
            yield return SelectAtFull("lamp");
            yield return Tap(Chip.PlayButton);
            Advance(8f);
            yield return Tap(Sheet.CloseButton);
            Assert.IsFalse(Sheet.IsOpen, "a real tap on the X closed the card");
            Assert.IsNull(SelectionEventBus.CurrentPoiId, "and cleared the selection");
            Assert.AreEqual(CardAudioState.Playing, _audio.State, "the narration plays on");
            Assert.IsTrue(Mini.IsShown, "the mini-player is on the wall");
            yield return CardTestInput.Settle(0.15f);
            Assert.AreEqual("Guided tour of the castle", Mini.Title.text);
            Assert.AreEqual("0:08 / 2:44", Mini.TimeText.text);
            Advance(2f);
            Assert.AreEqual("0:10 / 2:44", Mini.TimeText.text, "it follows the clip");
            Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(Mini.OpenButton.worldBound.width, Mini.OpenButton.worldBound.height));
            // - the AR zoom buttons keep the bottom-right corner: the mini-player must not cover them (the wall's Column choice, WP-101)
            var zoomBefore = Session.ZoomSettings;
            Session.ApplyZoomSettings(new ZoomSettings { enabled = true, controls = ZoomControls.Column });
            yield return null;
            yield return null;
            var zoomRoot = Object.FindFirstObjectByType<ZoomControlView>().Root.Q("zoom-control-root");
            Assert.IsNotNull(zoomRoot, "precondition: the wall has its zoom buttons");
            Assert.IsTrue(zoomRoot.worldBound.width > 0f && zoomRoot.worldBound.height > 0f, "precondition: they are laid out");
            Assert.IsFalse(Mini.Root.worldBound.Overlaps(zoomRoot.worldBound), "the mini-player " + Mini.Root.worldBound + " never covers the zoom buttons " + zoomRoot.worldBound);
            Session.ApplyZoomSettings(zoomBefore);
            yield return Capture("Lamp_Audio_MiniPlayer");

            yield return Tap(Mini.PlayButton);
            Assert.AreEqual(CardAudioState.Paused, _audio.State, "the mini-player's button pauses it");
            Assert.IsTrue(Mini.IsShown);
            yield return Tap(Mini.PlayButton);
            Assert.AreEqual(CardAudioState.Playing, _audio.State);

            yield return Tap(Mini.OpenButton);
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual("lamp", SelectionEventBus.CurrentPoiId, "a tap on the title selected the point again");
            Assert.AreEqual("lamp", Card.ShownPoiId, "its card is open again");
            Assert.IsTrue(Sheet.IsOpen);
            Assert.IsFalse(Mini.IsShown, "the card holds the player again");
            Assert.AreEqual(CardIcons.Shape.Pause, Chip.PlayGlyph.Kind, "the reopened card shows the audio that kept playing");
            Assert.AreEqual("0:10 / 2:44", Chip.TimeText.text, "at the same place: it never restarted");
            Assert.AreEqual(1, _out.LoadCount, "one load from the first tap to now");
            Assert.AreEqual(CardAudioState.Playing, _audio.State);
        }

        [UnityTest]
        public IEnumerator TheMiniPlayersStopButton_ARealTapEndsTheAudio_AndSendsTheBarAway()
        {
            Assert.IsTrue(Live.container.keep_audio_on_close, "precondition: the shipped setting");
            yield return SelectAtFull("lamp");
            yield return Tap(Chip.PlayButton);
            Advance(4f);
            yield return Tap(Sheet.CloseButton);
            Assert.IsTrue(Mini.IsShown, "precondition: the mini-player is on the wall");
            Assert.AreEqual(CardAudioState.Playing, _audio.State, "precondition: the narration plays on");
            for (int i = 0; i < 90 && Mini.StopButton.worldBound.width <= 0f; i++) yield return null;
            // - the Mini grows out of the screen's foot (U-FX3 E5): measured at rest
            yield return CardTestInput.EffectsDone();
            Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(Mini.StopButton.worldBound.width, Mini.StopButton.worldBound.height), "X is finger-sized: " + Mini.StopButton.worldBound + " in " + Mini.Root.parent?.name + " shell " + Mini.Root.worldBound);
            // - the bar is pinned above the zoom strip by its bottom offset, so it can only reach it by growing a second row
            float panelWidth = Mini.Root.panel.visualTree.worldBound.width;
            Assert.AreEqual(Mini.PlayButton.worldBound.center.y, Mini.StopButton.worldBound.center.y, 1f, "play and stop sit on one row at panel width " + panelWidth);
            Assert.AreEqual(Mini.PlayButton.worldBound.center.y, Mini.OpenButton.worldBound.center.y, 1f, "the title too: nothing wraps at panel width " + panelWidth);
            Assert.Greater(Mini.OpenButton.worldBound.width, Mini.StopButton.worldBound.width, "the title keeps more room than a button");
            var zoomBefore = Session.ZoomSettings;
            Session.ApplyZoomSettings(new ZoomSettings { enabled = true, controls = ZoomControls.Column });
            yield return null;
            yield return null;
            var zoomRoot = Object.FindFirstObjectByType<ZoomControlView>().Root.Q("zoom-control-root");
            Assert.IsFalse(Mini.Root.worldBound.Overlaps(zoomRoot.worldBound), "the mini-player (with its stop button) never covers the zoom buttons");
            Session.ApplyZoomSettings(zoomBefore);
            var searchBar = Object.FindFirstObjectByType<SearchUIHost>().SearchBar.Root;
            Assert.IsTrue(searchBar.worldBound.width > 0f && searchBar.worldBound.height > 0f, "precondition: the search bar is laid out");
            Assert.IsFalse(Mini.Root.worldBound.Overlaps(searchBar.worldBound), "the mini-player " + Mini.Root.worldBound + " never covers the search bar " + searchBar.worldBound);
            yield return Capture("Lamp_Audio_MiniPlayer_Stop_Before");

            yield return Tap(Mini.StopButton);
            Assert.AreEqual(CardAudioState.Idle, _audio.State, "a real tap on Stop ends the audio, not just pauses it");
            Assert.IsFalse(_out.IsPlaying);
            Assert.IsFalse(Mini.IsShown, "the bar is sent away");
            Assert.AreEqual(0, Card.Media.RefCount(GuidePath), "and the clip was given back");
            yield return Capture("Lamp_Audio_MiniPlayer_Stop_After");
        }

        [UnityTest]
        public IEnumerator ClosingTheCard_WithKeepAudioPlayingOff_StopsTheAudio_AndNoMiniPlayerAppears()
        {
            Live.container.keep_audio_on_close = false;
            yield return SelectAtFull("lamp");
            yield return Tap(Chip.PlayButton);
            Advance(3f);
            Assert.AreEqual(CardAudioState.Playing, _audio.State);
            yield return Tap(Sheet.CloseButton);
            Assert.AreEqual(CardAudioState.Idle, _audio.State, "the card closed: its narration stopped");
            Assert.IsFalse(_out.IsPlaying);
            Assert.IsFalse(Mini.IsShown);
            Assert.AreEqual(0, Card.Media.RefCount(GuidePath), "and the clip was given back");

            // - switching to another point's card stops it too (the audio belongs to the card that started it)
            yield return SelectAtFull("lamp");
            yield return Tap(Chip.PlayButton);
            Assert.AreEqual(CardAudioState.Playing, _audio.State);
            yield return Select("lamp_military");
            Assert.AreEqual(CardAudioState.Idle, _audio.State, "another point's card opened: the Lamp's audio stopped with Keep off");
        }

        // ---------------- one audio at a time ----------------

        [UnityTest]
        public IEnumerator AnotherPointsAudio_InSwitchMode_FadesTheLampOutAndPlaysTheTone_InQueueMode_TheToneWaitsAndThenPlays()
        {
            Assert.AreEqual(CardOptions.AudioSwitch, Live.container.audio_when_another_starts, "precondition: the shipped setting is Switch");
            yield return SelectAtFull("lamp");
            yield return Tap(Chip.PlayButton);
            Advance(4f);

            yield return Select("lamp_military");
            Assert.AreEqual(CardAudioState.Playing, _audio.State, "opening another card keeps the narration going (Keep Audio Playing)");
            Assert.IsFalse(Mini.IsShown, "a card is open, so no mini-player");
            yield return Tap(Chip.PlayButton);
            Assert.AreEqual("lamp_military", _audio.Current.PoiId, "the tone is the current audio at once");
            Assert.AreEqual(CardIcons.Shape.Pause, Chip.PlayGlyph.Kind);
            Assert.AreEqual("guide_castle_en", _out.Clip.name, "the narration is still what plays, fading");
            _now += 0.25f;
            _audio.Tick();
            Assert.AreEqual(0.5f, _out.Volume, 0.05f, "halfway through the 500 ms fade");
            _now += 0.25f;
            _audio.Tick();
            Assert.AreEqual("lamp_tone", _out.Clip.name, "the fade is over: the tone plays");
            Assert.IsTrue(_out.IsPlaying);
            Assert.AreEqual(1f, _out.Volume);
            Assert.AreEqual(0, Card.Media.RefCount(GuidePath), "the narration's clip was given back");

            // - the same again with the setting on Queue: the tone plays, the Lamp is asked for and waits
            Live.container.audio_when_another_starts = CardOptions.AudioQueue;
            yield return SelectAtFull("lamp");
            yield return Tap(Chip.PlayButton);
            Assert.IsTrue(_audio.IsQueued(Chip.Track), "the narration waits for the tone");
            Assert.AreEqual("Up next", Chip.Note.text, "the chip says so");
            Assert.AreEqual("lamp_tone", _out.Clip.name, "the tone is not interrupted");
            Advance(30f);
            Assert.AreEqual("lamp", _audio.Current.PoiId, "the tone ended: the narration started by itself");
            Assert.AreEqual("guide_castle_en", _out.Clip.name);
            Assert.AreEqual(CardIcons.Shape.Pause, Chip.PlayGlyph.Kind);
            Assert.AreEqual(DisplayStyle.None, Chip.Note.resolvedStyle.display);
            Assert.AreEqual(0, _audio.Queue.Count);
        }

        // ---------------- a live edit while it plays ----------------

        private static BlockInstanceData Block(WallConfigData config, string poi, string variant) =>
            config.pois.Single(p => p.id == poi).card.blocks.Single(b => b.kind == BuiltInBlocks.AudioGuideKind && b.variant == variant);

        private IEnumerator Push(System.Action<WallConfigData> edit)
        {
            var copy = ConfigCopy();
            edit(copy);
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.Settle(0.3f);
        }

        [UnityTest]
        public IEnumerator ALiveEditOfTheBlockWhilePlaying_KeepsThePlaybackSane_TextEditsChangeNothingOfTheSound()
        {
            yield return OpenFull("lamp");
            yield return TapListenAndPlay();
            Advance(7f);
            float position = _audio.Position;
            int loads = _out.LoadCount;

            // - the player's heading and both titles are rewritten in the Editor
            yield return Push(config =>
            {
                foreach (var cell in Block(config, "lamp", BuiltInBlocks.AudioGuidePlayer).fields.Single(f => f.key == BlockKindDefinition.HeadingField).text.Where(t => t.key.Split('|')[0] == "en")) cell.value = "Hear it";
                foreach (string variant in new[] { BuiltInBlocks.AudioGuidePlayer, BuiltInBlocks.AudioGuideHeroChip })
                    foreach (var cell in Block(config, "lamp", variant).fields.Single(f => f.key == BuiltInBlocks.AudioGuideTitleField).text.Where(t => t.key.Split('|')[0] == "en")) cell.value = "The castle, out loud";
            });
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "the card kept its stop");
            Assert.AreEqual("Hear it", Sheet.Stack.HeadingOf(Player).text, "the new heading is on the open card");
            Assert.AreEqual("The castle, out loud", Player.Title.text);
            Assert.AreEqual(CardAudioState.Playing, _audio.State, "the audio never noticed");
            Assert.AreEqual(position, _audio.Position, 0.01f, "at the same second");
            Assert.AreEqual(loads, _out.LoadCount, "not loaded again");
            Assert.AreEqual(CardIcons.Shape.Pause, Player.PlayGlyph.Kind, "the rebound player shows it playing");
            Assert.AreEqual(CardIcons.Shape.Pause, Chip.PlayGlyph.Kind, "so does the rebound chip");
            Assert.IsTrue(_audio.IsCurrent(Player.Track), "a renamed block is still the same audio");
            Advance(2f);
            Assert.AreEqual("0:09 / 2:44", Player.TimeText.text, "and it plays on");

            // - both audio blocks are deleted while it plays: the sound goes on, the mini-player shows it after the close
            yield return Push(config =>
            {
                var blocks = config.pois.Single(p => p.id == "lamp").card.blocks;
                blocks.RemoveAll(b => b.kind == BuiltInBlocks.AudioGuideKind);
            });
            Assert.AreEqual(0, Views.Count, "no audio block left on the card");
            Assert.AreEqual(CardAudioState.Playing, _audio.State, "the narration was not cut");
            Assert.AreEqual(loads, _out.LoadCount);
            yield return Tap(Sheet.CloseButton);
            Assert.IsTrue(Mini.IsShown, "the mini-player still controls it");
            Assert.AreEqual("The castle, out loud", Mini.Title.text, "under the title it started with");
        }

        [UnityTest]
        public IEnumerator ALiveEditOfTheClipWhilePlaying_MakesItAnotherAudio_TheOldOnePlaysOn_UntilTheNewOneIsAsked()
        {
            yield return OpenFull("lamp");
            yield return TapListenAndPlay();
            Advance(3f);
            yield return Push(config => Block(config, "lamp", BuiltInBlocks.AudioGuidePlayer).fields.Single(f => f.key == BuiltInBlocks.AudioGuideClipField).asset = EnglishPath);
            var player = Player;
            Assert.AreEqual(EnglishPath, player.Track.ClipPath, "the player now names the English clip");
            Assert.AreEqual(CardIcons.Shape.Play, player.PlayGlyph.Kind, "another clip is another audio: it is not the one playing");
            Assert.AreEqual(CardIcons.Shape.Pause, Chip.PlayGlyph.Kind, "the chip still names the narration and shows it playing");
            Assert.AreEqual("0:00 / 3:11", player.TimeText.text, "with its own length");
            Assert.AreEqual(GuidePath, _audio.Current.ClipPath, "the narration plays on, untouched");
            Assert.AreEqual(1, _out.LoadCount);

            yield return CardTestInput.TapInReach(Sheet, player.PlayButton);
            Assert.AreEqual(EnglishPath, _audio.Current.ClipPath, "asked for: the English clip is the current audio (Switch)");
            Advance(0.5f);
            Assert.AreEqual("guide_paco_en", _out.Clip.name, "after the fade it is what plays");
            Assert.AreEqual(CardIcons.Shape.Play, Chip.PlayGlyph.Kind, "and the chip, still naming the narration, now shows it idle");
        }

        // ---------------- interruptions through the real MonoBehaviour ----------------

        [UnityTest]
        public IEnumerator TheRealAudioPlayerComponent_TicksTheService_AndForwardsTheAppPauseAndTheDeviceChange()
        {
            var player = Card.GetComponent<CardAudioPlayer>();
            Assert.IsNotNull(player, "the card host owns one CardAudioPlayer");
            Assert.AreSame(_audio, player.Service, "it ticks the service the card uses");
            Assert.AreEqual(1, Card.GetComponents<AudioSource>().Length, "and owns the ONE AudioSource of the card");
            Assert.AreEqual(1, Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Count(s => s.GetComponent<PoiCardHost>() != null), "no other audio source belongs to the card");

            yield return SelectAtFull("lamp_military");
            yield return Tap(Chip.PlayButton);
            Advance(5f);
            int changes = 0;
            _audio.Changed += () => changes++;
            yield return null;
            yield return null;
            yield return null;
            Assert.Greater(changes, 0, "real frames tick the playing service (its players are redrawn)");

            // - the phone call: Unity sends OnApplicationPause to every MonoBehaviour
            player.SendMessage("OnApplicationPause", true);
            Assert.IsFalse(_out.IsPlaying, "the app went to the background: the narration is paused");
            Assert.AreEqual(CardAudioState.Playing, _audio.State);
            player.SendMessage("OnApplicationPause", false);
            Assert.IsTrue(_out.IsPlaying, "back: it goes on");
            Assert.AreEqual(5f, _out.Time, 0.01f, "from the same place");

            // - the earbuds change: AudioSettings.OnAudioConfigurationChanged reaches the player's handler
            int loads = _out.LoadCount;
            _out.DropPlayback();
            typeof(CardAudioPlayer).GetMethod("OnConfigurationChanged", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .Invoke(player, new object[] { true });
            Assert.AreEqual(loads + 1, _out.LoadCount, "the clip is loaded again");
            Assert.IsTrue(_out.IsPlaying);
            Assert.AreEqual(5f, _out.Time, 0.01f, "at the position it had");
        }

        // ---------------- Portuguese ----------------

        [UnityTest]
        public IEnumerator InPortuguese_TheChipThePlayerAndTheMiniPlayerSpeakPortuguese()
        {
            Session.Config.langs = WallLanguageRule.Of("pt", "en");
            yield return Select("lamp");
            // - the chip is the hero's Listen since _3.3 P4.4a: its words are the card's own (Ouvir + the Portuguese guide's length)
            Assert.AreEqual("2:08", Chip.Title.text, "the Portuguese narration's length on the pill");
            Assert.AreEqual("Ouvir, 2:08", Chip.PlayButton.tooltip, "its name in Portuguese (_3.3 S4a: \"Ouvir, {0}\")");
            yield return OpenFull("lamp");
            var player = Player;
            Assert.AreEqual("Ouça", Sheet.Stack.HeadingOf(player).text);
            Assert.AreEqual("Legendas", player.CaptionsButton.text);
            yield return CardTestInput.TapInReach(Sheet, player.PlayButton);
            Assert.AreEqual("Pausar", player.PlayButton.tooltip);
            yield return CardTestInput.TapInReach(Sheet, player.CaptionsButton);
            // - _3.3 P1b: Per Language media -- the Portuguese card plays the Portuguese narration and shows its own captions
            Assert.AreEqual("audio/guide_castle_pt.mp3", _audio.Current.ClipPath, "the Portuguese card asked for the Portuguese file");
            Assert.AreEqual("guide_castle_pt", _out.Clip.name, "and the device plays it");
            Advance(3f);
            Assert.AreEqual("Bem-vindo ao Castelo de São Jorge, a fortaleza que vigia Lisboa.", player.CaptionLine.text, "its first Portuguese cue (0.3 s to 4.46 s)");
            yield return Capture("Lamp_Audio_Player_PT");
            yield return Tap(Sheet.CloseButton);
            Assert.AreEqual("Abrir o cartão", Mini.OpenButton.tooltip);
            Assert.AreEqual("Visita guiada ao castelo", Mini.Title.text);
            yield return CardTestInput.Settle(0.15f);
            yield return Capture("Lamp_Audio_MiniPlayer_PT");
        }
    }
}
