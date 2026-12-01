using System;
using System.Collections.Generic;
using TileStories.Services;
using TileStories.WallTime;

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

    // App policy's "What plays at once" (Editor node 1.5 app.policy.what-plays-at-once; the Lab's D.app.effectPolicy): showcase moments
    // at once, Wall Life loops in view, and the wall during a tour ("dim": the told place in the spotlight; "asis"). A wall may only
    // be quieter (1.5's help): its own quieter overrides are 3.1.1's, later. The frame guard (1.2.5): EffectGuardRule.
    [Serializable]
    public class EffectPolicy
    {
        public int showcase = 1;
        public int loops = 3;
        public string tour = "dim";
        public EffectGuardPolicy guard = new();
        public DeviceTierPolicy tiers = new();
    }

    // The frame guard's numbers (App > 1.2.5 > Frame guard; the Lab's D.app.effectPolicy.guard, round L2b): over budget_ms for over_s,
    // the loops drop one form; back_s under it, they all come back. PROPOSED until the Thursday device sessions measure them.
    [Serializable]
    public class EffectGuardPolicy
    {
        public float budget_ms = 33;
        public float over_s = 2;
        public float back_s = 10;
    }

    // How effects adapt to the phone at run time (the developer, 2026-12-01: never a per-device setting; DeviceTierRule; App > 1.2.5
    // beside the frame guard): a 3 s warm-up's median frame time picks the tier (the RAM and GPU class only a hint until it is measured),
    // each tier's loops in view, showcase and starting form, and High's headroom. Defaults: the Thursday device sessions tune them.
    [Serializable]
    public class DeviceTierPolicy
    {
        public float warmup_s = 3;
        // fewer frames than this in the warm-up: the hint decides
        public int min_samples = 30;
        // the warm-up's median frame time (ms, the frame's work, not the vsync wait): over low_ms Low, under high_ms High, else Mid
        public float low_ms = 25;
        public float high_ms = 12;
        // the hint: under hint_low_ram_mb or a "low" GPU class Low; from hint_high_ram_mb with a GPU class not "low" High; else Mid
        public int hint_low_ram_mb = 3072;
        public int hint_high_ram_mb = 6144;
        // High only: frames under headroom_ms for headroom_s raise the loops in view by 1, up to the tier's loops
        public float headroom_ms = 20;
        public float headroom_s = 30;
        public List<DeviceTierDef> tiers = new()
        {
            new DeviceTierDef("low", 1, false, "calm"), new DeviceTierDef("mid", 3, true, "full"), new DeviceTierDef("high", 5, true, "full"),
        };
    }

    // One tier: its key ("low" | "mid" | "high"), its most loops in view, whether a showcase plays (else it shows still), its starting
    // form ("full" | "calm": the floor of every loop)
    [Serializable]
    public class DeviceTierDef
    {
        public string tier = "";
        public int loops = 3;
        public bool showcase = true;
        public string form = "full";

        public DeviceTierDef() { }

        public DeviceTierDef(string tier, int loops, bool showcase, string form)
        {
            this.tier = tier ?? "";
            this.loops = loops;
            this.showcase = showcase;
            this.form = form ?? "full";
        }
    }

    // App > Screens > On tap (Editor node 1.3 app.screens.on-tap; the Lab's D.app.onTap, rounds M2 and L2b): three item lists over the
    // app's one action registry (Services' ItemRef: an action, its icon and words over the action's own, On/Off), how far the line
    // reaches on the real wall, and the composer's cells (1.3.5: OnTapComposeRule): the Recipe and each part's override.
    //   - buttons: the row a tap shows, left to right (at most OnTapRule.RowMax shown, more a warning); "media" is the media slot;
    //   - media: what the media slot offers (one medium: its own button; several: Media and its chooser);
    //   - found: the summary card's row when a place picked in the search is off the screen.
    [Serializable]
    public class OnTapSettings
    {
        public List<ItemRef> buttons = new()
        {
            new ItemRef("card", "lines", "tap_story"), new ItemRef("guide", "spark", "tap_guide"),
            new ItemRef("save", "heart", "tap_save"), new ItemRef("media", "image", "tap_media"),
        };
        public List<ItemRef> media = new()
        {
            new ItemRef("then_now", "compare", "tap_then_now"), new ItemRef("gallery", "gallery", "tap_gallery"),
            new ItemRef("model_screen", "ar", "tap_3d"), new ItemRef("pano", "compass", "tap_360"),
        };
        public List<ItemRef> found = new()
        {
            new ItemRef("card", "lines", "tap_story"), new ItemRef("save", "heart", "tap_save"), new ItemRef("take", "route", "tap_take"),
        };
        // Line at most, in cm on the real wall
        public float line_cm = 60;
        // the Recipe: a design cell per style x mode (a recipe key); empty = the style's own (Premium Plaque, Playful Balloon bunch)
        public List<ScopeCell> recipe = new();
        // each part's override: design cells per style x mode, "recipe" or one of the part's options; a part not listed = the recipe's
        public List<TapComposeCells> compose = new();
    }

    // One part's override cells (D.app.onTap.compose.<part>; JsonUtility reads no dictionary): the part key (OnTapComposeRule.Order)
    [Serializable]
    public class TapComposeCells
    {
        public string part = "";
        public List<ScopeCell> cells = new();
    }
}
