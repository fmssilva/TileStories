// What a card is bound with, on the real LivingRoom wall.
// Expected words are read from their sources, never retyped.
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Tests;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Card")]
    public class CardContextBuilderTests
    {
        private static WallConfigData Wall() => TestWall.Load();

        private static string TableWord(string key, string lang) => WordKeyChecks.Framework.Get(key, lang, "expert");

        [Test]
        public void NeedsMediaSource_OnlyWithoutOne_OrWhenTheMediaFolderReallyChanged()
        {
            var settings = Wall().card_settings;
            string root = new ResourcesMediaSource(settings.media_resources_path).Root;
            Assert.IsTrue(CardContextBuilder.NeedsMediaSource(null, settings), "no source yet");
            Assert.IsFalse(CardContextBuilder.NeedsMediaSource(root, settings), "the same folder keeps its source (and its loaded media)");
            settings.media_resources_path = " /" + settings.media_resources_path + "/ ";
            Assert.IsFalse(CardContextBuilder.NeedsMediaSource(root, settings), "stray slashes and spaces are the same folder");
            settings.media_resources_path = "LivingRoom/OtherMedia";
            Assert.IsTrue(CardContextBuilder.NeedsMediaSource(root, settings), "another folder");
        }

        [Test]
        public void Build_CompletesTheHostsOwnParts_WithThePoint_TheLanguages_AndTheWordsAndGlossaryInThem()
        {
            var wall = Wall();
            var lamp = wall.pois.First(p => p.id == "lamp");
            var media = new ResourcesMediaSource(wall.card_settings.media_resources_path);
            var state = new CardLocalState(new MemoryCardStateStore(), wall.wall_id);
            var events = new LogCardEvents();
            var services = new CardServices();
            var hostParts = new BlockBindContext { Media = media, State = state, Events = events, Services = services };

            var context = CardContextBuilder.Build(hostParts, lamp, wall, wall.card_settings, "pt", WordKeyChecks.Framework);

            Assert.AreSame(hostParts, context, "the host's own object, completed");
            Assert.AreSame(media, context.Media, "what the host owns is kept");
            Assert.AreSame(state, context.State);
            Assert.AreSame(events, context.Events);
            Assert.AreSame(services, context.Services);
            Assert.AreSame(lamp, context.Poi);
            Assert.AreSame(wall, context.Taxonomy);
            Assert.AreSame(wall.card_settings, context.Settings, "the live settings the Block Library defaults are read from");
            Assert.AreEqual("pt", context.Language);
            Assert.AreEqual("expert", context.Audience, "no visitor given: the framework's default visitor's audience");

            Assert.AreEqual(TableWord(CardStrings.Keys.Close, "pt"), context.Strings.Get(CardStrings.Keys.Close), "the card's words in Portuguese");
            var keep = wall.card_settings.glossary.First(g => g.term == "keep");
            Assert.AreEqual(new WordAt("pt", "expert").Of(keep.definition), context.Glossary.Definition("keep"), "the glossary in Portuguese");
            wall.card_settings.strings.Add(new WordEntry { key = CardStrings.Keys.Close, cells = { new ScopeCell("pt", "Sair") } });
            var again = CardContextBuilder.Build(new BlockBindContext(), lamp, wall, wall.card_settings, "pt", WordKeyChecks.Framework);
            Assert.AreEqual("Sair", again.Strings.Get(CardStrings.Keys.Close), "a wall's own wording wins over the framework's");
        }

        [Test]
        public void AnOldWallWithReduceMotion_StillLoads_TheKeyIgnored_AndTheContextHasNoMotionOfItsOwn()
        {
            var wall = Wall();
            var c = wall.card_settings.container;
            c.open_stop = CardOptions.StopHalf;
            c.peek_next_card = false;
            string json = JsonUtility.ToJson(wall);
            const string Container = "\"container\":{";
            Assert.AreEqual(1, Regex.Matches(json, Regex.Escape(Container)).Count, "precondition: one container in the saved wall");
            string old = json.Replace(Container, Container + "\"reduce_motion\":true,");
            StringAssert.Contains("\"reduce_motion\":true", old, "precondition: the old key is in the text");

            var loaded = JsonUtility.FromJson<WallConfigData>(old);
            Assert.AreEqual(CardOptions.StopHalf, loaded.card_settings.container.open_stop, "the container's other fields load");
            Assert.IsFalse(loaded.card_settings.container.peek_next_card);
            Assert.AreEqual(c.half_max_ratio, loaded.card_settings.container.half_max_ratio);
            Assert.AreEqual(wall.pois.Count, loaded.pois.Count, "and the rest of the wall");
            Assert.IsNull(typeof(CardContainerSettings).GetField("reduce_motion"), "the wall data has no motion switch of the card's own");
            Assert.IsNull(typeof(BlockBindContext).GetField("ReduceMotion"), "nor the card's context");
            var context = CardContextBuilder.Build(new BlockBindContext(), loaded.pois.First(p => p.id == "lamp"), loaded, loaded.card_settings, "en",
                WordKeyChecks.Framework);
            Assert.IsNotNull(context.Settings, "the old wall's card binds");
        }

        [Test]
        public void AnOldWallWithNoCardOnTheWall_StillLoads_ThePanelReadsTheDefaultCells()
        {
            var wall = Wall();
            string json = JsonUtility.ToJson(wall);
            const string Key = "\"on_the_wall\":{";
            int at = json.IndexOf(Key, System.StringComparison.Ordinal);
            Assert.GreaterOrEqual(at, 0, "precondition: the saved wall holds on_the_wall");
            int end = at + Key.Length, depth = 1;
            for (; depth > 0; end++) depth += json[end] == '{' ? 1 : json[end] == '}' ? -1 : 0;
            string old = json.Remove(at, end - at).Replace(",,", ",").Replace("{,", "{").Replace(",}", "}");
            StringAssert.DoesNotContain("on_the_wall", old, "precondition: an old wall, before the card went on the wall");

            var loaded = JsonUtility.FromJson<WallConfigData>(old);
            Assert.IsNotNull(loaded.card_settings.on_the_wall, "the card on the wall reads its defaults");
            Assert.AreEqual(JsonUtility.ToJson(new CardOnTheWall()), JsonUtility.ToJson(loaded.card_settings.on_the_wall), "the default cells (world and line)");
            Assert.AreEqual(wall.pois.Count, loaded.pois.Count, "and the rest of the wall");
            var context = CardContextBuilder.Build(new BlockBindContext(), loaded.pois.First(p => p.id == "lamp"), loaded, loaded.card_settings, "en",
                WordKeyChecks.Framework);
            Assert.IsNotNull(context.Settings, "the old wall's card binds");
        }

        [Test]
        public void Build_WithNoSettings_ReadsTheDefaults()
        {
            var lamp = Wall().pois.First(p => p.id == "lamp");
            var context = CardContextBuilder.Build(null, lamp, null, null, "pt", WordKeyChecks.Framework);
            Assert.IsNotNull(context.Settings, "a missing settings object reads as the defaults");
            Assert.AreEqual("pt", context.At.Lang, "the card's words are read in its language only");
        }

        [Test]
        public void SkipWarning_NamesThePoint_TheBlock_TheReason_AndTheFieldToBlame()
        {
            var block = new BlockInstanceData { key = "block_7", kind = "gallery" };
            Assert.AreEqual("[Card] lamp: block 'block_7' (gallery) not shown: NoCompleteRow 'items'",
                CardContextBuilder.SkipWarning("lamp", new BlockStackBuilder.Skipped(block, BlockStackBuilder.SkipReason.NoCompleteRow, "items")));
            Assert.AreEqual("[Card] lamp: block 'block_7' (gallery) not shown: KindDisabled",
                CardContextBuilder.SkipWarning("lamp", new BlockStackBuilder.Skipped(block, BlockStackBuilder.SkipReason.KindDisabled)));
        }

        [Test]
        public void BothHosts_BuildTheirContextHere_NeverByHand()
        {
            foreach (string path in new[] { FrameworkPaths.Cards + "/PoiCardHost.cs", FrameworkPaths.CardDev + "/CardGalleryHarness.cs" })
            {
                string code = Regex.Replace(File.ReadAllText(path), @"//.*", "");
                StringAssert.Contains("CardContextBuilder.Build(", code, path + " builds its context through CardContextBuilder");
                Assert.IsFalse(Regex.IsMatch(code, @"new\s+CardStrings\s*\(|new\s+CardGlossary\s*\(|FallbackLanguage\s*="),
                    path + " decides no words, glossary or fallback of its own");
            }
        }
    }
}
