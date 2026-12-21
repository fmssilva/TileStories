using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // Where an action may be offered (the list kinds an author can pick it in): a place's lists (On tap), the app's (the action bar,
    // Settings), the guide's (the ✦ menu, a guidance button), a keepsake's, the card's. An action declaring none fits every list.
    public enum ActionScope
    {
        Place,
        App,
        Guide,
        Keepsake,
        Card,
    }

    public enum ActionRole
    {
        None,
        Story,
        Guide,
        Save,
        Media,
        Play,
    }

    public enum ActionPin
    {
        None,
        First,
    }

    public sealed class ActionContext
    {
        public string Place = "";
        public string Card = "";
        public string Why = "";
        public string From = "";
        public string Host = "";
        public IReadOnlyCollection<string> Facts = Array.Empty<string>();
        public IReadOnlyDictionary<string, string> Args = new Dictionary<string, string>();

        public string Arg(string name) => name != null && Args != null && Args.TryGetValue(name, out var v) ? v ?? "" : "";

        public bool Has(string fact)
        {
            if (Facts == null) return false;
            foreach (var f in Facts)
                if (f == fact) return true;
            return false;
        }
    }

    public sealed class ActionDef
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string Icon;
        public readonly string Word;
        public readonly IReadOnlyList<ActionScope> Scopes;
        public readonly Func<ActionContext, bool> Offers;
        public readonly Func<ActionContext, string> Label;
        public readonly ActionPin Pin;
        public readonly bool Stays;
        public readonly Func<ActionContext, bool> Run;
        public readonly ActionRole Role;
        public readonly string Opens;

        public ActionDef(string key, string name, string icon, string word, Func<ActionContext, bool> run = null,
            Func<ActionContext, bool> offers = null, Func<ActionContext, string> label = null, ActionPin pin = ActionPin.None,
            bool stays = false, IReadOnlyList<ActionScope> scopes = null, ActionRole role = ActionRole.None, string opens = "")
        {
            Opens = opens ?? "";
            Key = key ?? "";
            Name = name ?? "";
            Icon = icon ?? "";
            Word = word ?? "";
            Run = run;
            Offers = offers;
            Label = label;
            Pin = pin;
            Stays = stays;
            Scopes = scopes ?? Array.Empty<ActionScope>();
            Role = role;
        }

        public bool Fits(ActionScope scope)
        {
            if (Scopes.Count == 0) return true;
            foreach (var s in Scopes)
                if (s == scope) return true;
            return false;
        }
    }

    public sealed class ItemListSpec
    {
        public readonly string Name;
        public readonly ActionScope Scope;
        public readonly int Max;
        public readonly string ItemWord;

        public ItemListSpec(string name, ActionScope scope, int max, string itemWord = "item")
        {
            Name = name ?? "";
            Scope = scope;
            Max = max;
            ItemWord = string.IsNullOrEmpty(itemWord) ? "item" : itemWord;
        }
    }

    public sealed class ShownItem
    {
        public readonly string Action;
        public readonly string Icon;
        public readonly string Word;
        public readonly bool Stays;
        public readonly int Index;

        public ShownItem(string action, string icon, string word, bool stays, int index)
        {
            Action = action;
            Icon = icon;
            Word = word;
            Stays = stays;
            Index = index;
        }
    }

    public enum ItemProblemKind
    {
        Unknown,
        WrongList,
        OverCap,
    }

    public sealed class ItemProblem
    {
        public readonly ItemProblemKind Kind;
        public readonly int Index;
        public readonly string Line;

        public ItemProblem(ItemProblemKind kind, int index, string line)
        {
            Kind = kind;
            Index = index;
            Line = line;
        }

        public override string ToString() => Line;
    }

    public sealed class ItemListResult
    {
        public readonly List<ShownItem> Shown = new List<ShownItem>();
        public readonly List<ShownItem> Hidden = new List<ShownItem>();
        public readonly List<ItemProblem> Problems = new List<ItemProblem>();
    }
}
