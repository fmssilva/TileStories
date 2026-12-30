using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine;
using Mode = TileStories.Services.ReadAlongBandRule.Mode;

namespace TileStories.Editor.Tests
{
    // ReadAlongBandRule (DC-175, LY2-07): one continuous band per line from the tail's start to the head (spaces lit), the tail fading
    // over Trail words, the head word lit with its underline gliding from the word before, the tail kept on the line above at a break,
    // and the dark styles' weaker head that keeps the lit word at 4.5:1.
    [Category("Services")]
    public class ReadAlongBandRuleTests
    {
        private const float W = 40, Gap = 10, H = 20, LineY = 24;

        // Two lines of five 40 px words, 10 px apart (words 0-4 on y 0, 5-9 on y 24)
        private static List<Rect> TwoLines()
        {
            var o = new List<Rect>();
            for (int i = 0; i < 10; i++) o.Add(new Rect((i % 5) * (W + Gap), i < 5 ? 0 : LineY, W, H));
            return o;
        }

        private static ReadAlongBandRule.Paint Comet(double head, int trail = 6, bool glide = true, bool dark = false) =>
            ReadAlongBandRule.Of(TwoLines(), head, Mode.Comet, trail, glide, ReadAlongBandRule.For(dark ? "dark" : "light"));

        [Test]
        public void OneLine_OneBand_FromTheTailsStartToTheHead_SpacesLitToo()
        {
            var p = Comet(3.0, trail: 2, glide: false);
            Assert.AreEqual(1, p.Bands.Count, "one band, never one per word");
            var b = p.Bands[0];
            Assert.AreEqual(1 * (W + Gap), b.X0, 0.01f, "the tail starts 2 words back (word 1)");
            Assert.AreEqual(3 * (W + Gap), b.X1, 0.01f, "and runs to the head word's start");
            Assert.AreEqual(0f, b.Y);
            Assert.AreEqual(H, b.H);
            // the gaps between words are inside the band: no holes
            Assert.Less(b.X0, W + Gap + W);
            Assert.Greater(b.X1, 2 * (W + Gap));
            Assert.AreEqual(new Rect(3 * (W + Gap), 0, W, H), p.Head.Value, "the head on word 3, whole (its glide is over)");
            Assert.AreEqual(3, p.HeadWord);
        }

        [Test]
        public void TheTail_FadesFromZeroAtItsEnd_ToTheTailsStrongestAtTheHead()
        {
            var b = Comet(4.0, trail: 4, glide: false).Bands.Single();
            Assert.AreEqual(0f, b.AlphaFrom, 1e-4f, "0 at the tail's end");
            Assert.AreEqual(ReadAlongBandRule.Light.TailAlpha, b.AlphaTo, 1e-4f, "34 % next to the head");
            Assert.AreEqual(0.34f, ReadAlongBandRule.Light.TailAlpha, "DC-175: tail at most 34 %");
            Assert.AreEqual(ReadAlongBandRule.MaxStops, b.Stops.Count);
            for (int i = 1; i < b.Stops.Count; i++)
            {
                Assert.Greater(b.Stops[i].x, b.Stops[i - 1].x, "stops left to right");
                Assert.GreaterOrEqual(b.Stops[i].y, b.Stops[i - 1].y, "the light never drops toward the head");
            }
        }

        [Test]
        public void ALineBreak_KeepsTheTailAtTheEndOfTheLineAbove_AndTheHeadStartsAtTheNextLinesStart()
        {
            var p = Comet(5.0, trail: 6, glide: true);
            Assert.AreEqual(1, p.Bands.Count, "only the line above has tail: nothing before the head on its own line");
            var above = p.Bands[0];
            Assert.AreEqual(0f, above.Y, "the tail stays on line 1");
            Assert.AreEqual(4 * (W + Gap) + W, above.X1, 0.01f, "to the end of line 1's last word");
            Assert.AreEqual(ReadAlongBandRule.Light.TailAlpha, above.AlphaTo, 0.01f, "its strongest at the line's end, by the head");
            var head = p.Head.Value;
            Assert.AreEqual(LineY, head.y, "the head on line 2, never between the lines (no diagonal)");
            Assert.AreEqual(0f, head.x, "from the line's start");
            Assert.AreEqual(ReadAlongBandRule.Sliver, head.width, 0.01f, "a sliver that grows into the word");

            var later = Comet(7.0, trail: 6);
            Assert.AreEqual(2, later.Bands.Count, "two lines, two bands");
            CollectionAssert.AreEqual(new[] { 0f, LineY }, later.Bands.Select(b => b.Y), "each band on its own line");
            Assert.AreEqual(0f, later.Bands[1].X0, "line 2's band from its start");
            Assert.AreEqual(later.Bands[0].AlphaTo, later.Bands[1].AlphaFrom, 0.02f, "the light runs on across the break");
        }

        [TestCase(2)]
        [TestCase(6)]
        [TestCase(14)]
        public void TheTrail_CoversTrailWordsBehindTheHead(int trail)
        {
            var words = new List<Rect>();
            for (int i = 0; i < 20; i++) words.Add(new Rect(i * (W + Gap), 0, W, H));
            var b = ReadAlongBandRule.Of(words, 16.0, Mode.Comet, trail, false, ReadAlongBandRule.Light).Bands.Single();
            Assert.AreEqual((16 - trail) * (W + Gap), b.X0, 0.01f, trail + " words back");
            Assert.AreEqual(16 * (W + Gap), b.X1, 0.01f);
        }

        [Test]
        public void TheTrail_IsKeptInItsRange()
        {
            var words = new List<Rect>();
            for (int i = 0; i < 30; i++) words.Add(new Rect(i * (W + Gap), 0, W, H));
            Assert.AreEqual(14 * (W + Gap), ReadAlongBandRule.Of(words, 16, Mode.Comet, 1, false, ReadAlongBandRule.Light).Bands.Single().X0, 0.01f, "under 2 -> 2");
            Assert.AreEqual(6 * (W + Gap), ReadAlongBandRule.Of(words, 20, Mode.Comet, 40, false, ReadAlongBandRule.Light).Bands.Single().X0, 0.01f, "over 14 -> 14");
        }

        [Test]
        public void TheHead_GlidesFromTheWordBefore_AndHeadShareCapStaysOnItsWord()
        {
            var start = Comet(3.0).Head.Value;
            Assert.AreEqual(new Rect(2 * (W + Gap), 0, W, H), start, "at the word's start the light is still on the word before");
            var mid = Comet(3.0 + ReadAlongBandRule.GlideShare / 2).Head.Value;
            Assert.AreEqual(2.5f * (W + Gap), mid.x, 0.01f, "half way through the glide: half way between the words (in-out cubic at 0.5)");
            var cap = Comet(3.0 + ReadAlongRule.MaxShare);
            Assert.AreEqual(new Rect(3 * (W + Gap), 0, W, H), cap.Head.Value, "the head's .97 cap: on word 3, never into word 4");
            Assert.AreEqual(3, cap.HeadWord);
            Assert.AreEqual(cap.Head.Value.xMin, cap.UnderlineX0, "the underline at the head's foot");
            Assert.AreEqual(cap.Head.Value.xMax, cap.UnderlineX1);
            Assert.AreEqual(H, cap.UnderlineY);
            foreach (var b in Comet(3.3).Bands) Assert.LessOrEqual(b.X1, Comet(3.3).Head.Value.xMin + 0.01f, "the band stops where the head starts: no double light");
        }

        [Test]
        public void NoGlide_ReduceMotion_IsWordByWord_AndTheTailStays()
        {
            var p = Comet(3.0, glide: false);
            Assert.AreEqual(new Rect(3 * (W + Gap), 0, W, H), p.Head.Value, "on the word at once");
            Assert.AreEqual(1, p.Bands.Count, "the tail stays");
        }

        [Test]
        public void TheLineSaid_HasNoHead_AndTheTailEndsAtTheLastWord()
        {
            var p = Comet(10);
            Assert.IsNull(p.Head);
            Assert.IsFalse(p.HasUnderline);
            Assert.AreEqual(4 * (W + Gap) + W, p.Bands.Last().X1, 0.01f);
            Assert.AreEqual(LineY, p.Bands.Last().Y);
        }

        [Test]
        public void TheOtherStyles_Fill_Sentence_Word()
        {
            var look = ReadAlongBandRule.Light;
            var fill = ReadAlongBandRule.Of(TwoLines(), 7.0, Mode.Fill, 6, false, look);
            Assert.AreEqual(2, fill.Bands.Count, "Fill: every word said, line by line");
            Assert.AreEqual(0f, fill.Bands[0].X0);
            Assert.IsTrue(fill.Bands.All(b => b.Stops.All(s => Mathf.Approximately(s.y, look.TailAlpha))), "flat");

            Assert.IsEmpty(ReadAlongBandRule.Of(TwoLines(), 7.0, Mode.Word, 6, false, look).Bands, "Word: the head alone");

            var words = new[] { "One", "two", "three.", "Four", "five", "six", "seven.", "Eight", "nine", "ten" };
            var ends = ReadAlongBandRule.SentenceEnds(words);
            CollectionAssert.AreEqual(new[] { 2, 6 }, Enumerable.Range(0, 10).Where(i => ends[i]));
            var s = ReadAlongBandRule.Of(TwoLines(), 4.0, Mode.Sentence, 6, false, look, ends);
            Assert.AreEqual(3 * (W + Gap), s.Bands.Where(b => b.Y == 0).Min(b => b.X0), 0.01f, "the sentence starts at word 3");
            Assert.IsTrue(s.Bands.Any(b => b.Y == LineY && Mathf.Approximately(b.X1, W + Gap + W)), "and runs past the head to word 6 on line 2");
            Assert.IsTrue(s.Bands.All(b => b.Stops.All(x => Mathf.Approximately(x.y, look.TailAlpha * ReadAlongBandRule.SentenceShare))));
        }

        [Test]
        public void NoWords_PaintNothing()
        {
            var p = ReadAlongBandRule.Of(new List<Rect>(), 0, Mode.Comet, 6, true, ReadAlongBandRule.Light);
            Assert.IsEmpty(p.Bands);
            Assert.IsNull(p.Head);
        }

        // LY2-07: the theme's dark inks over the head's gold on the dark surfaces (Theme.default.uss; the wall's gold --ts-wall-mark,
        // DC-101: pure gold in the dark). At 46 % the lit word fell under 4.5:1 (LY2 measured 3.3-4.0); the dark head keeps it over.
        [TestCase(217, 209, 195, 38, 35, 31, TestName = "PremiumDark_Ink2")]
        [TestCase(246, 241, 232, 38, 35, 31, TestName = "PremiumDark_Ink")]
        [TestCase(220, 214, 245, 38, 48, 112, TestName = "PlayfulDark_Ink2")]
        [TestCase(255, 248, 236, 38, 48, 112, TestName = "PlayfulDark_Ink")]
        public void Dark_TheHeadsGold_KeepsTheLitWordAt45(int ir, int ig, int ib, int sr, int sg, int sb)
        {
            Color ink = new Color32((byte)ir, (byte)ig, (byte)ib, 255), surface = new Color32((byte)sr, (byte)sg, (byte)sb, 255);
            Color gold = new Color32(242, 181, 68, 255);
            float Under(float a) => UIAccessibility.ContrastRatio(ink, Color.Lerp(surface, gold, a));
            Assert.Less(ReadAlongBandRule.Dark.HeadAlpha, ReadAlongBandRule.Light.HeadAlpha, "the dark head is weaker");
            Assert.AreEqual(0.28f, ReadAlongBandRule.Dark.HeadAlpha, "LY2-07 ~28 %");
            Assert.GreaterOrEqual(Under(ReadAlongBandRule.Dark.HeadAlpha), 4.5f, "the lit word at >= 4.5:1");
            Assert.AreEqual(ReadAlongBandRule.Light.TailAlpha, ReadAlongBandRule.Dark.TailAlpha, "the tail is the same");
            Assert.AreEqual(ReadAlongBandRule.Dark.HeadAlpha, Comet(3.0, dark: true).HeadAlpha, "the look reaches the paint");
            Assert.AreEqual(0.46f, Comet(3.0, dark: false).HeadAlpha, "DC-175: 46 % in the light styles");
        }

        [Test]
        public void Dark_TheLightStylesHead_WouldFailThere()
        {
            // why the parameter exists: Premium dark's second ink under the 46 % head
            Color ink = new Color32(217, 209, 195, 255), surface = new Color32(38, 35, 31, 255), gold = new Color32(242, 181, 68, 255);
            Assert.Less(UIAccessibility.ContrastRatio(ink, Color.Lerp(surface, gold, ReadAlongBandRule.Light.HeadAlpha)), 4.5f);
        }
    }
}
