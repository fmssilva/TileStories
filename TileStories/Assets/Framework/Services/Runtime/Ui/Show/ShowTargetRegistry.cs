using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The app's ONE registry of show targets (DC-211), built at boot like the action registry (AppShowTargets): each domain registers
    // the resolver of its prefixes; a path resolves segment by segment, root to leaf, each by its prefix's resolver ("@" areas by their
    // parent's). The guide's show action, a tour step's cue (U-DC16) and the agent's list_targets / show (M15) all read it.
    public sealed class ShowTargetRegistry
    {
        // One row of List: the list_targets contract (read only)
        public readonly struct Row
        {
            public readonly string Path, Name, Kind;
            public readonly bool InView;
            public Row(string path, string name, string kind, bool inView) { Path = path; Name = name; Kind = kind; InView = inView; }
        }

        public const int ListMax = 60;

        private readonly Dictionary<string, IShowResolver> _byPrefix = new Dictionary<string, IShowResolver>();

        public IReadOnlyCollection<string> Prefixes => _byPrefix.Keys;

        // The last Resolve's error ("" when it resolved): what the guide answers a wrong id with (DC-213)
        public string LastError { get; private set; } = "";

        // Register a resolver for a prefix: a prefix another domain registered is an error at boot (as ActionRegistry's keys)
        public void Register(string prefix, IShowResolver resolver)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            if (string.IsNullOrEmpty(prefix) || prefix == ShowTarget.Area) throw new ArgumentException("show targets: a resolver needs a prefix");
            if (_byPrefix.ContainsKey(prefix)) throw new ArgumentException("show targets: \"" + prefix + ":\" is registered twice");
            _byPrefix[prefix] = resolver;
        }

        public bool Has(string prefix) => prefix != null && _byPrefix.ContainsKey(prefix);

        // The nodes of `path`, root to leaf; a path that does not start with a root is read under `here`'s root ("b:x" on the card in
        // view). Null with the error (also LastError): no resolver for a prefix (naming who registers it), an unknown id (naming what exists)
        public List<ShowNode> Resolve(string path, string here, out string error)
        {
            var segments = ShowTarget.Parse(path, out error);
            if (segments != null && segments.Count > 0 && !ShowTarget.IsRoot(segments[0].Prefix))
            {
                var root = ShowTarget.Parse(here);
                if (root == null || root.Count == 0 || !ShowTarget.IsRoot(root[0].Prefix))
                {
                    error = "\"" + path + "\" needs a place: nothing is in view";
                    segments = null;
                }
                else segments.Insert(0, root[0]);
            }
            var nodes = segments == null ? null : Walk(segments, out error);
            LastError = nodes == null ? error : "";
            return nodes;
        }

        public List<ShowNode> Resolve(string path, string here = "") => Resolve(path, here, out _);

        private List<ShowNode> Walk(List<ShowTarget.Segment> segments, out string error)
        {
            error = "";
            var nodes = new List<ShowNode>();
            ShowNode parent = null;
            foreach (var segment in segments)
            {
                string prefix = segment.IsArea ? parent?.Prefix : segment.Prefix;
                if (parent == null && !ShowTarget.IsRoot(segment.Prefix))
                {
                    error = "\"" + segment + "\" cannot start a path (start with " + string.Join(" or ", ShowTarget.Roots.Select(r => r + ":")) + ")";
                    return null;
                }
                if (prefix == null || !_byPrefix.TryGetValue(prefix, out var resolver))
                {
                    error = "no resolver for " + segment.Prefix + ":" + (ShowTarget.Owners.TryGetValue(segment.Prefix, out var owner) ? " - " + owner + " registers it" : "");
                    return null;
                }
                var node = resolver.Resolve(parent, segment, out string why);
                if (node == null)
                {
                    error = !string.IsNullOrEmpty(why) ? why : Unknown(parent, segment);
                    return null;
                }
                nodes.Add(node);
                parent = node;
            }
            return nodes;
        }

        // "no b:x in Ribeira Palace; there is: Quick facts (b:b_facts), Gallery (b:b_gal)"
        private string Unknown(ShowNode parent, ShowTarget.Segment segment)
        {
            var names = Children(parent).Where(n => n.Prefix == segment.Prefix).Select(n => n.Name + " (" + n.Prefix + ":" + n.Id + ")").ToList();
            return "no " + segment + (parent != null ? " in " + parent.Name : "") + "; " + (names.Count > 0 ? "there is: " + string.Join(", ", names) : "there is none");
        }

        // The same nodes on the tree's own path (list_targets' paths): a level a short path skipped is put back -- poi:x/b:y names the
        // block the card holds in its section, so it becomes poi:x/s:<section>/b:y (the hand taps that section's bar item, DC-179). A
        // node found at no deeper level stays as it is
        public List<ShowNode> Expand(List<ShowNode> nodes)
        {
            if (nodes == null || nodes.Count < 2) return nodes;
            var segments = new List<ShowTarget.Segment>();
            var first = ShowTarget.Parse(nodes[0].Path);
            if (first == null || first.Count == 0) return nodes;
            segments.Add(first[0]);
            var parent = nodes[0];
            bool changed = false;
            for (int i = 1; i < nodes.Count; i++)
            {
                var node = nodes[i];
                var own = ShowTarget.Parse(node.Path);
                var last = own != null && own.Count > 0 ? own[own.Count - 1] : default;
                if (!last.IsArea && !Children(parent).Any(c => c.Prefix == node.Prefix && c.Id == node.Id))
                {
                    var holder = Children(parent).FirstOrDefault(c => Children(c).Any(g => g.Prefix == node.Prefix && g.Id == node.Id));
                    if (holder != null)
                    {
                        segments.Add(new ShowTarget.Segment(holder.Prefix, holder.Id));
                        changed = true;
                    }
                }
                segments.Add(last);
                parent = node;
            }
            if (!changed) return nodes;
            var full = Walk(segments, out _);
            return full ?? nodes;
        }

        // The nodes under a node, by its prefix's resolver (none for an unknown one)
        public IReadOnlyList<ShowNode> Children(ShowNode node) =>
            node != null && _byPrefix.TryGetValue(node.Prefix, out var r) ? r.Children(node) ?? Array.Empty<ShowNode>() : Array.Empty<ShowNode>();

        // The place's targets, root first and depth first, at most `max` rows (list_targets: the place + what is in view; read only)
        public List<Row> List(string place, int max = ListMax)
        {
            var rows = new List<Row>();
            var root = Resolve(ShowTarget.Child("", ShowTarget.Place, place ?? ""));
            if (root == null) return rows;
            var stack = new Stack<ShowNode>();
            stack.Push(root[root.Count - 1]);
            while (stack.Count > 0 && rows.Count < max)
            {
                var node = stack.Pop();
                rows.Add(new Row(node.Path, node.Name, node.Kind, node.InView));
                var children = Children(node);
                for (int i = children.Count - 1; i >= 0; i--) stack.Push(children[i]);
            }
            return rows;
        }
    }
}
