using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // A clip keyed by its text (src/services/voice.js fnvKey, voiceKey, recFile, lineSecs; voicebench/out/voicesets.js keys) and the
    // reading head (src/guide/readalong.js, voice.js recPlay)
    public class GuideVoiceLineTests
    {
        [Test]
        public void TheKey_IsVoicebenchs_FnvOfLangAndText_WithTheRecipe()
        {
            Assert.AreEqual(LabGuideFixture.Hi().key, VoiceLineKey.Key("en", LabGuideFixture.Hi().text));
            Assert.AreEqual(LabGuideFixture.RoyalHome().key, VoiceLineKey.Key("en", LabGuideFixture.RoyalHome().text));
            Assert.AreEqual(LabGuideFixture.Manuel().key, VoiceLineKey.Key("pt", LabGuideFixture.Manuel().text));
            Assert.AreEqual(LabGuideFixture.Secret().key, VoiceLineKey.Key("en", LabGuideFixture.Secret().text, "secret"));
            Assert.AreEqual("811c9dc5", VoiceLineKey.Fnv1a(""), "FNV-1a's offset basis");
        }

        [Test]
        public void TheKey_TrimsTheText_AChangedWordOrLanguageIsANewKey()
        {
            string t = LabGuideFixture.Hi().text;
            Assert.AreEqual(VoiceLineKey.Key("en", t), VoiceLineKey.Key("en", "  " + t + " "));
            Assert.AreNotEqual(VoiceLineKey.Key("en", t), VoiceLineKey.Key("pt", t));
            Assert.AreNotEqual(VoiceLineKey.Key("en", t), VoiceLineKey.Key("en", t.Replace("palace", "palace!")));
            Assert.AreEqual("azure-ryan-duarte/en/97798edb", VoiceLineKey.AddressOf("azure-ryan-duarte", "en", "97798edb"));
        }

        [Test]
        public void Find_TheRecipesOwnFirst_ElseThePlainOneStandsIn_ElseNone()
        {
            var plain = new VoiceLineEntry { key = VoiceLineKey.Key("en", LabGuideFixture.Secret().text), text = LabGuideFixture.Secret().text };
            var lines = VoiceLineKey.Index(new VoiceSetManifest { lines = new List<VoiceLineEntry> { LabGuideFixture.Hi(), LabGuideFixture.Secret(), plain } }.lines);
            var own = VoiceLineKey.Find(lines, "en", LabGuideFixture.Secret().text, "secret");
            Assert.AreEqual(("09691465", false), (own.Entry.key, own.Plain));
            var only = VoiceLineKey.Index(new List<VoiceLineEntry> { plain });
            var stand = VoiceLineKey.Find(only, "en", LabGuideFixture.Secret().text, "secret");
            Assert.AreEqual((plain.key, true), (stand.Entry.key, stand.Plain), "no Secret recording yet: its normal one, said");
            Assert.IsNull(VoiceLineKey.Find(lines, "en", "A line nobody rendered."));
            Assert.IsNull(VoiceLineKey.Find(lines, "pt", LabGuideFixture.Hi().text), "the same words in another language are another clip");
        }

        [Test]
        public void LineSecs_TheReferenceSetsLastWord_ElseItsWordsAt170AMinute_PlusTheGap()
        {
            Assert.AreEqual(9.312 + 0.7, VoiceLineKey.LineSecs(LabGuideFixture.Hi().text, 1, LabGuideFixture.Hi()), 1e-4);
            Assert.AreEqual(9.312 / 1.5 + 0.7, VoiceLineKey.LineSecs(LabGuideFixture.Hi().text, 1.5, LabGuideFixture.Hi()), 1e-4);
            Assert.AreEqual(22 * 60.0 / 170 + 0.7, VoiceLineKey.LineSecs(LabGuideFixture.Hi().text, 1, null), 1e-9, "not rendered: 22 words at 170 a minute");
            Assert.AreEqual(0, VoiceLineKey.LineSecs("", 1, null));
            Assert.AreEqual(60.0 / 170 + 0.7, VoiceLineKey.LinesSecs(new[] { "" }, 1, null), 1e-9, "an empty step still takes one word's time");
        }

        [Test]
        public void ReadAlong_TheWordIsTheLastStarted_20msEarly_EveryPassedWordInOrder()
        {
            var w = LabGuideFixture.Hi().words;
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
            var w = LabGuideFixture.Hi().words;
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
            var words = LabGuideFixture.Hi().text.Split(' ').ToList();
            Assert.IsFalse(ReadAlongRule.FollowTheTime(true, false, false, 1.1));
            Assert.IsTrue(ReadAlongRule.FollowTheTime(true, false, false, 1.3));
            Assert.IsFalse(ReadAlongRule.FollowTheTime(true, true, false, 5), "a voice that sends events is followed by them");
            double per = 60000 / 170.0 / 6;
            Assert.AreEqual(0, ReadAlongRule.EstimateWord(words, 3 * per, 1), "\"Hi!\" and its space: 4 characters");
            Assert.AreEqual(1, ReadAlongRule.EstimateWord(words, 5 * per, 1));
            Assert.AreEqual(words.Count - 1, ReadAlongRule.EstimateWord(words, 1e9, 1));
        }

        [Test]
        public void ReadAlong_TheHeadGlidesThroughAWord_AtMost97Percent_OnlyWhenFollowTheVoicePlays()
        {
            Assert.AreEqual(3.5, ReadAlongRule.Target(3, 50, 100, false, 10), 1e-9);
            Assert.AreEqual(3.97, ReadAlongRule.Target(3, 500, 100, false, 10), 1e-9);
            Assert.AreEqual((0.0, 10.0), (ReadAlongRule.Target(-1, 50, 100, false, 10), ReadAlongRule.Target(3, 50, 100, true, 10)));
            Assert.AreEqual(3 + (3.5 - 3) * (16 / 90.0), ReadAlongRule.Head(3, 3.5, 3, false, 10, true, 16), 1e-9);
            Assert.AreEqual(3.0, ReadAlongRule.Head(2, 3.5, 3, false, 10, true, 1), "never behind its word");
            Assert.AreEqual(4 - 1e-6, ReadAlongRule.Head(0, 3.5, 3, false, 10, false, 16), 1e-9, "Reduce Motion steps word by word");
            var follow = MotionRule.For(MotionPick.Phone, MotionLevel.Follow, false);
            var calm = MotionRule.For(MotionPick.Phone, MotionLevel.Calm, false);
            var reduce = MotionRule.For(MotionPick.Reduced, MotionLevel.Follow, false);
            Assert.AreEqual((true, true, false, false), (ReadAlongRule.Glides(true, follow, ReducedTransition.Cut), ReadAlongRule.Glides(true, calm, ReducedTransition.Cut),
                ReadAlongRule.Glides(true, reduce, ReducedTransition.Cut), ReadAlongRule.Glides(false, follow, ReducedTransition.Cut)));
        }
    }
}
