using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The text steps (the Lab's TEXT_STEPS and core/theme.js themeStepped): one multiplier each over every text, precomputed into the
    // sizes (USS has no calc()). Phone (the phone's own size) previews as M. Every text of the phone follows the step.
    public static class TextStepRule
    {
        public const string Phone = "phone";
        public const string Medium = "m";
        // The smallest stepped size, in px (THEME_TEXT_FLOOR)
        public const double Floor = 13;

        public static readonly IReadOnlyList<KeyValuePair<string, double>> Steps = new[]
        {
            new KeyValuePair<string, double>("s", 0.9),
            new KeyValuePair<string, double>(Medium, 1),
            new KeyValuePair<string, double>("l", 1.2),
            new KeyValuePair<string, double>("xl", 1.36),
        };

        // The visitor's text pick as a step's key: Phone or an unknown pick is M (the Lab previews the phone's own size as M; Unity
        // reads the phone's text scale there: README question 5)
        public static string TextOf(string pick)
        {
            foreach (var s in Steps)
                if (s.Key == pick) return pick;
            return Medium;
        }

        public static double Step(string pick)
        {
            string text = TextOf(pick);
            foreach (var s in Steps)
                if (s.Key == text) return s.Value;
            return 1;
        }

        // A type size at a step: unchanged at step 1; else times the step, rounded to a tenth of a pixel (half up, as JavaScript's
        // Math.round), never under the floor
        public static double Size(double px, double step)
        {
            if (step == 1) return px;
            return Math.Max(Floor, Math.Floor(px * step * 10 + 0.5) / 10);
        }
    }
}
