// The read-along's light (App tab TsReadAlong; DC-175, DC-176, LY2-07), pure: from the words' boxes on screen and the reading head
using System;
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public static class ReadAlongBandRule
    {
        public enum Mode { Comet, Sentence, Fill, Word }

        public static double GlideShare => KitTheme.Double("--ts-readalong-glide-share");
        public static float Sliver => KitTheme.Number("--ts-readalong-sliver");
        public static float NewLineShare => KitTheme.Number("--ts-readalong-newline-share");
        public static float SentenceShare => KitTheme.Number("--ts-readalong-sentence-share");
        public const int TrailMin = 2, TrailMax = 14, TrailDefault = 6;
        public const int MaxStops = 8;

        public readonly struct Look
        {
            public readonly float HeadAlpha, TailAlpha;

            public Look(float headAlpha, float tailAlpha)
            {
                HeadAlpha = headAlpha;
                TailAlpha = tailAlpha;
            }
        }

        // the head's alpha is the mode's own token (--ts-cmp-readalong-head: lighter in the dark), the tail the same in both
        public const string HeadToken = "--ts-cmp-readalong-head", TailToken = "--ts-readalong-tail";

        public static Look For(string mode)
        {
            var theme = ThemeController.Load(ThemeController.DefaultThemeKey)?.ResolverFor(mode);
            return new Look(theme != null && theme.TryNumber(HeadToken, out float head) ? head : 0f, KitTheme.Number(TailToken));
        }

        public static Look Light => For("light");
        public static Look Dark => For("dark");

        public readonly struct Band
        {
            public readonly float X0, X1, Y, H;
            public readonly IReadOnlyList<Vector2> Stops;

            public Band(float x0, float x1, float y, float h, IReadOnlyList<Vector2> stops)
            {
                X0 = x0;
                X1 = x1;
                Y = y;
                H = h;
                Stops = stops;
            }

            public float AlphaFrom => Stops[0].y;
            public float AlphaTo => Stops[Stops.Count - 1].y;
        }

        public sealed class Paint
        {
            public readonly List<Band> Bands = new List<Band>();
            public Rect? Head;
            public float HeadAlpha;
            public int HeadWord = -1;

            public bool HasUnderline => Head.HasValue;
            public float UnderlineX0 => Head?.xMin ?? 0;
            public float UnderlineX1 => Head?.xMax ?? 0;
            public float UnderlineY => Head?.yMax ?? 0;
        }

        public static bool[] SentenceEnds(IReadOnlyList<string> words)
        {
            int n = words?.Count ?? 0;
            var o = new bool[n];
            for (int i = 0; i < n; i++)
            {
                string w = (words[i] ?? "").TrimEnd('"', '”', '»', ')', ']', '\'', '’');
                o[i] = w.Length > 0 && ".!?…".IndexOf(w[w.Length - 1]) >= 0;
            }
            return o;
        }

        public static Paint Of(IReadOnlyList<Rect> words, double head, Mode mode, int trail, bool glide, Look look, IReadOnlyList<bool> sentenceEnds = null)
        {
            var paint = new Paint();
            int n = words?.Count ?? 0;
            if (n == 0) return paint;
            trail = Math.Max(TrailMin, Math.Min(TrailMax, trail));
            int[] line = Lines(words);
            bool said = head >= n;
            double p = Math.Max(0, Math.Min(n, head));
            int k = said ? n - 1 : (int)Math.Floor(p);
            double f = said ? 1 : p - k;

            if (!said)
            {
                Rect to = words[k];
                double g = glide && k > 0 ? EffectCurveRule.Ease("inoutcubic", Math.Min(1, f / GlideShare)) : 1;
                Rect from = k > 0 && line[k - 1] == line[k] ? words[k - 1] : new Rect(to.x, to.y, Math.Min(Sliver, to.width), to.height);
                paint.Head = g >= 1 ? to : Lerp(from, to, (float)g);
                paint.HeadAlpha = look.HeadAlpha;
                paint.HeadWord = k;
            }

            double headPos = said ? n : PosNear(words, line, k, paint.Head.Value.xMin);
            switch (mode)
            {
                case Mode.Word:
                    break;
                case Mode.Fill:
                    AddBands(paint, words, line, 0, headPos, x => look.TailAlpha);
                    break;
                case Mode.Sentence:
                {
                    var ends = sentenceEnds ?? new bool[n];
                    int s0 = k, s1 = k;
                    while (s0 > 0 && !(s0 - 1 < ends.Count && ends[s0 - 1])) s0--;
                    while (s1 < n - 1 && !(s1 < ends.Count && ends[s1])) s1++;
                    float a = look.TailAlpha * SentenceShare;
                    AddBands(paint, words, line, s0, headPos, x => a);
                    if (!said) AddBands(paint, words, line, PosNear(words, line, k, paint.Head.Value.xMax), s1 + 1, x => a, toWordEnd: true);
                    break;
                }
                default:
                {
                    AddBands(paint, words, line, Math.Max(0, headPos - trail), headPos,
                        q => look.TailAlpha * CometRule.AlongTail((float)((headPos - q) / trail)));
                    break;
                }
            }
            return paint;
        }

        public static int[] Lines(IReadOnlyList<Rect> words)
        {
            var o = new int[words.Count];
            for (int i = 1; i < words.Count; i++)
                o[i] = o[i - 1] + (words[i].y - words[i - 1].y > NewLineShare * words[i - 1].height ? 1 : 0);
            return o;
        }

        private static float XOf(IReadOnlyList<Rect> words, double q)
        {
            int j = (int)Math.Floor(q);
            if (j >= words.Count) return words[words.Count - 1].xMax;
            var r = words[Math.Max(0, j)];
            return r.x + (float)(q - j) * r.width;
        }

        private static double PosNear(IReadOnlyList<Rect> words, int[] line, int k, float x)
        {
            int i = k;
            while (i > 0 && line[i - 1] == line[k]) i--;
            int j = k;
            while (j + 1 < words.Count && line[j + 1] == line[k]) j++;
            return PosAt(words, i, j, x, i, j + 1);
        }

        private static double PosOnLine(IReadOnlyList<Rect> words, int k, float x)
        {
            var r = words[k];
            return r.width > 0 ? k + Mathf.Clamp01((x - r.x) / r.width) : k;
        }

        private static void AddBands(Paint paint, IReadOnlyList<Rect> words, int[] line, double a, double b, Func<double, float> alpha,
            bool toWordEnd = false)
        {
            int n = words.Count;
            if (b <= a) return;
            int first = Math.Min(n - 1, (int)Math.Floor(a)), last = Math.Min(n - 1, (int)Math.Ceiling(b) - 1);
            for (int i = first; i <= last;)
            {
                int j = i;
                while (j + 1 <= last && line[j + 1] == line[i]) j++;
                double q0 = Math.Max(a, i), q1 = Math.Min(b, j + 1);
                bool lineEnds = toWordEnd || j + 1 >= n || line[j + 1] != line[j];
                float x0 = XOf(words, q0), x1 = q1 >= j + 1 && lineEnds ? words[j].xMax : XOf(words, q1);
                if (x1 > x0)
                {
                    float y = float.MaxValue, yMax = float.MinValue;
                    for (int w = i; w <= j; w++)
                    {
                        y = Math.Min(y, words[w].yMin);
                        yMax = Math.Max(yMax, words[w].yMax);
                    }
                    var stops = new List<Vector2>(MaxStops);
                    for (int s = 0; s < MaxStops; s++)
                    {
                        float x = Mathf.Lerp(x0, x1, s / (float)(MaxStops - 1));
                        stops.Add(new Vector2(x, alpha(PosAt(words, i, j, x, q0, q1))));
                    }
                    paint.Bands.Add(new Band(x0, x1, y, yMax - y, stops));
                }
                i = j + 1;
            }
        }

        private static double PosAt(IReadOnlyList<Rect> words, int i, int j, float x, double q0, double q1)
        {
            double q = j + 1;
            for (int w = i; w <= j; w++)
            {
                if (x < words[w].x) { q = w; break; }
                if (x <= words[w].xMax) { q = PosOnLine(words, w, x); break; }
            }
            return Math.Max(q0, Math.Min(q1, q));
        }

        private static Rect Lerp(Rect a, Rect b, float t) =>
            new Rect(Mathf.Lerp(a.x, b.x, t), Mathf.Lerp(a.y, b.y, t), Mathf.Lerp(a.width, b.width, t), Mathf.Lerp(a.height, b.height, t));
    }
}
