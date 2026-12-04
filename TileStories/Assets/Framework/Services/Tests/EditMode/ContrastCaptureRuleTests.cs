using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TileStories.DevTools;

namespace TileStories.Tests
{
    // The contrast capture's measure on painted crops: worst, p5, the per-letter rule.
    // The contrast capture's measure (T4 tablet session; the per-letter rule decided 2026-12-04: each letter >= 95 % of its stroke pixels
    // at 4.5:1, none under 3:1) on painted crops: a "behind" crop (the text hidden) and a "shown" crop (the text drawn), as the tablet's
    // two read-backs give them.
    [Category("Services")]
    public class ContrastCaptureRuleTests
    {
        private static readonly Color32 White = new Color32(255, 255, 255, 255);
        private static readonly Color32 Black = new Color32(0, 0, 0, 255);
        // - ~4.0:1 against white ink: under 4.5, over 3
        private static readonly Color32 Mid = new Color32(127, 127, 127, 255);
        // - ~2.3:1 against white ink: under the 3:1 floor
        private static readonly Color32 Light = new Color32(170, 170, 170, 255);

        // A width x height crop of one colour
        private static Color32[] Fill(int w, int h, Color32 c)
        {
            var px = new Color32[w * h];
            for (int i = 0; i < px.Length; i++) px[i] = c;
            return px;
        }

        // Two letters (vertical bars, 3 x 20 px) drawn in white at x 2 and x 10 of a 16 x 24 crop
        private static Color32[] Letters(Color32[] behind, int w)
        {
            var shown = (Color32[])behind.Clone();
            for (int y = 2; y < 22; y++)
                for (int x = 0; x < 3; x++) { shown[y * w + 2 + x] = White; shown[y * w + 10 + x] = White; }
            return shown;
        }

        [Test]
        public void WhiteLettersOnBlack_PassEveryLetter_AndTheBoxReadsItsWorstAndP5()
        {
            var behind = Fill(16, 24, Black);
            var r = ContrastCaptureRule.Measure("lamp", "label", 16, 24, behind, Letters(behind, 16), Color.white, true);
            Assert.AreEqual(2, r.Letters);
            Assert.AreEqual(2, r.LettersPassing);
            Assert.AreEqual(120, r.StrokePixels, "two bars of 3 x 20");
            Assert.AreEqual(21.0, r.WorstBehind, 0.01);
            Assert.AreEqual(21.0, r.P5Behind, 0.01);
            Assert.IsTrue(r.Passes);
            Assert.IsFalse(r.Covered);
            Assert.AreEqual("Contrast: light=sun kind=label name=lamp at=0,0 px=16x24 worst=21.00 p5=21.00 letters=2/2 share=1.00 stroke=21.00 pass=yes",
                ContrastCaptureRule.LogLine(r, "sun"));
        }

        [Test]
        public void ALetterWithMoreThan5PercentUnder45_Fails_EvenIfNoPixelIsUnder3()
        {
            var behind = Fill(16, 24, Black);
            // - the first letter's bottom 2 rows (6 of 60 pixels = 10 %) sit over a 4.0:1 grey
            for (int y = 20; y < 22; y++) for (int x = 2; x < 5; x++) behind[y * 16 + x] = Mid;
            var r = ContrastCaptureRule.Measure("t", "top", 16, 24, behind, Letters(behind, 16), Color.white, true);
            Assert.AreEqual(2, r.Letters);
            Assert.AreEqual(1, r.LettersPassing, "the other letter still passes");
            Assert.AreEqual(0.90, r.WorstLetterShare, 1e-6);
            Assert.Greater(r.WorstStroke, ContrastCaptureRule.Floor, "no pixel under 3:1");
            Assert.IsFalse(r.Passes);
        }

        [Test]
        public void OnePixelUnder3_FailsItsLetter_ThoughMoreThan95PercentPass()
        {
            var behind = Fill(16, 24, Black);
            behind[10 * 16 + 11] = Light;   // 1 of the second letter's 60 pixels, ~2.3:1
            var r = ContrastCaptureRule.Measure("t", "bar", 16, 24, behind, Letters(behind, 16), Color.white, true);
            Assert.AreEqual(1, r.LettersPassing);
            Assert.Less(r.WorstStroke, ContrastCaptureRule.Floor);
            Assert.Greater(r.WorstLetterShare, ContrastCaptureRule.LetterShare, "98 % of it passes: the floor alone fails it");
            Assert.IsFalse(r.Passes);
        }

        [Test]
        public void WorstAndP5Only_SkipTheLetters_AndPassOnTheBoxsFifthPercentile()
        {
            var behind = Fill(10, 10, Black);
            for (int i = 0; i < 4; i++) behind[i] = Light;   // 4 % of the box: under the 5th percentile's rank
            var r = ContrastCaptureRule.Measure("t", "top", 10, 10, behind, (Color32[])behind.Clone(), Color.white, false);
            Assert.AreEqual(0, r.Letters, "no letters counted");
            Assert.Less(r.WorstBehind, ContrastCaptureRule.Floor);
            Assert.AreEqual(21.0, r.P5Behind, 0.01);
            Assert.IsTrue(r.Covered, "shown equal to behind: the text was not seen");
            Assert.IsFalse(r.Passes, "a covered text is neither passed nor failed");
            StringAssert.Contains(" letters=off ", ContrastCaptureRule.LogLine(r, "shade"));
            StringAssert.EndsWith(" pass=covered", ContrastCaptureRule.LogLine(r, "shade"));
            var open = ContrastCaptureRule.Measure("t", "top", 10, 10, behind, null, Color.white, false);
            Assert.IsTrue(open.Passes, "no shown frame: the box's p5 decides");
        }

        [Test]
        public void TranslucentInk_IsCompositedOverEachPixel_AndAStrokeIsAPixelMovedHalfWayToIt()
        {
            var ink = new Color(1f, 1f, 1f, 0.5f);
            var seen = ContrastCaptureRule.Over(ink, Color.black);
            Assert.AreEqual(0.5f, seen.r, 1e-6);
            Assert.IsTrue(ContrastCaptureRule.IsStroke(Black, new Color32(70, 70, 70, 255), ink), "70 of the 127 toward the ink: past half-way");
            Assert.IsFalse(ContrastCaptureRule.IsStroke(Black, new Color32(50, 50, 50, 255), ink), "50 of 127: an edge under half");
            Assert.IsFalse(ContrastCaptureRule.IsStroke(Black, new Color32(200, 200, 200, 255), Color.black), "an ink equal to what is behind draws no stroke");
        }

        [Test]
        public void RowsBottomUp_IsTheWayTheTextsChangedTheirBoxes_AndCropReadsTopDown()
        {
            // - a 4 x 4 frame stored bottom-up: the text's change sits in its bottom rows of memory, its box is the top-down rows 0-1
            const int w = 4, h = 4;
            var behind = Fill(w, h, Black);
            var shown = Fill(w, h, Black);
            for (int i = 0; i < 2 * w; i++) shown[(h - 2) * w + i] = White;   // memory rows 2-3 = screen rows 1-0
            var box = new RectInt(0, 0, w, 2);
            Assert.IsTrue(ContrastCaptureRule.RowsBottomUp(behind, shown, w, h, new List<RectInt> { box }));
            var crop = ContrastCaptureRule.Crop(shown, w, h, box, true);
            Assert.AreEqual(8, crop.Length);
            Assert.AreEqual(255, crop[0].r, "the box's first row is the frame's last row of memory");
            Assert.IsFalse(ContrastCaptureRule.RowsBottomUp(shown, behind, w, h, new List<RectInt> { new RectInt(0, 2, w, 2) }), "rows 2-3 top-down: the change is there");
            Assert.AreEqual(new RectInt(2, 0, 2, 3), ContrastCaptureRule.Clamp(new RectInt(2, -1, 5, 4), w, h), "a box past the frame is cut to it");
        }
    }
}
