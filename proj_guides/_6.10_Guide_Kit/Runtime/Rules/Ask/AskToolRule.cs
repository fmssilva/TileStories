using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Guide
{
    // Ask's tools and their policies (the Lab's src/agent/tools.js AGTOOLS, agTools' add and only, agListPlaces; D.agent.pol). Editor
    // row guide.ask-the-mascot.its-tools (Targets and Actions in the app: list_add Suggest, set_time Auto, show_today Auto).
    //   - At most 11 tools, every id an enum of real ids (the host builds the schemas); each with its policy: Auto runs it, Suggest and
    //     Confirm offer it as a button under the answer (the visitor decides), Off leaves it out of the manifest.
    //   - Read-only tools (search_library, find, show_how) always run. With Actions off only they and show_links are offered; with
    //     link cards off show_links is not. On the wall only: highlight_points and list_add. show_how only when the guidance's App
    //     items teach something.
    //   - A call with an id that is not real is refused, and the model is told ("Error: unknown id x"); list_add takes 1 to 5 places.
    // The tools' runners (navigate, open, light, add to My list, set the time through WallTime's TimeState, show today) are the hosts'.
    // Pure.
    public static class AskToolRule
    {
        // The manifest's order (the Lab's agTools order)
        public static readonly IReadOnlyList<string> All = new[]
        {
            "search_library", "find", "show_links", "highlight_points", "list_add", "open_feature", "navigate_to", "start_tour", "show_how", "set_time", "show_today",
        };

        public static readonly IReadOnlyDictionary<string, string> Defaults = new Dictionary<string, string>
        {
            { "search_library", "auto" }, { "find", "auto" }, { "show_links", "auto" }, { "highlight_points", "auto" }, { "open_feature", "suggest" },
            { "navigate_to", "auto" }, { "list_add", "suggest" }, { "start_tour", "confirm" }, { "show_how", "auto" }, { "set_time", "auto" }, { "show_today", "auto" },
        };

        public static readonly ISet<string> ReadOnly = new HashSet<string> { "search_library", "find", "show_how" };
        public static readonly ISet<string> WallOnly = new HashSet<string> { "highlight_points", "list_add" };

        public const string OfferedReply = "Offered to the visitor as a button; they decide. Mention it in one short phrase.";

        // A tool's policy: the author's cell, else its default (Lab D.agent.pol)
        public static string PolicyOf(AskSettings s, string name)
        {
            var c = s?.policies?.FirstOrDefault(x => x != null && x.key == name);
            return c != null && c.value != "" ? c.value : Defaults.TryGetValue(name, out var d) ? d : "auto";
        }

        // Whether a tool is in the manifest now (Lab add's gates)
        public static bool Offered(string name, AskSettings s, bool onWall, bool hasHowItems)
        {
            s = s ?? new AskSettings();
            if (PolicyOf(s, name) == "off") return false;
            if (WallOnly.Contains(name) && !onWall) return false;
            if (!ReadOnly.Contains(name) && name != "show_links" && !s.actions) return false;
            if (name == "show_links" && !s.links) return false;
            if (name == "show_how" && !hasHowItems) return false;
            return true;
        }

        // The manifest's tool names, in order
        public static List<string> Manifest(AskSettings s, bool onWall, bool hasHowItems) =>
            All.Where(n => Offered(n, s, onWall, hasHowItems)).ToList();

        // Every id real (Lab only): "" when they are, "unknown id a, b", or "no ids"
        public static string CheckIds(IReadOnlyList<string> ids, ISet<string> real)
        {
            var bad = (ids ?? new List<string>()).Where(x => real == null || !real.Contains(x)).ToList();
            if (bad.Count > 0) return "unknown id " + string.Join(", ", bad);
            return (ids?.Count ?? 0) == 0 ? "no ids" : "";
        }

        // What a call does (Lab add's execute): refused with its error, run (read only or Auto), or offered as a button
        public static ToolCallDecision Decide(string name, AskSettings s, string bad)
        {
            if (!string.IsNullOrEmpty(bad)) return new ToolCallDecision(ToolCallOutcome.Error, false, "Error: " + bad);
            string pol = PolicyOf(s, name);
            if (ReadOnly.Contains(name) || pol == "auto") return new ToolCallDecision(ToolCallOutcome.Run, false, "");
            return new ToolCallDecision(ToolCallOutcome.Offer, pol == "confirm", OfferedReply);
        }

        // list_add's places: the points' places with a story, each once, at most 5 (Lab agListPlaces + the schema's maxItems)
        public static List<string> ListPlaces(IEnumerable<string> poiIds, System.Func<string, string> placeOf, System.Func<string, bool> hasStory)
        {
            var o = new List<string>();
            foreach (var x in poiIds ?? Enumerable.Empty<string>())
            {
                string bare = x != null && x.StartsWith("poi:") ? x.Substring(4) : x ?? "";
                string id = placeOf?.Invoke(bare) ?? bare;
                if (string.IsNullOrEmpty(id)) id = bare;
                if ((hasStory?.Invoke(id) ?? true) && !o.Contains(id)) o.Add(id);
                if (o.Count >= AskIntentRule.ListMax) break;
            }
            return o;
        }
    }
}
