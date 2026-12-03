using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // One part a language's grammar pack lacks (Languages > 8.1 Ready for visitors)
    public readonly struct LanguagePackGap
    {
        public readonly string Part;
        public readonly string What;

        public LanguagePackGap(string part, string what)
        {
            Part = part;
            What = what;
        }
    }

    // The grammar packs' registry (the Lab's langPacks, langPack, langPackMissing): each owner registers its per-language rules and
    // their plain form. A language with no pack gets the plain form (the name as written, no reading of dates), never English's
    // (merge plan call 13). Owners: Services (the serial comma), the words (a name's article), the guide, the guidance, the agent.
    public sealed class LanguagePacks
    {
        // The comma before a list's last item (English's serial comma); owner: this service
        public const string ListSerial = "list.serial";

        private sealed class Part
        {
            public Dictionary<string, object> By;
            public object Plain;
            public string What;
        }

        private readonly Dictionary<string, Part> parts = new Dictionary<string, Part>();
        private readonly List<string> order = new List<string>();

        // The registry with this service's own part (list.serial: English yes, Portuguese no, plain no)
        public static LanguagePacks WithServiceParts()
        {
            var packs = new LanguagePacks();
            packs.Add(ListSerial, new Dictionary<string, object> { { "en", true }, { "pt", false } }, false,
                "the comma before a list's last item");
            return packs;
        }

        public void Add(string part, IDictionary<string, object> byLanguage, object plain, string what = "")
        {
            if (!parts.ContainsKey(part)) order.Add(part);
            parts[part] = new Part
            {
                By = new Dictionary<string, object>(byLanguage ?? new Dictionary<string, object>()),
                Plain = plain,
                What = string.IsNullOrEmpty(what) ? part : what,
            };
        }

        public bool Has(string part) => parts.ContainsKey(part);

        // One part of a language's pack, or its plain form; null for a part nobody registered
        public object Get(string part, string lang)
        {
            if (!parts.TryGetValue(part, out var p)) return null;
            return p.By.TryGetValue(lang ?? "", out var v) ? v : p.Plain;
        }

        // What a language's pack lacks, in the order the parts joined
        public List<LanguagePackGap> Missing(string lang)
        {
            return order.Where(k => !parts[k].By.ContainsKey(lang ?? "")).Select(k => new LanguagePackGap(k, parts[k].What)).ToList();
        }
    }
}
