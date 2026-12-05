using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // A clip keyed by its text and the reading head (the Guide kit's GuideVoiceLineTests, `_6.10_Guide_Kit`; the Lab's
    // src/services/voice.js fnvKey, voiceKey, recFile, lineSecs and src/guide/readalong.js), on four lines Ryan - Duarte really rendered
    // (voicebench/out/voicesets.js: key, text, word times). The kit's Glides check waits for M2's MotionRule.
    [Category("Services")]
    public class VoiceLineTests
    {
        [Test]
        public void TheKey_IsVoicebenchs_FnvOfLangAndText_WithTheRecipe()
        {
            Assert.AreEqual(LabVoiceLines.Hi().key, VoiceLineKey.Key("en", LabVoiceLines.Hi().text));
            Assert.AreEqual(LabVoiceLines.RoyalHome().key, VoiceLineKey.Key("en", LabVoiceLines.RoyalHome().text));
            Assert.AreEqual(LabVoiceLines.Manuel().key, VoiceLineKey.Key("pt", LabVoiceLines.Manuel().text));
            Assert.AreEqual(LabVoiceLines.Secret().key, VoiceLineKey.Key("en", LabVoiceLines.Secret().text, "secret"));
            Assert.AreEqual("811c9dc5", VoiceLineKey.Fnv1a(""), "FNV-1a's offset basis");
        }

        [Test]
        public void TheKey_TrimsTheText_AChangedWordOrLanguageIsANewKey()
        {
            string t = LabVoiceLines.Hi().text;
            Assert.AreEqual(VoiceLineKey.Key("en", t), VoiceLineKey.Key("en", "  " + t + " "));
            Assert.AreNotEqual(VoiceLineKey.Key("en", t), VoiceLineKey.Key("pt", t));
            Assert.AreNotEqual(VoiceLineKey.Key("en", t), VoiceLineKey.Key("en", t.Replace("palace", "palace!")));
            Assert.AreEqual("azure-ryan-duarte/en/97798edb", VoiceLineKey.AddressOf("azure-ryan-duarte", "en", "97798edb"));
        }

        [Test]
        public void Find_TheRecipesOwnFirst_ElseThePlainOneStandsIn_ElseNone()
        {
            var plain = new VoiceLineEntry { key = VoiceLineKey.Key("en", LabVoiceLines.Secret().text), text = LabVoiceLines.Secret().text };
            var lines = VoiceLineKey.Index(new List<VoiceLineEntry> { LabVoiceLines.Hi(), LabVoiceLines.Secret(), plain });
            var own = VoiceLineKey.Find(lines, "en", LabVoiceLines.Secret().text, "secret");
            Assert.AreEqual(("09691465", false), (own.Entry.key, own.Plain));
            var only = VoiceLineKey.Index(new List<VoiceLineEntry> { plain });
            var stand = VoiceLineKey.Find(only, "en", LabVoiceLines.Secret().text, "secret");
            Assert.AreEqual((plain.key, true), (stand.Entry.key, stand.Plain), "no Secret recording yet: its normal one, said");
            Assert.IsNull(VoiceLineKey.Find(lines, "en", "A line nobody rendered."));
            Assert.IsNull(VoiceLineKey.Find(lines, "pt", LabVoiceLines.Hi().text), "the same words in another language are another clip");
        }

        [Test]
        public void LineSecs_TheReferenceSetsLastWord_ElseItsWordsAt170AMinute_PlusTheGap()
        {
            Assert.AreEqual(9.312 + 0.7, VoiceLineKey.LineSecs(LabVoiceLines.Hi().text, 1, LabVoiceLines.Hi()), 1e-4);
            Assert.AreEqual(9.312 / 1.5 + 0.7, VoiceLineKey.LineSecs(LabVoiceLines.Hi().text, 1.5, LabVoiceLines.Hi()), 1e-4);
            Assert.AreEqual(22 * 60.0 / 170 + 0.7, VoiceLineKey.LineSecs(LabVoiceLines.Hi().text, 1, null), 1e-9, "not rendered: 22 words at 170 a minute");
            Assert.AreEqual(0, VoiceLineKey.LineSecs("", 1, null));
            Assert.AreEqual(60.0 / 170 + 0.7, VoiceLineKey.LinesSecs(new[] { "" }, 1, null), 1e-9, "an empty step still takes one word's time");
        }

        [Test]
        public void ReadAlong_TheWordIsTheLastStarted_20msEarly_EveryPassedWordInOrder()
        {
            var w = LabVoiceLines.Hi().words;
            Assert.AreEqual((-1, 0, 0, 1), (ReadAlongRule.WordAt(w, 0.02), ReadAlongRule.WordAt(w, 0.04), ReadAlongRule.WordAt(w, 1.45), ReadAlongRule.WordAt(w, 1.46)));
            Assert.AreEqual(21, ReadAlongRule.WordAt(w, 99));
            CollectionAssert.AreEqual(new[] { 3, 4, 5 }, ReadAlongRule.Passed(2, 5), "a slow frame never skips a word");
            CollectionAssert.AreEqual(new[] { 5 }, ReadAlongRule.Passed(-1, 5));
            CollectionAssert.AreEqual(new[] { 2 }, ReadAlongRule.Passed(4, 2), "a seek back lights its word");
            Assert.AreEqual(0.0, ReadAlongRule.SeekTime(w, 0));
            Assert.AreEqual(3.188, ReadAlongRule.SeekTime(w, 3), 1e-5, "Previous from word 3: the clip at that word's start");
        }

        [Test]
        public void ReadAlong_WordLengths_Recorded_Timed_Device_AndTheMeasuredPace()
        {
            var w = LabVoiceLines.Hi().words;
            Assert.AreEqual((0.613 - 0.05) * 1000, ReadAlongRule.RecordedWordMs(w, 0, 1), 1e-3);
            Assert.AreEqual((0.613 - 0.05) * 1000 / 2, ReadAlongRule.RecordedWordMs(w, 0, 2), 1e-3);
            Assert.AreEqual(60, ReadAlongRule.RecordedWordMs(new List<float> { 1f, 1.01f }, 0, 1), "never under 60 ms");
            Assert.AreEqual(60000 / 170.0, ReadAlongRule.TimedWordMs(1), 1e-9);
            Assert.AreEqual(6 * (60000 / 170.0 / 6), ReadAlongRule.DeviceWordMs("Hello", 0, 1), 1e-9, "no pace yet: a sixth of a timed word a character");
            Assert.AreEqual(6 * 50, ReadAlongRule.DeviceWordMs("Hello", 50, 1));
            Assert.AreEqual(100, ReadAlongRule.Pace(0, 1000, 10));
            Assert.AreEqual(100 * 0.6 + 50 * 0.4, ReadAlongRule.Pace(100, 500, 10), 1e-9);
            Assert.AreEqual(100, ReadAlongRule.Pace(100, 10, 10), "1 ms a character is no pace");
        }

        [Test]
        public void ReadAlong_NoWordEvents_FollowsTheTimeByCharacters_After1_2S()
        {
            var words = LabVoiceLines.Hi().text.Split(' ').ToList();
            Assert.IsFalse(ReadAlongRule.FollowTheTime(true, false, false, 1.1));
            Assert.IsTrue(ReadAlongRule.FollowTheTime(true, false, false, 1.3));
            Assert.IsFalse(ReadAlongRule.FollowTheTime(true, true, false, 5), "a voice that sends events is followed by them");
            double per = 60000 / 170.0 / 6;
            Assert.AreEqual(0, ReadAlongRule.EstimateWord(words, 3 * per, 1), "\"Hi!\" and its space: 4 characters");
            Assert.AreEqual(1, ReadAlongRule.EstimateWord(words, 5 * per, 1));
            Assert.AreEqual(words.Count - 1, ReadAlongRule.EstimateWord(words, 1e9, 1));
        }

        [Test]
        public void ReadAlong_TheHeadGlidesThroughAWord_AtMost97Percent_OrStepsWordByWord()
        {
            Assert.AreEqual(3.5, ReadAlongRule.Target(3, 50, 100, false, 10), 1e-9);
            Assert.AreEqual(3.97, ReadAlongRule.Target(3, 500, 100, false, 10), 1e-9);
            Assert.AreEqual((0.0, 10.0), (ReadAlongRule.Target(-1, 50, 100, false, 10), ReadAlongRule.Target(3, 50, 100, true, 10)));
            Assert.AreEqual(3 + (3.5 - 3) * (16 / 90.0), ReadAlongRule.Head(3, 3.5, 3, false, 10, true, 16), 1e-9);
            Assert.AreEqual(3.0, ReadAlongRule.Head(2, 3.5, 3, false, 10, true, 1), "never behind its word");
            Assert.AreEqual(4 - 1e-6, ReadAlongRule.Head(0, 3.5, 3, false, 10, false, 16), 1e-9, "Reduce Motion steps word by word");
        }

        // A live clip has no word times (Azure's REST voice): its seconds shared by characters, a mark's pause weighing 4 more; the
        // words alone at 170 a minute
        [Test]
        public void ReadAlong_ALiveClipsTimes_ByCharacters_APausePerMark_TheWordsAloneByTheMinute()
        {
            var t = ReadAlongRule.EstimateTimes(new[] { "Hi", "there,", "Azu." }, 2.3);
            // - weights: Hi 3, there, 7 + 4, Azu. 5 + 4 = 23 characters for 2.3 s: 0.1 s each
            CollectionAssert.AreEqual(new[] { 0, 0.3, 0.3, 1.4, 1.4, 2.3 }, t.Select(x => System.Math.Round(x, 3)).ToArray());
            Assert.AreEqual(1, ReadAlongRule.WordAt(t, 1.0), "the word being said at 1 s: there,");
            CollectionAssert.IsEmpty(ReadAlongRule.EstimateTimes(new string[0], 3));
            var w = ReadAlongRule.TimedTimes(3);
            Assert.AreEqual(6, w.Count);
            Assert.AreEqual(3 * 60.0 / VoiceLineKey.WordsPerMinute, w[5], 1e-5, "the third word ends at three words' time");
        }
    }

    // Four lines of the voice set azure-ryan-duarte, as voicebench rendered them (key, text, word times; the Guide kit's
    // LabGuideFixture lines): the voice tests' one home
    public static class LabVoiceLines
    {
        public const string Set = "azure-ryan-duarte";

        // The palace tour's first step, Fun, in English: the clip M1's voiced tour step plays
        public static VoiceLineEntry Hi() => E("97798edb", "Hi! I'm Azu. Kings and queens lived right here, by the river, for a very long time. Want to see their palace?",
            0.05f, 0.613f, 1.475f, 1.725f, 1.738f, 2.325f, 3.188f, 3.538f, 3.55f, 3.625f, 3.638f, 4.062f, 4.075f, 4.325f, 4.338f, 4.562f, 4.575f, 4.9f, 5.05f, 5.188f, 5.2f,
            5.312f, 5.325f, 5.663f, 5.862f, 5.975f, 5.987f, 6.037f, 6.05f, 6.362f, 6.375f, 6.638f, 6.65f, 7.125f, 7.987f, 8.225f, 8.238f, 8.312f, 8.325f, 8.537f, 8.55f, 8.725f, 8.738f, 9.312f);

        public static VoiceLineEntry RoyalHome() => E("35125365", "It was the royal home for about two hundred and fifty years, until it was lost on the first of November, 1755.",
            0.05f, 0.225f, 0.237f, 0.375f, 0.388f, 0.475f, 0.487f, 0.812f, 0.825f, 1.087f, 1.1f, 1.225f, 1.238f, 1.562f, 1.575f, 1.762f, 1.775f, 2.05f, 2.062f, 2.15f, 2.163f,
            2.488f, 2.5f, 3.013f, 3.212f, 3.438f, 3.45f, 3.525f, 3.538f, 3.675f, 3.688f, 4.037f, 4.05f, 4.125f, 4.138f, 4.2f, 4.213f, 4.55f, 4.562f, 4.65f, 4.662f, 5.2f, 5.425f, 6.85f);

        // A Portuguese line
        public static VoiceLineEntry Manuel() => E("ce14583a", "Foi D. Manuel I, por volta de 1500.", 0.05f, 0.237f, 0.3f, 1.163f, 0.3f, 1.163f, 0.3f, 1.163f, 1.337f, 1.438f, 1.475f, 1.738f, 1.775f, 1.825f, 1.837f, 2.55f);

        // A Secret line (recipe "secret"); its plain twin is not rendered in the set
        public static VoiceLineEntry Secret()
        {
            var e = E("09691465", "It is in the square by the river, just above the three walkers.", 0.05f, 0.25f, 0.263f, 0.363f, 0.375f, 0.45f, 0.463f, 0.537f, 0.55f, 0.888f, 0.9f, 1.087f, 1.1f, 1.213f, 1.225f, 1.562f, 1.725f, 1.925f, 1.938f, 2.2f, 2.212f, 2.3f, 2.312f, 2.6f, 2.612f, 3.237f);
            e.recipe = "secret";
            return e;
        }

        private static VoiceLineEntry E(string key, string text, params float[] words) => new VoiceLineEntry { key = key, text = text, words = words.ToList() };
    }
}
