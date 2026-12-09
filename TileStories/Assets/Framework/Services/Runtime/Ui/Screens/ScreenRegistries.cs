using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The screen, overlay, section and foot-control registries.
    // One screen of the app (the Lab's screen/router.js screenDef): its key, its Editor name, the screen whose frame it draws in ("main":
    // a page over the card's frame, the main screen's own layers hidden; "" its own) and its owner (the domain that registers it).
    public sealed class ScreenDef
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string Over;
        public readonly string Owner;

        public ScreenDef(string key, string name, string over = "", string owner = "")
        {
            Key = key ?? "";
            Name = name ?? "";
            Over = over ?? "";
            Owner = owner ?? "";
        }
    }

    // How an overlay stands on the screen: floating (grows from the button that opened it), a sheet from the foot, or a whole page
    public enum OverlayPresentation
    {
        Floating,
        Sheet,
        Page,
    }

    // One overlay (the Lab's overlayDef): its key, its Editor name, whether it covers the main screen's chrome while open (the Lab's
    // mainOn: Ask, Settings and Contents do; the ✦ menu, Things to try, How we know and Credits leave it), its owner, how it stands per
    // screen format (Presentation: one for every format, a format of ScreenFormats in ByFormat taking its own) and whether its owner
    // declares it lit (Cta: the App tab's Panel CTA state, DC-55)
    public sealed class OverlayDef
    {
        public readonly string Key;
        public readonly string Name;
        public readonly bool HidesChrome;
        public readonly string Owner;
        public readonly OverlayPresentation Presents;
        public readonly IReadOnlyDictionary<string, OverlayPresentation> ByFormat;
        public readonly bool Cta;

        public OverlayDef(string key, string name, bool hidesChrome = false, string owner = "", OverlayPresentation presents = OverlayPresentation.Sheet,
            IReadOnlyDictionary<string, OverlayPresentation> byFormat = null, bool cta = false)
        {
            Key = key ?? "";
            Name = name ?? "";
            HidesChrome = hidesChrome;
            Owner = owner ?? "";
            Presents = presents;
            ByFormat = byFormat ?? new Dictionary<string, OverlayPresentation>();
            Cta = cta;
        }

        // How it stands on a format (a ScreenFormats key): the format's own, else the one for every format
        public OverlayPresentation Presentation(string format) =>
            format != null && ByFormat.TryGetValue(format, out var p) ? p : Presents;
    }

    // A registry of keyed things (the one registry idiom, _6.0 §2: built at boot by AppShell from each domain's Registrations, reset by
    // StaticState): registration order kept, an empty or doubled key an error at boot naming both
    public class KeyedRegistry<T> where T : class
    {
        private readonly string what;
        private readonly Func<T, string> keyOf, nameOf;
        private readonly List<T> defs = new List<T>();
        private readonly Dictionary<string, T> byKey = new Dictionary<string, T>();

        protected KeyedRegistry(string what, Func<T, string> keyOf, Func<T, string> nameOf)
        {
            this.what = what;
            this.keyOf = keyOf;
            this.nameOf = nameOf;
        }

        public IReadOnlyList<T> All => defs;

        public void Register(T def)
        {
            if (def == null) throw new ArgumentNullException(nameof(def));
            string key = keyOf(def);
            if (key == "") throw new ArgumentException(what + ": one needs a key (" + (nameOf(def) != "" ? nameOf(def) : "no name") + ")");
            if (byKey.ContainsKey(key))
                throw new ArgumentException(what + ": \"" + key + "\" is registered twice (" + nameOf(byKey[key]) + "; " + nameOf(def) + ")");
            defs.Add(def);
            byKey[key] = def;
        }

        public T Find(string key) => key != null && byKey.TryGetValue(key, out var d) ? d : null;

        public bool Has(string key) => Find(key) != null;

        // The guard's lines: each one with no Editor name
        public List<string> Problems() => defs.Where(d => nameOf(d) == "").Select(d => what + ": \"" + keyOf(d) + "\" has no name for the Editor").ToList();
    }

    // The app's screens (Services.Ui; the Lab's SCREEN): AppShell registers its own (start, explore, you), each domain its pages (the card's
    // story, kpage, term; the media's viewer, gallery, compare, model, pano; the album; Geo's city)
    public sealed class ScreenRegistry : KeyedRegistry<ScreenDef>
    {
        public ScreenRegistry() : base("screens", d => d.Key, d => d.Name) { }
    }

    // The app's overlays (Services.Ui; the Lab's OVERLAY): Settings, Contents, the ✦ menu, Ask, Things to try, How we know, Credits
    public sealed class OverlayRegistry : KeyedRegistry<OverlayDef>
    {
        public OverlayRegistry() : base("overlays", d => d.Key, d => d.Name) { }
    }

    // What a section is asked about: All = the Editor's plan (Choose's questions whether or not the visitor answered Who's exploring)
    public sealed class SectionContext
    {
        public bool All;
    }

    // One section of a host screen (the Lab's sectionDef, round L2c; _6.0 §2 SectionRegistry): its key, its Editor name and line, its own
    // On / Off (Switch: null = none; the owner reads its own data, as the Lab's `on` path), why it is never off (Fixed: accessibility;
    // "" = it may be), where its On is edited when another element holds it (Node: the Lab's `at`), whether the moment offers it
    // (Offers: null = always), and its owner. Its drawing is its owner's view, never the registry's.
    public sealed class SectionDef
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string Line;
        public readonly Func<bool> Switch;
        public readonly string Fixed;
        public readonly string Node;
        public readonly Func<SectionContext, bool> Offers;
        public readonly string Owner;
        // the page a question sits on in a two-page Choose ("look" | "visit"; "" = the visit's: the Lab's chsPageOf)
        public readonly string Page;

        public SectionDef(string key, string name, string line = "", Func<bool> sw = null, string fixedWhy = "", string node = "",
            Func<SectionContext, bool> offers = null, string owner = "", string page = "")
        {
            Page = page ?? "";
            Key = key ?? "";
            Name = name ?? "";
            Line = line ?? "";
            Switch = sw;
            Fixed = fixedWhy ?? "";
            Node = node ?? "";
            Offers = offers;
            Owner = owner ?? "";
        }

        public bool IsFixed => Fixed != "";
    }

    // The screens' sections, by host (Services.Ui; the Lab's SECTION): "onboarding" (Choose's questions), "settings" (its areas), "explore"
    // (its sections); a domain registers its own (Downloads: Services' packs; Stories, Games, Moments: theirs)
    public sealed class SectionRegistry
    {
        public const string Onboarding = "onboarding", Settings = "settings", Explore = "explore";
        private readonly Dictionary<string, List<SectionDef>> byHost = new Dictionary<string, List<SectionDef>>();

        public void Register(string host, SectionDef def)
        {
            if (def == null) throw new ArgumentNullException(nameof(def));
            if (string.IsNullOrEmpty(host) || def.Key == "") throw new ArgumentException("sections: a section needs a host and a key (" + def.Name + ")");
            if (!byHost.TryGetValue(host, out var list)) byHost[host] = list = new List<SectionDef>();
            var twin = list.FirstOrDefault(d => d.Key == def.Key);
            if (twin != null) throw new ArgumentException("sections: \"" + host + " › " + def.Key + "\" is registered twice (" + twin.Name + "; " + def.Name + ")");
            list.Add(def);
        }

        public SectionDef Find(string host, string key) =>
            host != null && byHost.TryGetValue(host, out var list) ? list.FirstOrDefault(d => d.Key == key) : null;

        // A host's sections in registration order (the Editor's + Add)
        public IReadOnlyList<SectionDef> Of(string host) => host != null && byHost.TryGetValue(host, out var list) ? list : (IReadOnlyList<SectionDef>)Array.Empty<SectionDef>();

        public IEnumerable<string> Hosts => byHost.Keys;
    }

    // A host's sections as it shows them now (the Lab's sectionsOf): the author's order; an item Off, a section no domain registers, one
    // whose own switch is Off or that the moment does not offer is left out. A fixed section always shows (accessibility: the text size,
    // Reduce motion): Off in the list or missing from it, it is kept (at the end when missing) and the Editor warns. Pure.
    public static class SectionRule
    {
        public static List<string> Shown(IReadOnlyList<SectionItem> items, SectionRegistry registry, string host, SectionContext ctx = null)
        {
            if (registry == null) throw new ArgumentNullException(nameof(registry));
            ctx = ctx ?? new SectionContext();
            var result = new List<string>();
            foreach (var it in items ?? Array.Empty<SectionItem>())
            {
                var s = it == null ? null : registry.Find(host, it.section);
                if (s == null || result.Contains(s.Key)) continue;
                if (s.IsFixed) { result.Add(s.Key); continue; }
                if (!it.on) continue;
                if (s.Switch != null && !s.Switch()) continue;
                if (s.Offers != null && !s.Offers(ctx)) continue;
                result.Add(s.Key);
            }
            foreach (var s in registry.Of(host))
                if (s.IsFixed && !result.Contains(s.Key)) result.Add(s.Key);
            return result;
        }

        // The Editor's lines for a host's list as written: an unknown section, one listed twice, a fixed one Off or missing
        public static List<string> Problems(IReadOnlyList<SectionItem> items, SectionRegistry registry, string host, string listName)
        {
            var result = new List<string>();
            var seen = new HashSet<string>();
            foreach (var it in items ?? Array.Empty<SectionItem>())
            {
                if (it == null) continue;
                var s = registry.Find(host, it.section);
                if (s == null) { result.Add(listName + ": \"" + it.section + "\" is not a section of " + host + " (no feature registers it)"); continue; }
                if (!seen.Add(s.Key)) result.Add(listName + ": " + s.Name + " is listed twice (the first counts)");
                else if (s.IsFixed && !it.on) result.Add(listName + ": " + s.Name + " is never off (" + s.Fixed + "): it still shows");
            }
            foreach (var s in registry.Of(host))
                if (s.IsFixed && !seen.Contains(s.Key)) result.Add(listName + ": " + s.Name + " is missing; it shows at the end (" + s.Fixed + ")");
            return result;
        }
    }

    // The router port (Services.Ui; _6.0 §2): what a lower domain asks of the screens, never naming AppShell. AppShell's router implements it
    // over RouterRule; the card, the media, the album and Geo go to their pages and overlays through it.
    public interface IScreenRouter
    {
        string View { get; }
        string Stop { get; }
        void Go(string screen, string stop = null, bool reset = false);
        void SheetTo(string stop);
        bool Open(string overlay);
        bool Close(string overlay);
        bool IsOpen(string overlay);
        string Back();
    }
}
