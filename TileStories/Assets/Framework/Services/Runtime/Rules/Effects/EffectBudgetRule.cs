// The effects' build check and the wall's budget
using System.Collections.Generic;

namespace TileStories.Services
{
    // The effects' build check and the wall's budget (the Lab's core/effects.js effectProblems, effectCost, effectAlone;
    // tools/effects_check.js; EditorIndex places.the-wall.on-the-wall.budget "the value and its meter", library.media-looks "each look
    // has its Calm, Reduced, still, cost and cue"). Every look declares its Calm and Reduced forms, a still, a cost class and a cue; a
    // wall's uses stay within its budget. A use cued In a moment counts with its moment, alone; so does a map layer cued Button (its group,
    // while the visitor has it on) and a use cued Time and date whose When does not fit the wall at home. Pure.
    public static class EffectBudgetRule
    {
        // The problems, one Editor line each, naming the look ([] = good). `budget` null = no budget check
        public static List<string> Problems(IReadOnlyList<EffectLookFacts> looks, IReadOnlyList<EffectUseFacts> uses, int? budget)
        {
            var result = new List<string>();
            var seen = new HashSet<string>();
            foreach (var l in looks ?? new EffectLookFacts[0])
            {
                string n = (string.IsNullOrEmpty(l.Name) ? l.Id : l.Name) + " (" + l.Kind + ")";
                if (!seen.Add(l.Id)) result.Add(n + ": its id " + l.Id + " is taken");
                if (EffectKinds.Find(l.Kind) == null) result.Add(n + ": no such kind");
                if ((l.Calm ?? EffectFormDecl.Missing).Kind == EffectFormKind.Missing) result.Add(n + ": no Calm form");
                if ((l.Reduced ?? EffectFormDecl.Missing).Kind == EffectFormKind.Missing) result.Add(n + ": no Reduced form");
                if (string.IsNullOrEmpty(l.Still)) result.Add(n + ": no still");
                if (l.Cost == null || !EffectKinds.CostPoints.ContainsKey(l.Cost)) result.Add(n + ": no cost class");
                if (!EffectKinds.IsCue(l.Cue)) result.Add(n + ": no cue");
            }
            foreach (var u in uses ?? new EffectUseFacts[0])
                if (EffectResolver.Find(looks, u.Look) == null) result.Add("a use picks " + u.Look + ", which no look has");
            int points = Cost(uses, looks);
            if (budget.HasValue && points > budget.Value) result.Add("the wall's uses cost " + points + ", over its budget of " + budget.Value);
            return result;
        }

        // The points a list of uses costs in the wall's ambient (a use cued In a moment, and a use that counts alone, add nothing)
        public static int Cost(IReadOnlyList<EffectUseFacts> uses, IReadOnlyList<EffectLookFacts> looks)
        {
            int points = 0;
            foreach (var u in uses ?? new EffectUseFacts[0])
            {
                var l = EffectResolver.Find(looks, u.Look);
                if (l == null || u.Cue == EffectKinds.CueMoment || Alone(u, l)) continue;
                points += l.Cost != null && EffectKinds.CostPoints.TryGetValue(l.Cost, out var p) ? p : 0;
            }
            return points;
        }

        // A use that counts alone, never in the ambient sum: a map layer cued Button, or a use cued Time and date out of its When at home
        public static bool Alone(EffectUseFacts u, EffectLookFacts l) =>
            l != null && (l.Kind == EffectKinds.MapLayer && u.Cue == EffectKinds.CueButton || u.Cue == EffectKinds.CueTime && !u.WhenFitsHome);
    }
}
