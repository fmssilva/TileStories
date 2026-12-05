using System.Collections.Generic;

namespace TileStories.Services
{
    // The study's experiment pick and variant (the Lab's feedback-plan.js fbHash, fbPick; _6.0 section 4, M13).
    //   - Pick: the same anonymous id and experiment always get the same option (FNV-1a over the id and the experiment's id).
    //   - The one experiment built today is the adaptation switch (`adapt`: on | off); in study mode every event carries it as its
    //     variant. Experiments over the declared scope fields come later (M13's second part).
    // Pure: every input is an argument.
    public static class ExperimentRule
    {
        public const string Adapt = "adapt";
        public const string On = "on", Off = "off";
        public static readonly IReadOnlyList<string> AdaptOptions = new[] { On, Off };

        // FNV-1a, 32 bits, over the string's UTF-16 code units (the Lab's charCodeAt)
        public static uint Hash(string s)
        {
            uint h = 0x811c9dc5;
            foreach (char c in s ?? "")
            {
                h ^= c;
                h = unchecked(h * 0x01000193);
            }
            return h;
        }

        // The option this id gets in this experiment; null when the experiment has none
        public static string Pick(string id, string experiment, IReadOnlyList<string> options)
        {
            if (options == null || options.Count == 0) return null;
            return options[(int)(Hash((id ?? "") + "|" + (experiment ?? "")) % (uint)options.Count)];
        }

        // The variant an event carries for the adaptation switch: {adapt: on | off}
        public static Dictionary<string, string> Variant(bool adaptation) => new Dictionary<string, string> { [Adapt] = adaptation ? On : Off };
    }
}
