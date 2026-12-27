// The screen, overlay, section and foot-control registries.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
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

    public enum OverlayPresentation
    {
        Floating,
        Sheet,
        Page,
    }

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

        public OverlayPresentation Presentation(string format) =>
            format != null && ByFormat.TryGetValue(format, out var p) ? p : Presents;
    }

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

        public List<string> Problems() => defs.Where(d => nameOf(d) == "").Select(d => what + ": \"" + keyOf(d) + "\" has no name for the Editor").ToList();
    }

    public sealed class ScreenRegistry : KeyedRegistry<ScreenDef>
    {
        public ScreenRegistry() : base("screens", d => d.Key, d => d.Name) { }
    }

    public sealed class OverlayRegistry : KeyedRegistry<OverlayDef>
    {
        public OverlayRegistry() : base("overlays", d => d.Key, d => d.Name) { }
    }

    public sealed class SectionContext
    {
        public bool All;
    }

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

        public IReadOnlyList<SectionDef> Of(string host) => host != null && byHost.TryGetValue(host, out var list) ? list : (IReadOnlyList<SectionDef>)Array.Empty<SectionDef>();

        public IEnumerable<string> Hosts => byHost.Keys;
    }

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

        void Visit(string address, string kind, string jump = "", bool start = false, object state = null);
        void Keep(string address, object state, string now = null);
        bool ReturnTo(string address);
        void ClosePath();
        string Here { get; }
        PathCrumbNames Crumb();
        IReadOnlyList<PathRow> List();
        void BeginGuide();
        void EndGuide();
        event Action<string, object> PageReturned;
        event Action PathChanged;
    }

    public sealed class PathCrumbNames
    {
        public string Base = "", BaseKey = "", Place = "", Previous = "";
        public int Skipped, Pages;
    }

    public static class PathJump
    {
        public const string Child = "", Link = "link", Guide = "guide", Place = "place";
    }

    public sealed class PathRow
    {
        public string Address = "", Name = "", Kind = "", Jump = "", From = "", Picture = "";
        public string Icon = "";
        public bool Here, Start;
    }

    public static class PathList
    {
        public const string Overlay = "path";
    }
}
