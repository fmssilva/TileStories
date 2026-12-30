using System.Linq;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // TimeRows (md-03, 04; MD-73, 97, 288): the time kinds' row as the screen shows it -- 1x (gone with Speeds Off), -10, the main key,
    // +10, then CC on a video with captions and Words (never CC) on an audio with a transcript; none for the other kinds; Build makes one
    // button per key, found by its id; a pill's check shows while it is on.
    [Category("Media")]
    public class TimeRowsTests
    {
        private WordTable _before;

        [SetUp]
        public void Words()
        {
            _before = AppWords.Table;
            AppWords.Use(new WordTable(null, WordFileSet.Load().Read()));
        }

        [TearDown]
        public void PutBack() => AppWords.Use(_before);

        private static string Row(MediaRecord r, string speeds = "narration") =>
            string.Join(" ", TimeRows.Keys(r, speeds, 1f).Select(k => k.Pill ? k.Words : k.Icon));

        [Test]
        public void AVideoSaysCC_AnAudioSaysWords_AndOnlyWithATranscript()
        {
            Assert.AreEqual("1x back10 play fwd10 CC", Row(new MediaRecord { kind = MediaRecordKinds.Video, transcript = "v.vtt" }));
            Assert.AreEqual("1x back10 play fwd10 Words", Row(new MediaRecord { kind = MediaRecordKinds.Audio, transcript = "a.vtt" }), "MD-288: never CC on an audio");
            Assert.AreEqual("1x back10 play fwd10", Row(new MediaRecord { kind = MediaRecordKinds.Audio }), "no transcript, no Words");
            Assert.AreEqual("back10 play fwd10 CC", Row(new MediaRecord { kind = MediaRecordKinds.Video, transcript = "v.vtt" }, "off"), "Speeds Off: no 1x");
            Assert.IsEmpty(TimeRows.Keys(new MediaRecord { kind = MediaRecordKinds.Picture }, "narration", 1f), "a picture's row is not a time row");
            Assert.IsEmpty(TimeRows.Keys(new MediaRecord { kind = MediaRecordKinds.Animation }, "narration", 1f), "the animation's row is AnimationOverlay's");
            Assert.AreEqual(1, TimeRows.Keys(new MediaRecord { kind = MediaRecordKinds.Video }, "narration", 1f).Count(k => k.Main), "one main key: play");
        }

        [Test]
        public void Build_MakesOneButtonPerKey_FoundById_AndAPillShowsItsCheckWhileOn()
        {
            var row = new VisualElement();
            var keys = TimeRows.Keys(new MediaRecord { kind = MediaRecordKinds.Video, transcript = "v.vtt" }, "narration", 1.25f);
            var made = TimeRows.Build(row, keys, _ => { });
            Assert.AreEqual(5, row.childCount);
            Assert.AreEqual("1.25x", ((TsButton)made[KindCommandsRule.Speed]).Words, "1x shows the speed now");
            CollectionAssert.AreEqual(new[] { "speed", "back_10", "play", "forward_10", "captions" }, made.Keys.ToArray(), "each button found by its id");
            Assert.AreEqual("key-forward_10", made[KindCommandsRule.Forward10].name, "named for the real taps (MediaItemTimeSceneTests)");
            var cc = (TsButton)made[KindCommandsRule.Captions];
            TimeRows.ShowOn(cc, false);
            Assert.IsFalse(cc.Checked, "off: no check");
            TimeRows.ShowOn(cc, true);
            Assert.IsTrue(cc.Checked, "on: the kit's Checked form (MD-594/607)");
            Assert.AreEqual(TsButton.SecondaryAct, cc.Act, "on: the same secondary act, the kit's checked state shows it (no kind swap)");
            Assert.IsTrue(cc.ClassListContains("ts-btn--checked"), "on: the chosen look (md-03)");
            TimeRows.ShowOn(cc, true);
            Assert.Less(cc.IndexOf(cc.Q<TsIcon>("check")), cc.IndexOf(cc.Q(className: "ts-btn__words")), "shown every tick, the check stays before the words (md-04's Words)");
            TimeRows.ShowOn(cc, false);
            Assert.IsFalse(cc.ClassListContains("ts-btn--checked"), "off again: the glass pill");
        }
    }
}
