// The saved place of a stopped tour: what is kept and offered.
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // The saved place of a stopped tour: what is kept and offered.
    // The saved place (the Lab's src/guide/saved-place.js svState, svOffer, svTour, svRecapOf, runStep.after; round 17b: one way back
    // into a stopped tour). Editor rows guide.the-tour.continue-the-tour and guide.the-tour.forget-after.
    //   - While a tour plays, each step it reaches (not an intro, a recap or the teaser) is kept for its place: {step, source, visit,
    //     t}; its end clears it, so does a start from the start.
    //   - The offer: a Stop in this visit first (its step and the first word of its sentence: no recap, the visitor just heard it);
    //     else a place kept in an earlier visit (its step, "Where we were: ..." first) unless older than Forget after (1, 7, 30 days or
    //     Never) or the tour changed since (another source, its step gone, or its first step: nothing to continue). A place kept in
    //     this visit is offered on the next visit only. Continue the tour Off: only this visit's Stop is offered.
    //   - "step N of M": the step's place among the place's steps at rest (none tagged Never, no intro or recap).
    //   - The recap: the first sentence of five words or more of a step before, said in "Where we were: {0}." (sv_recap), its end
    //     mark dropped, its first word lower-cased when it is a common word (TourIntroRule.LowerFirst): words the visitor heard.
    // Pure; the host keeps the record in the visitor's store (the save slice "guide").
    public static class TourPlaceRule
    {
        public const string ForgetNever = "never";
        public const string DefaultForget = "7";
        public const int RecapMinWords = 5;
        private const double DayMs = 86400000;

        // Forget after: its days (0: never); an unknown value is the default's
        public static int Days(string forget)
        {
            switch (forget)
            {
                case "1": return 1;
                case "7": return 7;
                case "30": return 30;
                case ForgetNever: return 0;
                default: return 7;
            }
        }

        // A step reached is kept (not an intro, a recap or the teaser; the end clears instead)
        public static bool Keeps(GuideStep step) => step != null && step.act != "intro" && step.act != "recap" && step.act != "teaser" && step.act != "end";

        // The place's steps at rest: none tagged Never, no intro or recap (shownForSome: ShownRule's reader over every option)
        public static List<GuideStep> AtRest(IEnumerable<GuideStep> steps, Func<ShownTags, bool> shownForSome) =>
            (steps ?? Enumerable.Empty<GuideStep>())
                .Where(s => s != null && s.act != "intro" && s.act != "recap" && (shownForSome == null || shownForSome(s.tags)))
                .ToList();

        // The one offer for a place. stop: this visit's Stop (its step and word; null: none); kept: the stored record (null: none);
        // resume: Continue the tour on; nowMs: the clock
        public static TourOffer Offer(IReadOnlyList<GuideStep> atRest, string source, (string Step, int Word)? stop, TourPlace kept, string visit,
            double nowMs, bool resume, string forget)
        {
            int of = Math.Max(1, atRest?.Count ?? 0);
            if (stop.HasValue)
            {
                int j = IndexOf(atRest, stop.Value.Step);
                return new TourOffer(TourOfferKind.ThisVisit, stop.Value.Step, Math.Max(1, j + 1), of, stop.Value.Word);
            }
            if (!resume || kept == null || string.IsNullOrEmpty(kept.step) || kept.visit == visit) return new TourOffer(TourOfferKind.None, "", 0, of, 0);
            int days = Days(forget);
            if (days > 0 && nowMs - kept.t > days * DayMs) return new TourOffer(TourOfferKind.Expired, kept.step, 0, of, 0);
            int i = IndexOf(atRest, kept.step);
            if (kept.source != (source ?? "") || i < 1) return new TourOffer(TourOfferKind.Changed, kept.step, 0, of, 0);
            return new TourOffer(TourOfferKind.EarlierVisit, kept.step, i + 1, of, 0);
        }

        // The record a step reached keeps
        public static TourPlace Keep(GuideStep step, string source, string visit, long nowMs) =>
            new TourPlace { step = step?.id ?? "", source = source ?? "", visit = visit ?? "", t = nowMs };

        // The recap before an earlier visit's step: "" when no step before it says a sentence of five words or more.
        // says(step): the step's words for this visitor; format: sv_recap in this language ("Where we were: {0}.")
        public static string Recap(IReadOnlyList<GuideStep> atRest, string stepId, Func<GuideStep, string> says, string format, string lang)
        {
            int j = IndexOf(atRest, stepId);
            for (int i = j - 1; i >= 0; i--)
            {
                string t = SentenceRule.Sentences(says(atRest[i])).FirstOrDefault(x => VoiceLineKey.WordCount(x) >= RecapMinWords);
                if (string.IsNullOrEmpty(t)) continue;
                string said = TourIntroRule.LowerFirst(t.TrimEnd('.', '!', '?', '…'), lang);
                return (format ?? "{0}").Replace("{0}", said);
            }
            return "";
        }

        private static int IndexOf(IReadOnlyList<GuideStep> steps, string id)
        {
            if (steps == null) return -1;
            for (int i = 0; i < steps.Count; i++) if (steps[i]?.id == id) return i;
            return -1;
        }
    }
}
