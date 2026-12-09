using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Guide
{
    // The conversation with the guide on one place (DC-85, DC-86), kept for this visit only (never saved).
    // Its lines, in order: the visitor's questions, the guide's words, and what the guide showed on the card ("Showed you: <block>" with
    // the picture it lit). The guide's panel draws them as its body; Up on the guide's Mini comes back to them. At most Most lines: the
    // oldest leave first. GuideThreads holds one per place on the wall's session (GuideTourHost.Threads).
    public sealed class GuideThread
    {
        public const int Most = 40;

        public enum Kind { Visitor, Guide, Showed }

        public readonly struct Line
        {
            public readonly Kind Kind;
            public readonly string Words;
            public readonly Texture2D Picture;
            public Line(Kind kind, string words, Texture2D picture)
            {
                Kind = kind;
                Words = words;
                Picture = picture;
            }
        }

        private readonly List<Line> _lines = new List<Line>();

        public GuideThread(string place) => Place = place ?? "";

        public string Place { get; }
        public IReadOnlyList<Line> Lines => _lines;
        // Bumped at each new line: a view redraws only when it moved
        public int Version { get; private set; }

        public void Asked(string words) => Add(Kind.Visitor, words, null);
        public void Said(string words) => Add(Kind.Guide, words, null);
        // What was shown: the block's heading (else its place's name), the picture lit
        public void Showed(string what, Texture2D picture) => Add(Kind.Showed, what, picture);

        private void Add(Kind kind, string words, Texture2D picture)
        {
            words = (words ?? "").Trim();
            if (words == "") return;
            _lines.Add(new Line(kind, words, picture));
            if (_lines.Count > Most) _lines.RemoveAt(0);
            Version++;
        }
    }

    // Every place's conversation on one wall's session
    public sealed class GuideThreads
    {
        private readonly Dictionary<string, GuideThread> _byPlace = new Dictionary<string, GuideThread>();

        public GuideThread For(string place)
        {
            place ??= "";
            if (!_byPlace.TryGetValue(place, out var thread)) _byPlace[place] = thread = new GuideThread(place);
            return thread;
        }

        public bool Has(string place) => place != null && _byPlace.TryGetValue(place, out var t) && t.Lines.Count > 0;

        public void Clear() => _byPlace.Clear();
    }
}
