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

    // The button colour family an action wears (the Lab's ACTION_ROLES, components/buttons.js; the theme's --ts-role-<role> tokens):
    // None = the neutral button
    public enum ActionRole
    {
        None,
        Story,
        Guide,
        Save,
        Media,
        Play,
    }

    // The role of each action key the Lab names (ACTION_ROLES): an ActionDef that declares none takes its key's here
    public static class ActionRoles
    {
        public static readonly IReadOnlyDictionary<string, ActionRole> ByKey = new Dictionary<string, ActionRole>
        {
            ["card"] = ActionRole.Story, ["take"] = ActionRole.Story, ["story"] = ActionRole.Story,
            ["tour"] = ActionRole.Guide, ["guide"] = ActionRole.Guide, ["ask"] = ActionRole.Guide,
            ["save"] = ActionRole.Save,
            ["media"] = ActionRole.Media, ["then_now"] = ActionRole.Media, ["gallery"] = ActionRole.Media, ["model_screen"] = ActionRole.Media,
            ["pano"] = ActionRole.Media,
            ["quiz"] = ActionRole.Play, ["game"] = ActionRole.Play, ["play"] = ActionRole.Play,
        };

        public static ActionRole Of(string key) => key != null && ByKey.TryGetValue(key, out var r) ? r : ActionRole.None;
    }

    // A pinned action's place in its list when it is offered: nowhere special, or first (What next? first after a tour)
    public enum ActionPin
    {
        None,
        First,
    }

    // What an action is asked about: the place it is offered on (its id, its card), why and from where it runs, the list's host,
    // and the facts its host knows (the place's media, whether it is walkable, a tour's step: "then_now", "gallery", "walkable",
    // "tour_step:5/13"). An action's offers and label read only this; the registry never names a domain's type.
    public sealed class ActionContext
    {
        public string Place = "";
        public string Card = "";
        public string Why = "";
        public string From = "";
        public string Host = "";
        public IReadOnlyCollection<string> Facts = Array.Empty<string>();
        // The action's arguments by name (a show's block, point and words; the guide's agent tools hand theirs here, M15)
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

    // One action of the app's ONE action registry (the Lab's screen/router.js actionDef; _6.0 §2): what a button, a menu entry or an
    // offer does. Its key, its name in the Editor, its default icon and words, the lists it fits, and its dynamic parts:
    //   - Offers(ctx): whether the place (or the moment) offers it; null = always;
    //   - Label(ctx): words that carry state ("Continue: step 5 of 13"); null or "" = its words;
    //   - Pin: First puts it at the head of its list whenever it is offered;
    //   - Stays: running it keeps its host open (On tap's Save and Media);
    //   - Role: its button colour family; one it does not declare is its key's in ActionRoles (the Lab's actionRole);
    //   - Opens: the overlay it opens (an OverlayRegistry key, the Editor's 1.3.1 Opens; "" = none): a button keeps only the action's key;
    //   - Run(ctx): what it does (the domain's own code; false = it could not).
    // A domain's Host registers its actions at boot (ActionRegistry.Register); a list's host never names a key.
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
            bool stays = false, IReadOnlyList<ActionScope> scopes = null, ActionRole? role = null, string opens = "")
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
            Role = role ?? ActionRoles.Of(key);
        }

        public bool Fits(ActionScope scope)
        {
            if (Scopes.Count == 0) return true;
            foreach (var s in Scopes)
                if (s == scope) return true;
            return false;
        }
    }

    // A list's declaration, in its owner's code (never data): its name in the Editor ("On tap › Buttons"), the kind of list it is
    // (which actions fit), and its cap (0 = none). Over the cap is a warning, never a lock.
    public sealed class ItemListSpec
    {
        public readonly string Name;
        public readonly ActionScope Scope;
        public readonly int Max;
        // the singular for the Editor's lines ("button", "entry")
        public readonly string ItemWord;

        public ItemListSpec(string name, ActionScope scope, int max, string itemWord = "item")
        {
            Name = name ?? "";
            Scope = scope;
            Max = max;
            ItemWord = string.IsNullOrEmpty(itemWord) ? "item" : itemWord;
        }
    }

    // One item as its host shows it now: the action, its icon and its words (the label's state, else the item's, else the action's),
    // whether it keeps the host open, and its place in the author's list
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

    // Why an item of the author's list is not shown, or a warning on the whole list
    public enum ItemProblemKind
    {
        // its action is registered by no domain: skipped
        Unknown,
        // its action does not fit this kind of list: skipped
        WrongList,
        // more items than the cap: the ones past it are not shown
        OverCap,
    }

    // One problem, its line in English naming the list and the item (an Editor message names things, never ids)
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

    // A list resolved for its host: the items shown (at most the cap), the ones past the cap, and every problem met. Nothing is
    // dropped silently: an unknown item is a problem, a hidden one is listed and warned.
    public sealed class ItemListResult
    {
        public readonly List<ShownItem> Shown = new List<ShownItem>();
        public readonly List<ShownItem> Hidden = new List<ShownItem>();
        public readonly List<ItemProblem> Problems = new List<ItemProblem>();
    }
}
