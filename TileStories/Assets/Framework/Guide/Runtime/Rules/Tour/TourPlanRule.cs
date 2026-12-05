// The tour's plan for one visitor: steps, words, minutes, moments, time, Previous.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Guide
{
    // The tour's plan for one visitor (the Lab's src/audiences/audiences.js stepFits, src/guide/tour.js stepVersion, tourMinutes,
    // tourLength, stepText, src/core/words.js nameFill, src/world/wall-moments.js stepMomentOf, src/world/step-onwall.js sowStepK,
    // runStep.before / stopTour.before's time, sowLead, src/guide/controls.js prevTap). Editor rows places.a-poi.guide-script
    // (the-steps, a-step-s-gesture, a-step-s-go-to-a-time), guide.the-tour.fixed-rules and guide.the-tour.guide-panel (Previous).
    //   - Who hears a step: ShownRule.StepShown over the step's tags and its block's (Quick 1-3, Normal 1-6, Deep all; the audience;
    //     Never), then the other domains' fits (a wall step on a phone with no wall...).
    //   - Its words: its own Language x Audience cell (a language-only cell for every audience), else its block's or story row's;
    //     "{name}" is the mascot's name in that language (the words table's mascot_called).
    //   - The tour a wall plays first: the first place, in the wall's order, whose guide script has steps.
    //   - A tour's minutes: its lines' seconds at the voice's speed (VoiceLineKey.LinesSecs), at least 1, rounded up past 0.15 of a
    //     minute; under 2 minutes it is "a short tour".
    //   - Go to a time: a step's own Years stop, else its block's (TimeRule.StepTimeOf); a step with none after one that moved the time
    //     sweeps home; the tour's end or its Stop always takes the wall home. A step that moves the time says so first: Fun the lever,
    //     Expert the move and the date (unless its words say the year).
    //   - Previous: mid-sentence, the sentence again from its first word (SentenceRule); a second tap within 2 s, the step before.
    // Pure.
    public static class TourPlanRule
    {
        public const string NameSlot = "{name}";
        public const double ShortTourMin = 2;
        public const double PreviousAgainS = 2;

        // The steps this visitor hears, in order. itemOf(ref): the tags of the block or story row a step reads (null: none);
        // fits(step): the other domains' rules (null: all fit)
        public static List<GuideStep> Told(IEnumerable<GuideStep> steps, Func<string, ShownTags> itemOf, ScopeOptions options, Func<GuideStep, bool> fits = null) =>
            (steps ?? Enumerable.Empty<GuideStep>())
                .Where(s => s != null && ShownRule.StepShown(s.tags, itemOf?.Invoke(s.@ref), options) && (fits == null || fits(s)))
                .ToList();

        // A step's words for a language and an audience, the mascot's name filled: its own cell, else its item's (blockWords: its
        // block's or row's cells); "" when neither has words
        public static string Says(GuideStep step, string lang, string audience, string mascotName, IReadOnlyList<ScopeCell> blockWords = null)
        {
            string own = WordCellRule.For(step?.text, lang, audience);
            string text = own != "" ? own : WordCellRule.For(blockWords, lang, audience);
            return text.Replace(NameSlot, mascotName ?? "").Trim();
        }

        // The first place (in the given order) whose tour has a step; null when no place has one
        public static POIData FirstToured(IEnumerable<POIData> places) =>
            places?.FirstOrDefault(p => p?.tour?.steps != null && p.tour.steps.Count > 0);

        // A tour's minutes from its seconds (Lab atMins)
        public static int Minutes(double secs) => Math.Max(1, (int)Math.Ceiling(secs / 60 - 0.15));

        // Under 2 minutes the tour is "a short tour" (guide_duration_short), else "about N min" (guide_duration)
        public static bool IsShort(int minutes) => minutes < ShortTourMin;

        // The step's place among the steps on its block (0 the first), for its own Go to a time (Lab sowStepK)
        public static int StepK(IReadOnlyList<GuideStep> steps, int j)
        {
            var st = j >= 0 && j < (steps?.Count ?? 0) ? steps[j] : null;
            if (st == null || string.IsNullOrEmpty(st.@ref)) return 0;
            int k = 0;
            for (int i = 0; i < j; i++)
            {
                var s = steps[i];
                if (s != null && s.@ref == st.@ref && s.act != "intro" && s.act != "teaser") k++;
            }
            return k;
        }

        // When a step's moment plays for one version of its line ("en|fun") (Lab stepMomentOf)
        public static StepMoment MomentOf(string at, IReadOnlyList<ScopeCell> words, string version)
        {
            string a = string.IsNullOrEmpty(at) ? "start" : at;
            if (a == "word")
            {
                var c = words?.FirstOrDefault(w => w != null && w.key == version);
                return c != null && int.TryParse(c.value, out int n) && n >= 0 ? new StepMoment("word", n, false) : new StepMoment("start", -1, true);
            }
            return new StepMoment(a == "end" ? "end" : "start", -1, false);
        }

        // What a step does to the time as it begins: its Years stop (TimeRule.StepTimeOf), else home when the step before moved it
        public static TourTimeMove TimeOnStep(TimeRule time, GuideStep step, IReadOnlyDictionary<string, string> blockTimes, int k, bool timeMovedByStep)
        {
            if (step == null || step.act == "intro" || step.act == "teaser" || step.act == "end")
                return new TourTimeMove("", step != null && step.act == "end" && timeMovedByStep);
            string id = time?.StepTimeOf(step.on_wall_time, step.@ref, blockTimes, k) ?? "";
            if (id != "") return new TourTimeMove(id, false);
            return new TourTimeMove("", timeMovedByStep);
        }

        // At the tour's end or its Stop: the wall goes home when a step moved it, or the time was last moved by a step and is away
        public static bool HomeOnStop(bool timeMovedByStep, TimeMover lastMover, bool away) =>
            timeMovedByStep || (lastMover == TimeMover.Step && away);

        // The lead-in a step that moves the time says first (Lab sowLead): Fun the lever, Expert the move and its date (unless the
        // step's words say the year); the same stop as before, or another audience, none
        public static TimeLead LeadOf(int stopIndex, int prevIndex, string audience, string stopDate, string stepWords)
        {
            if (stopIndex == prevIndex || (audience != "fun" && audience != "expert")) return new TimeLead("", false);
            bool back = stopIndex < prevIndex;
            if (audience == "fun") return new TimeLead(back ? "at_time_lever_back" : "at_time_lever_on", false);
            var y = Regex.Match(stopDate ?? "", "[0-9]{3,4}");
            bool said = y.Success && (stepWords ?? "").Contains(y.Value);
            bool dated = Regex.IsMatch(stopDate ?? "", @"^(c\.\s*[0-9]{3,4}|[0-9]{3}0s|[0-9]{3,4})$");
            return new TimeLead(back ? "at_time_back" : "at_time_on", dated && !said);
        }

        // A tap on Previous (Lab prevTap.answer): speaking mid-line and no tap in the last 2 s: the sentence again (the tap kept);
        // else the step before (the tap forgotten)
        public static PreviousTap Previous(bool speaking, int word, IReadOnlyList<string> words, double now, double? lastTapAt)
        {
            bool again = lastTapAt != null && now - lastTapAt.Value < PreviousAgainS;
            if (!speaking || word < 0 || (words?.Count ?? 0) == 0 || again) return new PreviousTap(PreviousAction.BackAStep, 0, null);
            return new PreviousTap(PreviousAction.Replay, SentenceRule.SentenceStart(words, word), now);
        }
    }
}
