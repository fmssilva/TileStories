// MIRROR, NEVER COPY INTO UNITY: Unity's Services/Runtime/Rules/Effects/EffectKinds.cs (placed by M2.0) is the original. This mirror
// only lets the kits compile outside Unity; build_and_run.sh fails when it differs from Unity's (below this header).
// The older part 2 copy (on tap at "1.3", app.screens) is retired (K3, kit gap 10).
using System.Collections.Generic;

namespace TileStories.Services
{
    // A played effect's form, loudest first (the Lab's EFFECT_FORMS): the gate only ever moves right
    public enum EffectForm
    {
        Full,
        Calm,
        Reduced,
        Still,
    }

    // Where a kind's looks play
    public enum EffectSurface
    {
        Card,
        Wall,
        Screen,
        Mascot,
    }

    // One kind of look, a shelf of the library (the Lab's EFFECT_KINDS entry): its Editor home, its surface, its motion kind
    // (MotionRule.Kinds; null = it never moves; a look may name its own), its duration knob (the one a Reduced form sets to "fade") and
    // its strength knobs (a wall use's intensity scales them). Its full knob list and their words are the Editor's (5.2), not here.
    public sealed class EffectKind
    {
        public readonly string Name;
        // The Editor's shelf title ("Wall Life looks")
        public readonly string Title;
        // Its home node: EditorIndex number and id ("5.2", library.media-looks)
        public readonly string Home;
        public readonly string HomeId;
        public readonly EffectSurface Surface;
        public readonly string Motion;
        public readonly string DurKnob;
        public readonly IReadOnlyList<string> StrengthKnobs;

        public EffectKind(string name, string title, string home, string homeId, EffectSurface surface, string motion, string durKnob = null,
            params string[] strengthKnobs)
        {
            Name = name;
            Title = title;
            Home = home;
            HomeId = homeId;
            Surface = surface;
            Motion = motion;
            DurKnob = durKnob;
            StrengthKnobs = strengthKnobs;
        }
    }

    // The effects' fixed tables (the Lab's core/effects.js EFFECT_KINDS, EFFECT_CUES, EFFECT_COSTS, EFFECT_INTENSITY; Unity's
    // EffectLibrary kinds and EffectCue). The looks themselves are data (wall-life.json, card-library.json, the guide's gestures: M3 and
    // M4-M7); the rules read them as EffectLookFacts. The cost and intensity values are PROPOSED (call 18 section 5.14, section 8.4).
    public static class EffectKinds
    {
        private const string Card = "4.4", CardId = "card.motion-and-card-effects";
        private const string Looks = "5.2", LooksId = "library.media-looks";

        public const string MapLayer = "map layer";

        // The 20 kinds, the Lab's names
        public static readonly IReadOnlyList<EffectKind> All = new[]
        {
            new EffectKind("entrance", "Card motions · Entrance", Card, CardId, EffectSurface.Card, "entrance", "dur"),
            new EffectKind("transition", "Card motions · Transition", Card, CardId, EffectSurface.Card, "transition", "dur"),
            new EffectKind("scroll", "Card motions · With the scroll", Card, CardId, EffectSurface.Card, "scroll effect"),
            new EffectKind("emphasis", "Card motions · Emphasis", Card, CardId, EffectSurface.Card, "ambient loop"),
            new EffectKind("self", "Card motions · By itself", Card, CardId, EffectSurface.Card, "ambient loop"),
            new EffectKind("imported", "Card motions · Imported animation", Card, CardId, EffectSurface.Card, "entrance"),
            new EffectKind("edge", "Card effects · Edges", Card, CardId, EffectSurface.Card, null),
            new EffectKind("line", "Card effects · Line dividers", Card, CardId, EffectSurface.Card, null),
            new EffectKind("light", "Card effects · Light", Card, CardId, EffectSurface.Card, null),
            new EffectKind("moving", "Card effects · Moving", Card, CardId, EffectSurface.Card, "ambient loop"),
            new EffectKind("point", "Marker looks · Point", "2.4", "global.markers", EffectSurface.Wall, "entrance", null, "effect_strength"),
            new EffectKind("region", "Marker looks · Region", "2.4", "global.markers", EffectSurface.Wall, "entrance"),
            new EffectKind("marker effect", "Marker looks · Marker effects", "2.4", "global.markers", EffectSurface.Wall, "ambient loop", "dur", "strength"),
            new EffectKind("on tap", "On-tap looks", "2.7", "global.on-tap", EffectSurface.Screen, "feedback"),
            new EffectKind("idle", "Idle motions", "2.7", "global.on-tap", EffectSurface.Wall, "idle", null, "amp_pt", "tilt_deg"),
            new EffectKind("model on wall", "3D on the wall", Looks, LooksId, EffectSurface.Wall, "transition"),
            new EffectKind(MapLayer, "Map layer looks", Looks, LooksId, EffectSurface.Wall, "transition", "reveal_s"),
            new EffectKind("wall life", "Wall Life looks", Looks, LooksId, EffectSurface.Wall, "ambient loop", null, "strength", "amp_cm", "flow_cm"),
            new EffectKind("time of day", "Time of day looks", Looks, LooksId, EffectSurface.Wall, null),
            new EffectKind("gesture", "Mascot gestures", "7.1", "guide.the-mascot", EffectSurface.Mascot, "mascot"),
        };

        // When a use plays (the one list; W's Wall Life triggers map onto them: reveal, loop and every -> view; focus and unfocus ->
        // focus; lapse -> time). "moment": only when a moment fires it, so the wall's budget counts it with its moment, alone
        public static readonly IReadOnlyList<(string Id, string Word)> Cues = new[]
        {
            ("found", "Wall found"), ("view", "In view"), ("focus", "Focus"), ("tap", "Tap"), ("card", "Card open"), ("step", "Tour step"),
            ("line", "Guide line"), ("time", "Time and date"), ("button", "Button"), ("moment", "In a moment"),
        };

        public const string CueMoment = "moment";
        public const string CueTime = "time";
        public const string CueButton = "button";

        // The cost classes and their points against a wall's budget
        public static readonly IReadOnlyDictionary<string, int> CostPoints = new Dictionary<string, int>
        {
            { "none", 0 }, { "light", 1 }, { "medium", 2 }, { "heavy", 4 },
        };

        // A wall use's intensity: the factor on the look's strength knobs (a card use takes none: Normal)
        public static readonly IReadOnlyDictionary<string, double> Intensity = new Dictionary<string, double>
        {
            { "soft", 0.6 }, { "normal", 1 }, { "strong", 1.4 },
        };

        public static EffectKind Find(string name)
        {
            foreach (var k in All)
                if (k.Name == name) return k;
            return null;
        }

        public static bool IsCue(string id)
        {
            foreach (var c in Cues)
                if (c.Id == id) return true;
            return false;
        }
    }
}
