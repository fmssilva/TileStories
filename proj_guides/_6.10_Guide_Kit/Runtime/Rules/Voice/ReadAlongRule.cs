using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The reading head (the Lab's src/guide/readalong.js markWord, wordMs, hlTick; src/services/voice.js recPlay's tick and seek;
    // Editor row guide.the-mascot.speech-on-screen-and-captions.highlight-what-is-read): which word is being said and how much of it,
    // for every place that lights the words (the captions, the balloon, the teleprompter, the block's own text).
    //   - A recorded line: the clip's clock against the line's word times; the word is the last one started (20 ms early); every word
    //     passed since the last frame is lit in order (a slow frame never skips one); a seek starts the clip at its word's start.
    //   - The device voice: its word events; a voice that sends none for 1.2 s is followed by the time, by characters.
    //   - No voice at all (Silent, muted): the words by time, 170 a minute at the speed.
    //   - Between two words the head glides through the word (at most 97 % of it) when the motion kind "follow the voice" plays
    //     (M2's MotionRule: Calm still glides, Reduce Motion steps word by word).
    // SERVICES-OWNED (L1), beside VoiceLineKey. Pure; times in seconds, word lengths in ms where the Lab used ms.
    public static class ReadAlongRule
    {
        public const double LeadS = 0.02;
        public const double NoEventS = 1.2;
        public const double MinWordMs = 60;
        public const double MaxShare = 0.97;

        // The word being said at clip time t (word times flat: s0, e0, s1, e1, ...): the last word started, -1 before the first
        public static int WordAt(IReadOnlyList<float> words, double t)
        {
            int k = -1, n = (words?.Count ?? 0) / 2;
            for (int j = 0; j < n; j++)
            {
                if (words[2 * j] <= t + LeadS) k = j;
                else break;
            }
            return k;
        }

        // The words to light, in order, as the head moves from prev to k (every word passed, then k)
        public static List<int> Passed(int prev, int k)
        {
            var o = new List<int>();
            if (k < 0) return o;
            for (int q = prev >= 0 && prev < k ? prev + 1 : k; q < k; q++) o.Add(q);
            o.Add(k);
            return o;
        }

        // Where a clip starts when the line is said from word `from` (Previous, Resume, Back to the game): that word's start
        public static double SeekTime(IReadOnlyList<float> words, int from)
        {
            int n = (words?.Count ?? 0) / 2;
            return from > 0 && from < n ? words[2 * from] : 0;
        }

        // A recorded word's length in ms at the clip's rate (never under 60 ms)
        public static double RecordedWordMs(IReadOnlyList<float> words, int k, double rate)
        {
            int n = (words?.Count ?? 0) / 2;
            if (k < 0 || k >= n) return MinWordMs;
            return Math.Max(MinWordMs, (words[2 * k + 1] - words[2 * k]) * 1000 / (rate > 0 ? rate : 1));
        }

        // A word's length in ms with no word times: 170 a minute at the speed (Lab wordMs's base)
        public static double TimedWordMs(double speed) => 60000 / (VoiceLineKey.WordsPerMinute * (speed > 0 ? speed : 1));

        // The device voice's word in ms: its characters at the measured pace (ms a character), else the timed word's sixth
        public static double DeviceWordMs(string word, double msPerChar, double speed) =>
            ((word ?? "").Length + 1) * (msPerChar > 0 ? msPerChar : TimedWordMs(speed) / 6);

        // The measured pace after a word event: elapsed ms over the characters passed, smoothed; kept when the measure is unlikely
        // (15-400 ms a character only)
        public static double Pace(double prevMsPerChar, double elapsedMs, int chars)
        {
            double per = elapsedMs / Math.Max(1, chars);
            if (!(per > 15 && per < 400)) return prevMsPerChar;
            return prevMsPerChar > 0 ? prevMsPerChar * 0.6 + per * 0.4 : per;
        }

        // A voice that sends no word events: the word by the time since the line started, by characters (Lab hlTick's estimate)
        public static int EstimateWord(IReadOnlyList<string> lineWords, double elapsedMs, double speed)
        {
            int n = lineWords?.Count ?? 0;
            if (n == 0) return -1;
            double per = TimedWordMs(speed) / 6, c = 0;
            int k = 0;
            for (; k < n - 1; k++)
            {
                c += lineWords[k].Length + 1;
                if (c * per > elapsedMs) break;
            }
            return k;
        }

        // Whether to follow the time: the device voice is speaking, no event came for 1.2 s and the line has not ended
        public static bool FollowTheTime(bool deviceSpeaking, bool eventSeen, bool ended, double sinceStartS) =>
            deviceSpeaking && !eventSeen && !ended && sinceStartS > NoEventS;

        // The head's target in words (0..n): the line ended, every word; before the first, 0; else the word and its share said
        public static double Target(int k, double sinceWordMs, double wordMs, bool ended, int n)
        {
            if (ended) return n;
            if (k < 0) return 0;
            return k + Math.Min(MaxShare, sinceWordMs / Math.Max(1, wordMs));
        }

        // The head after one frame: gliding toward the target (never behind its word), or stepping to the word's end
        public static double Head(double head, double target, int k, bool ended, int n, bool glide, double dtMs)
        {
            if (!glide) return ended ? n : k < 0 ? 0 : k + 1 - 1e-6;
            double h = head + (target - head) * Math.Min(1, dtMs / 90);
            return k >= 0 && h < k ? k : h;
        }

        // Whether the head glides: the author's Glide and the motion kind "follow the voice" playing (M2 MotionRule)
        public static bool Glides(bool glideOn, MotionResolved motion, ReducedTransition reduced) =>
            glideOn && MotionRule.Of("follow the voice", motion, reduced) == MotionForm.Play;
    }
}
