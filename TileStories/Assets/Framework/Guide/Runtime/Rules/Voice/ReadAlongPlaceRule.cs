using System.Collections.Generic;

namespace TileStories.Guide
{
    // Where the line being said lights (DC-199, the conflicts matrix row «Leitura acesa × legendas × bolha»): the text in view, one
    // place at a time. The open chat first (its bubble; the bubble never lights outside the chat), then the block being read when it
    // is in view, else the captions when they are on, else nowhere. The AppShell root asks it and attaches TsReadAlong there.
    public static class ReadAlongPlaceRule
    {
        public enum Place { None, Block, Captions, Bubble }

        public static Place Where(bool blockInView, bool captionsOn, bool chatOpen)
        {
            if (chatOpen) return Place.Bubble;
            if (blockInView) return Place.Block;
            return captionsOn ? Place.Captions : Place.None;
        }

        // Where a text shows the line being said, in the line's words: the line's index of the text's first word (the text a run of the
        // line: the Mini's sentence), or minus the text's index of the line's first word (the line a run of the text: a block saying its
        // own words); null when neither holds (the text says something else: it never lights)
        public static int? Offset(IReadOnlyList<string> line, IReadOnlyList<string> text)
        {
            if (line == null || text == null || line.Count == 0 || text.Count == 0) return null;
            int at = RunAt(line, text);
            if (at >= 0) return at;
            at = RunAt(text, line);
            return at >= 0 ? -at : (int?)null;
        }

        // Where `run` starts inside `words` (-1: not there)
        private static int RunAt(IReadOnlyList<string> words, IReadOnlyList<string> run)
        {
            for (int i = 0; i + run.Count <= words.Count; i++)
            {
                int j = 0;
                while (j < run.Count && words[i + j] == run[j]) j++;
                if (j == run.Count) return i;
            }
            return -1;
        }
    }
}
