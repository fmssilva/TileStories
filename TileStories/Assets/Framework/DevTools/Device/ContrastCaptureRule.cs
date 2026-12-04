using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The contrast capture's measure of one text on screen (T4 tablet session; 30-ui-content 3.5), pure.
    // Two crops of the same screen box, rows top-down: `behind` with the text's ink (and its shadow) hidden, `shown` with it drawn.
    //   - Behind: the ink against every pixel of the box (camera + every glass layer): the worst pixel and the 5th percentile.
    //   - Strokes: a pixel moved at least half-way from behind to the ink is a stroke pixel; strokes joined 8-ways are one letter
    //     (dots and accents count apart, touching letters as one); fewer than MinLetterPixels is noise.
    //   - The per-letter rule (decided 2026-12-04): each letter >= 95 % of its stroke pixels at 4.5:1 and none under 3:1.
    // The ink is composited over each pixel when it is translucent; the shadow is never counted (it was hidden in `behind`).
    public sealed class ContrastResult
    {
        public string Name = "";
        public string Kind = "";
        public int X, Y, Width, Height;   // the box in top-down screen pixels
        public double WorstBehind = double.NaN, P5Behind = double.NaN;
        public int StrokePixels;        // the letters' pixels (per letter only)
        public int Drawn = -1;          // every pixel the drawn text changed (-1: no shown frame)
        public int Letters, LettersPassing;
        public double WorstLetterShare = double.NaN;   // the lowest share of a letter's pixels at 4.5:1
        public double WorstStroke = double.NaN;        // the lowest ratio of any stroke pixel
        public bool PerLetter;
        // Drawn but not seen: another layer covers the text (an opaque screen above it); it is neither passed nor failed
        public bool Covered => Drawn >= 0 && Drawn < ContrastCaptureRule.MinLetterPixels;
        public bool Passes => !Covered && (PerLetter ? Letters > 0 && LettersPassing == Letters : P5Behind >= ContrastCaptureRule.Text);
    }

    public static class ContrastCaptureRule
    {
        public const double Text = UIAccessibility.MinRatioNormalText;           // 4.5:1
        public const double Floor = UIAccessibility.MinRatioLargeTextOrUIComponent;  // 3:1
        public const double LetterShare = 0.95;
        public const int MinLetterPixels = 3;
        public const float StrokeHalfway = 0.5f;
        // - an ink this close to what is behind cannot be told from it (the stroke is invisible there anyway)
        private const float MinInkDistance = 2f / 255f;

        // Measure one text: ink against behind, and per letter when perLetter (the strokes found from shown)
        public static ContrastResult Measure(string name, string kind, int width, int height, Color32[] behind, Color32[] shown, Color ink, bool perLetter)
        {
            var result = new ContrastResult { Name = name ?? "", Kind = kind ?? "", Width = width, Height = height, PerLetter = perLetter };
            int n = width * height;
            if (n <= 0 || behind == null || behind.Length < n) return result;
            var ratios = new double[n];
            var all = new List<double>(n);
            for (int i = 0; i < n; i++)
            {
                Color bg = behind[i];
                ratios[i] = UIAccessibility.ContrastRatio(Over(ink, bg), bg);
                all.Add(ratios[i]);
            }
            result.WorstBehind = SpikeStatsRule.Percentile(all, 0);
            result.P5Behind = SpikeStatsRule.Percentile(all, 5);
            if (shown == null || shown.Length < n) return result;

            var stroke = new bool[n];
            result.Drawn = 0;
            for (int i = 0; i < n; i++) if (stroke[i] = IsStroke(behind[i], shown[i], ink)) result.Drawn++;
            if (!perLetter || result.Covered) return result;
            var seen = new bool[n];
            var stack = new Stack<int>();
            var letter = new List<int>();
            double worstShare = double.MaxValue, worstStroke = double.MaxValue;
            for (int start = 0; start < n; start++)
            {
                if (!stroke[start] || seen[start]) continue;
                letter.Clear();
                stack.Push(start); seen[start] = true;
                while (stack.Count > 0)
                {
                    int p = stack.Pop();
                    letter.Add(p);
                    int x = p % width, y = p / width;
                    for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;
                        int q = ny * width + nx;
                        if (stroke[q] && !seen[q]) { seen[q] = true; stack.Push(q); }
                    }
                }
                if (letter.Count < MinLetterPixels) continue;
                int good = 0;
                double min = double.MaxValue;
                foreach (int p in letter)
                {
                    if (ratios[p] >= Text) good++;
                    min = Math.Min(min, ratios[p]);
                }
                double share = good / (double)letter.Count;
                result.Letters++;
                result.StrokePixels += letter.Count;
                if (share >= LetterShare && min >= Floor) result.LettersPassing++;
                worstShare = Math.Min(worstShare, share);
                worstStroke = Math.Min(worstStroke, min);
            }
            if (result.Letters > 0) { result.WorstLetterShare = worstShare; result.WorstStroke = worstStroke; }
            return result;
        }

        // A pixel the drawn text moved at least half-way from what is behind toward the (composited) ink
        public static bool IsStroke(Color32 behind, Color32 shown, Color ink)
        {
            Color bg = behind, seen = shown;
            Color target = Over(ink, bg);
            Vector3 toInk = new Vector3(target.r - bg.r, target.g - bg.g, target.b - bg.b);
            float len2 = toInk.sqrMagnitude;
            if (len2 < MinInkDistance * MinInkDistance) return false;
            Vector3 moved = new Vector3(seen.r - bg.r, seen.g - bg.g, seen.b - bg.b);
            return Vector3.Dot(moved, toInk) / len2 >= StrokeHalfway;
        }

        // The ink as it lands on bg (its alpha over bg); opaque ink is itself
        public static Color Over(Color ink, Color bg) =>
            new Color(ink.r * ink.a + bg.r * (1f - ink.a), ink.g * ink.a + bg.g * (1f - ink.a), ink.b * ink.a + bg.b * (1f - ink.a), 1f);

        // A top-down crop of a frame whose rows run bottom-up (bottomUp) or top-down; the box is in top-down screen pixels, clamped
        public static Color32[] Crop(Color32[] frame, int frameW, int frameH, RectInt box, bool bottomUp)
        {
            box = Clamp(box, frameW, frameH);
            var crop = new Color32[box.width * box.height];
            for (int y = 0; y < box.height; y++)
            {
                int row = box.y + y;
                int src = (bottomUp ? frameH - 1 - row : row) * frameW + box.x;
                Array.Copy(frame, src, crop, y * box.width, box.width);
            }
            return crop;
        }

        // The box inside the frame (an empty box when it lies outside)
        public static RectInt Clamp(RectInt box, int frameW, int frameH)
        {
            int x0 = Mathf.Clamp(box.xMin, 0, frameW), y0 = Mathf.Clamp(box.yMin, 0, frameH);
            int x1 = Mathf.Clamp(box.xMax, 0, frameW), y1 = Mathf.Clamp(box.yMax, 0, frameH);
            return new RectInt(x0, y0, Math.Max(0, x1 - x0), Math.Max(0, y1 - y0));
        }

        // Which way the frames' rows run: the way under which drawing the texts changed the boxes most (the wrong way reads boxes the
        // texts are not in). Sum of channel differences over every box, for bottom-up and for top-down.
        public static bool RowsBottomUp(Color32[] behind, Color32[] shown, int frameW, int frameH, IReadOnlyList<RectInt> boxes)
        {
            long up = 0, down = 0;
            foreach (var raw in boxes)
            {
                var box = Clamp(raw, frameW, frameH);
                for (int y = 0; y < box.height; y++)
                for (int x = 0; x < box.width; x++)
                {
                    int row = box.y + y, col = box.x + x;
                    up += Diff(behind, shown, (frameH - 1 - row) * frameW + col);
                    down += Diff(behind, shown, row * frameW + col);
                }
            }
            return up >= down;
        }

        private static int Diff(Color32[] a, Color32[] b, int i) => Math.Abs(a[i].r - b[i].r) + Math.Abs(a[i].g - b[i].g) + Math.Abs(a[i].b - b[i].b);

        // The text's one log line: "Contrast: light=sun kind=label name=lamp at=120,300 px=212x38 worst=2.1 p5=4.8 letters=11/12 share=0.93 stroke=2.7 pass=no"
        public static string LogLine(ContrastResult r, string light) =>
            "Contrast: light=" + light + " kind=" + r.Kind + " name=" + r.Name + " at=" + r.X + "," + r.Y + " px=" + r.Width + "x" + r.Height
            + " worst=" + SpikeStatsRule.Num(r.WorstBehind, "0.00") + " p5=" + SpikeStatsRule.Num(r.P5Behind, "0.00")
            + (r.PerLetter ? " letters=" + r.LettersPassing + "/" + r.Letters + " share=" + SpikeStatsRule.Num(r.WorstLetterShare, "0.00")
                + " stroke=" + SpikeStatsRule.Num(r.WorstStroke, "0.00") : " letters=off")
            + " pass=" + (r.Covered ? "covered" : r.Passes ? "yes" : "no");
    }
}
