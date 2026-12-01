using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The app's ONE action registry (the Lab's screen/router.js ACTION, actionDef and doAction; _6.0 §2, decision "one ActionRegistry,
    // offers included"): every button, menu entry and offer of every host is an item over it. Owned by Services.Ui; each domain's Host
    // registers its actions at boot, and the Editor's item-list rows pick from it, so a new domain action shows in every list it fits
    // with no code in the host. Plain C#, one instance per app (the boot's), kept in registration order (the Editor's dropdown).
    public sealed class ActionRegistry
    {
        private readonly List<ActionDef> defs = new List<ActionDef>();
        private readonly Dictionary<string, ActionDef> byKey = new Dictionary<string, ActionDef>();

        public IReadOnlyList<ActionDef> All => defs;

        // Register one action. An empty key, or a key another domain registered, is an error at boot (the Lab silently replaced it:
        // two domains claiming one key would make a list's button do one of two things)
        public void Register(ActionDef def)
        {
            if (def == null) throw new ArgumentNullException(nameof(def));
            if (def.Key == "") throw new ArgumentException("actions: an action needs a key (" + (def.Name != "" ? def.Name : "no name") + ")");
            if (byKey.ContainsKey(def.Key))
                throw new ArgumentException("actions: \"" + def.Key + "\" is registered twice (" + byKey[def.Key].Name + "; " + def.Name + ")");
            defs.Add(def);
            byKey[def.Key] = def;
        }

        // The action of a key, or null
        public ActionDef Find(string key) => key != null && byKey.TryGetValue(key, out var d) ? d : null;

        // The action of a key; null with the reason an item is skipped (the Editor's line names the key: no action has a name for it)
        public ActionDef Resolve(string key, out string reason)
        {
            var d = Find(key);
            reason = d != null ? "" : "\"" + (key ?? "") + "\" is not an action of the app (no feature registers it)";
            return d;
        }

        // Whether the moment offers an action: registered, and its Offers says yes (none = always)
        public bool Offered(string key, ActionContext ctx)
        {
            var d = Find(key);
            return d != null && (d.Offers == null || d.Offers(ctx ?? new ActionContext()));
        }

        // The words an action shows now: its label's state when it has one, else "" (the item's or the action's words then)
        public static string LabelNow(ActionDef def, ActionContext ctx)
        {
            if (def?.Label == null) return "";
            return def.Label(ctx ?? new ActionContext()) ?? "";
        }

        // Run an action (the Lab's doAction): false when it is unknown, not offered now, has nothing to run, or could not
        public bool Run(string key, ActionContext ctx)
        {
            var d = Find(key);
            ctx = ctx ?? new ActionContext();
            if (d == null || d.Run == null || (d.Offers != null && !d.Offers(ctx))) return false;
            return d.Run(ctx);
        }

        // The Editor's choices for a list: every action that fits it, in registration order
        public List<ActionDef> Choices(ActionScope scope) => defs.Where(d => d.Fits(scope)).ToList();

        // ActionRegistryTests' guard: every action has a name, an icon, its words and something to run; one line each, naming it
        public List<string> Problems()
        {
            var result = new List<string>();
            foreach (var d in defs)
            {
                string who = d.Name != "" ? d.Name : "\"" + d.Key + "\"";
                if (d.Name == "") result.Add(who + ": no name for the Editor");
                if (d.Icon == "") result.Add(who + ": no icon");
                if (d.Word == "") result.Add(who + ": no words");
                if (d.Run == null) result.Add(who + ": nothing to run");
            }
            return result;
        }
    }
}
