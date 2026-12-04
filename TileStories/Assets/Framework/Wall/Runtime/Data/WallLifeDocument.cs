// Wall Life's records: the wall's looks and uses (wall-life.json)
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // Apps/<Wall>/Data/wall-life.json (_6.3 files.md row wall-life.json; wall-life.schema.json; Editor nodes 5.2 library.media-looks
    // and 3.1.5 places.the-wall.on-the-wall): the wall's looks and its own On-the-wall uses. A place's uses live in its place file
    // (places/<id>.json on_wall, 3.3.5 places.a-poi.on-the-wall), each an EffectUse as here. The scenes (Timeline assets) are M4-M7's.
    // Lab origin: D.effects.looks (src/core/effects.js) and D.wall.onWall.
    [Serializable]
    public class WallLifeDocument
    {
        public string format = "wall-life";
        public int version = 1;
        public List<EffectDefinition> looks = new();
        public List<EffectUse> uses = new();

        // The wall's effect budget in cost points (3.1.5 places.the-wall.on-the-wall.budget; the Lab's D.wall.budget): every use on the
        // wall (its own and its places') counts its look's cost class (EffectBudgetRule)
        public int budget = 25;
    }

    // One look (the Lab's EffectDefinition; Unity's EffectLibrary entry). Its knobs are a {key, value} list, as the cells are, and its
    // kind declares the knobs once (type, range, word: WallLifeLookRule.Knobs) for one generic Editor row (M2 decision 7). A value is
    // text in the invariant form ("2.4", "true", "243,230,200"); a nested knob is keyed by its dotted path ("grade.k").
    // Read into M2's EffectLookFacts by WallLifeLookRule.Facts: the gate, the resolver and the budget are M2's.
    [Serializable]
    public class EffectDefinition
    {
        public string id = "";
        public string name = "";

        // EffectKinds.All's name ("wall life", "on tap", "map layer", ...)
        public string kind = "";

        // Its own motion kind over its kind's ("transition" for a repaint and a window that opens); "" = its kind's
        public string motion = "";

        [Scoped(ScopeKind.Design)]
        public List<ScopeCell> knobs = new();
        public LookForm calm = new();
        public LookForm reduced = new();
        public string still = "";

        // EffectKinds.CostPoints' class and EffectKinds.Cues' default cue
        public string cost = "";
        public string cue = "";
    }

    // A look's quieter form (the Lab's look.calm / look.reduced): "same", "still", or "changes" with the knobs it changes; "" =
    // not declared (the build check's "no Calm form"). M2 decision 11: Calm stills every Wall Life loop, so a loop's Calm form is
    // "still", never "changes" (WallLifeLookRule.Problems names the unreachable ones).
    [Serializable]
    public class LookForm
    {
        public string kind = "";
        [Scoped(ScopeKind.Design)]
        public List<ScopeCell> changes = new();
    }

    public static class LookForms
    {
        public const string Same = "same";
        public const string Still = "still";
        public const string Changes = "changes";
    }

    // One use of a look on the wall ("Media here"; the Lab's EffectUse {id, name, look, intensity, media, placement, cue, when,
    // points}; common.schema.json EffectUse). Another look is a new named look, never a value of the look overridden here.
    [Serializable]
    public class EffectUse
    {
        public string id = "";
        public string name = "";
        public string look = "";

        // "soft" | "normal" | "strong" (EffectKinds.Intensity); "" = normal
        public string intensity = "";

        // Its media record (media:<id> or a bare id, M2's MediaLibraryRule)
        public string media = "";

        public EffectPlacement placement = new();

        // One of EffectKinds.Cues' ids ("view", "focus", "step", "time", "moment", ...); "" = its look's
        public string cue = "";

        // Its When (WallTime's TimeTag list: every tag must fit; empty = always). Any use may carry one; cue "time" is the use with
        // no other trigger (the lanterns at dusk and night). Lab: a single tag or a list
        public List<TimeTag> when = new();

        // Points at the content (3.3.5 places.a-poi.on-the-wall.points-at-the-content): Expert sees only these during a tour
        public bool points;
    }

    // Where a use sits: its anchor (a part's key on its place, or words for the wall's own), the card block it illustrates, its box
    // and path in wall units, the height a model stands at
    [Serializable]
    public class EffectPlacement
    {
        public string anchor = "";
        public string block = "";

        // x0, y0, x1, y1 (empty = none)
        public List<float> box = new();
        public List<WallKnot> path = new();
        public float height_cm;
    }
}
