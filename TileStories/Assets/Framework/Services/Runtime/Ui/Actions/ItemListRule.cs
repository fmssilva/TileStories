// Item lists over the action registry, resolved one way for every host.
// On tap, the action bar, the ✦ menu: author's order, Off left out, unknown or misfit items skipped with a problem, not offered left out, an item's icon read as its function
// (a name outside the list = the action's own), pinned First to the head, the first Max shown and the rest Hidden with a warning. Pure.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    public static class ItemListRule
    {
        public static ItemListResult Resolve(IReadOnlyList<ItemRef> items, ActionRegistry registry, ItemListSpec spec, ActionContext ctx)
        {
            if (registry == null) throw new ArgumentNullException(nameof(registry));
            if (spec == null) throw new ArgumentNullException(nameof(spec));
            ctx = ctx ?? new ActionContext();
            var result = new ItemListResult();
            var offered = new List<(ShownItem item, bool pinned)>();
            for (int i = 0; i < (items?.Count ?? 0); i++)
            {
                var it = items[i];
                if (it == null || !it.on) continue;
                var def = Known(it, i, registry, spec, result.Problems);
                if (def == null) continue;
                if (def.Offers != null && !def.Offers(ctx)) continue;
                string label = ActionRegistry.LabelNow(def, ctx);
                string word = label != "" ? label : it.word != "" ? it.word : def.Word;
                string own = TsIcons.FunctionOf(it.icon);
                offered.Add((new ShownItem(def.Key, own != "" ? own : def.Icon, word, def.Stays, i), def.Pin == ActionPin.First));
            }
            var ordered = offered.Where(x => x.pinned).Concat(offered.Where(x => !x.pinned)).Select(x => x.item).ToList();
            int max = spec.Max > 0 ? spec.Max : int.MaxValue;
            result.Shown.AddRange(ordered.Take(max));
            result.Hidden.AddRange(ordered.Skip(max));
            if (result.Hidden.Count > 0)
                result.Problems.Add(new ItemProblem(ItemProblemKind.OverCap, result.Hidden[0].Index,
                    spec.Name + ": " + ordered.Count + " " + Plural(spec.ItemWord, ordered.Count) + " offered here, the first " + spec.Max +
                    " shown; not shown: " + string.Join(", ", result.Hidden.Select(h => NameOf(registry, h.Action)))));
            return result;
        }

        public static List<ItemProblem> Problems(IReadOnlyList<ItemRef> items, ActionRegistry registry, ItemListSpec spec)
        {
            var result = new List<ItemProblem>();
            int on = 0;
            for (int i = 0; i < (items?.Count ?? 0); i++)
            {
                var it = items[i];
                if (it == null || !it.on) continue;
                on++;
                Known(it, i, registry, spec, result);
            }
            if (spec.Max > 0 && on > spec.Max)
                result.Add(new ItemProblem(ItemProblemKind.OverCap, -1, spec.Name + ": " + on + " " + Plural(spec.ItemWord, on) +
                    ": the phone shows the first " + spec.Max + ". Remove one, or move the one to hide last."));
            return result;
        }

        public static ItemRef NewItem(IReadOnlyList<ItemRef> items, ActionRegistry registry, ItemListSpec spec)
        {
            var used = new HashSet<string>((items ?? new ItemRef[0]).Where(x => x != null).Select(x => x.action));
            var choices = registry.Choices(spec.Scope);
            var d = choices.FirstOrDefault(c => !used.Contains(c.Key)) ?? choices.FirstOrDefault();
            return d == null ? null : new ItemRef(d.Key, "", d.Word);
        }

        private static ActionDef Known(ItemRef it, int i, ActionRegistry registry, ItemListSpec spec, List<ItemProblem> problems)
        {
            var def = registry.Resolve(it.action, out var reason);
            if (def == null)
            {
                problems.Add(new ItemProblem(ItemProblemKind.Unknown, i, spec.Name + ", " + spec.ItemWord + " " + (i + 1) + ": " + reason + ": left out"));
                return null;
            }
            if (!def.Fits(spec.Scope))
            {
                problems.Add(new ItemProblem(ItemProblemKind.WrongList, i, spec.Name + ", " + spec.ItemWord + " " + (i + 1) + ": " + def.Name +
                    " is not offered in this kind of list: left out"));
                return null;
            }
            return def;
        }

        private static string NameOf(ActionRegistry registry, string key) => registry.Find(key)?.Name ?? key;

        private static string Plural(string word, int n) => n == 1 ? word : word + "s";
    }
}
