using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // One declared field (a row of the Lab's SCOPE_FIELDS): its path (a template: "*" matches any one key or index), what it varies
    // by (its kind, or the dimensions the row declares itself) and, for a design field, the style's own value (what an empty cell
    // shows: Playful's Cobalt accent, the theme's token for that style).
    public sealed class ScopeField
    {
        public readonly string Path;
        // The kind, or null for a field that declares its own dimensions
        public readonly ScopeKind? Kind;
        // The dimensions it varies by, always in the fixed order
        public readonly IReadOnlyList<ScopeDimension> Dimensions;
        private readonly Func<ScopeOptions, string> own;

        public ScopeField(string path, ScopeKind kind, Func<ScopeOptions, string> own = null)
        {
            Path = path ?? "";
            Kind = kind;
            Dimensions = InOrder(DimensionsOf(kind));
            this.own = own;
        }

        public ScopeField(string path, params ScopeDimension[] dimensions)
        {
            Path = path ?? "";
            Kind = null;
            Dimensions = InOrder(dimensions ?? new ScopeDimension[0]);
        }

        // A design field: an empty cell shows the style's own value (call 37 b)
        public bool IsDesign => Kind == ScopeKind.Design;

        // A word field (kind Words or Ui): its key is its options alone, a fill stays in its language, and the empty-cell list skips
        // it (the words are counted by the one word list)
        public bool IsWord => Kind == ScopeKind.Words || Kind == ScopeKind.Ui;

        // The style's own value for some options: the declaration's, else "" (the Lab's scopeOwn)
        public string Own(ScopeOptions options) => own != null ? own(options) ?? "" : "";

        // One value per style (a component option's def): {premium: "tint", playful: "fill"}; a style it lacks gives ""
        public static Func<ScopeOptions, string> OwnByStyle(IReadOnlyDictionary<string, string> byStyle)
        {
            return o => byStyle != null && byStyle.TryGetValue(o.Style, out var v) ? v : "";
        }

        // The same value for every style
        public static Func<ScopeOptions, string> OwnValue(string value) => o => value ?? "";

        public static IReadOnlyList<ScopeDimension> DimensionsOf(ScopeKind kind)
        {
            switch (kind)
            {
                case ScopeKind.Design: return new[] { ScopeDimension.Style, ScopeDimension.Mode };
                case ScopeKind.Words: return new[] { ScopeDimension.Lang, ScopeDimension.Audience };
                default: return new[] { ScopeDimension.Lang };
            }
        }

        private static IReadOnlyList<ScopeDimension> InOrder(IEnumerable<ScopeDimension> dimensions)
        {
            var set = new HashSet<ScopeDimension>(dimensions);
            return ScopeDimensions.Order.Where(set.Contains).ToArray();
        }
    }

    // The declarations: which field a path is (the Lab's SCOPE_FIELDS, scopeDeclare, scopeField, scopeDims). A declaration that names
    // the path in full wins over a template, so one word of a table can be declared apart from the rest. Remembered per path; a new
    // declaration clears what was remembered.
    public sealed class ScopeDeclarations
    {
        // The theme's 14 design knobs, the slots a style's look sets (the Lab's SCOPE_KNOB_SLOTS; app and wall theme fields)
        public static readonly string[] KnobSlots =
            { "accent", "roundness", "density", "glass", "motion", "edges", "cards", "shadows", "focus",
              "depth", "voice", "motif", "buttons", "wobble" };

        private readonly List<ScopeField> fields = new List<ScopeField>();
        private readonly Dictionary<string, ScopeField> remembered = new Dictionary<string, ScopeField>();

        public IReadOnlyList<ScopeField> Fields => fields;

        public void Declare(ScopeField field)
        {
            fields.Add(field);
            remembered.Clear();
        }

        // The declaration a path matches, or null when the path declares nothing
        public ScopeField Find(string path)
        {
            path = path ?? "";
            if (remembered.TryGetValue(path, out var known)) return known;
            ScopeField found = fields.FirstOrDefault(f => f.Path == path) ?? fields.FirstOrDefault(f => Matches(f.Path, path));
            remembered[path] = found;
            return found;
        }

        // The dimensions a path varies by, in the fixed order, or null when the path declares nothing
        public IReadOnlyList<ScopeDimension> DimensionsOf(string path) => Find(path)?.Dimensions;

        // A template matches a path segment by segment ("*" any one segment)
        public static bool Matches(string template, string path)
        {
            var a = (template ?? "").Split('.');
            var b = (path ?? "").Split('.');
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != "*" && a[i] != b[i]) return false;
            return true;
        }
    }
}
