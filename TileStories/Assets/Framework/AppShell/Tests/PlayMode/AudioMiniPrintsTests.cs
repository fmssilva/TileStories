// U-CARD-AUDIO-MINI prints on the real LivingRoom scene: the lamp's audio as Média's.
// the Mini with sound and without, 4 looks. States: the gallery's audio row, the media preview, the audio item playing (md-04), the Mini with sound (md-24), minimised with sound,
// minimised silent (dc-06). Out: TestEvidence/rounds/U-CARD-AUDIO-MINI/raw/<phase>_<state>_<look>.png. Prints only (Explicit).
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class AudioMiniPrintsTests : SearchSceneFixture
    {
        private const string Lamp = "lamp", Audio = "m_lamp_3", Folder = "rounds/U-CARD-AUDIO-MINI/raw";
        private static AppScreensHost Screens => Object.FindFirstObjectByType<AppScreensHost>();
        private MediaService Media => MediaService.Of(Session);
        private VisualElement Page => Screens.PagesLayer.Q("md-item");

        [UnityTearDown]
        public IEnumerator Restore()
        {
            Card.Audio?.Stop();
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            SelectionEventBus.Clear();
            MediaPagePrints.Look("premium_light");
            yield return Frames(3);
            yield return CardTestInput.EffectsDone();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForSecondsRealtime(0.3f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor(Folder, name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator CardAt(string block)
        {
            if (!Card.Sheet.IsOpen || Card.ShownPoiId != Lamp) SelectionEventBus.Select(Lamp);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
            Card.ShowAt(Lamp, block);
            yield return CardTestInput.Settle(0.8f);
            yield return CardTestInput.EffectsDone();
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_AudioMini([Values("before", "after")] string phase)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
                foreach (string pair in MediaPagePrints.Pairs)
                {
                    string look = MediaPagePrints.Look(pair);
                    string Name(string state) => phase + "_" + state + "_" + look;
                    yield return CardAt(BlockStackBuilder.MediaMainKey);
                    var explore = Card.Sheet.Stack.Scroll.Q(className: MediaPreviewView.Block)?.Q("explore");
                    Assert.IsNotNull(explore, look + ": the preview's Explore row");
                    yield return CardTestInput.Tap(explore.panel, explore.worldBound.center);
                    yield return CardTestInput.Settle(0.6f);
                    var gallery = MediaGalleryMount.Current?.Page;
                    var row = gallery?.Tiles.FirstOrDefault(t => t.Record?.id == Audio);
                    Assert.IsNotNull(row, look + ": the gallery's audio row");
                    yield return Frames(6);
                    var sv = row.Root.GetFirstAncestorOfType<ScrollView>(); if (sv != null) sv.scrollOffset += new Vector2(0f, row.Root.worldBound.center.y - sv.contentViewport.worldBound.center.y);
                    yield return CardTestInput.Settle(0.4f);
                    yield return Print(Name("1_gallery_audio_row"));
                    Media.Close();
                    yield return Frames(6);
                    yield return CardAt(BlockStackBuilder.MediaMainKey);
                    yield return Print(Name("2_card_preview"));

                    ((IMediaPort)Media).Open(MediaSet.PlacePrefix + Lamp, Audio, "poi:" + Lamp);
                    yield return Frames(8);
                    Assert.IsNotNull(Page, look + ": the audio's item page");
                    yield return CardTestInput.Tap(Page.panel, Page.Q("key-play").worldBound.center);
                    for (int i = 0; i < 300 && !(Card.Audio.State == MediaAudioState.Playing && Card.Audio.Position > 1.5f); i++) yield return null;
                    yield return Print(Name("3_item_playing"));

                    Media.Close();
                    AppScreens.Router?.ClosePath();
                    SelectionEventBus.Clear();
                    yield return Frames(12);
                    yield return Print(Name("4_mini_sound"));

                    SelectionEventBus.Select(Lamp);
                    yield return CardTestInput.UntilSettled(Card.Sheet);
                    Card.Sheet.SetStop(SheetStopRule.Stop.Peek);
                    yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
                    yield return Frames(8);
                    yield return Print(Name("5_minimised_sound"));

                    Card.Audio.Stop();
                    yield return Frames(8);
                    yield return Print(Name("6_minimised_silent"));
                    SelectionEventBus.Clear();
                    yield return Frames(6);
                }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_LampEconomicAtHalf([Values("premium_light", "playful_dark")] string pair)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
                string look = MediaPagePrints.Look(pair);
                SelectionEventBus.Select("lamp_economic");
                yield return CardTestInput.UntilSettled(Card.Sheet);
                Card.Sheet.SetStop(SheetStopRule.Stop.Half);
                yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
                yield return CardTestInput.EffectsDone();
                yield return Print("after_7_lamp_economic_half_" + look);
                Card.Sheet.SetStop(SheetStopRule.Stop.Full);
                yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
                yield return CardTestInput.EffectsDone();
                yield return Print("after_8_lamp_economic_full_" + look);
                Assert.IsNotNull(Card.Sheet.Stack.Scroll.Q(className: MediaPreviewView.Block), "its audio reaches the visitor through Média's preview");
            }
        }
    }
}
