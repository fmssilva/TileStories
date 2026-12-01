using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // What a tour step says, as the visitor hears it (the Lab's src/guide/tour.js stepVersion and the step's text, src/core/words.js
    // nameFill; the Guide kit's TourPlanRule.Says). Pure.
    //   - A step's words are a Language x Audience cell ("en|fun"); a step with only a language's cell ("en") says it to every audience.
    //   - "{name}" is the mascot's name in that language (the words table's mascot_called, as the Lab's mascotName reads it).
    //   - The tour a wall plays first is the first place, in the wall's order, whose guide script has steps.
    // M2's WordCellRule replaces the cell lookup here when the scope cells arrive (one fallback chain for every content word).
    public static class TourLineRule
    {
        public const string NameSlot = "{name}";

        // The words of a step for a language and an audience ("" when it has none in that language)
        public static string Says(GuideStep step, string lang, string audience, string mascotName)
        {
            if (step?.text == null) return "";
            string text = Cell(step.text, lang + "|" + audience) ?? Cell(step.text, lang) ?? "";
            return text.Replace(NameSlot, mascotName ?? "").Trim();
        }

        // The first place (in the given order) whose tour has a step; null when no place has one
        public static POIData FirstToured(IEnumerable<POIData> places) =>
            places?.FirstOrDefault(p => p?.tour?.steps != null && p.tour.steps.Count > 0);

        private static string Cell(List<ScopeCell> cells, string key)
        {
            var cell = cells.FirstOrDefault(c => c != null && c.key == key && !string.IsNullOrEmpty(c.value));
            return cell?.value;
        }
    }
}
