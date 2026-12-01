using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using TileStories.Services;

namespace TileStories.Guide
{
    // What a typed or spoken ask means for the visit (the Lab's src/world/ask-plan.js ASK_RULES, askMinutes, askPlaces, askFill; study
    // _4.6 S9, _4.6.1 section 9; Unity PROPOSED AskIntentRules). Editor rows guide.ask-the-mascot.its-tools (list_add) and
    // ask-about-the-view (the Make me a route chip).
    //   - The time asked: "a 20-minute route", "only 30 more minutes", "half an hour", "meia hora", "mais 20 minutos": the minutes (1 to
    //     240), and whether it asks for more time on top ("more"). Digits or number words up to an hour, EN and PT, accents folded. A
    //     year or a question is no time. The minutes are only a target: the time panel takes the nearest notch (Routes).
    //   - The places for a list: the places a story can be told at, the nearest the view's middle first, at most 5 (the agent's pick);
    //     offline, the nearest until their Normal times reach the minutes asked, else 3. The planner orders them, never this rule.
    // Pure.
    public static class AskIntentRule
    {
        public const int ListMax = 5;
        public const int Offline = 3;
        public const int MinMin = 1;
        public const int MaxMin = 240;

        private static readonly Dictionary<string, int> Nums = new Dictionary<string, int>
        {
            { "one", 1 }, { "two", 2 }, { "three", 3 }, { "four", 4 }, { "five", 5 }, { "ten", 10 }, { "fifteen", 15 }, { "twenty", 20 },
            { "thirty", 30 }, { "forty", 40 }, { "fortyfive", 45 }, { "fifty", 50 }, { "sixty", 60 },
            { "um", 1 }, { "uma", 1 }, { "dois", 2 }, { "duas", 2 }, { "tres", 3 }, { "quatro", 4 }, { "cinco", 5 }, { "dez", 10 },
            { "quinze", 15 }, { "vinte", 20 }, { "trinta", 30 }, { "quarenta", 40 }, { "quarentaecinco", 45 }, { "cinquenta", 50 }, { "sessenta", 60 },
        };

        // The minutes a text asks for, and whether it asks for more (Lab askMinutes); null when it asks for no time
        public static (int Min, bool More)? Minutes(string q)
        {
            string t = TextFoldRule.Padded(q);
            if (t.Trim() == "") return null;
            t = t.Replace(" forty five ", " fortyfive ").Replace(" quarenta e cinco ", " quarentaecinco ");
            string num = "([0-9]+|" + string.Join("|", Nums.Keys) + ")";
            double Val(string s) => char.IsDigit(s[0]) ? double.Parse(s, CultureInfo.InvariantCulture) : Nums[s];
            var mm = Regex.Match(t, " " + num + " ?(?:(?:more|extra|other) )?(?:min|mins|minute|minutes|minuto|minutos) ");
            var hh = Regex.Match(t, " " + num + " (?:hour|hours|hora|horas) ");
            double? min = null;
            if (Regex.IsMatch(t, " (half an hour|half hour|meia hora) ")) min = 30;
            else if (Regex.IsMatch(t, " (quarter of an hour|quarter hour|quarto de hora) ")) min = 15;
            else if (Regex.IsMatch(t, " (an|one|uma) (hour|hora) and a half | (an|one|uma) (hour|hora) e meia | hora e meia ")) min = 90;
            else if (mm.Success) min = Val(mm.Groups[1].Value);
            else if (hh.Success) min = Val(hh.Groups[1].Value) * 60;
            else if (Regex.IsMatch(t, " (an|one|uma) (hour|hora) ")) min = 60;
            if (min == null || !(min >= MinMin) || min > MaxMin) return null;
            bool more = Regex.IsMatch(t, " (more|another|extra|left|mais|outros|outras|restam|resta) ");
            return ((int)Math.Floor(min.Value + 0.5), more);
        }

        // The places for a list (Lab askPlaces): view = (id, distance from the view's middle, a story can be told there)
        public static List<string> Places(IEnumerable<(string Id, double D, bool Ok)> view, int max = ListMax) =>
            (view ?? Enumerable.Empty<(string, double, bool)>()).Where(v => v.Ok).OrderBy(v => v.D).Take(max).Select(v => v.Id).ToList();

        // The offline route chip's places for the minutes asked (Lab askFill): the nearest added until their Normal seconds reach them;
        // no minutes: the nearest 3. secs(id): a place's Normal time
        public static List<string> Fill(IEnumerable<(string Id, double D, bool Ok)> view, int? minutes, Func<string, double> secs, int max = ListMax)
        {
            var ids = Places(view, max);
            if (!(minutes > 0)) return ids.Take(Offline).ToList();
            var o = new List<string>();
            double t = 0;
            for (int i = 0; i < ids.Count && t < minutes.Value * 60; i++)
            {
                o.Add(ids[i]);
                t += secs?.Invoke(ids[i]) ?? 0;
            }
            return o;
        }
    }
}
