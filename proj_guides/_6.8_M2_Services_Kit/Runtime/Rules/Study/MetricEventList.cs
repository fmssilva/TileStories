using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // One declared feature of the event list: its events, the block that emits them, what its fields hold (the ethics text and the
    // study's reader cite it)
    public sealed class MetricEventDecl
    {
        public readonly string Feature;
        public readonly IReadOnlyList<string> Evs;
        public readonly string Block;
        public readonly string Fields;

        public MetricEventDecl(string feature, IReadOnlyList<string> evs, string block, string fields)
        {
            Feature = feature ?? "";
            Evs = evs ?? Array.Empty<string>();
            Block = block ?? "";
            Fields = fields ?? "";
        }
    }

    // The declared event list (_6.0 §4.6: v1 fixed before 17 Dec; a block adds its events when it is built, recipe 4e; Services'
    // "metric features" registry, _6.0 §2). The metrics port writes only a declared pair (MetricsEventRule.CleanDeclared). An instance
    // composed at boot from each domain's Registrations.
    public sealed class MetricEventList
    {
        private readonly List<MetricEventDecl> features = new List<MetricEventDecl>();

        public IReadOnlyList<MetricEventDecl> All => features;

        public void Register(MetricEventDecl decl)
        {
            if (decl == null || decl.Feature == "" || decl.Evs.Count == 0) throw new ArgumentException("an event needs a feature and its events");
            if (Of(decl.Feature) != null) throw new ArgumentException("event feature registered twice: " + decl.Feature);
            features.Add(decl);
        }

        public MetricEventDecl Of(string feature) => features.FirstOrDefault(f => f.Feature == feature);

        public bool IsDeclared(string feature, string ev) => Of(feature)?.Evs.Contains(ev) ?? false;
    }

    // The event list v1: M2a's row of _6.0 §4.6 (the researcher's mark: M2b). The later blocks' rows (M3 AR states, M4 time, M5 tour
    // and Ask, M6, M7, M10, M11, M12b, M13) register theirs when built. The committed Lab logs consent, error, a card's and a route's
    // open, a scene, a keepsake, the answers (feedback/*.js fbLog); the names of the new pairs follow the Lab's round L2e draft, to be
    // re-checked when L2e commits (README part 5, hand-off).
    public static class EventListV1
    {
        public static IReadOnlyList<MetricEventDecl> M2a => new[]
        {
            new MetricEventDecl("session", new[] { "start", "end" }, "M2a",
                "start: the profile (aud, look, len, lang), what = the adaptation switch (adapt=on | adapt=off); end: ms = the session's length"),
            new MetricEventDecl("app", new[] { "consent", "error" }, "M2a", "consent: what = yes | no; error: what = its first 40 characters"),
            new MetricEventDecl("place", new[] { "tap" }, "M2a", "what = the place's id"),
            new MetricEventDecl("card", new[] { "open", "close" }, "M2a", "what = the place's id; close: ms = the dwell, n = the blocks reached"),
            new MetricEventDecl("search", new[] { "use" }, "M2a", "what = text | voice | filter (never the words typed)"),
            new MetricEventDecl("frame", new[] { "perf" }, "M2a", "ms = the frame time's p95 over the last minute; what = the thermal state (none | imminent | throttling)"),
            new MetricEventDecl("study", new[] { "mark" }, "M2b", "what = the researcher's mark (its number)"),
        };

        public static MetricEventList Registry(IEnumerable<MetricEventDecl> decls = null)
        {
            var l = new MetricEventList();
            foreach (var d in decls ?? M2a) l.Register(d);
            return l;
        }

        // The session start's what: the adaptation switch (recorded at the session's start; how the study uses it is decided later)
        public static string StartWhat(bool adaptationOn) => adaptationOn ? "adapt=on" : "adapt=off";
    }
}
