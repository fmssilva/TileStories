using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // Asking during a game (the Lab's src/guide/game-ask.js, guidance round 18; the developer, 2026-11-13: a question about the very
    // question being played gets a hint, not the answer; Unity GuideGameAsk). Editor rows guide.games-on-the-tour.asking-during-a-game
    // and places.a-poi.guide-script.questions (a question's own hint).
    //   - The detection, with no AI (gaAbout): the visitor's content words (EN and PT stop words out, accents folded, stems of 5
    //     letters, numbers of 2 digits or more) shared with the question or its choices. Loose: any one shared; Normal: two, or one of
    //     a choice's; Strict: half of them and (two, or a choice's). Words that ask for the answer itself (answer, hint, clue; resposta,
    //     pista, dica) count at every level.
    //   - The ladder, one step an ask: 1 where to look (the question's own reviewed hint, else the card's block that holds the
    //     answer), 2 one wrong answer out (a wrong choice fades; Guess the year's band narrows to the half that holds it, its edge a
    //     round year), 3 the visitor's choice (Tell me / I'll try); past the last, the last again.
    //   - The model's rule while a game is guarded: the question, its choices, "do not say the answer", the answer named so it is never
    //     said, the hint to give instead. Every answer then passes the guard: a sentence that says the answer's words or its number is
    //     dropped.
    // Pure.
    public static class GameAskRule
    {
        public const double Ratio = 0.5;

        private static readonly HashSet<string> Stop = new HashSet<string>((
            "the a an of to in on at by for with and or is was were are be been being it its this that these those what which who whom whose when where why how did does do done " +
            "can could would should will shall may might me my you your we our they their he his she her him them there here about tell know think please just so very not no yes from as into " +
            "than then also one much many some any all more most like say said azu hey hi ok okay give show mean really something anything thing " +
            "o os as um uma uns umas de do da dos das em no na nos nas num numa por pelo pela pelos pelas para com sem e ou foi era eram sao ser esta estava isto isso este esse essa aquele " +
            "aquela que qual quais quem quando onde porque como me meu minha eu voce se lhe ele ela eles elas ha aqui ali sobre diga diz sabe pode favor muito mais menos nao sim tem tinha " +
            "ter mas algum alguma todos todas tudo entao ja ainda ola diga-me mostre fale coisa seus suas").Split(' '));

        public static readonly IReadOnlyList<string> AsksForIt = new[] { "answer", "hint", "clue", "resposta", "pista", "dica" };

        // The content words (Lab gaWords): folded, numbers of 2+ digits, words of 3+ letters, no stop word
        public static List<string> Words(string t) =>
            TextFoldRule.Words(t).Where(w => (Regex.IsMatch(w, "^[0-9]+$") ? w.Length >= 2 : w.Length >= 3) && !Stop.Contains(w)).ToList();

        // A word's stem: a number as it is, a word's first 5 letters
        public static string Stem(string w) => Regex.IsMatch(w, "^[0-9]+$") ? w : w.Substring(0, Math.Min(5, w.Length));

        // The distinct stems of a text (Lab gaToks)
        public static List<string> Tokens(string t)
        {
            var o = new List<string>();
            foreach (var w in Words(t))
            {
                var s = Stem(w);
                if (!o.Contains(s)) o.Add(s);
            }
            return o;
        }

        // Whether a question is about the game on screen (Lab gaAbout)
        public static GameAbout About(string question, AskGame g, string level = "normal")
        {
            var r = new GameAbout();
            if (g == null || string.IsNullOrEmpty(g.Question)) return r;
            var qs = Tokens(question);
            var gq = Tokens(g.Question);
            var go = new List<string>();
            foreach (var c in g.Choices ?? new List<string>())
                foreach (var s in Tokens(c))
                    if (!go.Contains(s)) go.Add(s);
            r.Words = qs.Count;
            r.AsksForIt = Words(question).Any(w => AsksForIt.Contains(w));
            foreach (var s in qs)
            {
                if (gq.Contains(s) || go.Contains(s)) r.Shared.Add(s);
                if (go.Contains(s)) r.FromChoices++;
            }
            int sh = r.Shared.Count;
            double ra = r.Words > 0 ? (double)sh / r.Words : 0;
            r.About = r.AsksForIt || (level == "loose" ? sh >= 1 : level == "strict" ? ra >= Ratio && (sh >= 2 || r.FromChoices >= 1) : sh >= 2 || r.FromChoices >= 1);
            return r;
        }

        // The wrong choice that fades: the last wrong one still in play (Lab gaWrongOf); -1 when none
        public static int WrongOf(AskGame g)
        {
            for (int i = (g?.Choices?.Count ?? 0) - 1; i >= 0; i--)
                if (i != g.Right && g.Out != i) return i;
            return -1;
        }

        // Whether step 2 has something to take out (Lab gaCanH2)
        public static bool CanTakeOneOut(AskGame g)
        {
            if (g == null) return false;
            if (g.Kind == "guess") return !double.IsNaN(g.Year) && g.To > g.From;
            return (g.Kind == "quiz" || g.Kind == "kc") && g.Choices.Count >= 3 && WrongOf(g) >= 0;
        }

        // The ladder's steps the Editor keeps (Lab gaSteps). whereFound: the card holds a block with the answer's words
        public static List<int> Steps(AskGame g, GameAskSettings s, bool whereFound)
        {
            var o = new List<int>();
            if (g == null) return o;
            s = s ?? new GameAskSettings();
            if (s.hint_where && (!string.IsNullOrEmpty(g.Hint) || whereFound)) o.Add(1);
            if (s.hint_one_out && CanTakeOneOut(g)) o.Add(2);
            if (s.hint_choice && (g.Kind == "quiz" || g.Kind == "kc" || g.Kind == "guess")) o.Add(3);
            return o;
        }

        // The step this ask gives: the next one, past the last the last again; 0 when the ladder is empty
        public static int Next(IReadOnlyList<int> steps, int taken) =>
            steps == null || steps.Count == 0 ? 0 : steps[Math.Min(Math.Max(0, taken), steps.Count - 1)];

        // Guess the year's band (Lab gaBand): the half that holds the answer, its edge a round year (to 100, else 50, 10, 1), never the
        // answer itself; null when no edge fits
        public static YearBand? Band(AskGame g)
        {
            if (g == null || double.IsNaN(g.Year)) return null;
            double from = g.BandFrom ?? g.From, to = g.BandTo ?? g.To, mid = (from + to) / 2;
            double? r = null;
            foreach (double u in new double[] { 100, 50, 10, 1 })
            {
                double m = Math.Floor(mid / u + 0.5) * u;
                if (m > from && m < to && m != g.Year) { r = m; break; }
            }
            if (r == null) return null;
            return g.Year < r ? new YearBand(from, r.Value, "before", r.Value) : new YearBand(r.Value, to, "after", r.Value);
        }

        // The game is guarded (its answer kept from every answer): a quiz, a card's quiz or Guess the year not yet answered
        public static bool Guarded(AskGame g) => g != null && !g.Answered && (g.Kind == "quiz" || g.Kind == "guess" || g.Kind == "kc");

        // The answer's words as said aloud: Guess the year's year, else the right choice; null when the game has no answer
        public static string AnswerOf(AskGame g) =>
            g == null ? null : g.Kind == "guess" ? (double.IsNaN(g.Year) ? null : g.Year.ToString(System.Globalization.CultureInfo.InvariantCulture)) : g.Right >= 0 && g.Right < g.Choices.Count ? g.Choices[g.Right] : null;

        // The model's rule while a game is guarded (Lab gaRule); "" when none
        public static string ModelRule(AskGame g, bool paused, string hint)
        {
            if (!Guarded(g) || string.IsNullOrEmpty(g.Question)) return "";
            string ans = AnswerOf(g) ?? "";
            return "THE VISITOR IS PLAYING A GAME" + (paused ? ", paused while they ask" : ", on screen") + ": the question is “" + g.Question + "”" +
                   (g.Choices.Count > 0 ? " (choices: " + string.Join(" / ", g.Choices) + ")" : "") +
                   ". Do not say the answer, and do not confirm or rule out a choice. " +
                   (ans != "" ? "THE ANSWER, never to be said or hinted in any form (its words, its number in figures or in words, in any language): “" + ans + "”. " : "") +
                   "If the visitor asks about this question, give the hint below instead, in your own warm words, and nothing more. HINT: " + (hint ?? "");
        }

        // The answer's keys (Lab gaKeys, without the number words): its numbers, and its words that no wrong choice shares
        public static (List<string> Words, List<string> Nums)? SpoilKeys(AskGame g)
        {
            string right = AnswerOf(g);
            if (right == null) return null;
            var wrong = new List<string>();
            if (g.Kind != "guess")
                for (int i = 0; i < g.Choices.Count; i++)
                    if (i != g.Right) wrong.AddRange(Tokens(g.Choices[i]));
            var words = new List<string>();
            var nums = new List<string>();
            foreach (var s in Tokens(right))
            {
                if (Regex.IsMatch(s, "^[0-9]+$")) nums.Add(s);
                else if (!wrong.Contains(s)) words.Add(s);
            }
            return (words, nums);
        }

        // Whether a text says the answer (Lab gaSpoils)
        public static bool Spoils(string t, (List<string> Words, List<string> Nums)? keys)
        {
            if (keys == null || string.IsNullOrEmpty(t)) return false;
            var tk = Tokens(t);
            return keys.Value.Words.Any(tk.Contains) || keys.Value.Nums.Any(tk.Contains);
        }

        // An answer's sentences (Lab gaSentences)
        public static List<string> Sentences(string t) =>
            Regex.Matches(t ?? "", @"[^.!?…]+[.!?…]+[""”»)]*|[^.!?…]+$").Cast<Match>().Select(m => m.Value.Trim()).Where(s => s != "").ToList();

        // Every answer while a game is guarded: the sentences that say the answer dropped (Lab answer.text's guard)
        public static string Guard(string answer, AskGame g)
        {
            if (!Guarded(g)) return answer;
            var k = SpoilKeys(g);
            if (!Spoils(answer, k)) return answer;
            return string.Join(" ", Sentences(answer).Where(s => !Spoils(s, k)));
        }
    }
}
