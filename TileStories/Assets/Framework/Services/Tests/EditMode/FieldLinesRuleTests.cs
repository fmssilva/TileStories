// The text field's lines rule: 1 to 3 lines, its height, the short words, when Send shows and when Return sends.
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // DC-93, DC-104: the field grows with its words from 1 line up to 3 (then scrolls), never under its touch target; the short words
    // when the long ones don't fit; Send shows only with words; Enter is a new line, only Ctrl/Cmd+Enter sends.
    [Category("Services")]
    public class FieldLinesRuleTests
    {
        private const float Line = 20f;

        [TestCase(0f, 1)]
        [TestCase(20f, 1)]
        [TestCase(24f, 1)]
        [TestCase(40f, 2)]
        [TestCase(60f, 3)]
        [TestCase(200f, 3)]
        public void Lines_OneUpToThree(float contentPx, int lines) => Assert.AreEqual(lines, FieldLinesRule.Lines(contentPx, Line));

        [Test]
        public void Lines_OneMax_StaysOne() => Assert.AreEqual(1, FieldLinesRule.Lines(200f, Line, FieldLinesRule.One));

        [Test]
        public void Height_NeverUnderTheTarget_GrowsWithLines()
        {
            Assert.AreEqual(44f, FieldLinesRule.Height(1, Line, 44f, 8f), 1e-4f, "one line: the touch target");
            Assert.AreEqual(76f, FieldLinesRule.Height(3, Line, 44f, 8f), 1e-4f, "three lines + padding");
        }

        [Test]
        public void ShortWords_OnlyWhenTheLongDontFit_AndThereAreShort()
        {
            Assert.IsTrue(FieldLinesRule.UseShort(300f, 200f, true));
            Assert.IsFalse(FieldLinesRule.UseShort(180f, 200f, true), "fits: the long words");
            Assert.IsFalse(FieldLinesRule.UseShort(300f, 200f, false), "no short words: the long ones");
            Assert.IsFalse(FieldLinesRule.UseShort(300f, 0f, true), "not laid out yet: the long words");
        }

        [Test]
        public void Send_ShownWithWords_ReturnSendsOnlyWithCtrlOrCmd()
        {
            Assert.IsFalse(FieldLinesRule.SendShown(""));
            Assert.IsFalse(FieldLinesRule.SendShown("  \n "), "blank: the mic");
            Assert.IsTrue(FieldLinesRule.SendShown("who?"));
            Assert.IsFalse(FieldLinesRule.ReturnSends(false, false, "who?"), "Enter: a new line");
            Assert.IsTrue(FieldLinesRule.ReturnSends(true, false, "who?"), "Ctrl+Enter sends");
            Assert.IsTrue(FieldLinesRule.ReturnSends(false, true, "who?"), "Cmd+Enter sends");
            Assert.IsFalse(FieldLinesRule.ReturnSends(true, false, " "), "nothing to send");
        }
    }
}
