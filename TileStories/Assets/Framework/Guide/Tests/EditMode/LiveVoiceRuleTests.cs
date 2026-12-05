using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The live voice's request, cache path, eviction and sentence parts.
    // The live voice's request and cache decided without a network (LiveVoiceRule): Azure's REST endpoint, the SSML in the voice's
    // language with the text escaped, the cache path under the rendered packs' own key with the set in it, the cap's eviction.
    [Category("Guide")]
    public class LiveVoiceRuleTests
    {
        [Test]
        public void TheRequest_AzuresRestVoice_TheSsmlInTheVoicesLanguage_TheTextEscaped()
        {
            Assert.AreEqual("https://westeurope.tts.speech.microsoft.com/cognitiveservices/v1", LiveVoiceRule.Endpoint(" westeurope "));
            string ssml = LiveVoiceRule.Ssml("Fish & chips <3 \"here\"", "pt-PT-DuarteNeural");
            StringAssert.Contains("xml:lang=\"pt-PT\"", ssml);
            StringAssert.Contains("<voice name=\"pt-PT-DuarteNeural\">Fish &amp; chips &lt;3 &quot;here&quot;</voice>", ssml);
            Assert.AreEqual("audio-24khz-48kbitrate-mono-mp3", LiveVoiceRule.OutputFormat);
        }

        [Test]
        public void TheCache_KeysASentenceByThePacksKey_TheSetInItsPath()
        {
            string text = "Kings lived here for centuries.";
            string path = LiveVoiceRule.CachePathOf("C:/dev/", "azure-ryan-duarte", "en", text);
            Assert.AreEqual("C:/dev/voice-live/azure-ryan-duarte/en/" + VoiceLineKey.Key("en", text) + ".mp3", path, "the hash of language + text");
            Assert.AreNotEqual(path, LiveVoiceRule.CachePathOf("C:/dev", "azure-sonia-raquel", "en", text), "another set never replays this voice");
            Assert.AreNotEqual(path, LiveVoiceRule.CachePathOf("C:/dev", "azure-ryan-duarte", "pt", text), "another language, another key");
            StringAssert.DoesNotContain("..", LiveVoiceRule.CachePathOf("C:/dev", "../x", "en", text), "an id never leaves the cache's folder");
        }

        [Test]
        public void OverTheCap_TheFilesUsedLongestAgoGoFirst()
        {
            var files = new List<(string, long, long)> { ("a", 40, 3), ("b", 40, 1), ("c", 40, 2) };
            CollectionAssert.AreEqual(new[] { "b" }, LiveVoiceRule.Evict(files, 80));
            CollectionAssert.AreEqual(new[] { "b", "c" }, LiveVoiceRule.Evict(files, 79));
            CollectionAssert.IsEmpty(LiveVoiceRule.Evict(files, 120), "under the cap: nothing goes");
        }

        [Test]
        public void ALinesParts_AreItsSentences_TheirWordsSumToTheLines()
        {
            string line = "Kings lived here, by the river. Dr. Silva knew it! It fell\u2026 Then it rose.";
            var sentences = SentenceRule.Sentences(line);
            CollectionAssert.AreEqual(new[] { "Kings lived here, by the river.", "Dr. Silva knew it!", "It fell\u2026", "Then it rose." }, sentences,
                "Dr. ends no sentence; an ellipsis does");
            Assert.AreEqual((0, 10), (SentenceRule.SentenceStart(line.Split(' '), 4), SentenceRule.SentenceStart(line.Split(' '), 11)),
                "a word's sentence starts after the last word that closed one (\"it!\")");
            Assert.AreEqual(VoiceLineKey.WordCount(line), LiveVoiceRule.PartWords(sentences).Sum());
        }
    }
}
