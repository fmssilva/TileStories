using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // Why an item is left out for some options (the Editor dims it with its reason)
    [Flags]
    public enum ShownOff
    {
        None = 0,
        Length = 1,
        Audience = 2,
    }

    // The tag a write changes (the Editor's one widget, kTags)
    public enum ShownTag
    {
        Importance,
        MoreImportance,
        Never,
        Audience,
    }

    // What shows (the Lab's core/scope.js scopeImp, depthLevelOf, depthTh, scopeTagsOff, scopeShown, scopeShownSome, stepImp,
    // stepShown, scopeTagSet): the ONE reader and the ONE write of ShownTags, as ProfileValues is of the cells. No reader looks at a
    // Depth level's own data. The Depth levels are references, never targets: Quick tells importance 1-3, Normal 1-6, Deep all
    // (App > 1.1 Depth > Tells). A place's own level (its hierarchy rank) is the wall's rule, not here.
    public static class ShownRule
    {
        public const string Never = "none";

        // The Depth levels' thresholds, the shortest first (Unity ids; the Lab keys Normal as classic: ProfileValues.FromLab)
        public static readonly IReadOnlyList<KeyValuePair<string, int>> DepthLevels = new[]
        {
            new KeyValuePair<string, int>("quick", 3),
            new KeyValuePair<string, int>("normal", 6),
            new KeyValuePair<string, int>("deep", 10),
        };

        // An item's importance: its own (1-10, rounded), else 1 (for every Depth)
        public static int Importance(ShownTags tags)
        {
            return tags != null && tags.imp >= 1 && tags.imp <= 10 ? tags.imp : 1;
        }

        // The first Depth level that tells an importance (Quick for 1-3, Normal for 4-6, Deep for 7-10)
        public static string DepthLevelOf(int importance)
        {
            foreach (var l in DepthLevels)
                if (importance <= l.Value) return l.Key;
            return DepthLevels[DepthLevels.Count - 1].Key;
        }

        // A Depth level's threshold (an unknown one tells everything)
        public static int Threshold(string length)
        {
            foreach (var l in DepthLevels)
                if (l.Key == length) return l.Value;
            return 10;
        }

        // The dimensions an item's tags leave it out of for these options; noImportance: the importance is the caller's (a step with
        // its own words reads its block for the audience and Never only)
        public static ShownOff Off(ShownTags tags, ScopeOptions options, bool noImportance = false)
        {
            var off = ShownOff.None;
            if (tags != null && tags.len == Never) off |= ShownOff.Length;
            else if (!noImportance && options.Length != "" && Importance(tags) > Threshold(options.Length)) off |= ShownOff.Length;
            if (tags != null && tags.aud != null && tags.aud.Count > 0 && !tags.aud.Contains(options.Audience)) off |= ShownOff.Audience;
            return off;
        }

        public static bool IsShown(ShownTags tags, ScopeOptions options, bool noImportance = false) =>
            Off(tags, options, noImportance) == ShownOff.None;

        // Shown for at least one audience and Depth (a step at rest: the saved place's numbering, the tour's end step)
        public static bool ShownForSome(ShownTags tags, ScopeDimensions dimensions)
        {
            return dimensions.Combos(new[] { ScopeDimension.Audience, ScopeDimension.Length }).Any(o => IsShown(tags, o));
        }

        // A guide step's importance: its own when it has one, else the block or story row it reads
        public static int StepImportance(ShownTags step, ShownTags item) =>
            step != null && step.imp >= 1 ? Importance(step) : Importance(item);

        // A guide step told at these options: Never and the audience on itself and on its item, its importance against the Depth
        public static bool StepShown(ShownTags step, ShownTags item, ScopeOptions options)
        {
            if (!IsShown(step, options, true) || (item != null && !IsShown(item, options, true))) return false;
            return options.Length == "" || StepImportance(step, item) <= Threshold(options.Length);
        }

        // The one write of a tag. Importance and MoreImportance: 1-10, anything else clears it (for every Depth). Never: "none" sets
        // it, anything else shows it again. Audience: that audience toggled; the last one left is kept (an item for no audience is
        // Never) and returns false; every audience is stored as none. Tags left empty become null (no key: for everyone).
        public static bool Set(ref ShownTags tags, ShownTag tag, string value, IReadOnlyList<string> audiences)
        {
            var t = tags ?? new ShownTags();
            switch (tag)
            {
                case ShownTag.Importance:
                case ShownTag.MoreImportance:
                {
                    int n = double.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var d)
                        ? (int)Math.Floor(d + 0.5) : 0;
                    if (n < 1 || n > 10) n = 0;
                    if (tag == ShownTag.Importance) t.imp = n;
                    else t.more = n;
                    break;
                }
                case ShownTag.Never:
                    t.len = value == Never ? Never : "";
                    break;
                case ShownTag.Audience:
                {
                    var current = t.aud != null && t.aud.Count > 0 ? new List<string>(t.aud) : new List<string>(audiences);
                    if (current.Contains(value))
                    {
                        if (current.Count < 2) return false;
                        current.Remove(value);
                    }
                    else current.Add(value);
                    current = audiences.Where(current.Contains).ToList();
                    t.aud = current.Count == audiences.Count ? null : current;
                    break;
                }
            }
            bool empty = t.imp == 0 && t.more == 0 && string.IsNullOrEmpty(t.len) && (t.aud == null || t.aud.Count == 0) &&
                (t.interests == null || t.interests.Count == 0);
            tags = empty ? null : t;
            return true;
        }
    }
}
