// The guide's reading lit where it shows, on the real LivingRoom scene (U-DC14; DC-175, DC-176, DC-199): the block being read when it
// is in view and says the line, else the guide's folded Mini («Showing you»); the App tab's read-along on it, never a rich-text mark.
using System.Collections;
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
    // - the guide shows a text block and says its own words: the block's text lights (its band under the words, the head on the word
    //   being said)
    // - the guide says words the block does not hold: the folded Mini's sentence lights instead (ReadAlongPlaceRule: block › captions)
    [Category("AppShell"), Category("Guide")]
    public class ReadAlongSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting", Text = "block_21";
        private const string Other = "For about 250 years the kings of Portugal lived by the river.";
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private GuidePanelHost Panels => Main.GuidePanels;
        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            _tour?.Voice?.Stop();
            _tour?.Threads.Clear();
            Card?.ShowMark.Clear();
            if (Router != null)
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
            SelectionEventBus.Clear();
            Look("premium", "light");
            for (int i = 0; i < 3; i++) yield return null;
            yield return CardTestInput.EffectsDone();
        }

        private IEnumerator Open()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == Painting, "precondition: the painting's card is open");
        }

        // Show the text block with `says` (null: its own first words) and wait until the reading lights somewhere
        private IEnumerator ShowAndSay(string says)
        {
            Assert.IsTrue(Card.ShowBlock(Painting, Text, CardShowMark.Mark.Block(), says ?? "x"), "the show runs");
            yield return CardTestInput.UntilStill(Sheet);
            if (says == null)
            {
                // - the block's own words, now that it is in view: said again from the start
                var text = Card.ReadTextOf(Painting, Text);
                Assert.IsNotNull(text, "precondition: the block's text is in view");
                string own = string.Join(" ", VoiceReadAlong.Split(TsReadAlong.Plain(text)).Take(24));
                _tour.Voice.Say(own, AppWords.Language, SpeechKind.Answer);
            }
            for (int i = 0; i < 240 && _tour.Reading?.On?.Word is null or < 2; i++) yield return null;
        }

        [UnityTest]
        public IEnumerator TheGuideSayingTheBlocksOwnWords_LightsTheBlock()
        {
            yield return Open();
            yield return ShowAndSay(null);
            var text = Card.ReadTextOf(Painting, Text);
            Assert.IsNotNull(_tour.Reading.On, "the reading lights");
            Assert.AreSame(text, _tour.Reading.On.Text, "on the block's own text, in view");
            Assert.GreaterOrEqual(_tour.Reading.On.Word, 0, "the head on the word being said");
            var parent = text.hierarchy.parent;
            Assert.IsTrue(parent.hierarchy[parent.hierarchy.IndexOf(text) - 1].ClassListContains(TsReadAlong.LayerClass), "its band layer just behind the text");
            StringAssert.DoesNotContain("<mark", text.text, "the words as written: no rich-text mark");
            for (int i = 0; i < 30 && _tour.Reading.On.WordTexts.Count == 0; i++) yield return null;
            Assert.AreEqual(VoiceReadAlong.Split(TsReadAlong.Plain(text)).Length, _tour.Reading.On.WordTexts.Count, $"every drawn word grouped (the <noparse> wrapper skipped; {_tour.Reading.On.Glyphs} glyphs)");
        }

        [UnityTest]
        public IEnumerator WordsTheBlockDoesNotHold_LightTheMinisSentence()
        {
            yield return Open();
            Router.Open(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
            yield return ShowAndSay(Other);
            Assert.IsTrue(Panels.ShowsMini && Panels.Floating != null && Panels.Floating.Collapsed, "precondition: the guide's Mini at the card's foot");
            Assert.IsNotNull(_tour.Reading.On, "the reading lights");
            Assert.AreSame(Panels.Floating.SayingText, _tour.Reading.On.Text, "the folded Mini's sentence (the block does not say it)");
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
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("U-DC14", "udc14_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        // LY2 screen 7: the block read (its gold bar + the lit reading) and the Mini's sentence lit, per look and format
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_BlockRead_MiniLine_FourLooks_ThreeFormats(
            [Values("premium", "playful")] string style, [Values("light", "dark")] string mode)
        {
            string look = Look(style, mode);
            foreach (var f in new (int w, int h, string name)[] { (390, 844, "phone"), (844, 390, "phoneland"), (820, 1180, "tablet") })
            {
                using (new CardTestInput.FixedGameViewSize(f.w, f.h))
                {
                    yield return null;
                    string tag = "_" + f.name + "_" + look;
                    yield return Open();
                    Router.Open(GuideActions.Panel);
                    yield return CardTestInput.EffectsDone();
                    yield return ShowAndSay(null);
                    for (int i = 0; i < 400 && (_tour.Reading?.On?.Word ?? 0) < 9; i++) yield return null;
                    yield return Print("7_block" + tag);
                    yield return ShowAndSay(Other);
                    for (int i = 0; i < 400 && (_tour.Reading?.On?.Word ?? 0) < 5; i++) yield return null;
                    yield return Print("5_mini" + tag);
                    Card.ShowMark.Clear();
                    _tour.Voice.Stop();
                    foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
        }
    }
}
