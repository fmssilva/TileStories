using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // A place's guide script: places/<id>.json `tour` (Editor node 3.3.7, places.a-poi.guide-script; rows its-source, the-steps,
    // a-step-s-kind, a-step-s-where-and-on-the-wall, a-step-s-go-to-a-time). Its questions, game words and jokes are their own rows
    // and records (the bank: GuideQuestion), not here. Lab origin: D.tour.tours[point] {src}, D.tour.guideSteps (src/guide/tour.js),
    // the written step's fields (kind, request, asks, more, tags, onWall, onWallAt, onWallWord, onWallTime, where).
    [Serializable]
    public class GuideScript
    {
        // written | card (the tour made from the card, the default of a place with no written tour)
        public string source = "card";
        public List<GuideStep> steps = new List<GuideStep>();

        // The tour's end's own questions (3.3.7 > The tour's end's own questions): each answer is a study event (tour answer); their
        // view is the tour end's skin
        public List<TourQuestion> questions = new List<TourQuestion>();

        // The place's suggested questions (3.3.7; DC-47): the guide's panel offers them after the block's and its section's
        public List<GuideAsk> asks = new List<GuideAsk>();
    }

    // One suggested question the guide's panel offers (DC-46, DC-47): its words (Language x Audience cells). A block's own
    // (places/<id>.json card.blocks[i].asks), a place's (tour.asks) or the app's generic ones (guide.json ask.generic_asks)
    [Serializable]
    public class GuideAsk
    {
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> text = new List<ScopeCell>();
    }

    // One question at the tour's end: its id, its words and its options
    [Serializable]
    public class TourQuestion
    {
        public string id = "";
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> text = new List<ScopeCell>();
        public List<TourQuestionOption> options = new List<TourQuestionOption>();
    }

    [Serializable]
    public class TourQuestionOption
    {
        public string id = "";
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> text = new List<ScopeCell>();
    }

    [Serializable]
    public class GuideStep
    {
        public string id = "";

        // The screen it shows (main | story) and what it points at ("hero", "b:<block>", "r:<story row>")
        public string view = "main";
        public string @ref = "hero";

        // teaser | show | open | read | end (Does)
        public string act = "show";

        // normal | request | quiz (a step's Kind); a Request asks the visitor to tap | drag | turn | swipe on its target
        public string kind = "normal";
        public string request_act = "";
        public string request_on = "";

        // What it says: a content word (Language x Audience cells); empty = its block's or story row's own words
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> text = new List<ScopeCell>();

        // Tell me more's words (its deep part)
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> more = new List<ScopeCell>();

        // The line's kind: "" (normal) | "secret" (the Secret line's recipe: whispered EN, soft PT)
        public string recipe = "";

        // Who hears it (Shown: importance against Depth, the audiences, Never; empty: everyone)
        public ShownTags tags;

        // Where it plays (the stage ladder: around | through | out | wall | balloon | full | card); "" = from its kind
        public string where = "";

        // On the wall: a use or a scene to fire ("" none), at the start | end | word, the word per version ({key: "en|fun", value:
        // its index in that version's line})
        public string on_wall = "";
        public string on_wall_at = "start";
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> on_wall_word = new List<ScopeCell>();

        // Go to a time: a Years stop's id ("" = none: its block's, else home)
        public string on_wall_time = "";

        // Spots it names (3.3.7; DC-182, DC-212): when the reading reaches a cue's word, the guide shows its target (a picture's named
        // detail, d:, or any show target), with the step's line as its words
        public List<GuideCue> cues = new List<GuideCue>();
    }

    // One cue of a step (places/<id>.json tour.steps[].cues[]): the word that fires it, one cell per language (EN and PT name their own
    // word; it fires at the line's first word that starts with it), and the show target it shows ("poi:paco/b:b_gal/m:2/d:torreao")
    [Serializable]
    public class GuideCue
    {
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> at = new List<ScopeCell>();
        public string target = "";
    }
}
