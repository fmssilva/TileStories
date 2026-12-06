using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The five dimensions, fixed, in the order of every cell key (the Lab's SCOPE_DIMS). Theme (Premium, Playful: each wears one style)
    // and Mode are DESIGN; Language is the words' language; Audience and Length (the Depth) are CONTENT. A design value never varies by
    // Audience or Depth, and content never by Theme or Mode (call 37 a).
    public enum ScopeDimension
    {
        Theme = 0,
        Mode = 1,
        Lang = 2,
        Audience = 3,
        Length = 4,
    }

    // What a declared field varies by, by kind (the Lab's SCOPE_KINDS): Design = Theme x Mode; Words = Language x Audience (the
    // content's words); Ui = Language (the app's own words, the word table). A field may instead declare its own dimensions.
    public enum ScopeKind
    {
        Design,
        Words,
        Ui,
    }

    // One option per dimension: the phone's options now, the scope bar's, or one cell's. "" = not given.
    public sealed class ScopeOptions
    {
        public readonly string Theme;
        public readonly string Mode;
        public readonly string Lang;
        public readonly string Audience;
        public readonly string Length;

        public ScopeOptions(string theme = "", string mode = "", string lang = "", string audience = "", string length = "")
        {
            Theme = theme ?? "";
            Mode = mode ?? "";
            Lang = lang ?? "";
            Audience = audience ?? "";
            Length = length ?? "";
        }

        public string Get(ScopeDimension dimension)
        {
            switch (dimension)
            {
                case ScopeDimension.Theme: return Theme;
                case ScopeDimension.Mode: return Mode;
                case ScopeDimension.Lang: return Lang;
                case ScopeDimension.Audience: return Audience;
                default: return Length;
            }
        }

        public ScopeOptions With(ScopeDimension dimension, string option)
        {
            return new ScopeOptions(
                dimension == ScopeDimension.Theme ? option : Theme,
                dimension == ScopeDimension.Mode ? option : Mode,
                dimension == ScopeDimension.Lang ? option : Lang,
                dimension == ScopeDimension.Audience ? option : Audience,
                dimension == ScopeDimension.Length ? option : Length);
        }

        // These options with every option `over` gives laid on top (the Lab's Object.assign(scopeNow(), opts.at))
        public ScopeOptions Over(ScopeOptions over)
        {
            if (over == null) return this;
            var result = this;
            foreach (ScopeDimension d in ScopeDimensions.Order)
                if (over.Get(d) != "") result = result.With(d, over.Get(d));
            return result;
        }

        public override string ToString() => string.Join("|", ScopeDimensions.Order.Select(d => d + ":" + Get(d)));
    }

    // Each dimension's options, in order, read from its one owner (the theme's Themes and modes, the wall's languages, the app's
    // audiences and depths). Never copied into a field: an option added to its owner gives every field varying by that dimension a
    // new, empty cell. The Lab's scopeOptions; Unity: the plan's ScopeDimensions, built by the host from the owners' records.
    public sealed class ScopeDimensions
    {
        public static readonly ScopeDimension[] Order =
            { ScopeDimension.Theme, ScopeDimension.Mode, ScopeDimension.Lang, ScopeDimension.Audience, ScopeDimension.Length };

        private readonly Dictionary<ScopeDimension, List<string>> options = new Dictionary<ScopeDimension, List<string>>();

        public ScopeDimensions(IEnumerable<string> themes, IEnumerable<string> modes, IEnumerable<string> langs,
            IEnumerable<string> audiences, IEnumerable<string> lengths)
        {
            options[ScopeDimension.Theme] = Clean(themes);
            options[ScopeDimension.Mode] = Clean(modes);
            options[ScopeDimension.Lang] = Clean(langs);
            options[ScopeDimension.Audience] = Clean(audiences);
            options[ScopeDimension.Length] = Clean(lengths);
        }

        public IReadOnlyList<string> Options(ScopeDimension dimension) => options[dimension];

        // Every combination of the options of some dimensions (the first dimension outermost), as options (the Lab's scopeCombos)
        public List<ScopeOptions> Combos(IEnumerable<ScopeDimension> dimensions)
        {
            var result = new List<ScopeOptions> { new ScopeOptions() };
            foreach (var d in dimensions)
            {
                var next = new List<ScopeOptions>();
                foreach (var c in result)
                foreach (var o in options[d])
                    next.Add(c.With(d, o));
                result = next;
            }
            return result;
        }

        private static List<string> Clean(IEnumerable<string> list)
        {
            var result = new List<string>();
            if (list == null) return result;
            foreach (var o in list)
                if (!string.IsNullOrEmpty(o) && !result.Contains(o)) result.Add(o);
            return result;
        }
    }
}
