using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Lab tests' stand-ins (test10i, test11k): two styles, two modes, two languages, the audiences Expert and Fun, three Depths,
    // and the theme's knobs per style (Premium: Soft, Heritage, Blur; Playful: Round, Cobalt, Solid). Test data only: never a wall's.
    internal static class LabScopeFixture
    {
        public static ScopeDimensions Dimensions(params string[] extraAudiences)
        {
            var audiences = new List<string> { "expert", "fun" };
            audiences.AddRange(extraAudiences);
            return new ScopeDimensions(new[] { "premium", "playful" }, new[] { "light", "dark" }, new[] { "en", "pt" }, audiences,
                new[] { "quick", "classic", "deep" });
        }

        public static ScopeOptions Now(string style = "premium", string mode = "light", string lang = "en", string audience = "expert",
            string length = "classic") => new ScopeOptions(style, mode, lang, audience, length);

        public static ProfileContext Context(string wallStyle = "premium", string wallMode = "light", string phoneMode = "light",
            bool phoneReduce = false)
        {
            return new ProfileContext
            {
                Audiences = new[] { "expert", "fun" },
                Lengths = new[] { "quick", "classic", "deep" },
                DefaultAudience = "expert",
                DefaultLength = "classic",
                AgeBands = new Dictionary<string, string> { { "expert", "12+" }, { "fun", "7-11" } },
                Styles = new[] { "premium", "playful" },
                Modes = new[] { "light", "dark" },
                ThemeMode = "light",
                WallStyle = wallStyle,
                WallMode = wallMode,
                PhoneMode = phoneMode,
                PhoneReduce = phoneReduce,
            };
        }

        public static VisitorProfile Profile(string audience = "expert", string length = "classic", string style = "premium",
            string mode = "phone", string text = "phone", string motion = "phone")
        {
            return new VisitorProfile { audience = audience, length = length, style = style, mode = mode, text = text, motion = motion };
        }

        // The theme's knobs: each knob the cell of the style and mode (Playful's own cells: Round, Cobalt, Solid), motion `motion`
        public static System.Func<string, string, IReadOnlyDictionary<string, string>> Knobs(string motion = "follow",
            string playfulRoundness = "round")
        {
            return (style, mode) => style == "playful"
                ? new Dictionary<string, string> { { "accent", "cobalt" }, { "roundness", playfulRoundness }, { "glass", "solid" }, { "density", "comfortable" }, { "motion", motion } }
                : new Dictionary<string, string> { { "accent", "heritage" }, { "roundness", "soft" }, { "glass", "blur" }, { "density", "comfortable" }, { "motion", motion } };
        }

        public static List<ScopeCell> Cells(params string[] keyValues)
        {
            var cells = new List<ScopeCell>();
            for (int i = 0; i + 1 < keyValues.Length; i += 2) cells.Add(new ScopeCell(keyValues[i], keyValues[i + 1]));
            return cells;
        }

        public static string ValueOf(List<ScopeCell> cells, string key)
        {
            foreach (var c in cells)
                if (c.key == key) return c.value;
            return null;
        }
    }
}
