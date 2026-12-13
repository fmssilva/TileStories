using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // SegmentBarRule (MD-97, 231, 343, 557, 561): one segment per chapter, a 3 pt gap, the current one taller and filled as far as played; no
    // chapters = one whole segment; a zero length = no bar; chapters past the length cut; a late first chapter opens with an unnamed segment;
    // names all or none; a touch in a gap goes to the nearer segment; the label shows the touched chapter for 1 s, else "0:21 / 0:55".
    [Category("Media")]
    public class SegmentBarRuleTests
    {
        private static IReadOnlyList<ChapterRule.Chapter> Chapters(float length, params (float At, string Name)[] chapters) =>
            ChapterRule.From(new List<(float At, string Label)>(chapters), length);

        // The brief's video: 55 s, The square 0 · The palace 21 · 1755 40
        private static IReadOnlyList<ChapterRule.Chapter> Video() => Chapters(55f, (0f, "The square"), (21f, "The palace"), (40f, "1755"));

        [Test]
        public void ThreeChapters_At300pt_AreThreeSegmentsByLength_ThreePointGaps_TheSecondCurrentAt25s()
        {
            var s = SegmentBarRule.Layout(Video(), 55f, 300f, 3f, 25f);
            Assert.AreEqual(3, s.Count);
            Assert.AreEqual(112.25f, s[0].Width, 0.01f);
            Assert.AreEqual(101.56f, s[1].Width, 0.01f);
            Assert.AreEqual(80.18f, s[2].Width, 0.01f);
            Assert.AreEqual(0f, s[0].X);
            Assert.AreEqual(s[0].Width + 3f, s[1].X, 0.001f);
            Assert.AreEqual(300f, s[2].X + s[2].Width, 0.01f, "the bar fills its width");
            Assert.AreEqual((false, true, false), (s[0].Current, s[1].Current, s[2].Current));
            Assert.AreEqual(1f, s[0].Fill);
            Assert.AreEqual(4f / 19f, s[1].Fill, 0.0001f, "played up to 25 s");
            Assert.AreEqual(0f, s[2].Fill);
            Assert.AreEqual(("2 The palace", 2), (s[1].Caption, s[1].Index), "numbered as the screen writes them");
        }

        [Test]
        public void NoChapters_IsOneWholeSegment_AZeroLengthHasNoBar_AndChaptersPastTheLengthAreCut()
        {
            var one = SegmentBarRule.Layout(Chapters(55f), 55f, 300f);
            Assert.AreEqual(1, one.Count);
            Assert.AreEqual((0f, 300f, "", true), (one[0].X, one[0].Width, one[0].Caption, one[0].Current));
            Assert.IsEmpty(SegmentBarRule.Layout(Video(), 0f, 300f), "no length: the bar hides");
            Assert.IsEmpty(SegmentBarRule.Layout(Video(), 55f, 0f), "no width: nothing to draw");
            var cut = SegmentBarRule.Layout(Chapters(30f, (0f, "A"), (21f, "B"), (40f, "C")), 30f, 300f);
            Assert.AreEqual(2, cut.Count, "the chapter at 40 s is past a 30 s clip");
        }

        [Test]
        public void ALateFirstChapter_OpensWithAnUnnamedSegment()
        {
            var s = SegmentBarRule.Layout(Chapters(60f, (15f, "The tower"), (45f, "The bells")), 60f, 303f, 3f, 5f);
            Assert.AreEqual(3, s.Count);
            Assert.AreEqual((0, "", true), (s[0].Index, s[0].Caption, s[0].Current), "0-15 s belongs to no chapter");
            Assert.AreEqual(74.25f, s[0].Width, 0.01f, "(303 - 6) x 15/60");
            Assert.AreEqual(1, s[1].Index);
        }

        [Test]
        public void Names_ShowOnlyWhenEveryOneFits()
        {
            var s = SegmentBarRule.Layout(Video(), 55f, 300f);
            Assert.IsTrue(SegmentBarRule.NamesFit(s, text => 60f), "every caption under its segment's width");
            Assert.IsFalse(SegmentBarRule.NamesFit(s, text => text.Length * 9f), "'2 The palace' (108 pt) does not fit 101.6: none show");
            Assert.IsFalse(SegmentBarRule.NamesFit(SegmentBarRule.Layout(Chapters(55f), 55f, 300f), text => 1f), "no chapters: no names");
        }

        [Test]
        public void ATouch_GivesItsChapterAndTime_AGapGoesToTheNearerSegment_AndTheKnobSitsAtTheTime()
        {
            var s = SegmentBarRule.Layout(Video(), 55f, 300f);
            var (chapter, time) = SegmentBarRule.Hit(s, s[1].X + s[1].Width / 2f, 55f);
            Assert.AreEqual(2, chapter);
            Assert.AreEqual(30.5f, time, 0.01f, "the middle of 21-40 s");
            Assert.AreEqual(1, SegmentBarRule.Hit(s, s[0].Width + 1f, 55f).chapter, "1 pt into the gap: the left one is nearer");
            Assert.AreEqual(2, SegmentBarRule.Hit(s, s[1].X - 1f, 55f).chapter, "1 pt before the second: the second");
            Assert.AreEqual((1, 0f), SegmentBarRule.Hit(s, -20f, 55f), "left of the bar = the start");
            Assert.AreEqual((3, 55f), SegmentBarRule.Hit(s, 400f, 55f), "right of the bar = the end");
            Assert.AreEqual(-1, SegmentBarRule.Hit(new List<SegmentBarRule.Segment>(), 10f, 55f).chapter);
            Assert.AreEqual(s[1].X, SegmentBarRule.XAt(s, 21f), 0.001f);
            Assert.AreEqual(300f, SegmentBarRule.XAt(s, 55f), 0.01f);
        }

        [Test]
        public void TheLabel_ShowsTheTouchedChapterForOneSecond_ElseTheTimes()
        {
            Assert.AreEqual("0:21 / 0:55", SegmentBarRule.Label(21.7f, 55f, "", 0f));
            Assert.AreEqual("The palace", SegmentBarRule.Label(21f, 55f, "The palace", 0.9f));
            Assert.AreEqual("0:21 / 0:55", SegmentBarRule.Label(21f, 55f, "The palace", 1f), "1 s later: the times again");
            Assert.AreEqual("1:02:03 / 2:00:00", SegmentBarRule.Label(3723f, 7200f, null, 0f));
        }
    }
}
