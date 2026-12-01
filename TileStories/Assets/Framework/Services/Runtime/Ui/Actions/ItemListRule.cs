using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // An item list over the action registry (the Lab's world/on-tap.js tapItems and editor/world-rows.js wrTapList; _6.0 §2 "Item
    // lists"; the Editor row kind itemList, ItemListField): every host's ordered list of ItemRef, resolved the same way.
    //   - In the author's order; an Off item is left out;
    //   - an item whose action no domain registers, or that does not fit the list, is skipped, and a problem names it;
    //   - an item the moment does not offer (its action's Offers) is left out: that is not a problem;
    //   - its icon and words are the item's, else the action's; an action's label (state: "Continue: step 5 of 13") wins over both;
    //   - an action pinned First goes to the head when offered (the others keep their order);
    //   - the cap: the first Max are shown, the rest are returned as Hidden with a warning; never silent, never a lock.
    // Pure: the registry and the context are arguments.
    public static class ItemListRule
    {
        // The list as its host shows it now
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
                offered.Add((new ShownItem(def.Key, it.icon != "" ? it.icon : def.Icon, word, def.Stays, i), def.Pin == ActionPin.First));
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

        // The Editor's warnings for the list as written (no moment: every item counted): each unknown or misplaced item, and more
        // items On than the cap (the phone shows the first Max)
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

        // "+ Add": a new item for the list (the Lab's wrTapList add): the first action that fits and is not in the list yet, else the
        // first that fits; its icon and words copied from the action. Null when no action fits.
        public static ItemRef NewItem(IReadOnlyList<ItemRef> items, ActionRegistry registry, ItemListSpec spec)
        {
            var used = new HashSet<string>((items ?? new ItemRef[0]).Where(x => x != null).Select(x => x.action));
            var choices = registry.Choices(spec.Scope);
            var d = choices.FirstOrDefault(c => !used.Contains(c.Key)) ?? choices.FirstOrDefault();
            return d == null ? null : new ItemRef(d.Key, d.Icon, d.Word);
        }

        // An item's action, or null with its problem (unknown, or not for this kind of list)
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
