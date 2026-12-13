using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Media
{
    // The time bar of a video, audio or animation (MD-73, 83, 97, 231, 343, 557), pure, over ChapterRule's chapters (sorted, cut at the
    // length): one segment per chapter, left to right, a gap between, the current one taller, each filled as far as the time has played.
    // With no chapters one unnamed segment fills the width; a first chapter after 0 opens with an unnamed segment (MD-561); a zero length
    // has no bar. On the screen the names show under the bar only when every one fits, else only the marks (the name shows on a touch).
    // The label over the left end reads "0:21 / 0:55", or the touched chapter's name for 1 s.
    public static class SegmentBarRule
    {
        // How long a touched chapter's name holds the time label (MD-231)
        public const float NameSeconds = 1f;

        // One segment, in points from the bar's left: where it starts and how wide, whether the time is in it, its chapter's number (1 = the
        // first; 0 = the unnamed lead or the whole bar), its name ("" none), where it starts and ends in seconds, how much has played (0..1)
        public readonly struct Segment
        {
            public readonly float X;
            public readonly float Width;
            public readonly bool Current;
            public readonly int Index;
            public readonly string Name;
            public readonly float Start;
            public readonly float End;
            public readonly float Fill;

            public Segment(float x, float width, bool current, int index, string name, float start, float end, float fill)
            {
                X = x;
                Width = width;
                Current = current;
                Index = index;
                Name = name ?? "";
                Start = start;
                End = end;
                Fill = fill;
            }

            // What the screen writes under it: "2 The square" ("" for an unnamed segment)
            public string Caption => Index > 0 && Name.Length > 0 ? Index + " " + Name : "";
        }

        public static List<Segment> Layout(IReadOnlyList<ChapterRule.Chapter> chapters, float duration, float width, float gap = 3f, float now = 0f)
        {
            var segments = new List<Segment>();
            if (!(duration > 0f) || !(width > 0f)) return segments;
            // - the spans in seconds: an unnamed lead before a late first chapter, then each chapter to the next (or the end)
            var spans = new List<(float Start, float End, int Index, string Name)>();
            var inside = new List<ChapterRule.Chapter>();
            foreach (var c in chapters ?? Array.Empty<ChapterRule.Chapter>())
                if (c.Start >= 0f && c.Start < duration) inside.Add(c);
            if (inside.Count == 0 || inside[0].Start > 0f) spans.Add((0f, inside.Count > 0 ? inside[0].Start : duration, 0, ""));
            for (int i = 0; i < inside.Count; i++)
                spans.Add((inside[i].Start, i + 1 < inside.Count ? inside[i + 1].Start : duration, i + 1, inside[i].Label));
            float g = Math.Max(0f, gap);
            float usable = Math.Max(0f, width - g * (spans.Count - 1));
            float x = 0f;
            float t = Clamp(now, 0f, duration);
            for (int i = 0; i < spans.Count; i++)
            {
                var s = spans[i];
                float w = usable * (s.End - s.Start) / duration;
                bool last = i == spans.Count - 1;
                bool current = t >= s.Start && (t < s.End || last);
                float fill = t >= s.End ? 1f : t <= s.Start ? 0f : (t - s.Start) / (s.End - s.Start);
                segments.Add(new Segment(x, w, current, s.Index, s.Name, s.Start, s.End, fill));
                x += w + g;
            }
            return segments;
        }

        // Every segment's caption fits its width (`measure`: the caption's width in points), else none shows (MD-343); a bar with an unnamed
        // segment only (no chapters) has no names to show
        public static bool NamesFit(IReadOnlyList<Segment> segments, Func<string, float> measure)
        {
            if (segments == null || measure == null) return false;
            bool any = false;
            foreach (var s in segments)
            {
                if (s.Caption.Length == 0) continue;
                any = true;
                if (measure(s.Caption) > s.Width) return false;
            }
            return any;
        }

        // A touch or a drag at `x` points: the segment's chapter number (0 = the unnamed lead or the whole bar, -1 = no bar) and the time
        // there. A touch in a gap goes to the nearer segment; left of the bar = 0, right of it = the end
        public static (int chapter, float time) Hit(IReadOnlyList<Segment> segments, float x, float duration)
        {
            if (segments == null || segments.Count == 0 || !(duration > 0f)) return (-1, 0f);
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < segments.Count; i++)
            {
                var s = segments[i];
                float d = x < s.X ? s.X - x : x > s.X + s.Width ? x - (s.X + s.Width) : 0f;
                if (d < bestDistance) { bestDistance = d; best = i; }
            }
            var hit = segments[best];
            float f = hit.Width > 0f ? Clamp((x - hit.X) / hit.Width, 0f, 1f) : 0f;
            return (hit.Index, hit.Start + f * (hit.End - hit.Start));
        }

        // Where `time` sits on the bar in points (the knob)
        public static float XAt(IReadOnlyList<Segment> segments, float time)
        {
            if (segments == null || segments.Count == 0) return 0f;
            foreach (var s in segments)
                if (time < s.End)
                    return s.X + (time <= s.Start ? 0f : (time - s.Start) / (s.End - s.Start) * s.Width);
            var lastSegment = segments[segments.Count - 1];
            return lastSegment.X + lastSegment.Width;
        }

        // The time label: the touched chapter's name while it was touched under NameSeconds ago, else "0:21 / 0:55"
        public static string Label(float now, float duration, string touchedName, float touchedAgo)
        {
            if (!string.IsNullOrEmpty(touchedName) && touchedAgo >= 0f && touchedAgo < NameSeconds) return touchedName;
            return AudioTimeRule.Format(now) + " / " + AudioTimeRule.Format(duration);
        }

        private static float Clamp(float v, float min, float max) => float.IsNaN(v) ? min : v < min ? min : v > max ? max : v;
    }
}
