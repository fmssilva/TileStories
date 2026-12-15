using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // Guide's registrations: the guide save slice (each place's saved tour place), the guidance slice (the visits and the first
    // pages' memory), the voice's notices, the tour's and the voice's events, the lines the guide says (the voice packs), the guide's panel.
    // AppSaveSlices.Build calls Register. The launch (AppShell) reads and writes the guidance keys through DeviceStateStore.Current,
    // the tour's host the guide keys; New visitor clears both slices, so the next launch is a first run again.
    public static class GuideRegistrations
    {
        private const string Owner = "Guide";

        // The guide slice's keys: a place's saved tour place (TourPlace as JSON) under its prefix
        public const string GuidePrefix = "ts.guide.";
        public const string TourPlacePrefix = GuidePrefix + "tour_place.";

        // The guidance slice's keys, every one under the prefix the slice declares
        public const string Prefix = "ts.guidance.";
        public const string Visits = Prefix + "visits";
        public const string PagesVisit = Prefix + "pages.visit", PagesHow = Prefix + "pages.how", PagesSkipped = Prefix + "pages.skipped",
            PagesEntry = Prefix + "pages.entry", PagesEntryUsed = Prefix + "pages.entry_used", PagesCamLater = Prefix + "pages.cam_later";

        // A place's saved tour place key
        public static string TourPlaceKey(string placeId) => TourPlacePrefix + (placeId ?? "");

        // guide: each place's saved tour place; guidance: how many launches, and how the first pages ended (seen at which visit, Show
        // me how it works, Skip)
        public static void Register(SaveSliceRegistry slices)
        {
            slices.Register(new SaveSliceDecl("guide", Owner, new[] { GuidePrefix }, block: "M5a"));
            slices.Register(new SaveSliceDecl("guidance", Owner, new[] { Prefix }, block: "M2b1", parts: new[] { "tips" }));
        }

        // The guide's panel (DC-74): floating from the button that opens it on every format, lit (the App tab's Panel CTA, DC-41/55);
        // it leaves the main screen's chrome (the bar stays under it)
        public static void Register(OverlayRegistry overlays) =>
            overlays.Register(new OverlayDef(GuideActions.Panel, "The guide's panel", false, Owner, OverlayPresentation.Floating, cta: true));

        // The voice's system notices (the Lab's unpromptedDef voice.none, voice.failed): the words alone for 1.5 s, the live voice failing
        public static void Register(UnpromptedRegistry things)
        {
            things.Register(new UnpromptedDecl(GuideVoiceService.NoVoiceNotice, UnpromptedClass.Notice, UnpromptedPace.Own, 15,
                "No voice: captions only (after 1.5 s)", "guide.the-mascot", "GuideVoicePlayer"));
            things.Register(new UnpromptedDecl(GuideVoiceService.FailedNotice, UnpromptedClass.Notice, UnpromptedPace.Own, 15,
                "The live voice failed and was handed on", "guide.the-mascot", "GuideVoiceService"));
            // - DC-48: the question over the Guide button (an Ask offer on the offer pace, drawn until answered or folded)
            things.Register(new UnpromptedDecl(GuideAskOfferRule.Id, UnpromptedClass.Offer, UnpromptedPace.Offer, 18,
                "The Guide button's question (a chip over the button)", "guide.the-mascot-speaks-up", "GuideAskOfferRule", OfferKind.Ask, holdsWhileDrawn: true));
        }

        // The tour's events (start step skip stop complete answer) and the voice's (a line made live, from the cache, by its words alone)
        public static void Register(MetricEventList events)
        {
            events.Register(EventListV1.Reference.Single(d => d.Feature == GuideTourHost.EventFeature));
            events.Register(EventListV1.Reference.Single(d => d.Feature == GuideVoiceService.EventFeature));
        }

        // Ask, the tours and a live voice without a network (App > 1.5 > Without a network; the Lab's offlineFormDef records)
        public static void Register(OfflineFormRegistry forms)
        {
            forms.Define(new OfflineForm("ask", "Ask (the live answers)", Owner, new[] { "ask", "card" },
                slow: "Waits the slow network's seconds, then the offline reading",
                offline: "The offline reading: the answers from the wall's own texts, with Azu's line"));
            forms.Define(new OfflineForm("tour", "The tours and their recorded voices, the games", Owner, new[] { "main", "card" }));
            forms.Define(new OfflineForm("voice", "A live voice (an answer spoken)", Owner, new[] { "ask", "card" },
                slow: "The words at once, the voice when it comes", offline: "The words shown, silent (a recorded clip still plays)"));
        }

        // The lines the guide says (the voice packs): every written tour's steps in each of their cells, "Where we were" before each
        // step a later visit continues at and the changed tour's line, and Azu's intro lines (each set, the end's and the after
        // lines) for each place whose tour is made from its card, its name filled (and "this place" where a set names it)
        public static void Register(SpokenLineRegistry lines)
        {
            lines.Register("guide.tours", TourLines);
            lines.Register("guide.recaps", RecapLines);
            lines.Register("guide.intros", IntroLines);
        }

        private static IEnumerable<SpokenLine> TourLines(SpokenLineContext c)
        {
            foreach (var place in Toured(c.Config))
                foreach (var step in place.tour.steps)
                    foreach (var cell in step?.text ?? new List<ScopeCell>())
                    {
                        if (cell == null || string.IsNullOrWhiteSpace(cell.value)) continue;
                        string[] scope = cell.key.Split('|');
                        string audience = scope.Length > 1 ? scope[1] : "";
                        yield return new SpokenLine("guide.tours", "The tour of " + place.id + " \u00b7 " + step.id + " (" + cell.key + ")", scope[0],
                            cell.value.Replace(TourPlanRule.NameSlot, c.MascotName(scope[0], audience)), step.recipe);
                    }
        }

        private static IEnumerable<SpokenLine> RecapLines(SpokenLineContext c)
        {
            foreach (string lang in c.Langs)
            {
                yield return new SpokenLine("guide.recaps", "The saved place \u00b7 the tour changed", lang, c.Say("sv_changed", lang));
                foreach (var place in Toured(c.Config))
                    foreach (string audience in c.Audiences)
                    {
                        var atRest = TourPlaceRule.AtRest(place.tour.steps, t => t == null || t.len != ShownRule.Never);
                        string name = c.MascotName(lang, audience);
                        for (int j = 1; j < atRest.Count; j++)
                        {
                            if (!TourPlaceRule.Keeps(atRest[j])) continue;
                            string recap = TourPlaceRule.Recap(atRest, atRest[j].id, s => TourPlanRule.Says(s, lang, audience, name), c.Say("sv_recap", lang), lang);
                            yield return new SpokenLine("guide.recaps", "The tour of " + place.id + " \u00b7 continue at " + atRest[j].id + " (" + audience + ")", lang, recap);
                        }
                    }
            }
        }

        private static IEnumerable<SpokenLine> IntroLines(SpokenLineContext c)
        {
            int cap = c.Config?.guide?.tour?.intro_cap ?? 20;
            foreach (var place in c.Config?.pois ?? new List<POIData>())
            {
                if (place?.card?.blocks == null || place.card.blocks.Count == 0 || (place.tour != null && place.tour.source == "written")) continue;
                foreach (string lang in c.Langs)
                {
                    string name = WordCellRule.For(place.name, lang, ""), nameIt = c.Say("at_name_it", lang);
                    foreach (string set in TourIntroRule.Sets)
                        foreach (string key in IntroKeys(c, set))
                        {
                            string text = c.Say(key, lang);
                            if (text.Length == 0 || TourIntroRule.IntroWords(text) > cap) continue;
                            foreach (string filled in text.Contains("{point}") ? new[] { text.Replace("{point}", name), text.Replace("{point}", nameIt) } : new[] { text })
                                yield return new SpokenLine("guide.intros", "Azu's intro lines \u00b7 " + set + " (" + place.id + ")", lang,
                                    filled.Length == 0 ? filled : char.ToUpperInvariant(filled[0]) + filled.Substring(1));
                        }
                }
            }
        }

        // A set's word keys: guide.json's intro_sets when it lists the set, else the framework's at_in_<set>_1, _2... while they exist
        private static IEnumerable<string> IntroKeys(SpokenLineContext c, string set)
        {
            var own = c.Config?.guide?.intro_sets?.FirstOrDefault(s => s != null && s.set == set);
            if (own != null) return own.keys;
            var keys = new List<string>();
            for (int n = 1; c.Words != null && c.Words.Has("at_in_" + set + "_" + n); n++) keys.Add("at_in_" + set + "_" + n);
            return keys;
        }

        // The places with a written tour
        private static IEnumerable<POIData> Toured(WallConfigData config) =>
            (config?.pois ?? new List<POIData>()).Where(p => p?.tour?.steps != null && p.tour.steps.Count > 0);
    }
}
