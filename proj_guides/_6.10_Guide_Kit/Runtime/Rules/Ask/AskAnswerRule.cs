using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TileStories.Guide
{
    // What becomes of an answer before it is shown or said (the Lab's src/agent/agent.js agClean and the live text's strip; src/guide/
    // ask.js searchAnswer, the offline reading). Editor rows guide.ask-the-mascot.what-the-visitor-sees (the trace, the source line,
    // the answers' words) and knowledge (What it reads).
    //   - Citations: "[src:id]" (or "[src:id|name]") come out of the words; a cited id that exists becomes the source line (each once),
    //     one that does not is dropped; a point in view named in the words is cited too. With nothing cited and general knowledge
    //     allowed, the badge is "general".
    //   - While it streams, the half-written citations never show.
    //   - Offline (no model, a failure): the library passage that shares the most of the question's words (over 3 letters, with a few
    //     synonyms), its first sentence; none: the fixed "not found" line (guide_not_found, a recorded line).
    // Pure.
    public static class AskAnswerRule
    {
        private static readonly Regex Cite = new Regex(@"\s*\[(?:src:\s*)?((?:b|r|poi):[^\]|]+)(?:\|([^\]]*))?\]");
        private static readonly Regex LiveCite = new Regex(@"\s*\[(?:src:)?(?:b|r|poi):[^\]|]*(?:\|([^\]]*))?\]?");

        // The Lab's demo synonyms (the offline search's only knowledge beyond the words); the host may pass its own
        public static readonly IReadOnlyDictionary<string, string[]> Synonyms = new Dictionary<string, string[]>
        {
            { "earthquake", new[] { "1755", "destroyed", "tsunami", "lost" } }, { "terramoto", new[] { "1755", "destruíram", "maremoto", "perder" } },
            { "look", new[] { "picture", "before", "today" } }, { "library", new[] { "books", "library" } }, { "opera", new[] { "opera" } },
            { "king", new[] { "king", "manuel", "philip" } }, { "rei", new[] { "rei", "manuel", "filipe" } },
        };

        // The answer cleaned (Lab agClean). targets: every id the model may cite; points: the wall's points (id, name), inView: the ids
        // in view (null: any point)
        public static AskCleaned Clean(string text, ISet<string> targets, IEnumerable<(string Id, string Name)> points, ISet<string> inView, bool generalKnowledge)
        {
            var r = new AskCleaned();
            string s = Cite.Replace(text ?? "", m =>
            {
                string id = m.Groups[1].Value.Trim(), name = m.Groups[2].Success ? m.Groups[2].Value : null;
                if (targets != null && targets.Contains(id) && !r.Cites.Contains(id)) r.Cites.Add(id);
                return name != null ? (char.IsWhiteSpace(m.Value[0]) ? " " : "") + name.Trim() : "";
            });
            s = Regex.Replace(s, @"\s+([.,;!?])", "$1").Trim();
            string low = s.ToLowerInvariant();
            foreach (var p in points ?? Enumerable.Empty<(string, string)>())
            {
                string n = (p.Name ?? "").ToLowerInvariant(), id = "poi:" + p.Id;
                if (n.Length > 4 && low.Contains(n) && !r.Cites.Contains(id) && (inView == null || inView.Contains(p.Id))) r.Cites.Add(id);
            }
            r.Text = s;
            r.Source = r.Cites.Count > 0 ? "library" : generalKnowledge ? "general" : "";
            return r;
        }

        // The streaming text as shown while it arrives: citations out, their names kept
        public static string Live(string text) => LiveCite.Replace(text ?? "", m => m.Groups[1].Success && m.Groups[1].Value != "" ? " " + m.Groups[1].Value : "");

        // The offline reading (Lab searchAnswer): the passage, and its first sentence; null when nothing matches
        public static (AskDoc Doc, string Sentence)? Search(string question, IEnumerable<AskDoc> library, IReadOnlyDictionary<string, string[]> synonyms = null)
        {
            synonyms = synonyms ?? Synonyms;
            var words = Regex.Replace((question ?? "").ToLowerInvariant(), "[^a-zà-ú0-9 ]", " ")
                .Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries).Where(w => w.Length > 3).ToList();
            foreach (var w in words.ToList())
                if (synonyms.TryGetValue(w, out var more)) words.AddRange(more);
            AskDoc best = null;
            int bs = 0;
            foreach (var d in library ?? Enumerable.Empty<AskDoc>())
            {
                string t = (d.Text ?? "").ToLowerInvariant();
                int sc = words.Count(w => t.Contains(w));
                if (sc > bs) { bs = sc; best = d; }
            }
            if (best == null) return null;
            return (best, Regex.Split(best.Text ?? "", @"(?<=\.)\s")[0]);
        }
    }
}
